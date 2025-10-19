#if !defined(AFX_SETMKEYRENEWALLISTDLG_H__46F8D2E1_50DF_4267_8DE1_3B0160989B02__INCLUDED_)
#define AFX_SETMKEYRENEWALLISTDLG_H__46F8D2E1_50DF_4267_8DE1_3B0160989B02__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// SetMKeyRenewalListDlg.h : header file
//

#include "ListCtrlView.h"

/////////////////////////////////////////////////////////////////////////////
// CSetMKeyRenewalListDlg dialog

enum
{
	IDX_MKEY_MARK,
	IDX_MKEY_UID,
	IDX_MKEY_NAME,
	IDX_MKEY_TEL,
	IDX_MKEY_ISSUECOUNT,
	IDX_MKEY_PERIOD,
	IDX_MKEY_AUTO,
	IDX_MKEY_STATUS,
	IDX_MKEY_KEYNO,
	IDX_MKEY_UUID,
};


class CSetMKeyRenewalListDlg : public CDialog
{
	HWND m_hWait;
	int nSelectIndex;
// Construction
public:
	void SendManualSynch(long nIdx);
	void InsertName(long nSelectIdx, long uid);	
	void RefreshControls();
	CSetMKeyRenewalListDlg(CWnd* pParent = NULL);   // standard constructor

// Dialog Data
	//{{AFX_DATA(CSetMKeyRenewalListDlg)
	enum { IDD = IDD_SET_MOBILEKEY_RENEWAL_LIST };
	CDateTimeCtrl	m_Manual_dtcEnd;
	CDateTimeCtrl	m_Manual_dtcStart;
	CComboBox	m_cbAutoUpdate;
	CDateTimeCtrl	m_dtcEnd;
	CDateTimeCtrl	m_dtcStart;
	CListCtrlView	m_lclist;
	COleDateTime	m_odtStart;
	COleDateTime	m_odtEnd;
	BOOL	m_IsAutoUpdate;
	int		m_nAutoUpdate;
	COleDateTime	m_Manual_dtStart;
	COleDateTime	m_Manual_dtEnd;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CSetMKeyRenewalListDlg)
	public:
	virtual BOOL PreTranslateMessage(MSG* pMsg);
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CSetMKeyRenewalListDlg)
	virtual BOOL OnInitDialog();
	afx_msg void OnBtnSearch();
	afx_msg LRESULT OnSocketReceive(BYTE* rcvBuf, long rcvLen);
	afx_msg void OnDestroy();
	afx_msg void OnBtnUpdateset();
	afx_msg void OnBtnModify();
	afx_msg void OnClickListRenewal(NMHDR* pNMHDR, LRESULT* pResult);
	afx_msg void OnBtnManualApply();
	afx_msg void OnBtnSaveKeyno();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_SETMKEYRENEWALLISTDLG_H__46F8D2E1_50DF_4267_8DE1_3B0160989B02__INCLUDED_)
