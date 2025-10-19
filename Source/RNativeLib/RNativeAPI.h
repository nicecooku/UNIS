
#ifndef _RNATIVE_API_H_INCLUDED
#define _RNATIVE_API_H_INCLUDED

#include "PreDef.h"

#ifdef WIN32
   #define RNativeAPI   __stdcall
#else /* (!WIN32) */
   #define RNativeAPI
#endif

////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
// 콜백함수
typedef UINT  (RNativeAPI * RNativeAPI_CALLBACK_SOCKET_SEND) (UINT wParam, UINT lParam);	// Socket Send to C# Frame


// View Request to C# View
// View = VIEW_INITMENU ~
typedef UINT  (RNativeAPI * RNativeAPI_CALLBACK_VIEW_REQUEST) (UINT ViewID, char* ViewFuncName, UINT wParam, UINT lParam);	


// Notify to C# Frame
// Class = JOB_CLASS_CONFIG ~
// Proc = JOB_PROC_READY ~
typedef UINT  (RNativeAPI * RNativeAPI_CALLBACK_NOTIFY) (UINT Class, UINT Proc, UINT wParam, UINT lParam);				

// (현재는 사용하지 않음) 콜백 사용 시 사용
UINT RNativeAPI RNativeAPI_SetCallbackFunc(IN RNativeAPI_CALLBACK_SOCKET_SEND CallbackSend,
								IN RNativeAPI_CALLBACK_VIEW_REQUEST CallbackViewRequest,
								IN RNativeAPI_CALLBACK_NOTIFY CallbackNotify);


// System Config를 설정한다.
UINT RNativeAPI RNativeAPI_SetSystemConfig(IN BYTE* pSysConfig, IN int Length);

// UDB 연결 및 해제
UINT RNativeAPI RNativeAPI_UDBConnect(IN LPCSTR pOdbcName, IN LPCSTR pLogonID, IN LPCSTR pLogonPW);
UINT RNativeAPI RNativeAPI_UDBDisconnect();

// 근태 관련
UINT RNativeAPI RNativeAPI_SetProcResultEnv(IN LPCSTR Period1, IN LPCSTR Period2);
UINT RNativeAPI RNativeAPI_ProcResultOneEmployee(IN BYTE* pEmpInfo, IN BOOL fIgnore);
UINT RNativeAPI RNativeAPI_ProcSummaryOneEmploye(IN BYTE* pEmpInfo, IN LPCSTR sumDate, IN BOOL fIgnore);
UINT RNativeAPI RNativeAPI_ProcWorkTimeForModify(IN BYTE* pEmpInfo, IN LPCSTR strDate, IN long inTime, IN BOOL fIgnore);

// Code Name List 
UINT RNativeAPI RNativeAPI_CreateAllCodeNameList();
void RNativeAPI RNativeAPI_RemoveAllCodeNameList();
UINT RNativeAPI RNativeAPI_CreateCodeNameList(IN LPCSTR tName, IN BYTE cnType = CNTYPE_DEFAULT);
void RNativeAPI RNativeAPI_RemoveCodeNameList(IN BYTE cnType);

// Utility
UINT RNativeAPI RNativeAPI_EncrytoString(char* pDest, IN LPCSTR pSour);
UINT RNativeAPI RNativeAPI_DecrytoString(char* pDest, IN LPCSTR pSour);
UINT RNativeAPI RNativeAPI_SeedEncrypt(BYTE* pDest);
UINT RNativeAPI RNativeAPI_SeedDecrypt(byte* pDest);

////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
#endif