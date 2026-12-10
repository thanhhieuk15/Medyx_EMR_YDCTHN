using System;

namespace Medyx_EMR.ApiAssets.Dto
{
    public sealed class ChamSocCoQuanDto
    {
        public decimal Idba { get; set; }
        public DateTime? TuNgay { get; set; }
        public DateTime? DenNgay { get; set; }
        public string TenCQ { get; set; }
        public string GiaTri { get; set; }
        public int STT { get; set; }
        public int STTPhieuChamSoc { get; set; }
        public int STTKhoa { get; set; }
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
