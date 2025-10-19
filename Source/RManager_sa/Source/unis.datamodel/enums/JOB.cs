using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace unis.datamodel
{
    public enum JOB : int
    {
        MAX_PATH = 256,
        // 작업 구분 정의(100번 이상은 커스트마이징에 사용함)
        CLASS_CONFIG = 0,
        CLASS_TERMINAL = 1,
        CLASS_EMPLOYE = 2,
        CLASS_VISITOR = 3,
        CLASS_MAIL = 4,
        CLASS_BLACKLIST = 5,
        CLASS_FINGERPRINT = 6,
        CLASS_MAPIMAGE = 7,
        CLASS_OFFICE = 10,
        CLASS_POST = 11,
        CLASS_STAFF = 12,
        CLASS_AUTHORITY = 13,
        CLASS_HOLIDAY = 14,
        CLASS_LOG = 15,
        CLASS_ACCESS = 20,
        CLASS_ACCESS_GROUP_SHIFT = 21,
        CLASS_SHIFT = 25,
        CLASS_WORK = 30,
        CLASS_MONEY = 40,
        CLASS_MEAL = 50,
        CLASS_ANTIPASSBACK = 60,
        CLASS_DBBACKUP = 70,
        CLASS_CONTROL = 80,		// 사용자 조작
        CLASS_NVR = 90,		// NVR 정보 수정

        CLASS_ELSEINFO = 99,
        CLASS_DEPART = 100,
        CLASS_PROCESS = 101,
        CLASS_WORKER = 102,
        CLASS_INDUSTRY = 103,
        CLASS_CENTER = 104,	// 삽라이트 커스트마이징
        CLASS_BRANCH = 105,	// 삽라이트 커스트마이징

        /// <summary>
        /// 알람 설정 변경
        /// </summary>
        CLASS_CONFIG_SERVER = 110,
        /// <summary>
        /// 패스워드 설정 변경
        /// </summary>
        CLASS_CONFIG_PWD = 111,
        /// <summary>
        /// 알람 설정 변경
        /// </summary>
        CLASS_CONFIG_ALARM = 112,
        /// <summary>
        /// 근태 관리 설정 변경
        /// </summary>
        CLASS_CONFIG_WORK = 113,
        /// <summary>
        /// 기타 설정 변경
        /// </summary>
        CLASS_CONFIG_ETC = 114,


        // 작업 내용 정의(100번 이상은 커스트마이징에 사용함, 기본에 사용말것)
        PROC_READY = 0,
        PROC_SEARCH = 1,
        PROC_INSERT = 2,
        PROC_MODIFY = 3,
        PROC_DELETE = 4,
        PROC_DOWNLOAD = 5,
        PROC_UPLOAD = 6,
        PROC_BLACKLIST = 7,	// 사용자 블랙리스트 지정
        PROC_RELEASE = 8,	// 사용자 블랙리스트 해제
        PROC_CLEAR = 9,	// 단말기:사용자 전체삭제
        PROC_SETTING = 10,	// 셋팅변경
        PROC_UPDATED_PASSBACKSTATUS = 11, //사용자의 위치가 변경됨.
        SYNCH_PREPARE = 17,	// 서버에서 Synch 시작함 ==> Client 갯수 초기화
        SYNCH_FINISH = 18,	// 서버에서 Synch 종료함(UID : 전체 송신 갯수) ==> 수신 갯수 체크하여 에러표시함(재시작 유도)
        DOOR_OPEN = 20,	// 출입문 원격 개방
        DOOR_UNLOCK = 21,		// 출입문 원격 해정
        DOOR_LOCK = 22,	// 출입문 원격 시정
        PROC_IMKEY_STATUS = 30, //Imkey 관리자 및 상태값
        PROC_ELSE = 98,	// 기타(미지정) 작업
        PROC_FINISH = 99,	// JOB 종료(에러처리등 마감처리)

        /// <summary>
        /// Terminal List
        /// </summary>
        PROC_TERMINALLIST,
        /// <summary>
        /// Terminal Log OFF
        /// </summary>
        PROC_LOGOFF,
        /// <summary>
        /// Client에 의한 Gete Cut ==> 시그날은 표시하되 이벤트는 남기지 않음
        /// </summary>
        PROC_GATECUT,
    }
}
