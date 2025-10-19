#if !defined(AFX_NOTICEDLG_H__F21E13D9_9892_4737_962D_AEA4FC7C7B05__INCLUDED_)
#define AFX_NOTICEDLG_H__F21E13D9_9892_4737_962D_AEA4FC7C7B05__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// NoticeDlg.h : header file
//

/////////////////////////////////////////////////////////////////////////////
// CNoticeDlg dialog
#include "ListCtrlView.h"
#include "../Common/UCSocketClient/UCSocketClient.h"

class CNoticeDlg : public CDialog
{
// Construction
public:
	void SendNoticeMsg(void);
	CNoticeDlg(CWnd* pParent = NULL);   // standard constructor
	~CNoticeDlg();
	void RefreshControls();
	int					m_TerminalCheckedIndex;
	int					m_TerminalID;
	PUBLIC_NOTICE_MESSAGE	m_Notice;
	BYTE				m_Operation;

// Dialog Data
	//{{AFX_DATA(CNoticeDlg)
	enum { IDD = IDD_NOTICE };
	CListCtrlView	m_lstTerminal;
	CTime	m_dtdate1;
	CTime	m_dtdate2;
	CTime	m_dttime1;
	CTime	m_dttime2;
	CString	m_strNotice;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CNoticeDlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CNoticeDlg)
	virtual BOOL OnInitDialog();
	afx_msg LRESULT OnSocketReceive(BYTE* rcvBuf, long rcvLen);
	afx_msg void OnBtSend();
	afx_msg void OnTimer(UINT nIDEvent);
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnBtDelete();
	virtual void OnOK();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_NOTICEDLG_H__F21E13D9_9892_4737_962D_AEA4FC7C7B05__INCLUDED_)
