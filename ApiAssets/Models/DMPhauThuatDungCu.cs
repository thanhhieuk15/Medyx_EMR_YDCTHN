using System;

namespace Medyx_EMR.ApiAssets.Models
{
    public class DMPhauThuatDungCu
    {
        public string MaDC { get; set; }
        public string TenDC { get; set; }
        public string MaMay { get; set; }
        public bool? Huy { get; set; }
        public DateTime? NgaySD { get; set; }
        public string NguoiSD { get; set; }
        public string MaDVT { get; set; }
        public string GhiChu { get; set; }
    }
}
