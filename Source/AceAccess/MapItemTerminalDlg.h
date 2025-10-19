#if !defined(AFX_MAPITEMTERMINALDLG_H__B12220C9_1FAA_4223_AE8A_B3B4E3CF2404__INCLUDED_)
#define AFX_MAPITEMTERMINALDLG_H__B12220C9_1FAA_4223_AE8A_B3B4E3CF2404__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// MapItemTerminalDlg.h : header file
//

#include "ListCtrlEx.h"
/////////////////////////////////////////////////////////////////////////////
// CMapItemTerminalDlg dialog

class CMapItemTerminalDlg : public CDialog
{
// Construction
public:
	CMapItemTerminalDlg(CWnd* pParent = NULL);   // standard constructor
	void RefreshControls();

// Dialog Data
	CString	mapCode;
	CPtrList*	pItemList;
	long	T_ID;
	long	T_Type;

	long	d_id;							long l_id;
	char	d_name[SIZE_NAME+1];			long l_name;
	long	d_fnwork;						long l_fnwork;
	long	d_fnmeal;						long l_fnmeal;
	long	d_fnschool;						long l_fnschool;
	//{{AFX_DATA(CMapItemTerminalDlg)
	enum { IDD = IDD_MAP_ITEM_TERMINAL };
	CColorButton	m_btnSelect;
	CColorButton	m_btnClose;
	CListCtrlEx	m_lclist;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CMapItemTerminalDlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CMapItemTerminalDlg)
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

#endif // !defined(AFX_MAPITEMTERMINALDLG_H__B12220C9_1FAA_4223_AE8A_B3B4E3CF2404__INCLUDED_)
