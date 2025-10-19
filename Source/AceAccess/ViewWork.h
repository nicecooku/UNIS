#if !defined(AFX_VIEWWORK_H__A04FA516_0545_11D4_9E94_0048546CD6C2__INCLUDED_)
#define AFX_VIEWWORK_H__A04FA516_0545_11D4_9E94_0048546CD6C2__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

#include "StaticViewTitle.h"

/////////////////////////////////////////////////////////////////////////////
// CViewWork form view

#ifndef __AFXEXT_H__
#include <afxext.h>
#endif

class CViewWork : public CFormView
{
public:
	CViewWork();           // protected constructor used by dynamic creation
	DECLARE_DYNCREATE(CViewWork)
	void ResetColumn_Work();
	void ResetColumn_Shift();
	void RefreshControls();
	void InitializeData();
	bool InsertViewItemWithWorkCode(LPCSTR sCode);
	bool ModifyViewItemWithWorkCode(LPCSTR sCode);
	bool DeleteViewItemWithWorkCode(LPCSTR sCode);
	bool InsertViewItemWithShiftCode(LPCSTR sCode);
	bool ModifyViewItemWithShiftCode(LPCSTR sCode);
	bool DeleteViewItemWithShiftCode(LPCSTR sCode);


// Form Data
public:
	int				after_initial;
	//{{AFX_DATA(CViewWork)
	enum { IDD = IDD_VIEW_WORK };
	CListCtrlEx	m_lcShift;
	CListCtrlEx	m_lcWork;
	CColorButton	m_btnResetColumn;
	CStaticViewTitle	m_stViewTitle;
	//}}AFX_DATA

// Attributes
public:
	CStatusBar*		m_ctlmsg;
	int				m_index;
	
// Operations
public:
	
// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CViewWork)
	public:
	virtual void OnInitialUpdate();
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:
	virtual ~CViewWork();
#ifdef _DEBUG
	virtual void AssertValid() const;
	virtual void Dump(CDumpContext& dc) const;
#endif

	// Generated message map functions
	//{{AFX_MSG(CViewWork)
	afx_msg void OnSize(UINT nType, int cx, int cy);
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnDestroy();
	afx_msg void OnBtResetColumn();
	afx_msg void OnDblclkLcWork(NMHDR* pNMHDR, LRESULT* pResult);
	afx_msg void OnDblclkLcShift(NMHDR* pNMHDR, LRESULT* pResult);
	//}}AFX_MSG
	afx_msg LRESULT OnSocketReceive(BYTE* rcvBuf, long rcvLen);
	DECLARE_MESSAGE_MAP()
};

/////////////////////////////////////////////////////////////////////////////

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_VIEWWORK_H__A04FA516_0545_11D4_9E94_0048546CD6C2__INCLUDED_)
