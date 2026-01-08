using QLGYM.DAL;

namespace QLGYM.GUI
{
    public static class Session
    {
        public static NguoiDung CurrentUser { get; set; }

        public static int CurrentNguoiDungId => CurrentUser?.NguoiDungId ?? 0;
        public static string CurrentHoTen => CurrentUser?.HoTen ?? "Guest";
        public static string CurrentVaiTro => CurrentUser?.VaiTro ?? "Staff";
    }
}
