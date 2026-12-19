using System.Globalization;
using System.Text.RegularExpressions;
using NUnit.Framework;
using SauceDemo.Exam.De05.Config;
using SauceDemo.Exam.De05.Pages;

namespace SauceDemo.Exam.De05.Tests;

/// <summary>
/// Bộ kiểm thử luồng thanh toán E2E hoàn chỉnh — Checkout Happy Path (Câu 2 & Câu 3).
/// Đã loại bỏ hoàn toàn Thread.Sleep và XPath dài; 100% thao tác qua Page Object Model và dữ liệu JSON.
/// </summary>
[TestFixture]
[Parallelizable(ParallelScope.Fixtures)]
public class LegacyCheckoutE2ETests : BaseTest
{
    public static IEnumerable<TestCaseData> CheckoutCases => CheckoutE2ECase.LoadFromJson();

    [Test]
    [TestCaseSource(nameof(CheckoutCases))]
    public void CompleteOrder_HappyPath_ShouldSucceed(CheckoutE2ECase data)
    {
        ExecuteCheckoutFlow(data, verifyExactTotalMath: false);
    }

    [Test]
    public void CompleteOrder_VerifyPriceCalculation_AndOrderSummary()
    {
        var multiItemCase = new CheckoutE2ECase
        {
            CaseName = "VerifyPriceCalculation_AndOrderSummary",
            Items = new List<string> { "sauce-labs-backpack", "sauce-labs-bike-light" },
            FirstName = "Nguyễn",
            LastName = "Thanh",
            PostalCode = "700000"
        };

        ExecuteCheckoutFlow(multiItemCase, verifyExactTotalMath: true);
    }

    private void ExecuteCheckoutFlow(CheckoutE2ECase data, bool verifyExactTotalMath)
    {
        var loginPage = new LoginPage(Driver, Settings.TimeoutSeconds, Settings.DemoStepDelayMs, Settings.DemoTypeCharDelayMs);
        var inventoryPage = new InventoryPage(Driver, Settings.TimeoutSeconds, Settings.DemoStepDelayMs, Settings.DemoTypeCharDelayMs);
        var cartPage = new CartPage(Driver, Settings.TimeoutSeconds, Settings.DemoStepDelayMs, Settings.DemoTypeCharDelayMs);
        var stepOnePage = new CheckoutStepOnePage(Driver, Settings.TimeoutSeconds, Settings.DemoStepDelayMs, Settings.DemoTypeCharDelayMs);
        var stepTwoPage = new CheckoutStepTwoPage(Driver, Settings.TimeoutSeconds, Settings.DemoStepDelayMs, Settings.DemoTypeCharDelayMs);
        var completePage = new CheckoutCompletePage(Driver, Settings.TimeoutSeconds, Settings.DemoStepDelayMs, Settings.DemoTypeCharDelayMs);

        // 1. Đăng nhập và vào trang Inventory
        loginPage.Open(Settings.BaseUrl);
        loginPage.Login(Settings.StandardUser, Settings.StandardPassword);
        inventoryPage.WaitUntilLoaded();
        Assert.That(inventoryPage.CurrentUrl, Does.Contain("/inventory.html"),
            "Sau khi đăng nhập phải điều hướng tới trang /inventory.html.");

        // 2. Thêm sản phẩm theo dữ liệu JSON
        inventoryPage.AddItemsToCart(data.Items);
        Assert.That(inventoryPage.GetCartBadgeCount(), Is.EqualTo(data.Items.Count),
            "Badge giỏ hàng phải hiển thị đúng số lượng sản phẩm đã thêm.");

        // 3. Mở giỏ hàng -> cart.html
        inventoryPage.OpenCart();
        cartPage.WaitUntilLoaded();
        Assert.Multiple(() =>
        {
            Assert.That(cartPage.CurrentUrl, Does.Contain("cart.html"), "Phải điều hướng tới cart.html.");
            Assert.That(cartPage.GetItemCount(), Is.EqualTo(data.Items.Count), "Số lượng sản phẩm trong giỏ phải khớp dữ liệu đầu vào.");
        });

        // 4. Checkout bước 1 -> checkout-step-one.html
        cartPage.ProceedToCheckout();
        stepOnePage.WaitUntilLoaded();
        Assert.That(stepOnePage.CurrentUrl, Does.Contain("checkout-step-one.html"),
            "Phải điều hướng tới checkout-step-one.html.");
        stepOnePage.SubmitCustomerInfo(data.FirstName, data.LastName, data.PostalCode);

        // 5. Checkout bước 2 -> checkout-step-two.html
        stepTwoPage.WaitUntilLoaded();
        var subtotalText = stepTwoPage.GetSubtotalText();
        var taxText = stepTwoPage.GetTaxText();
        var totalText = stepTwoPage.GetTotalText();

        Assert.Multiple(() =>
        {
            Assert.That(stepTwoPage.CurrentUrl, Does.Contain("checkout-step-two.html"), "Phải điều hướng tới checkout-step-two.html.");
            Assert.That(stepTwoPage.GetItemCount(), Is.EqualTo(data.Items.Count), "Số sản phẩm tại Checkout Overview phải khớp giỏ hàng.");
            Assert.That(subtotalText, Does.StartWith("Item total: $"), "Phải hiển thị Item total hợp lệ.");
            Assert.That(taxText, Does.StartWith("Tax: $"), "Phải hiển thị Tax hợp lệ.");
            Assert.That(totalText, Does.StartWith("Total: $"), "Phải hiển thị Total hợp lệ.");
        });

        if (verifyExactTotalMath)
        {
            var subtotal = ParseDollarAmount(subtotalText);
            var tax = ParseDollarAmount(taxText);
            var total = ParseDollarAmount(totalText);
            Assert.That(total, Is.EqualTo(Math.Round(subtotal + tax, 2)),
                $"Tổng tiền ({total}) phải bằng Item total ({subtotal}) + Tax ({tax}).");
        }

        // 6. Finish -> checkout-complete.html
        stepTwoPage.ClickFinish();
        completePage.WaitUntilLoaded();
        Assert.Multiple(() =>
        {
            Assert.That(completePage.CurrentUrl, Does.Contain("checkout-complete.html"), "Phải điều hướng tới checkout-complete.html.");
            Assert.That(completePage.GetHeaderText(), Is.EqualTo("Thank you for your order!"), "Thông báo hoàn tất đơn hàng phải chính xác.");
            Assert.That(completePage.IsCartBadgeAbsent(), Is.True, "Badge giỏ hàng phải được xóa sạch sau khi Finish.");
        });

        // 7. Back Home -> /inventory.html
        completePage.ClickBackHome();
        inventoryPage.WaitUntilLoaded();
        Assert.Multiple(() =>
        {
            Assert.That(inventoryPage.CurrentUrl, Does.Contain("/inventory.html"), "Sau khi bấm Back Home phải quay về /inventory.html.");
            Assert.That(inventoryPage.IsCartBadgeAbsent(), Is.True, "Giỏ hàng phải trống sau khi quay về /inventory.html.");
        });
    }

    private static decimal ParseDollarAmount(string label)
    {
        var match = Regex.Match(label, @"\$([0-9]+(?:\.[0-9]+)?)");
        if (!match.Success)
        {
            throw new FormatException($"Không tách được giá trị tiền tệ từ chuỗi: '{label}'");
        }

        return decimal.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture);
    }
}
