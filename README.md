# SauceDemo.Exam.De05 — Đề 05: Checkout E2E Happy Path

[![Automated Tests CI](https://github.com/failure8812-debug/de5-/actions/workflows/tests.yml/badge.svg)](https://github.com/failure8812-debug/de5-/actions/workflows/tests.yml)

## 1. Giới thiệu
- **Môn học:** KiemthunangcaobangAI (.NET) — FPT Polytechnic
- **Mã đề:** `DE-05` — Kiểm thử Luồng Thanh toán E2E Hoàn chỉnh (Checkout Happy Path)
- **Hệ thống kiểm thử:** `https://www.saucedemo.com/`
- **Repository:** `https://github.com/failure8812-debug/de5-`
- **Thành viên nhóm (4 người — điền tên thật trước khi nộp bài):**
  - Thành viên 1 (Architect / POM): *(Điền họ tên & MSSV)*
  - Thành viên 2 (Automation & Explicit Wait): *(Điền họ tên & MSSV)*
  - Thành viên 3 (Data-Driven, Parallel & Report): *(Điền họ tên & MSSV)*
  - Thành viên 4 (AI Audit, Git PR, CI/CD & Docs): *(Điền họ tên & MSSV)*

## 2. Công nghệ sử dụng
- .NET 8 / C# *(chạy được trên .NET 10 với `DOTNET_ROLL_FORWARD=Major`)*
- NUnit 4.2.2 + NUnit3TestAdapter 4.6.0
- Selenium WebDriver 4.25.0 + `WebDriverWait` (không sử dụng `Thread.Sleep`)
- `Microsoft.Extensions.Configuration` (đọc cấu hình từ `appsettings.json` và biến môi trường)
- GitHub Actions CI (Chrome Headless + xuất artifact `.trx` & `screenshots/`)

## 3. Cấu trúc thư mục
```text
.
├── .github/workflows/tests.yml      # Workflow CI chạy Chrome Headless & upload artifact
├── Config/
│   └── TestSettings.cs              # Đọc cấu hình appsettings.json + override env
├── Pages/
│   ├── BasePage.cs                  # Hàm chờ tường minh dùng chung (WebDriverWait)
│   ├── LoginPage.cs                 # Trang đăng nhập
│   ├── InventoryPage.cs             # Trang sản phẩm & badge giỏ hàng
│   ├── CartPage.cs                  # Trang giỏ hàng (cart.html)
│   ├── CheckoutStepOnePage.cs       # Nhập thông tin khách hàng (checkout-step-one.html)
│   ├── CheckoutStepTwoPage.cs       # Tổng quan đơn hàng & Finish (checkout-step-two.html)
│   └── CheckoutCompletePage.cs      # Xác nhận hoàn tất & Back Home (checkout-complete.html)
├── TestData/
│   ├── CheckoutE2ECase.cs           # Model & JSON loader cho [TestCaseSource]
│   └── checkout_e2e_cases.json      # 6 bộ dữ liệu E2E (1/2/3 sản phẩm, tiếng Việt, gạch ngang, zip ngắn/dài)
├── Tests/
│   ├── BaseTest.cs                  # Khởi tạo WebDriver, logging, tự chụp ảnh khi FAIL
│   ├── LegacyCheckoutE2ETests.cs    # Bộ test E2E đã tái cấu trúc (POM + Data-Driven + Parallel)
│   └── AI_Generated_Draft.cs        # Đã thẩm định & sửa các lỗi AI (AI_Audit_Report.md)
├── screenshots/                     # Ảnh minh họa kết quả & ảnh lỗi tự động
├── appsettings.json                 # BaseUrl, Browser, Headless, TimeoutSeconds, WindowSize
├── AI_Audit_Report.md               # Báo cáo prompt, bảng GIỮ/BỎ/SỬA & bắt lỗi AI (Câu 5)
└── SauceDemo.Exam.De05.csproj
```

## 4. Cách chạy kiểm thử

### Build & chạy mặc định (.NET 8)
```bash
dotnet restore SauceDemo.Exam.De05.csproj
dotnet build SauceDemo.Exam.De05.csproj --configuration Release --no-restore
dotnet test SauceDemo.Exam.De05.csproj --no-build --configuration Release --logger "trx;LogFileName=test-results.trx" --results-directory ./TestResults
```

### Chạy chế độ Headless giống CI (PowerShell / Windows)
```powershell
$env:HEADLESS = "true"
# Nếu máy chỉ cài .NET 10 SDK (chưa cài .NET 8):
$env:DOTNET_ROLL_FORWARD = "Major"
dotnet test SauceDemo.Exam.De05.csproj --no-build --configuration Release --logger "trx;LogFileName=test-results.trx" --results-directory ./TestResults
```

*(Nếu máy local RAM thấp < 4 GB, thêm `-- NUnit.NumberOfTestWorkers=1` ở cuối lệnh để tránh mở đồng thời 2 Chrome.)*

### Chạy chế độ Headless giống CI (Bash / Linux)
```bash
HEADLESS=true dotnet test SauceDemo.Exam.De05.csproj --no-build --configuration Release --logger "trx;LogFileName=test-results.trx" --results-directory ./TestResults
```

## 5. Kết quả kiểm chứng

### Chạy song song theo class (`[Parallelizable(ParallelScope.Fixtures)]`)
- Đã kiểm chứng cả 2 fixture (`LegacyCheckoutE2ETests` và `AI_Generated_CheckoutE2ETests`) khởi chạy song song trên 2 phiên `ChromeDriver` độc lập: **7/7 Passed (54 s)**.

### Chạy ổn định 3 lần liên tiếp (Chrome Headless — `DOTNET_ROLL_FORWARD=Major`)
| Lần chạy | Passed | Failed | Skipped | Total | Thời lượng | Báo cáo `.trx` |
|----------|--------|--------|---------|-------|------------|----------------|
| Lần 1 | 7 | 0 | 0 | 7 | 49 s | `TestResults/test-results-run1.trx` |
| Lần 2 | 7 | 0 | 0 | 7 | 42 s | `TestResults/test-results-run2.trx` |
| Lần 3 | 7 | 0 | 0 | 7 | 47 s | `TestResults/test-results.trx` |

### Ảnh minh họa từ `screenshots/`
![Checkout Complete — Thank you for your order!](screenshots/PASS_checkout_complete_20261219_115138_480.png)

## 6. Ghi chú cho nhóm (Câu 6 — Git & Pull Request)
- Báo cáo thẩm định AI chi tiết nằm tại [`AI_Audit_Report.md`](AI_Audit_Report.md).
- Để đạt tối đa điểm Câu 6, 4 thành viên hãy điền tên thật ở mục 1, tạo nhánh làm việc riêng và mở/merge tối thiểu 2 Pull Request thật từ tài khoản thành viên trên GitHub Public.
