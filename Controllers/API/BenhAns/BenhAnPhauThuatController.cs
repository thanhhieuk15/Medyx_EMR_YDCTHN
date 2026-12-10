using CrystalDecisions.CrystalReports.Engine;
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
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.IO;
using System.Linq;
using Medyx_EMR.ApiAssets.Dto;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Medyx_EMR_BCA.Controllers.API.BenhAnKhoaDieuTris
{
    [Route("api/benh-an-phau-thuat")]
    [ApiController]
    [SessionFilter]
    public class BenhAnPhauThuatController : ControllerBase
    {
        private readonly BenhAnPhauThuatService _benhAnPhauThuatService;

        public BenhAnPhauThuatController(BenhAnPhauThuatService benhAnPhauThuatService)
        {
            _benhAnPhauThuatService = benhAnPhauThuatService;
        }

        // GET: api/<BenhAnKhoaDieuTriController>
        [HttpGet]
        [SetActionContextItem(ActionType.PagedList)]
        public Response<BenhanPhauThuatDto> Get([FromQuery] BenhanPhauThuatParameters parameters)
        {
            var user = SessionHelper.GetObjectFromJson<UserSession>(HttpContext.Session, "UserProfileSessionData");
            IQueryable<BenhanPhauThuatDto> query = _benhAnPhauThuatService.Get(parameters, user);

            return Res<BenhanPhauThuatDto>.Get(query, parameters.PageNumber, parameters.PageSize);
        }

        // GET api/<BenhAnKhoaDieuTriController>/5
        [HttpGet("{idba}/chi-tiet/{stt}")]
        public BenhanPhauThuat Detail(decimal idba, int stt)
        {
            return _benhAnPhauThuatService.Detail(idba, stt);
        }

        // POST api/<BenhAnKhoaDieuTriController>
        [HttpPost]
        [SetActionContextItem(ActionType.Create)]
        [SessionMiddlewareFilter("HSBA/todieutri/phauthuthuat/create", "HSBA/PhieuPhauThuat/create")]
        public ActionResult Post([FromBody] BenhAnPhauThuatCreateVM benhAnPhauThuatCreateVM)
        {
            if (ModelState.IsValid)
            {
                _benhAnPhauThuatService.Store(benhAnPhauThuatCreateVM);
            }
            return Ok();
        }

        // PUT api/<BenhAnKhoaDieuTriController>/5
        [HttpPut("{idba}/chi-tiet/{stt}")]
        [SetActionContextItem(ActionType.Update)]
        [SessionMiddlewareFilter("HSBA/todieutri/phauthuthuat/modify", "HSBA/PhieuPhauThuat/modify")]
        public ActionResult Put(decimal idba, int stt, [FromBody] BenhAnPhauThuatVM benhanPhauThuat)
        {
            if (ModelState.IsValid)
            {
                _benhAnPhauThuatService.Update(idba, stt, benhanPhauThuat);
            }
            return Ok();
        }

        // DELETE api/<BenhAnKhoaDieuTriController>/5
        [HttpDelete("{idba}/chi-tiet/{stt}")]
        [SetActionContextItem(ActionType.Delete)]
        [SessionMiddlewareFilter("HSBA/todieutri/phauthuthuat/delete", "HSBA/PhauThuatThuThuat/delete")]
        public ActionResult Delete(decimal idba, int stt)
        {
            if (ModelState.IsValid)
            {
                _benhAnPhauThuatService.Destroy(idba, stt);
            }
            return Ok();
        }
        [HttpGet("{idba}/print-ba-file/{stt}.pdf")]
        public ActionResult Print(decimal idba, int stt, [FromQuery] PrintParameters parameters)
        {
            string mess = "";
            try
            {
                //"CRPhieuNhanDinhBanDau.rpt";
                string reportfile = "crGiayCCPTTT.rpt";
                string time = DateTime.Now.ToString("yyyyMMddHHmmssffff");
                string idba_stt = idba + "_" + stt;
                string fileName = $"Storage/Print/{time}-{idba_stt}.pdf";
                CamKetGayMeHoiSucDto data = _benhAnPhauThuatService.GetInforBenhAn(idba, stt);
                return PrintPDF(reportfile, fileName, data);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public FileStreamResult PrintPDF(string reportpath, string filename, CamKetGayMeHoiSucDto data)
        {
            try
            {
                var webRootPath = ConfigurationManager.AppSettings["ReportDirectory"].Replace("\\\\", "\\");
                ReportDocument rpt = new ReportDocument();
                string reportfilename = Path.Combine(webRootPath, "Report", reportpath);

                rpt.Load(reportfilename);
                // ⭐ Truyền vào các parameter mà bạn tạo trong report
                rpt.DataDefinition.FormulaFields["TenDVCQ"].Text = "'SỞ Y TẾ'";
                rpt.DataDefinition.FormulaFields["TenBV"].Text = "'BỆNH VIỆN ĐA KHOA Y HỌC CỔ TRUYỀN HÀ NỘI'";
                rpt.DataDefinition.FormulaFields["ChucDanh"].Text = $"'{data.ChucDanh}'";
                rpt.DataDefinition.FormulaFields["Khoa"].Text = $"'{data.Khoa}'";
                rpt.DataDefinition.FormulaFields["TenBS"].Text = $"'{data.TenBS}'";
                rpt.DataDefinition.FormulaFields["hoten"].Text = $"'{data.HoTenBenhNhan}'";
                rpt.DataDefinition.FormulaFields["NamSinh"].Text = $"'{data.NamSinh:dd/MM/yyyy}'";                // Xuất PDF
                Stream stream2 = rpt.ExportToStream(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat);
                stream2.Seek(0, SeekOrigin.Begin);

                string path = webRootPath.Replace("\\ReportHSBA", "") + "\\";
                string fileName = path + filename;

                if (!Directory.Exists(path)) Directory.CreateDirectory(path);
                if (System.IO.File.Exists(fileName)) System.IO.File.Delete(fileName);

                var pdf = new PdfSharp.Pdf.PdfDocument();
                var inputPdf = PdfSharp.Pdf.IO.PdfReader.Open(stream2, PdfSharp.Pdf.IO.PdfDocumentOpenMode.Import);

                foreach (var page in inputPdf.Pages)
                    pdf.AddPage(page);

                pdf.Save(fileName);

                rpt.Close();
                rpt.Dispose();

                return File(new FileStream(fileName, FileMode.Open, FileAccess.Read), "application/pdf");
            }
            catch (Exception ex)
            {
                return null;
            }
        }

    }
}
