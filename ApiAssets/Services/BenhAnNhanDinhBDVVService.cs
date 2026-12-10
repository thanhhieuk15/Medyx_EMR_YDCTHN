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
using Medyx_EMR_BCA.Models;
using Medyx_EMR.ApiAssets.Dto;
using Medyx_EMR_BCA.ApiAssets.Dto;

namespace Medyx_EMR.ApiAssets.Services
{
    public class BenhAnNhanDinhBDVVService
    {
        private IRepository<BenhAnNhanDinhBDVV> repository = null;
        private IHttpContextAccessor _accessor { get; set; }
        private IRepository<DmnhanVien> _dmNhanVien = null;
        public BenhAnNhanDinhBDVVService(IHostingEnvironment hostingEnvironment = null, IOptions<PrintSetting> options = null, IHttpContextAccessor accessor = null, UploadFileRespository uploadFileRespository = null)
        {
            repository = new GenericRepository<BenhAnNhanDinhBDVV>(accessor);
            _dmNhanVien = new GenericRepository<DmnhanVien>(accessor);
            _accessor = accessor;

        }
        private IQueryable<BenhAnNhanDinhBDVVDto> QueryFilter(IQueryable<BenhAnNhanDinhBDVVDto> query, BenhAnNhanDinhBDVVParameters parameters)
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
        public IQueryable<BenhAnNhanDinhBDVVDto> Get(BenhAnNhanDinhBDVVParameters parameters, UserSession user = null)
        {
            var query = from a in repository.Table.Where(x => x.Idba == parameters.Idba)
                        join nguoiDanhGia in _dmNhanVien.Table on a.NguoiDG equals nguoiDanhGia.MaNv
                                               into nguoiDanhGiaGroup
                        from nguoiDanhGiaGroupInfo in nguoiDanhGiaGroup.DefaultIfEmpty()
                        where a.Idba == parameters.Idba
                        select new BenhAnNhanDinhBDVVDto
                        {
                            Idba = a.Idba,
                            MaBa = a.MaBa,
                            MaBn = a.MaBn,
                            STTKhoa = a.STTKhoa,
                            STT = a.STT,
                            TienSuDiUng = a.TienSuDiUng,
                            MoTaTSDU = a.MoTaTSDU,
                            DanhGiaDau = a.DanhGiaDau,
                            ViTri = a.ViTri,
                            ThangDiemVAS = a.ThangDiemVAS,
                            TriGiac = a.TriGiac,
                            TriGiacKhac = a.TriGiacKhac,
                            Da = a.Da,
                            DaKhac = a.DaKhac,
                            Loet = a.Loet,
                            DanhGiaLoet = a.DanhGiaLoet,
                            KieuTho = a.KieuTho,
                            KieuThoKhac = a.KieuThoKhac,
                            Ho = a.Ho,
                            HoKhac = a.HoKhac,
                            TimMach = a.TimMach,
                            TimMachKhac = a.TimMachKhac,
                            An = a.An,
                            AnKhac = a.AnKhac,
                            KieuAn = a.KieuAn,
                            KieuAnKhac = a.KieuAnKhac,
                            DaiTien = a.DaiTien,
                            DaiTienKhac = a.DaiTienKhac,
                            TieuTien = a.TieuTien,
                            TieuTienKhac = a.TieuTienKhac,
                            Nghe = a.Nghe,
                            NgheKhac = a.NgheKhac,
                            Noi = a.Noi,
                            NoiKhac = a.NoiKhac,
                            Nhin = a.Nhin,
                            NhinKhac = a.NhinKhac,
                            VanDong = a.VanDong,
                            VSCN = a.VSCN,
                            VanDeKhac = a.VanDeKhac,
                            NgayDG = a.NgayDG,
                            NguoiDG = a.NguoiDG,
                            Huy = a.Huy,
                            MaMay = a.MaMay,
                            NgayLap = a.NgayLap,
                            NguoiLap = a.NguoiLap,
                            NgaySd = a.NgaySd,
                            NguoiSd = a.NguoiSd,
                            NgayHuy = a.NgayHuy,
                            NguoiHuy = a.NguoiHuy,
                            NguoiDanhGiaDto = new DmnhanVienDto()
                            {
                                MaNv = nguoiDanhGiaGroupInfo.MaNv,
                                HoTen = nguoiDanhGiaGroupInfo.HoTen,
                            },

                        }; ;

            if (user == null || !Convert.ToBoolean(user.Pub_bQadmin))
            {
                query = query.Where(x => !Convert.ToBoolean(x.Huy));
            }

            query = QueryFilter(query, parameters);
            return query;
        }
        public void Store(BenhAnNhanDinhBDVV parameters)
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
        public void Update(decimal idba, int stt, BenhAnNhanDinhBDVV parameters)
        {
            var benhAn = PermissionThrowHelper.GetBenhAnAndCheckPermission(idba);
            var pttt = repository.Table
                .Where(x => x.Idba == idba && x.Huy == null && x.STT == stt).FirstOrDefault();
            parameters.Idba = benhAn.Idba;
            repository.Update(parameters, idba, stt);
        }

        public void Destroy(decimal idba, int stt)
        {
            PermissionThrowHelper.GetBenhAnAndCheckPermission(idba);
            repository.Delete(idba, stt);
        }
        public BenhAnNhanDinhBDVV Detail(decimal idba, int stt)
        {
            return repository.GetById(idba, stt);

        }
    }
}
