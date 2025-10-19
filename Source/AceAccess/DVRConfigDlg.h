#if !defined(AFX_DVRCONFIGDLG_H__66F36EEE_098A_461B_AAB8_E0111074E128__INCLUDED_)
#define AFX_DVRCONFIGDLG_H__66F36EEE_098A_461B_AAB8_E0111074E128__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// DVRConfigDlg.h : header file
//

/////////////////////////////////////////////////////////////////////////////
// CDVRConfigDlg dialog

class CDVRConfigDlg : public CDialog
{
// Construction

	long m_nSelectIndex;

	
	long d_dvrID;				long l_dvrID;
	char d_dvrIP[100 + 1];		long l_dvrIP;
	long d_dvrPort;				long l_dvrPort;
	char d_dvrLoginID[100 + 1];	long l_dvrLoginID;
	char d_dvrLoginPW[100 + 1];	long l_dvrLoginPW;
	long d_prevTime;			long l_prevTime;


public:
	BOOL CheckListExist(long dvrID);
	void ReadData();
	BOOL CheckValidate();
	void RefreshControls();
	CDVRConfigDlg(CWnd* pParent = NULL);   // standard constructor

// Dialog Data
	//{{AFX_DATA(CDVRConfigDlg)
	enum { IDD = IDD_DVR_CONFIG };
	CComboBox	m_cbDVR;
	CListCtrl	m_lcdvr;
	CString	m_sIP;
	int		m_nDVRID;
	CString	m_sLoginID;
	CString	m_sLoginPW;
	UINT	m_nPort;
	UINT	m_nPrevTime;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CDVRConfigDlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CDVRConfigDlg)
	afx_msg void OnBtnAdd();
	virtual BOOL OnInitDialog();
	afx_msg void OnBtnModify();
	afx_msg void OnBtnDelete();
	afx_msg void OnBtnClose();
	afx_msg void OnClickListDvr(NMHDR* pNMHDR, LRESULT* pResult);
	afx_msg void OnDeltaposSpin1(NMHDR* pNMHDR, LRESULT* pResult);
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_DVRCONFIGDLG_H__66F36EEE_098A_461B_AAB8_E0111074E128__INCLUDED_)
