using Medyx.ApiAssets.Models.Interface;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Medyx_EMR.ApiAssets.Models
{
    [Table("BenhAn_BangKiemTruocPT")]
    public class BenhAnBangKiemTruocPT : ITrackable, ITrackableIDBA
    {
        public decimal Idba { get; set; }
        public string MaBa { get; set; }
        public string MaBn { get; set; }
        public int? STTKhoa { get; set; }
        public int? STT { get; set; }
        public bool? VeSinhVungMo { get; set; }
        public string VeSinhVungMo_GC { get; set; }
        public bool? DanhDauVungMo { get; set; }
        public string DanhDauVungMo_GC { get; set; }
        public bool? ThaoTrangSuc { get; set; }
        public string ThaoTrangSuc_GC { get; set; }
        public bool? CatMongTay { get; set; }
        public string CatMongTay_GC { get; set; }
        public bool? BuocToc { get; set; }
        public string BuocToc_GC { get; set; }
        public bool? Thut { get; set; }
        public string Thut_GC { get; set; }
        public bool? NhinAn { get; set; }
        public string NhinAn_GC { get; set; }
        public bool? DeoVongTen { get; set; }
        public string DeoVongTen_GC { get; set; }
        public string ThuocDungTruocMo { get; set; }
        public string SuDungLuc { get; set; }
        public bool? TB { get; set; }
        public bool? TM { get; set; }
        public string DDDungCu { get; set; }
        public string DDKhoaLS { get; set; }
        public bool? Huy { get; set; }
        public string MaMay { get; set; }
        public DateTime? NgayLap { get; set; }
        public string NguoiLap { get; set; }
        public DateTime? NgaySd { get; set; }
        public string NguoiSd { get; set; }
        public DateTime? NgayHuy { get; set; }
        public string NguoiHuy { get; set; }
    }
}
