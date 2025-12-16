using System;
using System.Data;
using System.Security;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace CuoiKyXML
{
    public static class ExportHelper
    {
        public static bool ExportDataTableToXml(DataTable dt, string defaultFileName = "data.xml")
        {
            if (dt == null) return false;

            using (SaveFileDialog dlg = new SaveFileDialog())
            {
                dlg.Filter = "XML files (*.xml)|*.xml|All files (*.*)|*.*";
                dlg.FileName = defaultFileName;
                if (dlg.ShowDialog() != DialogResult.OK) return false;

                try
                {
                    dt.WriteXml(dlg.FileName, XmlWriteMode.WriteSchema);
                    return true;
                }
                catch (Exception)
                {
                    throw;
                }
            }
        }

        public static bool ExportDataTableToCsv(DataTable dt, string defaultFileName = "data.csv")
        {
            if (dt == null) return false;

            using (SaveFileDialog dlg = new SaveFileDialog())
            {
                dlg.Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*";
                dlg.FileName = defaultFileName;
                if (dlg.ShowDialog() != DialogResult.OK) return false;

                try
                {
                    // Write UTF8 with BOM so Excel recognizes encoding
                    using (var sw = new StreamWriter(dlg.FileName, false, new UTF8Encoding(true)))
                    {
                        // header
                        for (int i = 0; i < dt.Columns.Count; i++)
                        {
                            if (i > 0) sw.Write(',');
                            sw.Write(EscapeCsv(dt.Columns[i].ColumnName));
                        }
                        sw.WriteLine();

                        // rows
                        foreach (DataRow row in dt.Rows)
                        {
                            for (int i = 0; i < dt.Columns.Count; i++)
                            {
                                if (i > 0) sw.Write(',');
                                var val = row[i] == DBNull.Value ? "" : row[i].ToString();
                                sw.Write(EscapeCsv(val));
                            }
                            sw.WriteLine();
                        }
                    }
                    return true;
                }
                catch (Exception)
                {
                    throw;
                }
            }
        }

        private static string EscapeCsv(string s)
        {
            if (s == null) return "";
            bool mustQuote = s.Contains(",") || s.Contains("\n") || s.Contains("\r") || s.Contains("\"");
            string outStr = s.Replace("\"", "\"\"");
            if (mustQuote) outStr = "\"" + outStr + "\"";
            return outStr;
        }

        public static bool ExportDataTableToExcelXml(DataTable dt, string defaultFileName = "data.xml")
        {
            if (dt == null) return false;

            using (SaveFileDialog dlg = new SaveFileDialog())
            {
                dlg.Filter = "Excel XML files (*.xml)|*.xml|All files (*.*)|*.*";
                dlg.FileName = defaultFileName;
                if (dlg.ShowDialog() != DialogResult.OK) return false;

                try
                {
                    // Build Excel 2003 XML (SpreadsheetML)
                    using (var sw = new StreamWriter(dlg.FileName, false, new UTF8Encoding(true)))
                    {
                        sw.WriteLine("<?xml version=\"1.0\"?>");
                        sw.WriteLine("<Workbook xmlns=\"urn:schemas-microsoft-com:office:spreadsheet\" xmlns:o=\"urn:schemas-microsoft-com:office:office\" xmlns:x=\"urn:schemas-microsoft-com:office:excel\" xmlns:ss=\"urn:schemas-microsoft-com:office:spreadsheet\">\r\n");
                        sw.WriteLine("  <Worksheet ss:Name=\"Sheet1\">\r\n    <Table>");

                        // header
                        sw.Write("      <Row>");
                        foreach (DataColumn col in dt.Columns)
                        {
                            sw.Write("<Cell><Data ss:Type=\"String\">{0}</Data></Cell>", SecurityElement.Escape(col.ColumnName));
                        }
                        sw.WriteLine("</Row>");

                        // rows
                        foreach (DataRow row in dt.Rows)
                        {
                            sw.Write("      <Row>");
                            foreach (DataColumn col in dt.Columns)
                            {
                                var val = row[col] == DBNull.Value ? string.Empty : row[col].ToString();
                                sw.Write("<Cell><Data ss:Type=\"String\">{0}</Data></Cell>", SecurityElement.Escape(val));
                            }
                            sw.WriteLine("</Row>");
                        }

                        sw.WriteLine("    </Table>");
                        sw.WriteLine("  </Worksheet>");
                        sw.WriteLine("</Workbook>");
                    }
                    return true;
                }
                catch (Exception)
                {
                    throw;
                }
            }
        }
    }
}
