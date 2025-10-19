#if !defined(AFX_SETTAB5_H__71A4919C_7F5C_457F_8078_B46BC3B6D36F__INCLUDED_)
#define AFX_SETTAB5_H__71A4919C_7F5C_457F_8078_B46BC3B6D36F__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

struct WeekDay_Flag
{
	BYTE	Sunday		:1;
	BYTE	Monday		:1;
	BYTE	Tuesday  	:1;
	BYTE	Wednesday	:1;
	BYTE  Thursday    :1;
	BYTE  Friday      :1;
	BYTE	Saturday 	:1;
	BYTE	OffHoliday	:1;
};

struct Alarm_Config
{		
	BYTE	Hour;       // 시
	BYTE	Min;	      // 분
	WeekDay_Flag  wf;	// 요일지정	
   BYTE  Duration;   // 지속시간
   BYTE  Reserved[4];
};

// SetTab5.h : header file
//

/////////////////////////////////////////////////////////////////////////////
// CSetTab5 dialog

class CSetTab5 : public CDialog
{
// Construction
public:
	BOOL CheckExistTimeInfo(int nHour, int nMinute);
	CSetTab5(CWnd* pParent = NULL);   // standard constructor
   void RefreshControls();

   int  FindItemFromList(CString strFind);
   void GetAlarmInfo(CString strTime);
   void RefreshList();
   void RemoveAlarmList();

   bool m_isMcp040Control;

// Dialog Data
	//{{AFX_DATA(CSetTab5)
	enum { IDD = IDD_SET_TERMINAL_CFG5 };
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
	//}}AFX_DATA

   CPtrList    *m_pAlarmList;
// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CSetTab5)
	public:
	virtual BOOL DestroyWindow();	
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CSetTab5)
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

#endif // !defined(AFX_SETTAB5_H__71A4919C_7F5C_457F_8078_B46BC3B6D36F__INCLUDED_)
