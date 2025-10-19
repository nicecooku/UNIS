// WiegandFormatDlg.h : header file
//

#if !defined(AFX_WIEGANDFORMATDLG_H__6281CD77_F0A8_4313_AF28_40F23E6DA9CE__INCLUDED_)
#define AFX_WIEGANDFORMATDLG_H__6281CD77_F0A8_4313_AF28_40F23E6DA9CE__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

#include "DlgTabCtrl.h"
/////////////////////////////////////////////////////////////////////////////
// CWiegandFormatDlg dialog

class CWiegandFormatDlg : public CDialog
{
// Construction
public:
	CWiegandFormatDlg(CWnd* pParent = NULL);	// standard constructor

// Dialog Data
	//{{AFX_DATA(CWiegandFormatDlg)
	enum { IDD = IDD_WIEGANDFORMAT_DIALOG };
	CDlgTabCtrl	m_TabCtrl;
	//}}AFX_DATA

	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CWiegandFormatDlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);	// DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:
	HICON m_hIcon;

	// Generated message map functions
	//{{AFX_MSG(CWiegandFormatDlg)
	virtual BOOL OnInitDialog();
	afx_msg void OnPaint();
	afx_msg HCURSOR OnQueryDragIcon();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_WIEGANDFORMATDLG_H__6281CD77_F0A8_4313_AF28_40F23E6DA9CE__INCLUDED_)
