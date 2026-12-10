using Medyx_EMR.ApiAssets.Models;
using Medyx_EMR.ApiAssets.QueryParameters;
using Medyx_EMR.ApiAssets.Services;
using Medyx_EMR_BCA.ApiAssets.AttributeCustom;
using Medyx_EMR_BCA.ApiAssets.Enums;
using Medyx_EMR_BCA.ApiAssets.Helpers;
using Medyx_EMR_BCA.ApiAssets.Repository;
using Medyx_EMR_BCA.ApiAssets.ResponseHandler;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System;
using System.Linq;
using Medyx_EMR_BCA.ApiAssets.Models.Session;
using Medyx_EMR.ApiAssets.Dto;

namespace Medyx_EMR.Controllers.API.BenhAns
{
    [Route("api/benh-an-phieu-gay-me-te-c")]
    [ApiController]
    public class BenhAnPhieuGayMeTeCController : ControllerBase
    {
        private IRepository<BenhAnPhieuGayMeTeC> repository = null;
        private BenhAnPhieuGayMeTeCService _BenhAnPhieuGayMeTeCService;
        public BenhAnPhieuGayMeTeCController(IHttpContextAccessor accessor, BenhAnPhieuGayMeTeCService BenhAnPhieuGayMeTeCService)
        {
            repository = new GenericRepository<BenhAnPhieuGayMeTeC>(accessor);
            _BenhAnPhieuGayMeTeCService = BenhAnPhieuGayMeTeCService;
        }
        // GET: api/<BenhAnTienSuSanController>
        [HttpGet]
        [SetActionContextItem(ActionType.PagedList)]
        public Response<BenhAnPhieuGayMeTeCDto> Get([FromQuery] BenhAnPhieuGayMeTeCParameters parameters)
        {
            var user = Medyx_EMR_BCA.ApiAssets.Helpers.SessionHelper.GetObjectFromJson<UserSession>(HttpContext.Session, "UserProfileSessionData");
            IQueryable<BenhAnPhieuGayMeTeCDto> benhAnQuery = _BenhAnPhieuGayMeTeCService.Get(parameters, user);
            var kq = Res<BenhAnPhieuGayMeTeCDto>.Get(benhAnQuery, parameters.PageNumber, parameters.PageSize);
            return kq;
        }
        // GET api/<BenhAnKhoaDieuTriController>/5
        [HttpGet("{MaPhieu}")]
        public List<BenhAnPhieuGayMeTeC> Detail(string MaPhieu, [FromQuery] BenhAnPhieuGayMeTeCParameters parameters)
        {
            List<BenhAnPhieuGayMeTeC> model = repository.Table.Where(x => x.MaPhieu == MaPhieu).ToList();
            if (Convert.ToBoolean(parameters.getModelNull) && model == null)
            {
                model = new List<BenhAnPhieuGayMeTeC>();
            }
            return model;
        }

        // POST api/<BenhAnKhoaDieuTriController>
        [HttpPost("them-moi-gay-me-te-c")]
        [SetActionContextItem(ActionType.Create)]
        public ActionResult Post([FromBody] BenhAnPhieuGayMeTeC Info)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var list = repository.Table.Where(x => x.MaPhieu == Info.MaPhieu).ToList();
                    var maxSTT = list.Any() ? list.Max(x => x.STT) : 0;
                    int? newSTT = maxSTT + 1;
                    Info.STT = newSTT;
                    repository.Insert(Info);
                }
                catch (Exception ex)
                {

                    throw ex;
                }
             
            }
            return Ok();
        }

        // PUT api/<BenhAnKhoaDieuTriController>/5
        [HttpPut("{MaPhieu}/cap-nhat-benh-an-phieu-gay-me-c/{stt}")]
        [SetActionContextItem(ActionType.Update)]
        public ActionResult Put(string MaPhieu, int stt, [FromBody] BenhAnPhieuGayMeTeC Info)
        {
            if (ModelState.IsValid)
            {
                _BenhAnPhieuGayMeTeCService.Update(MaPhieu, stt, Info);
                //repository.Update(Info, MaPhieu, stt);
            }
            return Ok();
        }

        // DELETE api/<BenhAnKhoaDieuTriController>/5
        [HttpDelete("{maPhieu}/xoa-benh-an-phieu-gay-me-c/{stt}")]
        [SetActionContextItem(ActionType.Delete)]
        public ActionResult Delete(string maPhieu, int stt)
        {

            if (ModelState.IsValid)
            {
                _BenhAnPhieuGayMeTeCService.Destroy(maPhieu, stt);
            }
            return Ok();

        }
    }
}
