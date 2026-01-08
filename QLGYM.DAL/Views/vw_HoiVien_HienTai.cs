namespace QLGYM.DAL
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class vw_HoiVien_HienTai
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int HoiVienId { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string HoTen { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(11)]
        public string SoDienThoai { get; set; }

        [StringLength(100)]
        public string Email { get; set; }

        [Column(TypeName = "date")]
        public DateTime? NgaySinh { get; set; }

        [StringLength(5)]
        public string GioiTinh { get; set; }

        [Key]
        [Column(Order = 3)]
        [StringLength(50)]
        public string GoiDangKy { get; set; }

        [Key]
        [Column(Order = 4, TypeName = "date")]
        public DateTime NgayBatDau { get; set; }

        [Key]
        [Column(Order = 5, TypeName = "date")]
        public DateTime NgayHetHan { get; set; }

        [StringLength(50)]
        public string HLVPhuTrach { get; set; }

        [StringLength(20)]
        public string TrangThai { get; set; }
    }
}
