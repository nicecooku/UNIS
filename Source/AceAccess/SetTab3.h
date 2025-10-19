#if !defined(AFX_SETTAB3_H__1B01218C_ECF9_406D_A8C5_1176117CF053__INCLUDED_)
#define AFX_SETTAB3_H__1B01218C_ECF9_406D_A8C5_1176117CF053__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

#include "colorbutton.h"
#include "XPGroupBox.h"
#include "RulerSliderEx.h"
#include "RulerDayEx.h"

// SetTab3.h : header file
//
/////////////////////////////////////////////////////////////////////////////
// CSetTab3 dialog

class CSetTab3 : public CDialog
{
// Construction
public:
	CSetTab3(CWnd* pParent = NULL);   // standard constructor
	void ChangeControlStatus(BOOL status);
	void RefreshControls();
	void GetTime(int Pos, BYTE *bttime);
	void SetColorButton();
	void UpdateTab();

	BYTE  m_scheduletmp[300];
	BYTE  m_scheduletype[30];
	int	  m_type;
	int	  m_MaxSlider;
//	CXPGroupBox		m_frame;
	CColorButton	m_btnApply;
// Dialog Data
	//{{AFX_DATA(CSetTab3)
	enum { IDD = IDD_SET_TERMINAL_CFG3 };
	CRulerDayEx	m_rDay[10];
	CComboBox	m_cbCopy;
	CRulerSliderEx m_LockSlider;
	CRulerSliderEx m_OpenSlider;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CSetTab3)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CSetTab3)
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	virtual BOOL OnInitDialog();
	afx_msg void OnSysCommand(UINT nID, LPARAM lParam);
	afx_msg void OnChangeSlider(WPARAM wParam, LPARAM lParam);
	afx_msg void OnSelectSlider(WPARAM wParam, LPARAM lParam);
	afx_msg void OnBtApply();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_SETTAB3_H__1B01218C_ECF9_406D_A8C5_1176117CF053__INCLUDED_)
