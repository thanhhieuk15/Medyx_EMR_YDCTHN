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
using Microsoft.Extensions.Hosting;
using Medyx_EMR_BCA.ApiAssets.Models;
using System.Reflection;
using Medyx_EMR_BCA.ApiAssets.Dto;
using Medyx_EMR_BCA.Models.DanhMuc;
using OfficeOpenXml.FormulaParsing.Excel.Functions.DateTime;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Information;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Numeric;

namespace Medyx_EMR.ApiAssets.Services
{
    public class BenhAnTomTatMoService
    {
        private IRepository<BenhAnTomTatMo> repository = null;
        private IRepository<DmnhanVien> _dmNhanVien = null;
        private IHttpContextAccessor _accessor { get; set; }
        public BenhAnTomTatMoService(IHostingEnvironment hostingEnvironment = null, IOptions<PrintSetting> options = null, IHttpContextAccessor accessor = null, UploadFileRespository uploadFileRespository = null)
        {
            repository = new GenericRepository<BenhAnTomTatMo>(accessor);
            _dmNhanVien = new GenericRepository<DmnhanVien>(accessor);
            _accessor = accessor;

        }
        private IQueryable<BenhAnTomTatMoDto> QueryFilter(IQueryable<BenhAnTomTatMoDto> query, BenhAnNhanDinhBDVVParameters parameters)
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
        public IQueryable<BenhAnTomTatMoDto> Get(BenhAnNhanDinhBDVVParameters parameters, UserSession user = null)
        {

            var query = from a in repository.Table.Where(x => x.Idba == parameters.Idba)
                        join bsiGayMe in _dmNhanVien.Table on a.BSGayMe equals bsiGayMe.MaNv
                                        into bsiGayMeGroup
                        from bsiGayMeInfor in bsiGayMeGroup.DefaultIfEmpty()
                        join truongKhoa in _dmNhanVien.Table on a.TruongKhoa equals truongKhoa.MaNv
                                         into truongKhoaGroup
                        from truongKhoaInfo in truongKhoaGroup.DefaultIfEmpty()
                        join giamDoc in _dmNhanVien.Table on a.GiamDoc equals giamDoc.MaNv
                                         into giamDocGroup
                        from giamDocInfo in giamDocGroup.DefaultIfEmpty()
                        join phauthuatvien in _dmNhanVien.Table on a.PhauThuatVien equals phauthuatvien.MaNv
                                        into phauThuatvienGroup
                        from phauthuatvienInfor in phauThuatvienGroup.DefaultIfEmpty()
                        where a.Idba == parameters.Idba
                        select new BenhAnTomTatMoDto
                        {
                            Idba = a.Idba,
                            MaBa = a.MaBa,
                            MaBn = a.MaBn,
                            STTKhoa = a.STTKhoa,
                            STT = a.STT,
                            ChanDoanTruocMo = a.ChanDoanTruocMo,
                            TomTatBA = a.TomTatBA,
                            Quick = a.Quick,
                            TCA = a.TCA,
                            Prothrombine = a.Prothrombine,
                            HC = a.HC,
                            HTC = a.HTC,
                            HGB = a.HGB,
                            BC = a.BC,
                            TrungTinh = a.TrungTinh,
                            NhomMau = a.NhomMau,
                            MC = a.MC,
                            MD = a.MD,
                            IonDo = a.IonDo,
                            NA_Plus = a.NA_Plus,
                            Ca_Plus = a.Ca_Plus,
                            CL = a.CL,
                            K_Plus = a.K_Plus,
                            Dam = a.Dam,
                            Duong = a.Duong,
                            URE = a.URE,
                            Bilirubine = a.Bilirubine,
                            ToanPhan = a.ToanPhan,
                            TrucTiep = a.TrucTiep,
                            GianTiep = a.GianTiep,
                            Albumine = a.Albumine,
                            Duong_NT = a.Duong_NT,
                            HC_NT = a.HC_NT,
                            BC_NT = a.BC_NT,
                            TruNieu = a.TruNieu,
                            XQuang = a.XQuang,
                            DienTamDo = a.DienTamDo,
                            XNKhac = a.XNKhac,
                            PMDaKT = a.PMDaKT,
                            PPPhauThuat = a.PPPhauThuat,
                            DuKienPPVoCam = a.DuKienPPVoCam,
                            PhauThuatVien = a.PhauThuatVien,
                            DuKienNgayMo = a.DuKienNgayMo,
                            GiamDoc = a.GiamDoc,    
                            BSGayMe = a.BSGayMe,
                            TruongKhoa = a.TruongKhoa,
                            Huy = a.Huy,
                            MaMay = a.MaMay,
                            NgayLap = a.NgayLap,
                            NguoiLap = a.NguoiLap,
                            NgaySd = a.NgaySd,
                            NguoiSd = a.NguoiSd,
                            NgayHuy = a.NgayHuy,
                            NguoiHuy = a.NguoiHuy,
                            BsiGayMe = new DmnhanVienDto()
                            {
                                MaNv = bsiGayMeInfor.MaNv,
                                HoTen = bsiGayMeInfor.HoTen,
                            },
                            GiamDocDto = new DmnhanVienDto()
                            {
                                MaNv = giamDocInfo.MaNv,
                                HoTen = giamDocInfo.HoTen,
                            },
                            TruongKhoaDto = new DmnhanVienDto()
                            {
                                MaNv = truongKhoaInfo.MaNv,
                                HoTen = truongKhoaInfo.HoTen,
                            },
                            PhauThuanVienDto = new DmnhanVienDto()
                            {
                                MaNv = phauthuatvienInfor.MaNv,
                                HoTen = phauthuatvienInfor.HoTen,
                            },
                        };

            if (user == null || !Convert.ToBoolean(user.Pub_bQadmin))
            {
                query = query.Where(x => !Convert.ToBoolean(x.Huy));
            }

            query = QueryFilter(query, parameters);
            return query;
        }
        public void Store(BenhAnTomTatMo parameters)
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
        public void Update(decimal idba, int stt, BenhAnTomTatMo parameters)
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
        public BenhAnTomTatMo Detail(decimal idba, int stt)
        {
            return repository.GetById(idba, stt);

        }
    }
}
