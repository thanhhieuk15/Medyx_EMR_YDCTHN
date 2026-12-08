using System.IO;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using System.Xml;
using System;
using Newtonsoft.Json.Linq;
using Medyx_EMR_BCA.Models.DBConText;
using Medyx_EMR_BCA.Models;
using MongoDB.Driver;
using System.Web;
using Medyx_EMR_BCA.ApiAssets.ResponseHandler;
using Org.BouncyCastle.Ocsp;

namespace Medyx_EMR.Models.DanhMuc
{
    class BASSigner
    {
        string _url = "https://10.88.44.186/EAServer/services/EAService?wsdl";
        X509Certificate2Collection certificates;

        //public void initWebservice()
        //{
        //    certificates = new X509Certificate2Collection();
        //    certificates.Import(@".\SSL_Goline.p12", "123456a@A", X509KeyStorageFlags.MachineKeySet | X509KeyStorageFlags.PersistKeySet);
        //    System.Net.ServicePointManager.SecurityProtocol = (System.Net.SecurityProtocolType)3072;
        //    ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
        //}
        public void initWebservice(string url, string path, string pass)
        {
            _url = url;
            certificates = new X509Certificate2Collection();
            //certificates.Import(@".\SSL_Goline.p12", "123456a@A", X509KeyStorageFlags.MachineKeySet | X509KeyStorageFlags.PersistKeySet);
            certificates.Import(path, pass, X509KeyStorageFlags.MachineKeySet | X509KeyStorageFlags.PersistKeySet);
            System.Net.ServicePointManager.SecurityProtocol = (System.Net.SecurityProtocolType)3072;
            ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
        }
        public string GetCertificate(string id, string partnerName, string serial)
        {
            return DoGetCertificate(id, partnerName, serial);
        }


        public string DoGetCertificate(string id, string partnerName, string serial)
        {

            try
            {
                string mss = "DoGetCertificate \n";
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
                mss += "\n 61";
                soapEnvelopeDocument.LoadXml(request);
                mss += "\n soapEnvelopeDocument:" + soapEnvelopeDocument;
                XmlDocument soapEnvelopeXml = soapEnvelopeDocument;
                mss += "\n soapEnvelopeXml:" + soapEnvelopeXml;
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                mss += "\n 67";
                ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
                mss += "\n 69";
                HttpWebRequest webRequest = CreateWebRequest(_url, _action);
                mss += "\n webRequest:" + webRequest;
                webRequest.ClientCertificates = certificates;
                mss += "\n webRequest.ClientCertificates:" + webRequest.ClientCertificates;
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
                mss += "\n 76";
                InsertSoapEnvelopeIntoWebRequest(soapEnvelopeXml, webRequest);
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
                ServicePointManager.Expect100Continue = false;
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

        public string SignHash(string hexHash, string id, string partnerName, string serial)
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
                HttpWebRequest webRequest = CreateWebRequest(_url, _action);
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

        public string SignHash2(string hexHash, string id, string partnerName, string serial)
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
                HttpWebRequest webRequest = CreateWebRequest(_url, _action);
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

        public string SignCMS(string hexHash, string id, string partnerName, string serial)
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
                HttpWebRequest webRequest = CreateWebRequest(_url, _action);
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

        public string SignCMSPDF(string hexHash, string id, string partnerName, string serial, string px, string py, string width, string height, string location, string reason, string page, string pdfbase64)
        {
            try
            {
                var _action = "sign0";
                //string request = "<soapenv:Envelope xmlns:soapenv=\"http://schemas.xmlsoap.org/soap/envelope/\" xmlns:ser=\"http://service.easerver.bkavca.com\">  " +
                //                 "<soapenv:Header/>   <soapenv:Body>      <ser:sign0>         <!--Optional:-->        " +
                //                 " <ser:input>{  \"dataBase64\": \"" + pdfbase64 + "\",  " +
                //                 "\"serialNumber\": \"" + serial + "\",  " +
                //                 "\"partnerName\": \"" + partnerName + "\", " +
                //                 "\"MST\": \"" + id + "\",  " +
                //                 "\"extensionFile\": \"pdf\",  "+
                //                  "\"property\": \" { "+
                //                  "\"px\": \"" + px + "\",  " +
                //                  "\"py\": \"" + py + "\",  " +
                //                  "\"width\": \"" + width + "\",  " +
                //                  "\"height\": \"" + height + "\",  " +
                //                  "\"location\": \"" + location + "\",  " +
                //                  "\"reason\": \"" + reason + "\",  " +
                //                  "\"page\": \"" + page + "\",  " +
                //                   "\"visible\": \"true\"," +
                //                   "\"contact\": \"default contact\"," +
                //                   "\"image\": \"\"" +
                //                  "}\"  " +
                //                 "}" +
                //                 "</ser:input>      " +
                //                 "</ser:sign0>  " +
                //                 " </soapenv:Body></soapenv:Envelope>";
                string request =
                    "<soapenv:Envelope xmlns:soapenv=\"http://schemas.xmlsoap.org/soap/envelope/\" \n" +
                    "xmlns:ser=\"http://service.easerver.bkavca.com\">\n" +
                    "<soapenv:Header/>\n" +
                    "<soapenv:Body>\n" +
                    "<ser:sign0>\n<!--Optional:--> \n" +
                    "<ser:input>\n" +
                    "{\n" +
                    "\"dataBase64\": \"" + pdfbase64 + "\",\n" +
                    "\"serialNumber\": \"" + serial + "\",\n" +
                    "\"partnerName\": \"" + partnerName + "\",\n" +
                    "\"MST\": \"" + id + "\",\n" +
                    "\"extensionFile\": \"pdf\",\n" +
                    "\"property\": {\n" +
                    "\"px\": \"" + px + "\",\n" +
                    "\"py\": \"" + py + "\",\n" +
                    "\"width\": \"" + width + "\",\n" +
                    "\"height\": \"" + height + "\",\n" +
                    "\"location\": \"" + location + "\",\n" +
                    "\"reason\": \"" + reason + "\",\n" +
                    "\"page\": \"" + page + "\",\n" +
                    "\"visible\": \"true\",\n" +
                    "\"contact\": \"default contact\",\n" +
                    "\"image\": \"\"\n" +
                    "}" +
                    "}" +
                    "</ser:input>\n" +
                                "</ser:sign0>\n" +
                                "</soapenv:Body>\n" +
                    "</soapenv:Envelope>";
                XmlDocument soapEnvelopeDocument = new XmlDocument();
                soapEnvelopeDocument.LoadXml(request);
                XmlDocument soapEnvelopeXml = soapEnvelopeDocument;
                HttpWebRequest webRequest = CreateWebRequest(_url, _action);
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
                        //WriteLog("SignCMSPDF soapResult: " + soapResult);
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
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | (System.Net.SecurityProtocolType)3072;
            ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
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
