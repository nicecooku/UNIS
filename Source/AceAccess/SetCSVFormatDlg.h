#if !defined(AFX_SETCSVFORMATDLG_H__A185E745_86AC_44A3_B0D4_F38B7E5D380B__INCLUDED_)
#define AFX_SETCSVFORMATDLG_H__A185E745_86AC_44A3_B0D4_F38B7E5D380B__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// SetCSVFormatDlg.h : header file
//

/////////////////////////////////////////////////////////////////////////////
// CSetCSVFormatDlg dialog
#include "ListCtrlEx.h"

class CImportUserDlg;

class CSetCSVFormatDlg : public CDialog
{
// Construction
public:
	void RefreshControls();
	void RefreshData();
	CSetCSVFormatDlg(CWnd* pParent = NULL);   // standard constructor

	CImportUserDlg* m_pParent;

// Dialog Data
	//{{AFX_DATA(CSetCSVFormatDlg)
	enum { IDD = IDD_SET_CSV_FORMAT };
	CListCtrlEx	m_select;
	CListCtrlEx	m_able;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CSetCSVFormatDlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CSetCSVFormatDlg)
	virtual BOOL OnInitDialog();
	afx_msg void OnBtListadd1();
	afx_msg void OnBtListadd2();
	afx_msg void OnBtListdel1();
	afx_msg void OnBtListdel2();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	virtual void OnOK();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_SETCSVFORMATDLG_H__A185E745_86AC_44A3_B0D4_F38B7E5D380B__INCLUDED_)
