#if !defined(AFX_SETMCP040LOCKTAB_H__FFE186F0_AB77_4BC8_A821_4790293DCB89__INCLUDED_)
#define AFX_SETMCP040LOCKTAB_H__FFE186F0_AB77_4BC8_A821_4790293DCB89__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// SetMCP040LockTab.h : header file
//
#include "MCP040Define.h"
#include "colorbutton.h"
#include "XPGroupBox.h"
#include "RulerSliderEx.h"
#include "RulerDayEx.h"

typedef struct mcp040_schedule{
   	BYTE  m_scheduletmp[300];
	BYTE  m_scheduletype[30];
} MCP040_SCHEDULE;

/////////////////////////////////////////////////////////////////////////////
// CSetMCP040LockTab dialog

class CSetMCP040LockTab : public CDialog
{
// Construction
public:
	CSetMCP040LockTab(CWnd* pParent = NULL);   // standard constructor
	void ChangeControlStatus(BOOL status);
	void RefreshControls();
	void GetTime(int Pos, BYTE *bttime);
	void SetColorButton();
	void UpdateTab();

	//BYTE  m_scheduletmp[300];
	//BYTE  m_scheduletype[30];
	mcp040_schedule m_schedule[4];

	
	int	  m_type;
	int	  m_MaxSlider;
	int		m_readerIndex;
	
//	CXPGroupBox		m_frame;
	CColorButton	m_btnApply;
// Dialog Data
	//{{AFX_DATA(CSetMCP040LockTab)
	enum { IDD = IDD_SET_MCP040_CFG8 };
	CRulerDayEx	m_rDay[10];
	CComboBox	m_cbCopy;
	CRulerSliderEx m_LockSlider;
	CRulerSliderEx m_OpenSlider;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CSetMCP040LockTab)
	public:
	virtual BOOL PreTranslateMessage(MSG* pMsg);
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CSetMCP040LockTab)
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	virtual BOOL OnInitDialog();
	afx_msg void OnSysCommand(UINT nID, LPARAM lParam);
	afx_msg void OnChangeSlider(WPARAM wParam, LPARAM lParam);
	afx_msg void OnSelectSlider(WPARAM wParam, LPARAM lParam);
	afx_msg void OnBtApply();	
	afx_msg void OnSelchangeCbReader();
	//}}AFX_MSG

	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_SETMCP040LOCKTAB_H__FFE186F0_AB77_4BC8_A821_4790293DCB89__INCLUDED_)
