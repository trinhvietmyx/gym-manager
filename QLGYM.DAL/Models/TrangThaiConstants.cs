namespace QLGYM.DAL.Constants
{
    /// <summary>
    /// Các trạng thái cho bảng DangKy
    /// </summary>
    public static class TrangThaiDangKy
    {
        public const string ChuaThanhToan = "Chưa thanh toán";
        public const string DangHieuLuc = "Đang hiệu lực";
        public const string HoatDong = "Hoạt động"; // Alias for DangHieuLuc (for backward compatibility)
        public const string TamDung = "Tạm dừng";
        public const string HetHan = "Hết hạn";
        public const string DaHuy = "Đã hủy";
    }

    /// <summary>
    /// Các trạng thái cho bảng HoiVien
    /// </summary>
    public static class TrangThaiHoiVien
    {
        public const string HoatDong = "Hoạt động";
        public const string NgungHoatDong = "Ngừng hoạt động";
        public const string DaXoa = "Đã xóa";
    }

    /// <summary>
    /// Các trạng thái cho bảng NguoiDung
    /// </summary>
    public static class TrangThaiNguoiDung
    {
        public const string HoatDong = "Hoạt động";
        public const string NgungHoatDong = "Ngừng hoạt động";
    }

    /// <summary>
    /// Các trạng thái cho bảng HuanLuyenVien
    /// </summary>
    public static class TrangThaiHuanLuyenVien
    {
        public const string HoatDong = "Hoạt động";
        public const string NgungHoatDong = "Ngừng hoạt động";
    }

    /// <summary>
    /// Các loại thành viên
    /// </summary>
    public static class LoaiThanhVien
    {
        public const string VIP = "VIP";
        public const string Standard = "Standard";
        public const string Trial = "Trial";
    }

    /// <summary>
    /// Các hình thức thanh toán
    /// </summary>
    public static class HinhThucThanhToan
    {
        public const string TienMat = "Tiền mặt";
        public const string ChuyenKhoan = "Chuyển khoản";
        public const string TheATM = "Thẻ ATM";
        public const string Momo = "Momo";
        public const string ZaloPay = "ZaloPay";
    }
}
