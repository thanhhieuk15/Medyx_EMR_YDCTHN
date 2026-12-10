using Medyx_EMR.ApiAssets.Models;
using Medyx_EMR_BCA.ApiAssets.AttributeCustom;
using Medyx_EMR_BCA.ApiAssets.Enums;
using Medyx_EMR_BCA.ApiAssets.Helpers;
using Medyx_EMR_BCA.ApiAssets.Models;
using Medyx_EMR_BCA.ApiAssets.QueryParameters;
using Medyx_EMR_BCA.ApiAssets.Repository;
using Medyx_EMR_BCA.ApiAssets.ResponseHandler;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace Medyx_EMR.Controllers.API.DanhMuc
{
    [Route("api/ma-hoa-cham-soc")]
    [ApiController]
    public class DmMaHoaChamSocController : ControllerBase
    {
        private IRepository<DMMaHoaChamSoc> repository = null;
        public DmMaHoaChamSocController()
        {
            repository = new GenericRepository<DMMaHoaChamSoc>();
        }

        // GET: api/<BenhAnKhoaDieuTriController>
        [HttpGet]
        [SetActionContextItem(ActionType.PagedList)]
        [SetCacheContextItem]
        public Response<DMMaHoaChamSoc> Get([FromQuery] DmbaCombodsParameters parameters)
        {
            var query = repository.Table.AsQueryable();

            if (!string.IsNullOrEmpty(parameters.Ma))
            {
                query = query.Where(x => x.Ma == parameters.Ma ) ;
            }
            if (!string.IsNullOrEmpty(parameters.MaParent))
            {
                query = query.Where(x => x.MaParent == parameters.MaParent || x.MaParent == "QUYUOCKYHIEU");
            }
            if (!string.IsNullOrEmpty(parameters.TenParent))
            {
                query = query.Where(x => x.TenParent == parameters.TenParent);
            }

            return QueryParamsHelper.ResultDanhMucParams<DMMaHoaChamSoc>(repository, query, parameters, "Ma");
        }

        // GET api/<BenhAnKhoaDieuTriController>/5
        [HttpGet("{Ma}")]
        public DMMaHoaChamSoc Detail(string Ma)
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