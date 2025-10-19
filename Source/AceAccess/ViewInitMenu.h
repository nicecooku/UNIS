#if !defined(AFX_VIEWINITMENU_H__00B580AD_5E13_4F3C_B74E_C185DDF06C09__INCLUDED_)
#define AFX_VIEWINITMENU_H__00B580AD_5E13_4F3C_B74E_C185DDF06C09__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// ViewInitMenu.h : header file
//

#include "ImageButton.h"
#include "StaticViewTitle.h"


/////////////////////////////////////////////////////////////////////////////
// CViewInitMenu form view

#ifndef __AFXEXT_H__
#include <afxext.h>
#endif

class CViewInitMenu : public CFormView
{
	BOOL bInitial;
public:
	CBrush m_BackBrush;


	CViewInitMenu();           // protected constructor used by dynamic creation
	DECLARE_DYNCREATE(CViewInitMenu)

// Form Data
public:
	//{{AFX_DATA(CViewInitMenu)
	enum { IDD = IDD_VIEW_INITMENU };
	CStatic	m_ctl_Arrow;
	CStaticViewTitle	m_ctl_Title;
	CImageButton	m_ctl_BtnAccessCtrl;
	CImageButton	m_ctl_BtnConfig;
	CImageButton	m_ctl_BtnHelp;
	CImageButton	m_ctl_BtnLog;
	CImageButton	m_ctl_BtnUser;
	CImageButton	m_ctl_Monitoring;
	CImageButton	m_ctl_Visitor;
	//}}AFX_DATA

// Attributes
public:
	void RefreshControl();


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CViewInitMenu)
	public:
	virtual void OnInitialUpdate();
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:
	virtual ~CViewInitMenu();
#ifdef _DEBUG
	virtual void AssertValid() const;
	virtual void Dump(CDumpContext& dc) const;
#endif

	// Generated message map functions
	//{{AFX_MSG(CViewInitMenu)
	afx_msg void OnBtnMonitoring();
	afx_msg void OnBtnConfiguration();
	afx_msg void OnBtnLog();
	afx_msg void OnBtnHelp();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnSize(UINT nType, int cx, int cy);
	afx_msg void OnBtnAccesscontrol();
	afx_msg void OnBtnVisitor();
	afx_msg void OnBtnUser();
	afx_msg void OnPaint();
	afx_msg void OnDestroy();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

/////////////////////////////////////////////////////////////////////////////

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_VIEWINITMENU_H__00B580AD_5E13_4F3C_B74E_C185DDF06C09__INCLUDED_)
