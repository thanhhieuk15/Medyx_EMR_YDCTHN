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
    [Route("api/benh-an-mat-thuoc")]
    [ApiController]
    public class BenhAnMatThuocController : ControllerBase
    {
        private readonly BenhAnMatThuocService _BenhAnMatThuocService;
        private IRepository<BenhAnMatThuoc> repository = null;
        private UploadFileRespository _uploadFileRespository = null;
        public BenhAnMatThuocController(IHttpContextAccessor accessor, BenhAnMatThuocService BenhAnMatThuocService, UploadFileRespository uploadFileRespository = null)
        {
            _BenhAnMatThuocService = BenhAnMatThuocService;
            _uploadFileRespository = uploadFileRespository;
            repository = new GenericRepository<BenhAnMatThuoc>(accessor);
        }

        [HttpGet("{Idba}")]
        public List<BenhAnMatThuocDto> Detail(decimal idba, [FromQuery] ChamSocCoQuanKhacParameters parameters)
        {
            var model = _BenhAnMatThuocService.GetDetail(idba);
            if (Convert.ToBoolean(parameters.getModelNull) && model == null)
            {
                model = new List<BenhAnMatThuocDto>();
            }
            return model;
        }
        [HttpPost("them-moi-benh-an-mat-thuoc")]
        [SetActionContextItem(ActionType.Create)]
        public ActionResult PostBenhAnMatThuoc([FromBody] BenhAnMatThuoc parameters)
        {
            if (ModelState.IsValid)
            {
                _BenhAnMatThuocService.Store(parameters);
            }
            return Ok();
        }
        [HttpPut("{idba}/chi-tiet-update/{stt}")]
        [SetActionContextItem(ActionType.Update)]
        public ActionResult Put(decimal idba, int stt, [FromBody] BenhAnMatThuoc parameters)
        {
            if (ModelState.IsValid)
            {
                _BenhAnMatThuocService.Update(idba, stt, parameters);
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
                _BenhAnMatThuocService.Destroy(idba, sttpt);
            }
            return Ok();
        }

    }
}
