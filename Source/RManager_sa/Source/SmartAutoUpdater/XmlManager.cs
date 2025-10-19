using System;
using System.Xml.Serialization;
using System.IO;

using System.Text;
using System.Xml;

namespace SmartAutoUpdater
{
    public static class XmlManager
    {        
        public static void XMLSerialize(String filename, object obj, Type objType)
        {
            XmlSerializer serializer = null;
            FileStream stream = null;

            try
            {
                serializer = new XmlSerializer(objType);
                stream = new FileStream(filename, FileMode.Create, FileAccess.Write);
                serializer.Serialize(stream, obj);
            }

            finally
            {
                if (stream != null)
                    stream.Close();
            }
        }

        public static string XMLSerialize(object obj, Type objType)
        {
            StreamWriter writer = null;
            XmlSerializer serializer;
            string xml;
            try
            {
                serializer = new XmlSerializer(objType);
                MemoryStream ms = new MemoryStream();
                writer = new StreamWriter(ms);
                serializer.Serialize(writer, obj);

                xml = new UTF8Encoding(true, false).GetString(ms.GetBuffer());
                char[] invalidSerializedChars = { '\0' };
                int validSerializeTextLength = xml.IndexOfAny(invalidSerializedChars);
                if (0 < validSerializeTextLength)
                {
                    xml = xml.Substring(0, validSerializeTextLength);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (writer != null) writer.Close();
            }
            return xml;
        }

        public static object XMLDeserialize(String filename, Type objType)
        {
            XmlSerializer serializer = null;
            FileStream stream = null;
            object obj;

            try
            {
                serializer = new XmlSerializer(objType);
                stream = new FileStream(filename, FileMode.Open);
                obj = serializer.Deserialize(stream);
            }
            catch { obj = null; }
            finally
            {
                if (stream != null)
                    stream.Close();
            }
            return obj;
        }

        public static object XMLDeserialize(Stream stream, Type objType)
        {
            XmlSerializer serializer = null;
            //FileStream stream = null;
            object obj;

            try
            {
                serializer = new XmlSerializer(objType);
                //stream = new FileStream(filename, FileMode.Open);
                obj = serializer.Deserialize(stream);
            }
            catch { obj = null; }
            finally
            {
                if (stream != null)
                    stream.Close();
            }
            return obj;
        }
    }
}
