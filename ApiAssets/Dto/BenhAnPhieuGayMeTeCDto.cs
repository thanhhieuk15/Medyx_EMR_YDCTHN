using Medyx_EMR.ApiAssets.Models;
using Medyx_EMR_BCA.ApiAssets.Dto;

namespace Medyx_EMR.ApiAssets.Dto
{
    public class BenhAnPhieuGayMeTeCDto: BenhAnPhieuGayMeTeC
    {
        public DmthuocDto DmThuoc { get; set; }
        public DmthuocDonvitinhDto DmDonVi {  get; set; }
    }
}
