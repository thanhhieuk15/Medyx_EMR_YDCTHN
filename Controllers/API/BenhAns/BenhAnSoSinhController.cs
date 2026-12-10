using Medyx_EMR.ApiAssets.Dto;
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
    [Route("api/benh-an-so-sinh")]
    [ApiController]
    public class BenhAnSoSinhController : ControllerBase
    {
        private readonly BenhAnSoSinhService _BenhAnSoSinhService;
        private IRepository<BenhAnSoSinh> repository = null;
        private IRepository<BenhAnTienSuSan> repositoryTienSuSan = null;
        private UploadFileRespository _uploadFileRespository = null;
        public BenhAnSoSinhController(IHttpContextAccessor accessor, BenhAnSoSinhService BenhAnSoSinhService, UploadFileRespository uploadFileRespository = null)
        {
            _BenhAnSoSinhService = BenhAnSoSinhService;
            _uploadFileRespository = uploadFileRespository;
            repository = new GenericRepository<BenhAnSoSinh>(accessor);
            repositoryTienSuSan = new GenericRepository<BenhAnTienSuSan>(accessor);
        }

        // GET: api/<BenhAnPhuSanController>
        [HttpGet]
        [SetActionContextItem(ActionType.PagedList)]
        public Response<BenhAnSoSinh> Get([FromQuery] BenhAnPhuSanParameters parameters)
        {
            var user = SessionHelper.GetObjectFromJson<UserSession>(HttpContext.Session, "UserProfileSessionData");
            IQueryable<BenhAnSoSinh> query = _BenhAnSoSinhService.Get(parameters, user);

            return Res<BenhAnSoSinh>.Get(query, parameters.PageNumber, parameters.PageSize);
        }
        // GET api/<BenhAnPhuSanController>/5
        [HttpGet("{Idba}")]
        public BenhAnSoSinh Detail(string Idba, [FromQuery] BenhAnPhuSanParameters parameters)
        {
            var model = repository.Table.Where(x => x.Idba == Convert.ToDecimal(Idba)).FirstOrDefault();
            int SttSinh = repositoryTienSuSan.Table.Where(x => x.MaBa == model.MaBALQ).Sum(x => x.STT);
            if (SttSinh > 0 && model.Lansinh < 0)
            {
                model.Lansinh = (byte)SttSinh;
            }
            else if (model.Lansinh > 0 && model.Lansinh != SttSinh)
            {
                model.Lansinh = model.Lansinh;
            }
         

            if (Convert.ToBoolean(parameters.getModelNull) && model == null)
            {
                model = new BenhAnSoSinh();
            }
            return model;
        }
        // POST api/<BenhAnKhoaDieuTriController>
        [HttpPost]
        public ActionResult Post([FromBody] BenhAnSoSinh Info)
        {
            if (ModelState.IsValid)
            {
                repository.Insert(Info);
            }
            return Ok();
        }

    }
}
