#if !defined(AFX_MOBILEKEYBATCHDLG_H__56BC9B89_7052_4E64_89A8_284D1A451D42__INCLUDED_)
#define AFX_MOBILEKEYBATCHDLG_H__56BC9B89_7052_4E64_89A8_284D1A451D42__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// MobileKeyBatchDlg.h : header file
//


#include "ListCtrlView.h"
/////////////////////////////////////////////////////////////////////////////
// CMobileKeyBatchDlg dialog

enum
{
	IDX_MKEY_BATCH_MARK = 0,
	IDX_MKEY_BATCH_ID,
	IDX_MKEY_BATCH_NAME,
	IDX_MKEY_BATCH_UNIQUE,	
	IDX_MKEY_BATCH_COUNTRYCODE,
	IDX_MKEY_BATCH_PHONE,
	IDX_MKEY_BATCH_PERIOD,
	IDX_MKEY_BATCH_STATUS
};

class CMobileKeyBatchDlg : public CDialog
{

// Construction
public:
	void SendImkeyNowIssue(SEND_MOBILEKEY_TO_USER_INFO stSendMobileKeyUserInfo, long nRow);
	void RefreshControls();
	CMobileKeyBatchDlg(CWnd* pParent = NULL);   // standard constructor

// Dialog Data
	//{{AFX_DATA(CMobileKeyBatchDlg)
	enum { IDD = IDD_MOBILEKEY_BATCH };
	CDateTimeCtrl	m_odtStart;
	CListCtrlView	m_lcUser;
	COleDateTime	m_dtStart;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CMobileKeyBatchDlg)
	public:
	virtual BOOL PreTranslateMessage(MSG* pMsg);
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CMobileKeyBatchDlg)
	afx_msg LRESULT OnSocketReceive(BYTE* rcvBuf, long rcvLen);
	virtual BOOL OnInitDialog();
	afx_msg void OnBtnSearch();
	afx_msg void OnRdLimit1month();
	afx_msg void OnRdNewImkey();
	afx_msg void OnBtnAllapply();
	afx_msg void OnDestroy();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_MOBILEKEYBATCHDLG_H__56BC9B89_7052_4E64_89A8_284D1A451D42__INCLUDED_)
