// UDBTestDlg.h : header file
//

#if !defined(AFX_UDBTESTDLG_H__66E36ABE_ABB1_4938_86EE_3F2B8E757570__INCLUDED_)
#define AFX_UDBTESTDLG_H__66E36ABE_ABB1_4938_86EE_3F2B8E757570__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

#include "../Common/UDBClient/UDBClient.h"

/////////////////////////////////////////////////////////////////////////////
// CUDBTestDlg dialog

class CUDBTestDlg : public CDialog
{
// Construction
public:
	CUDBTestDlg(CWnd* pParent = NULL);	// standard constructor

// Dialog Data
	CUDBClient	dbsvr;
	CUDBClient	dbsvr2;
	BYTE		retVal;
	BYTE		errType;
	char		errCode[10];
	bool		fLoop;
	//{{AFX_DATA(CUDBTestDlg)
	enum { IDD = IDD_UDBTEST_DIALOG };
	CListCtrl	m_lclist;
	CIPAddressCtrl	m_serverIP;
	UINT	m_serverPORT;
	CString	m_msg;
	CString	m_aaa;
	long	m_bbb;
	CString	m_dns;
	CString	m_id;
	CString	m_pwd;
	//}}AFX_DATA

	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CUDBTestDlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);	// DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CUDBTestDlg)
	virtual BOOL OnInitDialog();
	afx_msg void OnBtSvrConnect();
	afx_msg void OnBtSvrDisconnect();
	afx_msg void OnBtDbConnect();
	afx_msg void OnBtDbDisconnect();
	afx_msg void OnBtRecordRead();
	afx_msg void OnBtFetchRead();
	afx_msg void OnBtRecordWrite();
	afx_msg void OnBtFetchWrite();
	afx_msg void OnBtRecordDelete();
	afx_msg void OnBtExecute();
	afx_msg void OnBtRecordUpdate();
	afx_msg void OnBtGetSource();
	afx_msg void OnBtSetEntry();
	afx_msg void OnBtTest();
	afx_msg void OnBtLoopStart();
	afx_msg void OnBtLoopStop();
	afx_msg void OnBtDbConnect2();
	afx_msg void OnBtDbDisconnect2();
	afx_msg void OnBtSvrConnect2();
	afx_msg void OnBtSvrDisconnect2();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_UDBTESTDLG_H__66E36ABE_ABB1_4938_86EE_3F2B8E757570__INCLUDED_)
