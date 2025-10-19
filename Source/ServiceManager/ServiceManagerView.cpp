// ServiceManagerView.cpp : implementation of the CServiceManagerView class
//

#include "stdafx.h"
#include "ServiceManager.h"

#include "ServiceManagerDoc.h"
#include "ServiceManagerView.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CServiceManagerView

IMPLEMENT_DYNCREATE(CServiceManagerView, CView)

BEGIN_MESSAGE_MAP(CServiceManagerView, CView)
	//{{AFX_MSG_MAP(CServiceManagerView)
		// NOTE - the ClassWizard will add and remove mapping macros here.
		//    DO NOT EDIT what you see in these blocks of generated code!
	//}}AFX_MSG_MAP
	// Standard printing commands
	ON_COMMAND(ID_FILE_PRINT, CView::OnFilePrint)
	ON_COMMAND(ID_FILE_PRINT_DIRECT, CView::OnFilePrint)
	ON_COMMAND(ID_FILE_PRINT_PREVIEW, CView::OnFilePrintPreview)
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CServiceManagerView construction/destruction

CServiceManagerView::CServiceManagerView()
{
	// TODO: add construction code here

}

CServiceManagerView::~CServiceManagerView()
{
}

BOOL CServiceManagerView::PreCreateWindow(CREATESTRUCT& cs)
{
	// TODO: Modify the Window class or styles here by modifying
	//  the CREATESTRUCT cs

	return CView::PreCreateWindow(cs);
}

/////////////////////////////////////////////////////////////////////////////
// CServiceManagerView drawing

void CServiceManagerView::OnDraw(CDC* pDC)
{
	CServiceManagerDoc* pDoc = GetDocument();
	ASSERT_VALID(pDoc);
	// TODO: add draw code for native data here
}

/////////////////////////////////////////////////////////////////////////////
// CServiceManagerView printing

BOOL CServiceManagerView::OnPreparePrinting(CPrintInfo* pInfo)
{
	// default preparation
	return DoPreparePrinting(pInfo);
}

void CServiceManagerView::OnBeginPrinting(CDC* /*pDC*/, CPrintInfo* /*pInfo*/)
{
	// TODO: add extra initialization before printing
}

void CServiceManagerView::OnEndPrinting(CDC* /*pDC*/, CPrintInfo* /*pInfo*/)
{
	// TODO: add cleanup after printing
}

/////////////////////////////////////////////////////////////////////////////
// CServiceManagerView diagnostics

#ifdef _DEBUG
void CServiceManagerView::AssertValid() const
{
	CView::AssertValid();
}

void CServiceManagerView::Dump(CDumpContext& dc) const
{
	CView::Dump(dc);
}

CServiceManagerDoc* CServiceManagerView::GetDocument() // non-debug version is inline
{
	ASSERT(m_pDocument->IsKindOf(RUNTIME_CLASS(CServiceManagerDoc)));
	return (CServiceManagerDoc*)m_pDocument;
}
#endif //_DEBUG

/////////////////////////////////////////////////////////////////////////////
// CServiceManagerView message handlers
