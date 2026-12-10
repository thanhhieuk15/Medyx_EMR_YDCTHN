using CrystalDecisions.CrystalReports.Engine;
using Medyx_EMR.ApiAssets.Dto;
using Medyx_EMR.ApiAssets.Models;
using Medyx_EMR.ApiAssets.QueryParameters;
using Medyx_EMR.ApiAssets.Services;
using Medyx_EMR_BCA.ApiAssets.AttributeCustom;
using Medyx_EMR_BCA.ApiAssets.Enums;
using Medyx_EMR_BCA.ApiAssets.Models.Session;
using Medyx_EMR_BCA.ApiAssets.QueryParameters;
using Medyx_EMR_BCA.ApiAssets.Repository;
using Medyx_EMR_BCA.ApiAssets.ResponseHandler;
using Medyx_EMR_BCA.Models.DBConText;
using Medyx_EMR_BCA.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.IO;
using System.Linq;
using System;

namespace Medyx_EMR.Controllers.API.BenhAns
{
    [Route("api/dung-cu-mo")]
    [ApiController]
    public class BenhAnPhauThuatDungCuMoController : ControllerBase
    {
        private readonly BenhAnPhauThuatDungCuMoService _BenhAnPhauThuatDungCuMoService;
        private IRepository<BenhAnPhauThuatDungCuMo> repository = null;
        private UploadFileRespository _uploadFileRespository = null;
        public BenhAnPhauThuatDungCuMoController(IHttpContextAccessor accessor, BenhAnPhauThuatDungCuMoService BenhAnPhauThuatDungCuMoService, UploadFileRespository uploadFileRespository = null)
        {
            _BenhAnPhauThuatDungCuMoService = BenhAnPhauThuatDungCuMoService;
            _uploadFileRespository = uploadFileRespository;
            repository = new GenericRepository<BenhAnPhauThuatDungCuMo>(accessor);
        }

        [HttpGet]
        // [ResponseCache(VaryByHeader = "User-Agent", Duration = 30)]
        [SetActionContextItem(ActionType.PagedList)]
        public Response<BenhAnPhauThuatDungCuMoDto> Get([FromQuery] BenhAnNhanDinhBDVVParameters parameters)
        {
            var user = Medyx_EMR_BCA.ApiAssets.Helpers.SessionHelper.GetObjectFromJson<UserSession>(HttpContext.Session, "UserProfileSessionData");
            IQueryable<BenhAnPhauThuatDungCuMoDto> benhAnQuery = _BenhAnPhauThuatDungCuMoService.Get(parameters, user);
            var kq = Res<BenhAnPhauThuatDungCuMoDto>.Get(benhAnQuery, parameters.PageNumber, parameters.PageSize);
            return kq;
        }


        // GET api/<BenhAnController>/5
        // Phụ trách hiển thị dữ liệu chi tiết thông tin bệnh nhân trong mục thông tin chung bệnh án
        [HttpGet("{idba}/chi-tiet-update/{stt}")]
        public BenhAnPhauThuatDungCuMo Detail(decimal idba, int stt)
        {
            return _BenhAnPhauThuatDungCuMoService.Detail(idba, stt);
        }
        [HttpPost("PostPhauThuatDungCuMo")]
        [SetActionContextItem(ActionType.Create)]
        public ActionResult PostPhauThuatDungCuMo([FromBody] BenhAnPhauThuatDungCuMo parameters)
        {
            if (ModelState.IsValid)
            {
                _BenhAnPhauThuatDungCuMoService.Store(parameters);
            }
            return Ok();
        }
        [HttpPut("{idba}/chi-tiet-update/{stt}/khoa/{sttkhoa}")]
        [SetActionContextItem(ActionType.Update)]
        public ActionResult Put(decimal idba, int stt,int sttkhoa, [FromBody] BenhAnPhauThuatDungCuMo parameters)
        {
            if (ModelState.IsValid)
            {
                _BenhAnPhauThuatDungCuMoService.Update(idba, stt, sttkhoa, parameters);
            }
            return Ok();
        }
        // DELETE api/<BenhAnKhoaDieuTriController>/5
        [HttpDelete("{idba}/chi-tiet/{stt}/khoa/{sttkhoa}")]
        [SetActionContextItem(ActionType.Delete)]
        public ActionResult Delete(decimal idba, int stt, int sttkhoa)
        {
            if (ModelState.IsValid)
            {
                _BenhAnPhauThuatDungCuMoService.Destroy(idba, stt, sttkhoa);
            }
            return Ok();
        }
     
     
    }
}
