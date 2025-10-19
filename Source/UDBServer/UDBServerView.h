// UDBServerView.h : interface of the CUDBServerView class
//
/////////////////////////////////////////////////////////////////////////////

#if !defined(AFX_UDBSERVERVIEW_H__47BE428E_0970_4757_98A5_0FC765AFF5E0__INCLUDED_)
#define AFX_UDBSERVERVIEW_H__47BE428E_0970_4757_98A5_0FC765AFF5E0__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000


class CUDBServerView : public CView
{
protected: // create from serialization only
	CUDBServerView();
	DECLARE_DYNCREATE(CUDBServerView)

// Attributes
public:
	CUDBServerDoc* GetDocument();

// Operations
public:

// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CUDBServerView)
	public:
	virtual void OnDraw(CDC* pDC);  // overridden to draw this view
	virtual BOOL PreCreateWindow(CREATESTRUCT& cs);
	protected:
	//}}AFX_VIRTUAL

// Implementation
public:
	virtual ~CUDBServerView();
#ifdef _DEBUG
	virtual void AssertValid() const;
	virtual void Dump(CDumpContext& dc) const;
#endif

protected:

// Generated message map functions
protected:
	//{{AFX_MSG(CUDBServerView)
		// NOTE - the ClassWizard will add and remove member functions here.
		//    DO NOT EDIT what you see in these blocks of generated code !
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

#ifndef _DEBUG  // debug version in UDBServerView.cpp
inline CUDBServerDoc* CUDBServerView::GetDocument()
   { return (CUDBServerDoc*)m_pDocument; }
#endif

/////////////////////////////////////////////////////////////////////////////

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_UDBSERVERVIEW_H__47BE428E_0970_4757_98A5_0FC765AFF5E0__INCLUDED_)
