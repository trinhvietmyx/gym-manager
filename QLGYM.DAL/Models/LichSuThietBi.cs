namespace QLGYM.DAL
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("LichSuThietBi")]
    public partial class LichSuThietBi
    {
        [Key]
        public int LichSuId { get; set; }

        public int? ThietBiId { get; set; }

        [Required]
        [StringLength(50)]
        public string MaThietBi { get; set; }

        public int LoaiThietBiId { get; set; }

        [Required]
        [StringLength(30)]
        public string HanhDong { get; set; }

        [StringLength(20)]
        public string TrangThaiCu { get; set; }

        [StringLength(20)]
        public string TrangThaiMoi { get; set; }

        public int SoLuong { get; set; }

        [StringLength(500)]
        public string LyDo { get; set; }

        [Required]
        [StringLength(100)]
        public string NguoiThucHien { get; set; }

        [Column(TypeName = "datetime2")]
        public DateTime ThoiGian { get; set; }
    }
}
