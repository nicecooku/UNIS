///////////////////////////////////////////////////////////////////////////////
// PreDefine.h
#ifndef _PREDEFINE_H_
#define _PREDEFINE_H_

// Define JOB
#define JOB_READY			0
#define JOB_START			1
#define JOB_STOP			2

// Define Timer
#define TIMER_UNIS_STATUS	10
#define TIMER_UDB_STATUS	11

#define	TIMEOUT_UNIS_MESSAGE	60		// 1분 Holding시 일단 메세지 기록해 둠
#define	TIMEOUT_UDB_MESSAGE		30		// 30c초 Holding시 일단 메세지 기록해 둠

#define	TIMEOUT_UNIS_HOLDING	300		// 5분 Holding시 Restart
#define	TIMEOUT_UDB_HOLDING		300		// 5분 Holding시 Restart

#define	TIMEOUT_START_ERROR		180		// 3분 이내 Start
#define	TIMEOUT_STOP_ERROR		180		// 3분 이내 Stop

// Text Define
#define TXT_MSG_OUTMEMORY		"The system is out of memory or resources"
#define TXT_MSG_INVALID			"The .EXE file is invalid"
#define TXT_MSG_FILENOT			"The specified file was not found"
#define TXT_MSG_PATHNOT			"The specified path was not found"
#define TXT_MSG_LOADFAIL		"Load library failed (KERNEL32.DLL)"
#define TXT_MSG_EXIT			"Do you want to exit?"
#define TXT_SVR_NOT_INSTALL		"Server is not installed."
#define TXT_SVR_RUNNING			"Server is running."
#define TXT_SVR_NOT_RUNNING		"Server is not running."
#define	TXT_SVR_STOPPING		"Server is stopping."
#define TXT_SVR_STARTING		"Server is starting."
#define	TXT_SVR_CONTINUE		"Server pending is continue"
#define	TXT_SVR_PAUSE			"Server pending is pause."
#define	TXT_SVR_PAUSED			"Server is paused."

#endif