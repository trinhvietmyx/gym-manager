namespace QLGYM.DAL
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("HuanLuyenVien")]
    public partial class HuanLuyenVien
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public HuanLuyenVien()
        {
            DangKies = new HashSet<DangKy>();
        }

        [Key]
        public int HLVId { get; set; }

        [Required]
        [StringLength(50)]
        public string TenHLV { get; set; }

        [Required]
        [StringLength(50)]
        public string ChuyenMonChinh { get; set; }

        [Required]
        [StringLength(11)]
        public string SoDienThoai { get; set; }

        public decimal? LuongTheoGio { get; set; }

        [StringLength(10)]
        public string TrangThai { get; set; }

        [StringLength(255)]
        public string AnhDaiDien { get; set; }

        public byte[] ImageData { get; set; }

        [StringLength(10)]
        public string GioiTinh { get; set; }

        /// <summary>
        /// Link to NguoiDung for login (nullable - some trainers may not have account)
        /// </summary>
        public int? NguoiDungId { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<DangKy> DangKies { get; set; }

        [ForeignKey("NguoiDungId")]
        public virtual NguoiDung NguoiDung { get; set; }
    }
}
