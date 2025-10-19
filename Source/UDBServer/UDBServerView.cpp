// UDBServerView.cpp : implementation of the CUDBServerView class
//

#include "stdafx.h"
#include "UDBServer.h"

#include "UDBServerDoc.h"
#include "UDBServerView.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CUDBServerView

IMPLEMENT_DYNCREATE(CUDBServerView, CView)

BEGIN_MESSAGE_MAP(CUDBServerView, CView)
	//{{AFX_MSG_MAP(CUDBServerView)
		// NOTE - the ClassWizard will add and remove mapping macros here.
		//    DO NOT EDIT what you see in these blocks of generated code!
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CUDBServerView construction/destruction

CUDBServerView::CUDBServerView()
{
	// TODO: add construction code here

}

CUDBServerView::~CUDBServerView()
{
}

BOOL CUDBServerView::PreCreateWindow(CREATESTRUCT& cs)
{
	// TODO: Modify the Window class or styles here by modifying
	//  the CREATESTRUCT cs

	return CView::PreCreateWindow(cs);
}

/////////////////////////////////////////////////////////////////////////////
// CUDBServerView drawing

void CUDBServerView::OnDraw(CDC* pDC)
{
	CUDBServerDoc* pDoc = GetDocument();
	ASSERT_VALID(pDoc);
	// TODO: add draw code for native data here
}

/////////////////////////////////////////////////////////////////////////////
// CUDBServerView diagnostics

#ifdef _DEBUG
void CUDBServerView::AssertValid() const
{
	CView::AssertValid();
}

void CUDBServerView::Dump(CDumpContext& dc) const
{
	CView::Dump(dc);
}

CUDBServerDoc* CUDBServerView::GetDocument() // non-debug version is inline
{
	ASSERT(m_pDocument->IsKindOf(RUNTIME_CLASS(CUDBServerDoc)));
	return (CUDBServerDoc*)m_pDocument;
}
#endif //_DEBUG

/////////////////////////////////////////////////////////////////////////////
// CUDBServerView message handlers
