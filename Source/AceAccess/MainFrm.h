// MainFrm.h : interface of the CMainFrame class
//
/////////////////////////////////////////////////////////////////////////////

#if !defined(AFX_MAINFRM_H__05F1849F_5C8D_419A_AA56_5B68EF8C8C60__INCLUDED_)
#define AFX_MAINFRM_H__05F1849F_5C8D_419A_AA56_5B68EF8C8C60__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

#include "GuiFrameWnd.h"
#include "GuiSplitterWnd.h"
#include "ListCtrlEx.h"
#include "SystemTray.h"
#include "PopupPictureDlg.h"
#include "PopupIntroDlg.h"
#include "FindItemDlg.h"

#include "CCTVEventRecDlg.h"

#ifdef _NVR
	#include "../Common/Nvr/UnionNvcApi.h"	//클라이언트
#endif

#define UM_MESSAGEBOX	(WM_USER+555)

class CMainFrame : public CGuiFrameWnd
{
	
protected: // create from serialization only
	CMainFrame();
	DECLARE_DYNCREATE(CMainFrame)

// Attributes
public:

	CGuiSplitterWnd	m_wndSplitter;
	CSystemTray*	m_TrayIcon;
	CDialog*		m_pTopDlg;
	BYTE			m_DlgFlag;
	BOOL            m_bTray;
	CWinThread *	m_pSessionThread;
	CPopupPictureDlg*	m_pSavedPicDlg;
	CFindItemDlg*		m_pFindItemDlg;	
	

#ifdef _NVR		//CCTV Live
	CCCTVEventRecDlg*	m_pCCTVEventRecDlg;	//hwang
	CUnionNvcApi		m_ClientApi;
	BOOL				m_IsNvrRun;
	BOOL				m_IsNvrLicense;
	// NVR Functions
	void SetOSDText(BYTE obj, int ch, int idx, int x, int y, LPSTR txt, COLORREF txtColor);
	BOOL CheckNvrLicense(NVR_LICENSE_INFO& License);
	void ShowCCTVRecViewer(int nTid, int nYear, int nMonth, int nDay, int nHour, int nMinute, int nSecond);

#endif //_NVR

	bool				m_bPrintPreview;
	CSingleDocTemplate* m_pTemplate;

	char				m_szMovieDir[MAX_CHANNEL][MAX_PATH+1];
	char				m_szMoviePath[MAX_CHANNEL][MAX_PATH+1];
	long				m_mvSize[MAX_CHANNEL];
	int					m_viewIndex[VIEW_COUNT];
	long				m_rcvBlock;
	// PeopleCount ROI
	CPtrList			m_ImageLoadTerminalList;
	int					m_nCompleteCount;
	bool				m_bIsImageDownload;
	// End PeopleCount ROI


// Operations
public:
	HMENU MakeMenu(WORD nMenuID);
	void SetStyle(UINT guiStyle);
	void CreateChildView();
	void ShowInitView(UINT viewID);
	void ChangeView(UINT viewID);
	void ExitRoutine();
	bool ExcuteLogonProcess();
	void MoveTrayicon();
	void ChangeClientTitle();
	void SendRequireTerminalInfo();
	void SendRequireClientInfo();
	void UpdateRegistCode(long jobClass, long jobType, LPCSTR jobCode);
	void ConnectServer();
	void DisconnectServer();

	// START PEOPLECOUNT
	BOOL RequestMoiveToIBox(IBOX_MOVIE_INFO* pmvInfo);
	BOOL RequestPictureToIBox(int terminalID);
	BOOL RequestPictureToIBox(int terminalID, int channelID);
	void RequestPictureToIBox(CPtrList* terminalList);
	void RequestPeopleCountUpdate(int terminalID);
	void RequestROICountUpdate(int terminalID);
	void CheckRequestPictureToIBox();
	// END PEOPLECOUNT


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CMainFrame)
	public:
	virtual BOOL PreCreateWindow(CREATESTRUCT& cs);
	virtual BOOL DestroyWindow();
	protected:
	virtual BOOL OnCreateClient(LPCREATESTRUCT lpcs, CCreateContext* pContext);
	//}}AFX_VIRTUAL

// Implementation
public:
	void GetPrePost(int nTid, int *nCh1, int *nCh2, int *nCh3, int *nCh4, int *nPre, int *nPost);

	BOOL RequestPictureToServer(CListCtrlEx& ListCtrl, int nItem,  char* pszListName);
	virtual ~CMainFrame();
#ifdef _DEBUG
	virtual void AssertValid() const;
	virtual void Dump(CDumpContext& dc) const;
#endif

protected:  // control bar embedded members

// Generated message map functions
protected:
	//{{AFX_MSG(CMainFrame)
	afx_msg LRESULT OnSocketClose(BYTE* rcvBuf, long rcvLen);
	afx_msg LRESULT OnSocketReceive(BYTE* rcvBuf, long rcvLen);
	afx_msg int OnCreate(LPCREATESTRUCT lpCreateStruct);
	afx_msg void OnSysColorChange();
	afx_msg void OnClose();
	afx_msg void OnMenuTrayicon();
	afx_msg void OnMenuActive();
	afx_msg void OnMenuSetterminal();
	afx_msg void OnMenuFwDownload();
	afx_msg void OnMenuUserDownload();
	afx_msg void OnMasterModify();
	afx_msg void OnSetAdmin();
	afx_msg void OnRegHoliday();
	afx_msg void OnRegAuthority();
	afx_msg void OnSizing(UINT fwSide, LPRECT pRect);
	afx_msg void OnEmployeInsert();
	afx_msg void OnVisitorInsert();
	afx_msg void OnTerminalInsert();
	afx_msg void OnEmployeDelete();
	afx_msg void OnTerminalDelete();
	afx_msg void OnVisitorDelete();
	afx_msg void OnMonitorInitial();
	afx_msg void OnSetCardLayout();
	afx_msg void OnCreateFpCard();
	afx_msg void OnResultSearch();
	afx_msg void OnClientLog();
	afx_msg void OnMenuACTimezone();
	afx_msg void OnMenuACAccessTime();
	afx_msg void OnMenuACAccessArea();
	afx_msg void OnMenuACAccessGroup();
	afx_msg void OnMenuACDelete();
	afx_msg void OnMenuACDownload();
	afx_msg void OnFilePrintPreview();
	afx_msg void OnFilePrintSetup();
	afx_msg void OnTerminalEmploye();
	afx_msg void OnFilePrint();
	afx_msg void OnRegAntipassback();
	afx_msg void OnSetNecessityField();
	afx_msg void OnRegCompanyInfo();
	afx_msg void OnMenuLogManagement();
	afx_msg void OnExit();
	afx_msg void OnSavedPictureWindowClosed(WPARAM wParam, LPARAM lParam);
	afx_msg void OnMenuDbBackup();
	afx_msg void OnMapSetTerminal();
	afx_msg void OnMapSetDrawing();
	afx_msg void OnMenuSetOption();
	afx_msg void OnNoticeSend();
	afx_msg void OnMenuImportUser();
	afx_msg void OnMenuSetPrintPage();
	afx_msg void OnMenuDataQuery();
	afx_msg void OnMenuSearchUser();
	afx_msg void OnSetWiegandIn();
	afx_msg void OnSetWiegandOut();
	afx_msg void OnMenuWorkingTimeDownload();
	afx_msg void OnMapEventLog();
	afx_msg void OnMenuImportLog();
	afx_msg void OnMenuProgramHelp();
	afx_msg void OnRegPayMoney();
	afx_msg void OnRegWorkType();
	afx_msg void OnRegWorkShift();
	afx_msg void OnSetEmployeWork();
	afx_msg void OnSetSpecialShift();
	afx_msg void OnExecWorkProcess();
	afx_msg void OnModifyWorkResult();
	afx_msg void OnOutputPeriodResult();
	afx_msg void OnOutputPersonResult();
	afx_msg void OnOutputWorkState();
	afx_msg void OnExecWorkSummary();
	afx_msg void OnOutputPeriodSummary();
	afx_msg void OnOutputPersonSummary();
	afx_msg void OnModifyWorkSummary();
	afx_msg void OnOutputExceptRecord();
	afx_msg void OnMenuGroupShiftSettins();
	afx_msg void OnTransWorkResult();
	afx_msg void OnCompareLog();
	afx_msg void OnMenuAppLink();
	afx_msg void OnEmergencyRelease();
	afx_msg void OnUserFileDownload();
	afx_msg void OnMakeLogFile();
	afx_msg void OnMergeLogFile();
	afx_msg void OnBlacklistDelete();
	afx_msg void OnAccessShiftSchedule();
	afx_msg void OnOutputMealHistory();
	afx_msg void OnMenuSetMealpay();
	afx_msg void OnOutputMealPost();
	afx_msg void OnMealAddCode();
	afx_msg void OnMealAddMealcode();
	afx_msg void OnTimer(UINT nIDEvent);
	afx_msg void OnRegCenter();
	afx_msg void OnClockManager();
	afx_msg void OnBranchUser();
	afx_msg void OnInactiveUser();
	afx_msg void OnSearchMethodEmploye();
	afx_msg void OnExternalControl();
	afx_msg void OnSearchMethodVisitor();
	afx_msg void OnBlacklistDownload();
	afx_msg void OnSetTerminalShutdown();
	afx_msg void OnReleaseTerminalShutdown();
	afx_msg void OnSetRegionAdmin();
	afx_msg void OnOutputMealPerson();
	afx_msg void OnSynchCenter();
#ifdef _NVR
	afx_msg void OnCCTVLiveConfig();
	afx_msg void OnCCTVLiveImageDB();
	afx_msg void OnCCTVLiveFullRec();
	afx_msg void OnCCTVRecViewerClosed(WPARAM wParam, LPARAM lParam);
#endif	//_NVR

	//DVR
	afx_msg void OnDVRConfig();
	//~DVR
	afx_msg void OnSetDatabaseConfig();
	//MobileKey
	afx_msg void OnSetMobileKey();
	afx_msg void OnMobilekeyBatch();
	//~MobileKey

	//}}AFX_MSG
	afx_msg void OnToolFoldOpen(UINT wParam, LONG lParam);
	afx_msg void OnMessageBox(UINT wParam, LONG lParam);
	DECLARE_MESSAGE_MAP()
private:
	BOOL ExecwmPlayerProc(long nChannel);
	int  KillwmPlayerProc(void);
};

/////////////////////////////////////////////////////////////////////////////

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_MAINFRM_H__05F1849F_5C8D_419A_AA56_5B68EF8C8C60__INCLUDED_)


