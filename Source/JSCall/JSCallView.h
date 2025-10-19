// JSCallView.h : interface of the CJSCallView class
//
/////////////////////////////////////////////////////////////////////////////

#if !defined(AFX_JSCALLVIEW_H__65CA48E2_E612_42D2_90EB_113DFFAF923E__INCLUDED_)
#define AFX_JSCALLVIEW_H__65CA48E2_E612_42D2_90EB_113DFFAF923E__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000


class CJSCallView : public CHtmlView
{
protected: // create from serialization only
	CJSCallView();
	DECLARE_DYNCREATE(CJSCallView)

// Attributes
public:
	CJSCallDoc* GetDocument();

// Operations
public:

// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CJSCallView)
	public:
	virtual void OnDraw(CDC* pDC);  // overridden to draw this view
	virtual BOOL PreCreateWindow(CREATESTRUCT& cs);
	protected:
	virtual void OnInitialUpdate(); // called first time after construct
	virtual void OnUpdate(CView* pSender, LPARAM lHint, CObject* pHint);
	//}}AFX_VIRTUAL

// Implementation
public:
	CString m_strPos;
	void RunCodinate(CString strPos);
	virtual void OnNavigateComplete2(LPCTSTR strURL);
	virtual void OnDocumentComplete(LPCTSTR strURL);
	virtual ~CJSCallView();
#ifdef _DEBUG
	virtual void AssertValid() const;
	virtual void Dump(CDumpContext& dc) const;
#endif

protected:

// Generated message map functions
protected:
	//{{AFX_MSG(CJSCallView)
	afx_msg BOOL OnCopyData(CWnd* pWnd, COPYDATASTRUCT* pCopyDataStruct);
	afx_msg void OnTimer(UINT nIDEvent);
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

#ifndef _DEBUG  // debug version in JSCallView.cpp
inline CJSCallDoc* CJSCallView::GetDocument()
   { return (CJSCallDoc*)m_pDocument; }
#endif

/////////////////////////////////////////////////////////////////////////////

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_JSCALLVIEW_H__65CA48E2_E612_42D2_90EB_113DFFAF923E__INCLUDED_)
