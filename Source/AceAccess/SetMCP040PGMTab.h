#if !defined(AFX_SETMCP040PGMTAB_H__00099E62_CC7B_4398_B7A2_C456E5FD55F8__INCLUDED_)
#define AFX_SETMCP040PGMTAB_H__00099E62_CC7B_4398_B7A2_C456E5FD55F8__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// SetMCP040PGMTab.h : header file
//
#include "MCP040Define.h"
/////////////////////////////////////////////////////////////////////////////
// CSetMCP040PGMTab dialog

class CSetMCP040PGMTab : public CDialog
{
// Construction
public:
	CSetMCP040PGMTab(CWnd* pParent = NULL);   // standard constructor
	void RefreshControls();
	void ChangeControlStatus(BOOL status);
	void UpdateTab(); 

	__pgmOptions__               m_pgmOutputs[8]; 
    __inputOptions__             m_pgmInputs[4];

	int m_outputIndex;
	int m_inputIndex;

// Dialog Data
	//{{AFX_DATA(CSetMCP040PGMTab)
	enum { IDD = IDD_SET_MCP040_CFG4 };
	int		m_pgmOutputsType;
	int		m_pgmOutputsTime;
	int		m_pgmOutputsParam1;
	BOOL	m_pgmOutputsInverted;
	int		m_pgmInputsTime;
	int		m_pgmInputsType;
	int		m_pgmInputsParameter;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CSetMCP040PGMTab)
	public:
	virtual BOOL PreTranslateMessage(MSG* pMsg);
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CSetMCP040PGMTab)
	virtual BOOL OnInitDialog();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnBtPgmApply();
	afx_msg void OnSelchangeCbPgmIndex();
	afx_msg void OnSelchangeCbInputIndex();
	afx_msg void OnBtInputApply();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_SETMCP040PGMTAB_H__00099E62_CC7B_4398_B7A2_C456E5FD55F8__INCLUDED_)
