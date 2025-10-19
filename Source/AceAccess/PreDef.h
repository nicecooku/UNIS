///////////////////////////////////////////////////////////////////////////////
// PreDef.h

#ifndef _PREDEF_H_
#define _PREDEF_H_

#include "../../inc/CommonDefine.h"

#include "../../Inc/UCBioAPI.h"
#include "../../Inc/UCBioAPI_Extension.h"
#include "../../Inc/UCBioAPI_Export.h"
#include "../../Inc/UCBioAPI_FastSearch.h"
#include "../../Inc/UCBioAPI_SmartCard.h"

#include <afxwin.h>

#define DEF_PRGM_TITLE			"Remote Manager"
#define DEF_PRGM_COPYRIGHT		"Copyright (C) 2010. 09. 17"


#define VIEW_INITMENU		0	
#define VIEW_MONITOR		1
#define VIEW_CCTVLIVE		2
#define VIEW_TERMINAL		3
#define VIEW_PEOPLE_COUNT	4
#define VIEW_EMPLOYE		5
#define VIEW_VISITOR		6
#define VIEW_BLACKLIST		7
#define VIEW_ACCESS			8
#define VIEW_MAPIMAGE		9
#define VIEW_WORK			10
#define VIEW_MEAL			11
#define VIEW_COUNT			12

#define CTRL_IDX_MONITOR	0
#define CTRL_IDX_LOG		1

// Define User Message
#define	UM_ICON_NOTIFY					(WM_USER+1)
#define	UM_PICTURE_WINDOW_CLOSED		(WM_USER+2)
#define	UM_SAVED_PICTURE_WINDOW_CLOSED	(WM_USER+3)
#define	UM_ALARM_WINDOW_CLOSED			(WM_USER+4)
#define	UM_PEOPLE_WINDOW_CLOSED			(WM_USER+5)
#define	UM_SYNCPDA_CLOSED				(WM_USER+6)

#define	UM_ACUSTATUS_WINDOW_CLOSED		(WM_USER+8)

#define UM_CCTVRECVIEWER_WINDOW_CLOSED	(WM_USER+20)

//DVR
#define WM_DVR_START     WM_USER+105
//~DVR

#define MAX_MONITOR_LIST	5000
#define MAX_SEARCH_LIST		100000

// Define System Color
const COLORREF BACKCOLOR = RGB(255,255,255); //RGB(235,243,247); //RGB(243,251,221); 
const COLORREF BACKBTCOLOR = RGB(243,251,221); 
const COLORREF BUTTONCOLOR = RGB(231,247,187);
const COLORREF BORDER1 = RGB(150,198,23);
const COLORREF BORDER2 = RGB(185,233,61);
//const COLORREF BORDER21 = RGB(51,153,204);		// blue tone
//const COLORREF BORDER22 = RGB(148,200,248); 
const COLORREF BLACK = RGB(1, 1, 1);
const COLORREF DKGRAY = RGB(128, 128, 128);
const COLORREF FRAMETEXT = RGB(0,102,204); //RGB(0, 66, 132);
//const COLORREF FRAMETEXT2 = RGB(16,140,231);
const COLORREF FRAMEBORDER = RGB(51,153,204);
const COLORREF WHITE =   RGB(255,255,255);
const COLORREF LISTLINE = RGB(246,249,255);
const COLORREF LISTHOLSU = RGB(239, 239, 239);

// TOP DIALOG FLAG
#define DLG_SWDOWN		1
#define DLG_SETTERMINAL 2
#define DLG_SETTIME		3
#define DLG_UPLOAD		4
#define DLG_USERDOWN	5
#define DLG_GROUPDWON   6
#define DLG_REGCARD	    7

// CodeName Type 정의
#define CNTYPE_DEFAULT		0
#define CNTYPE_OFFICE		1
#define CNTYPE_POST			2
#define CNTYPE_STAFF		3
#define CNTYPE_SHIFT		4
#define CNTYPE_WORK			5
#define CNTYPE_MONEY		6

// 맵 상태(높을수록 priority 높음)
#define MAP_ICON_NORMAL		0	
#define MAP_ICON_WORN		1
#define MAP_ICON_ERROR		2

// 단말기 모니터링 아이콘 설정
#define LED_MODE_DISCONNECT		0	// 단절
#define LED_MODE_CONNECT		1	// 연결
#define LED_MODE_TLOCK			2	// 잠김
#define LED_MODE_SHUTDOWN		3	// 폐쇄
#define LED_MODE_OPEN			4	// 열림
#define LED_MODE_CLOSE			5	// 닫힘
#define LED_MODE_UNLOCK			6	// 해정
#define LED_MODE_NOTCLOSE		7	// 방치
#define LED_MODE_DOORPICK		8	// 침입
#define LED_MODE_LOCKERROR		9	// 장애
#define LED_MODE_COVER			10	// 분리
#define LED_MODE_CHECK			11	// 신호
#define LED_MODE_FIRE			12	// 화재
#define LED_MODE_PANIC			13	// 패닉
#define LED_MODE_CRISIS			14	// 비상(방범)


// 알람 이벤트 클래스 아이콘 설정
#define ALARM_CLASS_UNKNOWN					0   // 알수 없음
#define ALARM_CLASS_TERMINAL				1   // 단말기 관련
#define ALARM_CLASS_DOOR					2   // 출입문 관련
#define ALARM_CLASS_USER					3   // 출입문 관련
#define ALARM_CLASS_MEDICAL					4	// Fire Alarm
#define ALARM_CLASS_FIRE					5	// Medical Alarm
#define ALARM_CLASS_PANIC					6	// Panic Alarm
#define ALARM_CLASS_BURFLAR					7	// Burglar Alarm
#define ALARM_CLASS_GENERAL					8	// General Alarm
#define ALARM_CLASS_NONBURGLARY				9	// 24H Non-Burglary
#define ALARM_CLASS_FIRE_SUPER				10	// Fire Supervisory
#define ALARM_CLASS_SYSTEM_TROUBLE			11	// System Trouble
#define ALARM_CLASS_SOUNDER_TROUBLE			12	// Sounder/Relay Troubles
#define ALARM_CLASS_PERIPHERAL_TROUBLE		13	// System Peripheral Trouble
#define ALARM_CLASS_COMMUNICAION_TROUBLE	14	// Communication Troubles
#define ALARM_CLASS_PROTECTION_TROUBLE		15	// Protection Loop Trouble
#define ALARM_CLASS_SENSOR_TROUBLE			16	// Sensor Trouble
#define ALARM_CLASS_OPEN_CLOSE				17	// Open/Close
#define ALARM_CLASS_REMOTE_ACCESS			18	// Remote Access
#define ALARM_CLASS_ACCESS_CONTROL			19	// Access Control
#define ALARM_CLASS_SYSTEM_DISABLE			20	// System Disable
#define ALARM_CLASS_SOUNDER_DISABLE			21	// Sounder/Relay Disable
#define ALARM_CLASS_PERIPHERAL_DISABLE		22	// System Peripheral Disable
#define ALARM_CLASS_COMMUNICATION_DISABLE	23	// Communication Disable
#define ALARM_CLASS_BYPASS					24  // Bypass
#define ALARM_CLASS_TEST_MISC				25	// Test/Misc.
#define ALARM_CLASS_EXPANSION				26	// Expansion Alarms


// 단말기Ping 체크주기
#define PING_NETWORK	5000


// Client Status 정의
#define CLIENT_STATUS	1
#define CLIENT_DELETE	2

// Define Trans Timeout(10 Second)
#define TIMER_EVENT		234
#define TRANS_TIMEOUT	10000

//Define Max
#define MAX_GATEIDEDITSIZE	9 
#define MAX_USERIDEDITSIZE	9 

// Define Max Count
#define MAX_GETLOGCOUNT		64
#define MAX_USERUPCOUNT		10
#define MAX_FINGER			10
#define MAX_FIELDS			20

// Define Ibox Sensor Channel
#define MAX_CHANNEL			4


#define SIZE_MINUTIAE			800 // 400 * 2
#define MAX_REGFPNUM			200

// 인증 타입 정의 
#define AUTHTYPE_01_FP					"FP"
#define AUTHTYPE_02_FP_CARD				"FP-Card"
#define AUTHTYPE_03_PW					"PW"
#define AUTHTYPE_04_CD					"Card"
#define AUTHTYPE_05_CD_OR_FP			"Card or FP"
#define AUTHTYPE_06_CD_AND_FP			"Card & FP"
#define AUTHTYPE_07_CD_OR_PW			"Card or PW"
#define AUTHTYPE_08_CD_AND_PW			"Card & PW"
#define AUTHTYPE_09_ID_OR_CD_AND_FP		"(ID or Card) & FP"
#define AUTHTYPE_10_ID_OR_CD_AND_PW		"(ID or Card) & PW"
#define AUTHTYPE_11_FP_AND_PW			"FP & PW"
#define AUTHTYPE_12_FP_OR_PW			"FP or PW"
#define AUTHTYPE_13_CD_AND_PW_AND_FP	"Card & PW & FP"

// New 인증 타입 정의(AC7000)
#define AUTHTYPE_14_FA					"FA"
#define AUTHTYPE_15_FA_OR_PW			"FA or PW"
#define AUTHTYPE_16_CD_OR_FA			"Card or FA"
#define AUTHTYPE_17_FP_OR_FA			"FP or FA"
#define AUTHTYPE_18_CD_OR_FP_OR_FA		"Card or FP or FA"
#define AUTHTYPE_19_CD_AND_FA			"Card & FA"
#define AUTHTYPE_20_ID_FA_OR_CD_FA		"(ID or Card) and FA"
#define AUTHTYPE_21_FP_AND_FA			"FP & FA"
#define AUTHTYPE_22_FA_AND_PW			"FA & PW"
#define AUTHTYPE_23_CD_AND_FP_AND_FA	"Card & FP & FA"
#define AUTHTYPE_24_CD_AND_FA_AND_PW	"Card & FA & PW"
#define AUTHTYPE_25_FP_AND_FA_AND_PW	"FP & FA & PW"
#define AUTHTYPE_26_CD_AND_FP_AND_FA_AND_PW	"Card & FP & FA & PW"

// 인증레벨 정의
#define DEF_MARK_LEVEL0		"0:Default"
#define DEF_MARK_LEVEL1		"1:Lowest"
#define DEF_MARK_LEVEL2		"2:Lower"
#define DEF_MARK_LEVEL3		"3:Low"
#define DEF_MARK_LEVEL4		"4:Below Normal"
#define DEF_MARK_LEVEL5		"5:Normal"
#define DEF_MARK_LEVEL6		"6:Above Normal"
#define DEF_MARK_LEVEL7		"7:High"
#define DEF_MARK_LEVEL8		"8:Higher"
#define DEF_MARK_LEVEL9		"9:Highest"

// Define User(0:사원, 1:방문객)
#define USER_EMPLOYE		0
#define USER_VISITOR		1

#define POS_START       0     
#define POS_COMMAND     1
#define POS_CID         2
#define POS_TID         4
#define POS_PARAM1      8
#define POS_PARAM2      12
#define POS_PARAM3      16
#define POS_ERRORCODE   24
#define POS_EXTRADATA   28

#define LEN_HEADER	    32
#define LEN_START       1
#define LEN_COMMAND     1
#define LEN_CID         2
#define LEN_TID		    4
#define LEN_PARAM1      4
#define LEN_PARAM2      4
#define LEN_PARAM3      8
#define LEN_ERRORCODE   4
#define LEN_EXTRADATA   4

struct LogonInfo
{
	long	uid;		// 로그온 관리자 ID(실제 User ID, 0:마스타관리자)
	CString	sName;		// 로그온 관리자 이름
	CString	cOffice;	// 로그온 관리자 소속 사업장 Code
	CString	cPost;		// 로그온 관리자 소속 부서 Code
	CString sLastLogonTime;	// 마지막 로그온 일시
	BOOL	bChangePasswd;  // 로그온시 패스워드 변경
	AUTHORITYITEM auth;	// 로그온 관리자의 관리권한 정보
	BYTE	masterType;	// 마스타 관리자 구분(0:일반 마스타, 1:Global Master, ... 기타)
};

struct stCodeName
{
	char	code[MAX_CODE_SIZE+1];
	char	name[SIZE_NAME+1];
	void	*pInfo;	// 추가 정보(없으면 NULL)
};

struct FpCard_Header
{
	long	UserID;
	long	TemplateSize;
	char	Password[8];
	char	AccessGroup[4];
	BYTE	TemplateCount;
	BYTE	AuthType;
	BYTE	dummy[1];
	BYTE	OptDateLimit[1];
	BYTE	StartDate[4];
	BYTE	EndDate[4];
};

struct ExternalControlInfo
{
	BOOL	isUsed;			// 외부 컨트롤 사용 유무
	BYTE	controlType;	// 컨트롤 타입 (0: NONE, 1: Paxton, 2,,,,)
	CString remoteHost;		// 원격 호스트
	long	remotePort;		// 원격 포트
	CString userName;		// 사용자 이름
	CString userPassword;	// 사용자 비밀번호

	BOOL	isBatch;		// 자동 동기화 사용 유무
	BYTE	batchType;		// 동기화 타입 (0: Continue, 1: 하루에 한번 지정된 시간에 동기화 처리)
	long	batchTime;		// 일괄 처리 시간
};


#pragma warning (disable: 4786)
#include <map>
//using namespace std;

typedef struct peoplecount_config
{
	char		CompanyName[251];
	BYTE		CompanyLogo[1024*500];
	long		CompanyLogoLen;
	long		InOutColors[2];	// IN / OUT
	long		ZoneColors[2];	// Zone1 / Zone2
	long		BarColor;
	long		DataProcess;
	long		AutoBatch;	// 자동처리 사용 여부
	long		BatchTime;	// 예약 시각
	long		ProcessDay;	// 전 데이터 처리 일수
	BYTE		ProcessTotalSum; // 전체 카운트 합을 보여 줄껀지 여부		
} PEOPLECOUNT_CONFIG;

// Define System Config
struct System_Config
{
	// 운영방식(락에 의함)
	bool	bUnisWork;			// 근태기능 유무
	bool	bUnisMeal;			// 식수기능 유무

	//DVR
	long	nUnisMaxDVR;			// DVR 기능 유무
	//~DVR

	NVR_LICENSE_INFO    NvrLicense;			// NVR 라이센스 정보
	// 로컬 옵션
	char	udbServerIP[20];	// UDB_Server IP Address
	long	udbServerPort;		// UDB_Server Socket Port
	char	unisServerIP[20];	// UNIS_Server IP Address
	long    unisServerPort;		// UNIS_Server Socket Port
	long	traylogon;			// trayIcon 열때 로그온 실행 여부(0:없음, 1:재확인)
	long	doorRemoteCtrl;		// 출입문 원격제어(0:모든 기능 허용, 1:모든 기능 막음, 2:출입문 개방만 허용)
	BOOL	mapDrawingList;		// 도면 리스트 보기
	BOOL	monitorClient;		// 클라이언트 접속 모니터링 여부
	BOOL	monitorTerminal;	// 단말기 접속 모니터링 여부
	long	monitorWidth;		// 보조 모니터링 리스트 Width
	char	printFontName[32];	// Print Font Face Name
	long	printFontSize;		// Print Font Size
	BYTE	printFontChar;		// Print Font CharSet
	long	maxSearchNum;		// Max Search Num
	long	maxListNum;			// Max List Num
	long	maxpopup;
	long	closetime;
	long	popupsize;
	long	LangID;				// Windows OS 언어 정보
	long    CaptureQulity;		// 지문 센서 Capture Qulity 0:기본값(50) 사용, 1~100의 값

	// Alarm 관련 정보
	BYTE	almSoundType;				// 0:없음, 1:부저음, 2:사운드
	char	almSoundFile[MAX_PATH+1];	// 사운드 파일 Full Path
	long	almPopupMax;
	long	almPopupSize;
	long	almPopupTime;
	BYTE	almDisconnect;		// 단말기 단절 알람
	BYTE	almMatchFail;		// 인증 실패시 알람
	BYTE	almCoverOpen;		// 커버 열림
	BYTE	almDoorPick;		// 강제 문열림
	BYTE	almNotClose;		// 문열림 방치
	BYTE	almLockError;		// 락 고장
	BYTE	almBlacklist;		// 블랙리스트 인증시도 알람
	BYTE    almTailGate;		// 출입인원 초과
	BYTE	almCounterError;	// 피플카운트 센서 이상
	
	// 긴급 상황 정보
	long	fireRange;
	long	fireOpen;
	long	fireAlarm;
	long	fireFinish;
	long	panicRange;
	long	panicOpen;
	long	panicAlarm;
	long	panicFinish;
	long    panicDuress;
	long	crisisRange;
	long	crisisOpen;
	long	crisisAlarm;
	long	crisisFinish;

	
	std::map<int, int>	mapTerminal; // 팝업 설정 적용을 받는 단말기 리스트

	BOOL FindItem(int TerminalID)
	{
		for(int i = 0; i < mapTerminal.size(); i ++)
		{
			if(TerminalID == mapTerminal[i])
				return TRUE;
		}
		return FALSE;
	}
	//CPtrList	listCSVFormat;
	long	arrayCSVFormat[MAX_FIELDS];
	long	arraryIndex;

	// 서버 옵션 Config
#ifdef _CRYPTO
	char	masterpwd[129+1];		// Master Password 
#else
	char	masterpwd[31];		// Master Password
#endif
	long	uniquetype;			// 고유번호 생성방식(0:별도, 1:UID 동일하게 사용)
	long	autodown;			// 자동다운로드 방식(0:수동, 1:자동)
	BYTE	downtime[2];		// Download Time([0]:Hour, [1]:Min)
	long	autoup;				// 인증결과 자동 업로드 방식(0:수동, 1:자동)
	long	regSameFp;			// 유사지문 등록 허용함(0:허용안함, 1:허용함)
	long	levelSameFp;		// 유사지문 체크 인증레벨(1..9)
	long	regFpNum;			// 지문등록 최대 개수(1..10  *기본 3)
	long	tidCipher;			// 단말기 ID 자릿수
	long	uidCipher;			// 사용자 ID 자릿수
	long	uniqueCipher;		// 고유번호 자릿수
	long    tSockPort;          // Terminal socket port
	long	polltime;			// 단말기 폴링 타임
	long	minVid;				// Min Visitor ID
	long	maxVid;				// Max Visitor ID
	long	useVid;				// Vid 범위 사용 유무
	long	savemode;			// 로그 저장 방식(0:모든로그 저장, 1:인증성공만 저장)
	long	doorevent;			// 정상 출입문 이벤트(열림/닫힘) 처리(0:저장안함, 1:저장함)
	long	transPicture;		// 외부 전송시 사진 정보 보냄(0:안보냄, 1:보냄)
	char    picturepath[MAX_PATH+1];
	char    picturepath2[MAX_PATH+1];
	long	IsUserOverwrite;	// 단말기 사용자 업로드 시 덮어쓰기
	long	TemplateFormat;
	long	FingerFormat;
	long	IsAuthorizedFingerSave;
	long	IsUnAuthorizedFingerSave;
	char	FingerPath[MAX_PATH+1];
	long	blacklist;			// 블랙리스트 관리유무(0:관리안함, 1:관리함)
	long	accesslogdays;		// 인증 로그 보관 일수(0..5000)
	long	eventlogdays;		// 이벤트 로그 보관 일수(0..5000)
	long	cmddowndays;		// 단말기 명령 보관 일수(0..5000)
	long	authdata;			// 자료 입출력시 인증매체 포함유무(0:미포함, 1:포함)
	long	fillFingerEmploye;	// 사원용 최대 지문 등록갯수 입력채움(*0:아님, 1:채움)
	long	downFpNum;			// 단말기로 다운로드하는 지문 최대 개수(기본 10개)
	char	fingerOrder[11];	// 다말기로 다운로드 되는 지문 순위
	long	blockingTime;		// 이중인증 방지시간(초단위)
	long	encryptedPacket;	// 암호화된 패킷 사용(0:사용안함, 1:사용함)
	long	adminRestrict;		// 관리자 출입통제 권한제한 사용 유무(0:제한없음, 1:제한있음)
	long	defNotAccess;		// 출입그룹미지정자(NONE_DEFINED) 사용자는 출입불가(기존 : 미지정자 출입허용)
	
	//요일 변수
	CString	yoil[7];
	// 근태 관련 Config
	long	moneyDigit;				// 금액 표시 소숫점 자리수
	long	timeShape;				// 시간 표시 형태(0:시분형태, 1:숫자형태)
	long	minuteDigit;			// 시간 숫자 표시 분자리수(1~4) * 0:시간표시 시분형태
	long	sumPeriodType;			// 집계 단위(0:월단위, 1:1주단위, 2:2주단위)
	long	sumStartDay;			// 집계 시작일(월단위:일자, 주단위:요일-1:일요일, 7:토요일)
	long	autoExecTime;			// 자동근태 처리시각(-1:없음, 0~4320:처리함 ==> +:금일 어제 근태 처리함. -:금일 내일 근태 처리함(??))
	char	wLastResultDate[10];	// 마지막 근태 처리일(YYYYMMDD)
	char	wLastSumDate[10];		// 마지막 집계 처리일(YYYYMMDD)
	long	wLastSumWeek;			// 마지막 집계 처리주(주단위 집계에서만 유효)
	//근태 Neis 연동설정
	long    nNeisUsed;				// Neis  사용여부
	char	NeisSavePath[100];		// Neis 파일 저장 경로
	// 근태 시도행정 연동 설정
	long	nSidoUsed;				// 시도 행정 사용 여부
	char	SidoSavePath[100];		// 시도행정 저장 경로


	// 내부 변수
	CView	*pTopView;
	CDialog	*pTopDlg;
	short	cid;			// Client ID
	long	idxProcess;		// Client ID별 작업 index
	LogonInfo	logon;		// 로그온 관리자 정보
	long	EnrollUserID;
	// 지문데이타 리스트임(유사지문 체크)
	//CPtrList	listFinger;
	// Code Name List
	CPtrList	listAccess; // 생성시에 Restrict 적용시킴(by kks)
	CPtrList	listOffice;
	CPtrList	listPost;
	CPtrList	listStaff;
	CPtrList	listHoliday;
	CPtrList	listAuthority;
	CPtrList	listShift;
	CPtrList	listWork;
	CPtrList	listMeal;
	CPtrList	listMoney;
	CPtrList	listPassback;
	CPtrList	listBrand;
	
	// SDK 변수
	UCBioAPI_HANDLE		hUCBioAPI;		
	UCBioAPI_DEVICE_ID	nDeviceID;
	UCBioAPI_VERSION	verSDK;
	bool	initFastSearch;

	// People Count
	PEOPLECOUNT_CONFIG PeopleCount;

	// Card Serial Format
	int		TotalSerialBytes;
	BYTE	SerialByteIndex[8];

	// 스구메일 웹 설정값
	char	strDomain[251];
	char	strAcademy[128];
	char	strGroupId[128];
	char	strOpeCode[128];
	char	strOpePwd[128];
	long	nSynchFlag;
	char	strSynchTime[7];
	long	nDisplayPoint;

	// 키즈나 웹 설정값
//	char	strDomain[251]; 중복
	char	strCompanyName[251];
	char	strCompanyId[51];
	char	strOfficeId[51];
	char	strManagerId[51];		// 관리자 ID
	char	strManagerPwd[51];		// 관리자 PWD
	char	strTransId[51];		// 타각전송 ID
	char	strTransPwd[51];		// 타각전송 PWD

	// 외부 컨트롤 연동
	ExternalControlInfo exControl;
	
	// NVR

	long	NvrLivePort;
	long	NvrSearchPort;

	long	encryptedUserinfo;	// 암호화된 사용자 정보 사용(0:사용안함, 1:사용함)
};

// identify 관련
struct DBINFO
{
	BYTE *  pUid;    
	BYTE *  pFpData; 
	long    fnum;
	long    result;
};

struct User_Flag
{
	BYTE	finger		:1;
	BYTE	fpcard		:1;
	BYTE	password	:1;
	BYTE	card		:1;
	BYTE    cardid      :1;
	BYTE    operation   :1;
	BYTE	identify	:1;
	BYTE	admin		:1;
};

struct Time_Info
{
	WORD	year;
	BYTE	mon;
	BYTE	day;
	BYTE	hour;
	BYTE	min;
	BYTE	sec;
	BYTE	dummy;
};

struct Access_Date
{
	WORD	s_year;
	BYTE	s_mon;
	BYTE	s_day;
	WORD	e_year;
	BYTE	e_mon;
	BYTE	e_day;
};

struct Access_Time
{
	BYTE	s_hour;
	BYTE	s_min;
	BYTE	e_hour;
	BYTE	e_min;
};

struct Log_Data
{
	long		uid;
	Time_Info	ti;
	BYTE		mode;
	BYTE		type;
	BYTE		result;
	BYTE		reserved;
};

struct Schedule_Config
{
	WORD tyear1;
	BYTE tmonth1;
	BYTE tday1;
	WORD tyear2;
	BYTE tmonth2;
	BYTE tday2;
	BYTE thour1;
	BYTE tmin1;
	BYTE thour2;
	BYTE tmin2;

	WORD dyear1;
	BYTE dmonth1;
	BYTE dday1;
	WORD dyear2;
	BYTE dmonth2;
	BYTE dday2;
	BYTE dhour1;
	BYTE dmin1;
	BYTE dhour2;
	BYTE dmin2;

};

struct Schedule_Config_Ex
{
	BYTE bSchedule[300];
	BYTE bHoliday[300];
};

struct Terminal_Config_Flag
{
	BYTE	reserved	:1;
	BYTE	sc			:1;
	BYTE	use_voice	:1;
	BYTE    autoenter   :1;
	BYTE	id_length	:1;
	BYTE	mic_level	:1;
	BYTE	sl			:1;
	BYTE	quality		:1;
};

struct Terminal_Config
{
	short	bright;     // 0 - 320
	short	contrast;	// 0 - 360
	short	gain;		// 1 - 4
	Security_Level sl;  
	BYTE	mic_level;	// 0 - 7
	BYTE	id_length;	// 4 - 8
	BYTE	autoenter;	// 0/1
	BYTE	use_voice;	// 0/1
	BYTE	reserved;
//	Schedule_Config sc;
};

struct Network_Info
{
	BYTE    type;
	BYTE	ip[4];
	BYTE	subnet[4];
	BYTE	gateway[4];
};

struct Server_Info
{
	BYTE	ip[4];
	short	port;
};

struct Terminal_Config_Flag_Ex
{
	BYTE	reserved3	:1;
	BYTE	reserved2	:1;
	BYTE	name		:1;
	BYTE    server		:1;
	BYTE	network		:1;
	BYTE	reserved1	:1;
	BYTE	work		:1;
	BYTE	connect		:1;
};

struct Terminal_Config_Ex
{
	BYTE	connect;
	BYTE	work;
	BYTE	reserved1;	
	Network_Info ni;  
	Server_Info	si;	
	char	reserved2[2];
	char	name[32];
};

struct Terminal_Config_Flag_Ex1
{
	BYTE	textprint	:1;
	BYTE	limitedlevel	:1;
	BYTE	idkey		:1;
	BYTE    server		:1;
	BYTE	network		:1;
	BYTE	passback	:1;
	BYTE	work		:1;
	BYTE	connect		:1;
};

struct Terminal_Config_Flag_Ex2
{
	BYTE	reserved8	:1;
	BYTE	reserved7	:1;
	BYTE	reserved6	:1;
	BYTE    reserved5	:1;
	BYTE	reserved4	:1;
	BYTE	reserved3	:1;
	BYTE	reserved2	:1;
	BYTE	reserved1	:1;
};

struct Terminal_Config_Ex1
{
	BYTE	connect;
	BYTE	work;
	BYTE	passback;	
	Network_Info ni;  
	Server_Info	si;	
	BYTE	userkey;
	char	limitedlevel;
	char	name[32];
};

struct Terminal_Config_Ex2
{
	BYTE	reserved[64];
};

struct Meal_Time
{
	BYTE	sHour;
	BYTE	sMinute;
	BYTE	eHour;
	BYTE	eMinute;
};

struct Terminal_Meal_Config
{
	Meal_Time	breakfast;
	Meal_Time	lunch;
	Meal_Time	dinner;
	Meal_Time	latesnack;
	Meal_Time	snack;
	WORD		month_limit;
	BYTE		day_limit;
	BYTE		reserved;
	char		meal_name[32];

};

typedef struct datacardlayout
{
        BYTE    SectorNumber;   // 읽을 data 위치의 Sector 번호(0~255)
        BYTE    KeyType;        // 사용되는 키타입 (Key A:0x60, Key B:0x61)
        BYTE    KeyData[6];     // 지정된 Key 값
		BYTE    BlockNumber;	// *Sector 내의 Block 위치(0..3)
        BYTE    Start;          // *Block Data(16BYTE) 중 Data의 시작 위치
        BYTE    Length;         // *Data의 길이
		BYTE	AIDCode[2];		// AID Code
		BYTE	Dummy[3];
} DATACARDLAYOUT;				// 11 Byte


typedef struct fpcardlayout
{
        BYTE    SectorNumber;     // 사용할 Sector 번호(0~255)
        BYTE    KeyType;          // 사용되는 키타입 (Key A:0x60, Key B:0x61)
        BYTE    KeyData[6];       // 지정된 Key 값
} FPCARDLAYOUT;           // 8 Byte


typedef struct terminal_info
{
	long	TerminalID;
	long	PassBackLevel;
	char	AreaIn[SIZE_CODE4+1];
	char	AreaOut[SIZE_CODE4+1];
	long    Type;
	BYTE    Reserved[32];
} TERMINAL_INFO;


struct	stWiegandParity
{
	BYTE	type; // 0:Unused, 1:Odd Parity, 2:Even Parity
	BYTE	position;
	BYTE	reserved[2];
	BYTE	bitMask[16];
};

struct	stWiegandCardInfo
{
	BYTE	type; // 0:Unused, 1:Binary, 2:Decimal String, 3:Hexa String
	BYTE	digit;
	BYTE	endian; // 0:MSBit:MSByte, 1:LSBit:MSByte, 2:MSBit:LSByte, 3:LSBit:LSByte
	BYTE	reserved0;
	BYTE	bitMask[16];
};

struct	stWiegandIn
{
	BYTE	bitLen;
	BYTE	portState;
	BYTE	parityBitCnt;
	BYTE	reserved0;
	DWORD	tpi;
	DWORD	tpw;
	stWiegandCardInfo	ci[5];
	stWiegandParity		pi[10];
};

struct	stWiegandOut
{
	BYTE	bitLen;
	BYTE	portState;
	BYTE	parityBitCnt;
	BYTE	sendFail;
	BYTE	byPass;
	BYTE	reserved0;
	BYTE	reserved1;
	BYTE	reserved2;
	DWORD	tpi;
	DWORD	tpw;
	DWORD	siteCode;
	DWORD	failID;
	BYTE	maskValue0[16];
	BYTE	maskValue1[16];
	BYTE	maskSiteCode[16];
	BYTE	maskUserID[16];
	stWiegandParity		pi[10];
};


struct stHolidayInfo // 최대 32개
{
	long	holiCount;	// 갯수
	char	holiday[4*MAX_HOLIDAYS]; // MMDD(최대 32개 ==> 4*32)
};

struct stTimeEvent
{
	BYTE	type;
	long	time;
};

struct stMoneyInfo
{
	long	payunit;
	double	wt1;
	double	wt2;
	double	wt3;
	double	wt4;
	double	wt5;
	double	wt6;
};

struct	stShiftDetail
{
	long	Work;
	long	Type;
	long	Time1;
	long	Time2;
	long	Range;
	long	AutoOut;
	long	Unit;
	long	Min;
	long	Max;
	long	Rate;
};

struct stShiftData
{
	long	InOutMode;	// 출퇴근 모드(0:구분없음, 1:구분함)
	long	RangeTime1;	// 근태처리 시작시각
	long	RangeTime2; // 근태처리 종료시각
	long	IgnoreAbsent;	// 결근시 무시함(휴일시 적용)
	long	MultiRange;	// 다중 출퇴근 처리 구간 사용유무(0:미사용, 1:사용)
	long	LateTime;
	long	LackTime;
	long	AutoInTime;
	long	AutoOutTime;
	long	Range1tm1, Range1tm2;
	long	Range2tm1, Range2tm2;
	long	Range3tm1, Range3tm2;
	long	Range4tm1, Range4tm2;
	long	ExceptExit;
	long	ExceptRtnMode;
	long	ExceptOut;
	long	ExceptInMode;
	long	Except1tm1, Except1tm2;
	long	Except2tm1, Except2tm2;
	long	Except3tm1, Except3tm2;
	long	Except4tm1, Except4tm2;
	long	Except5tm1, Except5tm2;
	stShiftDetail	SF1;
	stShiftDetail	SF2;
	stShiftDetail	SF3;
	stShiftDetail	SF4;
	stShiftDetail	SF5;
};

struct stWorkTimeDetail
{
	long	Unit;
	long	AddTime;
	long	AddCondi;
	long	DelTime;
	long	DelCondi;
	long	Min;
	long	Max;
	long	Rate;
};

struct stSumTimeDetail
{
	long	AddTime;
	long	AddCondi;
	long	DelTime;
	long	DelCondi;
	long	Min;
	long	Max;
	long	Trans;
};

struct stWorkData
{
	char	BasicDay[9];
	long	SpinCount;
	char	ShiftCode[61];
	char	HoliCode[5];
	char	HoliShift[3];
	stWorkTimeDetail	WT1;
	stWorkTimeDetail	WT2;
	stWorkTimeDetail	WT3;
	stWorkTimeDetail	WT4;
	stWorkTimeDetail	WT5;
	stWorkTimeDetail	WT6;
	stSumTimeDetail		ST1;
	stSumTimeDetail		ST2;
	stSumTimeDetail		ST3;
	stSumTimeDetail		ST4;
	stSumTimeDetail		ST5;
	stSumTimeDetail		ST6;
};

struct stSpecialShift
{
	long	uid;
	char	workdate[10]; // YYYYMMDD
	char	shiftcode[5]; // use 2
};

struct stEmployeInfo
{
	long	uid;
	char	name[SIZE_NAME+1];
	char	unique[SIZE_UNIQUEID+1];
	char	dInclude[SIZE_DATEONLY+1]; // 입사일
	char	dRetired[SIZE_DATEONLY+1]; // 퇴사일
	char	cOffice[SIZE_OFFICE_CODE+1];
	char	nOffice[SIZE_NAME+1];
	char	cPost[SIZE_POST_CODE+1];
	char	nPost[SIZE_NAME+1];
	char	cStaff[SIZE_STAFF_CODE+1];
	char	nStaff[SIZE_NAME+1];
	char	cWork[SIZE_CODE4+1];
	char	nWork[SIZE_NAME+1];
	char	cMoney[SIZE_CODE4+1];
};

struct stExceptRecord
{
	long	uid;
	char	name[SIZE_NAME+1];
	char	unique[SIZE_UNIQUEID+1];
	char	dInclude[SIZE_DATEONLY+1]; // 입사일
	char	dRetired[SIZE_DATEONLY+1]; // 퇴사일
	char	cOffice[SIZE_OFFICE_CODE+1];
	char	nOffice[SIZE_NAME+1];
	char	cPost[SIZE_POST_CODE+1];
	char	nPost[SIZE_NAME+1];
	char	cStaff[SIZE_STAFF_CODE+1];
	char	nStaff[SIZE_NAME+1];
	char	workDate[SIZE_DATEONLY+1];
	char	cShift[SIZE_CODE2+1];
	char	nShift[SIZE_NAME+1];
	long	excepttype;
	long	excepttm1, excepttm2, excepttime;
};

struct stWorkResult
{
	long	uid;
	char	name[SIZE_NAME+1];
	char	unique[SIZE_UNIQUEID+1];
	char	dInclude[SIZE_DATEONLY+1]; // 입사일
	char	dRetired[SIZE_DATEONLY+1]; // 퇴사일
	char	cOffice[SIZE_OFFICE_CODE+1];
	char	nOffice[SIZE_NAME+1];
	char	cPost[SIZE_POST_CODE+1];
	char	nPost[SIZE_NAME+1];
	char	cStaff[SIZE_STAFF_CODE+1];
	char	nStaff[SIZE_NAME+1];
	char	workDate[SIZE_DATEONLY+1];
	char	cShift[SIZE_CODE2+1];
	char	nShift[SIZE_NAME+1];
	long	complete; // 근태처리 완성여부(0:완성, 1:미완성)
	long	workState;	// 근태 결과 상태(0:무시, 1:출근, 2:결근)
	long	multiRange; // 다중 출퇴근 구간 적용(0:단일 출퇴근 적용, 1:다중 출퇴근 적용)
	long	intime, outtime; // 둘다 -1: 결근, 하나만 -1:미완성, 둘다 -1 아니면 정상 처리(단 동일한 값은 미완성으로 봄)
	long	latetime, lacktime;
	long	wt1in, wt1out, wt1late, wt1lack, wt1time;
	long	wt2in, wt2out, wt2late, wt2lack, wt2time;
	long	wt3in, wt3out, wt3late, wt3lack, wt3time;
	long	wt4in, wt4out, wt4late, wt4lack, wt4time;
	long	wt5in, wt5out, wt5late, wt5lack, wt5time;
	long	wt6in, wt6out, wt6late, wt6lack, wt6time;
	double	paymoney;
	long	fmodify;
	char	remark[251];
};

struct stWorkSummary
{
	long	uid;
	char	name[SIZE_NAME+1];
	char	unique[SIZE_UNIQUEID+1];
	char	cOffice[SIZE_OFFICE_CODE+1];
	char	nOffice[SIZE_NAME+1];
	char	cPost[SIZE_POST_CODE+1];
	char	nPost[SIZE_NAME+1];
	char	cStaff[SIZE_STAFF_CODE+1];
	char	nStaff[SIZE_NAME+1];
	char	cWork[SIZE_CODE4+1];
	char	nWork[SIZE_NAME+1];
	char	sumDate[SIZE_DATEONLY+1];
	char	period1[SIZE_DATEONLY+1], period2[SIZE_DATEONLY+1];
	long	latetime, lacktime;
	long	st1late, st1lack, st1time;
	long	st2late, st2lack, st2time;
	long	st3late, st3lack, st3time;
	long	st4late, st4lack, st4time;
	long	st5late, st5lack, st5time;
	long	st6late, st6lack, st6time;
	double	paymoney;
	long	fmodify;
	char	remark[251];
};

struct stDefContent // 기본 정의 항목(초기화시 사용)
{
	CString	strTitle; // 항목 명칭
	BYTE	nColSize;  // 기본 칼럼 사이즈
	BYTE	nDefIndex; // 기본 위치
	BYTE	fOutput;   // 출력사용 flag(0:미사용, 1:사용)
};

struct stUseContent // 사용자 정의 항목(없을경우 기본정의 사용)
{
	BYTE	nDefIndex; // 기본 정의의 위치
	BYTE	fOutput;   // 출력사용 flag(0:미사용, 1:사용)
};


typedef struct usb_log_info {
	PK_LOG_DATA_30 LogData;
	long PictureDataLength;
	BYTE PictureData[1024*8];
} USB_LOG_INFO;

struct stPasswordConfig {
	long nLengthMin;		// 비밀번호 최소 길이
	long nLengthMax;		// 비밀번호 최대 길이

	long nDayLimit;			// 비밀번호 사용 가능 일 수 (0 이면 제한 없음)
	char szNotAllowOldPW[2];	// 과거 비밀번호 사용불가 'Y', 'N'
	long nWrongLimit;			// 비밀번호 인증 실패 횟수
	char szNotAllowDupChar[2];	// 연속문자 사용불가 
	char szFirstChgPW[2];		// 최초 로그온할 때 비밀번호 변경
	char szUpperLowerSame[2];	// 대소문자 구분안함
	char szNotAllowSameID[2];	// ID와 동일 비밀번호 불가
	char szCreateOpt[2];		//비밀번호 생성 제한 조건 사용
	char szOptUpper[2];			// 대문자 사용
	char szOptLower[2];			// 소문자 사용
	char szOptNumber[2];		// 숫자 사용
	char szOptSymbol[2];		// 특수문자 사용
	long nInitValue;			// 비밀번호 초기화 (0:지정값, 1:사원번호)
	char szInitPwd[SIZE_REMOTEPWD+1];			// 비밀번호 초기화시 설정할 비밀번호

};

typedef struct ibox_movie_info
{
	TIME_INFO	TimeInfo;
	long		TerminalID;
	long		UserID;
	long		ChannelID;
	BYTE		Reserved[24];

} IBOX_MOVIE_INFO;

typedef struct ibox_movie_progress
{
	int TotalBlock;
	int CurrentBlock;
	char szPath[MAX_PATH+1];
} IBOX_MOVIE_PROGRESS;


typedef union _tag_IP_ADRESS {
	int			ul;
	BYTE			uc[4];
} IP_ADDRESS;

struct netInfo {
	int nettype;
	IP_ADDRESS addr_cip;
	IP_ADDRESS addr_gw;
	IP_ADDRESS addr_subnet;
	IP_ADDRESS addr_sip;
	IP_ADDRESS dhcp_addr_cip;
	IP_ADDRESS dhcp_addr_gw;
	IP_ADDRESS dhcp_addr_subnet;
	int sport;
};
// uc[0] = 192, uc[1]=168,uc[2]=0,uc[3]=1

struct udp_setconfig {
	BYTE  lock_flag;	// 0=UDP¸1=UDP
	BYTE  reserved[3];
	BYTE  sitekey[24];
	BYTE  password[16];
}; 

#include "../Common/Nvr/UnionDefs.h"
typedef struct pk_nvr_codec
{
	OnvifParamProfile onvif;
	char media_addr[128]; // video stream address (media address for rtp/rtsp)
}PK_NVR_CODEC;

struct stDVRConfig
{
	char ip[100];
	int  port;
	char id[50];
	char pwd[50];
	int  channel[2];          	
	
	TIME_INFO ti;
};

#define MAX_FIELD_COUNT		100 // 입력항목 최대 개수 100로 한정함
struct stNecessityField	// 필수 입력 항목 구조체
{
	CString	strTitle;	// 항목 명칭
	long	fDefault;	// 기본 항목 flag(0:일반, 1:기본) *기본항목은 무조건 필수항목임
	long	fNecessity;	// 필수 유무 flag(0:옵션, 1:필수)
};

#endif

