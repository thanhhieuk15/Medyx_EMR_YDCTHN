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
using Medyx_EMR_BCA.Models.DanhMuc;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Math;
using Org.BouncyCastle.Asn1.Pkcs;

namespace Medyx_EMR.ApiAssets.Services
{
    public class BenhAnDanhGiaTTDDService
    {
        private IRepository<BenhAnDanhGiaTTDD> repository = null;
        private IRepository<DmnhanVien> _dmNhanVien = null;
        private IHttpContextAccessor _accessor { get; set; }
        public BenhAnDanhGiaTTDDService(IHostingEnvironment hostingEnvironment = null, IOptions<PrintSetting> options = null, IHttpContextAccessor accessor = null, UploadFileRespository uploadFileRespository = null)
        {
            repository = new GenericRepository<BenhAnDanhGiaTTDD>(accessor);
            _dmNhanVien = new GenericRepository<DmnhanVien>(accessor);
            _accessor = accessor;

        }
        private IQueryable<BenhAnDanhGiaTTDDDto> QueryFilter(IQueryable<BenhAnDanhGiaTTDDDto> query, BenhAnNhanDinhBDVVParameters parameters)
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
        public IQueryable<BenhAnDanhGiaTTDDDto> Get(BenhAnNhanDinhBDVVParameters parameters, UserSession user = null)
        {

            var query = from a in repository.Table.Where(x => x.Idba == parameters.Idba)
                        join bsiDieuTri in _dmNhanVien.Table on a.BSDieuTri equals bsiDieuTri.MaNv
                                        into bsiDieuTriGroup
                        from bsiDieuTriInfor in bsiDieuTriGroup.DefaultIfEmpty()
                        //join truongKhoa in _dmNhanVien.Table on a.TruongKhoa equals truongKhoa.MaNv
                        //                 into truongKhoaGroup
                        //from truongKhoaInfo in truongKhoaGroup.DefaultIfEmpty()
                        //join giamDoc in _dmNhanVien.Table on a.GiamDoc equals giamDoc.MaNv
                        //                 into giamDocGroup
                        //from giamDocInfo in giamDocGroup.DefaultIfEmpty()
                        //join phauthuatvien in _dmNhanVien.Table on a.PhauThuatVien equals phauthuatvien.MaNv
                        //                into phauThuatvienGroup
                        //from phauthuatvienInfor in phauThuatvienGroup.DefaultIfEmpty()
                        //where a.Idba == parameters.Idba
                        select new BenhAnDanhGiaTTDDDto
                        {
                            Idba = a.Idba,
                            MaBa = a.MaBa,
                            MaBn = a.MaBn,
                            STT = a.STT,
                            STTKhoa = a.STTKhoa,
                            ChieuCao = a.ChieuCao,
                            CanNangTruoc = a.CanNangTruoc,
                            CanNangSau = a.CanNangSau,
                            ChuViVongCanhTay = a.ChuViVongCanhTay,
                            Albumin = a.Albumin,
                            Protein = a.Protein,
                            SutCan = a.SutCan,
                            LuongAn = a.LuongAn,
                            BenhLy = a.BenhLy,
                            DuongNuoiAn = a.DuongNuoiAn,
                            HoiChanDD = a.HoiChanDD,
                            TaiDanhGia = a.TaiDanhGia,
                            KQDGTTDDBMI = a.KQDGTTDDBMI,
                            MucDoTTDDBMI = a.MucDoTTDDBMI,
                            KQDGTTDDCanNangChieuCao = a.KQDGTTDDCanNangChieuCao,
                            MucDoTTDDCanNangChieuCao = a.MucDoTTDDCanNangChieuCao,
                            KQDGTTDDChieuCaoTuoi = a.KQDGTTDDChieuCaoTuoi,
                            MucDoTTDDChieuCaoTuoi = a.MucDoTTDDChieuCaoTuoi,
                            KQDGTTDDCanNangTuoi = a.KQDGTTDDCanNangTuoi,
                            MucDoTTDDCanNangTuoi = a.MucDoTTDDCanNangTuoi,
                            KQDGTTDDAlbumin = a.KQDGTTDDAlbumin,
                            MucDoTTDDAlbumin = a.MucDoTTDDAlbumin,
                            KQDGTTDDProtein = a.KQDGTTDDProtein,
                            MucDoTTDDProtein = a.MucDoTTDDProtein,
                            KetLuanTTDD = a.KetLuanTTDD,
                            LanDanhGia = a.LanDanhGia,
                            DeNghiCanThiep = a.DeNghiCanThiep,
                            TocDoTangCan = a.TocDoTangCan,
                            BSDieuTri = a.BSDieuTri,
                            MaKhoa = a.MaKhoa,
                            GhiChu = a.GhiChu,
                            ChanDoan = a.ChanDoan,
                            MaCDAn = a.ChanDoan,
                            CanNangTruocMangThai = a.CanNangTruocMangThai,
                            CSTuNgay = a.CSTuNgay,
                            CSDenNgay = a.CSDenNgay,
                            NgayDG = a.NgayDG,
                            TuoiThaiTheo = a.TuoiThaiTheo,
                            Cannang = a.Cannang,
                            Phu = a.Phu,
                            TeoCo = a.TeoCo,
                            Nhi = a.Nhi,
                            GiamCan6Thang = a.GiamCan6Thang,
                            AnKem3Thang = a.AnKem3Thang,
                            Huy = a.Huy,
                            MaMay = a.MaMay,
                            NgayLap = a.NgayLap,
                            NguoiLap = a.NguoiLap,
                            NgaySd = a.NgaySd,
                            NguoiSd = a.NguoiSd,
                            NgayHuy = a.NgayHuy,
                            NguoiHuy = a.NguoiHuy,
                            BSDieuTriDto= new DmnhanVienDto()
                            {
                                MaNv = bsiDieuTriInfor.MaNv,
                                HoTen = bsiDieuTriInfor.HoTen,
                            }
                        };

            if (user == null || !Convert.ToBoolean(user.Pub_bQadmin))
            {
                query = query.Where(x => !Convert.ToBoolean(x.Huy));
            }

            query = QueryFilter(query, parameters);
            return query;
        }
        public void Store(BenhAnDanhGiaTTDD parameters)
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
        public void Update(decimal idba, int stt,int sttkhoa, BenhAnDanhGiaTTDD parameters)
        {
            var entity = repository.Table.FirstOrDefault(x => x.Idba == idba && x.STT == stt && x.STTKhoa == sttkhoa);

            if (entity != null)
            {
                CopyPropertiesExceptKeys(parameters, entity, "Idba", "STT", "STTKhoa");
                var benhAn = PermissionThrowHelper.GetBenhAnAndCheckPermission(parameters.Idba);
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
        public BenhAnDanhGiaTTDD Detail(decimal idba, int stt, int sttkhoa)
        {
            return repository.GetById(idba, stt,sttkhoa);

        }
    }
}
