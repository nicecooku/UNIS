// EditFloat.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "EditFloat.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CEditFloat

CEditFloat::CEditFloat()
{
}

CEditFloat::~CEditFloat()
{
}


BEGIN_MESSAGE_MAP(CEditFloat, CEdit)
	//{{AFX_MSG_MAP(CEditFloat)
	ON_WM_CHAR()
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CEditFloat message handlers

void CEditFloat::OnChar(UINT nChar, UINT nRepCnt, UINT nFlags) 
{
	// 숫자, 포인트, <- 키만 받아들임
	if( !isdigit(nChar) && nChar != '.' && nChar != 0x08) return;
	CEdit::OnChar(nChar, nRepCnt, nFlags);
}

