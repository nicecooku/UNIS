///////////////////////////////////////////////////////////////////////////////
// PreDefine.h
#ifndef _PREDEFINE_
#define _PREDEFINE_


// Define JOB
#define JOB_READY			0
#define JOB_START			1
#define JOB_STOP			2

#define	LEN_HEADER			32


#define GCS_SERVICE_STATUS	0

#define WATCHDOG_INI		"ServiceManager"
#define DBCHANGE_RESTART	"All_Service_Restart"

#define TIME_WATCH_DOG_SEC	5	//1->5


#define TIMER_UNIS_STATUS	11
#define TIMER_UDB_STATUS	12
#define TIMER_CMD_STATUS	13
#define TIMER_WORK_STATUS	14
#define TIMER_CHECK_PROC	15

//60초동안 아무런 갱신 없을시 holding 간주.
#define	TIMEOUT_UNIS_MESSAGE	12		// 1분 Holding시 일단 메세지 기록해 둠
#define	TIMEOUT_UDB_MESSAGE		12		// 30c초 Holding시 일단 메세지 기록해 둠
#define TIMEOUT_CMD_MESSAGE		12
#define TIMEOUT_WORK_MESSAGE	12

//5초에 한번 루프 돌기 때문에 60 => 5분.
#define	TIMEOUT_UNIS_HOLDING	60		// 5분 Holding시 Restart 
#define	TIMEOUT_UDB_HOLDING		60		// 5분 Holding시 Restart
#define TIMEOUT_CMD_HOLDING		60		// 5분 Holding시 Restart
#define TIMEOUT_WORK_HOLDING	60		// 5분 Holding시 Restart

#define	TIMEOUT_START_ERROR		180		// 3분 이내 Start
#define	TIMEOUT_STOP_ERROR		180		// 3분 이내 Stop



// SOCKET MESSAGE 
#define WM_SERVER_INITIALIZE	WM_USER+1
#define WM_WINSOCK_TERMINAL		WM_USER+2
#define WM_WINSOCK_CLIENT		WM_USER+3
#define WM_THREAD_REQUEST		WM_USER+4
#define WM_RELOAD_MEMORYPOOL	WM_USER+5
#define WM_NVR					WM_USER+6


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

#define MAX_SOCKETBUFSIZE	21000	// Buffer Size


typedef struct arg
{
	int argc;
	LPTSTR argv[2];
	HWND hWnd;
} ARG;

#endif

