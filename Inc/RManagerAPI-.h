
#ifndef _RMANAGER_API_H_INCLUDED
#define _RMANAGER_API_H_INCLUDED


#ifdef WIN32
   #define RMGRAPI   __stdcall
#else /* (!WIN32) */
   #define RMGRAPI
#endif

////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
// 콜백함수
	typedef UINT  (RMGRAPI * RMGRAPI_CALLBACK_SOCKET_SEND) (char* pSendBuf, UINT SendLen);	// Socket Send to C# Frame
	

	// View Request to C# View
	// View = VIEW_INITMENU ~
	typedef UINT  (RMGRAPI * RMGRAPI_CALLBACK_VIEW_REQUEST) (UINT ViewID, char* ViewFuncName, UINT wParam, UINT lParam);	


	// Notify to C# Frame
	// Class = JOB_CLASS_CONFIG ~
	// Proc = JOB_PROC_READY ~
	typedef UINT  (RMGRAPI * RMGRAPI_CALLBACK_NOTIFY) (UINT Class, UINT Proc, UINT wParam, UINT lParam);				

////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
// Export 함수
	UINT RMGRAPI RMGRAPI_Initialize(IN RMGRAPI_CALLBACK_SOCKET_SEND CallbackSend,
		IN RMGRAPI_CALLBACK_VIEW_REQUEST CallbackViewRequest,
		IN RMGRAPI_CALLBACK_NOTIFY CallbackNotify);

	UINT RMGRAPI RMGRAPI_SocketReceive(IN BYTE* pRecvBuf, IN UINT nRecvLen);

	UINT RMGRAPI RMGRAPI_RegAntipassbackDlg();

	UINT RMGRAPI RMGRAPI_InfoEmployeDlg(UINT JobProc, UINT UserID); // JOB_PROC_MODIFY 참조

	UINT RMGRAPI RMGRAPI_SetOptionDlg();

////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
// For Testing
	

#endif