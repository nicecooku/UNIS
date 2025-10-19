using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UNIONCOMM.SDK.UCBioBSP;
using System.Drawing;
using System.Runtime.InteropServices;

namespace unis.common
{
    public class Global
    {

        public Global()
        {
        }


        public static string StartupPath { get; set; }
        /// <summary>
        /// Local IP Address
        /// </summary>
        public static string LocalIpAddress { get; set; }
        //public static DateTime StartupTime { get; set; }
        public static string Version { get; set; }
        public static string ServerVersion { get; set; }
        public static string UDBVersion { get; set; }
        public static string UCBioBSPVersion { get; set; }

        public static string UNIS_Name = "UNIS";
        public static string UNIS_User = "unisuser";
        public static string UNIS_Pwd = "unisamho";
        
        public const string UNIS_Temp = "UNIS_Temp";
        public const string UNIS_Temp_User = "unisuser";
        public const string UNIS_Temp_Pwd = "unisamho";

        public const string UNIS_Work = "UNIS_Work";

        /// <summary>
        /// 오른엄지, 왼엄지, 오른검지, 왼검지 순
        /// </summary>
        public const string DEF_FINGER_ORDER = "0516273849";

        /// <summary>
        /// 지문 정보 API
        /// </summary>
        public static UCBioAPI ucBioAPI;
        public static UCBioAPI.FastSearch BioAPI_fastSearch;
        public static UCBioAPI.Type.INIT_INFO_0 BioAPI_initInfo0;

        /// <summary>
        /// 미지정 혹은 기본 코드 "****"
        /// </summary>
        public const string NONE_DEFINED = "****";
        /// <summary>
        /// 미지정 혹은 기본 코드임(Shift 적용) "**"
        /// </summary>
        public const string NONE_DEFINED2 = "**";

        //public static byte[] PdwRoundKey = new byte[32]{0xcc, 0x16, 0x9a, 0x29, 0xc0, 0x5f, 0xb8, 0xd4, 0x93, 0x19, 0x9c, 0x47, 0xfe, 0xbf, 0x9e, 0x84,
        //                 0xee, 0x12, 0xbe, 0x91, 0xc4, 0xea, 0xFD, 0x8A, 0x07, 0xA9, 0xB1, 0x1C, 0xaf, 0x1f, 0x8B, 0x59};

        // Sub Form Location & Size control
        public static Size MainFormSize { get; set; }
        public static Point MainFormLocation { get; set; }
        public static Point MainFormLocationEx { get; set; } // PointToScreen의 값

        public static Size ParentDlgSize { get; set; }
        public static Point ParentDlgPoint { get; set; }


        // Define User(0:사원, 1:방문객)
        public const int USER_EMPLOYE = 0;
        public const int USER_VISITOR = 1;
        public const int USER_ALL = 3;
        public const int USER_BLACKLIST = 4;

        public const int CLIENT_STATUS = 1;
        public const int CLIENT_DELETE = 2;

        public const int EXTRA_DATASIZE = 65503;//65504 //60000        //Define Max
        public const int MAX_GATEIDEDITSIZE = 9;
        public const int MAX_USERIDEDITSIZE = 9;
        /// <summary>
        /// 카드 등록 최대 갯수
        /// </summary>
        public const int MAX_REG_CARD = 5;
        public const int MAX_USERIDNUM = 999999999;
        public const int MAX_GATEIDNUM = 999999999;

        // Define Max Count
        public const int MAX_GETLOGCOUNT = 64;
        public const int MAX_USERUPCOUNT = 10;
        public const int MAX_FINGER = 10;
        public const int MAX_FIELDS = 20;

        public const int MAX_CP040_READER = 12;
        public const int MAX_CP040_PARTITION = 4;
        public const int MAX_CP040_ZONE = 8;
        public const int MAX_CP040_PGM = 8;
        public const int MAX_CP040_DOOR = 4;
        public const int MAX_CP040_INPUT = 4;

        public const int MAX_ACU_DOOR = 4; // Max attatched door on ACU(MCP-040) or terminal
        public const int MAX_ACU_ZONE = 8;
        public const int MAX_ACU_PARTITION = 4;
        public const int MAX_ACU_LOCK = 4;
        public const int MAX_ACU_READER = 8;

        #region 알람 이벤트 클래스 아이콘 설정
        public const int ALARM_CLASS_UNKNOWN = 0;   // 알수 없음
        public const int ALARM_CLASS_TERMINAL = 1;  // 단말기 관련
        public const int ALARM_CLASS_DOOR = 2;  // 출입문 관련
        public const int ALARM_CLASS_USER = 3;  // 출입문 관련
        public const int ALARM_CLASS_MEDICAL = 4;	// Fire Alarm
        public const int ALARM_CLASS_FIRE = 5;	// Medical Alarm
        public const int ALARM_CLASS_PANIC = 6;	// Panic Alarm
        public const int ALARM_CLASS_BURFLAR = 7;	// Burglar Alarm
        public const int ALARM_CLASS_GENERAL = 8;	// General Alarm
        public const int ALARM_CLASS_NONBURGLARY = 9;	// 24H Non-Burglary
        public const int ALARM_CLASS_FIRE_SUPER = 10;	// Fire Supervisory
        public const int ALARM_CLASS_SYSTEM_TROUBLE = 11;	// System Trouble
        public const int ALARM_CLASS_SOUNDER_TROUBLE = 12;	// Sounder/Relay Troubles
        public const int ALARM_CLASS_PERIPHERAL_TROUBLE = 13;	// System Peripheral Trouble
        public const int ALARM_CLASS_COMMUNICAION_TROUBLE = 14;	// Communication Troubles
        public const int ALARM_CLASS_PROTECTION_TROUBLE = 15;// Protection Loop Trouble
        public const int ALARM_CLASS_SENSOR_TROUBLE = 16;	// Sensor Trouble
        public const int ALARM_CLASS_OPEN_CLOSE = 17;	// Open/Close
        public const int ALARM_CLASS_REMOTE_ACCESS = 18;	// Remote Access
        public const int ALARM_CLASS_ACCESS_CONTROL = 19;	// Access Control
        public const int ALARM_CLASS_SYSTEM_DISABLE = 20;// System Disable
        public const int ALARM_CLASS_SOUNDER_DISABLE = 21;	// Sounder/Relay Disable
        public const int ALARM_CLASS_PERIPHERAL_DISABLE = 22;	// System Peripheral Disable
        public const int ALARM_CLASS_COMMUNICATION_DISABLE = 23;// Communication Disable
        public const int ALARM_CLASS_BYPASS = 24;  // Bypass
        public const int ALARM_CLASS_TEST_MISC = 25;	// Test/Misc.
        public const int ALARM_CLASS_EVENT_LOG = 26;	// Event Log
        public const int ALARM_CLASS_SCHEDULING = 27;	// Scheduling Alarms
        public const int ALARM_CLASS_PERSONNEL_MONITORING = 28;	// Personnel Monitoring
        public const int ALARM_CLASS_SPECIAL_CODES = 29;	// Special Codes
        public const int ALARM_CLASS_MISCELLANEOUS = 30;	// MISCELLANEOUS
        public const int ALARM_CLASS_EXPANSION = 31;	// Expansion Alarms
        public const int ALARM_CLASS_OTHER = 32;	// Other
        public const int ALARM_CLASS_CRISIS = 33;	// Crisis(Emergency) Alarm
        #endregion

        #region 인증 타입 정의
        public const string AUTHTYPE_01_FP = "FP";
        public const string AUTHTYPE_02_FP_CARD = "FP-Card";
        public const string AUTHTYPE_03_PW = "PW";
        public const string AUTHTYPE_04_CD = "Card";
        public const string AUTHTYPE_05_CD_OR_FP = "Card or FP";
        public const string AUTHTYPE_06_CD_AND_FP = "Card & FP";
        public const string AUTHTYPE_07_CD_OR_PW = "Card or PW";
        public const string AUTHTYPE_08_CD_AND_PW = "Card & PW";
        public const string AUTHTYPE_09_ID_OR_CD_AND_FP = "(ID or Card) & FP";
        public const string AUTHTYPE_10_ID_OR_CD_AND_PW = "(ID or Card) & PW";
        public const string AUTHTYPE_11_FP_AND_PW = "FP & PW";
        public const string AUTHTYPE_12_FP_OR_PW = "FP or PW";
        public const string AUTHTYPE_13_CD_AND_PW_AND_FP = "Card & PW & FP";

        // New 인증 타입 정의(AC7000)
        public const string AUTHTYPE_14_FA = "FA";
        public const string AUTHTYPE_15_FA_OR_PW = "FA or PW";
        public const string AUTHTYPE_16_CD_OR_FA = "Card or FA";
        public const string AUTHTYPE_17_FP_OR_FA = "FP or FA";
        public const string AUTHTYPE_18_CD_OR_FP_OR_FA = "Card or FP or FA";
        public const string AUTHTYPE_19_CD_AND_FA = "Card & FA";
        public const string AUTHTYPE_20_ID_FA_OR_CD_FA = "(ID & FA) or (Card & FA)";
        public const string AUTHTYPE_21_FP_AND_FA = "FP & FA";
        public const string AUTHTYPE_22_FA_AND_PW = "FA & PW";
        public const string AUTHTYPE_23_CD_AND_FP_AND_FA = "Card & FP & FA";
        public const string AUTHTYPE_24_CD_AND_FA_AND_PW = "Card & FA & PW";
        public const string AUTHTYPE_25_FP_AND_FA_AND_PW = "FP & FA & PW";
        public const string AUTHTYPE_26_CD_AND_FP_AND_FA_AND_PW = "Card & FP & FA & PW";

        public const string AUTHTYPE_OR = "OR";
        public const string AUTHTYPE_AND = "AND";
        #endregion

        #region 인증레벨 정의
        public const string DEF_MARK_LEVEL0 = "0:Default";
        public const string DEF_MARK_LEVEL1 = "1:Lowest";
        public const string DEF_MARK_LEVEL2 = "2:Lower";
        public const string DEF_MARK_LEVEL3 = "3:Low";
        public const string DEF_MARK_LEVEL4 = "4:Below Normal";
        public const string DEF_MARK_LEVEL5 = "5:Normal";
        public const string DEF_MARK_LEVEL6 = "6:Above Normal";
        public const string DEF_MARK_LEVEL7 = "7:High";
        public const string DEF_MARK_LEVEL8 = "8:Higher";
        public const string DEF_MARK_LEVEL9 = "9:Highest";
        #endregion

        #region 자주쓰는 스트링 정의
        public static string strProcessing;
        #endregion

        public const byte VOIPDATA_PERMISSION_FLAG_DOOROPEN = 0x00000001;
        public const byte VOIPDATA_PERMISSION_FLAG_AUTOANSWER = 0x00000002;
        public const byte VOIPDATA_PERMISSION_FLAG_ENABLE = 0x00000004;

        public const byte VOIPDATA_USER_SIPURI_META_ENABLE_INDEX = 0;	//0 is disable, 1 is enable
        public const byte VOIPDATA_USER_SIPURI_META_BELLCNT_INDEX = 1;	// limit bell count, 0 is unlimit
        public const byte VOIPDATA_USER_SIPURI_META_RESERVED1_INDEX = 2;
        public const byte VOIPDATA_USER_SIPURI_META_RESERVED2_INDEX = 3;
        public const byte VOIPDATA_USER_SIPURI_META_RESERVED3_INDEX = 4;
        public const byte VOIPDATA_USER_SIPURI_META_RESERVED4_INDEX = 5;
        public const byte VOIPDATA_USER_SIPURI_META_RESERVED5_INDEX = 6;
        public const byte VOIPDATA_USER_SIPURI_META_RESERVED6_INDEX = 7;

        #region RNativeLib 구조체 정의
        //[Serializable]
        [StructLayout(LayoutKind.Sequential, Pack = 1)]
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

        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public class REmployeeInfo
        {
            public int UserID;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 31)]
            public byte[] Name;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 21)]
            public byte[] UniqueID;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 9)]
            public byte[] dInclude; // 입사일

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 9)]
            public byte[] dRetired; // 퇴사일

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 31)]
            public byte[] cOffice;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 31)]
            public byte[] nOffice;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 31)]
            public byte[] cPost;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 31)]
            public byte[] nPost;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 31)]
            public byte[] cStaff;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 31)]
            public byte[] nStaff;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 5)]
            public byte[] cWork;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 31)]
            public byte[] nWork;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 5)]
            public byte[] cMoney;

            public REmployeeInfo()
            {
                Name = new byte[31];
                UniqueID = new byte[21];
                dInclude = new byte[9];
                dRetired = new byte[9];
                cOffice = new byte[31];
                nOffice = new byte[31];
                cPost = new byte[31];
                nPost = new byte[31];
                cStaff = new byte[31];
                nStaff = new byte[31];
                cWork = new byte[5];
                nWork = new byte[31];
                cMoney = new byte[5];
            }

        }


        public static RNativeLibConfig rnlConfig;
        #endregion

    }
}
