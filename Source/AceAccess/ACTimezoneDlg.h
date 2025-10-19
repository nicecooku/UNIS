#if !defined(AFX_SETTIMEZONEDLG_H__D44A523D_4DFE_4613_8AAB_A56483F9BAD7__INCLUDED_)
#define AFX_SETTIMEZONEDLG_H__D44A523D_4DFE_4613_8AAB_A56483F9BAD7__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// SetTimezoneDlg.h : header file
//
#include "RulerSliderEx.h"

class CRulerSliderEx;
/////////////////////////////////////////////////////////////////////////////
// CACTimezoneDlg dialog

class CACTimezoneDlg : public CDialog
{
// Construction
public:
	long			m_nAuthTypeSelectCount;

	BYTE			m_Timezone[60];
//	CXPGroupBox		m_frmTimezone;
	CColorButton	m_btnInit;
	CColorButton	m_btnOk;
	CColorButton	m_btnCancel;	
	BYTE			m_ProcType;
	int				m_MaxSlider;
public:
	BOOL CheckAuthTypeCount();
	void DisplayAuthProperty(AUTH_PROPERTY auth_property);
	CACTimezoneDlg(CWnd* pParent = NULL);   // standard constructor
	void SetColorButton();
	void GetTime(int Pos, BYTE *bttime);
	void ResetTime(void);
	void RefreshControls();	//by_sohn_20080714
// Dialog Data
	//{{AFX_DATA(CACTimezoneDlg)
	enum { IDD = IDD_AC_TIMEZONE };
//	CComboBox	m_cbAuthType;
	CRulerSliderEx	m_SliderCtrl;
	CComboBox		m_cbCode;
	CString	m_strCodeName;
	CString	m_strCode;
	int		m_andor;
	BOOL	m_IsCard;
	BOOL	m_IsFace;
	BOOL	m_IsFpCard;
	BOOL	m_IsFp;
	BOOL	m_IsIris;
	BOOL	m_IsMobileKey;
	BOOL	m_IsPw;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CACTimezoneDlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CACTimezoneDlg)
	virtual BOOL OnInitDialog();
	afx_msg void OnChangeSlider(WPARAM wParam, LPARAM lParam);
	afx_msg void OnSelectSlider(WPARAM wParam, LPARAM lParam);
	virtual void OnOK();
	afx_msg void OnSelchangeCbTimezone();
	afx_msg void OnEditchangeCbTimezone();
	afx_msg void OnChangeEdName();
	afx_msg void OnBtInitialize();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnChFp();
	afx_msg void OnChFpcard();
	afx_msg void OnChPw();
	afx_msg void OnChCard();
	afx_msg void OnChFace();
	afx_msg void OnChMobilekey();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_SETTIMEZONEDLG_H__D44A523D_4DFE_4613_8AAB_A56483F9BAD7__INCLUDED_)
