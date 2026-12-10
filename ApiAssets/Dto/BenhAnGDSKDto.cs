using Medyx_EMR.ApiAssets.Models;
using Medyx_EMR_BCA.ApiAssets.Dto;

namespace Medyx_EMR.ApiAssets.Dto
{
    public class BenhAnGDSKDto : BenhAnGDSK
    {
        public DmnhanVienDto NguoiVaoVienDto { get; set; }
        public DmnhanVienDto NguoiNamVienDto { get; set; }
        public DmnhanVienDto NguoiRaVienDto { get; set; }
    }
}
