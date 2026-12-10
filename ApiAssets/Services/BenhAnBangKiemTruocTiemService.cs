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
using Medyx_EMR_BCA.Models.HSBA;
using Medyx_EMR_BCA.ApiAssets.Dto;

namespace Medyx_EMR.ApiAssets.Services
{
    public class BenhAnBangKiemTruocTiemService
    {
        private IRepository<BenhAnBangKiemTruocTiem> repository = null;
        private IRepository<DmnhanVien> _dmNhanVien = null;
        private IHttpContextAccessor _accessor { get; set; }
        public BenhAnBangKiemTruocTiemService(IHostingEnvironment hostingEnvironment = null, IOptions<PrintSetting> options = null, IHttpContextAccessor accessor = null, UploadFileRespository uploadFileRespository = null)
        {
            repository = new GenericRepository<BenhAnBangKiemTruocTiem>(accessor);
            _dmNhanVien = new GenericRepository<DmnhanVien>(accessor);
            _accessor = accessor;

        }
        private IQueryable<BenhAnBangKiemTruocTiemDto> QueryFilter(IQueryable<BenhAnBangKiemTruocTiemDto> query, BenhAnNhanDinhBDVVParameters parameters)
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
        public IQueryable<BenhAnBangKiemTruocTiemDto> Get(BenhAnNhanDinhBDVVParameters parameters, UserSession user = null)
        {

            var query = from a in repository.Table.Where(x => x.Idba == parameters.Idba)
                        join nguoiSL in _dmNhanVien.Table on a.NguoiSL equals nguoiSL.MaNv
                                        into nguoiSLGroup
                        from nguoiSLInfor in nguoiSLGroup.DefaultIfEmpty()

                        select new BenhAnBangKiemTruocTiemDto
                        {
                            STT = a.STT,
                            Idba = a.Idba,
                            MaBa = a.MaBa,
                            MaBn = a.MaBn,
                            STTKhoa = a.STTKhoa,
                            TuoiThai = a.TuoiThai,
                            HbsAg = a.HbsAg,
                            KQ = a.KQ,
                            SKChuaOn = a.SKChuaOn,
                            Sot = a.Sot,
                            Khoc = a.Khoc,
                            Da = a.Da,
                            Bu = a.Bu,
                            TuoiThai28 = a.TuoiThai28,
                            TuoiThai34 = a.TuoiThai34,
                            HIV = a.HIV,
                            ChongChiDinh = a.ChongChiDinh,
                            CoChongChiDinh = a.CoChongChiDinh,
                            Kham = a.Kham,
                            ChuyenKhoa = a.ChuyenKhoa,
                            LyDo = a.LyDo,
                            KetQua = a.KetQua,
                            NgaySL = a.NgaySL,
                            NguoiSL = a.NguoiSL,
                            NgaySinh = a.NgaySinh,
                            KetLuan = a.KetLuan,
                            HoTenBo = a.HoTenBo,
                            CanNang = a.CanNang,
                            NhietDo = a.NhietDo,
                            NguoiSLDto = new DmnhanVienDto()
                            {
                                MaNv = nguoiSLInfor.MaNv,
                                HoTen = nguoiSLInfor.HoTen
                            },
                            MaMay = a.MaMay,
                            Huy = a.Huy,
                            NgayLap = a.NgayLap,
                            NgayHuy = a.NgayHuy,
                            NgaySd = a.NgaySd,
                            NguoiHuy = a.NguoiHuy,
                            NguoiSd = a.NguoiSd,
                        };
            if (user == null || !Convert.ToBoolean(user.Pub_bQadmin))
            {
                query = query.Where(x => !Convert.ToBoolean(x.Huy));
            }

            query = QueryFilter(query, parameters);
            return query;
        }
        public void Store(BenhAnBangKiemTruocTiem parameters)
        {
            var list = repository.Table.Where(x => x.Idba == Convert.ToDecimal(parameters.Idba)).ToList();
            var maxSTT = list.Any() ? list.Max(x => x.STT) : 0;
            int newSTT = maxSTT + 1;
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
        public void Update(decimal idba, int stt, BenhAnBangKiemTruocTiem parameters)
        {
            var entity = repository.Table.FirstOrDefault(x => x.Idba == idba && x.STT == stt);

            if (entity != null)
            {
                CopyPropertiesExceptKeys(parameters, entity, "Idba", "STT");
                var benhAn = PermissionThrowHelper.GetBenhAnAndCheckPermission(idba);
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
        public BenhAnBangKiemTruocTiem Detail(decimal idba, int stt)
        {

            var result = repository.Table
                .FirstOrDefault(x => x.Idba == idba && x.STT == stt);
            return result;

        }
    }
}
