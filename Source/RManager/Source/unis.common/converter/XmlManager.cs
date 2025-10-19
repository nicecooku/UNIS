using System;
using System.Xml.Serialization;
using System.IO;
using unis.datamodel;
using System.Text;
using System.Xml;

namespace unis.common.converter
{
    public static class XmlManager
    {
        private static LogManager log = new LogManager(LogType.Manager);

        #region Remote Manager Config

        /*
        public static void Serialize_SystemConfig(SystemConfig data)
        {
            XmlSerializer xs = null;
            TextWriter writer = null;

            string filename = string.Format(@"{0}\config\RemoteConfig.xml", Global.StartupPath);
            if (!Directory.Exists(string.Format(@"{0}\config", Global.StartupPath)))
                Directory.CreateDirectory(string.Format(@"{0}\config", Global.StartupPath));

            xs = new XmlSerializer(typeof(SystemConfig));

            try
            {
                writer = new StreamWriter(filename);
                xs.Serialize(writer, data);
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                if (writer != null)
                    writer.Close();
            }
        }

        public static SystemConfig Deserialize_SystemConfig()
        {
            FileStream fs = null;
            TextReader reader = null;

            try
            {
                string filename = string.Format(@"{0}\config\RemoteConfig.xml", Global.StartupPath);
                XmlSerializer serializer = new XmlSerializer(typeof(SystemConfig));

                fs = new FileStream(filename, FileMode.OpenOrCreate);
                reader = new StreamReader(fs);

                SystemConfig i;

                i = (SystemConfig)serializer.Deserialize(reader);

                return i;
            }
            catch (Exception)
            {
                return null;
            }
            finally
            {
                if (reader != null)
                    reader.Close();
                if (fs != null)
                    fs.Close();

            }
        }
         * */
        #endregion

        /*
        Binary Serialization
        Binary Serialization은 출력 스트림에 데이터를 기록하는 메커니즘으로 이 출력 스트림은 객체를 자동으로 재구성하는데 사용할 수 있다. binary라는 용어가 저장매체에 저장되어 있는 객체와 동일한 복사본을 생성하는데 필요한 필수적인 정보라는 뜻을 가지고 있다. binary serialization과 XML serialization간의 주목할만한 차이는 binary serialization이 인스턴스의 identity(instance identity)를 가지고 있는 반면에 XML serialization은 그렇지 않다는 점이다. 다시 말하자면, binary serialization은 객체의 모든 상태값을 저장하고 있는 반면, XML serialization은 객체가 가지고 있는 데이터의 일부분만을 저장하고 있다는 것이다. binary serialization은 동일한 객체를 여러 곳에서 참조하는 그래프(graphs-object graphs; 역자주: object graphs의 정확한 의미를 모르겠다. 다만, 여기서는 순환참조와 같이 복잡한 참조 관계를 의미한다고 보면 이해하는데 큰 무리가 없을 것 같다)를 다룰 수 있다; XML serialization은 각 참조를 어떤 유니크한 객체에 대한 참조로 바꾼다.(?? XML serialization will turn each reference into a reference to a unique object). 
        관리되는 환경(managed environment)에서의 Binary Serialization의 주요한 장점은 객체를 직렬화한 그대로 역직렬화할 수 있다는 점이다(객체가 원래 가지고 있던 값들을 그대로 복원할 수 있다). 더구나, 속도가 빠른만큼 더 나은 성능을 보일 뿐만 아니라 복합적인 객체를 지원하고, 읽기전용(readonly) 속성과 순환참조(circular references)도 지원하는 등 더 강력하다. 하지만, 다른 플랫폼으로 이식하는 것이 쉽지 않다는 단점이 있다.
        다음 코드는 Binary Serialization의 예이다.
        */


        //         public void BinarySerialize(string filename, Employee emp)
        //         {
        //             FileStream fileStreamObject;
        // 
        //             try
        //             {
        // 
        //                 fileStreamObject = new FileStream(filename, FileMode.Create);
        //                 BinaryFormatter binaryFormatter = new BinaryFormatter();
        //                 binaryFormatter.Serialize(fileStreamObject, emp);
        //             }
        // 
        //             finally
        //             {
        //                 fileStreamObject.Close();
        //             }
        //         } 
        // 
        // 
        //         public static object BinaryDeserialize(string filename)
        //         {
        //             FileStream fileStreamObject;
        // 
        //             try
        //             {
        //                 fileStreamObject = new FileStream(filename, FileMode.Open);
        //                 BinaryFormatter binaryFormatter = new BinaryFormatter();
        //                 return (binaryFormatter.Deserialize(fileStreamObject));
        //             }
        // 
        //             finally
        //             {
        //                 fileStreamObject.Close();
        //             }
        //         } 


        /*
        SOAP Serialization
        SOAP 프로토콜은 서로 다른(heterogeneous) 아키텍쳐를 가지는 어플리케이션 간의 통신에 이상적이다. .NET에서 SOAP Serialization을 이용하려면 어플리케이션이 System.Runtime.Serialization.Formatters.Soap을 참조해야 한다. SOAP Serializaion의 기본적인 장점은 
        이식성이다. SoapFormatter는 객체를 직렬화해서 SOAP 메시지로 바꾸거나, SOAP 메시지로를 파싱해서 직렬화된 객체를 추출해낸다.
        다음은 SOAP Serialization의 예제이다.
        */


        //         public void SOAPSerialize(string filename, Employee employeeObject)
        //         {
        //             FileStream fileStreamObject = new FileStream(filename, FileMode.Create);
        //             SoapFormatter soapFormatter = new SoapFormatter();
        //             soapFormatter.Serialize(fileStreamObject, employeeObject);
        //             fileStreamObject.Close();
        //         } 
        // 
        // 
        //         public void SOAPSerialize(string filename, Employee employeeObject)
        //         {
        //             FileStream fileStreamObject = new FileStream(filename, FileMode.Create);
        //             SoapFormatter soapFormatter = new SoapFormatter();
        //             soapFormatter.Serialize(fileStreamObject, employeeObject);
        //             fileStreamObject.Close();
        //         } 


        /*
        XML Serialization
        MSDN에 따르면, "XML serialization은 어떤 오브젝트의 공용 필드와 속성 또는 메서드의 매개변수와 반환값을 명시적인 XML 스키마 정의 언어 문서(XSD; XML Schema definition language)에 맞는 XML 스트림으로 변환(직렬화)한다. XML serialization의 결과로 전송이나 저장을 위해 순차적인 포맷(여기서는 XML)으로 변환된, 공용 속성과 필드들을 가진 강력한 형식의 클래스(strongly typed classes)가 만들어진다. XML은 개방형 표준이기 때문에, 그 XML 스트림은 어떤 플랫폼이 어떤 프로그램에서도 처리될 수 있다."라고 되어 있다.
        .NET에서 XML Serialization을 구현하는 것은 아주 쉽다. serializatin과 de-serialization을 위해 필요한 기본 클래스는 XmlSerializer이다. Web 서비스는 통신에 SOAP 프로토콜을 사용하는데, 이 XmlSerializer 클래스를 이용하여 반환형과 매개변수를 모두 직렬화한다. XML Serialization은 Binary Serialization과 비교하면 상당히 느리다.
        */


        //         [XmlAttribute("empName")] //클래스의 멤버에 대해 개별적으로 XmlAttribute 특징을 적용할 수 있다.
        //         public string EmpName
        //         {
        //             get
        //             {
        //                 return empName;
        //             }
        // 
        //             set
        //             {
        //                 empName = value;
        //             }
        //         }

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
            catch (Exception e) { log.Error(Common.ExtractExceptionMsg(e)); }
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
                log.Error(Common.ExtractExceptionMsg(ex));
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
                stream = new FileStream(filename, FileMode.Open, FileAccess.Read);
                obj = serializer.Deserialize(stream);
            }
            catch (Exception e)
            {
                log.Error(Common.ExtractExceptionMsg(e));
                obj = null;
            }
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
            catch (Exception e)
            {
                log.Error(Common.ExtractExceptionMsg(e));
                obj = null;
            }
            finally
            {
                if (stream != null)
                    stream.Close();
            }
            return obj;
        }









































































        //public static string XmlSerialize(object obj, Type objType)
        //{
        //    StreamWriter writer = null;
        //    XmlSerializer serializer;
        //    string xml;
        //    try
        //    {
        //        serializer = new XmlSerializer(objType);
        //        MemoryStream ms = new MemoryStream();
        //        writer = new StreamWriter(ms);
        //        serializer.Serialize(writer, obj);

        //        xml = new UTF8Encoding(true, false).GetString(ms.GetBuffer());
        //        char[] invalidSerializedChars = { '\0' };
        //        int validSerializeTextLength = xml.IndexOfAny(invalidSerializedChars);
        //        if (0 < validSerializeTextLength)
        //        {
        //            xml = xml.Substring(0, validSerializeTextLength);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //    finally
        //    {
        //        if (writer != null) writer.Close();
        //    }
        //    return xml;
        //}

        //public static object XmlDeserialize(string xmlString, Type baseType)
        //{
        //    object objs = null;
        //    XmlReader reader = null;
        //    try
        //    {
        //        XmlSerializer ser = new XmlSerializer(baseType);
        //        reader = new XmlTextReader(new StringReader(xmlString));
        //        if (ser.CanDeserialize(reader))
        //        {
        //            objs = ser.Deserialize(reader);
        //        }
        //        else
        //        {
        //            objs = SoapDeserialize(xmlString, baseType);
        //        }
        //    }
        //    catch (Exception e)
        //    {
        //        throw e;
        //    }
        //    finally
        //    {
        //        if (reader != null)
        //        {
        //            reader.Close();
        //        }
        //    }
        //    return objs;
        //}

        //private static Object SoapDeserialize(string resultStr, Type type)
        //{
        //    MemoryStream ms = null;
        //    object result = null;
        //    try
        //    {
        //        byte[] bytes = System.Text.Encoding.UTF8.GetBytes(resultStr);
        //        ms = new MemoryStream(bytes);
        //        SoapEnvelope env = null;
        //        ISoapFormatter formatter = new SoapPlainFormatter();
        //        env = formatter.Deserialize(ms);
        //        if (env.Fault != null)
        //        {
        //            SoapException soapException = env.Fault as SoapException;
        //            string msg = string.Format("code : " + soapException.Code.Name + Environment.NewLine + "message : " + env.Fault.Message + " , " + soapException.Detail.InnerText).Replace("\t", "");
        //            //throw new SoapException(msg);
        //            throw new Exception(msg);
        //        }
        //        else
        //        {
        //            result = env.GetBodyObject(type);
        //        }
        //    }
        //    catch (SoapException se)
        //    {
        //        throw se;
        //    }
        //    catch (Exception)
        //    {
        //        //throw new SoapDeserializeException(e.Message, e);
        //    }
        //    finally
        //    {
        //        ms.Close();
        //    }
        //    return result;
        //}

    }
}
