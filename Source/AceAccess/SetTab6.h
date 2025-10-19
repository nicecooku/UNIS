#if !defined(AFX_SETTAB6_H__996B5C57_9FB3_4119_A83D_88E8AD8D449D__INCLUDED_)
#define AFX_SETTAB6_H__996B5C57_9FB3_4119_A83D_88E8AD8D449D__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// SetTab6.h : header file
//

/////////////////////////////////////////////////////////////////////////////
// CSetTab6 dialog

class CSetTab6 : public CDialog
{
// Construction
public:
	void RefreshControls();
	CSetTab6(CWnd* pParent = NULL);   // standard constructor

// Dialog Data
	//{{AFX_DATA(CSetTab6)
	enum { IDD = IDD_SET_TERMINAL_CFG6 };
	CDateTimeCtrl	m_dtSnack2;
	CDateTimeCtrl	m_dtSnack1;
	CDateTimeCtrl	m_dtLunch2;
	CDateTimeCtrl	m_dtLunch1;
	CDateTimeCtrl	m_dtLatesnack2;
	CDateTimeCtrl	m_dtLatesnack1;
	CDateTimeCtrl	m_dtDinner2;
	CDateTimeCtrl	m_dtDinner1;
	CDateTimeCtrl	m_dtBreakfast2;
	CDateTimeCtrl	m_dtBreakfast1;
	CTime	m_tmBreakfast1;
	CTime	m_tmBreakfast2;
	CTime	m_tmDinner1;
	CTime	m_tmDinner2;
	CTime	m_tmLatesnack1;
	CTime	m_tmLatesnack2;
	CTime	m_tmLunch1;
	CTime	m_tmLunch2;
	CTime	m_tmSnack1;
	CTime	m_tmSnack2;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CSetTab6)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CSetTab6)
	virtual BOOL OnInitDialog();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_SETTAB6_H__996B5C57_9FB3_4119_A83D_88E8AD8D449D__INCLUDED_)
