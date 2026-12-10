using Medyx.ApiAssets.Models.Interface;
using System;

namespace Medyx_EMR.ApiAssets.Models
{
    public class BenhAnGDSK : ITrackable, ITrackableIDBA
    {
        public decimal Idba { get; set; }
        public string MaBa { get; set; }
        public int? STT { get; set; }
        public int? STTKhoa { get; set; }
        public bool? CDBH { get; set; }
        public bool? CDBH_HT { get; set; }
        public bool? CDBH_HDT { get; set; }
        public bool? PhoBienNoiQui { get; set; }
        public bool? PhoBienNoiQui_HT { get; set; }
        public bool? PhoBienNoiQui_HDT { get; set; }
        public bool? SDTB { get; set; }
        public bool? SDTB_HT { get; set; }
        public bool? SDTB_HDT { get; set; }
        public bool? PhoBienDV { get; set; }
        public bool? PhoBienDV_HT { get; set; }
        public bool? PhoBienDV_HDT { get; set; }
        public bool? CDAn { get; set; }
        public bool? CDAn_HT { get; set; }
        public bool? CDAn_HDT { get; set; }
        public bool? GiaiThichTT { get; set; }
        public bool? GiaiThichTT_HT { get; set; }
        public bool? GiaiThichTT_HDT { get; set; }
        public bool? SDThuoc { get; set; }
        public bool? SDThuoc_HT { get; set; }
        public bool? SDThuoc_HDT { get; set; }
        public bool? TheoDoi { get; set; }
        public bool? TheoDoi_HT { get; set; }
        public bool? TheoDoi_HDT { get; set; }
        public bool? CDDD { get; set; }
        public bool? CDDD_HT { get; set; }
        public bool? CDDD_HDT { get; set; }
        public bool? Nga { get; set; }
        public bool? Nga_HT { get; set; }
        public bool? Nga_HDT { get; set; }
        public bool? VanDong { get; set; }
        public bool? VanDong_HT { get; set; }
        public bool? VanDong_HDT { get; set; }
        public bool? VSCN { get; set; }
        public bool? VSCN_HT { get; set; }
        public bool? VSCN_HDT { get; set; }
        public bool? TimHieuTT { get; set; }
        public bool? TimHieuTT_HT { get; set; }
        public bool? TimHieuTT_HDT { get; set; }
        public bool? CSTaiNha { get; set; }
        public bool? CSTaiNha_HT { get; set; }
        public bool? CSTaiNha_HDT { get; set; }
        public bool? UongThuoc { get; set; }
        public bool? UongThuoc_HT { get; set; }
        public bool? UongThuoc_HDT { get; set; }
        public bool? TuVanCD { get; set; }
        public bool? TuVanCD_HT { get; set; }
        public bool? TuVanCD_HDT { get; set; }
        public bool? KhamDinhKy { get; set; }
        public bool? KhamDinhKy_HT { get; set; }
        public bool? KhamDinhKy_HDT { get; set; }
        public DateTime? NgayTVVV { get; set; }
        public string NguoiTVVV { get; set; }
        public DateTime? NgayTVNV { get; set; }
        public string NguoiTVNV { get; set; }
        public DateTime? NgayTVRV { get; set; }
        public string NguoiTVRV { get; set; }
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
