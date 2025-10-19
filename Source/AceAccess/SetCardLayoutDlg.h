#if !defined(AFX_SETCARDLAYOUTDLG_H__A78D5F1E_6B36_488E_9D87_A397CF95BF2C__INCLUDED_)
#define AFX_SETCARDLAYOUTDLG_H__A78D5F1E_6B36_488E_9D87_A397CF95BF2C__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// SetCardLayoutDlg.h : header file
//
#include "DlgTabCtrl.h"
/////////////////////////////////////////////////////////////////////////////
// CSetCardLayoutDlg dialog

class CSetCardLayoutDlg : public CDialog
{
// Construction
public:
	CSetCardLayoutDlg(CWnd* pParent = NULL);   // standard constructor
	void RefreshControls();
	CDialog *pTabDlg[2];
	void SaveDataCardLayout(CWnd *pTab);
	void SaveFpCardLayout(CWnd *pTab);
	void SetColorButton();

// Dialog Data
	//{{AFX_DATA(CSetCardLayoutDlg)
	enum { IDD = IDD_SET_CARDLAYOUT };
	CColorButton	m_btnSet;
	CColorButton	m_btnClose;
	CDlgTabCtrl		m_tabCtrl;
	CString m_sCardSize;
	int		m_nTotalSector;
	int		m_nCardType;
	//}}AFX_DATA


// Overrides
	long d_cardsize;		long l_cardsize;
	long d_cardtype;		long l_cardtype;
	long d_readtype;		long l_readtype;
	long d_templatesize;	long l_templatesize;
	long d_templatecount;	long l_templatecount;
	long d_index;			long l_index;
	long d_sector;			long l_sector;
	long d_block;			long l_block;
	long d_start;			long l_start;
	long d_length;			long l_length;
	long d_keytype;			long l_keytype;
	char d_keyvalue[20];	long l_keyvalue;
	char d_AIDCode[17];		long l_AIDCode;
	
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CSetCardLayoutDlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CSetCardLayoutDlg)
	virtual BOOL OnInitDialog();
	afx_msg void OnBtSet();
	afx_msg void OnBtClose();
	afx_msg void OnSelchangeCbCardSize();
	afx_msg void OnRbCardType();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnBtSendtoterminal();
	//}}AFX_MSG
	afx_msg void OnChangeTab(UINT wParam, LONG lParam);
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_SETCARDLAYOUTDLG_H__A78D5F1E_6B36_488E_9D87_A397CF95BF2C__INCLUDED_)
