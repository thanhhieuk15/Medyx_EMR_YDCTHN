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
    [Route("api/benh-an-huyet-hoc-truyen-mau")]
    [ApiController]
    public class BenhAnHuyetHocTruyenMauController : ControllerBase
    {
        private readonly BenhAnHuyetHocTruyenMauService _benhAnHuyetHocTruyenMauService;
        private IRepository<BenhAnHuyetHocTruyenMau> repository = null;
        private UploadFileRespository _uploadFileRespository = null;
        public BenhAnHuyetHocTruyenMauController(IHttpContextAccessor accessor, BenhAnHuyetHocTruyenMauService benhAnHuyetHocTruyenMauService, UploadFileRespository uploadFileRespository = null)
        {
            _benhAnHuyetHocTruyenMauService = benhAnHuyetHocTruyenMauService;
            _uploadFileRespository = uploadFileRespository;
            repository = new GenericRepository<BenhAnHuyetHocTruyenMau>(accessor);
        }
        // GET: api/<BenhAnHuyetHocTruyenMauController>
        [HttpGet]
        [SetActionContextItem(ActionType.PagedList)]
        public Response<BenhAnHuyetHocTruyenMau> Get([FromQuery] BenhAnHuyetHocTMParameterss parameters)
        {
            var user = SessionHelper.GetObjectFromJson<UserSession>(HttpContext.Session, "UserProfileSessionData");
            IQueryable<BenhAnHuyetHocTruyenMau> query = _benhAnHuyetHocTruyenMauService.Get(parameters, user);

            return Res<BenhAnHuyetHocTruyenMau>.Get(query, parameters.PageNumber, parameters.PageSize);
        }
        // GET api/<BenhAnHuyetHocTruyenMauController>/5
        [HttpGet("{Idba}")]
        public BenhAnHuyetHocTruyenMau Detail(string Idba, [FromQuery] BenhAnHuyetHocTMParameterss parameters)
        {
            var model = repository.GetById(Convert.ToDecimal(Idba));
            if (Convert.ToBoolean(parameters.getModelNull) && model == null)
            {
                model = new BenhAnHuyetHocTruyenMau();
            }
            return model;
        }


    }
}
