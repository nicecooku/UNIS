using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace unis.datamodel
{
    /// <summary>
    /// 시스템 구성 정보
    /// (시스템 실행 시 메모리상으로 모든 정보를 가지고 있다.)
    /// </summary>
    

    public class SystemConfig
    {
        //public static object m_mainFm;

        /// <summary>
        /// 현재 진행 상태
        /// </summary>
        //public static CurrentProgressStatus CurrentStatus;

        /// <summary>
        /// 클라이언트 ID
        /// </summary>
        public static short CID { get; set; }


        // 운영방식(락에 의함)
        /// <summary>
        /// 근태기능 유무
        /// </summary>
        public static bool bUnisWork;
        /// <summary>
        /// 식수기능 유무
        /// </summary>
        public static bool bUnisMeal;

        /// <summary>
        /// DVR 기능 유무 , 기본적으로 DVR 1대는 무료 사용이 가능함.
        /// </summary>
        public static int UnisMaxDVR;

        /// <summary>
        ///  Client ID별 작업 index
        /// </summary>
        public static int idxProcess;

        /// <summary>
        /// 서버 연결 유무
        /// </summary>
        public static bool isSvrConnected;
        /// <summary>
        /// UDB서버 연결 유무
        /// </summary>
        public static bool isUDBSvrConnected;

        /// <summary>
        /// 요일 변수
        /// </summary>        
        public static string[] yoil = new string[7];



        /// <summary>
        /// 서버 구성 정보
        /// </summary>
        public static ServerConfig ServerConfig  { get; set; }
        /// <summary>
        /// RManager 시작 구성 정보
        /// </summary>
        public static RManager RemoteConfig { get; set; }
        /// <summary>
        /// 비밀번호 보안 정보
        /// </summary>
        public static PasswordConfig PwdConfig { get; set; }

        /// <summary>
        /// 로그인 정보
        /// </summary>
        public static LogonInfo LogonInfo { get; set; }

        // DVR
        public static Dictionary<int, DvrInfo> m_mapDVRInfo;
        public static Dictionary<int, Terminal_DvrInfo> m_mapTerminalDVRInfo;

        
        
        // --------------- 시스템 운영에 필요한 데이터베이스 정보 --------------- //

        /// <summary>
        /// 단말기 정보
        /// </summary>
        public static Terminals TerminalInfo { get; set; }
        /// <summary>
        /// 사용자 정보
        /// </summary>
        public static Users UserInfo { get; set; }
        /// <summary>
        /// 사용자 지문 정보
        /// </summary>
        //public static UserFingers UserFingerInfo { get; set; }  // DB 직접 처리
        /// <summary>
        /// 사용자 카드번호 정보
        /// </summary>
        //public static UserCards UserCardInfo { get; set; }
        /// <summary>
        /// 사용자 이미지 정보
        /// </summary>
        //public static UserPictures UserPictureInfo { get; set; } // DB 직접 처리
        /// <summary>
        /// 사용자 얼굴 이미지 정보
        /// </summary>
        //public static UserFaces UserFaceInfo { get; set; } // DB 직접 처리
        /// <summary>
        /// 사원 정보
        /// </summary>
        public static Employees EmployeeInfo { get; set; }
        /// <summary>
        /// 방문객 정보
        /// </summary>
        public static Visitors VisitorInfo { get; set; }
        /// <summary>
        /// 내방자 정보
        /// </summary>
        //public static Visiteds VisitedInfo { get; set; } DB에서 직접 처리


        /// <summary>
        /// 사업장 정보
        /// </summary>
        public static CodeNames BranchInfo;
        /// <summary>
        /// 부서 정보
        /// </summary>
        public static CodeNames DepartmentInfo;
        /// <summary>
        /// 직위 정보
        /// </summary>
        public static CodeNames StaffInfo;
        /// <summary>
        /// 관리 권한 정보
        /// </summary>
        public static CodeNames AuthorityInfo;
        /// <summary>
        /// 출입 그룹 정보
        /// </summary>
        public static CodeNames AccessInfo;
        /// <summary>
        /// 공휴일 정보
        /// </summary>
        public static CodeNames HolidayInfo;

        //public static AntiPassbacks AntiPassbackInfo;
        public static CodeNames AntiPassbackInfo;

        /// <summary>
        /// 일일 근무 등록 테이블 정보
        /// </summary>
        public static CodeNames WorkShiftInfo;
        /// <summary>
        /// 근무 형태 테이블 정보
        /// </summary>
        public static CodeNames WorkTypeInfo;
        /// <summary>
        /// 지급 금액 코드 정보
        /// </summary>
        public static CodeNames WorkMoneyInfo;
        /// <summary>
        /// 식수 코드 정보
        /// </summary>
        public static MealTypes MealTypeInfo;

        /// <summary>
        /// 도면 이미지
        /// </summary>
        public static MapImages MapImgs { get; set; }
        /// <summary>
        /// 도면 단말기 위치
        /// </summary>
        public static MapTerminals MapTerminals { get; set; }

        // --------------- 시스템 운영에 필요한 데이터베이스 정보 끝 --------------- //

    }

    public enum CurrentProgressStatus
    {
        /// <summary>
        /// 준비
        /// </summary>
        Ready,
        /// <summary>
        /// 사용자 정보 로드 중
        /// </summary>
        LoadUserInfo,
    }
}
