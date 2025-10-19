#if !defined(AFX_REGWORKSHIFTDLG_H__F395713A_4EF7_480B_B029_3BB4FC824C8A__INCLUDED_)
#define AFX_REGWORKSHIFTDLG_H__F395713A_4EF7_480B_B029_3BB4FC824C8A__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// RegWorkShiftDlg.h : header file
//

/////////////////////////////////////////////////////////////////////////////
// CRegWorkShiftDlg dialog

class CRegWorkShiftDlg : public CDialog
{
// Construction
public:
	CRegWorkShiftDlg(CWnd* pParent = NULL);   // standard constructor
	void RefreshControls();
	bool RefreshData(LPCSTR code = "");
	bool GetShiftData();

// Dialog Data
	stShiftData	sd;
	CString		strCode;
	//{{AFX_DATA(CRegWorkShiftDlg)
	enum { IDD = IDD_REG_WORK_SHIFT };
	CColorButton	m_btDetailInout;
	CXPGroupBox	m_frSetWorkTime;
	CXPGroupBox	m_frSetInout;
	CListCtrlEx	m_lcList;
	CXPGroupBox	m_frInputInfo;
	CColorButton	m_btRegist;
	CColorButton	m_btModify;
	CColorButton	m_btDetailWorkShift;
	CColorButton	m_btDelete;
	CColorButton	m_btClose;
	BOOL	m_bLackTime;
	BOOL	m_bLateTime;
	CString	m_sCode;
	CString	m_sName;
	int		m_nShift1Type;
	int		m_nShift2Type;
	int		m_nShift3Type;
	int		m_nShift4Type;
	int		m_nShift5Type;
	int		m_nShift1Work;
	int		m_nShift2Work;
	int		m_nShift3Work;
	int		m_nShift4Work;
	int		m_nShift5Work;
	CString	m_sLackTime;
	CString	m_sLateTime;
	CString	m_sShift1Time1;
	CString	m_sShift1Time2;
	CString	m_sShift2Time1;
	CString	m_sShift2Time2;
	CString	m_sShift3Time1;
	CString	m_sShift3Time2;
	CString	m_sShift4Time1;
	CString	m_sShift4Time2;
	CString	m_sShift5Time1;
	CString	m_sShift5Time2;
	int		m_nInOutMode;
	CString	m_sRangeTime1;
	CString	m_sRangeTime2;
	BOOL	m_bMultiRange;
	BOOL	m_bIgnoreAbsent;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CRegWorkShiftDlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CRegWorkShiftDlg)
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	virtual BOOL OnInitDialog();
	afx_msg void OnBtRegist();
	afx_msg void OnBtModify();
	afx_msg void OnBtDetailWorkShift();
	afx_msg void OnBtDelete();
	afx_msg void OnBtClose();
	afx_msg void OnSelchangeCbShift1Work();
	afx_msg void OnSelchangeCbShift2Work();
	afx_msg void OnSelchangeCbShift3Work();
	afx_msg void OnSelchangeCbShift4Work();
	afx_msg void OnSelchangeCbShift5Work();
	afx_msg void OnSelchangeCbShift1Type();
	afx_msg void OnSelchangeCbShift2Type();
	afx_msg void OnSelchangeCbShift3Type();
	afx_msg void OnSelchangeCbShift4Type();
	afx_msg void OnSelchangeCbShift5Type();
	afx_msg void OnChLackTime();
	afx_msg void OnChLateTime();
	afx_msg void OnItemchangedLcList(NMHDR* pNMHDR, LRESULT* pResult);
	afx_msg void OnBtDetailInout();
	afx_msg void OnChMultiRange();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_REGWORKSHIFTDLG_H__F395713A_4EF7_480B_B029_3BB4FC824C8A__INCLUDED_)
