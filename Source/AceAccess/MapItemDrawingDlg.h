#if !defined(AFX_MAPITEMDRAWINGDLG_H__B12220C9_1FAA_4223_AE8A_B3B4E3CF2404__INCLUDED_)
#define AFX_MAPITEMDRAWINGDLG_H__B12220C9_1FAA_4223_AE8A_B3B4E3CF2404__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// MapItemDrawingDlg.h : header file
//

#include "ListCtrlEx.h"
/////////////////////////////////////////////////////////////////////////////
// CMapItemDrawingDlg dialog

class CMapItemDrawingDlg : public CDialog
{
// Construction
public:
	CMapItemDrawingDlg(CWnd* pParent = NULL);   // standard constructor
	void RefreshControls();

// Dialog Data
	CString	m_code;
	CString	m_name;
	CPtrList*	pItemList;

	//{{AFX_DATA(CMapItemDrawingDlg)
	enum { IDD = IDD_MAP_ITEM_DRAWING };
	CColorButton	m_btnSelect;
	CColorButton	m_btnClose;
	CListCtrlEx	m_lclist;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CMapItemDrawingDlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CMapItemDrawingDlg)
	virtual BOOL OnInitDialog();
	afx_msg void OnBtSelect();
	afx_msg void OnBtClose();
	afx_msg void OnDblclkLcList(NMHDR* pNMHDR, LRESULT* pResult);
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_MAPITEMDRAWINGDLG_H__B12220C9_1FAA_4223_AE8A_B3B4E3CF2404__INCLUDED_)
