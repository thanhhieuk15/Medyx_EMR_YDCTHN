using Medyx.ApiAssets.Models.Interface;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Medyx_EMR.ApiAssets.Models
{
    //[Table("BenhAn_TamThan")]
    public partial class BenhAnTamThan : ITrackable, ITrackableIDBA
    {
        public decimal Idba { get; set; }
        public string MaBa { get; set; }
        public string MaBn { get; set; }
        public string ThanKinhSoNao { get; set; }
        public string DayMat { get; set; }
        public string VanDong { get; set; }
        public string TruongLucCo { get; set; }
        public string CamGiac { get; set; }
        public string PhanXa { get; set; }
        public string BieuHienChung { get; set; }
        public string HuongLucKhongGian { get; set; }
        public string HuongLucThoiGian { get; set; }
        public string HuongLucBanThan { get; set; }
        public string TinhCamCamXuc { get; set; }
        public string TriGiac { get; set; }
        public string HinhThuc { get; set; }
        public string NoiDung { get; set; }
        public string HoatDongCoYChi { get; set; }
        public string HoatDongBanNang { get; set; }
        public string TriNho_MayMoc { get; set; }
        public string TriNho_ThongHieu { get; set; }
        public string TriNang_PhanTich { get; set; }
        public string TriNang_TongHop { get; set; }
        public string ChuY { get; set; }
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
