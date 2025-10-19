#if !defined(AFX_SETNECESSITYFIELDDLG_H__5AD64C3B_24FE_4836_90C1_3D49E8322159__INCLUDED_)
#define AFX_SETNECESSITYFIELDDLG_H__5AD64C3B_24FE_4836_90C1_3D49E8322159__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// SetNecessityFieldDlg.h : header file
//
#include "ListCtrlView.h"

bool DBGetNecessityField();  // 필수 입력 항목 읽기

/////////////////////////////////////////////////////////////////////////////
// CSetNecessityFieldDlg dialog

class CSetNecessityFieldDlg : public CDialog
{
// Construction
public:
	CSetNecessityFieldDlg(CWnd* pParent = NULL);   // standard constructor
	void RefreshControls();
	void RefreshContent();

// Dialog Data
	long	nfType; // 정보 종류(0:사용자정보, 1:방문객정보, 2:단말기정보)
	long	cntContent; // 최대 100 개
	stNecessityField *pContent;

	//{{AFX_DATA(CSetNecessityFieldDlg)
	enum { IDD = IDD_SET_NECESSITY_FIELD };
	CListCtrlView	m_lcList;
	CColorButton	m_btnApply;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CSetNecessityFieldDlg)
	public:
	virtual BOOL PreTranslateMessage(MSG* pMsg);
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CSetNecessityFieldDlg)
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	virtual BOOL OnInitDialog();
	afx_msg void OnBtApply();
	afx_msg void OnDblclkLcList(NMHDR* pNMHDR, LRESULT* pResult);
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_SETNECESSITYFIELDDLG_H__5AD64C3B_24FE_4836_90C1_3D49E8322159__INCLUDED_)
