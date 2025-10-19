// ListColumnEdit.cpp : implementation file
//

#include "stdafx.h"
#include "ListColumnEdit.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CListColumnEdit
CListColumnEdit::CListColumnEdit()
{
}

CListColumnEdit::~CListColumnEdit()
{
}

BEGIN_MESSAGE_MAP(CListColumnEdit, CEdit)
	//{{AFX_MSG_MAP(CListColumnEdit)
	ON_WM_KILLFOCUS()
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CListColumnEdit message handlers

void CListColumnEdit::OnKillFocus(CWnd* pNewWnd) 
{
	CEdit::OnKillFocus(pNewWnd);
	if(pNewWnd)
	{
		GetParent()->SendMessage( WM_KILLFOCUS, (WPARAM)pNewWnd->m_hWnd, NULL);
	}
	else
	{
		GetParent()->SendMessage( WM_KILLFOCUS, (WPARAM)NULL, NULL);
	}
}

