#if !defined(AFX_VIEWBLACKLIST_H__428DF6A4_C972_11D3_B970_00105A6CDAC0__INCLUDED_)
#define AFX_VIEWBLACKLIST_H__428DF6A4_C972_11D3_B970_00105A6CDAC0__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// ViewBlacklist.h : header file
//
#include "ListCtrlEx.h"
#include "ListCtrlView.h"
#include "StaticViewTitle.h"

enum BLACKLIST_COLUMN
{
	BLK_MARK = 0,
	BLK_ID,
	BLK_NAME,
	BLK_UNIQUE,
	BLK_CLASS,
	BLK_ACCESS,
	BLK_REGDATE,
};

/////////////////////////////////////////////////////////////////////////////
// CViewBlacklist form view

#ifndef __AFXEXT_H__
#include <afxext.h>
#endif

class CViewBlacklist : public CFormView
{
public:
	CViewBlacklist();           // protected constructor used by dynamic creation
	DECLARE_DYNCREATE(CViewBlacklist)

	void InitializeData();
	bool InsertViewItemWithID(long id, bool sort = true);
	bool ModifyViewItemWithID(long id, bool sort = true);
	bool DeleteViewItemWithID(long id);
	void DeleteCheckedBlacklist();
	BOOL SortListItem(long col, BOOL bAscending = TRUE);
	int GetListItemCount();
	CString GetItemString(long nItem, int col);
	int	GetListItemWithID(long id, int col, CString &str);
	void GetIDName(int nItem, CString& strID, CString& strName);
	long GetIndex(LPCSTR str, long idxCol);
	bool ReleaseBlacklistWithID(long id);
	bool FindListItem(long baseIndex, bool fDirection = true);

// Form Data
public:
	long	d_id;							long l_id;
	char	d_name[SIZE_NAME+1];			long l_name;
	char    d_unique[SIZE_UNIQUEID+1];		long l_unique;
	long	d_type;							long l_type;
	char    d_access[SIZE_CODE4+1];			long l_access;
	char    d_regdate[SIZE_DATETIME+1];		long l_regdate;
	char	d_remark[SIZE_REMARK+1];		long l_remark;


	//{{AFX_DATA(CViewBlacklist)
	enum { IDD = IDD_VIEW_BLACKLIST };
	CColorButton		m_btnResetColumn;
	CStaticViewTitle	m_stViewTitle;
	CListCtrlView		m_lclist;
	//}}AFX_DATA

// Attributes
public:
	CStatusBar	*m_ctlmsg;
	bool after_initial;

// Operations
public:
// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CViewBlacklist)
	public:
	virtual void OnInitialUpdate();
	virtual BOOL PreTranslateMessage(MSG* pMsg);
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:
	virtual ~CViewBlacklist();
	void RefreshControls();
	void SetColorButton();

#ifdef _DEBUG
	virtual void AssertValid() const;
	virtual void Dump(CDumpContext& dc) const;
#endif

	// Generated message map functions
	//{{AFX_MSG(CViewBlacklist)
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

#endif // !defined(AFX_VIEWBLACKLIST_H__428DF6A4_C972_11D3_B970_00105A6CDAC0__INCLUDED_)
