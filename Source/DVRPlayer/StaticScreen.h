#if !defined(AFX_STATICSCREEN_H__03D45D2D_75C0_412C_9DA8_F04B9A4D6D4D__INCLUDED_)
#define AFX_STATICSCREEN_H__03D45D2D_75C0_412C_9DA8_F04B9A4D6D4D__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// StaticScreen.h : header file
//

/////////////////////////////////////////////////////////////////////////////
// CStaticScreen window

class CStaticScreen : public CStatic
{
// Construction
public:
	CStaticScreen();

// Attributes
public:

// Operations
public:

// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CStaticScreen)
	//}}AFX_VIRTUAL

// Implementation
public:
	virtual ~CStaticScreen();

	// Generated message map functions
protected:
	//{{AFX_MSG(CStaticScreen)
	afx_msg void OnPaint();
	//}}AFX_MSG

	DECLARE_MESSAGE_MAP()
};

/////////////////////////////////////////////////////////////////////////////

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_STATICSCREEN_H__03D45D2D_75C0_412C_9DA8_F04B9A4D6D4D__INCLUDED_)
