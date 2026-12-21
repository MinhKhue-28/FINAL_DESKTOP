using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Xml.Linq;

namespace FINAL_DESKTOP.Modules.HocVien.BLL
{
    // Đọc và ghi file Excel (.xlsx) hoặc CSV mà không cần cài thêm thư viện
    // File .xlsx thật ra là 1 file nén chứa các file XML, nên ở đây mở bằng ZipArchive rồi đọc/ghi XML
    // Phần bên dưới là code kỹ thuật, khi demo chỉ cần nhớ 2 hàm DocBang và GhiBang
    internal static class ExcelHocVienHelper
    {
        // Tên namespace XML chuẩn của Excel, cần để tìm đúng thẻ sheet, row, c...
        private static readonly XNamespace NsMain = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";
        private static readonly XNamespace NsRel = "http://schemas.openxmlformats.org/officeDocument/2006/relationships";

        // Đọc file thành danh sách dòng, mỗi dòng là mảng chữ. Đuôi .csv thì đọc CSV, còn lại đọc xlsx
        internal static List<string[]> DocBang(string duongDan)
        {
            string ext = Path.GetExtension(duongDan)?.ToLowerInvariant() ?? "";
            if (ext == ".csv")
                return DocCsv(duongDan);
            return DocXlsx(duongDan);
        }

        // Ghi tiêu đề và các dòng ra file. Đuôi .csv thì ghi CSV, còn lại ghi xlsx
        internal static void GhiBang(string duongDan, string tenSheet, IReadOnlyList<string> cotTieuDe, IReadOnlyList<string[]> cacDong)
        {
            string ext = Path.GetExtension(duongDan)?.ToLowerInvariant() ?? "";
            if (ext == ".csv")
            {
                GhiCsv(duongDan, cotTieuDe, cacDong);
                return;
            }
            GhiXlsx(duongDan, tenSheet, cotTieuDe, cacDong);
        }

        // ---------------- CSV ----------------
        // Đọc CSV, bỏ qua dòng trống
        private static List<string[]> DocCsv(string duongDan)
        {
            List<string[]> ketQua = new List<string[]>();
            string[] lines = File.ReadAllLines(duongDan, Encoding.UTF8);
            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;
                ketQua.Add(PhanTachDongCsv(line).ToArray());
            }
            return ketQua;
        }

        // Tách 1 dòng CSV theo dấu phẩy, nhưng dấu phẩy nằm trong ngoặc kép thì không tách
        private static List<string> PhanTachDongCsv(string line)
        {
            List<string> cols = new List<string>();
            StringBuilder sb = new StringBuilder();
            bool inQuotes = false;

            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];
                if (inQuotes)
                {
                    if (c == '"' && i + 1 < line.Length && line[i + 1] == '"')
                    {
                        sb.Append('"');
                        i++;
                    }
                    else if (c == '"')
                    {
                        inQuotes = false;
                    }
                    else
                    {
                        sb.Append(c);
                    }
                }
                else
                {
                    if (c == '"')
                    {
                        inQuotes = true;
                    }
                    else if (c == ',')
                    {
                        cols.Add(sb.ToString());
                        sb.Clear();
                    }
                    else
                    {
                        sb.Append(c);
                    }
                }
            }

            cols.Add(sb.ToString());
            return cols;
        }

        // Ghi CSV dạng UTF-8 có BOM để mở bằng Excel không bị lỗi font tiếng Việt
        private static void GhiCsv(string duongDan, IReadOnlyList<string> cotTieuDe, IReadOnlyList<string[]> cacDong)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(string.Join(",", cotTieuDe.Select(EscapeCsv)));
            foreach (string[] dong in cacDong)
                sb.AppendLine(string.Join(",", dong.Select(EscapeCsv)));

            File.WriteAllText(duongDan, sb.ToString(), new UTF8Encoding(true));
        }

        // Ô có dấu phẩy, ngoặc kép hoặc xuống dòng thì bọc trong ngoặc kép
        private static string EscapeCsv(string giaTri)
        {
            string s = giaTri ?? "";
            if (s.Contains(",") || s.Contains("\"") || s.Contains("\n") || s.Contains("\r"))
                return "\"" + s.Replace("\"", "\"\"") + "\"";
            return s;
        }

        // ---------------- Đọc XLSX ----------------
        // Đọc sheet đầu tiên của file xlsx thành danh sách dòng, bỏ dòng trống
        private static List<string[]> DocXlsx(string duongDan)
        {
            using (FileStream fs = new FileStream(duongDan, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            using (ZipArchive zip = new ZipArchive(fs, ZipArchiveMode.Read))
            {
                List<string> sharedStrings = DocSharedStrings(zip);
                string sheetEntryPath = TimDuongDanSheetDauTien(zip);
                ZipArchiveEntry sheetEntry = zip.GetEntry(sheetEntryPath);
                if (sheetEntry == null)
                    throw new InvalidDataException("Không tìm thấy dữ liệu trang tính trong tệp Excel.");

                XDocument doc;
                using (Stream s = sheetEntry.Open())
                    doc = XDocument.Load(s);

                List<string[]> ketQua = new List<string[]>();
                IEnumerable<XElement> rows = doc.Descendants(NsMain + "sheetData").Elements(NsMain + "row");

                foreach (XElement row in rows)
                {
                    Dictionary<int, string> giaTriTheoCot = new Dictionary<int, string>();
                    int maxCol = -1;

                    foreach (XElement cell in row.Elements(NsMain + "c"))
                    {
                        string cellRef = cell.Attribute("r")?.Value;
                        int colIndex = string.IsNullOrEmpty(cellRef) ? maxCol + 1 : TachChiSoCot(cellRef);
                        if (colIndex > maxCol)
                            maxCol = colIndex;

                        giaTriTheoCot[colIndex] = DocGiaTriO(cell, sharedStrings);
                    }

                    if (maxCol < 0)
                        continue;

                    string[] mangDong = new string[maxCol + 1];
                    bool coDuLieu = false;
                    for (int i = 0; i <= maxCol; i++)
                    {
                        giaTriTheoCot.TryGetValue(i, out string val);
                        mangDong[i] = val ?? "";
                        if (!string.IsNullOrWhiteSpace(mangDong[i]))
                            coDuLieu = true;
                    }

                    if (coDuLieu)
                        ketQua.Add(mangDong);
                }

                return ketQua;
            }
        }

        // Excel lưu chữ chung 1 chỗ (sharedStrings.xml), ô chỉ ghi số thứ tự, nên đọc bảng chữ này trước
        private static List<string> DocSharedStrings(ZipArchive zip)
        {
            List<string> list = new List<string>();
            ZipArchiveEntry entry = zip.GetEntry("xl/sharedStrings.xml");
            if (entry == null)
                return list;

            XDocument doc;
            using (Stream s = entry.Open())
                doc = XDocument.Load(s);

            foreach (XElement si in doc.Root.Elements(NsMain + "si"))
            {
                string text = string.Concat(si.Descendants(NsMain + "t").Select(t => t.Value));
                list.Add(text);
            }
            return list;
        }

        // Tìm file XML của sheet đầu tiên trong file nén, không tìm được thì dùng mặc định sheet1.xml
        private static string TimDuongDanSheetDauTien(ZipArchive zip)
        {
            ZipArchiveEntry wbEntry = zip.GetEntry("xl/workbook.xml");
            ZipArchiveEntry relEntry = zip.GetEntry("xl/_rels/workbook.xml.rels");
            if (wbEntry != null && relEntry != null)
            {
                XDocument wbDoc;
                using (Stream s = wbEntry.Open())
                    wbDoc = XDocument.Load(s);

                XElement firstSheet = wbDoc.Descendants(NsMain + "sheet").FirstOrDefault();
                string rId = firstSheet?.Attribute(NsRel + "id")?.Value;
                if (!string.IsNullOrEmpty(rId))
                {
                    XDocument relDoc;
                    using (Stream s = relEntry.Open())
                        relDoc = XDocument.Load(s);

                    XElement rel = relDoc.Root.Elements().FirstOrDefault(e => e.Attribute("Id")?.Value == rId);
                    string target = rel?.Attribute("Target")?.Value;
                    if (!string.IsNullOrEmpty(target))
                    {
                        target = target.TrimStart('/');
                        if (!target.StartsWith("xl/", StringComparison.OrdinalIgnoreCase))
                            target = "xl/" + target;
                        return target;
                    }
                }
            }
            return "xl/worksheets/sheet1.xml";
        }

        // Đổi tên ô kiểu "C5" ra số thứ tự cột (A = 0, B = 1, C = 2...)
        private static int TachChiSoCot(string cellRef)
        {
            int col = 0;
            foreach (char ch in cellRef)
            {
                if (char.IsLetter(ch))
                    col = col * 26 + (char.ToUpperInvariant(ch) - 'A' + 1);
                else
                    break;
            }
            return Math.Max(0, col - 1);
        }

        // Đọc giá trị 1 ô: chữ gõ thẳng, chữ trong bảng chung, hoặc số
        private static string DocGiaTriO(XElement cell, List<string> sharedStrings)
        {
            string type = cell.Attribute("t")?.Value ?? "";
            if (type == "inlineStr")
                return string.Concat(cell.Descendants(NsMain + "t").Select(t => t.Value));

            string raw = cell.Element(NsMain + "v")?.Value ?? "";
            if (type == "s")
            {
                if (int.TryParse(raw, out int idx) && idx >= 0 && idx < sharedStrings.Count)
                    return sharedStrings[idx];
                return "";
            }
            return raw;
        }

        // ---------------- Ghi XLSX ----------------
        // Tạo file xlsx mới: ghi đủ các file XML bắt buộc vào 1 file nén. File cũ trùng tên thì xóa trước
        private static void GhiXlsx(string duongDan, string tenSheet, IReadOnlyList<string> cotTieuDe, IReadOnlyList<string[]> cacDong)
        {
            if (File.Exists(duongDan))
                File.Delete(duongDan);

            using (FileStream fs = new FileStream(duongDan, FileMode.Create, FileAccess.ReadWrite))
            using (ZipArchive zip = new ZipArchive(fs, ZipArchiveMode.Create))
            {
                GhiEntry(zip, "[Content_Types].xml", TaoContentTypesXml());
                GhiEntry(zip, "_rels/.rels", TaoRootRelsXml());
                GhiEntry(zip, "xl/workbook.xml", TaoWorkbookXml(tenSheet));
                GhiEntry(zip, "xl/_rels/workbook.xml.rels", TaoWorkbookRelsXml());
                GhiEntry(zip, "xl/styles.xml", TaoStylesXml());
                GhiEntry(zip, "xl/worksheets/sheet1.xml", TaoSheetXml(cotTieuDe, cacDong));
            }
        }

        // Ghi 1 file XML vào trong file nén
        private static void GhiEntry(ZipArchive zip, string path, string content)
        {
            ZipArchiveEntry entry = zip.CreateEntry(path);
            using (StreamWriter writer = new StreamWriter(entry.Open(), new UTF8Encoding(false)))
                writer.Write(content);
        }

        // Các hàm Tao...Xml bên dưới tạo nội dung từng file XML bắt buộc của 1 file Excel
        private static string TaoContentTypesXml()
        {
            return "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>" +
                   "<Types xmlns=\"http://schemas.openxmlformats.org/package/2006/content-types\">" +
                   "<Default Extension=\"rels\" ContentType=\"application/vnd.openxmlformats-package.relationships+xml\"/>" +
                   "<Default Extension=\"xml\" ContentType=\"application/xml\"/>" +
                   "<Override PartName=\"/xl/workbook.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml\"/>" +
                   "<Override PartName=\"/xl/worksheets/sheet1.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml\"/>" +
                   "<Override PartName=\"/xl/styles.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.styles+xml\"/>" +
                   "</Types>";
        }

        private static string TaoRootRelsXml()
        {
            return "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>" +
                   "<Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\">" +
                   "<Relationship Id=\"rId1\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument\" Target=\"xl/workbook.xml\"/>" +
                   "</Relationships>";
        }

        private static string TaoWorkbookXml(string tenSheet)
        {
            string safeName = SecurityEscape(string.IsNullOrWhiteSpace(tenSheet) ? "HocVien" : tenSheet);
            return "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>" +
                   "<workbook xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\" xmlns:r=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships\">" +
                   "<sheets><sheet name=\"" + safeName + "\" sheetId=\"1\" r:id=\"rId1\"/></sheets>" +
                   "</workbook>";
        }

        private static string TaoWorkbookRelsXml()
        {
            return "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>" +
                   "<Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\">" +
                   "<Relationship Id=\"rId1\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet\" Target=\"worksheets/sheet1.xml\"/>" +
                   "<Relationship Id=\"rId2\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/styles\" Target=\"styles.xml\"/>" +
                   "</Relationships>";
        }

        // Kiểu ô: mọi ô để dạng chữ (để SĐT không mất số 0 đầu), có viền; dòng tiêu đề chữ đậm trắng trên nền màu
        private static string TaoStylesXml()
        {
            return "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>" +
                   "<styleSheet xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\">" +
                   "<fonts count=\"2\">" +
                   "<font><sz val=\"11\"/><name val=\"Segoe UI\"/></font>" +
                   "<font><b/><sz val=\"11\"/><color rgb=\"FFFFFFFF\"/><name val=\"Segoe UI\"/></font>" +
                   "</fonts>" +
                   "<fills count=\"3\">" +
                   "<fill><patternFill patternType=\"none\"/></fill>" +
                   "<fill><patternFill patternType=\"gray125\"/></fill>" +
                   "<fill><patternFill patternType=\"solid\"><fgColor rgb=\"FF213E73\"/></patternFill></fill>" +
                   "</fills>" +
                   "<borders count=\"2\">" +
                   "<border><left/><right/><top/><bottom/><diagonal/></border>" +
                   "<border><left style=\"thin\"><color rgb=\"FFD4DEEF\"/></left><right style=\"thin\"><color rgb=\"FFD4DEEF\"/></right><top style=\"thin\"><color rgb=\"FFD4DEEF\"/></top><bottom style=\"thin\"><color rgb=\"FFD4DEEF\"/></bottom><diagonal/></border>" +
                   "</borders>" +
                   "<cellStyleXfs count=\"1\"><xf numFmtId=\"0\" fontId=\"0\" fillId=\"0\" borderId=\"0\"/></cellStyleXfs>" +
                   "<cellXfs count=\"2\">" +
                   "<xf numFmtId=\"49\" fontId=\"0\" fillId=\"0\" borderId=\"1\" xfId=\"0\" applyNumberFormat=\"1\" applyBorder=\"1\"/>" +
                   "<xf numFmtId=\"49\" fontId=\"1\" fillId=\"2\" borderId=\"1\" xfId=\"0\" applyFont=\"1\" applyFill=\"1\" applyBorder=\"1\"/>" +
                   "</cellXfs>" +
                   "</styleSheet>";
        }

        // Nội dung sheet: dòng 1 là tiêu đề, các dòng sau là dữ liệu
        private static string TaoSheetXml(IReadOnlyList<string> cotTieuDe, IReadOnlyList<string[]> cacDong)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>");
            sb.Append("<worksheet xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\">");
            sb.Append("<cols>");
            for (int c = 0; c < cotTieuDe.Count; c++)
            {
                int width = Math.Max(14, Math.Min(34, (cotTieuDe[c]?.Length ?? 10) + 8));
                sb.AppendFormat(CultureInfo.InvariantCulture, "<col min=\"{0}\" max=\"{0}\" width=\"{1}\" customWidth=\"1\"/>", c + 1, width);
            }
            sb.Append("</cols>");
            sb.Append("<sheetData>");

            sb.Append("<row r=\"1\">");
            for (int c = 0; c < cotTieuDe.Count; c++)
                GhiOChuoi(sb, c, 1, cotTieuDe[c], 1);
            sb.Append("</row>");

            for (int r = 0; r < cacDong.Count; r++)
            {
                int rowNum = r + 2;
                sb.AppendFormat(CultureInfo.InvariantCulture, "<row r=\"{0}\">", rowNum);
                string[] dong = cacDong[r];
                for (int c = 0; c < cotTieuDe.Count; c++)
                {
                    string val = c < dong.Length ? dong[c] : "";
                    GhiOChuoi(sb, c, rowNum, val, 0);
                }
                sb.Append("</row>");
            }

            sb.Append("</sheetData></worksheet>");
            return sb.ToString();
        }

        // Ghi 1 ô chữ vào sheet
        private static void GhiOChuoi(StringBuilder sb, int colIdx, int rowNum, string giaTri, int styleId)
        {
            string colName = TenCotExcel(colIdx);
            string escaped = SecurityEscape(giaTri ?? "");
            sb.AppendFormat(
                CultureInfo.InvariantCulture,
                "<c r=\"{0}{1}\" t=\"inlineStr\" s=\"{2}\"><is><t xml:space=\"preserve\">{3}</t></is></c>",
                colName,
                rowNum,
                styleId,
                escaped);
        }

        // Đổi số thứ tự cột ra tên cột Excel (0 = A, 25 = Z, 26 = AA)
        private static string TenCotExcel(int colIdx)
        {
            int n = colIdx + 1;
            string name = "";
            while (n > 0)
            {
                int rem = (n - 1) % 26;
                name = (char)('A' + rem) + name;
                n = (n - 1) / 26;
            }
            return name;
        }

        // Đổi các ký tự đặc biệt (<, >, &...) để XML không bị hỏng
        private static string SecurityEscape(string value)
        {
            return value
                .Replace("&", "&amp;")
                .Replace("<", "&lt;")
                .Replace(">", "&gt;")
                .Replace("\"", "&quot;")
                .Replace("'", "&apos;");
        }
    }
}
