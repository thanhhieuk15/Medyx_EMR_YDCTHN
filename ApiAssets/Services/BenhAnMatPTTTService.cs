using Medyx.ApiAssets.Models.Configure;
using Medyx_EMR.ApiAssets.Dto;
using Medyx_EMR.ApiAssets.Models;
using Medyx_EMR.ApiAssets.QueryParameters;
using Medyx_EMR_BCA.ApiAssets.Helpers;
using Medyx_EMR_BCA.ApiAssets.Models.Session;
using Medyx_EMR_BCA.ApiAssets.Models;
using Medyx_EMR_BCA.ApiAssets.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using System.Collections.Generic;
using System.Linq;
using System;
using Microsoft.AspNetCore.Hosting;
using Medyx_EMR_BCA.ApiAssets.Dto;

namespace Medyx_EMR.ApiAssets.Services
{
    public class BenhAnMatPTTTService
    {
        private IRepository<BenhAnMatPTTT> repository = null;
        private IRepository<DMLoaiPhauThuatTTMat> LoaiPTTTMatrepository = null;
        private IHttpContextAccessor _accessor { get; set; }
        public BenhAnMatPTTTService(IHostingEnvironment hostingEnvironment = null, IOptions<PrintSetting> options = null, IHttpContextAccessor accessor = null, UploadFileRespository uploadFileRespository = null)
        {
            repository = new GenericRepository<BenhAnMatPTTT>(accessor);
            LoaiPTTTMatrepository = new GenericRepository<DMLoaiPhauThuatTTMat>(accessor);
            _accessor = accessor;

        }
        private IQueryable<BenhAnMatPTTT> QueryFilter(IQueryable<BenhAnMatPTTT> query, ChamSocCoQuanKhacParameters parameters)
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
        public IQueryable<BenhAnMatPTTT> Get(ChamSocCoQuanKhacParameters parameters, UserSession user = null)
        {
            var query = repository.Table.Where(x => x.Idba == parameters.Idba);

            if (user == null || !Convert.ToBoolean(user.Pub_bQadmin))
            {
                query = query.Where(x => !Convert.ToBoolean(x.Huy));
            }

            query = QueryFilter(query, parameters);
            return query;
        }
        public List<BenhAnMatPTTTDto> GetDetailBenhAnPtMat(decimal idba, string loaiPT)
        {
            var query =
                from a in repository.Table
                where a.Idba == idba && a.PhanLoai == loaiPT

                // LEFT JOIN Loai PT
                join b in LoaiPTTTMatrepository.Table.Where(x => x.TenCombo == "LoaiPT")
                    on a.LoaiPTTT equals b.Ma into lb
                from b in lb.DefaultIfEmpty()

                    // LEFT JOIN Noi PT
                join c in LoaiPTTTMatrepository.Table.Where(x => x.TenCombo == "NoiPT")
                    on a.NoiPhauThuat equals c.Ma into lc
                from c in lc.DefaultIfEmpty()

                select new BenhAnMatPTTTDto
                {
                    Idba = a.Idba,
                    STT = a.STT,
                    LoaiPTTT = a.LoaiPTTT,
                    NoiPhauThuat = a.NoiPhauThuat,
                    ThoiDiemPhauThuat = a.ThoiDiemPhauThuat,
                    TenLoaiPTTT = new DMLoaiPhauThuatTTMatDto
                    {
                        Ma = b.Ma,
                        Ten = b.Ten,
                    },

                    TenNoiPT = new DMLoaiPhauThuatTTMatDto
                    {
                        Ma = c.Ma,
                        Ten = c.Ten,
                    },

                    Huy = a.Huy,
                    NgayLap = a.NgayLap,
                    NgayHuy = a.NgayHuy,
                    NgaySd = a.NgaySd,
                };

            return query.ToList();
        }

        public void StoreMat(BenhAnMatPTTT parameters)
        {
            int newSTT = 0;
            var list = repository.Table.Where(x => x.Idba == Convert.ToDecimal(parameters.Idba) && x.PhanLoai == parameters.PhanLoai).ToList();
            var maxSTT = list.Any() ? list.Max(x => x.STT) : 0;
            newSTT = maxSTT + 1;
            var benhAn = PermissionThrowHelper.GetBenhAnAndCheckPermission(parameters.Idba);
            parameters.Idba = benhAn.Idba;
            parameters.STT = newSTT;
            repository.Insert(parameters);
        }
        public void UpdateMat(decimal idba,int stt, BenhAnMatPTTT parameters)
        {
            var benhAn = PermissionThrowHelper.GetBenhAnAndCheckPermission(idba);
            parameters.Idba = benhAn.Idba;
            repository.Update(parameters, idba, stt, parameters.PhanLoai);
        }

        public void Destroy(decimal idba, int sttpt, string loaiPT)
        {
         //   var entity = repository.Table
         //.FirstOrDefault(x =>
         //    x.Idba == Convert.ToDecimal(idba) &&
         //    x.STT == sttpt &&
         //    x.PhanLoai == loaiPT);

         //   if (entity == null) return;

            repository.Delete(idba, sttpt, loaiPT);
        }
    }
}
