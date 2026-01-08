namespace QLGYM.DAL
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("LoaiThietBi")]
    public partial class LoaiThietBi
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public LoaiThietBi()
        {
            ChiTietThietBis = new HashSet<ChiTietThietBi>();
        }

        public int LoaiThietBiId { get; set; }

        [Required]
        [StringLength(150)]
        public string TenLoai { get; set; }

        [StringLength(500)]
        public string MoTa { get; set; }

        [Column(TypeName = "date")]
        public DateTime? NgayMuaLoat { get; set; }

        [StringLength(500)]
        public string GhiChu { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ChiTietThietBi> ChiTietThietBis { get; set; }
    }
}
