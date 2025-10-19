using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace unis.common
{
    public class SIZE
    {
        public const int MAX_PATH = 256;
        public const int MAX_CODE_SIZE = 30;
        public const int OFFICE_CODE = 30;
        public const int OFFICE_NAME = 50;
        public const int POST_CODE = 30;
        public const int STAFF_CODE = 30;
        public const int BRAND_CODE = 30;
        public const int BRAND_NAME = 30;
        public const int MAX_SUB_BRANCH = 10;

        // Define Field Size
        public const int CODE2 = 2;
        public const int CODE4 = 4;
        public const int VAR_CODE30 = 30;
        public const int STRID = 10;
        public const int NAME = 30;
        public const int USER_NAME = 64; // 30;        
        public const int UNIQUEID = 20;
        public const int USER_UNIQUEID = 64; //20;
        public const int PASSWORD = 8;
        public const int REMOTEPWD = 64; //30;
        public const int CRYPTO_64 = 64;
        /// <summary>
        /// YYYYMMDD
        /// </summary>
        public const int DATEONLY = 8;
        /// <summary>
        /// HHMMSS
        /// </summary>
        public const int TIMEONLY = 6;
        /// <summary>
        /// YYYYMMDDHHMMSS
        /// </summary>
        public const int DATETIME = 14;
        /// <summary>
        /// YYYYMMDDYYYYMMDD
        /// </summary>
        public const int PERIOD = 16;
        /// <summary>
        /// 카드 데이터 길이
        /// </summary>
        public const int CARDNUM = 24;
        public const int VERSION = 255;
        public const int COMPANY = 30;
        public const int TARGET = 30;
        public const int INFO = 255;
        public const int GOAL = 255;
        public const int PHONE = 255;
        public const int EMAIL = 255;
        public const int ADDRESS = 255;
        public const int PLACE = 255;
        public const int REMARK = 255;
        public const int IPADDR = 16;
        public const int ETC = 255;
        /// <summary>
        /// 마스타 비밀번호 사이즈
        /// </summary>
        public const int MASTERPWD = 30;
        public const int USERIDSTR = 10;
        public const int TERMINALIDSTR = 10;
        public const int TUSERNAME = 16;
        public const int TIMEZONE = 8;
        public const int MESSAGE = 128;
        public const int PRIVATE_MESSAGE = 40;
        public const int APP_VERSION = 64;
        public const int NOTICE = 128;
        public const int FILENAME = 15;
        public const int MAC_ADDR = 12;
        public const int LOG_PROPERTY = 4;
        public const int HOSTNAME = 32;
        public const int CONTRACTNO = 12;

        // Binary Data Size
        /// <summary>
        /// 지문 정보 최대 크기
        /// </summary>
        public const int FINGER = 20000;
        /// <summary>
        /// 사진 정보 최대 크기 (7K)
        /// </summary>
        public const int PICTURE = 7168;
        /// <summary>
        /// 사진 정보를 담을 버퍼 크기
        /// </summary>
        public const int PICTURE_BUFF = 30000;
        /// <summary>
        /// 2개 이미지 붙인것(FOH02경우 209152, 구분은 길이로)
        /// </summary>
        public const int FPIMAGE = 300000;
        public const int FACE = 80000;
        public const int IRIS = 80000;



        public const int ACU_ALARM_DATA = 15;

        public const int MAX_NVR_CHANNEL = 4;
        public const int MAX_HOLIDAYS = 32;

        public const int MAX_FIELD_COUNT = 100; // 입력항목 최대 개수 100로 한정함

        public const int MAX_ACU_DOOR = 4;

        // Define Max Count
        public const int MAX_GETLOGCOUNT = 64;
        public const int MAX_USERUPCOUNT = 10;
        public const int MAX_FINGER = 10;
        public const int MAX_FIELDS = 20;
        public const int MAX_FACE = 10;
        public const int MAX_IRIS = 5;
        public const int DEPTNAME = 32;
        public const int MAX_NODE_COUNT = 200;

        public const int EXTRA_DATASIZE = 65503;


        public const int MAX_SOCKET_BUFFSIZE = EXTRA_DATASIZE + LEN_HEADER;


        public const int LEN_HEADER = 32;
        public const int LEN_START = 1;
        public const int LEN_COMMAND = 1;
        public const int LEN_CID = 2;
        public const int LEN_TID = 4;
        public const int LEN_PARAM1 = 4;
        public const int LEN_PARAM2 = 4;
        public const int LEN_PARAM3 = 8;
        public const int LEN_ERRORCODE = 4;
        public const int LEN_EXTRADATA = 4;

        //MobileKey
        public const int MOBILEPHONE = 12;
        public const int COUNTRYCODE = 4;
        public const int UUID = 16;
        public const int SITECODE = 6;
        //public const int UTCZONE = 9;
        public const int LEN_KEYNO = 18;
        public const int LEN_IMKEYPERIOD = 24;
        //public const int SIZE_UTCZONE		10


        //황덕하: 얼굴인증 테스트
        public const int MAX_FACESERIAL = 32;

    }
}
