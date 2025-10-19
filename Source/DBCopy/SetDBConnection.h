#if !defined(AFX_SETDBCONNECTION_H__FA926B75_F91F_4848_B41C_FAA7CF363376__INCLUDED_)
#define AFX_SETDBCONNECTION_H__FA926B75_F91F_4848_B41C_FAA7CF363376__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// SetDBConnection.h : header file
//

/////////////////////////////////////////////////////////////////////////////
// CSetDBConnection dialog

class CSetDBConnection : public CDialog
{
// Construction
public:
	CSetDBConnection(CWnd* pParent = NULL);   // standard constructor

// Dialog Data
	//{{AFX_DATA(CSetDBConnection)
	enum { IDD = IDD_SET_DBCONNECT };
	CString	m_destOdbcName;
	CString	m_destUserID;
	CString	m_destUserPwd;
	CString	m_odbcName;
	CString	m_userID;
	CString	m_userPwd;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CSetDBConnection)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CSetDBConnection)
	afx_msg void OnBtApply();
	afx_msg void OnBtCancel();
	virtual BOOL OnInitDialog();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_SETDBCONNECTION_H__FA926B75_F91F_4848_B41C_FAA7CF363376__INCLUDED_)
