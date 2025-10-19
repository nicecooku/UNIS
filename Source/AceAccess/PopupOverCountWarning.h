#if !defined(AFX_POPUPOVERCOUNTWARNING_H__9242CC4A_A703_4AA5_AE3D_3BA27D8AE8E4__INCLUDED_)
#define AFX_POPUPOVERCOUNTWARNING_H__9242CC4A_A703_4AA5_AE3D_3BA27D8AE8E4__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// PopupOverCountWarning.h : header file
//

/////////////////////////////////////////////////////////////////////////////
// CPopupOverCountWarning dialog

class CPopupOverCountWarning : public CDialog
{
// Construction
public:
	CPopupOverCountWarning(CWnd* pParent = NULL);   // standard constructor

	CWnd* m_pParent;
	bool	mouse_down;
	POINT	ptMouseDown;
	RECT	curRect;
	long	buzzFreq, buzzDura, buzzTime;
// Dialog Data
	//{{AFX_DATA(CPopupOverCountWarning)
	enum { IDD = IDD_POPUP_OVERCOUNT_WARNING };
	CString	m_strMSG;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CPopupOverCountWarning)
	public:
	virtual BOOL DestroyWindow();
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CPopupOverCountWarning)
	virtual BOOL OnInitDialog();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	virtual void OnOK();
	afx_msg void OnLButtonDown(UINT nFlags, CPoint point);
	afx_msg void OnLButtonUp(UINT nFlags, CPoint point);
	afx_msg void OnMouseMove(UINT nFlags, CPoint point);
	afx_msg void OnTimer(UINT nIDEvent);
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_POPUPOVERCOUNTWARNING_H__9242CC4A_A703_4AA5_AE3D_3BA27D8AE8E4__INCLUDED_)
