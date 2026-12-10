using Medyx.ApiAssets.Models.Interface;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Medyx_EMR.ApiAssets.Models
{
    [Table("BenhAn_NhanDinhBDVV")]
    public class BenhAnNhanDinhBDVV : ITrackable, ITrackableIDBA
    {
        public decimal Idba { get; set; }
        public string MaBa { get; set; }
        public string MaBn { get; set; }
        public int? STTKhoa { get; set; }
        public int? STT { get; set; }
        public bool? TienSuDiUng { get; set; }
        public string MoTaTSDU { get; set; }
        public bool? DanhGiaDau { get; set; }
        public string ViTri { get; set; }
        public string ThangDiemVAS { get; set; }
        public byte? TriGiac { get; set; }
        public string TriGiacKhac { get; set; }
        public byte? Da { get; set; }
        public string DaKhac { get; set; }
        public bool? Loet { get; set; }
        public string DanhGiaLoet { get; set; }
        public byte? KieuTho { get; set; }
        public string KieuThoKhac { get; set; }
        public byte? Ho { get; set; }
        public string HoKhac { get; set; }
        public byte? TimMach { get; set; }
        public string TimMachKhac { get; set; }
        public byte? An { get; set; }
        public string AnKhac { get; set; }
        public byte? KieuAn { get; set; }
        public string KieuAnKhac { get; set; }
        public byte? DaiTien { get; set; }
        public string DaiTienKhac { get; set; }
        public byte? TieuTien { get; set; }
        public string TieuTienKhac { get; set; }
        public byte? Nghe { get; set; }
        public string NgheKhac { get; set; }
        public byte? Noi { get; set; }
        public string NoiKhac { get; set; }
        public byte? Nhin { get; set; }
        public string NhinKhac { get; set; }
        public byte? VanDong { get; set; }
        public byte? VSCN { get; set; }
        public string VanDeKhac { get; set; }
        public DateTime? NgayDG { get; set; }
        public string NguoiDG { get; set; }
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
