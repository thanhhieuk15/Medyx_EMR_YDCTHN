using Medyx_EMR_BCA.ApiAssets.QueryParameters;

namespace Medyx_EMR.ApiAssets.QueryParameters
{
    public class BenhAnPhieuGayMeTeCParameters : QueryStringParameters
    {
        public BenhAnPhieuGayMeTeCParameters()
        {
        }
        public string MaPhieu { get; set; }
        public string Loai { get; set; }
        public int? STT { get; set; }
        public bool? getModelNull { get; set; }
    }
}
