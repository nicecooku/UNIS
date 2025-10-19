///////////////////////////////////////////////////////////////////////////////
// PreDefine.h
#ifndef _PREDEFINE_
#define _PREDEFINE_

#include "../../Inc/UCBioAPI.h"
#include "../../Inc/UCBioAPI_Extension.h"
#include "../../Inc/UCBioAPI_Export.h"
#include "../../Inc/UCBioAPI_FastSearch.h"

#include <list>

using namespace std;

enum tXMLDOMNodeType
{
    DOM_NODE_INVALID = 0,
    DOM_NODE_ELEMENT = 1,
    DOM_NODE_ATTRIBUTE = 2,
    DOM_NODE_TEXT = 3,
    DOM_NODE_CDATA_SECTION = 4,
    DOM_NODE_ENTITY_REFERENCE = 5,
    DOM_NODE_ENTITY = 6,
    DOM_NODE_PROCESSING_INSTRUCTION = 7,
    DOM_NODE_COMMENT = 8,
    DOM_NODE_DOCUMENT = 9,
    DOM_NODE_DOCUMENT_TYPE = 10,
    DOM_NODE_DOCUMENT_FRAGMENT = 11,
    DOM_NODE_NOTATION = 12
};

/*
#define MATCHTYPE_IDENTIFY		0
#define MATCHTYPE_VERIFY		1
#define MATCHTYPE_RFID			3
#define MATCHTYPE_PASSWORD		4
*/

#define DEFAULT_USER_POOLS			1000
#define DEFAULT_FP_TEMPLATE_POOLS	10000

// Timer definition
#define TIMER_ID_WATCH_DOG				1
#define TIMER_ID_CHECK_PROCESS			4
#define TIMER_ID_CHECK_SOCKET			100	

//Imkey
#define TIMER_ID_IMKEY_SERIAL			20
#define TIME_CHECK_IMKEY_SERIAL_SEC		10000

#define TIMER_ID_NVR_START				6
#define TIMER_ID_NVR_CHECK_RSENGINE		7
#define TIMER_ID_NVR_CHECK_LICENSE		8

#define TIME_WATCH_DOG_SEC				5	// Watch Dog Time
#define TIME_CHECK_PROCESS_SEC			1	// 1초마다 프로세서 수행
#define TIME_CHECK_SOCKET_SEC			5	// 5초마다 단말기 연결상태 체크 by kks


#define TIMEOUT_COUNT_COMMAND_DOWN		60	// Command 응답 Timeout Count(약 30초, 60 * 0.5초)

// Event Type
#define EVENT_LOG_SUCCESS                '0'
#define EVENT_LOG_ERROR_TYPE             '1'
#define EVENT_LOG_WARNING_TYPE           '2'
#define EVENT_LOG_INFORMATION_TYPE       '3'

// Event Soruce
#define SERVER   '0'
#define CLIENT   '1'
#define TERMINAL '2'


// DB INSERT MAX COUNT DEFINE
#define MAX_INSERT_COUNT 5000

#define PLUTO		// Mouse
//#define FDA01		// FDA01

//2007.05.30 added by jaewoo,lee(시간 줄임 by kks)
#define MAX_GETLOG_DELAY   2

#define MAX_SOCKETBUFSIZE	21000	// Buffer Size
#define MAX_THREAD			1
#define MAX_POLLRETRY		3
#define MAX_IDENTIFY_USER	30
#define MAX_CLIENT			1024
#define MAX_PICTURE_SIZE	8196	// jpg 사진 최대 크기(8K)
#define MAX_FINGER			10

/*
#define TERMINAL           0
#define CLIENT			   1
*/

// SOCKET MESSAGE 
#define WM_SERVER_INITIALIZE	WM_USER+1
#define WM_WINSOCK_TERMINAL		WM_USER+2
#define WM_WINSOCK_CLIENT		WM_USER+3
#define WM_THREAD_REQUEST		WM_USER+4
#define WM_RELOAD_MEMORYPOOL	WM_USER+5
#define WM_NVR					WM_USER+6

// Server Processing(0:Stop, 1:Start)
#define SERVER_STOP				0
#define SERVER_START			1

#define NVR_STOP				0
#define NVR_START				1
#define NVR_MAKEDB				2

// THREAD MESSAGE
#define TM_SOCKETCLOSE			1
#define TM_POLLTIMEOUT			2
#define TM_RESULT				3
#define CM_SOCKETCLOSE			5
#define LM_SOCKETCLOSE			6
#define LM_SOCKETCREATE			7
#define TM_VERIFYINFO			8
#define TM_SAVEACCESSLOG		9

#define TM_TERMINATE_PROCESS	10

// PROTOCOL ERROR CODE
#define PACKET_ERROR_NONE     0
#define PACKET_NOT_REGISTER   1


// SOCKET NUMBER
#define PORT_TERMINAL	2201
#define PORT_CLIENT		2202

// Matching type defines
#define MATCHING_TYPE_FP_1_TO_N			0 //(0x00)
#define MATCHING_TYPE_FP_1_TO_1			1 //(0x01)
#define MATCHING_TYPE_FP_CARD			2 //(0x02)
#define MATCHING_TYPE_CARD				3 //(0x03)
#define MATCHING_TYPE_PASSWORD			4 //(0x04)
#define MATCHING_TYPE_FACE_1_TO_N		5 //(0x05)
#define MATCHING_TYPE_FACE_1_TO_1		6 //(0x06)
#define MATCHING_TYPE_MOBILEKEY			7 //(0x07)
#define MATCHING_TYPE_IRIS_1_TO_N		8 //(0x08) 이재우(2019-07-24) 추가
#define MATCHING_TYPE_IRIS_1_TO_1		9 //(0x09) 이재우(2019-07-24) 추가

#define MATCHING_TYPE_INVALID			10 //(0x0A)
#define MATCHING_TYPE_PEOPLECOUNT		255 //(0xFF)

#define ACCESS_PERIOD_TYPE_NOT_USE		0
#define ACCESS_PERIOD_TYPE_ALLOW		1
#define ACCESS_PERIOD_TYPE_RESTRICT		2
/*********************************** 전문형식 ********************************************/
/*																				         */
/*	1Byte	1Byte	 2Byte	  4Byte	   4Byte	4Byte	 3Byte     4Byte	    4Byte    */
/*  -------------------------------------------------------------------------------------*/
/*	 !	   Command	  CID	   TID     Param1	Param2	 Param3   ErrorCode	  ExtraData  */
/*																			             */
/*****************************************************************************************/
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

#define LEN_TIMEINFO    8

#define POS_START       0     
#define POS_COMMAND     1
#define POS_CID         2
#define POS_TID         4
#define POS_PARAM1      8
#define POS_PARAM2      12
#define POS_PARAM3      16
#define POS_ERRORCODE   24
#define POS_EXTRADATA   28

#define MAX_GET_LOG_COUNT			64

#define MAX_EVENT_OBJ				4

#define EVENT_OBJ_LOGUPLOAD			0
#define EVENT_OBJ_CHANGED_INFO		1
#define EVENT_OBJ_DDNS_UPDATE		2
#define EVENT_OBJ_NVR_START			3

#define DEFAULT_RFID				10
#define DEFAULT_USER				10
#define DEFAULT_TERMINAL			10
#define DEFAULT_BRANCH				10

#define SIZE_AUTHDATA	5000	//황덕하 : 얼굴서버인증으로 인하여 증가시킴.

enum{
	STATUS_NONE = 0,
	STATUS_CONNECTED,
	STATUS_LOGON,
	STATUS_LOGOFF,
	STATUS_DISCONNEDTED
};

typedef struct arg
{
	int argc;
	LPTSTR argv[2];
	HWND hWnd;
} ARG;

typedef struct peoplecount_config
{
	long		AutoBatch;	// 자동처리 사용 여부
	long		BatchTime;	// 예약 시각
	long		ProcessDay;	// 전 데이터 처리 일수
	char		LastProcessedTime[SIZE_DATETIME+1];		

	long		InOutColors[2];	// IN / OUT
	long		ZoneColors[2];	// Zone1 / Zone2
	long		DataProcess;
} PEOPLECOUNT_CONFIG;

typedef struct ddns_info
{
	long IsDDNS;
	char HostName[SIZE_HOSTNAME+1];
	char ContractNo[SIZE_CONTRACTNO+1];
	long UpdateTerm;
} DDNS_INFO;

typedef struct server_config
{
	long UniqueType;
	long AutoDown;
	char szDownTime[5];
	long AutoUpload;
	long TemplateNumber;
	long TIDCipher;
	long UIDCipher;
	long UniqueCipher;
//	long MinVisitorID;
//	long MaxVisitorID;
//	long UseVisitorID;
	long TerminalPort;
	long ClientPort;
	long PollTime;
	long SaveMode;
	long DoorEvent;
	char PicturePath[MAX_PATH+1];
	long IsUserOverwrite;
	long TemplateFormat;
	long FingerFormat;
	long IsAuthorizedFingerSave;
	long IsUnAuthorizedFingerSave;
	char FingerPath[MAX_PATH+1];	
	long transPicture;
	BOOL IsHourlyCount;
	PEOPLECOUNT_CONFIG	PeopleCount;
	long blacklist; // 블랙리스트 처리유무
	long downFpNum;	// 단말기로 다운로드되는 지문 최대 개수(기본 10개)
	char fingerOrder[11];	// 다말기로 다운로드 되는 지문 순위
	long blockingTime;	//이증인증 방지시간(초단위)
	long encryptedPacket;	// 암호화된 패킷 사용(0:사용안함, 1:사용함)
	
	// jpg 파일 저장 경로, 비어있을경우 저장 안함
	char JpegPath[MAX_PATH+1];

	// Tailgate 녹화파일 저장경로
	char RecordingPath[MAX_PATH+1];
	
	// 긴급 상황 정보
	long	fireRange;
	long	fireOpen;
	long	fireAlarm;
	long	fireFinish;
	long	panicRange;
	long	panicOpen;
	long	panicAlarm;
	long	panicFinish;
	long	crisisRange;
	long	crisisOpen;
	long	crisisAlarm;
	long	crisisFinish;
	// 메일 설정값
	long nMailFlag, nMailPort, nSecurity;
	char sMailServer[128], sMailID[128], sMailPWD[128], sMailSender[128], sMailFROM[128], sMailTO[256], sMailCC[256], sMailBCC[256];
	long nDisconnect, nCoverOpen, nDoorPick, nNotClose, nLockError, nEmergency, nExternal, nBlacklist, nCounterError;
	//long nTailGateError;
	long nMatchingFail, nAttachPicture;
	long nDuress;
	long nACU;
	long nNoPermission;

	// 자료 보관 기간
	long	accesslogdays;	// 인증 로그 보관 일수
	long	eventlogdays;	// 이벤트 로그 보관 일수
	long	cmddowndays;	// 단말기 명령 보관 일수
	
	// NVR 스트림 포트 설정 값
	int NvrLivePort;
	int NvrSearchPort;

#ifdef _NVR	//hwang: NVR 서버포트
	long NVRServerPort;
#endif


	// USB Lock Key
	NVR_LICENSE_INFO NvrLicense;
	
	long	minVid;				// Min Visitor ID
	long	maxVid;				// Max Visitor ID
	long    useVid;

	LONG	encryptedUserinfo;

	long	defNotAccess;		// 출입그룹 미지정자(기본값) 출입제한 Flag
	long	serverlanguage;		// 서버가 처리할 Language 값.

	long AutoDownOnlyConnTerminal; // 단말기 사용자 자동 동기화 시 현재 연결된 단말기만 동기화 처리

} SERVER_CONFIG;

typedef struct dbserver_info
{
	char szUDBServerIP[20];
	long UDBServerPort;
} DBSERVER_INFO;

typedef struct logdata_request
{
	long	TerminalID;
	SOCKET	hSocket;
	BYTE	bProgress;				// 0: 미처리, 1:처리준비, 2:처리중, 3: 처리완료, 4:처리취소
	DWORD	dwLogCount;
} LOGDATA_REQUEST;


typedef struct matched_result
{
	long	UserID;
	long    Result;
	char	ErrorCode[SIZE_CODE4+1];
	char	Name[SIZE_NAME+1];
	char	UniqueID[SIZE_UNIQUEID+1];
	char    RFID[SIZE_CARDNUM+1];
	long    FingerID;
	long	FingerNumber;
	long	MatchedTime;
	long	TemplateCount;

} MATCHED_RESULT;

enum{
	PROCESS_WAIT = 0,
	PROCESS_READY,
	PROCESS_WORKING,
	PROCESS_FINISHED,
	PROCESS_CANCEL
};


typedef struct mobilekey_info
{
	char uuid[SIZE_UUID + 1];
	BYTE issuecount;
	BYTE period[10];
	BYTE mk_phone[12];
	BYTE now_phone[12];
}MOBILEKEY_INFO;



typedef struct match_info
{
	HWND				hWnd;
	long				UserID;
	long				TerminalID;
	long				dwInputUserIDLen;
	BOOL				IsIdentify;
	BOOL				IsVisitor;
	SECURITY_LEVEL		SecuLevel;
	BYTE				bProgress;		// 0: 미처리, 1:처리준비, 2:처리중, 3: 처리완료, 4:처리취소
	BYTE				bMatchingType;
	BYTE				bMode;
	BYTE				bMultiVerify;
	LPVOID				pTerminalSocket;
	USER_PROPERTY		Property;
	char				RFID[SIZE_CARDNUM+1]; 
	long				RFIDLen;
	BYTE				AuthData[SIZE_AUTHDATA];
	long				AuthDataLength;
	long				PassbackLevel;
	MATCHED_RESULT		MatchedResult;
	BOOL				IsPicture;
	BYTE				Device;

	BOOL				IsMealMode;	// 식수모드인지
	BYTE				nMealType;	// 식수 서버인증시 식사 끼니
	BYTE				IsSaveLog;

	// Performance check
	DWORD dwRequest; // 작업요청 시간
	DWORD dwProcess; // 작업요청후 처리완료까지의 시간
	
	// ACU info
	TERMINAL_TYPE	TerminalType;
	int				ACUReaderID; // value is 0 ~ 7
	//int				DoorID;		 // value is 1 ~ 4
	int				DoorBitMask;
	ACU_PASSBACK  acuPassback;

	//스마트폰 인증 좌표(20150209 : hwang)
	float	fLatitude;
	float	fLongitude;

	USER_PROPERTY_EX			PropertyEx;	//확장된 인증수단
	PK_NO_MODE_MKEY_INFO		no_mode_mkey_info;

	long				CID; // 단말기 고유 인덱스

} MATCH_INFO;

typedef struct auth_info
{
	long UniqueIDLength;
	char szUniqueID[SIZE_UNIQUEID];
	BYTE DeviceType;
	BYTE Reserved[15];
	long AuthType;
	long AuthDataLength;
	BYTE AuthData[SIZE_AUTHDATA]; 
} AUTH_INFO;

typedef struct rfid_info 
{
	char szRFID[SIZE_CARDNUM+1];
	long UserID;
} RFID_INFO;

typedef struct finger_template {
	BYTE bTemplate[800];
	long Payload;
} FINGER_TEMPLATE;

typedef struct except_area
{
	long	UserID;
	CODE4	ExceptArea;	
} EXCEPT_AREA;

typedef struct access_authority
{
	char			AccessGroup[SIZE_CODE4+1];
	long			OptDateLimint;
	char			DateLimit[SIZE_PERIOD+1];

} ACCESS_AUTHORITY;

//20150831 모바일키 권한관련 구조체 정의
typedef struct imkey_info
{
	BYTE UUID [SIZE_UUID];
	char Period[24 + 1];
	long IssueCount;
	char KeyNo[18 + 1];
}IMKEY_INFO;

typedef struct user_info
{
	long	UserID;
	char	Name[SIZE_NAME+1];
	char	UniqueID[SIZE_UNIQUEID+1];
	long	UserType;

	long	AuthValue;	// 기존 인증수단을 확장된 bit로 변환하고 그걸 다시 Digit값으로 변환된 값

	USER_PROPERTY	Property;
	BOOL	IsMessage;
	char	Message[SIZE_MESSAGE+1];
	char	PassbackStatus[SIZE_CODE4+1];
	char	PassbackTime[SIZE_DATETIME+1];
	ACCESS_AUTHORITY Authority;
	char	Office[SIZE_OFFICE_CODE+1];
	char	Post[SIZE_POST_CODE+1];
	char	authCode[SIZE_CODE4+1];
	long	IsBlackList;
	long	exceptPassback; // 안티패스백 예외 사용자
	long    Face1toN;		// 얼굴 1:N
	long    Iris1toN;		// 홍채 1:N
	BYTE	DuressFinger[MAX_FINGER]; // 협박지문 플래그
	USER_PROPERTY_EX PropertyEx;	  //추가된 인증수단 정보
	IMKEY_INFO	ImkeyInfo;
	BYTE	Partition;  // ACU Partition
} USER_INFO;

typedef struct auth_data
{
	long			VerifyLevel;
	BYTE*			pUserFinger;
	long			FingerSize;
	char			Password[SIZE_PASSWORD+1];
} AUTH_DATA;

typedef struct user_data
{
	USER_INFO		UserInfo;
	AUTH_DATA		AuthData;
} USER_DATA; // 서버 메모리 DB 용


typedef struct terminal_info
{
	long	TerminalID;
	long	PassbackLevel;
	long    SoftPassback;
	char	AreaIn[SIZE_CODE4+1];
	char	AreaOut[SIZE_CODE4+1];
	char	officeCode[SIZE_OFFICE_CODE+1];
	long	fnWork;
	long	fnMeal;
	long	fnSchool;
	long	install;
	long	tzUseFlag;
	DWORD   tzIndex;
	int		tzBias;
	char	tzKeyName[128];
	BYTE	NvrChannel[MAX_NVR_CHANNEL];
	ACU_PASSBACK acuPassback[MAX_ACU_READER];
	TERMINAL_AUTHPROPERTY	AuthProperty; // 단말기가 지원하는 인증 타입정보
} TERMINAL_INFO;


typedef struct auditlog_data
{
	long		AdminID;
	TIME_INFO	TimeInfo;
	long		Type;
	long		UserID;
	BYTE		Reserved[44];
} AUDITLOG_DATA;

typedef struct verify_info {
	long UserID;
	long IsWideChar;
	char TextFIR[20000];
	DWORD dwError;
} VERIFY_INFO;

typedef struct packet_data 
{
	SOCKET	hSocket;
	BYTE*	pData;
	long	DataLen;
} PACKET_DATA, *PACKET_DATA_PTR;



typedef struct changed_info
{
	char	CreateTime[SIZE_DATETIME+1];
	long    Target;
	long    Procedure;
	long    TargetID;	
	char	AccessGroup[SIZE_CODE4 + 1];	//hwang: 20150820 ==> 출입그룹으로 사용함.
	long	ClientID;
} CHANGED_INFO;

#define GCS_TOTALCOUNT	7	// 추가시 갯수에 유의
#define GCS_MSGOUT		0
#define GCS_AUTH		1
#define GCS_LOGREQ		2
#define GCS_PICTURE		3
#define GCS_CSOCKPOOL	4
#define GCS_TSOCKPOOL	5
#define GCS_TCMDDOWN	6 // pack #1. GCS_TOTALCOUNT 7로 수정할것

typedef struct gcs_socket
{
	CRITICAL_SECTION	cs;
	DWORD	tmEnter;	// Enter Critical Section 타임
	SOCKET	hSocket;	// Enter Critical Section Socket Handle
} GCS_SOCKET;

typedef struct gcs_info
{
	CRITICAL_SECTION	cs;
	char	szName[256];	// Enter Critical Section 이름(사용유무 체크)
	char	szEnter[256];	// Enter Critical Section 위치 명명(Enter Critical Section 체크)
	DWORD	tmEnter;		// Enter Critical Section 타임
} GCS_INFO;

typedef struct mv_channel_info
{
	long		nTotalBlock;
	long		nCurrentBlock;
	long		nFileSize;
	char		szPath[MAX_PATH+1];

} MV_CHANNEL_INFO;

#define		MAX_CHANNEL		4

typedef struct mv_event_info
{
	TIME_INFO	TimeInfo;
	long		TerminalID;
	long		UserID;
	long		ChannelID;

	BYTE		Reserved[24];

	
} MV_EVENT_INFO;


#include "../Common/Nvr/UnionDefs.h"
typedef struct pk_nvr_codec
{
	OnvifParamProfile onvif;
	char media_addr[128]; // video stream address (media address for rtp/rtsp)
}PK_NVR_CODEC;


#define IDX_CMDPROCESS 1
#define IDX_FACESERVER 2

#endif

