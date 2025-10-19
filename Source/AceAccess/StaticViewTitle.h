#if !defined(AFX_STATICVIEWTITLE_H__79E18224_AB60_4AB3_BCD2_926D9D342559__INCLUDED_)
#define AFX_STATICVIEWTITLE_H__79E18224_AB60_4AB3_BCD2_926D9D342559__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// StaticViewTitle.h : header file
//

/////////////////////////////////////////////////////////////////////////////
// CStaticViewTitle window

class CStaticViewTitle : public CStatic
{
// Construction
public:
	CStaticViewTitle();

// Attributes
public:
	LOGFONT		m_lf;
	CFont		m_font;
	UINT		m_fontSize;
	COLORREF	m_colorText;
	COLORREF	m_colorBack;
// Operations
public:
	CStaticViewTitle& SetFontBold(BOOL bBold);
	CStaticViewTitle& SetFontName(const CString& strFont, BYTE byCharSet);
	CStaticViewTitle& SetFontSize(int nSize);
	CStaticViewTitle& SetText(LPCTSTR lpszText);
	CStaticViewTitle& SetColor(COLORREF clrText, COLORREF clrBack);
	CStaticViewTitle& SetTextColor(COLORREF clrText);
	CStaticViewTitle& SetBackColor(COLORREF clrBack);
	CStaticViewTitle& SetAlignment(DWORD dwType);

// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CStaticViewTitle)
	protected:
	virtual void PreSubclassWindow();
	//}}AFX_VIRTUAL

// Implementation
public:
	virtual ~CStaticViewTitle();

	// Generated message map functions
protected:
	void ReconstructFont();
	void UpdateSurface();

	//{{AFX_MSG(CStaticViewTitle)
	afx_msg void OnPaint();
	//}}AFX_MSG

	DECLARE_MESSAGE_MAP()
};

/////////////////////////////////////////////////////////////////////////////

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_STATICVIEWTITLE_H__79E18224_AB60_4AB3_BCD2_926D9D342559__INCLUDED_)
