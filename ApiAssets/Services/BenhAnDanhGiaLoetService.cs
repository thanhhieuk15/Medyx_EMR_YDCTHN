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
using OfficeOpenXml.FormulaParsing.Excel.Functions.Math;
using Medyx_EMR_BCA.ApiAssets.Dto;

namespace Medyx_EMR.ApiAssets.Services
{
    public class BenhAnDanhGiaLoetService
    {
        private IRepository<BenhAnDanhGiaLoet> repository = null;
        private IRepository<DmnhanVien> _dmNhanVien = null;
        private IHttpContextAccessor _accessor { get; set; }
        public BenhAnDanhGiaLoetService(IHostingEnvironment hostingEnvironment = null, IOptions<PrintSetting> options = null, IHttpContextAccessor accessor = null, UploadFileRespository uploadFileRespository = null)
        {
            repository = new GenericRepository<BenhAnDanhGiaLoet>(accessor);
            _dmNhanVien = new GenericRepository<DmnhanVien>(accessor);
            _accessor = accessor;

        }
        private IQueryable<BenhAnDanhGiaLoetDto> QueryFilter(IQueryable<BenhAnDanhGiaLoetDto> query, BenhAnNhanDinhBDVVParameters parameters)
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
        public IQueryable<BenhAnDanhGiaLoetDto> Get(BenhAnNhanDinhBDVVParameters parameters, UserSession user = null)
        {

            var query = from a in repository.Table.Where(x => x.Idba == parameters.Idba)
                        join nguoiDanhGia in _dmNhanVien.Table on a.NguoiDG equals nguoiDanhGia.MaNv
                                        into nguoiDanhGiaGroup
                        from nguoiDanhGiaGroupInfo in nguoiDanhGiaGroup.DefaultIfEmpty()
                        join nguoiCanThiep in _dmNhanVien.Table on a.NguoiCanThiep equals nguoiCanThiep.MaNv
                                         into nguoiCanThiepGroup
                        from nguoiCanThiepGroupInfo in nguoiCanThiepGroup.DefaultIfEmpty()
                        where a.Idba == parameters.Idba
                        select new BenhAnDanhGiaLoetDto
                        {
                            Idba = a.Idba,
                            MaBa = a.MaBa,
                            STTKhoa = a.STTKhoa,
                            STT = a.STT,
                            ThayQuanAo = a.ThayQuanAo,
                            GiuVaiGiuongThang = a.GiuVaiGiuongThang,
                            DungDem = a.DungDem,
                            XoayTro = a.XoayTro,
                            ChemLot = a.ChemLot,
                            DinhDuong = a.DinhDuong,
                            DiChuyen = a.DiChuyen,
                            NangBN = a.NangBN,
                            XoaBop = a.XoaBop,
                            TapVanDong = a.TapVanDong,
                            ChieuDen = a.ChieuDen,
                            ChamSocVetLoet = a.ChamSocVetLoet,
                            ThayQuanAo_DD = a.ThayQuanAo_DD,
                            GiuVaiGiuongThang_DD = a.GiuVaiGiuongThang_DD,
                            DungDem_DD = a.DungDem_DD,
                            XoayTro_DD = a.XoayTro_DD,
                            ChemLot_DD = a.ChemLot_DD,
                            DinhDuong_DD = a.DinhDuong_DD,
                            DiChuyen_DD = a.DiChuyen_DD,
                            NangBN_DD = a.NangBN_DD,
                            XoaBop_DD = a.XoaBop_DD,
                            TapVanDong_DD = a.TapVanDong_DD,
                            ChieuDen_DD = a.ChieuDen_DD,
                            ChamSocVetLoet_DD = a.ChamSocVetLoet_DD,
                            NgayCanThiep = a.NgayCanThiep,
                            NguoiCanThiep = a.NguoiCanThiep,
                            NgayDG = a.NgayDG,
                            NgayDG1 = a.NgayDG1,
                            NhanBietCamGiac = a.NhanBietCamGiac,
                            NhanBietCamGiac1 = a.NhanBietCamGiac1,
                            TinhTrangDa = a.TinhTrangDa,
                            TinhTrangDa1 = a.TinhTrangDa1,
                            HoatDong = a.HoatDong,
                            HoatDong1 = a.HoatDong1,
                            VanDong = a.VanDong,
                            VanDong1 = a.VanDong1,
                            DGDinhDuong = a.DGDinhDuong,
                            DGDinhDuong1 = a.DGDinhDuong1,
                            MaSat = a.MaSat,
                            MaSat1 = a.MaSat1,
                            NguoiDG = a.NguoiDG,
                            NguoiDG1 = a.NguoiDG1,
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
                            NguoiCanThiepDto = new DmnhanVienDto()
                            {
                                MaNv = nguoiCanThiepGroupInfo.MaNv,
                                HoTen = nguoiCanThiepGroupInfo.HoTen,
                            },

                        };

            if (user == null || !Convert.ToBoolean(user.Pub_bQadmin))
            {
                query = query.Where(x => !Convert.ToBoolean(x.Huy));
            }

            query = QueryFilter(query, parameters);
            return query;
        }
        public void Store(BenhAnDanhGiaLoet parameters)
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
        public void Update(decimal idba, int stt, BenhAnDanhGiaLoet parameters)
        {
            var entity = repository.Table.FirstOrDefault(x => x.Idba == idba && x.STT == stt);

            if (entity != null)
            {
                CopyPropertiesExceptKeys(parameters, entity, "Idba", "STT");
                var benhAn = PermissionThrowHelper.GetBenhAnAndCheckPermission(parameters.Idba);
                // Đánh dấu là Modified nếu repository không tự làm
                parameters.MaBa = benhAn.MaBa;
                repository.Update(entity);

                repository.Save(); // Đảm bảo hàm này gọi SaveChanges()
            }
        }

        public void Destroy(decimal idba, int stt)
        {
            PermissionThrowHelper.GetBenhAnAndCheckPermission(idba);
            repository.Delete(idba, stt);
        }
        public BenhAnDanhGiaLoet Detail(decimal idba, int stt)
        {
            return repository.Table.Where(x=>x.Idba == idba && x.STT == stt).FirstOrDefault();

        }
    }
}
