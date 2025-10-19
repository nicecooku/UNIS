#if !defined(AFX_DETAILWORKTIMEDLG_H__11763092_0460_44B7_8BAC_598BC7D99CF9__INCLUDED_)
#define AFX_DETAILWORKTIMEDLG_H__11763092_0460_44B7_8BAC_598BC7D99CF9__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// DetailWorkTimeDlg.h : header file
//

/////////////////////////////////////////////////////////////////////////////
// CDetailWorkTimeDlg dialog

class CDetailWorkTimeDlg : public CDialog
{
// Construction
public:
	CDetailWorkTimeDlg(CWnd* pParent = NULL);   // standard constructor
	void RefreshControls();
	void RefreshData();

// Dialog Data
	CString	strTitle;
	stWorkTimeDetail	wt;
	stSumTimeDetail		st;

	//{{AFX_DATA(CDetailWorkTimeDlg)
	enum { IDD = IDD_DETAIL_WORK_TIME };
	CColorButton	m_btSet;
	CColorButton	m_btCancel;
	CXPGroupBox	m_frSetWorkTime;
	CXPGroupBox	m_frSetSummary;
	int		m_nSumTrans;
	CString	m_sTimeUnit;
	CString	m_sAddSum;
	CString	m_sAddTime;
	CString	m_sAddTimeCondi;
	CString	m_sDelSum;
	CString	m_sDelTime;
	CString	m_sDelTimeCondi;
	CString	m_sSumMax;
	CString	m_sSumMin;
	CString	m_sTimeMax;
	CString	m_sTimeMin;
	long	m_nTimeRate;
	long	m_nAddSumCondi;
	long	m_nDelSumCondi;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CDetailWorkTimeDlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CDetailWorkTimeDlg)
	virtual BOOL OnInitDialog();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnBtSet();
	afx_msg void OnBtCancel();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_DETAILWORKTIMEDLG_H__11763092_0460_44B7_8BAC_598BC7D99CF9__INCLUDED_)
