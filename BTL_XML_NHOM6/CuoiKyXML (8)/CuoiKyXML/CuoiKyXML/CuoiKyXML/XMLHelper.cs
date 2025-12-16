using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;

namespace CuoiKyXML
{
    public class XMLHelper
    {
        private static string dataFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
        private static string phongFile = Path.Combine(dataFolder, "Phong.xml");
        private static string khachFile = Path.Combine(dataFolder, "Khach.xml");

        static XMLHelper()
        {
            // Tạo thư mục Data nếu chưa tồn tại
            if (!Directory.Exists(dataFolder))
            {
                Directory.CreateDirectory(dataFolder);
            }

            // Tạo file XML nếu chưa tồn tại
            if (!File.Exists(phongFile))
            {
                CreatePhongFile();
            }

            if (!File.Exists(khachFile))
            {
                CreateKhachFile();
            }
        }

        private static void CreatePhongFile()
        {
            XDocument doc = new XDocument(
                new XElement("Phongs")
            );
            doc.Save(phongFile);
        }

        private static void CreateKhachFile()
        {
            XDocument doc = new XDocument(
                new XElement("Khachs")
            );
            doc.Save(khachFile);
        }

        // ========== PHÒNG ==========
        public static void SavePhong(string maPhong, Dictionary<string, string> data)
        {
            XDocument doc = XDocument.Load(phongFile);
            XElement phong = doc.Descendants("Phong")
                .FirstOrDefault(p => p.Element("MaPhong")?.Value == maPhong);

            if (phong == null)
            {
                phong = new XElement("Phong");
                doc.Root.Add(phong);
            }

            foreach (var item in data)
            {
                XElement element = phong.Element(item.Key);
                if (element == null)
                {
                    phong.Add(new XElement(item.Key, item.Value));
                }
                else
                {
                    element.Value = item.Value;
                }
            }

            doc.Save(phongFile);
        }

        public static Dictionary<string, string> GetPhong(string maPhong)
        {
            XDocument doc = XDocument.Load(phongFile);
            XElement phong = doc.Descendants("Phong")
                .FirstOrDefault(p => p.Element("MaPhong")?.Value == maPhong);

            if (phong == null)
                return null;

            Dictionary<string, string> result = new Dictionary<string, string>();
            foreach (XElement element in phong.Elements())
            {
                result[element.Name.LocalName] = element.Value;
            }

            return result;
        }

        public static void DeletePhong(string maPhong)
        {
            XDocument doc = XDocument.Load(phongFile);
            XElement phong = doc.Descendants("Phong")
                .FirstOrDefault(p => p.Element("MaPhong")?.Value == maPhong);

            if (phong != null)
            {
                phong.Remove();
                doc.Save(phongFile);
            }
        }

        public static List<Dictionary<string, string>> GetAllPhongs()
        {
            XDocument doc = XDocument.Load(phongFile);
            List<Dictionary<string, string>> result = new List<Dictionary<string, string>>();

            foreach (XElement phong in doc.Descendants("Phong"))
            {
                Dictionary<string, string> data = new Dictionary<string, string>();
                foreach (XElement element in phong.Elements())
                {
                    data[element.Name.LocalName] = element.Value;
                }
                result.Add(data);
            }

            return result;
        }

        // ========== KHÁCH TRỌ ==========
        public static void SaveKhach(Dictionary<string, string> data)
        {
            XDocument doc = XDocument.Load(khachFile);
            string cccd = data.ContainsKey("CCCD") ? data["CCCD"] : "";

            XElement khach = doc.Descendants("Khach")
                .FirstOrDefault(k => k.Element("CCCD")?.Value == cccd);

            if (khach == null)
            {
                khach = new XElement("Khach");
                doc.Root.Add(khach);
            }

            foreach (var item in data)
            {
                XElement element = khach.Element(item.Key);
                if (element == null)
                {
                    khach.Add(new XElement(item.Key, item.Value));
                }
                else
                {
                    element.Value = item.Value;
                }
            }

            doc.Save(khachFile);
        }

        public static Dictionary<string, string> GetKhach(string cccd)
        {
            XDocument doc = XDocument.Load(khachFile);
            XElement khach = doc.Descendants("Khach")
                .FirstOrDefault(k => k.Element("CCCD")?.Value == cccd);

            if (khach == null)
                return null;

            Dictionary<string, string> result = new Dictionary<string, string>();
            foreach (XElement element in khach.Elements())
            {
                result[element.Name.LocalName] = element.Value;
            }

            return result;
        }

        public static void DeleteKhach(string cccd)
        {
            XDocument doc = XDocument.Load(khachFile);
            XElement khach = doc.Descendants("Khach")
                .FirstOrDefault(k => k.Element("CCCD")?.Value == cccd);

            if (khach != null)
            {
                khach.Remove();
                doc.Save(khachFile);
            }
        }

        public static List<Dictionary<string, string>> GetAllKhachs()
        {
            XDocument doc = XDocument.Load(khachFile);
            List<Dictionary<string, string>> result = new List<Dictionary<string, string>>();

            foreach (XElement khach in doc.Descendants("Khach"))
            {
                Dictionary<string, string> data = new Dictionary<string, string>();
                foreach (XElement element in khach.Elements())
                {
                    data[element.Name.LocalName] = element.Value;
                }
                result.Add(data);
            }

            return result;
        }

        public static List<Dictionary<string, string>> SearchKhach(string searchTerm)
        {
            List<Dictionary<string, string>> allKhachs = GetAllKhachs();
            List<Dictionary<string, string>> result = new List<Dictionary<string, string>>();

            foreach (var khach in allKhachs)
            {
                bool match = false;
                foreach (var value in khach.Values)
                {
                    if (value != null && value.ToLower().Contains(searchTerm.ToLower()))
                    {
                        match = true;
                        break;
                    }
                }

                if (match)
                {
                    result.Add(khach);
                }
            }

            return result;
        }
    }
}

