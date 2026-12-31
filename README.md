# DỰ ÁN ASP.NET CORE WEB API KẾT NỐI SQL SERVER HIỆU NĂNG CAO (AIDI)

Dự án Web API được xây dựng theo kiến trúc phân tầng (Clean Layered Architecture), tối ưu hóa hiệu năng truy vấn Microsoft SQL Server với **Dapper** / **ADO.NET**, hỗ trợ đầy đủ Swagger/OpenAPI, Dependency Injection, Global Exception Handling và chuẩn hóa dữ liệu phản hồi JSON.

---

## 1. Yêu cầu môi trường & Kiểm tra phiên bản .NET SDK

- **Hệ điều hành:** Windows 10/11, Windows Server 2016/2019/2022 hoặc Linux/macOS.
- **.NET SDK:** Phiên bản **.NET 8.0 LTS** (hoặc mới hơn như .NET 10).
- **Cơ sở dữ liệu:** Microsoft SQL Server (từ phiên bản 2016 đến SQL Server 2022).
- **Công cụ phát triển khuyến nghị:**
  - Visual Studio 2022 (v17.8 trở lên) kèm workload *ASP.NET and web development*.
  - Visual Studio Code kèm extension *C# Dev Kit*.
  - SQL Server Management Studio (SSMS) hoặc Azure Data Studio.

### Kiểm tra phiên bản SDK trên máy:
Mở Terminal / PowerShell và thực thi:
```powershell
dotnet --version
dotnet --list-sdks
```
Kết quả cần hiển thị SDK phiên bản `8.0.xxx` (ví dụ `8.0.424`).

---

## 2. Cấu trúc thư mục dự án

```text
API_AIDI/
├── Controllers/
│   ├── HealthController.cs          # API kiểm tra sức khỏe hệ thống & kết nối DB (Public)
│   └── AuthController.cs            # API đăng nhập nhận JWT Token & quản lý tài khoản
├── Data/
│   ├── IDbConnectionFactory.cs      # Interface Factory tạo kết nối Database
│   └── SqlConnectionFactory.cs       # Triển khai khởi tạo SqlConnection từ ConnectionString
├── DTOs/
│   ├── Common/                      # ApiResponse.cs, PagedResult.cs
│   ├── Requests/                    # LoginRequest, RegisterTaiKhoanRequest...
│   └── Responses/                   # LoginResponse, TaiKhoanResponse, DatabaseHealthResponse...
├── Repositories/
│   ├── Interfaces/                  # ITaiKhoanApiRepository
│   └── Implementations/             # Dapper Repositories (Parameterized SQL)
├── Services/
│   ├── Interfaces/                  # IAuthService
│   └── Implementations/             # Business Logic & Logging
├── Security/
│   ├── IPasswordHasher.cs           # Chuẩn băm PBKDF2 (SHA-256, 100k iterations)
│   ├── PasswordHasher.cs
│   ├── IJwtTokenGenerator.cs        # Sinh JWT Bearer Token theo RFC 7519
│   └── JwtTokenGenerator.cs
├── Middleware/
│   ├── GlobalExceptionMiddleware.cs # Xử lý lỗi tập trung, che giấu stack trace và chuỗi mật khẩu
│   └── ApiKeyMiddleware.cs          # Xác thực qua Header X-API-KEY song song với JWT Bearer
├── Models/
│   └── TaiKhoanApi.cs               # Ánh xạ bảng TaiKhoan_API
├── Properties/
│   └── launchSettings.json          # Cấu hình cổng chạy (Port 5149 / 7280)
├── Scripts/
│   └── CreateTaiKhoanApiTable.sql   # Script tạo bảng TaiKhoan_API và tài khoản admin mặc định
├── appsettings.json                 # Cấu hình ConnectionString, JWT Secret & Swagger
├── appsettings.Development.json     # Cấu hình môi trường phát triển
├── Program.cs                       # DI, Middleware, Swagger UI Authorize & Pipeline
├── API_AIDI.csproj                  # Cấu hình dự án .NET 8 và NuGet packages
├── README.md                        # Hướng dẫn chi tiết cài đặt và vận hành
└── API_DOCUMENTATION.md             # Tài liệu chi tiết cho từng API endpoint
```

---

## 3. Cấu hình ConnectionString

Chuỗi kết nối SQL Server được quản lý trong file `appsettings.json` và `appsettings.Development.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=113.161.232.169,1012;Database=BK_egmf_08092026;User Id=sa;Password=P@ssw0rd;TrustServerCertificate=True;MultipleActiveResultSets=true;Connect Timeout=30;"
  }
}
```

### Các tham số quan trọng:
- `Server=113.161.232.169,1012`: Địa chỉ IP máy chủ và cổng port kết nối (ngăn cách bằng dấu phẩy `,`).
- `Database=BK_egmf_08092026`: Tên cơ sở dữ liệu mục tiêu.
- `User Id=sa;Password=P@ssw0rd`: Thông tin xác thực SQL Server Authentication.
- `TrustServerCertificate=True`: Cho phép tin cậy chứng chỉ TLS tự ký của SQL Server.
- `Connect Timeout=30`: Thời gian chờ tối đa 30 giây khi thiết lập kết nối mạng.

### Sử dụng Windows Authentication (nếu cần trong mạng nội bộ):
Thay thế `User Id` và `Password` bằng `Integrated Security=True` hoặc `Trusted_Connection=True`:
```json
"DefaultConnection": "Server=localhost;Database=BK_egmf_08092026;Trusted_Connection=True;TrustServerCertificate=True;"
```

### Bảo mật môi trường Production (Khuyến nghị):
> [!WARNING]
> Tuyệt đối **không** dùng tài khoản `sa` trong môi trường Production. Hãy tạo tài khoản riêng (ví dụ: `app_webapi_user`) với quyền hạn tối thiểu (`db_datareader`, `db_datawriter`, `EXECUTE` trên Stored Procedures).
>
> Không lưu mật khẩu rõ ràng trong file git repo. Trong môi trường máy chủ Production hoặc CI/CD, hãy ghi đè bằng **Environment Variable**:
> ```powershell
> $env:ConnectionStrings__DefaultConnection="Server=proddb.internal;Database=BK_egmf_08092026;User Id=app_user;Password=ComplexPassword123!;TrustServerCertificate=True;"
> ```
> Hoặc dùng **.NET User Secrets** khi lập trình cục bộ:
> ```powershell
> dotnet user-secrets init
> dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=...;Password=..."
> ```

---

## 4. Cách tạo Database và Bảng mẫu

Trước khi chạy các thao tác CRUD sản phẩm, hãy mở SSMS hoặc Azure Data Studio, kết nối tới SQL Server `113.161.232.169,1012` và thực thi script:

1. Mở file `Scripts/CreateProductsTable.sql`.
2. Bấm **Execute (F5)** để tạo bảng `Products`, thiết lập Unique Index cho `ProductCode`, Index tìm kiếm và chèn 6 bản ghi mẫu.
3. (Tùy chọn) Mở và thực thi `Scripts/SampleStoredProcedures.sql` nếu muốn tạo và gọi Stored Procedure `sp_GetProductsPaged`.

---

## 5. Danh sách các NuGet Package sử dụng

| Tên Package | Phiên bản | Mục đích sử dụng |
| :--- | :--- | :--- |
| `Microsoft.Data.SqlClient` | 7.1.1 | Driver chính thức của Microsoft kết nối SQL Server hiệu năng cao, hỗ trợ TLS 1.3 và async/await. |
| `Dapper` | 2.1.89 | Micro-ORM tối ưu hàng đầu thế giới, thực thi parameterized SQL và map dữ liệu vào C# Object tức thì. |
| `Swashbuckle.AspNetCore` | 6.6.2 | Tự động sinh tài liệu Swagger / OpenAPI v3 và giao diện Swagger UI tương tác trực tiếp. |
| `Swashbuckle.AspNetCore.Annotations` | 6.6.2 | Bổ sung các Swagger Annotations mở rộng cho schema và controller. |

---

## 6. Cách mở và chạy dự án

### Cách 1: Sử dụng Visual Studio 2022
1. Mở Visual Studio 2022, chọn **Open a project or solution**.
2. Trỏ tới thư mục `d:\ITSC\AI\API_AIDI` và chọn file `API_AIDI.csproj`.
3. Chọn profile chạy là **http** hoặc **https** trên thanh công cụ.
4. Bấm **F5** (Debug) hoặc **Ctrl + F5** (Run without debugging).
5. Trình duyệt sẽ tự động mở trang Swagger UI tại `http://localhost:5149/swagger`.

### Cách 2: Sử dụng dòng lệnh Terminal / PowerShell (Khuyến nghị)
Mở terminal tại thư mục gốc của dự án (`d:\ITSC\AI\API_AIDI`):

```powershell
# 1. Khôi phục thư viện phụ thuộc
dotnet restore

# 2. Biên dịch mã nguồn
dotnet build

# 3. Khởi chạy Web API
dotnet run
```

Sau khi chạy, terminal sẽ hiển thị:
```text
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5149
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
```

---

## 7. Cách truy cập Swagger UI

Mở trình duyệt web bất kỳ (Chrome, Edge, Firefox) và truy cập:
```text
http://localhost:5149/swagger
```
hoặc nếu chạy qua HTTPS:
```text
https://localhost:7280/swagger
```

Tại đây bạn có thể xem chi tiết mô tả tiếng Việt của từng endpoint, kiểu dữ liệu, các status code trả về và bấm nút **"Try it out"** để gọi thử trực tiếp trên trình duyệt.

---

## 8. Xử lý sự cố lỗi kết nối SQL Server thường gặp

| Hiện tượng | Nguyên nhân | Cách khắc phục |
| :--- | :--- | :--- |
| **A network-related or instance-specific error occurred** | Sai IP, port bị chặn hoặc SQL Server đang tắt | 1. Kiểm tra lệnh `Test-NetConnection -ComputerName 113.161.232.169 -Port 1012`.<br>2. Kiểm tra tường lửa Firewall trên máy chủ SQL Server.<br>3. Đảm bảo dịch vụ `SQL Server (MSSQLSERVER)` đang ở trạng thái Running. |
| **Login failed for user 'sa'** | Sai mật khẩu hoặc SQL Server chưa bật chế độ Mixed Mode Authentication | 1. Đảm bảo tài khoản `sa` đã được Enable trong SSMS (Security -> Logins).<br>2. Bật chế độ "SQL Server and Windows Authentication mode" trong Server Properties -> Security. |
| **The certificate chain was issued by an authority that is not trusted** | SQL Server sử dụng SSL/TLS tự ký (Self-signed) | Thêm `TrustServerCertificate=True;` vào chuỗi kết nối trong `appsettings.json`. |
| **Cannot open database "BK_egmf_08092026"** | Tên Database chưa tồn tại hoặc tài khoản không có quyền truy cập | Kiểm tra xem tên Database có đúng chính xác không, cấp quyền `db_datareader` và `db_datawriter` cho tài khoản đăng nhập. |
| **Invalid object name 'Products'** | Chưa chạy script tạo bảng trên database | Thực thi script `Scripts/CreateProductsTable.sql` vào database `BK_egmf_08092026`. |

---

## 9. Cấu hình Môi trường Development và Production

- **Môi trường Development (`ASPNETCORE_ENVIRONMENT=Development`):**
  - Đọc cấu hình từ `appsettings.Development.json`.
  - Bật log chi tiết (`Debug`, `Information`).
  - Tự động hiển thị Swagger UI.
- **Môi trường Production (`ASPNETCORE_ENVIRONMENT=Production`):**
  - Đọc cấu hình từ `appsettings.json`.
  - Mặc định chỉ ghi log mức `Warning`, `Error` để đảm bảo hiệu năng.
  - Tắt hoặc bảo vệ Swagger UI (có thể bật lại thông qua key `"Swagger": { "Enabled": true }`).

---

## 10. Cách Publish và Triển khai lên máy chủ IIS (Windows Server)

### Bước 1: Publish dự án ra thư mục đóng gói
```powershell
dotnet publish -c Release -o C:\publish\api_aidi
```

### Bước 2: Chuẩn bị trên máy chủ IIS
1. Cài đặt **ASP.NET Core Hosting Bundle** tương ứng với .NET 8 LTS (tải từ trang chủ Microsoft).
2. Mở IIS Manager (`inetmgr`), tạo một **Application Pool** mới:
   - .NET CLR version: **No Managed Code**.
   - Managed pipeline mode: **Integrated**.
3. Tạo **Website** hoặc **Application** mới trong IIS trỏ tới thư mục `C:\publish\api_aidi`.
4. Gán quyền truy cập thư mục: Cấp quyền `Read & Execute` cho user `IIS_IUSRS` và `IIS APPPOOL\<TênAppPool>` trên thư mục `C:\publish\api_aidi`.
5. Đảm bảo file `web.config` tự sinh đã hiện diện trong thư mục publish.
6. Truy cập địa chỉ IP máy chủ để kiểm tra: `http://<IP_SERVER>:<PORT>/api/health`.

