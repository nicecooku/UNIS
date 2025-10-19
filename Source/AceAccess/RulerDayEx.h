#if !defined(AFX_RULERDAYEX_H__D0EB2F75_B07E_4FD0_9345_CE8DBA3B7CFC__INCLUDED_)
#define AFX_RULERDAYEX_H__D0EB2F75_B07E_4FD0_9345_CE8DBA3B7CFC__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// RulerDay.h : header file
//

#define WM_SELECT_SLIDER	(WM_USER + 2)

/////////////////////////////////////////////////////////////////////////////
// CRulerDayEx window

class CRulerDayEx : public CProgressCtrl
{
// Construction
public:
	CRulerDayEx();

	void DrawTicks(CDC* pDC);
	
// Attributes
public:
	LOGBRUSH	m_logbrush;
	BYTE*		m_pSchedule;
	int			m_nIndex;
	bool		m_tickdown;
	int			m_ProcType;
// Operations
public:

// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CRulerDayEx)
	//}}AFX_VIRTUAL

// Implementation
public:
	virtual ~CRulerDayEx();
	// Generated message map functions
protected:
	//{{AFX_MSG(CRulerDayEx)
	afx_msg void OnPaint();
	afx_msg void OnLButtonDown(UINT nFlags, CPoint point);
	//}}AFX_MSG

	DECLARE_MESSAGE_MAP()
};

/////////////////////////////////////////////////////////////////////////////

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_RULERDAYEX_H__D0EB2F75_B07E_4FD0_9345_CE8DBA3B7CFC__INCLUDED_)
