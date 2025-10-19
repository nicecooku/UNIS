#if !defined(AFX_ACCESSSHIFTSCHEDULEDLG_H__8D4D7CA9_F41C_4F2F_9EB1_5E85DDC6BE0D__INCLUDED_)
#define AFX_ACCESSSHIFTSCHEDULEDLG_H__8D4D7CA9_F41C_4F2F_9EB1_5E85DDC6BE0D__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// AccessShiftScheduleDlg.h : header file
//

#include "ListSchedule.h"

/////////////////////////////////////////////////////////////////////////////
// CAccessShiftScheduleDlg dialog

class CAccessShiftScheduleDlg : public CDialog
{
// Construction
public:
	CAccessShiftScheduleDlg(CWnd* pParent = NULL);   // standard constructor
	void RefreshControls();
	bool LoadAccessShiftSchedule();
	bool SaveAccessShiftSchedule();
	bool GetAccessShiftScheduleData();

// Dialog Data
	CString		strCode;
	bool	fModify;
	char	d_AccessGroup[SIZE_CODE4+1];	long l_AccessGroup;
	char	d_BasicDate[SIZE_DATEONLY+1];	long l_BasicDate;
	long	d_SpinDays;						long l_SpinDays;
	char	d_ShiftCode[256];				long l_ShiftCode;

	//{{AFX_DATA(CAccessShiftScheduleDlg)
	enum { IDD = IDD_ACCESS_SHIFT_SCHEDULE };
	CColorButton	m_btSend;
	CColorButton	m_btSave;
	CListSchedule	m_lcSchedule;
	CListCtrlEx	m_lcList;
	CXPGroupBox	m_frSetSchedule;
	CColorButton	m_btClose;
	CColorButton	m_btDelete;
	CColorButton	m_btModify;
	CColorButton	m_btInsert;
	CString	m_sCode;
	CString	m_sName;
	COleDateTime	m_tBasicDay;
	CString	m_sHoliCode;
	CString	m_sHoliShift;
	int		m_nSpinCount;
	CString	m_strAccessGroup;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CAccessShiftScheduleDlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CAccessShiftScheduleDlg)
	virtual BOOL OnInitDialog();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnBtInsert();
	afx_msg void OnBtModify();
	afx_msg void OnBtDelete();
	afx_msg void OnBtClose();
	afx_msg void OnSelchangeCbSpinCount();
	afx_msg void OnItemchangedLcList(NMHDR* pNMHDR, LRESULT* pResult);
	afx_msg void OnDatetimechangeDtBasicDay(NMHDR* pNMHDR, LRESULT* pResult);
	afx_msg void OnBtSave();
	afx_msg void OnBtSendToTerminal();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_ACCESSSHIFTSCHEDULEDLG_H__8D4D7CA9_F41C_4F2F_9EB1_5E85DDC6BE0D__INCLUDED_)
