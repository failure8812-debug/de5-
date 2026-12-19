using NUnit.Framework;
using SauceDemo.Exam.De05.Pages;

namespace SauceDemo.Exam.De05.Tests;

/// <summary>
/// Phiên bản đã thẩm định và sửa lại từ AI_Generated_Draft (Câu 5).
/// Các lỗi AI đã được phát hiện trên trang thật https://www.saucedemo.com/ và ghi nhận trong AI_Audit_Report.md:
/// 1. Locator bịa #finish-btn -> sửa bằng CheckoutStepTwoPage ([data-test='finish'] / #finish).
/// 2. Chờ cứng Thread.Sleep(2000) -> thay bằng WebDriverWait qua BasePage.
/// 3. Assert sai "Order placed successfully!" -> sửa thành "Thank you for your order!".
/// 4. Thiếu kiến trúc POM, BaseTest và attribute NUnit ([TestFixture], [Test], [Parallelizable]).
/// </summary>
[TestFixture]
[Parallelizable(ParallelScope.Fixtures)]
public class AI_Generated_CheckoutE2ETests : BaseTest
{
    [Test]
    public void FinishOrder_ShouldShowThankYouMessage_AndClearCart()
    {
        var loginPage = new LoginPage(Driver, Settings.TimeoutSeconds, Settings.DemoStepDelayMs, Settings.DemoTypeCharDelayMs);
        var inventoryPage = new InventoryPage(Driver, Settings.TimeoutSeconds, Settings.DemoStepDelayMs, Settings.DemoTypeCharDelayMs);
        var cartPage = new CartPage(Driver, Settings.TimeoutSeconds, Settings.DemoStepDelayMs, Settings.DemoTypeCharDelayMs);
        var stepOnePage = new CheckoutStepOnePage(Driver, Settings.TimeoutSeconds, Settings.DemoStepDelayMs, Settings.DemoTypeCharDelayMs);
        var stepTwoPage = new CheckoutStepTwoPage(Driver, Settings.TimeoutSeconds, Settings.DemoStepDelayMs, Settings.DemoTypeCharDelayMs);
        var completePage = new CheckoutCompletePage(Driver, Settings.TimeoutSeconds, Settings.DemoStepDelayMs, Settings.DemoTypeCharDelayMs);

        loginPage.Open(Settings.BaseUrl);
        loginPage.Login(Settings.StandardUser, Settings.StandardPassword);
        inventoryPage.WaitUntilLoaded();

        inventoryPage.AddItemToCart("sauce-labs-backpack");
        Assert.That(inventoryPage.GetCartBadgeCount(), Is.EqualTo(1),
            "Badge giỏ hàng phải là 1 sau khi thêm 1 sản phẩm.");

        inventoryPage.OpenCart();
        cartPage.WaitUntilLoaded();
        cartPage.ProceedToCheckout();

        stepOnePage.WaitUntilLoaded();
        stepOnePage.SubmitCustomerInfo("Minh", "Nguyen", "700000");

        stepTwoPage.WaitUntilLoaded();
        stepTwoPage.ClickFinish();

        completePage.WaitUntilLoaded();
        Assert.Multiple(() =>
        {
            Assert.That(completePage.CurrentUrl, Does.Contain("checkout-complete.html"),
                "URL phải chứa checkout-complete.html.");
            Assert.That(completePage.GetHeaderText(), Is.EqualTo("Thank you for your order!"),
                "Thông điệp hoàn tất phải đúng theo giao diện thật của saucedemo.com.");
            Assert.That(completePage.IsCartBadgeAbsent(), Is.True,
                "Badge giỏ hàng phải biến mất sau khi Finish.");
        });

        completePage.ClickBackHome();
        inventoryPage.WaitUntilLoaded();
        Assert.That(inventoryPage.CurrentUrl, Does.Contain("/inventory.html"),
            "Nút Back Home phải đưa người dùng quay về /inventory.html.");
    }
}
