# Quản lý phòng gym

Ứng dụng desktop tiếng Việt dành cho quản trị viên, nhân viên và huấn luyện viên. Ứng dụng quản lý hồ sơ hội viên, đăng ký gói tập, thanh toán, lịch tập, lượt ra vào và thiết bị phòng gym.

## Chức năng

| Phân hệ | Chức năng |
| --- | --- |
| Hội viên | Quản lý hồ sơ, ảnh hội viên và tra cứu thông tin đăng ký. |
| Gói tập và thanh toán | Quản lý gói tập, đăng ký dịch vụ, phân công huấn luyện viên và ghi nhận thanh toán. |
| Huấn luyện viên | Quản lý hồ sơ, xem lịch làm việc và chi tiết buổi tập. |
| Check-in | Ghi nhận giờ vào, giờ ra và hỗ trợ đối chiếu ảnh hội viên qua webcam. |
| Thiết bị | Quản lý loại thiết bị, từng thiết bị, tình trạng và lịch sử bảo trì. |
| Báo cáo | Xem số liệu tổng quan, lọc báo cáo doanh thu và xuất CSV hoặc HTML. |
| Tài khoản | Đăng nhập theo vai trò và quản lý tài khoản bằng quyền quản trị viên. |

## Công nghệ và cấu trúc

Dự án sử dụng C#, Windows Forms, SQL Server và Entity Framework 6.5.1. Giao diện sử dụng ReaLTaiizor. Tính năng webcam dùng AForge.Video.DirectShow.

| Project | Nền tảng | Vai trò |
| --- | --- | --- |
| [`QLGYM.GUI`](QLGYM.GUI/) | .NET Framework 4.8 | Màn hình, điều hướng và tương tác người dùng. |
| [`QLGYM.BUS`](QLGYM.BUS/) | .NET Framework 4.7.2 | Các dịch vụ nghiệp vụ. |
| [`QLGYM.DAL`](QLGYM.DAL/) | .NET Framework 4.7.2 | Mô hình dữ liệu, `GymContext` và migrations. |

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

Nếu Visual Studio báo lỗi khi mở `.slnx`, cập nhật Visual Studio hoặc dùng .NET 10 SDK để tạo solution `.sln` cục bộ chứa cùng ba project. Sau đó mở `QLGymLocal.sln` và thực hiện lại các bước trên.

```powershell
dotnet new sln --format sln -n QLGymLocal
dotnet sln QLGymLocal.sln add QLGYM.DAL/QLGYM.DAL.csproj QLGYM.BUS/QLGYM.BUS.csproj QLGYM.GUI/QLGYM.GUI.csproj
```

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

### 4. Chạy ứng dụng và đăng nhập

Nhấn **F5** trong Visual Studio. Trên cơ sở dữ liệu mới đã được nạp dữ liệu mẫu, có thể dùng các tài khoản sau.

| Vai trò | Tên đăng nhập | Mật khẩu demo |
| --- | --- | --- |
| Quản trị viên | `admin1` hoặc `admin2` | `123` |
| Nhân viên | `staff` | `123` |
| Huấn luyện viên | `hlv1` | `123` |

Để thử luồng nghiệp vụ, đăng nhập bằng `staff`, mở danh sách hội viên, chọn một hội viên mẫu rồi vào **Đăng ký dịch vụ** để chọn gói tập và ghi nhận thanh toán. Đăng nhập bằng `hlv1` để xem màn hình lịch làm việc của huấn luyện viên.

## Xử lý lỗi thường gặp

- **Không kết nối được cơ sở dữ liệu**. Kiểm tra dịch vụ SQL Server, tên instance, tên cơ sở dữ liệu và quyền của tài khoản Windows. Nếu vừa đổi chuỗi kết nối, hãy build lại `QLGYM.GUI`.
- **Thiếu bảng hoặc cột**. Chạy lại `Update-Database` với đúng startup project và chuỗi kết nối để áp dụng migrations đã có trong repo.
- **Không tìm thấy tài khoản demo**. Kiểm tra ứng dụng đang trỏ đúng cơ sở dữ liệu vừa khởi tạo. Seed chỉ thêm các tài khoản mẫu khi bảng người dùng trống.
- **Không tìm thấy camera**. Kiểm tra Windows đã nhận webcam và cấp quyền camera cho ứng dụng desktop.

[`QLGYM.DAL/Migrations/Configuration.cs`](QLGYM.DAL/Migrations/Configuration.cs) chứa logic tạo dữ liệu mẫu. [`SampleData.sql`](SampleData.sql) và [`ResetDatabase.ps1`](ResetDatabase.ps1) có thao tác xóa dữ liệu hoặc hạ phiên bản schema, nên chỉ sử dụng trên cơ sở dữ liệu thử nghiệm có thể tạo lại.
