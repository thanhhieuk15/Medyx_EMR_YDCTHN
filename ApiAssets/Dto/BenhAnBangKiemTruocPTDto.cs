using Medyx_EMR.ApiAssets.Models;
using Medyx_EMR_BCA.ApiAssets.Dto;

namespace Medyx_EMR.ApiAssets.Dto
{
    public class BenhAnBangKiemTruocPTDto:BenhAnBangKiemTruocPT
    {
        public DmnhanVienDto DDDungCuDto { get; set; }
        public DmnhanVienDto DDKhoaLamSangDto { get; set; }
    }
}
