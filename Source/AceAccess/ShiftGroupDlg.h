#if !defined(AFX_SHIFTGROUPDLG_H__F21E13D9_9892_4737_962D_AEA4FC7C7B05__INCLUDED_)
#define AFX_SHIFTGROUPDLG_H__F21E13D9_9892_4737_962D_AEA4FC7C7B05__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// NoticeDlg.h : header file
//

/////////////////////////////////////////////////////////////////////////////
// CShiftGroupDlg dialog
#include "ListCtrlView.h"
#include "../Common/UCSocketClient/UCSocketClient.h"

class CShiftGroupDlg : public CDialog
{
// Construction
public:
	void SendNoticeMsg(void);
	CShiftGroupDlg(CWnd* pParent = NULL);   // standard constructor
	~CShiftGroupDlg();
	void RefreshControls();
	int					m_TerminalCheckedIndex;
	int					m_TerminalID;
	PUBLIC_NOTICE_MESSAGE	m_Notice;
	BYTE				m_Operation;

// Dialog Data
	//{{AFX_DATA(CShiftGroupDlg)
	enum { IDD = IDD_REG_GROUP_SHIFT };
	CComboBox	m_cbAfter;
	CComboBox	m_cbBefore;
	CListCtrlView	m_lstShift;
	CTime	m_dtdate1;
	CTime	m_dttime1;
	CString	m_strAdmin;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CShiftGroupDlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CShiftGroupDlg)
	virtual BOOL OnInitDialog();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnBtSend();
	afx_msg void OnBtDelete();
	afx_msg void OnBtAdd();
	afx_msg void OnBtModify();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_NOTICEDLG_H__F21E13D9_9892_4737_962D_AEA4FC7C7B05__INCLUDED_)
