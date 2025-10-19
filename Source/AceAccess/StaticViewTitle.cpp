// StaticViewTitle.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "StaticViewTitle.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CStaticViewTitle

CStaticViewTitle::CStaticViewTitle()
{
	// 초기값 설정
	//m_fontSize = 16;
	//m_colorBack = RGB(40, 15, 200);
	//m_colorText = RGB(255, 255, 255);

	m_colorBack = RGB(0,102,204);
	m_colorText = RGB(216, 216, 216);
}

CStaticViewTitle::~CStaticViewTitle()
{
}


BEGIN_MESSAGE_MAP(CStaticViewTitle, CStatic)
	//{{AFX_MSG_MAP(CStaticViewTitle)
	ON_WM_PAINT()
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CStaticViewTitle message handlers

void CStaticViewTitle::PreSubclassWindow() 
{
	CFont* cf = GetFont();
	if(cf !=NULL)
	{
		cf->GetObject(sizeof(m_lf),&m_lf);
	}
	else
	{
		GetObject(GetStockObject(SYSTEM_FONT),sizeof(m_lf),&m_lf);
	}
	CStatic::PreSubclassWindow();
}

void CStaticViewTitle::OnPaint() 
{
	CPaintDC dc(this); // device context for painting
	
	RECT	rc;
	CWnd *pWnd = dc.GetWindow();
	pWnd->GetWindowRect(&rc);
	RECT	rect = {0, 0, rc.right-rc.left, rc.bottom - rc.top};

	CFont *pOldFont = dc.SelectObject(&m_font);
	
	dc.SetBkMode(TRANSPARENT);
	CString	str;
	GetWindowText(str);
	dc.SetTextColor(m_colorText);
	dc.FillSolidRect(&rect, m_colorBack);
	rect.left += 10; // 좌측에 여유좀 두자
	dc.DrawText(str, &rect, DT_LEFT | DT_SINGLELINE | DT_VCENTER);

    dc.SelectObject(pOldFont);
}

void CStaticViewTitle::ReconstructFont()
{
	m_font.DeleteObject();
	m_font.CreateFontIndirect(&m_lf);
}

void CStaticViewTitle::UpdateSurface()
{
	CRect (rc);
	GetWindowRect(rc);
	RedrawWindow();

	GetParent()->ScreenToClient(rc);
	GetParent()->InvalidateRect(rc,TRUE);
	GetParent()->UpdateWindow();
}

CStaticViewTitle& CStaticViewTitle::SetFontBold(BOOL bBold)
{
	m_lf.lfWeight = bBold ? FW_BOLD : FW_NORMAL;
	ReconstructFont();
	UpdateSurface();
	return *this;
}

CStaticViewTitle& CStaticViewTitle::SetFontName(const CString& strFont, BYTE byCharSet)
{
	m_lf.lfCharSet = byCharSet;

	_tcscpy(m_lf.lfFaceName,strFont);
	ReconstructFont();
	UpdateSurface();

	return *this;
}

CStaticViewTitle& CStaticViewTitle::SetFontSize(int nSize)
{
	CFont cf;
	LOGFONT lf;

	cf.CreatePointFont(nSize * 10, m_lf.lfFaceName);
	cf.GetLogFont(&lf);

	m_lf.lfHeight = lf.lfHeight;
	m_lf.lfWidth  = lf.lfWidth;

	ReconstructFont();
	UpdateSurface();

	return *this;
}

CStaticViewTitle& CStaticViewTitle::SetText(LPCTSTR lpszText)
{
	if(IsWindow(this->GetSafeHwnd())) 
	{
		SetWindowText(lpszText);
		UpdateSurface();
	}
	
	return *this;
}

CStaticViewTitle& CStaticViewTitle::SetColor(COLORREF clrText, COLORREF clrBack)
{
	m_colorText = clrText;
	m_colorBack = clrBack;
	UpdateSurface();
	return *this;
}

CStaticViewTitle& CStaticViewTitle::SetTextColor(COLORREF clrText)
{
	m_colorText = clrText;
	UpdateSurface();
	return *this;
}

CStaticViewTitle& CStaticViewTitle::SetBackColor(COLORREF clrBack)
{
	m_colorBack = clrBack;
	UpdateSurface();
	return *this;
}
//////////////////////////////////////////////////////////////////////////
// BS_LEFT, BS_RIGHT, BS_CENTER ==> make kks
CStaticViewTitle& CStaticViewTitle::SetAlignment(DWORD dwType)
{
	long val = ::GetWindowLong(this->m_hWnd, GWL_STYLE);
	val = val & (~BS_CENTER);
	val = val | dwType;
	::SetWindowLong(this->m_hWnd, GWL_STYLE, val);

	UpdateSurface();

	return *this;
}
