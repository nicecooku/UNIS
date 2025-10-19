///////////////////////////////////////////////////////////////////////////////
// PreDefine.h
#ifndef _PREDEFINE_
#define _PREDEFINE_

#define SIZE_APP_VERSION	64

#define UM_SOCKET_THREAD		(WM_USER + 11)

#define MAX_SOCKETBUFSIZE		21000	// Buffer Size

#define TIMER_CHECK_PROC		1
#define CHECK_PROC_TIME			5000


// 연동형 MDB에 대해서만 리스트 남겨 동일 연동형 MDB를 하나로 연결시킴(독립형은 리스트에 남기지 않음 ==> Socket과 생명을 같이함)
struct mdbItem
{
	char	dsnName[129];
	char	dsnId[129];
	char	dsnPwd[129];
	HDBC	hDbc;
	CRITICAL_SECTION	cs;
};

#endif