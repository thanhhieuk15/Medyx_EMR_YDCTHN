using Medyx_EMR.ApiAssets.Dto;
using Medyx_EMR.ApiAssets.Models;
using Medyx_EMR.ApiAssets.QueryParameters;
using Medyx_EMR_BCA.ApiAssets.AttributeCustom;
using Medyx_EMR_BCA.ApiAssets.Enums;
using Medyx_EMR_BCA.ApiAssets.Helpers;
using Medyx_EMR_BCA.ApiAssets.Models;
using Medyx_EMR_BCA.ApiAssets.QueryParameters;
using Medyx_EMR_BCA.ApiAssets.Repository;
using Medyx_EMR_BCA.ApiAssets.ResponseHandler;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

namespace Medyx_EMR.Controllers.API.DanhMuc
{
    [Route("api/dm-cach-gay-me")]
    [ApiController]
    public class DMCachGayMeController : ControllerBase
    {
        private IRepository<DMCachGayMe> repository = null;
        public DMCachGayMeController()
        {
            repository = new GenericRepository<DMCachGayMe>();
        }

        // GET: api/<BenhAnKhoaDieuTriController>
        [HttpGet]
        [SetActionContextItem(ActionType.PagedList)]
        [SetCacheContextItem]
        public Response<DMCachGayMe> Get([FromQuery] DmCachGayMeParameters parameters)
        {
            var query = repository.Table.AsQueryable();

            if (!string.IsNullOrEmpty(parameters.MaCGM))
            {
                query = query.Where(x => x.MaCGM == parameters.MaCGM);
            }

            if (!string.IsNullOrEmpty(parameters.TenCGM))
            {
                query = query.Where(x => x.TenCGM.ToLower().Contains(parameters.TenCGM.ToLower()));
            }

            var kq = Res<DMCachGayMe>.Get(query, 1, 20);
            return kq;
        }
        // GET api/<BenhAnKhoaDieuTriController>/5
        [HttpGet("{Ma}")]
        public DMCachGayMe Detail(string Ma)
        {
            var model = repository.GetById(Ma);
            return model;
        }
        //[HttpGet("GetComboDetail")]
        //public DmbaCombods GetComboDetail(string MaParent, string TenParent)
        //{
        //	var model = repository.Table.AsQueryable().Where(x => x.MaParent == MaParent && x.TenParent == TenParent).FirstOrDefault();
        //	return model;
        //}

        // POST api/<BenhAnKhoaDieuTriController>
        [HttpPost]
        public void Post([FromBody] string value)
        {
        }

        // PUT api/<BenhAnKhoaDieuTriController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<BenhAnKhoaDieuTriController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
