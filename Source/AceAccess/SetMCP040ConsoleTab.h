#if !defined(AFX_SETMCP040CONSOLETAB_H__DB2B628E_F59B_4881_A8EF_0C75729F5EE3__INCLUDED_)
#define AFX_SETMCP040CONSOLETAB_H__DB2B628E_F59B_4881_A8EF_0C75729F5EE3__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// SetMCP040ConsoleTab.h : header file
//
#include "MCP040Define.h"
/////////////////////////////////////////////////////////////////////////////
// CSetMCP040ConsoleTab dialog

class CSetMCP040ConsoleTab : public CDialog
{
	
	typedef struct {	
		short       first;                       // assign zone number 0-7
		short       second;
		short		third;
		short       fourth;
	} partitionValue; 

// Construction
public:
	CSetMCP040ConsoleTab(CWnd* pParent = NULL);   // standard constructor

	void RefreshControls();
	void ChangeControlStatus(BOOL status);
	void UpdateTab(); 
	bool CheckValidInput();

	__readerOptions__ m_reader[MAX_CP040_READER];
	
	MCP040_PARTLOCK m_partlock;

	int m_readerIndex;
//	int m_lockIndex;
	

// Dialog Data
	//{{AFX_DATA(CSetMCP040ConsoleTab)
	enum { IDD = IDD_SET_MCP040_CFG1 };
	CDateTimeCtrl	m_ctlLockout;
	CComboBox	m_cbPassbackType;
	CComboBox	m_cbAreaOut;
	CComboBox	m_cbAreaIn;
	CComboBox	m_cbReaderMode;
	int		m_csReaderType;
	int		m_csLevel;
	int		m_csReaderMode;
	int		m_csOpenTime;
	BOOL	m_chkPartition1;
	BOOL	m_chkPartition2;
	BOOL	m_chkPartition3;
	BOOL	m_chkPartition4;
	BOOL    m_chkLock1;
	BOOL    m_chkLock2;
	BOOL    m_chkLock3;
	BOOL    m_chkLock4;
	int		m_nPassbackType;
	CTime	m_tLockout;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CSetMCP040ConsoleTab)
	public:
	virtual BOOL PreTranslateMessage(MSG* pMsg);
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CSetMCP040ConsoleTab)
	virtual BOOL OnInitDialog();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnSelchangeCbConsoleIndex();
	afx_msg void OnBtCSApply();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_SETMCP040CONSOLETAB_H__DB2B628E_F59B_4881_A8EF_0C75729F5EE3__INCLUDED_)
