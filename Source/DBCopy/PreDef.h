///////////////////////////////////////////////////////////////////////////////
// PreDefine.h

#ifndef _PREDEFINE_
#define _PREDEFINE_

#include <afxwin.h>

#ifdef _KT_
const COLORREF BACKCOLOR = RGB(255,255,255);  
const COLORREF BACKBTCOLOR = RGB(188,207,243);
const COLORREF BUTTONCOLOR = RGB(215,227,244);
const COLORREF BORDER1 = RGB(51,153,204); 
const COLORREF BORDER2 = RGB(148,200,248); 
const COLORREF BLACK = RGB(1, 1, 1);
const COLORREF DKGRAY = RGB(128, 128, 128);
const COLORREF FRAMETEXT = RGB(51,102,153); 
const COLORREF FRAMETEXT2 = RGB(51,102,153);
const COLORREF FRAMEBORDER = RGB(51,102,153);
const COLORREF WHITE =   RGB(255,255,255);
const COLORREF LISTLINE = RGB(234,248,242);
#else
const COLORREF BACKCOLOR = RGB(235,243,247); //RGB(243,251,221); 
const COLORREF BACKBTCOLOR = RGB(243,251,221); 
const COLORREF BUTTONCOLOR = RGB(231,247,187);
const COLORREF BORDER1 = RGB(150,198,23);
const COLORREF BORDER2 = RGB(185,233,61);
const COLORREF BORDER21 = RGB(51,153,204);		// blue tone
const COLORREF BORDER22 = RGB(148,200,248); 
const COLORREF BLACK = RGB(1, 1, 1);
const COLORREF DKGRAY = RGB(128, 128, 128);
const COLORREF FRAMETEXT = RGB(0,102,204); //RGB(0, 66, 132);
const COLORREF FRAMETEXT2 = RGB(16,140,231);
const COLORREF FRAMEBORDER = RGB(51,153,204);
const COLORREF WHITE =   RGB(255,255,255);
const COLORREF LISTLINE = RGB(246,249,255);
#endif

// TOP DIALOG FLAG
#define DLG_SWDOWN		1
#define DLG_SETTERMINAL 2
#define DLG_SETTIME		3
#define DLG_UPLOAD		4
#define DLG_USERDOWN	5
#define DLG_GROUPDWON   6
#define DLG_REGCARD	    7

// ODBC DATA TYPE
#define T_INT			0
#define T_SHORT			1
#define T_CHAR			2
#define T_VARCHAR		3
#define T_LONGVARCHAR	4
#define T_BIN			5
#define T_VARBIN		6
#define T_IMAGE			7

// Define Trans Timeout(10 Second)
#define TIMER_EVENT		234
#define TRANS_TIMEOUT	10000

//Define Max Num
#define MAX_GATEADMIN		100
#define MIN_GATEADMIN		0

#define MAX_GROUPIDEDITSIZE	4 
#define MAX_GATEIDEDITSIZE	8 
#define MAX_USERIDEDITSIZE	8 
#define MAX_PASSWORDSIZE	8 

#define MAX_GROUPIDNUM		9999
#define MAX_GATEIDNUM		99999999
#define MAX_USERIDNUM		999999999

// Define Max Count
#define MAX_GETLOGCOUNT		64
#define MAX_USERUPCOUNT		200

// Define User Message
#define	WM_ICON_NOTIFY		WM_USER+1
#define WM_USER_LISTHEADER	WM_USER+2
#define WM_USER_ACTIVEPAGE	WM_USER+3
#define WM_USER_UPDATEDATA	WM_USER+4
#define WM_USER_SVRCOMMAND	WM_USER+5

// Define Name Length
#define SIZE_CODE			30
#define SIZE_USERID			9
#define SIZE_GATEID			8
#define SIZE_USERNAME		30
#define SIZE_GROUPNAME		30
#define SIZE_GATENAME		30
#define SIZE_IDNO			30
#define SIZE_REGDATE        14
#define SIZE_OUTDATE        14
#define SIZE_DATELIMIT      17
#define SIZE_TIMELIMIT      8
#define SIZE_PWD            8
#define SIZE_CARDNUM        24
#define SIZE_COMPANY        30
#define SIZE_DEPT           30
#define SIZE_CONTACT        50
#define	SIZE_REMARK			255
#define	SIZE_PLACE			30
#define	SIZE_PASSTIME		8
#define	SIZE_VERSION		4
#define	SIZE_LASTUPTIME		14
#define SIZE_OFFICE			30
#define SIZE_POST			30
#define SIZE_STAFF			30
#define SIZE_AUTHORITY		4
#define SIZE_WORK			4
#define SIZE_MONEY			4
#define SIZE_MEAL			4
#define SIZE_PHONE          255
#define SIZE_EMAIL			255
#define SIZE_ADDRESS        255

#define SIZE_AREA			4

// Define Field Size
#define SIZE_DST_CODE2			2
#define SIZE_DST_CODE4			4
#define SIZE_DST_STRID			10
#define SIZE_DST_NAME			30
#define SIZE_DST_UNIQUEID		20
#define SIZE_DST_PASSWORD		8
#define SIZE_DST_DATEONLY		8	// YYYYMMDD
#define SIZE_DST_TIMEONLY		6	// HHMMSS
#define SIZE_DST_DATETIME		14	// YYYYMMDDHHMMSS
#define SIZE_DST_PERIOD			16	// YYYYMMDDYYYYMMDD
#define SIZE_DST_CARDNUM        24
#define	SIZE_DST_VERSION		255
#define	SIZE_DST_COMPANY		30
#define SIZE_DST_TARGET			30
#define SIZE_DST_INFO			255
#define SIZE_DST_GOAL			255
#define SIZE_DST_PHONE          255
#define SIZE_DST_EMAIL			255
#define SIZE_DST_ADDRESS        255
#define	SIZE_DST_PLACE			255
#define	SIZE_DST_REMARK			255
#define	SIZE_DST_IPADDR			16
#define SIZE_DST_MASTERPWD		30	//마스타 비밀번호 사이즈
#define SIZE_DST_USERIDSTR		8
#define SIZE_DST_TERMINALIDSTR	8
#define SIZE_DST_TUSERNAME		16
#define SIZE_DST_TIMEZONE		8
#define SIZE_DST_MESSAGE		128
#define SIZE_DST_PRIVATE_MESSAGE	40

// Binary Data Len
#define DEFLEN_GATEADMIN		404     // 100 Admin
#define DEFLEN_GROUPGATE		40004   // 10000 Gate
#define DEFLEN_CANTGATE			4004	// 1000 Gate
#define DEFLEN_TIMEGATE			8004	// 1000 Gate
#define DEFLEN_FACE				30000   // 76800
#define DEFLEN_FPDATA			4004
//#define DEFLEN_FPIMAGE		390024
#define DEFLEN_FPIMAGE			4
#define DEFLEN_FPNAME			104
#define DEFLEN_IDIMAGE			76800
//#define DEFLEN_VOICE			7000
#define DEFLEN_VOICE			4

//View 종류
#define INDEX_VISITOR	0
#define INDEX_USER		1
#define INDEX_GATE		2
#define INDEX_GROUP		3
#define INDEX_ADMIN		4
#define INDEX_SEARCH	5
#define INDEX_AUDITLOG	6
#define INDEX_MONITOR	7
#define INDEX_MAX		7

// Define Process Data Type
#define DATA_NEW	1
#define DATA_DEL	2
#define DATA_MOD	3

// Socket Port
//#define PORT_SERVER		2202

// Define Socket Buffer Size
#define	EXTRA_DATASIZE	20000
#define	PACKET_DATASIZE	1024
#define SOCKET_BUFFSIZE	20480

// Define Socket Buffer Size
#define START_MARK			'!'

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

// Define Command & Response
#define TERMINAL_LOGONOFF			0x01
#define TERMINAL_CONFIG 			0x03
#define TERMINAL_CONFIG_EX 			0x04
#define TERMINAL_TIMESET			0x08
#define TERMINAL_TIMEREQUIRE		0x09
#define TERMINAL_STATUS				0x0a
#define SEND_LOCKSTATUS				0x0b
#define OPEN_DOOR					0x0c
#define REQUIRE_CERTIFYTYPE			0x10
#define CERTIFY_RESULT				0x11
#define CERTIFIED_RESULT			0x12
#define GET_ENTERLOG				0x15
#define DOWNLOAD_PRGM				0x20
#define TERMINAL_VERSION			0x21
#define TERMINAL_USER				0x25
#define TERMINAL_USER_EX			0x26
#define CLIENT_LOGON				0xC1
#define CLIENT_LOGOFF				0xc2
#define RECV_TERMINALINFO			0xc3
#define BROADCAST_CLIENTVIEW		0xd0
#define BROADCAST_CONFIGMODIFY		0xe0
#define REGISTER_CARD				0x07
#define TERMINAL_MEALCONFIG 		0x33


// identify 관련
struct DBINFO
{
	BYTE *  pUid;    
	BYTE *  pFpData; 
	long    fnum;
	long    result;
};

#define LEN_USERID	    4
#define LEN_FINGERDATA	4004
#define _LOCK_DB        4


// Define Protocol Data
struct Block_Head
{
	BYTE	start;
	BYTE	cmd;
	short	cid;
	long	tid;
	long	pr1;
	long	pr2;
	BYTE	pr3[8];
	BYTE	errCode[4];
	long	extLen;
};
#define BLOCKHEADSIZE	32

struct User_Flag
{
	BYTE	finger		:1;
	BYTE	voice		:1;
	BYTE	password	:1;
	BYTE	card		:1;
	BYTE    cardid      :1;
	BYTE    operation   :1;
	BYTE	identify	:1;
	BYTE	admin		:1;
};

struct Security_Level
{
	BYTE	verify		:4;
	BYTE	identify	:4;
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

struct User_Info
{
	long			id;
	User_Flag		uf;
	Security_Level	sl;
	BYTE            reserved[2];
	Time_Info		ti;
	Access_Date		ad;
	Access_Time		at;
	BYTE			pw[SIZE_PWD];
	BYTE			cn[SIZE_CARDNUM];
};

struct User_Info_Ex
{
	BYTE			un[16];
	BYTE			rs[12];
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

// Define Config Data
struct Server_Config
{
	long	maxuser;			// One Terminal Max User
	long	minvid;				// Min Visitor ID
	long	maxvid;				// Max Visitor ID
	long    tsockport;          // Terminal socket port
	long    csockport;          // Client socket port
	long    polltime;           // polling time
	BYTE	fpnum;				// Finger Printer Regist Number
	BYTE	autodn;				// Auto Download Flag
	BYTE	dntime[2];			// Download Time([0]:Hour, [1]:Min)
	BYTE	autoup;				// Auto Upload Flag
	BYTE	groupid;			// Group Id Edit Size
	BYTE	gateid;				// Gate Id Edit Size
	BYTE	userid;				// User Id Edit Size
	BYTE	passwd;				// Password Edit Size
	BYTE	attend;				// User Add Only With Time_Attend Process
	BYTE    serverip[20];       // Server IP
	BYTE    savemode[2];		// Would you like to save only the verified log data?
};

struct Client_Config
{
	int		maxSearchNum;		// Max Search Num
	int		maxListNum;			// Max List Num
	long	alarmTime;			// Alarm Time
	int		maxpopup;
	int		closetime;
	int		popupsize;
	char	svrip[20];			// Server Ip Address
	BYTE	cid;				// Client Id
	BYTE	masterLogon;		// Master Logon Flag
	BYTE	masterLevel;		// Master Certify Level
	BYTE	systray;			// Systray flag
	BYTE	sameid;				// Visitor Same ID Flag
	BYTE	autoid;				// Auto Create ID
	BYTE	regDevice;			// FP Input Device
	BYTE	searchType;			// Search Type
	BYTE	disconnectAlarm;	// Terminal Disconnection Alarm
	BYTE	certifyAlarm;		// Certify Fail Alarm
	BYTE	opendoorAlarm;		// Long Time Open Door Alarm
	char	waveFile[128];		// Alarm Wave File Path
	char	reportFile[128];	// Report Exe File Path
	char	font[128];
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

typedef enum AUDITLOG_MENU
{
	AME_USER,		
	AME_VISITOR,		
	AME_MANAGER,		
	AME_TERMINAL,		
	AME_GROUP,		
	AME_DELETE,
	AME_TERMINAL_SET,
	AME_SERVER_SET
};

typedef enum AUDITLOG_MODE
{
	AMO_ADD,		
	AMO_DELETE,		
	AMO_MODIFY,		
};

struct System_Config
{
	char	strODBCName[30];
	char	strUserId[30];
	char	strUserPassword[30];

	char	strDestODBCName[30];
	char	strDestUserId[30];
	char	strDestUserPassword[30];
};


#endif