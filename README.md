![Quản lý phòng gym — banner với dàn tạ tay](docs/assets/gym-banner.png)

# Quản lý phòng gym

**Ứng dụng Windows quản lý hoạt động hằng ngày của phòng gym.**

Nhân viên có thể tiếp nhận hội viên, đăng ký gói tập, ghi nhận thanh toán và theo dõi lượt ra vào. Huấn luyện viên xem lịch làm việc và chi tiết từng buổi tập. Quản trị viên quản lý tài khoản và theo dõi hoạt động qua bảng tổng quan và báo cáo.

**C# · Windows Forms · .NET Framework 4.7.2 / 4.8 · SQL Server**

[Cài đặt](#cài-đặt-và-chạy-trên-windows) · [Dùng thử](#dùng-thử-với-dữ-liệu-mẫu) · [Kiến trúc](#kiến-trúc-và-công-nghệ) · [Xử lý lỗi](#xử-lý-lỗi-thường-gặp)

## Chức năng chính

| Phân hệ | Chức năng |
| --- | --- |
| Hội viên | Quản lý hồ sơ, ảnh hội viên và tra cứu thông tin đăng ký. |
| Gói tập và thanh toán | Quản lý gói tập, đăng ký dịch vụ, phân công huấn luyện viên và ghi nhận thanh toán. |
| Huấn luyện viên | Quản lý hồ sơ, xem lịch làm việc và chi tiết buổi tập. |
| Check-in | Ghi nhận giờ vào, giờ ra và hỗ trợ đối chiếu ảnh hội viên qua webcam. |
| Thiết bị | Quản lý loại thiết bị, từng thiết bị, tình trạng và lịch sử bảo trì. |
| Báo cáo | Xem số liệu tổng quan, lọc báo cáo doanh thu và xuất CSV hoặc HTML. |
| Tài khoản | Đăng nhập theo vai trò và quản lý tài khoản bằng quyền quản trị viên. |

## Cài đặt và chạy trên Windows

### 1. Chuẩn bị môi trường

- Visual Studio 2022 17.14 trở lên có hỗ trợ `.slnx`, với workload **.NET desktop development**.
- Targeting pack .NET Framework **4.7.2** và **4.8** để biên dịch cả ba project.
- SQL Server hoặc SQL Server Express. Tài khoản Windows dùng trong ví dụ cần quyền tạo cơ sở dữ liệu và chạy migrations.
- Webcam nếu muốn thử check-in bằng camera.

### 2. Tải mã nguồn và khôi phục gói NuGet

```powershell
git clone https://github.com/trinhvietmyx/QL-Phong-Gym.git
cd QL-Phong-Gym
```

Mở [`QuanLyPhongGym_ProMax.slnx`](QuanLyPhongGym_ProMax.slnx) trong Visual Studio. Trong **Solution Explorer**, nhấp chuột phải vào solution và chọn **Restore NuGet Packages**. Đặt `QLGYM.GUI` làm startup project rồi chọn **Build Solution**. [Hướng dẫn khôi phục gói của NuGet](https://learn.microsoft.com/en-us/nuget/consume-packages/package-restore)

<details>
<summary>Dùng Visual Studio cũ chưa hỗ trợ <code>.slnx</code></summary>

Nếu máy có .NET 10 SDK, chạy các lệnh sau từ thư mục repo để tạo solution `.sln` cục bộ. Sau đó mở `QLGymLocal.sln`, khôi phục NuGet, đặt startup project và build.

```powershell
dotnet new sln --format sln -n QLGymLocal
dotnet sln QLGymLocal.sln add QLGYM.DAL/QLGYM.DAL.csproj QLGYM.BUS/QLGYM.BUS.csproj QLGYM.GUI/QLGYM.GUI.csproj
```

</details>

### 3. Cấu hình cơ sở dữ liệu

Trong [`QLGYM.GUI/App.config`](QLGYM.GUI/App.config), sửa mục `GymContext` trong `<connectionStrings>`. Ví dụ sau dùng SQL Server Express trên máy hiện tại, cơ sở dữ liệu thử nghiệm `QLGym_Demo` và xác thực Windows.

```xml
<add name="GymContext"
     connectionString="Data Source=.\SQLEXPRESS;Initial Catalog=QLGym_Demo;Integrated Security=True;MultipleActiveResultSets=True;App=EntityFramework"
     providerName="System.Data.SqlClient" />
```

Đổi `Data Source` thành tên instance SQL Server đang chạy. Nếu máy dùng instance mặc định, có thể đặt `Data Source=localhost`.

Mở **Tools → NuGet Package Manager → Package Manager Console**, rồi chạy lệnh sau để tạo cơ sở dữ liệu, áp dụng migrations và nạp dữ liệu mẫu. Màn hình đăng nhập kiểm tra cơ sở dữ liệu đã tồn tại trước khi tìm tài khoản.

```powershell
Update-Database -ProjectName QLGYM.DAL -StartUpProjectName QLGYM.GUI -ConnectionStringName GymContext -Verbose
```

### 4. Khởi động ứng dụng

Nhấn **F5** trong Visual Studio để mở màn hình đăng nhập.

## Dùng thử với dữ liệu mẫu

Migration nạp sẵn hội viên, gói tập, huấn luyện viên, giao dịch và lượt check-in trên cơ sở dữ liệu mới. Các tài khoản demo dùng chung mật khẩu `123`.

| Vai trò | Tên đăng nhập | Màn hình có thể thử |
| --- | --- | --- |
| Quản trị viên | `admin1` hoặc `admin2` | Quản lý tài khoản và dashboard |
| Nhân viên | `staff` | Hội Viên, Đăng Ký DV và Check-In |
| Huấn luyện viên | `hlv1` | Lịch làm việc và chi tiết buổi tập |

**Thử một lượt đăng ký gói tập.** Đăng nhập bằng `staff`, mở **Đăng Ký DV**, chọn hội viên mẫu và gói tập, rồi ghi nhận thanh toán. Mở **Check-In** để thử ghi giờ vào và giờ ra cho hội viên có gói còn hiệu lực.

## Kiến trúc và công nghệ

```mermaid
flowchart LR
    GUI["QLGYM.GUI<br/>Windows Forms"] --> BUS["QLGYM.BUS<br/>Dịch vụ nghiệp vụ"]
    GUI --> DAL["QLGYM.DAL<br/>Entity Framework 6"]
    BUS --> DAL
    DAL --> DB[("SQL Server")]
```

| Project | Nền tảng | Mã nguồn chính |
| --- | --- | --- |
| [`QLGYM.GUI`](QLGYM.GUI/) | .NET Framework 4.8 | Màn hình WinForms, thành phần giao diện ReaLTaiizor và webcam qua AForge.Video.DirectShow. |
| [`QLGYM.BUS`](QLGYM.BUS/) | .NET Framework 4.7.2 | Các dịch vụ hội viên, gói tập, đăng ký, thiết bị và báo cáo. |
| [`QLGYM.DAL`](QLGYM.DAL/) | .NET Framework 4.7.2 | Mô hình dữ liệu, `GymContext`, migrations và dữ liệu mẫu qua Entity Framework 6.5.1. |

## Xử lý lỗi thường gặp

- **Không kết nối được cơ sở dữ liệu**. Kiểm tra dịch vụ SQL Server, tên instance, tên cơ sở dữ liệu và quyền của tài khoản Windows. Nếu vừa đổi chuỗi kết nối, hãy build lại `QLGYM.GUI`.
- **Thiếu bảng hoặc cột**. Chạy lại `Update-Database` với đúng startup project và chuỗi kết nối để áp dụng migrations đã có trong repo.
- **Không tìm thấy tài khoản demo**. Kiểm tra ứng dụng đang trỏ đúng cơ sở dữ liệu vừa khởi tạo. Seed chỉ thêm các tài khoản mẫu khi bảng người dùng trống.
- **Không tìm thấy camera**. Kiểm tra Windows đã nhận webcam và cấp quyền camera cho ứng dụng desktop.

[`QLGYM.DAL/Migrations/Configuration.cs`](QLGYM.DAL/Migrations/Configuration.cs) chứa logic tạo dữ liệu mẫu. [`SampleData.sql`](SampleData.sql) và [`ResetDatabase.ps1`](ResetDatabase.ps1) có thao tác xóa dữ liệu hoặc hạ phiên bản schema, nên chỉ sử dụng trên cơ sở dữ liệu thử nghiệm có thể tạo lại.
