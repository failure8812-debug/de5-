using OpenQA.Selenium;

namespace SauceDemo.Exam.De05.Pages;

/// <summary>
/// Page Object cho trang hoàn tất thanh toán (/checkout-complete.html).
/// </summary>
public class CheckoutCompletePage : BasePage
{
    private readonly By _completeHeader = By.CssSelector("[data-test='complete-header']");
    private readonly By _completeText = By.CssSelector("[data-test='complete-text']");
    private readonly By _backHomeButton = By.CssSelector("[data-test='back-to-products']");
    private readonly By _shoppingCartBadge = By.CssSelector("[data-test='shopping-cart-badge']");

    public CheckoutCompletePage(IWebDriver driver, int timeoutSeconds = 10) : base(driver, timeoutSeconds) { }

    public void WaitUntilLoaded()
    {
        WaitUrlContains("checkout-complete.html");
        WaitVisible(_completeHeader);
    }

    public string GetHeaderText() => GetText(_completeHeader);

    public string GetDescriptionText() => GetText(_completeText);

    public bool IsCartBadgeAbsent() => WaitInvisible(_shoppingCartBadge);

    public void ClickBackHome() => Click(_backHomeButton);
}
