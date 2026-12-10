using Medyx.ApiAssets.Models.Interface;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Medyx_EMR.ApiAssets.Models
{
    [Table("BenhAn_SoSinh")]
    public class BenhAnSoSinh : ITrackableIDBA
    {
        public decimal Idba { get; set; }
        public string MaBa { get; set; }
        public string MaBn { get; set; }
        public int? STT { get; set; }
        public int? STTKhoa { get; set; }
        public string MaBALQ { get; set; }
        public DateTime? NgayKham { get; set; }
        public string BSKham { get; set; }
        public byte? MeCachDe { get; set; }
        public DateTime? MeGioDe { get; set; }
        public DateTime? MeThoiGianVoOi { get; set; }
        public string MeLyDo { get; set; }
        public string LyDoVv { get; set; }
        public string MeMauSac { get; set; }
        public string MeNguoiDoDe { get; set; }
        public string MeApgar1 { get; set; }
        public string MeApgar5 { get; set; }
        public string MeApgar10 { get; set; }
        public string CanNangRaDoi { get; set; }
        public string PhuongPhapHoiSinh { get; set; }
        public bool? DiTat { get; set; }
        public bool? DiTathaumon { get; set; }
        public string CuThe { get; set; }
        public string NguoiChuyen { get; set; }
        public string Khac { get; set; }
        public string NhipTim { get; set; }
        public string XuongKhop { get; set; }
        public string NhietDo { get; set; }
        public string NhipTho { get; set; }
        public string CanNang { get; set; }
        public string ChieuCao { get; set; }
        public string VongDau { get; set; }
        public string VongNguc { get; set; }
        public byte? Da { get; set; }
        public string NghePhoi { get; set; }
        public string ChiSoSilerman { get; set; }
        public string Bung { get; set; }
        public string SinhDucNgoai { get; set; }
        public string PhanXa { get; set; }
        public string TruongLucCo { get; set; }
        public string MaMay { get; set; }
        public bool? Huy { get; set; }
        public DateTime? NgaySD { get; set; }
        public string NguoiSD { get; set; }
        public string NgaySD1 { get; set; }
        public string NguoiSD1 { get; set; }
        public string BenhSu { get; set; }
        public int? HoHapNhipTho { get; set; }
        public string CacXetNghiemCanLamSangCanLam { get; set; }
        public string DinhDuongSauSinh { get; set; }
        public string TinhHinhKhiVaoKhoa { get; set; }
        public string TinhTrangToanThan { get; set; }
        public string TomTat { get; set; }
        public string ChiDinh { get; set; }
        public string Tinhtrangcon { get; set; }
        public byte? Lansinh { get; set; }
        public DateTime? NgaySinhCuaBo { get; set; }
        public string NhomMauMe { get; set; }
        public string Para { get; set; }
    }
}
