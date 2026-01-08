using QLGYM.DAL;
using QLGYM.DAL.Constants;
using System;
using System.Linq;

namespace QLGYM.BUS
{
    public class AuthService
    {
        // FIXED: Removed private _context field to prevent resource leak

        public NguoiDung Login(string username, string password)
        {
            // NOTE: Using plaintext password as requested by user
            using (var context = new GymContext())
            {
                return context.NguoiDungs
                    .FirstOrDefault(u => u.TenDangNhap == username 
                                      && u.MatKhau == password 
                                      && u.TrangThai == TrangThaiNguoiDung.HoatDong);
            }
        }

        public bool ChangePassword(int userId, string oldPassword, string newPassword)
        {
            using (var context = new GymContext())
            {
                var user = context.NguoiDungs.Find(userId);
                if (user == null) return false;

                // Check old password (plaintext)
                if (user.MatKhau != oldPassword) return false;

                // Save new password (plaintext)
                user.MatKhau = newPassword;
                context.SaveChanges();
                return true;
            }
        }
    }
}
