namespace QLGYM.DAL
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("GoiTap")]
    public partial class GoiTap
    {
        public GoiTap()
        {
            DangKies = new HashSet<DangKy>();
        }

        public int GoiTapId { get; set; }

        [Required]
        [StringLength(50)]
        public string TenGoi { get; set; }

        [StringLength(200)]
        public string MoTa { get; set; }

        public decimal Gia { get; set; }

        public int ThoiHanNgay { get; set; }

        public int? SoBuoiToiDa { get; set; }

        [StringLength(20)]
        public string LoaiGoi { get; set; }

        public virtual ICollection<DangKy> DangKies { get; set; }
    }
}
