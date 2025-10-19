#if !defined(AFX_SETMCP040PARTITIONTAB_H__626E130A_8ACD_4773_85A4_3C1097110589__INCLUDED_)
#define AFX_SETMCP040PARTITIONTAB_H__626E130A_8ACD_4773_85A4_3C1097110589__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// SetMCP040PartitionTab.h : header file
//
#include "MCP040Define.h"
/////////////////////////////////////////////////////////////////////////////
// CSetMCP040PartitionTab dialog

class CSetMCP040PartitionTab : public CDialog
{
// Construction
public:
	CSetMCP040PartitionTab(CWnd* pParent = NULL);   // standard constructor
	void RefreshControls();
	void ChangeControlStatus(BOOL status);
	void UpdateTab();

	__partition__ m_part[4];
	int m_partitionIndex; 

// Dialog Data
	//{{AFX_DATA(CSetMCP040PartitionTab)
	enum { IDD = IDD_SET_MCP040_CFG2 };
	BOOL	m_ptEnable;
	CString	m_ptAccount;
	CString	m_ptName;
	int		m_ptEntryDelay1;
	int		m_ptEntryDelay2;
	int		m_ptExitDelay2;
	int		m_ptExitDelay1;
	int		m_ptAlarmCount;
	int		m_ptSirenTime;
	BOOL	m_ptChime;
	BOOL	m_ptUnlockOnDisarm;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CSetMCP040PartitionTab)
	public:
	virtual BOOL PreTranslateMessage(MSG* pMsg);
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CSetMCP040PartitionTab)
	virtual BOOL OnInitDialog();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnBtPTApply();
	afx_msg void OnSelchangeCbPartitionIndex();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_SETMCP040PARTITIONTAB_H__626E130A_8ACD_4773_85A4_3C1097110589__INCLUDED_)
