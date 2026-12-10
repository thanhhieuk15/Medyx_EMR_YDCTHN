using Medyx_EMR.ApiAssets.Models;
using Medyx_EMR_BCA.ApiAssets.Dto;

namespace Medyx_EMR.ApiAssets.Dto
{
    public class BenhAnDanhGiaLoetDto:BenhAnDanhGiaLoet
    {
        public DmnhanVienDto NguoiDanhGiaDto { get; set; }
        public DmnhanVienDto NguoiCanThiepDto { get; set; }
    }
}
