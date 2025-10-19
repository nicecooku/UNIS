#if !defined(AFX_MEALADDCODEDLG_H__5F423E57_6098_49E2_9AF8_AB52A11D5D2C__INCLUDED_)
#define AFX_MEALADDCODEDLG_H__5F423E57_6098_49E2_9AF8_AB52A11D5D2C__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// MealAddCodeDlg.h : header file
//

/////////////////////////////////////////////////////////////////////////////
// CMealAddCodeDlg dialog

class CMealAddCodeDlg : public CDialog
{
// Construction
public:
	void RefreshData();
	void RefreshControls();
	CMealAddCodeDlg(CWnd* pParent = NULL);   // standard constructor

// Dialog Data
	//{{AFX_DATA(CMealAddCodeDlg)
	enum { IDD = IDD_MEAL_ADD_CODE };
	CComboBox	m_cbCode;
	CComboBox	m_cbMealType;
	CString	m_sMealType;
	CString	m_sName;
	CString	m_sCode;
	CString	m_sTime1;
	CString	m_sTime2;
	UINT	m_nMealLimit;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CMealAddCodeDlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CMealAddCodeDlg)
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	virtual BOOL OnInitDialog();
	afx_msg void OnBtClose();
	afx_msg void OnSelchangeCbCode();
	afx_msg void OnBtReset();
	afx_msg void OnKillfocusEdTime1();
	afx_msg void OnKillfocusEdTime2();
	afx_msg void OnBtAdd();
	afx_msg void OnBtRemove();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_MEALADDCODEDLG_H__5F423E57_6098_49E2_9AF8_AB52A11D5D2C__INCLUDED_)
