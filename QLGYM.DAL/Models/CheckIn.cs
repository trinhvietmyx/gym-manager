namespace QLGYM.DAL
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("CheckIn")]
    public partial class CheckIn
    {
        [Key]
        public int CheckInId { get; set; }

        public int HoiVienId { get; set; }

        public DateTime ThoiGianVao { get; set; }

        public DateTime? ThoiGianRa { get; set; }

        [StringLength(200)]
        public string GhiChu { get; set; }

        public virtual HoiVien HoiVien { get; set; }
    }
}
