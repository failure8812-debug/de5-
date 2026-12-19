using OpenQA.Selenium;

namespace SauceDemo.Exam.De05.Pages;

/// <summary>
/// Page Object cho bước 2 thanh toán — xác nhận tổng quan đơn hàng (/checkout-step-two.html).
/// </summary>
public class CheckoutStepTwoPage : BasePage
{
    private readonly By _cartItems = By.CssSelector("[data-test='inventory-item']");
    private readonly By _subtotalLabel = By.CssSelector("[data-test='subtotal-label']");
    private readonly By _taxLabel = By.CssSelector("[data-test='tax-label']");
    private readonly By _totalLabel = By.CssSelector("[data-test='total-label']");
    private readonly By _finishButton = By.CssSelector("[data-test='finish']");

    public CheckoutStepTwoPage(IWebDriver driver, int timeoutSeconds = 10, int stepDelayMs = 0, int typeCharDelayMs = 0)
        : base(driver, timeoutSeconds, stepDelayMs, typeCharDelayMs) { }

    public void WaitUntilLoaded()
    {
        WaitUrlContains("checkout-step-two.html");
        WaitVisible(_finishButton);
    }

    public int GetItemCount() => Driver.FindElements(_cartItems).Count;

    public string GetSubtotalText() => GetText(_subtotalLabel);

    public string GetTaxText() => GetText(_taxLabel);

    public string GetTotalText() => GetText(_totalLabel);

    public void ClickFinish() => Click(_finishButton);
}
