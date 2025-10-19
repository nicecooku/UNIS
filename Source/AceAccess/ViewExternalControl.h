#if !defined(AFX_EXTERNALCONTROL_H__7E6EC57B_132D_4B84_9A70_84627B2FA466__INCLUDED_)
#define AFX_EXTERNALCONTROL_H__7E6EC57B_132D_4B84_9A70_84627B2FA466__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// ExternalControl.h : header file
//

#include "ExternalControlTabCtrl.h"
/////////////////////////////////////////////////////////////////////////////
// CViewExternalControl dialog


enum {
	TAB_SYNC_USER = 0,
	TAB_ENVIRENMENT_SET
};

class CViewExternalControl : public CDialog
{
// Construction 
public:
	CViewExternalControl(CWnd* pParent = NULL);   // standard constructor
	//DECLARE_DYNCREATE(CViewExternalControl)

	CExternalControlTabCtrl	m_tabCtrl;

// Dialog Data
	//{{AFX_DATA(CViewExternalControl)
	enum { IDD = IDD_VIEW_EXTERNALCONTROL };
		// NOTE: the ClassWizard will add data members here
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CViewExternalControl)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CViewExternalControl)
	virtual BOOL OnInitDialog();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_EXTERNALCONTROL_H__7E6EC57B_132D_4B84_9A70_84627B2FA466__INCLUDED_)
