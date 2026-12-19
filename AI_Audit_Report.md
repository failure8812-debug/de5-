# BÁO CÁO THẨM ĐỊNH AI (CÂU 5) — ĐỀ 05: Kiểm thử Luồng Thanh toán E2E Hoàn chỉnh (Checkout Happy Path)

- **Dự án:** `SauceDemo.Exam.De05`
- **Repository:** `https://github.com/failure8812-debug/de5-`
- **Thành viên phụ trách chính (M4):** *(Điền tên thành viên phụ trách)*
- **Nguyên tắc:** *AI soạn, người duyệt — mọi locator và assertion đều phải đối chiếu trực tiếp trên trang thật `https://www.saucedemo.com/`.*

---

## 1. Prompt đã sử dụng để sinh bộ Test Case

```text
Bạn là QA Automation Engineer chuyên về Selenium WebDriver 4 + NUnit 4 (.NET 8).
Hãy đề xuất bộ test case E2E cho luồng thanh toán hoàn chỉnh (Checkout Happy Path) trên trang web https://www.saucedemo.com/.
Yêu cầu:
- Bao phủ luồng từ đăng nhập -> thêm sản phẩm -> giỏ hàng -> checkout step one -> checkout step two -> checkout complete -> quay về inventory.
- Bao gồm cả kiểm thử hướng dữ liệu với tổ hợp 1, 2, 3 sản phẩm và thông tin khách hàng đa dạng (tiếng Việt có dấu, ký tự gạch ngang, mã bưu điện ngắn/dài).
- Trả về bảng gồm: Tên Test Case, Dữ liệu đầu vào, Các bước chính và Kết quả mong đợi.
```

---

## 2. Bảng chọn lọc Test Case (GIỮ / BỎ / SỬA)

| STT | Tên Test Case AI đề xuất | Quyết định | Lý do thẩm định |
|-----|---------------------------|------------|-----------------|
| 1 | E2E Checkout 1 sản phẩm (`sauce-labs-backpack`) với khách hàng Việt Nam (`Nguyễn Văn`, `Minh`, `700000`) | **GIỮ** | Đúng nghiệp vụ cốt lõi Happy Path, kiểm tra cả ký tự Unicode tiếng Việt có dấu trên form checkout. |
| 2 | E2E Checkout 2 sản phẩm (`sauce-labs-backpack`, `sauce-labs-onesie`) với mã bưu điện ngắn (`1001`) | **SỬA** | AI đề xuất mã bưu điện chỉ kiểm tra giá trị mặc định `90210`; đã sửa sang `1001` để kiểm chứng biên mã bưu điện ngắn. |
| 3 | E2E Checkout 3 sản phẩm có tên chứa dấu gạch ngang (`Jean-Luc`, `Picard-Smith`, `75008-0042`) | **GIỮ** | Kiểm tra thêm nhiều sản phẩm (badge = 3) và ký tự gạch ngang ở cả họ tên lẫn mã bưu điện. |
| 4 | E2E Checkout áp dụng mã giảm giá `SAVE20` tại bước `checkout-step-two.html` | **BỎ** | Tính năng bịa: trên trang thật `saucedemo.com` không có ô nhập mã giảm giá ở bước Checkout Overview. |
| 5 | E2E Checkout chọn phương thức thanh toán Visa / MasterCard và nhập số thẻ 16 số | **BỎ** | Tính năng bịa: `saucedemo.com` luôn hiển thị thông tin thanh toán cố định (`SauceCard #31337`), không có form nhập thẻ. |
| 6 | E2E Checkout xác minh thông điệp `"Order placed successfully!"` và email xác nhận gửi về hộp thư | **SỬA** | Thông điệp sai (thực tế là `"Thank you for your order!"`) và hệ thống demo không có chức năng gửi email xác nhận thật. |
| 7 | E2E Checkout 3 sản phẩm gồm `test.allthethings()-t-shirt-(red)` với mã bưu điện 1 ký tự (`5`) | **GIỮ** | Bao phủ slug đặc biệt có dấu chấm/ngoặc đơn trong `data-test` và biên mã bưu điện rất ngắn. |

---

## 3. Biên bản Bắt lỗi AI (đối chiếu `Tests/AI_Generated_Draft.cs` trên trang thật `saucedemo.com`)

| STT | Loại lỗi | Đoạn code AI viết sai | Giải thích vì sao sai & Cách phát hiện trên trang thật | Cách nhóm đã sửa |
|-----|----------|-----------------------|--------------------------------------------------------|------------------|
| 1 | **Locator bịa** | `driver.FindElement(By.Id("finish-btn")).Click();` | Kiểm tra trực tiếp trên `https://www.saucedemo.com/checkout-step-two.html`: phần tử `#finish-btn` **không tồn tại** (`count = 0`), nếu chạy sẽ ném `NoSuchElementException`. Locator thật là `id="finish"` / `[data-test="finish"]`. | Đưa locator chuẩn `private readonly By _finishButton = By.CssSelector("[data-test='finish']");` vào `Pages/CheckoutStepTwoPage.cs` và gọi `stepTwoPage.ClickFinish()`. |
| 2 | **Chờ cứng bằng `Thread.Sleep`** | `Thread.Sleep(2000);` | Chờ cứng gây chậm test và dễ flaky khi mạng/máy chạy CI tải chậm hơn 2 giây; vi phạm yêu cầu dùng chờ tường minh của đề bài. | Xóa toàn bộ `Thread.Sleep`, thay bằng `WebDriverWait` trong `Pages/BasePage.cs` (`WaitVisible`, `WaitClickable`, `WaitInvisible`, `WaitUrlContains`). |
| 3 | **Assert sai nghiệp vụ** | `Assert.That(header, Is.EqualTo("Order placed successfully!"));` | Đối chiếu thực tế trên `https://www.saucedemo.com/checkout-complete.html`: thẻ `[data-test="complete-header"]` hiển thị chính xác chuỗi `"Thank you for your order!"`, không phải `"Order placed successfully!"`. | Sửa assertion thành `Assert.That(completePage.GetHeaderText(), Is.EqualTo("Thank you for your order!"));` và bổ sung kiểm tra URL + badge giỏ hàng biến mất + quay về `/inventory.html`. |
| 4 | **Thiếu kiến trúc POM & cấu trúc NUnit** | Class không kế thừa `BaseTest`, không có `[TestFixture]` / `[Test]`, gọi trực tiếp `driver.FindElement(...)` | NUnit không phát hiện được phương thức để chạy, không có `[TearDown]` chụp ảnh lỗi, và phá vỡ nguyên tắc tách biệt Page Object Model. | Chuyển `AI_Generated_CheckoutE2ETests` kế thừa `BaseTest`, gắn `[TestFixture]` + `[Parallelizable(ParallelScope.Fixtures)]` + `[Test]`, tái sử dụng toàn bộ lớp Page trong `Pages/`. |

---

## 4. Checklist thẩm định 6 điểm cho Code AI sinh ra

- [x] 1. Không còn `Thread.Sleep` trong toàn bộ dự án.
- [x] 2. Mọi locator đều đã kiểm chứng tồn tại trên trang thật `saucedemo.com` (ưu tiên `data-test`).
- [x] 3. Đúng chuẩn Page Object Model (locator để `private` trong Page, Test không gọi trực tiếp `By.*`).
- [x] 4. Assertion kiểm tra đúng nghiệp vụ thực tế (`Thank you for your order!`, chuyển URL đủ 4 bước, xóa sạch badge giỏ hàng, `Back Home` về `/inventory.html`).
- [x] 5. Không hardcode URL/credentials/dữ liệu test (đã tách ra `appsettings.json` và `TestData/checkout_e2e_cases.json`).
- [x] 6. Chạy xanh ổn định 3 lần liên tiếp ở chế độ headless local (đồng nhất cờ `--headless=new` với CI GitHub Actions).
