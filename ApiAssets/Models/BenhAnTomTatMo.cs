using Medyx.ApiAssets.Models.Interface;
using OfficeOpenXml.FormulaParsing.Excel.Functions.DateTime;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Numeric;
using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Medyx_EMR.ApiAssets.Models
{
    [Table("BenhAn_TomTatMo")]
    public class BenhAnTomTatMo : ITrackable, ITrackableIDBA
    {
        public decimal Idba { get; set; }
        public string MaBa { get; set; }
        public string MaBn { get; set; }
        public int? STTKhoa { get; set; }
        public int? STT { get; set; }
        public string ChanDoanTruocMo { get; set; }
        public string TomTatBA { get; set; }
        public string Quick { get; set; }
        public string TCA { get; set; }
        public string Prothrombine { get; set; }
        public string HC { get; set; }
        public string HTC { get; set; }
        public string HGB { get; set; }
        public string BC { get; set; }
        public string TrungTinh { get; set; }
        public string NhomMau { get; set; }
        public string MC { get; set; }
        public string MD { get; set; }
        public string IonDo { get; set; }
        [JsonPropertyName("NA+")]
        [Column("NA+")]
        public string NA_Plus { get; set; }
        [JsonPropertyName("Ca++")]
        [Column("Ca++")]
        public string Ca_Plus { get; set; }
        public string CL { get; set; }
        [JsonPropertyName("K+")]
        [Column("K+")]
        public string K_Plus { get; set; }
        public string Dam { get; set; }
        public string Duong { get; set; }
        public string URE { get; set; }
        public string Bilirubine { get; set; }
        public string ToanPhan { get; set; }
        public string TrucTiep { get; set; }
        public string GianTiep { get; set; }
        public string Albumine { get; set; }
        public string Duong_NT { get; set; }
        public string HC_NT { get; set; }
        public string BC_NT { get; set; }
        public string TruNieu { get; set; }
        public string XQuang { get; set; }
        public string DienTamDo { get; set; }
        public string XNKhac { get; set; }
        public string PMDaKT { get; set; }
        public string PPPhauThuat { get; set; }
        public string DuKienPPVoCam { get; set; }
        public string PhauThuatVien { get; set; }
        public DateTime? DuKienNgayMo { get; set; }
        public string GiamDoc { get; set; }
        public string TruongKhoa { get; set; }
        public string BSGayMe { get; set; }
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
