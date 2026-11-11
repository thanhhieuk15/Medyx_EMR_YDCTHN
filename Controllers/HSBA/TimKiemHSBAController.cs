using System;
using System.Web;
using System.IO;
using Newtonsoft.Json.Linq;
using System.Data;
using Microsoft.Extensions.Caching.Memory;
using Medyx_EMR_BCA.Models.DBConText;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using MongoDB.Driver;
using MongoDB.Bson;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Xml.Serialization;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using System.Web.Services;
using HTC.WEB.NIOEH.Areas.Client.DanhMuc;
using System.Windows.Interop;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.Services.Description;
using System.Security.Cryptography;
using System.IO.Compression;
using System.Text;
using Medyx_EMR.WebReference;
using System.Web.Services.Protocols;
using Newtonsoft.Json;
using System.Xml;
using Medyx_EMR.Models.DanhMuc;
using Medyx_EMR_BCA.Models;

namespace Medyx_EMR_BCA.Controllers.HSBA
{
    public class TimKiemHSBAController : BCAController
    {
        #region Khởi tạo
        private IMemoryCache cache;
        public static EAService eaService;
        private readonly IConfiguration _config;
        //public readonly ISession session;
        public TimKiemHSBAController(IMemoryCache cache, IConfiguration config)
        {
            this.cache = cache;
            _config = config;
            //this.session = HttpContext.Session;
        }
        public ActionResult Index()
        {
            return Khoitao(cache);
        }
        #endregion Khởi tạo
        #region Load danh sách benh nhan

        [HttpGet]
        public JsonResult LoadData(string hotenbn, string tungay, string denngay, string khoa, string dk)
        {
            //var response = _chucDanhService.DMChucDanhGetListPaging(maCD, tenCD, maMay, ngaySD, nguoiSD, pageIndex, pageSize, add);
            //return CreateJsonJsonResult(() =>
            //{
            //    return Json(response, JsonRequestBehavior.AllowGet);
            //});
            Pagination db = new Pagination();
            if (string.IsNullOrEmpty(hotenbn))
                hotenbn = "";
            if (string.IsNullOrEmpty(tungay))
                tungay = "";
            if (string.IsNullOrEmpty(denngay))
                denngay = "";
            if (string.IsNullOrEmpty(khoa))
                khoa = "";
            if (string.IsNullOrEmpty(dk))
                dk = "";
            var response = db.FindHSBAByDK(hotenbn, tungay, denngay, khoa, dk);
            return CreateJsonJsonResult(() =>
            {
                return Json(response);
            });
        }

        #endregion
        #region Export dữ liệu theo các cột được chọn
        [HttpGet]
        [Obsolete]
        public ActionResult ExportXML(string dk)
        {
            string[] Dk = dk.Trim().Split(',');
            List<int> DK = Dk.Select(int.Parse).ToList();
            var u = SessionHelper.GetObjectFromJson<UserProfileSessionData>(HttpContext.Session, "UserProfileSessionData");
            string constr = u.MongoDBConnectionString;
            var client = new MongoClient(constr);
            IMongoDatabase db = client.GetDatabase(u.MongoDBDataBaseName);
            var HoSoBenhAn = db.GetCollection<BsonDocument>("HoSoBenhAn");
            var HoSoBenhAn_C = db.GetCollection<BsonDocument>("HoSoBenhAn_C");
            //var filter = Builders<BsonDocument>.Filter.Where(x => dk.IndexOf(x.GetElement("Benhan.IDBA").ToString()) >= 0);
            //var filter = Builders<BsonDocument>.Filter.AnyIn("idba", DK);
            //var filter = Builders<BsonDocument>.Filter.In("idba", DK);
            var filter = Builders<BsonDocument>.Filter.AnyIn("idba", DK);
            //var filter = Builders<BsonDocument>.Filter.Eq("idba", 614);
            //var fHSBA = HoSoBenhAn.Find("{ idba: { $regex: " + dk + " } }").ToList();
            var fHSBA = HoSoBenhAn.Find(filter).ToList();
            //var fHSBA = HoSoBenhAn.Find($"{{ idba: {dk} }}").ToList();
            if (fHSBA != null && fHSBA.Count() > 0)
            {
                string fileName = "\\" + DateTime.Now.ToString("ddMMyyyyHHmmss") + ".xml";
                //string url = HttpContext.Request.Host.Value;
                string url = _config.GetValue<string>("HL7Url");
                BsonValue assignedtoValue;
                List<Bundle> b = new List<Bundle>();
                try
                {
                    foreach (var item in fHSBA)
                    {
                        var Benhan = item.TryGetValue("Benhan", out assignedtoValue);
                        if (assignedtoValue != null)
                        {
                            var benhan = item.GetElement("Benhan");
                            var Thongtinbn = item.TryGetValue("ThongTinBN", out assignedtoValue);
                            if (assignedtoValue != null)
                            {
                                var thongtinbn = item.GetElement("ThongTinBN");
                                //var maba = benhan.ElementAt(0).ToString();
                                var maba = item.GetElement("idba").Value.ToString();
                                BsonArray rows = benhan.Value.AsBsonArray;
                                BsonArray rowsbn = thongtinbn.Value.AsBsonArray;
                                //var mabn = item.GetElement("BenhAn[0].MaBN").ToString();
                                var benhan0 = rows.ElementAt(0).AsBsonDocument;
                                var bn0 = rowsbn.ElementAt(0).AsBsonDocument;
                                var mabn = benhan0.TryGetValue("MaBN", out assignedtoValue) ? assignedtoValue.IsBsonNull ? "" : assignedtoValue.ToString() : "";
                                var ngaysd = benhan0.TryGetValue("NgaySD", out assignedtoValue) ? assignedtoValue.IsBsonNull ? "" : (assignedtoValue.AsDateTime).ToString() : "";
                                var ngaylap = benhan0.TryGetValue("NgayLap", out assignedtoValue) ? assignedtoValue.IsBsonNull ? "" : (assignedtoValue.AsDateTime).ToString() : "";
                                var bsdt = benhan0.TryGetValue("TenBSDIEUTRI", out assignedtoValue) ? assignedtoValue.IsBsonNull ? "" : assignedtoValue.ToString() : "";
                                if (bsdt == "")
                                    bsdt = benhan0.TryGetValue("TenNguoiLap", out assignedtoValue) ? assignedtoValue.IsBsonNull ? "" : assignedtoValue.ToString() : "";
                                var ngayky = benhan0.TryGetValue("NgayKy", out assignedtoValue) ? assignedtoValue.IsBsonNull ? "" : (assignedtoValue.AsDateTime).ToString() : "";
                                var TenBV = benhan0.TryGetValue("TenBV", out assignedtoValue) ? assignedtoValue.IsBsonNull ? "" : assignedtoValue.ToString() : "";
                                DateTime d;
                                Bundle bu = new Bundle();
                                bu.resourceType = "Bundle";
                                Identifier i = new Identifier();
                                i.system = url + "Bundle?dk=" + maba;
                                i.value = maba;
                                bu.identifier = i;
                                bu.type = "document";
                                bu.timestamp = DateTime.Now;
                                //bu.total = 1;
                                List<BackboneElement> entry = new List<BackboneElement>();
                                //Composition
                                BackboneElement compos = new BackboneElement();
                                compos.fullUrl = url + "Composition?dk=" + maba; ;
                                Composition co = new Composition();
                                co.resourceType = "Composition";
                                co.identifier = i;
                                co.status = "final";
                                CodeableConceptIPS c = new CodeableConceptIPS();
                                Coding cc = new Coding();
                                cc.system = "http://loinc.org";
                                cc.code = "60591-5";
                                c.coding = cc;
                                co.type = c;
                                Reference r = new Reference();
                                r.reference = url + "Patient?dk=" + maba;
                                co.subject = r;
                                if (ngaysd != null && ngaysd.Length > 0 && DateTime.TryParse(ngaysd, out d) == true)
                                {
                                    co.date = d;
                                }
                                //co.date = ngaysd.Length > 0 ? DateTime.Parse(ngaysd) : DateTime.Parse(ngaylap);
                                Reference ra = new Reference();
                                ra.reference = bsdt;
                                //co.subject = ra;
                                co.title = "International Patient Summary";
                                BackboneElement at = new BackboneElement();
                                at.mode = "personal";
                                if (ngayky != null && ngayky.Length > 0 && DateTime.TryParse(ngayky, out d) == true)
                                {
                                    at.time = d;
                                }
                                Reference rp = new Reference();
                                rp.reference = bsdt;
                                at.party = rp;
                                co.attester = at;
                                Reference rc = new Reference();
                                //rc.reference = TenBV;
                                rc.reference = url + "Organization?dk=" + TenBV;
                                co.custodian = rc;
                                List<BackboneElement> coe = new List<BackboneElement>();
                                List<BackboneElement> cos = new List<BackboneElement>();
                                //lay thong tin kham benh
                                var fCLS = HoSoBenhAn_C.Find(filter).ToList();
                                if (fCLS != null && fCLS.Count() > 0)
                                {
                                    foreach (var cls1 in fCLS)
                                    {
                                        var Cls2 = cls1.TryGetValue("Benhan_CLS", out assignedtoValue);
                                        if (assignedtoValue != null)
                                        {
                                            var cls2 = cls1.GetElement("Benhan_CLS");
                                            BsonArray rowscls = cls2.Value.AsBsonArray;
                                            if (rowscls.Count > 0)
                                            {
                                                for (int j = 0; j < rowscls.Count; j++)
                                                {
                                                    var cls0 = rowscls.ElementAt(j).AsBsonDocument;
                                                    //var cls = cls1.GetElement("Benhan_CLS");
                                                    var ngaykham = cls0.TryGetValue("NgayYLenh", out assignedtoValue) ? assignedtoValue.IsBsonNull ? "" : (assignedtoValue.AsDateTime).ToString() : "";
                                                    var machungloai = cls0.TryGetValue("MaChungLoai", out assignedtoValue) ? assignedtoValue.IsBsonNull ? "" : assignedtoValue.ToString() : "";
                                                    if (machungloai == "1")
                                                    {
                                                        //kham benh
                                                        BackboneElement kb = new BackboneElement();
                                                        CodeableConcept kbc = new CodeableConcept();
                                                        Coding kbcc = new Coding();
                                                        kbcc.code = "PCPR";
                                                        kbcc.system = "http://terminology.hl7.org/CodeSystem/v3-ActClass";
                                                        kbc.coding = kbcc;
                                                        Period p = new Period();
                                                        if (ngaykham != null && ngaykham.Length > 0 && DateTime.TryParse(ngaykham, out d))
                                                            p.occurenceDateTime = d;
                                                        kb.period = p;
                                                        kb.code = kbc;
                                                        coe.Add(kb);
                                                    }
                                                    else if (machungloai == "5")
                                                    {
                                                        //thu thuat
                                                        BackboneElement tty = new BackboneElement();
                                                        tty.title = "History of Procedures Section";
                                                        CodeableConcept ttyc = new CodeableConcept();
                                                        Coding ttycc = new Coding();
                                                        ttycc.system = "http://loinc.org";
                                                        ttycc.code = "47519-4";
                                                        ttyc.coding = ttycc;
                                                        tty.code = ttyc;
                                                        Reference ttye = new Reference();
                                                        ttye.reference = url + "Procedure?dk=" + maba + "-5";
                                                        tty.entry = ttye;
                                                        cos.Add(tty);
                                                    }
                                                }
                                            }
                                        }
                                        //lay thong tin thuoc tay y
                                        var Cls3 = cls1.TryGetValue("BenhAn_ThuocTayY", out assignedtoValue);
                                        if (assignedtoValue != null)
                                        {
                                            var cls3 = cls1.GetElement("BenhAn_ThuocTayY");
                                            BsonArray rowsty = cls3.Value.AsBsonArray;
                                            if (rowsty.Count > 0)
                                            {
                                                //for (int j = 0; j < rowsty.Count; j++)
                                                //{
                                                //var ty0 = rowsty.ElementAt(j).AsBsonDocument;
                                                //var ty = cls1.GetElement("Benhan_CLS");
                                                //var tenthuoc = ty0.TryGetValue("TenBYT", out assignedtoValue) ? "" : assignedtoValue.IsBsonNull ? "" : assignedtoValue.ToString();
                                                //var mathuoc = ty0.TryGetValue("MaBYT", out assignedtoValue) ? "" : assignedtoValue.IsBsonNull ? "" : assignedtoValue.ToString();
                                                BackboneElement tty = new BackboneElement();
                                                tty.title = "Medication Summary Section";
                                                CodeableConcept ttyc = new CodeableConcept();
                                                Coding ttycc = new Coding();
                                                ttycc.system = "http://loinc.org";
                                                ttycc.code = "10160-0";
                                                ttyc.coding = ttycc;
                                                tty.code = ttyc;
                                                Reference ttye = new Reference();
                                                ttye.reference = url + "MedicationStatement?dk=" + maba;
                                                tty.entry = ttye;
                                                cos.Add(tty);
                                                //}
                                            }
                                        }
                                        //Thông tin Dị ứng và khả năng không dung nạp (Allergies & Itolerances)
                                        BackboneElement du = new BackboneElement();
                                        du.title = "Allergies Summary Section";
                                        CodeableConcept duc = new CodeableConcept();
                                        Coding ducc = new Coding();
                                        ducc.system = "http://loinc.org";
                                        ducc.code = "48765-2";
                                        duc.coding = ducc;
                                        du.code = duc;
                                        Reference due = new Reference();
                                        due.reference = url + "AllergyItolerance?dk=" + maba;
                                        du.entry = due;
                                        cos.Add(du);
                                        //Thông tin về các vấn đề (Problems)
                                        BackboneElement vande = new BackboneElement();
                                        vande.title = "Problems Summary Section";
                                        CodeableConcept vandec = new CodeableConcept();
                                        Coding vandecc = new Coding();
                                        vandecc.system = "http://loinc.org";
                                        vandecc.code = "11450-4";
                                        vandec.coding = vandecc;
                                        vande.code = duc;
                                        Reference vandee = new Reference();
                                        vandee.reference = url + "Condition?dk=" + maba;
                                        vande.entry = vandee;
                                        cos.Add(vande);
                                        //Lay thong tin phau thuat
                                        var phauthuat = cls1.TryGetValue("BenhAn_PhauThuat", out assignedtoValue);
                                        if (assignedtoValue != null)
                                        {
                                            var pt = cls1.GetElement("BenhAn_PhauThuat");
                                            BsonArray rowspt = pt.Value.AsBsonArray;
                                            if (rowspt.Count > 0)
                                            {
                                                for (int j = 0; j < rowspt.Count; j++)
                                                {
                                                    var pt0 = rowspt.ElementAt(j).AsBsonDocument;
                                                    BackboneElement tty = new BackboneElement();
                                                    tty.title = "History of Procedures Section";
                                                    CodeableConcept ttyc = new CodeableConcept();
                                                    Coding ttycc = new Coding();
                                                    ttycc.system = "http://loinc.org";
                                                    ttycc.code = "47519-4";
                                                    ttyc.coding = ttycc;
                                                    tty.code = ttyc;
                                                    Reference ttye = new Reference();
                                                    ttye.reference = url + "Procedure?dk=" + maba;
                                                    tty.entry = ttye;
                                                    cos.Add(tty);
                                                }
                                            }
                                        }
                                        //Lay thong tin ket qua xet nghiem
                                        var clskq = cls1.TryGetValue("BenhAn_CLS_KQ", out assignedtoValue);
                                        if (assignedtoValue != null)
                                        {
                                            var kqcls = cls1.GetElement("BenhAn_CLS_KQ");
                                            BsonArray rowskq = kqcls.Value.AsBsonArray;
                                            if (rowskq.Count > 0)
                                            {
                                                for (int j = 0; j < rowskq.Count; j++)
                                                {
                                                    var pt0 = rowskq.ElementAt(j).AsBsonDocument;
                                                    BackboneElement tty = new BackboneElement();
                                                    tty.title = "rowskq";
                                                    CodeableConcept ttyc = new CodeableConcept();
                                                    Coding ttycc = new Coding();
                                                    ttycc.system = "http://loinc.org";
                                                    ttycc.code = "30954-2";
                                                    ttyc.coding = ttycc;
                                                    tty.code = ttyc;
                                                    Reference ttye = new Reference();
                                                    ttye.reference = url + "ObservationResults?dk=" + maba;

                                                    tty.entry = ttye;
                                                    cos.Add(tty);
                                                }
                                            }
                                        }
                                    }
                                }
                                co.Event = coe;
                                co.section = cos;
                                co.author = ra;
                                compos.resource = co;
                                entry.Add(compos);
                                //Patient
                                BackboneElement patient = new BackboneElement();
                                patient.fullUrl = url + "Patient?dk=" + maba;
                                Patient ttyes = new Patient();
                                ttyes.resourceType = "Patient";
                                Identifier ttyesi = new Identifier();
                                ttyesi.value = mabn;
                                ttyes.identifier = ttyesi;
                                ttyes.active = true;
                                HumanName ttyesn = new HumanName();
                                var tenbn = benhan0.TryGetValue("HoTen", out assignedtoValue) ? assignedtoValue.IsBsonNull ? "" : assignedtoValue.ToString() : "";
                                ttyesn.text = tenbn;
                                ttyesn.use = "usual";
                                ttyes.name = ttyesn;
                                var dt = bn0.TryGetValue("SoDienThoai", out assignedtoValue) ? assignedtoValue.IsBsonNull ? "" : assignedtoValue.ToString() : "";
                                if (dt.Length > 0)
                                {
                                    ContactPoint ttyest = new ContactPoint();
                                    ttyest.value = dt;
                                    ttyest.use = "home";
                                    ttyes.telecom = ttyest;
                                }
                                var ngaysinh = bn0.TryGetValue("NgaySinh", out assignedtoValue) ? assignedtoValue.IsBsonNull ? "" : (assignedtoValue.AsDateTime).ToString() : "";
                                if (ngaysinh != null && ngaysinh.Length > 0 && DateTime.TryParse(ngaysinh, out d) == true)
                                {
                                    ttyes.birthDate = d.ToString("yyyy-MM-dd");
                                }
                                patient.resource = ttyes;

                                entry.Add(patient);
                                bu.entry = entry;
                                b.Add(bu);
                            }
                        }
                    }
                    return PrintXML(fileName, b, _config);
                }
                catch (Exception ex)
                {
                    return Json(new { success = false, message = "Error: " + ex.ToString() + "!", status = 500 });
                }
            }
            else
                return Json(new { success = false, message = "Không có dữ liệu hiển thị!", status = 500 });
        }

        public string PrintXML(string dk)
        {
            string[] Dk = dk.Trim().Split(',');
            List<int> DK = Dk.Select(int.Parse).ToList();
            var u = SessionHelper.GetObjectFromJson<UserProfileSessionData>(HttpContext.Session, "UserProfileSessionData");
            string constr = u.MongoDBConnectionString;
            var client = new MongoClient(constr);
            IMongoDatabase db = client.GetDatabase(u.MongoDBDataBaseName);
            var HoSoBenhAn = db.GetCollection<BsonDocument>("HoSoBenhAn");
            var HoSoBenhAn_C = db.GetCollection<BsonDocument>("HoSoBenhAn_C");

            var filter = Builders<BsonDocument>.Filter.AnyIn("idba", DK);
            var fHSBA = HoSoBenhAn.Find(filter).ToList();

            if (fHSBA != null && fHSBA.Count() > 0)
            {
                string url = _config.GetValue<string>("HL7Url");
                BsonValue assignedtoValue;
                List<Bundle> b = new List<Bundle>();

                try
                {
                    foreach (var item in fHSBA)
                    {
                        var Benhan = item.TryGetValue("Benhan", out assignedtoValue);
                        if (assignedtoValue != null)
                        {
                            var benhan = item.GetElement("Benhan");
                            var Thongtinbn = item.TryGetValue("ThongTinBN", out assignedtoValue);
                            if (assignedtoValue != null)
                            {
                                var thongtinbn = item.GetElement("ThongTinBN");
                                //var maba = benhan.ElementAt(0).ToString();
                                var maba = item.GetElement("idba").Value.ToString();
                                BsonArray rows = benhan.Value.AsBsonArray;
                                BsonArray rowsbn = thongtinbn.Value.AsBsonArray;
                                //var mabn = item.GetElement("BenhAn[0].MaBN").ToString();
                                var benhan0 = rows.ElementAt(0).AsBsonDocument;
                                var bn0 = rowsbn.ElementAt(0).AsBsonDocument;
                                var mabn = benhan0.TryGetValue("MaBN", out assignedtoValue) ? assignedtoValue.IsBsonNull ? "" : assignedtoValue.ToString() : "";
                                var ngaysd = benhan0.TryGetValue("NgaySD", out assignedtoValue) ? assignedtoValue.IsBsonNull ? "" : (assignedtoValue.AsDateTime).ToString() : "";
                                var ngaylap = benhan0.TryGetValue("NgayLap", out assignedtoValue) ? assignedtoValue.IsBsonNull ? "" : (assignedtoValue.AsDateTime).ToString() : "";
                                var bsdt = benhan0.TryGetValue("TenBSDIEUTRI", out assignedtoValue) ? assignedtoValue.IsBsonNull ? "" : assignedtoValue.ToString() : "";
                                if (bsdt == "")
                                    bsdt = benhan0.TryGetValue("TenNguoiLap", out assignedtoValue) ? assignedtoValue.IsBsonNull ? "" : assignedtoValue.ToString() : "";
                                var ngayky = benhan0.TryGetValue("NgayKy", out assignedtoValue) ? assignedtoValue.IsBsonNull ? "" : (assignedtoValue.AsDateTime).ToString() : "";
                                var TenBV = benhan0.TryGetValue("TenBV", out assignedtoValue) ? assignedtoValue.IsBsonNull ? "" : assignedtoValue.ToString() : "";
                                DateTime d;
                                Bundle bu = new Bundle();
                                bu.resourceType = "Bundle";
                                Identifier i = new Identifier();
                                i.system = url + "Bundle?dk=" + maba;
                                i.value = maba;
                                bu.identifier = i;
                                bu.type = "document";
                                bu.timestamp = DateTime.Now;
                                //bu.total = 1;
                                List<BackboneElement> entry = new List<BackboneElement>();
                                //Composition
                                BackboneElement compos = new BackboneElement();
                                compos.fullUrl = url + "Composition?dk=" + maba; ;
                                Composition co = new Composition();
                                co.resourceType = "Composition";
                                co.identifier = i;
                                co.status = "final";
                                CodeableConceptIPS c = new CodeableConceptIPS();
                                Coding cc = new Coding();
                                cc.system = "http://loinc.org";
                                cc.code = "60591-5";
                                c.coding = cc;
                                co.type = c;
                                Reference r = new Reference();
                                r.reference = url + "Patient?dk=" + maba;
                                co.subject = r;
                                if (ngaysd != null && ngaysd.Length > 0 && DateTime.TryParse(ngaysd, out d) == true)
                                {
                                    co.date = d;
                                }
                                //co.date = ngaysd.Length > 0 ? DateTime.Parse(ngaysd) : DateTime.Parse(ngaylap);
                                Reference ra = new Reference();
                                ra.reference = bsdt;
                                //co.subject = ra;
                                co.title = "International Patient Summary";
                                BackboneElement at = new BackboneElement();
                                at.mode = "personal";
                                if (ngayky != null && ngayky.Length > 0 && DateTime.TryParse(ngayky, out d) == true)
                                {
                                    at.time = d;
                                }
                                Reference rp = new Reference();
                                rp.reference = bsdt;
                                at.party = rp;
                                co.attester = at;
                                Reference rc = new Reference();
                                //rc.reference = TenBV;
                                rc.reference = url + "Organization?dk=" + TenBV;
                                co.custodian = rc;
                                List<BackboneElement> coe = new List<BackboneElement>();
                                List<BackboneElement> cos = new List<BackboneElement>();
                                //lay thong tin kham benh
                                var fCLS = HoSoBenhAn_C.Find(filter).ToList();
                                if (fCLS != null && fCLS.Count() > 0)
                                {
                                    foreach (var cls1 in fCLS)
                                    {
                                        var Cls2 = cls1.TryGetValue("Benhan_CLS", out assignedtoValue);
                                        if (assignedtoValue != null)
                                        {
                                            var cls2 = cls1.GetElement("Benhan_CLS");
                                            BsonArray rowscls = cls2.Value.AsBsonArray;
                                            if (rowscls.Count > 0)
                                            {
                                                for (int j = 0; j < rowscls.Count; j++)
                                                {
                                                    var cls0 = rowscls.ElementAt(j).AsBsonDocument;
                                                    //var cls = cls1.GetElement("Benhan_CLS");
                                                    var ngaykham = cls0.TryGetValue("NgayYLenh", out assignedtoValue) ? assignedtoValue.IsBsonNull ? "" : (assignedtoValue.AsDateTime).ToString() : "";
                                                    var machungloai = cls0.TryGetValue("MaChungLoai", out assignedtoValue) ? assignedtoValue.IsBsonNull ? "" : assignedtoValue.ToString() : "";
                                                    if (machungloai == "1")
                                                    {
                                                        //kham benh
                                                        BackboneElement kb = new BackboneElement();
                                                        CodeableConcept kbc = new CodeableConcept();
                                                        Coding kbcc = new Coding();
                                                        kbcc.code = "PCPR";
                                                        kbcc.system = "http://terminology.hl7.org/CodeSystem/v3-ActClass";
                                                        kbc.coding = kbcc;
                                                        Period p = new Period();
                                                        if (ngaykham != null && ngaykham.Length > 0 && DateTime.TryParse(ngaykham, out d))
                                                            p.occurenceDateTime = d;
                                                        kb.period = p;
                                                        kb.code = kbc;
                                                        coe.Add(kb);
                                                    }
                                                    else if (machungloai == "5")
                                                    {
                                                        //thu thuat
                                                        BackboneElement tty = new BackboneElement();
                                                        tty.title = "History of Procedures Section";
                                                        CodeableConcept ttyc = new CodeableConcept();
                                                        Coding ttycc = new Coding();
                                                        ttycc.system = "http://loinc.org";
                                                        ttycc.code = "47519-4";
                                                        ttyc.coding = ttycc;
                                                        tty.code = ttyc;
                                                        Reference ttye = new Reference();
                                                        ttye.reference = url + "Procedure?dk=" + maba + "-5";
                                                        tty.entry = ttye;
                                                        cos.Add(tty);
                                                    }
                                                }
                                            }
                                        }
                                        //lay thong tin thuoc tay y
                                        var Cls3 = cls1.TryGetValue("BenhAn_ThuocTayY", out assignedtoValue);
                                        if (assignedtoValue != null)
                                        {
                                            var cls3 = cls1.GetElement("BenhAn_ThuocTayY");
                                            BsonArray rowsty = cls3.Value.AsBsonArray;
                                            if (rowsty.Count > 0)
                                            {
                                                //for (int j = 0; j < rowsty.Count; j++)
                                                //{
                                                //var ty0 = rowsty.ElementAt(j).AsBsonDocument;
                                                //var ty = cls1.GetElement("Benhan_CLS");
                                                //var tenthuoc = ty0.TryGetValue("TenBYT", out assignedtoValue) ? "" : assignedtoValue.IsBsonNull ? "" : assignedtoValue.ToString();
                                                //var mathuoc = ty0.TryGetValue("MaBYT", out assignedtoValue) ? "" : assignedtoValue.IsBsonNull ? "" : assignedtoValue.ToString();
                                                BackboneElement tty = new BackboneElement();
                                                tty.title = "Medication Summary Section";
                                                CodeableConcept ttyc = new CodeableConcept();
                                                Coding ttycc = new Coding();
                                                ttycc.system = "http://loinc.org";
                                                ttycc.code = "10160-0";
                                                ttyc.coding = ttycc;
                                                tty.code = ttyc;
                                                Reference ttye = new Reference();
                                                ttye.reference = url + "MedicationStatement?dk=" + maba;
                                                tty.entry = ttye;
                                                cos.Add(tty);
                                                //}
                                            }
                                        }
                                        //Thông tin Dị ứng và khả năng không dung nạp (Allergies & Itolerances)
                                        BackboneElement du = new BackboneElement();
                                        du.title = "Allergies Summary Section";
                                        CodeableConcept duc = new CodeableConcept();
                                        Coding ducc = new Coding();
                                        ducc.system = "http://loinc.org";
                                        ducc.code = "48765-2";
                                        duc.coding = ducc;
                                        du.code = duc;
                                        Reference due = new Reference();
                                        due.reference = url + "AllergyItolerance?dk=" + maba;
                                        du.entry = due;
                                        cos.Add(du);
                                        //Thông tin về các vấn đề (Problems)
                                        BackboneElement vande = new BackboneElement();
                                        vande.title = "Problems Summary Section";
                                        CodeableConcept vandec = new CodeableConcept();
                                        Coding vandecc = new Coding();
                                        vandecc.system = "http://loinc.org";
                                        vandecc.code = "11450-4";
                                        vandec.coding = vandecc;
                                        vande.code = duc;
                                        Reference vandee = new Reference();
                                        vandee.reference = url + "Condition?dk=" + maba;
                                        vande.entry = vandee;
                                        cos.Add(vande);
                                        //Lay thong tin phau thuat
                                        var phauthuat = cls1.TryGetValue("BenhAn_PhauThuat", out assignedtoValue);
                                        if (assignedtoValue != null)
                                        {
                                            var pt = cls1.GetElement("BenhAn_PhauThuat");
                                            BsonArray rowspt = pt.Value.AsBsonArray;
                                            if (rowspt.Count > 0)
                                            {
                                                for (int j = 0; j < rowspt.Count; j++)
                                                {
                                                    var pt0 = rowspt.ElementAt(j).AsBsonDocument;
                                                    BackboneElement tty = new BackboneElement();
                                                    tty.title = "History of Procedures Section";
                                                    CodeableConcept ttyc = new CodeableConcept();
                                                    Coding ttycc = new Coding();
                                                    ttycc.system = "http://loinc.org";
                                                    ttycc.code = "47519-4";
                                                    ttyc.coding = ttycc;
                                                    tty.code = ttyc;
                                                    Reference ttye = new Reference();
                                                    ttye.reference = url + "Procedure?dk=" + maba;
                                                    tty.entry = ttye;
                                                    cos.Add(tty);
                                                }
                                            }
                                        }
                                        //Lay thong tin ket qua xet nghiem
                                        var clskq = cls1.TryGetValue("BenhAn_CLS_KQ", out assignedtoValue);
                                        if (assignedtoValue != null)
                                        {
                                            var kqcls = cls1.GetElement("BenhAn_CLS_KQ");
                                            BsonArray rowskq = kqcls.Value.AsBsonArray;
                                            if (rowskq.Count > 0)
                                            {
                                                for (int j = 0; j < rowskq.Count; j++)
                                                {
                                                    var pt0 = rowskq.ElementAt(j).AsBsonDocument;
                                                    BackboneElement tty = new BackboneElement();
                                                    tty.title = "rowskq";
                                                    CodeableConcept ttyc = new CodeableConcept();
                                                    Coding ttycc = new Coding();
                                                    ttycc.system = "http://loinc.org";
                                                    ttycc.code = "30954-2";
                                                    ttyc.coding = ttycc;
                                                    tty.code = ttyc;
                                                    Reference ttye = new Reference();
                                                    ttye.reference = url + "ObservationResults?dk=" + maba;

                                                    tty.entry = ttye;
                                                    cos.Add(tty);
                                                }
                                            }
                                        }
                                    }
                                }
                                co.Event = coe;
                                co.section = cos;
                                co.author = ra;
                                compos.resource = co;
                                entry.Add(compos);
                                //Patient
                                BackboneElement patient = new BackboneElement();
                                patient.fullUrl = url + "Patient?dk=" + maba;
                                Patient ttyes = new Patient();
                                ttyes.resourceType = "Patient";
                                Identifier ttyesi = new Identifier();
                                ttyesi.value = mabn;
                                ttyes.identifier = ttyesi;
                                ttyes.active = true;
                                HumanName ttyesn = new HumanName();
                                var tenbn = benhan0.TryGetValue("HoTen", out assignedtoValue) ? assignedtoValue.IsBsonNull ? "" : assignedtoValue.ToString() : "";
                                ttyesn.text = tenbn;
                                ttyesn.use = "usual";
                                ttyes.name = ttyesn;
                                var dt = bn0.TryGetValue("SoDienThoai", out assignedtoValue) ? assignedtoValue.IsBsonNull ? "" : assignedtoValue.ToString() : "";
                                if (dt.Length > 0)
                                {
                                    ContactPoint ttyest = new ContactPoint();
                                    ttyest.value = dt;
                                    ttyest.use = "home";
                                    ttyes.telecom = ttyest;
                                }
                                var ngaysinh = bn0.TryGetValue("NgaySinh", out assignedtoValue) ? assignedtoValue.IsBsonNull ? "" : (assignedtoValue.AsDateTime).ToString() : "";
                                if (ngaysinh != null && ngaysinh.Length > 0 && DateTime.TryParse(ngaysinh, out d) == true)
                                {
                                    ttyes.birthDate = d.ToString("yyyy-MM-dd");
                                }
                                patient.resource = ttyes;

                                entry.Add(patient);
                                bu.entry = entry;
                                b.Add(bu);
                            }
                        }
                    }
                    return SerializeToXmlString(b);
                }
                catch (Exception ex)
                {
                    return "Error: " + ex.ToString();
                }
            }
            else
            {
                return "Không có dữ liệu hiển thị!";
            }
        }

        // Helper method to serialize the Bundle list to XML string
        private string SerializeToXmlString(List<Bundle> bundleList)
        {
            try
            {
                XmlDocument finalDoc = new XmlDocument();
                XmlElement root = finalDoc.CreateElement("Bundles");
                finalDoc.AppendChild(root);

                foreach (var bundle in bundleList)
                {
                    // Convert từng bundle sang JSON
                    string jsonText = JsonConvert.SerializeObject(
                        bundle,
                        Newtonsoft.Json.Formatting.None,
                        new JsonSerializerSettings
                        {
                            NullValueHandling = NullValueHandling.Ignore,
                            DateFormatString = "yyyy-MM-ddTHH:mm:ssZ"
                        });

                    // Bọc JSON lại để tạo node XML
                    string wrappedJson = "{ \"Root\": " + jsonText + " }";

                    // Chuyển JSON thành XML
                    XmlDocument doc = JsonConvert.DeserializeXmlNode(wrappedJson, "Bundle");

                    // Import node vào tài liệu XML chính
                    XmlNode importedNode = finalDoc.ImportNode(doc.DocumentElement, true);
                    root.AppendChild(importedNode);
                }

                // Trả về chuỗi XML
                using (var stringWriter = new StringWriter())
                using (var xmlTextWriter = XmlWriter.Create(stringWriter, new XmlWriterSettings { OmitXmlDeclaration = false, Indent = true }))
                {
                    finalDoc.WriteTo(xmlTextWriter);
                    xmlTextWriter.Flush();
                    return stringWriter.GetStringBuilder().ToString();
                }
            }
            catch (Exception ex)
            {
                return "Error during serialization: " + ex.Message;
            }
        }
        public DataTable GetSalePara(string loai)
        {
            DataTable dr = new DataTable();
            string tenStore = "sp_ThamSoKyBkav";
            string StrConection = ConfigurationManager.ConnectionStrings["Medyx_EMR_BCA_SQLConnectionString"].ConnectionString + "; connection timeout=600; pooling=true; Max Pool Size=6000;Timeout=600;MultipleActiveResultSets=True";
            using (SqlConnection Conection = new SqlConnection(StrConection))
            {
                Conection.Open();
                using (SqlCommand Command = new SqlCommand(tenStore, Conection))
                {
                    Command.CommandType = CommandType.StoredProcedure;
                    Command.Parameters.Add(new SqlParameter("@Loai", loai));
                    SqlDataAdapter dp = new SqlDataAdapter(Command);
                    dp.Fill(dr);
                }
                return dr;
            }
        }
        [HttpGet]
        [Obsolete]
        public ActionResult SignXML(string dk)
        {
            string mss = "";
            var u = SessionHelper.GetObjectFromJson<UserProfileSessionData>(HttpContext.Session, "UserProfileSessionData");
            string user = u.Pub_sNguoiSD;
            mss += "user: "+ user;
            // Bỏ qua xác thực chứng chỉ máy chủ (tùy môi trường)
            ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;
            ServicePointManager.ServerCertificateValidationCallback += delegate { return true; };

            // Lấy thông tin ký từ DB
            SignPdfRequest request = new SignPdfRequest();
            DataTable signBkav = GetSalePara("KySoBKAV_" + user);
            if (signBkav.Rows.Count > 0)
            {
                request.CerUrl = signBkav.Rows[0]["CerUrl"].ToString();
                mss += "\nrequest.CerUrl: " + request.CerUrl;
                request.CerPath = signBkav.Rows[0]["CerPath"].ToString();
                mss += "\nrequest.CerPath: " + request.CerPath;
                request.CerPass = signBkav.Rows[0]["CerPass"].ToString();
                mss += "\nrequest.CerPass: " + request.CerPass;
                request.Id = signBkav.Rows[0]["PDFId"].ToString();
                mss += "\nrequest.Id: " + request.Id;
                request.Serial = signBkav.Rows[0]["Serial"].ToString();
                mss += "\nrequest.Serial: " + request.Serial;
                request.PartnerName = signBkav.Rows[0]["PartnerName"].ToString();
                mss += "\nrequest.PartnerName: " + request.PartnerName;
                request.FileUrl = signBkav.Rows[0]["FileUrl"].ToString();
                mss += "\nrequest.FileUrl: " + request.FileUrl;
                request.SignatureCreator = signBkav.Rows[0]["SignatureCreator"].ToString();
                mss += "\nrequest.SignatureCreator: " + request.SignatureCreator;
                request.Reason = signBkav.Rows[0]["Reason"].ToString();
                mss += "\nrequest.Reason: " + request.Reason;
                request.Location = signBkav.Rows[0]["Location"].ToString();
                mss += "\nrequest.Location: " + request.Location;
            }

            try
            {
                // Lấy XML từ PrintXML
                string xmlString = PrintXML(dk);
                mss += "\n xmlString: " + xmlString;
                if (string.IsNullOrWhiteSpace(xmlString) || xmlString.StartsWith("Error") || xmlString.StartsWith("Không có"))
                    return Json(new { success = false, message = "Không thể tạo XML: " + xmlString });

                // Tạo XML document
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.PreserveWhitespace = true;
                xmlDoc.LoadXml(xmlString);
                mss += "\n xmlDoc: " + xmlDoc;
                // Ký XML
                CustomSignedXml signedXml = new CustomSignedXml();
                signedXml.Id = request.Id;
                mss += "\n signedXml.Id: " + signedXml.Id;
                signedXml.Serial = request.Serial;
                mss += "\n signedXml.Serial: " + signedXml.Serial;
                signedXml.PartnerName = request.PartnerName;
                mss += "\n signedXml.PartnerName: " + signedXml.PartnerName;
                signedXml.CerPath = request.CerPath;
                mss += "\n signedXml.CerPath: " + signedXml.CerPath;
                signedXml.CerPass = request.CerPass;
                mss += "\n signedXml.CerPass: " + signedXml.CerPass;
                signedXml.CerUrl = request.CerUrl;
                mss += "\n signedXml.CerPass: " + signedXml.CerUrl;
                byte[] data = signedXml.Sign(xmlDoc, "text");
                mss += "\n data: " + data;
                if (data == null || data.Length == 0)
                    return Json(new { success = false, message = "Không có dữ liệu trả về từ ký." });

                // Giải mã kết quả ký
                string signedResult = Encoding.UTF8.GetString(data);
                mss += "\n signedResult: " + signedResult;
                // Lấy XML đã ký từ phản hồi base64

                //byte[] xmlBytes = Convert.FromBase64String(signedResult);
                //string signedXmlContent = Encoding.UTF8.GetString(xmlBytes);

                // Nén thành zip
                using (var memoryStream = new MemoryStream())
                {
                    using (var archive = new ZipArchive(memoryStream, ZipArchiveMode.Create, true))
                    {
                        var entry = archive.CreateEntry("signed.xml");
                        using (var entryStream = entry.Open())
                        using (var writer = new StreamWriter(entryStream, Encoding.UTF8))
                        {
                            writer.Write(signedResult);
                        }
                    }

                    memoryStream.Seek(0, SeekOrigin.Begin);
                    WriteLog(mss);
                    return File(memoryStream.ToArray(), "application/zip", "signed_xml.zip");
                }
               
            }
            catch (CryptographicException ce)
            {
                WriteLog(mss + "\n message:"+ ce.Message);
                return Json(new { success = false, message = "Lỗi chứng thư số: " + ce.Message });
            }
            catch (Exception e)
            {
                WriteLog(mss + "\n message:" + e.Message);
                return Json(new { success = false, message = "Lỗi hệ thống: " + e.Message });
            }
        }


        public string FileToBase64(string filePath)
        {
            // Đọc file thành mảng byte
            byte[] fileBytes = System.IO.File.ReadAllBytes(filePath);

            // Chuyển mảng byte thành Base64 string
            return Convert.ToBase64String(fileBytes);
        }
    
        [HttpGet]
        [Obsolete]
        public ActionResult ExportJSON(string dk)
        {
            string[] Dk = dk.Trim().Split(',');
            List<int> DK = Dk.Select(int.Parse).ToList();
            var u = SessionHelper.GetObjectFromJson<UserProfileSessionData>(HttpContext.Session, "UserProfileSessionData");
            string constr = u.MongoDBConnectionString;
            var client = new MongoClient(constr);
            IMongoDatabase db = client.GetDatabase(u.MongoDBDataBaseName);
            var HoSoBenhAn = db.GetCollection<BsonDocument>("HoSoBenhAn");
            var HoSoBenhAn_C = db.GetCollection<BsonDocument>("HoSoBenhAn_C");
            //var filter = Builders<BsonDocument>.Filter.Where(x => dk.IndexOf(x.GetElement("Benhan.IDBA").ToString()) >= 0);
            //var filter = Builders<BsonDocument>.Filter.AnyIn("idba", DK);
            //var filter = Builders<BsonDocument>.Filter.In("idba", DK);
            var filter = Builders<BsonDocument>.Filter.AnyIn("idba", DK);
            //var filter = Builders<BsonDocument>.Filter.Eq("idba", 614);
            //var fHSBA = HoSoBenhAn.Find("{ idba: { $regex: " + dk + " } }").ToList();
            var fHSBA = HoSoBenhAn.Find(filter).ToList();
            //var fHSBA = HoSoBenhAn.Find($"{{ idba: {dk} }}").ToList();
            if (fHSBA != null && fHSBA.Count() > 0)
            {
                string fileName = "\\" + DateTime.Now.ToString("ddMMyyyyHHmmss") + ".xml";
                //string url = HttpContext.Request.Host.Value;
                string url = _config.GetValue<string>("HL7Url");
                BsonValue assignedtoValue;
                List<Bundle> b = new List<Bundle>();
                try
                {
                    foreach (var item in fHSBA)
                    {
                        var Benhan = item.TryGetValue("Benhan", out assignedtoValue);
                        if (assignedtoValue != null)
                        {
                            var benhan = item.GetElement("Benhan");
                            var Thongtinbn = item.TryGetValue("ThongTinBN", out assignedtoValue);
                            if (assignedtoValue != null)
                            {
                                var thongtinbn = item.GetElement("ThongTinBN");
                                //var maba = benhan.ElementAt(0).ToString();
                                var maba = item.GetElement("idba").Value.ToString();
                                BsonArray rows = benhan.Value.AsBsonArray;
                                BsonArray rowsbn = thongtinbn.Value.AsBsonArray;
                                //var mabn = item.GetElement("BenhAn[0].MaBN").ToString();
                                var benhan0 = rows.ElementAt(0).AsBsonDocument;
                                var bn0 = rowsbn.ElementAt(0).AsBsonDocument;
                                var mabn = benhan0.TryGetValue("MaBN", out assignedtoValue) ? assignedtoValue.IsBsonNull ? "" : assignedtoValue.ToString() : "";
                                var ngaysd = benhan0.TryGetValue("NgaySD", out assignedtoValue) ? assignedtoValue.IsBsonNull ? "" : (assignedtoValue.AsDateTime).ToString() : "";
                                var ngaylap = benhan0.TryGetValue("NgayLap", out assignedtoValue) ? assignedtoValue.IsBsonNull ? "" : (assignedtoValue.AsDateTime).ToString() : "";
                                var bsdt = benhan0.TryGetValue("TenBSDIEUTRI", out assignedtoValue) ? assignedtoValue.IsBsonNull ? "" : assignedtoValue.ToString() : "";
                                if (bsdt == "")
                                    bsdt = benhan0.TryGetValue("TenNguoiLap", out assignedtoValue) ? assignedtoValue.IsBsonNull ? "" : assignedtoValue.ToString() : "";
                                var ngayky = benhan0.TryGetValue("NgayKy", out assignedtoValue) ? assignedtoValue.IsBsonNull ? "" : (assignedtoValue.AsDateTime).ToString() : "";
                                var TenBV = benhan0.TryGetValue("TenBV", out assignedtoValue) ? assignedtoValue.IsBsonNull ? "" : assignedtoValue.ToString() : "";
                                DateTime d;
                                Bundle bu = new Bundle();
                                bu.resourceType = "Bundle";
                                Identifier i = new Identifier();
                                i.system = url + "Bundle?dk=" + maba;
                                i.value = maba;
                                bu.identifier = i;
                                bu.type = "document";
                                bu.timestamp = DateTime.Now;
                                //bu.total = 1;
                                List<BackboneElement> entry = new List<BackboneElement>();
                                //Composition
                                BackboneElement compos = new BackboneElement();
                                compos.fullUrl = url + "Composition?dk=" + maba; ;
                                Composition co = new Composition();
                                co.resourceType = "Composition";
                                co.identifier = i;
                                co.status = "final";
                                CodeableConceptIPS c = new CodeableConceptIPS();
                                Coding cc = new Coding();
                                cc.system = "http://loinc.org";
                                cc.code = "60591-5";
                                c.coding = cc;
                                co.type = c;
                                Reference r = new Reference();
                                r.reference = url + "Patient?dk=" + maba;
                                co.subject = r;
                                if (ngaysd != null && ngaysd.Length > 0 && DateTime.TryParse(ngaysd, out d) == true)
                                {
                                    co.date = d;
                                }
                                //co.date = ngaysd.Length > 0 ? DateTime.Parse(ngaysd) : DateTime.Parse(ngaylap);
                                Reference ra = new Reference();
                                ra.reference = bsdt;
                                //co.subject = ra;
                                co.title = "International Patient Summary";
                                BackboneElement at = new BackboneElement();
                                at.mode = "personal";
                                if (ngayky != null && ngayky.Length > 0 && DateTime.TryParse(ngayky, out d) == true)
                                {
                                    at.time = d;
                                }
                                Reference rp = new Reference();
                                rp.reference = bsdt;
                                at.party = rp;
                                co.attester = at;
                                Reference rc = new Reference();
                                //rc.reference = TenBV;
                                rc.reference = url + "Organization?dk=" + TenBV;
                                co.custodian = rc;
                                List<BackboneElement> coe = new List<BackboneElement>();
                                List<BackboneElement> cos = new List<BackboneElement>();
                                //lay thong tin kham benh
                                var fCLS = HoSoBenhAn_C.Find(filter).ToList();
                                if (fCLS != null && fCLS.Count() > 0)
                                {
                                    foreach (var cls1 in fCLS)
                                    {
                                        var Cls2 = cls1.TryGetValue("Benhan_CLS", out assignedtoValue);
                                        if (assignedtoValue != null)
                                        {
                                            var cls2 = cls1.GetElement("Benhan_CLS");
                                            BsonArray rowscls = cls2.Value.AsBsonArray;
                                            if (rowscls.Count > 0)
                                            {
                                                for (int j = 0; j < rowscls.Count; j++)
                                                {
                                                    var cls0 = rowscls.ElementAt(j).AsBsonDocument;
                                                    //var cls = cls1.GetElement("Benhan_CLS");
                                                    var ngaykham = cls0.TryGetValue("NgayYLenh", out assignedtoValue) ? assignedtoValue.IsBsonNull ? "" : (assignedtoValue.AsDateTime).ToString() : "";
                                                    var machungloai = cls0.TryGetValue("MaChungLoai", out assignedtoValue) ? assignedtoValue.IsBsonNull ? "" : assignedtoValue.ToString() : "";
                                                    if (machungloai == "1")
                                                    {
                                                        //kham benh
                                                        BackboneElement kb = new BackboneElement();
                                                        CodeableConcept kbc = new CodeableConcept();
                                                        Coding kbcc = new Coding();
                                                        kbcc.code = "PCPR";
                                                        kbcc.system = "http://terminology.hl7.org/CodeSystem/v3-ActClass";
                                                        kbc.coding = kbcc;
                                                        Period p = new Period();
                                                        if (ngaykham != null && ngaykham.Length > 0 && DateTime.TryParse(ngaykham, out d))
                                                            p.occurenceDateTime = d;
                                                        kb.period = p;
                                                        kb.code = kbc;
                                                        coe.Add(kb);
                                                    }
                                                    else if (machungloai == "5")
                                                    {
                                                        //thu thuat
                                                        BackboneElement tty = new BackboneElement();
                                                        tty.title = "History of Procedures Section";
                                                        CodeableConcept ttyc = new CodeableConcept();
                                                        Coding ttycc = new Coding();
                                                        ttycc.system = "http://loinc.org";
                                                        ttycc.code = "47519-4";
                                                        ttyc.coding = ttycc;
                                                        tty.code = ttyc;
                                                        Reference ttye = new Reference();
                                                        ttye.reference = url + "Procedure?dk=" + maba + "-5";
                                                        tty.entry = ttye;
                                                        cos.Add(tty);
                                                    }
                                                }
                                            }
                                        }
                                        //lay thong tin thuoc tay y
                                        var Cls3 = cls1.TryGetValue("BenhAn_ThuocTayY", out assignedtoValue);
                                        if (assignedtoValue != null)
                                        {
                                            var cls3 = cls1.GetElement("BenhAn_ThuocTayY");
                                            BsonArray rowsty = cls3.Value.AsBsonArray;
                                            if (rowsty.Count > 0)
                                            {
                                                //for (int j = 0; j < rowsty.Count; j++)
                                                //{
                                                //var ty0 = rowsty.ElementAt(j).AsBsonDocument;
                                                //var ty = cls1.GetElement("Benhan_CLS");
                                                //var tenthuoc = ty0.TryGetValue("TenBYT", out assignedtoValue) ? "" : assignedtoValue.IsBsonNull ? "" : assignedtoValue.ToString();
                                                //var mathuoc = ty0.TryGetValue("MaBYT", out assignedtoValue) ? "" : assignedtoValue.IsBsonNull ? "" : assignedtoValue.ToString();
                                                BackboneElement tty = new BackboneElement();
                                                tty.title = "Medication Summary Section";
                                                CodeableConcept ttyc = new CodeableConcept();
                                                Coding ttycc = new Coding();
                                                ttycc.system = "http://loinc.org";
                                                ttycc.code = "10160-0";
                                                ttyc.coding = ttycc;
                                                tty.code = ttyc;
                                                Reference ttye = new Reference();
                                                ttye.reference = url + "MedicationStatement?dk=" + maba;
                                                tty.entry = ttye;
                                                cos.Add(tty);
                                                //}
                                            }
                                        }
                                        //Thông tin Dị ứng và khả năng không dung nạp (Allergies & Itolerances)
                                        BackboneElement du = new BackboneElement();
                                        du.title = "Allergies Summary Section";
                                        CodeableConcept duc = new CodeableConcept();
                                        Coding ducc = new Coding();
                                        ducc.system = "http://loinc.org";
                                        ducc.code = "48765-2";
                                        duc.coding = ducc;
                                        du.code = duc;
                                        Reference due = new Reference();
                                        due.reference = url + "AllergyItolerance?dk=" + maba;
                                        du.entry = due;
                                        cos.Add(du);
                                        //Thông tin về các vấn đề (Problems)
                                        BackboneElement vande = new BackboneElement();
                                        vande.title = "Problems Summary Section";
                                        CodeableConcept vandec = new CodeableConcept();
                                        Coding vandecc = new Coding();
                                        vandecc.system = "http://loinc.org";
                                        vandecc.code = "11450-4";
                                        vandec.coding = vandecc;
                                        vande.code = duc;
                                        Reference vandee = new Reference();
                                        vandee.reference = url + "Condition?dk=" + maba;
                                        vande.entry = vandee;
                                        cos.Add(vande);
                                        //Lay thong tin phau thuat
                                        var phauthuat = cls1.TryGetValue("BenhAn_PhauThuat", out assignedtoValue);
                                        if (assignedtoValue != null)
                                        {
                                            var pt = cls1.GetElement("BenhAn_PhauThuat");
                                            BsonArray rowspt = pt.Value.AsBsonArray;
                                            if (rowspt.Count > 0)
                                            {
                                                for (int j = 0; j < rowspt.Count; j++)
                                                {
                                                    var pt0 = rowspt.ElementAt(j).AsBsonDocument;
                                                    BackboneElement tty = new BackboneElement();
                                                    tty.title = "History of Procedures Section";
                                                    CodeableConcept ttyc = new CodeableConcept();
                                                    Coding ttycc = new Coding();
                                                    ttycc.system = "http://loinc.org";
                                                    ttycc.code = "47519-4";
                                                    ttyc.coding = ttycc;
                                                    tty.code = ttyc;
                                                    Reference ttye = new Reference();
                                                    ttye.reference = url + "Procedure?dk=" + maba;
                                                    tty.entry = ttye;
                                                    cos.Add(tty);
                                                }
                                            }
                                        }
                                        //Lay thong tin ket qua xet nghiem
                                        var clskq = cls1.TryGetValue("BenhAn_CLS_KQ", out assignedtoValue);
                                        if (assignedtoValue != null)
                                        {
                                            var kqcls = cls1.GetElement("BenhAn_CLS_KQ");
                                            BsonArray rowskq = kqcls.Value.AsBsonArray;
                                            if (rowskq.Count > 0)
                                            {
                                                for (int j = 0; j < rowskq.Count; j++)
                                                {
                                                    var pt0 = rowskq.ElementAt(j).AsBsonDocument;
                                                    BackboneElement tty = new BackboneElement();
                                                    tty.title = "rowskq";
                                                    CodeableConcept ttyc = new CodeableConcept();
                                                    Coding ttycc = new Coding();
                                                    ttycc.system = "http://loinc.org";
                                                    ttycc.code = "30954-2";
                                                    ttyc.coding = ttycc;
                                                    tty.code = ttyc;
                                                    Reference ttye = new Reference();
                                                    ttye.reference = url + "ObservationResults?dk=" + maba;
                                                    tty.entry = ttye;
                                                    cos.Add(tty);
                                                }
                                            }
                                        }
                                    }
                                }
                                co.Event = coe;
                                co.section = cos;
                                co.author = ra;
                                compos.resource = co;
                                entry.Add(compos);
                                //Patient
                                BackboneElement patient = new BackboneElement();
                                patient.fullUrl = url + "Patient?dk=" + maba;
                                Patient ttyes = new Patient();
                                ttyes.resourceType = "Patient";
                                Identifier ttyesi = new Identifier();
                                ttyesi.value = mabn;
                                ttyes.identifier = ttyesi;
                                ttyes.active = true;
                                HumanName ttyesn = new HumanName();
                                var tenbn = benhan0.TryGetValue("HoTen", out assignedtoValue) ? assignedtoValue.IsBsonNull ? "" : assignedtoValue.ToString() : "";
                                ttyesn.text = tenbn;
                                ttyesn.use = "usual";
                                ttyes.name = ttyesn;
                                var dt = bn0.TryGetValue("SoDienThoai", out assignedtoValue) ? assignedtoValue.IsBsonNull ? "" : assignedtoValue.ToString() : "";
                                if (dt.Length > 0)
                                {
                                    ContactPoint ttyest = new ContactPoint();
                                    ttyest.value = dt;
                                    ttyest.use = "home";
                                    ttyes.telecom = ttyest;
                                }
                                var ngaysinh = bn0.TryGetValue("NgaySinh", out assignedtoValue) ? assignedtoValue.IsBsonNull ? "" : (assignedtoValue.AsDateTime).ToString() : "";
                                if (ngaysinh != null && ngaysinh.Length > 0 && DateTime.TryParse(ngaysinh, out d) == true)
                                {
                                    ttyes.birthDate = d.ToString("yyyy-MM-dd");
                                }
                                patient.resource = ttyes;

                                entry.Add(patient);
                                bu.entry = entry;
                                b.Add(bu);
                            }
                        }
                    }
                    return PrintJSON(fileName, b, _config);
                }
                catch (Exception ex)
                {
                    return Json(new { success = false, message = "Error: " + ex.ToString() + "!", status = 500 });
                }
            }
            else
                return Json(new { success = false, message = "Không có dữ liệu hiển thị!", status = 500 });
        }
        #endregion
        public void WriteLog(String log)
        {
            #region ghi log dang nhap
            var u = ApiAssets.Helpers.SessionHelper.GetObjectFromJson<UserProfileSessionData>(HttpContext.Session, "UserProfileSessionData");

            //string constr = ConfigurationManager.AppSettings["MongoDBconnectionString"];
            //string constr = _config.GetValue<string>("Medyx_BCADatabase:ConnectionString");
            string constr = u.MongoDBConnectionString;
            var client = new MongoClient(constr);
            //IMongoDatabase db = client.GetDatabase("Medyx_BCA");
            //IMongoDatabase dbm = client.GetDatabase(ConfigurationManager.AppSettings["MongoDBDataBase"]);
            //IMongoDatabase dbm = client.GetDatabase(_config.GetValue<string>("Medyx_BCADatabase:DatabaseName"));
            IMongoDatabase dbm = client.GetDatabase(u.MongoDBDataBaseName);
            IMongoCollection<TraceLogMongo> collection = dbm.GetCollection<TraceLogMongo>("TraceLog");
            string MaMay = this.GetLocalIPAddress();
            TraceLogMongo emp = new TraceLogMongo();
            emp.NgaySD = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
            emp.TenBang = "Log";
            emp.KieuTacDong = "Error";
            emp.NguoiSD = u.Pub_sNguoiSD;
            emp.MaMay = MaMay;
            emp.NoiDungSD = "Loi Ký file XML: " + log;
            collection.InsertOne(emp);
            #endregion
        }
    }
}
