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
using Medyx_EMR.ApiAssets.Dto;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Math;
using Medyx_EMR_BCA.ApiAssets.Dto;
using Medyx_EMR_BCA.ApiAssets.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace Medyx_EMR.ApiAssets.Services
{
    public class BenhAnDanhGiaNgaService
    {
        private IRepository<BenhAnDanhGiaNga> repository = null;
        private IRepository<DmnhanVien> _dmNhanVien = null;
        private IHttpContextAccessor _accessor { get; set; }
        public BenhAnDanhGiaNgaService(IHostingEnvironment hostingEnvironment = null, IOptions<PrintSetting> options = null, IHttpContextAccessor accessor = null, UploadFileRespository uploadFileRespository = null)
        {
            repository = new GenericRepository<BenhAnDanhGiaNga>(accessor);
            _dmNhanVien = new GenericRepository<DmnhanVien>(accessor);
            _accessor = accessor;

        }
        private IQueryable<BenhAnDanhGiaNgaDto> QueryFilter(IQueryable<BenhAnDanhGiaNgaDto> query, BenhAnNhanDinhBDVVParameters parameters)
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
        public IQueryable<BenhAnDanhGiaNgaDto> Get(BenhAnNhanDinhBDVVParameters parameters, UserSession user = null)
        {

            var query = from a in repository.Table.Where(x => x.Idba == parameters.Idba)
                        join nguoiDanhGia in _dmNhanVien.Table on a.NguoiDG equals nguoiDanhGia.MaNv
                                        into nguoiDanhGiaGroup
                        from nguoiDanhGiaGroupInfo in nguoiDanhGiaGroup.DefaultIfEmpty()
                        join nguoiCanThiep in _dmNhanVien.Table on a.NguoiCanThiep equals nguoiCanThiep.MaNv
                                         into nguoiCanThiepGroup
                        from nguoiCanThiepGroupInfo in nguoiCanThiepGroup.DefaultIfEmpty()
                        where a.Idba == parameters.Idba
                        select new BenhAnDanhGiaNgaDto
                        {
                            Idba = a.Idba,
                            MaBa = a.MaBa,
                            MaBn = a.MaBn,
                            STTKhoa = a.STTKhoa,
                            STT = a.STT,
                            NgaTrong3Thang1 = a.NgaTrong3Thang1,
                            NgaTrong3Thang2 = a.NgaTrong3Thang2,
                            NgaTrong3Thang3 = a.NgaTrong3Thang3,
                            BenhKem1 = a.BenhKem1,
                            BenhKem2 = a.BenhKem2,
                            BenhKem3 = a.BenhKem3,
                            TruyenDich1 = a.TruyenDich1,
                            TruyenDich2 = a.TruyenDich2,
                            TruyenDich3 = a.TruyenDich3,
                            TuDi1 = a.TuDi1,
                            TuDi2 = a.TuDi2,
                            TuDi3 = a.TuDi3,
                            DiHoTro1 = a.DiHoTro1,
                            DiHoTro2 = a.DiHoTro2,
                            DiHoTro3 = a.DiHoTro3,
                            DiVin1 = a.DiVin1,
                            DiVin2 = a.DiVin2,
                            DiVin3 = a.DiVin3,
                            DiBinhThuong1 = a.DiBinhThuong1,
                            DiBinhThuong2 = a.DiBinhThuong2,
                            DiBinhThuong3 = a.DiBinhThuong3,
                            DiYeu1 = a.DiYeu1,
                            DiYeu2 = a.DiYeu2,
                            DiYeu3 = a.DiYeu3,
                            KhongThangBang1 = a.KhongThangBang1,
                            KhongThangBang2 = a.KhongThangBang2,
                            KhongThangBang3 = a.KhongThangBang3,
                            TinhTao1 = a.TinhTao1,
                            TinhTao2 = a.TinhTao2,
                            TinhTao3 = a.TinhTao3,
                            Quen1 = a.Quen1,
                            Quen2 = a.Quen2,
                            Quen3 = a.Quen3,
                            ThoiGianDG1 = a.ThoiGianDG1,
                            ThoiGianDG2 = a.ThoiGianDG2,
                            ThoiGianDG3 = a.ThoiGianDG3,
                            NguoiDG = a.NguoiDG,
                            Bao1 = a.Bao1,
                            Bao2 = a.Bao2,
                            DatGiuong1 = a.DatGiuong1,
                            DatGiuong2 = a.DatGiuong2,
                            HuongDan1 = a.HuongDan1,
                            HuongDan2 = a.HuongDan2,
                            DamBaoAnhSang1 = a.DamBaoAnhSang1,
                            DamBaoAnhSang2 = a.DamBaoAnhSang2,
                            TuVan1 = a.TuVan1,
                            TuVan2 = a.TuVan2,
                            GiuMT1 = a.GiuMT1,
                            GiuMT2 = a.GiuMT2,
                            DatBien1 = a.DatBien1,
                            DatBien2 = a.DatBien2,
                            ChinhGiuong1 = a.ChinhGiuong1,
                            ChinhGiuong2 = a.ChinhGiuong2,
                            HDSDDungCuHT1 = a.HDSDDungCuHT1,
                            HDSDDungCuHT2 = a.HDSDDungCuHT2,
                            QuanSat1 = a.QuanSat1,
                            QuanSat2 = a.QuanSat2,
                            BoTri1 = a.BoTri1,
                            BoTri2 = a.BoTri2,
                            HoTroDiChuyen1 = a.HoTroDiChuyen1,
                            HoTroDiChuyen2 = a.HoTroDiChuyen2,
                            GiamSat1 = a.GiamSat1,
                            GiamSat2 = a.GiamSat2,
                            BanGiao1 = a.BanGiao1,
                            BanGiao2 = a.BanGiao2,
                            NgayCanThiep1 = a.NgayCanThiep1,
                            NgayCanThiep2 = a.NgayCanThiep2,
                            NguoiCanThiep = a.NguoiCanThiep,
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
        public void Store(BenhAnDanhGiaNga parameters)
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
        public void Update(decimal idba, int stt, BenhAnDanhGiaNga parameters)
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
        public BenhAnDanhGiaNga Detail(decimal idba, int stt)
        {
            return repository.GetById(idba, stt);

        }
    }
}
