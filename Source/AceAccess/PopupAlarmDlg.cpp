// PopupAlarmDlg.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "PopupAlarmDlg.h"
#include "../Common/UCMultiLang/UCMultiLang.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

#define MAX_FONT_SIZE	20

#define WINDOW_X		350
#define WINDOW_Y		250
/////////////////////////////////////////////////////////////////////////////
// CPopupAlarmDlg dialog


CPopupAlarmDlg::CPopupAlarmDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CPopupAlarmDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CPopupAlarmDlg)
		// NOTE: the ClassWizard will add member initialization here
	//}}AFX_DATA_INIT
	m_Index = 0;
	m_pParent = pParent;
	mouse_down = false;
}


void CPopupAlarmDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CPopupAlarmDlg)
		// NOTE: the ClassWizard will add DDX and DDV calls here
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CPopupAlarmDlg, CDialog)
	//{{AFX_MSG_MAP(CPopupAlarmDlg)
	ON_WM_PAINT()
	ON_WM_TIMER()
	ON_WM_LBUTTONDOWN()
	ON_WM_LBUTTONUP()
	ON_WM_CTLCOLOR()
	ON_WM_MOUSEMOVE()
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CPopupAlarmDlg message handlers

BOOL CPopupAlarmDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	m_br1 = CreateSolidBrush(RGB(255,0,0));
	m_br2 = CreateSolidBrush(RGB(255,255,255));

	GetDlgItem(IDOK)->SetWindowText(theApp.multiLang->GetTextItem(TDM_OK));
	// TODO: Add extra initialization here
	DisplayWindow();
	ModifyStyleEx(WS_EX_APPWINDOW, WS_EX_TOOLWINDOW, 0); // 작업표시줄에 안나오게
	if(sc.almPopupTime > 0) SetTimer(1, sc.almPopupTime*1000, NULL);
	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

BOOL CPopupAlarmDlg::DestroyWindow() 
{
	if(m_br1) DeleteObject(m_br1);
	if(m_br2) DeleteObject(m_br2);
	
	return CDialog::DestroyWindow();
}

void CPopupAlarmDlg::OnTimer(UINT nIDEvent) 
{
	if(nIDEvent == 1) // Close
	{
		KillTimer(1);
		OnOK();
	}
	CDialog::OnTimer(nIDEvent);
}

void CPopupAlarmDlg::OnPaint() 
{
	// TODO: Add your message handler code here
	CPaintDC dc(this); // device context for painting
		
	char data[MAX_PATH];
	memset(data, 0, MAX_PATH);
	GetLocaleInfo(LOCALE_SYSTEM_DEFAULT, LOCALE_ICOUNTRY, data, MAX_PATH);	// data에 OS를 구분하여 각 국가의 전화 국가코드 얻음
	
	CDC *pDC = GetDC();

	CFont MyFont1;
	int nXPos, nYPos, nFontSize, nStep;

	nXPos = 10;
	nYPos = 30;

	switch(sc.almPopupSize)
	{
	case 0:
		nFontSize = MAX_FONT_SIZE * 0.60;
		nStep = nFontSize+5;
		break;
	case 1:
		nFontSize = MAX_FONT_SIZE * 0.87;
		nStep = nFontSize+5;
		break;
	case 2:
		nFontSize = MAX_FONT_SIZE;
		nStep = nFontSize+5;
		break;
	}
	/*
	if( strcmp(data, "81") == 0 )
	{
		MyFont1.CreateFont(nFontSize, 0, 0, 0, FW_NORMAL, FALSE, TRUE, 0,
				DEFAULT_CHARSET, OUT_DEFAULT_PRECIS, CLIP_DEFAULT_PRECIS,
				DEFAULT_QUALITY, DEFAULT_PITCH | FF_SWISS, "MS UI Gothic");
	}
	else 
	{
		MyFont1.CreateFont(nFontSize, 0, 0, 0, FW_SEMIBOLD, FALSE, TRUE, 0,
				DEFAULT_CHARSET, OUT_DEFAULT_PRECIS, CLIP_DEFAULT_PRECIS,
				DEFAULT_QUALITY, DEFAULT_PITCH | FF_SWISS, "Arial");
		
	}

	CFont* pOldFont = pDC->SelectObject(&MyFont1);
	*/
	CFont*	pFont;

	pFont = GetFont();
	LOGFONT	lf;
	pFont->GetLogFont(&lf);
	lf.lfHeight = nFontSize;
	lf.lfWeight = FW_BOLD;
	CFont	myFont;
	myFont.CreateFontIndirect(&lf);
	CFont* pOldFont = pDC->SelectObject(&myFont);
	
	pDC->SetBkMode(TRANSPARENT);
	// 단말기 ID
	pDC->SetTextColor(RGB(0,0,0));
	pDC->TextOut(nXPos,nYPos,m_strTerminalID);
	// 단말기 이름
	nYPos += nStep;
	pDC->SetTextColor(RGB(0,0,0));
	pDC->TextOut(nXPos,nYPos, m_strTerminalName);

	// 알람 위치 정보
	nYPos += nStep;
	pDC->TextOut(nXPos,nYPos, m_strRemark);

	// 알람 내용 텍스트
	nYPos += nStep;
	//pDC->SetTextColor(RGB(0,0,160));  
	pDC->TextOut(nXPos,nYPos, m_strEvent);
	// 발생 시각
	nYPos += nStep;
	//pDC->SetTextColor(RGB(255,0,0));
	pDC->TextOut(nXPos, nYPos, m_strTime.Right(8));
	
	CString strIndex;
	RECT rc;
	GetClientRect(&rc);
	strIndex.Format("%d", m_Index+1);
	pDC->SetTextColor(RGB(0,0,0));
	pDC->TextOut(rc.right/2-2, 2, strIndex);

	pDC->SelectObject(pOldFont);	
	myFont.DeleteObject();
	ReleaseDC (pDC);
	// Do not call CDialog::OnPaint() for painting messages
}

void CPopupAlarmDlg::OnOK() 
{
	// TODO: Add extra validation here
	m_pParent->PostMessage(UM_ALARM_WINDOW_CLOSED, 0, m_Index);	
	DestroyWindow();	
	//CDialog::OnOK();
}

void CPopupAlarmDlg::InitData(LPCSTR strID, LPCSTR strTerminalName, LPCSTR strEventTime, LPCSTR strEvent, LPCSTR strRemark)
{
	m_strTerminalID = strID;
	m_strTerminalName = strTerminalName;
	m_strEvent = strEvent;
	m_strTime = strEventTime;
	m_strRemark = strRemark;
}


void CPopupAlarmDlg::GetPopupPosition()
{
	CString szSection;
	szSection.Format("Popup%d", m_Index+1);
	// 저장된 윈도우 위치 가져오기
//	m_xPos = AfxGetApp()->GetProfileInt( szSection, "XPos", 0);
//	m_yPos = AfxGetApp()->GetProfileInt( szSection, "YPos", 0);

	RECT rect;	
	GetWindowRect(&rect);
	int cxScreen, cyScreen;
	cxScreen = GetSystemMetrics(SM_CXSCREEN);
	cyScreen = GetSystemMetrics(SM_CYSCREEN);

	int NumberPerLine = cxScreen / (rect.right-rect.left);
	int NumberPerRow = cyScreen / (rect.bottom-rect.top);
	int CurIndex = m_Index >= NumberPerLine ? m_Index % NumberPerLine : m_Index; 
	int CurRow = m_Index >= NumberPerLine ? m_Index / NumberPerLine : 0; 

	if(m_Index != 0)
	{
		// 실제 화면 사이즈를 계산해서 최대 Popup의 개수를 구하여 maxpopup을 설정한다.
		sc.almPopupMax = min(sc.almPopupMax, NumberPerLine * NumberPerRow);
	}

	m_xPos = (rect.right-rect.left)*CurIndex + 10;
	m_yPos = (rect.bottom-rect.top)*CurRow + 10;
}

void CPopupAlarmDlg::DisplayWindow()
{
	// 저장되어 있는 윈도우 위치 가져오기
	GetPopupPosition();

	int WindowX = 0;
	int WindowY = 0;

	RECT rc;
	switch(sc.almPopupSize) 
	{
	case 0:
		WindowX = WINDOW_X*0.7;
		WindowY = WINDOW_Y*0.7;
		SetWindowPos(&wndTopMost, m_xPos, m_yPos, WindowX, WindowY, SWP_NOOWNERZORDER);  // 70%
		GetClientRect(&rc);
		GetDlgItem(IDOK)->SetWindowPos(NULL, rc.left+10, rc.bottom-30, rc.right-20, 20, SWP_NOOWNERZORDER);	// 버튼
		break;
	case 1:
		WindowX = WINDOW_X*0.85;
		WindowY = WINDOW_Y*0.85;
		SetWindowPos(&wndTopMost, m_xPos, m_yPos, WindowX, WindowY, SWP_NOOWNERZORDER);  // 85%
		GetClientRect(&rc);
		GetDlgItem(IDOK)->SetWindowPos(NULL, rc.left+10, rc.bottom-30, rc.right-20, 20, SWP_NOOWNERZORDER);	// 버튼
		break;
	case 2:
		WindowX = WINDOW_X;
		WindowY = WINDOW_Y;
		SetWindowPos(&wndTopMost, m_xPos, m_yPos, WindowX, WindowY, SWP_NOOWNERZORDER);  // 100%
		GetClientRect(&rc);
		GetDlgItem(IDOK)->SetWindowPos(NULL, rc.left+10, rc.bottom-30, rc.right-20, 20, SWP_NOOWNERZORDER);	// 버튼
		break;
	}

	Invalidate(TRUE);
	/*
	RECT rc;

	WindowX = 250;
	WindowY = 150;
	SetWindowPos(&wndTopMost, m_xPos, m_yPos, WindowX, WindowY, SWP_NOOWNERZORDER);  // 100%
	GetClientRect(&rc);
	GetDlgItem(IDOK)->SetWindowPos(NULL, rc.left+10, rc.bottom-30, rc.right-20, 20, SWP_NOOWNERZORDER);	// 버튼

	Invalidate(TRUE);
	*/
}

void CPopupAlarmDlg::OnLButtonDown(UINT nFlags, CPoint point) 
{
	mouse_down = true;	
	SetCapture();

	GetWindowRect(&curRect);
	ptMouseDown = point;

	SetCursor(AfxGetApp()->LoadStandardCursor(IDC_SIZEALL));
	CDialog::OnLButtonDown(nFlags, point);
}

void CPopupAlarmDlg::OnLButtonUp(UINT nFlags, CPoint point) 
{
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

void CPopupAlarmDlg::OnMouseMove(UINT nFlags, CPoint point) 
{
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

HBRUSH CPopupAlarmDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		HBRUSH B;
		if(m_Index == 0)
     		B = m_br1; 
		else
			B = m_br2; 
     	return (HBRUSH) B;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

