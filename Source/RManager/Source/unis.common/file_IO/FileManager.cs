using System;
using System.IO;
using System.Text;
using System.Collections.Generic;

namespace unis.common.file_IO
{
    public class FileManager
    {
        //private static readonly ILog log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);



        public string[] ReadLIne(string filePath)
        {
            // method #1
            //FileStream fs = new FileStream("input.txt", FileMode.Open, FileAccess.Read);
            //StreamReader sr = new StreamReader(fs, System.Text.Encoding.Default);
            //sr.BaseStream.Seek(0, SeekOrigin.Begin);
            //while (sr.Peek() > -1)
            //{
            //    Console.WriteLine(sr.ReadLine());
            //}
            //sr.Close();

            List<string> strResultList = new List<string>();
            try
            {
                using (StreamReader sr = new StreamReader(filePath, Encoding.Default))
                {
                    String line;
                    while ((line = sr.ReadLine()) != null)
                    {
                        strResultList.Add(line);
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("읽기에러:");
                Console.WriteLine(e.Message);
            }

            return strResultList.ToArray();
        }

        public string ReadToEnd(string filePath)
        {
            // method #1
            //FileStream fs = new FileStream("input.txt", FileMode.Open, FileAccess.Read);
            //StreamReader sr = new StreamReader(fs, System.Text.Encoding.Default);
            //sr.BaseStream.Seek(0, SeekOrigin.Begin);
            //while (sr.Peek() > -1)
            //{
            //    Console.WriteLine(sr.ReadLine());
            //}
            //sr.Close();

            try
            {
                using (StreamReader sr = new StreamReader(filePath, Encoding.Default))
                {
                    return sr.ReadToEnd();
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("읽기에러:");
                Console.WriteLine(e.Message);

                return null;
            }
            return "";
        }

        public void Write(string filePath, string strMsg, FileMode mode)
        {
            using (FileStream stream = new FileStream(filePath, mode, FileAccess.Write))
            {
                using (StreamWriter sWriter = new StreamWriter(stream, Encoding.Default))
                {
                    sWriter.Write(strMsg);
                }                
            }
        }

        public void WriteLIne(string filePath, byte[] buffer, int count)
        {
            try
            {
                using (FileStream fileStream = new FileStream(filePath, FileMode.Append, FileAccess.Write))
                {
                    fileStream.Write(buffer, 0, count);
                }
            }
            catch (Exception e)
            {
                // Exception ...
            }
        }

        public void WriteLIne(string filePath, string strMsg, FileMode mode, Encoding encoding) // 사용
        {
            //using (StreamWriter sWriter = new StreamWriter(filePath, true))
            //{
            //    sWriter.WriteLine(strMsg);
            //}

            using (FileStream stream = new FileStream(filePath, mode, FileAccess.Write))
            {
                using (StreamWriter sWriter = new StreamWriter(stream, encoding))
                {
                    sWriter.WriteLine(strMsg);
                }
            }
        }

        public void WriteLIne(string filePath, string strMsg, FileMode mode, FileAccess access,  FileShare share)
        {
            //using (StreamWriter sWriter = new StreamWriter(filePath, true))
            //{
            //    sWriter.WriteLine(strMsg);
            //}

            using (FileStream stream = new FileStream(filePath, mode, access, share))
            {
                using (StreamWriter sWriter = new StreamWriter(stream))
                {
                    sWriter.WriteLine(strMsg);
                }
            }
        }


        #region byte array <-> file
        // File Stream을 이용하여 파일을 Byte 배열로 변환  

        public byte[] ReadByteArray(string path)
        {
            byte[] fileBytes = null;
            try
            {
                using (FileStream fileStream = new FileStream(path, FileMode.Open))
                {
                    fileBytes = new byte[fileStream.Length];
                    fileStream.Read(fileBytes, 0, fileBytes.Length);
                }
            }
            catch (Exception e)
            {
                // Exception ...
            }
            return fileBytes;
        }

        public byte[] ReadByteArray(string path, FileAccess fa)
        {
            byte[] fileBytes = null;
            try
            {
                using (FileStream fileStream = new FileStream(path, FileMode.Open, fa))
                {
                    fileBytes = new byte[fileStream.Length];
                    fileStream.Read(fileBytes, 0, fileBytes.Length);
                }
            }
            catch (Exception e)
            {
                // Exception ...
            }
            return fileBytes;
        }



        // <Byte Array to File>
        // FileStream을 사용하여 Byte 배열을 파일로 변환
        public bool WriteByteArray(string path, byte[] buffer)
        {
            return WriteByteArray(path, buffer, buffer.Length);
        }
        public bool WriteByteArray(string path, byte[] buffer, int nLen)
        {
            return WriteByteArray(path, buffer, nLen, FileMode.Create);
        }
        public bool WriteByteArray(string path, byte[] buffer, int nLen, FileMode mode)
        {
            try
            {
                using (FileStream fileStream = new FileStream(path, mode, FileAccess.Write))
                {
                    fileStream.Write(buffer, 0, nLen);
                }
                return true;
            }
            catch //(Exception e)
            {
                // Exception ... 
            }
            return false;
        }

        // File.WriteAllBytes를 이용하여 Byte 배열을 파일로 변환
        public bool WriteByteArray2(string path, byte[] buffer)
        {

            try
            {
                File.WriteAllBytes(path, buffer);
                return true;
            }
            catch (Exception e)
            {
                // Exception ... 
            }
            return false;

        }
        #endregion

    }
}
