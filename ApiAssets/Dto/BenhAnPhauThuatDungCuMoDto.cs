using Medyx_EMR.ApiAssets.Models;
using Medyx_EMR_BCA.ApiAssets.Dto;

namespace Medyx_EMR.ApiAssets.Dto
{
    public class BenhAnPhauThuatDungCuMoDto:BenhAnPhauThuatDungCuMo
    {
        public DmthuocDonvitinhDto DonVi { get; set; }
        public DMPhauThuatDungCuDto DungCu { get; set; }
    }
}
