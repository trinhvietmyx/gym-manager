using QLGYM.DAL;
using QLGYM.DAL.Constants;
using System;
using System.Linq;

namespace QLGYM.BUS
{
    public class RegistrationService
    {
        // FIXED: Removed private _context field to prevent resource leak

        public DateTime CalculateEndDate(DateTime startDate, int packageId)
        {
            using (var context = new GymContext())
            {
                var package = context.GoiTaps.Find(packageId);
                if (package == null) return startDate;
                return startDate.AddDays(package.ThoiHanNgay);
            }
        }

        public bool RegisterNewPackage(DangKy registration, ThanhToan payment)
        {
            using (var context = new GymContext())
            {
                using (var transaction = context.Database.BeginTransaction())
                {
                    try
                    {
                        // 1. Add Registration
                        context.DangKies.Add(registration);
                        context.SaveChanges(); // Save to get the generated ID

                        // 2. Link Payment to Registration
                        payment.DangKyId = registration.DangKyId;
                        payment.NgayThanhToan = DateTime.Now;
                        context.ThanhToans.Add(payment);
                        context.SaveChanges();

                        transaction.Commit();
                        return true;
                    }
                    catch (Exception)
                    {
                        transaction.Rollback();
                        return false;
                    }
                }
            }
        }
    }
}
