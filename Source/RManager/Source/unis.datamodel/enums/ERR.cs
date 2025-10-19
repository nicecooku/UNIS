using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace unis.datamodel
{
    /// <summary>
    /// 통신 Error 정의
    /// </summary>
    public enum ERR
    {
        // General
        NONE = 0,
        RESPONSE_TIMEOUT = 1010,
        EXTRADATA = 1020,
        PARAMETER = 1022,
        CHECKSUM = 1030,
        FILE_ERROR = 1040,
        DB_ACCESS = 2003,
        /// <summary>
        /// Terminal logon related
        /// </summary>
        NOREG_TERMINAL = 3001,
        DUPLICATED_TERMINAL = 3002,
        /// <summary>
        /// Authentication related
        /// </summary>
        INVALID_USER = 3004,
        MATCHING = 3005,
        PERMISSION = 3006,
        CAPTURE = 3007,
        FACE_DETECTION = 3008,
        SERVER_BUSY = 3009,
        BLACK_LIST = 3010,
        ANTIPASSBACK = 4000,
        SOFTPASSBACK = 4003,
        DUPLICATED_AUTHENTICATION = 5003,
        /// <summary>
        /// 식단가 미등록
        /// </summary>
        FAIL_MEALPAY = 3011,
        /// <summary>
        /// 식사시간 불가
        /// </summary>
        FAIL_MEALTIME = 3012,
        /// <summary>
        /// 식수코드 미등록
        /// </summary>
        FAIL_NOT_EXISTS_MEALCODE = 3013,
        /// <summary>
        /// 식수기간제한
        /// </summary>
        FAIL_PERIOD = 3014,
        /// <summary>
        /// 끼니제한
        /// </summary>
        FAIL_MEAL_LIMIT = 3015,
        /// <summary>
        /// 일제한
        /// </summary>
        FAIL_DAY_LIMIT = 3016,
        /// <summary>
        /// 월제한
        /// </summary>
        FAIL_MONTH_LIMIT = 3017,
        /// <summary>
        /// Terminal user management related
        /// </summary>
        USER_ADD = 5001,
        NOT_ENOUGH_MEMORY = 5002,
        INVALID_USER_REQUESTED = 5006,
        VERSION_ERROR = 5007,
        SIMILAR_FINGERPRINT = 7006,
        /// <summary>
        /// Supported function related
        /// </summary>
        NOT_SUPPORTED_FUNCTION = 5004,
        /// <summary>
        /// Firmware upgrade
        /// </summary>
        FLASH_WRITING = 5005
            ,
        FIRMWARE_VERSION = 5007,
        /// <summary>
        /// Unknown
        /// </summary>
        UNKNOWN = 6000

        // Error for Custmizing	==> 9000 번대 사용
    }
}
