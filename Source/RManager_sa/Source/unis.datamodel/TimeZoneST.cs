using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.InteropServices;

namespace unis.datamodel
{
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public class TimeZoneST
    {
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
        public char[] TimezoneCode;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 12)]
        public TIME_TERM[] Term;
        public short AdaptFlag; // ADAPT_FLAG value

        public byte AuthValue;
        public byte AuthTypeEx;

        public TimeZoneST()
        {
            Term = new TIME_TERM[12];
        }


        public void SetAdaptFlage(ADAPT_FLAG af)
        {
            AdaptFlag = PrimitiveConversion.ToShort(af); ;
        }

        public ADAPT_FLAG GetAdaptFlage()
        {
            string strBitArry = "";
            for (int i = 15; i >= 0; i--)
            {
                strBitArry += (((AdaptFlag & (1l << i)) > 0) ? "1" : "0");
            }

            char[] cArray = strBitArry.ToCharArray();
            byte[] btArray = new byte[cArray.Length];
            for (int i = 0; i < cArray.Length; i++)
            {
                btArray[i] = Convert.ToByte(cArray[i].ToString());
            }

            ADAPT_FLAG retAF = new ADAPT_FLAG();
            retAF.zone1 = btArray[15];
            retAF.zone2 = btArray[14];
            retAF.zone3 = btArray[13];
            retAF.zone4 = btArray[12];
            retAF.zone5 = btArray[11];
            retAF.zone6 = btArray[10];
            retAF.zone7 = btArray[9];
            retAF.zone8 = btArray[8];
            retAF.zone9 = btArray[7];
            retAF.zone10 = btArray[6];
            retAF.zone11 = btArray[5];
            retAF.zone12 = btArray[4];
            retAF.reserved1 = btArray[3];
            retAF.reserved2 = btArray[2];
            retAF.reserved3 = btArray[1];
            retAF.reserved4 = btArray[0];
            return retAF;
        }
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public class TIMEZONE_CODE
    {
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
        public char[] szCode;

        public TIMEZONE_CODE()
        {
            szCode = new char[4];
        }
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct TIME_TERM
    {
        public short Start;
        public short End;
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct ADAPT_FLAG
    {
        [BitfieldLength(1)]
        public short zone1;// = 1;
        [BitfieldLength(1)]
        public short zone2;// = 1;
        [BitfieldLength(1)]
        public short zone3;//= 1;
        [BitfieldLength(1)]
        public short zone4;//= 1;
        [BitfieldLength(1)]
        public short zone5;//= 1;
        [BitfieldLength(1)]
        public short zone6;//= 1;
        [BitfieldLength(1)]
        public short zone7;//= 1;
        [BitfieldLength(1)]
        public short zone8;//= 1;
        [BitfieldLength(1)]
        public short zone9;//= 1;
        [BitfieldLength(1)]
        public short zone10;//= 1;
        [BitfieldLength(1)]
        public short zone11;//= 1;
        [BitfieldLength(1)]
        public short zone12;//= 1;
        [BitfieldLength(1)]
        public short reserved1;//= 1;
        [BitfieldLength(1)]
        public short reserved2;//= 1;
        [BitfieldLength(1)]
        public short reserved3;//= 1;
        [BitfieldLength(1)]
        public short reserved4;//= 1;

      
    }










    // [StructLayout(LayoutKind.Sequential, Pack = 1)]
    // public class TimeZoneST
    // {
    ////     public TimeZoneCode timezonecode { get; set; }        

    //     public short Start;
    //     public short End;

    //     public short zone1;
    //     public short zone2;
    //     public short zone3;
    //     public short zone4;
    //     public short zone5;
    //     public short zone6;
    //     public short zone7;
    //     public short zone8;
    //     public short zone9;
    //     public short zone10;
    //     public short zone11;
    //     public short zone12;
    //     public short reserved1;
    //     public short reserved2;
    //     public short reserved3;
    //     public short reserved4;

    //     public byte AuthFlag;
    //     public byte AuthTypeEx;
    // }
}
