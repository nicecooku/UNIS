using System;
using System.Runtime.InteropServices;
using unis.datamodel;

namespace unis.common.converter
{
    public static class DataManager
    {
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

         [System.Security.Permissions.EnvironmentPermission(System.Security.Permissions.SecurityAction.LinkDemand, Unrestricted = true)]
        public static object ByteToStruct(byte[] by, object ob)
        {
            GCHandle handle = GCHandle.Alloc(by, GCHandleType.Pinned);
            IntPtr buffer = handle.AddrOfPinnedObject();
            Marshal.PtrToStructure(buffer, ob);
            handle.Free();
            return ob;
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
        public static string GetAuthTypeFromAuthValue(int nAuthValue)
        {
            byte[] dataBuff = new byte[2];
            Common.memcpy(dataBuff, 0, nAuthValue);

            USER_PROPERTY up = new USER_PROPERTY();
            up.SetByte(dataBuff[0]);
            USER_PROPERTY_EX up_ex = new USER_PROPERTY_EX();
            up_ex.SetByte(dataBuff[1]);

            string strAuthType = "";
            string strAndor = "";

            if (up.operation)
            {
                strAndor = " and ";
            }
            else
                strAndor = " or ";

            if (up.finger)
            {
                strAuthType += MultiLanguage.GetText(MultiLanUnique.TDC_FINGERPRINT);
            }

            if (up.fpcard)
            {
                if (strAuthType.Length > 0)
                {
                    strAuthType += strAndor;
                }
                strAuthType += MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE2);
            }
            if (up.password)
            {
                if (strAuthType.Length > 0)
                {
                    strAuthType += strAndor;
                }
                strAuthType += MultiLanguage.GetText(MultiLanUnique.TDS_PASSWORD);
            }
            if (up.card)
            {
                if (strAuthType.Length > 0)
                {
                    strAuthType += strAndor;
                }
                strAuthType += MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE3);
            }
            if (up_ex.face)
            {
                if (strAuthType.Length > 0)
                {
                    strAuthType += strAndor;
                }
                strAuthType += MultiLanguage.GetText(MultiLanUnique.TDC_FACE);
            }
            if (up_ex.mobilekey)
            {
                if (strAuthType.Length > 0)
                {
                    strAuthType += strAndor;
                }
                strAuthType += MultiLanguage.GetText(MultiLanUnique.TDC_MOBILEKEY);
            }
            if (up_ex.iris)
            {
                if (strAuthType.Length > 0)
                {
                    strAuthType += strAndor;
                }
                strAuthType += MultiLanguage.GetText(MultiLanUnique.TDS_IRIS);
            }
            return strAuthType;
        }
    }
}
