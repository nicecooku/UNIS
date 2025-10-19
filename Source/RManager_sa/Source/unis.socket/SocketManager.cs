
using unis.socket.client;

namespace unis.socket
{
    /// <summary>
    /// Socket Client Manager
    /// </summary>
    public class SocketManager
    {
        /// <summary>
        /// 0x21
        /// </summary>
        public const int START_MARK = 33; //0x21 , !
        public const int VIRDI_START_SEED256 = 35; //0x23

        public const int PacketHeadSize = 32;
        //public const int PacketDataSize = 1024;   // 원본
        public const int PacketDataSize_MCP040 = 1024; // 펌웨어 속도개선 MCP040 지원없음 
        public const int PacketDataSize = 32768;    // 펌웨어 속도개선 190827 otk
        public const int ExtraDataSize = 65503;
        public const int SocketBuffSize = ExtraDataSize + PacketHeadSize;

        /// <summary>
        /// Socket Receive Buffer Size (8192)
        /// </summary>
        //public const int BufferSize = 8192; // 1024; // 4096; // 8192; // 65503;
        public const int BufferSize = 65503; // 1024; // 4096; // 8192; // 65503 // 펌웨어 속도개선 190827 otk

        public const int SocketTimeout = 20000;

        public const string ODBC_UNISNAME = "UNIS";
        public const string ODBC_UNISUSER = "unisuser";
        public const string ODBC_UNISPSWD = "unisamho";

        /// <summary>
        /// 통신 명령어
        /// </summary>
        public enum CMD : byte
        {
            //Terminal Commands
            NOTIFY_LOGON = 0x01,
            NOTIFY_LOGOFF = 0x02,
            SEND_CONFIG = 0x03,	// N/A (Protocol v2.x)
            SEND_TERMINAL_CONFIG_CHANGE = 0x04,// N/A
            SEND_CONFIG_EX = 0x05,
            REGISTER_CARDNUMBER = 0x06,
            REQUEST_CARDNUMBER = 0x07,
            SEND_TIMESET = 0x08,
            SEND_TIMEREQUIRE = 0x09,
            NOTIFY_STATUS = 0x0A,
            TERMINAL_LOCK_CONTROL = 0x0B,
            /// <summary>
            /// 출입문 제어
            /// </summary>
            SEND_OPENDOOR = 0x0C,
            REQUEST_TERMINAL_INFO = 0x0D,	// Using UDP
            MOBILE_LOGON_TO_TERMINAL = 0x0E,
            REQUEST_CERTIFYTYPE = 0x10,
            NOTIFY_RESULT = 0x11,
            NOTIFY_CERTIFIED_RESULT_1 = 0x12,	// N/A (Protocol v2.x)
            NOTIFY_CERTIFIED_RESULT_2 = 0x13,
            NOTIFY_PEOPLE_COUNT = 0x14,
            NOTIFY_ACCESSLOG1 = 0x15,	// N/A (Protocol v2.x)
            NOTIFY_ACCESSLOG2 = 0x16,
            NOTIFY_AUDITLOG = 0x17,
            REQUEST_PASSBACK_STATUS = 0x1A,
            REQUEST_AUTH_METHOD = 0x1B,
            REQUEST_SERVER_AUTH = 0x1C,
            REQUEST_DUPLICATE_FACE	=	0x1E,
            SEND_FW = 0x20,
            REQUEST_FWVERSION = 0x21,
            RECEIVE_FP_IMAGE1 = 0x22,
            RECEIVE_FP_IMAGE2 = 0x23,
            VOIP_CONFIGURATION = 0x24,
            SEND_USER = 0x25,
            /// <summary>
            /// 사용자 다운로드
            /// </summary>
            SEND_USER3 = 0x27,
            MOBILE_APP_USER = 0x28,
            USER_AUTO_UPLOAD = 0x2a,
            /// <summary>
            /// 제록스 커스터마이징
            /// </summary>
            USER_AUTO_UPLOAD2 = 0x2b,
            /// <summary>
            /// 사용자의 얼굴 데이터를 보낸다.
            /// </summary>
            SEND_USER3_FACE = 0x2c,
            /// <summary>
            /// 얼굴등록 단말기로 등록 과정 시작을 알린다.
            /// </summary>
            SEND_FACE_REG = 0x2d,

            REQUEST_USERDOWN = 0x31,
            SEND_MEALCONFIG = 0x33,
            REQUEST_MEAL_DATA = 0x34,
            /// <summary>
            /// 신세계 식수 전용
            /// </summary>
            REQUEST_MEAL_USER = 0x35,
            SEND_IRIS_REG = 0x2D, // 얼굴 원격 등록과 같은 커맨드 사용
            SEND_CARDLAYOUT = 0x40,
            WIEGAND_FORMAT = 0x41,
            SEND_ACCESSINFO = 0x42,
            SEND_ACCESS_SCHEDULE = 0x43,
            /// <summary>
            /// N/A (0x43으로 대체됨)
            /// </summary>
            SEND_GROUPSHIFT = 0x44,
            /// <summary>
            /// smart-i와 iUNIS간 특징점 획득 (UNIS에서는 사용안함)
            /// </summary>
            GET_TEMPLATE_FROM_TERMINAL = 0x45,
            /// <summary>
            /// Using APP
            /// </summary>
            SEND_WIFI_CONFIG = 0x46,
            DDNS_CONFIG = 0x47,
            SEND_PRIVATE_NOTICE = 0x53,
            SEND_ALL_NOTICE = 0x54,
            USER_FILE_DOWNLOAD = 0x55,
            NOTIFY_SENSING_DEVICE = 0x60,
            NOTIFY_EMERGENCY = 0x61,
            SET_EMERGENCY = 0x62,
            SEND_SIREN = 0x52,
            BYPASS_TO_IBOX = 0x69,
            SET_IBOX_INFO = 0x71,
            SET_MCP040 = 0x75,
            WORKING_TIME = 0xB0,
            WIFI = 0xB6,
            RECEIVE_DEBUG_LOG = 0xF5,

            // Client Command
            REQUEST_CLIENTLOGON = 0xC1,
            /// <summary>
            /// disconnected server
            /// </summary>
            NOTIFY_CLIENTLOGOFF = 0xC2,
            /// <summary>
            /// N/A (REQUEST_TERMINALLIST_2로 대체죔)
            /// </summary>
            REQUEST_TERMINALLIST = 0xC3,
            REQUEST_CLIENTLIST = 0XC4,
            BROADCAST_CLIENT_ONOFF = 0XC5,
            REQUEST_TERMINALLIST_2 = 0xC6,
            REQUEST_CLIENTLIST_2 = 0XC7,
            REQUEST_BLANKID = 0XC8,
            WORK_LOG_UPLOAD = 0xC9,
            NOTIFY_TERMINAL_STATE = 0xCA,
            NOTIFY_ACU_STATE = 0xCB,
            NOTIFY_ACU_ALARM = 0xCC,
            NOTIFY_TO_CLIENT = 0xCD,
            /// <summary>
            /// 데이터베이스 정보 변경
            /// </summary>
            DATABASE_CONFIG = 0xCE,
            /// <summary>
            /// 서버 서비스 제어
            /// </summary>
            SERVICE_CONTROL = 0xCF,

            BROADCAST_SYNCH_DATA = 0xD0,
            REQUEST_PICTURE = 0xD5,
            SEND_USBACCESSLOG = 0xD6,
            SEND_ACCESSLOG = 0xD7,
            REQUEST_DEVICE_DISCOVERY = 0xD8,
            CUSTOMIZE_1 = 0xE1,
            CUSTOMIZE_2 = 0xE2,
            CUSTOMIZE_3 = 0xE3,
            TEST_COMMAND = 0xFF,

            // Mobile Key
            SET_MOBILEKEY = 0xB1,	//모바일키 관리자 설정
            MOBILEKEY_STATUS = 0xB2,	//모바일키 서버 연결 상태
            MOBILEKEY_DISCARD = 0xB3,	//모바일키 폐기
            MOBILEKEY_AUTORENEW_SEARCH = 0xB4,	//모바일키 갱신 대상 목록 조회
            MOBILEKEY_AUTORENEW_LIST = 0xB5,	//모바일키 갱신 대상 전송(1명씩) 서버->클라
            MOBILEKEY_AUTORENEW_SET = 0xB6,	//모바일키 자동 갱신 설정
            MOBILEKEY_MANUAL_RENEWAL = 0xB7,	//모바일키 수동 갱신 설정
            MOBILEKEY_NOWISSUE = 0xB8,	//모바일키 발급
            MOBILEKEY_ISSUE_LOG = 0xB9,	//모바일키 발급이력 조회
            MOBILEKEY_MANUAL_SYNC = 0xBA,//모바일키 수동 동기화(KeyNo, Period)
            MOBILEKEY_VALIDATION = 0xBB, //모바일키 유효성 체크
            MOBILEKEY_ADMIN_LOGIN_INFO = 0xBC,    //모바일키 관리자 로그온 정보
        }

        public static byte[] CmdInfo = new byte[10];



        /// <summary>
        /// Access Server
        /// </summary>
        public static IClientManager Client { get; set; }
        /// <summary>
        /// Database Client
        /// </summary>
        public static UDBClient UDBClient { get; set; }


        /// <summary>
        /// Database Server
        /// </summary>
        //public static IClientManager DBServer { get; set; }
    }
}
