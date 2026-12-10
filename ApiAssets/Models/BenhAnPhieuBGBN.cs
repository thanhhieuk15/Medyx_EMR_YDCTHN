using Medyx.ApiAssets.Models.Interface;
using System;

namespace Medyx_EMR.ApiAssets.Models
{
    public partial class BenhAnPhieuBGBN : ITrackable, ITrackableIDBA
    {
        public decimal Idba { get; set; }
        public string MaBa { get; set; }
        public string MaBn { get; set; }
        public string MaPhieuBG { get; set; }
        public byte? LoaiPhieu { get; set; }
        public int? STT { get; set; }
        public int? STTKhoa { get; set; }
        public string LyDoChuyen { get; set; }
        public string LyDoVV { get; set; }
        public string DienBienBenh { get; set; }
        public string ChanDoan { get; set; }
        public string DaCanThiep { get; set; }
        public string TinhTrangHienTai { get; set; }
        public string KHDTTiep { get; set; }
        public DateTime? NgayBanGiao { get; set; }
        public string KhoaBG { get; set; }
        public string KhoaNhan { get; set; }
        public string NguoiGiao { get; set; }
        public string NguoiNhan { get; set; }
        public string BSCDChuyen { get; set; }
        public string ChuyenTu { get; set; }
        public string ChuyenDen { get; set; }
        public bool? ChuyenTheoYC { get; set; }
        public string TinhTrangBN { get; set; }
        public string TinhTao { get; set; }
        public bool? Dau { get; set; }
        public int? DiemDau { get; set; }
        public bool? Nga { get; set; }
        public int? DiemNga { get; set; }
        public decimal? NhietDo { get; set; }
        public int? Mach { get; set; }
        public string HuyetAp { get; set; }
        public int? NhipTho { get; set; }
        public bool? DiUng { get; set; }
        public string CoDiUng { get; set; }
        public int? SPO2 { get; set; }
        public bool? DuongTruyenTMNB { get; set; }
        public string NoiDatTMNB { get; set; }
        public DateTime? NgayDatTMNB { get; set; }
        public bool? DuongTruyenTMTT { get; set; }
        public DateTime? NgayDatTMTT { get; set; }
        public bool? DuongTruyenDM { get; set; }
        public DateTime? NgayDatDM { get; set; }
        public bool? OngThongTieu { get; set; }
        public DateTime? NgayDatOngTT { get; set; }
        public bool? DanLuu { get; set; }
        public string NoiDatDL1 { get; set; }
        public string NoiDatDL2 { get; set; }
        public string Khac { get; set; }
        public bool? Loet { get; set; }
        public string GhiLoet { get; set; }
        public bool? Bang { get; set; }
        public string GhiBang { get; set; }
        public DateTime? NgayCatChi { get; set; }
        public string DinhDuong { get; set; }
        public string CheDoAn { get; set; }
        public string VanDong { get; set; }
        public string BaiTiet { get; set; }
        public bool? ThuocTrongNgay { get; set; }
        public string GioThuocTN { get; set; }
        public bool? ThuocDungTiep { get; set; }
        public string GioThuocDungTiep { get; set; }
        public string TaiLieuBG { get; set; }
        public bool? Oxy { get; set; }
        public string LieuOxy { get; set; }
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
