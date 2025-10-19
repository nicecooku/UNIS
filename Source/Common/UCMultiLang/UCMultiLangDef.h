#ifndef _UCMULTILANGDEF_H_
#define _UCMULTILANGDEF_H_
// 추가시 중간에 삽입하지 말고 뒤쪽에 추가하여 추가된 부분 파악이 쉽게하세요.

// Control계열(자리수영향받음)은 TDC_
// String계열은 TDS_로 
// Format 계열은 TDF_ 로 선언해서 사용하세요.
// USR : User, EMP:Employe, VST:Visitor, TNL : Terminal

#define	TDM_PRINT					100	// "인 쇄"-"Print"
#define	TDM_PAPER					105 // "용 지"-"Paper"
#define	TDM_RESET_COLUMN			110	// "항목 크기 초기화"-"Initialize the size of list"
#define	TDM_OK						115	// "확인(&O)"-"confirm"
#define	TDM_CANCEL					120	// "취소(&C)"-"Cancel"
#define	TDM_ADD						125	// "추가(&I)"-"Add"
#define	TDM_VISIT_FINISH			130	// "방문종료(&O)"-"Invalid visiting time"
#define	TDM_REGIST					135	// "등록(&R)"-"Registration"
#define	TDM_MODIFY					140	// "변경(&M)"-"Modify"
#define	TDM_DELETE					145	// "삭제(&D)"-"Delete"
#define	TDM_CLEAR					146	// "초기화(&C)"-"Clear"
#define	TDM_CLOSE					150	// "종료(&C)"-"Finish"
#define	TDM_SEARCH					155	// "조회(&S)"-"Search"
#define	TDM_SELECT					160	// "선택(&S)"-"Select"
#define	TDM_FILESAVE				165	// "파일저장(&F)"-"Save as file"
#define	TDM_VISITOR_SEARCH			170	// "방문자 조회(&S)"-"Search visitors"
#define	TDM_ENROLL					175	// "지문등록(&F)"-"Register fingerprint"
#define	TDM_CARD_READING			180	// "카드읽기"-"Read a card"
#define	TDM_PROGRAM_HELP			185	// "작업 선택(&V)"-"Select job"
#define	TDM_HELP					190	// "모니터링(&M)"-"Monitoring"
#define	TDM_TERMINAL_MANAGEMENT		195	// "단말기 관리(&T)"-"Terminal configuration"
#define	TDM_USER_MANAGEMENT			200	// "사원 관리(&E)"-"Manage employee"
#define	TDM_VISITOR_MANAGEMENT		205	// "방문객 관리(&V)"-"Manage visitor"
#define	TDM_ENVIRONMENT_SETTINGS	210	// "옵션 설정(&O)"-"Option setting"
#define	TDM_CARDLAYOUT_SETTINGS		215	// "카드 레이아웃 설정(&C)"-"Card layout setting"
#define	TDM_RECEIVE_FROM_TERMIAL	220	// "위겐드통신 설정(&W)"-"Wiegand setting"
#define	TDM_MANAGEMENT_LOG			225	// "인증서버 접속(&O)"-"Server setting"
#define	TDM_DATA_QUERY				227	// "데이터 조회(&D)"-"Data Query"
#define	TDM_TOOLS					230	// "도구(&T)"-"?????"
#define	TDM_MASTER_PWD_CHANGE		235	// "마스타 비밀번호변경(&M)"-"Change master password"
#define	TDM_SYSTEM					240	// "등록 정보(&I)"-"Registration info"

#define	TDM_MANAGEMENT_DATA			241	// "자료관리(&D)"
#define	TDM_MANAGEMENT_COMPANY		245	// "사업장 등록(&O)"-"Register company"
#define	TDM_MANAGEMENT_HOLIDAY		250	// "공휴일 등록(&H)"-"Register holiday"
#define	TDM_MANAGEMENT_AUTHORITY	255	// "관리권한 등록(&A)"-"Admin level"
#define	TDM_MANAGEMENT_ANTIPASSBACK	260	// "안티패스백 등록(&B)"-"Register Antipassback"
#define	TDM_IMPORT_USER				265	// "사용자 가져오기(&G)"-"Download user"
#define	TDM_IMPORT_LOG				266	// "인증기록 가져오기(&G)"-"Download user"

#define	TDM_OTHER					270	// "기 타(&E)"-"ETC(&E)"
#define	TDM_TRAYICON				275	// "트레이아이콘(&T)"-"Tray_Icon"
#define	TDM_PROGRAM_INFO			280	// "프로그램 정보(&A)"-"Program info"
#define	TDM_EXIT					285	// "종 료(&X)"-"Exit program"
#define	TDM_ACTIVE					290	// "활성화(&A)"-"Active"
#define	TDM_OPEN_DOOR				295	// "출입문 개방(&O)"-"Open door"
#define	TDM_DOOR_UNLOCK				296	// "출입문 해정(&U)"-"Door Unlock"
#define	TDM_DOOR_LOCK				297	// "출입문 시정(&L)"-"Door Lock"
#define	TDM_GET						300	// "가져오기(&G)"-
#define	TDM_REGET					305	// "다시가져오기(&G)"-
#define	TDM_APPLY					310	// "적용(&A)"-
#define	TDM_OTHER_TERMINAL_APPLY	315	// "다른장치에 적용(&O)"-
#define	TDM_SAVE					320	// "저장(&S)"-
#define	TDM_ISSUE_CARD				325	// "카드 발행"-
#define	TDM_SEND_TO_TERMINAL		330	// "카드 설정 단말전송(&T)"-
#define	TDM_ISSUE_FPCARD			335	// "지문 카드 발행(&F)"-
#define	TDM_REFRESH					340	// "새로고침"-
#define	TDM_SETTINGS				345	// "설정"-
#define TDM_DB_BACKUP				350 // "데이터베이스 백업(&B)
#define TDM_NOTICE					355 // 공지사항 전송
#define TDM_OPEN					360 // 열기(&O)
#define TDM_SEND					365 // 전송(&S)
#define TDM_GROUP_SHIFT_SETTINS		370	// 출입그룹 Shift 설정
#define TDM_INITIALIZATION			375	// 초기화(&I)

#define	TDS_MASTER_ADMIN			1000	// "마스타 관리자"-"Master Adminster"
#define	TDS_ADMIN					1050	// "관리자"-"Admin"
#define	TDS_UNASSIGNED_CODE			1055	// "미지정"-"No designation"
#define	TDS_ADMIN_LEVEL0			1060	// "일반 사용자"-"User"
#define	TDS_ADMIN_LEVEL1			1065	// "부서 관리자"-"Aepartment Admin"
#define	TDS_ADMIN_LEVEL2			1070	// "단말 관리자"-"Terminal Admin"
#define	TDS_ADMIN_LEVEL3			1075	// "사업장관리자"-"Site Admin"
#define	TDS_ADMIN_LEVEL4			1080	// "전체 관리자"-"Main Admin"

#define	TDS_SET_LOCAL				1135	// "로컬 환경 설정"-"Set Local environment"
#define	TDS_INFO_MANAGEMENT			1140	// "기준 정보 관리"-"standard data management"
#define	TDS_DATA_BACKUP				1145	// "자료 백업 및 원복"-"Data backup"
#define	TDS_DEL_ACCESSLOG			1150	// "인증 결과 삭제"-"Delete authentication result"
#define	TDS_DEL_TA_DATA				1155	// "근태 결과 삭제"-"Delete T&A result"
#define	TDS_DEL_MEAL_DATA			1160	// "식수 결과 삭제"-"Delete meal management result"

#define	TDS_TERMINAL				1165	// "단말기"-"Terminal"
#define	TDS_SETTING_AREA_TIME		1170	// "통제 구역, 시간 등록"-"Limited access area, Set time"
#define	TDS_SETTING_AC_AREA			1175	// "출입 통제 지정 및 수정"-"Set access control area and edit"
#define	TDS_SETTING_TA				1180	// "근태 설정 및 처리"-"Set T&A and process"
#define	TDS_SETTING_MEAL			1185	// "식수 설정 및 처리"-"Set Meal control and process"

#define	TDS_REG_USER				1190	// "사원 정보 등록"-"Register user info"
#define TDS_REG_ADMIN				1191	// "관리자 등록" - "Admin Register"
#define	TDS_REG_VISITOR				1195	// "방문자 정보 등록"-"Register a visitor"
#define	TDS_REG_PAYROLL				1200	// "시급 정보 등록"-"Set"
#define	TDS_REG_TA					1205	// "근태 정보 등록"-"Set T&A"
#define	TDS_REG_MEAL				1210	// "식수 정보 등록"-"Set Meal control"
#define	TDS_MODIFY_USER				1215	// "사원 정보 수정"-"Modify user info"
#define TDS_MODIFY_ADMIN			1216	// "관리자 수정"-"Admin Modify"
#define	TDS_MODIDFY_TA				1220	// "근태결과 수정(시급포함)"-"Modify T&A result"
#define	TDS_MODIFY_MEAL				1225	// "식수 결과 수정"-"Modify Meal control result"

#define	TDS_PRINT_USER				1230	// "사원 기록 출력"-"Print record"
#define	TDS_PRINT_VISITOR			1235	// "방문자 기록 출력"-"Print visitor's record"
#define	TDS_DATA_DELETE				1240	// "자료 삭제"-"Delete report"
#define	TDS_ENVIRONMENT_SETTINGS	1245	// "환경 설정"-"Environment registration management"
#define	TDS_USER					1250	// "사용자"-"User"
#define	TDS_ACCESS_CONTROL			1255	// "출입 통제 관리"-"Access control management"
#define	TDS_TIME_ATTENDANCE			1260	// "근태 관리"-"T/A"
#define	TDS_MEAL					1265	// "식수 관리"-"Meal"
#define	TDS_SCHOOL					1270	// "학사 관리"-"School"
#define	TDS_PEOPLECOUNT				1275	// "Shit Management(S)"-"Process in / out"
#define TDS_CHART_PROPERTY			1277	// 챠트 속성
#define TDS_PROCESS_ON_IN			1279	// IN 데이터를 기준으로 처리
#define TDS_PROCESS_ON_OUT			1281	// OUT 데이터를 기준으로 처리
#define TDS_PROCESS_ON_AVERAGED		1283	// IN/OUT 데이터의 평균 데이터를 기준으로 처리
#define TDS_COMPANY_NAME			1285	// 회사명
#define TDS_COMPANY_LOGO			1287	// 회사명
#define TDS_CHART_COLOR				1289	// 챠트 색상
#define TDS_DATA_PROCESSING			1291	// 데이터 처리
#define TDS_BATCH_PROCESS			1293	// BATCH 작업
#define TDS_AUTO_BATCH				1295	// 자동 처리
#define TDS_BATCH_TIME				1297	// 처리 시간
#define TDS_PROCESSING_DAYS			1299	// 처리 일수

#define	TDS_ID						1320	// "ID   "-"ID"
#define	TDS_CODE					1325	// "코드  "-"Code"
#define	TDS_NAME					1330	// "이름  "-"Name"
#define	TDS_UNIQUEID				1335	// "사원번호"-"Employee number"
#define	TDS_SOCIALID				1340	// "고유번호"-"Social number"
#define	TDS_BRANCH					1345	// "사 업 장"-"Company name"
#define	TDS_DEPARTMENT				1350	// "소속부서"-"Department"
#define	TDS_TITLE					1355	// "사원직급"-"Title"
#define	TDS_AUTHORITY				1360	// "관리권한"-"Authority"
#define	TDS_CODE_TA					1365	// "근태코드"-"Time & attendance code"
#define	TDS_CODE_MEAL				1370	// "식수코드"-"Meal control code"
#define	TDS_CODE_PAYROLL			1375	// "시급코드"-"Payroll code"

#define	TDS_PASSWORD				1377	// "비밀번호"-"Password"
#define TDS_OLDPWD					1380	//"기존 비밀번호" "Old password"
#define TDS_NEWPWD					1381	//"새 비밀번호" "Old password"
#define	TDS_INPUTPWD				1385	// "비밀번호 입력 "-
#define	TDS_CONFIRMPWD				1390	// "비밀번호 확인 "-
#define	TDS_PHONE					1395	// "전화번호  "-"Telephone"
#define	TDS_ADDRESS					1400	// "거주주소  "-"Address"
#define	TDS_EMAIL					1405	// "Email 주소"-"Email address"
#define	TDS_OTHER					1410	// "기타 사항 "-"Etc"
#define	TDS_CARDREADING				1415	// "카드읽기 "-"Read a card"
#define	TDS_REGISTLEVEL				1420	// "등록 Level"-"Register Level"
#define	TDS_AUTHLEVEL				1425	// "인증 Level"-"Authentication Level"
//#define	TDS_ACCESSGROUP				1430	// "출통그룹"-"Access Group"
#define	TDS_IDENTIFICATION			1435	// "1:N 인증허용"-"1:N authentication"
#define	TDS_VISITOR					1437	// "방문객"-"Visitor's company"
#define	TDS_VISITOR_COMPANY			1440	// "방문객 회사"-"Visitor's company"
#define	TDS_VISITOR_INFO			1445	// "방문객 정보"-"Visitor info"
#define	TDS_VISIT_BRANCH			1450	// "방문 사업장"-"visitor's office"
#define	TDS_VISIT_DEPARTMENT		1455	// "방문 부서"-"Visitor's department"
#define	TDS_VISIT_PERSON			1460	// "방문 대상"-"Purpose of visiting"
#define	TDS_VISIT_PURPOSE			1465	// "방문 목적"-"Purpose of visiting"
#define	TDS_VISIT_PERIOD			1470	// "방문 기간"-"Period of visiting"
#define	TDS_PERIOD					1475	// "기간 설정"-"Access duration"
#define	TDS_CONDITION_SETTING		1480	// "조건 설정"-"set condition"
#define	TDS_BASIC_CONDITION			1485	// "기본지정"-"Basic setting"
#define	TDS_DETAIL_CONDITION		1490	// "세부지정"-"Define details"
#define	TDS_RESULT					1495	// "결과"-"Result"

#define	TDS_LOCATION				1525	// "설치 장소"-"Place of installation"
#define	TDS_REGDATE					1530	// "등록 일시"-"Date of registration"
#define	TDS_ANTIPASSBACK			1535	// "패스백 규정"-"Set antipass back"
#define	TDS_ZONE_ENTER				1540	// "구역 입구"-"Enter area"
#define	TDS_ZONE_EXIT				1545	// "구역 출구"-"Exit area"
#define TDS_ZONE_OUT				1546	// "외부 구역"-"Out Area"
#define	TDS_UNASSIGNED_ADMIN		1550	// "관리 가능한 관리자"-"Possible admin"
#define	TDS_ASSIGNED_ADMIN			1555	// "관리 지정된 관리자"-"Designated admin"
#define	TDS_UNASSIGNED_TERMINAL		1556	// "관리 가능한 단말기"-"Possible control terminal"
#define	TDS_ASSIGNED_TERMINAL		1557	// "관리 대상 단말기"-"Target control terminal"
#define	TDS_UNASSIGNED_FIELD		1558	// "관리 가능한 단말기"-"Possible control terminal"
#define	TDS_ASSIGNED_FIELD			1559	// "관리 대상 단말기"-"Target control terminal"

#define	TDS_HOLIDAY					1560	// "공휴일 추가 / 삭제"-"Add / Delete Holiday"
#define	TDS_DATE					1565	// "지정날짜"-"Set date"
#define	TDS_ADMINID					1575	// "관리자 ID"-"Admin ID"
#define	TDS_IPADDRESS				1590	// "UDB 서버 주소"-"UDB server address"
#define	TDS_TCPPORT					1595	// "포트"-"port"
#define	TDS_BASIC					1610	// "서버 옵션 설정"-"Set server option"
#define	TDS_FPCOUNT					1615	// "지문등록개수"-"registered fingerprint number"
#define	TDS_TERMINALID_LENGTH		1625	// "단말기 ID 자릿수(0..9)"-"Terminal ID length"
#define	TDS_USERID_LENGTH			1630	// "사용자 ID 자릿수(0..9)"-"User ID length"
#define	TDS_UNIQUEID_LENGTH			1635	// "고유번호 자릿수(0..20)"-"number of length"
#define	TDS_VISITORID_RANGE			1640	// "방문객 ID 범위"-"Visitor ID length"
#define	TDS_POLLING_INTERVAL		1650	// "폴링 전송 시간 간격(초):"-"Polling transmission time interval(Second)"
#define	TDS_CARD_INFO				1655	// "카드 정보"-"Card Infomation"
#define	TDS_CARD_CAPACITY			1660	// "카드 용량 선택"-"select card capacity"
#define	TDS_CARD_SECTOR				1665	// "카드 섹터 수"-"Number of card sector"
#define	TDS_CARD_TYPE				1670	// "설정할 카드 종류"-"Type of card"
#define	TDS_MAX_MONITERING			1690	// "모니터링 리스트 최대 개수"-"Maximum number of monitoring list"
#define	TDS_MAX_SEARCH				1695	// "조회 리스트 출력 최대 개수"-"Max printable log data"
#define	TDS_MAX_POPUP				1700	// "화면표시 최대개수 (0..6)"-"Number of picture dialogs displayed on screen (0..6)"
#define	TDS_POPUPTIME				1705	// "자동 사라짐 시간 (0..100)"-"Timeout period of picture dialog"
#define	TDS_POPUPSIZE				1710	// "윈도우 크기 (0..2)"-"Size of window"
#define	TDS_PRINTING_FONT			1715	// "프리터 폰트 설정"-"Font setting"
#define	TDS_FONT					1720	// "프린터 폰트 이름"-"Font name for printing"
#define	TDS_FONTSIZE				1725	// "프린터 폰트 크기"-"the size of font for printing"
#define	TDS_MONITORING_WINDOW_SIZE	1740	// "보조 감시창 크기(50~500)"-"Size of the aid monitor"

#define	TDS_ALARM_POPUP				1750	// "경고창 설정"-"Setting alarm popup"
#define	TDS_ALARM_SOUND				1751	// "경고음 설정"-"Setting alarm sound"
#define	TDS_ALARM_SELECT			1752	// "표시 알람 선택"-"Popup Alarm Select"
#define	TDC_MATCHING_FAIL			1753	// "인증 실패"-"Matching Fail"
#define	TDC_NOT_USE					1760	// "사용안함"-"Not use"
#define	TDC_ALARM_BUZZ				1761	// "부저음"-"Buzz"
#define	TDC_ALARM_SOUND				1762	// "사운드"-"Sound"
#define	TDC_FIND					1763	// "찾기"-"Find"
#define	TDC_ALARM_POPUP_MAX			1764	// "경고창 최대 개수(1..20)"-"Max count of popup display(1..20)"
#define	TDC_ALARM_POPUP_SIZE		1765	// "경고창 크기(0..2)"-"Size of display"
#define	TDC_ALARM_POPUP_TIME		1766	// "경고창 유지 시간(0..600)"-"Time of alarm"

#define	TDS_MASTER_LOGON			1795	// "마스타 관리자 로그온(&M)"-"Master log on"
#define	TDS_UNIQUEID_EQUAL_USERID	1800	// "사원번호는 사용자ID를 그대로 사용함(자동생성)"-"Use employee number as a user ID"
#define	TDS_REG_SIMILAR_FP			1805	// "유사지문 등록 허용함"-"Permit Similar fingerprint to register"
#define	TDS_AUTO_LOGUPLOAD			1810	// "단말기 인증기록 단말 연결시 자동으로 받기"-"Automatically download log data from terminal"
#define	TDS_SAVE_SUCCESSLOG			1815	// "인증 성공 기록만 저장"-"Save the record of authentication'success"
#define TDS_NORMAL_DOOREVENT		1816	// "정상적인 출입문 열림/닫힘 로그 저장함"-"Save log for normally door open and close"
#define	TDS_AUTO_USERDOWN			1820	// "사용자 정보 변경시 단말기로 자동 동기화"-"Auto synchronize termianl when user infor is changed."
#define	TDS_TRAY_MASTERLOGON		1825	// "트레이아이콘 열때 다시 로그온 함"-"Relog on when tray icon is opened"
#define	TDS_REMOTE_CONTROL			1826	// "출입문 원격제어 사용함"-"Use of remote door open"
#define	TDS_MONITOR_CLIENT			1830	// "클라이언트 접속 감시 함"-"Monitor client access"
#define	TDS_MONITOR_TERMINAL		1835	// "단말기 접속 감시 함"-"Monitor terminal access"

#define	TDS_USER_SYNCTYPE0			1890	// "즉시 동기화"-"At once synchronizing"
#define	TDS_USER_SYNCTYPE1			1895	// "지정시간에 동기화"-"synchronizing in designation time"
#define	TDS_CARD_TYPE0				1900	// "일반 카드"-"Normal card"
#define	TDS_CARD_TYPE1				1905	// "지문 카드"-"Smart card"
#define	TDS_READ_TYPE0				1906	// "지문 카드"-"Smart card"
#define	TDS_READ_TYPE1				1907	// "지문 카드"-"Smart card"

#define	TDS_INPUTINFO				2135	// "입력 정보"-"input"
#define	TDS_BASIC_INFO				2140	// "사원 기본 정보"-"Basic user info"
#define	TDS_VISIT_INFO				2155	// "방문 정보"-"Visitor's info"
#define	TDS_AC_DATE_RANGE			2160	// "규제 기간 설정"-"Control period setting"
#define	TDS_AUTH_TYPE				2165	// "인증방식 선택"-"Select authentication method"
#define	TDS_FP_INFO					2170	// "지문 등록"-"Register fingerprint"
#define	TDS_PWD_INFO				2175	// "비밀번호 등록"-"Register password"
#define	TDS_PICTURE_INFO			2185	// "사진 등록"-"Register picture"
#define	TDS_ASSIGN_ADMIN			2200	// "단말기 관리자 지정"-"Designation for Administer of terminal"
#define	TDS_ASSIGN_TERMINAL			2201	// "관리대상 단말기 지정"-"Define controlled terminal"
#define	TDS_MANAGEMENT_SCOPE		2210	// "< 관리 범위 지정 >"-"Define control area"
#define	TDS_TERMINAL_TCPIP_SETTING	2215	// "단말기 네트워크 설정"-"Terminal network setting"

#define	TDS_DATABASE_SERVER			2225	// "데이타베이스 설정"-"DB setting"
#define	TDS_AUTH_SERVER				2230	// "인증 서버 설정"-"Set server"
#define	TDS_RESTRICTION				2235	// "로컬 옵션 설정"-"Local option setting"
#define	TDS_POPUP					2240	// "팝업 설정"-"Picture dialog setting"
#define	TDS_MONITORING_ITEM			2250	// "실시간 감시 항목"-"Real time monitoring list"

#define	TDS_ALL_TERMINAL			2365	// "<모든 단말기>"-"All terminals"
#define	TDS_ALL_USER				2370	// "<모든 사원>"-"All employees"
#define	TDS_ALL_VISITOR				2375	// "<모든 방문객>"-"All visitors"

#define	TDS_SEARCH_ALL				2435	// "모두 조회"-"Search all"
#define	TDS_RESULT_TYPE0			2505	// "1:N"-"1:N"
#define	TDS_RESULT_TYPE1			2510	// "1:1"-"1:1"
#define	TDS_RESULT_TYPE2			2515	// "지문카드"-"Smart card"
#define	TDS_RESULT_TYPE3			2520	// "카드"-"Card"
#define	TDS_RESULT_TYPE4			2525	// "비번"-"Password"
#define	TDS_RESULT_TYPE9			2530	// "In Open"-"In Open"
#define	TDS_SUCCESS					2595	// "성공"-"Success"
#define	TDS_FAIL					2600	// "실패"-"Fail"
#define	TDS_INVALID_USER			2605	// "미등록사용자"-"Invalid User"
#define	TDS_MATCHING_FAILED			2610	// "매칭실패"-"Not Matched"
#define	TDS_NO_PERMISSION			2615	// "권한없음"-"No Permission"
#define	TDS_CAPTURE_FAILED			2620	// "지문입력실패"-"Verify Fake"
#define	TDS_DUPLICATE				2625	// "중복"-"Duplicate"
#define	TDS_BAD_PASSBACK			2630	// "패스백실패"-"Bad Passback"
#define	TDS_SOFT_PASSBACK_SUCCESS	2631	// "소프트 패스백 성공"-"Soft Passback Success"
#define	TDS_SOFT_PASSBACK			2632	// "소프트 패스백"-"Soft Passback"
#define TDS_FACE_DETECTION			2635	// "얼굴인식실패"-"Face Detection"
#define	TDS_AUTH_MODE_1				2655	// "F1"-"F1"
#define	TDS_AUTH_MODE_TA_1			2656	// "출근"-"Attend"
#define	TDS_AUTH_MODE_MEAL_1		2657	// "조식"-"Breakfast"
#define	TDS_AUTH_MODE_2				2660	// "F2"-"F2"
#define	TDS_AUTH_MODE_TA_2			2661	// "퇴근"-"Leave"
#define	TDS_AUTH_MODE_MEAL_2		2662	// "중식"-"Lunch"
#define	TDS_AUTH_MODE_ACCESS		2665	// "출입"-"Access"
#define	TDS_AUTH_MODE_3				2670	// "F3"-"F3"
#define	TDS_AUTH_MODE_TA_3			2671	// "외출"-"Out"
#define	TDS_AUTH_MODE_MEAL_3		2672	// "석식"-"Dinner"
#define	TDS_AUTH_MODE_4				2675	// "F4"-"F4"
#define	TDS_AUTH_MODE_TA_4			2676	// "복귀"-"In"
#define	TDS_AUTH_MODE_MEAL_4		2677	// "야식"-"Supper"
#define	TDS_AUTH_MODE_MEAL_5		2678	// "간식"-"Snack"
#define	TDS_AUTH_MODE_F3_0			2680	// "F3+0"-"F3+0"
#define	TDS_AUTH_MODE_F3_1			2685	// "F3+1"-"F3+1"
#define	TDS_AUTH_MODE_F3_2			2690	// "F3+2"-"F3+2"
#define	TDS_AUTH_MODE_F3_3			2695	// "F3+3"-"F3+3"
#define	TDS_AUTH_MODE_F3_4			2700	// "F3+4"-"F3+4"
#define	TDS_AUTH_MODE_F3_5			2705	// "F3+5"-"F3+5"
#define	TDS_AUTH_MODE_F3_6			2710	// "F3+6"-"F3+6"
#define	TDS_AUTH_MODE_F3_7			2715	// "F3+7"-"F3+7"
#define	TDS_AUTH_MODE_F3_8			2720	// "F3+8"-"F3+8"
#define	TDS_AUTH_MODE_F3_9			2725	// "F3+9"-"F3+9"
#define	TDS_AUTH_MODE_F4_0			2730	// "F4+0"-"F4+0"
#define	TDS_AUTH_MODE_F4_1			2735	// "F4+1"-"F4+1"
#define	TDS_AUTH_MODE_F4_2			2740	// "F4+2"-"F4+2"
#define	TDS_AUTH_MODE_F4_3			2745	// "F4+3"-"F4+3"
#define	TDS_AUTH_MODE_F4_4			2750	// "F4+4"-"F4+4"
#define	TDS_AUTH_MODE_F4_5			2755	// "F4+5"-"F4+5"
#define	TDS_AUTH_MODE_F4_6			2760	// "F4+6"-"F4+6"
#define	TDS_AUTH_MODE_F4_7			2765	// "F4+7"-"F4+7"
#define	TDS_AUTH_MODE_F4_8			2770	// "F4+8"-"F4+8"
#define	TDS_AUTH_MODE_F4_9			2775	// "F4+9"-"F4+9"

#define	TDS_MANAGEMENT_MONITOR		2830	// "기록 관리"-"Record management"
#define	TDS_MANAGEMENT_TERMINAL		2835	// "단말기 관리"-"Terminal management"
#define	TDS_MANAGEMENT_USER			2840	// "사원 관리"-"Employee management"
#define	TDS_MANAGEMENT_VISITOR		2845	// "방문객 관리"-"Visitor management"
#define	TDS_CLEARLIST				2850	// "방문객 관리"-"Visitor management"
#define	TDS_INITIALIZATION			2905	// "모니터링 초기화"-"Initializing of monitoring"
#define	TDS_LOG_SEARCH				2909	// "인증기록 조회"-"Search dolog data"
#define	TDS_ADD_TERMINAL			2990	// "단말기 추가"-"Add terminal"
#define	TDS_ADD_USER				2991	// "단말기 추가"-"Add terminal"
#define	TDS_ADD_VISITOR				2992	// "단말기 추가"-"Add terminal"
#define	TDS_MODIFY_TERMINAL			2995	// "단말기 수정"-"Modify terminal"
#define	TDS_MODIFY_VISITOR			2997	// "단말기 수정"-"Modify terminal"
#define	TDS_DELETE_TERMINAL			3000	// "단말기 수정"-"Modify terminal"
#define	TDS_DELETE_USER				3001	// "단말기 수정"-"Modify terminal"
#define	TDS_DELETE_VISITOR			3002	// "단말기 수정"-"Modify terminal"
#define	TDS_DELETE_VISITED			3003	// "단말기 수정"-"Modify terminal"
#define	TDS_SETUP_TERMINAL			3005	// "단말기 옵션설정"-"Set options"
#define	TDS_UPGRADE_FIRMWARE		3010	// "펌웨어 전송"-"Transfer firmware"
#define	TDS_SETUP_ADMIN				3015	// "단말관리자 지정"-"Set Admin"
#define	TDS_SEND_TO_TERMINAL		3020	// "사용자 전송"-"Transfer user"
#define	TDS_TERMINAL_USER_MGR		3025	// "단말기 사용자 관리"-"Terminal user management"
#define	TDS_UPLOAD_ACCESSLOG		3030	// "인증 로그 받기"-"download log data"
#define	TDS_UPLOAD_AUDITLOG			3035	// "Audit 로그 받기"-"Donwload "
#define	TDS_UPLOAD_ALLLOG			3040	// "모든 로그 다시 받기"-"Re-download all of log data"
#define	TDS_ADD_AC_TIMEZONE			3045	// "타임존 설정"-"Time zone setting"
#define	TDS_ADD_AC_ACCESSTIME		3050	// "출입시간 설정"-"Access time setting"
#define	TDS_ADD_AC_ACCESSAREA		3055	// "출입구역 설정"-"Access area setting"
#define	TDS_ADD_AC_ACCESSGROUP		3060	// "출입그룹 설정"-"Access group setting"
#define	TDS_DELETE					3065	// "삭제"-"Delete"
#define	TDS_SECTOR					3885	// "Sector"-"Sector"
#define	TDS_BLOCK					3890	// "Block"-"Block"
#define	TDS_START					3895	// "Start"-"Start"
#define	TDS_LENGTH					3900	// "Length"-"Length"
#define	TDS_KEYTYPE					3905	// "Key Type"-"Key type"
#define	TDS_KEYVALUE				3910	// "Site Key Value"-"Site key value"
#define	TDS_CARDSERIAL				3915	// "카드 시리얼 번호"-"Serial number of card"
#define	TDS_ALL						3920	// "전체"-"Total"

#define	TDS_CONNECT				3935	// "접속"-"Connect"
#define	TDS_DISCONNECT			3940	// "해지"-"Disconnect"
#define	TDS_ICON				3945	// "아이콘"-"Icon"
#define	TDS_ACTIVE				3950	// "활성화"-"Activate"
#define	TDS_OK					3965	// "확인"-"Confirm"
#define	TDS_CANCEL				3970	// "확인"-"Confirm"
#define	TDS_TERMINALID			4020	// "단말기 ID"-"Terminal ID"
#define	TDS_TERMINALNAME			4025	// "단말기 명칭"-"Terminal Name"
#define	TDS_USERID			4030	// "사용자 ID"-"User ID"
#define	TDS_ADMINNAME			4040	// "관리자 이름"-"User name"
#define	TDS_PAYROLL			4115	// "시급설정"-"Salary setting"
#define	TDS_LAST_VISITING_DATE			4125	// "최종 방문일"-"Last visit date"
#define	TDS_FUNCTION			4175	// "기능구분"-"Divide functions"
#define	TDS_VERSION			4210	// "버전"-"Version"
#define	TDS_SECTION			4225	// "작업 분류"-"Section"
#define	TDS_TARGET			4230	// "작업 대상"-"Process"
#define	TDS_CONTENT			4235	// "작업 내용"-"Detail of working"
#define	TDS_TIME			4245	// "시간"-"Time"
#define	TDS_LOGONTYPE			4260	// "접속구분"-"Logon"
#define	TDS_MODE			4265	// "모드"-"Mode"
#define	TDS_TYPE			4270	// "인증"-"Authentication"
#define	TDS_CLASS			4285	// "구분"-"Classification"
#define	TDS_STATUS			4295	// "상태"-"Status"
#define	TDS_CLIENTID			4310	// "Client ID"-"Client ID"
#define	TDS_NUMBER			4315	// "번호"-"Number"
#define	TDS_NETWORK			4425	// "네트워크 설정"-"Network setting"
#define	TDS_LOCK			4430	// "잠금 설정"-"Lock setting"
#define	TDS_MARK_ALLSELECT			4550	// "▣"-"▣"
#define	TDS_MARK_ALLCANCEL			4555	// "□"-"□"
#define	TDS_MARK_ASCEND			4560	// "△"-"△"
#define	TDS_MARK_DESCEND			4565	// "▽"-"▽"
#define	TDS_OPEN			4570	// "열림"-"Open"
#define	TDS_CLOSE			4575	// "닫힘"-"Close"
#define	TDS_LOCKED			4590	// "잠김"-"Lock"
#define	TDS_MARK_COVER			4595	// "분리"-"Cover"
#define	TDC_NOT_CLOSE			4596	// "방치"-"Not Close"
#define	TDC_DOOR_PICK			4597	// "침입"-"Door Pick"
#define	TDC_LOCK_ERROR			4598	// "고장"-"Lock Error"
#define	TDC_EXTNAL_SIGN			4600	// "신호"-"Ext Signal"
#define	TDC_FIRE				4601	// "화재"-"Fire"
#define	TDC_PANIC				4602	// "패닉"-"Panic"
#define	TDC_POLICE				4603	// "방범"-"Police"
#define	TDS_NOTUSE				4665	// "패스백 제한 없음"-"Not use Antipassback"
#define	TDS_PASSBACK1			4670	// "통신 단절시 출입허용"-"Can access during disconnect network"
#define	TDS_PASSBACK2			4675	// "통신 단절시 출입금지"-"Can not access during disconnect network"
#define TDS_LIMITEDLEVEL1		4680	//"지문및 패스워드만 허용" "Permit Similar fingerprint and password"
#define	TDS_DATELIMIT0			4750	// "기간 제한 없음"-"Unlimited period"
#define	TDS_DATELIMIT1			4755	// "허용 기간 지정"-"Set permission's period"
#define	TDS_DATELIMIT2			4760	// "제한 기간 지정"-"Set limitation's period"
#define	TDS_FINGER_1			4865	// "오른손 엄지"-"Right thumb"
#define	TDS_FINGER_2			4870	// "오른손 검지"-"Right second finger"
#define	TDS_FINGER_3			4875	// "오른손 중지"-"Right middle finger"
#define	TDS_FINGER_4			4880	// "오른손 약지"-"Right third finger"
#define	TDS_FINGER_5			4885	// "오른손 소지"-"Right little finger"
#define	TDS_FINGER_6			4890	// "왼손 엄지"-"Left thumb"
#define	TDS_FINGER_7			4895	// "왼손 검지"-"Left second finger"
#define	TDS_FINGER_8			4900	// "왼손 중지"-"Left middle finger"
#define	TDS_FINGER_9			4905	// "왼손 약지"-"left third finger"
#define	TDS_FINGER_10			4910	// "왼손 소지"-"Left little finger"
#define TDS_COMPANY_INFO		4985    // "회사 정보"
#define TDS_BRANCH_INFO			4987    // "회사 정보"
#define TDS_DEPARTMENT_INFO		4990    // "회사 정보"
#define TDS_TITLE_INFO			4995    // "회사 정보"
#define TDS_HOLIDAY_INFO		5000
#define	TDS_LOG_INFO			5010	// "로그정보"-"Log data info"
#define	TDS_AUTHORITY_INFO			5015	// "관리 권한 등록"-"Register admin level"
#define	TDC_ALT_SERVER			5135	// "서버옵션"-"Server option"
#define	TDC_ALT_LOCAL			5140	// "로컬옵션"-"local option"
#define	TDS_SEARCH			5210	// "조회"-"Search"
#define	TDS_REGISTER			5215	// "등록"-"Register"
#define	TDS_MODIFY			5220	// "수정"-"Modify"
#define	TDS_SEND			5230	// "전송"-"Transfer"
#define	TDS_RECEIVE			5235	// "받기"-"Receive"

#define	TDF_SET_DTYMDHMS0			5295	// "yyyy/MM/dd HH:mm:ss"-"yyyy/MM/dd HH:mm:ss"
#define	TDF_SET_DTYYMMDD0			5300	// "yyyy년 MM월 dd일"-"yyyy year MM month dd day"
#define	TDF_SET_DTYYMMDD1			5305	// "yyyy/MM/dd"-"yyyy/mm/dd"
#define	TDF_SET_DTMMDD0			5310	// "MM월 dd일"-"mm month dd day"
#define	TDF_FMT_DTYYMMDD0			5315	// " %.4s년  %.2s월  %.2s일"-"%.4s year %.2s month %.2s day"
#define	TDF_FMT_DTMMDD0			5320	// "%02d월 %02d일"-"%02d month %02d day"
#define	TDF_FMT_DTMMDD1			5325	// "%.2s월 %.2s일"-"%.2s month  %.2s day"
#define	TDF_EMT_CARDSIZE1K			5335	// "1 K"-"1K"
#define	TDF_EMT_CARDSIZE4K			5340	// "4 K"-"4K"
#define	TDF_EMT_CARDSIZE8K			5345	// "8 K"-"8K"
#define	TDF_RESULT_SEARCH			5405	// "조회결과: %d건"-"Result of search : %d"
#define	TDF_RESULT_COUNT			5410	// "조회결과: 단말기 %ld건,  미전송개수(전체) %ld건"-"Result of search : terminal %ld. Miss unit(total) %ld"
#define	TDF_ERR_PROCESS				5415	// "작업수행 중 장애발생(CODE:%s), 관리자에게 문의바랍니다 !!!"-"Error is occured, please contact the admin"
#define	TDF_ERR_AUTHORITY			5420	// "당신은 %s 에대한 권한을 가지고 있지 않습니다 !!!"-"unautherized against %s"
#define	TDF_MSG_MANY_RESULT			5425	// "조회결과가 %ld건을 초과합니다. 기간을 나누어서 조회하세요 !"-"The result of seach is %ld, please divide the period to search again. "
#define	TDF_SENSING_DEVICE1_ON		5430	// 디바이스 센싱 알림(화재)
#define	TDF_SENSING_DEVICE1_OFF		5432	// 디바이스 센싱 알림(화재)
#define	TDF_SENSING_DEVICE2_ON		5435	// 디바이스 센싱 알림(화재)
#define	TDF_SENSING_DEVICE2_OFF		5437	// 디바이스 센싱 알림(화재)
#define	TDF_SENSING_DEVICE3_ON		5440	// 디바이스 센싱 알림(화재)
#define	TDF_SENSING_DEVICE3_OFF		5442	// 디바이스 센싱 알림(화재)
#define	TDF_SENSING_DEVICE4_ON		5445	// 디바이스 센싱 알림(화재)
#define	TDF_SENSING_DEVICE4_OFF		5447	// 디바이스 센싱 알림(화재)
#define	TDF_SENSING_DEVICE5_ON		5450	// 디바이스 센싱 알림(화재)
#define	TDF_SENSING_DEVICE5_OFF		5452	// 디바이스 센싱 알림(화재)

#define	TDS_CARDLAYOUT_INFO			5530	// "카드 레이아웃 설정"-"Card lay out setting"
#define	TDS_PRINT_PREVIEW			5535	// "인쇄 보기"-"Print preview"
#define TDS_PRINT					5536
#define TDS_SET_PAPER				5537
#define	TDS_REALTIME_MONITORING		5540	// "실시간 모니터링"-"Real time monitoring"
#define	TDS_USER_INFO				5550	// "사원 등록 정보"-"Registered employee info"
#define	TDS_TERMINAL_INFO			5555	// "단말기 등록 정보"-"Registered terminal info"
#define	TDS_ACCESSCONTROL_INFO		5560	// "출입통제 등록 정보"-"Registered Access info"
#define	TDS_PROGRAM_EXIT			5565	// "프로그램 종료"-"Program exit"
#define	TDS_ADMIN_LOGON				5575	// "서버 관리자 로그온"-"Admin log on"
//#define	TDS_REG_BRANCH			5580	// "사업장 등록"-"Register company info"
//#define	TDS_REG_DEPARTMENT			5585	// "부서 등록"-"Register department"
//#define	TDS_REG_TITLE			5590	// "직급 등록"-"Register title"
//#define	TDS_REG_HOLIDAY			5595	// "공휴일 등록"-"Register holiday"

#define	TDS_LOCAL_OPTION_SETTING		5605	// "로컬 환경 설정"-"Local environment setting"
#define	TDS_SERVER_OPTION_SETTING		5610	// "서버 환경 설정"-"Server environment setting"
#define	TDS_ALARM_OPTION_SETTING		5611	// "알람 옵션 설정"-"Alarm Option setting"
#define	TDS_ELSE_OPTION_SETTING			5612	// "기타 옵션 설정"-"Else Option setting"
#define	TDS_SEARCH_ACCESSLOG			5614	// "인증 기록 조회"-"Search log data"
#define	TDS_SEARCH_AUDITSERVER			5615	// "서버 작업내역 조회"-"Search the record of server's work"
#define	TDS_SEARCH_AUDITTERMINAL		5620	// "단말기 작업내역 조회"-"Search the record of Terminal's work"
#define	TDS_DATA_QUERY					5625	// "데이터 조회"-"Data Query"
#define	TDS_SEARCH_ERRORLOG				5630	// "장애 기록 조회"-"Search error log"
#define	TDS_SEARCH_TERMINALLOG			5631	// "로그 조회"-"Search log"
#define	TDS_SEARCH_CLIENTLOG			5632	// "클라이언트 로그온 기록 조회"-"Search the record of Client's log on"
#define	TDS_TITLE_FWDOWNLOAD			5640	// "단말기 펌웨어 업그레이드"-"Upgrade of terminal's firmware"
#define	TDS_TITLE_USERDOWNLOAD			5645	// "사용자 정보 전송"-"Send the user's information"
#define	TDS_TITLE_CARDLAYOUTSEND			5650	// "카드 레이아웃 정보 전송"-"Send card of layout's information"
#define	TDS_TITLE_ACCESSINFOSEND			5655	// "출입권한 정보 전송"-"Send access infomation"
#define	TDS_TITLE_ACCESSLOGUPLOAD			5660	// "단말기 인증 로그 받기"-"Get the terminal authentication's log"
#define	TDS_TITLE_AUDITLOGUPLOAD			5665	// "단말기 Audit 로그 받기"-"Get the terminal Audit's log"
#define	TDS_TITLE_TERMINAL_INSERT			5670	// "단말기 추가 등록"-"Add extra terminal"
#define	TDS_TITLE_TERMINAL_MODIFY			5675	// "단말기 정보 수정"-"Modify terminal's information"
#define	TDS_TITLE_USER_INSERT			5680	// "사원 추가 등록"-"Register extra employee"
#define	TDS_TITLE_USER_MODIFY			5685	// "사원 정보 수정"-"Modify employee's information"
#define	TDS_TITLE_VISITOR_INSERT			5690	// "방문객 추가 등록"-"Register extra visitor"
#define	TDS_TITLE_VISITOR_MODIFY			5695	// "방문객 정보 수정"-"Modify visitor's information"
#define	TDS_TITLE_SET_ADMIN			5710	// "관리 단말기 지정"-"Designate terminal for administration"
#define	TDS_TITLE_GETVISITED			5715	// "등록된 방문객 정보얻기"-"Get the information for registered client"
#define	TDS_TITLE_SET_CSV_FORMAT		5720	// "등록된 방문객 정보얻기"-"Get the information for registered client"
#define	TDS_AUDITLOG_USERADD			5770	// "사용자 추가"-"Add User"
#define	TDS_AUDITLOG_USERDELETE			5775	// "사용자 삭제"-"Delete user"
#define	TDS_AUDITLOG_FPADD				5780	// "지문 추가"-"Add fingerprint"
#define	TDS_AUDITLOG_FPDELETE			5785	// "지문 삭제"-"Delete fingerprint"
#define	TDS_AUDITLOG_BASICCONFIG		5790	// "기본 설정 조작"-"Modify config"
#define	TDS_AUDITLOG_ACCESSINFO			5795	// "출입권한 조작"-"Modify access infomation"
#define	TDS_AUDITLOG_ALLINIT			5800	// "전체 초기화"-"Initializing for all"
#define	TDS_AUDITLOG_CONFIGINIT			5805	// "설정 초기화"-"Initializing for setting"
#define	TDS_AUDITLOG_ACCESSLOGINIT		5810	// "인증 기록 초기화"-"Initializing for authentication record"
#define	TDS_AUDITLOG_USERINIT			5815	// "사용자 초기화"-"Initializing for user"

#define	TDS_FAIL_LOGONID			5870	// "로그온을 실패하였습니다. 관리자 ID를 확인하여 주십시오.!!!"-"Failed log on. Please check admin's ID"
#define	TDS_FAIL_LOGONPWD			5875	// "로그온을 실패하였습니다. 비밀번호를 확인하여 주십시오.!!!"-"Failed log on. Please check password"
#define	TDS_FAIL_LOGONAUTH			5880	// "로그온 권한이 없습니다. 관리자 ID를 확인하여 주십시오.!!!"-"Unauthorized log on. Please check admin's ID"
#define	TDS_FAIL_LOGON			5885	// "로그온을 실패하였습니다. 확인 후 다시 실행하여 주십시오.!!!"-"Failed log on. Please run it after checking"
#define	TDS_FAIL_MASTERREGIST			5890	// "마스타 비밀번호를 등록해야만 프로그램 사용이 가능합니다.!!!"-"After registering master's password, program can be run"
#define	TDS_FAIL_PWDMATCH			5895	// "비밀번호가 틀립니다. 확인 후 다시 입력하십시오.!!!"-"Failed password. Please input password after checking"
#define	TDS_FAIL_AUTHORITY			5900	// "작업에 대한 권한이 없습니다. 관리자에게 문의 바랍니다.!!!"-"Unauthorized against work. Please contact admin"
#define	TDS_FAIL_CARDDUPLICATE			5905	// "카드 이중발급 오류.!!!"-"This card number issued already"
#define	TDS_FAIL_CREATEFPCARD			5910	// "지문 카드 발행 실패.!!!"-"Failed issuing Smart card"
#define	TDS_FAIL_NOSELECT			5915	// "선택된 대상이 없습니다. 대상을 선택후 다시 시도하여 주세요.!!!"-"No selected target. Plesae try it again after checking"
#define	TDS_FAIL_CREATEFPDATA			5920	// "지문정보 생성 실패.!!!"-"Failed formation of fingerprint information"

#define	TDS_INPUT_IDPWD			5975	// "사용자의 ID 와 비밀번호를 입력하십시오.!!!"-"Please input user's ID and password"
#define	TDS_INPUT_IPADDR			5976	// "IP 주소를 입력하십시오.!!!"-"Please input ip address for connect to device"
#define	TDS_INPUT_PORT			5977	// "포트 번호를 입력하십시오.!!!"-"Please input socket port for connect to device"
#define	TDS_INPUT_MASTERPWD			5980	// "마스타 비밀번호를 입력하십시오.!!!"-"Please input master's password"
#define	TDS_INPUT_IDINVALID			5985	// "ID값이 올바르지 않습니다. 다시 입력하십시오.!!!"-"ID is incorrect. Please try it again"
#define	TDS_INPUT_IDOVERSCOPE			5990	// "ID값이 지정된 범위를 벗어납니다. 다시 입력하십시오.!!!"-"The digit of ID number is exteeded, please try again"
#define	TDS_INPUT_CODEINVALID			5995	// "코드를 올바르게 입력하여 주십시오.!!!"-"Please input the cord correctly"
#define	TDS_INPUT_NAME			6000	// "이름을 올바르게 입력하여 주십시오.!!!"-"Please input the name correctly"
#define	TDS_INPUT_DATE			6005	// "날짜를 올바르게 입력하여 주십시오.!!!"-"Please input the date correctly"
#define	TDS_INPUT_DATENAME			6010	// "날짜의 이름을 올바르게 입력하여 주십시오.!!!"-"Please input the date correctly"
#define	TDS_INPUT_PASSWORD			6015	// "비밀번호를 올바르게 입력하여 주십시오.!!!"-"Please input the password correctly"
#define	TDS_INPUT_PWDCONFIRM			6020	// "확인 비밀번호가 틀립니다. 다시 입력하십시오.!!!"-"Failed the confirmed password. Please try it gain"
#define	TDS_INPUT_CARDNUMBER			6025	// "카드번호를 읽거나 직접 입력하여 주십시오.!!!"-"Please read the card No or input it directly"
#define	TDS_INPUT_VISITORAREA			6030	// "방문객 ID범위를 올바르게 입력하여 주십시오.!!!"-"Please input the client ID's range correctly"
#define	TDS_INPUT_SECTOR			6035	// "섹터값을 올바르게 입력하여 주십시오.!!!"-"Please input the value of sector"
#define	TDS_INPUT_DATASTART			6040	// "데이타 시작지점을 올바르게 입력하여 주십시오.!!!"-"Please input the start point of data correctly"
#define	TDS_INPUT_DATALENGTH			6045	// "데이타 길이를 올바르게 입력하여 주십시오.!!!"-"Please input the data length correctly"
#define	TDS_INPUT_KEYVALUE			6050	// "사이트키 값을 올바르게 입력하여 주십시오.!!!"-"Please input site key value"
#define	TDS_INPUT_ACCESSTYPE			6055	// "인증수단에 맞게 항목을 입력하여 주십시오.!!!"-"Please input content for authentic method"

#define	TDS_EXIST_ID			6110	// "해당 ID가 이미 존재합니다.!!!"-"The ID is already existed"
#define	TDS_EXIST_CODE			6115	// "해당 코드가 이미 존재합니다.!!!"-"The cord is already existed"
#define	TDS_EXIST_UNIQUE			6120	// "해당 고유번호가 이미 존재합니다.!!!"-"The number is already existed"
#define	TDS_EXIST_DATE			6125	// "해당 날짜가 이미 존재합니다.!!!"-"The date is already existed"
#define	TDS_EXIST_CARDNUMBER			6130	// "해당 카드번호가 이미 존재합니다.!!!"-"The card's number is already existed"
#define	TDS_EXIST_RECORD			6135	// "해당 자료가 이미 존재합니다.!!!"-"The document is already existed"
#define	TDS_EXIST_SECTOR			6140	// "해당 섹터가 이미 존재합니다.!!!"-"The sector is already existed"

#define	TDS_NONE_ID			6195	// "해당 ID가 존재하지 않습니다.!!!"-"The ID is not existed"
#define	TDS_NONE_CODE			6200	// "해당 코드가 존재하지 않습니다.!!!"-"The cord is not existed"
#define	TDS_NONE_DATE			6205	// "해당 날짜가 존재하지 않습니다.!!!"-"The date is not existed"
#define	TDS_NONE_CARDNUMBER			6210	// "일치하는 카드번호가 없습니다.!!!"-"There is disaccord of card number"
#define	TDS_NONE_SELECTRECORD			6215	// "선택된 레코드가 없습니다.!!!"-"There is no the selected record"
#define	TDS_NONE_VIEWLIST			6220	// "해당 ID가 리스트에 존재하지 않습니다.!!!"-"The ID is not existed on the list"
#define	TDS_NONE_FPCARDLAYOUT			6225	// "지문카드 레이아웃이 설정되어있지 않습니다.!!!"-"Smart card is not defined the layout"
#define	TDS_NONE_SELECT_USER			6230	// "선택된 사용자가 없습니다."-"There is no the selected user"
#define	TDS_NONE_TERMINAL_USER			6235	// "단말기에 저장된 사용자가 없습니다."-"There is no the saved user"

#define	TDS_LACK_SECTOR			6290	// "등록된 섹터가 최소 필요분에 모자랍니다.!!!"-"Shortage of registed sector"

#define	TDS_CONF_MODIFY			6345	// "정말로 수정 하시겠습니까 ?"-"Are you sure to modify?"
#define	TDS_CONF_DELETE			6350	// "정말로 삭제 하시겠습니까 ?"-"Are you sure to delete?"
#define	TDS_CONF_DEL_RESULT			6355	// "조회된 데이터를 정말로 삭제 하시겠습니까 ?"-"Are you sure to delete the recorded data?"
#define	TDS_CONF_DEL_USER			6360	// "선택된 사원을 모두 삭제하시겠습니까?"-"Are you sure to delete the seleted employee?"
#define	TDS_CONF_DEL_VISITOR			6365	// "선택된 방문객을 모두 삭제하시겠습니까?"-"Are you sure to delete the seleted visitor?"
#define	TDS_CONF_DEL_TERMINAL			6370	// "선택된 단말기를 모두 삭제하시겠습니까?"-"Are you sure to delete the seleted terminal?"
#define	TDS_CONF_DEL_ACCESS			6375	// "선택된 출입권한 정보를 모두 삭제하시겠습니까?"-"Are you sure to delete the access infomation?"
#define	TDS_CONF_DEL_LOG			6380	// "선택된 로그를 모두 삭제하시겠습니까?"-"Are you sure to delete the checked log?"


#define	TDS_DONE_PROCESS			6430	// "작업을 완료하였습니다.!!!"-"completed the work"
#define	TDS_DONE_SETTING			6435	// "설정을 완료하였습니다.!!!"-"completed the setting"
#define	TDS_DONE_REGIST			6440	// "등록을 완료하였습니다.!!!"-"completed the registration"
#define	TDS_DONE_MODIFY			6445	// "수정을 완료하였습니다.!!!"-"completed the modification"
#define	TDS_DONE_DELETE			6450	// "삭제를 완료하였습니다.!!!"-"completed the deletion"
#define	TDS_DONE_FINISH			6455	// "방문종료 처리를 완료하였습니다.!!!"-"Completed the Finish"
#define	TDS_DONE_FILESAVE			6460	// "파일로 저장되었습니다."-"Saved by the file"


#define	TDS_OVER_FPDATASIZE			6565	// "지문 데이타 길이가 기준을 초과합니다.!!!"-"Excess the standard for fingerprint's data length"
#define	TDS_OVER_PICTURESIZE			6570	// "사진 데이타 길이가 기준을 초과합니다.!!!"-"Excess the standard for picture's data size"
#define	TDS_OVER_CARDDATA			6575	// "조합된 카드데이타가 기준크기를 초과합니다.!!!"-"Excess the standard for summary data size"

#define	TDS_CHECK_CARDREADER			6630	// "카드 리더기를 점검하여 주십시오.!!!"-"Please check the card reader"
#define	TDS_TIMEOVER_CARDREAD			6635	// "카드를 다시 읽어 주십시오.!!!"-"Please read the card again"
#define	TDS_DONT_CHANGECARD			6640	// "발급중에 카드를 바꾸지 마십시오.!!!"-"Do not change the smart card while it is recorded"

#define	TDS_MSG_DEFAULTCODE			6700	// "기본 코드입니다. 변경 및 삭세가 불가능합니다.!!!"-"This is basic cord. Impossible to modify or delete"
#define	TDS_MSG_NOTFOUND			6705	// "해당 ID가 존재하지 않습니다"-"The ID is not existed"
#define	TDS_MSG_NOTDEVICE			6710	// "지문 입력장치를 초기화 하는데 실패 하였습니다."-"Failed to initialize the fingerprint register"
#define	TDS_MSG_EXISTSAMEFP			6715	// "유사지문이 존재합니다. 다른 손가락을 등록하세요.!!!"-"Similar fingerprint is existed. please register another fingerprint"
#define	TDS_MSG_RESTART			6720	// "새로운 설정값을 적용하기 위해 프로그램을 다시 실행하여 주십시요"-"Please reboot your PC to apply new value"
#define	TDS_MSG_FPCARD0			6725	// "지문카드를 발급 하시겠습니까?"-"Do you want to issue a smart card?"
#define	TDS_MSG_FPCARD1			6730	// "발급할 카드를 준비하시고 [시작]버턴을 눌러주십시오."-"Please prepare a smart card and press [start] button"
#define	TDS_MSG_FPCARD2			6735	// "지문카드를 발급기에 가까이 대어 주십시오."-"Please access the smart card closely to the writer"
#define	TDS_MSG_FPCARD3			6740	// "지문카드 발급중입니다. 카드를 떼지 마십시오."-"It has been issuing the smart card, do not remove it"
#define	TDS_MSG_FPCARD4			6745	// "지문카드가 발급 되었습니다."-"The card is completely issued"
#define	TDS_MSG_FPCARD5			6750	// "지문카드 발급 실패.!!! 다시 발급 받으십시오."-"Failed to issue the smart card!!! please try it again"
#define	TDS_MSG_SEARCH_CONDITION			6755	// "조회할 기록에 대한 조건을 설정하여 주십시오.!!!"-"Please set conditions to search log data"
#define	TDS_MSG_PLEASEWAIT			6760	// "작업중입니다. 잠시만 기다려 주십시요!!!"-"Working. Please wait for a while"
#define	TDS_MSG_RELOGON			6765	// "인증서버와 접속이 해지되었습니다. \n  재접속하시겠습니까?"-"The network is disconnected, are you willing to reconnect?"
#define	TDS_MSG_IDDUPLICATE			6770	// "이미 등록된 ID입니다. 새로운 ID를 입력하여 주세요"-"The ID is already registered. Please input new ID"
#define	TDS_MSG_UNIQUEIDDUPLICATE			6771	// "이미 등록된 ID입니다. 새로운 ID를 입력하여 주세요"-"The ID is already registered. Please input new ID"
#define	TDS_MSG_CONFIRM_EXIT			6775	// "정말로 종료하시겠습니까?"-"Are you sure to close the program?"

#define	TDS_SVR_CONNECTED			6830	// "이미 인증서버와 연결되어 있습니다."-"It has already connected to the authentication server"
#define	TDS_SVR_DISCONNECT			6835	// "인증서버와 접속을 해지하였습니다."-"Disconnected to the authentication server"

#define	TDS_CARDLAYOUT_SETOK			6890	// "새로운 카드 레이아웃을 설정하였습니다.!!!"-"Completed a new card lay out"
#define	TDS_CARDLAYOUT_SETNG			6895	// "새로운 카드 레이아웃 설정을 실패하였습니다.!!!"-"Failed a new card lay out"
#define TDS_INPUT_ID_OR_NAME		6900		// "ID 또는 이름을 입력하세요."-"Input ID or Name."

#define	TDS_AUDIT_SERVER			6950	// "서버 작업 내역 조회"-"Search the record of server's work"
#define	TDS_AUDIT_TERMINAL			6955	// "단말 작업 내역 조회"-"Search the record of terminal's work"

#define	TDS_SETTINGS			7010	// "설정"-"?????"

#define	TDS_SETDAY				7015	// "평일설정"-"?????"
#define	TDS_SETHOLIDAY			7020	// "휴일설정"-"?????"
#define	TDS_SETTIME				7025	// "시간대설정"-"?????"

#define	TDC_FR_FPLEVEL			7030	// "지문인증레벨"-"?????"
#define	TDC_FR_ACCESSLEVEL		7035	// "접근레벨"-"?????"
#define	TDC_FR_ETC				7040	// "기타"-"?????"
#define	TDC_FR_BASICUSERINFO		7045	// "기본 사용자 정보"-"?????"
#define	TDC_FR_NETWORKMODE1			7050	// "자동으로 IP 주소 받기"-"?????"
#define	TDC_FR_NETWORKMODE2			7055	// "다음 IP 주소 사용"-"?????"

#define TDS_WEEK			7100
#define TDS_DAY_OF_WEEK		7105
#define	TDC_ST_SUN			7110	// "일요일"-"?????"
#define	TDC_ST_MON			7115	// "월요일"-"?????"
#define	TDC_ST_TUE			7120	// "화요일"-"?????"
#define	TDC_ST_WED			7125	// "수요일"-"?????"
#define	TDC_ST_THU			7130	// "목요일"-"?????"
#define	TDC_ST_FRI			7135	// "금요일"-"?????"
#define	TDC_ST_SAT			7140	// "토요일"-"?????"
#define	TDC_ST_HOLIDAYS			7145	// "휴일군"-"?????"
#define	TDC_ST_HOLIDAY			7150	// "휴일"-"?????"
#define	TDC_ST_HOLIDAY1			7155	// "휴일1"-"?????"
#define	TDC_ST_HOLIDAY2			7160	// "휴일2"-"?????"
#define	TDC_ST_HOLIDAY3			7165	// "휴일3"-"?????"
#define	TDC_ST_TIMEZONE1			7170	// "시간대1"-"?????"
#define	TDC_ST_TIMEZONE2			7175	// "시간대2"-"?????"
#define	TDC_ST_TIMEZONE3			7180	// "시간대3"-"?????"
#define	TDC_ST_TIMEZONE4			7185	// "시간대4"-"?????"
#define	TDC_ST_TIMEZONE5			7190	// "시간대5"-"?????"
#define	TDC_ST_TIMEZONE6			7195	// "시간대6"-"?????"
#define	TDC_ST_TIMEZONE7			7200	// "시간대7"-"?????"
#define	TDC_ST_TIMEZONE8			7205	// "시간대8"-"?????"
#define	TDC_ST_TIMEZONE9			7210	// "시간대9"-"?????"
#define	TDC_ST_TIMEZONE10			7215	// "시간대10"-"?????"
#define	TDC_ST_TIMEZONE11			7216	// "시간대11"-"?????"
#define	TDC_ST_TIMEZONE12			7217	// "시간대12"-"?????"

#define	TDC_ST_ANTIPASSBACKLEVEL			7225	// "안티페스백"-"?????"
#define	TDS_LIMITEDACCESS			7230	// "인증제한"-"?????"
#define	TDC_ST_IDLENGTH			7235	// "사용자ID 길이(1..8)"-"?????"
#define	TDC_ST_USERKEY			7240	// "입력 ID 구분"-"?????"
#define	TDC_ST_TERMINALIP			7245	// "단말기 IP"-"?????"
#define	TDC_ST_SUBNETMASK			7250	// "서브넷마스크"-"?????"
#define	TDC_ST_GATEWAY			7255	// "게이트웨이"-"?????"
#define	TDS_AUTHMODE			7260	// "인증모드"-"?????"
#define	TDS_OPMODE				7265	// "운영모드"-"?????"
#define	TDS_PRTTEXT				7270	// "텍스트 출력"-"?????"
#define	TDC_ST_SETLOCK			7275	// "잠금설정"-"?????"
#define	TDC_ST_SETOPEN			7280	// "열림설정"-"?????"
#define	TDC_ST_STATEMENT			7285	// "현재 설정을 다음과 같이 적용합니다."-"?????"
//#define	TDC_ST_HOLIDAYTYPE			7290	// "휴일타입"-"?????"
#define	TDC_ST_CLIENTSTATUS			7295	// "클라이언트 상태"-"?????"
#define	TDC_ST_TERMINALSTATUS			7300	// "단말기 상태"-"?????"
#define	TDC_ST_ACCESSLOGSTATUS			7305	// "인증 기록 상태"-"?????"
#define	TDC_ST_CARDLAYOUT			7310	// "등록된 지문카드 레이아웃"-"?????"
#define	TDC_ST_CARDLIST			7315	// "발행된 카드 리스트"-"?????"
#define TDS_TIMEZONE			7320
#define TDS_ACCESSTIME			7325
#define TDS_ACCESSAREA			7330
#define TDS_ACCESSGROUP			7335
#define	TDS_TITLE_SETTIMEZONE			7370	// "타임존 설정"-"?????"
#define	TDS_TITLE_CONNECTSERVER			7375	// "인증서버 접속"-"?????"
#define	TDS_TITLE_GETUSERFROMFILE			7380	// "사용자 가져오기"-"?????"
#define	TDS_TITLE_GETLOGFROMFILE			7381	// "사용자 가져오기"-"?????"
#define	TDS_TITLE_ISSUECARD			7385	// "스마트카드 발급"-"?????"
#define	TDS_TITLE_CHANGEMASTERPW			7390	// "마스터 비밀번호 변경"-"?????"
#define	TDS_TITLE_REGMASTERPW			7395	// "마스터 비밀번호 등록"-"?????"
#define	TDS_TITLE_ISSUEFPCARD			7400	// "지문 카드 발행"-"?????"

#define	TDC_CHK_NOUSER			7455	// "새로운 사용자 가져오기"-"?????"
#define	TDC_CHK_OVERWRITE			7460	// "모든 사용자 다시 가져오기"-"?????"
#define	TDC_CHK_USEVOICE			7465	// "음성사용"-"?????"
#define	TDC_CHK_AUTOENTER			7470	// "자동엔터키사용"-"?????"
#define	TDC_CHK_LOGTYPE			7475	// "모든 로그"-"?????"

#define	TDC_TLOG_CLASS0			7501	// "모든 로그 보기"-"?????"
#define	TDC_TLOG_CLASS1			7502	// "단말기 상태"-"?????"
#define	TDC_TLOG_CLASS2			7503	// "출입문 상태"-"?????"
#define	TDC_TLOG_CLASS3			7504	// "사용자 조작"-"?????"
#define	TDC_TLOG_CLASS4			7505	// "상황 감지"-"?????"
#define	TDC_TLOG_CLASS5			7506	// "외부 신호"-"?????"
#define	TDC_TLOG_CLASS6			7507	// "외부 신호"-"?????"
#define	TDC_TLOG_DETAIL00		7510	// "미정의 로그"-"?????"
#define	TDC_TLOG_DETAIL11		7511	// "단말기 단절"-"?????"
#define	TDC_TLOG_DETAIL12		7512	// "단말기 연결"-"?????"
#define	TDC_TLOG_DETAIL13		7513	// "단말기 잠김"-"?????"
#define	TDC_TLOG_DETAIL14		7514	// "단말기 해제"-"?????"
#define	TDC_TLOG_DETAIL15		7515	// "단말기 분리"-"?????"
#define	TDC_TLOG_DETAIL16		7516	// "단말기 결합"-"?????"
#define	TDC_TLOG_DETAIL17		7517	// "단말기 폐쇄"-"?????"

#define	TDC_TLOG_DETAIL21		7521	// "출입문 열림"-"?????"
#define	TDC_TLOG_DETAIL22		7522	// "출입문 닫힘"-"?????"
#define	TDC_TLOG_DETAIL23		7523	// "출입문 해정"-"?????"
#define	TDC_TLOG_DETAIL24		7524	// "출입문 시정"-"?????"
#define	TDC_TLOG_DETAIL25		7525	// "강제 침입"-"?????"
#define	TDC_TLOG_DETAIL26		7526	// "문열림 방치"-"?????"
#define	TDC_TLOG_DETAIL27		7527	// "도어락 정상"-"?????"
#define	TDC_TLOG_DETAIL28		7528	// "도어락 장애"-"?????"
#define	TDC_TLOG_DETAIL29		7529	// "문상태 미감시"-"?????"
#define	TDC_TLOG_DETAIL31		7531	// "출입문 원격 개방"-"?????"
#define	TDC_TLOG_DETAIL32		7532	// "출입문 원격 해정"-"?????"
#define	TDC_TLOG_DETAIL33		7533	// "출입문 원격 시정"-"?????"
#define	TDC_TLOG_DETAIL41		7541	// "화재 감지 시작"-"?????"
#define	TDC_TLOG_DETAIL42		7542	// "화재 감지 종료"-"?????"
#define	TDC_TLOG_DETAIL43		7543	// "패닉 감지 시작"-"?????"
#define	TDC_TLOG_DETAIL44		7544	// "패닉 감지 종료"-"?????"
#define	TDC_TLOG_DETAIL45		7545	// "비상 감지 시작"-"?????"
#define	TDC_TLOG_DETAIL46		7546	// "비상 감지 종료"-"?????"
#define	TDC_TLOG_DETAIL51		7551	// "외부신호 1 시작"-"?????"
#define	TDC_TLOG_DETAIL52		7552	// "외부신호 1 종료"-"?????"
#define	TDC_TLOG_DETAIL53		7553	// "외부신호 2 시작"-"?????"
#define	TDC_TLOG_DETAIL54		7554	// "외부신호 2 종료"-"?????"
#define	TDC_TLOG_DETAIL55		7555	// "외부신호 3 조작"-"?????"
#define	TDC_TLOG_DETAIL56		7556	// "외부신호 3 종료"-"?????"
#define	TDC_TLOG_DETAIL57		7557	// "외부신호 4 조작"-"?????"
#define	TDC_TLOG_DETAIL58		7558	// "외부신호 4 종료"-"?????"

#define TDC_FR_LAYOUT		8010//"레이아웃 정보" "Layout infomation"
#define TDC_ST_CARDSIZE		8080//"조합한 카드 데이타 크기" "Size of summary card data"

#define TDC_FR_FPINFO		8120//"지문 정보" "Fingerprint Info"
#define TDC_ST_TEMPLATESIZE	8130//"지문 템플릿 크기" "Size of template"
#define TDC_ST_TEMPLATECOUNT	8140//"지문 템플릿 개수" "Count of template"
#define TDC_ST_MINSECTOR	8150//"지문 저장에 필요한 최소 섹터 수" "Mininum sector for input"
#define TDC_FR_SECTORINFO	8160//"섹터 정보" "Sector infomation"
#define TDC_ST_SECTORNUM	8170//"섹터 번호" "Sector number"
#define TDC_ST_SECTORCOUNT	8180//"설정된 개수" "Sector count"
//#define TDC_ST_LIMITEDLEVEL0	8190//"인증 제한 없음" "Not use"
#define TDS_PICTURE_PATH	8185//사진 로그 저장 경로

#define	TDS_MANAGEMENT_MAPIMAGE			8200	// "위치 형상화"-"Map Image management"
#define	TDS_TITLE_MAPSETTERMINAL		8201	// "단말기 위치 설정"-"Set Terminal Position"
#define	TDS_TITLE_MAPSETDRAWING			8202	// "도면 위치 설정"-"Set Drawing Position"
#define TDS_GETIMAGE					8203	// "이미지 선택" - "Get Image"

#define TDS_SELECT_TERMINAL				8205	// "단말기 선택" - "Select terminal"
#define TDS_SELECT_DRAWING				8206	// "도면 선택" - "Select drawing"
#define TDS_METHOD_SET_DRAWING			8207	// "이미지 위에서 마우스 우측클릭하시면 위치할 도면을 선택할 수 있습니다." - "??????"
#define TDS_METHOD_SET_TERMINAL			8208	// "이미지 위에서 마우스 우측클릭하시면 위치할 단말기를 선택할 수 있습니다." - "?????"

#define TDC_ITEM_ACCESS					8210	// "출통" - "Access"
#define TDC_ITEM_SCHOOL					8211	// "출결" - "School"
#define TDC_ITEM_WORK					8212	// "근태" - "Work"
#define TDC_ITEM_MEAL					8213	// "식수" - "Meal"

#define TDC_TYPE						8215	// "구분" - "Type"
#define TDC_REMARK						8216	// "비고" - "Remark"
#define TDS_SET_MAPIMAGE				8220	// "맵 이미지를 먼저 지정해 주십시요." - "Please set map image"
#define TDS_NOSET_TERMINAL				8221	// "지정된 단말기가 없습니다." - "Please set terminal"

#define TDS_FAIL_FILECOPY				8225	// "파일 복사를 실패했습니다." - "Fail to File copy."
#define TDS_FAIL_FILEOPEN				8226	// "파일 열기를 실패했습니다." - "Fail to File open."
#define TDS_FAIL_FILEREAD				8227	// "파일 읽기를 실패했습니다." - "Fail to File read."
#define TDS_FAIL_FILEWRITE				8228	// "파일 쓰기를 실패했습니다." - "Fail to File write."

#define TDS_DRAWING_INFO				8230	// "도면 등록 정보" - "Registered drawing info"
#define TDS_MONITOR_MAPDRAWINGLIST		8231	// "전체 도면 리스트 보기" - "Show whole drawing list."
#define	TDS_MAPIMAGE_MONITORING			8232	// "위치 형상화 모니터링"-"Map Image Monitoring"

#define TDC_ST_DRAWINGLIST				8233	// "전체 도면 리스트" - "Whole Drawing List"
#define TDC_ST_DRAWINGIMAGE				8234	// "전체 도면 이미지" - "Whole Drawing Image"
#define TDC_ST_TERMINALIMAGE			8235	// "단말기 위치 이미지" - "Terminal Position Image"
#define TDC_ST_EVENTLIST				8236	// "이벤트 리스트" - "Event List"

#define TDC_MAPCODE						8240	// "도면 코드" - "Map Code"
#define TDC_EVENT						8241	// "이벤트" - "Event"
#define TDC_SHORTCODE					8242	// "코드" - "Code"
#define TDC_FILENAME					8243	// "파일명" - "File Name"

#define TDC_TERMINAL_LOCKED				8250	// "단말 잠김" - "Terminal Locked"
#define TDC_TERMINAL_UNLOCK				8251	// "잠김 해지" - "Terminal Unlock"
#define TDC_DOOR_OPEN					8252	// "출입문 열림" - "Door Open"
#define TDC_DOOR_CLOSE					8253	// "출입문 닫힘" - "Door Close"
#define TDC_COVER_OPEN					8254	// "커버 열림" - "Cover Open"
#define TDC_COVER_CLOSE					8255	// "커버 닫힘" - "Cover Close"

#define TDC_SERVER_CLOSED				8260	// "서버 종료" - "Server Closed"
#define TDC_MAPNAME						8261	// "도면 이름" - "Map Name"

#define TDS_MESSAGE						8270    // 메시지
#define TDS_MESSAGE_BROADCAST			8275    // 공지 사항 전송
#define TDS_SET_WORKING_TIME			9002
#define TDS_SEND_WORKING_TIME			9005
#define TDS_UNSUPPORTED_FUNCTION		9035

#define TDM_CAPTURE						9038

#define TDS_SET_WIEGAND_IN				9041	// "위겐드 입력 설정"
#define TDS_SET_WIEGAND_OUT				9042	// "위겐드 출력 설정"
#define TDC_READFROMTERMINAL			9045	// "단말기에서 읽음" - "Read from Terminal"
#define TDC_SENDTOTERMINAL				9046	// "단말기로 전송" - "Send to Terminal"
#define TDS_OVERCOUNT_PARITY			9050	// "Parity 개수가 기준을 초과합니다.(기준:10개)" - ""

#define TDS_USER_OVERWRITE				9055
#define TDS_TEMPLATE_FORMAT				9060
#define TDS_SAVE_AUTHORIZED_FP			9065
#define TDS_SAVE_UNAUTHORIZED_FP		9070
#define TDS_FINGERPRINT_PATH			9075

#define TDC_MAP_EVENT_LOG				9100	// "이벤트 로그 조회"-"????"
#define TDS_TOTAL_COUNT					9500
#define TDS_CUMULATIVE_TOTAL			9505

#define TDS_GROUP_SHIFT_SETTINS			9540	// 출입그룹 Shift 설정
#define TDS_RESERVATION_TIME			9545	// 예약 시간
#define TDS_BEFORE_GROUP				9550	// 변경 전 그룹
#define TDS_AFTER_GROUP					9555	// 변경 후 그룹
#define TDS_FINISHED					9560	// 처리완료
#define TDS_WAITING						9565	// 대기
#define TDS_EXCESS_RECORD				9570	// 등록 가능한 레코드 개수를 초과 합니다.

//단말기 옵션 Siren Schedule 관련
#define TDC_ST_HOUR			            9580  //"시"
#define TDC_ST_MINUTE				    9581  //"분"
#define TDC_ST_DURATION				    9582  //"지속시간"
#define TDC_ST_SECOND					9583  //"초"
#define TDC_ST_CONTENT					9584  //"내용"
#define TDS_EVERYDAY					9585  //"매일"
#define TDS_RELEASE						9586  //"해제"
#define TDC_OFFHOLIDAY					9587  //"공휴일제외"
#define TDS_SIREN						9588  //"싸이렌"
#define TDS_ALARMTIME					9589  //"알람시간"

#define TDC_TRANS_PICTURE				9600  //"외부 전송 시 사진 이미지 보냄"

#define TDS_LOG_TEMP_RECORD				9610	// 임시 기록 조회
#define TDS_LOG_TERMINAL_COMMAND		9620	// 단말기 명령 조회

#define TDC_RESET_COLUMN2			10001	// "<>"

#define TDS_SET_WORK				10010	//"근태 설정(&W)"  "Setting Work(&W)"
#define TDS_REG_WORK_SHIFT			10011	//"근무 시간 등록"  "Regist Shift"
#define	TDS_REG_WORK_TYPE			10012	//"근무 형태 등록"  "Regist Work Type"
#define	TDS_SET_EMPLOYE_WORK		10013	//"사원 근태 지정"  "Setting Work Type"

#define TDS_SET_SPECIAL_SHIFT		10021	//"특별 근무 지정"  "Set special Shift"
#define TDS_EXEC_WORK_PROCESS		10022	//"사원 근태 처리"  "Exec Work Process"
#define TDS_MODIFY_WORK_RESULT		10023	//"근태 결과 수정"  "Modify Work Result"
#define TDS_OUTPUT_WORK_RESULT		10024	//"근태 결과 조회"  "Output Work Result"
#define TDS_OUTPUT_WORK_STATE		10025	//"근무 현황 조회"  "Output Work State"
#define TDS_OUTPUT_EXCEPT_RECORD	10026	//"제외 기록 조회"  "Output Execpt Record"
#define TDS_EXEC_WORK_SUMMARY		10027	//"근태 집계 처리"  "Process Summary"
#define TDS_MODIFY_WORK_SUMMARY		10028	//"근태 집계 수정"  "Modify Summary"
#define TDS_OUTPUT_WORK_SUMMARY		10029	//"근태 집계 조회"  "Output Summary"
#define TDS_OUTPUT_STATE_LATE		10030	//"지각자 조회"
#define TDS_OUTPUT_STATE_LACK		10031	//"조퇴자 조회"
#define TDS_OUTPUT_STATE_ABSENT		10032	//"결근자 조회"

#define TDC_MONEYCIPHER				10041	//"금액 표시 소수점 자리수"

#define TDS_WORK_INFO				10051	//"근태 등록 정보"
#define TDS_REG_WORK_INFO			10052	//"근무 형태 등록 정보"
#define TDS_REG_SHIFT_INFO			10053	//"근무일 설정 정보"
#define TDC_BASICDAY				10054	//"근태 기준일"
#define TDC_HOLIDAYINFO				10055	//"적용 공휴일"
#define TDC_HOLIDAYSHIFT			10056	//"공휴일 근무"

#define TDC_WORKDATE				10061	//"근무일자"
#define TDC_DAYOFWEEK				10062	//"요일"
#define TDC_REPEATDATE				10063	//"(...)"
#define TDC_SHIFTCODE				10064	//"근무코드"
#define TDC_SHIFTNAME				10065	//"근무명칭"
#define TDC_WORKCODE				10066	//"근태코드"
#define TDC_WORKNAME				10067	//"근태명칭"
#define TDC_SUM_PERIOD				10068	//"집계기간"
#define TDC_INTIME					10069	//"출근시간"
#define TDC_OUTTIME					10070	//"퇴근시간"
#define TDC_LATETIME				10071	//"지각시간"
#define TDC_LACKTIME				10072	//"조퇴시간"
#define TDC_EXCEPT_TM1				10073	//"제외시작"
#define TDC_EXCEPT_TM2				10074	//"제외종료"
#define TDC_EXCEPTTIME				10075	//"제외시간"
#define TDC_EXCEPT_TYPE0			10076	//"외출"
#define TDC_EXCEPT_TYPE1			10077	//"중퇴"

#define TDS_REG_PAYMONEY			10081	//"근태 지급액 등록"
#define TDC_PAYUNIT0				10082	//"시간 단위"
#define TDC_PAYUNIT1				10083	//"30분 단위"
#define TDC_PAYUNIT2				10084	//"15분 단위"
#define TDC_PAYUNIT3				10085	//"10분 단위"
#define TDC_PAYUNIT4				10086	//"1분 단위"
#define TDS_PAYUNIT					10087	//"지급액 정산 단위"
#define TDS_MONEY					10088	//"근무시간 별 지급액"

#define TDC_SHIFTTYPE0				10091	//"근무시간 지정없음"
#define TDC_SHIFTTYPE1				10092	//"고정시간 지정([시간1] ~ [시간2])"
#define TDC_SHIFTTYPE2				10093	//"출근부터 퇴근까지의 모든시간"
#define TDC_SHIFTTYPE3				10094	//"출근 후 [시간1]부터 [시간2]동안"

#define TDC_WT0TIME					10101	//"지정없음"
#define TDC_WT1IN					10102	//"기본시작"
#define TDC_WT1OUT					10103	//"기본종료"
#define TDC_WT1LATE					10104	//"기본지각"
#define TDC_WT1LACK					10105	//"기본조퇴"
#define TDC_WT1TIME					10106	//"기본근무"
#define TDC_WT2IN					10107	//"조기시작"
#define TDC_WT2OUT					10108	//"조기종료"
#define TDC_WT2LATE					10109	//"조기지각"
#define TDC_WT2LACK					10110	//"조기조퇴"
#define TDC_WT2TIME					10111	//"조기근무"
#define TDC_WT3IN					10112	//"연장시작"
#define TDC_WT3OUT					10113	//"연장종료"
#define TDC_WT3LATE					10114	//"연장지각"
#define TDC_WT3LACK					10115	//"연장조퇴"
#define TDC_WT3TIME					10116	//"연장근무"
#define TDC_WT4IN					10117	//"야간시작"
#define TDC_WT4OUT					10118	//"야간종료"
#define TDC_WT4LATE					10119	//"야간지각"
#define TDC_WT4LACK					10120	//"야간조퇴"
#define TDC_WT4TIME					10121	//"야간근무"
#define TDC_WT5IN					10122	//"휴일시작"
#define TDC_WT5OUT					10123	//"휴일종료"
#define TDC_WT5LATE					10124	//"휴일지각"
#define TDC_WT5LACK					10125	//"휴일조퇴"
#define TDC_WT5TIME					10126	//"휴일근무"
#define TDC_WT6IN					10127	//"초과시작"
#define TDC_WT6OUT					10128	//"초과종료"
#define TDC_WT6LATE					10129	//"초과지각"
#define TDC_WT6LACK					10130	//"초과조퇴"
#define TDC_WT6TIME					10131	//"초과근무"
#define TDC_MONEY					10132	//"금액"
#define TDC_DETAIL					10133	//"상세 설정"

#define TDC_RANGE_TIME				10141	//"당일 근태 처리 구간"
#define TDC_LATE_TIME				10142	//"지각 처리 시각"
#define TDC_LACK_TIME				10143	//"조퇴 처리 시각"
#define TDC_SHIFT_WORK				10144	//"근무 지정"
#define TDC_SHIFT_TYPE				10145	//"시간 지정"
#define TDC_TIME1					10146	//"시간1"
#define TDC_TIME2					10147	//"시간2"
#define TDC_DETAIL_INOUT			10148	//"출퇴근 상세 설정"
#define TDC_DETAIL_WORK_SHIFT		10149	//"근무 시간 상세 설정"
#define TDC_MULTI_RANGE				10150	//"다중 출퇴근 구간 적용"
#define TDC_SELECT_RANGE			10151	//"적용 구간"
#define TDC_IGNORE_ABSENT			10152	//"결근시 무시함(휴일에 적용)"

#define TDC_FROMTO					10161	//"∼"
#define TDC_PERCENT					10162	//"％"
#define TDS_SET_INOUT				10163	//"출퇴근 지정"
#define TDS_SET_WORKTIME			10164	//"근무 시간 설정"
#define TDS_SET_BASIC				10165	//"기본 설정"
#define TDS_SET_SCHEDULE			10166	//"근무 일정 셋팅"
#define TDS_DETAIL_WORKTIME			10167	//"근무별 처리 상세 설정"

#define TDC_SHIFT_SET1				10171	//"제 1 설정"
#define TDC_SHIFT_SET2				10172	//"제 2 설정"
#define TDC_SHIFT_SET3				10173	//"제 3 설정"
#define TDC_SHIFT_SET4				10174	//"제 4 설정"
#define TDC_SHIFT_SET5				10175	//"제 5 설정"

#define TDC_SHIFT_AUTOOUT			10181	//"구간내 퇴근 부재시 자동 처리"
#define TDC_INOUT_MODE				10182	//"출퇴근 인증 모드"
#define TDC_HOLI_CODE				10183	//"적용 공휴일 코드"
#define TDC_HOLI_SHIFT				10184	//"적용 공휴일 근무"
#define TDC_BASIC_DAY				10185	//"기준 일자"
#define TDC_SPIN_COUNT				10186	//"설정 일수"
#define TDC_SET_SHIFT				10187	//"     근무 지정"
#define TDC_DIRECT_INPUT			10188	//"입력"

#define TDC_PROCESS					10201	//"처 리"
#define TDC_SET						10202	//"설 정"
#define TDC_SAVE					10203	//"저 장"
#define TDC_CANCEL					10204	//"취 소"
#define TDC_CLOSE					10205	//"닫 기"

#define TDC_SUMMARY_DATE			10211	//"집계 일자"
#define TDC_WEEK					10212	//"주"
#define TDC_SEARCH_PERIOD			10213	//"조회 기간 지정"
#define TDC_SET_PERIOD				10214	//"작업 기간 설정"
#define TDC_IGNORE_MODIFY			10215	//"수정 기록 무시함"
#define TDC_AUTO_RECORD				10216	//"자동 기록 생성"

#define TDC_SET_WORKTIME			10221	//"근태 처리시 상세 설정"
#define TDC_SET_SUMMARY				10222	//"집계 처리시 상세 설정"
#define TDC_AUTO_IN					10223	//"출근 자동 생성"
#define TDC_AUTO_OUT				10224	//"퇴근 자동 생성"
#define TDC_EXCEPT_TIME				10225	//"고정 제외 시간 설정"
#define TDC_EXCEPT_EXIT				10226	//"외출 시간 제외"
#define TDC_EXCEPT_RTN_MODE			10227	//"복귀 모드"
#define TDC_EXCEPT_OUT				10228	//"중퇴 시간 제외"
#define TDC_EXCEPT_IN_MODE			10229	//"출근 모드"
#define TDC_EXCEPT_RECORD			10230	//"기록 제외 시간 설정"
#define TDC_EXCEPT1_TIME			10231	//"제외 1"
#define TDC_EXCEPT2_TIME			10232	//"제외 2"
#define TDC_EXCEPT3_TIME			10233	//"제외 3"
#define TDC_EXCEPT4_TIME			10234	//"제외 4"
#define TDC_EXCEPT5_TIME			10235	//"제외 5"
#define TDC_SET_MULTI_RANGE			10236	//"다중 출퇴근 구간 설정"
#define TDC_RANGE0					10237	//"전체구간"
#define TDC_RANGE1					10238	//"구간 1"
#define TDC_RANGE2					10239	//"구간 2"
#define TDC_RANGE3					10240	//"구간 3"
#define TDC_RANGE4					10241	//"구간 4"

#define TDC_TIME_UNIT				10251	//"시간 산출 단위"
#define TDC_TIME_MIN				10252	//"최소 시간"
#define TDC_TIME_MAX				10253	//"최대 시간"
#define TDC_TIME_RATE				10254	//"시간 할증"
#define TDC_TIME_UNIT0				10255	//"분단위 모두적용"
#define TDC_TIME_UNIT1				10256	//"10분단위 버림"
#define TDC_TIME_UNIT2				10257	//"10분단위 반올림"
#define TDC_TIME_UNIT3				10258	//"30분단위 버림"
#define TDC_TIME_UNIT4				10259	//"30분단위 반올림"
#define TDC_TIME_UNIT5				10260	//"시간단위 버림"
#define TDC_TIME_UNIT6				10261	//"시간단위 반올림"


#define TDC_ADD_TIME				10271	//"추가 시간"
#define TDC_ADDTIME_CONDI			10272	//"추가 조건 최소 근무시간"
#define TDC_DEL_TIME				10273	//"공제 시간"
#define TDC_DELTIME_CONDI			10274	//"공제 조건 최소 근무시간"
#define TDC_ADD_SUM					10275	//"집계시 추가 시간"
#define TDC_ADDSUM_CONDI			10276	//"추가 조건 최소 근무일수"
#define TDC_DEL_SUM					10277	//"집계시 공제 시간"
#define TDC_DELSUM_CONDI			10278	//"공제 조건 최소 근무일수"
#define TDC_SUM_MIN					10279	//"집계 최소 시간"
#define TDC_SUM_MAX					10281	//"집계 최대 시간"
#define TDC_SUM_TRANS				10282	//"집계 시간 다른 근무시간에 합산"
#define TDC_SET_WORK				10283	//"근태 지정"

#define TDS_INPUT_ERROR				10291	//"입력오류!"
#define TDS_ERROR_MONEY				10292	//"금액을 바르게 입력하십시오.!!!"
#define TDS_TIME_SAMPLE				10293	//"시간입력 예 : 하루전[-22:40], 해당일[ 17:30], 다음날[+08:20]"
#define TDS_TIME_SAMPLE1			10294	//"입력 예 : 하루전[-22:40], 해당일[ 17:30], 다음날[+08:20]"
#define TDS_TIME_SAMPLE2			10295	//"입력 예 : 분만표시[30],[150], 시분표시[00:30],[02:30]"
#define TDS_ERROR_TIME				10296	//"시간을 바르게 입력하십시오.!!!"
#define TDS_ERROR_RANGE				10297	//"시작시간은 종료시간보다 이전이어야 합니다.!!!"
#define TDS_OUTOF_AREA				10298	//"시간 지정이 가능한 범위를 벗어납니다.!!!"
#define TDS_INPUT_SHIFT				10299	//"근무 코드를 바르게 입력하십시오.!!!"

#define TDC_SET_MODE0				10301	//"모든 기록 인정"
#define TDC_SET_MODE1				10302	//"출퇴근 기록만 인정"
#define TDC_SET_MODE2				10303	//"복귀 기록만 인정"
#define TDC_SET_MODE3				10304	//"출근 기록만 인정"
#define TDC_DATE					10305	//"일"
#define TDC_NONE_DEFINE				10306	//"미지정"

#define TDC_DAYOFWEEK0				10310	//"일"
#define TDC_DAYOFWEEK1				10311	//"월"
#define TDC_DAYOFWEEK2				10312	//"화"
#define TDC_DAYOFWEEK3				10313	//"수"
#define TDC_DAYOFWEEK4				10314	//"목"
#define TDC_DAYOFWEEK5				10315	//"금"
#define TDC_DAYOFWEEK6				10316	//"토"

#define TDC_STARTDATE				10321	//"시작일"
#define TDC_CODE2					10322	//"코드"
#define TDS_SELECT_SHIFT			10323	//"근무 코드 선택"
#define TDC_ORIGIN_SHIFT			10324	//"근태 규정 코드"

#define TDC_WORK_CONFIG				10331	//"근태 관련 설정"
#define TDC_AUTOEXEC_WORK			10332	//"자동 근태 처리 설정"
#define TDC_MONEY_DIGIT				10333	//"금액 표시 소숫점 자리수"
#define TDC_TIME_SHAPE				10334	//"시간 표시 형태"
#define TDC_TIME_SHAPE0				10335	//"시분 형태"
#define TDC_TIME_SHAPE1				10336	//"숫자 형태"
#define TDC_SUMPERIOD_TYPE			10337	//"집계 기간 단위"
#define TDC_SUMPERIOD_TYPE0			10338	//"월 단위"
#define TDC_SUMPERIOD_TYPE1			10339	//"1주 단위"
#define TDC_SUMPERIOD_TYPE2			10340	//"2주 단위"
#define TDC_SUMSTART_DAY			10341	//"집계 시작일(요일)"
#define TDC_LASTDATE_WORKPROC		10342	//"마지막 근태 처리일"
#define TDC_LASTDATE_WORKSUM		10343	//"마지막 집계 처리일"
#define TDC_MINUTE_DIGIT			10344	//"시간표시 소숫점 자리수"

#define TDC_SELECT_EMPLOYE			10351	//"사원 선택"
#define TDS_ERR_PERIOD				10352	//"기간을 올바르게 지정하여 주십시오.!!!"

#define TDC_PROC_OK					10361	//"완료"
#define TDC_PROC_NG					10362	//"실패"
#define TDC_PROC_NO					10363	//"없음"

#define TDC_SEARCH_TYPE0			10371	//"전체  기록  조회"
#define TDC_SEARCH_TYPE1			10372	//"미완성 기록 조회"
#define TDF_SUMMARY_DATE			10373	//"yyyy년 MM월"
#define TDF_SUMMARY_PRINTDATE		10374	//"%04d년 %02d월"

#define TDS_SEARCH_CONFIG			10381	//"조회 설정"
#define TDC_SEARCH_COLUMN			10382	//"조회 항목 지정"
#define TDC_CONTENT					10383	//"항목 내용"
#define TDC_RESET					10384	//"초기화"
#define TDC_MOVE_PREV				10385	//"앞으로"
#define TDC_MOVE_NEXT				10386	//"뒤로"
#define TDC_MOVE_TOP				10387	//"맨앞으로"
#define TDC_MOVE_BOTTOM				10388	//"맨뒤로"
#define TDC_OBLIGATORY				10389	//"필수"

#define TDS_FAIL_PROCESS			10401	//"작업을 완료하지 못하였습니다.!!!"
#define TDS_CHECK_OBLIGATORY		10402	//"필수 항목은 반드시 체크되어야 합니다.!!!"
#define TDS_ERROR_OBLIGATORY		10403	//"필수 항목이 출력되지 않았습니다.!!!"
#define TDS_ERROR_CONTENT			10404	//"수정 항목의 입력값 오류입니다.!!!"

#define TDS_TRANS_WORK_RESULT		10501	//"근태 결과 전송"
#define TDC_TRANS					10502	//"전 송"
#define TDC_TRANS_DATA				10503	//"전송 자료"
#define TDC_TRANS_DATA0				10504	//"근태결과 전송"
#define TDC_TRANS_DATA1				10505	//"근태집계 전송"
#define TDC_TRANS_DATA2				10506	//"제외기록 전송"
#define TDS_NONE_TRANS_DATA			10510	//"전송할 자료가 없습니다.!!!"

#define TDS_EMERGENCY_REALSE		10520	//"단말기 상황 해제"
#define TDC_SET_FIRE				10521	//"화재 상황시 단말기 제어"
#define TDC_SET_PANIC				10522	//"패닉 상황시 단말기 제어"
#define TDC_SET_CRISIS				10523	//"비상 상황시 단말기 제어"
#define TDC_CONTROL_RANGE			10524	//"제어 범위"
#define TDC_DOORS_OPEN				10525	//"출입문 개방"
#define TDC_ALARM_ON				10526	//"알람 발생"
#define TDC_EMERENCY_FINISH			10527	//"상황 종료시 제어 자동 종료함"
#define TDC_CONTROL_RANGE0			10528	//"단말기 제어 없음"
#define TDC_CONTROL_RANGE1			10529	//"사업장 단말기 제어"
#define TDC_CONTROL_RANGE2			10530	//"전체 단말기 제어"
#define	TDC_TLOG_DETAIL49			10531	//"수동 상황 해제"-"?????"

#define	TDS_MAIL_OPTION_SETTING		10541	//"메일 환경 설정"-"Mail Environment"
#define	TDS_MAIL_CONFIG_CHANGED		10542	//"메일 설정값이 변경되었습니다."-"Mail configuration is changed."
#define TDS_USE_MAIL_SERVICE		10543	//"메일 서비스 사용함"-"????"
#define TDC_MAIL_CONFIG				10544	//"메일 설정 값"-"????"
#define TDC_MAIL_SERVER				10545	//"메일 서버"-"????"
#define TDC_MAIL_PORT				10546	//"메일 포트"-"????"
#define TDC_MAIL_ID					10547	//"접속 ID"-"????"
#define TDC_MAIL_PWD				10548	//"비밀 번호"-"????"
#define TDC_MAIL_SENDER				10549	//"표시 이름"-"????"
#define TDC_MAIL_FROM				10550	//"보낸 사람"-"????"
#define TDC_MAIL_TO					10551	//"받는 사람"-"????"
#define TDC_MAIL_CC					10552	//"수신 참조"-"????"
#define TDC_MAIL_BCC				10553	//"숨은 참조"-"????"
#define TDC_MAIL_SELECT				10554	//"메일 항목"-"????"
#define TDC_MAIL_TEST_SUBJECT		10555	//"테스트 메일입니다.(메일 설정값 변경)"-"This is test mail.(Mail configuration is changed)"

// PEOPLE COUNT Releated Define. 2010-11-10 changed by jwlee
#define	TDS_REALTIME_CHART			10600
#define	TDS_VISITOR_TREND			10605
#define	TDS_ANNUAL_TREND			10610
#define	TDS_ANNUAL_COMPARISON		10615
#define	TDS_BRANCH_COMPARISON		10620
#define	TDS_SUMMARY_CHART			10625
#define	TDS_PEROID_SUMMARY_CHART	10630
#define	TDS_RAW_DATA				10635
#define	TDS_HOURLY_TRAFFIC			10640
#define	TDS_DAILY_TRAFFIC			10645
#define	TDS_WEEKLY_TRAFFIC			10650	
#define	TDS_MONTHLY_TRAFFIC			10655
#define	TDS_ANNUAL_TRAFFIC			10660
#define	TDS_TRAFFIC_AVERAGE			10665
#define	TDS_DAILY_SUMMARY			10670
#define	TDS_WEEKLY_SUMMARY			10675
#define	TDS_MONTHLY_SUMMARY			10680
#define	TDS_ANNUAL_SUMMARY			10685
#define	TDS_PERIOD_SUMMARY			10690
#define	TDS_HOURLY_REPORT			10695
#define	TDS_DAILY_REPORT			10700
#define	TDS_WEEKLY_REPORT			10705
#define	TDS_MONTHLY_REPORT			10710
#define	TDS_ANNUAL_REPORT			10715
#define	TDS_COUNT					10720
#define	TDS_HOUR					10725
#define	TDS_DAY						10730
#define	TDS_WEEK_2					10735
#define	TDS_MONTH					10740
#define	TDS_DAYOFWEEK				10745
#define	TDS_AVERAGE					10750
#define	TDS_MAX						10755
#define	TDS_MIN						10760
#define	TDS_PEOPLECOUNT_BLANCH		10761
#define	TDS_PEOPLECOUNT_ZONE		10762
#define	TDS_PEOPLECOUNT_ROI			10763
#define	TDS_PEOPLECOUNT_ROI_SELECTSCREENMODE	10764
#define	TDS_PEOPLECOUNT_CHANNEL		10765
#define	TDS_PEOPLECOUNT_TERMINAL	10766
#define	TDS_PEOPLECOUNT_PROCESSTOTALSUM	10767



// 카드 시리얼 번호 관련 텍스트
#define	TDS_SERIAL_TYPE				10800	// "시리얼 번호 형식", "Serial Number Type"
#define	TDC_SERIAL_TYPE0			10801	// "Hex String"
#define	TDC_SERIAL_TYPE1			10802	// "Decimal String"
#define	TDC_SERIAL_TYPE2			10803	// "3,5 Decimal"

#define	TDF_CHANGE_SERVER_CONFIG	10810	//"[%s : %s] 이 사용자가 서버 옵션을 변경하였습니다. 프로그램을 다시 시작하여 주십시요!!!"
#define	TDF_CHANGE_MAIL_CONFIG		10811	//"[%s : %s] 이 사용자가 메일 옵션을 변경하였습니다."

#define	TDC_DOOR_REMOTE_CTRL		10812	//"출입문 원격제어"-"Door remote control"
#define	TDC_DOOR_REMOTE_CTRL0		10813	//"모든 기능 사용 허용"-"Allow all function"
#define	TDC_DOOR_REMOTE_CTRL1		10814	//"모든 기능 사용 막음"-"Not allow any function"
#define	TDC_DOOR_REMOTE_CTRL2		10815	//"출입문 개방만 허용함"-"Allow only door open"
#define	TDC_REMOTE_CONTROL			10816	//"원격제어"-"Remote"

#define TDS_SET_INOUT_CONFIG		10820	// "출퇴근 기준 설정"-"Set InOut Config"
#define TDS_OUTPUT_INOUT_RESULT		10821	// "출퇴근 결과 출력"-"Output InOut Result"
#define TDC_WORKTIME				10822	// "근무시간"-"WorkTime"

#define TDC_USERFILE_DOWNLOAD		10825	// "사용자 파일 전송"-"Download customized file"
#define TDC_FILE_TYPE				10826	// "파일 구분"-"File type"
#define TDC_FILE_PATH				10827	// "파일 지정"-"File path"
#define TDC_TEXT_DEFINED_FILE		10828	// "텍스트 정의 파일(.csv)"-"Defined Text File(.csv)"
#define TDC_BACKGROUND_FILE			10829	// "배경 이미지 파일(.jpg)"-"Backgroud image file(.jpg)"
#define TDC_SUCCESS_VOICE_FILE		10830	// "성공시 음성 파일(.wav)"-"Success voice file(.wav)"
#define TDC_FAIL_VOICE_FILE			10831	// "실패시 음성 파일(.wav)"-"Fail voice file(.wav)"
#define TDS_MISMATCH_FILE_TYPE		10832	// "지정된 파일이 파일 구분에 맞지 않습니다.!!!"-"The assigned file does not match the file type."
#define TDS_TOOLONG_FILE_NAME		10833	// "전송하기 너무 긴 파일 이름입니다.(최대 15자임)"-"To transfer a file name is too long.(Max 15 chars)"
#define TDS_NODATA_PROCESS			10834	// "처리할 자료가 없습니다."-"There is no data for processing."

#define TDC_MAKE_LOG_FILE			10840	// "로그 파일 생성"-"Make log file"
#define TDC_MERGE_LOG_FILE			10841	// "로그 파일 병합"-"Merge log file"
#define TDC_CREATE					10842	// "생성"-"Create"
#define TDC_MERGE					10843	// "병합"-"Merge"
#define TDS_BIG_PERIOD_31			10845	//"기간 지정이 처리하기에 너무 큽니다.(최대 31일)"-"Error Period to Large.(Max 31 days)"
#define TDS_BIG_PERIOD_99			10846	//"기간 지정이 처리하기에 너무 큽니다.(최대 99일)"-"Error Period to Large.(Max 99 days)"
#define TDS_BIG_PERIOD_366			10847	//"기간 지정이 처리하기에 너무 큽니다.(최대 366일)"-"Error Period to Large.(Max 366 days)"
#define TDS_CONFIRM_MODIFIED_FILE	10848	//"해당 자료는 수정되어 졌습니다. 그대로 반영하시겠습니까?"-"This data is modified. Do you accept?"
#define TDS_MISMATCH_FILE_FORMAT	10849	//"파일 형식이 맞지 않습니다."-"This file is mismatch format."
#define TDC_USER_MESSAGE			10850	//"사용자 구문"-"User Message"

#define TDC_CUSTOMIZED				10851	//"커스트마이징된 기능 적용"-"Apply customized features"

#define TDS_MANAGEMENT_BLACKLIST	10852	//"블랙리스트 관리"-"Blacklist management"
#define TDS_BLACKLIST_INFO			10853	//"블랙리스트 정보"-"Registered blacklist info"
#define TDC_CHANGE_BLACKLIST		10854	//"블랙리스트 전환"-"Set blacklist"
#define TDC_BLACKLIST_RELEASE		10855	//"블랙리스트 해제"-"Blacklist release"
#define TDC_BLACKLIST_DELETE		10856	//"블랙리스트 삭제"-"Blacklist delete"
#define TDC_SET_BLACKLIST			10857	//"블랙리스트 관리 함"-"use blacklist management"
#define TDC_BLACKLIST_ATTEMPT		10858	//"블랙리스트 인증시도"-"Blacklist attemps authentication"
#define TDC_SET_CIPHER				10859	//"자릿수 설정"-"Set cipher"
#define TDS_CONFIRM_BLACKLIST		10860	//"해당 사용자를 블랙리스트로 전환하시겠습니까?"-"Are you sure that this user change to blacklist?"
#define TDS_CONFIRM_RELEASE			10861	//"해당 사용자를 블랙리스트에서 해제하시겠습니까?"-"Are you sure that this user release from blacklist?"
#define	TDC_UNIQUE_NUMBER			10862	// "고유번호"-"Unique Number"

#define	TDF_SAMEFP_INFO				10863	// "유사지문 정보(ID: %s, 이름: %s, 지문: %s)"-"Similar FP(ID: %s, Name: %s, FP: %s)"
#define	TDS_BLACKLIST_FP			10864	// "블랙리스트로 지정된 사람의 지문입니다.!!!"-"This is fingerprint of blacklist.!!!"
#define	TDF_BLACKLIST_FPINFO		10865	// "블랙리스트 지문정보(ID: %s, 이름: %s, 지문: %s)"-"Blacklist Info(ID: %s, Name: %s, FP: %s)"
#define	TDS_BLACKLIST_CARD			10866	// "블랙리스트로 지정된 사람의 카드입니다.!!!"-"This is card of blacklist.!!!"
#define	TDF_BLACKLIST_CARDINFO		10867	// "블랙리스트 카드정보(ID: %s, 이름: %s, 카드: %s)"-"Blacklist Info(ID: %s, Name: %s, CARD: %s)"

#define	TDC_PROPERTY				10870	// "속성"-"Property"

#define TDC_BLACKLIST_MODIFY		10871	//"블랙리스트 수정"-"Blacklist Modify"
#define	TDS_CONFIRM_DELETE			10872   // "삭제 확인"-"Confirm delelte"
#define	TDS_CONF_DEL_BLACKLIST		10873   // "선택된 블랙리스트를 모두 삭제하시겠습니까?"-"Are you sure to delete the selected blacklist?"

#define TDC_MOVIE_FILE				10874	// "동영상 파일(.mp4)"-"Movie File(.mp4)"
#define TDC_ACCESS_SHIFT_SCHEDULE	10875	// "출입 변경 스케줄"-"Access Shift Schedule"
#define	TDS_EXIST_SHIFT_SCHEDULE	10876	// "해당 출입그룹의 Shift 일정이 이미 존재합니다.!!!"-"Shift schedule of the access group is already existed.!!!"
#define	TDS_NONE_SHIFT_SCHEDULE		10877	// "해당 출입그룹의 Shift 일정이 존재하지 않습니다.!!!"-"Shift schedule of the access group is not existed.!!!"
#define	TDS_SELECT_ACCESS_GROUP		10878	// "변경할 출입그룹을 바르게 선택하십시오.!!!"-"Select the right to change the access group.!!!"
#define	TDS_INPUT_ACCESS_GROUP		10879	// "출입 변경될 일정의 코드를 바르게 입력하십시오.!!!"-"Enter access group code for schedule.!!!"
#define TDC_SET_ACCESS_GROUP		10880	// "설정할 출입 그룹"-"Set Access Group"
#define TDC_ACCESS_SHIFT_CODE		10881	// "변경 출입 코드"-"Access Shift Code"
#define TDC_EXTERNAL_DEVICE			10882	// "외부 장비"-"External Device"
#define TDC_DUMMY_READER			10883	// "더미 리더"-"Dummy Reader"
#define TDC_OVERCOUNT				10884	// "출입 인원"-"Pass Count"
#define TDC_OVER_PEOPLE_PASS		10885	// "출입 인원 초과"-"Over People Enter !!!"

#define TDS_OUTPUT_MEAL_HISTORY		10886	// 식수기록조회
#define TDS_OUTPUT_MEAL_GROUP		10887	// 그룹별조회
#define TDS_OUTPUT_MEAL_USER		10888	// 사원별 조회	
#define TDS_MEAL_MANAGEMENT			10889	// 식수 관리
#define TDC_MEAL					10890	// 식사
#define TDC_TIMES					10891	// 횟수
#define TDC_PERIOD					10892	// 기간지정
#define TDS_SEARCH_ALL2				10893	// 모두 검색
#define TDS_SEARCH_GROUP			10894	// 그룹 검색
#define TDS_SEARCH_GATE				10895	// 단말기 검색
#define TDS_SEARCH_USER				10896	// 사용자 검색


#define TDS_SET_MEAL				10897	// 식수 설정(&M)
#define TDS_SET_MEALPAY				10898	// 식단가 설정
#define TDS_SET_MEALLIMIT			10899	// 식수제한 설정

#define TDS_SET_MEAL_TIME			10900	// 식수시간 설정
#define TDS_MEAL_BREAKFAST			10901	// 조식
#define TDS_MEAL_LUNCH				10902	// 중식
#define TDS_MEAL_DINNER				10903	// 석식
#define TDS_MEAL_SNACK				10904	// 간식
#define TDS_MEAL_LATESNACK			10905	// 야식

#define TDS_ALL_MEALPAY				10906	// 전체 설정
#define TDS_EACH_MEALPAY			10907	// 개별 설정
#define TDS_ONE_MEALPAY				10908	// 단일 식단가	
#define TDS_MEALPAY_INFO			10909	// 식단가 정보
#define TDS_MEALTIME_ALL			10910	// 단말기별 식수 시간

#define TDS_SEARCH_DEPARTMENT		10911	// 부서검색
#define TDS_OUTPUT_MEAL_POST		10912	// 부서별 조회

#define TDS_MEAL_DATE                        10913	// 식수날짜
#define TDS_MEAL_BREAKFAST_COUNT             10914	// 조식(건수)
#define TDS_MEAL_BREAKFAST_AMOUNT            10915	// 조식(금액)
#define TDS_MEAL_LUNCH_COUNT                 10916	// 중식(건수)
#define TDS_MEAL_LUNCH_AMOUNT                10917	// 중식(금액)
#define TDS_MEAL_DINNER_COUNT                10918	// 석식(건수)
#define TDS_MEAL_DINNER_AMOUNT               10919	// 석식(금액)
#define TDS_MEAL_SNACK_COUNT                 10920	// 간식(건수)
#define TDS_MEAL_SNACK_AMOUNT                10921	// 간식(금액)
#define TDS_MEAL_LATESNACK_COUNT             10922	// 야식(건수)
#define TDS_MEAL_LATESNACK_AMOUNT            10923	// 야식(금액)
#define TDS_MEAL_TOTAL_COUNT                 10924	// 합계(건수)
#define TDS_MEAL_TOTAL_AMOUNT                10925	// 합계(금액)
#define TDS_MEAL_TOTAL						 10926  // 합계
#define TDS_MEAL_ALL_TOTAL					 10927  // 총합계
#define TDS_MEAL_FOUND_COUNT				 10928	// 검색 건수
#define TDS_MEAL_COUNT						 10929	// 식수 건수
#define TDS_MEAL_AMOUNT						 10930	// 식수 금액
#define TDS_MEAL_ADD_CODE					 10931	// 끼니코드 추가
#define TDS_MEAL_ADD_MEALCODE				 10932	// 식수코드 추가
#define	TDS_MEAL_MEAL_INFO					10933	// 끼니정보
#define	TDS_MEAL_MEAL_LIMIT					10934	// 끼니제한
#define	TDS_MEAL_DAY_LIMIT					10935	// 일제한
#define	TDS_MEAL_MONTH_LIMIT				10936	// 월제한
#define	TDS_MEAL_MEAL_TIME					10937	// 식수시간
#define TDS_FAIL_SETTING					10938	// 설정이 실패하였습니다.	
#define TDS_FAIL_REMOVE						10939	// 삭제작업이 실패하였습니다.

#define TDS_FAIL_MEALPAY					10940
#define TDS_FAIL_MEALTIME					10941
#define TDS_FAIL_NOT_EXISTS_MEALCODE		10942
#define TDS_FAIL_PERIOD						10943
#define TDS_FAIL_MEAL_LIMIT					10944
#define TDS_FAIL_DAY_LIMIT					10945
#define TDS_FAIL_MONTH_LIMIT				10946
#define TDS_COUNTER_ERROR					10947	// 피플카운트 센서 이상
#define TDS_COUNTER_RECOVERY				10948	// 피플카운트 센서 이상
#define TDS_TAILGATE_ERROR					10950	// Tail Gate

#define TDS_TM_PWD_INFO						10951	// 단말기 비밀번호 정보
#define TDS_RA_PWD_INFO						10952	// 원격접속 비밀번호 정보
#define TDS_LOGON_LOCKED					10953	// 원격 접속 불가능
#define TDS_SET_PWD_SECURITY				10954 	// 비밀번호 보안 설정		
#define TDS_PWD_USE_OPTION					10955 	// 비밀번호 사용 옵션		
#define TDS_PWD_INIT						10956 	// 비밀번호 초기화		
#define TDS_PWD_CREATE_OPTION				10957 	// 비밀번호 생성 옵션		
#define TDS_PWD_CHAR_LIMIT					10958 	// 비밀번호 문자 제한 옵션		
#define TDS_PWD_DAY_LIMIT					10959 	// 비밀번호 사용 일 수		
#define TDS_PWD_WRONG_LIMIT					10960 	// 인증실패 허용 횟수		
#define TDS_PWD_FIRST_CHANGE				10961 	// 최초 로그온할 때 비밀번호 변경		
#define TDS_PWD_INIT_METHOD					10962 	// 초기화 방법		
#define TDS_PWD_INIT_PWD					10963 	// 초기값		
#define TDS_PWD_NA_OLD_PWD					10964 	// 과거 비밀번호 사용 불가		
#define TDS_PWD_NA_DUP_CHAR					10965 	// 연속문자 사용 불가		
#define TDS_PWD_STRICMP						10966 	// 영문 대소문자 구분 안함		
#define TDS_PWD_NA_SAME_ID					10967 	// ID와 동일 비밀번호 사용 불가		
#define TDS_PWD_LENGTH_LIMIT				10968 	// 비밀번호 길이 제한		
#define TDS_PWD_USE_CHAR_LIMIT				10969 	// 비밀번호 문자 제한 사용		
#define TDS_PWD_OPT_UPPER					10970 	// 영문 대문자 필수 포함		
#define TDS_PWD_OPT_LOWER					10971 	// 영문 소문자 필수 포함		
#define TDS_PWD_OPT_NUMERIC					10972 	// 숫자 필수 포함		
#define TDS_PWD_OPT_SYMBOL					10973 	// 특수문자 필수 포함		
#define TDS_PWD_SPECIFIC_VALUE				10974 	// 지정값
#define TDS_INPUT_LENGTH					10975	// 원격접속 비밀번호는 %d ~ %d Byte 길이입니다.
#define TDS_INPUT_PREV_PWD					10976	// 과거 사용하였던 비밀번호는 사용하실 수 없습니다.
#define TDS_INPUT_DUP_CHAR					10977	// 연속된 문자는 사용하실 수 없습니다.
#define TDS_INPUT_SAME_ID					10978	// ID와 동일한 비밀번호는 사용하실 수 없습니다.
#define TDS_INPUT_UPPERCASE					10979	// 영문 대문자를 1자 이상 필수 입력해야 합니다.
#define TDS_INPUT_LOWERCASE					10980	// 영문 소문자를 1자 이상 필수 입력해야 합니다.
#define TDS_INPUT_NUMERIC					10981	// 숫자를 1자 이상 필수 입력해야 합니다.
#define TDS_INPUT_SYMBOL					10982	// 특수문자(~!@#$%^&*()_?)를 1자 이상 필수 입력해야 합니다.
#define TDS_LOCKED_ACCOUNT					10983	// 계정이 잠겼습니다. 관리자에게 문의바랍니다.
#define TDS_WRONG_PWD_LOCKED				10984	// 비밀번호 %d회 이상 틀렸으므로 계정이 잠겼습니다.
#define TDS_CHG_REMOTE_PWD					10985	// 원격접속 비밀번호를 변경하십시오.
#define TDS_REMAIN_PWD_DATE					10986	// 비밀번호 사용 허용기간이 %d일 남았습니다.
#define TDS_LAST_LOGON_TIME					10987	// 마지막으로 로그온한 시간 
#define TDS_PASSWORD_RETRY					10988	// 비밀번호 인증시도 가능 횟수가 %d회  남았습니다.

#define TDC_DATASAVEPERIOD					10991	// 자료 보관 기간
#define TDC_ACCESSLOGDAYS					10992	// 인증 로그 보관 일수(0..5000)
#define TDC_EVENTLOGDAYS					10993	// 이벤트 로그 보관 일수(0..5000)
#define TDC_CMDDOWNDAYS						10994	// 단말기 명령 보관 일수(0..5000)

#define TDS_MUST_CHANGE_PWD					10995	// 반드시 원격접속 비밀번호를 변경 하셔야 합니다.
#define TDS_CHANGE_REMOTE_PWD				10996	// 원격접속 비밀번호 변경
#define TDS_EMPTY_PASSWORD					10997	// 원격접속 비밀번호가 비어있습니다. 관리자에게 문의 바랍니다.
#define TDS_WEB_CONTROL						10998	// 웹공개범위 설정
#define TDS_MOBILE_CONTROL					10999	// 모바일 공개 범위 설정
#define TDS_ALLOW_ACCESS					11000	// 접속 허용
#define TDS_DOOR_CONTROL					11001	// 출입문 제어
#define TDS_INPUT_PWD_LENGTH				11002	// 비밀번호 길이를 바르게 입력하세요
#define TDC_INCLUDE_AUTH_DATA				11003	// 자료 입출력시 인증매체 포함

#define TDC_AUTH_PWD						11004	// 인증비번
#define TDC_CARD							11005	// 카드
#define TDC_FP								11006	// 지문
#define TDC_LOGON_PWD						11007	// 접속비번

#define TDF_OVER_MAXCARD					11008	// 최대 카드 등록 개수를 초과합니다.(최대 %d개)

#define	TDS_FAIL_SYNCH_EMPLOYE				11009	// "서버에 의해 사용자 정보가 변경되었습니다. 프로그램을 다시 시작하여 주십시오.!!!" - "User information has changed by UNIS_Server. Please restart the program.!!!"
#define TDC_TIME_UNIT7						11010	// "15분단위 버림" - " < 15"
#define TDC_TIME_UNIT8						11011	// "15분단위 반올림" - " > 15"

#define TDS_MSG_OVERCONNECT_SERVER			11012	// "현재 Database에 여러개의 UNIS_Server가 연결되어 있습니다. 관리자에게 문의하여 주십시요.!!!"
#define TDF_OVERCOUNT_HOLIDAYS				11013	// 최대 공휴일 등록 개수를 초과합니다.!!!(최대 %d개)
#define TDC_SEARCH_METHOD_EMPLOYE			11014	// "사용자 인증수단 조회"-"Search User Method"
#define TDC_SEARCH_METHOD_VISITOR			11015	// "방문객 인증수단 조회"-"Search Visitor Method"
#define TDC_JPEG_PICTURE_PATH				11016	// "사진(Jpeg) 로그 저장 경로"-"Picture(Jpeg) Log file Path"
#define TDC_EXCEPT_PASSBACK					11017	// "안티패스백 예외적용"-"Exemption antipassback"
#define TDC_ATTACH_PICTURE					11018	// "사진 첨부 함"-"Attach Picture"
#define TDC_OCCUR_TIME						11019	// "발생 시간"-"Occurrence Time"
#define TDC_TRANS_TIME						11020	// "전송 시간"-"Transmission Time"
#define TDC_BLACKLIST_DOWNLOAD				11021	// "블랙리스트 다운로드"-"Blacklist Download"
#define TDS_ADDRESS_SAMPLE					11022	// "* 메일주소 예 : <abc1@aaa.com>;<bac2@bbb.net>"-"* Address Sample : <abc1@aaa.com>;<bac2@bbb.net>"
#define TDC_RESET_SERVER_CONNECT			11023	// "서버 연결 정보 초기화"-"Clear Server Connect Info"
#define TDC_FILL_FINGER_EMPLOYE				11024	// "최대 지문 등록 개수 입력 채움(사원용)"-"Enter up to fill max fingerprints(Employee)"
#define TDS_INSUFFICENT_FINGERPRINT			11025	// "지문 등록 개수가 모자랍니다. 등록 개수를 확인바랍니다." "The number of enrolled fingerprints is not enough. Please check the fingerprint number."
#define TDS_DUPLICATE_ENROLL_FINGER			11026	// "중복 등록된 지문이 있습니다.!!!"-"Duplicate fingerprints were enrolled.!!!"
#define TDC_DOWN_FPNUM						11027	// "단말기로 다운로드되는 지문 최대개수"-"Max fingerprint for downloading"
#define	TDC_SHUTDOWN						11028	// "폐쇄"-"Shutdown"
#define	TDS_SET_TERMINAL_SHUTDOWN			11029	// "단말기 폐쇄 설정"-"Set Terminal Shutdown"
#define	TDS_RELEASE_TERMINAL_SHUTDOWN		11030	// "단말기 폐쇄 해지"-"Release Terminal Shutdown"

#define	TDC_INSTALL_TYPE					11031	// "설치 유형"-"Install Type"
#define	TDC_FIXED							11032	// "고정식"-"Fixed"
#define	TDC_PORTABLE						11033	// "이동식"-"Portable"

#define	TDS_FIND_INPUT						11034	// "찾으려는 문구를 입력 후 Enter키를 누르십시오."-"Input the phrase you want to find and press Enter key."
#define	TDS_FIND_CONTINUE					11035	// "계속 찾으려면 F3(순방향) 또는 Shift_F3(역방향)을 누르세요."-"Press F3(forward) or Shift_F3(reverse) to continue fine."
#define	TDS_FIND_NOMORE						11036	// "찾는 문구가 더 이상 존재하지 않습니다."-"Find the phrase does not exist anymore."

#define	TDS_OUTPUT_PERIOD_RESULT			11037	//"기간별 근태 조회"  "Output Period Result"
#define	TDS_OUTPUT_PERSON_RESULT			11038	//"개인별 근태 조회"  "Output Person Result"
#define TDS_OUTPUT_PERIOD_SUMMARY			11039	//"기간별 집계 조회"  "Output Period Summary"
#define TDS_OUTPUT_PERSON_SUMMARY			11040	//"개인별 집계 조회"  "Output Person Summary"

//4NSYS
#define TDS_DISPLAY_COUNT					11041	//디스플레이 카운트
#define TDS_ALL_CHANNEL						11042	//전체 채널
#define TDS_NOW_CHANNEL						11043	//현재 채널
#define TDS_FULL_SCREEN						11044	//전체 화면
#define TDS_CONFIG							11045	//환경 설정

#define TDC_SET_FINGER_ORDER				11046	// 손가락 순위 지정-"Set Finger Order"
#define TDS_SET_TOP_ORDER					11047	// 순위가 높은 것을 위쪽으로 설정하십시오.-"Please set high order to top list."
#define TDC_FINGER_NAME						11048	// "손가락 이름"-"Finger Name"

#define TDC_CRISIS							11049	// "비상"-"Crisis"
#define TDC_RECALL							11050	// "불러오기"-"Recall"
#define TDC_DELETE_ALL						11051	// "전체삭제"-"Delete All"
#define TDS_PRESS_RECALL					11052	// "단말기의 내용을 보시려면 [불러오기]버턴을 누르세요."-"To view the contents of the terminal, press the [Recall] button."
#define TDC_BLOCKING_TIME					11053	// "이중인증 방지시간(초)"-"Blocking Time(sec)"
#define TDS_OUTPUT_MEAL_PERSON				11054	// "개인별 식수조회"

// 외부 컨트롤 연동
#define TDS_EXCONTROL						11055	// "외부 컨트롤 연동"-"External control interlock"
#define TDS_EXCONTROL_SYNCUSER				11056	// "사용자 동기화"-"SyncUser"
#define TDS_EXCONTROL_SETENVIRENMENT		11057	// "환경설정"-"Set Envirenment"
#define TDS_EXCONTROL_NOTINIT				11058	// "외부 컨트롤 초기화 실패"-"Failed to Initialize the External control"
#define TDS_EXCONTROL_AUTHENTIFAIL			11059	// "인증 실패"-"Authentication failure!"
#define TDS_EXCONTROL_SYNCOPTION			11061	// "동기화 옵션"-"Synchronize Option"
#define TDS_EXCONTROL_CONTROLLERTYPE		11062	// "컨트롤 타입"-"Controller Type"
#define TDS_EXCONTROL_BOTH					11063	// "양쪽으로(새로운 사용자만 동기화)"-"Both(only new user)"
#define TDS_EXCONTROL_ONSIDE				11064	// "한족으로만(업데이트)"-"To one side(update)"
#define TDS_EXCONTROL_REMOTE				11065	// "Remote"-"Remote"
#define TDS_EXCONTROL_HOSTNAME				11066	// "호스트"-"Host"
#define TDS_EXCONTROL_PORT					11067	// "포트"-"Port"
#define TDS_EXCONTROL_ACCOUNT				11068	// "계정"-"Account"
#define TDS_EXCONTROL_NAME					11069	// "이름"-"Name"
#define TDS_EXCONTROL_PASSWORD				11070	// "비밀번호"-"Password"

#define TDS_RETRY							11071	// "재시도"-"Retry"

// 피플카운트
#define TDS_PP_SEARCHAUTHORITY				11702   // "사업장 조회 권한"
#define TDS_PP_ABLEBRANCH					11703   // "관리 가능한 사업장"
#define TDS_PP_SELECTBRACH					11704	// "관리 지정된 사업장"
#define TDS_PP_BRAND						11705   // "브랜드"

#define TDS_DOOR							11710	// "출입문", "Door"

// MCP040 Configuration
#define TDS_CONSOLE_OPTION					11720	// "", "Console Option"
#define TDS_FIELD							11721	// "", "Read Only Flold"
#define TDS_DOORNUM							11722	// "", "Door Number"
#define TDS_PARTITION						11723	// "", "Partition"
#define TDS_LEVEL							11724	// "", "Level"
//#define TDS_MODE							11725	// "", "Mode"
#define TDS_OPENTIME						11726	// "", "Open Time"

#define TDS_UNLOCK_ON_DISARM				11727	// "", "Unlock on disarm
#define TDS_ENABLE							11728	// "", "Enable"
///#define TDS_MCP040_PTNAME					11729	// "", "Name"
#define TDS_ACCOUNT							11730	// "", "Account"
#define TDS_ENTRYDELAY1				11731	// "", "Entry Delay1"
#define TDS_ENTRYDELAY2				11732	// "", "Entry Delay2"
#define TDS_EXITDELAY1				11733	// "", "Exit Delay1"
#define TDS_EXITDELAY2				11734	// "", "Exit Delay2"
#define TDS_SIRENTIME				11735	// "", "Siren Time"
#define TDS_ALARMCOUNT				11736	// "", "Alarm Count"
#define TDS_CHIME					11737	// "", "Chime"

#define TDS_ZONE						11738	// "", "Zone"
//#define TDS_ZONENUM					11739	// "", "Number"
//#define TDS_ZONENAME					11740	// "", "Name"
#define TDS_READER							11741	// "", "Reader"
#define TDS_RESPONSE					11742	// "", "Response (100m)"
#define TDS_DOUBLE							11743	// "", "Double"
#define TDS_PROGRAMMABLE				11744	// "", "Partition"

#define TDS_PGM_OUTPUT					11745	// "", "Programable Outputs"
//#define TDS_MCP040_PGMTYPE					11746	// "", "PGM Outputs"
//#define TDS_MCP040_PGMTIME					11747	// "", "Time"
#define TDS_PARAMETER						11748	// "", "Parmameter"
#define TDS_INVERTED						11749	// "", "Inverted"

#define TDS_PGM_INPUT						11750	// "", "Programable Inputs"
//#define TDS_MCP040_INPUTTYPE					11751	// "", "PGM Inputs"
//#define TDS_MCP040_INPUTTIME					11752	// "", "Time"
#define TDS_OPTION				11753	// "", "OPtion"
//#define TDS_MCP040_INPUTRESV					11754	// "", "Reserved"

#define TDS_MCP040_DOOR						11755	// "", "Lock Setting"
#define TDS_MCP040_DOORNUMBER					11756	// "", "Zone"
#define TDS_MCP040_DOOROPTION				11757	// "", "Forced Enabled"
#define TDS_MCP040_DOOROPEN					11758	// "", "Open to long warning"
//#define TDS_MCP040_DOORRESV2					11759	// "", "Reserved2"

//#define TDS_MCP040_NETINFO					11760	// "", "Net Info"
//#define TDS_MCP040_NETDHCP					11761	// "", "DHCP"
//#define TDS_MCP040_NETSTATIC					11762	// "", "STATIC"
//#define TDS_MCP040_NETCIP					11763	// "", "CIP"
//#define TDS_MCP040_NETSUBNET					11764	// "", "Subnet"
//#define TDS_MCP040_NETGW						11765	// "", "Gateway"
//#define TDS_MCP040_NETSIP					11766	// "", "SIP"
#define TDS_SERVERIP						11760	// "", "Server IP"

#define TDS_ERROR					11767	// "Error", "에러"

#define TDS_OUTPUT					11768	// "Output", "출력"
#define TDS_INPUT					11769	// "Input", "입력"
#define TDS_MCP040_NETSPORT					11770	// "", "SPort"

#define TDS_MCP040_SYSTEM					11771	// "", "System"
#define TDS_MCP040_FORCEARM				11772	// "", "ForceArm"
#define TDS_MCP040_TIMESYNC				11773	// "", "Time Sync"
#define TDS_MCP040_LINETESTTIME			11774	// "", "Line Test Time"
#define TDS_MCP040_RESISTORS			11775	// "", "End of Line Resistors"
#define TDS_MCP040_INSIDEOPENLOG			11776	// "", "Inside Open Log"

#define TDS_MCP040_SIREN					11777	// "Schedules" 
#define TDS_MCP040_ONTIME					11778	// "On time" 
#define TDS_MCP040_READ						11779	// "READ" 
#define TDS_MCP040_SEND						11780	// "SEND" 
// End MCP040 Configuration

#define	TDC_TLOG_CLASS21					11800	// "ACU 알람 이벤트"
#define	TDS_ACU								11810	// "ACU"
#define	TDS_NORMAL							11811	// "Normal"
#define	TDS_QUALIFIER						11812	// "Qualifier" "상세"
#define	TDS_ALARM							11813	// "Alarm" "알람"
#define	TDS_RESTORE							11814	// "Restore" "복구"
#define TDM_ARM								11815	// "Arm" "세트설정"
#define TDM_DISARM							11816	// "Disarm" "세트해제"
#define TDS_DISARM							11817	// "Disarm" "세트해제"
#define TDS_ARM								11818	// "Arm" "세트설정"
#define TDS_TROUBLE							11819	// "Trouble" "고장"
#define TDM_STATUS							11820	// "Status..." "상태..."
#define TDS_SPEED							11821	// "Speed", "속도"
#define TDS_MACADDR							11822	// "MAC Address", "맥주소"
#define TDC_ACU_ALARM_BASE					12000   // ACU 알람 이벤트 시작 주소

#define TDS_ORGANIZATION_SETTING			13100	// 조직도 패턴설정
#define TDS_POSTLIST						13101	// 부서리스트 	
#define TDS_ORGANIZATION_CHART				13102	// 조직도
#define TDS_ORGANIZATION_PATTERN			13103	// 조직도 패턴
#define TDS_ORGANIZATION_CODE				13104	// 조직도 패턴코드
#define TDS_ORGANIZATION_NAME				13105	// 조직도 패턴명
#define TDS_ORGANIZATION_INITIALIZE			13106	// 조직도 설정 초기화
#define TDS_ORGANIZATION_PATTERNLIST		13107	// 조직도 패턴 목록
#define TDS_VOIP_CONFIG						13201	// Voip 구성
#define TDS_VOIP_SERVER_CONFIG				13202	// 서버 설정정보
#define TDS_VOIP_PROXY1						13203	// 프록시1
#define TDS_VOIP_PROXY2						13204	// 프록시2
#define TDS_VOIP_SERVER						13205	// 서버주소
#define TDS_VOIP_ACCOUNTID					13206	// 아이디
#define TDS_VOIP_ACCOUNTPW					13207	// 패스워드
#define TDS_UNIS_ACCESS_CONTROL				13208
#define TDS_ACCESSCTRL_INTRO				13210
#define TDS_TIMEATT_INTRO					13211
#define TDS_MEAL_INTRO						13212
#define TDS_VOIP_PERMISSION					13213	// 제어권한
#define TDS_VOIP_DOOROPEN					13214	// 출입문개방
#define TDS_VOIP_AUTOANSWER					13215	// 자동응답
#define TDS_VOIP_INFORMATION				13216	// Voip 정보
#define	TDS_VOIP_SIPADDR					13217	// SIP주소
#define	TDS_VOIP_SIPADDR1					13218	// SIP주소1
#define	TDS_VOIP_SIPADDR2					13219	// SIP주소2
#define TDS_VOIP_USERID						13220	// SIP 사용자ID
#define TDS_VOIP_RINGCOUNT					13221	// RING 연결수
#define	TDS_MAIN_ADD_USER					13222	// 사원추가
#define TDS_MAIN_HELP						13223	// 도움말
#define TDS_MAIN_LOG_MANAGEMENT				13224	// 로그 관리
#define TDS_MAIN_ADD_VISITOR				13225	// 방문객 추가
#define TDS_MSG_AVAILABLE				13226	// "사용가능합니다"
#define TDS_MSG_NOT_AVAILABLE				13227	// "사용할 수 없습니다"
#define TDS_MSG_SELECT_PATTERNLIST			13228	// "조직도 리스트를 선택해주세요"
#define TDS_MSG_NOTFIND_CODE				13229	// "패턴코드를 찾을 수 없습니다."
#define TDS_MSG_NOT_ORGANIZATION			13230	// "설정된 조직도 정보가 없습니다"
#define TDS_MSG_REGISTER				13231	// "등록되었습니다"
#define TDS_MSG_EXIST					13232	// "이미 존재합니다"
#define TDS_MSG_INPUT_ID				13233	// "ID 를 입력하세요"
#define TDS_MSG_INPUT_PW				13234	// "패스워드를 입력하세요."
#define TDS_MSG_SELECT_SIPSERVER			13235	// "sip 서버를 선택해주세요"
#define TDS_VOIP_USE						13236	// 사용자 Voip 사용여부

#define TDS_NVR_TITEL						13301	// 카메라 라이브영상 "Live"
#define TDS_CCTV_RECFILE					13302	// 녹화파일 "Recording File"
#define TDS_MODEL							13303	// 모델명 "Model"
#define TDS_FIRMWARE						13304   // 펌웨어 "Firmware"
#define TDS_DEVICE							13305	// 장치 "Device"
#define TDS_DETECT_LIST						13307	// 탐색 목록 "Detect List"
#define TDS_CAMERA_INFO						13308	// 카메라 정보 "Device Info"
#define TDS_CODEC_INFO						13309	// 코덱정보 "Codec Info"
#define TDS_SELECT_CHANNEL					13310	// 채널선택 "Select Channel"
#define TDS_RECORDING_INFO					13311	// 녹화설정 "Recording"
#define TDS_CHANNEL_LIVE					13312	// 채널 라이브 "Channel Live"
#define TDS_AUTOMATIC						13313	// 자동 "Automatic"
#define TDS_MANUAL							13314	// 수동 "Manual"
#define TDS_CAMERA_LIST						13315	// 카메라 목록 "Camera List"
#define TDS_FULL							13316	// 전체 "Full"
#define TDS_DETECT							13317	// 탐색 "Detect"
#define TDS_CAMERA_NAME						13318	// 카메라명 "Camera Name"
#define TDS_DEVICE_INFO						13319	// 장치 정보 "Device Info"
#define TDS_RECORD_TYPE						13320	// 장치 정보 "Device Info"
#define TDS_PRE_RECORD						13321	// 이벤트 전 녹화 "Pre-Record"
#define TDS_POST_RECORD						13322	// 이벤트 후 녹화 "Post-Record"
#define TDS_CONNECT_ID						13323	// 접속 ID "Connect ID"
#define TDS_CODEC							13324	// 코덱 "Codec"
#define TDS_RESOLUTION						13325	// 해상도 "Resolution"
#define TDS_LIVE_STREAM_PORT				13326	// 라이브 스트림 포트 "Live stream port"
#define TDS_SEARCH_STREAM_PORT				13327	// 녹화 스트림 포트 "Live stream port"
#define TDS_CREATE_IMAGEDB					13328	// 이미지 데이터베이스 생성 "Create Image DB"
#define TDS_NVR_CONFIG						13329	// NVR 환경설정 "NVR Configration"
#define TDS_CAMERA_ACCOUNT					13330	// 카메라 접속 정보 "Camera Connect Information"
#define TDS_STREAM_PORT						13331	// 스트림 포트 "Stream Port"

#define TDS_IMAGEDB						13332	// 이미지 DB 생성
#define TDS_DRIVENAME						13333	// 드라이브명
#define TDS_TOTAL_SIZE						13334	// 전체 공간
#define TDS_FREE_SIZE						13335	// 여유 공간
#define TDS_STORAGE_SIZE					13336	// 이미지DB 공간
#define TDS_SELECT_DRIVELIST					13337	// 할당할 드라이의 리스트를 선택하세요.
#define TDS_WAIT_FOR_CREATE					13338	// 이미지 DB를 생성중입니다. 잠시만 기다려주세요

#define TDS_DB_FAILED						13339	// 데이터베이스 오류로 요청한 작업이 처리되지 않았습니다.
#define TDS_DUP_CAMERA						13340	// 등록하려는 채널이 %s 카메라로 이미 등록되어 있습니다. 새로운 정보로 덮어 쓰시겠습니까?
#define TDS_DELETE_CAMERA						13341	// %s 에 해당하는 카메라 정보를 삭제 하시겠습니까?
#define TDS_CHANGE_CONFIG						13342	// 설정값을 변경 하시겠습니까?
#define TDS_NOFOUND_CAMERA						13343	// 카메라 정보를 찾을 수 없습니다, 탐색 버튼을 눌러 카메라 정보를 탐색해 보시기 바랍니다.
#define TDS_LOADING							13344	// Laading ...
#define TDS_PLAYING							13345	// Playing ...
#define TDS_PLAYFAIL						13346	// Play failed
#define TDS_MEDIA_ADDR						13347	// 미디어 주소
#define TDS_PLAYBACK					13348	// 전체녹화 재생
#define TDS_STOPPED						13349	// Stopped ...
#define TDS_PAUSED						13350	// Paused
#define TDS_NO_RECORDED_DATA					13351	// 해당날짜에 녹화영상이 없습니다.
#define TDS_ALLOC_SIZE						13352	// 크기를 할당해주세요.
#define TDS_NEW_ALLOC_SIZE					13353	// 이전의 녹화영상이 삭제됩니다. 적용하시겠습니까?
#define TDS_MSG_CREATE_IMAGEDB					13354	// 이미지 DB를 생성해주세요!
#define TDS_RECORDFAIL						13355	// 녹화 실패
#define TDC_ENCRYPTED_PACKET				13356	// 암호화된 패킷 사용
#define TDC_ENCRYPTED_PACKET				13356	// 암호화된 패킷 사용#define 
#define TDS_WARNING_TEMPLATE_FORMAT			13357	// 지문 템풀릿 포맷을 변경할 경우 모든 사용자의 지문 데이터는 삭제 됩니다. 계속 하시겠습니까?
#define	TDS_RESULT_TYPE5					13358	// "1:N 얼굴"-"1:N Face"
#define	TDS_RESULT_TYPE6					13359	// "1:1 얼굴"-"1:1 Face"
#define	TDS_CONTROLLER						13360	// "컨트롤러"-"Controller"
#define TDS_SMTP_SECURITY					13361	// "보안메일 설정"
#define TDS_ACU_PARTITION					13362	// "ACU 파티션" "ACU Partition"
#define TDS_ZONEDOOR_MONITOR				13363	// "존/도어 모니터", "Zone/Door Monitor
#define TDS_LOCKOUT_DURATION				13364	// "락아웃 시간", "Lockout Duration"
#define TDS_SERVER_PASSBACK					13365	// "서버 패스백 사용", "Server Passback"
#define TDS_AUTHENTICATION_MODE				13366	// "인증 모드", "Authentication Mode"
#define TDS_AUTOARM_PARTITIOIN				13367	// "자동 셋트설정 파티션", "Auto Arm Partitioin"
#define TDS_AUTODISARM_PARTITIOIN			13368	// "자동 셋트해제 파티션", "Auto Disarm Partitioin"
#define TDS_APPEND_ALLOC					13369	// "NVR Image 재할당 관련 메시지"
#define TDS_ENCRYPTED_USERINFO				13370	// 암호화된 사용자 정보 사용 "Encrypted user information" 

#define TDS_PROCESSING						13371	// 처리중 "Processing" 
#define TDS_FINGERPRINT_COUNT				13372	// 지문 개수 "Fingerprint Count" 
#define TDS_CARD_COUNT						13373	// 카드 개수 "Card Count" 
#define TDS_FACE_COUNT						13374	// 얼굴 개수 "Face Count" 
#define TDS_FACE_INFO						13375	// 얼굴 정보 "Face Information" 
#define TDS_INPUT_ID_OR_NAME_UNIQUEID		13376	// ID 또는 이름,사원번호를 입력하세요 "Input ID or Name, UniqueID" 
#define	TDM_START							13377	// 시작(&S)-"&Start"
#define	TDS_DURESS_FINGER					13378	// 협박지문-"Duress Finger"
#define	TDS_MSG_DUPLICATE_VISITORUNIQUE		13379	// "이미 등록된 고유번호입니다. 새로운 고유번호를 입력하십시오."-"The unique is already registered. Please input new unique."
#define	TDC_USE_ADMIN_RESTRICT				13380	// "관리자 출입통제 권한 제한함."-"Restrict the use of access control admin."
#define	TDC_SET_ADMIN_RESTRICT				13381	// "관리권한 제한설정"-"Set admin restrict"
#define	TDC_DEFAULT_NOT_ACCESS				13382	// "출입통제 미지정자 출입제한"-"Not assigned access user not allowed to access"
#define	TDM_SET_NECESSITY_FIELD				13383	// "필수 항목 지정"-"Set necessity field"
#define	TDS_SELECT_NECESSARY_INPUT_FIELD	13384	// "원하시는 필수 입력 항목을 선택하십시오."-"Check Required fields."
#define	TDS_INPUT_NECESSITY_FIELD			13385	// "필수 입력 항목을 입력하여 주십시오."-"Please input necessity field."
#define	TDM_SEARCH_USER						13386	// "사용자 조회"-"Search User"
#define	TDC_SEARCH_CARD						13387	// "카드 찾기"-"Search Card"
#define	TDC_SEARCH_FP						13388	// "지문 찾기"-"Search FP"
#define	TDS_NONE_SEARCH_RESULT				13389	// "조회 결과가 없습니다."-"There is no search result."
#define	TDC_BLACKLIST						13390	// "블릭리스트"-"Blacklist"
#define TDS_USER_COPYTO_USB					13391	// "이동식 디스크로 사용자 복사하기"-"User copy to USB"
#define TDM_SAVETO_CSV						13392	// "CSV로 저장(&V)"-"Save to CSV"
#define TDM_COPYTO_USB						13393	// "USB로 저장(&V)"-"Save to USB"
#define TDM_COPY							13394	// "복사(&C)"-"Copy"

#define TDS_UNKNOWN_ERROR					13395	// "알수 없는 에러 입니다."
#define TDS_REGISTERED_DOMAIN				13396	// 이미 등록된 도메인 입니다.
#define TDS_WRONG_MACADDR					13397	// Mac 주소가 잘못 되었습니다.
#define TDS_ERR_DBUPDATE					13398	// 데이터 베이스 업데이트 오류 입니다.
#define TDS_ERR_DBINSERT					13399	// 데이터 베이스 저장 실패 입니다.
#define TDS_ERR_DBREAD						13400	// 데이터 베이스 읽기 실패 입니다.
#define TDS_WRONG_IPADDR					13401	// 잘못된 IP 주소 입니다.
#define TDS_NOREGISTERED_HOST				13402	// 등록된 Host 정보가 없습니다.
#define TDS_WRONG_CONTRACTNO				13403	// 잘못된 계약 번호입니다.
#define TDS_WRONG_DOMAIN					13404	// 잘못된 도메인 입니다.
#define TDS_UPDATE_TERM						13405	// 업데이트 주기
#define TDS_CONTRACTNO						13406	// 계약번호
#define TDS_HOST							13407	// 호스트
#define TDS_DDNS_CONFIGRATION				13408	// DDNS 설정

#define TDC_SELECT_ADMIN_ACCESS				13409	// "해당 관리자가 사용가능한 출입그룹을 선택하십시요."-"Select the access group that admin can use."
#define TDS_COORDINATE						13410	// "인증기록 위성좌표"
#define TDS_ERR_WEBCAM					13411	// "웹캠에 연결할 수 없습니다"
#define TDS_ERR_VIDEOFORMAT				13412	// "capSetVideoFormat 실패. 드라이버를 확인해주세요"
#define TDS_INPUT_CODE4					13413	// "4자리 코드를 입력해주세요"
#define TDS_USED_NEIS					13414	// "Neis 사용여부"
#define TDS_SET_NEIS					13415	// "Neis 설정"
#define TDS_SET_DVR						13416	// "DVR 설정"
#define TDS_DVR_ID						13417	// "DVR ID"
#define TDS_DVR_IP						13418	// "DVR IP"
#define TDS_DVR_PORT					13419	// "DVR Port"
#define TDS_DVR_LOGINID					13420	// "DVR Login ID"
#define TDS_DVR_LOGINPW					13421	// "DVR Login Password"
#define	TDS_DVR_PREV_PLAYTIME			13422	// "DVR Previous Time"

#define	TDS_SET_DATABASE_CONFIG			13431	// "데이타베이스 정보설정" "Set Database Config"
#define	TDC_SELECT_DATABASE				13432	// "데이타베이스 선택" "Select Database"
#define	TDC_ODBC_NAME					13433	// "ODBC 이름" "ODBC Name"
#define	TDC_LOGON_ID					13434	// "접속계정" "Logon ID"
#define	TDC_ENCRYPT_LOGON				13435	// "계정정보 암호화" "Encrypt logon ID & PW"
#define TDS_RESTART_SYSTEM				13436	// "설정된 값을 적용하려면 시스템을 재시작하십시오.", "Please sysetm reboot to reflect the change values."

#define TDS_AUTHTYPE_OR_PASSWORD			13437	// "OR 조건의 패스워드 조합은 2개만 가능합니다"
#define TDS_SELECT_AUTH_METHOD				13438	// "인증방식을 선택해주세요"
#define TDS_SELECT_OR_COMBINATION			13439	// "인증방식 조합을 'OR'로 설정해주세요."
#define TDC_COMBINATION					13440	// "조합"
#define TDC_MOBILEKEY					13441	// "모바일키"
#define TDC_FACE					13442	// "얼굴"
#define TDC_FINGERPRINT					13443	// "지문"
#define TDS_AUTHTYPE_SELECT_THREE			13444	// "인증수단은 최대 3개까지만 선택가능합니다"
#define TDS_MOBILEKEY_SET_MANAGER			13445	// "모바일키 관리자 설정"
#define TDS_RESULT_TYPE_8				13446 	// "1:N 홍채인식"
#define TDS_RESULT_TYPE_9				13447	// "1:1 홍채인식"
#define TDC_COUNTRY_CODE				13448	// "국가 코드"
#define TDC_MOBILE_NUMBER				13449	// "휴대폰 번호"
#define TDC_MOBILEKEY_SERVER_DNS			13450	// "서버 주소"
#define TDC_MOBILEKEY_CLIENT_ID				13451	// "클라이언트 아이디"
#define TDC_MOBILEKEY_SECRET_KEY			13452	// "클라이언트 보안키"
#define TDS_RESULT_LOW_ISSUECOUNT			13453	// "발급차수 낮음"
#define TDS_RESULT_MKEY_EXPIRED				13454	// "모바일키 기간만료"
#define TDS_RESULT_PHONE_MISMATCH			13455	// "전화번호 불일치"
#define TDS_SET_MKEY_ONE_YEAR				13456	// "1년 이하의 기간으로 설정해주세요"
#define TDC_MKEY_SITECODE				13457	// "모바일키 SiteCode"
#define TDS_NOT_USED_MKEY_CARD				13458	// "모바일키와 카드는 같이 사용할 수 없습니다"
#define TDS_NOT_EXIST_MOBILE_KEY			13459	// "발급받은 모바일키가 존재하지 않습니다"
#define TDS_DUPLICATE_MOBILE_PHONE			13460	// "핸드폰 번호가 중복됩니다"
#define TDS_INPUT_EMAIL						13461	// "이메일주소를 입력해주세요"
#define TDS_INPUT_PHONE_NUMBER				13462	// "전화번호를 입력해주세요"
#define TDS_INPUT_COUNTRY_CODE				13463	// "국가코드를 입력해주세요"
#define TDS_INPUT_SITE_CODE					13464	// "사이트코드를 입력해주세요"
#define TDS_INPUT_SECRET_ID					13465	// "서버명을 입력해주세요"
#define TDS_INPUT_SERVER_URL				13466	// "모바일키 서버주소를 입력해주세요"
#define TDC_AUTOMATIC_RENEWAL				13467	// "자동 갱신"
#define TDS_CONNECTION_RETRY				13468	// "연결 재시도"
#define TDS_RENEWAL_LIST					13469	// "자동 갱신 목록"
#define TDS_ISSUE_COUNT						13470	// "발급차수"
#define TDS_MOBILEKEY_DISCARD				13471	// "모바일키를 폐끼하시겠습니까?"
#define TDS_AUTOMATIC_RENEWAL_APPLY			13472	// "자동 갱신 적용"
#define TDS_MANUAL_RENEWAL					13473	// "수동 갱신"
#define TDS_MANUAL_RENEWAL_APPLY			13474	// "수동 갱신 적용"
#define TDS_MKEY_SAVE_KEYNO					13475	// "키번호 저장"
#define TDS_DUPLICATE_PHONE_NUMBER			13476	// "전화번호 중복"
#define TDS_EXPIRATION_DATE_RANGE			13477	// "만료일 범위"
#define TDC_DISCARD							13478	// "폐기"
#define TDS_EXPIRATION_ONE_MONTH			13479	// "만료일이 한달 이내만 설정이 가능합니다"
#define TDS_REMOVE_CARDDATA					13480	// "카드데이터를 삭제해야 등록이 가능합니다"
#define TDS_REMOVE_MOBILEKEY				13481	// "모바일키를 폐기해야 등록이 가능합니다"
#define TDS_MOBILEKEY_BATCH					13482	// "모바일키 일괄적용"
#define TDS_MKEY_UPDATE_1YEAR				13483	// "1년후"
#define TDS_MKEY_LIMIT_1MONTH				13484	// "1달 이내"
#define TDS_MKEY_NOT_ISSUED					13485	// "미발급 사용자"
#define TDS_MKEY_MANAGEMENT					13486	// "모바일키 발급 관리"
#define TDS_MKEY_ISSUE_HISTORY				13487	// "모바일키 발급 이력 조회"
#define TDS_MKEY_ISSUED						13488	// "발급"
#define TDS_MKEY_NOT_RESULT					13489	// "조회결과가 없습니다"
#define TDS_MKEY_MANUAL_SYNC				13490	// "수동 동기화"
#define TDS_ISSUE_HISTORY_SEARCH			13491	// "발급이력 조회"
#endif // _UCMULTILANGDEF_H_ // 추가시 항상 마지막에 추가해 주세요(중간 추가시 문제됨)

