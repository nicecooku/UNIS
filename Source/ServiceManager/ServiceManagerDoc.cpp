// ServiceManagerDoc.cpp : implementation of the CServiceManagerDoc class
//

#include "stdafx.h"
#include "ServiceManager.h"

#include "ServiceManagerDoc.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CServiceManagerDoc

IMPLEMENT_DYNCREATE(CServiceManagerDoc, CDocument)

BEGIN_MESSAGE_MAP(CServiceManagerDoc, CDocument)
	//{{AFX_MSG_MAP(CServiceManagerDoc)
		// NOTE - the ClassWizard will add and remove mapping macros here.
		//    DO NOT EDIT what you see in these blocks of generated code!
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CServiceManagerDoc construction/destruction

CServiceManagerDoc::CServiceManagerDoc()
{
	// TODO: add one-time construction code here

}

CServiceManagerDoc::~CServiceManagerDoc()
{
}

BOOL CServiceManagerDoc::OnNewDocument()
{
	if (!CDocument::OnNewDocument())
		return FALSE;

	// TODO: add reinitialization code here
	// (SDI documents will reuse this document)

	return TRUE;
}



/////////////////////////////////////////////////////////////////////////////
// CServiceManagerDoc serialization

void CServiceManagerDoc::Serialize(CArchive& ar)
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
// CServiceManagerDoc diagnostics

#ifdef _DEBUG
void CServiceManagerDoc::AssertValid() const
{
	CDocument::AssertValid();
}

void CServiceManagerDoc::Dump(CDumpContext& dc) const
{
	CDocument::Dump(dc);
}
#endif //_DEBUG

/////////////////////////////////////////////////////////////////////////////
// CServiceManagerDoc commands
