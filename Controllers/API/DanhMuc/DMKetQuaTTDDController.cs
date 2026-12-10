using Medyx_EMR.ApiAssets.Models;
using Medyx_EMR.ApiAssets.QueryParameters;
using Medyx_EMR_BCA.ApiAssets.AttributeCustom;
using Medyx_EMR_BCA.ApiAssets.Enums;
using Medyx_EMR_BCA.ApiAssets.Repository;
using Medyx_EMR_BCA.ApiAssets.ResponseHandler;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace Medyx_EMR.Controllers.API.DanhMuc
{
    [Route("api/dm-ket-qua-ttdd")]
    [ApiController]
    public class DMKetQuaTTDDController : ControllerBase
    {
        private IRepository<DMKetQuaTTDD> repository = null;
        public DMKetQuaTTDDController()
        {
            repository = new GenericRepository<DMKetQuaTTDD>();
        }

        // GET: api/<BenhAnKhoaDieuTriController>
        [HttpGet]
        [SetActionContextItem(ActionType.PagedList)]
        [SetCacheContextItem]
        public Response<DMKetQuaTTDD> Get([FromQuery] DMKetQuaTTDDParameters parameters)
        {
            var query = repository.Table.AsQueryable().AsNoTracking();

            if (parameters.MaKQ.HasValue)
            {
                query = query.Where(x => x.MaKQ == parameters.MaKQ);
            }

            if (!string.IsNullOrEmpty(parameters.TenKQ))
            {
                query = query.Where(x => x.TenKQ.ToLower().Contains(parameters.TenKQ.ToLower()));
            }
            if (parameters.Loai.HasValue)
            {
                query = query.Where(x => x.Loai == parameters.Loai);
            }

            var kq = Res<DMKetQuaTTDD>.Get(query, 1, 20);
            return kq;
        }
        // GET api/<BenhAnKhoaDieuTriController>/5
        [HttpGet("{Ma}")]
        public DMKetQuaTTDD Detail(string Ma)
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
