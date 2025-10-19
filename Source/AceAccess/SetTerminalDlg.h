#if !defined(AFX_SETTERMINALDLG_H__C62FEAA8_F058_44CF_912B_50D91BA0FB53__INCLUDED_)
#define AFX_SETTERMINALDLG_H__C62FEAA8_F058_44CF_912B_50D91BA0FB53__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// SetTerminalDlg.h : header file
//

#include "ListCtrlEx.h"
#include "XPGroupBox.h"
#include "ColorButton.h"
#include "SetTabCtrl.h"
#include "PreDef.h"

/////////////////////////////////////////////////////////////////////////////
// CSetTerminalDlg dialog

class CSetTerminalDlg : public CDialog
{
public:
	int					m_ClientID;		// Parameter IN
	HWND hChildList[30];
	int  hChildNum;
// Construction
public:
	void ChangeControlStatus(BOOL status);
	void ChangeChildControlStatus(BOOL status);
	CSetTerminalDlg(CWnd* pParent = NULL);   // standard constructor
	void RefreshControls();
	void SetColorButton();
	void SetBasicOption(Terminal_Config &tc, Schedule_Config *sc = NULL);
	void GetBasicOption(Terminal_Config &tc, Schedule_Config *sc = NULL);
	void SetExpandOption(Terminal_Config_Ex1 *tx1, Schedule_Config_Ex *sx);
	void GetExpandOption(Terminal_Config_Ex1 *tx1, Schedule_Config_Ex *sx);
   void GetSirenOption(CPtrList* pList, BYTE* pData, int nCount);
   void SetSirenOption(CPtrList* pList, BYTE* pData);


// Dialog Data
	//{{AFX_DATA(CSetTerminalDlg)
	enum { IDD = IDD_SET_TERMINAL };
	CComboBox	m_cbTerminal;
	CEdit		m_ctmsg;
	CString		m_strTerminal;
	//}}AFX_DATA
	long			m_TerminalID;

	CString			m_msg;
	BYTE			cmdType;
	BYTE			cmdPara;
	BYTE			bLock;	// 0x00 : UnLock
							// 0x01 : Lock
	CColorButton	m_btnGet;
	CColorButton	m_btnSet;
	CColorButton	m_btnOtherSet;
	CColorButton	m_btnClose;

	CSetTabCtrl		m_tabCtrl;
	Terminal_Config_Flag tcFlag;
	Terminal_Config_Flag_Ex1 tcFlagEx; 
// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CSetTerminalDlg)
	public:
	virtual BOOL DestroyWindow();
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CSetTerminalDlg)
	virtual BOOL OnInitDialog();
	afx_msg LRESULT OnSocketReceive(BYTE* rcvBuf, long rcvLen);
	afx_msg void OnBtClose();
	afx_msg void OnBtSet();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnClickTab(NMHDR* pNMHDR, LRESULT* pResult);
	afx_msg void OnBtGet();
	afx_msg void OnBtOtherset();
	afx_msg void OnSelchangeCbTerminal();
	afx_msg void OnTimer(UINT nIDEvent);
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_SETTERMINALDLG_H__C62FEAA8_F058_44CF_912B_50D91BA0FB53__INCLUDED_)
