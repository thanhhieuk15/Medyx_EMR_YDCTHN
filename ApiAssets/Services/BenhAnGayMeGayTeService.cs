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
using Medyx_EMR_BCA.ApiAssets.Dto;
using Medyx_EMR_BCA.Models.DanhMuc;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Math;
using Org.BouncyCastle.Crypto;

namespace Medyx_EMR.ApiAssets.Services
{
    public class BenhAnGayMeGayTeService
    {
        private IRepository<BenhAnGayMeGayTe> repository = null;
        private IRepository<DmnhanVien> _dmNhanVien = null;
        private IHttpContextAccessor _accessor { get; set; }
        public BenhAnGayMeGayTeService(IHostingEnvironment hostingEnvironment = null, IOptions<PrintSetting> options = null, IHttpContextAccessor accessor = null, UploadFileRespository uploadFileRespository = null)
        {
            repository = new GenericRepository<BenhAnGayMeGayTe>(accessor);
            _dmNhanVien = new GenericRepository<DmnhanVien>(accessor);
            _accessor = accessor;

        }
        private IQueryable<BenhAnGayMeGayTe> QueryFilter(IQueryable<BenhAnGayMeGayTe> query, BenhAnNhanDinhBDVVParameters parameters)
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
        public IQueryable<BenhAnGayMeGayTe> Get(BenhAnNhanDinhBDVVParameters parameters, UserSession user = null)
        {

            var query = from a in repository.Table.Where(x => x.Idba == parameters.Idba)
                            //join nguoiVaoVien in _dmNhanVien.Table on a.NguoiTVVV equals nguoiVaoVien.MaNv
                            //               into nguoiVaoVienGroup
                            //from nguoiVaoVienGroupInfo in nguoiVaoVienGroup.DefaultIfEmpty()
                            //join nguoiNamVien in _dmNhanVien.Table on a.NguoiTVNV equals nguoiNamVien.MaNv
                            //               into nguoiNamVienGroup
                            //from nguoiNamVienGroupInfo in nguoiNamVienGroup.DefaultIfEmpty()
                            //join nguoiRaVien in _dmNhanVien.Table on a.NguoiTVRV equals nguoiRaVien.MaNv
                            //             into nguoiRaVienGroup
                            //from nguoiRaVienGroupInfo in nguoiRaVienGroup.DefaultIfEmpty()
                        select new BenhAnGayMeGayTe
                        {
                            Idba = a.Idba,
                            MaBa = a.MaBa,
                            STTKhoa = a.STTKhoa,
                            MaPhieu = a.MaPhieu,
                            STT_PhauThuat = a.STT_PhauThuat,
                            MaBn = a.MaBn,
                            MaKhoa = a.MaKhoa,
                            HoTen = a.HoTen,
                            Tuoi = a.Tuoi,
                            GioiTinh = a.GioiTinh,
                            CanNang = a.CanNang,
                            ChieuCao = a.ChieuCao,
                            NhomMau = a.NhomMau,
                            Buong = a.Buong,
                            SoGiuong = a.SoGiuong,
                            ChanDoan = a.ChanDoan,
                            PP_PhauThuat = a.PP_PhauThuat,
                            Loai_PhauThuat = a.Loai_PhauThuat,
                            GioBatDau = a.GioBatDau,
                            GioKetThuc = a.GioKetThuc,
                            GioGayMe = a.GioGayMe,
                            Ngay_GayMe = a.Ngay_GayMe,
                            PP_VoCam = a.PP_VoCam,
                            BS_GayMe = a.BS_GayMe,
                            BS_PhauThuat = a.BS_PhauThuat,
                            ASA = a.ASA,
                            Mallampati = a.Mallampati,
                            Di_Ung = a.Di_Ung,
                            TienSuThuoc = a.TienSuThuoc,
                            BatThuong_LamSang = a.BatThuong_LamSang,
                            QuanSat = a.QuanSat,
                            NhanXet_KetLuan = a.NhanXet_KetLuan,
                            TongThoiGian_MeTe = a.TongThoiGian_MeTe,
                            NgayLap = a.NgayLap,
                            NgaySD = a.NgaySD,
                            NguoiSD = a.NguoiSD,
                            MaMay = a.MaMay,
                            Huy = a.Huy,
                            TuThe = a.TuThe,
                            TienMe = a.TienMe,
                            TacDung = a.TacDung,
                            CapCuu = a.CapCuu,
                            TenMay = a.TenMay,
                            TenMe = a.TenMe,
                        };

            if (user == null || !Convert.ToBoolean(user.Pub_bQadmin))
            {
                query = query.Where(x => !Convert.ToBoolean(x.Huy));
            }

            query = QueryFilter(query, parameters);
            return query;
        }
        public void Store(BenhAnGayMeGayTe parameters)
        {
            var benhAn = PermissionThrowHelper.GetBenhAnAndCheckPermission(parameters.Idba);
            parameters.Idba = benhAn.Idba;
            parameters.MaBa = benhAn.MaBa;
            parameters.MaBn = benhAn.MaBn;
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
        public void Update(decimal idba, int stt,string maPhieu, BenhAnGayMeGayTe parameters)
        {
            var entity = repository.Table.FirstOrDefault(x => x.Idba == idba && x.STT_PhauThuat == stt && x.MaPhieu == maPhieu);

            if (entity != null)
            {
                CopyPropertiesExceptKeys(parameters, entity, "Idba", "STT_PhauThuat", "MaPhieu");
                var benhAn = PermissionThrowHelper.GetBenhAnAndCheckPermission(parameters.Idba);
                // Đánh dấu là Modified nếu repository không tự làm
                entity.MaBa = benhAn.MaBa;
                entity.MaBn = benhAn.MaBn;
                repository.Update(entity);
                repository.Save(); // Đảm bảo hàm này gọi SaveChanges()
            }
        }

        public void Destroy(decimal idba, int stt, string maPhieu)
        {
            PermissionThrowHelper.GetBenhAnAndCheckPermission(idba);
            repository.Delete(idba, stt, maPhieu);
        }
        public BenhAnGayMeGayTe Detail(decimal idba, int stt, int sttKhoa)
        {
            return repository.Table.Where(x => x.Idba == idba && x.STT_PhauThuat == stt && x.STTKhoa == sttKhoa).FirstOrDefault();

        }
    }
}
