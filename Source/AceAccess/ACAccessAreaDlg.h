#if !defined(AFX_SETACCESSAREA_H__71C7B5DD_65C8_4341_9E01_970E27C5DB66__INCLUDED_)
#define AFX_ACACCESSAREA_H__71C7B5DD_65C8_4341_9E01_970E27C5DB66__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// SetAccessArea.h : header file
//
#include "ListCtrlView.h"

/////////////////////////////////////////////////////////////////////////////
// CACAccessAreaDlg dialog


class CACAccessAreaDlg : public CDialog
{
// Construction
public:
//	CXPGroupBox		m_frmSet;
	CColorButton	m_btnOk;
	CColorButton	m_btnCancel;
	BYTE			procType;
public:
	int MakeTerminalList(CString strAreaCode);
	CACAccessAreaDlg(CWnd* pParent = NULL);   // standard constructor
	void SetColorButton();
	void RefreshControls();	//by_sohn_20080714
// Dialog Data
	//{{AFX_DATA(CACAccessAreaDlg)
	enum { IDD = IDD_AC_ACCESSAREA };
	CComboBox	m_cbCode;
	CListCtrlView	m_lstTerminal;
	CString		m_strCodeName;
	CString		m_strCode;
	CString	m_strAccessTime;
	CString	m_strAccessTime2; // 2 ~ 4 는 ACU(MCP-040)을 위해 확장.
	CString	m_strAccessTime3; // Door별 출입 시간 설정을 위해 사용함 (최대 4 Door)
	CString	m_strAccessTime4;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CACAccessAreaDlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CACAccessAreaDlg)
	virtual BOOL OnInitDialog();
	afx_msg void OnSelchangeCbCode();
	virtual void OnOK();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnClickListTerminal(NMHDR* pNMHDR, LRESULT* pResult);
	afx_msg void OnItemchangedListTerminal(NMHDR* pNMHDR, LRESULT* pResult);
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_ACACCESSAREA_H__71C7B5DD_65C8_4341_9E01_970E27C5DB66__INCLUDED_)
