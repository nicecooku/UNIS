// PopupOverCountWarning.cpp : implementation file
//

#include "stdafx.h"
#include APP_HEADER_FILE
#include "PopupOverCountWarning.h"
#include "mmsystem.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CPopupOverCountWarning dialog


CPopupOverCountWarning::CPopupOverCountWarning(CWnd* pParent /*=NULL*/)
	: CDialog(CPopupOverCountWarning::IDD, pParent)
{
	//{{AFX_DATA_INIT(CPopupOverCountWarning)
	m_strMSG = _T("");
	//}}AFX_DATA_INIT
	m_pParent = pParent;
	mouse_down = false;
}


void CPopupOverCountWarning::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CPopupOverCountWarning)
	DDX_Text(pDX, IDC_ST_MSG, m_strMSG);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CPopupOverCountWarning, CDialog)
	//{{AFX_MSG_MAP(CPopupOverCountWarning)
	ON_WM_CTLCOLOR()
	ON_WM_LBUTTONDOWN()
	ON_WM_LBUTTONUP()
	ON_WM_MOUSEMOVE()
	ON_WM_TIMER()
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CPopupOverCountWarning message handlers

BOOL CPopupOverCountWarning::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	// TODO: Add extra initialization here
	GetDlgItem(IDOK)->SetWindowText(theApp.multiLang->GetTextItem(TDM_OK));
	ModifyStyleEx(WS_EX_APPWINDOW, WS_EX_TOOLWINDOW, 0); // 작업표시줄에 안나오게
	RECT rc;
	GetWindowRect(&rc);
	SetWindowPos(&wndTopMost, rc.left, rc.top, rc.right-rc.left, rc.bottom-rc.top, SWP_NOOWNERZORDER);  // 70%
	m_strMSG.Format("적정 인원 초과 근접 알림 !!!");

	if(sc.almSoundType == 1)  // 부저
	{
		buzzFreq = 400;
		buzzDura = 500;
		buzzTime = 1000;
		SetTimer(1, 100, NULL);
	}
	else if(sc.almSoundType == 2)  // 사운드
	{
		sndPlaySound(sc.almSoundFile, SND_ASYNC | SND_LOOP);
	}
		

	UpdateData(FALSE);
	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

HBRUSH CPopupOverCountWarning::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) 
	{
		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

BOOL CPopupOverCountWarning::DestroyWindow() 
{
	// TODO: Add your specialized code here and/or call the base class
	sndPlaySound(NULL, SND_ASYNC);
	KillTimer(1);
	m_pParent->PostMessage(UM_ALARM_WINDOW_CLOSED, 0, 0);
	return CDialog::DestroyWindow();
}

void CPopupOverCountWarning::OnOK() 
{
	// TODO: Add extra validation here
	DestroyWindow();	
//	CDialog::OnOK();
}

void CPopupOverCountWarning::OnLButtonDown(UINT nFlags, CPoint point) 
{
	// TODO: Add your message handler code here and/or call default
	mouse_down = true;	
	SetCapture();

	GetWindowRect(&curRect);
	ptMouseDown = point;

	SetCursor(AfxGetApp()->LoadStandardCursor(IDC_SIZEALL));
	CDialog::OnLButtonDown(nFlags, point);
}

void CPopupOverCountWarning::OnLButtonUp(UINT nFlags, CPoint point) 
{
	// TODO: Add your message handler code here and/or call default
	mouse_down = false;	
	ReleaseCapture();
	SetCursor(AfxGetApp()->LoadStandardCursor(IDC_ARROW));
	
	SetRect(&curRect, curRect.left + (point.x - ptMouseDown.x),
					  curRect.top + (point.y - ptMouseDown.y),
					  curRect.right + (point.x - ptMouseDown.x),
					  curRect.bottom + (point.y - ptMouseDown.y));
	MoveWindow(&curRect, TRUE);
	
	CDialog::OnLButtonUp(nFlags, point);
}

void CPopupOverCountWarning::OnMouseMove(UINT nFlags, CPoint point) 
{
	// TODO: Add your message handler code here and/or call default
	if(mouse_down)
	{
		SetRect(&curRect, curRect.left + (point.x - ptMouseDown.x),
						  curRect.top + (point.y - ptMouseDown.y),
						  curRect.right + (point.x - ptMouseDown.x),
						  curRect.bottom + (point.y - ptMouseDown.y));
		MoveWindow(&curRect, TRUE);
	}
	CDialog::OnMouseMove(nFlags, point);
}

void CPopupOverCountWarning::OnTimer(UINT nIDEvent) 
{
	// TODO: Add your message handler code here and/or call default
	if(nIDEvent == 1) // 부저음
	{
		KillTimer(1);
		Beep(buzzFreq, buzzDura);
		SetTimer(1, buzzTime, NULL);
	}
	
	CDialog::OnTimer(nIDEvent);
}
