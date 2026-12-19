using NUnit.Framework;
using SauceDemo.Exam.De05.Pages;
using SauceDemo.Exam.De05.TestData;

namespace SauceDemo.Exam.De05.Tests;

/// <summary>
/// Bộ test E2E Checkout Happy Path đã tái cấu trúc từ LegacyCheckoutE2ETests:
/// - Áp dụng Page Object Model (không gọi By.* trực tiếp trong Test).
/// - Không còn Thread.Sleep; dùng chờ tường minh qua WebDriverWait trong BasePage.
/// - Kiểm thử hướng dữ liệu từ JSON qua [TestCaseSource].
/// - Chạy song song theo class với [Parallelizable(ParallelScope.Fixtures)].
/// </summary>
[TestFixture]
[Parallelizable(ParallelScope.Fixtures)]
public class LegacyCheckoutE2ETests : BaseTest
{
    public static IEnumerable<TestCaseData> CheckoutCases => CheckoutE2ECase.LoadFromJson();

    [TestCaseSource(nameof(CheckoutCases))]
    public void CompleteOrder_HappyPath_ShouldSucceed(CheckoutE2ECase data)
    {
        var loginPage = new LoginPage(Driver, Settings.TimeoutSeconds);
        var inventoryPage = new InventoryPage(Driver, Settings.TimeoutSeconds);
        var cartPage = new CartPage(Driver, Settings.TimeoutSeconds);
        var stepOnePage = new CheckoutStepOnePage(Driver, Settings.TimeoutSeconds);
        var stepTwoPage = new CheckoutStepTwoPage(Driver, Settings.TimeoutSeconds);
        var completePage = new CheckoutCompletePage(Driver, Settings.TimeoutSeconds);

        // 1. Đăng nhập
        TestContext.Progress.WriteLine($"  [STEP 1] Mở {Settings.BaseUrl} và đăng nhập");
        loginPage.Open(Settings.BaseUrl);
        loginPage.Login(Settings.Username, Settings.Password);
        inventoryPage.WaitUntilLoaded();
        Assert.That(inventoryPage.CurrentUrl, Does.Contain("/inventory.html"),
            "Sau khi đăng nhập phải điều hướng tới trang /inventory.html");

        // 2. Thêm sản phẩm theo JSON
        TestContext.Progress.WriteLine($"  [STEP 2] Thêm {data.Items.Count} sản phẩm: {string.Join(", ", data.Items)}");
        inventoryPage.AddItemsToCart(data.Items);
        Assert.That(inventoryPage.GetCartBadgeCount(), Is.EqualTo(data.Items.Count),
            "Badge giỏ hàng phải hiển thị đúng số lượng sản phẩm đã thêm");

        // 3. Mở giỏ hàng -> cart.html
        TestContext.Progress.WriteLine("  [STEP 3] Mở giỏ hàng và kiểm tra URL cart.html");
        inventoryPage.OpenCart();
        cartPage.WaitUntilLoaded();
        Assert.That(cartPage.CurrentUrl, Does.Contain("cart.html"),
            "Phải điều hướng tới cart.html");
        Assert.That(cartPage.GetItemCount(), Is.EqualTo(data.Items.Count),
            "Số lượng sản phẩm trong giỏ phải khớp dữ liệu đầu vào");

        // 4. Checkout bước 1 -> checkout-step-one.html
        TestContext.Progress.WriteLine("  [STEP 4] Chuyển sang checkout-step-one.html và nhập thông tin khách hàng");
        cartPage.ProceedToCheckout();
        stepOnePage.WaitUntilLoaded();
        Assert.That(stepOnePage.CurrentUrl, Does.Contain("checkout-step-one.html"),
            "Phải điều hướng tới checkout-step-one.html");

        stepOnePage.SubmitCustomerInfo(data.FirstName, data.LastName, data.PostalCode);

        // 5. Checkout bước 2 -> checkout-step-two.html
        TestContext.Progress.WriteLine("  [STEP 5] Xác nhận tổng quan đơn hàng tại checkout-step-two.html");
        stepTwoPage.WaitUntilLoaded();
        Assert.That(stepTwoPage.CurrentUrl, Does.Contain("checkout-step-two.html"),
            "Phải điều hướng tới checkout-step-two.html");
        Assert.That(stepTwoPage.GetItemCount(), Is.EqualTo(data.Items.Count),
            "Số sản phẩm tại bước Checkout Overview phải khớp giỏ hàng");
        Assert.That(stepTwoPage.GetSubtotalText(), Does.StartWith("Item total: $"),
            "Phải hiển thị Item total hợp lệ");
        Assert.That(stepTwoPage.GetTotalText(), Does.StartWith("Total: $"),
            "Phải hiển thị Total hợp lệ");

        // 6. Finish -> checkout-complete.html
        TestContext.Progress.WriteLine("  [STEP 6] Bấm Finish và xác minh hoàn tất đơn hàng");
        stepTwoPage.ClickFinish();
        completePage.WaitUntilLoaded();
        Assert.That(completePage.CurrentUrl, Does.Contain("checkout-complete.html"),
            "Phải điều hướng tới checkout-complete.html");
        Assert.That(completePage.GetHeaderText(), Is.EqualTo("Thank you for your order!"),
            "Thông báo hoàn tất đơn hàng phải chính xác");
        Assert.That(completePage.IsCartBadgeAbsent(), Is.True,
            "Badge giỏ hàng phải được xóa sạch sau khi Finish");

        // Chụp ảnh minh chứng cho 1 ca đầu tiên nếu được bật SAVE_PASS_SCREENSHOT=true
        if (string.Equals(Environment.GetEnvironmentVariable("SAVE_PASS_SCREENSHOT"), "true", StringComparison.OrdinalIgnoreCase)
            && data.CaseName == "Order_1Item_VietnameseDiacritics")
        {
            SaveScreenshot("PASS_checkout_complete");
        }

        // 7. Back Home -> /inventory.html
        TestContext.Progress.WriteLine("  [STEP 7] Bấm Back Home quay về /inventory.html");
        completePage.ClickBackHome();
        inventoryPage.WaitUntilLoaded();
        Assert.That(inventoryPage.CurrentUrl, Does.Contain("/inventory.html"),
            "Sau khi bấm Back Home phải quay về /inventory.html");
        Assert.That(inventoryPage.IsCartBadgeAbsent(), Is.True,
            "Giỏ hàng phải trống sau khi quay về /inventory.html");
    }
}
