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
using Medyx_EMR_BCA.Models.DBConText;
using Medyx_EMR_BCA.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using System;
using System.Linq;
using CrystalDecisions.CrystalReports.Engine;
using System.Configuration;
using System.IO;
using System.Data;
using System.Data.SqlClient;
using Spire.Doc;
using System.Windows.Interop;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Medyx_EMR_BCA.Controllers.API.BenhAns
{
	[Route("api/benh-an-phieu-cham-soc")]
	[ApiController]
	//[SessionFilter]
	public class BenhAnPhieuChamSocController : ControllerBase
	{
		private readonly BenhAnPhieuChamSocService _benhAnPhieuChamSocService;

		private UploadFileRespository uploadFileRespository = null;
		public BenhAnPhieuChamSocController(BenhAnPhieuChamSocService benhAnPhieuChamSocService)
		{
			_benhAnPhieuChamSocService = benhAnPhieuChamSocService;
			uploadFileRespository = new UploadFileRespository();
		}

		// GET: api/<BenhAnPhieuChamSocController>
		[HttpGet]
		[SetActionContextItem(ActionType.PagedList)]
		public Response<BenhAnPhieuChamSocDto> Get([FromQuery] BenhAnPhieuChamSocParameters parameters)
		{
			var user = ApiAssets.Helpers.SessionHelper.GetObjectFromJson<UserSession>(HttpContext.Session, "UserProfileSessionData");
			IQueryable<BenhAnPhieuChamSocDto> query = _benhAnPhieuChamSocService.Get(parameters, user);

			return Res<BenhAnPhieuChamSocDto>.Get(query, parameters.PageNumber, parameters.PageSize);
		}


		// GET api/<BenhAnPhieuChamSocController>/5
		[HttpGet("{idba}/chi-tiet/{stt}")]
		public BenhAnPhieuChamSocDetailDto Detail(decimal idba, int stt)
		{
			return _benhAnPhieuChamSocService.Detail(idba, stt);
		}
		// POST api/<BenhAnPhieuChamSocController>
		[HttpPost]
		[SetActionContextItem(ActionType.Create)]
		[SessionMiddlewareFilter("HSBA/TheoDoiVaChamSoc/create")]
		public BenhAnPhieuChamSoc Post([FromBody] BenhAnPhieuChamSocCreateVM benhAnPhieuChamSocVM)
		{
			var benhAnPhieuChamSoc = new BenhAnPhieuChamSoc();
			if (ModelState.IsValid)
			{
				benhAnPhieuChamSoc = _benhAnPhieuChamSocService.Store(benhAnPhieuChamSocVM);
			}
			return benhAnPhieuChamSoc;
		}

		// PUT api/<BenhAnPhieuChamSocController>/5
		[HttpPut("{idba}/chi-tiet/{stt}")]
		[SetActionContextItem(ActionType.Update)]
		[SessionMiddlewareFilter("HSBA/TheoDoiVaChamSoc/modify")]
		public ActionResult Put(decimal idba, int stt, [FromBody] BenhAnPhieuChamSocVM benhAnPhieuChamSocVM)
		{
			if (ModelState.IsValid)
			{
				_benhAnPhieuChamSocService.Update(idba, stt, benhAnPhieuChamSocVM);
			}
			return Ok();
		}

		// DELETE api/<BenhAnPhieuChamSocController>/5
		[HttpDelete("{idba}/chi-tiet/{stt}")]
		[SetActionContextItem(ActionType.Delete)]
		[SessionMiddlewareFilter("HSBA/TheoDoiVaChamSoc/delete")]
		public void Delete(decimal idba, int stt)
		{
			if (ModelState.IsValid)
			{
				_benhAnPhieuChamSocService.Destroy(idba, stt);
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
                string reportfilename = Path.Combine(webRootPath,"Report", reportpath);
                WriteLog("reportfilename: " + reportfilename);
                rpt.Load(reportfilename);//Crystal Report Path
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
                //return fileName;
            }
            catch (Exception ex)
            {
                WriteLog("PrintPDF Error: " + ex.ToString());
                return null;
            }
        }
     
        
        public DataSet GetInforPhieuChamSoc(decimal Idba,string dk, bool QADMIN, int cap)
        {
            DataSet dr = new DataSet();
            string tenStore = "spBenhAn_Chamsoc_find_C123"; 
            string StrConection = ConfigurationManager.ConnectionStrings["Medyx_EMR_BCA_SQLConnectionString"].ConnectionString + "; connection timeout=600; pooling=true; Max Pool Size=6000;Timeout=600;MultipleActiveResultSets=True";
            using (SqlConnection Conection = new SqlConnection(StrConection))
            {
                Conection.Open();
                using (SqlCommand Command = new SqlCommand(tenStore, Conection))
                {
                    Command.CommandType = CommandType.StoredProcedure;
                    Command.Parameters.Add(new SqlParameter("@IDBA", Idba));
                    Command.Parameters.Add(new SqlParameter("@dk", dk));
                    Command.Parameters.Add(new SqlParameter("@QADMIN", QADMIN));
                    Command.Parameters.Add(new SqlParameter("@Cap", cap));
                    SqlDataAdapter dp = new SqlDataAdapter(Command);
                    dp.Fill(dr);
                }
                return dr;
            }
        }

        [HttpGet("{idba}/print-ba-file/{maba}.pdf")]
		//[SessionMiddlewareFilter("HSBA/TheoDoiVaChamSoc/export")]
		public ActionResult Print(decimal idba, [FromQuery] BenhAnChamSocPrintVM info, [FromQuery] PrintParameters parameters)
		{
            string mess = "";
            try
            {
               var phieuChamSoc = _benhAnPhieuChamSocService.GetById(idba, info.Stt[0]);
                string reportfile = "";
                if (phieuChamSoc.CapCs == 1)
                {
                     reportfile = "crBenhAn_ChamSoc_C1_RPT.rpt";
                }
                if(phieuChamSoc.CapCs == 2 || phieuChamSoc.CapCs == 3)
                {
                    reportfile = "crBenhAn_ChamSoc_C23_RPT.rpt";  
                }
                string dk = " and ( (stt in("+ string.Join(",", info.Stt) + ")) )  and a.makhoa =" +phieuChamSoc.MaKhoa;
                bool QADMIN = false;
                DataSet dt = GetInforPhieuChamSoc(idba, dk, QADMIN, (int)phieuChamSoc.CapCs);
                string time = DateTime.Now.ToString("yyyyMMddHHmmssffff");
                string idba_stt = idba.ToString();
                string fileName = $"Storage/Print/{time}-{idba_stt}.pdf";

                return PrintPDF(reportfile, fileName, dt);
            }
            catch (Exception ex)
            {
                WriteLog("\nError processing PDF file: " + ex.Message + "- mess:" + mess);
                throw ex;
            }
            //if (ModelState.IsValid)
            //{
            //    string path = _benhAnPhieuChamSocService.Print(idba, info);
            //    if (parameters.ShouldReturnPath)
            //        return new JsonResult(new { path });
            //    DownloadFileResult downloadFileResult = uploadFileRespository.Download(path, true, true);
            //    return File(downloadFileResult.FileBytes, downloadFileResult.contentType);
            //}
            //return Ok();
        }
        public void WriteLog(String log)
        {
            #region ghi log dang nhap
            var u = ApiAssets.Helpers.SessionHelper.GetObjectFromJson<UserProfileSessionData>(HttpContext.Session, "UserProfileSessionData");

            //string constr = ConfigurationManager.AppSettings["MongoDBconnectionString"];
            //string constr = _config.GetValue<string>("Medyx_BCADatabase:ConnectionString");
            string constr = u.MongoDBConnectionString;
            var client = new MongoClient(constr);
            //IMongoDatabase db = client.GetDatabase("Medyx_BCA");
            //IMongoDatabase dbm = client.GetDatabase(ConfigurationManager.AppSettings["MongoDBDataBase"]);
            //IMongoDatabase dbm = client.GetDatabase(_config.GetValue<string>("Medyx_BCADatabase:DatabaseName"));
            IMongoDatabase dbm = client.GetDatabase(u.MongoDBDataBaseName);
            IMongoCollection<TraceLogMongo> collection = dbm.GetCollection<TraceLogMongo>("TraceLog");
            TraceLogMongo emp = new TraceLogMongo();
            emp.NgaySD = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
            emp.TenBang = "Log";
            emp.KieuTacDong = "Error";
            emp.NguoiSD = u.Pub_sNguoiSD;
            emp.NoiDungSD = "Loi File PDF: " + log;
            collection.InsertOne(emp);
            #endregion
        }
        [HttpGet("{idba}/print-ba-file/so-do/{maba}.pdf")]
		//[SessionMiddlewareFilter("HSBA/TheoDoiVaChamSoc/export")]
		public ActionResult SoDoPrint(decimal idba, [FromQuery] BenhAnChamSocPrintVM info, [FromQuery] PrintParameters parameters)
		{
			if (ModelState.IsValid)
			{
				string path =_benhAnPhieuChamSocService.SoDoPrint(idba, info);
				if (parameters.ShouldReturnPath)
                	return new JsonResult(new { path });
				DownloadFileResult downloadFileResult = uploadFileRespository.Download(path, true, true);
				return File(downloadFileResult.FileBytes, downloadFileResult.contentType);
			}
			return Ok();
		}

        [HttpPost("sao-chep")]
        [SetActionContextItem(ActionType.Create)]
		[SessionMiddlewareFilter("HSBA/TheoDoiVaChamSoc/create")]
        public ActionResult MakeCopy([FromBody] BenhAnPhieuChamSocSaoChepVM parameters)
        {
            if (ModelState.IsValid)
            {
                _benhAnPhieuChamSocService.MakeCopy(parameters);
            }
            return Ok();
        }
    }
}
