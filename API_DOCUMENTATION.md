# TÀI LIỆU HƯỚNG DẪN CHI TIẾT CÁC ENDPOINT API (API DOCUMENTATION)

Hệ thống ASP.NET Core Web API kết nối Microsoft SQL Server hiệu năng cao, tích hợp hệ thống xác thực danh tính qua JWT Bearer Token và API Key.

---

## Mục lục các Endpoint

1. [GET /api/health - Kiểm tra hoạt động tổng quan](#1-get-apihealth---kiểm-tra-hoạt-động-tổng-quan)
2. [GET /api/health/database - Kiểm tra kết nối SQL Server](#2-get-apihealthdatabase---kiểm-tra-kết-nối-sql-server)
3. [POST /api/auth/login - Đăng nhập nhận JWT Token](#3-post-apiauthlogin---đăng-nhập-nhận-jwt-token)
4. [POST /api/auth/register - Đăng ký tài khoản API](#4-post-apiauthregister---đăng-ký-tài-khoản-api)
5. [GET /api/auth/profile - Xem hồ sơ tài khoản hiện hành](#5-get-apiauthprofile---xem-hồ-sơ-tài-khoản-hiện-hành)
6. [Mẫu mã nguồn C# WinForms gọi API bằng HttpClient](#6-mẫu-mã-nguồn-c-winforms-gọi-api-bằng-httpclient)

---

### Chính sách Xác thực API (Authentication Policy)

Các API yêu cầu quyền truy cập (`[Authorize]`) sẽ kiểm tra thông tin xác thực qua 2 phương thức:

1. **Phương thức 1: JWT Bearer Token (Khuyến nghị cho Web / Mobile / Swagger)**
   - Bước 1: Gọi `POST /api/auth/login` với `{ "tenDangNhap": "admin", "matKhau": "Admin@123" }`.
   - Bước 2: Thêm chuỗi `accessToken` nhận được vào Header của các request kế tiếp:
     ```text
     Authorization: Bearer <AccessToken>
     ```

2. **Phương thức 2: API Key (Khuyến nghị cho Desktop WinForms / Cron job / Server-to-Server)**
   - Truyền trực tiếp khóa API Key vào Header:
     ```text
     X-API-KEY: ITSC-APIKEY-ADMIN-SECURE-2026
     ```

---

### Chuẩn hóa cấu trúc dữ liệu phản hồi (Response Format)

Tất cả các API đều trả về định dạng vỏ bọc thống nhất (`ApiResponse<T>`):

```json
{
  "success": true,
  "message": "Thông báo tóm tắt",
  "data": { ... },
  "errors": null,
  "traceId": null
}
```

Khi có lỗi:
```json
{
  "success": false,
  "message": "Mô tả nguyên nhân lỗi.",
  "errors": [
    "Chi tiết lỗi cụ thể nếu có"
  ],
  "traceId": "0HN0D18987G6R:00000001"
}
```

---

## 1. GET /api/health - Kiểm tra hoạt động tổng quan

- **Mục đích:** Kiểm tra Web API server có đang phản hồi và nhận request bình thường hay không.
- **HTTP Method:** `GET`
- **URL:** `/api/health`
- **Xác thực:** Công khai (Public).
- **Mã HTTP trả về:** `200 OK`

### Ví dụ phản hồi thành công (200 OK):
```json
{
  "success": true,
  "message": "Dịch vụ Web API đang vận hành ổn định.",
  "data": {
    "status": "Healthy",
    "environment": "Development",
    "serverTimeUtc": "2026-11-04T04:20:00.000Z",
    "uptime": "0d 1h 15m 32s",
    "framework": ".NET 8 LTS"
  }
}
```

---

## 2. GET /api/health/database - Kiểm tra kết nối SQL Server

- **Mục đích:** Kiểm tra trực tiếp khả năng kết nối mạng, xác thực đăng nhập và truy vấn cơ sở dữ liệu SQL Server.
- **HTTP Method:** `GET`
- **URL:** `/api/health/database`
- **Xác thực:** Công khai (Public).
- **Mã HTTP trả về:** 
  - `200 OK`: Cơ sở dữ liệu phản hồi bình thường.
  - `503 Service Unavailable`: Mất kết nối DB hoặc timeout.

### Ví dụ phản hồi thành công (200 OK):
```json
{
  "success": true,
  "message": "Kết nối cơ sở dữ liệu SQL Server hoạt động bình thường.",
  "data": {
    "status": "Healthy",
    "databaseName": "App_Database",
    "serverVersion": "Microsoft SQL Server 2022 (RTM-GDR) - 16.0.1135.2 (X64)",
    "responseTimeMs": 15.6,
    "timestampUtc": "2026-11-04T04:20:00.000Z"
  }
}
```

---

## 3. POST /api/auth/login - Đăng nhập nhận JWT Token

- **Mục đích:** Xác thực người dùng bằng `tenDangNhap` và `matKhau`, sinh JWT Access Token để truy cập các API bảo vệ.
- **HTTP Method:** `POST`
- **URL:** `/api/auth/login`
- **Xác thực:** Công khai (Public).

### Bảng tham số Body (JSON):
| Trường | Kiểu dữ liệu | Bắt buộc | Mô tả |
| :--- | :--- | :--- | :--- |
| `tenDangNhap` | `string` | **Có** | Tên đăng nhập của tài khoản. |
| `matKhau` | `string` | **Có** | Mật khẩu truy cập. |

### Ví dụ JSON Request:
```json
{
  "tenDangNhap": "admin",
  "matKhau": "Admin@123"
}
```

### Ví dụ phản hồi thành công (200 OK):
```json
{
  "success": true,
  "message": "Đăng nhập thành công. Hãy sử dụng AccessToken trong Header: Authorization: Bearer {token}",
  "data": {
    "accessToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
    "tokenType": "Bearer",
    "expiresInSeconds": 86400,
    "expiresAtUtc": "2026-11-05T04:20:00Z",
    "user": {
      "id": 1,
      "tenDangNhap": "admin",
      "hoTen": "Quản trị viên Hệ thống",
      "email": "admin@itsc.vn",
      "soDienThoai": "0901234567",
      "apiKey": "ITSC-APIKEY-ADMIN-SECURE-2026",
      "vaiTro": "Admin",
      "isActive": true
    }
  }
}
```

---

## 4. POST /api/auth/register - Đăng ký tài khoản API

- **Mục đích:** Thêm mới tài khoản người dùng/ứng dụng vào hệ thống xác thực. Mật khẩu được mã hóa tự động bằng thuật toán PBKDF2 HMAC-SHA256 kèm Salt.
- **HTTP Method:** `POST`
- **URL:** `/api/auth/register`
- **Xác thực:** Công khai (Public).

### Bảng tham số Body (JSON):
| Trường | Kiểu dữ liệu | Bắt buộc | Mô tả |
| :--- | :--- | :--- | :--- |
| `tenDangNhap` | `string` | **Có** | Tên đăng nhập (chữ cái, chữ số, gạch dưới). |
| `matKhau` | `string` | **Có** | Mật khẩu tối thiểu 6 ký tự. |
| `hoTen` | `string` | **Có** | Họ và tên hoặc tên ứng dụng. |
| `email` | `string` | Không | Địa chỉ email liên hệ. |
| `soDienThoai` | `string` | Không | Số điện thoại liên hệ. |
| `vaiTro` | `string` | Không | Vai trò (`Admin`, `User`, `APIClient`). Mặc định: `User`. |
| `sinhApiKey` | `bool` | Không | Tự động sinh `ApiKey` ngẫu nhiên (`true`/`false`). |

---

## 5. GET /api/auth/profile - Xem hồ sơ tài khoản hiện hành

- **Mục đích:** Lấy thông tin tài khoản đang đăng nhập từ JWT Token.
- **HTTP Method:** `GET`
- **URL:** `/api/auth/profile`
- **Xác thực:** 🔒 **Bắt buộc** (`[Authorize]`).

### Lệnh gọi bằng curl:
```bash
curl -X GET "http://localhost:5149/api/auth/profile" \
  -H "accept: application/json" \
  -H "Authorization: Bearer <CHUỖI_JWT_TOKEN_CỦA_BẠN>"
```

---

## 6. Mẫu mã nguồn C# WinForms gọi API bằng HttpClient

```csharp
using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MyWinFormsApp
{
    public partial class MainForm : Form
    {
        private static readonly HttpClient _httpClient = new HttpClient
        {
            BaseAddress = new Uri("http://localhost:5149/api/"),
            Timeout = TimeSpan.FromSeconds(30)
        };

        public MainForm()
        {
            InitializeComponent();
            // Cách 1: Sử dụng API Key trực tiếp cho toàn bộ request
            _httpClient.DefaultRequestHeaders.Add("X-API-KEY", "ITSC-APIKEY-ADMIN-SECURE-2026");
        }

        // Kiểm tra kết nối SQL Server từ WinForms
        private async void btnCheckDatabase_Click(object sender, EventArgs e)
        {
            try
            {
                var response = await _httpClient.GetAsync("health/database");
                var json = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show($"Kết nối SQL Server thành công!\n{json}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show($"Lỗi kết nối cơ sở dữ liệu:\n{json}", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Không thể gửi request tới Web API: {ex.Message}", "Lỗi mạng", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
```
