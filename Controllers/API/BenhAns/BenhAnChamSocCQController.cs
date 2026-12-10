using Medyx_EMR.ApiAssets.Models;
using Medyx_EMR.ApiAssets.QueryParameters;
using Medyx_EMR.ApiAssets.Services;
using Medyx_EMR_BCA.ApiAssets.AttributeCustom;
using Medyx_EMR_BCA.ApiAssets.Enums;
using Medyx_EMR_BCA.ApiAssets.Models.Session;
using Medyx_EMR_BCA.ApiAssets.Repository;
using Medyx_EMR_BCA.ApiAssets.ResponseHandler;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System;
using Medyx_EMR_BCA.ApiAssets.Helpers;
using Medyx_EMR_BCA.ApiAssets.Models;
using Medyx_EMR_BCA.ApiAssets.Services;
using Medyx_EMR_BCA.ApiAssets.Dto;
using Medyx_EMR_BCA.ApiAssets.QueryParameters;
using System.Collections.Generic;
using Medyx_EMR.ApiAssets.Dto;

namespace Medyx_EMR.Controllers.API.BenhAns
{
    [Route("api/cham-soc-co-quan")]
    [ApiController]
    public class BenhAnChamSocCQController : ControllerBase
    {
        private readonly ChamSocCoQuanKhacService _chamSocCoQuanKhacService;
        private IRepository<BenhAnChamSocCQ> repository = null;
        private UploadFileRespository _uploadFileRespository = null;
        public BenhAnChamSocCQController(IHttpContextAccessor accessor, ChamSocCoQuanKhacService chamSocCoQuanKhacService, UploadFileRespository uploadFileRespository = null)
        {
            _chamSocCoQuanKhacService = chamSocCoQuanKhacService;
            _uploadFileRespository = uploadFileRespository;
            repository = new GenericRepository<BenhAnChamSocCQ>(accessor);
        }

        [HttpGet("{Idba}/getDetail/{stt}")]
        public List<ChamSocCoQuanDto> Detail(decimal idba,int stt, [FromQuery] ChamSocCoQuanKhacParameters parameters)
        {
            var model = _chamSocCoQuanKhacService.GetDetailChamSocCoQuan(idba,stt);
            if (Convert.ToBoolean(parameters.getModelNull) && model == null)
            {
                model = new List<ChamSocCoQuanDto>();
            }
            return model;
        }
        [HttpPost("PostChamSocCoQuanKhac")]
        [SetActionContextItem(ActionType.Create)]
        public ActionResult PostPhauThuatPhieuPttt([FromBody] BenhAnChamSocCQ parameters)
        {
            if (ModelState.IsValid)
            {
                _chamSocCoQuanKhacService.StoreCoQuan(parameters);
            }
            return Ok();
        }
        [HttpPut("{idba}/chi-tiet-update/{stt}/{sttPhieuChamSoc}")]
        [SetActionContextItem(ActionType.Update)]
        public ActionResult Put(decimal idba, int stt,int sttPhieuChamSoc, [FromBody] BenhAnChamSocCQ parameters)
        {
            if (ModelState.IsValid)
            {
                _chamSocCoQuanKhacService.UpdateCoQuan(idba, stt, sttPhieuChamSoc, parameters);
            }
            return Ok();
        }
        // DELETE api/<BenhAnKhoaDieuTriController>/5
        [HttpDelete("{idba}/chi-tiet/{sttpt}")]
        [SetActionContextItem(ActionType.Delete)]
        public ActionResult Delete(decimal idba, int sttpt)
        {
            if (ModelState.IsValid)
            {
                _chamSocCoQuanKhacService.Destroy(idba, sttpt);
            }
            return Ok();
        }

    }
}
