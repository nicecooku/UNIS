#if !defined(AFX_MEALADDMEALCODEDLG_H__CDDF03F5_8956_4DBC_B81E_AC529D3F12BC__INCLUDED_)
#define AFX_MEALADDMEALCODEDLG_H__CDDF03F5_8956_4DBC_B81E_AC529D3F12BC__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// MealAddMealCodeDlg.h : header file
//

/////////////////////////////////////////////////////////////////////////////
// CMealAddMealCodeDlg dialog

class CMealAddMealCodeDlg : public CDialog
{
// Construction
public:
	void PeriodSringToCTime(char* szPeriod, CTime& tm1, CTime& tm2);
	void DateStringToCTime(char* szDate, CTime& date);
	void RefreshData();
	void RefreshControls();
	CMealAddMealCodeDlg(CWnd* pParent = NULL);   // standard constructor

// Dialog Data
	//{{AFX_DATA(CMealAddMealCodeDlg)
	enum { IDD = IDD_MEAL_ADD_MEALCODE };
	CListCtrlEx	m_lstList;
	CComboBox	m_cbCode;
	CString	m_sCode;
	CString	m_sName;
	CTime	m_tmDate1;
	CTime	m_tmDate2;
	BOOL	m_bPeriod;
	UINT	m_nDayLimit;
	UINT	m_nMonthLimit;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CMealAddMealCodeDlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CMealAddMealCodeDlg)
	virtual BOOL OnInitDialog();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnBtClose();
	afx_msg void OnCkPeriod();
	afx_msg void OnSelchangeCbCode();
	afx_msg void OnBtReset();
	afx_msg void OnBtModify();
	afx_msg void OnBtRemove();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_MEALADDMEALCODEDLG_H__CDDF03F5_8956_4DBC_B81E_AC529D3F12BC__INCLUDED_)
