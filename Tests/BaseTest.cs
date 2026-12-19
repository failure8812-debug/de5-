using System.Diagnostics;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using SauceDemo.Exam.De05.Config;

namespace SauceDemo.Exam.De05.Tests;

/// <summary>
/// Lớp cơ sở cho mọi Test Fixture (Câu 3 & Câu 4).
/// - Khởi tạo WebDriver theo cấu hình từ appsettings.json (Browser, Headless, WindowSize, TimeoutSeconds).
/// - Đồng bộ bước khởi tạo ChromeDriver để chạy song song ổn định giữa các Fixture.
/// - Ghi log bắt đầu/kết thúc từng test kèm thời lượng bằng TestContext.Progress.WriteLine.
/// - Tự động chụp ảnh màn hình vào thư mục screenshots/ khi test FAIL.
/// </summary>
public abstract class BaseTest
{
    private static readonly object DriverInitLock = new();

    protected IWebDriver Driver = null!;
    protected TestSettings Settings = null!;
    private Stopwatch _stopwatch = null!;

    [SetUp]
    public void BaseSetUp()
    {
        Settings = TestSettings.Load();
        Driver = CreateDriver(Settings);
        _stopwatch = Stopwatch.StartNew();

        TestContext.Progress.WriteLine(
            $"[START] {TestContext.CurrentContext.Test.Name} | Browser={Settings.Browser} | Headless={Settings.Headless} | Timeout={Settings.TimeoutSeconds}s");
    }

    [TearDown]
    public void BaseTearDown()
    {
        _stopwatch?.Stop();
        var outcome = TestContext.CurrentContext.Result.Outcome.Status;
        var testName = TestContext.CurrentContext.Test.Name;
        var elapsedMs = _stopwatch?.ElapsedMilliseconds ?? 0;

        TestContext.Progress.WriteLine(
            $"[END]   {testName} | Status={outcome} | Elapsed={elapsedMs}ms");

        if (outcome == TestStatus.Failed)
        {
            SaveScreenshot($"FAIL_{testName}");
        }

        try
        {
            Driver?.Quit();
            Driver?.Dispose();
        }
        catch (Exception ex)
        {
            TestContext.Progress.WriteLine($"[TEARDOWN-WARN] Lỗi khi đóng WebDriver: {ex.Message}");
        }
    }

    protected static IWebDriver CreateDriver(TestSettings settings)
    {
        if (!string.Equals(settings.Browser, "Chrome", StringComparison.OrdinalIgnoreCase))
        {
            throw new NotSupportedException(
                $"Trình duyệt '{settings.Browser}' chưa được hỗ trợ. Hãy đặt Browser='Chrome' trong appsettings.json.");
        }

        var options = new ChromeOptions();

        if (settings.Headless)
        {
            options.AddArgument("--headless=new");
        }

        options.AddArgument($"--window-size={settings.WindowSize}");
        options.AddArgument("--no-sandbox");
        options.AddArgument("--disable-dev-shm-usage");
        options.AddArgument("--disable-gpu");
        options.AddArgument("--disable-save-password-bubble");
        options.AddArgument("--disable-features=PasswordLeakDetection");
        options.AddUserProfilePreference("credentials_enable_service", false);
        options.AddUserProfilePreference("profile.password_manager_enabled", false);
        options.AddUserProfilePreference("profile.password_manager_leak_detection", false);

        // Đồng bộ bước khởi tạo ChromeDriver để tránh xung đột port/process khi nhiều fixture chạy song song
        lock (DriverInitLock)
        {
            return new ChromeDriver(options);
        }
    }

    protected string SaveScreenshot(string prefix)
    {
        if (Driver is not ITakesScreenshot takesScreenshot)
        {
            return string.Empty;
        }

        try
        {
            var screenshotsDir = ResolveScreenshotsDirectory();
            Directory.CreateDirectory(screenshotsDir);

            var safeName = string.Concat(prefix.Split(Path.GetInvalidFileNameChars()))
                .Replace(' ', '_')
                .Replace('"', '_');
            var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss_fff");
            var filePath = Path.Combine(screenshotsDir, $"{safeName}_{timestamp}.png");

            var screenshot = takesScreenshot.GetScreenshot();
            screenshot.SaveAsFile(filePath);

            TestContext.AddTestAttachment(filePath, $"Screenshot: {prefix}");
            TestContext.Progress.WriteLine($"[SCREENSHOT] Đã lưu ảnh: {filePath}");
            return filePath;
        }
        catch (Exception ex)
        {
            TestContext.Progress.WriteLine($"[SCREENSHOT-ERROR] Không thể chụp ảnh màn hình: {ex.Message}");
            return string.Empty;
        }
    }

    private static string ResolveScreenshotsDirectory()
    {
        var dir = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (dir != null)
        {
            if (dir.GetFiles("*.csproj").Length > 0)
            {
                return Path.Combine(dir.FullName, "screenshots");
            }
            dir = dir.Parent;
        }

        return Path.Combine(TestContext.CurrentContext.TestDirectory, "screenshots");
    }
}
