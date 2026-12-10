using Medyx.ApiAssets.Models.Interface;
using System;

namespace Medyx_EMR.ApiAssets.Models
{
    public class BenhAnDanhGiaLoet : ITrackable, ITrackableIDBA
    {
        public decimal Idba { get; set; }
        public string MaBa { get; set; }
        public int? STT { get; set; }
        public int? STTKhoa { get; set; }
        public bool? ThayQuanAo { get; set; }
        public bool? GiuVaiGiuongThang { get; set; }
        public bool? DungDem { get; set; }
        public bool? XoayTro { get; set; }
        public bool? ChemLot { get; set; }
        public bool? DinhDuong { get; set; }
        public bool? DiChuyen { get; set; }
        public bool? NangBN { get; set; }
        public bool? XoaBop { get; set; }
        public bool? TapVanDong { get; set; }
        public bool? ChieuDen { get; set; }
        public bool? ChamSocVetLoet { get; set; }
        public bool? ThayQuanAo_DD { get; set; }
        public bool? GiuVaiGiuongThang_DD { get; set; }
        public bool? DungDem_DD { get; set; }
        public bool? XoayTro_DD { get; set; }
        public bool? ChemLot_DD { get; set; }
        public bool? DinhDuong_DD { get; set; }
        public bool? DiChuyen_DD { get; set; }
        public bool? NangBN_DD { get; set; }
        public bool? XoaBop_DD { get; set; }
        public bool? TapVanDong_DD { get; set; }
        public bool? ChieuDen_DD { get; set; }
        public bool? ChamSocVetLoet_DD { get; set; }
        public DateTime? NgayCanThiep { get; set; }
        public string NguoiCanThiep { get; set; }
        public DateTime? NgayDG { get; set; }
        public DateTime? NgayDG1 { get; set; }
        public int? NhanBietCamGiac { get; set; }
        public int? NhanBietCamGiac1 { get; set; }
        public int? TinhTrangDa { get; set; }
        public int? TinhTrangDa1 { get; set; }
        public int? HoatDong { get; set; }
        public int? HoatDong1 { get; set; }
        public int? VanDong { get; set; }
        public int? VanDong1 { get; set; }
        public int? DGDinhDuong { get; set; }
        public int? DGDinhDuong1 { get; set; }
        public int? MaSat { get; set; }
        public int? MaSat1 { get; set; }
        public string NguoiDG { get; set; }
        public string NguoiDG1 { get; set; }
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
