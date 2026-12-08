using System;
using System.Web;
using System.IO;
using Newtonsoft.Json.Linq;
using System.Data;
using Microsoft.Extensions.Caching.Memory;
using Medyx_EMR_BCA.Models.DBConText;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using Medyx_EMR_BCA.Models.DanhMuc;
using Excel;
using MongoDB.Driver;
using Medyx_EMR_BCA.Models;
using Newtonsoft.Json;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Math;
using System.Security.Cryptography.X509Certificates;
using System.Collections.Generic;
using System.Text;
using Microsoft.Extensions.Configuration;
using Spire.Pdf.Exporting.XPS.Schema;
using System.Net;
using System.Configuration;
using System.Data.SqlClient;
using PdfSharp.Pdf;
using System.Net.Http;
using Path = System.IO.Path;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Database;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Text;
using System.Text.RegularExpressions;
using Medyx_EMR_BCA.ApiAssets.AttributeCustom;
using Medyx_EMR_BCA.ApiAssets.Dto;
using Medyx_EMR_BCA.ApiAssets.Enums;
using Medyx_EMR_BCA.ApiAssets.Helpers;
using Medyx_EMR_BCA.ApiAssets.Models;
using Medyx_EMR_BCA.ApiAssets.Models.Session;
using Medyx_EMR_BCA.ApiAssets.QueryParameters;
using Medyx_EMR_BCA.ApiAssets.Repository;
using Medyx_EMR_BCA.ApiAssets.ResponseHandler;
using Medyx_EMR_BCA.ApiAssets.Services;
using Medyx_EMR_BCA.ApiAssets.ViewModels;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;
using SessionHelper = Medyx_EMR_BCA.ApiAssets.Helpers.SessionHelper;
using System.Windows.Interop;
using Microsoft.EntityFrameworkCore.Query.ExpressionTranslators.Internal;
using Medyx_EMR.Models.DanhMuc;
using System.Threading.Tasks;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace HTC.WEB.NIOEH.Areas.Client.DanhMuc
{
    public class DMTrangThaiKyController : BCAController
    {
        #region Khởi tạo
        private IMemoryCache cache;
        private readonly IConfiguration _config;
        private readonly IRepository<DmbaLoaiTaiLieu> _dmbaLoaiTaiLieuRepository = null;
        private IHttpContextAccessor _accessor = null;

        //public readonly ISession session;
        public DMTrangThaiKyController(IMemoryCache cache, IConfiguration config, IHttpContextAccessor accessor, DmbaLoaiTaiLieuService dmbaLoaiTaiLieuService)
        {
            this.cache = cache;
            _config = config;
            _dmbaLoaiTaiLieuRepository = new GenericRepository<DmbaLoaiTaiLieu>(accessor);
            //this.session = HttpContext.Session;
        }
        private void SaveToDatabase(string base64URL, decimal Idbaemr, string stt, string Loaigiayto)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["SqlDataProvider"].ConnectionString))
                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand("SpInsertfilebase64DMTrangThaiKy", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        command.Parameters.AddWithValue("@base64URL", base64URL);
                        command.Parameters.AddWithValue("@Idbaemr", Idbaemr);
                        command.Parameters.AddWithValue("@stt", stt);
                        command.Parameters.AddWithValue("@Loaigiayto", Loaigiayto);
                        //command.Parameters.AddWithValue("@IDBAMaBa", IDBAMaBa);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {

            }
        }
        public ActionResult Index()
        {
            return Khoitao(cache);
        }
        #endregion Khởi tạo

        #region Load danh sách trạng thái ký  paging

        [HttpGet]
        public JsonResult LoadData(int stt, string idBA, string maBN, string maBS, string tenBS, string trangthaiKy, int lanKy, string duongdanFile, string maMay, string ngayLap, string ngaySD, string nguoiSD, string ngayHuy, string nguoiHuy, int pageIndex, int pageSize, int add)
        {
            Pagination db = new Pagination();

            if (string.IsNullOrEmpty(idBA))
                idBA = "";
            if (string.IsNullOrEmpty(maBN))
                maBN = "";
            if (string.IsNullOrEmpty(maBS))
                maBS = "";
            if (string.IsNullOrEmpty(tenBS))
                tenBS = "";
            if (string.IsNullOrEmpty(trangthaiKy))
                trangthaiKy = "";
            if (string.IsNullOrEmpty(duongdanFile))
                duongdanFile = "";
            if (string.IsNullOrEmpty(maMay))
                maMay = "";
            if (string.IsNullOrEmpty(ngayLap))
                ngayLap = "";
            if (string.IsNullOrEmpty(ngaySD))
                ngaySD = "";
            if (string.IsNullOrEmpty(nguoiSD))
                nguoiSD = "";
            if (string.IsNullOrEmpty(ngayHuy))
                ngayHuy = "";
            if (string.IsNullOrEmpty(nguoiHuy))
                nguoiHuy = "";
            var response = db.DMTrangThaiKyGetListPaging(stt, idBA, maBN, maBS, tenBS, trangthaiKy, lanKy, duongdanFile, maMay, ngayLap, ngaySD, nguoiSD, ngayHuy, nguoiHuy, pageIndex, pageSize, add);
            return CreateJsonJsonResult(() =>
            {
                return Json(response);
            });
        }
        [HttpPost]
        public ActionResult getSignFilePath(string path)
        {
            if (path.Length == 0)
            {
                return Json(new { success = false, message = "IDBA không thể rỗng! Không tìm thấy file", status = 500 });
            }
            else
            {
                Pagination db = new Pagination();
                string[] arr = path.Split('_');
                if (arr.Length > 0)
                {
                    string mss = "";
                    try
                    {
                        int loaitailieu = int.Parse(arr[0]);
                        mss += "loaitailieu:" + loaitailieu.ToString() + "/";
                        decimal idba = decimal.Parse(arr[1]);
                        mss += "idba:" + idba.ToString() + "/";
                        string response = db.getSignFilePath(loaitailieu, idba);
                        mss += "response:" + response + "/";
                        string webRootPath = _config.GetValue<string>("HSBADirectory").Replace("Storage\\HSBA", "");
                        mss += "webRootPath:" + webRootPath + "/";
                        string logFilePath = System.IO.Path.Combine(webRootPath, response);
                        mss += "logFilePath:" + logFilePath + "/";
                        string config = System.IO.File.ReadAllText(logFilePath);
                        byte[] configBytes = Encoding.UTF8.GetBytes(config);
                        string base64String = Convert.ToBase64String(configBytes);
                        mss += "base64String:" + base64String + "/";
                        return CreateJsonJsonResult(() =>
                        {
                            return Json(new { success = true, message = logFilePath + "base64String", status = 200 });
                        });
                    }
                    catch (Exception ex)
                    {
                        #region ghi log dang nhap
                        UserProfileSessionData u = new UserProfileSessionData();
                        u.ListRoleSession = db.GetActionByRoleID(u.Pub_sAccount);
                        u.MongoDBConnectionString = _config.GetValue<string>("Medyx_BCADatabase:ConnectionString");
                        u.MongoDBDataBaseName = _config.GetValue<string>("Medyx_BCADatabase:DatabaseName");
                        string constr = u.MongoDBConnectionString;
                        var client = new MongoClient(constr);
                        IMongoDatabase dbm = client.GetDatabase(u.MongoDBDataBaseName);
                        IMongoCollection<TraceLogMongo> collection = dbm.GetCollection<TraceLogMongo>("TraceLog");
                        string MaMay = this.GetLocalIPAddress();
                        TraceLogMongo emp = new TraceLogMongo();
                        emp.NgaySD = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
                        emp.TenBang = "Trang thai ky";
                        emp.KieuTacDong = "get base 64";
                        emp.NguoiSD = "admin";
                        emp.MaMay = MaMay;
                        emp.NoiDungSD = mss;
                        collection.InsertOne(emp);
                        #endregion
                        return Json(new { success = false, message = "Không tìm thấy file", status = 404 });
                    }
                }
                else
                {
                    return Json(new { success = false, message = "Không tìm thấy file", status = 500 });

                }
            }
        }
        [HttpPost]
        public ActionResult UpdateSignedFile(string path, string base64string)
        {
            if (path.Length == 0)
            {
                return Json(new { success = false, message = "IDBA không thể rỗng! Không tìm thấy file", status = 500 });
            }
            else
            {
                Pagination db = new Pagination();
                string[] arr = path.Split('_');
                if (arr.Length > 0)
                {
                    int loaitailieu = int.Parse(arr[0]);
                    decimal idba = decimal.Parse(arr[1]);
                    string response = db.getSignFilePath(loaitailieu, idba);

                    string base64Data = base64string.ToString();
                    byte[] dataBytes = Convert.FromBase64String(base64string);
                    //Byte[] dataBytes = Convert.FromBase64String(base64string);
                    string xmlText = Encoding.UTF8.GetString(dataBytes);

                    string webRootPath = _config.GetValue<string>("HSBADirectory").Replace("Storage\\HSBA", "");
                    string logFileName = response;
                    string directory = AppDomain.CurrentDomain.BaseDirectory;
                    string logFilePath = System.IO.Path.Combine(webRootPath, response);

                    string config = System.IO.File.ReadAllText(logFilePath);
                    byte[] configBytes = Encoding.UTF8.GetBytes(config);
                    string base64String = Convert.ToBase64String(configBytes);
                    System.IO.File.WriteAllText(logFilePath, xmlText);
                    System.IO.File.WriteAllBytes(logFilePath, dataBytes);

                    return CreateJsonJsonResult(() =>
                    {
                        return Json(new { success = true, message = "Lưu file thành công", status = 200 });

                    });
                }
                else
                {
                    return Json(new { success = false, message = "Không tìm thấy file", status = 500 });
                }
            }
        }
        #endregion

        #region View thực hiện update trạng thái ký 



        // chuyển api 



        [HttpGet]
        public ActionResult SaveToDatabase(string base64URL, string stt, string Loaigiayto)
        {

            using (HttpClient client = new HttpClient())
            {
                string fileName = Path.GetFileName(base64URL);

                // Gán IDBA bằng tên của tệp
                string IDBAEMR = fileName.Replace("_1.pdf", "");
                var u = SessionHelper.GetObjectFromJson<UserProfileSessionData>(HttpContext.Session, "UserProfileSessionData");
                // Tải tệp PDF từ URL và đợi cho việc tải hoàn tất
                byte[] pdfData = client.GetByteArrayAsync(base64URL).Result;

                // Chuyển đổi dữ liệu sang dạng Base64
                string base64String = Convert.ToBase64String(pdfData);
                string dk = u.Pub_sNguoiSD;
                try
                {
                    using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["SqlDataProvider"].ConnectionString))
                    {
                        connection.Open();

                        using (SqlCommand command = new SqlCommand("SpInsertfilebase64DMTrangThaiKy", connection))
                        {
                            command.CommandType = CommandType.StoredProcedure;

                            command.Parameters.AddWithValue("@base64URL", base64String);
                            command.Parameters.AddWithValue("@Idbaemr", IDBAEMR);
                            command.Parameters.AddWithValue("@stt", stt);
                            command.Parameters.AddWithValue("@Loaigiayto", Loaigiayto);
                            command.Parameters.AddWithValue("@MaBS", dk);
                            //command.Parameters.AddWithValue("@IDBAMaBa", IDBAMaBa);
                            command.ExecuteNonQuery();
                            return Ok("thành công");

                        }
                    }
                }
                catch (Exception ex)
                {
                    return null;
                }
            }


        }

        public DataTable GetSalePara(string loai)
        {
            DataTable dr = new DataTable();
            string tenStore = "sp_ThamSoKyBkav";
            string StrConection = ConfigurationManager.ConnectionStrings["Medyx_EMR_BCA_SQLConnectionString"].ConnectionString + "; connection timeout=600; pooling=true; Max Pool Size=6000;Timeout=600;MultipleActiveResultSets=True";
            using (SqlConnection Conection = new SqlConnection(StrConection))
            {
                Conection.Open();
                using (SqlCommand Command = new SqlCommand(tenStore, Conection))
                {
                    Command.CommandType = CommandType.StoredProcedure;
                    Command.Parameters.Add(new SqlParameter("@Loai", loai));
                    SqlDataAdapter dp = new SqlDataAdapter(Command);
                    dp.Fill(dr);
                }
                return dr;
            }
        }

        private string GetPathReport(string loai)
        {
            string tenStore = "sp_GetPathReport";
            string connectionString = ConfigurationManager.ConnectionStrings["Medyx_EMR_BCA_SQLConnectionString"].ConnectionString + "; connection timeout=600; pooling=true; Max Pool Size=6000;Timeout=600;MultipleActiveResultSets=True";
            using (SqlConnection Connection = new SqlConnection(connectionString))
            {
                Connection.Open();
                using (SqlCommand Command = new SqlCommand(tenStore, Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;
                    Command.Parameters.AddWithValue("@Loai", loai);
                    string pdfFilePath = Command.ExecuteScalar() as string;
                    if (!string.IsNullOrEmpty(pdfFilePath))
                    {
                        return pdfFilePath;
                    }
                    else
                    {
                        return "";
                    }
                }
            }
        }
        public DataSet GetInforBenhAn(decimal Idba, string stt)
        {
            DataSet dr = new DataSet();
            string tenStore = "";
            switch (stt)
            {
                case "1":
                    tenStore = "sp_GetBenhAnFile1";
                    break;
                case "2":
                    tenStore = "sp_GetBenhAnFile2";
                    break;
                case "3":
                    tenStore = "sp_GetBenhAnFile3";
                    break;
                default:
                    break;
            }
            string StrConection = ConfigurationManager.ConnectionStrings["Medyx_EMR_BCA_SQLConnectionString"].ConnectionString + "; connection timeout=600; pooling=true; Max Pool Size=6000;Timeout=600;MultipleActiveResultSets=True";
            using (SqlConnection Conection = new SqlConnection(StrConection))
            {
                Conection.Open();
                using (SqlCommand Command = new SqlCommand(tenStore, Conection))
                {
                    Command.CommandType = CommandType.StoredProcedure;
                    Command.Parameters.Add(new SqlParameter("@IDBA", Idba));
                    SqlDataAdapter dp = new SqlDataAdapter(Command);
                    dp.Fill(dr);
                }
                return dr;
            }
        }
        public string GenerateAndSavePDF(decimal id, string stt)
        {
            try
            {
                DataSet dt = GetInforBenhAn(id, stt);
                if (dt == null || dt.Tables.Count == 0 || dt.Tables[0].Rows.Count == 0)
                    throw new Exception("Không tìm thấy dữ liệu để tạo báo cáo.");

                string reportPathFromDB = dt.Tables[0].Rows[0]["ReportPath"].ToString();
                string webRootPath = ConfigurationManager.AppSettings["ReportDirectory"].Replace("\\\\", "\\");
                string fullReportPath = webRootPath + reportPathFromDB;
                string timeStamp = DateTime.Now.ToString("yyyyMMddHHmmssfff");
                string fileName = $"{timeStamp}-{id}_{stt}.pdf";

                string outputFolder = Path.Combine(webRootPath.Replace("\\ReportHSBA", ""), "Storage", "Print");
                if (!Directory.Exists(outputFolder))
                    Directory.CreateDirectory(outputFolder);

                string fullOutputPath = Path.Combine(outputFolder, fileName);

                if (System.IO.File.Exists(fullOutputPath))
                    System.IO.File.Delete(fullOutputPath);

                using (ReportDocument rpt = new ReportDocument())
                {
                    rpt.Load(fullReportPath);
                    rpt.SetDataSource(dt);

                    // Export trực tiếp ra file
                    rpt.ExportToDisk(ExportFormatType.PortableDocFormat, fullOutputPath);
                }

                return fullOutputPath; // Trả về đường dẫn file PDF đã tạo
            }
            catch (Exception ex)
            {
                WriteLog("GenerateAndSavePDFToPath Error: " + ex.ToString());
                return null;
            }
        }
        public DataTable SpCheckDMTrangThaiKybyUserEMR(string IDBA, string MaBS, string TenBS)
        {
            string tenStore = "SpCheckDMTrangThaiKybyUserEMR";
            DataTable dr = new DataTable();
            string StrConection = ConfigurationManager.ConnectionStrings["SqlDataProvider"].ConnectionString + "; connection timeout=6000; pooling=true; Max Pool Size=6000;Timeout=6000;MultipleActiveResultSets=True";
            using (SqlConnection Conection = new SqlConnection(StrConection))
            {
                Conection.Open();
                using (SqlCommand Command = new SqlCommand(tenStore, Conection))
                {
                    Command.CommandType = CommandType.StoredProcedure;
                    Command.Parameters.Add(new SqlParameter("@IDBA", IDBA));
                    Command.Parameters.Add(new SqlParameter("@MaBS ", MaBS));
                    Command.Parameters.Add(new SqlParameter("@TenBS ", TenBS));
                    //Command.ExecuteNonQuery();
                    SqlDataAdapter dp = new SqlDataAdapter(Command);
                    dp.Fill(dr);
                }
                Conection.Close();
                Conection.Dispose();
                return dr;

            }
        }


        [HttpGet]
        public ActionResult SignPdf(string base64URL)
        {
            string mss = "";
            string message = "";
            bool append = false;
            try
            {
                var u = SessionHelper.GetObjectFromJson<UserProfileSessionData>(HttpContext.Session, "UserProfileSessionData");
                string dk = u.Pub_sNguoiSD;
                mss += "431: " + dk;
                string fileName = Path.GetFileName(base64URL);
                mss += "\nfileName: " + fileName;
                string fileold = fileName.Replace(".pdf", "");
                int idx = fileold.IndexOf('_');
                mss += "\nidx: " + idx;
                string IDBAEMR = fileold.Substring(0, idx);
                mss += "\n IDBAEMR: " + IDBAEMR;
                string loaitailieu = fileold.Substring(idx + 1);
                mss += "\n loaitailieu: " + loaitailieu;
                string filePath = "";
                DataTable checkSign = SpCheckDMTrangThaiKybyUserEMR(fileold, dk, u.Pub_sTenNguoiSD);
                mss += "\n checkSign: " + checkSign.Rows.Count;
                if (checkSign.Rows.Count > 0)
                {
                    if (checkSign.Columns.Contains("Message") && !string.IsNullOrEmpty(checkSign.Rows[0]["Message"].ToString()))
                    {
                        message = checkSign.Rows[0]["Message"].ToString();
                    }
                    // Check if "DuongDanFile" column exists and is not null or empty
                    if (checkSign.Columns.Contains("DuongDanFile") && !string.IsNullOrEmpty(checkSign.Rows[0]["DuongDanFile"].ToString()))
                    {
                        append = true;
                        filePath = checkSign.Rows[0]["DuongDanFile"].ToString();
                    }
                }
                else
                {
                    append = false;
                    filePath = GenerateAndSavePDF(decimal.Parse(IDBAEMR), loaitailieu);
                }
                mss += "\n filePath: " + filePath;
                byte[] pdfData = System.IO.File.ReadAllBytes(filePath);
                mss += "\n pdfData: " + pdfData;
                SignPdfRequest request = new SignPdfRequest();
                DataTable signBkav = GetSalePara("KySoBKAV_" + dk);
                mss += "\n434: " + signBkav.Rows.Count;
                if (signBkav.Rows.Count > 0)
                {
                    request.CerUrl = signBkav.Rows[0]["CerUrl"].ToString();
                    mss += "\nCerUrl: " + request.CerUrl;
                    request.CerPath = signBkav.Rows[0]["CerPath"].ToString();
                    mss += "\nCerPath: " + request.CerPath;
                    request.CerPass = signBkav.Rows[0]["CerPass"].ToString();
                    mss += "\nCerPass: " + request.CerPass;
                    request.Id = signBkav.Rows[0]["PDFId"].ToString();
                    mss += "\nId: " + request.Id;
                    request.Serial = signBkav.Rows[0]["Serial"].ToString();
                    mss += "\nSerial: " + request.Serial;
                    request.PartnerName = signBkav.Rows[0]["PartnerName"].ToString();
                    mss += "\nPartnerName: " + request.PartnerName;
                    request.FileUrl = signBkav.Rows[0]["FileUrl"].ToString();
                    mss += "\nFileUrl: " + request.FileUrl;
                    request.SignatureCreator = signBkav.Rows[0]["FullName"].ToString();
                    mss += "\nSignatureCreator: " + request.SignatureCreator;
                    request.Reason = signBkav.Rows[0]["Reason"].ToString();
                    mss += "\nReason: " + request.Reason;
                    request.Location = signBkav.Rows[0]["Location"].ToString();
                    mss += "\nLocation: " + request.Location;
                }

                var pdfSigner = new PDFSigning(pdfData, request.CerUrl, request.CerPath, request.CerPass)
                {
                    id = request.Id,
                    serial = request.Serial,
                    partnerName = request.PartnerName
                };
                mss += "\n pdfSigner: " + pdfSigner;
                if (!Directory.Exists(request.FileUrl))
                {
                    Directory.CreateDirectory(request.FileUrl);
                }
                mss += "\n append: " + append;
                string signedFileName = $"signed_{Guid.NewGuid()}.pdf";
                string signedFilePath = Path.Combine(request.FileUrl, signedFileName);
                //string signedFilePath = Path.Combine(Path.GetTempPath(), $"signed_{Guid.NewGuid()}.pdf");
                mss += "\n signedFilePath: " + signedFilePath;
                pdfSigner.Sign(signedFilePath, request.SignatureCreator, request.Reason, request.Location, u.Pub_sTenNguoiSD, filePath, append);
                mss += "\n 489";
                spDMTrangThaiKy_Create(fileold, dk, signedFilePath, u.Pub_sTenNguoiSD);
                WriteLog(mss);
                string NoiDung = "Ký số thành công";
                string[] parts = IDBAEMR.Split('_');
                string soLan = "1";
                string action = "Insert";
                string TenBang = "DMTrangThaiKy";
                WriteLogKy(NoiDung, loaitailieu, IDBAEMR, signedFilePath, soLan, action, TenBang);
                return Ok(new { success = true, file = filePath });
            }
            catch (Exception ex)
            {
                WriteLog(mss + "\n message:" + ex.Message);
                message = ex.Message;
                return StatusCode(500, new { success = false, message = message });
            }
        }

        [HttpGet]
        public ActionResult urlSgintFilePath(string base64URL)
        {
            string fileName = Path.GetFileName(base64URL);
            string folderName = Path.GetDirectoryName(base64URL);

            // Trích xuất tên thư mục đầu tiên
            string[] folders = folderName.Split(Path.DirectorySeparatorChar);
            string firstFolder = folders.LastOrDefault();
            string[] segments = base64URL.TrimEnd('/').Split('/');
            //string fileNames = segments[segments.Length - 1];
            string IDBAEMR = "";
            string LtL = "";
            // Kiểm tra nội dung của tên thư mục đầu tiên
            if (!string.IsNullOrEmpty(firstFolder))

            {
                string url = "http://192.168.1.14:7000/Upload/";
                // Gán IDBA bằng tên của tệp
                string fileold = fileName.Replace(".pdf", "");
                var match = Regex.Match(fileName, @"-(.+)\.pdf");
                string idba_stt = "";
                if (match.Success)
                {
                    idba_stt = match.Groups[1].Value;
                }
                //string IDBAEMR = fileName.Replace("_1.pdf", "");
                //string[] parts = fileNames.Split('_');
                var u = SessionHelper.GetObjectFromJson<UserProfileSessionData>(HttpContext.Session, "UserProfileSessionData");
                string dk = u.Pub_sNguoiSD;
                string urlFilesign = url + fileold + ".signed.pdf.pdf";
                IDBAEMR = idba_stt;
                //if (parts.Length >= 2)
                //{
                //    //IDBAEMR = parts[0];
                //    LtL = parts[1].Split('.')[0];
                //}
                // Thực hiện kết nối CSDL và thực thi lệnh nếu thỏa mãn điều kiện
                using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["SqlDataProvider"].ConnectionString))
                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand("SpInsertURLDMTrangThaiKy", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@IDBA", IDBAEMR);
                        command.Parameters.AddWithValue("@DuongDanFile", urlFilesign);
                        //command.Parameters.AddWithValue("@LoaiGiayTo", LtL);
                        command.Parameters.AddWithValue("@MaBS", dk);
                        command.ExecuteNonQuery();
                    }
                }
                return Ok(urlFilesign);
            }
            else
            {
                // Nếu không thỏa mãn điều kiện, trả về BadRequest hoặc thông báo lỗi tùy thuộc vào yêu cầu của bạn
                return BadRequest("Folder không chứa nội dung '1'.");
            }
        }

        [HttpGet]
        public ActionResult ShowPdfhis(string base64URL)
        {

            string message = "";
            int lanky = 0;
            int lanDaKy = 0;
            int lanDuocKy = 0;
            string FilePathGoc = "";
            string FilePathKy = "";
            string tenBSNames = "";
            string MaBS = "";
            string maChucVu = "";
            string filedakymoinhat = "";
            string maBSkycuoi = "";
            string maCVkycuoi = "";
            string TenBSkycuoi = "";
            bool isCheckKy = false;
            bool isCheckHuyKy = false;
            string fileName = Path.GetFileName(base64URL);
            string IDBAEMR = fileName.Replace(".pdf", "");
            var u = SessionHelper.GetObjectFromJson<UserProfileSessionData>(HttpContext.Session, "UserProfileSessionData");
            string dk = u.Pub_sNguoiSD;
            string ltl = "";
            int idx = IDBAEMR.IndexOf('_');
            ltl = IDBAEMR.Substring(idx + 1);
            string tenStore = "spGetDMTrangThaiKy_FileDaKy";
            string connectionString = ConfigurationManager.ConnectionStrings["SqlDataProvider"].ConnectionString + "; connection timeout=600; pooling=true; Max Pool Size=6000;Timeout=600;MultipleActiveResultSets=True";
            using (SqlConnection Connection = new SqlConnection(connectionString))
            {
                Connection.Open();
                using (SqlCommand Command = new SqlCommand(tenStore, Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;
                    Command.Parameters.AddWithValue("@IDBAEMR", IDBAEMR);
                    Command.Parameters.AddWithValue("@MaBS", dk);
                    Command.Parameters.AddWithValue("@LoaiGiayTo", ltl);
                    SqlDataAdapter dp = new SqlDataAdapter(Command);
                    DataSet dr = new DataSet();
                    dp.Fill(dr);
                    if (dr != null && dr.Tables.Count > 0)
                    {
                        if (dr.Tables[0].Rows.Count > 0)
                        {
                            //set lan ky
                            lanky = int.Parse(dr.Tables[0].Rows[0]["LanKy"].ToString());
                            //set lan Da Ky
                            lanDaKy = int.Parse(dr.Tables[0].Rows[0]["LanDaKy"].ToString());
                            //lấy url file tài liệu gốc
                            FilePathGoc = dr.Tables[0].Rows[0]["FilePathGoc"].ToString();
                            //lấy url file tài liệu gốc của người đó đã ký 
                            FilePathKy = dr.Tables[0].Rows[0]["FilePathKy"].ToString();

                        }
                        if (dr.Tables[1].Rows.Count > 0)
                        {
                            //xuất ra  lần được ký của loại tài liệu  đó 
                            lanDuocKy = int.Parse(dr.Tables[1].Rows[0][0].ToString());
                        }
                        if (dr.Tables[2].Rows.Count > 0)
                        {
                            //danh sách bác sĩ đã ký 
                            for (int i = 0; i < dr.Tables[2].Rows.Count; i++)
                            {
                                tenBSNames += ", " + dr.Tables[2].Rows[i]["TenBS"].ToString();
                            }
                            filedakymoinhat = dr.Tables[2].Rows[0]["DuongDanFile"].ToString();
                            maBSkycuoi = dr.Tables[2].Rows[0]["MaBS"].ToString();
                            maCVkycuoi = dr.Tables[2].Rows[0]["MaChucVu"].ToString();
                            TenBSkycuoi = dr.Tables[2].Rows[0]["TenBS"].ToString();
                        }
                        if (dr.Tables[3].Rows.Count > 0)
                        {

                            maChucVu = dr.Tables[3].Rows[0]["MaChucVu"].ToString();
                        }
                    }
                    if (lanDuocKy > 0 && lanDaKy >= lanDuocKy)
                    {
                        if (dr.Tables[2].Rows.Count > 0)
                        {
                            if (tenBSNames.Contains(u.Pub_sTenNguoiSD))
                            {
                                message = "Giấy tờ này đã được ký đủ bởi " + tenBSNames;
                                if (maBSkycuoi != "" && maBSkycuoi != dk && int.Parse(maChucVu) > int.Parse(maCVkycuoi))
                                {
                                    message += "! Bạn không thể hủy ký, nếu muốn hủy ký phải yêu cầu " + TenBSkycuoi + " hủy ký trước!";
                                    isCheckHuyKy = true;
                                }
                                isCheckKy = true;
                            }
                            else if (maChucVu == "001" || maChucVu == "002" || maChucVu == "003" || maChucVu == "004")
                            {
                                message = "Giấy tờ này đã được ký bởi " + tenBSNames;
                                isCheckKy = true;
                            }
                            else
                            {
                                isCheckKy = true;
                                message = "Giấy tờ này đã ký đủ, các bác sĩ đã ký: " + tenBSNames;
                            }
                        }
                        else
                        {
                            message = "Giấy tờ này đã ký đủ";
                        }
                    }
                    else if (lanDaKy > 0)
                    {
                        message = "Tài Liệu này bạn chưa ký nhưng đã được ký bởi " + tenBSNames;
                        isCheckKy = true;
                        if (maBSkycuoi != "" && maBSkycuoi != dk && int.Parse(maChucVu) > int.Parse(maCVkycuoi))
                        {
                            message += "! Bạn không thể hủy ký, nếu muốn hủy ký phải yêu cầu " + TenBSkycuoi + " hủy ký trước!";
                            isCheckHuyKy = true;
                        }
                       
                    }
                    else if (lanky == 0)
                    {
                        isCheckKy = true;
                        isCheckHuyKy = false;
                        message = "Giấy tờ này bạn chưa ký!";
                        
                    }
                    else
                    {
                        if (maBSkycuoi != "" && maBSkycuoi != dk && int.Parse(maChucVu) > int.Parse(maCVkycuoi))
                        {
                            isCheckHuyKy = true;
                            message += "! Bạn không thể hủy ký, nếu muốn hủy ký phải yêu cầu " + TenBSkycuoi + " hủy ký trước!";
                           
                        }
                    }

                    return Ok(new { DuongDanFile = FilePathKy, Message = message, IsCheckKy = isCheckKy, IsCheckHuyKy= isCheckHuyKy });

                }
            }

        }


        [HttpGet]
        public async Task<ActionResult> ShowFileDaKY(string base64URL)
        {
            string mss = "";
            try
            {
                mss += "base64URL:" + base64URL + "/";
                string fileName = Path.GetFileName(base64URL);
                mss += "fileName:" + fileName + "/";
                string LoaiGiayTo = fileName.Replace(".pdf", "");
                mss += "LoaiGiayTo:" + LoaiGiayTo + "/";
                var u = SessionHelper.GetObjectFromJson<UserProfileSessionData>(HttpContext.Session, "UserProfileSessionData");
                string dk = u.Pub_sNguoiSD;
                mss += "dk:" + dk + "/";
                string pattern = @"([^/]+)_idba/([^/]+)_stt/([^/]+)_sttKhoa/([^/]+)_ngayYLenh(?:/([^/]+)_LoaiGiayTo)?";
                Match match = Regex.Match(base64URL, pattern);
                string[] arr = base64URL.TrimEnd('/').Split('/');

                mss += "match : " + match + "/";
                string IDBAEMR = arr[5];
                string stt = arr[6];
                string sttKhoa = arr[7];
                string ngayYLenh = arr[8].Replace("-", "/");
                string LoaiGiayToErm = arr[9]; ;
                string ltl = "";

                if (LoaiGiayToErm == null || LoaiGiayToErm == "")
                {
                    var MaGiayTo = _dmbaLoaiTaiLieuRepository._context.DmbaLoaiTaiLieu.Where(x => x.MaLoaiGiayTo.Trim().Equals(LoaiGiayTo)).FirstOrDefault()?.MaLoaiTaiLieu;
                    mss += "MaGiayTo:" + MaGiayTo + "/";
                    ltl = MaGiayTo.ToString();
                    mss += "ltl:" + ltl + "/";
                }
                else
                {
                    ltl = LoaiGiayToErm.ToString();
                    mss += "ltl527:" + ltl + "/";
                }


                string tenStore = "spShowFileDaKY";
                string connectionString = ConfigurationManager.ConnectionStrings["SqlDataProvider"].ConnectionString + "; connection timeout=600; pooling=true; Max Pool Size=6000;Timeout=600;MultipleActiveResultSets=True";
                using (SqlConnection Connection = new SqlConnection(connectionString))
                {
                    mss += "Looxi keest nois/";
                    Connection.Open();
                    using (SqlCommand Command = new SqlCommand(tenStore, Connection))
                    {
                        mss += "Command:" + Command + "/";
                        Command.CommandType = CommandType.StoredProcedure;
                        mss += "IDBAEMR:" + IDBAEMR + "/";
                        Command.Parameters.AddWithValue("@IDBAEMR", IDBAEMR);
                        mss += "dk:" + dk + "/";
                        Command.Parameters.AddWithValue("@MaBS", dk);
                        mss += "ltl:" + ltl + "/";
                        Command.Parameters.AddWithValue("@LoaiGiayTo", ltl);
                        mss += "stt:" + stt + "/";
                        Command.Parameters.AddWithValue("@stt", stt);
                        mss += "sttKhoa:" + sttKhoa + "/";
                        Command.Parameters.AddWithValue("@sttKhoa", sttKhoa);
                        mss += "ngayYLenh:" + ngayYLenh + "/";
                        string nyl = ngayYLenh ?? ngayYLenh.ToString();
                        mss += "ngayYLenh:" + nyl + "/";
                        Command.Parameters.AddWithValue("@ngayYLenh", nyl);
                        mss += "ExecuteScalar:" + Command.ExecuteScalar() + "/";
                        string pdfFilePath = Command.ExecuteScalar() as string;
                        mss += "pdfFilePath:" + pdfFilePath + "/";
                        if (!string.IsNullOrEmpty(pdfFilePath))
                        {

                            using (HttpClient client = new HttpClient())
                            {
                                string url = $"http://118.70.67.167:6678/MedyxAPI/AGB/GetFile?filepath={Uri.EscapeDataString(pdfFilePath)}";
                                HttpResponseMessage response = await client.GetAsync(url);

                                if (response.IsSuccessStatusCode)
                                {
                                    byte[] fileBytes = await response.Content.ReadAsByteArrayAsync();
                                    return File(fileBytes, "application/pdf", Path.GetFileName(pdfFilePath));
                                }
                                else
                                {
                                    WriteLog($"Lỗi khi gọi API lấy file từ {pdfFilePath}: {response.StatusCode}");
                                    return StatusCode((int)response.StatusCode, "Không thể lấy file từ API.");
                                }
                            }

                        }
                        WriteLog("Loi: " + " mss: " + mss);
                        return Json(new { success = true, data = pdfFilePath, status = 200 });

                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message + " mss: " + mss);
                WriteLog("Loi: " + ex.Message.ToString() + " mss: " + mss);
                return StatusCode(500, "Internal server error: " + ex.Message);
            }

        }
        public void WriteLog(String log)
        {
            #region ghi log dang nhap
            var u = Medyx_EMR_BCA.ApiAssets.Helpers.SessionHelper.GetObjectFromJson<UserProfileSessionData>(HttpContext.Session, "UserProfileSessionData");
            string constr = u.MongoDBConnectionString;
            var client = new MongoClient(constr);
            IMongoDatabase dbm = client.GetDatabase(u.MongoDBDataBaseName);
            IMongoCollection<TraceLogMongo> collection = dbm.GetCollection<TraceLogMongo>("TraceLog");
            string MaMay = this.GetLocalIPAddress();
            TraceLogMongo emp = new TraceLogMongo();
            emp.NgaySD = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
            emp.TenBang = "Log";
            emp.KieuTacDong = "Error";
            emp.NguoiSD = u.Pub_sNguoiSD;
            emp.MaMay = MaMay;
            emp.NoiDungSD = "Loi Show File Ký: " + log;
            collection.InsertOne(emp);
            #endregion
        }

        [HttpPost]
        public ActionResult Modify(DMTrangThaiKy ttk)
        {
            var u = SessionHelper.GetObjectFromJson<UserProfileSessionData>(HttpContext.Session, "UserProfileSessionData");
            var Quyen = u.ListRoleSession.Where(x => x.ActionDetailsName == "/DMTrangThaiKy/Index/Modify").Count() > 0;
            if (Quyen)
            {
                string MaMay = this.GetLocalIPAddress();
                HL7CoreDataDataContext db = new HL7CoreDataDataContext();
                #region ghi log
                string constr = u.MongoDBConnectionString;
                var client = new MongoClient(constr);
                IMongoDatabase dbm = client.GetDatabase(u.MongoDBDataBaseName);
                IMongoCollection<TraceLogMongo> collection = dbm.GetCollection<TraceLogMongo>("TraceLog");
                TraceLogMongo emp = new TraceLogMongo();
                emp.NgaySD = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
                emp.TenBang = "BenhAn_TrangThaiKy";
                emp.KieuTacDong = "Update";
                emp.NguoiSD = u.Pub_sNguoiSD;
                emp.MaMay = MaMay;
                emp.NoiDungSD = JsonConvert.SerializeObject(ttk);
                collection.InsertOne(emp);
                #endregion
                db.spDMTRANGTHAIKY_UPDATE(ttk.STT.ToString(), ttk.IDBA, ttk.TenBS, ttk.TrangThaiKy, ttk.LanKy.ToString(), ttk.DuongDanFile, MaMay, u.Pub_sNguoiSD, ttk.NguoiHuy, ttk.Huy);
                return RedirectToAction("Index");
            }
            else
                return Json(new { success = false, message = "Không có quyền sửa trạng thái ký  !", status = 500 });

        }

        #endregion

        #region View delete trạng thái ký 

        [HttpPost]
        public ActionResult DeleteTrangThaiKy(string IDBA, string STT)
        {
            var u = SessionHelper.GetObjectFromJson<UserProfileSessionData>(HttpContext.Session, "UserProfileSessionData");
            var Quyen = u.ListRoleSession.Where(x => x.ActionDetailsName == "/DMTrangThaiKy/Index/Delete").Count() > 0;
            if (Quyen)
            {
                HL7CoreDataDataContext db = new HL7CoreDataDataContext();
                string MaMay = this.GetLocalIPAddress();
                #region ghi log
                string constr = u.MongoDBConnectionString;
                var client = new MongoClient(constr);
                IMongoDatabase dbm = client.GetDatabase(u.MongoDBDataBaseName);
                IMongoCollection<TraceLogMongo> collection = dbm.GetCollection<TraceLogMongo>("TraceLog");
                TraceLogMongo emp = new TraceLogMongo();
                emp.NgaySD = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
                emp.TenBang = "BenhAn_TrangThaiKy";
                emp.KieuTacDong = "Delete";
                emp.NguoiSD = u.Pub_sNguoiSD;
                emp.MaMay = MaMay;
                emp.NoiDungSD = "Delete IDBA: " + IDBA;
                collection.InsertOne(emp);
                #endregion
                db.spDMTRANGTHAIKY_DELETED(STT, IDBA, MaMay, u.Pub_sNguoiSD);

                return RedirectToAction("Index");
            }
            else
                return Json(new { success = false, message = "Không có quyền xóa trạng thái ký  !", status = 500 });
        }
        [HttpPost]
        public ActionResult DeleteTrangThaiKyUrl(string base64URL, string STT)
        {
            string mss = "";
            string fileName = Path.GetFileName(base64URL);
            string IDBAEMR = fileName.Replace(".pdf", "");
            int idx = IDBAEMR.IndexOf('_');
            string idba = IDBAEMR.Substring(0, idx);
            string loaitailieu = IDBAEMR.Substring(idx + 1);
            var u = SessionHelper.GetObjectFromJson<UserProfileSessionData>(HttpContext.Session, "UserProfileSessionData");
            HL7CoreDataDataContext db = new HL7CoreDataDataContext();
            string MaMay = this.GetLocalIPAddress();
            #region ghi log
            string constr = u.MongoDBConnectionString;
            var client = new MongoClient(constr);
            IMongoDatabase dbm = client.GetDatabase(u.MongoDBDataBaseName);
            IMongoCollection<TraceLogMongo> collection = dbm.GetCollection<TraceLogMongo>("TraceLog");
            TraceLogMongo emp = new TraceLogMongo();
            emp.NgaySD = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
            emp.TenBang = "BenhAn_TrangThaiKy";
            emp.KieuTacDong = "Delete";
            emp.NguoiSD = u.Pub_sNguoiSD;
            emp.MaMay = MaMay;
            emp.NoiDungSD = "Delete IDBA: " + IDBAEMR;
            collection.InsertOne(emp);
            #endregion
            string dk = u.Pub_sNguoiSD;
            string ltl = "1";
            string tenStore = "spDMTrangThaiKy_Delete";
            string connectionString = ConfigurationManager.ConnectionStrings["SqlDataProvider"].ConnectionString + "; connection timeout=600; pooling=true; Max Pool Size=6000;Timeout=600;MultipleActiveResultSets=True";
            using (SqlConnection Connection = new SqlConnection(connectionString))
            {
                Connection.Open();
                using (SqlCommand Command = new SqlCommand(tenStore, Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@IDBA", IDBAEMR);
                    Command.Parameters.AddWithValue("@MaBS", emp.NguoiSD);
                    Command.Parameters.AddWithValue("@ltl", loaitailieu);
                    object result = Command.ExecuteScalar();
                    string pdfFilePath = result != null ? result.ToString() : null;
                    mss += "result :" + result;
                    mss += "pdfFilePath :" + pdfFilePath;
                    WriteLog("Loi: " + mss + " + mss");
                    if (pdfFilePath == "1")
                    {
                        string NoiDung = "Huỷ file ký thành công";
                        string soLan = "1";
                        string action = "Delete";
                        string TenBang = "DMTrangThaiKy";
                        WriteLogKy(NoiDung, loaitailieu, idba, base64URL, soLan, action, TenBang);
                        return Json(new { success = true, message = "Huỷ file ký thành công!", status = 200 });
                    }
                    else
                    {
                        return Json(new { success = false, message = "Huỷ trạng thái ký không thành công !", status = 500 });
                    }


                }
            }

        }





        #endregion

        #region View thêm mới trangthaiKy
        [HttpPost]
        public ActionResult CreateTrangThaiKy(string maBn, string maBS, string tenBS, string trangthaiKy, string lanKy, string duongdanFile, string nguoiHuy)
        {
            var u = SessionHelper.GetObjectFromJson<UserProfileSessionData>(HttpContext.Session, "UserProfileSessionData");
            var Quyen = u.ListRoleSession.Where(x => x.ActionDetailsName == "/DMTrangThaiKy/Index/Create").Count() > 0;
            if (Quyen)
            {
                string MaMay = this.GetLocalIPAddress();
                HL7CoreDataDataContext db = new HL7CoreDataDataContext();
                #region ghi log
                string constr = u.MongoDBConnectionString;
                var client = new MongoClient(constr);
                IMongoDatabase dbm = client.GetDatabase(u.MongoDBDataBaseName);
                IMongoCollection<TraceLogMongo> collection = dbm.GetCollection<TraceLogMongo>("TraceLog");
                TraceLogMongo emp = new TraceLogMongo();
                emp.NgaySD = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
                emp.TenBang = "BenhAn_TrangThaiKy";
                emp.KieuTacDong = "Create";
                emp.NguoiSD = u.Pub_sNguoiSD;
                emp.MaMay = MaMay;
                emp.NoiDungSD = "Create tenBS: " + tenBS;
                collection.InsertOne(emp);
                #endregion
                db.spDMTRANGTHAIKY_CREATE(maBn, maBS, tenBS, trangthaiKy, lanKy, duongdanFile, MaMay, u.Pub_sNguoiSD, nguoiHuy);

                return RedirectToAction("Index");
            }
            else
                return Json(new { success = false, message = "Không có quyền thêm mới trạng thái ký !", status = 500 });
        }

        public DataTable spDMTrangThaiKy_Create(string IDBA, string MaBS, string DuongDanFile, string TenBS)
        {
            string tenStore = "SpInsertURLDMTrangThaiKyERM";
            DataTable dr = new DataTable();
            string StrConection = ConfigurationManager.ConnectionStrings["SqlDataProvider"].ConnectionString + "; connection timeout=6000; pooling=true; Max Pool Size=6000;Timeout=6000;MultipleActiveResultSets=True";
            using (SqlConnection Conection = new SqlConnection(StrConection))
            {
                Conection.Open();
                using (SqlCommand Command = new SqlCommand(tenStore, Conection))
                {
                    Command.CommandType = CommandType.StoredProcedure;
                    Command.Parameters.Add(new SqlParameter("@IDBA", IDBA));
                    Command.Parameters.Add(new SqlParameter("@MaBS ", MaBS));
                    Command.Parameters.Add(new SqlParameter("@TenBS ", TenBS));
                    Command.Parameters.Add(new SqlParameter("@DuongDanFile", DuongDanFile));
                    //Command.ExecuteNonQuery();
                    SqlDataAdapter dp = new SqlDataAdapter(Command);
                    dp.Fill(dr);
                }
                Conection.Close();
                Conection.Dispose();
                return dr;

            }
        }

        #endregion

        //#region Load danh mục trạng thái ký  get all
        //public JsonResult DMTrangThaiKyGetAll()
        //{
        //    var response = _chucDanhService.DMTrangThaiKyGetAll();
        //    return CreateJsonJsonResult(() =>
        //    {
        //        return Json(response, JsonRequestBehavior.AllowGet);
        //    });
        //}
        //#endregion

        #region Export dữ liệu theo các cột được chọn
        [HttpGet]
        public ActionResult ExportExcel(string obj)
        {
            dynamic data = JObject.Parse(obj);
            string key = data.key;
            string columns = data.columns;
            //HttpContext.Server.ScriptTimeout = 90;
            //var dataSource = _chucVuService.ExportDMChucVu(key, columns);
            HL7CoreDataDataContext db = new HL7CoreDataDataContext();
            var dataSource = db.ExportDMTRANGTHAIKY(key, columns);
            string filename = "DMTRANGTHAIKY " + DateTime.Now.ToString() + ".xlsx";
            //MVC4 mVC4 = new MVC4();
            //mVC4.
            ExportToExcel(filename, dataSource);
            return RedirectToAction("/Index");
        }
        #endregion

        #region Import data
        [HttpPost]
        public ActionResult ImportDMTRANGTHAIKY()
        {
            var u = SessionHelper.GetObjectFromJson<UserProfileSessionData>(HttpContext.Session, "UserProfileSessionData");
            var Quyen = u.ListRoleSession.Where(x => x.ActionDetailsName == "/DMTrangThaiKy/Index/ImportDMTRANGTHAIKY").Count() > 0;
            if (Quyen)
            {
                var file = Request.Form.Files[0];
                //HttpPostedFileBase fileName = (HttpPostedFileBase)Request.Form.Files[0];
                string ins = Request.Form["insert"];
                bool insert = Convert.ToBoolean(ins);
                //if (ModelState.IsValid)
                //{
                if (file != null && file.Length > 0)
                {
                    //ExcelDataReader works on binary excel file
                    Stream stream = file.OpenReadStream();
                    //We need to written the Interface.
                    IExcelDataReader reader = null;
                    if (file.FileName.EndsWith(".xls"))
                    {
                        //reads the excel file with .xls extension
                        reader = ExcelReaderFactory.CreateBinaryReader(stream);
                    }
                    else if (file.FileName.EndsWith(".xlsx"))
                    {
                        //reads excel file with .xlsx extension
                        reader = ExcelReaderFactory.CreateOpenXmlReader(stream);
                    }
                    else
                    {
                        //Shows error if uploaded file is not Excel file
                        ModelState.AddModelError("File", "This file format is not supported");
                        return RedirectToAction("Index");
                    }
                    //treats the first row of excel file as Coluymn Names
                    reader.IsFirstRowAsColumnNames = true;
                    //Adding reader data to DataSet()
                    DataSet result = reader.AsDataSet();
                    reader.Close();
                    result.Tables[0].TableName = "BenhAn_TrangThaiKy";
                    for (int i = 0; i < result.Tables[0].Columns.Count; i++)
                    {
                        if (i == 5)
                        {
                            DataColumn newcolumn = new DataColumn("temporary", typeof(DateTime));
                            result.Tables[0].Columns.Add(newcolumn);
                            foreach (DataRow row in result.Tables[0].Rows)
                            {
                                try
                                {
                                    row["temporary"] = Convert.ChangeType(row[i], typeof(DateTime));
                                }
                                catch
                                {
                                }
                            }
                            result.Tables[0].Columns.Remove("NgaySD");
                            newcolumn.ColumnName = "NgaySD";
                        }
                        else
                            result.Tables[0].Columns[i].DataType = typeof(String);
                    }
                    HL7CoreDataDataContext db = new HL7CoreDataDataContext();
                    #region ghi log
                    string MaMay = this.GetLocalIPAddress();
                    string constr = u.MongoDBConnectionString;
                    var client = new MongoClient(constr);
                    IMongoDatabase dbm = client.GetDatabase(u.MongoDBDataBaseName);
                    IMongoCollection<TraceLogMongo> collection = dbm.GetCollection<TraceLogMongo>("TraceLog");
                    TraceLogMongo emp = new TraceLogMongo();
                    emp.NgaySD = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
                    emp.TenBang = "BenhAn_TrangThaiKy";
                    emp.KieuTacDong = "Import";
                    emp.NguoiSD = u.Pub_sNguoiSD;
                    emp.MaMay = MaMay;
                    emp.NoiDungSD = JsonConvert.SerializeObject(result.Tables[0]);
                    collection.InsertOne(emp);
                    #endregion
                    db.ImportDMTRANGTHAIKY(result.Tables[0], insert);
                    //_chucVuService.ImportDMChucVu(result.Tables[0], insert);
                    return RedirectToAction("Index");
                }
                //}
                //else
                //{
                //    ModelState.AddModelError("File", "Please upload your file");
                //}
                return RedirectToAction("Index");
            }
            else
                return Json(new { success = false, message = "Không có quyền thêm mới trạng thái   ký !", status = 500 });
        }
        #endregion
        public void WriteLogKy(string NoiDung, string loaiGiayTo, string Idba, string DuongDanFile, string soLan, string action, string TenBang)
        {
            #region ghi log dang nhap
            var u = Medyx_EMR_BCA.ApiAssets.Helpers.SessionHelper.GetObjectFromJson<UserProfileSessionData>(HttpContext.Session, "UserProfileSessionData");
            string constr = u.MongoDBConnectionString;
            var client = new MongoClient(constr);
            IMongoDatabase dbm = client.GetDatabase(u.MongoDBDataBaseName);
            IMongoCollection<TraceLogMongo> collection = dbm.GetCollection<TraceLogMongo>("TraceLog");
            string MaMay = this.GetLocalIPAddress();
            TraceLogMongo emp = new TraceLogMongo();
            emp.NgaySD = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
            emp.TenBang = TenBang;
            emp.KieuTacDong = action;
            emp.MaNguoiSD = u.Pub_sNguoiSD;
            emp.NguoiSD = u.Pub_sTenNguoiSD;
            emp.IdBa = Idba;
            emp.LoaiGiayTo = loaiGiayTo;
            emp.DuongDanFile = DuongDanFile;
            emp.SoLan = soLan;
            emp.MaMay = MaMay;
            emp.NoiDungSD = NoiDung;
            collection.InsertOne(emp);
            #endregion
        }
    }
    public class SignPdfRequest
    {
        public string FileBase64 { get; set; }
        public string CerUrl { get; set; }
        public string CerPath { get; set; }
        public string CerPass { get; set; }
        public string Id { get; set; }
        public string Serial { get; set; }
        public string PartnerName { get; set; }
        public string SignatureCreator { get; set; }
        public string Reason { get; set; }
        public string Location { get; set; }
        public string FileUrl { get; set; }
    }
    [ApiController]
    [Route("api/[controller]")]
    public class PdfToBase64Controller : ControllerBase
    {
        [HttpPost("{pdfUrl}")]
        public IActionResult ConvertPdfToBase64(string pdfUrl, string IDBA)
        {
            try
            {
                // Tải dữ liệu PDF từ URL
                string pdfData;
                using (WebClient client = new WebClient())
                {
                    pdfData = "http://192.168.1.14:7000/Upload";
                }

                // Chuyển đổi dữ liệu PDF thành chuỗi Base64
                byte[] pdfData64 = System.IO.File.ReadAllBytes(pdfData);

                // Chuyển đổi dữ liệu sang dạng Base64
                string base64String = Convert.ToBase64String(pdfData64);
                string stt = "1";
                string Loaigiayto = "1";
                using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["SqlDataProvider"].ConnectionString))
                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand("SpInsertfilebase64DMTrangThaiKyEMR", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        command.Parameters.AddWithValue("@base64URL", base64String);
                        command.Parameters.AddWithValue("@Idbaemr", IDBA);
                        command.Parameters.AddWithValue("@stt", stt);
                        command.Parameters.AddWithValue("@Loaigiayto", Loaigiayto);
                        //command.Parameters.AddWithValue("@IDBAMaBa", IDBAMaBa);
                        command.ExecuteNonQuery();
                    }
                }
                // Trả về kết quả dưới dạng JSON
                return Ok(new { success = true, base64String });
            }
            catch (Exception ex)
            {
                // Xử lý lỗi và trả về thông báo lỗi
                return StatusCode(500, new { success = false, message = "Đã xảy ra lỗi khi chuyển đổi PDF thành chuỗi Base64." });
            }
        }
    }

}