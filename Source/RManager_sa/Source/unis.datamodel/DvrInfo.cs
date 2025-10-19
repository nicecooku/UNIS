using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace unis.datamodel
{
    public class DvrInfo
    {
        public int dvrID;
        public string dvrIP;
        public int dvrPort;
        public string dvrLoginID;
        public string dvrLoginPW;
        public int prevTime;
    }

    public class Terminal_DvrInfo
    {
        public int dvrID;
        public int[] chnl = new int[2];
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public class DVRConfig
    {
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 100)]
        public byte[] ip;
        public int port;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 50)]
        public byte[] id;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 50)]
        public byte[] pwd;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
        public int[] channel;

        public Time_info ti;

        public DVRConfig()
        {
            ti = new Time_info();

            ip = new byte[100 + 1];
            id = new byte[100 + 1];
            pwd = new byte[100 + 1];
            channel = new int[2];
        }
    }
}
