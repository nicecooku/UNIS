// AceAccessView.h : interface of the CAceAccessView class
//
/////////////////////////////////////////////////////////////////////////////

#if !defined(AFX_ACEACCESSVIEW_H__19B36147_A0F0_4695_A75C_4B7C4D54D00A__INCLUDED_)
#define AFX_ACEACCESSVIEW_H__19B36147_A0F0_4695_A75C_4B7C4D54D00A__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000


class CAceAccessView : public CView
{
protected: // create from serialization only
	CAceAccessView();
	DECLARE_DYNCREATE(CAceAccessView)
	BOOL GetBitmapAndPalette(UINT nIDResource, CBitmap &bitmap, CPalette &pal);
	void DrawTheBackground(CDC *pDC,CPalette *mp_palette,CBitmap *mp_bitmap);

// Attributes
public:
	CAceAccessDoc* GetDocument();
	CPalette m_palette;
	CBitmap m_bitmap;

// Operations
public:

// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CAceAccessView)
	public:
	virtual void OnDraw(CDC* pDC);  // overridden to draw this view
	virtual BOOL PreCreateWindow(CREATESTRUCT& cs);
	virtual void OnInitialUpdate();
	//}}AFX_VIRTUAL

// Implementation
public:
	virtual ~CAceAccessView();
#ifdef _DEBUG
	virtual void AssertValid() const;
	virtual void Dump(CDumpContext& dc) const;
#endif

protected:

// Generated message map functions
protected:
	//{{AFX_MSG(CAceAccessView)
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

#ifndef _DEBUG  // debug version in AceAccessView.cpp
inline CAceAccessDoc* CAceAccessView::GetDocument()
   { return (CAceAccessDoc*)m_pDocument; }
#endif

/////////////////////////////////////////////////////////////////////////////

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_ACEACCESSVIEW_H__19B36147_A0F0_4695_A75C_4B7C4D54D00A__INCLUDED_)
