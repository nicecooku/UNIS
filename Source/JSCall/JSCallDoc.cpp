// JSCallDoc.cpp : implementation of the CJSCallDoc class
//

#include "stdafx.h"
#include "JSCall.h"

#include "JSCallDoc.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CJSCallDoc

IMPLEMENT_DYNCREATE(CJSCallDoc, CDocument)

BEGIN_MESSAGE_MAP(CJSCallDoc, CDocument)
	//{{AFX_MSG_MAP(CJSCallDoc)
		// NOTE - the ClassWizard will add and remove mapping macros here.
		//    DO NOT EDIT what you see in these blocks of generated code!
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CJSCallDoc construction/destruction

CJSCallDoc::CJSCallDoc()
{
	// TODO: add one-time construction code here

}

CJSCallDoc::~CJSCallDoc()
{
}

BOOL CJSCallDoc::OnNewDocument()
{
	if (!CDocument::OnNewDocument())
		return FALSE;

	// TODO: add reinitialization code here
	// (SDI documents will reuse this document)

	return TRUE;
}



/////////////////////////////////////////////////////////////////////////////
// CJSCallDoc serialization

void CJSCallDoc::Serialize(CArchive& ar)
{
	if (ar.IsStoring())
	{
		// TODO: add storing code here
	}
	else
	{
		// TODO: add loading code here
	}
}

/////////////////////////////////////////////////////////////////////////////
// CJSCallDoc diagnostics

#ifdef _DEBUG
void CJSCallDoc::AssertValid() const
{
	CDocument::AssertValid();
}

void CJSCallDoc::Dump(CDumpContext& dc) const
{
	CDocument::Dump(dc);
}
#endif //_DEBUG

/////////////////////////////////////////////////////////////////////////////
// CJSCallDoc commands

void CJSCallDoc::OnDocumentComplete(LPCTSTR lpszURL, LPDISPATCH pDisp)
{	
	m_strURL = lpszURL;
	SetTitle(m_strURL);
	m_bDocumentComplete = true;
	m_webPage.SetDocument(pDisp);
	UpdateAllViews(NULL,HINT_ON_DOCUMENT_COMPLETE);

}

void CJSCallDoc::OnNavigateComplete(LPCTSTR strURL)
{
	m_strURL = strURL;
	UpdateAllViews(NULL,HINT_ON_NAVIGATE_COMPLETE);
}

void CJSCallDoc::OnBeforeNavigate(LPCTSTR strURL)
{
	m_bDocumentComplete = false;
//	m_selNodeType = TreeNode_None;
//	m_strSelNodeName.Empty();
	m_strJSFunc.Empty();
	m_strURL = strURL;
	SetTitle("Loading...");
	UpdateAllViews(NULL,HINT_ON_BEFORE_NAVIGATE);
}

void CJSCallDoc::DoNavigate(const CString strURL)
{
	m_strURL = strURL;
	UpdateAllViews(NULL,HINT_ON_DO_NAVIGATE);
}

void CJSCallDoc::SetTitle(LPCTSTR lpszTitle) 
{
	// TODO: Add your specialized code here and/or call the base class
	
	lpszTitle = "";
	CDocument::SetTitle(lpszTitle);
}
