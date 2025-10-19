using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RNativeLibTest
{
    public partial class Form1 : Form
    {
        [DllImport("RNativeLib.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern uint RNativeAPI_SetSystemConfig(byte[] Data, int DataLen);

        [DllImport("RNativeLib.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern uint RNativeAPI_SetProcResultEnv(string Period1, string Period2);
        //public static extern uint RNativeAPI_SetProcResultEnv(IntPtr sc, int len, string Period1, string Period2);

        [DllImport("RNativeLib.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern uint RNativeAPI_ProcResultOneEmployee(byte[] EmpInfo, bool fIgnore);

        [DllImport("RNativeLib.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern uint RNativeAPI_UDBConnect(string OdbcName, string LogonID, string LogonPW);

        [DllImport("RNativeLib.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern uint RNativeAPI_UDBDisconnect();

        [DllImport("RNativeLib.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern uint RNativeAPI_CreateAllCodeNameList();

        [DllImport("RNativeLib.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern uint RNativeAPI_RemoveAllCodeNameList();

        [DllImport("RNativeLib.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern uint RNativeAPI_CreateCodeNameList(string tName, byte cnType);

        [DllImport("RNativeLib.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern uint RNativeAPI_RemoveCodeNameList(byte cnType);




        #region RNativeLib 구조체 정의
        //[Serializable]
        [StructLayout(LayoutKind.Sequential, Pack = 4)]
        public class RNativeLibConfig
        {
            [MarshalAs(UnmanagedType.I4, SizeConst = sizeof(int))]
            public uint bUnisWork;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 20)]
            public byte[] udbServerIP;	// UDB_Server IP Address

            [MarshalAs(UnmanagedType.I4, SizeConst = sizeof(int))]
            public int udbServerPort;		// UDB_Server Socket Port

            // 근태 관련 Config
            [MarshalAs(UnmanagedType.I4, SizeConst = sizeof(int))]
            public int moneyDigit;				// 금액 표시 소숫점 자리수

            [MarshalAs(UnmanagedType.I4, SizeConst = sizeof(int))]
            public int timeShape;				// 시간 표시 형태(0:시분형태, 1:숫자형태)

            [MarshalAs(UnmanagedType.I4, SizeConst = sizeof(int))]
            public int minuteDigit;			// 시간 숫자 표시 분자리수(1~4) * 0:시간표시 시분형태

            [MarshalAs(UnmanagedType.I4, SizeConst = sizeof(int))]
            public int sumPeriodType;			// 집계 단위(0:월단위, 1:1주단위, 2:2주단위)

            [MarshalAs(UnmanagedType.I4, SizeConst = sizeof(int))]
            public int sumStartDay;			// 집계 시작일(월단위:일자, 주단위:요일-1:일요일, 7:토요일)

            [MarshalAs(UnmanagedType.I4, SizeConst = sizeof(int))]
            public int autoExecTime;			// 자동근태 처리시각(-1:없음, 0~4320:처리함 ==> +:금일 어제 근태 처리함. -:금일 내일 근태 처리함(??))

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 10)]
            public byte[] wLastResultDate;	// 마지막 근태 처리일(YYYYMMDD)

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 10)]
            public byte[] wLastSumDate;		// 마지막 집계 처리일(YYYYMMDD)

            [MarshalAs(UnmanagedType.I4, SizeConst = sizeof(int))]
            public int wLastSumWeek;			// 마지막 집계 처리주(주단위 집계에서만 유효)         

            public RNativeLibConfig()
            {
                udbServerIP = new byte[20];
                wLastResultDate = new byte[10];
                wLastSumDate = new byte[10];

            }
        }
        public static RNativeLibConfig rnlConfig;
        #endregion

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
        static byte[] GetBytes(string str)
        {
            byte[] bytes = new byte[str.Length * sizeof(char)];
            System.Buffer.BlockCopy(str.ToCharArray(), 0, bytes, 0, bytes.Length);
            return bytes;
        }
        static void GetBytes(string str, ref byte[] dest)
        {
            //System.Buffer.BlockCopy(str.ToCharArray(), 0, dest, 0, str.Length); // 유니코드 스트링
            System.Buffer.BlockCopy(Encoding.Default.GetBytes(str), 0, dest, 0, str.Length);
        }
        static string GetString(byte[] bytes)
        {
            char[] chars = new char[bytes.Length / sizeof(char)];
            System.Buffer.BlockCopy(bytes, 0, chars, 0, bytes.Length);
            return new string(chars);
        }
        public Form1()
        {
            InitializeComponent();
        }

        private void btTest_Click(object sender, EventArgs e)
        {
            rnlConfig = new RNativeLibConfig();
            rnlConfig.bUnisWork = 1;
            string udbServerIP = "127.0.0.1";
            //rnlConfig.udbServerIP = GetBytes(udbServerIP);
            GetBytes(udbServerIP, ref rnlConfig.udbServerIP);
            rnlConfig.udbServerPort = 9872;
            uint bResult = RNativeAPI_SetSystemConfig(StructToByte(rnlConfig), Marshal.SizeOf(rnlConfig));
        }

        private void btTest2_Click(object sender, EventArgs e)
        {
            uint bResult = RNativeAPI_UDBConnect("UNIS", "unisusr", "unisamho");

            bResult = RNativeAPI_CreateAllCodeNameList();
            bResult = RNativeAPI_SetProcResultEnv("20150101", "20151230");
            bResult = RNativeAPI_RemoveAllCodeNameList();

            RNativeAPI_UDBDisconnect();
        }
    }
}
