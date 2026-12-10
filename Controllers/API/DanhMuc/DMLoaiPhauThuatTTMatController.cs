using Medyx_EMR.ApiAssets.Models;
using Medyx_EMR_BCA.ApiAssets.AttributeCustom;
using Medyx_EMR_BCA.ApiAssets.Enums;
using Medyx_EMR_BCA.ApiAssets.Helpers;
using Medyx_EMR_BCA.ApiAssets.QueryParameters;
using Medyx_EMR_BCA.ApiAssets.Repository;
using Medyx_EMR_BCA.ApiAssets.ResponseHandler;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace Medyx_EMR.Controllers.API.DanhMuc
{
    [Route("api/dm-loai-phau-thuat-mat")]
    [ApiController]
    public class DMLoaiPhauThuatTTMatController : ControllerBase
    {
        private IRepository<DMLoaiPhauThuatTTMat> repository = null;
        public DMLoaiPhauThuatTTMatController()
        {
            repository = new GenericRepository<DMLoaiPhauThuatTTMat>();
        }

        // GET: api/<BenhAnKhoaDieuTriController>
        [HttpGet]
        [SetActionContextItem(ActionType.PagedList)]
        [SetCacheContextItem]
        public Response<DMLoaiPhauThuatTTMat> Get([FromQuery] DmbaCombodsParameters parameters)
        {
            var query = repository.Table.AsQueryable();

            if (!string.IsNullOrEmpty(parameters.Ma))
            {
                query = query.Where(x => x.Ma == parameters.Ma);
            }
            if (!string.IsNullOrEmpty(parameters.TenCombo))
            {
                query = query.Where(x => x.TenCombo == parameters.TenCombo);
            }
         
            return QueryParamsHelper.ResultDanhMucParams<DMLoaiPhauThuatTTMat>(repository, query, parameters, "Ma");
        }

        // GET api/<BenhAnKhoaDieuTriController>/5
        [HttpGet("{Ma}")]
        public DMLoaiPhauThuatTTMat Detail(string Ma)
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
