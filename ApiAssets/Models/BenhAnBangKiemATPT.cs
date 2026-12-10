using Medyx.ApiAssets.Models.Interface;
using Medyx_EMR_BCA.ApiAssets.Models;
using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Medyx_EMR.ApiAssets.Models
{
    [Table("BenhAn_BangKiemATPT")]
    public class BenhAnBangKiemATPT : ITrackable, ITrackableIDBA
    {
        public decimal Idba { get; set; }
        public string MaBa { get; set; }
        public string MaBn { get; set; }
        public int STTKhoa { get; set; }
        public int STT { get; set; }
        public string PPPhauThuat { get; set; }
        public string PPVoCam { get; set; }
        public byte? PTCT { get; set; }
        public byte? PTCC { get; set; }
        public byte? DaiPhau { get; set; }
        public byte? TrungPhau { get; set; }
        public byte? XacNhanDanhTinh { get; set; }
        public byte? DanhDauVungMo { get; set; }
        public byte? KiemTraTB { get; set; }
        public byte? KiemTraMay { get; set; }
        public byte? TienSuDiUng { get; set; }
        public byte? ThoKho { get; set; }
        public byte? XacNhanNguoiBenh { get; set; }
        public byte? KhangSinhDuPhong { get; set; }
        public byte? DuKienBatThuong { get; set; }
        public string ThoiGianPT { get; set; }
        public byte? TienLuongMatMau { get; set; }
        public byte? VanDeChuY { get; set; }
        public string CoVanDe { get; set; }
        public byte? DungCuVoKhuan { get; set; }
        public byte? ChatLuongTB { get; set; }
        public string CoChatLuong { get; set; }
        public byte? HinhAnhChanDoan { get; set; }
        public byte? KiemKeDungCu { get; set; }
        public byte? DungCuCoVanDe { get; set; }
        public byte? DanNhanBenhPham { get; set; }
        public byte? DamBaoVoKhuan { get; set; }
        public byte? VanDeHoiSuc { get; set; }
        public string CoVanDeHoiSuc { get; set; }
        public string PTVien { get; set; }
        public string BSGayMe { get; set; }
        public string KTVGayMe { get; set; }
        public string DDDungCu { get; set; }
        public bool? Huy { get; set; }
        public string MaMay { get; set; }
        public DateTime? NgayLap { get; set; }
        public string NguoiLap { get; set; }
        public DateTime? NgaySd { get; set; }
        public string NguoiSd { get; set; }
        public DateTime? NgayHuy { get; set; }
        public string NguoiHuy { get; set; }
        //[JsonIgnore]
        //public virtual DmnhanVien DmPTVien { get; set; }
        //[JsonIgnore]
        //public virtual DmnhanVien DmBSGayMe { get; set; }
        //[JsonIgnore]
        //public virtual DmnhanVien DmKTVGayMe { get; set; }
        //[JsonIgnore]
        //public virtual DmnhanVien DmDieuDuongDungCu { get; set; }
    }
}
