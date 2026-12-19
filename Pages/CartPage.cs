using OpenQA.Selenium;

namespace SauceDemo.Exam.De05.Pages;

/// <summary>
/// Page Object cho trang giỏ hàng (/cart.html).
/// </summary>
public class CartPage : BasePage
{
    private readonly By _cartItems = By.CssSelector("[data-test='inventory-item']");
    private readonly By _itemNames = By.CssSelector("[data-test='inventory-item-name']");
    private readonly By _checkoutButton = By.CssSelector("[data-test='checkout']");
    private readonly By _continueShoppingButton = By.CssSelector("[data-test='continue-shopping']");

    public CartPage(IWebDriver driver, int timeoutSeconds = 10, int stepDelayMs = 0, int typeCharDelayMs = 0)
        : base(driver, timeoutSeconds, stepDelayMs, typeCharDelayMs) { }

    public void WaitUntilLoaded()
    {
        WaitUrlContains("cart.html");
        WaitVisible(_checkoutButton);
    }

    public int GetItemCount() => Driver.FindElements(_cartItems).Count;

    public IReadOnlyList<string> GetItemNames() => GetTexts(_itemNames);

    public void ProceedToCheckout() => Click(_checkoutButton);

    public void ContinueShopping() => Click(_continueShoppingButton);
}
