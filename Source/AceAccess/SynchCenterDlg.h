#if !defined(AFX_SYNCHCENTERDLG_H__7890E5B9_47FA_4776_B233_3A4B52A63169__INCLUDED_)
#define AFX_SYNCHCENTERDLG_H__7890E5B9_47FA_4776_B233_3A4B52A63169__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// SynchCenterDlg.h : header file
//
#include "ListCtrlEx.h"

#ifdef _SHOPRITE_ACCESS
/////////////////////////////////////////////////////////////////////////////
// CSynchCenterDlg dialog

class CSynchCenterDlg : public CDialog
{
// Construction
public:
	CSynchCenterDlg(CWnd* pParent = NULL);   // standard constructor
	void RefreshControls();
	bool ProcessSynchCenterUser();
	BYTE SynchUserInfoFromCenter(long uid);

// Dialog Data
	CUDBClient	cudb; // UNIS_CENTER¿¬°á UDB

	//{{AFX_DATA(CSynchCenterDlg)
	enum { IDD = IDD_SYNCH_CENTER };
	CColorButton	m_btProcess;
	CColorButton	m_btClose;
	CListCtrlEx		m_lcList;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CSynchCenterDlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CSynchCenterDlg)
	virtual BOOL OnInitDialog();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnBtSet();
	afx_msg void OnBtClose();
	afx_msg void OnDestroy();
	afx_msg void OnBtProcess();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif

#endif // !defined(AFX_SYNCHCENTERDLG_H__7890E5B9_47FA_4776_B233_3A4B52A63169__INCLUDED_)
