# BÁO CÁO THẨM ĐỊNH AI (Câu 5 / Y7) — ĐỀ 05: Kiểm thử Luồng Thanh toán E2E Hoàn chỉnh (Checkout Happy Path)

- **Nhóm:** Nhóm 4 thành viên (`DE-05`)
- **Thành viên phụ trách chính:** *(Chưa điền)*
- **Nguyên tắc:** *AI soạn, người duyệt — mọi locator và assertion đều phải đối chiếu trực tiếp trên trang thật `https://www.saucedemo.com/`.*

---

## 1. Prompt đã sử dụng để sinh bộ Test Case
> *(Prompt nguyên văn đã dùng để yêu cầu AI sinh bộ test case cho tính năng Checkout E2E Happy Path trên SauceDemo)*

```text
Bạn là QA Automation Engineer. Hãy đề xuất 8 test case (gồm positive, boundary
và edge case) để kiểm thử tính năng "Luồng Thanh toán E2E Hoàn chỉnh (Checkout
Happy Path)" trên https://www.saucedemo.com/.

Yêu cầu đầu ra:
1. Định dạng bảng gồm: STT, Tên test case, Các bước thực hiện, Kết quả mong đợi.
2. Tập trung vào: đăng nhập -> thêm 1/2/3 sản phẩm -> cart.html ->
   checkout-step-one.html -> checkout-step-two.html -> checkout-complete.html ->
   xác minh thông báo hoàn tất, xóa sạch badge giỏ hàng -> bấm "Back Home" về
   /inventory.html.
3. Dữ liệu khách hàng đa dạng: tiếng Việt có dấu, ký tự gạch ngang, mã bưu điện
   ngắn/dài. Không bịa tính năng không tồn tại trên SauceDemo.
```

---

## 2. Bảng chọn lọc Test Case (GIỮ / BỎ / SỬA)
> *(Thẩm định 8 test case AI đề xuất — ghi rõ lý do loại/sửa **5 test case**, vượt yêu cầu tối thiểu ≥ 3)*

| STT | Tên Test Case AI đề xuất | Quyết định (GIỮ / BỎ / SỬA) | Lý do thẩm định |
|-----|--------------------------|-----------------------------|----------------|
| 1 | E2E Checkout 1 sản phẩm (`sauce-labs-backpack`) với tên tiếng Việt có dấu (`Nguyễn Văn`, `Minh`, `700000`) | **GIỮ** | Đúng nghiệp vụ cốt lõi Đề 05; kiểm chứng Unicode tiếng Việt có dấu xuyên suốt form checkout. |
| 2 | E2E Checkout 2 sản phẩm (`sauce-labs-backpack`, `sauce-labs-onesie`) với mã bưu điện mặc định `90210` | **SỬA** | Dữ liệu mã bưu điện mặc định chưa kiểm tra biên ngắn; sửa thành `1001` để bao phủ mã bưu điện ngắn. |
| 3 | E2E Checkout 3 sản phẩm có tên và mã bưu điện chứa dấu gạch ngang (`Jean-Luc`, `Picard-Smith`, `75008-0042`) | **GIỮ** | Xác minh thêm nhiều sản phẩm (badge = 3) và ký tự gạch ngang hợp lệ ở cả họ tên lẫn postal code. |
| 4 | E2E Checkout áp dụng mã giảm giá `SAVE20` tại bước `checkout-step-two.html` | **BỎ** | Tính năng bịa — trên trang thật `saucedemo.com` không có ô nhập mã giảm giá ở bước Checkout Overview. |
| 5 | E2E Checkout chọn phương thức thanh toán Visa / MasterCard và nhập số thẻ 16 số | **BỎ** | Tính năng bịa — hệ thống demo luôn hiển thị `SauceCard #31337` cố định, không có form chọn/nhập thẻ. |
| 6 | E2E Checkout xác minh thông điệp `"Order placed successfully!"` và email xác nhận gửi về hộp thư | **SỬA** | Sai thông điệp thực tế (đúng là `"Thank you for your order!"`) và trang demo không có tính năng gửi email xác nhận thật. |
| 7 | E2E Checkout 2 sản phẩm với tên tiếng Việt đầy đủ dấu (`Trần Thị`, `Hương`, `10000`) và nút `"Return to Store"` | **SỬA** | Tên nút bịa `"Return to Store"` — trên DOM thật là `<button data-test="back-to-products">Back Home</button>`. Đã sửa lại tên bước và locator chuẩn. |
| 8 | E2E Checkout 3 sản phẩm gồm `test.allthethings()-t-shirt-(red)` với mã bưu điện 1 ký tự (`5`) | **GIỮ** | Bao phủ slug chứa dấu chấm/ngoặc đơn và kiểm tra biên mã bưu điện cực ngắn. |

---

## 3. Biên bản Bắt lỗi AI (Đối chiếu `Tests/AI_Generated_Draft.cs`)
> *(Đã thẩm định trực tiếp trên trang thật `https://www.saucedemo.com/` và sửa thành code chuẩn trong `Tests/AI_Generated_Draft.cs`)*

| STT | Loại lỗi | Đoạn code AI viết sai | Thực tế trên `saucedemo.com` & Cách phát hiện | Cách nhóm đã sửa |
|-----|----------|-----------------------|-----------------------------------------------|------------------|
| 1 | Bịa locator không tồn tại | `driver.FindElement(By.Id("finish-btn")).Click();` | Kiểm tra trực tiếp DOM ở `/checkout-step-two.html`: phần tử `#finish-btn` **không tồn tại** (`count = 0`), chạy sẽ ném `NoSuchElementException`. Locator thật là `id="finish"` / `[data-test="finish"]`. | Khai báo `private readonly By _finishButton = By.CssSelector("[data-test='finish']");` trong `Pages/CheckoutStepTwoPage.cs` và gọi `stepTwoPage.ClickFinish()`. |
| 2 | `Thread.Sleep` (chờ cứng) | `Thread.Sleep(2000);` | Chờ cứng gây chậm, dễ flaky khi mạng/CI tải chậm và vi phạm **điều kiện liệt** của đề (< 50 điểm). | Xóa bỏ hoàn toàn, thay bằng `WebDriverWait` (`WaitVisible`, `WaitClickable`, `WaitInvisible`, `WaitUrlContains`) trong `Pages/BasePage.cs`. |
| 3 | Assert sai thông điệp nghiệp vụ | `Assert.That(header, Is.EqualTo("Order placed successfully!"));` | Đối chiếu trực tiếp trên `/checkout-complete.html`: thẻ `[data-test="complete-header"]` hiển thị chính xác chuỗi `"Thank you for your order!"`, **không phải** `"Order placed successfully!"`. | Sửa assertion thành `Assert.That(completePage.GetHeaderText(), Is.EqualTo("Thank you for your order!"));` và kiểm tra thêm URL + badge giỏ hàng xóa sạch + nút `Back Home`. |
| 4 | Thiếu kiến trúc POM & cấu trúc NUnit | Class không kế thừa `BaseTest`, thiếu `[TestFixture]` / `[Test]`, nhận tham số tự do `IWebDriver driver`, gọi trực tiếp `driver.FindElement(...)` | NUnit không thể discover/chạy test method thiếu `[Test]`, không có `[TearDown]` tự chụp ảnh lỗi, và phá vỡ nguyên tắc tách biệt Page Object Model. | Cho `AI_Generated_CheckoutE2ETests` kế thừa `BaseTest`, gắn `[TestFixture]`, `[Parallelizable(ParallelScope.Fixtures)]`, `[Test]`; thao tác hoàn toàn qua các lớp Page (`0` `By.*` trong `Tests/`). |

---

## 4. Checklist thẩm định 6 điểm cho Code AI sinh ra
- [x] 1. Không còn `Thread.Sleep` trong toàn bộ dự án.
- [x] 2. Mọi locator đều đã kiểm chứng tồn tại trên trang thật `saucedemo.com` (ưu tiên `data-test`).
- [x] 3. Đúng chuẩn Page Object Model (locator để `private` trong Page, Test không gọi trực tiếp `By.*`).
- [x] 4. Assertion kiểm tra đúng nghiệp vụ thực tế (URL đủ 4 bước, `"Thank you for your order!"`, xóa sạch badge giỏ hàng, `Back Home` về `/inventory.html`).
- [x] 5. Không hardcode URL/credentials/dữ liệu test (đã đọc từ `appsettings.json` qua `TestSettings.Load()`, hỗ trợ override biến môi trường và dữ liệu JSON).
- [x] 6. Build thành công (`0 Warning, 0 Error`), chạy ổn định 3 lần liên tiếp xanh ở local Headless & đồng bộ cấu hình CI GitHub Actions.
