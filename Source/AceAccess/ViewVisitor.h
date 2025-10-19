#if !defined(AFX_ViewVisitor_H__428DF6A7_C972_11D3_B970_00105A6CDAC0__INCLUDED_)
#define AFX_ViewVisitor_H__428DF6A7_C972_11D3_B970_00105A6CDAC0__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// ViewVisitor.h : header file
//
#include "ListCtrlView.h"
#include "StaticViewTitle.h"

enum 
{
	VST_ID = 1,
	VST_NAME,
	VST_UNIQUE,
	VST_COMPANY,
	VST_INFO,
	VST_ACCESS,
	VST_OFFICE,
	VST_POST,
	VST_TARGET,
	VST_GOAL,
};

/////////////////////////////////////////////////////////////////////////////
// CViewVisitor form view

#ifndef __AFXEXT_H__
#include <afxext.h>
#endif

class CViewVisitor : public CFormView
{
public:
	CViewVisitor();           // protected constructor used by dynamic creation
	DECLARE_DYNCREATE(CViewVisitor)
	void InitializeData();
	bool InsertViewItemWithID(long id);
	bool ModifyViewItemWithID(long id);
	bool DeleteViewItemWithID(long id);
	void DeleteCheckedVisitor();
	int	GetListItemWithID(long id, int col, CString &str);
	CString GetItemString(long nItem, int col);
	int GetListItemCount();
	void GetIDName(int nItem, CString& strID, CString& strName);
	bool ChangeBlacklistWithID(long id);
	bool FindListItem(long baseIndex, bool fDirection = true);

// Form Data
public:
	long	d_id;							long l_id;
	char	d_name[SIZE_NAME+1];			long l_name;
	long	d_type;							long l_type;
	char    d_unique[SIZE_UNIQUEID+1];		long l_unique;
	char	d_company[SIZE_COMPANY+1];		long l_company;
	char	d_info[SIZE_INFO+1];			long l_info;
	char    d_office[SIZE_OFFICE_CODE+1];	long l_office;
	char    d_post[SIZE_POST_CODE+1];		long l_post;
	char    d_target[SIZE_TARGET+1];		long l_target;
	char	d_goal[SIZE_GOAL+1];			long l_goal;
	char	d_accessgroup[SIZE_CODE4+1];	long l_accessgroup;
	
	long	d_iswidechar;					long l_iswidechar;
	BYTE	d_textfir[SIZE_FINGER+1];		long l_textfir;

	long	m_nTotalVisitorCount;

	//{{AFX_DATA(CViewVisitor)
	enum { IDD = IDD_VIEW_VISITOR };
	CColorButton	m_btnResetColumn;
	CStaticViewTitle	m_stViewTitle;
	CListCtrlView	m_lclist;
	//}}AFX_DATA

// Attributes
public:
	CStatusBar	*m_ctlmsg;
	int			after_initial;
// Operations
public:
// Overrides

	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CViewVisitor)
	public:
	virtual void OnInitialUpdate();
	virtual BOOL PreTranslateMessage(MSG* pMsg);
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:
	virtual ~CViewVisitor();
	void RefreshControls();

#ifdef _DEBUG
	virtual void AssertValid() const;
	virtual void Dump(CDumpContext& dc) const;
#endif
	// Generated message map functions
	//{{AFX_MSG(CViewVisitor)
	afx_msg LRESULT OnSocketReceive(BYTE* rcvBuf, long rcvLen);
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnSize(UINT nType, int cx, int cy);
	afx_msg void OnDblclkLcList(NMHDR* pNMHDR, LRESULT* pResult);
	afx_msg void OnDestroy();
	afx_msg void OnBtResetColumn();
	afx_msg void OnChangeEditFind();
	afx_msg void OnSetfocusEditFind();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

/////////////////////////////////////////////////////////////////////////////

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_ViewVisitor_H__428DF6A7_C972_11D3_B970_00105A6CDAC0__INCLUDED_)
