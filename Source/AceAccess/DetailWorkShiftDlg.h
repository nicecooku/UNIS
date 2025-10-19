#if !defined(AFX_DETAILWORKSHIFTDLG_H__7DD651D9_C88C_432E_A486_96D7A2E7A7FE__INCLUDED_)
#define AFX_DETAILWORKSHIFTDLG_H__7DD651D9_C88C_432E_A486_96D7A2E7A7FE__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// DetailWorkShiftDlg.h : header file
//

/////////////////////////////////////////////////////////////////////////////
// CDetailWorkShiftDlg dialog

class CDetailWorkShiftDlg : public CDialog
{
// Construction
public:
	CDetailWorkShiftDlg(CWnd* pParent = NULL);   // standard constructor
	void RefreshControls();
	void RefreshData();

// Dialog Data
	stShiftData		sd;
	//{{AFX_DATA(CDetailWorkShiftDlg)
	enum { IDD = IDD_DETAIL_WORK_SHIFT };
	CColorButton	m_btSet;
	CColorButton	m_btCancel;
	CXPGroupBox	m_frShift5;
	CXPGroupBox	m_frShift4;
	CXPGroupBox	m_frShift3;
	CXPGroupBox	m_frShift2;
	CXPGroupBox	m_frShift1;
	int		m_nShift1Work;
	int		m_nShift2Work;
	int		m_nShift3Work;
	int		m_nShift4Work;
	int		m_nShift5Work;
	CString	m_sTime1Unit;
	CString	m_sTime2Unit;
	CString	m_sTime3Unit;
	CString	m_sTime4Unit;
	CString	m_sTime5Unit;
	CString	m_sTime1Max;
	CString	m_sTime1Min;
	CString	m_sTime2Max;
	CString	m_sTime2Min;
	CString	m_sTime3Max;
	CString	m_sTime3Min;
	CString	m_sTime4Max;
	CString	m_sTime4Min;
	CString	m_sTime5Max;
	CString	m_sTime5Min;
	long	m_nTime1Rate;
	long	m_nTime2Rate;
	long	m_nTime3Rate;
	long	m_nTime4Rate;
	long	m_nTime5Rate;
	BOOL	m_bAutoOut1;
	BOOL	m_bAutoOut2;
	BOOL	m_bAutoOut3;
	BOOL	m_bAutoOut4;
	BOOL	m_bAutoOut5;
	int		m_nShift1Range;
	int		m_nShift2Range;
	int		m_nShift3Range;
	int		m_nShift4Range;
	int		m_nShift5Range;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CDetailWorkShiftDlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CDetailWorkShiftDlg)
	virtual BOOL OnInitDialog();
	afx_msg void OnBtSet();
	afx_msg void OnBtCancel();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnSelchangeCbShift1Range();
	afx_msg void OnSelchangeCbShift2Range();
	afx_msg void OnSelchangeCbShift3Range();
	afx_msg void OnSelchangeCbShift4Range();
	afx_msg void OnSelchangeCbShift5Range();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_DETAILWORKSHIFTDLG_H__7DD651D9_C88C_432E_A486_96D7A2E7A7FE__INCLUDED_)
