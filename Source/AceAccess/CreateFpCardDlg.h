#if !defined(AFX_CREATEFPCARDDLG_H__C798D933_50B0_4BC9_B3E4_D1B114FE179A__INCLUDED_)
#define AFX_CREATEFPCARDDLG_H__C798D933_50B0_4BC9_B3E4_D1B114FE179A__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// CreateFpCardDlg.h : header file
//

#include "ListCtrlEx.h"
/////////////////////////////////////////////////////////////////////////////
// CCreateFpCardDlg dialog

class CCreateFpCardDlg : public CDialog
{
// Construction
public:
	CCreateFpCardDlg(CWnd* pParent = NULL);   // standard constructor
	void RefreshControls();
	bool DisplayFpCardLayout();

// Dialog Data
	long d_cardsize;		long l_cardsize;
	long d_cardtype;		long l_cardtype;
	long d_readtype;		long l_readtype;
	long d_templatesize;	long l_templatesize;
	long d_templatecount;	long l_templatecount;
	long d_index;			long l_index;
	long d_sector;			long l_sector;
	long d_block;			long l_block;
	long d_start;			long l_start;
	long d_length;			long l_length;
	long d_keytype;			long l_keytype;
	char d_keyvalue[20];	long l_keyvalue;
	//{{AFX_DATA(CCreateFpCardDlg)
	enum { IDD = IDD_CREATE_FPCARD };
	CColorButton	m_btnStop;
	CColorButton	m_btnCreate;
	CColorButton	m_btnClose;
	CListCtrlEx	m_lclist;
	CListCtrlEx	m_lclayout;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CCreateFpCardDlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CCreateFpCardDlg)
	virtual BOOL OnInitDialog();
	afx_msg void OnBtClose();
	afx_msg void OnBtCreate();
	afx_msg void OnTimer(UINT nIDEvent);
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_CREATEFPCARDDLG_H__C798D933_50B0_4BC9_B3E4_D1B114FE179A__INCLUDED_)
