using Medyx.ApiAssets.Models.Interface;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Medyx_EMR.ApiAssets.Models
{
    [Table("BenhAn_PhieuGay_MeTe")]
    public class BenhAnGayMeGayTe : ITrackableIDBA
    {
        public string MaPhieu { get; set; }
        public int? STT_PhauThuat { get; set; }
        public int? STTKhoa { get; set; }
        public decimal Idba { get; set; }
        public string MaBa { get; set; }
        public string MaBn { get; set; }
        public string MaKhoa { get; set; }
        public string HoTen { get; set; }
        public string Tuoi { get; set; }
        public bool? GioiTinh { get; set; }
        public string CanNang { get; set; }
        public string ChieuCao { get; set; }
        public string NhomMau { get; set; }
        public string Buong { get; set; }
        public string SoGiuong { get; set; }
        public string ChanDoan { get; set; }
        public string PP_PhauThuat { get; set; }
        public string Loai_PhauThuat { get; set; }
        public DateTime? GioBatDau { get; set; }
        public DateTime? GioKetThuc { get; set; }
        public DateTime? GioGayMe { get; set; }
        public DateTime? Ngay_GayMe { get; set; }
        public string PP_VoCam { get; set; }
        public string BS_GayMe { get; set; }
        public string BS_PhauThuat { get; set; }
        public string ASA { get; set; }
        public string Mallampati { get; set; }
        public string Di_Ung { get; set; }
        public string TienSuThuoc { get; set; }
        public string BatThuong_LamSang { get; set; }
        public string QuanSat { get; set; }
        public string NhanXet_KetLuan { get; set; }
        public string TongThoiGian_MeTe { get; set; }
        public string TuThe { get; set; }
        public string TienMe { get; set; }
        public string TacDung { get; set; }
        public string CapCuu { get; set; }
        public string TenMay { get; set; }
        public string TenMe { get; set; }
        public DateTime? NgayLap { get; set; }
        public DateTime? NgaySD { get; set; }
        public string NguoiSD { get; set; }
        public string MaMay { get; set; }
        public bool? Huy { get; set; }
    }
}
