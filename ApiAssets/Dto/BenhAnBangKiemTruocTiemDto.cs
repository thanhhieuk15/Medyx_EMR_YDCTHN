using Medyx_EMR.ApiAssets.Models;
using Medyx_EMR_BCA.ApiAssets.Dto;

namespace Medyx_EMR.ApiAssets.Dto
{
    public class BenhAnBangKiemTruocTiemDto: BenhAnBangKiemTruocTiem
    {
        public DmnhanVienDto NguoiSLDto { get; set; }
    }
}
