// JSCallView.cpp : implementation of the CJSCallView class
//

#include "stdafx.h"
#include "JSCall.h"

#include "JSCallDoc.h"
#include "JSCallView.h"
#include "MainFrm.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CJSCallView

IMPLEMENT_DYNCREATE(CJSCallView, CHtmlView)

BEGIN_MESSAGE_MAP(CJSCallView, CHtmlView)
	//{{AFX_MSG_MAP(CJSCallView)
	ON_WM_COPYDATA()
	ON_WM_TIMER()
	//}}AFX_MSG_MAP
	// Standard printing commands
	ON_COMMAND(ID_FILE_PRINT, CHtmlView::OnFilePrint)
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CJSCallView construction/destruction

CJSCallView::CJSCallView()
{
	// TODO: add construction code here

}

CJSCallView::~CJSCallView()
{
}

BOOL CJSCallView::PreCreateWindow(CREATESTRUCT& cs)
{
	// TODO: Modify the Window class or styles here by modifying
	//  the CREATESTRUCT cs

	return CHtmlView::PreCreateWindow(cs);
}

/////////////////////////////////////////////////////////////////////////////
// CJSCallView drawing

void CJSCallView::OnDraw(CDC* pDC)
{
	CJSCallDoc* pDoc = GetDocument();
	ASSERT_VALID(pDoc);
	// TODO: add draw code for native data here
}

void CJSCallView::OnInitialUpdate()
{
	CHtmlView::OnInitialUpdate();

	// TODO: This code navigates to a popular spot on the web.
	//  change the code to go where you'd like.
	Navigate2(_T("http://www.microsoft.com/visualc/"),NULL,NULL);
}

/////////////////////////////////////////////////////////////////////////////
// CJSCallView printing


/////////////////////////////////////////////////////////////////////////////
// CJSCallView diagnostics

#ifdef _DEBUG
void CJSCallView::AssertValid() const
{
	CHtmlView::AssertValid();
}

void CJSCallView::Dump(CDumpContext& dc) const
{
	CHtmlView::Dump(dc);
}

CJSCallDoc* CJSCallView::GetDocument() // non-debug version is inline
{
	ASSERT(m_pDocument->IsKindOf(RUNTIME_CLASS(CJSCallDoc)));
	return (CJSCallDoc*)m_pDocument;
}
#endif //_DEBUG

/////////////////////////////////////////////////////////////////////////////
// CJSCallView message handlers

void CJSCallView::OnUpdate(CView* pSender, LPARAM lHint, CObject* pHint) 
{
	// TODO: Add your specialized code here and/or call the base class
	
	switch (lHint)
	{
	default:
		break;
	case HINT_UPDATE_WINDOW:    // redraw entire window
		Invalidate(FALSE);
		break;
	case HINT_ON_DOCUMENT_COMPLETE:
		{
			Invalidate(FALSE);
		}
		break;
	case HINT_ON_DO_NAVIGATE:
		{
			DWORD dwFlag = navNoReadFromCache;
			Navigate2(GetDocument()->m_strURL,dwFlag,NULL);				
		}
		break;
	case HINT_ON_BEFORE_NAVIGATE:
	case HINT_ON_NAVIGATE_COMPLETE:
		{
			CFrameWnd* pFrame = GetParentFrame();
			ASSERT_KINDOF(CMainFrame,pFrame);
			((CMainFrame*)pFrame)->SetupURL(GetDocument()->m_strURL);
		}
		break;
	}	
}

void CJSCallView::OnDocumentComplete(LPCTSTR strURL)
{
	LPDISPATCH pDisp = GetHtmlDocument();
//	GetDocument()->OnDocumentComplete(strURL,pDisp);
	GetDocument()->OnDocumentComplete(strURL,pDisp);
}

void CJSCallView::OnNavigateComplete2(LPCTSTR strURL)
{

}

void CJSCallView::RunCodinate(CString strPos)
{
	m_strPos = strPos;


// 	CStringArray args;
// 	
// 	CString strArgs(m_strPos), strArg;
// 	while(!(strArg = GetNextToken(strArgs, "/")).IsEmpty())
// 	{
// 		// 		CString str;
// 		// 		str.Format("value: %s", strArg);
// 		// 		AfxMessageBox(str);
// 		args.Add(strArg);				
// 	}
// 	
// 	
// 	
// 	
// 	//	Navigate2(GetDocument()->m_strURL, 4, NULL);
// 	
// 	
// 	
// 	int nCount = 0;
// 	while(nCount < 3)
// 	{
// 		if(!this->GetDocument()->m_webPage.CallJScript("codeLatLng", args))
// 		{					
// 			nCount++;
// 			continue;
// 		}
// 		else
// 		{				
// 			break;
// 		}
// 	}
	



	
	SetTimer(1, 100, NULL);
}

BOOL CJSCallView::OnCopyData(CWnd* pWnd, COPYDATASTRUCT* pCopyDataStruct) 
{
	// TODO: Add your message handler code here and/or call default
	
	return CHtmlView::OnCopyData(pWnd, pCopyDataStruct);
}

void CJSCallView::OnTimer(UINT nIDEvent) 
{
	// TODO: Add your message handler code here and/or call default
	
	if(nIDEvent)	
	{
		KillTimer(nIDEvent);

		
		CStringArray args;
		
		CString strArgs(m_strPos), strArg;
		while(!(strArg = GetNextToken(strArgs, "/")).IsEmpty())
		{
			// 		CString str;
			// 		str.Format("value: %s", strArg);
			// 		AfxMessageBox(str);
			args.Add(strArg);				
		}
		
		
		
		
		//	Navigate2(GetDocument()->m_strURL, 4, NULL);
		
		
		int nCount = 0;
		while(nCount < 3)
		{			
			if(!this->GetDocument()->m_webPage.CallJScript("codeLatLng", args))
			{					
				nCount++;
				continue;
			}
			else
			{				
				break;
			}
		}
	}

	CHtmlView::OnTimer(nIDEvent);
}
