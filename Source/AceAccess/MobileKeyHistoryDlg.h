#if !defined(AFX_MOBILEKEYHISTORYDLG_H__74D17D0A_881F_4774_9BF3_61863A8989FE__INCLUDED_)
#define AFX_MOBILEKEYHISTORYDLG_H__74D17D0A_881F_4774_9BF3_61863A8989FE__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// MobileKeyHistoryDlg.h : header file
//

/////////////////////////////////////////////////////////////////////////////
// CMobileKeyHistoryDlg dialog

enum
{	
	IDX_MKEY_LOG_ID,
	IDX_MKEY_LOG_NAME,
	IDX_MKEY_LOG_PHONE,	
	IDX_MKEY_LOG_PERIOD,
	IDX_MKEY_LOG_EMAIL,	//관리자 이메일
	IDX_MKEY_LOG_STATUS,
	IDX_MKEY_LOG_UUID
};

class CMobileKeyHistoryDlg : public CDialog
{
// Construction
	CString m_strUserID;
	CString m_strUserName;
	CString m_strPhoneNo;
public:
	void RequestImkeyLog(long nIdx);
	void RefreshControls();
	CMobileKeyHistoryDlg(CWnd* pParent = NULL);   // standard constructor

// Dialog Data
	//{{AFX_DATA(CMobileKeyHistoryDlg)
	enum { IDD = IDD_MOBILEKEY_HISTORY };
	CListCtrlEx	m_lcLog;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CMobileKeyHistoryDlg)
	public:
	virtual BOOL PreTranslateMessage(MSG* pMsg);
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CMobileKeyHistoryDlg)
	virtual BOOL OnInitDialog();
	afx_msg LRESULT OnSocketReceive(BYTE* rcvBuf, long rcvLen);
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnDestroy();
	afx_msg void OnBtnSearch();
	afx_msg void OnBtnIssueLog();
	afx_msg void OnClickListList(NMHDR* pNMHDR, LRESULT* pResult);
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
private:
	int m_nSelectIndex;
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_MOBILEKEYHISTORYDLG_H__74D17D0A_881F_4774_9BF3_61863A8989FE__INCLUDED_)
