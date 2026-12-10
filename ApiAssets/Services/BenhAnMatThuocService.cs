using Medyx.ApiAssets.Models.Configure;
using Medyx_EMR.ApiAssets.Dto;
using Medyx_EMR.ApiAssets.Models;
using Medyx_EMR.ApiAssets.QueryParameters;
using Medyx_EMR_BCA.ApiAssets.Helpers;
using Medyx_EMR_BCA.ApiAssets.Models.Session;
using Medyx_EMR_BCA.ApiAssets.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using System.Collections.Generic;
using System.Linq;
using System;
using Microsoft.AspNetCore.Hosting;
using Medyx_EMR_BCA.ApiAssets.Models;
using Medyx_EMR_BCA.ApiAssets.Dto;

namespace Medyx_EMR.ApiAssets.Services
{
    public class BenhAnMatThuocService
    {
        private IRepository<BenhAnMatThuoc> repository = null;
        private IRepository<Dmthuoc> _dmThuoc = null;
        private IHttpContextAccessor _accessor { get; set; }
        public BenhAnMatThuocService(IHostingEnvironment hostingEnvironment = null, IOptions<PrintSetting> options = null, IHttpContextAccessor accessor = null, UploadFileRespository uploadFileRespository = null)
        {
            repository = new GenericRepository<BenhAnMatThuoc>(accessor);
            _dmThuoc = new GenericRepository<Dmthuoc>(accessor);
            _accessor = accessor;

        }
        private IQueryable<BenhAnMatThuoc> QueryFilter(IQueryable<BenhAnMatThuoc> query, ChamSocCoQuanKhacParameters parameters)
        {
            var querys = query.ToList();
            if (!string.IsNullOrEmpty(parameters.Search))
            {
            }

            if (parameters.Idba.HasValue)
            {
                query = query.Where(x => x.Idba == parameters.Idba);
            }

            query = SortHelper.ApplySort(query, parameters.SortBy);
            return query;
        }
        public IQueryable<BenhAnMatThuoc> Get(ChamSocCoQuanKhacParameters parameters, UserSession user = null)
        {
            var query = repository.Table.Where(x => x.Idba == parameters.Idba);

            if (user == null || !Convert.ToBoolean(user.Pub_bQadmin))
            {
                query = query.Where(x => !Convert.ToBoolean(x.Huy));
            }

            query = QueryFilter(query, parameters);
            return query;
        }
        public List<BenhAnMatThuocDto> GetDetail(decimal idba)
        {
            var query =
                from a in repository.Table
                where a.Idba == idba
                join dmThuoc in _dmThuoc.Table on a.TenThuoc equals dmThuoc.MaThuoc
                                     into dmThuocGroup
                from dmThuocGroupInfo in dmThuocGroup.DefaultIfEmpty()
                select new BenhAnMatThuocDto
                {
                    Idba = a.Idba,
                    STT = a.STT,
                    TenThuoc = a.TenThuoc,
                    LieuDung = a.LieuDung,
                    ThoiGianSD = a.ThoiGianSD,
                    Mat = a.Mat,
                    GhiChu = a.GhiChu,
                    DmThuoc = new DmthuocDto()
                    {
                        MaThuoc = dmThuocGroupInfo.MaThuoc,
                        TenTm = dmThuocGroupInfo.TenTm,
                    },
                };

            return query.ToList();
        }

        public void Store(BenhAnMatThuoc parameters)
        {
            int newSTT = 0;
            var list = repository.Table.Where(x => x.Idba == Convert.ToDecimal(parameters.Idba)).ToList();
            var maxSTT = list.Any() ? list.Max(x => x.STT) : 0;
            newSTT = maxSTT + 1;
            var benhAn = PermissionThrowHelper.GetBenhAnAndCheckPermission(parameters.Idba);
            parameters.Idba = benhAn.Idba;
            parameters.STT = newSTT;
            repository.Insert(parameters);
        }
        public void Update(decimal idba, int stt, BenhAnMatThuoc parameters)
        {
            var benhAn = PermissionThrowHelper.GetBenhAnAndCheckPermission(idba);
            parameters.Idba = benhAn.Idba;
            repository.Update(parameters, idba, stt);
        }

        public void Destroy(decimal idba, int sttpt)
        {
            repository.Delete(idba, sttpt);
        }
    }
}
