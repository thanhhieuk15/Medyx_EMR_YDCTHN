using System.Reflection;
using System.Security.Cryptography.X509Certificates;
using System.Security.Cryptography.Xml;
using System.Security.Cryptography;
using System.Text;
using System.Xml;
using System;
using Newtonsoft.Json.Linq;
using System.IO;
using System.Net;
using System.Linq;

namespace Medyx_EMR.Models.DanhMuc
{
    public class CustomSignedXml : SignedXml
    {
        public string Id { get; set; }
        public string Serial { get; set; }
        public string PartnerName { get; set; }
        public string CerPath { get; set; }
        public string CerPass { get; set; }
        public string CerUrl { get; set; }
        private readonly BASSignerer _basSigner;

        public CustomSignedXml()
        {
            _basSigner = new BASSignerer();
        }

        public CustomSignedXml(XmlDocument xmlDoc, string cerPath, string cerPass, string cerUrl) : base(xmlDoc)
        {
            CerPath = cerPath;
            CerPass = cerPass;
            CerUrl = cerUrl;
            _basSigner = new BASSignerer();
            _basSigner.initWebservice(CerPath, CerPass);
        }

        internal void ComputeSignature()
        {
            if (string.IsNullOrEmpty(Id) || string.IsNullOrEmpty(Serial) || string.IsNullOrEmpty(PartnerName))
                throw new ArgumentException("Id, Serial và PartnerName phải được thiết lập.");

            var methodInfo = typeof(SignedXml).GetMethod("BuildDigestedReferences",
                BindingFlags.Instance | BindingFlags.NonPublic);
            if (methodInfo == null)
                throw new CryptographicException("Không thể truy cập phương thức BuildDigestedReferences.");

            methodInfo.Invoke(this, null);

            if (!(CryptoConfig.CreateFromName(SignedInfo.SignatureMethod) is SignatureDescription signatureDescription))
                throw new CryptographicException("Không thể tạo mô tả chữ ký.");

            var hashAlg = signatureDescription.CreateDigest()
                ?? throw new CryptographicException("Không thể tạo thuật toán băm.");

            var methodInfo2 = typeof(SignedXml).GetMethod("GetC14NDigest",
                BindingFlags.Instance | BindingFlags.NonPublic);
            if (methodInfo2 == null)
                throw new CryptographicException("Không thể truy cập phương thức GetC14NDigest.");

            var hashValue = (byte[])methodInfo2.Invoke(this, new object[] { hashAlg })
                ?? throw new CryptographicException("Không thể tính toán băm C14N.");

            try
            {
                string hexHash = ByteArrayToHexString(hashValue);
                string base64Signature = _basSigner.SignHash(hexHash, Id, PartnerName, Serial, CerUrl);
                Signature.SignatureValue = Convert.FromBase64String(base64Signature);
            }
            catch (FormatException ex)
            {
                throw new CryptographicException("Chữ ký Base64 không hợp lệ từ BASSigner.", ex);
            }
        }

        public static string ByteArrayToHexString(byte[] bytes)
        {
            char[] c = new char[bytes.Length * 2];
            for (int bx = 0, cx = 0; bx < bytes.Length; ++bx, ++cx)
            {
                byte b = (byte)(bytes[bx] >> 4);
                c[cx] = (char)(b > 9 ? b + 0x37 + 0x20 : b + 0x30);
                b = (byte)(bytes[bx] & 0x0F);
                c[++cx] = (char)(b > 9 ? b + 0x37 + 0x20 : b + 0x30);
            }
            return new string(c);
        }

        public byte[] Sign(XmlDocument xmlDoc, string targetElementId = null)
        {
            if (xmlDoc?.DocumentElement == null)
                throw new ArgumentException("xmlDoc hoặc DocumentElement không được để trống.", nameof(xmlDoc));

            if (string.IsNullOrEmpty(Id) || string.IsNullOrEmpty(Serial) || string.IsNullOrEmpty(PartnerName))
                throw new ArgumentException("Id, Serial và PartnerName phải được thiết lập.");

            _basSigner.initWebservice(CerPath, CerPass);
            // Lấy chứng chỉ
            byte[] rawCert;

            try
            {
                string base64Cert = _basSigner.GetCertificate(Id, PartnerName, Serial, CerUrl);

                if (string.IsNullOrWhiteSpace(base64Cert))
                    throw new InvalidOperationException("Certificate string is null or empty.");

                rawCert = Convert.FromBase64String(base64Cert);
            }
            catch (FormatException ex)
            {
                throw new FormatException("The certificate string is not a valid Base64 format.", ex);
            }

            var x509Cert2 = new X509Certificate2(rawCert);

            // Khởi tạo chữ ký
            var signedXml = new CustomSignedXml(xmlDoc, CerPath, CerPass, CerUrl)
            {
                Id = Id,
                Serial = Serial,
                PartnerName = PartnerName,
            };

            // Tham chiếu đến tài liệu (chữ ký bao bọc)
            var reference = new Reference { Uri = "" };
            reference.DigestMethod = "http://www.w3.org/2001/04/xmlenc#sha256";
            reference.AddTransform(new XmlDsigEnvelopedSignatureTransform());
            signedXml.AddReference(reference);

            // Thêm thời gian ký vào Object
            string signingTime = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss+07:00");
            XmlElement signatureProperties = xmlDoc.CreateElement("SignatureProperties", "http://www.w3.org/2000/09/xmldsig#");
            XmlElement signatureProperty = xmlDoc.CreateElement("SignatureProperty", "http://www.w3.org/2000/09/xmldsig#");
            signatureProperty.SetAttribute("Target", "#SignatureId");
            XmlElement signingTimeElement = xmlDoc.CreateElement("SigningTime", "http://www.w3.org/2000/09/xmldsig#");
            signingTimeElement.InnerText = signingTime;
            signatureProperty.AppendChild(signingTimeElement);
            signatureProperties.AppendChild(signatureProperty);

            // Tạo Object chứa SignatureProperties
            XmlElement objectElement = xmlDoc.CreateElement("Object", "http://www.w3.org/2000/09/xmldsig#");
            objectElement.SetAttribute("Id", "SignaturePropertiesId");
            objectElement.AppendChild(signatureProperties);

            // Tham chiếu đến Object
            var objectReference = new Reference { Uri = "#SignaturePropertiesId" };
            objectReference.DigestMethod = "http://www.w3.org/2001/04/xmlenc#sha256";
            signedXml.AddReference(objectReference);

            // Thiết lập phương thức chữ ký
            signedXml.SignedInfo.SignatureMethod = "http://www.w3.org/2001/04/xmldsig-more#rsa-sha256";

            // Thêm chứng chỉ vào KeyInfo
            var keyInfo = new KeyInfo();
            keyInfo.AddClause(new KeyInfoX509Data(x509Cert2));
            signedXml.KeyInfo = keyInfo;

            // Thêm Object vào chữ ký trước khi tính toán
            signedXml.AddObject(new DataObject("SignaturePropertiesId", "", "", objectElement));

            // Tính toán chữ ký
            signedXml.ComputeSignature();

            // Thêm Id cho Signature
            var xmlDigitalSignature = signedXml.GetXml();
            xmlDigitalSignature.SetAttribute("Id", "SignatureId");

            // Chọn thẻ đích để thêm chữ ký
            XmlElement targetElement;

            if (!string.IsNullOrEmpty(targetElementId))
            {
                // Tìm phần tử theo tên tag (không phải theo Id)
                targetElement = xmlDoc.GetElementsByTagName(targetElementId)
                                      .Cast<XmlElement>()
                                      .FirstOrDefault();

                if (targetElement == null)
                    throw new ArgumentException($"Không tìm thấy thẻ XML với tên '{targetElementId}'.", nameof(targetElementId));
            }
            else
            {
                targetElement = xmlDoc.DocumentElement;
            }

            // Thêm chữ ký vào thẻ đích
            targetElement.AppendChild(xmlDoc.ImportNode(xmlDigitalSignature, true));


            // Thêm chữ ký vào tài liệu
            //xmlDoc.DocumentElement.AppendChild(xmlDoc.ImportNode(xmlDigitalSignature, true));

            // Trả về XML dưới dạng byte UTF-8
            return Encoding.UTF8.GetBytes(xmlDoc.OuterXml);
        }


    
        internal static byte[] Hash(byte[] hash)
        {
            // DigestInfo PKCS#1 cho SHA-256 (OID: 2.16.840.1.101.3.4.2.1)
            byte[] pkcs1DigestInfo = new byte[] {
                0x30, 0x31, 0x30, 0x0D, 0x06, 0x09, 0x60, 0x86, 0x48, 0x01, 0x65, 0x03, 0x04, 0x02, 0x01,
                0x05, 0x00, 0x04, 0x20
            };
            byte[] result = new byte[pkcs1DigestInfo.Length + hash.Length];
            Array.Copy(pkcs1DigestInfo, 0, result, 0, pkcs1DigestInfo.Length);
            Array.Copy(hash, 0, result, pkcs1DigestInfo.Length, hash.Length);
            return result;
        }
   
    }

    class BASSignerer
    {
        //string _url = "https://103.237.99.15/EAServer/services/EAService?wsdl";
        X509Certificate2Collection certificates;

        public void initWebservice(string Cerpath,string Cerpass)
        {
            certificates = new X509Certificate2Collection();
            certificates.Import(Cerpath, Cerpass, X509KeyStorageFlags.MachineKeySet | X509KeyStorageFlags.PersistKeySet);
            System.Net.ServicePointManager.SecurityProtocol = (System.Net.SecurityProtocolType)3072;
            ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
        }

        public string GetCertificate(string id, string partnerName, string serial,string url)
        {
            return DoGetCertificate(id, partnerName, serial,url);
        }
        public string DoGetCertificate(string id, string partnerName, string serial,string url)
        {

            try
            {
                var _action = "getCertificate";

                string request = "<soapenv:Envelope xmlns:soapenv='http://schemas.xmlsoap.org/soap/envelope/' xmlns:ser='http://service.easerver.bkavca.com'>" +
                                  "   <soapenv:Header/>" +
                                  "   <soapenv:Body>" +
                                  "      <ser:getCertificate>   " +
                                  "         <ser:UID>" + id + "</ser:UID> " +
                                  "         <ser:partnerName>" + partnerName + "</ser:partnerName>" +
                                  "         <ser:serialOrCardNumber>" + serial + "</ser:serialOrCardNumber>" +
                                  "      </ser:getCertificate>" +
                                  "   </soapenv:Body>" +
                                  "</soapenv:Envelope>";


                XmlDocument soapEnvelopeDocument = new XmlDocument();
                soapEnvelopeDocument.LoadXml(request);

                XmlDocument soapEnvelopeXml = soapEnvelopeDocument;
                HttpWebRequest webRequest = CreateWebRequest(url, _action);
                webRequest.ClientCertificates = certificates;
                InsertSoapEnvelopeIntoWebRequest(soapEnvelopeXml, webRequest);

                string soapResult;
                using (WebResponse webResponse = webRequest.EndGetResponse(webRequest.BeginGetResponse(null, null)))
                {
                    using (StreamReader rd = new StreamReader(webResponse.GetResponseStream()))
                    {
                        soapResult = rd.ReadToEnd();

                        XmlDocument doc = new XmlDocument();
                        doc.LoadXml(soapResult);
                        return doc.InnerText;
                    }
                }
            }
            catch (Exception ex)
            {
                return "[DoGetCertificate] => Excetion: " + ex.ToString();
            }


        }

        public string SignHash(string hexHash, string id, string partnerName, string serial,string url)
        {

            try
            {
                var _action = "signHash";
                string request = "<soapenv:Envelope xmlns:soapenv='http://schemas.xmlsoap.org/soap/envelope/' xmlns:ser='http://service.easerver.bkavca.com'>" +
                                 "   <soapenv:Header/>" +
                                 "   <soapenv:Body>" +
                                 "      <ser:signHash>" +
                                 "         <ser:hashData>" + hexHash + "</ser:hashData>" +
                                 "         <ser:UID>" + id + "</ser:UID>" +
                                 "         <ser:partnerName>" + partnerName + "</ser:partnerName>" +
                                 "         <ser:serialOrCardNumber>" + serial + "</ser:serialOrCardNumber>" +
                                 "      </ser:signHash>" +
                                 "   </soapenv:Body>" +
                                 "</soapenv:Envelope>";

                XmlDocument soapEnvelopeDocument = new XmlDocument();
                soapEnvelopeDocument.LoadXml(request);

                XmlDocument soapEnvelopeXml = soapEnvelopeDocument;
                HttpWebRequest webRequest = CreateWebRequest(url, _action);
                webRequest.ClientCertificates = certificates;
                InsertSoapEnvelopeIntoWebRequest(soapEnvelopeXml, webRequest);

                string soapResult;
                using (WebResponse webResponse = webRequest.EndGetResponse(webRequest.BeginGetResponse(null, null)))
                {
                    using (StreamReader rd = new StreamReader(webResponse.GetResponseStream()))
                    {
                        soapResult = rd.ReadToEnd();
                        XmlDocument doc = new XmlDocument();
                        doc.LoadXml(soapResult);

                        var obj = JObject.Parse(doc.InnerText);
                        var code = (string)obj["code"];
                        if (Int32.Parse(code) == 10) return (string)obj["dataResponse"];
                    }

                }

            }
            catch (Exception ex)
            {
                return "[SignHash] => Excetion: " + ex.ToString();
            }

            return "";
        }

        public string SignHash2(string hexHash, string id, string partnerName, string serial,string url)
        {

            try
            {
                var _action = "signHash2";
                string request = "<soapenv:Envelope xmlns:soapenv='http://schemas.xmlsoap.org/soap/envelope/' xmlns:ser='http://service.easerver.bkavca.com'>" +
                                 "   <soapenv:Header/>" +
                                 "   <soapenv:Body>" +
                                 "      <ser:signHash>" +
                                 "         <ser:hashData>" + hexHash + "</ser:hashData>" +
                                 "         <ser:UID>" + id + "</ser:UID>" +
                                 "         <ser:partnerName>" + partnerName + "</ser:partnerName>" +
                                 "         <ser:serialOrCardNumber>" + serial + "</ser:serialOrCardNumber>" +
                                 "      </ser:signHash>" +
                                 "   </soapenv:Body>" +
                                 "</soapenv:Envelope>";

                XmlDocument soapEnvelopeDocument = new XmlDocument();
                soapEnvelopeDocument.LoadXml(request);

                XmlDocument soapEnvelopeXml = soapEnvelopeDocument;
                HttpWebRequest webRequest = CreateWebRequest(url, _action);
                webRequest.ClientCertificates = certificates;
                InsertSoapEnvelopeIntoWebRequest(soapEnvelopeXml, webRequest);

                string soapResult;
                using (WebResponse webResponse = webRequest.EndGetResponse(webRequest.BeginGetResponse(null, null)))
                {
                    using (StreamReader rd = new StreamReader(webResponse.GetResponseStream()))
                    {
                        soapResult = rd.ReadToEnd();
                        XmlDocument doc = new XmlDocument();
                        doc.LoadXml(soapResult);

                        var obj = JObject.Parse(doc.InnerText);
                        var code = (string)obj["code"];
                        if (Int32.Parse(code) == 10) return (string)obj["dataResponse"];
                    }

                }

            }
            catch (Exception ex)
            {
                return "[SignHash] => Excetion: " + ex.ToString();
            }

            return "";
        }

        public string SignCMS(string hexHash, string id, string partnerName, string serial, string url)
        {
            try
            {
                var _action = "sign0";
                string request = "<soapenv:Envelope xmlns:soapenv=\"http://schemas.xmlsoap.org/soap/envelope/\" xmlns:ser=\"http://service.easerver.bkavca.com\">  " +
                                 "<soapenv:Header/>   <soapenv:Body>      <ser:sign0>         <!--Optional:-->        " +
                                 " <ser:input>{  \"dataBase64\": \"" + hexHash + "\",  " +
                                 "\"serialNumber\": \"" + serial + "\",  " +
                                 "\"partnerName\": \"" + partnerName + "\", " +
                                 "\"MST\": \"" + id + "\",  " +
                                 "\"extensionFile\": \"cms\",  }" +
                                 "</ser:input>      " +
                                 "</ser:sign0>  " +
                                 " </soapenv:Body></soapenv:Envelope>";

                XmlDocument soapEnvelopeDocument = new XmlDocument();
                soapEnvelopeDocument.LoadXml(request);

                XmlDocument soapEnvelopeXml = soapEnvelopeDocument;
                HttpWebRequest webRequest = CreateWebRequest(url, _action);
                webRequest.ClientCertificates = certificates;
                InsertSoapEnvelopeIntoWebRequest(soapEnvelopeXml, webRequest);

                string soapResult;
                using (WebResponse webResponse = webRequest.EndGetResponse(webRequest.BeginGetResponse(null, null)))
                {
                    using (StreamReader rd = new StreamReader(webResponse.GetResponseStream()))
                    {
                        soapResult = rd.ReadToEnd();
                        XmlDocument doc = new XmlDocument();
                        doc.LoadXml(soapResult);

                        var obj = JObject.Parse(doc.InnerText);
                        var code = (string)obj["code"];
                        if (Int32.Parse(code) == 10) return (string)obj["dataResponse"];
                    }

                }

            }
            catch (Exception ex)
            {
                return "[SignHash] => Excetion: " + ex.ToString();
            }

            return "";
        }
        private static HttpWebRequest CreateWebRequest(string url, string action)
        {
            HttpWebRequest webRequest = (HttpWebRequest)WebRequest.Create(url);
            webRequest.Headers.Add("SOAPAction", action);
            webRequest.ContentType = "text/xml;charset=\"utf-8\"";
            webRequest.Accept = "text/xml";
            webRequest.Method = "POST";
            return webRequest;
        }

        private static void InsertSoapEnvelopeIntoWebRequest(XmlDocument soapEnvelopeXml, HttpWebRequest webRequest)
        {
            using (Stream stream = webRequest.GetRequestStream())
            {
                soapEnvelopeXml.Save(stream);
            }
        }
    }

}