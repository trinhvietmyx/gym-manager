namespace QLGYM.DAL
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("DangKy")]
    public partial class DangKy
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public DangKy()
        {
            ThanhToans = new HashSet<ThanhToan>();
            LichTaps = new HashSet<LichTap>();
        }

        public int DangKyId { get; set; }

        public int HoiVienId { get; set; }

        public int GoiTapId { get; set; }

        public int? HLVId { get; set; }

        [Column(TypeName = "date")]
        public DateTime NgayBatDau { get; set; }

        [Column(TypeName = "date")]
        public DateTime NgayHetHan { get; set; }

        public int? SoBuoiDaDung { get; set; }

        [StringLength(20)]
        public string TrangThai { get; set; }

        public DateTime? LanVaoCuoiCung { get; set; }

        public int? TongSoLanVao { get; set; }

        [Column(TypeName = "date")]
        public DateTime? NgayBatDauTamDung { get; set; }

        [StringLength(500)]
        public string GhiChu { get; set; }

        public virtual GoiTap GoiTap { get; set; }

        public virtual HuanLuyenVien HuanLuyenVien { get; set; }

        public virtual HoiVien HoiVien { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ThanhToan> ThanhToans { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<LichTap> LichTaps { get; set; }
    }
}
