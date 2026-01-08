namespace QLGYM.DAL
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("LichTap")]
    public partial class LichTap
    {
        [Key]
        public int LichTapId { get; set; }

        public int DangKyId { get; set; }

        /// <summary>
        /// Thứ trong tuần: 2=Thứ 2, 3=Thứ 3, ..., 8=Chủ nhật
        /// </summary>
        public int ThuTrongTuan { get; set; }

        /// <summary>
        /// Giờ bắt đầu buổi tập
        /// </summary>
        public TimeSpan GioBatDau { get; set; }

        /// <summary>
        /// Giờ kết thúc buổi tập
        /// </summary>
        public TimeSpan GioKetThuc { get; set; }

        [StringLength(200)]
        public string GhiChu { get; set; }

        // Navigation properties
        public virtual DangKy DangKy { get; set; }
        
        public int HuanLuyenVienId { get; set; }
        public virtual HuanLuyenVien HuanLuyenVien { get; set; }
    }
}
