using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace VTServerStressTestDemo
{
    public class Util
    {
        [System.Security.Permissions.EnvironmentPermission(System.Security.Permissions.SecurityAction.LinkDemand, Unrestricted = true)]
        public static object ByteToStruct(byte[] by, object ob)
        {
            GCHandle handle = GCHandle.Alloc(by, GCHandleType.Pinned);
            IntPtr buffer = handle.AddrOfPinnedObject();
            Marshal.PtrToStructure(buffer, ob);
            handle.Free();
            return ob;
        }

        [System.Security.Permissions.EnvironmentPermission(System.Security.Permissions.SecurityAction.LinkDemand, Unrestricted = true)]
        public static byte[] StructToByte(object st)
        {
            byte[] buffer = new byte[Marshal.SizeOf(st)];
            unsafe
            {
                fixed (byte* fixed_buffer = buffer)
                {
                    Marshal.StructureToPtr(st, (IntPtr)fixed_buffer, false);
                }
            }
            return buffer;
        }

        public static byte GetHeaderCheckSum(byte[] pHeader)
        {
            byte checkSum = 0;

            for (int i = 0; i < pHeader.Length - 2; i++)
                checkSum += pHeader[i];
            return checkSum;
        }

        public static byte GetExtraCheckSum(byte[] pExtraData)
        {
            return GetExtraCheckSum(pExtraData, pExtraData.Length);
        }

        public static byte GetExtraCheckSum(byte[] pExtraData, int dataLen)
        {
            byte checkSum = 0;
            for (int i = 0; i < dataLen; i++)
                checkSum += pExtraData[i];
            return checkSum;
        }




        public static byte[] ReadByteArray(string path)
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

        public static byte[] StringToByteArray(String hex)
        {
            int NumberChars = hex.Length;
            byte[] bytes = new byte[NumberChars / 2];
            for (int i = 0; i < NumberChars; i += 2)
                bytes[i / 2] = Convert.ToByte(hex.Substring(i, 2), 16);
            return bytes;
        }
    }
}
