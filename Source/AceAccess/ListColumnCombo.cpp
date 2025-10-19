// ListColumnCombo.cpp : implementation file
//

#include "stdafx.h"
#include "ListColumnCombo.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CListColumnCombo
CListColumnCombo::CListColumnCombo()
{
}

CListColumnCombo::~CListColumnCombo()
{
	// Remove Edit Control
}

BEGIN_MESSAGE_MAP(CListColumnCombo, CComboBox)
	//{{AFX_MSG_MAP(CListColumnCombo)
	ON_WM_KILLFOCUS()
	ON_CONTROL_REFLECT(CBN_SELCHANGE, OnSelchange)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CListColumnCombo message handlers
void CListColumnCombo::OnKillFocus(CWnd* pNewWnd) 
{
	CComboBox::OnKillFocus(pNewWnd);
	if(pNewWnd)
	{
		GetParent()->SendMessage( WM_KILLFOCUS, (WPARAM)pNewWnd->m_hWnd, NULL);
	}
	else
	{
		GetParent()->SendMessage( WM_KILLFOCUS, (WPARAM)NULL, NULL);
	}
}

void CListColumnCombo::OnSelchange() 
{
	GetParent()->SendMessage( WM_KILLFOCUS, (WPARAM)NULL, NULL);
}

