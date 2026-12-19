using OpenQA.Selenium;

namespace SauceDemo.Exam.De05.Pages;

/// <summary>
/// Page Object cho trang danh sách sản phẩm (/inventory.html).
/// </summary>
public class InventoryPage : BasePage
{
    private readonly By _pageTitle = By.CssSelector("[data-test='title']");
    private readonly By _shoppingCartLink = By.CssSelector("[data-test='shopping-cart-link']");
    private readonly By _shoppingCartBadge = By.CssSelector("[data-test='shopping-cart-badge']");

    private static By AddToCartButton(string itemSlug) =>
        By.CssSelector($"[data-test='add-to-cart-{itemSlug}']");

    private static By RemoveButton(string itemSlug) =>
        By.CssSelector($"[data-test='remove-{itemSlug}']");

    public InventoryPage(IWebDriver driver, int timeoutSeconds = 10, int stepDelayMs = 0, int typeCharDelayMs = 0)
        : base(driver, timeoutSeconds, stepDelayMs, typeCharDelayMs) { }

    public void WaitUntilLoaded()
    {
        WaitUrlContains("/inventory.html");
        WaitVisible(_pageTitle);
    }

    public void AddItemToCart(string itemSlug)
    {
        Click(AddToCartButton(itemSlug));
        WaitVisible(RemoveButton(itemSlug));
    }

    public void AddItemsToCart(IEnumerable<string> itemSlugs)
    {
        foreach (var slug in itemSlugs)
        {
            AddItemToCart(slug);
        }
    }

    public int GetCartBadgeCount()
    {
        if (!IsElementDisplayed(_shoppingCartBadge))
        {
            return 0;
        }

        var rawText = GetText(_shoppingCartBadge);
        return int.TryParse(rawText, out var count) ? count : 0;
    }

    public bool IsCartBadgeAbsent() => WaitInvisible(_shoppingCartBadge);

    public void OpenCart() => Click(_shoppingCartLink);
}
