using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace unis.datamodel
{
    public enum MultiLanUnique : long
    {
        #region --------------------------------------------- 기존 언어 ---------------------------------------------

        TDM_PRINT = 100, //인 쇄"-"Print"
        TDM_PAPER = 105, //용 지"-"Paper"
        TDM_RESET_COLUMN = 110, //항목 크기 초기화"-"Initialize the size of list"
        TDM_OK = 115, //확인(&O)"-"confirm"
        TDM_CANCEL = 120, //취소(&C)"-"Cancel"
        TDM_ADD = 125, //추가(&I)"-"Add"
        TDM_VISIT_FINISH = 130, //방문종료(&O)"-"Invalid visiting time"
        TDM_REGIST = 135, //등록(&R)"-"Registration"
        TDM_MODIFY = 140, //변경(&M)"-"Modify"
        TDM_DELETE = 145, //삭제(&D)"-"Delete"
        TDM_CLEAR = 146, //초기화(&C)"-"Clear"
        TDM_CLOSE = 150, //종료(&C)"-"Finish"
        TDM_SEARCH = 155, //조회(&S)"-"Search"
        TDM_SELECT = 160, //선택(&S)"-"Select"
        TDM_FILESAVE = 165, //파일저장(&F)"-"Save as file"
        TDM_VISITOR_SEARCH = 170, //방문자 조회(&S)"-"Search visitors"
        TDM_ENROLL = 175, //지문등록(&F)"-"Register fingerprint"
        TDM_CARD_READING = 180, //카드읽기"-"Read a card"
        TDM_PROGRAM_HELP = 185, //작업 선택(&V)"-"Select job"
        TDM_HELP = 190, //모니터링(&M)"-"Monitoring"
        TDM_TERMINAL_MANAGEMENT = 195, //단말기 관리(&T)"-"Terminal configuration"
        TDM_USER_MANAGEMENT = 200, //사원 관리(&E)"-"Manage employee"
        TDM_VISITOR_MANAGEMENT = 205, //방문객 관리(&V)"-"Manage visitor"
        TDM_ENVIRONMENT_SETTINGS = 210, //옵션 설정(&O)"-"Option setting"
        TDM_CARDLAYOUT_SETTINGS = 215, //카드 레이아웃 설정(&C)"-"Card layout setting"
        TDM_RECEIVE_FROM_TERMIAL = 220, //위겐드통신 설정(&W)"-"Wiegand setting"
        TDM_MANAGEMENT_LOG = 225, //인증서버 접속(&O)"-"Server setting"
        TDM_DATA_QUERY = 227, //데이터 조회(&D)"-"Data Query"
        TDM_TOOLS = 230, //도구(&T)"-"?????"
        TDM_MASTER_PWD_CHANGE = 235, //마스타 비밀번호변경(&M)"-"Change master password"
        TDM_SYSTEM_NOTUSE = 240, //등록 정보(&I)"-"Registration info"

        TDM_MANAGEMENT_DATA = 241, //자료관리(&D)"
        TDM_MANAGEMENT_COMPANY = 245, //사업장 등록(&O)"-"Register company"
        TDM_MANAGEMENT_HOLIDAY = 250, //공휴일 등록(&H)"-"Register holiday"
        TDM_MANAGEMENT_AUTHORITY = 255, //관리권한 등록(&A)"-"Admin level"
        TDM_MANAGEMENT_ANTIPASSBACK = 260, //안티패스백 등록(&B)"-"Register Antipassback"
        TDM_IMPORT_USER_NOTUSE = 265, //사용자 가져오기(&G)"-"Download user"
        TDM_IMPORT_LOG_NOTUSE = 266, //인증기록 가져오기(&G)"-"Download user"

        TDM_OTHER = 270, //기 타(&E)"-"ETC(&E)"
        TDM_TRAYICON = 275, //트레이아이콘(&T)"-"Tray_Icon"
        TDM_PROGRAM_INFO = 280, //프로그램 정보(&A)"-"Program info"
        TDM_EXIT = 285, //종 료(&X)"-"Exit program"
        TDM_ACTIVE = 290, //활성화(&A)"-"Active"
        TDM_OPEN_DOOR = 295, //출입문 개방(&O)"-"Open door"
        TDM_DOOR_UNLOCK = 296, //출입문 해정(&U)"-"Door Unlock"
        TDM_DOOR_LOCK = 297, //출입문 시정(&L)"-"Door Lock"
        TDM_GET = 300, //가져오기(&G)"-
        TDM_REGET = 305, //다시가져오기(&G)"-
        TDM_APPLY = 310, //적용(&A)"-
        TDM_OTHER_TERMINAL_APPLY = 315, //다른장치에 적용(&O)"-
        TDM_SAVE = 320, //저장(&S)"-
        TDM_ISSUE_CARD_NOTUSE = 325, //카드 발행"-
        TDM_SEND_TO_TERMINAL = 330, //카드 설정 단말전송(&T)"-
        TDM_ISSUE_FPCARD = 335, //지문 카드 발행(&F)"-
        TDM_REFRESH = 340, //새로고침"-
        TDM_SETTINGS = 345, //설정"-
        TDM_DB_BACKUP_NOTUSE = 350, //데이터베이스 백업(&B)
        TDM_NOTICE = 355, // 공지사항 전송
        TDM_OPEN = 360,// 열기(&O)
        TDM_SEND = 365,// 전송(&S)
        TDM_GROUP_SHIFT_SETTINS = 370,	// 출입그룹 Shift 설정
        TDM_INITIALIZATION = 375,	// 초기화(&I)

        //TDS_MASTER_ADMIN=		1000	, //마스타 관리자"-"Master Adminster"
        TDS_ADMIN = 1050, //관리자"-"Admin"
        /// <summary>
        /// 미지정"-"No designation"
        /// </summary>
        TDS_UNASSIGNED_CODE = 1055,
        TDS_ADMIN_LEVEL0 = 1060, //일반 사용자"-"User"
        TDS_ADMIN_LEVEL1 = 1065, //부서 관리자"-"Aepartment Admin"
        TDS_ADMIN_LEVEL2 = 1070, //단말 관리자"-"Terminal Admin"
        TDS_ADMIN_LEVEL3 = 1075, //사업장관리자"-"Site Admin"
        TDS_ADMIN_LEVEL4 = 1080, //전체 관리자"-"Main Admin"

        TDS_SET_LOCAL = 1135, //로컬 환경 설정"-"Set Local environment"
        /// <summary>
        /// 기준 정보 관리"-"standard data management"
        /// </summary>
        TDS_INFO_MANAGEMENT = 1140,
        TDS_DATA_BACKUP = 1145, //자료 백업 및 원복"-"Data backup"
        TDS_DEL_ACCESSLOG = 1150, //인증 결과 삭제"-"Delete authentication result"
        TDS_DEL_TA_DATA = 1155, //근태 결과 삭제"-"Delete T&A result"
        TDS_DEL_MEAL_DATA = 1160, //식수 결과 삭제"-"Delete meal management result"

        TDS_TERMINAL = 1165, //단말기"-"Terminal"
        TDS_SETTING_AREA_TIME = 1170, //통제 구역, 시간 등록"-"Limited access area, Set time"
        TDS_SETTING_AC_AREA = 1175, //출입 통제 지정 및 수정"-"Set access control area and edit"
        TDS_SETTING_TA = 1180, //근태 설정 및 처리"-"Set T&A and process"
        TDS_SETTING_MEAL = 1185, //식수 설정 및 처리"-"Set Meal control and process"

        TDS_REG_USER = 1190, //사원 정보 등록"-"Register user info"
        TDS_REG_ADMIN = 1191, //관리자 등록" - "Admin Register"
        TDS_REG_VISITOR = 1195, //방문자 정보 등록"-"Register a visitor"
        TDS_REG_PAYROLL = 1200, //시급 정보 등록"-"Set"
        TDS_REG_TA = 1205, //근태 정보 등록"-"Set T&A"
        TDS_REG_MEAL = 1210, //식수 정보 등록"-"Set Meal control"
        TDS_MODIFY_USER = 1215, //사원 정보 수정"-"Modify user info"
        TDS_MODIFY_ADMIN = 1216, //관리자 수정"-"Admin Modify"
        TDS_MODIDFY_TA = 1220, //근태결과 수정(시급포함)"-"Modify T&A result"
        TDS_MODIFY_MEAL = 1225, //식수 결과 수정"-"Modify Meal control result"

        TDS_PRINT_USER = 1230, //사원 기록 출력"-"Print record"
        TDS_PRINT_VISITOR = 1235, //방문자 기록 출력"-"Print visitor's record"
        TDS_DATA_DELETE = 1240, //자료 삭제"-"Delete report"
        /// <summary>
        /// 환경 설정"-"Environment registration management"
        /// </summary>
        TDS_ENVIRONMENT_SETTINGS = 1245,
        /// <summary>
        /// 사용자"-"User"
        /// </summary>
        TDS_USER = 1250,
        TDS_ACCESS_CONTROL = 1255, //출입 통제 관리"-"Access control management"
        TDS_TIME_ATTENDANCE = 1260, //근태 관리"-"T/A"
        TDS_MEAL = 1265, //식수 관리"-"Meal"
        TDS_USERTDS_SCHOOL = 1270, //학사 관리"-"School"
        TDS_PEOPLECOUNT = 1275, //Shit Management(S)"-"Process in / out"
        TDS_CHART_PROPERTY = 1277,	// 챠트 속성
        TDS_PROCESS_ON_IN = 1279,	// IN 데이터를 기준으로 처리
        TDS_PROCESS_ON_OUT = 1281,	// OUT 데이터를 기준으로 처리
        TDS_PROCESS_ON_AVERAGED = 1283,	// IN/OUT 데이터의 평균 데이터를 기준으로 처리
        TDS_COMPANY_NAME = 1285,	// 회사명
        TDS_COMPANY_LOGO = 1287,	// 회사명
        TDS_CHART_COLOR = 1289,	// 챠트 색상
        TDS_DATA_PROCESSING = 1291,	// 데이터 처리
        TDS_BATCH_PROCESS = 1293,	// BATCH 작업
        TDS_AUTO_BATCH = 1295,	// 자동 처리
        TDS_BATCH_TIME = 1297,	// 처리 시간
        TDS_PROCESSING_DAYS = 1299,// 처리 일수

        TDS_ID = 1320, //ID   "-"ID"
        TDS_CODE = 1325, //코드  "-"Code"
        TDS_NAME = 1330, //이름  "-"Name"
        TDS_UNIQUEID = 1335, //사원번호"-"Employee number"
        TDS_SOCIALID = 1340, //고유번호"-"Social number"
        TDS_BRANCH = 1345, //사 업 장"-"Company name"
        TDS_DEPARTMENT = 1350, //소속부서"-"Department"
        TDS_TITLE = 1355, //사원직급"-"Title"
        TDS_AUTHORITY = 1360, //관리권한"-"Authority"
        TDS_CODE_TA = 1365, //근태코드"-"Time & attendance code"
        TDS_CODE_MEAL = 1370, //식수코드"-"Meal control code"
        TDS_CODE_PAYROLL = 1375, //시급코드"-"Payroll code"

        TDS_PASSWORD = 1377, //비밀번호"-"Password"
        TDS_OLDPWD = 1380,//"기존 비밀번호" "Old password"
        TDS_NEWPWD = 1381,	//"새 비밀번호" "Old password"
        TDS_INPUTPWD = 1385, //비밀번호 입력 "-
        TDS_CONFIRMPWD = 1390, //비밀번호 확인 "-
        TDS_PHONE = 1395, //전화번호  "-"Telephone"
        TDS_ADDRESS = 1400, //거주주소  "-"Address"
        TDS_EMAIL = 1405, //Email 주소"-"Email address"
        TDS_OTHER = 1410, //기타 사항 "-"Etc"
        TDS_CARDREADING = 1415, //카드읽기 "-"Read a card"
        TDS_REGISTLEVEL = 1420, //등록 Level"-"Register Level"
        TDS_AUTHLEVEL = 1425, //인증 Level"-"Authentication Level"
        //	TDS_ACCESSGROUP	=		1430	, //출통그룹"-"Access Group"
        TDS_IDENTIFICATION = 1435, //1:N 인증허용"-"1:N authentication"
        TDS_VISITOR = 1437, //방문객"-"Visitor's company"
        TDS_VISITOR_COMPANY = 1440, //방문객 회사"-"Visitor's company"
        TDS_VISITOR_INFO = 1445, //방문객 정보"-"Visitor info"
        TDS_VISIT_BRANCH = 1450, //방문 사업장"-"visitor's office"
        TDS_VISIT_DEPARTMENT = 1455, //방문 부서"-"Visitor's department"
        TDS_VISIT_PERSON = 1460, //방문 대상"-"Purpose of visiting"
        TDS_VISIT_PURPOSE = 1465, //방문 목적"-"Purpose of visiting"
        TDS_VISIT_PERIOD = 1470, //방문 기간"-"Period of visiting"
        /// <summary>
        /// 기간 설정"-"Access duration"
        /// </summary>
        TDS_ACCESS_PERIOD = 1475,
        TDS_CONDITION_SETTING = 1480, //조건 설정"-"set condition"
        TDS_BASIC_CONDITION = 1485, //기본지정"-"Basic setting"
        TDS_DETAIL_CONDITION = 1490, //세부지정"-"Define details"
        TDS_RESULT = 1495, //결과"-"Result"

        TDS_LOCATION = 1525, //설치 장소"-"Place of installation"
        TDS_REGDATE = 1530, //등록 일시"-"Date of registration"
        TDS_ANTIPASSBACK = 1535, //패스백 규정"-"Set antipass back"
        TDS_ZONE_ENTER = 1540, //구역 입구"-"Enter area"
        TDS_ZONE_EXIT = 1545, //구역 출구"-"Exit area"
        TDS_ZONE_OUT = 1546, //외부 구역"-"Out Area"
        TDS_UNASSIGNED_ADMIN = 1550, //관리 가능한 관리자"-"Possible admin"
        TDS_ASSIGNED_ADMIN = 1555, //관리 지정된 관리자"-"Designated admin"
        TDS_UNASSIGNED_TERMINAL = 1556, //관리 가능한 단말기"-"Possible control terminal"
        TDS_ASSIGNED_TERMINAL = 1557, //관리 대상 단말기"-"Target control terminal"
        TDS_UNASSIGNED_FIELD = 1558, //관리 가능한 단말기"-"Possible control terminal"
        TDS_ASSIGNED_FIELD = 1559, //관리 대상 단말기"-"Target control terminal"

        TDS_PROFILE,
        TDS_HOLIDAY = 1560, //공휴일 추가 / 삭제"-"Add / Delete Holiday"
        TDS_DATE = 1565, //지정날짜"-"Set date"
        TDS_ADMINID = 1575, //관리자 ID"-"Admin ID"
        TDS_IPADDRESS = 1590, //UDB 서버 주소"-"UDB server address"
        TDS_TCPPORT = 1595, //포트"-"port"
        TDS_BASIC = 1610, //서버 옵션 설정"-"Set server option"
        TDS_FPCOUNT = 1615, //지문등록개수"-"registered fingerprint number"
        TDS_TERMINALID_LENGTH = 1625, //단말기 ID 자릿수(0..9)"-"Terminal ID length"
        TDS_USERID_LENGTH = 1630, //사용자 ID 자릿수(0..9)"-"User ID length"
        TDS_UNIQUEID_LENGTH = 1635, //고유번호 자릿수(0..20)"-"number of length"
        TDS_VISITORID_RANGE = 1640, //방문객 ID 범위"-"Visitor ID length"
        TDC_POLLING_INTERVAL = 1650, //폴링 전송 시간 간격(초):"-"Polling transmission time interval(Second)"
        TDS_CARD_INFO = 1655, //카드 선택"-"Select a card"
        TDS_CARD_CAPACITY = 1660, //카드 용량 선택"-"select card capacity"
        TDS_CARD_SECTOR = 1665, //카드 섹터 수"-"Number of card sector"
        TDS_CARD_TYPE = 1670, //설정할 카드 종류"-"Type of card"
        TDS_MAX_MONITERING = 1690, //모니터링 리스트 최대 개수"-"Maximum number of monitoring list"
        TDS_MAX_SEARCH = 1695, //조회 리스트 출력 최대 개수"-"Max printable log data"
        TDS_MAX_POPUP = 1700, //화면표시 최대개수 (0..6)"-"Number of picture dialogs displayed on screen (0..6)"
        TDS_POPUPTIME = 1705, //자동 사라짐 시간 (0..100)"-"Timeout period of picture dialog"
        TDS_POPUPSIZE = 1710, //윈도우 크기 (0..2)"-"Size of window"
        TDS_PRINTING_FONT = 1715, //프리터 폰트 설정"-"Font setting"
        TDS_FONT = 1720, //폰트 이름"-"Font name"
        TDS_FONTSIZE = 1725, // 폰트 크기"-"the size of font"
        TDS_MONITORING_WINDOW_SIZE = 1740, //보조 감시창 크기(50~500)"-"Size of the aid monitor"

        TDS_ALARM_POPUP = 1750, //경고창 설정"-"Setting alarm popup"
        TDS_ALARM_SOUND = 1751, //경고음 설정"-"Setting alarm sound"
        TDS_ALARM_SELECT = 1752, //표시 알람 선택"-"Popup Alarm Select"
        TDC_MATCHING_FAIL = 1753, //인증 실패"-"Matching Fail"
        TDC_NOT_USE = 1760, //사용안함"-"Not use"
        TDC_ALARM_BUZZ = 1761, //부저음"-"Buzz"
        TDC_ALARM_SOUND = 1762, //사운드"-"Sound"
        /// <summary>
        /// 찾기"-"Find"
        /// </summary>
        TDC_FIND = 1763,
        TDC_ALARM_POPUP_MAX = 1764, //경고창 최대 개수(1..20)"-"Max count of popup display(1..20)"
        TDC_ALARM_POPUP_SIZE = 1765, //경고창 크기(0..2)"-"Size of display"
        TDC_ALARM_POPUP_TIME = 1766, //경고창 유지 시간(0..600)"-"Time of alarm"

        TDS_MASTER_LOGON = 1795, //마스타 관리자 로그온(&M)"-"Master log on"
        /// <summary>
        /// 사원번호는 사용자ID를 그대로 사용함(자동생성)"-"Use employee number as a user ID"
        /// </summary>
        TDS_UNIQUEID_EQUAL_USERID = 1800,
        TDS_REG_SIMILAR_FP = 1805, //유사지문 등록 허용함"-"Permit Similar fingerprint to register"
        TDS_AUTO_LOGUPLOAD = 1810, //단말기 인증기록 단말 연결시 자동으로 받기"-"Automatically download log data from terminal"
        TDS_SAVE_SUCCESSLOG = 1815, //인증 성공 기록만 저장"-"Save the record of authentication'success"
        TDS_NORMAL_DOOREVENT = 1816, //정상적인 출입문 열림/닫힘 로그 저장함"-"Save log for normally door open and close"
        TDS_AUTO_USERDOWN = 1820, //사용자 정보 변경시 단말기로 자동 동기화"-"Auto synchronize termianl when user infor is changed."
        TDS_TRAY_MASTERLOGON = 1825, //트레이아이콘 열때 다시 로그온 함"-"Relog on when tray icon is opened"
        TDS_REMOTE_CONTROL = 1826, //출입문 원격제어 사용함"-"Use of remote door open"
        TDS_MONITOR_CLIENT = 1830, //클라이언트 접속 감시 함"-"Monitor client access"
        TDS_MONITOR_TERMINAL = 1835, //단말기 접속 감시 함"-"Monitor terminal access"

        TDS_USER_SYNCTYPE0 = 1890, //즉시 동기화"-"At once synchronizing"
        TDS_USER_SYNCTYPE1 = 1895, //지정시간에 동기화"-"synchronizing in designation time"
        TDS_CARD_TYPE0 = 1900, //일반 카드"-"Normal card"
        TDS_CARD_TYPE1 = 1905, //지문 카드"-"Smart card"
        TDS_READ_TYPE0 = 1906, //지문 카드"-"Smart card"
        TDS_READ_TYPE1 = 1907, //지문 카드"-"Smart card"

        TDS_INPUTINFO = 2135, //입력 정보"-"input"
        TDS_BASIC_INFO = 2140, //기본 정보"-"Basic info"
        TDS_VISIT_INFO = 2155, //방문 정보"-"Visitor's info"
        TDS_AC_DATE_RANGE = 2160, //규제 기간 설정"-"Control period setting"
        TDS_AUTH_TYPE = 2165, //인증방식 선택"-"Select authentication method"
        TDS_FP_INFO = 2170, //지문 등록"-"Register fingerprint"
        TDS_PWD_INFO = 2175, //비밀번호 등록"-"Register password"
        TDS_PICTURE_INFO = 2185, //사진 등록"-"Register picture"
        TDS_ASSIGN_ADMIN = 2200, //단말기 관리자 지정"-"Designation for Administer of terminal"
        TDS_ASSIGN_TERMINAL = 2201, //관리대상 단말기 지정"-"Define controlled terminal"
        TDS_MANAGEMENT_SCOPE = 2210, //< 관리 범위 지정 >"-"Define control area"
        TDS_TERMINAL_TCPIP_SETTING = 2215, //단말기 네트워크 설정"-"Terminal network setting"

        TDS_DATABASE_SERVER = 2225, //데이타베이스 설정"-"DB setting"
        TDS_AUTH_SERVER = 2230, //인증 서버 설정"-"Set server"
        TDS_RESTRICTION = 2235, //로컬 옵션 설정"-"Local option setting"
        TDS_POPUP = 2240, //팝업 설정"-"Picture dialog setting"
        TDS_MONITORING_ITEM = 2250, //실시간 감시 항목"-"Real time monitoring list"

        TDS_ALL_TERMINAL = 2365, //<모든 단말기>"-"All terminals"
        TDS_ALL_USER = 2370, //<모든 사원>"-"All employees"
        TDS_ALL_VISITOR = 2375, //<모든 방문객>"-"All visitors"

        TDS_SEARCH_ALL = 2435, //모두 조회"-"Search all"
        TDS_RESULT_TYPE0 = 2505, //1:N"-"1:N"
        TDS_RESULT_TYPE1 = 2510, //1:1"-"1:1"
        TDS_RESULT_TYPE2 = 2515, //지문카드"-"Smart card"
        TDS_RESULT_TYPE3 = 2520, //카드"-"Card"
        TDS_RESULT_TYPE4 = 2525, //비번"-"Password"
        TDS_RESULT_TYPE10 = 2530, //In Open"-"In Open"
        /// <summary>
        /// 성공"-"Success"
        /// </summary>
        TDS_SUCCESS = 2595,
        /// <summary>
        /// 실패"-"Fail"
        /// </summary>
        TDS_FAIL = 2600,
        TDS_INVALID_USER = 2605, //미등록사용자"-"Invalid User"
        TDS_MATCHING_FAILED = 2610, //매칭실패"-"Not Matched"
        TDS_NO_PERMISSION = 2615, //권한없음"-"No Permission"
        TDS_CAPTURE_FAILED = 2620, //지문입력실패"-"Verify Fake"
        TDS_DUPLICATE = 2625, //중복"-"Duplicate"
        TDS_BAD_PASSBACK = 2630, //패스백실패"-"Bad Passback"
        TDS_SOFT_PASSBACK_SUCCESS = 2631, //소프트 패스백 성공"-"Soft Passback Success"
        TDS_SOFT_PASSBACK = 2632, //소프트 패스백"-"Soft Passback"
        TDS_FACE_DETECTION = 2635, //얼굴인식실패"-"Face Detection"
        TDS_AUTH_MODE_1 = 2655, //F1"-"F1"
        /// <summary>
        /// 출근"-"Attend"
        /// </summary>
        TDS_AUTH_MODE_TA_1 = 2656,
        /// <summary>
        /// 조식"-"Breakfast"
        /// </summary>
        TDS_AUTH_MODE_MEAL_1 = 2657,
        TDS_AUTH_MODE_2 = 2660, //F2"-"F2"
        /// <summary>
        /// 퇴근"-"Leave"
        /// </summary>
        TDS_AUTH_MODE_TA_2 = 2661,
        /// <summary>
        /// 중식"-"Lunch"
        /// </summary>
        TDS_AUTH_MODE_MEAL_2 = 2662,
        /// <summary>
        /// 출입"-"Access"
        /// </summary>
        TDS_AUTH_MODE_ACCESS = 2665,
        TDS_AUTH_MODE_3 = 2670, //F3"-"F3"
        /// <summary>
        /// 외출"-"Out"
        /// </summary>
        TDS_AUTH_MODE_TA_3 = 2671,
        /// <summary>
        /// 석식"-"Dinner"
        /// </summary>
        TDS_AUTH_MODE_MEAL_3 = 2672,
        TDS_AUTH_MODE_4 = 2675, //F4"-"F4"
        /// <summary>
        /// 복귀"-"In"
        /// </summary>
        TDS_AUTH_MODE_TA_4 = 2676,
        /// <summary>
        /// 야식"-"Supper"
        /// </summary>
        TDS_AUTH_MODE_MEAL_4 = 2677,
        /// <summary>
        /// 간식"-"Snack"
        /// </summary>
        TDS_AUTH_MODE_MEAL_5 = 2678,
        TDS_AUTH_MODE_F3_0 = 2680, //F3+0"-"F3+0"
        TDS_AUTH_MODE_F3_1 = 2685, //F3+1"-"F3+1"
        TDS_AUTH_MODE_F3_2 = 2690, //F3+2"-"F3+2"
        TDS_AUTH_MODE_F3_3 = 2695, //F3+3"-"F3+3"
        TDS_AUTH_MODE_F3_4 = 2700, //F3+4"-"F3+4"
        TDS_AUTH_MODE_F3_5 = 2705, //F3+5"-"F3+5"
        TDS_AUTH_MODE_F3_6 = 2710, //F3+6"-"F3+6"
        TDS_AUTH_MODE_F3_7 = 2715, //F3+7"-"F3+7"
        TDS_AUTH_MODE_F3_8 = 2720, //F3+8"-"F3+8"
        TDS_AUTH_MODE_F3_9 = 2725, //F3+9"-"F3+9"
        TDS_AUTH_MODE_F4_0 = 2730, //F4+0"-"F4+0"
        TDS_AUTH_MODE_F4_1 = 2735, //F4+1"-"F4+1"
        TDS_AUTH_MODE_F4_2 = 2740, //F4+2"-"F4+2"
        TDS_AUTH_MODE_F4_3 = 2745, //F4+3"-"F4+3"
        TDS_AUTH_MODE_F4_4 = 2750, //F4+4"-"F4+4"
        TDS_AUTH_MODE_F4_5 = 2755, //F4+5"-"F4+5"
        TDS_AUTH_MODE_F4_6 = 2760, //F4+6"-"F4+6"
        TDS_AUTH_MODE_F4_7 = 2765, //F4+7"-"F4+7"
        TDS_AUTH_MODE_F4_8 = 2770, //F4+8"-"F4+8"
        TDS_AUTH_MODE_F4_9 = 2775, //F4+9"-"F4+9"

        // 새로 추가된 곳으로 이동
        //TDC_MANAGEMENT_MONITOR = 2830, //기록 관리"-"Record management"
        //TDC_MANAGEMENT_TERMINAL = 2835, //단말기 관리"-"Terminal management"
        //TDC_MANAGEMENT_USER = 2840, //사원 관리"-"Employee management"
        //TDC_MANAGEMENT_VISITOR = 2845, //방문객 관리"-"Visitor management"

        TDS_CLEARLIST = 2850, //방문객 관리"-"Visitor management"
        TDS_INITIALIZATION = 2905, //모니터링 초기화"-"Initializing of monitoring"
        TDS_LOG_SEARCH = 2909, //인증기록 조회"-"Search dolog data"
        /// <summary>
        /// 단말기 추가"-"Add terminal"
        /// </summary>
        TDS_ADD_TERMINAL = 2990,
        TDS_ADD_USER = 2991, //단말기 추가"-"Add terminal"
        TDS_ADD_VISITOR = 2992, //단말기 추가"-"Add terminal"
        TDS_MODIFY_TERMINAL = 2995, //단말기 수정"-"Modify terminal"
        TDS_MODIFY_VISITOR = 2997, //단말기 수정"-"Modify terminal"
        TDS_DELETE_TERMINAL = 3000, //단말기 수정"-"Modify terminal"
        TDS_DELETE_USER = 3001, //단말기 수정"-"Modify terminal"
        TDS_DELETE_VISITOR = 3002, //단말기 수정"-"Modify terminal"
        TDS_DELETE_VISITED = 3003, //단말기 수정"-"Modify terminal"
        TDS_SETUP_TERMINAL = 3005, //단말기 옵션설정"-"Set options"
        TDS_UPGRADE_FIRMWARE = 3010, //펌웨어 전송"-"Transfer firmware"
        TDS_SETUP_ADMIN = 3015, //단말관리자 지정"-"Set Admin"
        TDS_SEND_TO_TERMINAL = 3020, //사용자 전송"-"Transfer user"
        TDS_TERMINAL_USER_MGR = 3025, //단말기 사용자 관리"-"Terminal user management"
        TDS_UPLOAD_ACCESSLOG = 3030, //인증 로그 받기"-"download log data"
        TDS_UPLOAD_AUDITLOG = 3035, //Audit 로그 받기"-"Donwload "
        TDS_UPLOAD_ALLLOG = 3040, //모든 로그 다시 받기"-"Re-download all of log data"
        TDS_ADD_AC_TIMEZONE = 3045, //타임존 설정"-"Time zone setting"
        TDS_ADD_AC_ACCESSTIME = 3050, //출입시간 설정"-"Access time setting"
        TDS_ADD_AC_ACCESSAREA = 3055, //출입구역 설정"-"Access area setting"
        TDS_ADD_AC_ACCESSGROUP = 3060, //출입그룹 설정"-"Access group setting"
        TDS_DELETE = 3065, //삭제"-"Delete"
        TDS_SECTOR = 3885, //Sector"-"Sector"
        TDS_BLOCK = 3890, //Block"-"Block"
        TDS_DATA_START = 3895, //Start"-"Data Start"
        TDS_LENGTH = 3900, //Length"-"Length"
        TDS_KEYTYPE = 3905, //Key Type"-"Key type"
        TDS_KEYVALUE = 3910, //Site Key Value"-"Site key value"
        TDS_CARDSERIAL = 3915, //카드 시리얼 번호"-"Serial number of card"
        TDS_ALL = 3920, //전체"-"Total"
        TDS_MANAGEMENT_BLACKLIST,

        TDS_CONNECT = 3935, //접속"-"Connect"
        TDS_DISCONNECT = 3940, //해지"-"Disconnect"
        TDS_ICON = 3945, //아이콘"-"Icon"
        TDS_ACTIVE = 3950, //활성화"-"Activate"
        /// <summary>
        /// 확인"-"Confirm"
        /// </summary>
        TDS_OK = 3965,
        TDS_CANCEL = 3970, //확인"-"Confirm"
        /// <summary>
        /// 단말기 ID"-"Terminal ID"
        /// </summary>
        TDS_TERMINALID = 4020,
        TDS_TERMINALNAME = 4025, //단말기 명칭"-"Terminal Name"
        TDS_USERID = 4030, //사용자 ID"-"User ID"
        TDS_ADMINNAME = 4040, //관리자 이름"-"User name"
        TDS_PAYROLL = 4115, //시급설정"-"Salary setting"
        TDS_LAST_VISITING_DATE = 4125, //최종 방문일"-"Last visit date"
        TDS_FUNCTION = 4175, //기능구분"-"Divide functions"
        TDS_VERSION = 4210, //버전"-"Version"
        TDS_SECTION = 4225, //작업 분류"-"Section"
        TDS_TARGET = 4230, //작업 대상"-"Process"
        TDS_CONTENT = 4235, //작업 내용"-"Detail of working"
        TDS_TIME = 4245, //시간"-"Time"
        TDS_LOGONTYPE = 4260, //접속구분"-"Logon"
        TDS_MODE = 4265, //모드"-"Mode"
        TDS_TYPE = 4270, //인증"-"Authentication"
        TDS_CLASS = 4285, //구분"-"Classification"
        TDS_STATUS = 4295, //상태"-"Status"
        TDS_CLIENTID = 4310, //Client ID"-"Client ID"
        TDS_NUMBER = 4315, //번호"-"Number"
        TDS_NETWORK = 4425, //네트워크 설정"-"Network setting"
        TDS_LOCK = 4430, //잠금 설정"-"Lock setting"
        TDS_MARK_ALLSELECT = 4550, //▣"-"▣"
        TDS_MARK_ALLCANCEL = 4555, //□"-"□"
        TDS_MARK_ASCEND = 4560, //△"-"△"
        TDS_MARK_DESCEND = 4565, //▽"-"▽"
        TDS_OPEN = 4570, //열림"-"Open"
        TDS_CLOSE = 4575, //닫힘"-"Close"
        TDS_LOCKED = 4590, //잠김"-"Lock"
        TDS_MARK_COVER = 4595, //분리"-"Cover"
        TDC_NOT_CLOSE = 4596, //방치"-"Not Close"
        TDC_DOOR_PICK = 4597, //침입"-"Door Pick"
        TDC_LOCK_ERROR = 4598, //고장"-"Lock Error"
        TDC_EXTNAL_SIGN = 4600, //신호"-"Ext Signal"
        TDC_FIRE = 4601, //화재"-"Fire"
        TDC_PANIC = 4602, //패닉"-"Panic"
        TDC_POLICE = 4603, //방범"-"Police"
        TDS_NOTUSE = 4665, //패스백 제한 없음"-"Not use Antipassback"
        TDS_PASSBACK1 = 4670, //통신 단절시 출입허용"-"Can access during disconnect network"
        TDS_PASSBACK2 = 4675, //통신 단절시 출입금지"-"Can not access during disconnect network"
        TDS_LIMITEDLEVEL1 = 4680,//"지문및 패스워드만 허용" "Permit Similar fingerprint and password"
        TDS_DATELIMIT0 = 4750, //기간 제한 없음"-"Unlimited period"
        TDS_DATELIMIT1 = 4755, //허용 기간 지정"-"Set permission's period"
        TDS_DATELIMIT2 = 4760, //제한 기간 지정"-"Set limitation's period"
        TDS_FINGER_1 = 4865, //오른손 엄지"-"Right thumb"
        TDS_FINGER_2 = 4870, //오른손 검지"-"Right second finger"
        TDS_FINGER_3 = 4875, //오른손 중지"-"Right middle finger"
        TDS_FINGER_4 = 4880, //오른손 약지"-"Right third finger"
        TDS_FINGER_5 = 4885, //오른손 소지"-"Right little finger"
        TDS_FINGER_6 = 4890, //왼손 엄지"-"Left thumb"
        TDS_FINGER_7 = 4895, //왼손 검지"-"Left second finger"
        TDS_FINGER_8 = 4900, //왼손 중지"-"Left middle finger"
        TDS_FINGER_9 = 4905, //왼손 약지"-"left third finger"
        TDS_FINGER_10 = 4910, //왼손 소지"-"Left little finger"
        TDS_COMPANY_INFO = 4985, //회사 정보"
        TDS_BRANCH_INFO = 4987, //회사 정보"
        TDS_DEPARTMENT_INFO = 4990, //회사 정보"
        TDS_TITLE_INFO = 4995, //회사 정보"
        TDS_HOLIDAY_INFO = 5000,
        TDS_LOG_INFO = 5010, //로그정보"-"Log data info"
        TDS_AUTHORITY_INFO = 5015, //관리 권한 등록"-"Register admin level"
        TDC_ALT_SERVER = 5135, //서버옵션"-"Server option"
        TDC_ALT_LOCAL = 5140, //로컬옵션"-"local option"
        TDS_SEARCH = 5210, //조회"-"Search"
        TDS_REGISTER = 5215, //등록"-"Register"
        TDS_MODIFY = 5220, //수정"-"Modify"
        TDS_SEND = 5230, //전송"-"Transfer"
        TDS_RECEIVE = 5235, //받기"-"Receive"

        TDF_SET_DTYMDHMS0 = 5295, //yyyy/MM/dd HH:mm:ss"-"yyyy/MM/dd HH:mm:ss"
        TDF_SET_DTYYMMDD0 = 5300, //yyyy년 MM월 dd일"-"yyyy year MM month dd day"
        TDF_SET_DTYYMMDD1 = 5305, //yyyy/MM/dd"-"yyyy/mm/dd"
        TDF_SET_DTMMDD0 = 5310, //MM월 dd일"-"mm month dd day"
        TDF_FMT_DTYYMMDD0 = 5315, // %.4s년  %.2s월  %.2s일"-"%.4s year %.2s month %.2s day"
        /// <summary>
        /// %02d월 %02d일"-"%02d month %02d day"
        /// </summary>
        TDF_FMT_DTMMDD0 = 5320,
        /// <summary>
        /// %.2s월 %.2s일"-"%.2s month  %.2s day"
        /// </summary>
        TDF_FMT_DTMMDD1 = 5325,
        TDF_EMT_CARDSIZE1K = 5335, //1 K"-"1K"
        TDF_EMT_CARDSIZE4K = 5340, //4 K"-"4K"
        TDF_EMT_CARDSIZE8K = 5345, //8 K"-"8K"
        TDF_RESULT_SEARCH = 5405, //조회결과: %d건"-"Result of search : %d"
        TDF_RESULT_COUNT = 5410, //조회결과: 단말기 %ld건,  미전송개수(전체) %ld건"-"Result of search : terminal %ld. Miss unit(total) %ld"
        /// <summary>
        /// 작업수행 중 장애발생(CODE:{0}), 관리자에게 문의바랍니다 !!!"-"Error is occured, please contact the admin"
        /// </summary>
        TDF_ERR_PROCESS = 5415,
        TDF_ERR_AUTHORITY = 5420, //당신은 %s 에대한 권한을 가지고 있지 않습니다 !!!"-"unautherized against %s"
        TDF_MSG_MANY_RESULT = 5425, //조회결과가 %ld건을 초과합니다. 기간을 나누어서 조회하세요 !"-"The result of seach is %ld, please divide the period to search again. "
        TDF_SENSING_DEVICE1_ON = 5430,	// 디바이스 센싱 알림(화재)
        TDF_SENSING_DEVICE1_OFF = 5432,	// 디바이스 센싱 알림(화재)
        TDF_SENSING_DEVICE2_ON = 5435,// 디바이스 센싱 알림(화재)
        TDF_SENSING_DEVICE2_OFF = 5437,	// 디바이스 센싱 알림(화재)
        TDF_SENSING_DEVICE3_ON = 5440,// 디바이스 센싱 알림(화재)
        TDF_SENSING_DEVICE3_OFF = 5442,	// 디바이스 센싱 알림(화재)
        TDF_SENSING_DEVICE4_ON = 5445,// 디바이스 센싱 알림(화재)
        TDF_SENSING_DEVICE4_OFF = 5447,	// 디바이스 센싱 알림(화재)
        TDF_SENSING_DEVICE5_ON = 5450,// 디바이스 센싱 알림(화재)
        TDF_SENSING_DEVICE5_OFF = 5452,	// 디바이스 센싱 알림(화재)

        TDS_CARDLAYOUT_INFO = 5530, //카드 레이아웃 설정"-"Card lay out setting"
        TDS_PRINT_PREVIEW = 5535, //인쇄 보기"-"Print preview"
        TDS_PRINT = 5536,
        TDS_SET_PAPER = 5537,
        TDS_REALTIME_MONITORING = 5540, //실시간 모니터링"-"Real time monitoring"
        TDS_USER_INFO = 5550, //사원 등록 정보"-"Registered employee info"
        TDS_TERMINAL_INFO = 5555, //단말기 등록 정보"-"Registered terminal info"
        TDS_ACCESSCONTROL_INFO = 5560, //출입통제 등록 정보"-"Registered Access info"
        /// <summary>
        /// 프로그램 종료"-"Program exit"
        /// </summary>
        TDS_PROGRAM_EXIT = 5565,
        TDS_ADMIN_LOGON = 5575, //서버 관리자 로그온"-"Admin log on"
        //	TDS_REG_BRANCH			5580	, //사업장 등록"-"Register company info"
        //	TDS_REG_DEPARTMENT			5585	, //부서 등록"-"Register department"
        //	TDS_REG_TITLE			5590	, //직급 등록"-"Register title"
        //	TDS_REG_HOLIDAY			5595	, //공휴일 등록"-"Register holiday"

        TDS_LOCAL_OPTION_SETTING = 5605, //로컬 환경 설정"-"Local environment setting"
        TDS_SERVER_OPTION_SETTING = 5610, //서버 환경 설정"-"Server environment setting"
        TDS_ALARM_OPTION_SETTING = 5611, //알람 옵션 설정"-"Alarm Option setting"
        TDS_ELSE_OPTION_SETTING = 5612, //기타 옵션 설정"-"Else Option setting"
        TDS_SEARCH_ACCESSLOG = 5614, //인증 기록 조회"-"Search log data"
        TDS_SEARCH_AUDITSERVER = 5615, //서버 작업내역 조회"-"Search the record of server's work"
        TDS_SEARCH_AUDITTERMINAL = 5620, //단말기 작업내역 조회"-"Search the record of Terminal's work"
        TDS_DATA_QUERY = 5625, //데이터 조회"-"Data Query"
        TDS_SEARCH_ERRORLOG = 5630, //장애 기록 조회"-"Search error log"
        TDS_SEARCH_TERMINALLOG = 5631, //로그 조회"-"Search log"
        TDS_TITLE_CLIENTLOG = 5632, //클라이언트 로그온 기록 조회"-"Search the record of Client's log on"
        TDS_TITLE_FWDOWNLOAD = 5640, //단말기 펌웨어 업그레이드"-"Upgrade of terminal's firmware"
        /// <summary>
        /// 사용자 정보 전송"-"Send the user's information"
        /// </summary>
        TDS_TITLE_USERDOWNLOAD = 5645,
        TDS_TITLE_CARDLAYOUTSEND = 5650, //카드 레이아웃 정보 전송"-"Send card of layout's information"
        /// <summary>
        /// 출입권한 정보 전송"-"Send access infomation"
        /// </summary>
        TDS_TITLE_ACCESSINFOSEND = 5655,
        TDS_TITLE_ACCESSLOGUPLOAD = 5660, //단말기 인증 로그 받기"-"Get the terminal authentication's log"
        TDS_TITLE_AUDITLOGUPLOAD = 5665, //단말기 Audit 로그 받기"-"Get the terminal Audit's log"
        TDS_TITLE_TERMINAL_INSERT = 5670, //단말기 추가 등록"-"Add extra terminal"
        TDS_TITLE_TERMINAL_MODIFY = 5675, //단말기 정보 수정"-"Modify terminal's information"
        TDS_TITLE_USER_INSERT = 5680, //사원 추가 등록"-"Register extra employee"
        TDS_TITLE_USER_MODIFY = 5685, //사원 정보 수정"-"Modify employee's information"
        TDS_TITLE_VISITOR_INSERT = 5690, //방문객 추가 등록"-"Register extra visitor"
        TDS_TITLE_VISITOR_MODIFY = 5695, //방문객 정보 수정"-"Modify visitor's information"
        TDS_TITLE_SET_ADMIN = 5710, //관리 단말기 지정"-"Designate terminal for administration"
        TDS_TITLE_GETVISITED = 5715, //등록된 방문객 정보얻기"-"Get the information for registered client"
        TDS_TITLE_SET_CSV_FORMAT = 5720, //등록된 방문객 정보얻기"-"Get the information for registered client"
        TDS_AUDITLOG_USERADD = 5770, //사용자 추가"-"Add User"
        TDS_AUDITLOG_USERDELETE = 5775, //사용자 삭제"-"Delete user"
        TDS_AUDITLOG_FPADD = 5780, //지문 추가"-"Add fingerprint"
        TDS_AUDITLOG_FPDELETE = 5785, //지문 삭제"-"Delete fingerprint"
        TDS_AUDITLOG_BASICCONFIG = 5790, //기본 설정 조작"-"Modify config"
        TDS_AUDITLOG_ACCESSINFO = 5795, //출입권한 조작"-"Modify access infomation"
        TDS_AUDITLOG_ALLINIT = 5800, //전체 초기화"-"Initializing for all"
        TDS_AUDITLOG_CONFIGINIT = 5805, //설정 초기화"-"Initializing for setting"
        TDS_AUDITLOG_ACCESSLOGINIT = 5810, //인증 기록 초기화"-"Initializing for authentication record"
        TDS_AUDITLOG_USERINIT = 5815, //사용자 초기화"-"Initializing for user"

        TDS_FAIL_LOGONID = 5870, //로그온을 실패하였습니다. 관리자 ID를 확인하여 주십시오.!!!"-"Failed log on. Please check admin's ID"
        TDS_FAIL_LOGONPWD = 5875, //로그온을 실패하였습니다. 비밀번호를 확인하여 주십시오.!!!"-"Failed log on. Please check password"
        TDS_FAIL_LOGONAUTH = 5880, //로그온 권한이 없습니다. 관리자 ID를 확인하여 주십시오.!!!"-"Unauthorized log on. Please check admin's ID"
        TDS_FAIL_LOGON = 5885, //로그온을 실패하였습니다. 확인 후 다시 실행하여 주십시오.!!!"-"Failed log on. Please run it after checking"
        TDS_FAIL_MASTERREGIST = 5890, //마스타 비밀번호를 등록해야만 프로그램 사용이 가능합니다.!!!"-"After registering master's password, program can be run"
        TDS_FAIL_PWDMATCH = 5895, //비밀번호가 틀립니다. 확인 후 다시 입력하십시오.!!!"-"Failed password. Please input password after checking"
        /// <summary>
        /// 작업에 대한 권한이 없습니다. 관리자에게 문의 바랍니다.!!!"-"Unauthorized against work. Please contact admin"
        /// </summary>
        TDS_FAIL_AUTHORITY = 5900,
        TDS_FAIL_CARDDUPLICATE = 5905, //카드 이중발급 오류.!!!"-"This card number issued already"
        TDS_FAIL_CREATEFPCARD = 5910, //지문 카드 발행 실패.!!!"-"Failed issuing Smart card"
        TDS_FAIL_NOSELECT = 5915, //선택된 대상이 없습니다. 대상을 선택후 다시 시도하여 주세요.!!!"-"No selected target. Plesae try it again after checking"
        TDS_FAIL_CREATEFPDATA = 5920, //지문정보 생성 실패.!!!"-"Failed formation of fingerprint information"

        TDS_INPUT_IDPWD = 5975, //사용자의 ID 와 비밀번호를 입력하십시오.!!!"-"Please input user's ID and password"
        TDS_INPUT_IPADDR = 5976, //IP 주소를 입력하십시오.!!!"-"Please input ip address for connect to device"
        TDS_INPUT_PORT = 5977, //포트 번호를 입력하십시오.!!!"-"Please input socket port for connect to device"
        TDS_INPUT_MASTERPWD = 5980, //마스타 비밀번호를 입력하십시오.!!!"-"Please input master's password"
        /// <summary>
        /// ID값이 올바르지 않습니다. 다시 입력하십시오.!!!"-"ID is incorrect. Please try it again"
        /// </summary>
        TDS_INPUT_IDINVALID = 5985,
        TDS_INPUT_IDOVERSCOPE = 5990, //ID값이 지정된 범위를 벗어납니다. 다시 입력하십시오.!!!"-"The digit of ID number is exteeded, please try again"
        /// <summary>
        /// 코드를 올바르게 입력하여 주십시오.!!!"-"Please input the cord correctly"
        /// </summary>
        TDS_INPUT_CODEINVALID = 5995,
        /// <summary>
        /// 이름을 올바르게 입력하여 주십시오.!!!"-"Please input the name correctly"
        /// </summary>
        TDS_INPUT_NAME = 6000,
        /// <summary>
        /// 날짜를 올바르게 입력하여 주십시오.!!!"-"Please input the date correctly"
        /// </summary>
        TDS_INPUT_DATE = 6005,
        /// <summary>
        /// 날짜의 이름을 올바르게 입력하여 주십시오.!!!"-"Please input the date correctly"
        /// </summary>
        TDS_INPUT_DATENAME = 6010,
        TDS_INPUT_PASSWORD = 6015, //비밀번호를 올바르게 입력하여 주십시오.!!!"-"Please input the password correctly"
        TDS_INPUT_PWDCONFIRM = 6020, //확인 비밀번호가 틀립니다. 다시 입력하십시오.!!!"-"Failed the confirmed password. Please try it gain"
        TDS_INPUT_CARDNUMBER = 6025, //카드번호를 읽거나 직접 입력하여 주십시오.!!!"-"Please read the card No or input it directly"
        /// <summary>
        /// 방문객 ID범위를 올바르게 입력하여 주십시오.!!!"-"Please input the client ID's range correctly"
        /// </summary>
        TDS_INPUT_VISITORAREA = 6030,
        TDS_INPUT_SECTOR = 6035, //섹터값을 올바르게 입력하여 주십시오.!!!"-"Please input the value of sector"
        TDS_INPUT_DATASTART = 6040, //데이타 시작지점을 올바르게 입력하여 주십시오.!!!"-"Please input the start point of data correctly"
        TDS_INPUT_DATALENGTH = 6045, //데이타 길이를 올바르게 입력하여 주십시오.!!!"-"Please input the data length correctly"
        TDS_INPUT_KEYVALUE = 6050, //사이트키 값을 올바르게 입력하여 주십시오.!!!"-"Please input site key value"
        TDS_INPUT_ACCESSTYPE = 6055, //인증수단에 맞게 항목을 입력하여 주십시오.!!!"-"Please input content for authentic method"

        /// <summary>
        /// 해당 ID가 이미 존재합니다.!!!"-"The ID is already existed"
        /// </summary>
        TDS_EXIST_ID = 6110,
        /// <summary>
        /// 해당 코드가 이미 존재합니다.!!!"-"The cord is already existed"
        /// </summary>
        TDS_EXIST_CODE = 6115,
        /// <summary>
        /// 해당 고유번호가 이미 존재합니다.!!!"-"The number is already existed"
        /// </summary>
        TDS_EXIST_UNIQUE = 6120,
        /// <summary>
        /// 해당 날짜가 이미 존재합니다.!!!"-"The date is already existed"
        /// </summary>
        TDS_EXIST_DATE = 6125,
        TDS_EXIST_CARDNUMBER = 6130, //해당 카드번호가 이미 존재합니다.!!!"-"The card's number is already existed"
        TDS_EXIST_RECORD = 6135, //해당 자료가 이미 존재합니다.!!!"-"The document is already existed"
        TDS_EXIST_SECTOR = 6140, //해당 섹터가 이미 존재합니다.!!!"-"The sector is already existed"

        /// <summary>
        /// 해당 ID가 존재하지 않습니다.!!!"-"The ID is not existed"
        /// </summary>
        TDS_NONE_ID = 6195,
        /// <summary>
        /// 해당 코드가 존재하지 않습니다.!!!"-"The cord is not existed"
        /// </summary>
        TDS_NONE_CODE = 6200,
        /// <summary>
        /// 해당 날짜가 존재하지 않습니다.!!!"-"The date is not existed"
        /// </summary>
        TDS_NONE_DATE = 6205,
        TDS_NONE_CARDNUMBER = 6210, //일치하는 카드번호가 없습니다.!!!"-"There is disaccord of card number"
        /// <summary>
        /// 선택된 레코드가 없습니다.!!!"-"There is no the selected record"
        /// </summary>
        TDS_NONE_SELECTRECORD = 6215,
        TDS_NONE_VIEWLIST = 6220, //해당 ID가 리스트에 존재하지 않습니다.!!!"-"The ID is not existed on the list"
        TDS_NONE_FPCARDLAYOUT = 6225, //지문카드 레이아웃이 설정되어있지 않습니다.!!!"-"Smart card is not defined the layout"
        TDS_NONE_SELECT_USER = 6230, //선택된 사용자가 없습니다."-"There is no the selected user"
        /// <summary>
        /// 단말기에 저장된 사용자가 없습니다."-"There is no the saved user"
        /// </summary>
        TDS_NONE_TERMINAL_USER = 6235,

        TDS_LACK_SECTOR = 6290, //등록된 섹터가 최소 필요분에 모자랍니다.!!!"-"Shortage of registed sector"

        TDS_CONF_MODIFY = 6345, //정말로 수정 하시겠습니까 ?"-"Are you sure to modify?"
        TDS_CONF_DELETE = 6350, //정말로 삭제 하시겠습니까 ?"-"Are you sure to delete?"
        /// <summary>
        /// 조회된 데이터를 정말로 삭제 하시겠습니까 ?"-"Are you sure to delete the recorded data?
        /// </summary>
        TDS_CONF_DEL_RESULT = 6355,
        TDS_CONF_DEL_USER = 6360, //선택된 사원을 모두 삭제하시겠습니까?"-"Are you sure to delete the seleted employee?"
        TDS_CONF_DEL_VISITOR = 6365, //선택된 방문객을 모두 삭제하시겠습니까?"-"Are you sure to delete the seleted visitor?"
        TDS_CONF_DEL_TERMINAL = 6370, //선택된 단말기를 모두 삭제하시겠습니까?"-"Are you sure to delete the seleted terminal?"
        TDS_CONF_DEL_ACCESS = 6375, //선택된 출입권한 정보를 모두 삭제하시겠습니까?"-"Are you sure to delete the access infomation?"
        /// <summary>
        /// 선택된 로그를 모두 삭제하시겠습니까?"-"Are you sure to delete the checked log?"
        /// </summary>
        TDS_CONF_DEL_LOG = 6380,

        /// <summary>
        /// 작업을 완료하였습니다.!!!"-"completed the work"
        /// </summary>
        TDS_DONE_PROCESS = 6430,
        /// <summary>
        /// 설정을 완료하였습니다.!!!"-"completed the setting"
        /// </summary>
        TDS_DONE_SETTING = 6435,
        TDS_DONE_REGIST = 6440, //등록을 완료하였습니다.!!!"-"completed the registration"
        TDS_DONE_MODIFY = 6445, //수정을 완료하였습니다.!!!"-"completed the modification"
        TDS_DONE_DELETE = 6450, //삭제를 완료하였습니다.!!!"-"completed the deletion"
        TDS_DONE_FINISH = 6455, //방문종료 처리를 완료하였습니다.!!!"-"Completed the Finish"
        TDS_DONE_FILESAVE = 6460, //파일로 저장되었습니다."-"Saved by the file"


        TDS_OVER_FPDATASIZE = 6565, //지문 데이타 길이가 기준을 초과합니다.!!!"-"Excess the standard for fingerprint's data length"
        TDS_OVER_PICTURESIZE = 6570, //사진 데이타 길이가 기준을 초과합니다.!!!"-"Excess the standard for picture's data size"
        TDS_OVER_CARDDATA = 6575, //조합된 카드데이타가 기준크기를 초과합니다.!!!"-"Excess the standard for summary data size"

        TDS_CHECK_CARDREADER = 6630, //카드 리더기를 점검하여 주십시오.!!!"-"Please check the card reader"
        TDS_TIMEOVER_CARDREAD = 6635, //카드를 다시 읽어 주십시오.!!!"-"Please read the card again"
        TDS_DONT_CHANGECARD = 6640, //발급중에 카드를 바꾸지 마십시오.!!!"-"Do not change the smart card while it is recorded"

        /// <summary>
        /// 기본 코드입니다. 변경 및 삭세가 불가능합니다.!!!"-"This is basic cord. Impossible to modify or delete"
        /// </summary>
        TDS_MSG_DEFAULTCODE = 6700,
        TDS_MSG_NOTFOUND = 6705, //해당 ID가 존재하지 않습니다"-"The ID is not existed"
        TDS_MSG_NOTDEVICE = 6710, //지문 입력장치를 초기화 하는데 실패 하였습니다."-"Failed to initialize the fingerprint register"
        TDS_MSG_EXISTSAMEFP = 6715, //유사지문이 존재합니다. 다른 손가락을 등록하세요.!!!"-"Similar fingerprint is existed. please register another fingerprint"
        TDS_MSG_RESTART = 6720, //새로운 설정값을 적용하기 위해 프로그램을 다시 실행하여 주십시요"-"Please reboot your PC to apply new value"
        TDS_MSG_FPCARD0 = 6725, //지문카드를 발급 하시겠습니까?"-"Do you want to issue a smart card?"
        TDS_MSG_FPCARD1 = 6730, //발급할 카드를 준비하시고 [시작]버턴을 눌러주십시오."-"Please prepare a smart card and press [start] button"
        TDS_MSG_FPCARD2 = 6735, //지문카드를 발급기에 가까이 대어 주십시오."-"Please access the smart card closely to the writer"
        TDS_MSG_FPCARD3 = 6740, //지문카드 발급중입니다. 카드를 떼지 마십시오."-"It has been issuing the smart card, do not remove it"
        TDS_MSG_FPCARD4 = 6745, //지문카드가 발급 되었습니다."-"The card is completely issued"
        TDS_MSG_FPCARD5 = 6750, //지문카드 발급 실패.!!! 다시 발급 받으십시오."-"Failed to issue the smart card!!! please try it again"
        TDS_MSG_SEARCH_CONDITION = 6755, //조회할 기록에 대한 조건을 설정하여 주십시오.!!!"-"Please set conditions to search log data"
        /// <summary>
        /// 작업중입니다. 잠시만 기다려 주십시요!!!"-"Working. Please wait for a while"
        /// </summary>
        TDS_MSG_PLEASEWAIT = 6760,
        TDS_MSG_RELOGON = 6765, //인증서버와 접속이 해지되었습니다. \n  재접속하시겠습니까?"-"The network is disconnected, are you willing to reconnect?"
        /// <summary>
        /// 이미 등록된 ID입니다. 새로운 ID를 입력하여 주세요"-"The ID is already registered. Please input new ID"
        /// </summary>
        TDS_MSG_IDDUPLICATE = 6770,
        /// <summary>
        /// 이미 등록된 ID입니다. 새로운 ID를 입력하여 주세요"-"The ID is already registered. Please input new ID"
        /// </summary>
        TDS_MSG_UNIQUEIDDUPLICATE = 6771,
        /// <summary>
        /// 정말로 종료하시겠습니까?"-"Are you sure to close the program?"
        /// </summary>
        TDS_MSG_CONFIRM_EXIT = 6775,

        TDS_SVR_CONNECTED = 6830, //이미 인증서버와 연결되어 있습니다."-"It has already connected to the authentication server"
        TDS_SVR_DISCONNECT = 6835, //인증서버와 접속을 해지하였습니다."-"Disconnected to the authentication server"

        TDS_CARDLAYOUT_SETOK = 6890, //새로운 카드 레이아웃을 설정하였습니다.!!!"-"Completed a new card lay out"
        TDS_CARDLAYOUT_SETNG = 6895, //새로운 카드 레이아웃 설정을 실패하였습니다.!!!"-"Failed a new card lay out"
        TDS_INPUT_ID_OR_NAME = 6900, //ID 또는 이름을 입력하세요."-"Input ID or Name."

        TDS_AUDIT_SERVER = 6950, //서버 작업 내역 조회"-"Search the record of server's work"
        TDS_AUDIT_TERMINAL = 6955, //단말 작업 내역 조회"-"Search the record of terminal's work"

        TDS_SETTINGS = 7010, //설정"-"?????"
        TDS_SETDAY = 7015, //평일설정"-"?????"
        TDS_SETHOLIDAY = 7020, //휴일설정"-"?????"
        TDS_SETTIME = 7025, //시간대설정"-"?????"

        TDC_FR_FPLEVEL = 7030, //지문인증레벨"-"?????"
        TDC_FR_ACCESSLEVEL = 7035, //접근레벨"-"?????"
        TDC_FR_ETC = 7040, //기타"-"?????"
        TDC_FR_BASICUSERINFO = 7045, //기본 사용자 정보"-"?????"
        TDC_FR_NETWORKMODE1 = 7050, //자동으로 IP 주소 받기"-"?????"
        TDC_FR_NETWORKMODE2 = 7055, //다음 IP 주소 사용"-"?????"

        TDS_WEEK = 7100,
        TDS_DAY_OF_WEEK = 7105,
        TDC_ST_SUN = 7110, //일요일"-"?????"
        TDC_ST_MON = 7115, //월요일"-"?????"
        TDC_ST_TUE = 7120, //화요일"-"?????"
        TDC_ST_WED = 7125, //수요일"-"?????"
        TDC_ST_THU = 7130, //목요일"-"?????"
        TDC_ST_FRI = 7135, //금요일"-"?????"
        TDC_ST_SAT = 7140, //토요일"-"?????"
        TDC_ST_HOLIDAYS = 7145, //휴일군"-"?????"
        TDC_ST_HOLIDAY = 7150, //휴일"-"?????"
        TDC_ST_HOLIDAY1 = 7155, //휴일1"-"?????"
        TDC_ST_HOLIDAY2 = 7160, //휴일2"-"?????"
        TDC_ST_HOLIDAY3 = 7165, //휴일3"-"?????"
        TDC_ST_TIMEZONE1 = 7170, //시간대1"-"?????"
        TDC_ST_TIMEZONE2 = 7175, //시간대2"-"?????"
        TDC_ST_TIMEZONE3 = 7180, //시간대3"-"?????"
        TDC_ST_TIMEZONE4 = 7185, //시간대4"-"?????"
        TDC_ST_TIMEZONE5 = 7190, //시간대5"-"?????"
        TDC_ST_TIMEZONE6 = 7195, //시간대6"-"?????"
        TDC_ST_TIMEZONE7 = 7200, //시간대7"-"?????"
        TDC_ST_TIMEZONE8 = 7205, //시간대8"-"?????"
        TDC_ST_TIMEZONE9 = 7210, //시간대9"-"?????"
        TDC_ST_TIMEZONE10 = 7215, //시간대10"-"?????"
        TDC_ST_TIMEZONE11 = 7216, //시간대11"-"?????"
        TDC_ST_TIMEZONE12 = 7217, //시간대12"-"?????"

        TDC_ST_ANTIPASSBACKLEVEL = 7225, //안티페스백"-"?????"
        TDC_ST_LIMITEDLEVEL = 7230, //인증제한"-"?????"
        TDC_ST_IDLENGTH = 7235, //사용자ID 길이(1..8)"-"?????"
        TDC_ST_USERKEY = 7240, //입력 ID 구분"-"?????"
        TDC_ST_TERMINALIP = 7245, //단말기 IP"-"?????"
        TDC_ST_SUBNETMASK = 7250, //서브넷마스크"-"?????"
        TDC_ST_GATEWAY = 7255, //게이트웨이"-"?????"
        TDS_AUTHMODE = 7260, //인증모드"-"?????"
        TDS_OPMODE = 7265, //운영모드"-"?????"
        TDS_PRTTEXT = 7270, //텍스트 출력"-"?????"
        TDC_ST_SETLOCK = 7275, //잠금설정"-"?????"
        TDC_ST_SETOPEN = 7280, //열림설정"-"?????"
        TDC_ST_STATEMENT = 7285, //현재 설정을 다음과 같이 적용합니다."-"?????"
        //	TDC_ST_HOLIDAYTYPE	=		7290	, //휴일타입"-"?????"
        TDC_ST_CLIENTSTATUS = 7295, //클라이언트 상태"-"?????"
        TDC_ST_TERMINALSTATUS = 7300, //단말기 상태"-"?????"
        TDC_ST_ACCESSLOGSTATUS = 7305, //인증 기록 상태"-"?????"
        TDC_ST_CARDLAYOUT = 7310, //등록된 지문카드 레이아웃"-"?????"
        TDC_ST_CARDLIST = 7315, //발행된 카드 리스트"-"?????"
        TDS_TIMEZONE = 7320,
        TDS_ACCESSTIME = 7325,
        TDS_ACCESSAREA = 7330,
        TDS_ACCESSGROUP = 7335,
        TDS_TITLE_SETTIMEZONE = 7370, //타임존 설정"-"?????"
        TDS_TITLE_CONNECTSERVER = 7375, //인증서버 접속"-"?????"
        TDS_TITLE_GETUSERFROMFILE = 7380, //사용자 가져오기"-"?????"
        TDS_TITLE_GETLOGFROMFILE = 7381, //사용자 가져오기"-"?????"
        TDS_TITLE_ISSUECARD = 7385, //스마트카드 발급"-"?????"
        TDS_TITLE_CHANGEMASTERPW = 7390, //마스터 비밀번호 변경"-"?????"
        TDS_TITLE_REGMASTERPW = 7395, //마스터 비밀번호 등록"-"?????"
        TDS_TITLE_ISSUEFPCARD = 7400, //지문 카드 발행"-"?????"

        TDC_CHK_NOUSER = 7455, //새로운 사용자 가져오기"-"?????"
        TDC_CHK_OVERWRITE = 7460, //모든 사용자 다시 가져오기"-"?????"
        TDC_CHK_USEVOICE = 7465, //음성사용"-"?????"
        TDC_CHK_AUTOENTER = 7470, //자동엔터키사용"-"?????"
        TDC_CHK_LOGTYPE = 7475, //모든 로그"-"?????"

        TDC_TLOG_CLASS0 = 7501, //모든 로그 보기"-"?????"
        TDC_TLOG_CLASS1 = 7502, //단말기 상태"-"?????"
        TDC_TLOG_CLASS2 = 7503, //출입문 상태"-"?????"
        TDC_TLOG_CLASS3 = 7504, //사용자 조작"-"?????"
        TDC_TLOG_CLASS4 = 7505, //상황 감지"-"?????"
        TDC_TLOG_CLASS5 = 7506, //외부 신호"-"?????"
        TDC_TLOG_CLASS6 = 7507, //외부 신호"-"?????"
        TDC_TLOG_DETAIL00 = 7510, //미정의 로그"-"?????"
        /// <summary>
        /// 단말기 단절"-"Terminal Disconnected"
        /// </summary>
        TDC_TLOG_DETAIL11 = 7511,
        /// <summary>
        /// 단말기 연결"-"Terminal Connected"
        /// </summary>
        TDC_TLOG_DETAIL12 = 7512,
        /// <summary>
        /// 단말기 잠김"-"Terminal Locked"
        /// </summary>
        TDC_TLOG_DETAIL13 = 7513,
        /// <summary>
        /// 단말기 해제"-"Terminal Unlocked"
        /// </summary>
        TDC_TLOG_DETAIL14 = 7514,
        /// <summary>
        /// 단말기 분리"-"Terminal Tamper"
        /// </summary>
        TDC_TLOG_DETAIL15 = 7515,
        /// <summary>
        /// 단말기 결합"-"Terminal Attached"
        /// </summary>
        TDC_TLOG_DETAIL16 = 7516,
        /// <summary>
        /// 단말기 폐쇄 - Terminal Lockdowned
        /// </summary>
        TDC_TLOG_DETAIL17,
        /// <summary>
        /// 출입문 열림"-"Door Open"
        /// </summary>
        TDC_TLOG_DETAIL21 = 7521,
        /// <summary>
        /// 출입문 닫힘"-"Door Close"
        /// </summary>
        TDC_TLOG_DETAIL22 = 7522,
        /// <summary>
        /// 출입문 해정"-"Door Unlock"
        /// </summary>
        TDC_TLOG_DETAIL23 = 7523,
        /// <summary>
        /// 출입문 시정"-"Door Locked"
        /// </summary>
        TDC_TLOG_DETAIL24 = 7524,
        TDC_TLOG_DETAIL25 = 7525, //강제 침입"-"Door Forced"
        TDC_TLOG_DETAIL26 = 7526, //문열림 방치"-"Door Not Closed"
        TDC_TLOG_DETAIL27 = 7527, //도어락 정상"-"Lock Restored"
        TDC_TLOG_DETAIL28 = 7528, //도어락 장애"-"Lock Error"
        TDC_TLOG_DETAIL29 = 7529, //문상태 미감시"-"Not Monitoring"
        TDC_TLOG_DETAIL31 = 7531, //출입문 원격 개방"-"Remote Door Open"
        TDC_TLOG_DETAIL32 = 7532, //출입문 원격 해정"-"Remote Door Unlock"
        TDC_TLOG_DETAIL33 = 7533, //출입문 원격 시정"-"Remote Door Lock"
        TDC_TLOG_DETAIL41 = 7541, //화재 감지 시작"-"?????"
        TDC_TLOG_DETAIL42 = 7542, //화재 감지 종료"-"?????"
        TDC_TLOG_DETAIL43 = 7543, //패닉 감지 시작"-"?????"
        TDC_TLOG_DETAIL44 = 7544, //패닉 감지 종료"-"?????"
        TDC_TLOG_DETAIL45 = 7545, //비상 감지 시작"-"?????"
        TDC_TLOG_DETAIL46 = 7546, //비상 감지 종료"-"?????"
        TDC_TLOG_DETAIL51 = 7551, //외부신호 1 시작"-"?????"
        TDC_TLOG_DETAIL52 = 7552, //외부신호 1 종료"-"?????"
        TDC_TLOG_DETAIL53 = 7553, //외부신호 2 시작"-"?????"
        TDC_TLOG_DETAIL54 = 7554, //외부신호 2 종료"-"?????"
        TDC_TLOG_DETAIL55 = 7555, //외부신호 3 조작"-"?????"
        TDC_TLOG_DETAIL56 = 7556, //외부신호 3 종료"-"?????"
        TDC_TLOG_DETAIL57 = 7557, //외부신호 4 조작"-"?????"
        TDC_TLOG_DETAIL58 = 7558, //외부신호 4 종료"-"?????"

        TDC_FR_LAYOUT = 8010,//"레이아웃 정보" "Layout infomation"
        TDC_ST_CARDSIZE = 8080,//"조합한 카드 데이타 크기" "Size of summary card data"

        TDC_FR_FPINFO = 8120,//"지문 정보" "Fingerprint Info"
        TDC_ST_TEMPLATESIZE = 8130,//"지문 템플릿 크기" "Size of template"
        TDC_ST_TEMPLATECOUNT = 8140,//"지문 템플릿 개수" "Count of template"
        TDC_ST_MINSECTOR = 8150,//"지문 저장에 필요한 최소 섹터 수" "Mininum sector for input"
        TDC_FR_SECTORINFO = 8160,//"섹터 정보" "Sector infomation"
        TDC_ST_SECTORNUM = 8170,//"섹터 번호" "Sector number"
        TDC_ST_SECTORCOUNT = 8180,//"설정된 개수" "Sector count"
        // TDC_ST_LIMITEDLEVEL0	8190//"인증 제한 없음" "Not use"
        TDS_PICTURE_PATH = 8185,//사진 로그 저장 경로

        TDS_MANAGEMENT_MAPIMAGE = 8200, //위치 형상화"-"Map Image management"
        TDS_TITLE_MAPSETTERMINAL = 8201, //단말기 위치 설정"-"Set Terminal Position"
        TDS_TITLE_MAPSETDRAWING = 8202, //도면 위치 설정"-"Set Drawing Position"
        TDS_GETIMAGE = 8203, //이미지 선택" - "Get Image"

        TDS_SELECT_TERMINAL = 8205, //단말기 선택" - "Select terminal"
        TDS_SELECT_DRAWING = 8206, //도면 선택" - "Select drawing"
        TDC_METHOD_SET_DRAWING = 8207, //이미지 위에서 마우스 우측클릭하시면 위치할 도면을 선택할 수 있습니다." - "??????"
        TDC_METHOD_SET_TERMINAL = 8208, //이미지 위에서 마우스 우측클릭하시면 위치할 단말기를 선택할 수 있습니다." - "?????"

        TDC_ITEM_ACCESS = 8210, //출통" - "Access"
        TDC_ITEM_SCHOOL = 8211, //출결" - "School"
        TDC_ITEM_WORK = 8212, //근태" - "Work"
        TDC_ITEM_MEAL = 8213, //식수" - "Meal"

        TDC_TYPE = 8215, //구분" - "Type"
        TDC_REMARK = 8216, //비고" - "Remark"
        TDS_SET_MAPIMAGE = 8220, //맵 이미지를 먼저 지정해 주십시요." - "Please set map image"
        TDS_NOSET_TERMINAL = 8221, //지정된 단말기가 없습니다." - "Please set terminal"

        /// <summary>
        /// 파일 복사를 실패했습니다." - "Fail to File copy."
        /// </summary>
        TDS_FAIL_FILECOPY = 8225,
        TDS_FAIL_FILEOPEN = 8226, //파일 열기를 실패했습니다." - "Fail to File open."
        TDS_FAIL_FILEREAD = 8227, //파일 읽기를 실패했습니다." - "Fail to File read."
        TDS_FAIL_FILEWRITE = 8228, //파일 쓰기를 실패했습니다." - "Fail to File write."

        TDS_DRAWING_INFO = 8230, //도면 등록 정보" - "Registered drawing info"
        TDS_MONITOR_MAPDRAWINGLIST = 8231, //전체 도면 리스트 보기" - "Show whole drawing list."
        TDS_MAPIMAGE_MONITORING = 8232, //위치 형상화 모니터링"-"Map Image Monitoring"

        TDC_ST_DRAWINGLIST = 8233, //전체 도면 리스트" - "Whole Drawing List"
        TDC_ST_DRAWINGIMAGE = 8234, //전체 도면 이미지" - "Whole Drawing Image"
        TDC_ST_TERMINALIMAGE = 8235, //단말기 위치 이미지" - "Terminal Position Image"
        TDC_ST_EVENTLIST = 8236, //이벤트 리스트" - "Event List"

        TDC_MAPCODE = 8240, //도면 코드" - "Map Code"
        TDC_EVENT = 8241, //이벤트" - "Event"
        TDC_SHORTCODE = 8242, //코드" - "Code"
        TDC_FILENAME = 8243, //파일명" - "File Name"

        TDC_TERMINAL_LOCKED = 8250, //단말 잠김" - "Terminal Locked"
        TDC_TERMINAL_UNLOCK = 8251, //잠김 해지" - "Terminal Unlock"
        TDC_DOOR_OPEN = 8252, //출입문 열림" - "Door Open"
        TDC_DOOR_CLOSE = 8253, //출입문 닫힘" - "Door Close"
        TDC_COVER_OPEN = 8254, //커버 열림" - "Cover Open"
        TDC_COVER_CLOSE = 8255, //커버 닫힘" - "Cover Close"

        TDC_SERVER_CLOSED = 8260, //서버 종료" - "Server Closed"
        /// <summary>
        /// 도면 이름" - "Map Name"
        /// </summary>
        TDC_MAP_NAME = 8261,

        TDS_MESSAGE = 8270,    // 메시지
        TDS_MESSAGE_BROADCAST = 8275,  // 공지 사항 전송
        TDS_SET_WORKING_TIME = 9002,
        TDS_SEND_WORKING_TIME = 9005,
        TDS_UNSUPPORTED_FUNCTION = 9035,

        TDM_CAPTURE = 9038,

        TDS_SET_WIEGAND_IN = 9041, //위겐드 입력 설정"
        TDS_SET_WIEGAND_OUT = 9042, //위겐드 출력 설정"
        TDC_READFROMTERMINAL = 9045, //단말기에서 읽음" - "Read from Terminal"
        TDC_SENDTOTERMINAL = 9046, //단말기로 전송" - "Send to Terminal"
        TDS_OVERCOUNT_PARITY = 9050, //Parity 개수가 기준을 초과합니다.(기준:10개)" - ""

        TDS_USER_OVERWRITE = 9055,
        TDS_TEMPLATE_FORMAT = 9060,
        TDS_SAVE_AUTHORIZED_FP = 9065,
        TDS_SAVE_UNAUTHORIZED_FP = 9070,
        TDS_FINGERPRINT_PATH = 9075,

        TDC_MAP_EVENT_LOG = 9100,	 //이벤트 로그 조회"-"????"
        TDS_TOTAL_COUNT = 9500,
        TDS_CUMULATIVE_TOTAL = 9505,

        TDS_GROUP_SHIFT_SETTINGS = 9540,	// 출입그룹 Shift 설정
        TDS_RESERVATION_TIME = 9545,	// 예약 시간
        TDS_BEFORE_GROUP = 9550,	// 변경 전 그룹
        TDS_AFTER_GROUP = 9555,	// 변경 후 그룹
        /// <summary>
        /// 처리완료
        /// </summary>
        TDS_FINISHED = 9560,
        TDS_WAITING = 9565,	// 대기
        TDS_EXCESS_RECORD = 9570,	// 등록 가능한 레코드 개수를 초과 합니다.

        //단말기 옵션 Siren Schedule 관련
        TDC_ST_HOUR = 9580,  //"시"
        TDC_ST_MINUTE = 9581,//"분"
        TDC_ST_DURATION = 9582,  //"지속시간"
        TDC_ST_SECOND = 9583, //"초"
        TDC_ST_CONTENT = 9584,//"내용"
        TDS_EVERYDAY = 9585,//"매일"
        TDS_RELEASE = 9586,  //"해제"
        TDC_OFFHOLIDAY = 9587, //"공휴일제외"
        TDS_SIREN = 9588, //"싸이렌"
        TDS_ALARMTIME = 9589,//"알람시간"

        TDC_TRANS_PICTURE = 9600, //"외부 전송 시 사진 이미지 보냄"

        TDS_LOG_TEMP_RECORD = 9610,	// 임시 기록 조회
        TDS_LOG_TERMINAL_COMMAND = 9620,// 단말기 명령 조회

        TDC_RESET_COLUMN2 = 10001, //<>"

        /// <summary>
        /// "근태 설정(&W)"  "Setting Work(&W)"
        /// </summary>
        TDS_SET_WORK = 10010,
        /// <summary>
        /// "근무 시간 등록"  "Regist Shift"
        /// </summary>
        TDS_REG_WORK_SHIFT = 10011,
        /// <summary>
        /// "근무 형태 등록"  "Regist Work Type"
        /// </summary>
        TDS_REG_WORK_TYPE = 10012,
        /// <summary>
        /// "사원 근태 지정"  "Setting Work Type"
        /// </summary>
        TDS_SET_EMPLOYE_WORK = 10013,

        /// <summary>
        /// "특별 근무 지정"  "Set special Shift"
        /// </summary>
        TDS_SET_SPECIAL_SHIFT = 10021,
        /// <summary>
        /// "사원 근태 처리"  "Exec Work Process"
        /// </summary>
        TDS_EXEC_WORK_PROCESS = 10022,
        /// <summary>
        /// "근태 결과 수정"  "Modify Work Result"
        /// </summary>
        TDS_MODIFY_WORK_RESULT = 10023,
        /// <summary>
        /// "근태 결과 조회"  "Output Work Result"
        /// </summary>
        TDS_OUTPUT_WORK_RESULT = 10024,
        /// <summary>
        /// "근무 현황 조회"  "Output Work State"
        /// </summary>
        TDS_OUTPUT_WORK_STATE = 10025,
        /// <summary>
        /// "제외 기록 조회"  "Output Execpt Record"
        /// </summary>
        TDS_OUTPUT_EXCEPT_RECORD = 10026,
        /// <summary>
        /// "근태 집계 처리"  "Process Summary"
        /// </summary>
        TDS_EXEC_WORK_SUMMARY = 10027,
        /// <summary>
        /// "근태 집계 수정"  "Modify Summary"
        /// </summary>
        TDS_MODIFY_WORK_SUMMARY = 10028,
        TDS_OUTPUT_WORK_SUMMARY = 10029,	//"근태 집계 조회"  "Output Summary"        
        TDS_OUTPUT_STATE_LATE = 10030,	//"지각자 조회"
        TDS_OUTPUT_STATE_LACK = 10031,	//"조퇴자 조회"
        TDS_OUTPUT_STATE_ABSENT = 10032,	//"결근자 조회"

        TDC_MONEYCIPHER = 10041,	//"금액 표시 소수점 자리수"

        TDS_WORK_INFO = 10051,	//"근태 등록 정보"
        TDS_REG_WORK_INFO = 10052,	//"근무 형태 등록 정보"
        TDS_REG_SHIFT_INFO = 10053,	//"근무일 설정 정보"
        TDC_BASICDAY = 10054,	//"근태 기준일"
        TDC_HOLIDAYINFO = 10055,	//"적용 공휴일"
        TDC_HOLIDAYSHIFT = 10056,	//"공휴일 근무"

        TDC_WORKDATE = 10061,	//"근무일자"
        TDC_DAYOFWEEK = 10062,	//"요일"
        TDC_REPEATDATE = 10063,	//"(...)"
        TDC_SHIFTCODE = 10064,	//"근무코드"
        TDC_SHIFTNAME = 10065,	//"근무명칭"
        TDC_WORKCODE = 10066,	//"근태코드"
        TDC_WORKNAME = 10067,	//"근태명칭"
        TDC_SUM_PERIOD = 10068,	//"집계기간"
        TDC_INTIME = 10069,	//"출근시간"
        TDC_OUTTIME = 10070,	//"퇴근시간"
        TDC_LATETIME = 10071,	//"지각시간"
        TDC_LACKTIME = 10072,	//"조퇴시간"
        TDC_EXCEPT_TM1 = 10073,	//"제외시작"
        TDC_EXCEPT_TM2 = 10074,	//"제외종료"
        TDC_EXCEPTTIME = 10075,	//"제외시간"
        TDC_EXCEPT_TYPE0 = 10076,	//"외출"
        TDC_EXCEPT_TYPE1 = 10077,	//"중퇴"

        TDS_REG_PAYMONEY = 10081,	//"근태 지급액 등록"
        TDC_PAYUNIT0 = 10082,	//"시간 단위"
        TDC_PAYUNIT1 = 10083,	//"30분 단위"
        TDC_PAYUNIT2 = 10084,	//"15분 단위"
        TDC_PAYUNIT3 = 10085,//"10분 단위"
        TDC_PAYUNIT4 = 10086,	//"1분 단위"
        TDS_PAYUNIT = 10087,	//"지급액 정산 단위"
        TDS_MONEY = 10088,	//"근무시간 별 지급액"

        TDC_SHIFTTYPE0 = 10091,	//"근무시간 지정없음"
        TDC_SHIFTTYPE1 = 10092,	//"고정시간 지정([시간1] ~ [시간2])"
        TDC_SHIFTTYPE2 = 10093,	//"출근부터 퇴근까지의 모든시간"
        TDC_SHIFTTYPE3 = 10094,	//"출근 후 [시간1]부터 [시간2]동안"

        TDC_WT0TIME = 10101,//"지정없음"
        TDC_WT1IN = 10102,	//"기본시작"
        TDC_WT1OUT = 10103,	//"기본종료"
        TDC_WT1LATE = 10104,	//"기본지각"
        TDC_WT1LACK = 10105,	//"기본조퇴"
        TDC_WT1TIME = 10106,	//"기본근무"
        TDC_WT2IN = 10107,	//"조기시작"
        TDC_WT2OUT = 10108,	//"조기종료"
        TDC_WT2LATE = 10109,	//"조기지각"
        TDC_WT2LACK = 10110,	//"조기조퇴"
        TDC_WT2TIME = 10111,	//"조기근무"
        TDC_WT3IN = 10112,	//"연장시작"
        TDC_WT3OUT = 10113,	//"연장종료"
        TDC_WT3LATE = 10114,	//"연장지각"
        TDC_WT3LACK = 10115,	//"연장조퇴"
        TDC_WT3TIME = 10116,	//"연장근무"
        TDC_WT4IN = 10117,//"야간시작"
        TDC_WT4OUT = 10118,	//"야간종료"
        TDC_WT4LATE = 10119,	//"야간지각"
        TDC_WT4LACK = 10120,	//"야간조퇴"
        TDC_WT4TIME = 10121,	//"야간근무"
        TDC_WT5IN = 10122,	//"휴일시작"
        TDC_WT5OUT = 10123,	//"휴일종료"
        TDC_WT5LATE = 10124,	//"휴일지각"
        TDC_WT5LACK = 10125,	//"휴일조퇴"
        TDC_WT5TIME = 10126,	//"휴일근무"
        TDC_WT6IN = 10127,//"초과시작"
        TDC_WT6OUT = 10128,	//"초과종료"
        TDC_WT6LATE = 10129,	//"초과지각"
        TDC_WT6LACK = 10130,	//"초과조퇴"
        TDC_WT6TIME = 10131,	//"초과근무"
        TDC_MONEY = 10132,//"금액"
        TDC_DETAIL = 10133,	//"상세 설정"

        TDC_RANGE_TIME = 10141,	//"당일 근태 처리 구간"
        TDC_LATE_TIME = 10142,	//"지각 처리 시각"
        TDC_LACK_TIME = 10143,	//"조퇴 처리 시각"
        TDC_SHIFT_WORK = 10144,	//"근무 지정"
        TDC_SHIFT_TYPE = 10145,	//"시간 지정"
        TDC_TIME1 = 10146,	//"시간1"
        TDC_TIME2 = 10147,	//"시간2"
        TDC_DETAIL_INOUT = 10148,	//"출퇴근 상세 설정"
        TDC_DETAIL_WORK_SHIFT = 10149,	//"근무 시간 상세 설정"
        TDC_MULTI_RANGE = 10150,	//"다중 출퇴근 구간 적용"
        TDC_SELECT_RANGE = 10151,	//"적용 구간"
        TDC_IGNORE_ABSENT = 10152,	//"결근시 무시함(휴일에 적용)"

        TDC_FROMTO = 10161,	//"∼"
        TDC_PERCENT = 10162,	//"％"
        TDS_SET_INOUT = 10163,	//"출퇴근 지정"
        TDS_SET_WORKTIME = 10164,	//"근무 시간 설정"
        /// <summary>
        /// "기본 설정"
        /// </summary>
        TDS_SET_BASIC = 10165,
        TDS_SET_SCHEDULE = 10166,	//"근무 일정 셋팅"
        TDS_DETAIL_WORKTIME = 10167,	//"근무별 처리 상세 설정"

        TDC_SHIFT_SET1 = 10171,	//"제 1 설정"
        TDC_SHIFT_SET2 = 10172,	//"제 2 설정"
        TDC_SHIFT_SET3 = 10173,	//"제 3 설정"
        TDC_SHIFT_SET4 = 10174,	//"제 4 설정"
        TDC_SHIFT_SET5 = 10175,	//"제 5 설정"

        TDC_SHIFT_AUTOOUT = 10181,	//"구간내 퇴근 부재시 자동 처리"
        TDC_INOUT_MODE = 10182,	//"출퇴근 인증 모드"
        TDC_HOLI_CODE = 10183,	//"적용 공휴일 코드"
        TDC_HOLI_SHIFT = 10184,	//"적용 공휴일 근무"
        TDC_BASIC_DAY = 10185,	//"기준 일자"
        TDC_SPIN_COUNT = 10186,	//"설정 일수"
        TDC_SET_SHIFT = 10187,	//"     근무 지정"
        TDC_DIRECT_INPUT = 10188,	//"입력"

        TDC_PROCESS = 10201,	//"처 리"
        TDC_SET = 10202,	//"설 정"
        TDC_SAVE = 10203,	//"저 장"
        TDC_CANCEL = 10204,	//"취 소"
        TDC_CLOSE = 10205,	//"닫 기"

        TDC_SUMMARY_DATE = 10211,	//"집계 일자"
        TDC_WEEK = 10212,	//"주"
        TDC_SEARCH_PERIOD = 10213,	//"조회 기간 지정"
        TDC_SET_PERIOD = 10214,	//"작업 기간 설정"
        TDC_IGNORE_MODIFY = 10215,	//"수정 기록 무시함"
        TDC_AUTO_RECORD = 10216,	//"자동 기록 생성"

        TDC_SET_WORKTIME = 10221,	//"근태 처리시 상세 설정"
        TDC_SET_SUMMARY = 10222,	//"집계 처리시 상세 설정"
        TDC_AUTO_IN = 10223,	//"출근 자동 생성"
        TDC_AUTO_OUT = 10224,	//"퇴근 자동 생성"
        TDC_EXCEPT_TIME = 10225,	//"고정 제외 시간 설정"
        TDC_EXCEPT_EXIT = 10226,	//"외출 시간 제외"
        TDC_EXCEPT_RTN_MODE = 10227,	//"복귀 모드"
        TDC_EXCEPT_OUT = 10228,	//"중퇴 시간 제외"
        TDC_EXCEPT_IN_MODE = 10229,	//"출근 모드"
        TDC_EXCEPT_RECORD = 10230,	//"기록 제외 시간 설정"
        TDC_EXCEPT1_TIME = 10231,	//"제외 1"
        TDC_EXCEPT2_TIME = 10232,	//"제외 2"
        TDC_EXCEPT3_TIME = 10233,	//"제외 3"
        TDC_EXCEPT4_TIME = 10234,	//"제외 4"
        TDC_EXCEPT5_TIME = 10235,	//"제외 5"
        TDC_SET_MULTI_RANGE = 10236,	//"다중 출퇴근 구간 설정"
        TDC_RANGE0 = 10237,	//"전체구간"
        TDC_RANGE1 = 10238,	//"구간 1"
        TDC_RANGE2 = 10239,	//"구간 2"
        TDC_RANGE3 = 10240,	//"구간 3"
        TDC_RANGE4 = 10241,	//"구간 4"

        TDC_TIME_UNIT = 10251,	//"시간 산출 단위"
        TDC_TIME_MIN = 10252,	//"최소 시간"
        TDC_TIME_MAX = 10253,	//"최대 시간"
        TDC_TIME_RATE = 10254,	//"시간 할증"
        TDC_TIME_UNIT0 = 10255,	//"분단위 모두적용"
        TDC_TIME_UNIT1 = 10256,	//"10분단위 버림"
        TDC_TIME_UNIT2 = 10257,	//"10분단위 반올림"
        TDC_TIME_UNIT3 = 10258,	//"30분단위 버림"
        TDC_TIME_UNIT4 = 10259,	//"30분단위 반올림"
        TDC_TIME_UNIT5 = 10260,	//"시간단위 버림"
        TDC_TIME_UNIT6 = 10261,	//"시간단위 반올림"


        TDC_ADD_TIME = 10271,	//"추가 시간"
        TDC_ADDTIME_CONDI = 10272,	//"추가 조건 최소 근무시간"
        TDC_DEL_TIME = 10273,	//"공제 시간"
        TDC_DELTIME_CONDI = 10274,	//"공제 조건 최소 근무시간"
        TDC_ADD_SUM = 10275,	//"집계시 추가 시간"
        TDC_ADDSUM_CONDI = 10276,	//"추가 조건 최소 근무일수"
        TDC_DEL_SUM = 10277,	//"집계시 공제 시간"
        TDC_DELSUM_CONDI = 10278,	//"공제 조건 최소 근무일수"
        TDC_SUM_MIN = 10279,	//"집계 최소 시간"
        TDC_SUM_MAX = 10281,	//"집계 최대 시간"
        TDC_SUM_TRANS = 10282,	//"집계 시간 다른 근무시간에 합산"
        TDC_SET_WORK = 10283,	//"근태 지정"

        TDS_INPUT_ERROR = 10291,	//"입력오류!"
        TDS_ERROR_MONEY = 10292,	//"금액을 바르게 입력하십시오.!!!"
        TDS_TIME_SAMPLE = 10293,	//"시간입력 예 : 하루전[-22:40], 해당일[ 17:30], 다음날[+08:20]"
        TDS_TIME_SAMPLE1 = 10294,	//"입력 예 : 하루전[-22:40], 해당일[ 17:30], 다음날[+08:20]"
        TDS_TIME_SAMPLE2 = 10295,	//"입력 예 : 분만표시[30],[150], 시분표시[00:30],[02:30]"
        TDS_ERROR_TIME = 10296,	//"시간을 바르게 입력하십시오.!!!"
        TDS_ERROR_RANGE = 10297,	//"시작시간은 종료시간보다 이전이어야 합니다.!!!"
        TDS_OUTOF_AREA = 10298,	//"시간 지정이 가능한 범위를 벗어납니다.!!!"
        TDS_INPUT_SHIFT = 10299,	//"근무 코드를 바르게 입력하십시오.!!!"

        TDC_SET_MODE0 = 10301,	//"모든 기록 인정"
        TDC_SET_MODE1 = 10302,	//"출퇴근 기록만 인정"
        TDC_SET_MODE2 = 10303,	//"복귀 기록만 인정"
        TDC_SET_MODE3 = 10304,	//"출근 기록만 인정"
        TDC_DATE = 10305,	//"일"
        TDC_NONE_DEFINE = 10306,	//"미지정"

        TDC_DAYOFWEEK0 = 10310,	//"일"
        TDC_DAYOFWEEK1 = 10311,	//"월"
        TDC_DAYOFWEEK2 = 10312,	//"화"
        TDC_DAYOFWEEK3 = 10313,	//"수"
        TDC_DAYOFWEEK4 = 10314,	//"목"
        TDC_DAYOFWEEK5 = 10315,	//"금"
        TDC_DAYOFWEEK6 = 10316,	//"토"

        TDC_STARTDATE = 10321,	//"시작일"
        TDC_CODE2 = 10322,	//"코드"
        TDS_SELECT_SHIFT = 10323,	//"근무 코드 선택"
        TDC_ORIGIN_SHIFT = 10324,	//"근태 규정 코드"

        TDC_WORK_CONFIG = 10331,	//"근태 관련 설정"
        TDC_AUTOEXEC_WORK = 10332,//"자동 근태 처리 설정"
        TDC_MONEY_DIGIT = 10333,	//"금액 표시 소숫점 자리수"
        TDC_TIME_SHAPE = 10334,	//"시간 표시 형태"
        TDC_TIME_SHAPE0 = 10335,	//"시분 형태"
        TDC_TIME_SHAPE1 = 10336,	//"숫자 형태"
        TDC_SUMPERIOD_TYPE = 10337,//"집계 기간 단위"
        TDC_SUMPERIOD_TYPE0 = 10338,	//"월 단위"
        TDC_SUMPERIOD_TYPE1 = 10339,	//"1주 단위"
        TDC_SUMPERIOD_TYPE2 = 10340,	//"2주 단위"
        TDC_SUMSTART_DAY = 10341,	//"집계 시작일(요일)"
        TDC_LASTDATE_WORKPROC = 10342,	//"마지막 근태 처리일"
        TDC_LASTDATE_WORKSUM = 10343,	//"마지막 집계 처리일"
        TDC_MINUTE_DIGIT = 10344,	//"시간표시 소숫점 자리수"

        TDC_SELECT_EMPLOYE = 10351,	//"사원 선택"
        TDS_ERR_PERIOD = 10352,	//"기간을 올바르게 지정하여 주십시오.!!!"

        TDC_PROC_OK = 10361,	//"완료"
        TDC_PROC_NG = 10362,	//"실패"
        TDC_PROC_NO = 10363,	//"없음"

        TDC_SEARCH_TYPE0 = 10371,	//"전체  기록  조회"
        TDC_SEARCH_TYPE1 = 10372,	//"미완성 기록 조회"
        TDF_SUMMARY_DATE = 10373,	//"yyyy년 MM월"
        TDF_SUMMARY_PRINTDATE = 10374,	//"%04d년 %02d월"

        TDS_SEARCH_CONFIG = 10381,	//"조회 설정"
        TDC_SEARCH_COLUMN = 10382,	//"조회 항목 지정"
        TDC_CONTENT = 10383,	//"항목 내용"
        TDC_RESET = 10384,	//"초기화"
        TDC_MOVE_PREV = 10385,	//"앞으로"
        TDC_MOVE_NEXT = 10386,	//"뒤로"
        TDC_MOVE_TOP = 10387,	//"맨앞으로"
        TDC_MOVE_BOTTOM = 10388,	//"맨뒤로"
        TDC_OBLIGATORY = 10389,	//"필수"

        TDS_FAIL_PROCESS = 10401,	//"작업을 완료하지 못하였습니다.!!!"
        /// <summary>
        /// "필수 항목은 반드시 체크되어야 합니다.!!!"
        /// </summary>
        TDS_CHECK_OBLIGATORY = 10402,
        TDS_ERROR_OBLIGATORY = 10403,	//"필수 항목이 출력되지 않았습니다.!!!"
        TDS_ERROR_CONTENT = 10404,	//"수정 항목의 입력값 오류입니다.!!!"

        /// <summary>
        /// "근태 결과 전송"
        /// </summary>
        TDS_TRANS_WORK_RESULT = 10501,
        TDC_TRANS = 10502,	//"전 송"
        TDC_TRANS_DATA = 10503,	//"전송 자료"
        TDC_TRANS_DATA0 = 10504,	//"근태결과 전송"
        TDC_TRANS_DATA1 = 10505,	//"근태집계 전송"
        TDC_TRANS_DATA2 = 10506,	//"제외기록 전송"
        TDS_NONE_TRANS_DATA = 10510,	//"전송할 자료가 없습니다.!!!"

        TDS_EMERGENCY_REALSE = 10520,	//"단말기 상황 해제"
        TDC_SET_FIRE = 10521,	//"화재 상황시 단말기 제어"
        TDC_SET_PANIC = 10522,	//"패닉 상황시 단말기 제어"
        TDC_SET_CRISIS = 10523,	//"비상 상황시 단말기 제어"
        TDC_CONTROL_RANGE = 10524,	//"제어 범위"
        /// <summary>
        /// "출입문 개방"
        /// </summary>
        TDC_DOORS_OPEN = 10525,
        TDC_ALARM_ON = 10526,	//"알람 발생"
        TDC_EMERENCY_FINISH = 10527,	//"상황 종료시 제어 자동 종료함"
        TDC_CONTROL_RANGE0 = 10528,	//"단말기 제어 없음"
        TDC_CONTROL_RANGE1 = 10529,	//"사업장 단말기 제어"
        TDC_CONTROL_RANGE2 = 10530,	//"전체 단말기 제어"
        TDC_TLOG_DETAIL49 = 10531,	//"수동 상황 해제"-"?????"

        TDS_MAIL_OPTION_SETTING = 10541,	//"메일 환경 설정"-"Mail Environment"
        TDS_MAIL_CONFIG_CHANGED = 10542,	//"메일 설정값이 변경되었습니다."-"Mail configuration is changed."
        TDS_USE_MAIL_SERVICE = 10543,	//"메일 서비스 사용함"-"????"
        TDC_MAIL_CONFIG = 10544,	//"메일 설정 값"-"????"
        TDC_MAIL_SERVER = 10545,	//"메일 서버"-"????"
        TDC_MAIL_PORT = 10546,	//"메일 포트"-"????"
        TDC_MAIL_ID = 10547,	//"접속 ID"-"????"
        TDC_MAIL_PWD = 10548,	//"비밀 번호"-"????"
        TDC_MAIL_SENDER = 10549,	//"표시 이름"-"????"
        TDC_MAIL_FROM = 10550,//"보낸 사람"-"????"
        TDC_MAIL_TO = 10551,	//"받는 사람"-"????"
        TDC_MAIL_CC = 10552,	//"수신 참조"-"????"
        TDC_MAIL_BCC = 10553,	//"숨은 참조"-"????"
        TDC_MAIL_SELECT = 10554,	//"메일 항목"-"????"
        TDC_MAIL_TEST_SUBJECT = 10555,	//"테스트 메일입니다.(메일 설정값 변경)"-"This is test mail.(Mail configuration is changed)"

        // PEOPLE COUNT Releated Define. 2010-11-10 changed by jwlee
        TDS_REALTIME_CHART = 10600,
        TDS_VISITOR_TREND = 10605,
        TDS_ANNUAL_TREND = 10610,
        TDS_ANNUAL_COMPARISON = 10615,
        TDS_BRANCH_COMPARISON = 10620,
        TDS_SUMMARY_CHART = 10625,
        TDS_PEROID_SUMMARY_CHART = 10630,
        TDS_RAW_DATA = 10635,
        TDS_HOURLY_TRAFFIC = 10640,
        TDS_DAILY_TRAFFIC = 10645,
        TDS_WEEKLY_TRAFFIC = 10650,
        TDS_MONTHLY_TRAFFIC = 10655,
        TDS_ANNUAL_TRAFFIC = 10660,
        TDS_TRAFFIC_AVERAGE = 10665,
        TDS_DAILY_SUMMARY = 10670,
        TDS_WEEKLY_SUMMARY = 10675,
        TDS_MONTHLY_SUMMARY = 10680,
        TDS_ANNUAL_SUMMARY = 10685,
        TDS_PERIOD_SUMMARY = 10690,
        TDS_HOURLY_REPORT = 10695,
        TDS_DAILY_REPORT = 10700,
        TDS_WEEKLY_REPORT = 10705,
        TDS_MONTHLY_REPORT = 10710,
        TDS_ANNUAL_REPORT = 10715,
        TDS_COUNT = 10720,
        TDS_HOUR = 10725,
        TDS_DAY = 10730,
        TDS_WEEK_2 = 10735,
        TDS_MONTH = 10740,
        TDS_DAYOFWEEK = 10745,
        TDS_AVERAGE = 10750,
        TDS_MAX = 10755,
        TDS_MIN = 10760,
        TDS_PEOPLECOUNT_BLANCH = 10761,
        TDS_PEOPLECOUNT_ZONE = 10762,
        TDS_PEOPLECOUNT_ROI = 10763,
        TDS_PEOPLECOUNT_ROI_SELECTSCREENMODE = 10764,
        TDS_PEOPLECOUNT_CHANNEL = 10765,
        TDS_PEOPLECOUNT_TERMINAL = 10766,
        TDS_PEOPLECOUNT_PROCESSTOTALSUM = 10767,

        // 카드 시리얼 번호 관련 텍스트
        TDS_SERIAL_TYPE = 10800, //시리얼 번호 형식", "Serial Number Type"
        TDC_SERIAL_TYPE0 = 10801, //Hex String"
        TDC_SERIAL_TYPE1 = 10802, //Decimal String"
        TDC_SERIAL_TYPE2 = 10803, //3,5 Decimal"

        /// <summary>
        /// "[%s : %s] 이 사용자가 서버 옵션을 변경하였습니다. 프로그램을 다시 시작하여 주십시요!!!"
        /// </summary>
        TDF_CHANGE_SERVER_CONFIG_RESTART,
        TDF_CHANGE_SERVER_CONFIG = 10810,
        TDF_CHANGE_MAIL_CONFIG = 10811,	//"[%s : %s] 이 사용자가 메일 옵션을 변경하였습니다."

        TDC_DOOR_CTRL = 10812,	//"출입문 원격제어"-"Door remote control"
        TDC_DOOR_CTRL0 = 10813,	//"모든 기능 사용 허용"-"Allow all function"
        TDC_DOOR_CTRL1 = 10814,	//"모든 기능 사용 막음"-"Not allow any function"
        TDC_DOOR_CTRL2 = 10815,	//"출입문 개방만 허용함"-"Allow only door open"
        TDC_REMOTE_CONTROL = 10816,	//"원격제어"-"Remote"

        TDS_SET_INOUT_CONFIG = 10820, //출퇴근 기준 설정"-"Set InOut Config"
        TDS_OUTPUT_INOUT_RESULT = 10821, //출퇴근 결과 출력"-"Output InOut Result"
        TDC_WORKTIME = 10822, //근무시간"-"WorkTime"

        TDC_USERFILE_DOWNLOAD = 10825, //사용자 파일 전송"-"Download customized file"
        TDC_FILE_TYPE = 10826, //파일 구분"-"File type"
        TDC_FILE_PATH = 10827, //파일 지정"-"File path"
        TDC_TEXT_DEFINED_FILE = 10828, //텍스트 정의 파일(.csv)"-"Defined Text File(.csv)"
        TDC_BACKGROUND_FILE = 10829, //배경 이미지 파일(.jpg)"-"Backgroud image file(.jpg)"
        TDC_SUCCESS_VOICE_FILE = 10830, //성공시 음성 파일(.wav)"-"Success voice file(.wav)"
        TDC_FAIL_VOICE_FILE = 10831, //실패시 음성 파일(.wav)"-"Fail voice file(.wav)"
        TDS_MISMATCH_FILE_TYPE = 10832, //지정된 파일이 파일 구분에 맞지 않습니다.!!!"-"The assigned file does not match the file type."
        TDS_TOOLONG_FILE_NAME = 10833, //전송하기 너무 긴 파일 이름입니다.(최대 15자임)"-"To transfer a file name is too long.(Max 15 chars)"
        TDS_NODATA_PROCESS = 10834, //처리할 자료가 없습니다."-"There is no data for processing."

        TDC_MAKE_LOG_FILE = 10840, //로그 파일 생성"-"Make log file"
        TDC_MERGE_LOG_FILE = 10841, //로그 파일 병합"-"Merge log file"
        TDC_CREATE = 10842, //생성"-"Create"
        TDC_MERGE = 10843, //병합"-"Merge"
        TDS_BIG_PERIOD_31 = 10845,	//"기간 지정이 처리하기에 너무 큽니다.(최대 31일)"-"Error Period to Large.(Max 31 days)"
        TDS_BIG_PERIOD_99 = 10846,	//"기간 지정이 처리하기에 너무 큽니다.(최대 99일)"-"Error Period to Large.(Max 99 days)"
        TDS_BIG_PERIOD_366 = 10847,	//"기간 지정이 처리하기에 너무 큽니다.(최대 366일)"-"Error Period to Large.(Max 366 days)"
        TDS_CONFIRM_MODIFIED_FILE = 10848,	//"해당 자료는 수정되어 졌습니다. 그대로 반영하시겠습니까?"-"This data is modified. Do you accept?"
        /// <summary>
        /// "파일 형식이 맞지 않습니다."-"This file is mismatch format."
        /// </summary>
        TDS_MISMATCH_FILE_FORMAT = 10849,	
        TDC_USER_MESSAGE = 10850,	//"사용자 구문"-"User Message"

        TDC_CUSTOMIZED = 10851,	//"커스트마이징된 기능 적용"-"Apply customized features"

        TDC_MANAGEMENT_BLACKLIST = 10852,	//"블랙리스트 관리"-"Blacklist management"
        TDS_BLACKLIST_INFO = 10853,	//"블랙리스트 정보"-"Registered blacklist info"
        TDC_CHANGE_BLACKLIST = 10854,	//"블랙리스트 전환"-"Set blacklist"
        TDC_BLACKLIST_RELEASE = 10855,	//"블랙리스트 해제"-"Blacklist release"
        TDC_BLACKLIST_DELETE = 10856,	//"블랙리스트 삭제"-"Blacklist delete"
        TDC_SET_BLACKLIST = 10857,	//"블랙리스트 관리 함"-"use blacklist management"
        TDC_BLACKLIST_ATTEMPT = 10858,	//"블랙리스트 인증시도"-"Blacklist attemps authentication"
        /// <summary>
        /// "자릿수 설정"-"Set cipher"
        /// </summary>
        TDC_SET_CIPHER = 10859,
        TDS_CONFIRM_BLACKLIST = 10860,	//"해당 사용자를 블랙리스트로 전환하시겠습니까?"-"Are you sure that this user change to blacklist?"
        TDS_CONFIRM_RELEASE = 10861,	//"해당 사용자를 블랙리스트에서 해제하시겠습니까?"-"Are you sure that this user release from blacklist?"
        TDC_UNIQUE_NUMBER = 10862, //고유번호"-"Unique Number"

        /// <summary>
        /// 유사지문 정보(ID: %s, 이름: %s, 지문: %s)"-"Similar FP(ID: %s, Name: %s, FP: %s)"
        /// </summary>
        TDF_SAMEFP_INFO = 10863,
        /// <summary>
        /// 블랙리스트로 지정된 사람의 지문입니다.!!!"-"This is fingerprint of blacklist.!!!"
        /// </summary>
        TDS_BLACKLIST_FP = 10864,
        /// <summary>
        /// 블랙리스트 지문정보(ID: %s, 이름: %s, 지문: %s)"-"Blacklist Info(ID: %s, Name: %s, FP: %s)"
        /// </summary>
        TDF_BLACKLIST_FPINFO = 10865,
        /// <summary>
        /// 블랙리스트로 지정된 사람의 카드입니다.!!!"-"This is card of blacklist.!!!"
        /// </summary>
        TDS_BLACKLIST_CARD = 10866,
        /// <summary>
        /// 블랙리스트 카드정보(ID: %s, 이름: %s, 카드: %s)"-"Blacklist Info(ID: %s, Name: %s, CARD: %s)"
        /// </summary>
        TDF_BLACKLIST_CARDINFO = 10867,

        TDC_PROPERTY = 10870, //속성"-"Property"

        TDC_BLACKLIST_MODIFY = 10871,//"블랙리스트 수정"-"Blacklist Modify"
        TDS_CONFIRM_DELETE = 10872, //삭제 확인"-"Confirm delelte"
        TDS_CONF_DEL_BLACKLIST = 10873, //선택된 블랙리스트를 모두 삭제하시겠습니까?"-"Are you sure to delete the selected blacklist?"

        TDC_MOVIE_FILE = 10874, //동영상 파일(.mp4)"-"Movie File(.mp4)"
        TDC_ACCESS_SHIFT_SCHEDULE = 10875, //출입 변경 스케줄"-"Access Shift Schedule"
        TDS_EXIST_SHIFT_SCHEDULE = 10876, //해당 출입그룹의 Shift 일정이 이미 존재합니다.!!!"-"Shift schedule of the access group is already existed.!!!"
        TDS_NONE_SHIFT_SCHEDULE = 10877, //해당 출입그룹의 Shift 일정이 존재하지 않습니다.!!!"-"Shift schedule of the access group is not existed.!!!"
        TDS_SELECT_ACCESS_GROUP = 10878, //변경할 출입그룹을 바르게 선택하십시오.!!!"-"Select the right to change the access group.!!!"
        TDS_INPUT_ACCESS_GROUP = 10879, //출입 변경될 일정의 코드를 바르게 입력하십시오.!!!"-"Enter access group code for schedule.!!!"
        TDC_SET_ACCESS_GROUP = 10880, //설정할 출입 그룹"-"Set Access Group"
        TDC_ACCESS_SHIFT_CODE = 10881, //변경 출입 코드"-"Access Shift Code"
        TDC_EXTERNAL_DEVICE = 10882, //외부 장비"-"External Device"
        TDC_DUMMY_READER = 10883, //더미 리더"-"Dummy Reader"
        TDC_OVERCOUNT = 10884, //출입 인원"-"Pass Count"
        TDC_OVER_PEOPLE_PASS = 10885, //출입 인원 초과"-"Over People Enter !!!"

        TDS_OUTPUT_MEAL_HISTORY = 10886,	// 식수기록조회
        TDS_OUTPUT_MEAL_GROUP = 10887,	// 그룹별조회
        TDS_OUTPUT_MEAL_USER = 10888,	// 사원별 조회	
        TDS_MEAL_MANAGEMENT = 10889,	// 식수 관리
        TDC_MEAL = 10890,	// 식사
        TDC_TIMES = 10891,	// 횟수
        TDC_PERIOD = 10892,	// 기간지정
        TDS_SEARCH_ALL2 = 10893,	// 모두 검색
        TDS_SEARCH_GROUP = 10894,// 그룹 검색
        TDS_SEARCH_GATE = 10895,	// 단말기 검색
        TDS_SEARCH_USER = 10896,	// 사용자 검색


        TDS_SET_MEAL = 10897,	// 식수 설정(&M)
        TDS_SET_MEALPAY = 10898,	// 식단가 설정
        TDS_SET_MEALLIMIT = 10899,	// 식수제한 설정

        TDS_SET_MEAL_TIME = 10900,	// 식수시간 설정
        TDS_MEAL_BREAKFAST = 10901,	// 조식
        TDS_MEAL_LUNCH = 10902,	// 중식
        TDS_MEAL_DINNER = 10903,	// 석식
        TDS_MEAL_SNACK = 10904,	// 간식
        TDS_MEAL_LATESNACK = 10905,	// 야식

        TDS_ALL_MEALPAY = 10906,	// 전체 설정
        TDS_EACH_MEALPAY = 10907,	// 개별 설정
        TDS_ONE_MEALPAY = 10908,	// 단일 식단가	
        TDS_MEALPAY_INFO = 10909,	// 식단가 정보
        TDS_MEALTIME_ALL = 10910,	// 단말기별 식수 시간

        TDS_SEARCH_DEPARTMENT = 10911,// 부서검색
        TDS_OUTPUT_MEAL_POST = 10912,// 부서별 조회

        TDS_MEAL_DATE = 10913,	// 식수날짜
        TDS_MEAL_BREAKFAST_COUNT = 10914,	// 조식(건수)
        TDS_MEAL_BREAKFAST_AMOUNT = 10915,	// 조식(금액)
        TDS_MEAL_LUNCH_COUNT = 10916,	// 중식(건수)
        TDS_MEAL_LUNCH_AMOUNT = 10917,	// 중식(금액)
        TDS_MEAL_DINNER_COUNT = 10918,	// 석식(건수)
        TDS_MEAL_DINNER_AMOUNT = 10919,	// 석식(금액)
        TDS_MEAL_SNACK_COUNT = 10920,	// 간식(건수)
        TDS_MEAL_SNACK_AMOUNT = 10921,	// 간식(금액)
        TDS_MEAL_LATESNACK_COUNT = 10922,	// 야식(건수)
        TDS_MEAL_LATESNACK_AMOUNT = 10923,	// 야식(금액)
        TDS_MEAL_TOTAL_COUNT = 10924,	// 합계(건수)
        TDS_MEAL_TOTAL_AMOUNT = 10925,	// 합계(금액)
        TDS_MEAL_TOTAL = 10926,  // 합계
        TDS_MEAL_ALL_TOTAL = 10927, // 총합계
        TDS_MEAL_FOUND_COUNT = 10928,// 검색 건수
        TDS_MEAL_COUNT = 10929,	// 식수 건수
        TDS_MEAL_AMOUNT = 10930,	// 식수 금액
        TDS_MEAL_ADD_CODE = 10931,	// 끼니코드 추가
        TDS_MEAL_ADD_MEALCODE = 10932,	// 식수코드 추가
        TDS_MEAL_MEAL_INFO = 10933,	// 끼니정보
        TDS_MEAL_MEAL_LIMIT = 10934,	// 끼니제한
        TDS_MEAL_DAY_LIMIT = 10935,	// 일제한
        TDS_MEAL_MONTH_LIMIT = 10936,	// 월제한
        TDS_MEAL_MEAL_TIME = 10937,	// 식수시간
        TDS_FAIL_SETTING = 10938,	// 설정이 실패하였습니다.	
        /// <summary>
        /// 삭제작업이 실패하였습니다.
        /// </summary>
        TDS_FAIL_REMOVE = 10939,

        TDS_FAIL_MEALPAY = 10940,
        TDS_FAIL_MEALTIME = 10941,
        TDS_FAIL_NOT_EXISTS_MEALCODE = 10942,
        TDS_FAIL_PERIOD = 10943,
        TDS_FAIL_MEAL_LIMIT = 10944,
        TDS_FAIL_DAY_LIMIT = 10945,
        TDS_FAIL_MONTH_LIMIT = 10946,
        TDS_COUNTER_ERROR = 10947,	// 피플카운트 센서 이상
        TDS_COUNTER_RECOVERY = 10948,	// 피플카운트 센서 이상
        TDS_TAILGATE_ERROR = 10950,	// Tail Gate

        TDS_TM_PWD_INFO = 10951,	// 단말기 비밀번호 정보
        TDS_RA_PWD_INFO = 10952,	// 원격접속 비밀번호 정보
        TDS_LOGON_LOCKED = 10953,	// 원격 접속 불가능
        TDS_SET_PWD_SECURITY = 10954,	// 비밀번호 보안 설정		
        TDS_PWD_USE_OPTION = 10955,	// 비밀번호 사용 옵션		
        TDS_PWD_INIT = 10956,	// 비밀번호 초기화		
        TDS_PWD_CREATE_OPTION = 10957,	// 비밀번호 생성 옵션		
        TDS_PWD_CHAR_LIMIT = 10958,	// 비밀번호 문자 제한 옵션		
        TDS_PWD_DAY_LIMIT = 10959,	// 비밀번호 사용 일 수		
        TDS_PWD_WRONG_LIMIT = 10960, 	// 인증실패 허용 횟수		
        TDS_PWD_FIRST_CHANGE = 10961,	// 최초 로그온할 때 비밀번호 변경		
        TDS_PWD_INIT_METHOD = 10962,	// 초기화 방법		
        TDS_PWD_INIT_PWD = 10963,	// 초기값		
        TDS_PWD_NA_OLD_PWD = 10964,	// 과거 비밀번호 사용 불가		
        TDS_PWD_NA_DUP_CHAR = 10965, 	// 연속문자 사용 불가		
        TDS_PWD_STRICMP = 10966,	// 영문 대소문자 구분 안함		
        TDS_PWD_NA_SAME_ID = 10967,// ID와 동일 비밀번호 사용 불가		
        TDS_PWD_LENGTH_LIMIT = 10968, 	// 비밀번호 길이 제한		
        TDS_PWD_USE_CHAR_LIMIT = 10969,	// 비밀번호 문자 제한 사용		
        TDS_PWD_OPT_UPPER = 10970,	// 영문 대문자 필수 포함		
        TDS_PWD_OPT_LOWER = 10971,	// 영문 소문자 필수 포함		
        TDS_PWD_OPT_NUMERIC = 10972, 	// 숫자 필수 포함		
        TDS_PWD_OPT_SYMBOL = 10973, 	// 특수문자 필수 포함		
        TDS_PWD_SPECIFIC_VALUE = 10974,	// 지정값
        TDS_INPUT_LENGTH = 10975,	// 원격접속 비밀번호는 %d ~ %d Byte 길이입니다.
        TDS_INPUT_PREV_PWD = 10976,	// 과거 사용하였던 비밀번호는 사용하실 수 없습니다.
        TDS_INPUT_DUP_CHAR = 10977,	// 연속된 문자는 사용하실 수 없습니다.
        TDS_INPUT_SAME_ID = 10978,	// ID와 동일한 비밀번호는 사용하실 수 없습니다.
        /// <summary>
        /// 영문 대문자를 1자 이상 필수 입력해야 합니다.
        /// </summary>
        TDS_INPUT_UPPERCASE = 10979,	
        /// <summary>
        /// 영문 소문자를 1자 이상 필수 입력해야 합니다.
        /// </summary>
        TDS_INPUT_LOWERCASE = 10980,	
        TDS_INPUT_NUMERIC = 10981,	// 숫자를 1자 이상 필수 입력해야 합니다.
        TDS_INPUT_SYMBOL = 10982,	// 특수문자(~!@#$%^&*()_?)를 1자 이상 필수 입력해야 합니다.
        TDS_LOCKED_ACCOUNT = 10983,	// 계정이 잠겼습니다. 관리자에게 문의바랍니다.
        TDS_WRONG_PWD_LOCKED = 10984,	// 비밀번호 %d회 이상 틀렸으므로 계정이 잠겼습니다.
        TDS_CHG_REMOTE_PWD = 10985,	// 원격접속 비밀번호를 변경하십시오.
        TDS_REMAIN_PWD_DATE = 10986,	// 비밀번호 사용 허용기간이 %d일 남았습니다.
        TDS_LAST_LOGON_TIME = 10987,	// 마지막으로 로그온한 시간 
        TDS_PASSWORD_RETRY = 10988,	// 비밀번호 인증시도 가능 횟수가 %d회  남았습니다.

        TDC_DATASAVEPERIOD = 10991,	// 자료 보관 기간
        TDC_ACCESSLOGDAYS = 10992,	// 인증 로그 보관 일수(0..5000)
        TDC_EVENTLOGDAYS = 10993,	// 이벤트 로그 보관 일수(0..5000)
        TDC_CMDDOWNDAYS = 10994,	// 단말기 명령 보관 일수(0..5000)

        TDS_MUST_CHANGE_PWD = 10995,	// 반드시 원격접속 비밀번호를 변경 하셔야 합니다.
        TDS_CHANGE_REMOTE_PWD = 10996,	// 원격접속 비밀번호 변경
        TDS_EMPTY_PASSWORD = 10997,	// 원격접속 비밀번호가 비어있습니다. 관리자에게 문의 바랍니다.
        TDS_WEB_CONTROL = 10998,	// 웹공개범위 설정
        TDS_MOBILE_CONTROL = 10999,	// 모바일 공개 범위 설정
        TDS_ALLOW_ACCESS = 11000,	// 접속 허용
        TDS_DOOR_CONTROL = 11001,	// 출입문 제어
        TDS_INPUT_PWD_LENGTH = 11002,	// 비밀번호 길이를 바르게 입력하세요
        TDC_INCLUDE_AUTH_DATA = 11003,	// 자료 입출력시 인증매체 포함

        TDC_AUTH_PWD = 11004,	// 인증비번
        TDC_CARD = 11005,	// 카드
        TDC_FP = 11006,	// 지문
        TDC_LOGON_PWD = 11007,	// 접속비번

        TDF_OVER_MAXCARD = 11008,	// 최대 카드 등록 개수를 초과합니다.(최대 %d개)

        /// <summary>
        /// 서버에 의해 사용자 정보가 변경되었습니다. 프로그램을 다시 시작하여 주십시오.!!!" - "User information has changed by UNIS_Server. Please restart the program.!!!"
        /// </summary>
        TDS_FAIL_SYNCH_EMPLOYE = 11009,
        TDC_TIME_UNIT7 = 11010, //15분단위 버림" - " < 15"
        TDC_TIME_UNIT8 = 11011, //15분단위 반올림" - " > 15"

        TDS_MSG_OVERCONNECT_SERVER = 11012, //현재 Database에 여러개의 UNIS_Server가 연결되어 있습니다. 관리자에게 문의하여 주십시요.!!!"
        TDF_OVERCOUNT_HOLIDAYS = 11013,	// 최대 공휴일 등록 개수를 초과합니다.!!!(최대 %d개)
        TDS_SEARCH_METHOD_EMPLOYE = 11014, //사용자 인증수단 조회"-"Search User Method"
        TDS_SEARCH_METHOD_VISITOR = 11015, //방문객 인증수단 조회"-"Search Visitor Method"
        TDS_JPEG_PICTURE_PATH = 11016, //사진(Jpeg) 로그 저장 경로"-"Picture(Jpeg) Log file Path"
        TDC_EXCEPT_PASSBACK = 11017, //안티패스백 예외적용"-"Exemption antipassback"
        TDC_ATTACH_PICTURE = 11018, //사진 첨부 함"-"Attach Picture"
        TDC_OCCUR_TIME = 11019, //발생 시간"-"Occurrence Time"
        TDC_TRANS_TIME = 11020, //전송 시간"-"Transmission Time"
        TDC_BLACKLIST_DOWNLOAD = 11021, //블랙리스트 다운로드"-"Blacklist Download"
        TDS_ADDRESS_SAMPLE = 11022, //* 메일주소 예 : <abc1@aaa.com>;<bac2@bbb.net>"-"* Address Sample : <abc1@aaa.com>;<bac2@bbb.net>"
        /// <summary>
        /// 서버 연결 정보 초기화"-"Clear Server Connect Info"
        /// </summary>
        TDC_RESET_SERVER_CONNECT = 11023,
        /// <summary>
        /// 최대 지문 등록 개수 입력 채움(사원용)"-"Enter up to fill max fingerprints(Employee)"
        /// </summary>
        TDC_FILL_FINGER_EMPLOYE = 11024,
        TDS_INSUFFICENT_FINGERPRINT = 11025, //지문 등록 개수가 모자랍니다. 등록 개수를 확인바랍니다." "The number of enrolled fingerprints is not enough. Please check the fingerprint number."
        TDS_DUPLICATE_ENROLL_FINGER = 11026, //중복 등록된 지문이 있습니다.!!!"-"Duplicate fingerprints were enrolled.!!!"
        TDC_DOWN_FPNUM = 11027, //단말기로 다운로드되는 지문 최대개수"-"Max fingerprint for downloading"
        TDC_SHUTDOWN = 11028, //폐쇄"-"Shutdown"
        TDS_SET_TERMINAL_SHUTDOWN = 11029, //단말기 폐쇄 설정"-"Set Terminal Shutdown"
        TDS_RELEASE_TERMINAL_SHUTDOWN = 11030, //단말기 폐쇄 해지"-"Release Terminal Shutdown"

        TDC_INSTALL_TYPE = 11031, //설치 유형"-"Install Type"
        TDC_FIXED = 11032, //고정식"-"Fixed"
        TDC_PORTABLE = 11033, //이동식"-"Portable"

        TDS_FIND_INPUT = 11034, //찾으려는 문구를 입력 후 Enter키를 누르십시오."-"Input the phrase you want to find and press Enter key."
        TDS_FIND_CONTINUE = 11035, //계속 찾으려면 F3(순방향) 또는 Shift_F3(역방향)을 누르세요."-"Press F3(forward) or Shift_F3(reverse) to continue fine."
        TDS_FIND_NOMORE = 11036, //찾는 문구가 더 이상 존재하지 않습니다."-"Find the phrase does not exist anymore."

        /// <summary>
        /// "기간별 근태 조회"  "Output Period Result"
        /// </summary>
        TDS_OUTPUT_PERIOD_RESULT = 11037,
        /// <summary>
        /// "개인별 근태 조회"  "Output Person Result"
        /// </summary>
        TDS_OUTPUT_PERSON_RESULT = 11038,
        /// <summary>
        /// "기간별 집계 조회"  "Output Period Summary"
        /// </summary>
        TDS_OUTPUT_PERIOD_SUMMARY = 11039,
        /// <summary>
        /// "개인별 집계 조회"  "Output Person Summary"
        /// </summary>
        TDS_OUTPUT_PERSON_SUMMARY = 11040,

        //4NSYS
        TDS_DISPLAY_COUNT = 11041,	//디스플레이 카운트
        TDS_ALL_CHANNEL = 11042,	//전체 채널
        TDS_NOW_CHANNEL = 11043,	//현재 채널
        TDS_FULL_SCREEN = 11044,	//전체 화면
        TDS_CONFIG = 11045,	//환경 설정

        TDC_SET_FINGER_ORDER = 11046,	// 손가락 순위 지정-"Set Finger Order"
        /// <summary>
        /// 순위가 높은 것을 위쪽으로 설정하십시오.-"Please set high order to top list."
        /// </summary>
        TDS_SET_TOP_ORDER = 11047,
        TDC_FINGER_NAME = 11048, //손가락 이름"-"Finger Name"

        TDC_CRISIS = 11049, //비상"-"Crisis"
        TDC_RECALL = 11050, //불러오기"-"Recall"
        TDC_DELETE_ALL = 11051, //전체삭제"-"Delete All"
        TDS_PRESS_RECALL = 11052, //단말기의 내용을 보시려면 [불러오기]버턴을 누르세요."-"To view the contents of the terminal, press the [Recall] button."
        /// <summary>
        /// 이중인증 방지시간(초)"-"Blocking Time(sec)"
        /// </summary>
        TDC_BLOCKING_TIME = 11053,
        TDS_OUTPUT_MEAL_PERSON = 11054, //개인별 식수조회"

        // 외부 컨트롤 연동
        TDS_EXCONTROL = 11055, //외부 컨트롤 연동"-"External control interlock"
        TDS_EXCONTROL_SYNCUSER = 11056, //사용자 동기화"-"SyncUser"
        TDS_EXCONTROL_SETENVIRENMENT = 11057, //환경설정"-"Set Envirenment"
        TDS_EXCONTROL_NOTINIT = 11058, //외부 컨트롤 초기화 실패"-"Failed to Initialize the External control"
        TDS_EXCONTROL_AUTHENTIFAIL = 11059, //인증 실패"-"Authentication failure!"
        TDS_EXCONTROL_SYNCOPTION = 11061, //동기화 옵션"-"Synchronize Option"
        TDS_EXCONTROL_CONTROLLERTYPE = 11062, //컨트롤 타입"-"Controller Type"
        TDS_EXCONTROL_BOTH = 11063, //양쪽으로(새로운 사용자만 동기화)"-"Both(only new user)"
        TDS_EXCONTROL_ONSIDE = 11064, //한족으로만(업데이트)"-"To one side(update)"
        TDS_EXCONTROL_REMOTE = 11065, //Remote"-"Remote"
        TDS_EXCONTROL_HOSTNAME = 11066, //호스트"-"Host"
        TDS_EXCONTROL_PORT = 11067, //포트"-"Port"
        TDS_EXCONTROL_ACCOUNT = 11068, //계정"-"Account"
        TDS_EXCONTROL_NAME = 11069, //이름"-"Name"
        TDS_EXCONTROL_PASSWORD = 11070, //비밀번호"-"Password"

        TDS_RETRY = 11071, //재시도"-"Retry"

        // 피플카운트
        TDS_PP_SEARCHAUTHORITY = 11702, //사업장 조회 권한"
        TDS_PP_ABLEBRANCH = 11703, //관리 가능한 사업장"
        TDS_PP_SELECTBRACH = 11704, //관리 지정된 사업장"
        TDS_PP_BRAND = 11705, //브랜드"

        TDS_DOOR = 11710, //출입문", "Door"

        // MCP040 Configuration
        TDS_CONSOLE_OPTION = 11720, //", "Console Option"
        TDS_FIELD = 11721, //", "Read Only Flold"
        TDS_DOORNUM = 11722, //", "Door Number"
        TDS_PARTITION = 11723, //", "Partition"
        TDS_LEVEL = 11724, //", "Level"
        // TDS_MODE					=		11725	, //", "Mode"
        TDS_OPENTIME = 11726, //", "Open Time"

        TDS_UNLOCK_ON_DISARM = 11727, //", "Unlock on disarm
        TDS_ENABLE = 11728, //", "Enable"
        /// TDS_MCP040_PTNAME		=			11729	, //", "Name"
        TDS_ACCOUNT = 11730, //", "Account"
        TDS_ENTRYDELAY1 = 11731, //", "Entry Delay1"
        TDS_ENTRYDELAY2 = 11732, //", "Entry Delay2"
        TDS_EXITDELAY1 = 11733, //", "Exit Delay1"
        TDS_EXITDELAY2 = 11734, //", "Exit Delay2"
        TDS_SIRENTIME = 11735, //", "Siren Time"
        TDS_ALARMCOUNT = 11736, //", "Alarm Count"
        TDS_CHIME = 11737, //", "Chime"

        TDS_ZONE = 11738, //", "Zone"
        // TDS_ZONENUM			=		11739	, //", "Number"
        // TDS_ZONENAME			=		11740	, //", "Name"
        TDS_READER = 11741, //", "Reader"
        TDS_RESPONSE = 11742, //", "Response (100m)"
        TDS_DOUBLE = 11743, //", "Double"
        TDS_PROGRAMMABLE = 11744, //", "Partition"

        TDS_PGM_OUTPUT = 11745, //", "Programable Outputs"
        // TDS_MCP040_PGMTYPE	=				11746	, //", "PGM Outputs"
        // TDS_MCP040_PGMTIME	=				11747	, //", "Time"
        TDS_PARAMETER = 11748, //", "Parmameter"
        TDS_INVERTED = 11749, //", "Inverted"

        TDS_PGM_INPUT = 11750, //", "Programable Inputs"
        // TDS_MCP040_INPUTTYPE	=				11751	, //", "PGM Inputs"
        // TDS_MCP040_INPUTTIME	=				11752	, //", "Time"
        TDS_OPTION = 11753, //", "OPtion"
        // TDS_MCP040_INPUTRESV	=				11754	, //", "Reserved"

        TDS_MCP040_DOOR = 11755, //", "Lock Setting"
        TDS_MCP040_DOORNUMBER = 11756, //", "Zone"
        TDS_MCP040_DOOROPTION = 11757, //", "Forced Enabled"
        TDS_MCP040_DOOROPEN = 11758, //", "Open to long warning"
        // TDS_MCP040_DOORRESV2	=				11759	, //", "Reserved2"

        // TDS_MCP040_NETINFO	=				11760	, //", "Net Info"
        // TDS_MCP040_NETDHCP	=				11761	, //", "DHCP"
        // TDS_MCP040_NETSTATIC	=				11762	, //", "STATIC"
        // TDS_MCP040_NETCIP	=				11763	, //", "CIP"
        // TDS_MCP040_NETSUBNET	=				11764	, //", "Subnet"
        // TDS_MCP040_NETGW		=				11765	, //", "Gateway"
        // TDS_MCP040_NETSIP	=				11766	, //", "SIP"
        TDS_SERVERIP = 11760, //", "Server IP"

        TDS_ERROR = 11767, //Error", "에러"

        TDS_OUTPUT = 11768, //Output", "출력"
        TDS_INPUT = 11769, //Input", "입력"
        TDS_MCP040_NETSPORT = 11770, //", "SPort"

        TDS_MCP040_SYSTEM = 11771, //", "System"
        TDS_MCP040_FORCEARM = 11772, //", "ForceArm"
        TDS_MCP040_TIMESYNC = 11773, //", "Time Sync"
        TDS_MCP040_LINETESTTIME = 11774, //", "Line Test Time"
        TDS_MCP040_RESISTORS = 11775, //", "End of Line Resistors"
        TDS_MCP040_INSIDEOPENLOG = 11776, //", "Inside Open Log"

        TDS_MCP040_SIREN = 11777, //Schedules" 
        TDS_MCP040_ONTIME = 11778, //On time" 
        TDS_MCP040_READ = 11779, //READ" 
        TDS_MCP040_SEND = 11780, //SEND" 
        // End MCP040 Configuration=

        TDC_TLOG_CLASS21 = 11800, //ACU 알람 이벤트"
        TDS_ACU = 11810, //ACU"
        TDS_NORMAL = 11811, //Normal"
        TDS_QUALIFIER = 11812, //Qualifier" "상세"
        TDS_ALARM = 11813, //Alarm" "알람"
        TDS_RESTORE = 11814, //Restore" "복구"
        TDM_ARM = 11815, //Arm" "세트설정"
        TDM_DISARM = 11816, //Disarm" "세트해제"
        TDS_DISARM = 11817, //Disarm" "세트해제"
        TDS_ARM = 11818, //Arm" "세트설정"
        TDS_TROUBLE = 11819, //Trouble" "고장"
        TDM_STATUS = 11820, //Status..." "상태..."
        TDS_SPEED = 11821, //Speed", "속도"
        TDS_MACADDR = 11822, //MAC Address", "맥주소"
        TDC_ACU_ALARM_BASE = 12000,   // ACU 알람 이벤트 시작 주소

        TDS_ORGANIZATION_SETTING = 13100,	// 조직도 패턴설정
        TDS_POSTLIST = 13101,	// 부서리스트 	
        TDS_ORGANIZATION_CHART = 13102,	// 조직도
        TDS_ORGANIZATION_PATTERN = 13103,	// 조직도 패턴
        TDS_ORGANIZATION_CODE = 13104,	// 조직도 패턴코드
        TDS_ORGANIZATION_NAME = 13105,	// 조직도 패턴명
        TDS_ORGANIZATION_INITIALIZE = 13106,	// 조직도 설정 초기화
        TDS_ORGANIZATION_PATTERNLIST = 13107,	// 조직도 패턴 목록
        TDS_VOIP_CONFIG = 13201,	// Voip 구성
        TDS_VOIP_SERVER_CONFIG = 13202,	// 서버 설정정보
        TDS_VOIP_PROXY1 = 13203,	// 프록시1
        TDS_VOIP_PROXY2 = 13204,	// 프록시2
        TDS_VOIP_SERVER = 13205,	// 서버주소
        TDS_VOIP_ACCOUNTID = 13206,	// 아이디
        TDS_VOIP_ACCOUNTPW = 13207,	// 패스워드
        TDS_UNIS_ACCESS_CONTROL = 13208,
        TDS_ACCESSCTRL_INTRO = 13210,
        TDS_TIMEATT_INTRO = 13211,
        TDS_MEAL_INTRO = 13212,
        TDS_VOIP_PERMISSION = 13213,	// 제어권한
        TDS_VOIP_DOOROPEN = 13214,	// 출입문개방
        TDS_VOIP_AUTOANSWER = 13215,	// 자동응답
        TDS_VOIP_INFORMATION = 13216,	// Voip 정보
        TDS_VOIP_SIPADDR = 13217,	// SIP주소
        TDS_VOIP_SIPADDR1 = 13218,	// SIP주소1
        TDS_VOIP_SIPADDR2 = 13219,	// SIP주소2
        TDS_VOIP_USERID = 13220,	// SIP 사용자ID
        TDS_VOIP_RINGCOUNT = 13221,	// RING 연결수
        TDS_MAIN_ADD_USER = 13222,	// 사원추가
        TDS_MAIN_HELP = 13223,// 도움말
        TDS_MAIN_LOG_MANAGEMENT = 13224,	// 로그 관리
        TDS_MAIN_ADD_VISITOR = 13225,	// 방문객 추가
        /// <summary>
        /// 사용가능합니다"
        /// </summary>
        TDS_MSG_AVAILABLE = 13226,
        /// <summary>
        /// 사용할 수 없습니다"
        /// </summary>
        TDS_MSG_NOT_AVAILABLE = 13227,
        TDS_MSG_SELECT_PATTERNLIST = 13228, //조직도 리스트를 선택해주세요"
        TDS_MSG_NOTFIND_CODE = 13229, //패턴코드를 찾을 수 없습니다."
        TDS_MSG_NOT_ORGANIZATION = 13230, //설정된 조직도 정보가 없습니다"
        TDS_MSG_REGISTER = 13231, //등록되었습니다"
        TDS_MSG_EXIST = 13232, //이미 존재합니다"
        TDS_MSG_INPUT_ID = 13233, //ID 를 입력하세요"
        TDS_MSG_INPUT_PW = 13234, //패스워드를 입력하세요."
        TDS_MSG_SELECT_SIPSERVER = 13235, //sip 서버를 선택해주세요"
        TDS_VOIP_USE = 13236,	// 사용자 Voip 사용여부

        TDS_NVR_TITEL = 13301,	// 카메라 라이브영상 "Live"
        TDS_CCTV_RECFILE = 13302,	// 녹화파일 "Recording File"
        TDS_MODEL = 13303,	// 모델명 "Model"
        TDS_FIRMWARE = 13304,  // 펌웨어 "Firmware"
        TDS_DEVICE = 13305,	// 장치 "Device"
        TDS_DETECT_LIST = 13307,	// 탐색 목록 "Detect List"
        TDS_CAMERA_INFO = 13308,	// 카메라 정보 "Device Info"
        TDS_CODEC_INFO = 13309,	// 코덱정보 "Codec Info"
        TDS_SELECT_CHANNEL = 13310,	// 채널선택 "Select Channel"
        TDS_RECORDING_INFO = 13311,	// 녹화설정 "Recording"
        TDS_CHANNEL_LIVE = 13312,	// 채널 라이브 "Channel Live"
        TDS_AUTOMATIC = 13313,	// 자동 "Automatic"
        TDS_MANUAL = 13314,	// 수동 "Manual"
        TDS_CAMERA_LIST = 13315,	// 카메라 목록 "Camera List"
        TDS_FULL = 13316,	// 전체 "Full"
        TDS_DETECT = 13317,// 탐색 "Detect"
        TDS_CAMERA_NAME = 13318,	// 카메라명 "Camera Name"
        TDS_DEVICE_INFO = 13319,// 장치 정보 "Device Info"
        TDS_RECORD_TYPE = 13320,	// 장치 정보 "Device Info"
        TDS_PRE_RECORD = 13321,	// 이벤트 전 녹화 "Pre-Record"
        TDS_POST_RECORD = 13322,	// 이벤트 후 녹화 "Post-Record"
        TDS_CONNECT_ID = 13323,	// 접속 ID "Connect ID"
        TDS_CODEC = 13324,	// 코덱 "Codec"
        TDS_RESOLUTION = 13325,	// 해상도 "Resolution"
        TDS_LIVE_STREAM_PORT = 13326,	// 라이브 스트림 포트 "Live stream port"
        TDS_SEARCH_STREAM_PORT = 13327,	// 녹화 스트림 포트 "Live stream port"
        TDS_CREATE_IMAGEDB = 13328,	// 이미지 데이터베이스 생성 "Create Image DB"
        TDS_NVR_CONFIG = 13329,	// NVR 환경설정 "NVR Configration"
        TDS_CAMERA_ACCOUNT = 13330,	// 카메라 접속 정보 "Camera Connect Information"
        TDS_STREAM_PORT = 13331,	// 스트림 포트 "Stream Port"

        TDS_IMAGEDB = 13332,	// 이미지 DB 생성
        TDS_DRIVENAME = 13333,	// 드라이브명
        TDS_TOTAL_SIZE = 13334,	// 전체 공간
        TDS_FREE_SIZE = 13335,	// 여유 공간
        TDS_STORAGE_SIZE = 13336,	// 이미지DB 공간
        TDS_SELECT_DRIVELIST = 13337,	// 할당할 드라이의 리스트를 선택하세요.
        TDS_WAIT_FOR_CREATE = 13338,	// 이미지 DB를 생성중입니다. 잠시만 기다려주세요

        TDS_DB_FAILED = 13339,	// 데이터베이스 오류로 요청한 작업이 처리되지 않았습니다.
        TDS_DUP_CAMERA = 13340,	// 등록하려는 채널이 %s 카메라로 이미 등록되어 있습니다. 새로운 정보로 덮어 쓰시겠습니까?
        TDS_DELETE_CAMERA = 13341,	// %s 에 해당하는 카메라 정보를 삭제 하시겠습니까?
        TDS_CHANGE_CONFIG = 13342,	// 설정값을 변경 하시겠습니까?
        TDS_NOFOUND_CAMERA = 13343,	// 카메라 정보를 찾을 수 없습니다, 탐색 버튼을 눌러 카메라 정보를 탐색해 보시기 바랍니다.
        TDS_LOADING = 13344,	// Laading ...
        TDS_PLAYING = 13345,	// Playing ...
        TDS_PLAYFAIL = 13346,	// Play failed
        TDS_MEDIA_ADDR = 13347,	// 미디어 주소
        TDS_PLAYBACK = 13348,	// 전체녹화 재생
        TDS_STOPPED = 13349,	// Stopped ...
        TDS_PAUSED = 13350,// Paused
        TDS_NO_RECORDED_DATA = 13351,	// 해당날짜에 녹화영상이 없습니다.
        TDS_ALLOC_SIZE = 13352,// 크기를 할당해주세요.
        TDS_NEW_ALLOC_SIZE = 13353,// 이전의 녹화영상이 삭제됩니다. 적용하시겠습니까?
        TDS_MSG_CREATE_IMAGEDB = 13354,	// 이미지 DB를 생성해주세요!
        TDS_RECORDFAIL = 13355,	// 녹화 실패
        TDC_ENCRYPTED_PACKET = 13356,	// 암호화된 패킷 사용
        TDS_WARNING_TEMPLATE_FORMAT = 13357,	// 지문 템풀릿 포맷을 변경할 경우 모든 사용자의 지문 데이터는 삭제 됩니다. 계속 하시겠습니까?
        TDS_RESULT_TYPE5 = 13358, //1:N 얼굴"-"1:N Face"
        TDS_RESULT_TYPE6 = 13359, //1:1 얼굴"-"1:1 Face"
        TDS_CONTROLLER = 13360, //컨트롤러"-"Controller"
        TDS_SMTP_SECURITY = 13361, //보안메일 설정"
        TDS_ACU_PARTITION = 13362, //ACU 파티션" "ACU Partition"
        TDS_ZONEDOOR_MONITOR = 13363, //존/도어 모니터", "Zone/Door Monitor
        TDS_LOCKOUT_DURATION = 13364, //락아웃 시간", "Lockout Duration"
        TDS_SERVER_PASSBACK = 13365, //서버 패스백 사용", "Server Passback"
        TDS_AUTHENTICATION_MODE = 13366, //인증 모드", "Authentication Mode"
        TDS_AUTOARM_PARTITIOIN = 13367, //자동 셋트설정 파티션", "Auto Arm Partitioin"
        TDS_AUTODISARM_PARTITIOIN = 13368, //자동 셋트해제 파티션", "Auto Disarm Partitioin"
        TDS_APPEND_ALLOC = 13369, //NVR Image 재할당 관련 메시지"
        TDS_USERINFO_ENCTRPTION = 13370,	// 암호화된 사용자 정보 사용 "Encrypted user information" 

        TDS_PROCESSING = 13371,	// 처리중 "Processing" 
        TDS_FINGERPRINT_COUNT = 13372,	// 지문 개수 "Fingerprint Count" 
        TDS_CARD_COUNT = 13373,	// 카드 개수 "Card Count" 
        TDS_FACE_COUNT = 13374,	// 얼굴 개수 "Face Count" 
        TDS_FACE_INFO = 13375,	// 얼굴 정보 "Face Information" 
        TDS_INPUT_ID_OR_NAME_UNIQUEID = 13376,	// ID 또는 이름,사원번호를 입력하세요 "Input ID or Name, UniqueID" 
        TDM_START_NOTUSE = 13377,	// 시작(&S)-"&Start" // 사용 안함
        /// <summary>
        /// 협박지문-"Duress Finger"
        /// </summary>
        TDS_DURESS_FINGER = 13378,
        /// <summary>
        /// "이미 등록된 고유번호입니다. 새로운 고유번호를 입력하십시오."-"The unique is already registered. Please input new unique."
        /// </summary>
        TDS_MSG_DUPLICATE_VISITORUNIQUE = 13379,
        /// <summary>
        /// "관리자 출입통제 권한 제한함."-"Restrict the use of access control admin."
        /// </summary>
        TDC_USE_ADMIN_RESTRICT = 13380,
        /// <summary>
        /// "관리권한 제한설정"-"Set admin restrict"
        /// </summary>
        TDC_SET_ADMIN_RESTRICT = 13381,
        /// <summary>
        /// "출입통제 미지정자 출입제한"-"Not assigned access user not allowed to access"
        /// </summary>
        TDC_DEFAULT_NOT_ACCESS = 13382,
        /// <summary>
        /// "필수 항목 지정"-"Set necessity field"
        /// </summary>
        TDM_SET_NECESSITY_FIELD = 13383,
        /// <summary>
        /// "원하시는 필수 입력 항목을 선택하십시오."-"Check Required fields."
        /// </summary>
        TDS_SELECT_NECESSARY_INPUT_FIELD = 13384,
        /// <summary>
        /// "필수 입력 항목을 입력하여 주십시오."-"Please input necessity field."
        /// </summary>
        TDS_INPUT_NECESSITY_FIELD = 13385,
        /// <summary>
        /// "사용자 조회"-"Search User"
        /// </summary>
        TDM_SEARCH_USER = 13386,
        /// <summary>
        /// "카드 찾기"-"Search Card"
        /// </summary>
        TDC_SEARCH_CARD = 13387,
        /// <summary>
        /// "지문 찾기"-"Search FP"
        /// </summary>
        TDC_SEARCH_FP = 13388,
        /// <summary>
        /// "조회 결과가 없습니다."-"There is no search result."
        /// </summary>
        TDS_NONE_SEARCH_RESULT = 13389,
        /// <summary>
        /// "블릭리스트"-"Blacklist"
        /// </summary>
        TDC_BLACKLIST = 13390,
        /// <summary>
        /// "이동식 디스크로 사용자 복사하기"-"User copy to USB"
        /// </summary>
        TDS_USER_COPYTO_USB = 13391,
        /// <summary>
        /// "CSV로 저장(&V)"-"Save to CSV"
        /// </summary>
        TDM_SAVETO_CSV = 13392,
        /// <summary>
        /// "USB로 저장(&V)"-"Save to USB"
        /// </summary>
        TDM_COPYTO_USB = 13393,
        /// <summary>
        /// "복사(&C)"-"Copy"
        /// </summary>
        TDM_COPY = 13394,


        TDS_UNKNOWN_ERROR = 13395,	// "알수 없는 에러 입니다."
        TDS_REGISTERED_DOMAIN = 13396,	// 이미 등록된 도메인 입니다.
        TDS_WRONG_MACADDR = 13397,	// Mac 주소가 잘못 되었습니다.
        TDS_ERR_DBUPDATE = 13398,	// 데이터 베이스 업데이트 오류 입니다.
        TDS_ERR_DBINSERT = 13399,	// 데이터 베이스 저장 실패 입니다.
        TDS_ERR_DBREAD = 13400,	// 데이터 베이스 읽기 실패 입니다.
        TDS_WRONG_IPADDR = 13401,	// 잘못된 IP 주소 입니다.
        TDS_NOREGISTERED_HOST = 13402,	// 등록된 Host 정보가 없습니다.
        TDS_WRONG_CONTRACTNO = 13403,	// 잘못된 계약 번호입니다.
        TDS_WRONG_DOMAIN = 13404,	// 잘못된 도메인 입니다.
        TDS_UPDATE_TERM = 13405,	// 업데이트 주기
        TDS_CONTRACTNO = 13406,	// 계약번호
        TDS_HOST = 13407,	// 호스트
        TDS_DDNS_CONFIGRATION = 13408,	// DDNS 설정

        /// <summary>
        /// "해당 관리자가 사용가능한 출입그룹을 선택하십시요."-"Select the access group that admin can use."
        /// </summary>
        TDC_SELECT_ADMIN_ACCESS = 13409,
        TDS_COORDINATE = 13410,	// "인증기록 위성좌표"
        TDS_ERR_WEBCAM = 13411,	// "웹캠에 연결할 수 없습니다"
        TDS_ERR_VIDEOFORMAT = 13412,	// "capSetVideoFormat 실패. 드라이버를 확인해주세요"
        TDS_INPUT_CODE4 = 13413,	// "4자리 코드를 입력해주세요"
        TDS_USED_NEIS = 13414,	// "Neis 사용여부"
        TDS_SET_NEIS = 13415,	// "Neis 설정"
        TDS_SET_DVR = 13416,	// "DVR 설정"
        TDS_DVR_ID = 13417,	// "DVR ID"
        TDS_DVR_IP = 13418,	// "DVR IP"
        TDS_DVR_PORT = 13419,	// "DVR Port"
        TDS_DVR_LOGINID = 13420,	// "DVR Login ID"
        TDS_DVR_LOGINPW = 13421,	// "DVR Login Password"
        TDS_DVR_PREV_PLAYTIME = 13422,	// "DVR Previous Time"

        TDS_SET_DATABASE_CONFIG = 13431,	// "데이타베이스 정보설정" "Set Database Config"
        TDC_SELECT_DATABASE = 13432,	// "데이타베이스 선택" "Select Database"
        TDC_ODBC_NAME = 13433,	// "ODBC 이름" "ODBC Name"
        TDC_LOGON_ID = 13434,	// "접속계정" "Logon ID"
        TDC_ENCRYPT_LOGON = 13435,	// "계정정보 암호화" "Encrypt logon ID & PW"
        TDS_RESTART_SYSTEM = 13436,	// "설정된 값을 적용하려면 시스템을 재시작하십시오.", "Please sysetm reboot to reflect the change values."

        TDS_AUTHTYPE_OR_PASSWORD = 13437,	// "OR 조건의 패스워드 조합은 2개만 가능합니다"
        TDS_SELECT_AUTH_METHOD = 13438,	// "인증방식을 선택해주세요"
        TDS_SELECT_OR_COMBINATION = 13439,	// "인증방식 조합을 'OR'로 설정해주세요."
        TDC_COMBINATION = 13440,	// "조합"
        TDC_MOBILEKEY = 13441,	// "모바일키"
        TDC_FACE = 13442,	// "얼굴"
        TDC_FINGERPRINT = 13443,	// "지문"
        TDS_AUTHTYPE_SELECT_THREE = 13444,	// "인증수단은 최대 3개까지만 선택가능합니다"
        TDS_MOBILEKEY_SET_MANAGER = 13445,	// "모바일키 관리자 설정"
        TDS_RESULT_TYPE_8 = 13446, 	// "1:N 홍채인식"
        TDS_RESULT_TYPE_9 = 13447,	// "1:1 홍채인식"
        TDC_COUNTRY_CODE = 13448,	// "국가 코드"
        TDC_MOBILE_NUMBER = 13449,	// "휴대폰 번호"
        TDC_MOBILEKEY_SERVER_DNS = 13450,	// "서버 주소"
        TDC_MOBILEKEY_CLIENT_ID = 13451,	// "클라이언트 아이디"
        TDC_MOBILEKEY_SECRET_KEY = 13452,	// "클라이언트 보안키"
        TDS_RESULT_LOW_ISSUECOUNT = 13453,	// "발급차수 낮음"
        TDS_RESULT_MKEY_EXPIRED = 13454,	// "모바일키 기간만료"
        TDS_RESULT_PHONE_MISMATCH = 13455,// "전화번호 불일치"
        TDS_SET_MKEY_ONE_YEAR = 13456,	// "1년 이하의 기간으로 설정해주세요"
        TDC_MKEY_SITECODE = 13457,// "모바일키 SiteCode"
        TDS_NOT_USED_MKEY_CARD = 13458,// "모바일키와 카드는 같이 사용할 수 없습니다"
        TDS_NOT_EXIST_MOBILE_KEY = 13459,	// "발급받은 모바일키가 존재하지 않습니다"
        TDS_DUPLICATE_MOBILE_PHONE = 13460,	// "핸드폰 번호가 중복됩니다"
        TDS_INPUT_EMAIL = 13461,	// "이메일주소를 입력해주세요"
        TDS_INPUT_PHONE_NUMBER = 13462,// "전화번호를 입력해주세요"
        TDS_INPUT_COUNTRY_CODE = 13463,	// "국가코드를 입력해주세요"
        TDS_INPUT_SITE_CODE = 13464,// "사이트코드를 입력해주세요"
        TDS_INPUT_SECRET_ID = 13465,	// "서버명을 입력해주세요"
        TDS_INPUT_SERVER_URL = 13466,// "모바일키 서버주소를 입력해주세요"
        TDC_AUTOMATIC_RENEWAL = 13467,// "자동 갱신"
        TDS_CONNECTION_RETRY = 13468,	// "연결 재시도"
        TDS_RENEWAL_LIST = 13469,	// "자동 갱신 목록"
        TDS_ISSUE_COUNT = 13470,	// "발급차수"
        TDS_MOBILEKEY_DISCARD = 13471,	// "모바일키를 폐끼하시겠습니까?"TDS_CONDITION_SETTING
        TDS_AUTOMATIC_RENEWAL_APPLY = 13472,	// "자동 갱신 적용"
        TDS_MANUAL_RENEWAL = 13473,	// "수동 갱신"
        TDS_MANUAL_RENEWAL_APPLY = 13474,	// "수동 갱신 적용"
        TDS_MKEY_SAVE_KEYNO = 13475,	// "키번호 저장"
        TDS_DUPLICATE_PHONE_NUMBER = 13476,	// "전화번호 중복"
        TDS_EXPIRATION_DATE_RANGE = 13477,	// "만료일 범위"
        TDC_DISCARD = 13478,	// "폐기"
        TDS_EXPIRATION_ONE_MONTH = 13479,	// "만료일이 한달 이내만 설정이 가능합니다"
        TDS_REMOVE_CARDDATA = 13480,	// "카드데이터를 삭제해야 등록이 가능합니다"
        TDS_REMOVE_MOBILEKEY = 13481,	// "모바일키를 폐기해야 등록이 가능합니다"
        TDS_MOBILEKEY_BATCH = 13482,	// "모바일키 일괄적용"
        TDS_MKEY_UPDATE_1YEAR = 13483,// "1년후"
        TDS_MKEY_LIMIT_1MONTH = 13484,// "1달 이내"
        TDS_MKEY_NOT_ISSUED = 13485,	// "미발급 사용자"
        TDS_MKEY_MANAGEMENT = 13486,	// "모바일키 발급 관리"
        TDS_MKEY_ISSUE_HISTORY = 13487,	// "모바일키 발급 이력 조회"
        TDS_MKEY_ISSUED = 13488,// "발급"
        TDS_MKEY_NOT_RESULT = 13489,	// "조회결과가 없습니다"
        TDS_MKEY_MANUAL_SYNC = 13490,	// "수동 동기화"
        TDS_ISSUE_HISTORY_SEARCH = 13491, // "발급 이력 조회"
        TDS_MKEY_GETSERVERKEY_FAILED,
        TDS_DOOROPEN_DURATION,
        /// <summary>
        /// 임시
        /// </summary>
        TDS_TEMP1,
        TDS_TEMP2,
        TDS_TEMP3,
        TDS_TEMP4,
        TDS_TEMP5,
        TDS_TEMP6,
        TDS_TEMP7,
        TDS_TEMP8,
        TDS_TEMP9,
        TDS_TEMP10,

        #endregion



        // ------------------------------------------- Ver4.0 에서 새로 작성된 언어 ------------------------------------------- //

        #region 메인화면 버튼
        /// <summary>
        /// 모니터링
        /// </summary>
        TDC_MANAGEMENT_MONITOR,
        /// <summary>
        /// 단말기 관리"-"Terminal management"
        /// </summary>
        TDC_MANAGEMENT_TERMINAL,
        /// <summary>
        /// 사원 관리"-"Employee management"
        /// </summary>
        TDC_MANAGEMENT_USER,
        /// <summary>
        /// 방문객 관리"-"Visitor management"
        /// </summary>
        TDC_MANAGEMENT_VISITOR,
        /// <summary>
        /// 메인 화면 출입 관리
        /// </summary>
        TDC_MANAGEMENT_ACCESS,
        /// <summary>
        /// 메인 화면 위치 현상화
        /// </summary>
        TDC_MANAGEMENT_LOCATION,
        /// <summary>
        /// 메인 화면 근태 관리
        /// </summary>
        TDC_MANAGEMENT_TNA,
        /// <summary>
        /// 메인 화면 식수 관리
        /// </summary>
        TDC_MANAGEMENT_MEAL,
        #endregion

        #region 타이틀
        TDT_REMOTEMANAGER,
        TDT_TERMINAL_INSERT,
        TDT_TERMINAL_MODIFY,
        TDT_DELETE_TERMINAL,
        TDT_FIRMWARE_UPGRADE,
        TDT_SET_TERMINAL_ADMIN,
        TDT_SETUP_TERMINAL,
        TDT_SETUP_MCP,
        TDT_USERFILE_DOWNLOAD,
        TDE_TERMINAL_DEFINEDTEXT,
        TDE_TERMINAL_BACKIMG,
        TDE_TERMINAL_SUCCESSVOICE,
        TDE_TERMINAL_FILEVOICE,
        TDE_TERMINAL_MOVIEFILE,
        TDT_SEARCH_TERMINAL,
        TDT_SET_READER_NAME,

        TDT_USER_INSERT,
        TDT_USER_MODIFY,
        TDT_DELETE_USER,
        TDT_USERDOWNLOAD,
        TDT_TERMINAL_USER_MGR,
        TDT_SEARCH_METHOD_EMPLOYE,
        TDT_SEARCH_USER,
        TDT_REGFACE,
        TDT_VOIP_CONFIG,
        TDT_ISSUEFPCARD,
        TDT_REGDURESS,
        TDT_SET_ADMIN_RESTRICT,
        TDT_MKEY_MANAGEMENT,

        TDT_VISITOR_INSERT,
        TDT_VISITOR_MODIFY,
        TDT_DELETE_VISITOR,
        TDT_SEARCH_METHOD_VISITOR,

        TDT_DELETE_BLACKLIST,
        TDT_BLACKLIST_DOWNLOAD,
        TDT_BLACKLISTINFO,

        TDT_ADD_AC_TIMEZONE,
        TDT_ADD_AC_ACCESSTIME,
        TDT_ADD_AC_ACCESSAREA,
        TDT_ADD_AC_ACCESSGROUP,
        TDT_WIZARD_ACCESS,

        TDT_MAPSETTERMINAL,
        TDT_MAPSETDRAWING,
        TDT_TERMINAL_INFO,
        TDT_WIZARDMAP,

        TDT_REG_WORK_SHIFT,
        TDT_REG_WORK_TYPE,
        TDT_SET_EMPLOYE_WORK,
        TDT_REG_RATEOFPAY,
        TDT_SET_SPECIAL_SHIFT,
        TDT_PROC_EMPLOYEE_WORK,
        TDT_PROC_WORK_SUMMARY,
        TDT_WORK_OUTPUT_STATE,
        TDT_WIZARD_TNA,

        TDT_PROC_MEAL_MANUALLY,
        TDT_REG_MEAL_CODE1,
        TDT_REG_MEAL_CODE2,
        TDT_SET_MEAL_COST,

        TDT_SETCOLUMNS,       

        // 메뉴
        TDT_CHANGE_MASTERPW,
        TDT_ANTIPASSBACK,
        TDT_USERBATCH,
        TDT_WIEGAND,        
        TDT_DOORCONTROL,
        TDT_EXPORTUSERTOUSB,
        TDT_SERVICECONTROL,
        TDS_TERMINAL_DATA_QUERY,
        #endregion

        #region 메뉴

        /// <summary>
        /// 메인 메뉴 사이트 맵
        /// </summary>
        TDM_MENUTREE,
        /// <summary>
        /// 메인 메뉴 
        /// </summary>
        TDM_MAINMENU,
        /// <summary>
        /// 메인 메뉴 시작
        /// </summary>
        TDM_START,
        /// <summary>
        /// 메인 메뉴 시스템
        /// </summary>
        TDM_SYSTEM,
        /// <summary>
        /// 메인 메뉴 로그
        /// </summary>
        TDM_LOG,
        /// <summary>
        /// 메인 메뉴 데이터 가져오기/내보내기
        /// </summary>
        TDM_DATA_GETSET,
        /// <summary>
        /// 메인 메뉴 단말기 전송
        /// </summary>
        TDM_TERMINAL_CONTROL,
        /// <summary>
        /// 메인 메뉴 설정
        /// </summary>
        TDM_SETTING,
        /// <summary>
        /// 메인 메뉴 관리
        /// </summary>
        TDM_MANAGEMENT,
        /// <summary>
        /// 메인 메뉴 근태 관리
        /// </summary>
        TDM_TNA,
        TDM_CHANGE_MASTERPWD,
        TDM_DB_BACKUP,
        TDM_SERVICE_MANAGER,
        TDM_LOG_MNG,
        TDM_DATA_QEERY,
        TDM_CREATE_LOG,
        TDM_MERGE_LOG,
        TDM_SEARCH_DATA,
        TDM_IMPORT_USER,
        TDM_IMPORT_LOG,
        TDM_INOUT_BOARD,
        TDM_SEARCH_TERMINAL_DATA,
        TDM_RESET_EMGCY_STATUS,
        TDM_SET_LOCKDOWN,
        TDM_RELEASE_LOCKDOWN,
        TDM_DOOROPEN,
        TDM_DOORUNLOCK,
        TDM_DOORLOCK,
        TDM_SEND_NOTICE,
        TDM_DATAQUERY,
        TDM_MNG_COMPANY,
        TDM_MNG_HOLIDAY,
        TDM_MNG_AUTHORITY,
        TDM_MNG_ANTIPASSBACK,
        TDM_MNG_USERBATCH,
        TDM_REG_WORKTIME,
        TDM_REG_ATTENDANCE,
        TDM_SET_ATTENDANCE,
        TDM_REG_RATEOFPAY,
        TDM_SET_ENVIRENMENT,
        TDM_SET_WIEGANDIN,
        TDM_SET_WIEGANDOUT,
        TDM_SET_CARDLAYOUT,
        TDM_ISSUE_CARD,
        TDM_SET_ACCESSGROUP_SHIFT,
        TDM_SET_DVR,
        TDM_SET_MOBILEKEY,
        TDM_INFO,

        #endregion

        #region 항목 설명
        // 모니터링
        TDE_ACU_WEBBROWSER,
        // 단말기 관리
        TDE_TERMINAL_ADD,
        TDE_TERMINAL_MODIFY,
        TDE_TERMINAL_DELETE,
        TDE_TERMINAL_FIRMWARE,
        TDE_TERMINAL_OPTION,
        TDE_TERMINAL_SETADMIN,
        TDE_TERMINAL_DOWNLOADFILE,
        // 사용자 관리
        TDE_EMPLOYEE_ADD,
        TDE_EMPLOYEE_MODIFY,
        TDE_EMPLOYEE_DELETE,
        TDE_EMPLOYEE_SENDTERMINAL,
        TDE_EMPLOYEE_TERMINALUSER,
        TDE_EMPLOYEE_SEARCH_AUTHTYPE,
        TDE_EMPLOYEE_VOIP,
        TDE_EMPLOYEE_REGDURESS,
        TDE_EMPLOYEE_REGFACE,
        // 방문객 관리
        TDE_VISITOR_ADD,
        TDE_VISITOR_MODIFY,
        TDE_VISITOR_DELETE,
        TDE_VISITOR_SEARCH_AUTHTYPE,
        TDE_VISITOR_GETREGISTERED,
        // 블랙리스트 관리
        TDE_BLACKLIST_DELETE,
        TDE_BLACKLIST_DOWNLOAD,
        TDE_BLACKLIST_RELEASE,
        // 출입통제 관리
        TDE_ACCESS_TIMEZONE,
        TDE_ACCESS_ACCTIME,
        TDE_ACCESS_ACCAREA,
        TDE_ACCESS_ACCGROUP,
        TDE_ACCESS_TIMEZONE_INFO,
        TDE_ACCESS_ACCTIME_INFO,
        TDE_ACCESS_ACCAREA_INFO,
        TDE_ACCESS_ACCGROUP_INFO,
        TDE_ACCESS_SENDTERMINAL,
        TDE_ACCESS_STEP1,
        TDE_ACCESS_STEP2,
        TDE_ACCESS_STEP3,
        TDE_ACCESS_STEP4,
        TDE_ACCESS_STEP5,
        // 위치형상화
        TDE_MAP_STEP1,
        TDE_MAP_STEP2,
        TDE_MAP_STEP3,
        TDE_MAP_STEP4,
        TDE_MAP_SETTERMINAL,
        // 근태관리
        TDE_TNA_REGWORKSHIFT,
        TDE_TNA_REGWORKTYPE,
        TDE_TNA_SETEMPWORK,
        TDE_TNA_RAYOFPAY,
        TDE_TNA_OUTPERIOD_RESULT,
        TDE_TNA_OUTPERIOD_PERSON,
        TDE_TNA_OUTWORKSTATE,
        TDE_TNA_OUTEXCEPT,
        TDE_TNA_OUTPERIOD_SUMMARY,
        TDE_TNA_OUTPERSON_SUMMARY,
        TDE_TNA_DETAIL_INOUT,
        TDE_TNA_DETAIL_WORK_SHIFT,
        TDE_TNA_STEP1,
        TDE_TNA_STEP2,
        TDE_TNA_STEP3,
        TDE_TNA_STEP4,
        TDE_TNA_STEP5,
        TDE_TNA_SETSPECIALSHIFT,
        TDE_TNA_PROCEMPLOYEEWORK,
        TDE_TNA_PROCWORKSUMMARY,
        TDE_TNA_MODWORKRESULT,
        TDE_TNA_MODWORKSUMMARY,
        // 식수 관리
        TDE_MEAL_PROC_MEAL_MANUALLY,
        TDE_MEAL_OUTRECORD,
        TDE_MEAL_OUTDEPARTMENT,
        TDE_MEAL_OUTPERSON,
        TDE_MEAL_CODE1,
        TDE_MEAL_CODE2,
        TDE_MEAL_PAY,
        // 환경 설정
        TDE_SET_LANGUAGE,
        TDE_SET_FONT,
        TDE_SET_MAPDISPLAYNAME,
        TDE_SET_AUTOUPDATE,
        TDE_SET_INITMONITORLSTCOUNT,
        TDE_SET_AUTHFAILLSTCOLOR,
        TDE_SET_NOAUTHUSERLSTCOLOR,
        TDE_SET_REMOTECTRL,
        TDE_SET_MONITORLSTMAXCNT,
        TDE_SET_SEARCHLSTMAXCNT,
        TDE_SET_CLIENTMONITOR,
        TDE_SET_TERMINALMONITOR,
        TDE_SET_SYSTEMSYNCMONITOR,
        TDE_SET_MAINLOGPIC,
        TDE_SET_ENCODING,
        TDE_SET_WEB_ALLOWCONNECT,
        TDE_SET_WEB_DOORCONTROL,
        TDE_SET_MOBILE_ALLOWCONNECT,
        TDE_SET_MOBILE_DOORCONTROL,
        TDE_SET_SAME_IDUNIQUE,
        TDE_SET_AUTOUPLOAD,
        TDE_SET_SAVEONLYSUCCESS,
        TDE_SET_SAVEDOOREVENT,
        TDE_SET_OVERWRITEUSER,
        TDE_SET_TRANSPICTURE,
        TDE_SET_AUTOSYNCUSER,
        TDE_SET_AUTOSYNCUSER_ONLYCONNTERMINAL,
        TDE_SET_BLACKLISTMNG,
        TDE_SET_INCLUDEAUTHDATA,
        TDE_SET_ENCRYPTEDPACKET,
        TDE_SET_ENCRYPTEDUSER,
        TDE_SET_ADMINRESTRICT,
        TDE_SET_DEFAULTNOTACCESS,
        TDE_SET_BLOCKINGTIME,
        TDE_SET_PIC1PATH,
        TDE_SET_PIC2PATH,
        TDE_SET_RESETCONNECT,
        TDE_SET_DDNS,
        TDE_SET_TERMINAL_PORT,
        TDE_SET_TERMINAL_POLLTIME,
        TDE_SET_TERMINAL_IDLENTH,
        TDE_SET_USER_IDLENTH,
        TDE_SET_UNIQUE_LENTH,
        TDE_SET_VISITOR_IDRANGE,
        TDE_SET_AUTHLOGSTORDAYS,
        TDE_SET_EVENTLOGSTORDAYS,
        TDE_SET_TCOMMANDSTORDAYS,
        TDE_SET_SERVERLANGUAGE,
        TDE_SET_MAXPOPUP,
        TDE_SET_POPUPSIZE,
        TDE_SET_POPUPDELAYTIME,
        TDE_SET_NOALARMSOUND,
        TDE_SET_ALARMBUZZ,
        TDE_SET_ALARMSOUND,
        TDE_SET_ALARMFILEFIND,
        TDE_SET_AUTHCONNIP,
        TDE_SET_AUTHCONNPORT,
        TDE_SET_DBCONNIP,
        TDE_SET_DBCONNPORT,
        TDE_SET_DBCONNINFO,
        TDE_SET_CHANGE_DBCONNINFO,
        TDE_SET_FPRANK,
        TDE_SET_ALLOWSAMEFP,
        TDE_SET_FILLMAXREGFP,
        TDE_SET_FPTEMPLATEFORMAT,
        TDE_SET_FPREGCOUNT,
        TDE_SET_DOWNFPMAXCOUNT,
        TDE_SET_SAVEUNAUTHFPIMG,
        TDE_SET_SAVEAUTHFPIMG,
        TDE_SET_FPIMGPATH,
        TDE_SET_USEMAIL,
        TDE_SET_ATTACHPICTURE,
        TDE_SET_MAILSECURITY,
        TDE_SET_MAILSERVER,
        TDE_SET_MAILPORT,
        TDE_SET_MAILID,
        TDE_SET_MAILPWD,
        TDE_SET_MAILFROM,
        TDE_SET_MAILSENDER,
        TDE_SET_MAILTO,
        TDE_SET_MAILCC,
        TDE_SET_MAILBCC,
        TDE_SET_NCFIELDUSER,
        TDE_SET_NCFIELDVISITOR,
        TDE_SET_NCFILEDTERMINAL,
        TDE_SET_DAYLIMITPWD,
        TDE_SET_WRONGLIMITPWD,
        TDE_SET_CHANGEPWDFIRSTLOGON,
        TDE_SET_NODIVUPPERLOWER,
        TDE_SET_INITPWDMETHOD,
        TDE_SET_INITPWD,
        TDE_SET_NOTALLOWOLDPWD,
        TDE_SET_NOTALLOWDUPPWD,
        TDE_SET_NOTALLOWSAMEID,
        TDE_SET_PWDLENTHLIMIT,
        TDE_SET_PWDCHAROPTION,
        TDE_SET_INCLUDEUPPERPWD,
        TDE_SET_INCLUDELOWERPWD,
        TDE_SET_INCLUDENUMBERPWD,
        TDE_SET_INCLUDESYMBOLPWD,
        TDE_SET_REGPICTUREMAIN,
        TDE_SET_POPUPTOPMOST,
        TDE_SET_POPUPAUTOLOCATION,
        TDE_SET_POPUPXPOS,
        TDE_SET_POPUPYPOS,
        TDE_SET_POPUPTERMINAL,
        TDE_SET_FIRERANGE,
        TDE_SET_FIREOPENDOOR,
        TDE_SET_FIREALARM,
        TDE_SET_FIREFINISH,
        TDE_SET_PANICRANGE,
        TDE_SET_PANICOPENDOOR,
        TDE_SET_PANICALARM,
        TDE_SET_PANICFINISH,
        TDE_SET_CRISISRANGE,
        TDE_SET_CRISISOPENDOOR,
        TDE_SET_CRISISALARM,
        TDE_SET_CRISISFINISH,
        TDE_SET_AUTOWORKEXEC,
        TDE_SET_AUTOWORKEXECTIME,
        TDE_SET_WORKMONEYDIGIT,
        TDE_SET_WORKTIMESHAPE,
        TDE_SET_WORKMINUTEDIGIT,
        TDE_SET_WORKSUMPERIODTYPE,
        TDE_SET_WORKSUMSTARTDAY1,
        TDE_SET_WORKSUMSTARTDAY2,
        TDE_SET_WORKLASTPROC,
        TDE_SET_WORKLASTSUM,
        TDE_SET_FPORDER,
        TDE_SET_FINDUSERBYFP,
        /// <summary>
        /// 관리자 로그온 시 아이디를 UID값이 아닌 Unique로 할지 결정합니다.
        /// </summary>
        TDE_SET_LOGIN_UNIQUE,
        /// <summary>
        /// 오른쪽 사이드 메뉴를 고정해서 보여줄지 선택합니다.
        /// </summary>
        TDE_SET_MENUCOLLAPSED,

        TDE_CHANGE_MASTERPWD,
        TDE_LOG_AUTHRESULT,
        TDE_LOG_AUDITSERVER,
        TDE_LOG_AUDITTERMINAL,
        TDE_LOG_ADMINLOGON,
        TDE_LOG_TERMINALEVENT,
        TDE_LOG_TEMPRECORD,
        TDE_LOG_TERMINACMD,
        TDE_LOG_UPLOAD,
        TDE_GETLOGFROMFILE,
        TDE_DATA_QUERY,
        TDE_GETUSERFROMFILE,
        TDE_SENDNOTICE,
        TDE_REGBRANCH,
        TDE_REGDEPARTMENT,
        TDE_REGPOSITION,
        TDE_REGHOLIDAY,
        TDE_REGANTIPASSBACK,
        TDE_REGAUTHORITY,
        TDE_USERBATCH,
        TDE_WIEGAND,
        TDE_WIEGAND_OUT,
        TDE_WIEGAND_IN,
        TDE_CARDLAYOUT,
        TDE_ISSUEFPCARD,
        TDE_ACCGROUPHSHIFT,
        TDE_ENVIRENMENT,
        TDE_SETEMERGENCY,
        TDE_TERMINALLOCK,
        TDE_TERMINALUNLOCK,
        TDE_SETSEARCHCONTENTS,
        TDE_TERMINAL_DATA_QUERY,

        // 기타
        /// <summary>
        /// 인증 서버 및 데이터베이스 서버 접속 정보를 설정합니다.
        /// </summary>
        TDE_RESET_CONNECT,
        /// <summary>
        /// 아이디, 이름, 카드, 지문 등으로 사용자를 찾습니다.
        /// </summary>
        TDE_FIND_USER,
        TDE_FIND_TERMINAL,

        /// <summary>
        /// In/Out Board
        /// </summary>
        TDE_INOUTBOARD,
        TDE_MOBILEKEY,
        TDE_MOBILEKEY_RENEWALLIST,

        TDE_DOORCONTROL,
        TDE_SET_READER_NAME,

        TDE_MOBILECARD_MANAGER_LOGIN,


        #endregion

        #region 달력

        TDS_JANUARY,
        TDS_FEBRUARY,
        TDS_MARCH,
        TDS_APRIL,
        TDS_MAY,
        TDS_JUNE,
        TDS_JULY,
        TDS_AUGUST,
        TDS_SEPTEMBER,
        TDS_OCTOBER,
        TDS_NOVEMBER,
        TDS_DECEMBER,
        #endregion


        /// <summary>
        /// 로그인 아이디 텍스트 
        /// </summary>
        TDS_INPUT_ID,
        /// <summary>
        /// 로그인 비밀번호 텍스트
        /// </summary>
        TDS_INPUT_PWD,
        /// <summary>
        /// 학사 관리"-"School"
        /// </summary>
        TDS_SCHOOL,
        /// <summary>
        ///마스타 관리자"-"Master Adminster"
        /// </summary>
        TDS_MASTER_ADMIN,
        TDS_VALIDCOLUMNS,
        TDS_INVALIDCOLUMNS,

        TDS_Cancel,
        TDS_YES,
        TDS_NO,

        TDS_AUTHENTICATION,
        // 모니터링
        
        TDC_CONNECT_UDBSERVER,
        TDC_AUTHENTICATION_SERVER,
        TDC_DISCONNECTED_UDBSERVER,

        TDC_LANGUAGE,
        TDC_AUTO_UPDATE,
        TDC_INIT_MONITORLIST_COUNT,
        TDC_ENCODING,
        TDC_MAP_DISPLAYNAME,
        TDC_REGPICTUREINMAIN,
        TDC_TOPMOST,
        TDC_AUTO_POSITION,
        TDC_POPUP_LOCATION,
        TDC_POS_X,
        TDC_POS_Y,
        TDC_SELECT,

        TDC_WIZARD,
        TDS_LISTVIEW,
        TDS_IMAGEVIEW,


        TDC_LOGIN,

        TDS_SIZE,
        TDC_NEXT,
        TDC_PREV,
        TDC_FINISH,
        TDC_LISTCLEAR,
        TDC_SETCOLUMNS,
        TDS_SELECT_DRAWINGS,



        TDS_MANAGEMENT_ATTEND,
        TDC_TNA_SUMMARY_MNG,
        TDS_CHOOSE_INITMEALCODE,
        TDS_ISINITMEALCODE,
        TDS_INITMEALCODE,
        TDS_KEEPMEALCODE,
        TDS_ABSENTEEISM,
        TDS_LATE,
        TDC_FINDCONTENTS,
        TDC_FINDOPTION,
        /// <summary>
        /// 대소문자 구분
        /// </summary>
        TDC_UPLOPPER,
        /// <summary>
        /// 전체문으로
        /// </summary>
        TDC_FULLCHAR,
        TDC_AUTHFAILLISTCOLOR,
        TDC_NOAUTHUSERLISTCOLOR,
        TDC_MAINLOGOPATH,

        // 환경 설정
        TDS_ENGLISH,
        TDS_KOREAN,
        TDS_JAPENESS,

        TDC_SET_LOCAL_OPTION,
        TDC_SET_GENERAL,
        TDC_SET_SERVER_CONNECT,
        TDC_SET_ALARM_POPUP,
        TDC_SET_PICTURE_POPUP,
        TDC_SET_SERVER_OPTION,
        TDC_SET_FP_OPTION,
        TDC_SET_EMERGENCY_OPTION,
        TDC_SET_NECESSARY_CONTENTS,
        TDC_SET_PWD_SECURITY,
        TDC_SET_MAIL_OPTION,
        TDC_SET_TNA_OPTION,
        TDC_SET_ELSE_OPTION,
        //

        //TDC_COMBINATION,
        //TDC_FINGERPRINT,
        //TDC_FACE,
        //TDC_MOBILEKEY,
        //TDS_AUTHTYPE_OR_PASSWORD,
        //TDS_AUTHTYPE_SELECT_THREE,
        TDC_EXTEND_INFO,
        TDC_RESTRICTION,
        TDC_ETC,
        TDC_MOBILE_INFO,
        TDC_MOBILE_ONCE,
        TDC_MOBILE_PERIOD,
        //TDC_COUNTRY_CODE,
        //TDC_MOBILE_NUMBER,

        //TDS_SELECT_OR_COMBINATION,
        //TDS_SELECT_AUTH_METHOD,
        //TDS_RESULT_TYPE_8,
        //TDS_RESULT_TYPE_9,
        //IRIS
        TDS_IRIS,
        TDS_IRIS_COUNT,
        TDS_IRIS_INFO,
        TDS_RESULT_TYPE8,
        TDS_RESULT_TYPE7,

        TDC_SELECT_ACCTERMINAL,
        TDC_ACCGROUPNAME,
        TDC_NEWACCGROUPLIST,
        TDC_ADD_NEW,
        TDC_SET_ACCGROUPTOTERMINAL,
        TDC_SET_ACCGROUPTOUSER,
        TDS_SELECTTERMINAL,
        TDS_ENTER_ACCGROUPNAME,
        TDS_DEFAULTCODE_NOTDELETE,

        TDS_SET_BASICTIME,
        TDS_STARTTIME,
        TDS_ENDTIME,
        TDS_INVALIDSETTIME,
        TDS_ENTER_WORKNAME,

        TDS_NOEXISTMAPCODE,
        TDS_NOEXISTMEALCODE,
        TDS_NOEXISTMEALSCODE,

        TDC_SETSETVER,
        TDC_SETPWD,
        TDC_SETMAIL,
        TDC_SETWORKOPTION,
        TDC_SETETCOPTION,

        TDS_EXCEEDMAXCOUNT,
        TDS_INITSETTINGS,
        TDS_REGTERMINALLIST,
        TDS_REGEMPLOYEELIST,
        TDS_REGVISITORLIST,
        TDS_REGBLACKLISTLIST,
        TDS_LOADUSERINFO,
        TDS_SELECTEDTIMEZONE,
        TDS_SELECTEDACCTIME,
        TDS_SELECTEDACCAREA,
        TDS_SELECTEDACCGROUP,

        TDS_YESTERDAY,
        TDS_TODAY,
        TDS_OVERNIGHT,

        TDS_UPDATE_INFO,
        TDS_UPDATE_ADDRESS,
        TDS_UPDATE_LIST,
        TDS_UPDATE_AFTEREXEFILE,

        TDS_INIT_EMPLOYELIST,
        TDS_INIT_VISITORLIST,

        TDS_FINDUSERFROMFP,

        TDS_MOD_TERMINAL,
        TDS_MOD_USER,
        TDS_MOD_VISITOR,
        TDS_OUT_LOGRECORD,
        TDS_DEL_LOGRECORD,
        TDS_ETC_MANAGEMENT,

        /// <summary>
        /// 삭제할 리스트를 선택해 주세요
        /// </summary>
        TDS_SELECT_DELETELIST,
        /// <summary>
        /// 삭제할 리스트가 없습니다.
        /// </summary>
        TDS_NOTEXIST_DELETELIST,
        TDS_SET_ACCESS,
        TDS_SET_MAP,

        TDS_TOTALCOUNT,

        TDS_DURESS,
        TDS_PICTURE,

        TDS_BLACKLIST_NOMANAGE,

        TDS_CHANGECONFIG_RESTART,
        TDS_INVALID_EMAIL,

        TDS_ONLYMDBBACKUP,
        TDS_DUPLICATE_LOCKTIME,
        TDS_MENU,
        TDS_COPYING_TOFILE,

        TDS_ZONEINFO,
        TDS_MOVETRACK,
        TDS_USERINAREA,

        // 모바일 키
        TDE_MOBILEKEY_MANAGEMENT,
        /// <summary>
        /// 타임존 형식이 틀렸습니다(GMT+HH:MM)
        /// </summary>
        TDS_IMKEY_MSG010,
        /// <summary>
        /// 입력값을 확인하시기 바랍니다.
        /// </summary>
        TDS_IMKEY_MSG020,
        /// <summary>
        /// 이메일을 이미 발송하였습니다.(5분 이후 재발송 요청)
        /// </summary>
        TDS_IMKEY_MSG030,
        /// <summary>
        /// 사용자가 존재하지 않습니다
        /// </summary>
        TDS_IMKEY_MSG101,
        /// <summary>
        /// 비밀번호가 일치하지 않습니다
        /// </summary>
        TDS_IMKEY_MSG102,
        /// <summary>
        /// 사용자 계정 또는 비밀번호가 일치하지 않습니다
        /// </summary>
        TDS_IMKEY_MSG103,
        /// <summary>
        /// 사용자 등록이 실패했습니다
        /// </summary>
        TDS_IMKEY_MSG201,
        /// <summary>
        /// 이미 등록된 사용자입니다
        /// </summary>
        TDS_IMKEY_MSG202,
        /// <summary>
        /// 사용자 수정이 실패했습니다
        /// </summary>
        TDS_IMKEY_MSG203,
        /// <summary>
        /// 등록되지 않은 고객사입니다
        /// </summary>
        TDS_IMKEY_MSG205,
        /// <summary>
        /// 비밀번호는 필수 입력입니다
        /// </summary>
        TDS_IMKEY_MSG206,
        /// <summary>
        /// 이메일 형식이 맞지 않습니다.
        /// </summary>
        TDS_IMKEY_MSG207,
        /// <summary>
        /// 이미 등록된 전화번호 입니다.
        /// </summary>
        TDS_IMKEY_MSG208,
        /// <summary>
        /// 등록 가능한 관리자 수를 초과하였습니다.
        /// </summary>
        TDS_IMKEY_MSG209,
        /// <summary>
        /// 단말기 등록이 실패했습니다
        /// </summary>
        TDS_IMKEY_MSG210,
        /// <summary>
        /// 시리얼 번호에 해당하는 정보가 존재하지 않습니다.
        /// </summary>         
        TDS_IMKEY_MSG211,
        /// <summary>
        /// 사이트 코드 또는 고객사명을 입력하세요
        /// </summary>
        TDS_IMKEY_MSG301,
        /// <summary>
        /// 이미 등록된 단말기입니다
        /// </summary>
        TDS_IMKEY_MSG302,
        /// <summary>
        /// 단말기 수정이 실패했습니다
        /// </summary>
        TDS_IMKEY_MSG303,
        /// <summary>
        /// 단말기가 존재하지 않습니다
        /// </summary>
        TDS_IMKEY_MSG304,
        /// <summary>
        /// 키 등록이 실패했습니다
        /// </summary>
        TDS_IMKEY_MSG401,
        /// <summary>
        /// 등록되지 않은 단말기입니다
        /// </summary>
        TDS_IMKEY_MSG402,
        /// <summary>
        /// 키 유효기간을 확인하세요
        /// </summary>
        TDS_IMKEY_MSG403,
        /// <summary>
        /// 키가 존재하지 않습니다
        /// </summary>
        TDS_IMKEY_MSG404,
        /// <summary>
        /// 키 유효기간이 만료되었습니다
        /// </summary>
        TDS_IMKEY_MSG405,
        /// <summary>
        /// 폐기된 키입니다
        /// </summary>
        TDS_IMKEY_MSG406,
        /// <summary>
        /// 이미 발급된 모바일키입니다
        /// </summary>
        TDS_IMKEY_MSG407,
        /// <summary>
        /// 잘못된 인증번호입니다
        /// </summary>
        TDS_IMKEY_MSG408,
        /// <summary>
        /// 갱신은 종료일 기준으로 1개월 전부터 가능합니다
        /// </summary>
        TDS_IMKEY_MSG409,
        /// <summary>
        /// 임시키는 허용되지 않습니다.
        /// </summary>
        TDS_IMKEY_MSG410,
        /// <summary>
        /// 모바일카드 발급이 초과되었습니다.
        /// </summary>
        TDS_IMKEY_MSG411,
        /// <summary>
        /// 유효하지 않은 token입니다
        /// </summary>
        TDS_IMKEY_MSG501,
        /// <summary>
        /// 만료된 token 입니다
        /// </summary>
        TDS_IMKEY_MSG502,
        /// <summary>
        /// client 정보 오류
        /// </summary>
        TDS_IMKEY_MSG503,
        /// <summary>
        /// 사용자 정보 오류
        /// </summary>
        TDS_IMKEY_MSG504,
        /// <summary>
        /// grant type 오류
        /// </summary>
        TDS_IMKEY_MSG505,
        /// <summary>
        /// 사용정지된 사용자
        /// </summary>
        TDS_IMKEY_MSG506,
        /// <summary>
        /// 재발급 5회 초과 시도
        /// </summary>
        TDS_IMKEY_MSG507,
        /// <summary>
        /// 권한이 없는 사용자입니다
        /// </summary>   
        TDS_IMKEY_MSG508,
        /// <summary>
        /// 기타 인증오류
        /// </summary>   
        TDS_IMKEY_MSG509,
        /// <summary>
        /// 기타 오류
        /// </summary>
        TDS_OTHER_ERROR,
        /// <summary>
        /// 저장 시 즉시 발급
        /// </summary>
        TDC_MOBILE_IMMEDIATELY_ISSUE,
        /// <summary>
        /// ACU 웹브러우저 상세 화면
        /// </summary>
        TDT_ACU_WEBBROWSER,
        TDS_DATA_EXPORT,
        TDS_SECURITY,
        TDS_LOGON_FAILED,
        TDS_DB_BACKED_UP,
        TDS_ACCESSGROUP_CHANGED,
        TDS_BRANCH_CHANGED,
        TDS_DEPARTMENT_CHANGED,
        TDS_TITLE_CHANGED,
        TDS_HOLIDAY_CHANGED,
        TDS_AUTHORITY_CHANGED,
        TDS_WORKSHIFT_CHANGED,
        TDS_WORKTYPE_CHANGED,
        TDS_WORKMONEY_CHANGED,
        TDS_ANTIPASSBACK_CHANGED,
        TDS_FINGERPRINT_CHANGED,
        TDS_TERMINAL_CHANGED,
        TDS_EMPLOYEE_CHANGED,
        TDS_VISITOR_CHANGED,
        TDS_BLACKLIST_CHANGED,
        TDS_SUCCEED_SYNCH_EMPLOYE,
        TDS_NOTIFICATION,
        TDS_VIDEODEVICE,
        TDS_COMPRESSIONCODEC,
        TDS_AUDIODEVICE,
        TDS_CAPTURE,
        TDS_NET2_USED,
        TDS_DB_CONNECT_INFO,

        TDS_STOP,
        TDS_AUTO_START,
        TDS_STOP_SERVER,
        TDS_RESTART_SERVER,
        TDS_START_SERVER,
        TDS_AUTOREFRESH,
        
        /// <summary>
        /// 서버 사용자와 단말기 사용자가 다릅니다.
        /// </summary>
        TDS_DIFFERENT_SERVERANDTERMINAL,

        TDS_START,
        TDS_LIVE_VIDEO,

        TDS_REQ_HOLIDAYS,
        /// <summary>
        /// 데이터베이스 연결 실패
        /// </summary>
        TDS_DB_CONN_FAIL,

        TDS_MOBILECARD_MANAGER_LOGIN,
        TDC_LOGOUT,
        TDC_SIGNUP,
        TDS_CUSTOMER_NAME,
        TDS_INPUT_CUSTOMER_NAME,
        TDS_MOBILEKEY_SUCCESS_LOGOUT,
        TDS_MOBILEKEY_FAIL_LOGOUT,
        TDS_MOBILEKEY_FAIL_LOGIN,
        TDS_MOBILEKEY_NOT_ADMIN_LOGON,
        TDS_MOBILEKEY_SUCCESS_ISSUED,
        TDS_MOBILEKEY_FAIL_ISSUED,
        TDS_MOBILEKEY_PURCHASE_LINK,
        TDS_ACCESS_MODE,
        TDS_MOBILEKEY_CHANGE_LOGIN,
        TDS_MOBILEKEY_NOT_AND_COMBO,
        TDS_MOBILEKEY_DISCARDED,
        TDS_MOBILEKEY_REQ_FAILED,

        TDC_ALL_FILE,
        TDS_REGFACE_FAIL_START,

//#if true   //황덕하: 서버얼굴인증 테스트
//        TDE_SET_FACESERVERAUTH,
//        TDE_SET_FACESERIALPATH,
//        TDS_USE_FACESERVER,
//#endif

        TDS_PRESS_ENTER_FOR_SETTING,
        TDS_REG_CANCELED,

        // 인증 로그 저장 확장
        TDS_SAVEOPTION,
        TDS_SAVE_FIELD_ORDER,
        TDS_INSERT_DATESEPARATOR,
        TDS_INSERT_TIMESEPARATOR,
        TDS_TERMINAL_IDNAME,
        TDS_AUTHMODE_SUBSTITUTION,
        TDS_SAVE_ONLYAUTHSUCCESS,
        TDS_SAVE_ONLYINOUTRESULT,
        TDC_SAVE_EX,
        TDS_REMOVE_DUPLICERTIFICATE,
        /// <summary>
        /// 조회 조건이 변경 되었습니다.
        /// </summary>
        TDS_CHANGE_SEARCHCONDITION,

        /// <summary>
        /// Mobilekey user can not assign the an administrator.
        /// </summary>
        TDS_MOBILEKEY_NOT_ASSIGN_ADMIN,
        /// <summary>
        /// 중복 허용
        /// </summary>
        TDS_ALLOW_DUPLICATE,
        TDS_ENROLL_FROM_TERMINAL,
        TDS_REG_5FACE,

        TDS_INPUT_IPADDRESS,
        /// <summary>
        /// 해당 시간이 이미 존재합니다.!!!"-"The time is already existed"
        /// </summary>
        TDS_EXIST_TIME,
        TDS_SELECT_ITEM,

        /// <summary>
        /// 단말기에서 가져오기
        /// </summary>
        TDS_IMPORTFROMTERMINAL,
        /// <summary>
        /// 파일에서 가져오기
        /// </summary>
        TDS_IMPORTFROMFILE,

        TDS_LIVE_DETECT_LEVEL,

        TDS_ONLYSUCCESSPOPUP,
        TDS_FIELD_SEPARATION,

        TDS_OUTPUT_STATE_INOUT, // 월간 출퇴근 현황
        
        /// <summary>
        /// 모바일키 기간 만료
        /// </summary>
        TDS_RESULT_PERIOD_BEFORE,

        TDS_MEAL_MENU1,
        TDS_MEAL_MENU2,
        TDS_MEAL_MENU3,
        TDS_MEAL_MENU4,
        
        TDS_AUTH_MODE_EX1,
        TDS_AUTH_MODE_EX2,
        TDS_AUTH_MODE_EX3,
        TDS_AUTH_MODE_EX4,
        TDS_AUTH_MODE_EX5,
        TDS_AUTH_MODE_EX6,
        TDS_AUTH_MODE_EX7,
        TDS_AUTH_MODE_EX8,
        TDS_AUTH_MODE_EX9,
        TDS_AUTH_MODE_EX10,
        TDS_AUTH_MODE_EX11,
        TDS_AUTH_MODE_EX12,
        TDS_AUTH_MODE_EX13,
        TDS_AUTH_MODE_EX14,
        TDS_AUTH_MODE_EX15,
        TDS_AUTH_MODE_EX16,
        TDS_AUTH_MODE_EX17,
        TDS_AUTH_MODE_EX18,
        TDS_AUTH_MODE_EX19,
        TDS_AUTH_MODE_EX20,
        TDS_AUTH_MODE_EX21,
        TDS_AUTH_MODE_EX22,
        TDS_AUTH_MODE_EX23,
        TDS_AUTH_MODE_EX24,
        TDS_AUTH_MODE_EX25,
        TDS_AUTH_MODE_EX26,
        TDS_AUTH_MODE_EX27,
        TDS_AUTH_MODE_EX28,
        TDS_AUTH_MODE_EX29,
        TDS_AUTH_MODE_EX30,
        TDS_AUTH_MODE_EX31,
        TDS_AUTH_MODE_EX32,
        TDS_AUTH_MODE_EX33,
        TDS_AUTH_MODE_EX34,
        TDS_AUTH_MODE_EX35,
        TDS_AUTH_MODE_EX36,
        TDS_AUTH_MODE_EX37,
        TDS_AUTH_MODE_EX38,
        TDS_AUTH_MODE_EX39,
        TDS_AUTH_MODE_EX40,

        /// <summary>
        /// Unique로 관리자 로그인
        /// </summary>
        TDS_LOGIN_UNIQUEID,
        /// <summary>
        /// 마지막 필드에 텍스트 삽입 
        /// </summary>
        TDS_INSERT_LAST_FIELD,
        /// <summary>
        /// 연결된 단말기만 동기화
        /// </summary>
        TDS_AUTO_ONLY_CONNTERMINAL,
        /// <summary>
        /// 오른쪽 사이드 메뉴 고정 유무
        /// </summary>
        TDS_MENU_COLLAPSED,
        /// <summary>
        /// 단말기 사용자 삭제 시 사용자 확인
        /// </summary>
        TDS_CONFIRM_DELETEUSER,
        /// <summary>
        /// 조회 결과 (Result of search)
        /// </summary>
        TDS_RESULT_SEARCH,
        TDS_MONITOR_SYSTEM_SYNC , //시스템 동기화 감시 함"-"Monitor system sync"

        TDS_APPLY, //적용"-
        /// <summary>
        /// 자동 동기화, Auto Sync
        /// </summary>
        TDS_AUTO_SYNC,
        TDS_PWD1_NOTUSE,
        /// <summary>
        /// 유사 지문 체크
        /// </summary>
        TDS_CHECK_SIMILAR_FP,
        /// <summary>
        /// 유사 얼굴 체크
        /// </summary>
        TDS_CHECK_SIMILAR_FA,
        /// <summary>
        /// 유사 얼굴 등록 허용
        /// </summary>
        TDS_ALLOW_SIMILAR_FACE,
        /// <summary>
        /// 이미 중복 등록된 얼굴이 있습니다.!!!"-"There are duplicate registered faces"
        /// </summary>
        TDS_DUPLICATE_REG_FACE, 
        // 주52시간 관련된 출력물
        TDC_OUTPUT_WEEK_RESULT,
        TDE_OUTPUT_WEEK_RESULT,
        TDC_SET_WEEK_ALARM,
        TDC_START_WEEK_DAY,
        TDC_ALARM_WEEK_TOTAL,
        TDC_ALARM_WEEK_EXTRA,
        TDC_SHOW_ALARM_LIST,
        TDC_BASIC_SUMMARY, // 기본근무 집계
        TDC_EXTRA_SUMMARY, // 초과근무 집계
        TDC_TOTAL_SUMMARY, // 전체근무 집계

        TDS_FAIL_NETWORK,   //네트워크 에러

        TDM_LIVEVIEW,       //라이브뷰
        TDM_REPORTS,        //기록조회
        TDM_OTHERS,          //기타
        TDM_ADVANCED,       //고급
        TDM_SETUP,          //설정(Setup)
        TDM_CONFIGURATION,  //구성(Configuration)

		//#Elevator
        TDC_ELEVATOR_FLOORS_SETTING,    //엘리베이트 층 설정
        TDC_BASEMENT_FLOOR_COUNT,       //지하층 갯수
        TDS_GROUND_FLOOR_COUNT,         //지상층 갯수
        TDE_ACCESS_ELEVATOR_INFO,
        //~#Elevator
        TDS_NONE_SELECT_TERMINAL,
        TDS_MEAL_MENU5,

        TDS_USED_SAEALL,	// "새올 사용여부"

        //============= 홍채 ===================
        TDT_REGIRIS,             // "홍채 등록",  "Register lris"
        TDE_EMPLOYEE_REGIRIS,    // "홍채를 등록합니다" , "Register lris"
        TDS_ALLOW_SIMILAR_IRIS,  // "유사 홍채 등록 허용", , "Allows registration of similar lrises"
        TDS_DUPLICATE_REG_IRIS,  // "중복 등록된 홍채가 있습니다.", "There are duplicate registered lrises."

        //============= 백그라운드 파일 추가 (*.png, *.gif) =============
        TDC_BACKGROUND_FILE_PNG,
        TDC_BACKGROUND_FILE_GIF,

        // 시도행정 기능 추가 - 191210 otk
        TDS_USED_SIDO,
        TDS_SET_SIDO,
    }
}
