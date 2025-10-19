using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using System.Runtime.InteropServices;

namespace unis.datamodel
{
    public class TimeZoneCode
    {
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
        public char[] sCode = new char[4];
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public class ACCESSCTRL_TIME
    {
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
        public char[] AccessTimeCode = new char[4];

        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
        public char[] Sun = new char[4];
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
        public char[] Mon = new char[4];
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
        public char[] Tue = new char[4];
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
        public char[] Wed = new char[4];
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
        public char[] Thu = new char[4];
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
        public char[] Fri = new char[4];
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
        public char[] Sat = new char[4];
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
        public char[] Hol = new char[4];

        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
        public char[] HolidayCode = new char[4];
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
        public byte[] Reserved = new byte[4];

    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public class ACCESS_GROUP_C
    {
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
        public char[] AccessGroupCode = new char[4];
    
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
        public char[] accessTime1 = new char[4];
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
        public char[] accessTime2 = new char[4];
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
        public char[] accessTime3 = new char[4];
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
        public char[] accessTime4 = new char[4];
        
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
        public byte[] Reservrdf = new byte[4];
    }
}
