#if !defined(AFX_SETDATABASECONFIGDLG_H__7890E5B9_47FA_4776_B233_3A4B52A63169__INCLUDED_)
#define AFX_SETDATABASECONFIGDLG_H__7890E5B9_47FA_4776_B233_3A4B52A63169__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// SetDatabaseConfigDlg.h : header file
//

bool GetDatabaseInfo();
bool SetDatabaseInfo();

/////////////////////////////////////////////////////////////////////////////
// CSetDatabaseConfigDlg dialog

class CSetDatabaseConfigDlg : public CDialog
{
// Construction
public:
	CSetDatabaseConfigDlg(CWnd* pParent = NULL);   // standard constructor
	void RefreshControls();
	bool SaveDatabaseInfo(int nDatabase);
	bool ShowDatabaseInfo(int nDatabase);

// Dialog Data
	DATABASE_INFO			dbMainInfo;
	EXPORT_DATABASE_INFO	dbExportInfo;

	//{{AFX_DATA(CSetDatabaseConfigDlg)
	enum { IDD = IDD_SET_DATABASE_CONFIG };
	CColorButton	m_btClose;
	CColorButton	m_btSet;
	BOOL	m_isEncrypt;
	CString	m_logonID;
	CString	m_logonPW;
	CString	m_odbcName;
	int		m_nDatabase;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CSetDatabaseConfigDlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CSetDatabaseConfigDlg)
	virtual BOOL OnInitDialog();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnBtSet();
	afx_msg void OnBtClose();
	afx_msg void OnSelchangeCbDatabase();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_SETDATABASECONFIGDLG_H__7890E5B9_47FA_4776_B233_3A4B52A63169__INCLUDED_)
