using Medyx_EMR.ApiAssets.Models;
using Medyx_EMR.ApiAssets.QueryParameters;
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
    [Route("api/dm-phau-thuat-dung-cu")]
    [ApiController]
    public class DmPhauThuatDungCuController : ControllerBase
    {
        private IRepository<DMPhauThuatDungCu> repository = null;
        public DmPhauThuatDungCuController()
        {
            this.repository = new GenericRepository<DMPhauThuatDungCu>();
        }
        [HttpGet]
        [SetActionContextItem(ActionType.PagedList)]
        [SetCacheContextItem]
        public Response<DMPhauThuatDungCu> Index([FromQuery] DMDungCuMoParameters parameters)
        {
            var query = repository.Table.AsQueryable();

            if (!string.IsNullOrEmpty(parameters.MaDC))
            {
                query = query.Where(x => x.MaDC == parameters.MaDC);
            }

            if (!string.IsNullOrEmpty(parameters.TenDC))
            {
                query = query.Where(x => x.TenDC.ToLower().Contains(parameters.TenDC.ToLower()));
            }

            var kq = Res<DMPhauThuatDungCu>.Get(query, 1, 20);
            return kq;
        }


        [HttpGet("{id}")]
        public DMPhauThuatDungCu show(string id)
        {
            var model = repository.GetById(id);
            return model;
        }

        [HttpPost]
        [SetActionContextItem(ActionType.Create)]
        public ActionResult Add(DMPhauThuatDungCu model)
        {
            if (ModelState.IsValid)
            {
                repository.Insert(model);
                repository.Save();
            }
            return Ok();
        }
        [HttpPost]
        [SetActionContextItem(ActionType.Update)]
        public ActionResult Edit(DMPhauThuatDungCu model)
        {
            if (ModelState.IsValid)
            {
                repository.Update(model);
                repository.Save();
            }
            return Ok();
        }
        [HttpDelete("{id}")]
        [SetActionContextItem(ActionType.Delete)]
        public ActionResult Delete(int id)
        {
            repository.Delete(id);
            repository.Save();
            return Ok();
        }
    }
}
