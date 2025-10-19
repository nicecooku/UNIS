
#ifndef _RMANAGER_API_H_INCLUDED
#define _RMANAGER_API_H_INCLUDED


#ifdef WIN32
   #define RMGRAPI   __stdcall
#else /* (!WIN32) */
   #define RMGRAPI
#endif

////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
// 콜백함수
	typedef UINT  (RMGRAPI * RMGRAPI_CALLBACK_SOCKET_SEND) (UINT wParam, UINT lParam);	// Socket Send to C# Frame
	

	// View Request to C# View
	// View = VIEW_INITMENU ~
	typedef UINT  (RMGRAPI * RMGRAPI_CALLBACK_VIEW_REQUEST) (UINT ViewID, char* ViewFuncName, UINT wParam, UINT lParam);	


	// Notify to C# Frame
	// Class = JOB_CLASS_CONFIG ~
	// Proc = JOB_PROC_READY ~
	typedef UINT  (RMGRAPI * RMGRAPI_CALLBACK_NOTIFY) (UINT Class, UINT Proc, UINT wParam, UINT lParam);				

	UINT RMGRAPI RMGRAPI_Initialize(IN RMGRAPI_CALLBACK_SOCKET_SEND CallbackSend,
		IN RMGRAPI_CALLBACK_VIEW_REQUEST CallbackViewRequest,
		IN RMGRAPI_CALLBACK_NOTIFY CallbackNotify);

////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
// Export 함수수
	UINT RMGRAPI RMGRAPI_SocketReceive(IN BYTE* pRecvBuf, IN UINT nRecvLen);
 	UINT RMGRAPI RMGRAPI_RegAntipassbackDlg();
// 	UINT RMGRAPI RMGRAPI_InfoEmployeDlg(UINT JobProc, UINT UserID); // JOB_PROC_MODIFY 참조
// 	UINT RMGRAPI RMGRAPI_SetOptionDlg();
// 	UINT RMGRAPI RMGRAPI_SetTimeZoneDlg(UINT JobProc, CString strCode);
// 	UINT RMGRAPI RMGRAPI_SetAccessTimeDlg(UINT JobProc, CString strCode);

	UINT RMGRAPI RMGRAPI_ExecWorkProcessDlg();
	UINT RMGRAPI RMGRAPI_ExecWorkSummaryDlg();
	UINT RMGRAPI RMGRAPI_SetSpecialShiftDlg();
	UINT RMGRAPI RMGRAPI_ModifyWorkResultDlg();
	UINT RMGRAPI RMGRAPI_ModifyWorkSummaryDlg();

	UINT RMGRAPI RMGRAPI_INIT(int nLan, byte * ipBuff, int port);
	UINT RMGRAPI RMGRAPI_EXIT();
	
////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
// For Testing
	UINT RMGRAPI RMGRAPI_CallbackTest(RMGRAPI_CALLBACK_SOCKET_SEND CallbackSend);
	UINT RMGRAPI RMGRAPI_EventTest(UINT hWnd);

	UINT RMGRAPI RMGRAPI_EncrytoString(char* pDest, LPCSTR pSour);
	UINT RMGRAPI RMGRAPI_DecrytoString(char* pDest, LPCSTR pSour);

	UINT RMGRAPI RMGRAPI_SeedEncrypt(byte* pDest);
	UINT RMGRAPI RMGRAPI_SeedDecrypt(byte* pDest);

#endif