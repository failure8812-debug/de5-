using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace SauceDemo.Exam.De05.Pages;

/// <summary>
/// Lớp cơ sở cho Page Object Model (Câu 1):
/// - Chứa các hàm chờ tường minh (WebDriverWait), KHÔNG dùng Thread.Sleep.
/// - Hỗ trợ chế độ chạy chậm khi demo qua Task.Delay (StepDelayMs, TypeCharDelayMs).
/// </summary>
public abstract class BasePage
{
    protected readonly IWebDriver Driver;
    protected readonly WebDriverWait Wait;
    protected readonly int TimeoutSeconds;
    protected readonly int StepDelayMs;
    protected readonly int TypeCharDelayMs;

    protected BasePage(
        IWebDriver driver,
        int timeoutSeconds = 10,
        int stepDelayMs = 0,
        int typeCharDelayMs = 0)
    {
        Driver = driver;
        TimeoutSeconds = timeoutSeconds;
        StepDelayMs = Math.Max(0, stepDelayMs);
        TypeCharDelayMs = Math.Max(0, typeCharDelayMs);
        Wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutSeconds));
        Wait.IgnoreExceptionTypes(
            typeof(NoSuchElementException),
            typeof(StaleElementReferenceException));
    }

    public string CurrentUrl => Driver.Url;

    protected void DemoPause(int? customMs = null)
    {
        var delay = customMs ?? StepDelayMs;
        if (delay > 0)
        {
            Task.Delay(delay).GetAwaiter().GetResult();
        }
    }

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

    public bool WaitUrlContains(string fragment)
    {
        return Wait.Until(d =>
            d.Url.Contains(fragment, StringComparison.OrdinalIgnoreCase));
    }

    protected IReadOnlyCollection<IWebElement> WaitCountEquals(By locator, int expectedCount)
    {
        return Wait.Until(d =>
        {
            var elements = d.FindElements(locator);
            return elements.Count == expectedCount ? elements : null!;
        });
    }

    protected void Click(By locator)
    {
        Wait.Until(d =>
        {
            try
            {
                var el = d.FindElement(locator);
                if (!el.Displayed || !el.Enabled)
                {
                    return false;
                }

                el.Click();
                return true;
            }
            catch (ElementClickInterceptedException)
            {
                return false;
            }
            catch (ElementNotInteractableException)
            {
                return false;
            }
            catch (StaleElementReferenceException)
            {
                return false;
            }
        });

        DemoPause();
    }

    protected void Type(By locator, string text)
    {
        var el = WaitVisible(locator);
        el.Clear();

        if (TypeCharDelayMs > 0)
        {
            foreach (var ch in text)
            {
                el.SendKeys(ch.ToString());
                DemoPause(TypeCharDelayMs);
            }
        }
        else
        {
            el.SendKeys(text);
        }

        DemoPause();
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
        try
        {
            var elements = Driver.FindElements(locator);
            return elements.Count > 0 && elements.Any(e => e.Displayed);
        }
        catch (StaleElementReferenceException)
        {
            return false;
        }
    }

    protected void SelectByValue(By locator, string value)
    {
        var select = new SelectElement(WaitVisible(locator));
        select.SelectByValue(value);
        DemoPause();
    }

    protected void ScrollIntoView(IWebElement element)
    {
        ((IJavaScriptExecutor)Driver)
            .ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", element);
    }
}
