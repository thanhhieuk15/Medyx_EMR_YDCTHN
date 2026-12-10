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
using Medyx_EMR_BCA.ApiAssets.Dto;
using Medyx.ApiAssets.Models.Configure;

namespace Medyx_EMR.ApiAssets.Services
{
    public class BenhAnBangKiemATPTService
    {
        private IRepository<BenhAnBangKiemATPT> repository = null;
        private IRepository<DmnhanVien> _dmNhanVien = null;
        private IHttpContextAccessor _accessor { get; set; }
        public BenhAnBangKiemATPTService(IHostingEnvironment hostingEnvironment = null, IOptions<PrintSetting> options = null, IHttpContextAccessor accessor = null, UploadFileRespository uploadFileRespository = null)
        {
            repository = new GenericRepository<BenhAnBangKiemATPT>(accessor);
            _dmNhanVien = new GenericRepository<DmnhanVien>(accessor);
            _accessor = accessor;

        }
        private IQueryable<BenhAnBangKiemATPTDto> QueryFilter(IQueryable<BenhAnBangKiemATPTDto> query, BenhAnNhanDinhBDVVParameters parameters)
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
        public IQueryable<BenhAnBangKiemATPTDto> Get(BenhAnNhanDinhBDVVParameters parameters, UserSession user = null)
        {

            var query = from a in repository.Table.Where(x => x.Idba == parameters.Idba)
                        join bsiGayMe in _dmNhanVien.Table on a.BSGayMe equals bsiGayMe.MaNv
                                        into bsiGayMeGroup
                        from bsiGayMeInfor in bsiGayMeGroup.DefaultIfEmpty()
                        join ptv in _dmNhanVien.Table on a.PTVien equals ptv.MaNv
                                         into ptvGroup
                        from ptvInfo in ptvGroup.DefaultIfEmpty()
                        join ktv in _dmNhanVien.Table on a.KTVGayMe equals ktv.MaNv
                                         into ktvGroup
                        from ktvInfo in ktvGroup.DefaultIfEmpty()
                        join dddungcu in _dmNhanVien.Table on a.DDDungCu equals dddungcu.MaNv
                                        into dddungcuGroup
                        from dddungcuInfor in dddungcuGroup.DefaultIfEmpty()
                        select new BenhAnBangKiemATPTDto
                        {
                            STT = a.STT,
                            Idba = a.Idba,
                            MaBa = a.MaBa,
                            MaBn = a.MaBn,
                            STTKhoa = a.STTKhoa,
                            PPPhauThuat = a.PPPhauThuat,
                            PPVoCam = a.PPVoCam,
                            PTCT = a.PTCT,
                            PTCC = a.PTCC,
                            DaiPhau = a.DaiPhau,
                            TrungPhau = a.TrungPhau,
                            XacNhanDanhTinh = a.XacNhanDanhTinh,
                            DanhDauVungMo = a.DanhDauVungMo,
                            KiemTraTB = a.KiemTraTB,
                            KiemTraMay = a.KiemTraMay,
                            TienSuDiUng = a.TienSuDiUng,
                            ThoKho = a.ThoKho,
                            XacNhanNguoiBenh = a.XacNhanNguoiBenh,
                            KhangSinhDuPhong = a.KhangSinhDuPhong,
                            DuKienBatThuong = a.DuKienBatThuong,
                            ThoiGianPT = a.ThoiGianPT,
                            TienLuongMatMau = a.TienLuongMatMau,
                            VanDeChuY = a.VanDeChuY,
                            CoVanDe = a.CoVanDe,
                            DungCuVoKhuan = a.DungCuVoKhuan,
                            ChatLuongTB = a.ChatLuongTB,
                            CoChatLuong = a.CoChatLuong,
                            HinhAnhChanDoan = a.HinhAnhChanDoan,
                            KiemKeDungCu = a.KiemKeDungCu,
                            DungCuCoVanDe = a.DungCuCoVanDe,
                            DanNhanBenhPham = a.DanNhanBenhPham,
                            DamBaoVoKhuan = a.DamBaoVoKhuan,
                            VanDeHoiSuc = a.VanDeHoiSuc,
                            CoVanDeHoiSuc = a.CoVanDeHoiSuc,
                            PTVien = a.PTVien,
                            BSGayMe = a.BSGayMe,
                            KTVGayMe = a.KTVGayMe,
                            DDDungCu = a.DDDungCu,
                            PhauThuatVienDto = new DmnhanVienDto()
                            {
                                MaNv = ptvInfo.MaNv,
                                HoTen = ptvInfo.HoTen
                            },
                            BSGayMeDto = new DmnhanVienDto()
                            {
                                MaNv = bsiGayMeInfor.MaNv,
                                HoTen = bsiGayMeInfor.HoTen
                            },
                            KTVGayMeDto = new DmnhanVienDto()
                            {
                                MaNv = ktvInfo.MaNv,
                                HoTen = ktvInfo.HoTen
                            },
                            DieuDuongDungCuDto = new DmnhanVienDto()
                            {
                                MaNv = dddungcuInfor.MaNv,
                                HoTen = dddungcuInfor.HoTen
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
        public void Store(BenhAnBangKiemATPT parameters)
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
        public void Update(decimal idba, int stt, int sttkhoa, BenhAnBangKiemATPT parameters)
        {
            var entity = repository.Table.FirstOrDefault(x => x.Idba == idba && x.STT == stt && x.STTKhoa == sttkhoa);

            if (entity != null)
            {
                CopyPropertiesExceptKeys(parameters, entity, "Idba", "STT", "STTKhoa");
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
        public BenhAnBangKiemATPT Detail(decimal idba, int stt, int sttkhoa)
        {

            var result = repository.Table
                .FirstOrDefault(x => x.Idba == idba && x.STT == stt && x.STTKhoa == sttkhoa);
            return result;

        }
    }
}
