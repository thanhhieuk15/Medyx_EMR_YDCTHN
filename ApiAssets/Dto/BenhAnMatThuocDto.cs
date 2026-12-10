using Medyx_EMR_BCA.ApiAssets.Dto;
using System;

namespace Medyx_EMR.ApiAssets.Dto
{
    public class BenhAnMatThuocDto
    {
        public decimal Idba { get; set; }
        public int STT { get; set; }
        public DateTime? ThoiGianSD { get; set; }
        public string Mat { get; set; }
        public string TenThuoc { get; set; }
        public string LieuDung { get; set; }
        public string GhiChu { get; set; }
        public DmthuocDto DmThuoc { get; set; }
    }
}
