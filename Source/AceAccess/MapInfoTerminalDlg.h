#if !defined(AFX_MAPINFOTERMINALDLG_H__428DF6A5_C972_11D3_B970_00105A6CDAC0__INCLUDED_)
#define AFX_MAPINFOTERMINALDLG_H__428DF6A5_C972_11D3_B970_00105A6CDAC0__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// MapInfoTerminalDlg.h : header file
//

/////////////////////////////////////////////////////////////////////////////
// CMapInfoTerminalDlg dialog

class CMapInfoTerminalDlg : public CDialog
{
// Construction
public:
	CMapInfoTerminalDlg(CWnd* pParent = NULL);   // standard constructor
	void RefreshControls();
	void RefreshContent();
	void RefreshData(long id);
	void SetDataToView();

// Dialog Data
	long	m_tid;
	UINT	m_closeTimer;
	//{{AFX_DATA(CMapInfoTerminalDlg)
	enum { IDD = IDD_MAP_INFO_TERMINAL };
	CString	m_id;
	CString	m_name;
	CString	m_remark;
	CString	m_office;
	CString	m_areain;
	CString m_areaout;
	COleDateTime	m_regdate;
	BOOL	m_fnmeal;
	BOOL	m_fnwork;
	BOOL	m_fnschool;
	CString	m_place;
	//}}AFX_DATA

	long	d_id;							long l_id;
	char	d_name[SIZE_NAME+1];			long l_name;
	long	d_fnwork;						long l_fnwork;
	long	d_fnmeal;						long l_fnmeal;
	long	d_fnschool;						long l_fnschool;
	char    d_version[SIZE_VERSION+1];		long l_version;
	char	d_office[SIZE_OFFICE_CODE+1];	long l_office;
	char	d_place[SIZE_PLACE+1];			long l_place;
	char    d_regdate[SIZE_DATETIME+1];		long l_regdate;
	long	d_passback;						long l_passback;
	char	d_areain[SIZE_CODE4+1];			long l_areain;
	char	d_areaout[SIZE_CODE4+1];		long l_areaout;
	char    d_remark[SIZE_REMARK+1];		long l_remark;

//	CXPGroupBox		m_frAdmin;

	CColorButton m_btnProcess;
	CColorButton m_btnClose;
	CColorButton m_btnAdd1;
	CColorButton m_btnDel1;
	CColorButton m_btnAdd2;
	CColorButton m_btnDel2;

// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CMapInfoTerminalDlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CMapInfoTerminalDlg)
	virtual BOOL OnInitDialog();
	afx_msg void OnBtClose();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnTimer(UINT nIDEvent);
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

/////////////////////////////////////////////////////////////////////////////

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_MAPINFOTERMINALDLG_H__428DF6A5_C972_11D3_B970_00105A6CDAC0__INCLUDED_)
