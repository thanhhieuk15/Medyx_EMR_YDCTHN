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
using Medyx_EMR_BCA.Models.DBConText;
using OfficeOpenXml.FormulaParsing.Excel.Functions.DateTime;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Information;
using System.Net.NetworkInformation;

namespace Medyx_EMR.ApiAssets.Services
{
    public class BenhAnPhieuBGBNService
    {
        private IRepository<BenhAnPhieuBGBN> repository = null;
        private IRepository<DmnhanVien> _dmNhanVien = null;
        private IHttpContextAccessor _accessor { get; set; }
        public BenhAnPhieuBGBNService(IHostingEnvironment hostingEnvironment = null, IOptions<PrintSetting> options = null, IHttpContextAccessor accessor = null, UploadFileRespository uploadFileRespository = null)
        {
            repository = new GenericRepository<BenhAnPhieuBGBN>(accessor);
            _dmNhanVien = new GenericRepository<DmnhanVien>(accessor);
            _accessor = accessor;

        }
        private IQueryable<BenhAnPhieuBGBN> QueryFilter(IQueryable<BenhAnPhieuBGBN> query, BenhAnNhanDinhBDVVParameters parameters)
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
        public IQueryable<BenhAnPhieuBGBN> Get(BenhAnNhanDinhBDVVParameters parameters, UserSession user = null)
        {

            var query = from a in repository.Table.Where(x => x.Idba == parameters.Idba)
                            //join nguoiDanhGia in _dmNhanVien.Table on a.NguoiDG equals nguoiDanhGia.MaNv
                            //                into nguoiDanhGiaGroup
                            //from nguoiDanhGiaGroupInfo in nguoiDanhGiaGroup.DefaultIfEmpty()
                            //join nguoiCanThiep in _dmNhanVien.Table on a.NguoiCanThiep equals nguoiCanThiep.MaNv
                            //                 into nguoiCanThiepGroup
                            //from nguoiCanThiepGroupInfo in nguoiCanThiepGroup.DefaultIfEmpty()
                            //where a.Idba == parameters.Idba
                        select new BenhAnPhieuBGBN
                        {
                            Idba = a.Idba,
                            MaBa = a.MaBa,
                            MaBn = a.MaBn,
                            STTKhoa = a.STTKhoa,
                            STT = a.STT,
                            MaPhieuBG = a.MaPhieuBG,
                            LoaiPhieu = a.LoaiPhieu,
                            LyDoChuyen = a.LyDoChuyen,
                            LyDoVV = a.LyDoVV,
                            DienBienBenh = a.DienBienBenh,
                            ChanDoan = a.ChanDoan,
                            DaCanThiep = a.DaCanThiep,
                            TinhTrangHienTai = a.TinhTrangHienTai,
                            KHDTTiep = a.KHDTTiep,
                            NgayBanGiao = a.NgayBanGiao,
                            KhoaBG = a.KhoaBG,
                            KhoaNhan = a.KhoaNhan,
                            NguoiGiao = a.NguoiGiao,
                            NguoiNhan = a.NguoiNhan,
                            BSCDChuyen = a.BSCDChuyen,
                            ChuyenTu = a.ChuyenTu,
                            ChuyenDen = a.ChuyenDen,
                            ChuyenTheoYC = a.ChuyenTheoYC,
                            TinhTrangBN = a.TinhTrangBN,
                            TinhTao = a.TinhTao,
                            Dau = a.Dau,
                            DiemDau = a.DiemDau,
                            Nga = a.Nga,
                            DiemNga = a.DiemNga,
                            NhietDo = a.NhietDo,
                            Mach = a.Mach,
                            HuyetAp = a.HuyetAp,
                            NhipTho = a.NhipTho,
                            DiUng = a.DiUng,
                            CoDiUng = a.CoDiUng,
                            SPO2 = a.SPO2,
                            DuongTruyenTMNB = a.DuongTruyenTMNB,
                            NoiDatTMNB = a.NoiDatTMNB,
                            NgayDatTMNB = a.NgayDatTMNB,
                            DuongTruyenTMTT = a.DuongTruyenTMTT,
                            NgayDatTMTT = a.NgayDatTMTT,
                            DuongTruyenDM = a.DuongTruyenDM,
                            NgayDatDM = a.NgayDatDM,
                            OngThongTieu = a.OngThongTieu,
                            NgayDatOngTT = a.NgayDatOngTT,
                            DanLuu = a.DanLuu,
                            NoiDatDL1 = a.NoiDatDL1,
                            NoiDatDL2 = a.NoiDatDL2,
                            Khac = a.Khac,
                            Loet = a.Loet,
                            GhiLoet = a.GhiLoet,
                            Bang = a.Bang,
                            GhiBang = a.GhiBang,
                            NgayCatChi = a.NgayCatChi,
                            DinhDuong = a.DinhDuong,
                            CheDoAn = a.CheDoAn,
                            VanDong = a.VanDong,
                            BaiTiet = a.BaiTiet,
                            ThuocTrongNgay = a.ThuocTrongNgay,
                            GioThuocTN = a.GioThuocTN,
                            ThuocDungTiep = a.ThuocDungTiep,
                            GioThuocDungTiep = a.GioThuocDungTiep,
                            TaiLieuBG = a.TaiLieuBG,
                            Oxy = a.Oxy,
                            LieuOxy = a.LieuOxy,
                            Huy = a.Huy,
                            MaMay = a.MaMay,
                            NgayLap = a.NgayLap,
                            NguoiLap = a.NguoiLap,
                            NgaySd = a.NgaySd,
                            NguoiSd = a.NguoiSd,
                            NgayHuy = a.NgayHuy,
                            NguoiHuy = a.NguoiHuy,

                        };

            if (user == null || !Convert.ToBoolean(user.Pub_bQadmin))
            {
                query = query.Where(x => !Convert.ToBoolean(x.Huy));
            }

            query = QueryFilter(query, parameters);
            return query;
        }
        public void Store(BenhAnPhieuBGBN parameters)
        {
            var list = repository.Table.Where(x => x.Idba == Convert.ToDecimal(parameters.Idba)).ToList();
            var maxSTT = list.Any() ? list.Max(x => x.STT) : 0;
            var maphieu = list.Any() ? list.Max(x => x.MaPhieuBG) : null;
            int? newSTT = maxSTT + 1;
            int maBanGiao = (int.TryParse(maphieu, out var result) ? result : 0) + 1;
            var benhAn = PermissionThrowHelper.GetBenhAnAndCheckPermission(parameters.Idba);
            parameters.Idba = benhAn.Idba;
            parameters.MaBn = benhAn.MaBn;
            parameters.MaBa = benhAn.MaBa;
            parameters.STT = newSTT;
            parameters.MaPhieuBG = maBanGiao.ToString();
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
        public void Update(decimal idba, int stt,string maPhieuBG, BenhAnPhieuBGBN parameters)
        {
            var entity = repository.Table.FirstOrDefault(x => x.Idba == idba && x.STT == stt && x.MaPhieuBG == maPhieuBG);

            if (entity != null)
            {
                CopyPropertiesExceptKeys(parameters, entity, "Idba", "STT","MaPhieuBG");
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
        public BenhAnPhieuBGBN Detail(decimal idba, int stt, string maPhieuBG)
        {
            return repository.Table.Where(x=>x.Idba == idba && x.STT == stt && x.MaPhieuBG == maPhieuBG).FirstOrDefault();

        }
    }
}
