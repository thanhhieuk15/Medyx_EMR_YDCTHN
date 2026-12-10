using Medyx.ApiAssets.Models.Interface;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Medyx_EMR.ApiAssets.Models
{
    [Table("BenhAn_DanhGiaNga")]
    public class BenhAnDanhGiaNga : ITrackable, ITrackableIDBA
    {
        public decimal Idba { get; set; }
        public string MaBa { get; set; }
        public string MaBn { get; set; }
        public int? STTKhoa { get; set; }
        public int? STT { get; set; }
        public bool? NgaTrong3Thang1 { get; set; }
        public bool? NgaTrong3Thang2 { get; set; }
        public bool? NgaTrong3Thang3 { get; set; }
        public bool? BenhKem1 { get; set; }
        public bool? BenhKem2 { get; set; }
        public bool? BenhKem3 { get; set; }
        public bool? TruyenDich1 { get; set; }
        public bool? TruyenDich2 { get; set; }
        public bool? TruyenDich3 { get; set; }
        public bool? TuDi1 { get; set; }
        public bool? TuDi2 { get; set; }
        public bool? TuDi3 { get; set; }
        public bool? DiHoTro1 { get; set; }
        public bool? DiHoTro2 { get; set; }
        public bool? DiHoTro3 { get; set; }
        public bool? DiVin1 { get; set; }
        public bool? DiVin2 { get; set; }
        public bool? DiVin3 { get; set; }
        public bool? DiBinhThuong1 { get; set; }
        public bool? DiBinhThuong2 { get; set; }
        public bool? DiBinhThuong3 { get; set; }
        public bool? DiYeu1 { get; set; }
        public bool? DiYeu2 { get; set; }
        public bool? DiYeu3 { get; set; }
        public bool? KhongThangBang1 { get; set; }
        public bool? KhongThangBang2 { get; set; }
        public bool? KhongThangBang3 { get; set; }
        public bool? TinhTao1 { get; set; }
        public bool? TinhTao2 { get; set; }
        public bool? TinhTao3 { get; set; }
        public bool? Quen1 { get; set; }
        public bool? Quen2 { get; set; }
        public bool? Quen3 { get; set; }
        public DateTime? ThoiGianDG1 { get; set; }
        public DateTime? ThoiGianDG2 { get; set; }
        public DateTime? ThoiGianDG3 { get; set; }
        public string NguoiDG { get; set; }
        public bool? Bao1 { get; set; }
        public bool? Bao2 { get; set; }
        public bool? DatGiuong1 { get; set; }
        public bool? DatGiuong2 { get; set; }
        public bool? HuongDan1 { get; set; }
        public bool? HuongDan2 { get; set; }
        public bool? DamBaoAnhSang1 { get; set; }
        public bool? DamBaoAnhSang2 { get; set; }
        public bool? TuVan1 { get; set; }
        public bool? TuVan2 { get; set; }
        public bool? GiuMT1 { get; set; }
        public bool? GiuMT2 { get; set; }
        public bool? DatBien1 { get; set; }
        public bool? DatBien2 { get; set; }
        public bool? ChinhGiuong1 { get; set; }
        public bool? ChinhGiuong2 { get; set; }
        public bool? HDSDDungCuHT1 { get; set; }
        public bool? HDSDDungCuHT2 { get; set; }
        public bool? QuanSat1 { get; set; }
        public bool? QuanSat2 { get; set; }
        public bool? BoTri1 { get; set; }
        public bool? BoTri2 { get; set; }
        public bool? HoTroDiChuyen1 { get; set; }
        public bool? HoTroDiChuyen2 { get; set; }
        public bool? GiamSat1 { get; set; }
        public bool? GiamSat2 { get; set; }
        public bool? BanGiao1 { get; set; }
        public bool? BanGiao2 { get; set; }
        public DateTime? NgayCanThiep1 { get; set; }
        public DateTime? NgayCanThiep2 { get; set; }
        public string NguoiCanThiep { get; set; }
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
