using Medyx.ApiAssets.Models.Interface;
using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.SqlTypes;

namespace Medyx_EMR.ApiAssets.Models
{
    [Table("BenhAn_DanhGiaTTDD")]
    public class BenhAnDanhGiaTTDD : ITrackable, ITrackableIDBA
    {
        public decimal Idba { get; set; }
        public string MaBa { get; set; }
        public string MaBn { get; set; }
        public int STT { get; set; }
        public int STTKhoa { get; set; }
        public decimal? ChieuCao { get; set; }
        public decimal? CanNangTruoc { get; set; }
        public decimal? CanNangSau { get; set; }
        public decimal? ChuViVongCanhTay { get; set; }
        public decimal? Albumin { get; set; }
        public decimal? Protein { get; set; }
        public int? SutCan { get; set; }
        public int? LuongAn { get; set; }
        public int? BenhLy { get; set; }
        public int? DuongNuoiAn { get; set; }
        public bool? HoiChanDD { get; set; }
        public int? TaiDanhGia { get; set; }
        public string KQDGTTDDBMI { get; set; }
        public int? MucDoTTDDBMI { get; set; }
        public string KQDGTTDDCanNangChieuCao { get; set; }
        public int? MucDoTTDDCanNangChieuCao { get; set; }
        public string KQDGTTDDChieuCaoTuoi { get; set; }
        public int? MucDoTTDDChieuCaoTuoi { get; set; }
        public string KQDGTTDDCanNangTuoi { get; set; }
        public int? MucDoTTDDCanNangTuoi { get; set; }
        public string KQDGTTDDAlbumin { get; set; }
        public int? MucDoTTDDAlbumin { get; set; }
        public string KQDGTTDDProtein { get; set; }
        public int? MucDoTTDDProtein { get; set; }
        public int? KetLuanTTDD { get; set; }
        public int? LanDanhGia { get; set; }
        public string DeNghiCanThiep { get; set; }
        public int? TocDoTangCan { get; set; }
        public string BSDieuTri { get; set; }
        public string MaKhoa { get; set; }
        public string GhiChu { get; set; }
        public string ChanDoan { get; set; }
        public string MaCDAn { get; set; }
        public decimal? CanNangTruocMangThai { get; set; }
        public DateTime? CSTuNgay { get; set; }
        public DateTime? CSDenNgay { get; set; }
        public DateTime? NgayDG { get; set; }
        public int? TuoiThaiTheo { get; set; }
        public decimal? Cannang { get; set; }
        public int? Phu { get; set; }
        public bool? TeoCo { get; set; }
        public string Nhi { get; set; }
        public bool? GiamCan6Thang { get; set; }
        public bool? AnKem3Thang { get; set; }
        public bool? kinhCuoi { get; set; }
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
