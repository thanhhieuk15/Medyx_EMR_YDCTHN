using OfficeOpenXml.FormulaParsing.Excel.Functions.Logical;
using System.IO;
using System.Security.Cryptography.Pkcs;
using System.Security.Cryptography.X509Certificates;
using System;
using Org.BouncyCastle.X509;
using iTextSharp.text.pdf.security;
using System.Security.Cryptography;
using iTextSharp.text.pdf;
using Microsoft.EntityFrameworkCore.Query.ExpressionVisitors.Internal;
using iTextSharp.text.pdf.parser;
using System.Drawing;
using System.Drawing.Imaging;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Text;
using System.Collections.Generic;
using System.Text;
using Medyx_EMR_BCA.Models.DBConText;
using Medyx_EMR_BCA.Models;
using MongoDB.Driver;
using static iTextSharp.text.pdf.parser.LocationTextExtractionStrategy;
using System.Globalization;
using System.Windows.Interop;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Crypto;


namespace Medyx_EMR.Models.DanhMuc
{
    public class PDFSigning
    {


        byte[] content;
        PdfReader pdfReader;
        MemoryStream ms;
        PdfSignatureAppearance appearance;
        private const int csize = 8912;
        string userName;
        BASSigner basSigner;
        Org.BouncyCastle.X509.X509Certificate[] chain;
        public string id { get; set; }
        public string serial { get; set; }
        public string partnerName { get; set; }
        public string cerurl { get; set; }
        public string cerpath { get; set; }
        public string cerpass { get; set; }
        public PDFSigning(byte[] Content, string url, string path, string pass)
        {
            content = Content;
            pdfReader = new iTextSharp.text.pdf.PdfReader(content);
            cerurl = url;
            cerpath = path;
            cerpass = pass;
            ms = new MemoryStream();
            basSigner = new BASSigner();
            basSigner.initWebservice(cerurl, cerpath, cerpass);
        }
        public static int CalculateBufferSizeForCMS(Org.BouncyCastle.X509.X509Certificate[] certificateChain)
        {
            if (certificateChain == null || certificateChain.Length == 0)
                throw new ArgumentException("Chuỗi chứng thư không hợp lệ.");
            AsymmetricKeyParameter publicKey = certificateChain[0].GetPublicKey();
            int baseSize;
            // Kiểm tra kiểu khóa để xác định thuật toán
            if (publicKey is RsaKeyParameters)
            {
                baseSize = 16000;
            }
            else if (publicKey is ECPublicKeyParameters)
            {
                baseSize = 10000;
            }
            else
            {
                baseSize = 12000; // Mặc định nếu không rõ
            }
            // Mỗi chứng thư thêm khoảng 2 KB
            int extraSize = certificateChain.Length * 2000;
            // Thêm dư phòng 2 KB
            int safetyBuffer = 200000;
            return baseSize + extraSize + safetyBuffer;
        }
        public void Sign(string filename, string SignatureCreator, string Reason, string Location, string find, string filegoc, bool append)
        {
            string tempPath = "";
            try
            {

                // Tạo đường dẫn file tạm
                tempPath = System.IO.Path.Combine(System.IO.Path.GetTempPath(), Guid.NewGuid().ToString() + ".pdf");
                // Sao chép file gốc sang file tạm để tránh lỗi khi file bị mở bởi tiến trình khác
                File.Copy(filegoc, tempPath, true);
                // Đọc file tạm vào bộ nhớ
                byte[] fileBytes = File.ReadAllBytes(tempPath);
                // Kiểm tra định dạng PDF
                if (fileBytes.Length < 4 || fileBytes[0] != '%' || fileBytes[1] != 'P' || fileBytes[2] != 'D' || fileBytes[3] != 'F')
                    throw new InvalidDataException("File không phải là PDF hợp lệ.");
                //WriteLog("fileBytes: " + fileBytes.Length);
                // Đọc PDF gốc và làm sạch
                PdfReader pdfReader = new PdfReader(tempPath);
                pdfReader.RemoveUnusedObjects();
                if (pdfReader.IsEncrypted()) throw new IOException("File PDF bị mã hóa, không thể ký.");
                //xác định vị trí hiện thị chữ ký
                float x = 0, y = 0;
                int page = 1;
                string searchText = find; // Chuỗi cần tìm
                for (int i = 1; i <= pdfReader.NumberOfPages; i++)
                {
                    var strategy = new CustomTextExtractionStrategy(searchText);
                    PdfTextExtractor.GetTextFromPage(pdfReader, i, strategy);
                    strategy.GetResultantText();
                    if (strategy != null && strategy.LastFoundPosition != null)
                    {
                        x = strategy.LastFoundPosition[0] - 50;
                        y = strategy.LastFoundPosition[1] + 10;
                        page = i;
                        //break; 
                    }
                }
                //if (!found)
                //{
                //    throw new Exception($"Không tìm thấy chuỗi cần ký: \"{searchText}\" trong file PDF.");
                //}
                string base64Cert = basSigner.GetCertificate(id, partnerName, serial);
                if (string.IsNullOrWhiteSpace(base64Cert))
                    throw new Exception("Certificate không tồn tại hoặc trả về rỗng.");

                byte[] rawCert = Convert.FromBase64String(base64Cert);
                X509Certificate2 x509Cert = new X509Certificate2(rawCert);

                // Parse sang BouncyCastle cert
                //X509CertificateParser certParse = new X509CertificateParser();
                //Org.BouncyCastle.X509.X509Certificate cert = certParse.ReadCertificate(x509Cert.RawData);
                //Org.BouncyCastle.X509.X509Certificate[] chain = new Org.BouncyCastle.X509.X509Certificate[] { cert };
                var certParse = new Org.BouncyCastle.X509.X509CertificateParser();
                var chain = new[] { certParse.ReadCertificate(x509Cert.RawData) };
                // Kiểm tra filename và pdfReader
                if (string.IsNullOrEmpty(filename))
                    throw new Exception("Đường dẫn file PDF không hợp lệ.");

                if (pdfReader == null)
                    throw new Exception("pdfReader chưa được khởi tạo.");

                using (Stream signedPdf = new FileStream(filename, FileMode.Create))
                {
                    using (PdfStamper stamper = PdfStamper.CreateSignature(pdfReader, signedPdf, '\0', null, append))
                    {
                        // Appearance
                        PdfSignatureAppearance appearance = stamper.SignatureAppearance;
                        appearance.SignatureCreator = SignatureCreator;
                        appearance.Reason = Reason;
                        appearance.Location = Location;
                        float x0 = x + 10;
                        float y0 = y;
                        float x_0 = x + 160;
                        float y_0 = y + 50;    // dịch xuống sâu hơn nữa nếu cần
                        appearance.SetVisibleSignature(new iTextSharp.text.Rectangle(0, 0, 0, 0), page, "Signature_" + DateTime.Now.ToString("ddMMyyyyHHmmssfff"));
                        appearance.SignatureRenderingMode = PdfSignatureAppearance.RenderingMode.DESCRIPTION;

                        // Vẽ chữ lên vùng ký
                        //string fontPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "fonts", "tahoma.ttf");
                        string fontPath = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), "tahoma.ttf");

                        if (!File.Exists(fontPath)) throw new FileNotFoundException("Không tìm thấy font", fontPath);
                        BaseFont baseFont = BaseFont.CreateFont(fontPath, BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
                        var pdfFont = new iTextSharp.text.Font(baseFont, 7);
                        string signatureText = "Ký bởi: " + SignatureCreator +
                             "\nNgày: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") +
                             "\nLý do: " + Reason +
                             "\nVị trí: " + Location;
                        ColumnText ct = new ColumnText(stamper.GetOverContent(page));
                        ct.SetSimpleColumn(x0, y0, x_0, y_0);
                        ct.AddElement(new iTextSharp.text.Paragraph(signatureText, pdfFont));
                        ct.Go();
                        // Chuyển file PDF sang base64
                        string base64String = Convert.ToBase64String(fileBytes);
                        // Digital signature
                        IExternalSignature externalSignature = new MyExternalSignature2("SHA-1", id, serial, partnerName, cerurl, cerpath, cerpass, x0.ToString(), y0.ToString(), "150", "60", Location, Reason, page.ToString(), base64String);
                        int bufferSize = CalculateBufferSizeForCMS(chain);
                        MakeSignature.SignDetached(appearance, externalSignature, chain, null, null, null, fileBytes.Length + bufferSize, CryptoStandard.CMS);
                        stamper.Close();
                    }


                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
            finally
            {
                // Xóa file tạm sau khi xử lý
                try
                {
                    if (!string.IsNullOrEmpty(tempPath) && File.Exists(tempPath))
                    {
                        File.Delete(tempPath);
                    }

                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }

        }

    }

    class MyExternalSignature2 : IExternalSignature
    {
        private String hashAlgorithm;
        private String encryptionAlgorithm;
        BASSigner basSigner;
        public string id { get; set; }
        public string serial { get; set; }
        public string partnerName { get; set; }
        public string cerurl { get; set; }
        public string cerpath { get; set; }
        public string cerpass { get; set; }
        public string px { get; set; }
        public string py { get; set; }
        public string width { get; set; }
        public string height { get; set; }
        public string location { get; set; }
        public string reason { get; set; }
        public string page { get; set; }
        public string pdfbase64 { get; set; }
        public MyExternalSignature2(String hashAlgorithm, string id, string serial, string partnerName, string url, string path, string pass, string px, string py, string width, string height, string location, string reason, string page, string pdfbase64)
        {
            this.encryptionAlgorithm = "RSA";
            this.hashAlgorithm = DigestAlgorithms.GetDigest(DigestAlgorithms.GetAllowedDigests(hashAlgorithm));
            this.id = id;
            this.serial = serial;
            this.partnerName = partnerName;
            this.cerurl = url;
            this.cerpath = path;
            this.cerpass = pass;
            this.px = px;
            this.py = py;
            this.width = width;
            this.height = height;
            this.location = location;
            this.reason = reason;
            this.page = page;
            this.pdfbase64 = pdfbase64;
            basSigner = new BASSigner();
            basSigner.initWebservice(cerurl, cerpath, cerpass);
        }

        public virtual byte[] Sign(byte[] message)
        {

            byte[] hash = null;
            using (SHA1CryptoServiceProvider sha1 = new SHA1CryptoServiceProvider())
            {
                hash = sha1.ComputeHash(message);
            }

            byte[] sig = Convert.FromBase64String(basSigner.SignCMSPDF(ByteArrayToHexString(hash), id, partnerName, serial, px, py, width, height, location, reason, page, pdfbase64));

            return sig;
        }


        public static string ByteArrayToHexString(byte[] bytes)
        {
            char[] c = new char[bytes.Length * 2];

            byte b;

            for (int bx = 0, cx = 0; bx < bytes.Length; ++bx, ++cx)
            {
                b = ((byte)(bytes[bx] >> 4));
                c[cx] = (char)(b > 9 ? b + 0x37 + 0x20 : b + 0x30);

                b = ((byte)(bytes[bx] & 0x0F));
                c[++cx] = (char)(b > 9 ? b + 0x37 + 0x20 : b + 0x30);
            }

            return new string(c);
        }

        public virtual String GetHashAlgorithm()
        {
            return hashAlgorithm;
        }

        public virtual String GetEncryptionAlgorithm()
        {
            return encryptionAlgorithm;
        }
    }

    // Lớp tùy chỉnh để lấy vị trí văn bản
    public class CustomTextExtractionStrategy : ITextExtractionStrategy
    {
        private readonly List<TextChunk> _chunks = new List<TextChunk>();
        private string _searchText;
        public Vector LastFoundPosition { get; private set; }

        public CustomTextExtractionStrategy(string searchText)
        {
            SetSearchText(searchText);
        }

        public void SetSearchText(string searchText)
        {
            _searchText = RemoveDiacritics(searchText).ToLowerInvariant();
            LastFoundPosition = null;
        }

        public void RenderText(TextRenderInfo renderInfo)
        {
            string text = renderInfo.GetText();
            Vector start = renderInfo.GetBaseline().GetStartPoint();
            Vector end = renderInfo.GetBaseline().GetEndPoint();

            _chunks.Add(new TextChunk(text, start, end));
        }

        public void BeginTextBlock() { }

        public void EndTextBlock() { }

        public void RenderImage(ImageRenderInfo renderInfo) { }

        public string GetResultantText()
        {
            _chunks.Sort();
            StringBuilder rawTextBuilder = new StringBuilder();
            List<int> chunkBoundaries = new List<int>();

            int cumulativeLength = 0;
            foreach (TextChunk chunk in _chunks)
            {
                rawTextBuilder.Append(chunk.Text);
                cumulativeLength += chunk.Text.Length;
                chunkBoundaries.Add(cumulativeLength);
            }

            string rawText = rawTextBuilder.ToString();
            string normalizedText = RemoveDiacritics(rawText).ToLowerInvariant();

            int searchFrom = 0;
            int lastMatchIndex = -1;

            while (searchFrom < normalizedText.Length)
            {
                int index = normalizedText.IndexOf(_searchText, searchFrom);
                if (index < 0) break;

                lastMatchIndex = index;
                searchFrom = index + 1;
            }

            if (lastMatchIndex >= 0)
            {
                for (int i = 0; i < chunkBoundaries.Count; i++)
                {
                    if (lastMatchIndex < chunkBoundaries[i])
                    {
                        LastFoundPosition = _chunks[i].StartLocation;
                        break;
                    }
                }
            }

            return rawText;
        }

        private string RemoveDiacritics(string text)
        {
            var normalized = text.Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder();
            foreach (var c in normalized)
            {
                var uc = CharUnicodeInfo.GetUnicodeCategory(c);
                if (uc != UnicodeCategory.NonSpacingMark)
                    sb.Append(c);
            }
            return sb.ToString().Normalize(NormalizationForm.FormC);
        }

        private class TextChunk : IComparable<TextChunk>
        {
            public string Text { get; private set; }
            public Vector StartLocation { get; private set; }
            public Vector EndLocation { get; private set; }

            public TextChunk(string text, Vector start, Vector end)
            {
                this.Text = text;
                this.StartLocation = start;
                this.EndLocation = end;
            }

            public int CompareTo(TextChunk other)
            {
                int result = Compare(this.StartLocation, other.StartLocation);
                return result != 0 ? result : Compare(this.EndLocation, other.EndLocation);
            }

            private int Compare(Vector a, Vector b)
            {
                if (a[1] != b[1]) return -a[1].CompareTo(b[1]);
                return a[0].CompareTo(b[0]);
            }
        }
    }
    public class MatchedCharInfo
    {
        public TextRenderInfo RenderInfo { get; set; }
        public char Character { get; set; }

        public MatchedCharInfo(TextRenderInfo renderInfo, char character)
        {
            RenderInfo = renderInfo;
            Character = character;
        }
    }
    // Lớp hỗ trợ để lưu tọa độ
    public class Rectangle
    {
        public float Left { get; set; }
        public float Bottom { get; set; }
        public float Right { get; set; }
        public float Top { get; set; }
    }
}
