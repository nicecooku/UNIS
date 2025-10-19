#if !defined(AFX_VIEWMEAL_H__92D9DC4D_0D22_4CB1_9783_8A507BF6B864__INCLUDED_)
#define AFX_VIEWMEAL_H__92D9DC4D_0D22_4CB1_9783_8A507BF6B864__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// ViewMeal.h : header file
//

#include "StaticViewTitle.h"

#define TIMER_REFRESH	400

/////////////////////////////////////////////////////////////////////////////
// CViewMeal form view

#ifndef __AFXEXT_H__
#include <afxext.h>
#endif

class CViewMeal : public CFormView
{
public:
	CViewMeal();           // protected constructor used by dynamic creation
	DECLARE_DYNCREATE(CViewMeal)

// Form Data
public:
	int		after_initial;
	//{{AFX_DATA(CViewMeal)
	enum { IDD = IDD_VIEW_MEAL };
	CListCtrlEx	m_lcList;
	CStaticViewTitle	m_stViewTitle;
	CListCtrlEx	m_lcMealPay;
	CColorButton	m_btnResetColumn;
	//}}AFX_DATA

// Attributes
public:
	long	d_id;							long l_id;
	char	d_name[SIZE_NAME+1];			long l_name;

// Operations
public:
	void GetMealCode();
	void GetMealPay();
	void ChangeKeyItemByTarget();
	void InitializeData();
	void RefreshControls();

// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CViewMeal)
	public:
	virtual void OnInitialUpdate();
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:
	int	m_nTerminalCount;
	virtual ~CViewMeal();
#ifdef _DEBUG
	virtual void AssertValid() const;
	virtual void Dump(CDumpContext& dc) const;
#endif

	// Generated message map functions
	//{{AFX_MSG(CViewMeal)
	afx_msg void OnBtResetColumn();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnDblclkLcMealpay(NMHDR* pNMHDR, LRESULT* pResult);
	afx_msg void OnDestroy();
	afx_msg void OnSize(UINT nType, int cx, int cy);
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

/////////////////////////////////////////////////////////////////////////////

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_VIEWMEAL_H__92D9DC4D_0D22_4CB1_9783_8A507BF6B864__INCLUDED_)
