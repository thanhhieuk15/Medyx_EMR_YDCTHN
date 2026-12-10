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

namespace Medyx_EMR.Controllers.API.BenhAns
{
    [Route("api/benh-an-mat")]
    [ApiController]
    public class BenhAnMatController : ControllerBase
    {
        private readonly BenhAnMatService _benhAnMatService;
        private IRepository<BenhAnMat> repository = null;
        private UploadFileRespository _uploadFileRespository = null;
        public BenhAnMatController(IHttpContextAccessor accessor, BenhAnMatService benhAnMatService, UploadFileRespository uploadFileRespository = null)
        {
            _benhAnMatService = benhAnMatService;
            _uploadFileRespository = uploadFileRespository;
            repository = new GenericRepository<BenhAnMat>(accessor);
        }
        // GET: api/<BenhAnMatController>
        [HttpGet]
        [SetActionContextItem(ActionType.PagedList)]
        public Response<BenhAnMat> Get([FromQuery] BenhAnMatParameters parameters)
        {
            var user = SessionHelper.GetObjectFromJson<UserSession>(HttpContext.Session, "UserProfileSessionData");
            IQueryable<BenhAnMat> query = _benhAnMatService.Get(parameters, user);

            return Res<BenhAnMat>.Get(query, parameters.PageNumber, parameters.PageSize);
        }
        // GET api/<BenhAnMatController>/5
        [HttpGet("{Idba}")]
        public BenhAnMat Detail(string Idba, [FromQuery] BenhAnMatParameters parameters)
        {
            var model = repository.GetById(Convert.ToDecimal(Idba));
            if (Convert.ToBoolean(parameters.getModelNull) && model == null)
            {
                model = new BenhAnMat();
            }
            return model;
        }


    }
}
