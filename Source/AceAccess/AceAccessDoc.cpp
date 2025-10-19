// AceAccessDoc.cpp : implementation of the CAceAccessDoc class
//

#include "stdafx.h"
#include "AceAccess.h"

#include "AceAccessDoc.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CAceAccessDoc

IMPLEMENT_DYNCREATE(CAceAccessDoc, CDocument)

BEGIN_MESSAGE_MAP(CAceAccessDoc, CDocument)
	//{{AFX_MSG_MAP(CAceAccessDoc)
		// NOTE - the ClassWizard will add and remove mapping macros here.
		//    DO NOT EDIT what you see in these blocks of generated code!
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CAceAccessDoc construction/destruction

CAceAccessDoc::CAceAccessDoc()
{
	// TODO: add one-time construction code here

}

CAceAccessDoc::~CAceAccessDoc()
{
}

BOOL CAceAccessDoc::OnNewDocument()
{
	if (!CDocument::OnNewDocument())
		return FALSE;

	// TODO: add reinitialization code here
	// (SDI documents will reuse this document)

	return TRUE;
}



/////////////////////////////////////////////////////////////////////////////
// CAceAccessDoc serialization

void CAceAccessDoc::Serialize(CArchive& ar)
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
// CAceAccessDoc diagnostics

#ifdef _DEBUG
void CAceAccessDoc::AssertValid() const
{
	CDocument::AssertValid();
}

void CAceAccessDoc::Dump(CDumpContext& dc) const
{
	CDocument::Dump(dc);
}
#endif //_DEBUG

/////////////////////////////////////////////////////////////////////////////
// CAceAccessDoc commands
