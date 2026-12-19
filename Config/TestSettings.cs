using Microsoft.Extensions.Configuration;
using NUnit.Framework;

namespace SauceDemo.Exam.De05.Config;

public class TestSettings
{
    public string BaseUrl { get; set; } = "https://www.saucedemo.com/";
    public string Browser { get; set; } = "Chrome";
    public bool Headless { get; set; } = false;
    public int TimeoutSeconds { get; set; } = 10;
    public string WindowSize { get; set; } = "1920,1080";
    public string Username { get; set; } = "standard_user";
    public string Password { get; set; } = "secret_sauce";
    public bool IncludeFailDemo { get; set; } = false;

    public static TestSettings Load()
    {
        var config = new ConfigurationBuilder()
            .SetBasePath(TestContext.CurrentContext.TestDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
            .Build();

        var settings = new TestSettings();
        config.Bind(settings);

        // Hỗ trợ override trên CI (GitHub Actions) qua biến môi trường
        var envHeadless = Environment.GetEnvironmentVariable("HEADLESS");
        if (bool.TryParse(envHeadless, out var isHeadless))
        {
            settings.Headless = isHeadless;
        }

        var envIncludeFailDemo = Environment.GetEnvironmentVariable("INCLUDE_FAIL_DEMO");
        if (bool.TryParse(envIncludeFailDemo, out var includeFailDemo))
        {
            settings.IncludeFailDemo = includeFailDemo;
        }

        var envBrowser = Environment.GetEnvironmentVariable("BROWSER");
        if (!string.IsNullOrWhiteSpace(envBrowser))
        {
            settings.Browser = envBrowser;
        }

        var envBaseUrl = Environment.GetEnvironmentVariable("BASE_URL");
        if (!string.IsNullOrWhiteSpace(envBaseUrl))
        {
            settings.BaseUrl = envBaseUrl;
        }

        var envUsername = Environment.GetEnvironmentVariable("SAUCE_USERNAME");
        if (!string.IsNullOrWhiteSpace(envUsername))
        {
            settings.Username = envUsername;
        }

        var envPassword = Environment.GetEnvironmentVariable("SAUCE_PASSWORD");
        if (!string.IsNullOrWhiteSpace(envPassword))
        {
            settings.Password = envPassword;
        }

        return settings;
    }
}
