using Medyx.ApiAssets.Models.Configure;
using Medyx_EMR.ApiAssets.Models;
using Medyx_EMR.ApiAssets.QueryParameters;
using Medyx_EMR_BCA.ApiAssets.Helpers;
using Medyx_EMR_BCA.ApiAssets.Models.Session;
using Medyx_EMR_BCA.ApiAssets.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using System.Linq;
using System;
using Microsoft.AspNetCore.Hosting;
using Medyx_EMR_BCA.ApiAssets.Dto;
using System.Collections.Generic;
using Medyx_EMR.ApiAssets.Dto;
using Medyx_EMR_BCA.ApiAssets.Models;

namespace Medyx_EMR.ApiAssets.Services
{
    public class ChamSocCoQuanKhacService
    {
        private IRepository<BenhAnChamSocCQ> repository = null;
        private IRepository<BenhAnPhieuChamSoc> _PhieuCSrepository = null;
        private IHttpContextAccessor _accessor { get; set; }
        public ChamSocCoQuanKhacService(IHostingEnvironment hostingEnvironment = null, IOptions<PrintSetting> options = null, IHttpContextAccessor accessor = null, UploadFileRespository uploadFileRespository = null)
        {
            repository = new GenericRepository<BenhAnChamSocCQ>(accessor);
            _PhieuCSrepository = new GenericRepository<BenhAnPhieuChamSoc>(accessor);
            _accessor = accessor;

        }
        private IQueryable<BenhAnChamSocCQ> QueryFilter(IQueryable<BenhAnChamSocCQ> query, ChamSocCoQuanKhacParameters parameters)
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
        public IQueryable<BenhAnChamSocCQ> Get(ChamSocCoQuanKhacParameters parameters, UserSession user = null)
        {
            var query = repository.Table.Where(x => x.Idba == parameters.Idba);

            if (user == null || !Convert.ToBoolean(user.Pub_bQadmin))
            {
                query = query.Where(x => !Convert.ToBoolean(x.Huy));
            }

            query = QueryFilter(query, parameters);
            return query;
        }
        public List<ChamSocCoQuanDto> GetDetailChamSocCoQuan(decimal idba, int stt)
        {
            var DetailBenhanPhauThuatPhieuPtttQuery = repository.Table.Where(x => x.Idba == idba && x.STTPhieuChamSoc == stt);
            return DetailBenhanPhauThuatPhieuPtttQuery.Select(x => new ChamSocCoQuanDto()
            {

                Idba = x.Idba,
                STT = x.STT,
                TuNgay = x.TuNgay,
                DenNgay = x.DenNgay,
                TenCQ = x.TenCQ,
                GiaTri = x.GiaTri,
                STTPhieuChamSoc = x.STTPhieuChamSoc,
                STTKhoa = x.STTKhoa,
                Huy = x.Huy,
                NgayLap = x.NgayLap,
                NgayHuy = x.NgayHuy,
                NgaySd = x.NgaySd,


            }).ToList();
        }
       
        public void StoreCoQuan(BenhAnChamSocCQ parameters)
        {
            int newSTT = 0;
            if (parameters.STTPhieuChamSoc > 0)
            {
                var list = repository.Table.Where(x => x.Idba == Convert.ToDecimal(parameters.Idba) && x.STTPhieuChamSoc == parameters.STTPhieuChamSoc).ToList();
                var maxSTT = list.Any() ? list.Max(x => x.STT) : 0;
                newSTT = maxSTT + 1;
                
            }
            else
            {
                var list = repository.Table.Where(x => x.Idba == Convert.ToDecimal(parameters.Idba) && x.STTPhieuChamSoc == parameters.STTPhieuChamSoc).ToList();
                var listPhieuCS = _PhieuCSrepository.Table.Where(x => x.Idba == Convert.ToDecimal(parameters.Idba)).ToList();
                var maxSTTPhieuCS = listPhieuCS.Any() ? listPhieuCS.Max(x => x.Stt) : 0;
                var maxSTT = list.Any() ? list.Max(x => x.STT) : 0;
                parameters.STTPhieuChamSoc = maxSTTPhieuCS + 1;
                newSTT = maxSTT + 1;
            }
           
            var benhAn = PermissionThrowHelper.GetBenhAnAndCheckPermission(parameters.Idba);
            parameters.Idba = benhAn.Idba;
            parameters.STT = newSTT;
            repository.Insert(parameters);
        }
        public void UpdateCoQuan(decimal idba, int stt,int sttPhieuChamSoc, BenhAnChamSocCQ parameters)
        {
            var benhAn = PermissionThrowHelper.GetBenhAnAndCheckPermission(idba);
            //var pttt = repository.Table
            //    .Where(x => x.Idba == idba && x.Huy == null && x.STT == stt && x.STTPhieuChamSoc == sttPhieuChamSoc).FirstOrDefault();
            parameters.STTPhieuChamSoc = sttPhieuChamSoc;
            parameters.Idba = benhAn.Idba;
            repository.Update(parameters, idba,stt, sttPhieuChamSoc);
        }

        public void Destroy(decimal idba, int sttpt)
        {
            PermissionThrowHelper.GetBenhAnAndCheckPermission(idba);
            repository.Delete(sttpt, idba);
        }
    }
   
}
