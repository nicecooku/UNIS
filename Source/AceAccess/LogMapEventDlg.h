#if !defined(AFX_LOGMAPEVENTDLG_H__A0F665A8_A1D6_4BF5_8F78_83FF86FE58A2__INCLUDED_)
#define AFX_LOGMAPEVENTDLG_H__A0F665A8_A1D6_4BF5_8F78_83FF86FE58A2__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// LogMapEventDlg.h : header file
//

#include "ListCtrlView.h"

/////////////////////////////////////////////////////////////////////////////
// CLogMapEventDlg dialog

class CLogMapEventDlg : public CDialog
{
// Construction
public:
	CLogMapEventDlg(CWnd* pParent = NULL);   // standard constructor
	CWnd	*pDlg; // Parent Dlg
	void RefreshControls();
	void SaveTextFile(CString sPath);
	void OnPrintProcess();

// Dialog Data
	CSingleDocTemplate	*m_pTemplate;
	bool				m_bPrintPreview;
	HWND				m_hWait;
	UINT				m_nMaxPage;	//인쇄할 페이지 수
	
	enum {
		EVL_CHECK = 0,
		EVL_TIME,
		EVL_TERMINALID,
		EVL_TERMINALNAME,
		EVL_PARTITION,
		EVL_ACCOUNT,
		EVL_CLASS,
		EVL_EVENT,
		EVL_QUALIFIER,
		EVL_TARGETID,
		EVL_REMARK,
		EVL_TOTAL
	};
	//{{AFX_DATA(CLogMapEventDlg)
	enum { IDD = IDD_LOG_MAP_EVENT };
	CComboBox	m_cbTarget;
	CComboBox	m_cbDetail;
	CColorButton	m_btPrint;
	CColorButton	m_btPaper;
	CColorButton	m_btFileSave;
	CColorButton	m_btSearch;
	CColorButton	m_btResetColumn;
	CColorButton	m_btDelete;
	CColorButton	m_btClose;
	CListCtrlView	m_lcList;
	COleDateTime	m_time1;
	COleDateTime	m_time2;
	CString			m_status;
	CStatic			m_ctrlStatus;
	CString	m_strDetail;
	CString	m_strTarget;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CLogMapEventDlg)
	public:
	virtual BOOL PreTranslateMessage(MSG* pMsg);
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CLogMapEventDlg)
	virtual BOOL OnInitDialog();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnBtResetColumn();
	afx_msg void OnBtSearch();
	afx_msg void OnBtDelete();
	afx_msg void OnBtClose();
	afx_msg void OnDestroy();
	afx_msg void OnBtPrint();
	afx_msg void OnBtPaper();
	afx_msg void OnBtFileSave();
	afx_msg void OnSelchangeCbTarget();
	//}}AFX_MSG
	afx_msg void UserBeginPrint(UINT wParam, LONG lParam);
	afx_msg void UserPrint(UINT wParam, LONG lParam);
	afx_msg void UserEndPrint(UINT wParam, LONG lParam);
	afx_msg void UserClosePrint(UINT wParam, LONG lParam);
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_LOGMAPEVENTDLG_H__A0F665A8_A1D6_4BF5_8F78_83FF86FE58A2__INCLUDED_)
