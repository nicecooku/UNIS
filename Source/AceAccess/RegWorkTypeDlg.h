#if !defined(AFX_REGWORKTYPEDLG_H__8D4D7CA9_F41C_4F2F_9EB1_5E85DDC6BE0D__INCLUDED_)
#define AFX_REGWORKTYPEDLG_H__8D4D7CA9_F41C_4F2F_9EB1_5E85DDC6BE0D__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// RegWorkTypeDlg.h : header file
//

#include "ListSchedule.h"

/////////////////////////////////////////////////////////////////////////////
// CRegWorkTypeDlg dialog

class CRegWorkTypeDlg : public CDialog
{
// Construction
public:
	CRegWorkTypeDlg(CWnd* pParent = NULL);   // standard constructor
	void RefreshControls();
	bool RefreshData(LPCSTR code = "");
	bool GetWorkTypeValue();

// Dialog Data
	stWorkData	wd;
	CString		strCode;
	//{{AFX_DATA(CRegWorkTypeDlg)
	enum { IDD = IDD_REG_WORK_TYPE };
	CListSchedule	m_lcSchedule;
	CListCtrlEx	m_lcList;
	CXPGroupBox	m_frSetSchedule;
	CXPGroupBox	m_frSetHoliday;
	CXPGroupBox	m_frDetailWorkTime;
	CXPGroupBox	m_frInputInfo;
	CColorButton	m_btClose;
	CColorButton	m_btDelete;
	CColorButton	m_btModify;
	CColorButton	m_btRegist;
	CColorButton	m_btDetailWorkTime6;
	CColorButton	m_btDetailWorkTime5;
	CColorButton	m_btDetailWorkTime4;
	CColorButton	m_btDetailWorkTime3;
	CColorButton	m_btDetailWorkTime2;
	CColorButton	m_btDetailWorkTime1;
	CString	m_sCode;
	CString	m_sName;
	COleDateTime	m_tBasicDay;
	CString	m_sHoliCode;
	CString	m_sHoliShift;
	int		m_nSpinCount;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CRegWorkTypeDlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CRegWorkTypeDlg)
	virtual BOOL OnInitDialog();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnBtDetailWorkTime1();
	afx_msg void OnBtDetailWorkTime2();
	afx_msg void OnBtDetailWorkTime3();
	afx_msg void OnBtDetailWorkTime4();
	afx_msg void OnBtDetailWorkTime5();
	afx_msg void OnBtDetailWorkTime6();
	afx_msg void OnBtRegist();
	afx_msg void OnBtModify();
	afx_msg void OnBtDelete();
	afx_msg void OnBtClose();
	afx_msg void OnSelchangeCbSpinCount();
	afx_msg void OnItemchangedLcList(NMHDR* pNMHDR, LRESULT* pResult);
	afx_msg void OnDatetimechangeDtBasicDay(NMHDR* pNMHDR, LRESULT* pResult);
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_REGWORKTYPEDLG_H__8D4D7CA9_F41C_4F2F_9EB1_5E85DDC6BE0D__INCLUDED_)
