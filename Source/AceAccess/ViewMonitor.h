#if !defined(AFX_ViewMonitor_H__A04FA516_0545_11D4_9E94_0048546CD6C2__INCLUDED_)
#define AFX_ViewMonitor_H__A04FA516_0545_11D4_9E94_0048546CD6C2__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

#include "ListCtrlEx.h"
#include "PopupPictureDlg.h"
#include "PopupAlarmDlg.h"
#include "ACUDetailStatusDlg.h"
#include "StaticViewTitle.h"
#include "PreDef.h"


enum {
	MNT_TIME = 0,
	MNT_TERMINAL,
	MNT_USERID,
	MNT_USERNAME,
	MNT_UNIQUE,
	MNT_GROUP,
	MNT_CLASS,
	MNT_MODE,
	MNT_TYPE,
	MNT_RESULT,
	MNT_REMARK,
	MNT_OVERCOUNT,
};


enum {
	TSL_ICON = 0,
	TSL_TRAFFIC,
	TSL_TERMINAL,
	TSL_STATUS,
	TSL_IP,
	TSL_MACADDR,
	TSL_VERSION,
};

/////////////////////////////////////////////////////////////////////////////
// CViewMonitor form view

#ifndef __AFXEXT_H__
#include <afxext.h>
#endif

#include <Afxtempl.h>
#include "mcisound.h"

#define MAX_POPUP	51

#include "SplitterControl.h"
class CViewMonitor : public CFormView
{
	CSplitterControl m_splitterLeft, m_splitterCenter, m_splitterRight;
	void DoResize1(int delta);
	void DoResize2(int delta);
	void DoResize3(int delta);
public:
	int m_nPingTestTid;
	CViewMonitor();           // protected constructor used by dynamic creation
	DECLARE_DYNCREATE(CViewMonitor)
	void RefreshControls();
	void SortPopupWindow();
	void SortAlarmPopupWindow();
	void SetClientStatus(BYTE type, int clientID, long logonID, LPCSTR logonName, LPCSTR strIP,  LPCSTR strVer);
	bool IsGateNewVersion(char *id);
	bool IsGateConnection(char *id);
	void ResetColumn_Client();
	void ResetColumn_Terminal();
	void ResetColumn_Result();
	void ResetColumn_Event();
	void AddCertifyResult(int TerminalID, PK_LOG_DATA_30 * pLogData, byte* pPictureData, LPCSTR strTName, LPCSTR strUName, LPCSTR strUnique, LPCSTR strAccess, long nUserType);
	void UpdateCertifyResult(int TerminalID, PK_LOG_DATA_30 *pLogData, BYTE *pPictureData);
	bool ModifySignal(long tid, UINT state);
	bool ModifySignalForACU(long tid, UINT state, long logClass, long logDetail);
	void SingControl(long nItem, int nMode, long tid);
	void SetTerminalStatus(BYTE type, long gateId, char *gateName, UINT state, LPCSTR strIP,  LPCSTR strVer, LPCSTR strMacAddr=NULL);
	void StartAlarmProcess(LPCSTR strID, LPCSTR tname, LPCSTR strTime, LPCSTR strEvent, LPCSTR strRemark = "");
	void TerminalListSortTextItems(); 
	void InsertEventList(TIME_INFO tm, long tid, long uid, long log_class, long log_detail, char* pszEvent=NULL);

	//DVR
	void ExcuteDVRPlayer(int tid, int year, int month, int day, int hour, int minute, int second);
	//~DVR

// Form Data
public:
	CImageList		m_ImageList;	// for terminal list
	CImageList		m_ImageList2;	// for result list
	CImageList		m_ImageList3;	// for event list
	CImageList		m_ImageList4;	// for client list
	int				after_initial;
	bool			bAlarmStatus;
	long			buzzFreq, buzzDura, buzzTime;

	long			d_userid;
	char			d_name[128+1];
	char			d_unique[128+1];
	char			d_GroupCode[SIZE_CODE4+1];
	char			d_GroupName[SIZE_NAME+1];
	long			d_type;
	long			d_FnWork, d_FnMeal, d_FnSchool;
	BYTE			d_RegPicture[SIZE_PICTURE_BUFF];
	long			l_RegPicture;

	char			m_szFilePath[MAX_PATH+1];
	char			m_szFileName[MAX_PATH+1];
	CWinThread*		m_pPingThd;

	enum {
		EVL_TIME = 0,
		EVL_TERMINALID,
		EVL_TERMINALNAME,
		EVL_PARTITION,
		EVL_ACCOUNT,
		EVL_CLASS,
		EVL_EVENT,
		EVL_QUALIFIER,
		EVL_TARGETID,
		EVL_REMARK,
	};
	//{{AFX_DATA(CViewMonitor)
	enum { IDD = IDD_VIEW_MONITOR };
	CListCtrlEx	m_lcevent;
	CStatic	m_ctl_StResult;
	CStatic	m_ctl_StTerminal;
	CColorButton	m_btnResetColumn;
	CListCtrlEx	m_lcclient;
	CListCtrlEx	m_lcterminal;
	CListCtrlEx	m_lcresult;
	CStaticViewTitle	m_stViewTitle;
	//}}AFX_DATA

// Attributes
public:
	CStatusBar*		m_pWndStatusBar;
	int				m_index;
	
	CXPGroupBox		m_frame;
	CXPGroupBox		m_frmRecord;
	CXPGroupBox		m_frmTerminal;

	CPopupPictureDlg*	m_pPictureDlg[MAX_POPUP];
	CPopupAlarmDlg*		m_pAlarmDlg[MAX_POPUP];
	CACUDetailStatusDlg* m_pACUStatusDlg;

	int				m_nPopup;
	CList<int, int> m_pPopupTerminal;
// Operations
public:
	int GetAlarmIcon(long logClass, long logDetail);
	void DisplaySearchedPicture(int nItem);
	
// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CViewMonitor)
	public:
	virtual void OnInitialUpdate();
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	virtual LRESULT DefWindowProc(UINT message, WPARAM wParam, LPARAM lParam);
	//}}AFX_VIRTUAL

// Implementation
protected:
	virtual ~CViewMonitor();
#ifdef _DEBUG
	virtual void AssertValid() const;
	virtual void Dump(CDumpContext& dc) const;
#endif

	// Generated message map functions
	//{{AFX_MSG(CViewMonitor)
	afx_msg LRESULT OnSocketReceive(BYTE* rcvBuf, long rcvLen);
	afx_msg void OnSize(UINT nType, int cx, int cy);
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnDestroy();
	afx_msg void OnBtResetColumn();
	afx_msg void OnPictureWindowClosed(WPARAM wParam, LPARAM lParam);
	afx_msg void OnAlarmWindowClosed(WPARAM wParam, LPARAM lParam);
	afx_msg void OnPeopleWindowClosed(WPARAM wParam, LPARAM lParam);
	afx_msg void OnDblclkLcResult(NMHDR* pNMHDR, LRESULT* pResult);
	afx_msg void OnItemchangedLcResult(NMHDR* pNMHDR, LRESULT* pResult);
	afx_msg void OnClickLcResult(NMHDR* pNMHDR, LRESULT* pResult);
	afx_msg void OnRclickLcTerminal(NMHDR* pNMHDR, LRESULT* pResult);
	afx_msg void OnMenuOpenTerminal();
	afx_msg void OnMenuDoorUnlock();
	afx_msg void OnMenuDoorLock();
	afx_msg void OnTimer(UINT nIDEvent);
	afx_msg void OnDblclkLcTerminal(NMHDR* pNMHDR, LRESULT* pResult);
	afx_msg void OnOpenACUDoor1();
	afx_msg void OnOpenACUDoor2();
	afx_msg void OnOpenACUDoor3();
	afx_msg void OnOpenACUDoor4();
	afx_msg void OnOUnlockACUDoor1();
	afx_msg void OnOUnlockACUDoor2();
	afx_msg void OnOUnlockACUDoor3();
	afx_msg void OnOUnlockACUDoor4();
	afx_msg void OnOLockACUDoor1();
	afx_msg void OnOLockACUDoor2();
	afx_msg void OnOLockACUDoor3();
	afx_msg void OnOLockACUDoor4();
	afx_msg void OnDisarmACUDoor1();
	afx_msg void OnDisarmACUDoor2();
	afx_msg void OnDisarmACUDoor3();
	afx_msg void OnDisarmACUDoor4();
	afx_msg void OnArmACUDoor1();
	afx_msg void OnArmACUDoor2();
	afx_msg void OnArmACUDoor3();
	afx_msg void OnArmACUDoor4();
	afx_msg void OnAcuDetailStatus();
	afx_msg void OnACUStatusWindowClosed(WPARAM wParam, LPARAM lParam);
	//}}AFX_MSG
	afx_msg LRESULT OnPingResult(WPARAM wParam, LPARAM lParam);
	DECLARE_MESSAGE_MAP()
};

/////////////////////////////////////////////////////////////////////////////

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_ViewMonitor_H__A04FA516_0545_11D4_9E94_0048546CD6C2__INCLUDED_)
