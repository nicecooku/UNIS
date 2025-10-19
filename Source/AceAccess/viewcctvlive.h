#if !defined(AFX_VIEWCCTVLIVE_H__BC400DD0_FBDA_4947_AB6F_10E80D147332__INCLUDED_)
#define AFX_VIEWCCTVLIVE_H__BC400DD0_FBDA_4947_AB6F_10E80D147332__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// ViewCCTVLive.h : header file
//

/////////////////////////////////////////////////////////////////////////////
// CViewCCTVLive form view

#ifndef __AFXEXT_H__
#include <afxext.h>
#endif

#include "DragDropTreeCtrl.h"
#include "ImageButton.h"
#include "ListCtrlEx.h"

#ifdef _NVR
	#include "../Common/Nvr/UnionNvcApi.h"	//클라이언트
#endif	//_NVR

enum {
	IDX_RECVIEW,
	IDX_TIME,
	IDX_TERMINAL,
	IDX_USERID,
	IDX_USERNAME,
	IDX_UNIQUE,
	IDX_GROUP,
	IDX_CLASS,
//	IDX_MODE,
	IDX_TYPE,
	IDX_RESULT	
};

#define TIMER_NVR_LIVE_START		1	// StartLive는 타이머를 이용하여 실행시키자.
#define TIMER_NVR_DBCHECK			2

class CViewCCTVLive : public CFormView
{
	int		m_nExpandChannel;
	BOOL	bLoad;
	int		after_initial;
public:
	int		m_nActiveChannel[4];

	CImageList			m_cImageList;

	CViewCCTVLive();           // protected constructor used by dynamic creation
	DECLARE_DYNCREATE(CViewCCTVLive)

// Form Data
public:
	//{{AFX_DATA(CViewCCTVLive)
	enum { IDD = IDD_VIEW_CCTVLIVE };
	CImageButton	m_ctl_BtnFull;
	CImageButton	m_ctl_ArrowUp;
	CImageButton	m_ctl_ArrowStop;
	CImageButton	m_ctl_ArrowRightUp;
	CImageButton	m_ctl_ArrowRightDown;
	CImageButton	m_ctl_ArrowRight;
	CImageButton	m_ctl_ArrowLeftUp;
	CImageButton	m_ctl_ArrowLeftDown;
	CImageButton	m_ctl_ArrowLeft;
	CImageButton	m_ctl_ArrowDown;
	CImageButton	m_ctl_PresetSave;
	CImageButton	m_ctl_PresetMove;
	CImageButton	m_ctl_PresetDelete;
	CStatic	m_Img_RealLog;
	CDragDropTreeCtrl	m_ctl_TreeChannel;
	CStatic	m_ctl_Picture3;
	CStatic	m_ctl_Picture2;
	CStatic	m_ctl_Picture1;
	CListCtrlEx	m_lcevent;
	CStatic m_ctl_Picture4;
	//}}AFX_DATA

// Attributes
public:

// Operations
public:
	void UpdateLicenseText(CString& strMsg);
	void CheckImageDBToServer();
	CBrush m_backBrush;
	HTREEITEM FindTreeItem(HTREEITEM hItem, CString text);
	void GetDeviceInfo();
	BOOL m_bFullScreen;
	void ReadNVRINI();
	CBrush m_nullBrush;
	BOOL	bFullRecord;
	void SetDrawCCTV();
	BOOL StartLive(BOOL bRestart = TRUE);
	BOOL StopLive();
	CImageList m_ImageList;
	void InsertEventLog(LPCTSTR strEventTime, LPCTSTR strTerminal, LPCTSTR strUserID, LPCTSTR strUserName, LPCTSTR strUnique, LPCTSTR strGroup, LPCTSTR strClass, LPCTSTR strType, LPCTSTR strResult);
	void RefreshControls();

// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CViewCCTVLive)
	public:
	virtual void OnInitialUpdate();
	virtual BOOL PreTranslateMessage(MSG* pMsg);
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:
	virtual ~CViewCCTVLive();
#ifdef _DEBUG
	virtual void AssertValid() const;
	virtual void Dump(CDumpContext& dc) const;
#endif

	// Generated message map functions
	//{{AFX_MSG(CViewCCTVLive)
	afx_msg LRESULT OnSocketReceive(BYTE* rcvBuf, long rcvLen);
	afx_msg void OnSize(UINT nType, int cx, int cy);
	afx_msg void OnClickListEvent(NMHDR* pNMHDR, LRESULT* pResult);
	afx_msg void OnTimer(UINT nIDEvent);
	afx_msg void OnDestroy();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnLButtonDblClk(UINT nFlags, CPoint point);
	afx_msg void OnBtnFull();
	afx_msg void OnCustomDrawTree(NMHDR* pNMHDR, LRESULT* pResult);


	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

/////////////////////////////////////////////////////////////////////////////

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_VIEWCCTVLIVE_H__BC400DD0_FBDA_4947_AB6F_10E80D147332__INCLUDED_)
