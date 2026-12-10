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
    public class BenhAnBangKiemTruocPTService
    {
        private IRepository<BenhAnBangKiemTruocPT> repository = null;
        private IRepository<DmnhanVien> _dmNhanVien = null;
        private IHttpContextAccessor _accessor { get; set; }
        public BenhAnBangKiemTruocPTService(IHostingEnvironment hostingEnvironment = null, IOptions<PrintSetting> options = null, IHttpContextAccessor accessor = null, UploadFileRespository uploadFileRespository = null)
        {
            repository = new GenericRepository<BenhAnBangKiemTruocPT>(accessor);
            _dmNhanVien = new GenericRepository<DmnhanVien>(accessor);
            _accessor = accessor;

        }
        private IQueryable<BenhAnBangKiemTruocPTDto> QueryFilter(IQueryable<BenhAnBangKiemTruocPTDto> query, BenhAnNhanDinhBDVVParameters parameters)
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
        public IQueryable<BenhAnBangKiemTruocPTDto> Get(BenhAnNhanDinhBDVVParameters parameters, UserSession user = null)
        {

            var query = from a in repository.Table.Where(x => x.Idba == parameters.Idba)
                        join dungcu in _dmNhanVien.Table on a.DDDungCu equals dungcu.MaNv
                                        into dungcuGroup
                        from dungcuInfor in dungcuGroup.DefaultIfEmpty()
                        join DDKhoaLamSang in _dmNhanVien.Table on a.DDKhoaLS equals DDKhoaLamSang.MaNv
                                         into DDKhoaLamSangGroup
                        from DDKhoaLamSangInfo in DDKhoaLamSangGroup.DefaultIfEmpty()
                        select new BenhAnBangKiemTruocPTDto
                        {
                            Idba = a.Idba,
                            MaBa = a.MaBa,
                            MaBn = a.MaBn,
                            STTKhoa = a.STTKhoa,
                            STT = a.STT,
                            VeSinhVungMo = a.VeSinhVungMo,
                            VeSinhVungMo_GC = a.VeSinhVungMo_GC,
                            DanhDauVungMo = a.DanhDauVungMo,
                            DanhDauVungMo_GC = a.DanhDauVungMo_GC,
                            ThaoTrangSuc = a.ThaoTrangSuc,
                            ThaoTrangSuc_GC = a.ThaoTrangSuc_GC,
                            CatMongTay = a.CatMongTay,
                            CatMongTay_GC = a.CatMongTay_GC,
                            BuocToc = a.BuocToc,
                            BuocToc_GC = a.BuocToc_GC,
                            Thut = a.Thut,
                            Thut_GC = a.Thut_GC,
                            NhinAn = a.NhinAn,
                            NhinAn_GC = a.NhinAn_GC,
                            DeoVongTen = a.DeoVongTen,
                            DeoVongTen_GC = a.DeoVongTen_GC,
                            ThuocDungTruocMo = a.ThuocDungTruocMo,
                            SuDungLuc = a.SuDungLuc,
                            TB = a.TB,
                            TM = a.TM,
                            DDDungCu = a.DDDungCu,
                            DDKhoaLS = a.DDKhoaLS,
                            Huy = a.Huy,
                            MaMay = a.MaMay,
                            NgayLap = a.NgayLap,
                            NguoiLap = a.NguoiLap,
                            NgaySd = a.NgaySd,
                            NguoiSd = a.NguoiSd,
                            NgayHuy = a.NgayHuy,
                            NguoiHuy = a.NguoiHuy,
                            DDDungCuDto = new DmnhanVienDto()
                            {
                                MaNv = dungcuInfor.MaNv,
                                HoTen = dungcuInfor.HoTen,
                            },
                            DDKhoaLamSangDto = new DmnhanVienDto()
                            {
                                MaNv = DDKhoaLamSangInfo.MaNv,
                                HoTen = DDKhoaLamSangInfo.HoTen,
                            },  
                        };

            if (user == null || !Convert.ToBoolean(user.Pub_bQadmin))
            {
                query = query.Where(x => !Convert.ToBoolean(x.Huy));
            }

            query = QueryFilter(query, parameters);
            return query;
        }
        public void Store(BenhAnBangKiemTruocPT parameters)
        {
            var list = repository.Table.Where(x => x.Idba == Convert.ToDecimal(parameters.Idba)).ToList();
            var maxSTT = list.Any() ? list.Max(x => x.STT) : 0;
            int? newSTT = maxSTT + 1;
            var benhAn = PermissionThrowHelper.GetBenhAnAndCheckPermission(parameters.Idba);
            parameters.Idba = benhAn.Idba;
            parameters.MaBn = benhAn.MaBn;
            parameters.MaBa = benhAn.MaBa;
            parameters.STT = newSTT;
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
        public void Update(decimal idba, int stt, BenhAnBangKiemTruocPT parameters)
        {
            var entity = repository.Table.FirstOrDefault(x => x.Idba == idba && x.STT == stt);

            if (entity != null)
            {
                CopyPropertiesExceptKeys(parameters, entity, "Idba", "STT");
                var benhAn = PermissionThrowHelper.GetBenhAnAndCheckPermission(parameters.Idba);
                entity.MaBn = benhAn.MaBn;
                entity.MaBa = benhAn.MaBa;
                // Đánh dấu là Modified nếu repository không tự làm
                repository.Update(entity);

                repository.Save(); // Đảm bảo hàm này gọi SaveChanges()
            }
        }

        public void Destroy(decimal idba, int stt)
        {
            PermissionThrowHelper.GetBenhAnAndCheckPermission(idba);
            repository.Delete(idba, stt);
        }
        public BenhAnBangKiemTruocPT Detail(decimal idba, int stt)
        {
            return repository.GetById(idba, stt);

        }
    }
}
