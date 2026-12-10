using Medyx_EMR_BCA.ApiAssets.QueryParameters;

namespace Medyx_EMR.ApiAssets.QueryParameters
{
    public class BenhAnNhanDinhBDVVParameters : QueryStringParameters
    {
        public BenhAnNhanDinhBDVVParameters()
        {
        }
        public decimal? Idba { get; set; }
        public int? STT { get; set; }
        public bool? getModelNull { get; set; }

    }
}
