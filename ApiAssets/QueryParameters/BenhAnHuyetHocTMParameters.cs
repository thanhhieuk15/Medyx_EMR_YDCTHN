using Medyx_EMR_BCA.ApiAssets.QueryParameters;

namespace Medyx_EMR.ApiAssets.QueryParameters
{
    public class BenhAnHuyetHocTMParameterss : QueryStringParameters
    {
        public BenhAnHuyetHocTMParameterss()
        {
        }
        public decimal? Idba { get; set; }
        public bool? getModelNull { get; set; }
    }
}
