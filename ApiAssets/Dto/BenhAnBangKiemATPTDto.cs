using Medyx_EMR.ApiAssets.Models;
using Medyx_EMR_BCA.ApiAssets.Dto;

namespace Medyx_EMR.ApiAssets.Dto
{
    public class BenhAnBangKiemATPTDto:BenhAnBangKiemATPT
    {
        public DmnhanVienDto PhauThuatVienDto { get; set; }
        public DmnhanVienDto BSGayMeDto { get; set; }
        public DmnhanVienDto KTVGayMeDto { get; set; }
        public DmnhanVienDto DieuDuongDungCuDto { get; set; }
    }
}
