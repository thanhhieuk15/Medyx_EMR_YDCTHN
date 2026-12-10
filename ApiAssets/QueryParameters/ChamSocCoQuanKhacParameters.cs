using Medyx_EMR_BCA.ApiAssets.QueryParameters;

namespace Medyx_EMR.ApiAssets.QueryParameters
{
    public class ChamSocCoQuanKhacParameters : QueryStringParameters
    {
        public ChamSocCoQuanKhacParameters()
        {
        }
        public decimal? Idba { get; set; }
        public int STTPhieuChamSoc { get; set; }
        public bool? getModelNull { get; set; }

    }
}
