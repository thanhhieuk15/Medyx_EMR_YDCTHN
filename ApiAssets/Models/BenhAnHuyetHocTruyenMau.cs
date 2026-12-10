using Medyx.ApiAssets.Models.Interface;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Medyx_EMR.ApiAssets.Models
{
    //[Table("BenhAn_HuyetHocTruyenMau")]
    public class BenhAnHuyetHocTruyenMau : ITrackable, ITrackableIDBA
    {

        public decimal Idba { get; set; }
        public string MaBa { get; set; }
        public string MaBn { get; set; }
        public string TinhThanNguoiBenh { get; set; }
        public string HinhDangTuThe { get; set; }
        public string DaNiemMac { get; set; }
        public string TrieuChunngXuatHuyet { get; set; }
        public string HeThong { get; set; }
        public string TrieuChungPhu { get; set; }
        public string TuyenGiap { get; set; }
        public string KichThuocGan { get; set; }
        public string MatDoGan { get; set; }
        public string BoGan { get; set; }
        public string MatGan { get; set; }
        public string DauGan { get; set; }
        public string KichThuocLach { get; set; }
        public string MatDoLach { get; set; }
        public string BoLach { get; set; }
        public string MatGanLach { get; set; }
        public string DauLach { get; set; }
        public string ViTriHach { get; set; }
        public string KichThuocHach { get; set; }
        public string SoLuong { get; set; }
        public string DoDiDong { get; set; }
        public string DauHach { get; set; }
        public string HuyetDo { get; set; }
        public string TuyDo { get; set; }
        public string SinhThietTuy { get; set; }
        public string SinhThietHach { get; set; }
        public string DongMauToanBo { get; set; }
        public string DHYTDongMau { get; set; }
        public string DienDiHST { get; set; }
        public string NhiemSacThe { get; set; }
        public string NhomMau { get; set; }
        public string CoombsTest { get; set; }
        public string KhangTheBatThuong { get; set; }
        public string SinhHoa { get; set; }
        public string GPB { get; set; }
        public string ViSinh { get; set; }
        public string XQuang { get; set; }
        public string TimMach { get; set; }
        public string CacPhanUngTM { get; set; }
        public string KhoiHongCau { get; set; }
        public string HongCauRua { get; set; }
        public string KhoiTieuCau { get; set; }
        public string KhoiBachCauHat { get; set; }
        public string HuyetTuong { get; set; }
        public string HuyetTTDongLanh { get; set; }
        public string Tua { get; set; }
        public string TruyenMauToanPhan { get; set; }
        public byte? CacPhanUngTruyenMau { get; set; }
        public bool? Huy { get; set; }
        public string MaMay { get; set; }
        public DateTime? NgayLap { get; set; }
        public string NguoiLap { get; set; }
        public DateTime? NgaySd { get; set; }
        public string NguoiSd { get; set; }
        public DateTime? NgayHuy { get; set; }
        public string NguoiHuy { get; set; }
    }
}
