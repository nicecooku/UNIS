// PrePrintView.cpp : implementation file
//

#include "stdafx.h"
#include APP_HEADER_FILE
#include "PrePrintView.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

extern System_Config	sc;
/////////////////////////////////////////////////////////////////////////////
// CPrePrintView

IMPLEMENT_DYNCREATE(CPrePrintView, CView)

CPrePrintView::CPrePrintView()
{
	m_pOldFrame=NULL;
}

CPrePrintView::~CPrePrintView()
{
}


BEGIN_MESSAGE_MAP(CPrePrintView, CView)
	//{{AFX_MSG_MAP(CPrePrintView)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CPrePrintView drawing

void CPrePrintView::OnDraw(CDC* pDC)
{
	CDocument* pDoc = GetDocument();
	// TODO: add draw code here
}

/////////////////////////////////////////////////////////////////////////////
// CPrePrintView diagnostics

#ifdef _DEBUG
void CPrePrintView::AssertValid() const
{
	CView::AssertValid();
}

void CPrePrintView::Dump(CDumpContext& dc) const
{
	CView::Dump(dc);
}
#endif //_DEBUG

/////////////////////////////////////////////////////////////////////////////
// CPrePrintView message handlers

void CPrePrintView::OnFilePrintPreview()
{
	CView::OnFilePrintPreview();
}

BOOL CPrePrintView::OnPreparePrinting(CPrintInfo* pInfo) 
{
	return DoPreparePrinting(pInfo);
}

void CPrePrintView::OnBeginPrinting(CDC* pDC, CPrintInfo* pInfo) 
{
	m_pOldWnd->SendMessage(WM_USER_BEGINPRINT, (WPARAM)pDC, (LPARAM)pInfo);
}

void CPrePrintView::OnPrint(CDC* pDC, CPrintInfo* pInfo) 
{
	m_pOldWnd->SendMessage(WM_USER_PRINT, (WPARAM)pDC, (LPARAM)pInfo);
}

void CPrePrintView::OnEndPrinting(CDC* pDC, CPrintInfo* pInfo) 
{
	m_pOldWnd->SendMessage(WM_USER_ENDPRINT, (WPARAM)pDC, (LPARAM)pInfo);
}

void CPrePrintView::OnEndPrintPreview(CDC* pDC, CPrintInfo* pInfo, POINT point, CPreviewView* pView) 
{
	CView::OnEndPrintPreview(pDC, pInfo, point, pView);
	// Show the original frame
	m_pOldFrame->ShowWindow(SW_SHOW);
	// Restore main frame pointer
	AfxGetApp()->m_pMainWnd=m_pOldFrame;
	m_pOldWnd->SendMessage(WM_USER_CLOSEPRINT, 0L, 0L);
	// Kill parent frame and itself
	GetParentFrame()->DestroyWindow();
}
