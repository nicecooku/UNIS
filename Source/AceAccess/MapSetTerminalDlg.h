#if !defined(AFX_MAPSETTERMINALDLG_H__BE7F82DB_1E72_4D08_9889_6DA1E7C0E074__INCLUDED_)
#define AFX_MAPSETTERMINALDLG_H__BE7F82DB_1E72_4D08_9889_6DA1E7C0E074__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// MapSetTerminalDlg.h : header file
//
#include "BitmapEx.h"
#include "MapBoard.h"
#include "ListCtrlEx.h"

/////////////////////////////////////////////////////////////////////////////
// CMapSetTerminalDlg dialog

class CMapSetTerminalDlg : public CDialog
{
// Construction
public:
	bool CheckValidInput(BYTE type);
	CMapSetTerminalDlg(CWnd* pParent = NULL);   // standard constructor
	void RefreshControls();
	void RefreshData();
	void DrawItem(CDC* pDC, MapItemSt* pMapItem);

// Dialog Data
	CString	m_filepath;
	CString	m_filename;
	bool	fSetImage;
	bool	fModify;
	bool	fChangeImage;
	BYTE	curJob;
	CDC*	m_pMapDC;
	CPtrList	itemList;
	MapItemSt*	pSelectItem;
	RECT	rcClient, rcSpace;
	CPoint	ptMouseOld, ptMouseNew;
	CRect	rcAreaOld, rcAreaNew;
	BYTE	moveFlag; // 0:Not Move, 1: Move

	CBitmapEx	bmp_image;
	CBitmap		bmp_access, bmp_school, bmp_work, bmp_meal;
	//{{AFX_DATA(CMapSetTerminalDlg)
	enum { IDD = IDD_MAP_SET_TERMINAL };
	CListCtrlEx	m_lclist;
	CColorButton	m_btnDelete;
	CColorButton	m_btnGetImage;
	CColorButton	m_btnModify;
	CColorButton	m_btnRegist;
	CMapBoard	m_mapDesign;
	CString	m_code;
	CString	m_name;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CMapSetTerminalDlg)
	public:
	virtual BOOL PreTranslateMessage(MSG* pMsg);
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CMapSetTerminalDlg)
	afx_msg void OnBtGetImage();
	virtual BOOL OnInitDialog();
	afx_msg void OnDestroy();
	afx_msg void OnBtRegist();
	afx_msg void OnBtModify();
	afx_msg void OnBtDelete();
	afx_msg void OnItemchangedLcList(NMHDR* pNMHDR, LRESULT* pResult);
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	//}}AFX_MSG
	afx_msg void OnMapPaint(WPARAM wParam, LPARAM lParam);
	afx_msg void OnMapRButtonUP(WPARAM wParam, LPARAM lParam);
	afx_msg void OnMapLButtonDN(WPARAM wParam, LPARAM lParam);
	afx_msg void OnMapLButtonUP(WPARAM wParam, LPARAM lParam);
	afx_msg void OnMapMouseMove(WPARAM wParam, LPARAM lParam);
	afx_msg void OnMapLBtnDBLCLK(WPARAM wParam, LPARAM lParam);
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_MAPSETTERMINALDLG_H__BE7F82DB_1E72_4D08_9889_6DA1E7C0E074__INCLUDED_)
