using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Reflection;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Serialization;

namespace OneEuresysTemplate
{
    public static class Utilities
    {
        public static string GetEnumDescription(Enum source)
        {
            FieldInfo fi = source.GetType().GetField(source.ToString());
            DescriptionAttribute[] attributes = (DescriptionAttribute[])fi.GetCustomAttributes(
             typeof(DescriptionAttribute), false);
            if (attributes.Length > 0) return attributes[0].Description;
            else return source.ToString();
        }

        public static void DeleteFolder(string folderPath)
        {
            string[] fileList = Directory.GetFiles(folderPath);
            foreach (string p in fileList) File.Delete(p);
            string[] folderList = Directory.GetDirectories(folderPath);
            foreach (string p in folderList) DeleteFolder(p);

            Directory.Delete(folderPath);
        }





        public static T XmlDeserialize<T>(string s)
        {
            XmlDocument xdoc = new XmlDocument();

            try
            {
                xdoc.LoadXml(s);
                XmlNodeReader reader = new XmlNodeReader(xdoc.DocumentElement);
                XmlSerializer ser = new XmlSerializer(typeof(T));
                object obj = ser.Deserialize(reader);
                return (T)obj;
            }
            catch
            {
                return default(T);
            }
        }

        public static void XmlSerialize(string fileName, object obj)
        {
            using (StreamWriter writetext = new StreamWriter(fileName))
            {
                XmlSerializer ser = new XmlSerializer(obj.GetType());
                StringBuilder sb = new StringBuilder();
                StringWriter writer = new StringWriter(sb);
                ser.Serialize(writer, obj);

                writetext.WriteLine(sb.ToString());
            }
            return;
        }

        public static void JsonSerialize(string fileName, object obj)
        {
            using (StreamWriter sw = new StreamWriter(fileName))
            {
                string jsonData = JsonConvert.SerializeObject(obj, Newtonsoft.Json.Formatting.Indented);
                sw.WriteLine(jsonData);
                sw.Close();
            }
            return;
        }

        public static T JsonDeserialize<T>(string s)
        {
            object obj;

            try
            {
                using (StreamReader sr = new StreamReader(s))
                {
                    string jsonString = sr.ReadToEnd();
                    obj = JsonConvert.DeserializeObject<T>(jsonString);
                    sr.Close();
                }
                return (T)obj;

            }
            catch
            {
                return default(T);
            }
        }


        public static List<string> GetMacAddress()
        {
            var macs = from nic in NetworkInterface.GetAllNetworkInterfaces()
                       where nic.NetworkInterfaceType == NetworkInterfaceType.Ethernet
                       select nic.GetPhysicalAddress().ToString();
            return macs.ToList();
        }

        public static bool CheckMacAddress()
        {
            List<string> macs = GetMacAddress();
            string[] veriMacs = new string[] { "80EE73F04151", "F02F749F2DB6" };
            for (int i = 0; i < veriMacs.Length; i++)
            {
                if (macs.Contains(veriMacs[i]))
                {
                    return true;
                }
            }
            return false;
        }
        public static void BinarySerialize(string fileName, object obj)
        {
            using (Stream output = File.Create(fileName))
            {
                BinaryFormatter bf = new BinaryFormatter();
                bf.Serialize(output, obj);
                output.Close();
            }
        }
        public static T BinaryDeserialize<T>(string fileName)
        {
            object obj;
            try
            {
                using (Stream input = File.OpenRead(fileName))
                {
                    BinaryFormatter bf = new BinaryFormatter();
                    obj = bf.Deserialize(input);
                    input.Close();
                }
                return (T)obj;

            }
            catch
            {
                return default(T);
            }

        }
    }
}
