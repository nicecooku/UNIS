#if !defined(AFX_SETSDSIBOXALARMDLG_H__ED9718C3_B1EF_44DE_9D4F_BB9AA55A2153__INCLUDED_)
#define AFX_SETSDSIBOXALARMDLG_H__ED9718C3_B1EF_44DE_9D4F_BB9AA55A2153__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// SetSDSIBoxAlarmDlg.h : header file
//

/////////////////////////////////////////////////////////////////////////////
// CSetSDSIBoxAlarmDlg dialog

#include "ListTerminalAlarm.h"
#include "SetSDSIBoxDlg.h"

class CSetSDSIBoxAlarmDlg : public CDialog
{
// Construction
public:
	void InitTerminalList();
	void InitSchedule();
	CSetSDSIBoxAlarmDlg(CWnd* pParent = NULL);   // standard constructor
	void SetIBoxConfig(PK_SDS_IBOX_CONFIG* pKeyInfo,long nTerminalID);

// Dialog Data
	//{{AFX_DATA(CSetSDSIBoxAlarmDlg)
	enum { IDD = IDD_SET_IBOX_ALARM1 };
	CListTerminalAlarm	m_lcSetAlarm;
	int	m_cbEight;
	CString	m_strMsg;
	int	m_cbEighteen;
	int	m_cbEleven;
	int	m_cbFifteen;
	int	m_cbFive;
	int	m_cbFour;
	int	m_cbFourteen;
	int	m_cbNine;
	int	m_cbNineteen;
	int	m_cbOne;
	int	m_cbSeven;
	int	m_cbSeventeen;
	int	m_cbSix;
	int	m_cbSixteen;
	int	m_cbTen;
	int	m_cbThirteen;
	int	m_cbThree;
	int	m_cbTwelve;
	int	m_cbTwenty;
	int	m_cbTwentyOne;
	int	m_cbTwentyThree;
	int	m_cbTwentyTwo;
	int	m_cbTwo;
	int	m_cbZero;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CSetSDSIBoxAlarmDlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CSetSDSIBoxAlarmDlg)
	virtual BOOL OnInitDialog();
	afx_msg void OnBtClose();
	afx_msg void OnBtApply();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_SETSDSIBOXALARMDLG_H__ED9718C3_B1EF_44DE_9D4F_BB9AA55A2153__INCLUDED_)
