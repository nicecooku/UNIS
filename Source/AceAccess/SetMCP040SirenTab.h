#if !defined(AFX_SETMCP040SIRENTAB_H__EACEB2F7_75D3_4812_8D81_336867E27141__INCLUDED_)
#define AFX_SETMCP040SIRENTAB_H__EACEB2F7_75D3_4812_8D81_336867E27141__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// SetMCP040SirenTab.h : header file
//
#include "MCP040Define.h"
/////////////////////////////////////////////////////////////////////////////
// CSetMCP040SirenTab dialog

struct MCP040_WeekDay_Flag
{
	BYTE	Sunday		:1;
	BYTE	Monday		:1;
	BYTE	Tuesday  	:1;
	BYTE	Wednesday	:1;
	BYTE	Thursday    :1;
	BYTE	Friday      :1;
	BYTE	Saturday 	:1;
	BYTE	OffHoliday	:1;
};
struct MCP040_Bit_Flag
{
	BYTE	b0		:1;
	BYTE	b1		:1;
	BYTE	b2  	:1;
	BYTE	b3		:1;
	BYTE	b4		:1;
	BYTE	b5      :1;
	BYTE	b6 		:1;
	BYTE	b7		:1;
};

struct MCP040_Alarm_Config
{		
	BYTE	Hour;				// ½Ã
	BYTE	Min;				// ºÐ
	MCP040_WeekDay_Flag  wf;	// 0bit:Sun / 1bit:Mon / ..... / 6bit:Sat / 7bit:Holiday
	BYTE	Duration;			
	MCP040_Bit_Flag	aap;		// auto-arm partition mask
	MCP040_Bit_Flag	adp;		// auto-disarm partition mask	
	MCP040_Bit_Flag	output;				// output activation mask
	BYTE	Reserved[1];
};

class CSetMCP040SirenTab : public CDialog
{
// Construction
public:
	CSetMCP040SirenTab(CWnd* pParent = NULL);   // standard constructor
	void RefreshControls();

	int  FindItemFromList(CString strFind);
	void GetAlarmInfo(CString strTime);
	void RefreshList();
	void RemoveAlarmList();
// Dialog Data
	//{{AFX_DATA(CSetMCP040SirenTab)
	enum { IDD = IDD_SET_MCP040_CFG10 };
	CSpinButtonCtrl	m_spinSecond;
	CSpinButtonCtrl	m_spinMin;
	CSpinButtonCtrl	m_spinHour;
	CListCtrl	m_lcAlarm;
	CComboBox	m_cbWeekday;
	BOOL	m_bSun;
	BOOL	m_bMon;
	BOOL	m_bTue;
	BOOL	m_bWed;
	BOOL	m_bThu;
	BOOL	m_bFri;
	BOOL	m_bSat;
	BOOL	m_bOffHoliday;
	CString	m_strContent;
	UINT	m_nHour;
	UINT	m_nMinute;
	UINT	m_nSecond;
	BOOL	m_bAap0;
	BOOL	m_bAap1;
	BOOL	m_bAap2;
	BOOL	m_bAap3;
	BOOL	m_bAdap0;
	BOOL	m_bAdap1;
	BOOL	m_bAdap2;
	BOOL	m_bAdap3;
	BOOL	m_bOutput0;
	BOOL	m_bOutput1;
	BOOL	m_bOutput2;
	BOOL	m_bOutput3;
	BOOL	m_bOutput4;
	BOOL	m_bOutput5;
	BOOL	m_bOutput6;
	BOOL	m_bOutput7;
	//}}AFX_DATA

   CPtrList    *m_pAlarmList;
// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CSetMCP040SirenTab)
	public:
	virtual BOOL PreTranslateMessage(MSG* pMsg);
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	virtual BOOL DestroyWindow();
	//}}AFX_VIRTUAL
	

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CSetMCP040SirenTab)
		// NOTE: the ClassWizard will add member functions here
	virtual BOOL OnInitDialog();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnSelchangeCbWeekday();
	afx_msg void OnBtHsave();
	afx_msg void OnBtHmodify();
	afx_msg void OnBtHdelete();
	afx_msg void OnBtHload();
	afx_msg void OnBtHfilesave();
	afx_msg void OnItemchangedLcAlarm(NMHDR* pNMHDR, LRESULT* pResult);	
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_SETMCP040SIRENTAB_H__EACEB2F7_75D3_4812_8D81_336867E27141__INCLUDED_)
