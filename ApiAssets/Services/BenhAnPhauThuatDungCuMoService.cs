using Medyx.ApiAssets.Models.Configure;
using Medyx_EMR.ApiAssets.Dto;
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
using Medyx_EMR_BCA.ApiAssets.Models;
using Medyx_EMR_BCA.ApiAssets.Dto;

namespace Medyx_EMR.ApiAssets.Services
{
    public class BenhAnPhauThuatDungCuMoService
    {
        private IRepository<BenhAnPhauThuatDungCuMo> repository = null;
        private IRepository<DmnhanVien> _dmNhanVien = null;
        private IRepository<DmthuocDonvitinh> _donvitinh = null;
        private IRepository<DMPhauThuatDungCu> _dmPhauThuatDungCu = null;
        private IHttpContextAccessor _accessor { get; set; }
        public BenhAnPhauThuatDungCuMoService(IHostingEnvironment hostingEnvironment = null, IOptions<PrintSetting> options = null, IHttpContextAccessor accessor = null, UploadFileRespository uploadFileRespository = null)
        {
            repository = new GenericRepository<BenhAnPhauThuatDungCuMo>(accessor);
            _dmNhanVien = new GenericRepository<DmnhanVien>(accessor);
            _donvitinh = new GenericRepository<DmthuocDonvitinh>(accessor);
            _dmPhauThuatDungCu = new GenericRepository<DMPhauThuatDungCu>(accessor);
            _accessor = accessor;

        }
        private IQueryable<BenhAnPhauThuatDungCuMoDto> QueryFilter(IQueryable<BenhAnPhauThuatDungCuMoDto> query, BenhAnNhanDinhBDVVParameters parameters)
        {
            var querys = query.ToList();
            if (!string.IsNullOrEmpty(parameters.Search))
            {
            }
            if (parameters.Idba.HasValue)
            {
                query = query.Where(x => x.Idba == parameters.Idba).OrderBy(a => a.STT);
            } 
            query = SortHelper.ApplySort(query, parameters.SortBy);
            return query;
        }
        public IQueryable<BenhAnPhauThuatDungCuMoDto> Get(BenhAnNhanDinhBDVVParameters parameters, UserSession user = null)
        {

            var query = from a in repository.Table.Where(x => x.Idba == parameters.Idba)
                        join dungcu in _dmPhauThuatDungCu.Table on a.MaDC equals dungcu.MaDC into dungcuGroup
                        from dungcuInfor in dungcuGroup.DefaultIfEmpty()
                        join donvi in _donvitinh.Table on dungcuInfor.MaDVT equals donvi.MaDvt into donViGroup
                        from donViInfo in donViGroup.DefaultIfEmpty()
                        select new BenhAnPhauThuatDungCuMoDto
                        {
                            Idba = a.Idba,
                            MaBa = a.MaBa,
                            MaBn = a.MaBn,
                            STTKhoa = a.STTKhoa,
                            STT = a.STT,
                            MaDC = a.MaDC,
                            GhiChu = a.GhiChu,
                            SLSau = a.SLSau,
                            SLTruoc = a.SLTruoc,
                            DungCu= new DMPhauThuatDungCuDto
                            {
                                MaDC = dungcuInfor.MaDC,
                                TenDC = dungcuInfor.TenDC,
                            },
                            DonVi = new DmthuocDonvitinhDto
                            {
                                MaDvt = donViInfo.MaDvt,
                                TenDvt = donViInfo.TenDvt,
                            },
                            Huy = a.Huy,
                            MaMay = a.MaMay,
                            NgayLap = a.NgayLap,
                            NguoiLap = a.NguoiLap,
                            NgaySd = a.NgaySd,
                            NguoiSd = a.NguoiSd,
                            NgayHuy = a.NgayHuy,
                            NguoiHuy = a.NguoiHuy,

                        };

            if (user == null || !Convert.ToBoolean(user.Pub_bQadmin))
            {
                query = query.Where(x => !Convert.ToBoolean(x.Huy));
            }

            query = QueryFilter(query, parameters);
            return query;
        }
        public void Store(BenhAnPhauThuatDungCuMo parameters)
        {
            var list = repository.Table.Where(x => x.Idba == Convert.ToDecimal(parameters.Idba)).ToList();
            var maxSTT = list.Any() ? list.Max(x => x.STT) : 0;
            int? newSTT = maxSTT + 1;
            var benhAn = PermissionThrowHelper.GetBenhAnAndCheckPermission(parameters.Idba);
            parameters.Idba = benhAn.Idba;
            parameters.MaBn = benhAn.MaBn;
            parameters.MaBa = benhAn.MaBa;
            parameters.STT = newSTT;
            parameters.SLSau = 0;
            parameters.SLTruoc = 0;
            repository.Insert(parameters);
        }
        public static void CopyPropertiesExceptKeys<T>(T source, T destination, params string[] ignoreFields)
        {
            var props = typeof(T).GetProperties()
                .Where(p => p.CanRead && p.CanWrite && !ignoreFields.Contains(p.Name));

            foreach (var prop in props)
            {
                var value = prop.GetValue(source, null);
                prop.SetValue(destination, value, null);
            }
        }
        public void Update(decimal idba, int stt,int sttkhoa, BenhAnPhauThuatDungCuMo parameters)
        {
            var entity = repository.Table.FirstOrDefault(x => x.Idba == idba && x.STT == stt && x.STTKhoa == sttkhoa);

            if (entity != null)
            {
                CopyPropertiesExceptKeys(parameters, entity, "Idba", "STT", "STTKhoa");
                var benhAn = PermissionThrowHelper.GetBenhAnAndCheckPermission(idba);
                entity.MaBn = benhAn.MaBn;
                entity.MaBa = benhAn.MaBa;
                // Đánh dấu là Modified nếu repository không tự làm
                repository.Update(entity);

                repository.Save(); // Đảm bảo hàm này gọi SaveChanges()
            }
        }

        public void Destroy(decimal idba, int stt, int sttkhoa)
        {
            PermissionThrowHelper.GetBenhAnAndCheckPermission(idba);
            repository.Delete(idba, stt, sttkhoa);
        }
        public BenhAnPhauThuatDungCuMo Detail(decimal idba, int stt)
        {
            return repository.GetById(idba, stt);

        }
    }
}
