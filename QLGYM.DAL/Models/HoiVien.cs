namespace QLGYM.DAL
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("HoiVien")]
    public partial class HoiVien
    {
       // [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public HoiVien()
        {
            DangKies = new HashSet<DangKy>();
            CheckIns = new HashSet<CheckIn>();
        }

        public int HoiVienId { get; set; }

        [Required]
        [StringLength(50)]
        public string HoTen { get; set; }

        [Required]
        [StringLength(11)]
        public string SoDienThoai { get; set; }

        [StringLength(100)]
        public string Email { get; set; }

        [Column(TypeName = "date")]
        public DateTime? NgaySinh { get; set; }

        [StringLength(5)]
        public string GioiTinh { get; set; }

        [Column(TypeName = "date")]
        public DateTime? NgayDangKy { get; set; }

        [StringLength(10)]
        public string TrangThai { get; set; }

        // === NEW FIELDS ===
        [StringLength(200)]
        public string DiaChi { get; set; }

        [StringLength(50)]
        public string NgheNghiep { get; set; }

        [StringLength(20)]
        public string LoaiThanhVien { get; set; }  // VIP, Standard, Trial

        [StringLength(50)]
        public string MaVanTay { get; set; }

        [StringLength(500)]
        public string GhiChu { get; set; }

        [StringLength(250)]
        public string AnhDaiDien { get; set; } // Path to face image

        public byte[] ImageData { get; set; } // Binary image data for face recognition/avatar

        //[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<DangKy> DangKies { get; set; }

        //[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CheckIn> CheckIns { get; set; }
    }
}
