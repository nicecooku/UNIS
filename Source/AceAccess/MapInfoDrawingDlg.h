#if !defined(AFX_MAPINFODRAWINGDLG_H__428DF6A5_C972_11D3_B970_00105A6CDAC0__INCLUDED_)
#define AFX_MAPINFODRAWINGDLG_H__428DF6A5_C972_11D3_B970_00105A6CDAC0__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// MapInfoDrawingDlg.h : header file
//

/////////////////////////////////////////////////////////////////////////////
// CMapInfoDrawingDlg dialog

class CMapInfoDrawingDlg : public CDialog
{
// Construction
public:
	CMapInfoDrawingDlg(CWnd* pParent = NULL);   // standard constructor
	void RefreshControls();

// Dialog Data
	char	itemCode[SIZE_CODE4+1];

	UINT	m_closeTimer;
	//{{AFX_DATA(CMapInfoDrawingDlg)
	enum { IDD = IDD_MAP_INFO_DRAWING };
	CString	m_name;
	CString	m_code;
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
	//{{AFX_VIRTUAL(CMapInfoDrawingDlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CMapInfoDrawingDlg)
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

#endif // !defined(AFX_MAPINFODRAWINGDLG_H__428DF6A5_C972_11D3_B970_00105A6CDAC0__INCLUDED_)
