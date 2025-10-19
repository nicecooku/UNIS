// UDBServerDoc.cpp : implementation of the CUDBServerDoc class
//

#include "stdafx.h"
#include "UDBServer.h"

#include "UDBServerDoc.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CUDBServerDoc

IMPLEMENT_DYNCREATE(CUDBServerDoc, CDocument)

BEGIN_MESSAGE_MAP(CUDBServerDoc, CDocument)
	//{{AFX_MSG_MAP(CUDBServerDoc)
		// NOTE - the ClassWizard will add and remove mapping macros here.
		//    DO NOT EDIT what you see in these blocks of generated code!
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CUDBServerDoc construction/destruction

CUDBServerDoc::CUDBServerDoc()
{
	// TODO: add one-time construction code here

}

CUDBServerDoc::~CUDBServerDoc()
{
}

BOOL CUDBServerDoc::OnNewDocument()
{
	if (!CDocument::OnNewDocument())
		return FALSE;

	// TODO: add reinitialization code here
	// (SDI documents will reuse this document)

	return TRUE;
}



/////////////////////////////////////////////////////////////////////////////
// CUDBServerDoc serialization

void CUDBServerDoc::Serialize(CArchive& ar)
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
// CUDBServerDoc diagnostics

#ifdef _DEBUG
void CUDBServerDoc::AssertValid() const
{
	CDocument::AssertValid();
}

void CUDBServerDoc::Dump(CDumpContext& dc) const
{
	CDocument::Dump(dc);
}
#endif //_DEBUG

/////////////////////////////////////////////////////////////////////////////
// CUDBServerDoc commands
