#if !defined(AFX_ViewEmploye_H__428DF6A4_C972_11D3_B970_00105A6CDAC0__INCLUDED_)
#define AFX_ViewEmploye_H__428DF6A4_C972_11D3_B970_00105A6CDAC0__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// ViewEmploye.h : header file
//
#include "ListCtrlEx.h"
#include "ListCtrlView.h"
#include "StaticViewTitle.h"

#include "ExternalControl_Paxton.h"

enum EMPLOYE_COLUMN
{
	EMP_MASK = 0,
	EMP_ID,
	EMP_NAME,
	EMP_UNIQUE,
	EMP_OFFICE,
	EMP_POST,
	EMP_STAFF,
	EMP_AUTHORITY,
	EMP_ACCESS,
	EMP_WORK,
	EMP_MEAL,
	EMP_MONEY,
	EMP_FP,
	EMP_CARD,
	EMP_FACE,
//	EMP_MOBILEKEY,
};
/////////////////////////////////////////////////////////////////////////////
// CViewEmploye form view

#ifndef __AFXEXT_H__
#include <afxext.h>
#endif

class CViewEmploye : public CFormView
{
public:
	CViewEmploye();           // protected constructor used by dynamic creation
	DECLARE_DYNCREATE(CViewEmploye)

	void InitializeData();
	bool InsertViewItemWithID(long id, bool sort = true);
	bool ModifyViewItemWithID(long id, bool sort = true);
	bool DeleteViewItemWithID(long id);
	void DeleteCheckedEmploye();
	BOOL SortListItem(long col, BOOL bAscending = TRUE);
	int GetListItemCount();
	CString GetItemString(long nItem, int col);
	int	GetListItemWithID(long id, int col, CString &str);
	void GetIDName(int nItem, CString& strID, CString& strName);
	long GetIndex(LPCSTR str, long idxCol);
	bool ChangeBlacklistWithID(long id);
	bool FindListItem(long baseIndex, bool fDirection = true);

// Attributes
public:
	CStatusBar	*m_ctlmsg;
	bool after_initial;
	long	nSynchCount;
	
	long	nTotalUserCount;


// Form Data
public:
	long	d_id;							long l_id;
	//char	d_name[SIZE_NAME+1];			long l_name;
	char	d_name[64+1];			long l_name;
	//char    d_unique[SIZE_UNIQUEID+1];		long l_unique;
	char    d_unique[64+1];		long l_unique;
	long	d_optdatelimit;					long l_optdatelimit;
	char    d_datelimit[SIZE_PERIOD+1];		long l_datelimit;
	char    d_access[SIZE_CODE4+1];			long l_access;
	char    d_office[SIZE_OFFICE_CODE+1];	long l_office;
	char    d_post[SIZE_POST_CODE+1];		long l_post;
	char    d_staff[SIZE_STAFF_CODE+1];			long l_staff;
	char	d_authority[SIZE_CODE4+1];		long l_authority;
	char    d_work[SIZE_CODE4+1];			long l_work;
	char    d_meal[SIZE_CODE4+1];			long l_meal;
	char    d_money[SIZE_CODE4+1];			long l_money;
	long	d_iswidechar;					long l_iswidechar;
	BYTE	d_textfir[SIZE_FINGER+1];		long l_textfir;

	char    d_indexno[11];					long l_indexno;

	long	d_cardCount;					long l_cardCount;
	BYTE    d_faceA[SIZE_FACE];				long l_faceA;

	BYTE	d_uuid[SIZE_UUID];				long l_uuid;


	//{{AFX_DATA(CViewEmploye)
	enum { IDD = IDD_VIEW_EMPLOYE };
	CColorButton		m_btnResetColumn;
	CStaticViewTitle	m_stViewTitle;
	CListCtrlView		m_lclist;
	//}}AFX_DATA

// Operations
public:
// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CViewEmploye)
	public:
	virtual void OnInitialUpdate();
	virtual BOOL PreTranslateMessage(MSG* pMsg);
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:
	virtual ~CViewEmploye();
	void RefreshControls();
	void SetColorButton();

#ifdef _DEBUG
	virtual void AssertValid() const;
	virtual void Dump(CDumpContext& dc) const;
#endif

	// Generated message map functions
	//{{AFX_MSG(CViewEmploye)
	afx_msg LRESULT OnSocketReceive(BYTE* rcvBuf, long rcvLen);
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnSize(UINT nType, int cx, int cy);
	afx_msg void OnDblclkLcList(NMHDR* pNMHDR, LRESULT* pResult);
	afx_msg void OnDestroy();
	afx_msg void OnBtResetColumn();
	afx_msg void OnSetfocusEditFind();
	afx_msg void OnChangeEditFind();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

/////////////////////////////////////////////////////////////////////////////

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_ViewEmploye_H__428DF6A4_C972_11D3_B970_00105A6CDAC0__INCLUDED_)
