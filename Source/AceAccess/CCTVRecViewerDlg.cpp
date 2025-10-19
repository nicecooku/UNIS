// CCTVRecViewerDlg.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "CCTVRecViewerDlg.h"
#include "MainFrm.h"

#include "CCTVFullScreenDlg.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif


/////////////////////////////////////////////////////////////////////////////
// CCCTVRecViewerDlg dialog
BOOL g_bPlaybackEnd;

CCCTVRecViewerDlg::CCCTVRecViewerDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CCCTVRecViewerDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CCCTVRecViewerDlg)
	//}}AFX_DATA_INIT

	m_pParent = pParent;
	m_nPlayValue = 0;
	m_bInit = FALSE;
	m_bSliderClick = FALSE;
	m_nExpandChannel = 0;

	m_bPause = FALSE;
	m_bPlayback = FALSE;
}


void CCCTVRecViewerDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CCCTVRecViewerDlg)
	DDX_Control(pDX, IDC_PICTURE4, m_ctl_Picture4);
	DDX_Control(pDX, IDC_PICTURE3, m_ctl_Picture3);
	DDX_Control(pDX, IDC_PICTURE2, m_ctl_Picture2);
	DDX_Control(pDX, IDC_BTN_EXIT, m_ctl_BtnExit);
	DDX_Control(pDX, IDC_BTN_FULL, m_ctl_BtnFull);
	DDX_Control(pDX, IDC_BTN_PAUSE, m_ctl_BtnPause);
	DDX_Control(pDX, IDC_BTN_RECSTOP, m_ctl_BtnStop);
	DDX_Control(pDX, IDC_BTN_RECPLAY, m_ctl_BtnPlay);
	DDX_Control(pDX, IDC_IMG_SLIDER, m_ctl_Slider);	
	DDX_Control(pDX, IDC_PICTURE1, m_ctl_Picture1);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CCCTVRecViewerDlg, CDialog)
	//{{AFX_MSG_MAP(CCCTVRecViewerDlg)
	ON_WM_CTLCOLOR()
	ON_WM_LBUTTONDOWN()
	ON_BN_CLICKED(IDC_BTN_EXIT, OnBtnExit)
	ON_BN_CLICKED(IDC_BTN_FULL, OnBtnFull)
	ON_WM_DESTROY()
	ON_BN_CLICKED(IDC_PICTURE, OnPicture)
	ON_BN_CLICKED(IDC_BTN_RECSTOP, OnBtnRecstop)
	ON_WM_PAINT()
	ON_WM_TIMER()
	ON_BN_CLICKED(IDC_BTN_RECPLAY, OnBtnRecplay)
//	ON_WM_HSCROLL()
	ON_WM_LBUTTONDBLCLK()
	ON_BN_CLICKED(IDC_BTN_PAUSE, OnBtnPause)
	//}}AFX_MSG_MAP
	ON_MESSAGE(WM_BITMAPSLIDER_MOVED, OnBitmapSliderMoved)
	ON_MESSAGE(WM_BITMAPSLIDER_MOVING, OnBitmapSliderMoving)
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CCCTVRecViewerDlg message handlers

BOOL CCCTVRecViewerDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	// TODO: Add extra initialization here
	
	m_TextBrush.CreateSolidBrush(RGB(29, 29, 29));
	m_backBrush.CreateSolidBrush(RGB(63,71,76));

	MoveWindow(0, 0, 19 + 800 + 20, 19 + 450 + 100);

	m_ctl_Slider.SetBitmapChannel(IDB_SLIDER_BACKGROUND, IDB_SLIDER_PROCESS);
	m_ctl_Slider.SetBitmapThumb(IDB_SLIDER_POSITION, IDB_SLIDER_POSITION, TRUE);
	m_ctl_Slider.DrawFocusRect(FALSE);
	m_ctl_Slider.SetMargin(0,0,0,0);


	m_ctl_BtnPlay.LoadBitmap(IDB_CCTV_REC_PLAY);
	m_ctl_BtnStop.LoadBitmap(IDB_CCTV_REC_STOP);
	m_ctl_BtnPause.LoadBitmap(IDB_CCTV_REC_PAUSE);	
	m_ctl_BtnExit.LoadBitmap(IDB_CCTV_REC_EXIT);
	m_ctl_BtnFull.LoadBitmap(IDB_CCTV_REC_FULL);

	TestSize();

	m_pView1 = GetDlgItem(IDC_PICTURE1);
	m_pView2 = GetDlgItem(IDC_PICTURE2);
	m_pView3 = GetDlgItem(IDC_PICTURE3);
	m_pView4 = GetDlgItem(IDC_PICTURE4);

	//GetDlgItem(IDC_PICTURE1)->MoveWindow(19, 19, 320, 240);
	CWnd * drawWnd[4] = {m_pView1, m_pView2, m_pView3, m_pView4};
	((CMainFrame *)theApp.m_pMainWnd)->m_ClientApi.SetPlaybackWindows(drawWnd);		

	GetDlgItem(IDC_ST_TIMER2)->ShowWindow(SW_HIDE);	//임시 주석

	m_bInit = TRUE;

	BtnStatus(0);	//Loading
	
	ModifyStyleEx(WS_EX_APPWINDOW, WS_EX_TOOLWINDOW, 0); // 작업표시줄에 안나오게


	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CALLBACK CCCTVRecViewerDlg::EndofPlaybackWrap()
{
	g_bPlaybackEnd = TRUE;
}

void CCCTVRecViewerDlg::Run() 
{
	SetTimer(PLAYSTART, 100, NULL);
}

BOOL CCCTVRecViewerDlg::PreTranslateMessage(MSG* pMsg) 
{
	// TODO: Add your specialized code here and/or call the base class

	if(pMsg->message == WM_KEYDOWN)
	{
		if(pMsg->wParam == VK_RETURN || pMsg->wParam == VK_ESCAPE)
		{
			return TRUE;
		}
	}
	
	if(pMsg->message == WM_LBUTTONDOWN && pMsg->hwnd == m_ctl_Slider.m_hWnd)
	{	
		if(m_bPlayback)
		{
			m_bSliderClick = TRUE;			
		}
	}

	return CDialog::PreTranslateMessage(pMsg);
}

HBRUSH CCCTVRecViewerDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	
	if(m_bInit == TRUE)
	{
		if(pWnd->m_hWnd == GetDlgItem(IDC_ST_TIMER1)->m_hWnd ||
			pWnd->m_hWnd == GetDlgItem(IDC_ST_TIMER2)->m_hWnd )
		{
			pDC->SetBkMode(TRANSPARENT);
			pDC->SetTextColor(RGB(255, 255, 255));	
			return m_backBrush;
		}
		
		if(pWnd->m_hWnd == GetDlgItem(IDC_ST_STATUS)->m_hWnd)
		{
			pDC->SetBkMode(TRANSPARENT);
			pDC->SetTextColor(RGB(255, 255, 255));
			return m_TextBrush;
		}
	}
	// TODO: Change any attributes of the DC here
	
	// TODO: Return a different brush if the default is not desired
	return hbr;
}

void CCCTVRecViewerDlg::OnLButtonDown(UINT nFlags, CPoint point) 
{
	// TODO: Add your message handler code here and/or call default

	CRect rcClient;
	GetClientRect(&rcClient);

	if( (rcClient.bottom - 110 > point.y) )		
		PostMessage(WM_NCLBUTTONDOWN, HTCAPTION, MAKELPARAM(point.x,point.y));

	CDialog::OnLButtonDown(nFlags, point);
}

void CCCTVRecViewerDlg::OnBtnExit() 
{
	// TODO: Add your control notification handler code here
	m_pParent->PostMessage(UM_CCTVRECVIEWER_WINDOW_CLOSED, 0, 0);

//	CDialog::DestroyWindow();
}

void CCCTVRecViewerDlg::OnBtnFull()
{
	CCCTVFullScreenDlg dlg(1, m_nYear, m_nMonth, m_nDay, m_nHour, m_nMinute, m_nSecond, 15, 15, this);
	dlg.DoModal();	//0: Live, 1:Rec

#ifdef _DEBUG
	((CMainFrame *)theApp.m_pMainWnd)->m_ClientApi.SetRecordTimeStampOn(TRUE, 2,210, COLORREF(RGB(255,0,127))); // 재생 시간 표시
#endif
	
}

void CCCTVRecViewerDlg::OnDestroy() 
{
	CDialog::OnDestroy();
	
	// TODO: Add your message handler code here
	if(m_bPlayback)
	{
		((CMainFrame *)theApp.m_pMainWnd)->m_ClientApi.StopPlayback();
		KillTimer(PLAYRUNNING);
	}

	g_bPlaybackEnd = FALSE;
	m_backBrush.DeleteObject();
	m_TextBrush.DeleteObject();
}

void CCCTVRecViewerDlg::OnPicture() 
{
	// TODO: Add your control notification handler code here
	int a = 0;
}

void CCCTVRecViewerDlg::InitData(int nYear, int nMonth, int nDay, int nHour, int nMinute, int nSecond, int nPre1, int nPre2, int nPre3, int nPre4, int nMaxPre, int nMaxPost)
{
	m_nYear = nYear;
	m_nMonth = nMonth;
	m_nDay = nDay;
	m_nHour = nHour;
	m_nMinute = nMinute;
	m_nSecond = nSecond;
	m_nPre1 = nPre1;
	m_nPre2 = nPre2;
	m_nPre3 = nPre3;
	m_nPre4 = nPre4;
	m_nMaxPre = nMaxPre;
	m_nMaxPost = nMaxPost;	

	m_sDate.SetDateTime(m_nYear, m_nMonth, m_nDay,
						m_nHour, m_nMinute, m_nSecond);

	m_ctl_Slider.SetRange(0, m_nMaxPre + m_nMaxPost);	

}


void CCCTVRecViewerDlg::DisplayWindow()
{
	CRect rect;
	GetWindowRect(&rect);
	//ScreenToClient(&rect);
	SetWindowPos(&wndTopMost, rect.left, rect.top, rect.Width(), rect.Height(), SWP_NOOWNERZORDER);  // 100%
}

void CCCTVRecViewerDlg::OnBtnRecstop() 
{
	// TODO: Add your control notification handler code here
	
	if(m_bPlayback)
	{
		if(((CMainFrame *)theApp.m_pMainWnd)->m_ClientApi.StopPlayback())
		{
			KillTimer(PLAYRUNNING);
			m_ctl_Slider.SetPos(0);
			m_ctl_Slider.Invalidate();
			PlayTimeText(0);
			m_nPlayValue = 0;
			m_bPlayback = FALSE;
			g_bPlaybackEnd = FALSE;

			BtnStatus(1);	//Stop
			m_sDate.SetDateTime(m_nYear, m_nMonth, m_nDay,
				m_nHour, m_nMinute, m_nSecond);
			
			GetDlgItem(IDC_PICTURE1)->Invalidate();
			GetDlgItem(IDC_PICTURE2)->Invalidate();
			GetDlgItem(IDC_PICTURE3)->Invalidate();
			GetDlgItem(IDC_PICTURE4)->Invalidate();
		}
	}
}



void CCCTVRecViewerDlg::StartPlay()
{
	int idx = 0;
	while(!((CMainFrame *)theApp.m_pMainWnd)->m_ClientApi.IsConnected())
	{
		OutputDebugString("connect try...\n\n");
		((CMainFrame *)theApp.m_pMainWnd)->m_ClientApi.Connect(sc.unisServerIP, sc.NvrSearchPort);
		GFSleep(50);
		if(++idx == 100) 
		{
			OutputDebugString("connect failed...\n\n");
			BtnStatus(1); // Stop
			return; // 10회 반복
		}
	}


	int nPlayTime = m_nMaxPost + m_nMaxPre - m_nPlayValue;
#if 1	//hwang: 탐색기능 
	if(m_nPlayValue > 0)
	{		
//		nPlayTime = m_nPre + m_nPost - m_nPlayValue;

		if(((CMainFrame *)theApp.m_pMainWnd)->m_ClientApi.StopPlayback())
		{
			KillTimer(PLAYRUNNING);
		}
	}
#else	
	if(m_bPlayback)
	{
		OnBtnRecstop();
		// 이미 재생 중이면 Stop
		OutputDebugString("play stop...\n\n");
		//((CMainFrame *)theApp.m_pMainWnd)->m_ClientApi.StopPlayback();		
		GFSleep(500);
	}
#endif
	


	SYSTEMTIME sysTm;
	sysTm.wYear = m_sDate.GetYear();
	sysTm.wMonth = m_sDate.GetMonth();
	sysTm.wDay = m_sDate.GetDay();
	sysTm.wHour = m_sDate.GetHour();
	sysTm.wMinute = m_sDate.GetMinute();
	sysTm.wSecond = m_sDate.GetSecond();

	BYTE bPlay[4] = {1,1,1,1};
	BYTE pre[4] = {m_nPre1, m_nPre2, m_nPre3, m_nPre4};
	((CMainFrame *)theApp.m_pMainWnd)->m_ClientApi.SetPreTimes(pre);

	BtnStatus(0); // Loading
	OutputDebugString("play back start ...\n\n");
	int nRet = ((CMainFrame *)theApp.m_pMainWnd)->m_ClientApi.Playback(bPlay, sysTm, nPlayTime , EndofPlaybackWrap);
	if(nRet == 1)
	{ // if 1 success
		OutputDebugString("play back end ...\n\n");
		
		m_bPlayback = TRUE;
		g_bPlaybackEnd = FALSE;
		BtnStatus(3);	//Play
#ifdef _DEBUG
		((CMainFrame *)theApp.m_pMainWnd)->m_ClientApi.SetRecordTimeStampOn(TRUE, 2,200, COLORREF(RGB(255,0,127))); // 재생 시간 표시
#endif
		SetTimer(PLAYRUNNING, 1000, NULL);
	}
	else if(nRet == -1)
	{		
		BtnStatus(1); // Stop
		GetDlgItem(IDC_ST_STATUS)->SetWindowText(theApp.multiLang->GetTextItem(TDS_MSG_CREATE_IMAGEDB));
	}
	else if(nRet == -2)
	{		
		BtnStatus(1); // Stop
		GetDlgItem(IDC_ST_STATUS)->SetWindowText(theApp.multiLang->GetTextItem(TDS_NO_RECORDED_DATA));
	}
	else
	{ // if -1 then no db.. if -2 then no record
		
		BtnStatus(1); // Stop
		GetDlgItem(IDC_ST_STATUS)->SetWindowText(theApp.multiLang->GetTextItem(TDS_PLAYFAIL));
	}
}


void CCCTVRecViewerDlg::OnPaint() 
{
	CPaintDC dc(this); // device context for painting
	
	// TODO: Add your message handler code here

	// Do not call CDialog::OnPaint() for painting messages
}

void CCCTVRecViewerDlg::OnTimer(UINT nIDEvent) 
{
	switch(nIDEvent)
	{
	case PLAYSTART:
		{
			KillTimer(nIDEvent);
			StartPlay();
		}
		break;
	case PLAYRUNNING:
		{
			if(m_nPlayValue <= m_nMaxPre + m_nMaxPost)
			{
				if(m_bPause == FALSE)
				{				
					m_ctl_Slider.SetPos(m_nPlayValue);
					m_ctl_Slider.Invalidate();				

					PlayTimeText(m_nPlayValue);			
					m_nPlayValue++;
				}
			}
			else
			{
				KillTimer(nIDEvent);
				OnBtnRecstop();
			}

			if(g_bPlaybackEnd == TRUE)
			{
				KillTimer(nIDEvent);
				OnBtnRecstop();
			}
		}
		break;
	}

}

void CCCTVRecViewerDlg::TestSize()
{
		CRect rcClient;
		GetClientRect(&rcClient);
		
		int nTopbarHeight = 19;
		int nLeftbarWidth = 19;
		int nRightbarWidth = 20;
		int nScreenWidth = 800;
		int nScreenHeight = 450;
		int nLeftBottomWidth = 154;
		int nCenterBottomWidth = 298;
		int nRightBottomWidth = 114;
		int nBottomHeight = 100;

		GetDlgItem(IDC_IMG_REC_TOPBAR)->MoveWindow(0, 0, nTopbarHeight + 800 + 19, nTopbarHeight);
		GetDlgItem(IDC_IMG_REC_LEFTBAR)->MoveWindow(0, 0, nLeftbarWidth, 500);
		GetDlgItem(IDC_IMG_REC_RIGHTBAR)->MoveWindow(nLeftbarWidth + 800, 0, nRightbarWidth, 500);
//		GetDlgItem(IDC_IMG_REC_BOTTOMBAR)->MoveWindow(0, 19 + 480, 19 + 680 + 19, 101);


		//하단바
		GetDlgItem(IDC_IMG_REC_LEFTDOWN)->MoveWindow(0, nTopbarHeight + nScreenHeight, nLeftBottomWidth, nBottomHeight);
		GetDlgItem(IDC_IMG_REC_RIGHTDOWN)->MoveWindow(rcClient.right - nRightBottomWidth, nTopbarHeight + nScreenHeight, nRightBottomWidth, nBottomHeight);
		GetDlgItem(IDC_IMG_REC_CENTERBOTTOM)->MoveWindow(rcClient.Width()/2 - nCenterBottomWidth/2, nTopbarHeight + nScreenHeight, nCenterBottomWidth, nBottomHeight);
		GetDlgItem(IDC_IMG_REC_LEFTSPACE)->MoveWindow(nLeftBottomWidth, nTopbarHeight + nScreenHeight, rcClient.Width()/2 - nCenterBottomWidth/2 - nLeftBottomWidth, nBottomHeight);
		GetDlgItem(IDC_IMG_REC_RIGHTSPACE)->MoveWindow(rcClient.Width()/2 + nCenterBottomWidth/2, nTopbarHeight + nScreenHeight, rcClient.Width() - nRightBottomWidth - (rcClient.Width()/2 + nCenterBottomWidth/2), nBottomHeight);

		//Viewer
		GetDlgItem(IDC_PICTURE1)->MoveWindow(nLeftbarWidth, nTopbarHeight, nScreenWidth/2, nScreenHeight/2);
		GetDlgItem(IDC_PICTURE2)->MoveWindow(nLeftbarWidth + nScreenWidth/2, nTopbarHeight, nScreenWidth/2, nScreenHeight/2);
		GetDlgItem(IDC_PICTURE3)->MoveWindow(nLeftbarWidth, nTopbarHeight + nScreenHeight/2, nScreenWidth/2, nScreenHeight/2);
		GetDlgItem(IDC_PICTURE4)->MoveWindow(nLeftbarWidth + nScreenWidth/2, nTopbarHeight + nScreenHeight/2, nScreenWidth/2, nScreenHeight/2);

		m_ctl_BtnPlay.MoveWindow(47, 19 + 450 + 43, 21, 21);
		m_ctl_BtnPause.MoveWindow(84, 19 + 450 + 43, 21, 21);
		m_ctl_BtnStop.MoveWindow(120, 19 + 450 + 43, 21, 21);
		m_ctl_BtnExit.MoveWindow(rcClient.Width() - (105), 19 + 450 + 41, 25, 25);
		m_ctl_BtnFull.MoveWindow(rcClient.Width() - (70), 19 + 450 + 41, 25, 25);

		GetDlgItem(IDC_ST_STATUS)->MoveWindow(rcClient.Width()/2 - 100, nTopbarHeight + nScreenHeight + 2, 200, 12);

		//Timer Text
		GetDlgItem(IDC_ST_TIMER1)->MoveWindow(rcClient.Width()/2 + nCenterBottomWidth/2 + 15, 19 + 450 + 45, 45, 10);				
		m_ctl_Slider.MoveWindow(rcClient.Width()/2 - 295/2, 19 + 450 + 45, 295, 16);
//		GetDlgItem(IDC_ST_TIMER2)->MoveWindow(19 + 45 + 550, 19 + 480 + 20, 45, 10);

		//Logo
//		GetDlgItem(IDC_IMG_REC_LOGO)->MoveWindow( (rcClient.Width()/2) - (23), 19 + 480 + 60, 46, 23);
}

void CCCTVRecViewerDlg::OnBtnRecplay() 
{
	// TODO: Add your control notification handler code here

	if(m_bPause)
	{
		m_bPause = FALSE;
		((CMainFrame *)theApp.m_pMainWnd)->m_ClientApi.ResumePlayback();

		BtnStatus(3);	//Play
	}
	else
	{
		StartPlay();
	}
}

void CCCTVRecViewerDlg::PlayTimeText(int nPlayValue)
{
	CString sTime, eTime;
	sTime.Format("%02d:%02d:%02d", 0, 0, nPlayValue);
	GetDlgItem(IDC_ST_TIMER1)->SetWindowText(sTime);			
	
//	eTime.Format("%02d:%02d:%02d", 0, 0, m_nPre + m_nPost);
//	GetDlgItem(IDC_ST_TIMER2)->SetWindowText(eTime);									
}

void CCCTVRecViewerDlg::OnLButtonDblClk(UINT nFlags, CPoint point) 
{
	// TODO: Add your message handler code here and/or call default
	
	CRect rcClient;
	GetClientRect(&rcClient);

	
	int nTopbarHeight = 19;
	int nLeftbarWidth = 19;
	int nRightbarWidth = 20;
	int nScreenWidth = 800;
	int nScreenHeight = 450;
	int nLeftBottomWidth = 154;
	int nCenterBottomWidth = 298;
	int nRightBottomWidth = 114;
	int nBottomHeight = 100;


	if(m_nExpandChannel == 0)
	{		
		if( (point.x >= nLeftbarWidth) && (point.x <= nLeftbarWidth + nScreenWidth/2 ) && (point.y >= nTopbarHeight) && (point.y <= nScreenHeight/2 + nTopbarHeight) )		//ch1
		{			
			m_nExpandChannel = 1;
			m_ctl_Picture1.MoveWindow(nLeftbarWidth, nTopbarHeight, nScreenWidth, nScreenHeight);
			m_ctl_Picture2.ShowWindow(SW_HIDE);
			m_ctl_Picture3.ShowWindow(SW_HIDE);
			m_ctl_Picture4.ShowWindow(SW_HIDE);
		}
		else if( (point.x >= nLeftbarWidth + nScreenWidth/2) && (point.x <= nTopbarHeight + nScreenWidth) && (point.y >= nTopbarHeight) && (point.y <= nScreenHeight/2 + nTopbarHeight) )		//ch2
		{
			m_nExpandChannel = 2;
			m_ctl_Picture1.ShowWindow(SW_HIDE);
			m_ctl_Picture2.MoveWindow(nLeftbarWidth, nTopbarHeight, nScreenWidth, nScreenHeight);
			m_ctl_Picture3.ShowWindow(SW_HIDE);
			m_ctl_Picture4.ShowWindow(SW_HIDE);
		}
		else if( (point.x >= nLeftbarWidth) && (point.x <= nScreenWidth/2 + nLeftbarWidth) && (point.y >= nTopbarHeight + nScreenHeight/2) && (point.y <= nScreenHeight + nTopbarHeight) )	//ch3
		{
			m_nExpandChannel = 3;
			m_ctl_Picture1.ShowWindow(SW_HIDE);
			m_ctl_Picture2.ShowWindow(SW_HIDE);
			m_ctl_Picture3.MoveWindow(nLeftbarWidth, nTopbarHeight, nScreenWidth, nScreenHeight);
			m_ctl_Picture4.ShowWindow(SW_HIDE);
		}
		else if( (point.x >= nLeftbarWidth + nScreenWidth/2) && (point.x <= nLeftbarWidth + nScreenWidth) && (point.y >= nTopbarHeight + nScreenHeight/2) && (point.y <= nScreenHeight + nTopbarHeight) )	//ch4
		{
			m_nExpandChannel = 4;
			m_ctl_Picture1.ShowWindow(SW_HIDE);
			m_ctl_Picture2.ShowWindow(SW_HIDE);
			m_ctl_Picture3.ShowWindow(SW_HIDE);
			m_ctl_Picture4.MoveWindow(nLeftbarWidth, nTopbarHeight, nScreenWidth, nScreenHeight);
		}
#ifdef _DEBUG
		((CMainFrame *)theApp.m_pMainWnd)->m_ClientApi.SetRecordTimeStampOn(TRUE, 2,430, COLORREF(RGB(255,0,127))); // 재생 시간 표시
#endif

	}
	else
	{		
		//CCTV Viewer
		m_ctl_Picture1.ShowWindow(SW_SHOW);
		m_ctl_Picture2.ShowWindow(SW_SHOW);
		m_ctl_Picture3.ShowWindow(SW_SHOW);
		m_ctl_Picture4.ShowWindow(SW_SHOW);

		m_ctl_Picture1.MoveWindow(nLeftbarWidth, nTopbarHeight, nScreenWidth/2, nScreenHeight/2);
		m_ctl_Picture2.MoveWindow(nLeftbarWidth + nScreenWidth/2, nTopbarHeight, nScreenWidth/2, nScreenHeight/2);
		m_ctl_Picture3.MoveWindow(nLeftbarWidth, nTopbarHeight + nScreenHeight/2, nScreenWidth/2, nScreenHeight/2);
		m_ctl_Picture4.MoveWindow(nLeftbarWidth + nScreenWidth/2, nTopbarHeight + nScreenHeight/2, nScreenWidth/2, nScreenHeight/2);				


		m_nExpandChannel = 0;

#ifdef _DEBUG
		((CMainFrame *)theApp.m_pMainWnd)->m_ClientApi.SetRecordTimeStampOn(TRUE, 2,210, COLORREF(RGB(255,0,127))); // 재생 시간 표시
#endif

	}

	((CMainFrame *)theApp.m_pMainWnd)->m_ClientApi.UpdateScreenSize();

	CDialog::OnLButtonDblClk(nFlags, point);
}

LRESULT CCCTVRecViewerDlg::OnBitmapSliderMoved(WPARAM wParam, LPARAM lParam)
{
	switch(wParam)
	{
	case IDC_IMG_SLIDER:
		break;
	}
	return 0;
}

LRESULT CCCTVRecViewerDlg::OnBitmapSliderMoving(WPARAM wParam, LPARAM lParam)
{
	switch(wParam)
	{
	case IDC_IMG_SLIDER:
		m_nPlayValue = m_ctl_Slider.GetPos();		
		UpdateData(FALSE);

		//탐색기능 일단 보류: API 에서 기본적으로 Pre 값을 기준으로 뿌려주기 때문에 pre부터 이벤트시간까지 탐색기능 처리 불가능
		COleDateTimeSpan tSpan(0, 0, 0, m_nPlayValue);
		COleDateTime tmpTime;
		tmpTime.SetDateTime(m_nYear, m_nMonth, m_nDay, m_nHour, m_nMinute, m_nSecond);
		tmpTime += tSpan;
		m_sDate = tmpTime;
		StartPlay();
		
		break;
	}
	return 0;
}

void CCCTVRecViewerDlg::OnBtnPause() 
{
	// TODO: Add your control notification handler code here
	
	if(m_bPause == FALSE)
	{
		m_bPause = TRUE;
		((CMainFrame *)theApp.m_pMainWnd)->m_ClientApi.PausePlayback();	
		BtnStatus(2);		//Pause
	}
}

void CCCTVRecViewerDlg::BtnStatus(int nState)
{
	switch(nState)
	{
	case 0: // Loading
		GetDlgItem(IDC_ST_STATUS)->SetWindowText(theApp.multiLang->GetTextItem(TDS_LOADING));
		m_ctl_BtnFull.EnableWindow(FALSE);
		m_ctl_BtnExit.EnableWindow(FALSE);
		m_ctl_BtnPlay.EnableWindow(FALSE);
		m_ctl_BtnPause.EnableWindow(FALSE);
		m_ctl_BtnStop.EnableWindow(FALSE);
		break;
	case 1:			//Stop
		GetDlgItem(IDC_ST_STATUS)->SetWindowText(theApp.multiLang->GetTextItem(TDS_STOPPED));
		m_ctl_BtnFull.EnableWindow(TRUE);
		m_ctl_BtnExit.EnableWindow(TRUE);
		m_ctl_BtnPlay.EnableWindow(TRUE);
		m_ctl_BtnPause.EnableWindow(FALSE);
		m_ctl_BtnStop.EnableWindow(FALSE);
		break;
	case 2:			//Pause
		GetDlgItem(IDC_ST_STATUS)->SetWindowText(theApp.multiLang->GetTextItem(TDS_PAUSED));
		m_ctl_BtnFull.EnableWindow(TRUE);
		m_ctl_BtnExit.EnableWindow(TRUE);
		m_ctl_BtnPlay.EnableWindow(TRUE);
		m_ctl_BtnPause.EnableWindow(FALSE);
		m_ctl_BtnStop.EnableWindow(TRUE);
		break;
	case 3:			//Play
		GetDlgItem(IDC_ST_STATUS)->SetWindowText(theApp.multiLang->GetTextItem(TDS_PLAYING));
		m_ctl_BtnFull.EnableWindow(TRUE);
		m_ctl_BtnExit.EnableWindow(TRUE);
		m_ctl_BtnPlay.EnableWindow(FALSE);
		m_ctl_BtnPause.EnableWindow(TRUE);
		m_ctl_BtnStop.EnableWindow(TRUE);
		break;
	}
}

