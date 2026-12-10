using Medyx.ApiAssets.Models.Interface;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Medyx_EMR.ApiAssets.Models
{
    [Table("BenhAn_PhauThuat_PhieuKKDC")]
    public class BenhAnPhauThuatPhieuKKDC : ITrackable, ITrackableIDBA
    {
        public decimal Idba { get; set; }
        public string MaBa { get; set; }
        public string MaBn { get; set; }
        public int? STT { get; set; }
        public int? STTKhoa { get; set; }
        public DateTime? NgayKK { get; set; }
        public string NguoiKK { get; set; }
        public string BSMo { get; set; }
        public bool? Huy { get; set; }
        public string MaMay { get; set; }
        public DateTime? NgayLap { get; set; }
        public string NguoiLap { get; set; }
        public DateTime? NgaySd { get; set; }
        public string NguoiSd { get; set; }
        public DateTime? NgayHuy { get; set; }
        public string NguoiHuy { get; set; }
        public string DungCuThayDoi { get; set; }
    }
}
