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
using Medyx_EMR_BCA.ApiAssets.Models;
using Microsoft.AspNetCore.Hosting;
using Medyx_EMR_BCA.Models.DanhMuc;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Information;
using Medyx_EMR_BCA.ApiAssets.Dto;

namespace Medyx_EMR.ApiAssets.Services
{
    public class BenhAnGDSKService
    {
        private IRepository<BenhAnGDSK> repository = null;
        private IRepository<DmnhanVien> _dmNhanVien = null;
        private IHttpContextAccessor _accessor { get; set; }
        public BenhAnGDSKService(IHostingEnvironment hostingEnvironment = null, IOptions<PrintSetting> options = null, IHttpContextAccessor accessor = null, UploadFileRespository uploadFileRespository = null)
        {
            repository = new GenericRepository<BenhAnGDSK>(accessor);
            _dmNhanVien = new GenericRepository<DmnhanVien>(accessor);
            _accessor = accessor;

        }
        private IQueryable<BenhAnGDSKDto> QueryFilter(IQueryable<BenhAnGDSKDto> query, BenhAnNhanDinhBDVVParameters parameters)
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
        public IQueryable<BenhAnGDSKDto> Get(BenhAnNhanDinhBDVVParameters parameters, UserSession user = null)
        {

            var query = from a in repository.Table.Where(x => x.Idba == parameters.Idba)
                        join nguoiVaoVien in _dmNhanVien.Table on a.NguoiTVVV equals nguoiVaoVien.MaNv
                                       into nguoiVaoVienGroup
                        from nguoiVaoVienGroupInfo in nguoiVaoVienGroup.DefaultIfEmpty()
                        join nguoiNamVien in _dmNhanVien.Table on a.NguoiTVNV equals nguoiNamVien.MaNv
                                       into nguoiNamVienGroup
                        from nguoiNamVienGroupInfo in nguoiNamVienGroup.DefaultIfEmpty()
                        join nguoiRaVien in _dmNhanVien.Table on a.NguoiTVRV equals nguoiRaVien.MaNv
                                     into nguoiRaVienGroup
                        from nguoiRaVienGroupInfo in nguoiRaVienGroup.DefaultIfEmpty()
                        select new BenhAnGDSKDto
                        {
                            Idba = a.Idba,
                            MaBa = a.MaBa,
                            STTKhoa = a.STTKhoa,
                            STT = a.STT,
                            CDBH = a.CDBH,
                            CDBH_HT = a.CDBH_HT,
                            CDBH_HDT = a.CDBH_HDT,
                            PhoBienNoiQui = a.PhoBienNoiQui,
                            PhoBienNoiQui_HT = a.PhoBienNoiQui_HT,
                            PhoBienNoiQui_HDT = a.PhoBienNoiQui_HDT,
                            SDTB = a.SDTB,
                            SDTB_HT = a.SDTB_HT,
                            SDTB_HDT = a.SDTB_HDT,
                            PhoBienDV = a.PhoBienDV,
                            PhoBienDV_HT = a.PhoBienDV_HT,
                            PhoBienDV_HDT = a.PhoBienDV_HDT,
                            CDAn = a.CDAn,
                            CDAn_HT = a.CDAn_HT,
                            CDAn_HDT = a.CDAn_HDT,
                            GiaiThichTT = a.GiaiThichTT,
                            GiaiThichTT_HT = a.GiaiThichTT_HT,
                            GiaiThichTT_HDT = a.GiaiThichTT_HDT,
                            SDThuoc = a.SDThuoc,
                            SDThuoc_HT = a.SDThuoc_HT,
                            SDThuoc_HDT = a.SDThuoc_HDT,
                            TheoDoi = a.TheoDoi,
                            TheoDoi_HT = a.TheoDoi_HT,
                            TheoDoi_HDT = a.TheoDoi_HDT,
                            CDDD = a.CDDD,
                            CDDD_HT = a.CDDD_HT,
                            CDDD_HDT = a.CDBH_HDT,
                            Nga = a.Nga,
                            Nga_HT = a.Nga_HT,
                            Nga_HDT = a.Nga_HDT,
                            VanDong = a.VanDong,
                            VanDong_HT = a.VanDong_HT,
                            VanDong_HDT = a.VanDong_HDT,
                            VSCN = a.VSCN,
                            VSCN_HT = a.VSCN_HT,
                            VSCN_HDT = a.VSCN_HDT,
                            TimHieuTT = a.TimHieuTT,
                            TimHieuTT_HT = a.TimHieuTT_HT,
                            TimHieuTT_HDT = a.TimHieuTT_HDT,
                            CSTaiNha = a.CSTaiNha,
                            CSTaiNha_HT = a.CSTaiNha_HT,
                            CSTaiNha_HDT = a.CSTaiNha_HDT,
                            UongThuoc = a.UongThuoc,
                            UongThuoc_HT = a.UongThuoc_HT,
                            UongThuoc_HDT = a.UongThuoc_HDT,
                            TuVanCD = a.TuVanCD,
                            TuVanCD_HT = a.TuVanCD_HT,
                            TuVanCD_HDT = a.TuVanCD_HDT,
                            KhamDinhKy = a.KhamDinhKy,
                            KhamDinhKy_HT = a.KhamDinhKy_HT,
                            KhamDinhKy_HDT = a.KhamDinhKy_HDT,
                            NgayTVVV = a.NgayTVVV,
                            NguoiTVVV = a.NguoiTVVV,
                            NgayTVNV = a.NgayTVNV,
                            NguoiTVNV = a.NguoiTVNV,
                            NgayTVRV = a.NgayTVRV,
                            NguoiTVRV = a.NguoiTVRV,
                            Huy = a.Huy,
                            MaMay = a.MaMay,
                            NgayLap = a.NgayLap,
                            NguoiLap = a.NguoiLap,
                            NgaySd = a.NgaySd,
                            NguoiSd = a.NguoiSd,
                            NgayHuy = a.NgayHuy,
                            NguoiHuy = a.NguoiHuy,
                            NguoiVaoVienDto = new DmnhanVienDto()
                            {
                                MaNv = nguoiVaoVienGroupInfo.MaNv,
                                HoTen = nguoiVaoVienGroupInfo.HoTen,
                            },
                            NguoiNamVienDto = new DmnhanVienDto()
                            {
                                MaNv = nguoiNamVienGroupInfo.MaNv,
                                HoTen = nguoiNamVienGroupInfo.HoTen,
                            },
                            NguoiRaVienDto = new DmnhanVienDto()
                            {
                                MaNv = nguoiRaVienGroupInfo.MaNv,
                                HoTen = nguoiRaVienGroupInfo.HoTen,
                            },
                        };

            if (user == null || !Convert.ToBoolean(user.Pub_bQadmin))
            {
                query = query.Where(x => !Convert.ToBoolean(x.Huy));
            }

            query = QueryFilter(query, parameters);
            return query;
        }
        public void Store(BenhAnGDSK parameters)
        {
            var list = repository.Table.Where(x => x.Idba == Convert.ToDecimal(parameters.Idba)).ToList();
            var maxSTT = list.Any() ? list.Max(x => x.STT) : 0;
            int? newSTT = maxSTT + 1;
            var benhAn = PermissionThrowHelper.GetBenhAnAndCheckPermission(parameters.Idba);
            parameters.Idba = benhAn.Idba;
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
        public void Update(decimal idba, int stt, BenhAnGDSK parameters)
        {
            var entity = repository.Table.FirstOrDefault(x => x.Idba == idba && x.STT == stt);

            if (entity != null)
            {
                CopyPropertiesExceptKeys(parameters, entity, "Idba", "STT");
                var benhAn = PermissionThrowHelper.GetBenhAnAndCheckPermission(parameters.Idba);
                // Đánh dấu là Modified nếu repository không tự làm
                entity.MaBa = benhAn.MaBa;
                repository.Update(entity);

                repository.Save(); // Đảm bảo hàm này gọi SaveChanges()
            }
        }

        public void Destroy(decimal idba, int stt)
        {
            PermissionThrowHelper.GetBenhAnAndCheckPermission(idba);
            repository.Delete(idba, stt);
        }
        public BenhAnGDSK Detail(decimal idba, int stt)
        {
            return repository.Table.Where(x => x.Idba == idba && x.STT == stt).FirstOrDefault();

        }
    }
}
