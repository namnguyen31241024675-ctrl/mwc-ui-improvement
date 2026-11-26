# Nam Movie Store – ASP.NET Core MVC

Bài tập cá nhân môn **Phát triển ứng dụng TMĐT**
Sinh viên: **Nguyễn Thanh Nam** – MSSV **31241024675**

Website: http://nam31241024675.somee.com/

## 1. Mục tiêu

Xây dựng một cửa hàng bán phim trực tuyến đơn giản. Người dùng xem danh sách phim, thêm phim vào giỏ hàng, đặt hàng và nhận email xác nhận. Người quản lý có thể thêm, sửa, xóa phim và thể loại, kèm hình ảnh cho từng phim.

## 2. Công nghệ

| Thành phần | Sử dụng |
|---|---|
| Framework | ASP.NET Core MVC (.NET 10) |
| Truy cập dữ liệu | Entity Framework Core 10 (Code First, Migrations) |
| Cơ sở dữ liệu | Microsoft SQL Server trên somee.com |
| Đăng nhập | ASP.NET Core Identity |
| Giỏ hàng | Session + Newtonsoft.Json |
| Gửi email | Gmail SMTP với App Password |
| Giao diện | Razor Views, Bootstrap 5 |
| Công cụ | VS Code, C# Dev Kit, extension SQL Server (mssql), dotnet-ef, dotnet-aspnet-codegenerator |
| Hosting | somee.com (gói miễn phí) |

## 3. Chức năng

- **Thể loại (Genres):** xem danh sách, thêm, sửa, xóa, xem chi tiết.
- **Phim (Movies):** thêm, sửa, xóa, xem chi tiết. Hiển thị dạng lưới có hình, thể loại, ngày phát hành, xếp hạng, giá và nút **Mua**.
- **Kiểm tra dữ liệu:** tiêu đề bắt buộc, giá ≥ 5.000, xếp hạng 1–5, ngày phát hành phải từ hôm nay trở đi (`CheckDateGreaterThanToday`), kiểm tra thể loại (`GenreAttribute`).
- **Upload hình ảnh:** chỉ nhận .jpg, .jpeg, .png, .webp. Ảnh lưu vào `wwwroot/images` với tên ngẫu nhiên. Không chọn ảnh thì dùng `no-image.jpg`. Khi sửa phim, để trống ô ảnh thì giữ ảnh cũ.
- **Giỏ hàng:** thêm phim, cập nhật số lượng, xóa từng dòng, tự tính thành tiền và tổng tiền.
- **Checkout:** nhập họ tên, địa chỉ, số điện thoại, email (có kiểm tra hợp lệ). Đơn hàng lưu vào bảng `HoaDons` và `ChiTietHoaDons`.
- **Email xác nhận:** gửi chi tiết đơn hàng về email khách. Nếu không gửi được, đơn vẫn được lưu và trang hoàn tất có báo cho người dùng.
- **Tài khoản:** đăng ký, đăng nhập, đăng xuất bằng Identity.
- **Nhận diện cá nhân:** tên cửa hàng Nam Movie Store, footer ghi MSSV và họ tên.

## 4. Cấu trúc thư mục

```
ASP-CORE/
├── README.md
├── .gitignore
├── Report/
│   ├── BaiTap_CaNhan_ASP_CORE_LMS.docx
│   └── images/                       # ảnh minh chứng
└── SourceCode/
    ├── Screenshots/
    └── 31241024675_NguyenThanhNam/
        ├── Controllers/              # MoviesController, GenresController, HomeController
        ├── Data/                     # ApplicationDbContext
        ├── Extensions/               # SessionExtensions (lưu giỏ hàng vào Session)
        ├── Migrations/               # InitialCreate, Movie, HoaDon, AddOrderTables
        ├── Models/                   # Movie, Genre, HoaDon, ChiTietHoaDon, ShippingDetail
        ├── Services/                 # EmailService
        ├── Validation/               # CheckDateGreaterThanToday, GenreAttribute
        ├── Views/                    # Movies, Genres, Shared, Home
        ├── wwwroot/images/           # ảnh phim, no-image.jpg
        ├── appsettings.example.json  # file cấu hình mẫu
        └── Program.cs
```

## 5. Cơ sở dữ liệu

| Bảng | Nội dung |
|---|---|
| `Genres` | ID, Name |
| `Movies` | ID, Title, Summary, ReleaseDate, Genre, GenreID (khóa ngoại tới Genres), Price, Rated, PicturePath |
| `HoaDons` | MaHoaDon, NgayLap, TongTien, MaKhachHang |
| `ChiTietHoaDons` | MaHoaDon (khóa ngoại tới HoaDons), MaMovie (khóa ngoại tới Movies), SoLuong |
| `AspNet*` | Các bảng của Identity |

Quan hệ: một thể loại có nhiều phim. Một hóa đơn có nhiều chi tiết, mỗi chi tiết ứng với một phim.

## 6. Cấu hình

File `appsettings.json` chứa mật khẩu nên **không đưa lên GitHub**. Để chạy dự án:

1. Copy `appsettings.example.json` thành `appsettings.json`.
2. Thay `<TEN_DB>`, `<SQL_LOGIN>`, `<SQL_PASSWORD>` bằng thông tin trong mục *Connection details* của database trên Somee (hoặc SQL Server trên máy).
3. Lưu cấu hình email bằng user-secrets (không ghi vào file):
   ```bash
   dotnet user-secrets set "EmailSettings:Email" "email_cua_ban@gmail.com"
   dotnet user-secrets set "EmailSettings:AppPassword" "app_password_16_ky_tu"
   ```
   App Password tạo tại https://myaccount.google.com/apppasswords (tài khoản phải bật xác minh 2 bước).

## 7. Cách chạy

Yêu cầu: .NET 10 SDK.

```bash
cd ASP-CORE/SourceCode/31241024675_NguyenThanhNam
dotnet tool install --global dotnet-ef --version 10.0.*
dotnet restore
dotnet ef database update
dotnet run --launch-profile https
```

Mở địa chỉ ở dòng `Now listening on: https://localhost:xxxx`. Trang mặc định là danh sách phim (`/Movies`).

## 8. Triển khai lên Somee

```bash
dotnet publish -c Release -o ./publish
```

Upload nội dung thư mục `publish` lên website trên Somee (File manager hoặc FTP/FileZilla). Sau đó thêm khối `EmailSettings` vào `appsettings.json` **trên host**, vì user-secrets chỉ có trên máy cá nhân.
