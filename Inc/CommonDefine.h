///////////////////////////////////////////////////////////////////////////////
// CommonDefine.h

#ifndef _COMMOND_DEFINE_
#define _COMMOND_DEFINE_

#include <afxwin.h>
#include <sqltypes.h>
#include "../Source/Common/UDBClient/UDBClient.h"

// Protocol Version(Ver 3.1)
#define MAJOR_PROTOCOL_VER		3
#define MINOR_PROTOCOL_VER		7 // 6 이상부터 암호화 가능

#define	SAFE_DELETE(p)	if(p){ delete (p); (p)=0; }

// Database Define 
// ini에서 읽어서 사용하게 수정함 by kks
// 필요시 하기내용을 참고하여 별도로 작업하기 바람.
/* 
#ifdef _SHOPRITE_GLOBAL
	#define ODBC_UNISNAME	"GUNIS"
	#define ODBC_UNISUSER	"unisuser"
	#define ODBC_UNISPSWD	"unisamho"
#else
	#ifdef _SHOPRITE_CENTER
		#define ODBC_GLOBAL_UNISNAME	"GUNIS"
		#define ODBC_GLOBAL_UNISUSER	"unisuser"
		#define ODBC_GLOBAL_UNISPSWD	"unisamho"
	#endif

	#ifdef _SAMSUNG_SDS
		#define ODBC_UNISNAME	"UNIS"
		#ifdef _DEBUG
			#define ODBC_UNISUSER	"unisuser" //"unisuser" //"unisuser" //"ss_at_user"
			#define ODBC_UNISPSWD	"unisamho" //"unisamho" //"unisamho" //"ss_at_user!@#"
		#else
			#define ODBC_UNISUSER	"ss_at_user" //"unisuser" //"unisuser" //"ss_at_user"
			#define ODBC_UNISPSWD	"ss_at_user!@#" //"unisamho" //"unisamho" //"ss_at_user!@#"
		#endif		
	#else
		#define ODBC_UNISNAME	"UNIS"
		#define ODBC_UNISUSER	"unisuser"
		#define ODBC_UNISPSWD	"unisamho"
	#endif
#endif
*/

//출입기록 임시 저장 로컬 DB(mdb 고정)
#define ODBC_UNISTEMP_NAME		"UNIS_Temp"
#define ODBC_UNISTEMP_USER		"unisuser"
#define ODBC_UNISTEMP_PSWD		"unisamho"

// 모든 외부 전송 DB에 대한 로그온 정보는 ini 파일에서 얻음, 단 기본은 Main DB(UNIS)와 동일함
#define ODBC_UNIS_ENTER		"UNIS_Enter" // 출입 기록에 대한 외부 전송 DB(실시간 삽입으로 동기화)
#define ODBC_UNIS_TRANS		"UNIS_Trans" // 출입 기록에 대한 외부 전송 DB(플래그 기준으로 동기화)
#define ODBC_UNIS_WORK		"UNIS_Work" // 근태 결과에 대한 외부 전송 DB
#define ODBC_UNIS_MEAL		"UNIS_Meal" // 식수 결과에 대한 외부 전송 DB

#define ODBC_UNISNAME_PC	"UNIS_PeopleCount"
#define ODBC_UNISUSER_PC	"pdaprd"
#define ODBC_UNISPSWD_PC	"lgfprd99"

#define NONE_DEFINED	"****"	// 미지정 혹은 기본 코드임
#define NONE_DEFINED2	"**"	// 미지정 혹은 기본 코드임(Shift 적용)

// Default Finger Order
#define DEF_FINGER_ORDER	"0516273849" // 오른엄지, 왼엄지, 오른검지, 왼검지 순

// Authentication Result Code
#define RESULT_AUTHORIZED					0x00 // This value is success and other value is fail.
#define RESULT_INVALID_USER					0x01
#define RESULT_MATCHING_FAIL				0x02
#define RESULT_PERMISSION					0x03
#define RESULT_CAPTURE						0x04
#define RESULT_DUPLICATED_AUTHENTICATION	0x05
#define RESULT_ANTIPASSBACK					0x06
#define RESULT_NETWORK						0x07
#define RESULT_SERVER_BUSY					0x08
#define RESULT_FACE_DETECTION				0x09
#define RESULT_BLACK_LIST					0x0a

#define RESULT_FAIL_MEALPAY					0x0b	// 식단가 미등록
#define RESULT_FAIL_MEALTIME				0x0c	// 식사시간 불가
#define RESULT_FAIL_NOT_EXISTS_MEALCODE		0x0d	// 식수코드 미등록
#define RESULT_FAIL_PERIOD					0x0e	// 식수기간제한
#define RESULT_FAIL_MEAL_LIMIT				0x0f	// 끼니제한
#define RESULT_FAIL_DAY_LIMIT				0x10	// 일제한
#define RESULT_FAIL_MONTH_LIMIT				0x11	// 월제한

#define RESULT_SOFTPASSBACK					0x20
#define RESULT_DURESS						0x21

//모바일키
#define RESULT_ISSUECOUNT					0x22
#define RESULT_PERIOD_EXPIRE				0x23
#define RESULT_DISCORD_PHONENUMBER			0x24
#define RESULT_PERIOD_BEFORE				0x25

#define RESULT_FAIL_FACESCAN				0x30 // 얼굴 스캔 실패
#define RESULT_NO_LICENSE					0x31 // 라이센스 없음 실패 처리






// 커스트마이징 에러는 0x90 - 0x9F 사용


// 소켓 통신 관련 Define
typedef struct packet_header
{
	BYTE	Start;
	BYTE	Command;
	short	ClientID;
	long	TerminalID;
	long	Param1;
	long	Param2;
	BYTE	Param3[8];
	BYTE	ErrorCode[4];
	unsigned short	ExtraDataLen;
	BYTE	HeaderCheckSum; // 30 Bytes 에대한 체크섬
	BYTE	ExtraCheckSum;	// ExtraData에대한 체크섬

} PACKET_HEADER;

typedef struct block_data
{
	BYTE Tag;
	DWORD Tick;
	int TotalSize;
	int Offset;
	BYTE buf[40000];
	short RecvLen;
} BLOCK_DATA;

/*
// V2N PACKET
struct v2n_packet {
	u8	start;
	u8	command;
	u16 cid;
	u32 tid;
	u32 param1;
	u32 param2;
	u8	param3[8];
	u32 errorcode;
	u16 extdatalen;
	u8	checksum;
	u8	exchecksum;
};
*/

// 통신 Error 정의
// General
#define ERR_NONE						0
#define ERR_RESPONSE_TIMEOUT			1010
#define ERR_EXTRADATA					1020
#define ERR_PARAMETER					1022
#define ERR_CHECKSUM					1030
#define ERR_FILE_ERROR					1040
#define ERR_DB_ACCESS					2003
#define ERR_PROCESS_TIMEOUT				2010	// 단말기측 프로세서 타임아웃(by kks)
#define ERR_USER_CANCEL					2090	// 사용자에 의한 프로세서 취소(by kks)

// Terminal logon related
#define ERR_NOREG_TERMINAL				3001
#define ERR_DUPLICATED_TERMINAL			3002
// Authentication related
#define ERR_INVALID_USER				3004
#define ERR_MATCHING					3005
#define ERR_PERMISSION					3006
#define ERR_CAPTURE						3007
#define ERR_FACE_DETECTION				3008
#define ERR_SERVER_BUSY					3009
#define ERR_BLACK_LIST					3010
#define ERR_ANTIPASSBACK				4000
#define ERR_SOFTPASSBACK				4003
#define ERR_DUPLICATED_AUTHENTICATION	5003
#define ERR_INVALID_ISSUE_COUNT			5100	//발급차수 낮음 (모바일키)
#define ERR_PERIOD_EXPIRE				5101	//기간 만료(모바일키)
#define ERR_DISCORD_PHONENUMBER			5102	//전화번호 불일치(모바일키)


#define ERR_FAIL_MEALPAY				3011	// 식단가 미등록
#define ERR_FAIL_MEALTIME				3012	// 식사시간 불가
#define ERR_FAIL_NOT_EXISTS_MEALCODE	3013	// 식수코드 미등록
#define ERR_FAIL_PERIOD					3014	// 식수기간제한
#define ERR_FAIL_MEAL_LIMIT				3015	// 끼니제한
#define ERR_FAIL_DAY_LIMIT				3016	// 일제한
#define ERR_FAIL_MONTH_LIMIT			3017	// 월제한


// Terminal user management related
#define ERR_USER_ADD					5001
#define ERR_NOT_ENOUGH_MEMORY			5002
#define ERR_INVALID_USER_REQUESTED		5006
#define ERR_VERSION_ERROR				5007
#define ERR_SIMILAR_FINGERPRINT			7006
// Supported function related
#define ERR_NOT_SUPPORTED_FUNCTION		5004
// Firmware upgrade
#define ERR_FLASH_WRITING				5005
#define ERR_FIRMWARE_VERSION			5007

#define ERR_NO_LICENSE					5050

// Unknown
#define ERR_UNKNOWN						6000
// Error for Custmizing	==> 9000 번대 사용

// 작업 구분 정의(100번 이상은 커스트마이징에 사용함)  * tAutoDown, tChangedInfo등 연관된 자료들 있음으로 함부로 변경하면 안됨.(필요시 추가)
#define JOB_CLASS_CONFIG				0
#define JOB_CLASS_TERMINAL				1
#define JOB_CLASS_EMPLOYE				2
#define JOB_CLASS_VISITOR				3
#define JOB_CLASS_MAIL					4
#define JOB_CLASS_BLACKLIST				5
#define JOB_CLASS_FINGERPRINT			6
#define JOB_CLASS_OFFICE				10
#define JOB_CLASS_POST					11
#define JOB_CLASS_STAFF					12
#define JOB_CLASS_AUTHORITY				13
#define JOB_CLASS_HOLIDAY				14
#define JOB_CLASS_LOG					15
#define JOB_CLASS_ACCESS				20
#define JOB_CLASS_ACCESS_GROUP_SHIFT	21
#define JOB_CLASS_SHIFT					25
#define JOB_CLASS_WORK					30
#define JOB_CLASS_MONEY					40
#define JOB_CLASS_MEAL					50
#define JOB_CLASS_ANTIPASSBACK			60
#define JOB_CLASS_DBBACKUP				70
#define JOB_CLASS_CONTROL				80		// 사용자 조작
#define JOB_CLASS_NVR					90		// NVR 정보 수정

#define JOB_CLASS_ELSEINFO				99
#define JOB_CLASS_DEPART				100
#define JOB_CLASS_PROCESS				101
#define JOB_CLASS_WORKER				102
#define JOB_CLASS_INDUSTRY				103
#define JOB_CLASS_CENTER				104		// 삽라이트 커스트마이징
#define JOB_CLASS_BRANCH				105		// 삽라이트 커스트마이징

#define JOB_CLASS_CONFIG_SERVER			110		// 알람 설정 변경
#define JOB_CLASS_CONFIG_PWD			111		// 패스워드 설정 변경
#define JOB_CLASS_CONFIG_ALARM			112		// 알람 설정 변경


// 작업 내용 정의(100번 이상은 커스트마이징에 사용함, 기본에 사용말것)
#define JOB_PROC_READY			0
#define JOB_PROC_SEARCH			1
#define JOB_PROC_INSERT			2
#define JOB_PROC_MODIFY			3
#define JOB_PROC_DELETE			4
#define JOB_PROC_DOWNLOAD		5
#define JOB_PROC_UPLOAD			6
#define JOB_PROC_BLACKLIST		7		// 사용자 블랙리스트 지정
#define JOB_PROC_RELEASE		8		// 사용자 블랙리스트 해제
#define JOB_PROC_CLEAR			9		// 단말기:사용자 전체삭제
#define JOB_PROC_SETTING		10		// 셋팅변경
#define JOB_PROC_UPDATED_PASSBACKSTATUS		11		// 셋팅변경
#define JOB_SYNCH_PREPARE		17		// 서버에서 Synch 시작함 ==> Client 갯수 초기화
#define JOB_SYNCH_FINISH		18		// 서버에서 Synch 종료함(UID : 전체 송신 갯수) ==> 수신 갯수 체크하여 에러표시함(재시작 유도)
#define JOB_DOOR_OPEN			20		// 출입문 원격 개방
#define JOB_DOOR_UNLOCK			21		// 출입문 원격 해정
#define JOB_DOOR_LOCK			22		// 출입문 원격 시정
#define JOB_IMKEY_STATUS		30		// Imkey 발급 및 관리자의 상태값
#define JOB_PROC_ELSE			98		// 기타(미지정) 작업
#define JOB_PROC_FINISH			99		// JOB 종료(에러처리등 마감처리)


#define MAX_USERIDNUM		999999999
#define MAX_GATEIDNUM		99999999

#define MAX_CODE_SIZE		30
#define SIZE_OFFICE_CODE	30
#define SIZE_OFFICE_NAME	50
#define SIZE_POST_CODE		30
#define SIZE_STAFF_CODE		30
#define SIZE_BRAND_CODE		30
#define SIZE_BRAND_NAME		30
#define MAX_SUB_BRANCH		10
// Define Field Size
#define SIZE_CODE2			2
#define SIZE_CODE4			4
#define SIZE_VAR_CODE30		30
#define SIZE_STRID			10
#define SIZE_NAME			30
#define SIZE_UNIQUEID		20
#define SIZE_PASSWORD		8
#define SIZE_REMOTEPWD		30
#define SIZE_DATEONLY		8	// YYYYMMDD
#define SIZE_TIMEONLY		6	// HHMMSS
#define SIZE_DATETIME		14	// YYYYMMDDHHMMSS
#define SIZE_PERIOD			16	// YYYYMMDDYYYYMMDD
#define SIZE_CARDNUM        24
#define	SIZE_VERSION		255
#define	SIZE_COMPANY		30
#define SIZE_TARGET			30
#define SIZE_INFO			255
#define SIZE_GOAL			255
#define SIZE_PHONE          255
#define SIZE_EMAIL			255
#define SIZE_ADDRESS        255
#define	SIZE_PLACE			255
#define	SIZE_REMARK			255
#define	SIZE_IPADDR			16
#define SIZE_MASTERPWD		30	//마스타 비밀번호 사이즈
#define SIZE_USERIDSTR		10
#define SIZE_TERMINALIDSTR	10
#define SIZE_TUSERNAME		16
#define SIZE_TIMEZONE		8
#define SIZE_MESSAGE		128
#define SIZE_PRIVATE_MESSAGE	40
#define SIZE_APP_VERSION	64
#define SIZE_NOTICE			128
#define SIZE_FILENAME		15
#define SIZE_MAC_ADDR		12
#define SIZE_LOG_PROPERTY	4
#define SIZE_HOSTNAME		32
#define SIZE_CONTRACTNO		12

#define SIZE_USER_NAME			64 // 암호화 적용 크기
#define SIZE_USER_UNIQUEID		64 // 암호화 적용 크기
#define SIZE_USER_REMOTEPWD		64 // 암호화 적용 크기
#define SIZE_TERMINAL_PWD		64 // 암호화 적용 크디

//MobileKey
#define SIZE_MOBILEPHONE	12
#define SIZE_COUNTRYCODE	4
#define SIZE_UUID			16
#define SIZE_SITECODE		6
#define SIZE_UTCZONE		10
#define SIZE_IMKEY_SERIAL	20

// Binary Data Size
#define SIZE_FINGER			20000	// 지문 정보 최대 크기
#define SIZE_PICTURE		7168	// 사진 정보 최대 크기 (7K)
#define SIZE_PICTURE_BUFF	30000	// 사진 정보를 담을 버퍼 크기
#define SIZE_FPIMAGE		300000  // 2개 이미지 붙인것(FOH02경우 209152, 구분은 길이로)
#define SIZE_FACE			80000
#define SIZE_IRIS			80000

// Define Socket Buffer Size
#define	EXTRA_DATASIZE	65503//65504 //60000
#define	PACKET_DATASIZE	1024
#define SOCKET_BUFFSIZE	EXTRA_DATASIZE + LEN_HEADER

#define MAX_REG_CARD		5
#define MAX_ACCESS_GROUP	500  //100  modify by cider 2019.05.29
#define MAX_ACCESSCTRL_TIME	4
#define MAX_ACCESS_AREA		100  //64
#define MAX_TERMINAL		1000 //200
#define MAX_HOLIDAYS		32
#define MAX_TIMEZONE		200
#define MAX_GROUP_SHIFT_RECORD 400

#define MAX_CHANNEL			4
#define MAX_XPOINT			36
#define MAX_YPOINT			24

#define MAX_ACU_DOOR		4 // Max attatched door on ACU(MCP-040) or terminal
#define MAX_ACU_ZONE		8
#define MAX_ACU_PARTITION   4
#define MAX_ACU_LOCK	    4
#define MAX_ACU_READER		8
//#define MAX_ACU_READER		12	// MCP040 v2.0에서 12개로 변경

#define MAX_NVR_CHANNEL		4

#define MAX_FACE			10
#define MAX_IRIS			5

#define PASSBACK_LEVEL_NOT_USE	0
#define PASSBACK_LEVEL_ALLOWED	1
#define PASSBACK_LEVEL_DENIED	2

#define MCP040_PASSBACK_LEVEL_NOT_USE	0
#define MCP040_PASSBACK_LEVEL_HARD		1
#define MCP040_PASSBACK_LEVEL_SOFT		2


typedef struct code4 {
        char szCode[SIZE_CODE4];
} CODE4;

typedef CODE4   TIMEZONE_CODE;
typedef CODE4   HOLIDAY_CODE;
typedef CODE4   ACCESSTIME_CODE;
typedef CODE4   ACCESSAREA_CODE;
typedef CODE4   ACCESSGROUP_CODE;

typedef struct AuthorityItem
{
	// Mgr Scope
	long	mgrScope; // 0:부서, 1:사업장, 2:전체
	// Mgr Config
	long	setLocal;
	long	regInfo;
	long	dataBackup;
	// Mgr Access(사업장 이상 권한자만 허용)
	long	mgrTerminal;
	long	regControl;
	long	delControl;
	long	setShutdown;
	// Mgr USer
	long	regAdmin;
	long	modAdmin;
	long	regEmploye;
	long	modEmploye;
	long	outEmploye;
	long	regVisitor;
	long	outVisitor;
	// Mgr Blacklist
	long	chgBlacklist;
	long	relBlacklist;
	long	modBlacklist;
	long	delBlacklist;
	// Mgr Work
	long	regMoney;
	long	regWork;
	long	setWork;
	long	modWork;
	// Mgr Meal
	long	regMeal;
	long	setMeal;
	long	modMeal;
	// Mgr Delete
	long	delResult;	// Log
	long	delWork;
	long	delMeal;
	// Customized Feature
	long	customized;
}AUTHORITYITEM;

typedef struct time_term {
	short Start;
	short End;
} TIME_TERM;

typedef struct log_property {
	char	creator;	// 생성('0':서버인증, '1':단말인증, '2':PDA인등)
	char	savetype;	// 저장('0':실시간저장, '1':자동업로드, '2':수동업로드, '3':USB업로드)
	char	viatemp;	// UNIS_Temp 경우('0':경유안한 기록, '1':경유한 기록임)
	char	actadmin;	// 관리자 개입('0':개입없음, '1':강제Merge)
} LOG_PROPERTY;

typedef struct atdapt_flag {  // added by jwlee at 2010-09-06
	WORD	zone1		:1;
	WORD	zone2		:1;
	WORD	zone3		:1;
	WORD	zone4		:1;
	WORD    zone5		:1;
	WORD    zone6		:1;
	WORD	zone7		:1;
	WORD	zone8		:1;
	WORD	zone9		:1;
	WORD	zone10		:1;
	WORD	zone11		:1;
	WORD	zone12		:1;
	WORD    reserved1		:1;
	WORD    reserved2		:1;
	WORD	reserved3		:1;
	WORD	reserved4		:1;
} ADAPT_FLAG;

typedef struct timezone {
	TIMEZONE_CODE	TimezoneCode;
	TIME_TERM		Term[12];
	ADAPT_FLAG		AdaptFlag; // added by jwlee at 2010-09-06
	BYTE			AuthValue;  // AuthProperty 값을 digit으로 변환한 값 (AuthType과는 다름)
    BYTE            AuthTypeEx; // 구 AC7000 인증 방식(1~26), 향후 사용 안함.
} TIMEZONE;

typedef struct holiday {
	short Holiday;
} HOLIDAY;

typedef struct holidays {
	HOLIDAY_CODE	  HolidaysCode;
	HOLIDAY	  Holidays[MAX_HOLIDAYS];
} HOLIDAYS;


typedef struct accessctrl_time {
	ACCESSTIME_CODE	AccessTimeCode;
	TIMEZONE_CODE	Sun;
	TIMEZONE_CODE	Mon;
	TIMEZONE_CODE	Tue;
	TIMEZONE_CODE	Wed;
	TIMEZONE_CODE	Thu;
	TIMEZONE_CODE	Fri;
	TIMEZONE_CODE	Sat;
	TIMEZONE_CODE	Hol;
	HOLIDAY_CODE    HolidayCode;
    BYTE            Reserved[4];
} ACCESSCTRL_TIME;


typedef struct access_area
{	
	CODE4		AccessAreaCode;	
	short		IsActive;	
	long		TerminalID[MAX_TERMINAL];
	ACCESSTIME_CODE	AccessTime[4];
} ACCESS_AREA;

typedef struct access_group_c {
	ACCESSGROUP_CODE	AccessGroupCode;
	ACCESSTIME_CODE		AccessTime[MAX_ACCESSCTRL_TIME];
    BYTE                Reserved[4];
} ACCESS_GROUP_C;


typedef struct access_group_s
{	
	CODE4		AccessGroupCode;	
	short		IsActive;	
//	CODE4		AccessTime[MAX_ACCESSCTRL_TIME];	
	CODE4		AccessArea[MAX_ACCESS_AREA];
} ACCESS_GROUP_S;

typedef struct changed_userdata_property_1
{
	BYTE	finger		:1;
	BYTE	rfid		:1;
	BYTE	reserved1	:1;
	BYTE	reserved2	:1;
	BYTE    reserved3   :1;
	BYTE    reserved4   :1;
	BYTE	location	:1; // Passback Status
	BYTE	authtype	:1;
} CHANGED_USERDATA_PROPERTY_1;

typedef struct changed_userdata_property_2
{
	BYTE	reserved1	:1;
	BYTE	reserved2	:1;
	BYTE    reserved3   :1;
	BYTE    reserved4   :1;
	BYTE	reserved5	:1;
	BYTE	reserved6	:1;
	BYTE	reserved7	:1;
	BYTE	reserved8	:1;
} CHANGED_USERDATA_PROPERTY_2;

typedef struct picture_index
{
	char szPicName[32];
	long Position;
	long PicSize;
} PICTURE_INDEX;

typedef struct picture_header
{
	BYTE Type[4];
	long Size;
} PICTURE_HEADER;

typedef struct time_info
{
	WORD	year;
	BYTE	mon;
	BYTE	day;
	BYTE	hour;
	BYTE	min;
	BYTE	sec;
	BYTE	dummy;
}TIME_INFO;


typedef struct picture_info
{
	TIME_INFO	ti;
	long		TerminalID;
	long		UserID;
} PICTURE_INFO;


typedef struct Version_Info 
{
	BYTE MajorVer;
	BYTE MinorVer;
} VERSION_INFO;


/*
typedef struct acu_status
{
    BYTE   partition1;		// 00 = disarm, 01 = armed, 02 = alarm
	BYTE   partition2;		// 00 = disarm, 01 = armed, 02 = alarm
	BYTE   partition3;		// 00 = disarm, 01 = armed, 02 = alarm
	BYTE   partition4;		// 00 = disarm, 01 = armed, 02 = alarm

    BYTE   zone1;			// 00 = normal, 01=Opened, 02=Trouble    
	BYTE   zone2;			// 00 = normal, 01=Opened, 02=Trouble    
	BYTE   zone3;			// 00 = normal, 01=Opened, 02=Trouble    
	BYTE   zone4;			// 00 = normal, 01=Opened, 02=Trouble    
	BYTE   zone5;			// 00 = normal, 01=Opened, 02=Trouble    
	BYTE   zone6;			// 00 = normal, 01=Opened, 02=Trouble    
	BYTE   zone7;			// 00 = normal, 01=Opened, 02=Trouble    
	BYTE   zone8;			// 00 = normal, 01=Opened, 02=Trouble    

    BYTE   lock1;			// 00 = closed 01 = opened  
	BYTE   lock2;			// 00 = closed 01 = opened  
	BYTE   lock3;			// 00 = closed 01 = opened  
	BYTE   lock4;			// 00 = closed 01 = opened  
    BYTE   Reserved[16];
} ACU_STATUS; // MCP-040 상태
*/
typedef struct acu_reader_ver
{
	BYTE hw;
	BYTE major;
	BYTE minor;
	BYTE custom1;
	BYTE custom2;
	BYTE order;
	BYTE reserved[2];
} ACU_READER_VER;

typedef struct acu_passback
{
	char AreaIn[SIZE_CODE4+1];
	char AreaOut[SIZE_CODE4+1];
	char LockoutTime[SIZE_TIMEONLY+1];
	BYTE Type;
}ACU_PASSBACK;

typedef struct acu_reader
{
	BYTE id;
	BYTE reader_type;
	ACU_READER_VER ver;
//	ACU_PASSBACK passback; // v2.0에서 추가됨
} ACU_READER;


typedef struct acu_status
{
    BYTE   partition[MAX_ACU_PARTITION];		// 00 = disarm, 01 = armed, 02 = alarm
    BYTE   zone[MAX_ACU_ZONE];			// 00 = normal, 01=Opened, 02=Trouble    
    BYTE   lock[MAX_ACU_LOCK];			// 00 = closed 01 = opened  
	BYTE   reader[MAX_ACU_READER];
	ACU_READER reader_ver[MAX_ACU_READER];
    BYTE   Reserved[8];
} ACU_STATUS; // MCP-040 상태

typedef union terminal_state
{
	UINT state;
	struct 
	{
		UINT	conn:		1; // 0:단절, 1:연결
		UINT	tlock:		2; // 0:해제, 1:잠김, 2:폐쇄
		UINT	dlock:		1; // 0:정상, 1:고장
		UINT	door:		3; // 0:닫힘, 1:열림, 2:미체크, 3:침입, 4:방치
		UINT	cover:		1; // 0:결함, 1:분리
		UINT	dopt:		1; // 0:시정, 1:해정
		UINT	fire:		1; // 0:정상, 1:화재발생
		UINT	panic:		1; // 0:정상, 1:패닉상황
		UINT	crisis:		1; // 0:정상, 1:비상상태
		UINT	extnal1:	1; // 0:종료, 1:시작
		UINT	extnal2:	1; // 0:종료, 1:시작
		UINT	extnal3:	1; // 0:종료, 1:시작
		UINT	extnal4:	1; // 0:종료, 1:시작
		UINT    counter1:	1; // 0:정상, 1:고장 for 피플카운트
		UINT    counter2:	1; // 0:정상, 1:고장 for 피플카운트
		UINT    counter3:	1; // 0:정상, 1:고장 for 피플카운트
		UINT    counter4:	1; // 0:정상, 1:고장 for 피플카운트
		UINT	duress	:	1; // 신호값 없음
		UINT	reserved2:	1;
		UINT	reserved3:	1;
		UINT	reserved4:	1;
		UINT	tailgate:	1;
	} each;
} TERMINAL_STATE;


enum {
	TERMINAL_TYPE_NORMAL = 0,
	TERMINAL_TYPE_RESERVED,
	TERMINAL_TYPE_MCP040,
	TERMINAL_TYPE_DUMMY
};
typedef struct {
	BYTE Reserved1[2];
	BYTE Type; // 0=Normal, 1=Normal Card, 2=MCP-040, 3=Attached Terminal on MCP-040
	BYTE Reserved2[1];
} TERMINAL_TYPE;
typedef struct terminal_authproperty // 단만기에서 지원하는 인증 타입
{
	unsigned short	Finger			:1;
	unsigned short  Card			:1;
	unsigned short	Face			:1;
	unsigned short  Password		:1;	//20160509 황덕하: 펌웨어팀 요청으로 추가함.
	unsigned short  Mobilekey		:1;	//20150527 황덕하: 단말기별 지원하는 인증수단 처리(현재는 임시로 펌웨어 이름으로 구별..  나중에 로그온 패킷으로 처리 예정)
	unsigned short  Toc				:1;
	unsigned short  Iris			:1;
	unsigned short	Reserved		:9;
} TERMINAL_AUTHPROPERTY;

typedef struct pk_terminal_info_ex {
	BYTE MacAddr[6];
	TERMINAL_AUTHPROPERTY AuthProperty;
	BYTE Reserved[120];
}PK_TERMINAL_INFO_EX;

typedef struct terminal_status_1
{
	// 절대 수정 하지 말것
	UINT			TerminalID;
	BYTE			TerminalStatus;
	BYTE			DoorStatus;
	BYTE			CoverStatus;
	BYTE			LockStatus;
	BYTE			ExtSignal[4]; // 접점신호 1, 2, 3, 4(Reserved)
	BYTE			TerminalIP[4];
	VERSION_INFO	Firmware;
	VERSION_INFO	Protocol;
	VERSION_INFO	CardReader;
	short			ModelNo; // 사용안함
	
	// 2013.5~6  이재우 추가
	TERMINAL_TYPE   TerminalType;
//	BYTE			MacAddr[6];
	PK_TERMINAL_INFO_EX InfoEx;
	
} TERMINAL_STATUS_1;

typedef struct Terminal_status_2
{
	// 절대 수정 하지 말것(수정하면 서버 버전과 클라이언트 버전이 맞아야 동작함
	UINT			TerminalID;
	TERMINAL_STATE	ts;
	BYTE			TerminalIP[4];
	VERSION_INFO	Firmware;
	VERSION_INFO	Protocol;
	VERSION_INFO	CardReader;
	short			ModelNo;
} TERMINAL_STATUS_2;

typedef struct public_notice_message
{
	short	Length;
	BYTE	Reserved[2];
	short	Year1;
	BYTE    Month1;
	BYTE	Day1;
	short	Year2;
	BYTE    Month2;
	BYTE	Day2;
	BYTE	Hour1;
	BYTE	Minute1;
	BYTE	Hour2;
	BYTE	Minute2;
	char	Message[SIZE_MESSAGE];
} PUBLIC_NOTICE_MESSAGE;

typedef struct private_notice_message
{
	short	Length;
	short	DisplayTime;
	char	Message[SIZE_MESSAGE];
} PRIVATE_NOTICE_MESSAGE;

typedef struct private_notice_message_w
{
	short	Length;
	short	DisplayTime;
	wchar_t	szMessage[SIZE_MESSAGE];
} PRIVATE_NOTICE_MESSAGE_W;

typedef struct pk_log_data_30
{
	long		UserID;
	TIME_INFO	TimeInfo;
	BYTE		Mode;
	BYTE		MatchingType;		// 0xFF 인경우 피플카운트 로그
	BYTE		Result;
	BYTE		Reserved1;			// MatchingType=0xFF 인경우 이값은 0=Today, 1=Previous 의미를 갖는다.
	BYTE		RFID[SIZE_CARDNUM]; // Card Number
	short		MatchedTime;		// Matched time
	short		TemplateCount;		// Total template count for authentication

	// for people count start
	long		InTotalCount;		// Total in count
	long		OutTotalCount;		// Total out count
	BYTE		Zone;				// 1: Zone1, 2: Zone2, ...
									// MatchingType=0xFF 가 아닌경우 이값은 TailGate의 OverCount 의미를 갖는다.

	BYTE		InCount;			// Currnet in count
	BYTE		OutCount;			// Current out count
	BYTE		Device;				// 외부 장비 종류(0:Main Terminal, 1:Secondary Dummy Reader, 2~11:MCP040 Reader)
	// people count end
	long		JobCode;			// 단말기에서 입력된 Job Code
	BYTE		Reserved2[4];		// 테일게이트 인증값 tEnter  0: insert , 1: update

#ifdef _SAMSUNG_SDS
	BYTE	EmpNo[20];
	BYTE	EventName[45];
	BYTE	Reserved10[57];
#endif
} PK_LOG_DATA_30;

struct pk_hzLog_Data
{
	BYTE	channelIndex;
	BYTE	zoneID;
	long	hotZone[MAX_XPOINT][MAX_YPOINT];
};

struct pk_hzLog_Data_RT
{
	BYTE	channelIndex;
	BYTE	zoneID;
	BYTE	xPoint;
	BYTE	yPoint;
	BYTE	count;
};

struct stPeopleCount
{
	int  InCount;
	int  OutCount;
	BYTE Reserved[64];
};

typedef struct pk_peoplecountLog_Data
{
	stPeopleCount inoutCount[MAX_CHANNEL];
	int	zoneID[MAX_CHANNEL];

}PK_PEOPLECOUNT_LOG_DATA;

#define	MAX_ZONE_PER_TERMINAL		4
#define MAX_TERMINAL_PER_BRANCH		12
#define MAX_ZONE_NUMBER				24
#define MAX_SELECT_BRANCH			20 //16 차트에서 보여지는 최대 개수 20으로 수정

typedef struct zone_count
{
	long	nInCount;
	long	nOutCount;
} ZONE_COUNT;

typedef struct people_count
{
//	ZONE_COUNT Zone[2];
	long	nZoneID;
	long	nInCount;
	long	nOutCount;
} PEOPLE_COUNT, *PEOPLE_COUNT_PTR;

typedef struct terminal_people_count_info
{
	char BranchCode[SIZE_CODE4+1];
	long TerminalID;
	long ZoneID[MAX_ZONE_PER_TERMINAL];
	char ZoneName[MAX_ZONE_PER_TERMINAL][SIZE_NAME+1];
	ZONE_COUNT Count[MAX_ZONE_PER_TERMINAL];
} TERMINAL_PEOPLE_COUNT_INFO;



// ADT_SECURITY WorkTime Info
enum {
	INDEX_SUN = 0,
	INDEX_MON,
	INDEX_TUE,
	INDEX_WED,
	INDEX_THU,
	INDEX_FRI,
	INDEX_SAT
};


typedef union acu_state
{
	UINT state;
	struct 
	{
		UINT	partition1:		2; // 0:disarm, 1:armed, 2:alarm
		UINT	partition2:		2; // 0:disarm, 1:armed, 2:alarm
		UINT	partition3:		2; // 0:disarm, 1:armed, 2:alarm
		UINT	partition4:		2; // 0:disarm, 1:armed, 2:alarm
		UINT	lock1:			1; // 0:closed, 1:opened
		UINT	lock2:			1; // 0:closed, 1:opened
		UINT	lock3:			1; // 0:closed, 1:opened
		UINT	lock4:			1; // 0:closed, 1:opened
		UINT    zone1:			2; // 0:normal, 1:opened, 2:trouble
		UINT    zone2:			2; // 0:normal, 1:opened, 2:trouble
		UINT    zone3:			2; // 0:normal, 1:opened, 2:trouble
		UINT    zone4:			2; // 0:normal, 1:opened, 2:trouble
		UINT    zone5:			2; // 0:normal, 1:opened, 2:trouble
		UINT    zone6:			2; // 0:normal, 1:opened, 2:trouble
		UINT    zone7:			2; // 0:normal, 1:opened, 2:trouble
		UINT    zone8:			2; // 0:normal, 1:opened, 2:trouble

	} each;
} ACU_STATE;



#define ACU_STATE_TYPE_PARTITION	1
#define ACU_STATE_TYPE_ZONE			2
#define ACU_STATE_TYPE_LOCK			3


#define SIZE_ACU_ALARM_DATA		15

typedef struct alarm_data
{
	TIME_INFO Time;
	long Account; // CCCC, Accunt
	long Qualifier;  // 1 = alarm, 3 = restore
	long Event;
	long Partition;
	long TargetID; // ZoneID or UserID
	char Source[SIZE_ACU_ALARM_DATA+1]; // CCCC 18 Q EEE GG ZZZ
} ALARM_DATA;


#define MAX_EXPORT_DATABASE		10

typedef struct lgfashion_export_data
{
	long TerminalID;

	char d_PC10_DATE[9];
	char d_PC10_TIME[7];
	char d_PC10_MJCD[5];				//매장코드
	long d_PC10_TERM;					//터미널ID
	long d_PC10_ZONE;					//ZONE ID
	long d_PC10_ICNT;					//IN COUNT
	long d_PC10_OCNT;					//OUT COUNT
	TIMESTAMP_STRUCT d_PC10_ENDT;		//system datetime
	char d_PC10_ENID[9];				//매장코드
	TIMESTAMP_STRUCT d_PC10_UPDT;		//system datetime
	char d_PC10_UPID[9];				//매장코드

	long l_PC10_DATE;
	long l_PC10_TIME;
	long l_PC10_MJCD;
	long l_PC10_TERM;
	long l_PC10_ZONE;
	long l_PC10_ICNT;
	long l_PC10_OCNT;
	long l_PC10_ENDT;
	long l_PC10_ENID;
	long l_PC10_UPDT;
	long l_PC10_UPID;

}LGFASHION_EXPORT_DATA;

#define MAX_ALIAS_UDB		50	// 최대 50개까지 허용

#define	ALIAS_NONE	0   // Alias 지정 없음(향후 체크 및 사용없음)
#define	ALIAS_OK	1	// Alias 정상(사용 OK)
#define	ALIAS_ERROR	2	// Alias 장애(재접속 유도)

typedef struct udb_alias
{
	CUDBClient udb;
	long	useCount; // -1:사용불가, 0이상: 사용가능 및 현재 연결된 숫자
} UDB_Alias;

typedef struct alias_database_info // Multi로 구성된 UDB 관리
{
	long	aliasCount; // 0:미사용, 1..50: 연결할 UDB갯수(.ini 에서 지정)
	char	OdbcName[128+1];
	char	LogonID[128+1];
	char	LogonPW[128+1];
	char	QueryForCheck[1024];	// 연결 체크를 위한 쿼리
	UDB_Alias	udbAlias[MAX_ALIAS_UDB];	// 최대 50개로 한정
	BYTE		stateAlias;	// 0:없음, 1:정상, 2:장애==>재연결 필요
} ALIAS_DATABASE_INFO;

// 자료구조 처리를 편리하게 CUDBClient 클래스는 별도로 빼냄 by kks
// 커스트마이징 사이트는 재컴파일하여 struct 적용 필요함
// 각 항목 Size 조정함.
typedef struct database_info
{
	BOOL IsUsed;
	char OdbcName[128+1];
	char LogonID[128+1];
	char LogonPW[128+1];
	BOOL IsEncrypt;				// 계정정보 암호호화 유무
	char DBMS[128+1];			// DBMS 종류를 스트링으로 입력
	char SiteName[128+1];		// 사이트 명
	long SiteCode;				// 사이트 코드
	char QueryForCheck[1024];	// 연결 체크를 위한 쿼리
} DATABASE_INFO;

typedef struct export_database_info
{
	long				ExportNum;
	DATABASE_INFO		info[MAX_EXPORT_DATABASE];
	CUDBClient			udb[MAX_EXPORT_DATABASE];
} EXPORT_DATABASE_INFO;

typedef struct basic_log_data
{
	PK_LOG_DATA_30 LogData;
	char		SiteName[64+1];
	char		Reserved1[1024];
	long		Reserved2;

} BASIC_LOG_DATA;

typedef struct export_data
{
	char		SiteName[64+1];
	long		SiteCode;
	union{
		LGFASHION_EXPORT_DATA LgFasion;
	} Data;
} EXPORT_DATA;

typedef struct access_group_shift_info
{
	long    AdminID;
	char	Date[SIZE_DATEONLY+1];
	char	Time[SIZE_TIMEONLY+1];
	char	Before[SIZE_CODE4+1];
	char	After[SIZE_CODE4+1];
	long	Result;
} ACCESS_GROUP_SHIFT_INFO;

typedef struct access_group_shift_data
{
	TIME_INFO	ReservationTime;
	char		Before[SIZE_CODE4];
	char		After[SIZE_CODE4];
	char		Reserved[4];
} ACCESS_GROUP_SHIFT_DATA;

typedef struct access_group_shift_schedule
{
	char TargetGroup[SIZE_CODE4+1]; // 적용대상 출급그룹 코드
	char BasicDate[SIZE_DATEONLY+1];	// 기준일 YYYYMMDD
	long SpinDays; // 회전일수 1 ~ 30
	char ShiftGroup[SIZE_CODE4*30+1]; // 일일 적용 출입그룹코드 (최대 30 * 4)
} ACCESS_GROUP_SHIFT_SCHEDULE;

typedef struct command_down
{
	char	regTime[SIZE_DATETIME+1];
	long	cid;
	long	index;
	long	tid;
	long	uid;
	long	cmd;
	long	dataType;
	long	dataLen; // 전송 Binary Data 길이 (Data Buffer는 사용하는 곳에서 할당해서 사용함)
	long	retryCount;
} COMMAND_DOWN;

struct COMMAND_DOWN_RECORD // pack #1.
{
	char	regTime[SIZE_DATETIME+1];
	long	cid;
	long	index;
	long	tid;
	long	uid;
	long	cmd;
	long	dataType;
	long	dataLen; // 전송 Binary Data 길이 (Data Buffer는 사용하는 곳에서 할당해서 사용함)
	long	retryCount;
//	BYTE	data[SOCKET_BUFFSIZE];
	BYTE*	data;
};

typedef struct Security_Level
{
	BYTE	verify		:4;
	BYTE	identify	:4;
} SECURITY_LEVEL;

typedef struct user_property
{
	BYTE	finger		:1;
	BYTE	fpcard		:1;
	BYTE	password	:1;
	BYTE	card		:1;
	BYTE    cardid      :1;
	BYTE    operation   :1;
	BYTE	identify	:1;
	BYTE	admin		:1;
} USER_PROPERTY;

typedef struct user_property_ex
{
	BYTE	face		:1;
	BYTE	mobilekey	:1;
	BYTE	ccid		:1;
	BYTE    iris		:1;
	BYTE    reserved	:4;
}USER_PROPERTY_EX;

typedef struct auth_property
{
	BYTE	finger		:1;
	BYTE	fpcard		:1;
	BYTE	password	:1;
	BYTE	card		:1;
	BYTE    iris	    :1;  // cardid-->Iris
	BYTE    operation   :1;
	BYTE	face		:1;
	BYTE	mobilekey	:1;
} AUTH_PROPERTY;

#ifdef _SHOPRITE_ALL
typedef struct access_flag
{
	BYTE	blacklist		:1;
	BYTE	userAccess		:1;
	BYTE	userHost		:1;
	BYTE	userOverride	:1;
	BYTE	reserved		:3; // 추후 필요시 사용
	BYTE	exceptpassback	:1; // Except Passback Flag
} ACCESS_FLAG;

typedef struct Branch_Center
{
	char branch[SIZE_VAR_CODE30+1];
	char center[SIZE_VAR_CODE30+1];
} BRANCH_CENTER;

typedef struct Branch_User
{
	long	userId;
	char	branch[SIZE_OFFICE_CODE+1];
} BRANCH_USER;

typedef struct Terminal_Branch
{
	long	tid;
	char	homeBranch[31];
	char	subBranch[MAX_SUB_BRANCH*SIZE_VAR_CODE30];
} TERMINAL_BRANCH;

typedef struct Clock_Log
{
	char	date[9]; // "YYYYMMDD"
	char	time[7]; // "HHMMSS"
	long	uid;
	char	chPunch; // 's,t,b,k,m,l'
} CLOCK_LOG;

#else
typedef struct access_flag
{
	BYTE	blacklist		:1; // Black List Flag
	BYTE    Face1toN		:1;
	BYTE    Iris1toN		:1;
	BYTE	reserved		:4; // Face 1:N 여부: 0=1:1만 가능 , 1=1:1 과 1:N 가능, 
	BYTE	exceptpassback	:1; // Except Passback Flag
} ACCESS_FLAG;

#endif

typedef struct pk_user_info {
	long			UserID;
	USER_PROPERTY	Property;
	BYTE			PicDirNumber; // 단말기에서만 사용함
	Security_Level	SecuLevel;
	BYTE			OptDateLimit;
	BYTE			StartDate[4];
	BYTE			EndDate[4];
	BYTE			AccessGroup[SIZE_CODE4];
	BYTE			UserName[SIZE_TUSERNAME];
	BYTE			Unique[SIZE_UNIQUEID];
	BYTE			Password[SIZE_PASSWORD];
	ACCESS_FLAG		AccessFlag;
	BYTE			AuthTypeEx;		// 이 값이 1 ~ 26의 값을 갖는 경우 UserProperty의 AuthType 보다 우선된다.
	BYTE			Partition;		// ACU 파티션(사용자가 접근 가능한 파티션 정보)
	USER_PROPERTY_EX Property_Ex;	// 인증방식 확장 정보	//hwang
	BYTE			Reserved[4];	// Property_Ex로 인하여 5->4로 변경
} PK_USER_INFO; // 단말 송수신용 (PK_ 로 시작하는 것은 프로토콜 용)

typedef struct usb_user_info
{
	BYTE Type[4];
	long Length;
	PK_USER_INFO pkUserInfo;
} USB_USER_INFO;

typedef struct usb_file_header
{
	BYTE Format;					// 파일포맷 = 0x01
	BYTE Encryption;				// 0=None, 1=Seed256
	BYTE Reserved1[2];
	unsigned short RecordNum;		// 총 사용자 레코드 수
	unsigned short UserInfoSize;	//	User Information 구조체의 크기
	unsigned long  TotalSize;		// Header를 제외한 파일 크기
	BYTE Reserved2[12];
} USB_FILE_HEADER;

#define VOIPDATA_PERMISSION_FLAG_DOOROPEN			0x00000001
#define VOIPDATA_PERMISSION_FLAG_AUTOANSWER			0x00000002
#define VOIPDATA_PERMISSION_FLAG_ENABLE				0x00000004

#define VOIPDATA_USER_SIPURI_META_ENABLE_INDEX		0	//0 is disable, 1 is enable
#define VOIPDATA_USER_SIPURI_META_BELLCNT_INDEX		1	// limit bell count, 0 is unlimit
#define VOIPDATA_USER_SIPURI_META_RESERVED1_INDEX	2
#define VOIPDATA_USER_SIPURI_META_RESERVED2_INDEX	3
#define VOIPDATA_USER_SIPURI_META_RESERVED3_INDEX	4
#define VOIPDATA_USER_SIPURI_META_RESERVED4_INDEX	5
#define VOIPDATA_USER_SIPURI_META_RESERVED5_INDEX	6
#define VOIPDATA_USER_SIPURI_META_RESERVED6_INDEX	7

#define SIZE_DEPTNAME 32
#define MAX_NODE_COUNT 200
typedef struct
{
	BYTE version[2];
	short size;	//size of voip user data structure(VOIP_USER_DATA)
} VOIPDATA_USER_HEADER_ST;

typedef struct
{
	BYTE permission;
	BYTE reserved[3];
	BYTE department_code[4];
	BYTE department[SIZE_DEPTNAME];
} VOIPDATA_PROPERTY;

typedef struct
{
	BYTE meta[8];
	BYTE logon_id[20];
	BYTE sip_addr[36];
} VOIPDATA_SIPADDR;	

typedef struct
{
	VOIPDATA_PROPERTY Property;
	VOIPDATA_SIPADDR Addr[2];
} VOIPDATA_USER_INFO;

typedef struct
{
	VOIPDATA_USER_HEADER_ST header;
	VOIPDATA_USER_INFO user_info;
} VOIPDATA_USER_DATA;


typedef struct face_block
{
	long Length;
	BYTE Type;
	BYTE Reserved[3];
	BYTE* Data;
} FACE_BLOCK, *FACE_BLOCK_PTR;

typedef struct iris_block
{
	long Length;
	BYTE Type;
	BYTE Reserved[3];
	BYTE* Data;
} IRIS_BLOCK, *IRIS_BLOCK_PTR;

typedef struct face_data
{
	long Length;	// FACE_DATA 구조체의 크기
	long FaceType;	// N/A
	long FaceNumber;
	FACE_BLOCK_PTR FaceInfo;
} FACE_DATA, *FACE_DATA_PTR;

typedef struct iris_data
{
	long Length;	// FACE_DATA 구조체의 크기
	long IrisType;	// N/A
	long IrisNumber;
	IRIS_BLOCK_PTR IrisInfo;
} IRIS_DATA, *IRIS_DATA_PTR;

typedef struct
{
	UINT version[2];

	UINT size;
} VOIPDATA_DEPARTMENT_LIST_HEADER_ST;

typedef struct
{
	BYTE level;
	BYTE reserved1[3];
	char parent_name[SIZE_DEPTNAME];
	char name[SIZE_DEPTNAME];
	BYTE deptcode[4];
	BYTE parent_deptcode[4];
	BYTE reserved2[4];
}VOIPDATA_DEPARTMENT_NODE;

typedef struct
{
	VOIPDATA_DEPARTMENT_LIST_HEADER_ST header;
	BYTE dept;	//max level
	BYTE node_num;			//total node number
	BYTE reserved3[2];
	VOIPDATA_DEPARTMENT_NODE * node;
}VOIPDATA_DEPARTMENT_LIST;	//Extradata

typedef struct pk_ddns_config
{
	BYTE IsUse;
	BYTE Reserved[3];
	BYTE ContractNo[SIZE_CONTRACTNO];
	BYTE HostName[SIZE_HOSTNAME];
	int  UpdateTerm;
} PK_DDNS_CONFIG;

typedef struct
{
	char sDrive[4];
	__int64 i64TotalBytes;
	__int64 i64UsedBytes;
	__int64 i64FreeBytes;
	__int64 i64StorageBytes;
}DISK_INFO;

typedef struct
{
	int nYear;		//Request
	int nMonth;		//Request
	int nDay;		//Request
	int nHour;		//Request
	BYTE recDay[31];
	BYTE recHour[4][24];
	BYTE recMinute[4][60];
}RECORD_FILEINFO;


// NVR 라이센스 정보

#define NVR_EVALUATION_LICENSE_PERIOD		7 // 7 days

typedef struct nvr_license_flag {  // added by jwlee at 2010-09-06
	BYTE	UsbLock		:1;
	BYTE	Evaluation	:1;
	BYTE	Expire		:1;
	BYTE	reserved1	:1;
	BYTE	reserved2	:1;
	BYTE	reserved3	:1;
	BYTE	reserved4	:1;
	BYTE	reserved5	:1;
} NVR_LICENSE_FLAG;

typedef struct nvr_license_info
{
	char		StartDate[14];
	char		ExpireDate[14];
	int			Period;
	BYTE		MacAddr[6];
	NVR_LICENSE_FLAG		LicenseFlag;
	BYTE		Reserved[25];

} NVR_LICENSE_INFO;


//Mobile Key
#define ACDB_MAX_DNS_NAME_LEN (100)
#define ACDB_MAX_MOBILEKEY_CLIENT_ID_LEN (45)
#define ACDB_MAX_MOBILEKEY_CLIENT_SECRET_LEN (100)
#define ACDB_MAX_MOBILEKEY_USER_EMAIL_LEN (100)
#define ACDB_MAX_MOBILEKEY_USER_PASSWORD_LEN (20)
#define ACDB_MAX_MOBILEKEY_PHONE_LEN (12)
#define ACDB_MAX_MOBILEKEY_COMPANY_NAME_LEN (100)
#define ACDB_MAX_MOBILEKEY_COUNTRY_LEN (4)

//모바일키 관리자 등록 정보
typedef struct _stMobileKeySetup
{
	BYTE szServerDNS[ACDB_MAX_DNS_NAME_LEN];					//서버 주소
	BYTE szClientID[ACDB_MAX_MOBILEKEY_CLIENT_ID_LEN];			//클라이언트 ID
	BYTE szClientSecret[ACDB_MAX_MOBILEKEY_CLIENT_SECRET_LEN];	//클라이언트 비밀키값
	BYTE szUserEMail[ACDB_MAX_MOBILEKEY_USER_EMAIL_LEN];		//관리자 이메일
	BYTE szUserPassword[ACDB_MAX_MOBILEKEY_USER_PASSWORD_LEN];	//관리자패스워드
	BYTE szCountryCode[SIZE_COUNTRYCODE];						//국제전화 국가코드
	BYTE szPhoneNo[ACDB_MAX_MOBILEKEY_PHONE_LEN];				//전화번호
	BYTE szSiteCode[SIZE_SITECODE];								//사이트코드
	BYTE szTimeZone[SIZE_UTCZONE];								//단말기 타임존(UNIS 서버)
	BYTE szCompany[ACDB_MAX_MOBILEKEY_COMPANY_NAME_LEN];		//고객사명 
	BYTE szCountry[ACDB_MAX_MOBILEKEY_COUNTRY_LEN];				//고객사 국가코드명
	long nSiteCode;
}MOBILE_KEY_SETUP;


#define MAXUSERID_LEN						8
#define MAXUSERNAME_LEN						32
#define MAXPHONENO_LEN						30
#define MAX_MOBILEKEY_USER_PASSWORD_LEN		100
#define MAX_MOBILEKEY_USER_EMAIL_LEN		100
typedef struct _stSendMobileKeyInfo
{
	char szUserid[MAXUSERID_LEN + 1];
	char szUserName[MAXUSERNAME_LEN + 1];
	char szCountryCode[SIZE_COUNTRYCODE + 1];
	char szPhoneNo[SIZE_MOBILEPHONE + 1];
	int nType;
	char szStartDay[SIZE_DATETIME];
	char szEndDay[SIZE_DATETIME];
	char szMobileAdminPwd[MAX_MOBILEKEY_USER_PASSWORD_LEN];
}SEND_MOBILEKEY_TO_USER_INFO;	//사용자 추가/변경시 모바일키 발급용도.

typedef double DATE;
typedef struct _stUserMobileKeyInfo
{
	__int64 nIndex;
	char szUserID[MAXUSERID_LEN];
	char szUserName[MAXUSERNAME_LEN];
	DATE dtIssueDate;
	DATE dtStartDate;
	DATE dtEndDate;
	char szIssuer[MAX_MOBILEKEY_USER_EMAIL_LEN];
	int nIssueCount;
	int nKeyType;
	char szAuthNo[16];
}USER_MOBILE_KEY_INFO;			//모바일키 발급후 서버내부에 저장시 용도.


typedef struct pk_phone_info
{
	BYTE country_code[4];	//국가코드
	BYTE phone_num[12];		//사용자 핸드폰 번호
}PK_PHONE_INFO;


typedef struct pk_mkey_info
{
	BYTE uuid[SIZE_UUID];				//모바일키 UUID(Hexa)
	PK_PHONE_INFO phone_info;
	BYTE issue_count;			//발급차수
	BYTE reserved[19];
}PK_MKEY_INFO;

//서버인증시 모바일키 구조체
typedef struct pk_no_mode_mkey_info
{
	BYTE uuid[SIZE_UUID];
	BYTE issuecount;
	BYTE startdate[5];
	BYTE enddate[5];
	PK_PHONE_INFO mkeyInfo;		//모바일키 정보의 전화번호
	PK_PHONE_INFO realInfo;		//실제 폰의 전화번호
	BYTE userid[4];
}PK_NO_MODE_MKEY_INFO;


//모바일키 갱신대상 조회검색 옵션조회
typedef struct pk_mkey_autorenew_search
{
	char phone[SIZE_MOBILEPHONE + 1];
	char period[SIZE_PERIOD + 1];
	char userno[SIZE_UNIQUEID + 1];
	char autorenew[SIZE_CODE2];
}PK_MKEY_AUTORENEW_SEARCH;

//모바일키 갱신대상 목록 가져오기 (server->client)
typedef struct pk_mkey_autorenew_list
{
	BYTE keyno[20];
	BYTE keycode[32];
	long issuecnt;
	BYTE country[SIZE_COUNTRYCODE];
	BYTE mobile[SIZE_MOBILEPHONE];
	BYTE time_zone[12];				//4의 배수를 맞추기 위함.
	BYTE bvaliddt[12];
	BYTE evaliddt[12];
	BYTE autorenew[SIZE_CODE4];
	BYTE expired[SIZE_CODE4];
	long userid;
}PK_MKEY_AUTORENEW_LIST;

//단말기에게 서버키와 사이트코드(5)+단말기번호(8)을 전송함
typedef struct pk_mkey_serverkey
{
	BYTE serverkey[16];
	BYTE terminalName[13];
}PK_MKEY_SERVERKEY;


typedef struct pk_mkey_updatelist	//모바일키 자동갱신 목록
{
	BYTE keyno[18];
	BYTE autorenew[2];	
}PK_MKEY_UPDATELIST;

typedef struct pk_mkey_manual_update
{
	long uid;
	BYTE keyno[18];
	BYTE bvaliddt[12];
	BYTE evaliddt[12];
}PK_MKEY_MANUAL_UPDATE;


typedef struct pk_mkey_issuelog
{
	long uid;
	char eventdt[14 + 1];
	char email[100 + 1];
	char action[3 + 1];
}PK_MKEY_ISSUELOG;

typedef struct acu_mail_authority {  // added by jwlee at 2010-09-06
	DWORD Medical		:1;
	DWORD FireAlarms	:1;
	DWORD PanicAlarms	:1;
	DWORD BurglarAlarms :1;
	DWORD GeneralAlarms :1;
	DWORD HourNonBurglary :1;
	DWORD FireSupervisory :1;
	DWORD SystemTroubles :1;
	DWORD SounderRelayTroubles :1;
	DWORD SystemPeripheralTroubles :1;
	DWORD CommunicationTroubles :1;
	DWORD ProtectionLoop :1;
	DWORD Sensor :1;
	DWORD OpenClose :1;
	DWORD RemoteAccess :1;
	DWORD AccessControl :1;
	DWORD SystemDisables :1;
	DWORD SounderRelayDisables :1;
	DWORD SystemPeripheralDisables :1;
	DWORD CommunicationDisables :1;
	DWORD Bypasses :1;
	DWORD TestMisc :1;
	DWORD EventLog :1;
	DWORD Scheduling :1;
	DWORD PersonnelMonitoring :1;
	DWORD SpecialCodes :1;
	DWORD Miscellaneous :1;
	DWORD Expand :1;
    DWORD Other :1;
	DWORD Reserved :3;
} ACU_MAIL_AUTHORITY;

typedef struct service_control_info
{
	char UServer_AutoStart;
	char UServer_SetStop;
	char UServer_Status;
	char UServer_Reserved;
	
	char UDBServer_AutoStart;
	char UDBServer_SetStop;
	char UDBServer_Status;
	char UDBServer_Reserved;
	
	char CMDServer_AutoStart;
	char CMDServer_SetStop;
	char CMDServer_Status;
	char CMDServer_Reserved;
	
	char UWORKServer_AutoStart;
	char UWORKServer_SetStop;
	char UWORKServer_Status;
	char UWORKServer_Reserved;

	char FACEServer_AutoStart;
	char FACEServer_SetStop;
	char FACEServer_Status;
	char FACEServer_Reserved;
	
} SERVICE_CONTROL_INFO;

#endif //_COMMOND_DEFINE_