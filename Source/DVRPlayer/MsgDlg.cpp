// MsgDlg.cpp : implementation file
//

#include "stdafx.h"
#include "resource.h"
#include "MsgDlg.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CMsgDlg dialog


CMsgDlg::CMsgDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CMsgDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CMsgDlg)
		// NOTE: the ClassWizard will add member initialization here
	//}}AFX_DATA_INIT
	m_pBackgroundDC = NULL;
	m_pBackgroundBitmap = NULL;
}

CMsgDlg::~CMsgDlg()
{
	DeleteBackground();
}

void CMsgDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CMsgDlg)
		// NOTE: the ClassWizard will add DDX and DDV calls here
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CMsgDlg, CDialog)
	//{{AFX_MSG_MAP(CMsgDlg)
	ON_WM_SHOWWINDOW()
	ON_WM_PAINT()
	ON_WM_CREATE()
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CMsgDlg message handlers


BOOL CMsgDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	// TODO: Add extra initialization here
//	NewBackground();

//	SetWindowPos(NULL, 0, 0, m_backgroundSize.cx, m_backgroundSize.cy, SWP_NOMOVE|SWP_NOZORDER);

	m_strMsg = "";

	return TRUE;  // return TRUE unless you set the focus to a control
              // EXCEPTION: OCX Property Pages should return FALSE
}

void CMsgDlg::OnShowWindow(BOOL bShow, UINT nStatus) 
{
	static BOOL bFirst = TRUE;
	CDialog::OnShowWindow(bShow, nStatus);
	
	// TODO: Add your message handler code here
	RECT rp;
	RECT rm;
	GetParent()->GetWindowRect(&rp);
	GetWindowRect(&rm);
	int x1, y1, w, h;
	x1 = (rp.left + rp.right)/2;
	y1 = (rp.top + rp.bottom)/2;
	w = (rm.right - rm.left)/2;
	h = (rm.bottom - rm.top)/2;

	DEVMODE devmode;
	//구조체 초기화
	::ZeroMemory(&devmode, sizeof(devmode));

	EnumDisplaySettings(NULL, ENUM_REGISTRY_SETTINGS, &devmode);

	if (bFirst)
	{
		SetWindowPos(NULL, devmode.dmPelsWidth/2-w, devmode.dmPelsHeight/2-h, 0, 0, SWP_NOSIZE);
		bFirst = FALSE;
	}
	else
	{
		SetWindowPos(NULL, x1-w, y1-h, 0, 0, SWP_NOSIZE);
	}

}

void CMsgDlg::DeleteBackground()
{
	if (m_pBackgroundDC)
		delete m_pBackgroundDC;
	if (m_pBackgroundBitmap)
		delete m_pBackgroundBitmap;
	m_pBackgroundDC = NULL;
	m_pBackgroundBitmap = NULL;


}

void CMsgDlg::NewBackground()
{
#if 0
	BITMAP bitmap;

	CClientDC clientDC( this );

	DeleteBackground();

	m_pBackgroundDC = new CDC;

	m_pBackgroundBitmap = new CBitmap;

	m_pBackgroundDC->CreateCompatibleDC( &clientDC );

	m_pBackgroundBitmap->LoadBitmap( IDB_MD_BACKGROUND );

	m_pBackgroundDC->SelectObject( m_pBackgroundBitmap );

	m_pBackgroundBitmap->GetObject( sizeof( bitmap ), &bitmap ); 
	m_backgroundSize.cx = bitmap.bmWidth; 
	m_backgroundSize.cy = bitmap.bmHeight;
#endif
}

void CMsgDlg::OnPaint() 
{
	CPaintDC dc(this); // device context for painting
	
	// TODO: Add your message handler code here
//	BltBackground(&dc);
	
	CDialog::OnPaint();
	// Do not call CDialog::OnPaint() for painting messages
}

int CMsgDlg::OnCreate(LPCREATESTRUCT lpCreateStruct) 
{
	if (CDialog::OnCreate(lpCreateStruct) == -1)
		return -1;
	
	// TODO: Add your specialized creation code here
//	NewBackground();

//	SetWindowPos(NULL, 0, 0, m_backgroundSize.cx, m_backgroundSize.cy, SWP_NOSIZE|SWP_NOZORDER);
	
	return 0;
}

void CMsgDlg::SetMsg(const char *psz_msg)
{
	GetDlgItem(IDC_STATIC_TEXT)->SetWindowText(psz_msg);
}
