#if !defined(AFX_SETFINGERORDERDLG_H__5AD64C3B_24FE_4836_90C1_3D49E8322159__INCLUDED_)
#define AFX_SETFINGERORDERDLG_H__5AD64C3B_24FE_4836_90C1_3D49E8322159__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// SetFingerOrderDlg.h : header file
//
#include "ListCtrlEx.h"

/////////////////////////////////////////////////////////////////////////////
// CSetFingerOrderDlg dialog

class CSetFingerOrderDlg : public CDialog
{
// Construction
public:
	CSetFingerOrderDlg(CWnd* pParent = NULL);   // standard constructor
	void RefreshControls();
	void RefreshFingerOrder();

// Dialog Data
	char sFingerOrder[11];

	//{{AFX_DATA(CSetFingerOrderDlg)
	enum { IDD = IDD_SET_FINGER_ORDER };
	CColorButton	m_btnMoveBottom;
	CColorButton	m_btnMoveTop;
	CListCtrlEx		m_lcList;
	CColorButton	m_btnReset;
	CColorButton	m_btnMoveNext;
	CColorButton	m_btnMovePrev;
	CColorButton	m_btnCancel;
	CColorButton	m_btnApply;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CSetFingerOrderDlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CSetFingerOrderDlg)
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	virtual BOOL OnInitDialog();
	afx_msg void OnBtApply();
	afx_msg void OnBtCancel();
	afx_msg void OnBtMovePrev();
	afx_msg void OnBtMoveNext();
	afx_msg void OnBtReset();
	afx_msg void OnBtMoveTop();
	afx_msg void OnBtMoveBottom();
	afx_msg void OnDblclkLcList(NMHDR* pNMHDR, LRESULT* pResult);
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_SETFINGERORDERDLG_H__5AD64C3B_24FE_4836_90C1_3D49E8322159__INCLUDED_)
