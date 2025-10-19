#if !defined(AFX_OUTPUTCONFIGDLG_H__5AD64C3B_24FE_4836_90C1_3D49E8322159__INCLUDED_)
#define AFX_OUTPUTCONFIGDLG_H__5AD64C3B_24FE_4836_90C1_3D49E8322159__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// OutputConfigDlg.h : header file
//
#include "ListCtrlView.h"

/////////////////////////////////////////////////////////////////////////////
// COutputConfigDlg dialog

class COutputConfigDlg : public CDialog
{
// Construction
public:
	COutputConfigDlg(CWnd* pParent = NULL);   // standard constructor
	void RefreshControls();
	void RefreshConfigOption();

// Dialog Data
	long	cntContent; // 최대 100 개
	stDefContent *pDefContent;
	stUseContent useContent[100];
	BYTE	nPageContent; // 페이지 구분 Content Index(useContent 기준), 단 100은 구분없음
	BYTE	fSameMerge;  // 동일내용 Merge (0:안함, 1:함)

	//{{AFX_DATA(COutputConfigDlg)
	enum { IDD = IDD_OUTPUT_CONFIG };
	CColorButton	m_btnMoveBottom;
	CColorButton	m_btnMoveTop;
	CListCtrlView	m_lcList;
	CColorButton	m_btnReset;
	CColorButton	m_btnMoveNext;
	CColorButton	m_btnMovePrev;
	CColorButton	m_btnCancel;
	CColorButton	m_btnApply;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(COutputConfigDlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(COutputConfigDlg)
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

#endif // !defined(AFX_OUTPUTCONFIGDLG_H__5AD64C3B_24FE_4836_90C1_3D49E8322159__INCLUDED_)
