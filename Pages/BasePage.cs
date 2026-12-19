using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace SauceDemo.Exam.De05.Pages;

/// <summary>
/// Lớp cơ sở cho Page Object Model (Câu 1).
/// Cung cấp các hàm thao tác và chờ tường minh (WebDriverWait) dùng chung
/// để không sử dụng Thread.Sleep trong toàn bộ dự án.
/// </summary>
public abstract class BasePage
{
    protected readonly IWebDriver Driver;
    protected readonly WebDriverWait Wait;

    protected BasePage(IWebDriver driver, int timeoutSeconds = 10)
    {
        Driver = driver;
        Wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutSeconds));
        Wait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException));
    }

    public string CurrentUrl => Driver.Url;

    protected IWebElement WaitVisible(By locator)
    {
        return Wait.Until(d =>
        {
            var el = d.FindElement(locator);
            return el.Displayed ? el : null!;
        });
    }

    protected IWebElement WaitClickable(By locator)
    {
        return Wait.Until(d =>
        {
            var el = d.FindElement(locator);
            return (el.Displayed && el.Enabled) ? el : null!;
        });
    }

    protected bool WaitInvisible(By locator)
    {
        return Wait.Until(d =>
        {
            var elements = d.FindElements(locator);
            return elements.Count == 0 || elements.All(e => !e.Displayed);
        });
    }

    public bool WaitUrlContains(string urlFragment)
    {
        return Wait.Until(d =>
            d.Url.Contains(urlFragment, StringComparison.OrdinalIgnoreCase));
    }

    protected IReadOnlyCollection<IWebElement> WaitCountEquals(By locator, int expectedCount)
    {
        return Wait.Until(d =>
        {
            var elements = d.FindElements(locator);
            return elements.Count == expectedCount ? elements : null!;
        });
    }

    protected void Click(By locator) => WaitClickable(locator).Click();

    protected void Type(By locator, string text)
    {
        var el = WaitVisible(locator);
        el.Clear();
        el.SendKeys(text);
    }

    protected string GetText(By locator) => WaitVisible(locator).Text.Trim();

    protected IReadOnlyList<string> GetTexts(By locator)
    {
        return Driver.FindElements(locator)
            .Select(e => e.Text.Trim())
            .ToList();
    }

    protected bool IsElementDisplayed(By locator)
    {
        var elements = Driver.FindElements(locator);
        return elements.Count > 0 && elements.Any(e => e.Displayed);
    }

    protected void SelectByValue(By locator, string value)
    {
        var select = new SelectElement(WaitVisible(locator));
        select.SelectByValue(value);
    }
}
