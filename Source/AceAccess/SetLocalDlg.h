#if !defined(AFX_SETLOCALDLG_H__98900325_C398_476B_89BA_B8B2F2C18ECA__INCLUDED_)
#define AFX_SETLOCALDLG_H__98900325_C398_476B_89BA_B8B2F2C18ECA__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// SetLocalDlg.h : header file
//
#include "ListCtrlView.h"
#include "ListCtrlEx.h"

// Client Config Function
bool GetClientConfig();
bool SetClientConfig();

/////////////////////////////////////////////////////////////////////////////
// CSetLocalDlg dialog

class CSetLocalDlg : public CDialog
{
// Construction
public:
	CSetLocalDlg(CWnd* pParent = NULL);   // standard constructor
	CWnd	*pDlg; // Parent Dlg
	
	int DoModal();
	void RefreshControls();	
// Dialog Data
	//{{AFX_DATA(CSetLocalDlg)
	enum { IDD = IDD_SET_LOCAL };
	CColorButton	m_btnPrintFont;
	CColorButton	m_btnClose;
	CColorButton	m_btnModify;
	CIPAddressCtrl	m_udbServerIP;
	CIPAddressCtrl	m_aceServerIP;
	CListCtrlView	m_lclist;
	int		m_maxpopup;
	int		m_closetime;
	int		m_popupsize;
	BOOL	m_traylogon;
	long	m_maxListNum;
	long	m_maxSearchNum;
	CString	m_printfontname;
	long	m_printfontsize;
	long	m_udbServerPort;
	long	m_aceServerPort;
	BOOL	m_bMonitorTerminal;
	BOOL	m_bMonitorClient;
	long	m_nMonitorWidth;
	BOOL	m_bMapDrawingList;
	int		m_nDoorRemoteCtrl;
	//}}AFX_DATA

// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CSetLocalDlg)
	public:
	virtual BOOL PreTranslateMessage(MSG* pMsg);
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CSetLocalDlg)
	virtual BOOL OnInitDialog();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);	
	afx_msg void OnBtClose();
	afx_msg void OnBtModify();
	afx_msg void OnBtPrintFont();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_SETLOCALDLG_H__98900325_C398_476B_89BA_B8B2F2C18ECA__INCLUDED_)
