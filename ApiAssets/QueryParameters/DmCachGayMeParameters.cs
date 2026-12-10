using System.ComponentModel.DataAnnotations.Schema;

namespace Medyx_EMR.ApiAssets.QueryParameters
{
    public class DmCachGayMeParameters
    {
        public DmCachGayMeParameters()
        {
        }
        public string MaCGM { get; set; }
        public string TenCGM { get; set; }
        public string PP_VO_CAM { get; set; }
    }

    public class DMDungCuMoParameters
    {
        public DMDungCuMoParameters()
        {
        }
        public string MaDC { get; set; }
        public string TenDC { get; set; }
    }
    public class DMKetQuaTTDDParameters
    {
        public DMKetQuaTTDDParameters()
        {
        }
        public int? MaKQ { get; set; }
        public string TenKQ { get; set; }
        public int? Loai { get; set; }

    }
}
