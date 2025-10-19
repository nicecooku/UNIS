#if !defined(AFX_ViewTerminal_H__428DF6A5_C972_11D3_B970_00105A6CDAC0__INCLUDED_)
#define AFX_ViewTerminal_H__428DF6A5_C972_11D3_B970_00105A6CDAC0__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// ViewTerminal.h : header file
//

#include "ListCtrlView.h"
#include "StaticViewTitle.h"
#include "../Common/TimeZoneInformation/TimeZoneInformation.h"


/////////////////////////////////////////////////////////////////////////////
// CViewTerminal form view

#ifndef __AFXEXT_H__
#include <afxext.h>
#endif

enum 
{
	TNL_ID = 1,
	TNL_NAME,
	TNL_OFFICE,
	TNL_INSTALL,
	TNL_FUNCTION,
//	TNL_PASSBACK,
	TNL_AREAIN,
	TNL_AREAOUT,
	TNL_REMOTE,
	TNL_PLACE,
	TNL_IPADDR,
	TNL_MACADDR,
	TNL_VERSION,
//	TNL_REMARK,
	TNL_TIMEZONE,
	TNL_TYPE
};


class CViewTerminal : public CFormView
{
public:
	CViewTerminal();           // protected constructor used by dynamic creation
	DECLARE_DYNCREATE(CViewTerminal)
	void InitializeData();
	bool InsertViewItemWithID(long id);
	bool ModifyViewItemWithID(long id);
	bool DeleteViewItemWithID(long id);
	void DeleteCheckedTerminal();
	int	GetListItemWithID(long id, int col, CString &str);
	int GetListItemCount();
	void GetIDName(int nItem, CString& strID, CString& strName);
	bool GetTerminalName(long id, CString& strName);
	bool FindListItem(long baseIndex, bool fDirection = true);

	long	d_id;							long l_id;
	char	d_name[SIZE_NAME+1];			long l_name;
	long	d_install;						long l_install;
	long	d_fnwork;						long l_fnwork;
	long	d_fnmeal;						long l_fnmeal;
	long	d_fnschool;						long l_fnschool;
	char    d_version[SIZE_VERSION+1];		long l_version;
	char	d_office[SIZE_OFFICE_CODE+1];	long l_office;
	char	d_place[SIZE_PLACE+1];			long l_place;
	char	d_ipaddr[SIZE_IPADDR+1];		long l_ipaddr;
	long	d_passback;						long l_passback;
	char	d_areain[SIZE_CODE4+1];			long l_areain;
	char	d_areaout[SIZE_CODE4+1];		long l_areaout;
	long	d_remote;						long l_remote;
	char    d_remark[SIZE_REMARK+1];		long l_remark;
	long	d_index;						long l_index;
	long	d_zone;							long l_zone;
	char	d_zonename[SIZE_NAME+1];		long l_zonename;
	long    d_tzUseFlag;					long l_tzUseFlag;
	long    d_tzBias;						long l_tzBias;
	long    d_tzIndex;						long l_tzIndex;
	char    d_tzKeyName[128];				long l_tzKeyName;
	long    d_type;							long l_type;
	char    d_MacAddr[SIZE_MAC_ADDR+1];		long l_macaddr;

	CTimeZoneInformation m_objTzi;
// Form Data
public:
	//{{AFX_DATA(CViewTerminal)
	enum { IDD = IDD_VIEW_TERMINAL };
	CColorButton	m_btnResetColumn;
	CStaticViewTitle	m_stViewTitle;
	CListCtrlView	m_lclist;
	//}}AFX_DATA

// Attributes
public:
	CStatusBar	*m_ctlmsg;
	bool		after_initial;
	CSingleDocTemplate	*m_pTemplate;
	bool m_bPrintPreview;
	UINT		m_nMaxPage;	//인쇄할 페이지 수

// Operations
public:

// Overrides

	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CViewTerminal)
	public:
	virtual void OnInitialUpdate();
	virtual BOOL PreTranslateMessage(MSG* pMsg);
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:
	virtual ~CViewTerminal();
	void RefreshControls();

#ifdef _DEBUG
	virtual void AssertValid() const;
	virtual void Dump(CDumpContext& dc) const;
#endif

	// Generated message map functions
	//{{AFX_MSG(CViewTerminal)
	afx_msg LRESULT OnSocketReceive(BYTE* rcvBuf, long rcvLen);
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnSize(UINT nType, int cx, int cy);
	afx_msg void OnDblclkLcList(NMHDR* pNMHDR, LRESULT* pResult);
	afx_msg void OnDestroy();
	afx_msg void OnBtResetColumn();
	afx_msg void OnFilePrint();
	afx_msg void OnFilePrintPreview();
	afx_msg void OnFilePrintSetup();
	afx_msg void OnChangeEditFind();
	afx_msg void OnSetfocusEditFind();
	//}}AFX_MSG
	afx_msg void UserBeginPrint(UINT wParam, LONG lParam);
	afx_msg void UserPrint(UINT wParam, LONG lParam);
	afx_msg void UserEndPrint(UINT wParam, LONG lParam);
	afx_msg void UserClosePrint(UINT wParam, LONG lParam);
	DECLARE_MESSAGE_MAP()
};

/////////////////////////////////////////////////////////////////////////////

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_ViewTerminal_H__428DF6A5_C972_11D3_B970_00105A6CDAC0__INCLUDED_)
