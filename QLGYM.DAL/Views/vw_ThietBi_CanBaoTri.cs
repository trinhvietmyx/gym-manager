namespace QLGYM.DAL
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class vw_ThietBi_CanBaoTri
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int ThietBiId { get; set; }

        [StringLength(8)]
        public string MaThietBi { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(150)]
        public string TenThietBi { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(20)]
        public string TinhTrang { get; set; }

        [Key]
        [Column(Order = 3, TypeName = "date")]
        public DateTime NgayNhap { get; set; }

        [Column(TypeName = "date")]
        public DateTime? NgayMuaThucTe { get; set; }

        [StringLength(500)]
        public string GhiChu { get; set; }

        [StringLength(500)]
        public string MoTaLoai { get; set; }

        [Column(TypeName = "date")]
        public DateTime? NgayMuaLoat { get; set; }
    }
}
