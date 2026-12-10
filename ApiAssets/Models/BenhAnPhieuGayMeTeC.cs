using Medyx.ApiAssets.Models.Interface;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Medyx_EMR.ApiAssets.Models
{
    [Table("BenhAn_PhieuGay_MeTe_C")]
    public class BenhAnPhieuGayMeTeC 
    {
        public string MaPhieu { get; set; }
        public string Loai { get; set; }
        public string GiaTri { get; set; }
        public string DonVi { get; set; }
        public int? SoLuong { get; set; }
        public bool? Huy { get; set; }
        public DateTime? NgayLap { get; set; }
        public string NguoiLap { get; set; }
        public DateTime? NgaySD { get; set; }
        public string NguoiSD { get; set; }
        public DateTime? NgayNhap { get; set; }
        public int? STT { get; set; }
        public string MaMay { get; set; }
    }
}
