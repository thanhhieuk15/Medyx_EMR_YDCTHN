using Medyx_EMR.ApiAssets.Models;
using Medyx_EMR_BCA.ApiAssets.Dto;

namespace Medyx_EMR.ApiAssets.Dto
{
    public class BenhAnTomTatMoDto:BenhAnTomTatMo
    {
        public DmnhanVienDto BsiGayMe { get; set; }
        public DmnhanVienDto TruongKhoaDto { get; set; }
        public DmnhanVienDto GiamDocDto { get; set; }
        public DmnhanVienDto PhauThuanVienDto { get; set; }
    }
}
