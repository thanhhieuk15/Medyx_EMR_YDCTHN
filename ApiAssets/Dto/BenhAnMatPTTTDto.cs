using Medyx_EMR.ApiAssets.Models;
using Medyx_EMR_BCA.ApiAssets.Dto;
using System;

namespace Medyx_EMR.ApiAssets.Dto
{
    public sealed class BenhAnMatPTTTDto
    {
        public decimal Idba { get; set; }
        public int STT { get; set; }
        public DateTime? ThoiDiemPhauThuat { get; set; }
        public string LoaiPTTT { get; set; }
        public string NoiPhauThuat { get; set; }
        public string PhanLoai { get; set; }
        public DMLoaiPhauThuatTTMatDto TenLoaiPTTT { get; set; }
        public DMLoaiPhauThuatTTMatDto TenNoiPT { get; set; }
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
