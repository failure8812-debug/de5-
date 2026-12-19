# SauceDemo.Exam.De05 — Kiểm thử Luồng Thanh toán E2E Hoàn chỉnh (Checkout Happy Path)

[![Automated Tests CI](https://github.com/failure8812-debug/de5-/actions/workflows/tests.yml/badge.svg)](https://github.com/failure8812-debug/de5-/actions/workflows/tests.yml)

---

## 1. Giới thiệu dự án

- **Môn học:** Kiểm thử nâng cao cùng AI (`KiemthunangcaobangAI`) — FPT Polytechnic
- **Mã đề:** `DE-05`
- **Chủ đề:** Kiểm thử Luồng Thanh toán E2E Hoàn chỉnh (`Login → /inventory.html → cart.html → checkout-step-one.html → checkout-step-two.html → checkout-complete.html → Back Home → /inventory.html`)
- **Hệ thống kiểm thử:** https://www.saucedemo.com/
- **Repository (Public):** https://github.com/failure8812-debug/de5-

---

## 2. Danh sách thành viên nhóm (4 người)

> *(Thông tin thành viên nhóm chưa điền — cập nhật sau.)*

| STT | Vai trò | Họ và tên | MSSV | GitHub | Nhánh Git & PR | Phần phụ trách |
|---|---|---|---|---|---|---|
| 1 | **TV1 (Architect / POM)** | *(Chưa điền)* | *(Chưa điền)* | *(Chưa điền)* | *(Chưa điền)* | **Câu 1** (POM & locator `private`) + **Câu 6** (Quản lý repo & merge PR) |
| 2 | **TV2 (Automation & Explicit Wait)** | *(Chưa điền)* | *(Chưa điền)* | *(Chưa điền)* | *(Chưa điền)* | **Câu 2** (Luồng Checkout E2E & `WebDriverWait`) |
| 3 | **TV3 (Data-Driven, Parallel & Report)** | *(Chưa điền)* | *(Chưa điền)* | *(Chưa điền)* | *(Chưa điền)* | **Câu 3** (Config & Data-Driven JSON) + **Câu 4** (Parallel, Log, `.trx`, ảnh lỗi) |
| 4 | **TV4 (AI Audit, CI/CD & Docs)** | *(Chưa điền)* | *(Chưa điền)* | *(Chưa điền)* | *(Chưa điền)* | **Câu 5** (Thẩm định & bắt lỗi AI) + **Câu 7** (GitHub Actions CI) + **Câu 8** (`README.md`, badge & `screenshots/`) |

---

## 3. Công nghệ & Kiến trúc

- **.NET 8 / C#** (`SauceDemo.Exam.De05.csproj` / `SauceDemo.Exam.De05.sln`) — chạy được trên .NET 10 với `DOTNET_ROLL_FORWARD=Major`
- **NUnit 4** (`4.2.2`) + **NUnit3TestAdapter** (`4.6.0`) — hỗ trợ `[Parallelizable(ParallelScope.Fixtures)]`, `[TestCaseSource]`
- **Selenium WebDriver 4** (`4.25.0`) + `WebDriverWait` (không còn `Thread.Sleep` trong mã nguồn thực thi)
- **Page Object Model (POM)** — toàn bộ locator đặt `private` trong `Pages/`, không lộ `By.*` trong `Tests/`
- **Data-Driven Testing** từ `TestData/checkout_e2e_cases.json` (**6 bộ dữ liệu** với 1, 2, 3 sản phẩm, tên tiếng Việt có dấu, dấu gạch ngang, mã bưu điện ngắn/dài)
- **GitHub Actions CI** — tự động chạy Chrome Headless khi `push` / `pull_request` vào `main` (hoặc `workflow_dispatch`), xuất `.trx` và upload artifact (`TestResults/`, `screenshots/`)

### 6 bộ test case kiểm thử Data-Driven

| # | `CaseName` | Số SP | `Items` | `FirstName` | `LastName` | `PostalCode` |
|---|---|---|---|---|---|---|
| 1 | `Order_1Item_VietnameseDiacritics` | 1 | `sauce-labs-backpack` | `Nguyễn Văn` | `Minh` | `700000` |
| 2 | `Order_2Items_US_ShortZip` | 2 | `sauce-labs-backpack`, `sauce-labs-onesie` | `John` | `Doe` | `1001` |
| 3 | `Order_3Items_HyphenatedName` | 3 | `sauce-labs-backpack`, `sauce-labs-bike-light`, `sauce-labs-bolt-t-shirt` | `Jean-Luc` | `Picard-Smith` | `75008-0042` |
| 4 | `Order_1Item_LongPostalCode` | 1 | `sauce-labs-fleece-jacket` | `Anna-Marie` | `O'Connor` | `1234567890-99` |
| 5 | `Order_2Items_VietnameseFullDiacritics` | 2 | `sauce-labs-bike-light`, `sauce-labs-fleece-jacket` | `Trần Thị` | `Hương` | `10000` |
| 6 | `Order_3Items_IncludeRedTShirt` | 3 | `sauce-labs-onesie`, `sauce-labs-bolt-t-shirt`, `test.allthethings()-t-shirt-(red)` | `Lê Hoàng` | `Anh-Tuấn` | `5` |

---

## 4. Cấu trúc thư mục

```text
.
├── .github/
│   └── workflows/
│       └── tests.yml                   # GitHub Actions CI (Chrome Headless + upload artifact)
├── Config/
│   └── TestSettings.cs                 # Đọc appsettings.json + override env HEADLESS / INCLUDE_FAIL_DEMO...
├── Pages/
│   ├── BasePage.cs                     # Hàm WebDriverWait dùng chung (WaitVisible, WaitClickable, WaitInvisible...)
│   ├── LoginPage.cs                    # POM trang đăng nhập
│   ├── InventoryPage.cs                # POM trang danh sách sản phẩm (/inventory.html)
│   ├── CartPage.cs                     # POM trang giỏ hàng (/cart.html)
│   ├── CheckoutStepOnePage.cs          # POM bước 1 thanh toán (/checkout-step-one.html)
│   ├── CheckoutStepTwoPage.cs          # POM bước 2 thanh toán (/checkout-step-two.html)
│   └── CheckoutCompletePage.cs         # POM trang hoàn tất (/checkout-complete.html)
├── TestData/
│   ├── CheckoutE2ECase.cs              # Model & JSON loader cho [TestCaseSource]
│   └── checkout_e2e_cases.json         # Bộ 6 test case Data-Driven
├── Tests/
│   ├── AI_Generated_Draft.cs           # Bản test AI sau khi thẩm định & sửa chuẩn
│   ├── BaseTest.cs                     # Khởi tạo ChromeDriver, logging [START]/[END], chụp ảnh khi FAIL
│   ├── DemoFailScreenshotTests.cs      # Ca demo fail chủ đích ([Category("FailDemo")])
│   └── LegacyCheckoutE2ETests.cs       # Kiểm thử trọn luồng E2E Checkout Happy Path (đã refactor)
├── screenshots/                        # Ảnh chụp lỗi tự động & ảnh minh chứng
├── AI_Audit_Report.md                  # Prompt, bảng GIỮ/BỎ/SỬA & biên bản bắt 4 lỗi AI
├── appsettings.json                    # Cấu hình BaseUrl, Browser, Headless, TimeoutSeconds, WindowSize...
├── SauceDemo.Exam.De05.csproj
├── SauceDemo.Exam.De05.sln
└── README.md
```

---

## 5. Hướng dẫn chạy kiểm thử

### Yêu cầu môi trường
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (nếu máy chỉ cài .NET 10 SDK thì đặt thêm `DOTNET_ROLL_FORWARD=Major`)
- Trình duyệt **Google Chrome** (Selenium Manager của Selenium 4 tự tải ChromeDriver tương ứng)

### 5.1. Clone & Build dự án

```powershell
git clone https://github.com/failure8812-debug/de5-.git
cd de5-

dotnet restore SauceDemo.Exam.De05.sln
dotnet build SauceDemo.Exam.De05.sln --configuration Release --no-restore
```

### 5.2. Chạy bộ test chuẩn XANH 100% & xuất báo cáo `.trx`

```powershell
dotnet test SauceDemo.Exam.De05.sln --no-build --configuration Release --filter "TestCategory!=FailDemo" --logger "trx;LogFileName=test-results.trx" --results-directory ./TestResults
```

*(Nếu máy local RAM thấp < 4 GB, thêm `-- NUnit.NumberOfTestWorkers=1` ở cuối lệnh để tránh mở đồng thời 2 Chrome.)*

### 5.3. Chạy ca Demo Fail chụp ảnh màn hình lỗi tự động

```powershell
$env:HEADLESS="true"
$env:INCLUDE_FAIL_DEMO="true"
dotnet test SauceDemo.Exam.De05.sln --no-build --configuration Release --filter "TestCategory=FailDemo" --logger "trx;LogFileName=fail-demo.trx" --results-directory ./TestResults
Remove-Item Env:HEADLESS, Env:INCLUDE_FAIL_DEMO
```

### 5.4. Chạy chế độ Headless giống GitHub Actions CI (3 lần liên tiếp)

**PowerShell (Windows):**
```powershell
$env:HEADLESS="true"
$env:INCLUDE_FAIL_DEMO="false"
# Bỏ comment dòng dưới nếu máy chỉ cài .NET 10 SDK:
# $env:DOTNET_ROLL_FORWARD="Major"
1..3 | ForEach-Object {
    Write-Host "=== LAN $_ ==="
    dotnet test SauceDemo.Exam.De05.sln --no-build --configuration Release --filter "TestCategory!=FailDemo" --logger "trx;LogFileName=test-results-run$_.trx" --results-directory ./TestResults
}
Remove-Item Env:HEADLESS, Env:INCLUDE_FAIL_DEMO
```

**Bash (macOS / Linux):**
```bash
for i in 1 2 3; do
  echo "=== LAN $i ==="
  HEADLESS=true INCLUDE_FAIL_DEMO=false dotnet test SauceDemo.Exam.De05.sln --no-build --configuration Release --filter "TestCategory!=FailDemo" --logger "trx;LogFileName=test-results-run${i}.trx" --results-directory ./TestResults
done
```

### 5.5. Tùy chỉnh cấu hình (`appsettings.json`)

| Thuộc tính | Giá trị mặc định | Mô tả | Biến môi trường ghi đè |
|---|---|---|---|
| `BaseUrl` | `"https://www.saucedemo.com/"` | URL hệ thống kiểm thử | `BASE_URL` |
| `Browser` | `"Chrome"` | Trình duyệt chạy test | `BROWSER` |
| `Headless` | `false` | Bật/tắt chạy ẩn trình duyệt | `HEADLESS=true` / `false` |
| `TimeoutSeconds` | `10` | Thời gian chờ tối đa cho `WebDriverWait` | — |
| `WindowSize` | `"1920,1080"` | Kích thước cửa sổ trình duyệt | — |
| `Username` | `"standard_user"` | Tài khoản đăng nhập chuẩn | `SAUCE_USERNAME` |
| `Password` | `"secret_sauce"` | Mật khẩu đăng nhập chuẩn | `SAUCE_PASSWORD` |
| `IncludeFailDemo` | `false` | Bật/tắt ca `[Category("FailDemo")]` | `INCLUDE_FAIL_DEMO=true` / `false` |

---

## 6. Quy trình CI/CD GitHub Actions (Câu 7)

Mỗi khi `push` hoặc mở `pull_request` vào nhánh `main` (hoặc chạy thủ công qua `workflow_dispatch`), workflow `Automated Tests CI` ([.github/workflows/tests.yml](.github/workflows/tests.yml)) tự động thực hiện:
1. Checkout mã nguồn (`actions/checkout@v4`) & cài đặt **.NET 8 SDK** (`actions/setup-dotnet@v4`).
2. Kiểm tra phiên bản **Google Chrome** trên runner `ubuntu-latest`.
3. Chạy `dotnet restore SauceDemo.Exam.De05.sln` và `dotnet build SauceDemo.Exam.De05.sln --no-restore --configuration Release`.
4. Chạy bộ test chuẩn với `HEADLESS="true"`, `INCLUDE_FAIL_DEMO="false"` và `--filter "TestCategory!=FailDemo"`.
5. Xuất báo cáo NUnit dạng `.trx` vào `TestResults/test-results.trx`.
6. Upload artifact `test-results-and-screenshots` (gồm `TestResults/` và `screenshots/`) với `if: always()` (`actions/upload-artifact@v4`, lưu 14 ngày).

---

## 7. Kết quả kiểm thử thực tế (ngày `2026-12-19`)

### 7.1. Build (`Release`) & Audit mã nguồn
- `dotnet build SauceDemo.Exam.De05.sln --configuration Release --no-restore` → **Build succeeded (0 Warning, 0 Error)** trong `13.31s`.
- Audit mã nguồn: **0** lệnh `Thread.Sleep` thực thi, **0** tham chiếu `By.*` trong thư mục `Tests/`.

### 7.2. Chạy ổn định 3 lần liên tiếp đều XANH (Câu 2 — Headless)

Lệnh chạy: `HEADLESS=true INCLUDE_FAIL_DEMO=false` + `--filter "TestCategory!=FailDemo"` *(trên máy local RAM ~3.6 GB thêm `-- NUnit.NumberOfTestWorkers=1`; chế độ song song `[Parallelizable(ParallelScope.Fixtures)]` đã kiểm chứng 7/7 Passed trong `54 s`)*:

| Lần chạy | Passed | Failed | Skipped | Total | Thời gian | File báo cáo `.trx` |
|---|---:|---:|---:|---:|---|---|
| Lần 1 | **7** | 0 | 0 | 7 | `45 s` | `TestResults/test-results-run1.trx` |
| Lần 2 | **7** | 0 | 0 | 7 | `38 s` | `TestResults/test-results-run2.trx` |
| Lần 3 | **7** | 0 | 0 | 7 | `49 s` | `TestResults/test-results.trx` |

Chi tiết 7/7 ca kiểm thử từ `TestResults/test-results.trx` (Lần 3):

| Test Case | Kết quả | Thời gian |
|---|---|---|
| `Order_1Item_VietnameseDiacritics` | Passed | `5.74s` |
| `Order_2Items_US_ShortZip` | Passed | `5.59s` |
| `Order_3Items_HyphenatedName` | Passed | `6.61s` |
| `Order_1Item_LongPostalCode` | Passed | `6.87s` |
| `Order_2Items_VietnameseFullDiacritics` | Passed | `12.35s` |
| `Order_3Items_IncludeRedTShirt` | Passed | `7.11s` |
| `FinishOrder_ShouldShowThankYouMessage_AndClearCart` | Passed | `5.04s` |

### 7.3. Ảnh minh chứng hoàn tất đơn hàng (Happy Path)

![Checkout Complete — Thank you for your order!](screenshots/PASS_checkout_complete_20261219_115138_480.png)

### 7.4. Kiểm chứng tự động chụp ảnh màn hình khi FAIL (Câu 4)

Chạy `HEADLESS=true INCLUDE_FAIL_DEMO=true` với `--filter "TestCategory=FailDemo"`:
- Log ghi đầy đủ `[START]`, `[END] | Status=Failed | Elapsed=1536ms`, `[SCREENSHOT] Đã lưu ảnh: ...`.
- Ảnh chụp tự động từ `BaseTest.BaseTearDown`:

![Ảnh chụp màn hình tự động khi ca FailDemo thất bại](screenshots/FAIL_Login_WithInvalidPassword_DemoFailCapturesScreenshot_20261219_121627_984.png)

### 7.5. Pull Requests & GitHub Actions CI
- Tab Pull Requests: https://github.com/failure8812-debug/de5-/pulls
- Tab GitHub Actions (`Automated Tests CI`): https://github.com/failure8812-debug/de5-/actions/workflows/tests.yml
