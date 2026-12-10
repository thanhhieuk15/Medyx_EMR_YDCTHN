using Medyx_EMR.ApiAssets.Dto;
using Medyx_EMR.ApiAssets.Models;
using Medyx_EMR.ApiAssets.QueryParameters;
using Medyx_EMR.ApiAssets.Services;
using Medyx_EMR_BCA.ApiAssets.AttributeCustom;
using Medyx_EMR_BCA.ApiAssets.Enums;
using Medyx_EMR_BCA.ApiAssets.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System;

namespace Medyx_EMR.Controllers.API.BenhAns
{
    [Route("api/benh-an-mat-pttt")]
    [ApiController]
    public class BenhAnMatPTTTController : ControllerBase
    {
        private readonly BenhAnMatPTTTService _BenhAnMatPTTTService;
        private IRepository<BenhAnMatPTTT> repository = null;
        private UploadFileRespository _uploadFileRespository = null;
        public BenhAnMatPTTTController(IHttpContextAccessor accessor, BenhAnMatPTTTService BenhAnMatPTTTService, UploadFileRespository uploadFileRespository = null)
        {
            _BenhAnMatPTTTService = BenhAnMatPTTTService;
            _uploadFileRespository = uploadFileRespository;
            repository = new GenericRepository<BenhAnMatPTTT>(accessor);
        }

        [HttpGet("{Idba}/deatil/{loaiPT}")]
        public List<BenhAnMatPTTTDto> Detail(decimal idba,string loaiPT, [FromQuery] ChamSocCoQuanKhacParameters parameters)
        {
            var model = _BenhAnMatPTTTService.GetDetailBenhAnPtMat(idba, loaiPT);
            if (Convert.ToBoolean(parameters.getModelNull) && model == null)
            {
                model = new List<BenhAnMatPTTTDto>();
            }
            return model;
        }
        [HttpPost("PostBenhAnMatPTTT")]
        [SetActionContextItem(ActionType.Create)]
        public ActionResult PostPhauThuatPhieuPttt([FromBody] BenhAnMatPTTT parameters)
        {
            if (ModelState.IsValid)
            {
                _BenhAnMatPTTTService.StoreMat(parameters);
            }
            return Ok();
        }
        [HttpPut("{idba}/chi-tiet-update/{stt}")]
        [SetActionContextItem(ActionType.Update)]
        public ActionResult Put(decimal idba, int stt, [FromBody] BenhAnMatPTTT parameters)
        {
            if (ModelState.IsValid)
            {
                _BenhAnMatPTTTService.UpdateMat(idba,stt, parameters);
            }
            return Ok();
        }
        // DELETE api/<BenhAnKhoaDieuTriController>/5
        [HttpDelete("{idba}/chi-tiet/{sttpt}/{loaiPT}")]
        [SetActionContextItem(ActionType.Delete)]
        public ActionResult Delete(decimal idba, int sttpt,string loaiPT)
        {
            if (ModelState.IsValid)
            {
                _BenhAnMatPTTTService.Destroy(idba, sttpt, loaiPT);
            }
            return Ok();
        }

    }
}
