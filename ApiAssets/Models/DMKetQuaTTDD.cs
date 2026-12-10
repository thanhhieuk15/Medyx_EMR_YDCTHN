using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Medyx_EMR.ApiAssets.Models
{
    public class DMKetQuaTTDD
    {
        public int MaKQ { get; set; }
        public string TenKQ { get; set; }
        public int Loai { get; set; }
        public string MaMay { get; set; }
        public bool? Huy { get; set; }
        public DateTime? NgaySD { get; set; }
        public string NguoiSD { get; set; }
        public string GhiChu { get; set; }
        public decimal? NguongDG { get; set; }
    }
}
