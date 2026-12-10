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
using Medyx_EMR_BCA.ApiAssets.Models;
using Medyx_EMR_BCA.Models.DanhMuc;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Math;
using Medyx_EMR.ApiAssets.Dto;
using Medyx_EMR_BCA.ApiAssets.Dto;

namespace Medyx_EMR.ApiAssets.Services
{
    public class BenhAnPhieuGayMeTeCService
    {
        private IRepository<BenhAnPhieuGayMeTeC> repository = null;
        private IRepository<DmnhanVien> _dmNhanVien = null;
        private IRepository<DmthuocDonvitinh> _dmDonVitinh = null;
        private IRepository<Dmthuoc> _dmThuoc = null;
        private IHttpContextAccessor _accessor { get; set; }
        public BenhAnPhieuGayMeTeCService(IHostingEnvironment hostingEnvironment = null, IOptions<PrintSetting> options = null, IHttpContextAccessor accessor = null, UploadFileRespository uploadFileRespository = null)
        {
            repository = new GenericRepository<BenhAnPhieuGayMeTeC>(accessor);
            _dmNhanVien = new GenericRepository<DmnhanVien>(accessor);
            _dmDonVitinh = new GenericRepository<DmthuocDonvitinh>(accessor);
            _dmThuoc = new GenericRepository<Dmthuoc>(accessor);
            _accessor = accessor;

        }
        private IQueryable<BenhAnPhieuGayMeTeCDto> QueryFilter(IQueryable<BenhAnPhieuGayMeTeCDto> query, BenhAnPhieuGayMeTeCParameters parameters)
        {
            var querys = query.ToList();
            if (!string.IsNullOrEmpty(parameters.Search))
            {
            }
            if (!string.IsNullOrEmpty(parameters.MaPhieu))
            {
                query = query.Where(x => x.MaPhieu == parameters.MaPhieu);
            }
            if (!string.IsNullOrEmpty(parameters.Loai))
            {
                query = query.Where(x => x.Loai == parameters.Loai);
            }
            query = SortHelper.ApplySort(query, parameters.SortBy);
            return query;
        }
        public IQueryable<BenhAnPhieuGayMeTeCDto> Get(BenhAnPhieuGayMeTeCParameters parameters, UserSession user = null)
        {

            var query = from a in repository.Table.Where(x => x.Loai == parameters.Loai)
                        join donviTinh in _dmDonVitinh.Table on a.DonVi equals donviTinh.MaDvt
                                       into donViTinhGroup
                        from donViTinhGroupInfo in donViTinhGroup.DefaultIfEmpty()
                        join dmThuoc in _dmThuoc.Table on a.GiaTri equals dmThuoc.MaThuoc
                                       into dmThuocGroup
                        from dmThuocGroupInfo in dmThuocGroup.DefaultIfEmpty()
                        select new BenhAnPhieuGayMeTeCDto
                        {
                            MaPhieu = a.MaPhieu,
                            Loai = a.Loai,
                            GiaTri = a.GiaTri,
                            DonVi = a.DonVi,
                            SoLuong = a.SoLuong,
                            NgayNhap = a.NgayNhap,
                            STT = a.STT,
                            NgayLap = a.NgayLap,
                            NgaySD = a.NgaySD,
                            NguoiSD = a.NguoiSD,
                            MaMay = a.MaMay,
                            Huy = a.Huy,
                            DmDonVi= new DmthuocDonvitinhDto()
                            {
                                MaDvt = donViTinhGroupInfo.MaDvt,
                                TenDvt = donViTinhGroupInfo.TenDvt,
                            },
                            DmThuoc = new DmthuocDto()
                            {
                                MaThuoc = dmThuocGroupInfo.MaThuoc,
                                TenTm = dmThuocGroupInfo.TenTm,
                            },

                        };

            if (user == null || !Convert.ToBoolean(user.Pub_bQadmin))
            {
                query = query.Where(x => !Convert.ToBoolean(x.Huy));
            }

            query = QueryFilter(query, parameters);
            return query;
        }
        public void Store(BenhAnPhieuGayMeTeC parameters)
        {
            var list = repository.Table.Where(x => x.MaPhieu == parameters.MaPhieu).ToList();
            var maxSTT = list.Any() ? list.Max(x => x.STT) : 0;
            int? newSTT = maxSTT + 1;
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
        public void Update(string MaPhieu, int stt, BenhAnPhieuGayMeTeC parameters)
        {
            var entity = repository.Table.FirstOrDefault(x => x.MaPhieu == MaPhieu && x.STT == stt);

            if (entity != null)
            {
                CopyPropertiesExceptKeys(parameters, entity, "MaPhieu", "STT");
                // Đánh dấu là Modified nếu repository không tự làm
                repository.Update(entity);

                repository.Save(); // Đảm bảo hàm này gọi SaveChanges()
            }
        }

        public void Destroy(string maPhieu, int stt)
        {
            repository.Delete(maPhieu, stt);
        }
        public BenhAnPhieuGayMeTeC Detail(string Loai)
        {
            return repository.Table.Where(x => x.Loai == Loai).FirstOrDefault();

        }
    }
}
