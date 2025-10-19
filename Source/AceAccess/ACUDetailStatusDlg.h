#if !defined(AFX_ACUDETAILSTATUSDLG_H__EFDB77EA_9359_428B_BD50_D8BC9DA49895__INCLUDED_)
#define AFX_ACUDETAILSTATUSDLG_H__EFDB77EA_9359_428B_BD50_D8BC9DA49895__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// ACUDetailStatusDlg.h : header file
//
#include "SubBtnMask.h"
#include "./Controls/BtnST.h"
/////////////////////////////////////////////////////////////////////////////
// CACUDetailStatusDlg dialog

class CACUDetailStatusDlg : public CDialog
{
// Construction
public:
	UINT LoadStatus(long TerminalID);
	CACUDetailStatusDlg(CWnd* pParent = NULL);   // standard constructor
	
	CWnd*			m_pParent;

	long m_TerminalID;
	CString m_strTerminal;

	POINT	ptMouseDown;
	RECT	curRect;
	BOOL mouse_down;
// Dialog Data
	//{{AFX_DATA(CACUDetailStatusDlg)
	enum { IDD = IDD_ACU_DETAIL_STATUS };
	CListBox	m_lstReaderVer;
	CSubBtnMask	m_idx8;
	CSubBtnMask	m_idx7;
	CSubBtnMask	m_idx6;
	CSubBtnMask	m_idx5;
	CSubBtnMask	m_idx4;
	CSubBtnMask	m_idx3;
	CSubBtnMask	m_idx2;
	CSubBtnMask	m_idx1;

	CSubBtnMask	m_idxReader8;
	CSubBtnMask	m_idxReader7;
	CSubBtnMask	m_idxReader6;
	CSubBtnMask	m_idxReader5;
	CSubBtnMask	m_idxReader4;
	CSubBtnMask	m_idxReader3;
	CSubBtnMask	m_idxReader2;
	CSubBtnMask	m_idxReader1;

	CSubBtnMask	m_ptt4;
	CSubBtnMask	m_ptt3;
	CSubBtnMask	m_ptt2;
	CSubBtnMask	m_ptt1;
	CSubBtnMask	m_pttLable;
	CSubBtnMask	m_zone8;
	CSubBtnMask	m_zone7;
	CSubBtnMask	m_zone6;
	CSubBtnMask	m_zone5;
	CSubBtnMask	m_zone4;
	CSubBtnMask	m_zone3;
	CSubBtnMask	m_zone2;
	CSubBtnMask	m_zone1;
	CSubBtnMask	m_zoneLable;
	CSubBtnMask	m_lock4;
	CSubBtnMask	m_lock3;
	CSubBtnMask	m_lock2;
	CSubBtnMask	m_lock1;
	CSubBtnMask	m_lockLable;
	CSubBtnMask	m_reader8;
	CSubBtnMask	m_reader7;
	CSubBtnMask	m_reader6;
	CSubBtnMask	m_reader5;
	CSubBtnMask	m_reader4;
	CSubBtnMask	m_reader3;
	CSubBtnMask	m_reader2;
	CSubBtnMask	m_reader1;
	CSubBtnMask	m_readerLable;
	CButtonST	m_btnClose;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CACUDetailStatusDlg)
	public:
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CACUDetailStatusDlg)
	virtual BOOL OnInitDialog();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnBtExit();
	afx_msg void OnBtClose();
	afx_msg void OnTimer(UINT nIDEvent);
	afx_msg void OnLButtonDown(UINT nFlags, CPoint point);
	afx_msg void OnLButtonUp(UINT nFlags, CPoint point);
	afx_msg void OnMouseMove(UINT nFlags, CPoint point);
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_ACUDETAILSTATUSDLG_H__EFDB77EA_9359_428B_BD50_D8BC9DA49895__INCLUDED_)
