
using CrystalDecisions.CrystalReports.Engine;
using Medyx_EMR.ApiAssets.Models;
using Medyx_EMR.ApiAssets.QueryParameters;
using Medyx_EMR.ApiAssets.Services;
using Medyx_EMR_BCA.ApiAssets.AttributeCustom;
using Medyx_EMR_BCA.ApiAssets.Enums;
using Medyx_EMR_BCA.ApiAssets.Models.Session;
using Medyx_EMR_BCA.ApiAssets.QueryParameters;
using Medyx_EMR_BCA.ApiAssets.Repository;
using Medyx_EMR_BCA.ApiAssets.ResponseHandler;
using Medyx_EMR_BCA.Models;
using Medyx_EMR_BCA.Models.DBConText;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;

namespace Medyx_EMR.Controllers.API.BenhAns
{
    [Route("api/benh-gay-me-gay-te")]
    [ApiController]
    public class BenhAnGayMeGayTeController : ControllerBase
    {
        private readonly BenhAnGayMeGayTeService _BenhAnGayMeGayTeService;
        private IRepository<BenhAnGayMeGayTe> repository = null;
        private UploadFileRespository _uploadFileRespository = null;
        public BenhAnGayMeGayTeController(IHttpContextAccessor accessor, BenhAnGayMeGayTeService BenhAnGayMeGayTeService, UploadFileRespository uploadFileRespository = null)
        {
            _BenhAnGayMeGayTeService = BenhAnGayMeGayTeService;
            _uploadFileRespository = uploadFileRespository;
            repository = new GenericRepository<BenhAnGayMeGayTe>(accessor);
        }

        [HttpGet]
        // [ResponseCache(VaryByHeader = "User-Agent", Duration = 30)]
        [SetActionContextItem(ActionType.PagedList)]
        public Response<BenhAnGayMeGayTe> Get([FromQuery] BenhAnNhanDinhBDVVParameters parameters)
        {
            var user = Medyx_EMR_BCA.ApiAssets.Helpers.SessionHelper.GetObjectFromJson<UserSession>(HttpContext.Session, "UserProfileSessionData");
            IQueryable<BenhAnGayMeGayTe> benhAnQuery = _BenhAnGayMeGayTeService.Get(parameters, user);
            var kq = Res<BenhAnGayMeGayTe>.Get(benhAnQuery, parameters.PageNumber, parameters.PageSize);
            return kq;
        }


        // GET api/<BenhAnController>/5
        // Phụ trách hiển thị dữ liệu chi tiết thông tin bệnh nhân trong mục thông tin chung bệnh án
        [HttpGet("{idba}/chi-tiet-update/{stt}/{sttKhoa}")]
        public BenhAnGayMeGayTe Detail(decimal idba, int stt, int sttKhoa)
        {
            return _BenhAnGayMeGayTeService.Detail(idba, stt, sttKhoa);
        }
        // Phụ trách hiển thị dữ liệu chi tiết thông tin bệnh nhân trong mục thông tin chung bệnh án
        [HttpGet("SelectNewMaPhieu")]
        public string SelectNewMaPhieu()
        {
            // Lấy mã phiếu lớn nhất, nếu không có thì mặc định = 0
            string maxMaPhieu = repository.Table.Any()
                ? repository.Table.Max(x => x.MaPhieu)
                : "0";

            int newMaPhieu = Convert.ToInt32(maxMaPhieu) + 1;

            return newMaPhieu.ToString();
        }
        [HttpPost("them-moi-benh-an-phieu-gay-me-te")]
        [SetActionContextItem(ActionType.Create)]
        public ActionResult PostDanhGiaNga([FromBody] BenhAnGayMeGayTe parameters)
        {
            if (ModelState.IsValid)
            {
                _BenhAnGayMeGayTeService.Store(parameters);
            }
            return Ok();
        }
        [HttpPut("{idba}/chi-tiet-update/{stt}/maPhieu/{maPhieu}")]
        [SetActionContextItem(ActionType.Update)]
        public ActionResult Put(decimal idba, int stt, string maPhieu, [FromBody] BenhAnGayMeGayTe parameters)
        {
            if (ModelState.IsValid)
            {
                _BenhAnGayMeGayTeService.Update(idba, stt, maPhieu, parameters);
            }
            return Ok();
        }
        // DELETE api/<BenhAnKhoaDieuTriController>/5
        [HttpDelete("{idba}/chi-tiet/{stt}/maPhieu/{maPhieu}")]
        [SetActionContextItem(ActionType.Delete)]
        public ActionResult Delete(decimal idba, int stt, string maPhieu)
        {
            if (ModelState.IsValid)
            {
                _BenhAnGayMeGayTeService.Destroy(idba, stt, maPhieu);
            }
            return Ok();
        }
        [HttpGet("{idba}/print-ba-file/{stt}.pdf")]
        public ActionResult Print(string idba, int stt, [FromQuery] PrintParameters parameters)
        {
            string mess = "";
            try
            {
                DataSet dt = GetInforBenhAn(idba, stt);
                //"CRPhieuNhanDinhBanDau.rpt";
                string reportfile = "CRphieugaymegayte.rpt";
                string time = DateTime.Now.ToString("yyyyMMddHHmmssffff");
                string idba_stt = idba + "_" + stt;
                string fileName = $"Storage/Print/{time}-{idba_stt}.pdf";

                return PrintPDF(reportfile, fileName, dt);
            }
            catch (Exception ex)
            {
                WriteLog("\nError processing PDF file: " + ex.Message + "- mess:" + mess);
                throw ex;
            }
        }
        public DataSet GetInforBenhAn(string maphieu, int stt)
        {
            DataSet dr = new DataSet();
            string tenStore = "spBenhAn_PhieuGay_MeTe_GetBC";
            string StrConection = ConfigurationManager.ConnectionStrings["Medyx_EMR_BCA_SQLConnectionString"].ConnectionString + "; connection timeout=600; pooling=true; Max Pool Size=6000;Timeout=600;MultipleActiveResultSets=True";
            using (SqlConnection Conection = new SqlConnection(StrConection))
            {
                Conection.Open();
                using (SqlCommand Command = new SqlCommand(tenStore, Conection))
                {
                    Command.CommandType = CommandType.StoredProcedure;
                    Command.Parameters.Add(new SqlParameter("@MaPhieu", maphieu));
                    SqlDataAdapter dp = new SqlDataAdapter(Command);
                    dp.Fill(dr);
                }
                return dr;
            }
        }
        public FileStreamResult PrintPDF(string reportpath, string filename, DataSet dt)
        {
            try
            {
                //string webRootPath = AppDomain.CurrentDomain;
                //var webRootPath = Directory.GetCurrentDirectory()+"\\ReportHSBA";
                var webRootPath = ConfigurationManager.AppSettings["ReportDirectory"].Replace("\\\\", "\\");
                //WriteLog("bat dau");
                //string webRootPath = _config.GetValue<string>("ReportDirectory");
                WriteLog("webRootPath: " + webRootPath);
                ReportDocument rpt = new ReportDocument();
                string reportfilename = Path.Combine(webRootPath, "Report", reportpath);
                WriteLog("reportfilename: " + reportfilename);
                rpt.Load(reportfilename);//Crystal Report Path
                if (dt == null || dt.Tables.Count == 0 || dt.Tables[0] == null || dt.Tables[0].Rows.Count == 0)
                {
                    throw new Exception("Không có dữ liệu để hiển thị báo cáo.");
                }
                //dt.Tables[0].TableName = "crPhieuXuat_C_GetAll";
                rpt.SetDataSource(dt);//Get data source. All the data can be read in SQL.
                //string path = webRootPath + "\\temp\\" + DateTime.Now.AddDays(-1).Month.ToString() + DateTime.Now.AddDays(-1).Day.ToString();
                string path = webRootPath.Replace("\\ReportHSBA", "") + "\\";
                //WriteLog("path: " + path);
                string fileName = path + filename;

                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }
                if (System.IO.File.Exists(fileName))
                {
                    System.IO.File.Delete(fileName);
                }
                CrystalDecisions.Shared.ExportRequestContext reqContext = new CrystalDecisions.Shared.ExportRequestContext();
                var exportOptions2 = new CrystalDecisions.Shared.ExportOptions
                {
                    ExportFormatType = CrystalDecisions.Shared.ExportFormatType.PortableDocFormat,
                    FormatOptions = new CrystalDecisions.Shared.PdfFormatOptions { UsePageRange = false, FirstPageNumber = 1, LastPageNumber = 1 }
                };
                reqContext.ExportInfo = exportOptions2;
                var stream2 = rpt.FormatEngine.ExportToStream(reqContext);
                WriteLog("stream2 Error: " + stream2 + reqContext);
                stream2.Seek(0, SeekOrigin.Begin);
                var combinedPdf = new PdfSharp.Pdf.PdfDocument();
                int i = 0;
                foreach (PdfSharp.Pdf.PdfPage page in PdfSharp.Pdf.IO.PdfReader.Open(stream2, PdfSharp.Pdf.IO.PdfDocumentOpenMode.Import).Pages)
                {
                    combinedPdf.AddPage(page);
                    i++;

                }
                combinedPdf.Save(fileName);
                rpt.Close();
                rpt.Dispose();

                FileStream fs = new FileStream(fileName, FileMode.Open, FileAccess.Read);
                return File(fs, "application/pdf");
            }
            catch (Exception ex)
            {
                WriteLog("PrintPDF Error: " + ex.ToString());
                return null;
            }
        }

        public void WriteLog(String log)
        {
            #region ghi log dang nhap
            var u = Medyx_EMR_BCA.ApiAssets.Helpers.SessionHelper.GetObjectFromJson<UserProfileSessionData>(HttpContext.Session, "UserProfileSessionData");

            //string constr = ConfigurationManager.AppSettings["MongoDBconnectionString"];
            //string constr = _config.GetValue<string>("Medyx_BCADatabase:ConnectionString");
            string constr = u.MongoDBConnectionString;
            var client = new MongoClient(constr);
            //IMongoDatabase db = client.GetDatabase("Medyx_BCA");
            //IMongoDatabase dbm = client.GetDatabase(ConfigurationManager.AppSettings["MongoDBDataBase"]);
            //IMongoDatabase dbm = client.GetDatabase(_config.GetValue<string>("Medyx_BCADatabase:DatabaseName"));
            IMongoDatabase dbm = client.GetDatabase(u.MongoDBDataBaseName);
            IMongoCollection<TraceLogMongo> collection = dbm.GetCollection<TraceLogMongo>("TraceLog");
            string MaMay = this.GetLocalIPAddress();
            TraceLogMongo emp = new TraceLogMongo();
            emp.NgaySD = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
            emp.TenBang = "Log";
            emp.KieuTacDong = "Error";
            emp.NguoiSD = u.Pub_sNguoiSD;
            emp.MaMay = MaMay;
            emp.NoiDungSD = "Loi File PDF: " + log;
            collection.InsertOne(emp);
            #endregion
        }
        protected string GetLocalIPAddress()
        {
            string ip = Request.HttpContext.Connection.RemoteIpAddress.ToString();
            return ip;
        }
    }
}
