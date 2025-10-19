#if !defined(AFX_MAINFRAME_H__FE9B5C96_C049_11D4_BB24_0048543B2090__INCLUDED_)
#define AFX_MAINFRAME_H__FE9B5C96_C049_11D4_BB24_0048543B2090__INCLUDED_


#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// MainFrame.h : header file

#define _CHECKSUM

#include "Predefine.h"
#include "../../inc/CommonDefine.h"
#include "../Common/TimeZoneInformation/TimeZoneInformation.h"
#include "../Common/SMTP/Base64.h"
#include "DDNSSocket.h"



class CTerminalSocket;
class CTerminalSocketPool;
class CClientSocket;
class CClientSocketPool;
class CAuthThread;
class CCmdDownThread;
class CNTServiceThread;
class CWorkerThread;
class CLogThread;
//class CTrafficThread;
class CUDBClient;
class CUser;
class CRFID;
class CTerminal;
class CAccessCtrl;
class CAccessGroupShift;
class CBranch;
class CDDNSSocket;
class CMobileKeyProcessor;
/////////////////////////////////////////////////////////////////////////////
// CMainFrame frame

class CMainFrame : public CFrameWnd
{
	DECLARE_DYNCREATE(CMainFrame)

protected:

// Attributes
public:
	CMainFrame();           
	
#ifdef _NVR	//hwang: NVRServer
	UNIONCONFIG			m_NvrConfig;
	int					m_nNvrDevice;
	DEVICEINFO			m_NvrDevice[10];
#endif
	void RefreshNvrConfig(long ChannelID, int Proc);	



	void GetMacAddr(BYTE* pbMacAddr);

	ARG		m_Arg;
	bool	bStopProcess; // 모든 작업을 중단시도함

	CTerminalSocketPool*	m_pTerminalPool;
	CClientSocketPool*		m_pClientPool;

#ifdef _NVR	//hwang
	CClientSocket *			m_pNVRSocket;
#endif

	bool		m_fInitializeServer;
	bool		bCheckThread; // DB Check Tread 감지함
	BYTE         m_ipSvr[4];
	SOCKET		 m_tSocket;
	SOCKET		 m_cSocket;
	float        m_dwAVGtime; // 평균 처리시간
	UINT         m_uCancel;
	UINT         m_uSuccess;
	UINT         m_uFail;
	UINT         m_uTimeout;
	DWORD		 m_dwPlatformId;
	DWORD		 m_nWorker;
	
	CAuthThread*		m_pAuthThread;
	CWorkerThread*		m_pWorkerThread;
	CCmdDownThread*		m_pCmdDownThread;
	CNTServiceThread*	m_pNTServiceThread;
//	CTrafficThread*		m_pTrafficThread; // for PeopleCount

	CRFID*				m_pRFID;
	CUser*				m_pUser;
	CTerminal*			m_pTerminal;
	CAccessCtrl*	    m_pAccessCtrl;
	CAccessGroupShift*	m_pAccessGroupShift;
	CBranch*			m_pBranch;

	HANDLE			m_hNTServiceEvent;
	HANDLE			m_hAuthEvent;
	HANDLE			m_hLogWaitEvent;
	HANDLE			m_hWorkerEvents[MAX_EVENT_OBJ]; // 0=Log, 1=Connctions
//	HANDLE			m_hTrafficeEvent;

	
	UCBioAPI_HANDLE	m_hUCBioAPI;
	UCBioAPI_HANDLE	m_hUCBioAPIForVerify;
	
	short			m_ClientIDs[MAX_CLIENT];	// Client ID 관리

	DWORD			m_dwLogCount;		// 로그 업로드 여부를 체크 하기 위함
	DWORD			m_dwManualUpload;	// 수동 로그 업로드를 체크 하기 위함
	
	HMODULE			m_hWELib;
	BOOL			m_bTerminate;
	DWORD			m_dwMAXCodePool;
	DWORD			m_dwMAXTemplatePool;
	DWORD			m_dwMAXTerminalPool;
	DWORD			m_dwMAXUserPool;
	long			m_nCmdIndex;

	CTimeZoneInformation m_objTzi;

	BOOL			m_fTerminalServer;	// Terminal Server 동작 상태 (TRUE/FALSE)
	BOOL			m_fClientServer;	// Client Server 동작 상태 (TRUE/FALSE)
	
	long	idxTrans;
	UINT			m_nNvrCheck;


	
	CDDNSSocket*		m_pDDNSSock;
	BOOL				m_bDDNS;


//	//Mobile Key
	long				m_nFirstLogonTerminal;		//최초 로그온한 단말기 ID
	CMobileKeyProcessor	* m_pMobileKeyProcessor;
	USER_DATA *FindUserWithUUID(byte * pUUID);
	long CompareMobileKey(MATCH_INFO *mi, PK_NO_MODE_MKEY_INFO pMkeyInfo);
	BYTE UpdateImkeyInfo(long uid, LPCTSTR keyno, LPCTSTR period);
// Operations
public:


	BOOL SetRegKey();
	DWORD GetOsVersion(void);

	void DestroyObjects(void);
	void InitiallizeMemoryPools(void);
	BOOL IsVisitor(long UID);
	BOOL IsValidTerminal(long UID);
	USER_DATA* FindUserWithRFID(char* pszRFID, DWORD dwRFIDLen);
	USER_DATA* FindUserWithUID(long UID);
	short GetNextClientId(void);

	long CompareRFID(char* pszRFID);
	long CompareRFIDWithUserID(long UserID, char* pszRFID);
	long ComparePassword(long UserID, char* pszPassword);
	long CheckDuressPassword(long UserID, char* pszPassword);
	
	// Verify & Identify managemnet functions
	MATCH_INFO * GetNextVerifyObject(void);
	void AllDeleteVerifyObject(void);

	// Log management functions
	LOGDATA_REQUEST* GetNextLogReqObject(void);
	BOOL AddLogReqObject(long tid, SOCKET s);
	BOOL RemoveLogReqObject(long tid);

	// Socket management functions
	void ParsingPacket(BYTE * pPacket, BYTE * buf, long nLen);
	void TerminalDisconnectProc(CTerminalSocket* pObject);
	long SendPacketGetLogCount(SOCKET hSocket, long gid);
	void SendResultToClient(SYSTEMTIME *, MATCH_INFO *, BYTE);
	void SendMatchedResult(PK_LOG_DATA_30 * LogData30, MATCH_INFO* mi);

	DWORD DBInsertAccessLog(PK_LOG_DATA_30* pLogData);
	DWORD DBInsertAuditLog(PK_LOG_DATA_30* pLogData);

	bool ChangeUserInfo(DWORD dwJob, long UserID, CHANGED_USERDATA_PROPERTY_1* up1, CHANGED_USERDATA_PROPERTY_2* up2, DWORD * dwImkeyStatus = NULL);
	BOOL ChangeTerminalInfo(DWORD dwJob, long TerminalID);

	
private:
	// Thread management functions
	void CreateThreads(void);
	void TerminateThreads(void);
	
	void DeleteMemoryPools(void);
	BOOL LoadWSEngineLibrary(void);
	BOOL RegNvrLicenseKey(int Period);
	
	
public:
// #ifdef _CMD_PROCESS	//2015-12-10	황덕하
// 	void UpdateUserToCmdProcess(long nState, USER_DATA *pUserData);
// #endif	//_CMD_PROCESS

	BOOL CheckImageDB();
	void ScanDiskInfo(__int64 & i64TotalBytes, __int64 & i64FreeBytes);	//hwang
	long GetMealType(long uid, char * time);
	void GetStatsDateForMeal(long pUid, long pMealType, char* pMealDate, char* pMealTime, char* pStatsDate);

	long IsValidMeal(long nUserID, char* szDate, char* szTime, BYTE* mealType, long nResult);
	bool DBSaveMealLogToUNIS_Main(long nTid, BYTE bLogType, PK_LOG_DATA_30* LogData30);
	
	BOOL GetNativeTime(long TerminalID, TIME_INFO* ti, TIME_ZONE_INFORMATION* ptziNative = NULL);
	BOOL GetNativeTime(long TerminalID, SYSTEMTIME* st);
	BOOL CheckBlackList(USER_DATA* pUserData);
	bool PictureSaveProcess(LPCSTR sDate, LPCSTR sTime, long nTid, long nUid, long nIsPicture, BYTE *pPicture);
	bool DBSaveAccessLogToUNIS_Main(LPCSTR sDate, LPCSTR sTime, long nTid, long nUid, LPCSTR sName, LPCSTR sUnique, LPCSTR sOffice, LPCSTR sPost,
								LPCSTR sCard, long nType, long nMode, long nMatch, long nResult, long nIsPicture, long nEtc, long nJobCode, BYTE *pPicture, LOG_PROPERTY lp, long nDevice, long nOverCount=0, LPCSTR sRecordName=_T(""), long *pRetValue = NULL, char *pAttTime = NULL, LONG* pchFlag=NULL, BYTE * pLogData30 = NULL);
	bool DBSaveAccessLogToUNIS_Enter(LPCSTR sDate, LPCSTR sTime, long nTid, long nUid, LPCSTR sName, LPCSTR sUnique, LPCSTR sOffice, LPCSTR sPost,
								LPCSTR sCard, long nType, long nMode, long nMatch, long nResult, long nIsPicture, long nEtc, BYTE *pPicture);
	bool DBSaveAccessLogToUNIS_Temp(LPCSTR sDate, LPCSTR sTime, long nTid, long nUid, LPCSTR sName, LPCSTR sUnique, LPCSTR sOffice, LPCSTR sPost,
								LPCSTR sCard, long nType, long nMode, long nMatch, long nResult, long nIsPicture, long nEtc, long nJobCode, LOG_PROPERTY lp, long nDevice, long OverCount, LPCSTR sRecordName=_T(""), LONG* pchFlag=NULL);
	bool WritePictureProc(long tid, BYTE *pBuffer);

	BOOL CheckAccessGroupShift(SYSTEMTIME* st, char* pBeforeGroup, char* pAfterGroup);
	void AllocAccessGroupShiftData();
	BOOL TerminalServerStart(void);
	BOOL ClientServerStart(void);
	BOOL TerminalServerStop(void);
	BOOL ClientServerStop(void);

#ifdef _NVR	//hwang
	BOOL NVRServerStart(void);
	BOOL NVRServerStop(void);
	BOOL			m_fNVRServer;	// Client Server 동작 상태 (TRUE/FALSE)

#endif	//~hwang

	BOOL CheckTimezone(char* pszCode, MATCH_INFO* pMatchInfo, USER_DATA* pUserData, AUTH_PROPERTY *pZoneProperty);
	int  CheckAccessPermission(MATCH_INFO* pMatchInfo, AUTH_PROPERTY *pZoneProperty);
	BOOL WritePictureFile(CString strPicName, BYTE* pPicData);
	BOOL FindPictureFromLocalDisk(CString strPicName);
	bool InitializeServer(void);
	void SetRFID(USER_DATA*);
	DWORD AllocUserData(void);
	DWORD AllocTerminal();
	DWORD AllocFingerprintData();
	DWORD AllocCardData();
	DWORD AllocAccessCtrl();
	DWORD AllocBranch();
	BOOL GetInitInfoFromIniFile(void);
	BOOL GetServerConfig(void);
	bool GetMailConfig(void);
	void RefreshMailConfig();
	void MailingProcess(long cid, long tid, long param1, long logClass, long logDetail, TIME_INFO ti, ALARM_DATA* acuAlarm=NULL);
	bool ProcessBlacklistAttemp(LPCSTR sDate, LPCSTR sTime, long tid, long uid, bool fAlarm);


	DWORD GetUserFinger(long UserID, long * IsWideChar, char * pTextFIR);
	// 안티패스백
	int CheckAntipassback(MATCH_INFO* pMatchInfo);
	BOOL UseAntipassback(long TerminalID, long PassbackLevel);
	BOOL UseAntipassbackForACU(long TerminalID, UINT ReaderID, ACU_PASSBACK* acuPassback);
	BOOL ChangeAnitpassbackStatus(long UserID, long TerminalID, CTerminalSocket *pTSock, LPCSTR logTime, ACU_PASSBACK* acuPassback=NULL);
	bool SavePassbackStatus(long UserID, LPCSTR pArea, LPCSTR strTime, LOG_PROPERTY* lp = NULL);
	bool UpdateAntipassbackForUpload(LPCSTR logTime, long tid, long uid, LOG_PROPERTY* lp = NULL);

	int  SaveTerminalAccessLog(long TerminalID, BYTE * pLog, DWORD dwLogCount, BYTE bLogType, BOOL IsPicture, LOG_PROPERTY lp, CTerminalSocket* pSocket = NULL, long *pRetValue = NULL, char *pAttTime = NULL);
	int  SaveTerminalAuditLog(long TerminalID, BYTE * pLog, long count);
#ifdef _PEOPLE_COUNT
	int SavePeopleCountLog(long TerminalID, PK_LOG_DATA_30* pLogData);
	
	int SavePeopleCountLog_Export(long TerminalID, char* pBranchCode, PK_LOG_DATA_30* pLogData);
	int SavePeopleCountLog_Export(void* pData);
#endif

	void MakeFastSearchDB(MATCH_INFO* pMatchInfo);
	bool SendToClientTerminalState(long cid, long tid, long param1, long logClass, long logDetail, bool saveFlag);
	bool SaveTerminalState(LPCSTR strTime, long tid, long uid, long logClass, long logDetail);

	bool SaveACUAlarm(long tid, ALARM_DATA data, int Type);
	bool SaveACUState(LPCSTR strTime, long tid, long uid, long TargetID, long logClass, long logDetail);
	bool SendToClientACUState(long cid, long tid, long param1, long TargetID, long logClass, long logDetail, bool saveFlag);
	bool SendToClientACUAlarm(long cid, long tid, ALARM_DATA data, long logClass, long logDetail);
	
	BOOL GetACUPassbackWithReaderID(long TerminalID, UINT ReaderID, ACU_PASSBACK* acuPassback);

	BOOL ConvertUserAuthValue();	//hwang : 인증수단 확장
// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CMainFrame)
	//}}AFX_VIRTUAL

// Implementation
protected:
	virtual ~CMainFrame();

	// Generated message map functions
	//{{AFX_MSG(CMainFrame)
	afx_msg LRESULT OnServerInitialize(WPARAM wParam, LPARAM lParam);
	afx_msg LRESULT OnWinSockTerminal(WPARAM wParam, LPARAM lParam);
	afx_msg LRESULT OnWinSockClient(WPARAM wParam, LPARAM lParam);
	afx_msg LRESULT OnNvrEngineMessage(WPARAM wParam, LPARAM lParam);
	afx_msg LRESULT OnThreadMessage(WPARAM wParam, LPARAM lParam);
	afx_msg LRESULT OnReloadMemoryPool(WPARAM wParam, LPARAM lParam);

	afx_msg int OnCreate(LPCREATESTRUCT lpCreateStruct);
	afx_msg void OnTimer(UINT nIDEvent);
	afx_msg void OnClose();
	afx_msg BOOL OnCopyData(CWnd* pWnd, COPYDATASTRUCT* pCopyDataStruct);
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};


/////////////////////////////////////////////////////////////////////////////

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_MAINFRAME_H__FE9B5C96_C049_11D4_BB24_0048543B2090__INCLUDED_)
