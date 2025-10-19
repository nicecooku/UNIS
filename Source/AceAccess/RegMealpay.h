#if !defined(AFX_REGMEALPAY_H__9D7ACA97_3A85_4D2E_8295_9988020A624C__INCLUDED_)
#define AFX_REGMEALPAY_H__9D7ACA97_3A85_4D2E_8295_9988020A624C__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// RegMealpay.h : header file
//

/////////////////////////////////////////////////////////////////////////////
// CRegMealpay dialog

#define MAX_PRICE	1000000000

class CRegMealpay : public CDialog
{
// Construction
public:
	BOOL CheckValidation();
	void RefreshControls();
	CRegMealpay(CWnd* pParent = NULL);   // standard constructor

// Dialog Data
	//{{AFX_DATA(CRegMealpay)
	enum { IDD = IDD_REG_MEALPAY };
	BOOL	m_bChkBreakfast;
	BOOL	m_bChkDinner;
	BOOL	m_bChkLateSnack;
	BOOL	m_bChkLunch;
	BOOL	m_bChkSnack;
	long	m_nBreakfast1;
	long	m_nBreakfast2;
	long	m_nBreakfast3;
	long	m_nBreakfast4;
	long	m_nDinner1;
	long	m_nDinner2;
	long	m_nDinner3;
	long	m_nDinner4;
	long	m_nLateSnack1;
	long	m_nLateSnack2;
	long	m_nLateSnack3;
	long	m_nLateSnack4;
	long	m_nLunch1;
	long	m_nLunch2;
	long	m_nLunch3;
	long	m_nLunch4;
	long	m_nSnack1;
	long	m_nSnack2;
	long	m_nSnack3;
	long	m_nSnack4;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CRegMealpay)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CRegMealpay)
	virtual BOOL OnInitDialog();
	afx_msg void OnChkBreakfast();
	afx_msg void OnChkDinner();
	afx_msg void OnChkLatesnack();
	afx_msg void OnChkLunch();
	afx_msg void OnChkSnack();
	afx_msg void OnBtnClose();
	afx_msg void OnBtnSet();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnChangeEdBreakfast1();
	afx_msg void OnChangeEdDinner1();
	afx_msg void OnChangeEdLatesnack1();
	afx_msg void OnChangeEdLunch1();
	afx_msg void OnChangeEdSnack1();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_REGMEALPAY_H__9D7ACA97_3A85_4D2E_8295_9988020A624C__INCLUDED_)
