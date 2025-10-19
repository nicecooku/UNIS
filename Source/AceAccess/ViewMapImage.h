#if !defined(AFX_VIEWMAPIMAGE_H__A04FA516_0545_11D4_9E94_0048546CD6C2__INCLUDED_)
#define AFX_VIEWMAPIMAGE_H__A04FA516_0545_11D4_9E94_0048546CD6C2__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

#include "ListCtrlEx.h"
#include "StaticViewTitle.h"
#include "MapBoard.h"
#include "BitmapEx.h"

/////////////////////////////////////////////////////////////////////////////
// CViewMapImage form view

#ifndef __AFXEXT_H__
#include <afxext.h>
#endif

#include <Afxtempl.h>


class CViewMapImage : public CFormView
{
public:
	CViewMapImage();           // protected constructor used by dynamic creation
	DECLARE_DYNCREATE(CViewMapImage)
	void RefreshControls();
	void SynchMapImage();
	bool IsGateNewVersion(char *id);
	bool IsGateConnection(char *id);
	void ResetColumn_MapDrawing();
	void ResetColumn_MapEvent();
	void LoadImageFile(CBitmapEx& bmp, LPCSTR filepath);
	void PaintDrawingArea(CDC *pDC);
	void PaintTerminalArea(CDC *pDC);
	void DrawMapItem(CDC* pDC, MapItemSt* pMapItem);
	void DrawItemText(CDC *pDC, MapItemSt* pMapItem, RECT rcClient);
	void SendDoorOpenCommand(long tid, long uid, BYTE opt, long door = 0);
	int GetMapCodeName(long tid, CString& strMapCode, CString& strMapName);
	void InsertEventList(TIME_INFO tm, long tid, long uid, long log_class, long log_detail, char* pszEvent=NULL);
	void SetMapSignal(long tid, long mode);

// Form Data
public:
	int				after_initial;
	CBitmapEx		bmp_bkDrawing, bmp_bkTerminal;
	CBitmap			icon_normal, icon_error, icon_worn;
	CBitmap			sign_normal, sign_error, sign_worn;
	CBitmap			bmp_drawing, bmp_access, bmp_school, bmp_work, bmp_meal;
	CBitmap			sign_disconnect, sign_connect, sign_tlock, sign_open, sign_close, sign_unlock, sign_notclose;
	CBitmap			sign_doorpick, sign_lockerror, sign_cover, sign_check, sign_fire, sign_panic, sign_crisis, sign_shutdown;
	CBitmap			bmp_check;
	CImageList		m_ImageList;  // drawing list
	CImageList		m_ImageList2; // event list
	CPtrList		listDrawing, *pItemList;
	MapItemSt		*pSelDrawing, *pSelTerminal;
	CString			lastMapCode;
	CString			strTerminalTitle;

	enum {
		EVL_TIME = 0,
		EVL_TERMINALID,
		EVL_TERMINALNAME,
		EVL_MAP_CODE,
		EVL_MAP_NAME,
		EVL_PARTITION,
		EVL_ACCOUNT,
		EVL_CLASS,
		EVL_EVENT,
		EVL_QUALIFIER,
		EVL_TARGETID,
		EVL_REMARK,
	};

	//{{AFX_DATA(CViewMapImage)
	enum { IDD = IDD_VIEW_MAPIMAGE };
	CMapBoard	m_mapTerminal;
	CMapBoard	m_mapDrawing;
	CListCtrlEx	m_lcdrawing;
	CListCtrlEx	m_lcevent;
	CColorButton	m_btnResetColumn;
	CStaticViewTitle	m_stViewTitle;
	//}}AFX_DATA

// Attributes
public:
	CStatusBar*		m_ctlmsg;
	int				m_index;
	
// Operations
public:
	void DisplaySearchedPicture(int nItem);
	
// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CViewMapImage)
	public:
	virtual void OnInitialUpdate();
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:
	virtual ~CViewMapImage();
#ifdef _DEBUG
	virtual void AssertValid() const;
	virtual void Dump(CDumpContext& dc) const;
#endif

	// Generated message map functions
	//{{AFX_MSG(CViewMapImage)
	afx_msg void OnSize(UINT nType, int cx, int cy);
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnDestroy();
	afx_msg void OnBtResetColumn();
	afx_msg void OnDblclkLcDrawing(NMHDR* pNMHDR, LRESULT* pResult);
	afx_msg void OnDblclkLcEvent(NMHDR* pNMHDR, LRESULT* pResult);
	afx_msg void OnMenuTerminalOpen();
	afx_msg void OnMenuDoorUnlock();
	afx_msg void OnMenuDoorLock();
	//}}AFX_MSG
	afx_msg void OnMapPaint(WPARAM wParam, LPARAM lParam);
	afx_msg void OnMapLBtnDBLCLK(WPARAM wParam, LPARAM lParam);
	afx_msg void OnMapRButtonUp(WPARAM wParam, LPARAM lParam);
	DECLARE_MESSAGE_MAP()
};

/////////////////////////////////////////////////////////////////////////////

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_VIEWMAPIMAGE_H__A04FA516_0545_11D4_9E94_0048546CD6C2__INCLUDED_)
