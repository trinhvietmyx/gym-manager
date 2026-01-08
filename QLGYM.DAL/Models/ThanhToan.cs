namespace QLGYM.DAL
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ThanhToan")]
    public partial class ThanhToan
    {
        public int ThanhToanId { get; set; }

        public int DangKyId { get; set; }

        public int? NguoiDungId { get; set; }

        public decimal SoTien { get; set; }

        [StringLength(100)]
        public string HinhThuc { get; set; }

        public DateTime? NgayThanhToan { get; set; }

        [StringLength(200)]
        public string GhiChu { get; set; }

        public virtual DangKy DangKy { get; set; }

        public virtual NguoiDung NguoiDung { get; set; }
    }
}
