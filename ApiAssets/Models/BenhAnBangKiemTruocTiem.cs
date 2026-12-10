using Medyx.ApiAssets.Models.Interface;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Medyx_EMR.ApiAssets.Models
{
    [Table("BenhAn_BangKiemTruocTiem")]
    public class BenhAnBangKiemTruocTiem : ITrackable, ITrackableIDBA
    {
        public decimal Idba { get; set; }
        public string MaBa { get; set; }
        public string MaBn { get; set; }
        public int STTKhoa { get; set; }
        public int STT { get; set; }
        public int TuoiThai { get; set; }
        public bool? HbsAg { get; set; }
        public bool? KQ { get; set; }
        public bool? SKChuaOn { get; set; }
        public bool? Sot { get; set; }
        public bool? Khoc { get; set; }
        public bool? Da { get; set; }
        public bool? Bu { get; set; }
        public bool? TuoiThai28 { get; set; }
        public bool? TuoiThai34 { get; set; }
        public bool? HIV { get; set; }
        public bool? ChongChiDinh { get; set; }
        public string CoChongChiDinh { get; set; }
        public bool? Kham { get; set; }
        public string ChuyenKhoa { get; set; }
        public string LyDo { get; set; }
        public string KetQua { get; set; }
        public DateTime? NgaySL { get; set; }
        public string NguoiSL { get; set; }
        public DateTime? NgaySinh { get; set; }
        public string KetLuan { get; set; }
        public string HoTenBo { get; set; }
        public string CanNang { get; set; }
        public string NhietDo { get; set; }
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
