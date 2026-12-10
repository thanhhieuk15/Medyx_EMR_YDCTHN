using Medyx_EMR.ApiAssets.Models;
using Medyx_EMR_BCA.ApiAssets.Dto;

namespace Medyx_EMR.ApiAssets.Dto
{
    public class BenhAnDanhGiaTTDDDto: BenhAnDanhGiaTTDD
    {
        public DmnhanVienDto BSDieuTriDto { get; set; }
    }
}
