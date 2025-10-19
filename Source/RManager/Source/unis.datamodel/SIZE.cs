using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace unis.datamodel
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
        public const int UNIQUEID = 20;
        public const int PASSWORD = 8;
        public const int REMOTEPWD = 30;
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

    }
}
