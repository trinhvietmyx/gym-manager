namespace QLGYM.DAL
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ChiTietThietBi")]
    public partial class ChiTietThietBi
    {
        [Key]
        public int ThietBiId { get; set; }

        [StringLength(8)]
        public string MaThietBi { get; set; }

        public int LoaiThietBiId { get; set; }

        [Required]
        [StringLength(20)]
        public string TinhTrang { get; set; }

        [Column(TypeName = "date")]
        public DateTime NgayNhap { get; set; }

        [Column(TypeName = "date")]
        public DateTime? NgayMuaThucTe { get; set; }

        [StringLength(500)]
        public string GhiChu { get; set; }

        public virtual LoaiThietBi LoaiThietBi { get; set; }
    }
}
