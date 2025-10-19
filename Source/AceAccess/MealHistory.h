#if !defined(AFX_MEALHISTORY_H__21D6B1BA_C774_4B08_93E8_0EE2909D03A7__INCLUDED_)
#define AFX_MEALHISTORY_H__21D6B1BA_C774_4B08_93E8_0EE2909D03A7__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// MealHistory.h : header file
//

/////////////////////////////////////////////////////////////////////////////
// CMealHistory dialog

enum {
	MEAL_HISTORY_STATSDATE = 0,
	MEAL_HISTORY_DATE,
	MEAL_HISTORY_TERMINALID,
	MEAL_HISTORY_USERID,
	MEAL_HISTORY_USERNAME,
	MEAL_HISTORY_UNIQUEID,
	MEAL_HISTORY_OFFICE,
	MEAL_HISTORY_POST,
	MEAL_HISTORY_MEALTYPE,
	MEAL_HISTORY_MEALCNT,
	MEAL_HISTORY_MEALAMT,
	MEAL_HISTORY_RESULT,
};

class CMealHistory : public CDialog
{
// Construction
public:
	HWND m_hWait;
	void SaveTextFile(CString sPath);
	void MakeWhere(CString& strWhere);
	void MoveToWindow(CWnd* pSrcWin, CWnd* pDstWin);
	void ShowOfficePost(BOOL bShow);
	void ChangeKeyItemByTarget();
	void InitializeData();
	void RefreshControls();
	CMealHistory(CWnd* pParent = NULL);   // standard constructor

// Dialog Data
	//{{AFX_DATA(CMealHistory)
	enum { IDD = IDD_MEAL_HISTORY };
	CDateTimeCtrl	m_dtTime2;
	CDateTimeCtrl	m_dtTime1;
	CComboBox	m_cbTarget;
	CComboBox	m_cbResult;
	CComboBox	m_cbMealType;
	CComboBox	m_cbKey;
	CComboBox	m_cbOffice;
	CComboBox	m_cbPost;
	CListCtrlEx	m_lcMeal;
	CString	m_sKey;
	CString	m_sMealType;
	CString	m_sResult;
	CString	m_sTarget;
	CString	m_sOffice;
	CString	m_sPost;
	CTime	m_tmTime1;
	CTime	m_tmTime2;
	CString	m_edResult;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CMealHistory)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CMealHistory)
	virtual BOOL OnInitDialog();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnBtClose();
	afx_msg void OnSelchangeCbTarget();
	afx_msg void OnBtSearch();
	afx_msg void OnBtExcel();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_MEALHISTORY_H__21D6B1BA_C774_4B08_93E8_0EE2909D03A7__INCLUDED_)
