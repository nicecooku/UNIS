#if !defined(AFX_INTRODLG_H__0FB42778_9758_46E3_9076_938578BBC71B__INCLUDED_)
#define AFX_INTRODLG_H__0FB42778_9758_46E3_9076_938578BBC71B__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// IntroDlg.h : header file
//
#include "BitmapEx.h"
/////////////////////////////////////////////////////////////////////////////
// CPopupIntroDlg dialog

class CPopupIntroDlg : public CDialog
{
// Construction
public:
	CPopupIntroDlg(CWnd* pParent = NULL);   // standard constructor

// Dialog Data
	//{{AFX_DATA(CPopupIntroDlg)
	enum { IDD = IDD_POPUP_INTRO };
		// NOTE: the ClassWizard will add data members here
	//}}AFX_DATA

	CBitmapEx m_IntroPic;
// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CPopupIntroDlg)
	public:
	virtual BOOL DestroyWindow();
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CPopupIntroDlg)
	virtual BOOL OnInitDialog();
	afx_msg void OnPaint();
	afx_msg void OnTimer(UINT nIDEvent);
	afx_msg void OnClose();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_INTRODLG_H__0FB42778_9758_46E3_9076_938578BBC71B__INCLUDED_)
