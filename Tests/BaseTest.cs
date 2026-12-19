using System.Diagnostics;
using System.Text.RegularExpressions;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using SauceDemo.Exam.De05.Config;

namespace SauceDemo.Exam.De05.Tests;

/// <summary>
/// Lớp cơ sở cho mọi Test Fixture (Câu 3 & Câu 4).
/// - Khởi tạo ChromeDriver theo cấu hình từ appsettings.json (Browser, Headless, WindowSize).
/// - Chạy ở chế độ ẩn danh và tắt popup cảnh báo rò rỉ mật khẩu của Chrome.
/// - Ghi log bắt đầu/kết thúc từng test bằng TestContext.Progress.WriteLine.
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
        Driver.Manage().Timeouts().PageLoad = TimeSpan.FromSeconds(Math.Max(Settings.TimeoutSeconds * 3, 30));
        _stopwatch = Stopwatch.StartNew();

        TestContext.Progress.WriteLine(
            $"[START] {TestContext.CurrentContext.Test.ClassName}.{TestContext.CurrentContext.Test.Name} | Headless={Settings.Headless}");
    }

    [TearDown]
    public void BaseTearDown()
    {
        _stopwatch?.Stop();
        var testName = TestContext.CurrentContext.Test.Name;
        var outcome = TestContext.CurrentContext.Result.Outcome.Status;
        var elapsedMs = _stopwatch?.ElapsedMilliseconds ?? 0;

        try
        {
            if (outcome == TestStatus.Failed)
            {
                SaveScreenshot($"FAIL_{testName}");
            }
        }
        finally
        {
            TestContext.Progress.WriteLine(
                $"[END]   {TestContext.CurrentContext.Test.ClassName}.{testName} | Status={outcome} | Elapsed={elapsedMs}ms");

            try
            {
                Driver?.Quit();
                Driver?.Dispose();
            }
            catch (Exception ex)
            {
                TestContext.Progress.WriteLine($"[WARN]  Could not dispose driver for {testName}: {ex.Message}");
            }
        }
    }

    protected static IWebDriver CreateDriver(TestSettings settings)
    {
        if (!string.Equals(settings.Browser, "Chrome", StringComparison.OrdinalIgnoreCase))
        {
            throw new NotSupportedException(
                $"Trình duyệt '{settings.Browser}' chưa được hỗ trợ. Vui lòng cấu hình Browser = Chrome trong appsettings.json.");
        }

        var options = new ChromeOptions();
        if (settings.Headless)
        {
            options.AddArgument("--headless=new");
        }

        options.AddArgument($"--window-size={settings.WindowSize}");
        options.AddArgument("--incognito");
        options.AddArgument("--disable-features=PasswordLeakDetection");
        options.AddArgument("--disable-save-password-bubble");
        options.AddArgument("--disable-notifications");
        options.AddArgument("--no-sandbox");
        options.AddArgument("--disable-dev-shm-usage");
        options.AddArgument("--disable-gpu");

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
        if (Driver is not ITakesScreenshot screenshotDriver)
        {
            TestContext.Progress.WriteLine($"[WARN]  Driver does not support screenshots for {prefix}");
            return string.Empty;
        }

        try
        {
            var screenshotsDir = ResolveScreenshotsDirectory();
            Directory.CreateDirectory(screenshotsDir);

            var safeName = Regex.Replace(prefix, @"[^a-zA-Z0-9_\-]", "_");
            var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss_fff");
            var fileName = $"{safeName}_{timestamp}.png";
            var filePath = Path.Combine(screenshotsDir, fileName);

            screenshotDriver.GetScreenshot().SaveAsFile(filePath);
            TestContext.AddTestAttachment(filePath, $"Screenshot: {prefix}");
            TestContext.Progress.WriteLine($"[SHOT]  Saved failure/evidence screenshot: {filePath}");
            return filePath;
        }
        catch (Exception ex)
        {
            TestContext.Progress.WriteLine($"[WARN]  Could not capture screenshot for {prefix}: {ex.Message}");
            return string.Empty;
        }
    }

    private static string ResolveScreenshotsDirectory()
    {
        var dir = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (dir != null)
        {
            if (File.Exists(Path.Combine(dir.FullName, "SauceDemo.Exam.De05.csproj")))
            {
                return Path.Combine(dir.FullName, "screenshots");
            }
            dir = dir.Parent;
        }

        return Path.Combine(TestContext.CurrentContext.TestDirectory, "screenshots");
    }
}
