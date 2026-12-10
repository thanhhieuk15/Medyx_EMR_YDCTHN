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
    [Route("api/benh-an-tam-than")]
    [ApiController]
    public class BenhAnTamThanController : ControllerBase
    {
        private readonly BenhAnTamThanService _benhAnTamThanService;
        private IRepository<BenhAnTamThan> repository = null;
        private UploadFileRespository _uploadFileRespository = null;
        public BenhAnTamThanController(IHttpContextAccessor accessor, BenhAnTamThanService benhAnTamThanService, UploadFileRespository uploadFileRespository = null)
        {
            _benhAnTamThanService = benhAnTamThanService;
            _uploadFileRespository = uploadFileRespository;
            repository = new GenericRepository<BenhAnTamThan>(accessor);
        }
        // GET: api/<BenhAnTamThanController>
        [HttpGet]
        [SetActionContextItem(ActionType.PagedList)]
        public Response<BenhAnTamThan> Get([FromQuery] BenhAnTamThanParameters parameters)
        {
            var user = SessionHelper.GetObjectFromJson<UserSession>(HttpContext.Session, "UserProfileSessionData");
            IQueryable<BenhAnTamThan> query = _benhAnTamThanService.Get(parameters, user);

            return Res<BenhAnTamThan>.Get(query, parameters.PageNumber, parameters.PageSize);
        }
        // GET api/<BenhAnTamThanController>/5
        [HttpGet("{Idba}")]
        public BenhAnTamThan Detail(string Idba, [FromQuery] BenhAnTamThanParameters parameters)
        {
            var model = repository.GetById(Convert.ToDecimal(Idba));
            if (Convert.ToBoolean(parameters.getModelNull) && model == null)
            {
                model = new BenhAnTamThan();
            }
            return model;
        }
  
    
    
    }
}
