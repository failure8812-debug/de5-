# ĐỀ KIỂM TRA THỰC HÀNH — ĐỀ 05: KIỂM THỬ LUỒNG THANH TOÁN E2E HOÀN CHỈNH (CHECKOUT HAPPY PATH)

| Môn học | Mã đề | Hình thức | Thời gian | Hệ thống kiểm thử | Source code khởi đầu |
|---|---|---|---|---|---|
| KiemthunangcaobangAI | `DE-05` | Nhóm 4 thành viên | 60 phút | `https://www.saucedemo.com/` | `StarterCode_De_05.zip` |

## CÂU HỎI & YÊU CẦU THỰC HIỆN

**Câu 1 (15 điểm) — Thiết kế Page Object Model (POM) & Locator chuẩn:**
- Xây dựng `Pages/BasePage.cs` (chứa các hàm tìm phần tử kèm chờ tường minh) và các lớp Page riêng phù hợp với đề tài.
- Toàn bộ locator phải đặt `private` trong lớp Page, sử dụng locator ổn định (`data-test` / `id`); file Test không thao tác trực tiếp với locator.

**Câu 2 (20 điểm) — Tự động hóa luồng nghiệp vụ & Chờ tường minh:**
- Tái cấu trúc `Tests/LegacyCheckoutE2ETests.cs`: xóa toàn bộ `Thread.Sleep` và XPath dài, thay bằng `WebDriverWait`.
- Tự động hóa đầy đủ các luồng sau:
  - Hoàn thành trọn luồng E2E từ Login đến Checkout Complete cho nhiều bộ thông tin khách hàng từ JSON.
  - Xác minh chuyển đúng URL qua từng bước: `cart.html` -> `checkout-step-one.html` -> `checkout-step-two.html` -> `checkout-complete.html`.
  - Xác minh thông báo thành công `Thank you for your order!` và badge giỏ hàng được xóa sạch sau khi Finish.
  - Bấm `Back Home` quay về `/inventory.html` an toàn.
- Chứng minh bộ test chạy ổn định **3 lần liên tiếp đều XANH** (lưu ảnh vào `screenshots/`).

**Câu 3 (15 điểm) — Cấu hình & Kiểm thử hướng dữ liệu (Data-Driven):**
- Tách và đọc cấu hình (`BaseUrl`, `Browser`, `Headless`, `TimeoutSeconds`, `WindowSize`) từ `appsettings.json` qua `Config/TestSettings.cs` và `BaseTest.cs`.
- Mở rộng `TestData/checkout_e2e_cases.json` lên tối thiểu **6 test case** với các tổ hợp sản phẩm khác nhau (1, 2, 3 sản phẩm) và dữ liệu khách hàng đa dạng (có dấu tiếng Việt, ký tự gạch ngang, mã bưu điện ngắn/dài).
- Nạp dữ liệu JSON chạy qua `[TestCaseSource]` của NUnit.

**Câu 4 (10 điểm) — Chạy song song, Logging, Báo cáo & Chụp ảnh lỗi:**
- Bật chạy song song theo class (`[Parallelizable(ParallelScope.Fixtures)]`), ghi log tiến trình từng test.
- Xuất báo cáo `.trx` và hoàn thiện cơ chế tự động chụp ảnh màn hình vào `screenshots/` khi test FAIL.

**Câu 5 (15 điểm) — Khai thác AI có kiểm soát & Bắt lỗi AI:**
- Dùng AI sinh bộ test case cho tính năng của đề; lưu prompt và bảng chọn lọc **GIỮ / BỎ / SỬA** (ghi lý do loại/sửa ≥ 3 ca) vào `AI_Audit_Report.md`.
- Thẩm định file `Tests/AI_Generated_Draft.cs` trên trang thật `saucedemo.com`, phát hiện và ghi rõ các lỗi AI mắc phải vào `AI_Audit_Report.md`, sau đó sửa thành code chuẩn.

**Câu 6 (10 điểm) — Quản lý mã nguồn nhóm với Git (Branch & Pull Request):**
- Chia nhánh làm việc cho 4 thành viên, commit sạch theo chuẩn Conventional Commits (`feat:`, `fix:`, `test:`, `ci:`, `docs:`).
- Có ít nhất **2 Pull Request thật đã được merge** vào nhánh `main`; nhánh `main` luôn build và chạy xanh.

**Câu 7 (10 điểm) — Tích hợp CI/CD với GitHub Actions:**
- Hoàn thiện `.github/workflows/tests.yml` tự động chạy test bằng Chrome Headless khi push và mở Pull Request vào `main`, upload artifact `.trx`.
- Trạng thái lần chạy gần nhất trên GitHub Actions phải **XANH**.

**Câu 8 (5 điểm) — Đóng gói README & Nộp bài:**
- Hoàn thiện `README.md` (gắn badge CI, danh sách 4 thành viên, hướng dẫn chạy thật sự chạy được, ảnh minh họa từ `screenshots/`).
- Nộp **Link GitHub Repository (Public)** của nhóm.

---

## TỔNG HỢP THANG ĐIỂM (100 ĐIỂM)

| Câu | Nội dung đánh giá | Điểm |
|---|---|---|
| Câu 1 | Kiến trúc Page Object Model & Locator chuẩn | 15 |
| Câu 2 | Tự động hóa luồng nghiệp vụ & Chờ tường minh (KHÔNG `Thread.Sleep`) | 20 |
| Câu 3 | Cấu hình `appsettings.json` & Data-Driven JSON (≥ 6 test case) | 15 |
| Câu 4 | Chạy song song, Logging, Báo cáo `.trx` & Chụp ảnh khi fail | 10 |
| Câu 5 | Khai thác AI có kiểm soát & Bắt lỗi AI (`AI_Audit_Report.md`) | 15 |
| Câu 6 | Git nâng cao (Nhánh, Pull Request, Conventional Commits, đủ 4 thành viên) | 10 |
| Câu 7 | CI/CD GitHub Actions chạy Chrome Headless XANH | 10 |
| Câu 8 | Đóng gói `README.md`, badge CI & thư mục `screenshots/` | 5 |
| | **TỔNG CỘNG** | **100** |

> **Lưu ý chấm điểm:** Còn sót `Thread.Sleep`, không áp dụng POM, hoặc dự án không build/chạy được sẽ bị trừ điểm nặng hoặc đánh giá Không đạt (< 50 điểm).
