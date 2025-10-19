// CCTVFullRecDlg.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "CCTVFullRecDlg.h"
#include "MainFrm.h"

#include "CCTVFullScreenDlg.h"
#include "RulerDayEx.h"

#ifdef _NVR

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif


/////////////////////////////////////////////////////////////////////////////
// CCCTVFullRecDlg dialog

BOOL g_fPlaybackEnd;

CCCTVFullRecDlg::CCCTVFullRecDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CCCTVFullRecDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CCCTVFullRecDlg)
	m_SelectTime = 0;
	m_nPlayValue = 0;
	m_nExpandChannel = 0;
	m_bPause = FALSE;
	m_bPlayback = FALSE;
	
	//}}AFX_DATA_INIT
	m_MaxHourSlider = 12;
	m_MaxMinuteSlider = 30;
	memset(m_HourZone, 0x00, sizeof(m_HourZone));
	memset(m_MinuteZone, 0x00, sizeof(m_MinuteZone));

}


void CCCTVFullRecDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CCCTVFullRecDlg)
	DDX_Control(pDX, IDC_PROGRESS2, m_Slider_Min);
	DDX_Control(pDX, IDC_PROGRESS1, m_Slider_Hour);
//	DDX_Control(pDX, IDC_CTL_CALENDAR, m_ctl_Calendar);
	DDX_Control(pDX, IDC_BTN_STOP, m_ctl_BtnStop);
	DDX_Control(pDX, IDC_BTN_PLAY, m_ctl_BtnPlay);
	DDX_Control(pDX, IDC_BTN_PAUSE, m_ctl_BtnPause);
	DDX_Control(pDX, IDC_BTN_FULL, m_ctl_BtnFull);
	DDX_Control(pDX, IDC_BTN_CLOSE, m_ctl_BtnClose);
	DDX_Control(pDX, IDC_IMG_PICTURE4, m_ctl_Picture4);
	DDX_Control(pDX, IDC_IMG_PICTURE3, m_ctl_Picture3);
	DDX_Control(pDX, IDC_IMG_PICTURE2, m_ctl_Picture2);
	DDX_Control(pDX, IDC_IMG_PICTURE1, m_ctl_Picture1);
//	DDX_MonthCalCtrl(pDX, IDC_CTL_CALENDAR, m_SelectTime);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CCCTVFullRecDlg, CDialog)
	//{{AFX_MSG_MAP(CCCTVFullRecDlg)
	ON_MESSAGE(UM_SOCKET_RECEIVE, OnSocketReceive)
	ON_WM_DESTROY()
	ON_NOTIFY(MCN_SELECT, IDC_CTL_CALENDAR, OnSelectCtlCalendar)
	ON_BN_CLICKED(IDC_BTN_PLAY, OnBtnPlay)
	ON_BN_CLICKED(IDC_BTN_PAUSE, OnBtnPause)
	ON_BN_CLICKED(IDC_BTN_STOP, OnBtnStop)
	ON_BN_CLICKED(IDC_BTN_FULL, OnBtnFull)
	ON_BN_CLICKED(IDC_BTN_CLOSE, OnBtnClose)
	ON_WM_LBUTTONDOWN()
	ON_WM_TIMER()
	ON_WM_LBUTTONDBLCLK()
	ON_WM_CTLCOLOR()
	ON_NOTIFY(MCN_SELCHANGE, IDC_CTL_CALENDAR, OnSelchangeCtlCalendar)
	ON_MESSAGE(WM_CHANGE_SLIDER, OnChangeSlider)
	ON_MESSAGE(WM_SELECT_SLIDER, OnSelectSlider)
	ON_NOTIFY(NM_OUTOFMEMORY, IDC_PROGRESS1, OnOutofmemoryProgress1)
	ON_MESSAGE(WM_LBUTTONCLICK_TICK, OnLButtonClickTick)
	ON_MESSAGE(WM_MONTH_CLICK, OnMonthCommand)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CCCTVFullRecDlg message handlers

BOOL CCCTVFullRecDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	// TODO: Add extra initialization here

	theApp.pSocket->RegisterWnd(this->m_hWnd);

	m_SelectTime = CTime::GetCurrentTime();
	UpdateData(FALSE);

#if 1
	m_SelectDate.wYear = -1;
	m_SelectDate.wMonth = -1;
	m_SelectDate.wDay = -1;
	m_SelectDate.wDayOfWeek = -1;
	m_SelectDate.wHour = -1;
	m_SelectDate.wMinute = -1;
	m_SelectDate.wSecond = -1;
	m_SelectDate.wMilliseconds = 0;	
#else
//	m_SelectDate.wYear = m_SelectTime.GetYear();
//	m_SelectDate.wMonth = m_SelectTime.GetMonth();
//	m_SelectDate.wDay = m_SelectTime.GetDay();
//	m_SelectDate.wDayOfWeek = m_SelectTime.GetDayOfWeek();
//	m_SelectDate.wHour = 0;
//	m_SelectDate.wMinute = 0;
//	m_SelectDate.wSecond = 0;
//	m_SelectDate.wMilliseconds = 0;	
#endif

	RefreshControls();

	ControlSize();

	ModifyStyleEx(WS_EX_APPWINDOW, WS_EX_TOOLWINDOW, 0); // 작업표시줄에 안나오게

	m_nMaxRange = 60;	//86399;	//23:59:59

	m_pView1 = GetDlgItem(IDC_IMG_PICTURE1);
	m_pView2 = GetDlgItem(IDC_IMG_PICTURE2);
	m_pView3 = GetDlgItem(IDC_IMG_PICTURE3);
	m_pView4 = GetDlgItem(IDC_IMG_PICTURE4);

	/*
	CMainFrame* pMainFrm = (CMainFrame *)theApp.m_pMainWnd;
	CWnd * drawWnd[4] = {m_pView1, m_pView2, m_pView3, m_pView4};
	pMainFrm->m_ClientApi.SetPlaybackWindows(drawWnd);	
	*/

	RECT rect;
	rect.left = 21;
	rect.top = 480; 
	rect.right = 100;
	rect.bottom = 60;
	m_Calendar.Create(rect, this->m_hWnd);
	m_Calendar.SetRange(2000, 2050);
	m_Calendar.Expand(TRUE);
	m_Calendar.SetBgrColor(CALENDAR_BACKCOLOR);	

	BtnStatus(1);	//Stop	

	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CCCTVFullRecDlg::GetRecFilePeriod(int nMode)
{
	switch(nMode)
	{
	case 0:
		{
			m_recordFileInfo.nYear = m_SelectDate.wYear;
			m_recordFileInfo.nMonth = m_SelectDate.wMonth;

			memset(&m_HourZone, 0x00, sizeof m_HourZone);
			for(int i = 0; i < 24 ; i++)
			{
				m_HourZone[i] = 0;
				m_Slider_Hour.m_tickSch[0][i] = 0;	
			}
			
			memset(&m_MinuteZone, 0x00, sizeof m_MinuteZone);
			for(i = 0; i < 60 ; i++)
			{		
				m_MinuteZone[i] = 0;
				m_Slider_Min.m_tickSch[0][i] = 0;
			}
		}
		break;
	case 1:
		{
			m_recordFileInfo.nYear = m_SelectDate.wYear;
			m_recordFileInfo.nMonth = m_SelectDate.wMonth;
			m_recordFileInfo.nDay = m_SelectDate.wDay;
			
			memset(&m_HourZone, 0x00, sizeof m_HourZone);
			for(int i = 0; i < 24 ; i++)
			{
				m_HourZone[i] = 0;
				m_Slider_Hour.m_tickSch[0][i] = 0;	
			}
			
			memset(&m_MinuteZone, 0x00, sizeof m_MinuteZone);
			for(i = 0; i < 60 ; i++)
			{		
				m_MinuteZone[i] = 0;
				m_Slider_Min.m_tickSch[0][i] = 0;
			}
		}
		break;
	case 2:
		{
			m_recordFileInfo.nYear = m_SelectDate.wYear;
			m_recordFileInfo.nMonth = m_SelectDate.wMonth;
			m_recordFileInfo.nDay = m_SelectDate.wDay;
			m_recordFileInfo.nHour = m_SelectDate.wHour;
		}
		break;
	}
	

	BYTE extData[SOCKET_BUFFSIZE];
	memcpy(extData, &m_recordFileInfo, sizeof(RECORD_FILEINFO));

	PACKET_HEADER	bh;
	memset(&bh, 0x00, LEN_HEADER);
	bh.Start = START_MARK;
	bh.Command = 0xA3;				//녹화영상 기간 정보 조회
	bh.ClientID = sc.cid;
	bh.TerminalID = 0;
	bh.Param3[0] = nMode; 
	memcpy(bh.ErrorCode, "0000", 4); // Server Response TimeOut
	bh.ExtraDataLen = sizeof(RECORD_FILEINFO);
	bh.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&bh);
	bh.ExtraCheckSum = GetExtraCheckSum(extData, bh.ExtraDataLen);
	theApp.pSocket->SendPacket(bh, extData);
}

LRESULT CCCTVFullRecDlg::OnSocketReceive(BYTE* rcvBuf, long rcvLen)
{
	PACKET_HEADER ph;
	memcpy(&ph, (BYTE*)rcvBuf, LEN_HEADER);
	switch(ph.Command)
	{
	case 0xA3:
		{
		//	memcpy(&m_NVRBeginTime, &rcvBuf[LEN_HEADER], sizeof(SYSTEMTIME));
		//	memcpy(&m_NVREndTime, &rcvBuf[LEN_HEADER + sizeof(SYSTEMTIME)], sizeof(SYSTEMTIME)); 

			memcpy(&m_recordFileInfo, &rcvBuf[LEN_HEADER], ph.ExtraDataLen);		

			switch(ph.Param3[0])
			{
			case 0:	//날짜	
				{
					m_Calendar.SetPeriod(m_recordFileInfo.recDay);
					::SendMessage(m_Calendar.m_hWnd, WM_PAINT, 0, 0);
				}
				break;
			case 1:	//날짜 + 시간
				{
					SetHourTimeLine( m_recordFileInfo.recHour );
				}
				break;
			case 2:	//날짜 + 시간 + 분
				{
					SetMinuteTimeLine( m_recordFileInfo.recMinute );
				}
				break;
			}
		}
		break;
	}
	return 0L;
}


void CCCTVFullRecDlg::OnDestroy() 
{
	CDialog::OnDestroy();
	
	// TODO: Add your message handler code here
	theApp.pSocket->UnRegisterWnd(this->m_hWnd);
	m_backBrush.DeleteObject();
	m_TextBrush.DeleteObject();
	m_TimerBrush.DeleteObject();
	g_fPlaybackEnd = FALSE;
}

void CCCTVFullRecDlg::OnSelectCtlCalendar(NMHDR* pNMHDR, LRESULT* pResult) 
{
	// TODO: Add your control notification handler code here
	
	LPNMSELCHANGE pSelChange = reinterpret_cast<LPNMSELCHANGE>(pNMHDR);

	m_SelectDate = pSelChange->stSelStart;
	m_SelectDate.wHour = -1;
	m_SelectDate.wMinute = -1;
	m_SelectDate.wSecond = -1;

	GetRecFilePeriod(1);

	*pResult = 0;
}

void CCCTVFullRecDlg::OnBtnPlay() 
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
		if(CheckValidDate())
		{
			StartPlay();
		}
		else
		{
			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_NO_RECORDED_DATA));
		}
	}

}

void CCCTVFullRecDlg::OnBtnPause() 
{
	// TODO: Add your control notification handler code here
	if(m_bPause == FALSE)
	{
		m_bPause = TRUE;
		((CMainFrame *)theApp.m_pMainWnd)->m_ClientApi.PausePlayback();
		BtnStatus(2);
	}
}

void CCCTVFullRecDlg::OnBtnStop() 
{
	// TODO: Add your control notification handler code here
	if(m_bPlayback)
	{
		if(((CMainFrame *)theApp.m_pMainWnd)->m_ClientApi.StopPlayback())
		{
			KillTimer(PLAYRUNNING);
			m_bPlayback = FALSE;
			g_fPlaybackEnd = FALSE;
			m_nPlayValue = 0;
			BtnStatus(1);	//Stop
			//m_SelectDate.wHour = 0;
			//m_SelectDate.wMinute = 0;
			//m_SelectDate.wSecond = 0;
		//	SetSliderPosition(m_nPlayValue, TRUE);

			CString sTime;
			sTime.Format("%02d:%02d:%02d", 0, 0, 0);
			GetDlgItem(IDC_ST_TIMER)->SetWindowText(sTime);
			
			GetDlgItem(IDC_IMG_PICTURE1)->Invalidate();
			GetDlgItem(IDC_IMG_PICTURE2)->Invalidate();
			GetDlgItem(IDC_IMG_PICTURE3)->Invalidate();
			GetDlgItem(IDC_IMG_PICTURE4)->Invalidate();
		}
	}
}

void CCCTVFullRecDlg::OnBtnFull() 
{
	// TODO: Add your control notification handler code here

	if(m_bPlayback)
	{
		CCCTVFullScreenDlg dlg(2, m_SelectDate.wYear, m_SelectDate.wMonth, m_SelectDate.wDay, m_SelectDate.wHour, m_SelectDate.wMinute, m_SelectDate.wSecond, 15, m_nMaxRange - m_nPlayValue, this);
		dlg.DoModal();		//0: Live, 1:Rec
		
		if(m_bPlayback == TRUE && g_fPlaybackEnd == FALSE) // 전체화면 디스플레이중 m_bPlayback 값 변경 될수 있음
		{
//			CMainFrame* pMainFrm = (CMainFrame *)theApp.m_pMainWnd;
//			CWnd * drawWnd[4] = {m_pView1, m_pView2, m_pView3, m_pView4};
//			pMainFrm->m_ClientApi.ChangePlaybackWindows(drawWnd);	
		}
	#ifdef _DEBUG
//			((CMainFrame *)theApp.m_pMainWnd)->m_ClientApi.SetRecordTimeStampOn(TRUE, 2,210, COLORREF(RGB(255,0,127))); // 재생 시간 표시
	#endif
		}
}

void CCCTVFullRecDlg::OnBtnClose() 
{
	// TODO: Add your control notification handler code here

	OnBtnStop();
	CDialog::OnOK();
}

BOOL CCCTVFullRecDlg::CheckValidDate()
{
//	return TRUE;

#if 1	
	if(m_SelectDate.wHour < 0 || m_SelectDate.wHour > 24 || 
	   m_SelectDate.wMinute < 0 || m_SelectDate.wMinute > 60)
	{
		return FALSE;
	}

	for(int i = 0; i < 4; i++)		//채널
	{			
		if(m_recordFileInfo.recHour[i][m_SelectDate.wHour] == 1)
		{
			for(int j = 0; j < 4; j++)
			{
				if(m_recordFileInfo.recMinute[j][m_SelectDate.wMinute] == 1)
				{
					return TRUE;
				}
			}			
		}
	}
	


#else		
	FILETIME fTmBegin, fTmEnd, fTmSelect;

	SystemTimeToFileTime(&m_NVRBeginTime, &fTmBegin);
	SystemTimeToFileTime(&m_NVREndTime, &fTmEnd);
	SystemTimeToFileTime(&m_SelectDate, &fTmSelect);

	ULONGLONG *uValBegin, *uValEnd, *uValSelect;

	uValBegin = (ULONGLONG *)&fTmBegin;
	uValEnd = (ULONGLONG *)&fTmEnd;
	uValSelect = (ULONGLONG *)&fTmSelect;

	if( (*uValBegin <= *uValSelect) &&
		(*uValSelect <= *uValEnd) )
	{
		return TRUE;
	}
	else
	{
		return FALSE;
	}	
#endif

	return FALSE;
}

void CALLBACK CCCTVFullRecDlg::EndofPlaybackWrap()
{
	g_fPlaybackEnd = TRUE;
}

void CCCTVFullRecDlg::StartPlay()
{
	int idx = 0;
	while(!((CMainFrame *)theApp.m_pMainWnd)->m_ClientApi.IsConnected())
	{
		((CMainFrame *)theApp.m_pMainWnd)->m_ClientApi.Connect(sc.unisServerIP, sc.NvrSearchPort);
		GFSleep(50);
		if(++idx == 100) 
		{
			OutputDebugString("connect failed...\n\n");
			BtnStatus(1);	//Stop
			return; // 10회 반복
		}
	}

	
	/*
	if(m_bPlayback)
	{
		OnBtnStop();
		// 이미 재생 중이면 Stop
		//((CMainFrame *)theApp.m_pMainWnd)->m_ClientApi.StopPlayback();		
		GFSleep(500);
	}
	*/

	
	BYTE bPlay[4] = {1,1,1,1};
	BYTE pre[4] = {0, 0, 0, 0};

	((CMainFrame *)theApp.m_pMainWnd)->m_ClientApi.SetPreTimes(pre);
	
	BtnStatus(0);	//Loading
	//m_SelectDate.wSecond = 45;
	m_SelectDate.wSecond = 0;

	CMainFrame* pMainFrm = (CMainFrame *)theApp.m_pMainWnd;
	CWnd * drawWnd[4] = {m_pView1, m_pView2, m_pView3, m_pView4};
	pMainFrm->m_ClientApi.SetPlaybackWindows(drawWnd);
	

#if 1	//2014/10/08 임시테스트
	
	int nCount = 0;
	int nRet = 0;
	while(nCount < 3)
	{
		nRet = ((CMainFrame *)theApp.m_pMainWnd)->m_ClientApi.Playback(bPlay, m_SelectDate, (m_nMaxRange - m_nPlayValue) * 60, EndofPlaybackWrap);
		if(nRet == 1)
		{
			CMainFrame* pMainFrm = (CMainFrame *)theApp.m_pMainWnd;
			pMainFrm->m_ClientApi.SetOSD(2, 0, 0, 10, 10, "CH 1", COLORREF(RGB(0, 183, 0)));
			pMainFrm->m_ClientApi.SetOSD(2, 1, 0, 10, 10, "CH 2", COLORREF(RGB(0, 183, 0)));
			pMainFrm->m_ClientApi.SetOSD(2, 2, 0, 10, 10, "CH 3", COLORREF(RGB(0, 183, 0)));
			pMainFrm->m_ClientApi.SetOSD(2, 3, 0, 10, 10, "CH 4", COLORREF(RGB(0, 183, 0)));
			
			//m_nSecond = 45;
			m_nSecond = 0;
			OutputDebugString("play back end ...\n\n");
			GetDlgItem(IDC_ST_STATUS)->SetWindowText(theApp.multiLang->GetTextItem(TDS_PLAYING));
			m_bPlayback = TRUE;
			g_fPlaybackEnd = FALSE;
			m_nPlayValue = m_SelectDate.wMinute;
			BtnStatus(3);	//Play
#ifdef _DEBUG
			((CMainFrame *)theApp.m_pMainWnd)->m_ClientApi.SetRecordTimeStampOn(TRUE, 2,210, COLORREF(RGB(255,0,127))); // 재생 시간 표시
#endif
			SetTimer(PLAYRUNNING, 1000, NULL);
			break;
		}
		else if(nRet == -1)
		{	
			BtnStatus(1);	//Stop
			message_output("Play back Return is [-1]!\n");
			//GetDlgItem(IDC_ST_STATUS)->SetWindowText(theApp.multiLang->GetTextItem(TDS_MSG_CREATE_IMAGEDB));
			nCount++;
			Sleep(200);
			continue;
		}
		else if(nRet == -2)
		{		
			BtnStatus(1);	//Stop
			GetDlgItem(IDC_ST_STATUS)->SetWindowText(theApp.multiLang->GetTextItem(TDS_NO_RECORDED_DATA));
			break;
		}
		else
		{ // if -1 then no db.. if -2 then no record
			GetDlgItem(IDC_ST_STATUS)->SetWindowText(theApp.multiLang->GetTextItem(TDS_PLAYFAIL));
			BtnStatus(1);	//Stop
		}
	}
#else
	int nRet = ((CMainFrame *)theApp.m_pMainWnd)->m_ClientApi.Playback(bPlay, m_SelectDate, (m_nMaxRange - m_nPlayValue) * 60, EndofPlaybackWrap);
	if(nRet == 1)
	{
		CMainFrame* pMainFrm = (CMainFrame *)theApp.m_pMainWnd;
		pMainFrm->m_ClientApi.SetOSD(2, 0, 0, 10, 10, "CH 1", COLORREF(RGB(0, 183, 0)));
		pMainFrm->m_ClientApi.SetOSD(2, 1, 0, 10, 10, "CH 2", COLORREF(RGB(0, 183, 0)));
		pMainFrm->m_ClientApi.SetOSD(2, 2, 0, 10, 10, "CH 3", COLORREF(RGB(0, 183, 0)));
		pMainFrm->m_ClientApi.SetOSD(2, 3, 0, 10, 10, "CH 4", COLORREF(RGB(0, 183, 0)));

		//m_nSecond = 45;
		m_nSecond = 0;
		OutputDebugString("play back end ...\n\n");
		GetDlgItem(IDC_ST_STATUS)->SetWindowText(theApp.multiLang->GetTextItem(TDS_PLAYING));
		m_bPlayback = TRUE;
		g_fPlaybackEnd = FALSE;
		m_nPlayValue = m_SelectDate.wMinute;
		BtnStatus(3);	//Play
#ifdef _DEBUG
		((CMainFrame *)theApp.m_pMainWnd)->m_ClientApi.SetRecordTimeStampOn(TRUE, 2,210, COLORREF(RGB(255,0,127))); // 재생 시간 표시
#endif
		SetTimer(PLAYRUNNING, 1000, NULL);
	}
	else if(nRet == -1)
	{	
		BtnStatus(1);	//Stop
		GetDlgItem(IDC_ST_STATUS)->SetWindowText(theApp.multiLang->GetTextItem(TDS_MSG_CREATE_IMAGEDB));
	}
	else if(nRet == -2)
	{		
		BtnStatus(1);	//Stop
		GetDlgItem(IDC_ST_STATUS)->SetWindowText(theApp.multiLang->GetTextItem(TDS_NO_RECORDED_DATA));
	}
	else
	{ // if -1 then no db.. if -2 then no record
		GetDlgItem(IDC_ST_STATUS)->SetWindowText(theApp.multiLang->GetTextItem(TDS_PLAYFAIL));
		BtnStatus(1);	//Stop
	}
#endif
}

void CCCTVFullRecDlg::OnLButtonDown(UINT nFlags, CPoint point) 
{
	// TODO: Add your message handler code here and/or call default 
	
	int nTopbarHeight = 21;
	int nLeftbarWidth = 21;
	int nRightbarWidth = 20;
	int nScreenWidth = 800;
	int nScreenWidthGap = 3;
	int nScreenHeightGap = 3;
	int nScreenHeight = 450;
	int nLeftBottomWidth = 154;
	int nCenterBottomWidth = 298;
	int nRightBottomWidth = 114;
	int nBottomHeight = 200;
	int nCalendarWidth = 200;
	int nCalendarHeight = 150;

	
#if 0	//hwang: 
	//Progress1
	if( point.x >= nLeftbarWidth + nCalendarWidth + 26 && point.x <= nLeftbarWidth + nCalendarWidth + 26 + 480 &&
	    point.y >= nTopbarHeight + nScreenHeight + 57 && point.y <= nTopbarHeight + nScreenHeight + 57 + 25)
	{
		 
		int pos = (point.x - (nLeftbarWidth + nCalendarWidth + 26)) * 24/480;
	
		BOOL bFind = FALSE;
		//for(int i = 0; i < m_Slider_Hour.m_count; i++)
		for(int i = 0; i < m_Slider_Hour.m_nSchCount; i++)
		{
			if(m_HourZone[i*5 + 1] == (BYTE)pos)
			{				
				bFind = TRUE;
				break;
			}
		}

		if(bFind)
		{
			if(m_bPlayback)
			{
				OnBtnStop();
			}

			m_SelectDate.wHour = pos;

			CString sTime;
			sTime.Format("%02d:%02d:%02d", m_SelectDate.wHour, 0, 0);
			GetDlgItem(IDC_ST_TIMER)->SetWindowText(sTime);

			GetRecFilePeriod(2);
		}
	}
	
	else if( point.x >= nLeftbarWidth + nCalendarWidth + 26 && point.x <= nLeftbarWidth + nCalendarWidth + 26 + 480 &&
		point.y >= nTopbarHeight + nScreenHeight + 108 && point.y <= nTopbarHeight + nScreenHeight + 108 + 25 )
	{
		int pos = (point.x - (nLeftbarWidth + nCalendarWidth + 26)) * 60/480;
		BOOL bFind = FALSE;

		int min = 0, max = 0;
//		for(int i = 0; i < m_Slider_Min.m_count; i++)
		for(int i = 0; i < m_Slider_Min.m_nSchCount; i++)
		{
			min = m_MinuteZone[i*3 + 1];
			max = m_MinuteZone[i*3 + 2];
			if(min <= pos && max >= pos)
			{
				bFind = TRUE;
				break;
			}			
		}
		
		if(bFind)
		{
			m_SelectDate.wMinute = pos;

			m_SelectDate.wSecond = 0;
			//m_SelectDate.wSecond = 45;
			
			m_ctl_BtnPlay.EnableWindow(TRUE);

			CString sTime;
			sTime.Format("%02d:%02d:%02d", m_SelectDate.wHour, m_SelectDate.wMinute, m_SelectDate.wSecond);
			GetDlgItem(IDC_ST_TIMER)->SetWindowText(sTime);
			m_nMaxRange = max;
			m_nPlayValue = pos;			
			if(m_bPlayback)
			{
				if(((CMainFrame *)theApp.m_pMainWnd)->m_ClientApi.StopPlayback())
				{
					KillTimer(PLAYRUNNING);
					//			m_bPlayback = FALSE;
					g_fPlaybackEnd = FALSE;
					//			m_nPlayValue = 0;
					//			BtnStatus(1);	//Stop
				}
			}	
			
			StartPlay();
		}
	}
	else
	{
		PostMessage(WM_NCLBUTTONDOWN, HTCAPTION, MAKELPARAM(point.x,point.y));
	}
#else

	PostMessage(WM_NCLBUTTONDOWN, HTCAPTION, MAKELPARAM(point.x,point.y));


#endif

	CDialog::OnLButtonDown(nFlags, point);
}

void CCCTVFullRecDlg::BtnStatus(int nStatus)
{
	switch(nStatus)
	{
	case 0:		//Loading
		GetDlgItem(IDC_ST_STATUS)->SetWindowText(theApp.multiLang->GetTextItem(TDS_LOADING));
		m_ctl_BtnFull.EnableWindow(FALSE);
		m_ctl_BtnClose.EnableWindow(FALSE);
		m_ctl_BtnPlay.EnableWindow(FALSE);
		m_ctl_BtnPause.EnableWindow(FALSE);
		m_ctl_BtnStop.EnableWindow(FALSE);
//		GetDlgItem(IDC_ED_HOUR)->EnableWindow(TRUE);
//		GetDlgItem(IDC_ED_MIN)->EnableWindow(TRUE);
//		GetDlgItem(IDC_ED_SEC)->EnableWindow(TRUE);
		break;
	case 1:		//Stop
		GetDlgItem(IDC_ST_STATUS)->SetWindowText(theApp.multiLang->GetTextItem(TDS_STOPPED));
		m_ctl_BtnFull.EnableWindow(TRUE);
		m_ctl_BtnClose.EnableWindow(TRUE);
		m_ctl_BtnPlay.EnableWindow(TRUE);
		m_ctl_BtnPause.EnableWindow(FALSE);
		m_ctl_BtnStop.EnableWindow(FALSE);
//		GetDlgItem(IDC_ED_HOUR)->EnableWindow(TRUE);
//		GetDlgItem(IDC_ED_MIN)->EnableWindow(TRUE);
//		GetDlgItem(IDC_ED_SEC)->EnableWindow(TRUE);
		break;
	case 2:		//Pause
		GetDlgItem(IDC_ST_STATUS)->SetWindowText(theApp.multiLang->GetTextItem(TDS_PAUSED));
		m_ctl_BtnFull.EnableWindow(TRUE);
		m_ctl_BtnClose.EnableWindow(TRUE);
		m_ctl_BtnPlay.EnableWindow(TRUE);
		m_ctl_BtnPause.EnableWindow(FALSE);
		m_ctl_BtnStop.EnableWindow(TRUE);
//		GetDlgItem(IDC_ED_HOUR)->EnableWindow(TRUE);
//		GetDlgItem(IDC_ED_MIN)->EnableWindow(TRUE);
//		GetDlgItem(IDC_ED_SEC)->EnableWindow(TRUE);
		break;
	case 3:		//Play
		GetDlgItem(IDC_ST_STATUS)->SetWindowText(theApp.multiLang->GetTextItem(TDS_PLAYING));
		m_ctl_BtnFull.EnableWindow(TRUE);
		m_ctl_BtnClose.EnableWindow(TRUE);
		m_ctl_BtnPlay.EnableWindow(FALSE);
		m_ctl_BtnPause.EnableWindow(TRUE);
		m_ctl_BtnStop.EnableWindow(TRUE);
//		GetDlgItem(IDC_ED_HOUR)->EnableWindow(FALSE);
//		GetDlgItem(IDC_ED_MIN)->EnableWindow(FALSE);
//		GetDlgItem(IDC_ED_SEC)->EnableWindow(FALSE);
		break;
	}
}

void CCCTVFullRecDlg::OnTimer(UINT nIDEvent) 
{
	// TODO: Add your message handler code here and/or call default
	
	switch(nIDEvent)
	{
	case PLAYRUNNING:
		{
			if(m_nPlayValue <= m_nMaxRange)
			{
				if(m_bPause == FALSE)
				{					
#if 1
					m_nSecond++;
					if(m_nSecond >= 60)
					{
						m_nPlayValue++;
						if(m_nPlayValue >= 60)
						{
							OnBtnStop();
						}
						else
						{
							m_Slider_Min.SetTickFocus(0, m_nPlayValue, FALSE);
							m_nSecond = 0;
						}
					}
					int nHour = m_SelectDate.wHour;
					int nMin = m_nPlayValue;
					int nSec = m_nSecond;					
#else
					m_nSecond++;
					if(m_nSecond >= 60)
					{
						m_nPlayValue++;
						m_nSecond = 0;
					}
					int nHour = m_nPlayValue / 60;
					int nMin = m_nPlayValue % 60;
					int nSec = m_nSecond;
#endif
					CString sTime;
					sTime.Format("%02d:%02d:%02d", nHour, nMin, nSec);
					GetDlgItem(IDC_ST_TIMER)->SetWindowText(sTime);
				}
			}
			else
			{
				KillTimer(nIDEvent);
				OnBtnStop();
			}

			if(g_fPlaybackEnd == TRUE)
			{
				KillTimer(nIDEvent);
				OnBtnStop();
			}
		}
		break;
	}
	CDialog::OnTimer(nIDEvent);
}

void CCCTVFullRecDlg::OnLButtonDblClk(UINT nFlags, CPoint point) 
{
	// TODO: Add your message handler code here and/or call default
	

	int nTopbarHeight = 21;
	int nLeftbarWidth = 21;
	int nRightbarWidth = 20;
	int nScreenWidth = 800;
	int nScreenWidthGap = 3;
	int nScreenHeightGap = 3;
	int nScreenHeight = 450;
	int nLeftBottomWidth = 154;
	int nCenterBottomWidth = 298;
	int nRightBottomWidth = 114;
	int nBottomHeight = 200;
	int nCalendarWidth = 200;
	int nCalendarHeight = 150;

	CRect rcClient;
	GetClientRect(&rcClient);

	
	if(m_nExpandChannel == 0)
	{
		if( (point.x >= nLeftbarWidth) && (point.x <= nLeftbarWidth + nScreenWidth/2 ) && (point.y >= nTopbarHeight) && (point.y <= nScreenHeight/2 + nTopbarHeight) )		//ch1
		{			
			m_nExpandChannel = 1;
			m_ctl_Picture1.MoveWindow(nLeftbarWidth, nTopbarHeight, nScreenWidth + nScreenWidthGap, nScreenHeight + nScreenHeightGap);
			m_ctl_Picture2.ShowWindow(SW_HIDE);
			m_ctl_Picture3.ShowWindow(SW_HIDE);
			m_ctl_Picture4.ShowWindow(SW_HIDE);
		}
		else if( (point.x >= nLeftbarWidth + nScreenWidth/2) && (point.x <= nTopbarHeight + nScreenWidth) && (point.y >= nTopbarHeight) && (point.y <= nScreenHeight/2 + nTopbarHeight) )		//ch2
		{
			m_nExpandChannel = 2;
			m_ctl_Picture1.ShowWindow(SW_HIDE);
			m_ctl_Picture2.MoveWindow(nLeftbarWidth, nTopbarHeight, nScreenWidth + nScreenWidthGap, nScreenHeight + nScreenHeightGap);
			m_ctl_Picture3.ShowWindow(SW_HIDE);
			m_ctl_Picture4.ShowWindow(SW_HIDE);
		}
		else if( (point.x >= nLeftbarWidth) && (point.x <= nScreenWidth/2 + nLeftbarWidth) && (point.y >= nTopbarHeight + nScreenHeight/2) && (point.y <= nScreenHeight + nTopbarHeight) )	//ch3
		{
			m_nExpandChannel = 3;
			m_ctl_Picture1.ShowWindow(SW_HIDE);
			m_ctl_Picture2.ShowWindow(SW_HIDE);
			m_ctl_Picture3.MoveWindow(nLeftbarWidth, nTopbarHeight, nScreenWidth + nScreenWidthGap, nScreenHeight + nScreenHeightGap);
			m_ctl_Picture4.ShowWindow(SW_HIDE);
		}
		else if( (point.x >= nLeftbarWidth + nScreenWidth/2) && (point.x <= nLeftbarWidth + nScreenWidth) && (point.y >= nTopbarHeight + nScreenHeight/2) && (point.y <= nScreenHeight + nTopbarHeight) )	//ch4
		{
			m_nExpandChannel = 4;
			m_ctl_Picture1.ShowWindow(SW_HIDE);
			m_ctl_Picture2.ShowWindow(SW_HIDE);
			m_ctl_Picture3.ShowWindow(SW_HIDE);
			m_ctl_Picture4.MoveWindow(nLeftbarWidth, nTopbarHeight, nScreenWidth + nScreenWidthGap, nScreenHeight + nScreenHeightGap);
		}
#ifdef _DEBUG
		((CMainFrame *)theApp.m_pMainWnd)->m_ClientApi.SetRecordTimeStampOn(TRUE, 2,435, COLORREF(RGB(255,0,127))); // 재생 시간 표시
#endif
	}
	else
	{
		//CCTV Viewer
		m_ctl_Picture1.ShowWindow(SW_SHOW);
		m_ctl_Picture2.ShowWindow(SW_SHOW);
		m_ctl_Picture3.ShowWindow(SW_SHOW);
		m_ctl_Picture4.ShowWindow(SW_SHOW);

//		m_ctl_Picture1.MoveWindow(nLeftbarWidth, nTopbarHeight, nScreenWidth/2, nScreenHeight/2);
//		m_ctl_Picture2.MoveWindow(nLeftbarWidth + nScreenWidth/2, nTopbarHeight, nScreenWidth/2, nScreenHeight/2);
//		m_ctl_Picture3.MoveWindow(nLeftbarWidth, nTopbarHeight + nScreenHeight/2, nScreenWidth/2, nScreenHeight/2);
		//		m_ctl_Picture4.MoveWindow(nLeftbarWidth + nScreenWidth/2, nTopbarHeight + nScreenHeight/2, nScreenWidth/2, nScreenHeight/2);				
		GetDlgItem(IDC_IMG_PICTURE1)->MoveWindow(nLeftbarWidth, nTopbarHeight, nScreenWidth/2, nScreenHeight/2);
		GetDlgItem(IDC_IMG_PICTURE2)->MoveWindow(nLeftbarWidth + nScreenWidth/2 + nScreenWidthGap, nTopbarHeight, nScreenWidth/2, nScreenHeight/2);
		GetDlgItem(IDC_IMG_PICTURE3)->MoveWindow(nLeftbarWidth, nTopbarHeight + nScreenHeight/2 + nScreenHeightGap, nScreenWidth/2, nScreenHeight/2);
		GetDlgItem(IDC_IMG_PICTURE4)->MoveWindow(nLeftbarWidth + nScreenWidth/2 + nScreenWidthGap, nTopbarHeight + nScreenHeight/2 + nScreenHeightGap, nScreenWidth/2, nScreenHeight/2);


		m_nExpandChannel = 0;

#ifdef _DEBUG
		((CMainFrame *)theApp.m_pMainWnd)->m_ClientApi.SetRecordTimeStampOn(TRUE, 2,210, COLORREF(RGB(255,0,127))); // 재생 시간 표시
#endif
	}

	((CMainFrame *)theApp.m_pMainWnd)->m_ClientApi.UpdateScreenSize();

	CDialog::OnLButtonDblClk(nFlags, point);
}

void CCCTVFullRecDlg::ControlSize()
{
	int nTopbarHeight = 21;
	int nLeftbarWidth = 21;
	int nRightbarWidth = 20;
	int nScreenWidth = 800;
	int nScreenWidthGap = 3;
	int nScreenHeightGap = 3;
	int nScreenHeight = 450;
	int nLeftBottomWidth = 154;
	int nCenterBottomWidth = 298;
	int nRightBottomWidth = 114;
	int nBottomHeight = 200;
	int nCalendarWidth = 200;
	int nCalendarHeight = 150;

	int nTotalWidth = nLeftbarWidth + nScreenWidth + nRightbarWidth + nScreenWidthGap;

	MoveWindow(0, 0, nTotalWidth, nTopbarHeight + nScreenHeight + nScreenHeightGap*2 + nBottomHeight);

	

	CenterWindow(this->GetParent());

	GetDlgItem(IDC_IMG_TOPBAR)->MoveWindow(0, 0, nLeftbarWidth + nScreenWidth + nRightbarWidth + nScreenWidthGap, nTopbarHeight);
	GetDlgItem(IDC_IMG_LEFTBAR)->MoveWindow(0, 0, nLeftbarWidth, 504);
	GetDlgItem(IDC_IMG_RIGHTBAR)->MoveWindow(nLeftbarWidth + nScreenWidth + nScreenWidthGap, 0, nRightbarWidth, 504);
	GetDlgItem(IDC_IMG_LEFTBOTTOM)->MoveWindow(0, nTopbarHeight + nScreenHeight + nScreenHeightGap*2, nLeftbarWidth, 197); 
	GetDlgItem(IDC_IMG_BOTTOMBAR)->MoveWindow(257, nTopbarHeight + nScreenHeight + nScreenHeightGap*2, nLeftbarWidth + nScreenWidth + nRightbarWidth + nScreenWidthGap - 257, nBottomHeight);

	//Viewer
	GetDlgItem(IDC_IMG_PICTURE1)->MoveWindow(nLeftbarWidth, nTopbarHeight, nScreenWidth/2, nScreenHeight/2);
	GetDlgItem(IDC_IMG_PICTURE2)->MoveWindow(nLeftbarWidth + nScreenWidth/2 + nScreenWidthGap, nTopbarHeight, nScreenWidth/2, nScreenHeight/2);
	GetDlgItem(IDC_IMG_PICTURE3)->MoveWindow(nLeftbarWidth, nTopbarHeight + nScreenHeight/2 + nScreenHeightGap, nScreenWidth/2, nScreenHeight/2);
	GetDlgItem(IDC_IMG_PICTURE4)->MoveWindow(nLeftbarWidth + nScreenWidth/2 + nScreenWidthGap, nTopbarHeight + nScreenHeight/2 + nScreenHeightGap, nScreenWidth/2, nScreenHeight/2);

	//달력
//	GetDlgItem(IDC_CTL_CALENDAR)->MoveWindow(nLeftbarWidth, nTopbarHeight + nScreenHeight + 30, nCalendarWidth, nCalendarHeight);

	//상태텍스트
//	GetDlgItem(IDC_IMG_STATUS)->MoveWindow(nLeftbarWidth, nTopbarHeight + nScreenHeight + nScreenHeightGap, 805, 22);
	//GetDlgItem(IDC_ST_STATUS)->MoveWindow(805 - 130, nTopbarHeight + nScreenHeight + nScreenHeightGap + 2, 150, 20);
	GetDlgItem(IDC_ST_STATUS)->MoveWindow(nLeftbarWidth + 215, nTopbarHeight + nScreenHeight + nScreenHeightGap*2 + 2 , (nTotalWidth/2 - (nLeftbarWidth + 215))*2 , 20);
	//슬라이더	
	GetDlgItem(IDC_IMG_TIMEBAR)->MoveWindow(nLeftbarWidth + nCalendarWidth + 15, nTopbarHeight + nScreenHeight + nScreenHeightGap + 25, 588, 157);
	GetDlgItem(IDC_PROGRESS1)->MoveWindow(nLeftbarWidth + nCalendarWidth + 70, nTopbarHeight + nScreenHeight + 57, 565, 25);
	GetDlgItem(IDC_PROGRESS2)->MoveWindow(nLeftbarWidth + nCalendarWidth + 70, nTopbarHeight + nScreenHeight + 108, 565, 25);
	//GetDlgItem(IDC_IMG_SLIDER)->MoveWindow(nLeftbarWidth + nCalendarWidth + 70, nTopbarHeight + nScreenHeight + 120, 504, 25);

	//타이머
	GetDlgItem(IDC_ST_TIMER)->MoveWindow(nLeftbarWidth + nCalendarWidth + 26 +  72, nTopbarHeight + nScreenHeight + 156, 65, 12);


	//버튼
	int nBtnLeft = 850 / 2 + 138;
	int nBtnGap = 15;
	int nBtnWidth = 29;
	int nBtnHeight = 29;
	m_ctl_BtnPlay.MoveWindow(nBtnLeft + nBtnWidth*0 + nBtnGap*0, nTopbarHeight + nScreenHeight + 148, nBtnWidth, nBtnHeight);
	m_ctl_BtnPause.MoveWindow(nBtnLeft + nBtnWidth*1 + nBtnGap*1, nTopbarHeight + nScreenHeight + 148, nBtnWidth, nBtnHeight);
	m_ctl_BtnStop.MoveWindow(nBtnLeft + nBtnWidth*2 + nBtnGap*2, nTopbarHeight + nScreenHeight + 148, nBtnWidth, nBtnHeight);
	m_ctl_BtnFull.MoveWindow(nBtnLeft + nBtnWidth*3 + nBtnGap*3, nTopbarHeight + nScreenHeight + 148, nBtnWidth, nBtnHeight);
	m_ctl_BtnClose.MoveWindow(nBtnLeft + nBtnWidth*4 + nBtnGap*4, nTopbarHeight + nScreenHeight + 148, nBtnWidth, nBtnHeight);

	//시간표시
	int nHourStartX = nLeftbarWidth + nCalendarWidth + 65;
	int nHourStartY = nTopbarHeight + nScreenHeight + 57 - 17;
	int nHourInterval = 20;
	
	GetDlgItem(IDC_ST_HOUR0)->MoveWindow(nHourStartX + nHourInterval*0, nHourStartY, 15, 15);
	GetDlgItem(IDC_ST_HOUR1)->MoveWindow(nHourStartX + nHourInterval*1, nHourStartY, 15, 15);
	GetDlgItem(IDC_ST_HOUR2)->MoveWindow(nHourStartX + nHourInterval*2, nHourStartY, 15, 15);
	GetDlgItem(IDC_ST_HOUR3)->MoveWindow(nHourStartX + nHourInterval*3, nHourStartY, 15, 15);
	GetDlgItem(IDC_ST_HOUR4)->MoveWindow(nHourStartX + nHourInterval*4, nHourStartY, 15, 15);
	GetDlgItem(IDC_ST_HOUR5)->MoveWindow(nHourStartX + nHourInterval*5, nHourStartY, 15, 15);
	GetDlgItem(IDC_ST_HOUR6)->MoveWindow(nHourStartX + nHourInterval*6, nHourStartY, 15, 15);
	GetDlgItem(IDC_ST_HOUR7)->MoveWindow(nHourStartX + nHourInterval*7, nHourStartY, 15, 15);
	GetDlgItem(IDC_ST_HOUR8)->MoveWindow(nHourStartX + nHourInterval*8, nHourStartY, 15, 15);
	GetDlgItem(IDC_ST_HOUR9)->MoveWindow(nHourStartX + nHourInterval*9, nHourStartY, 15, 15);
	GetDlgItem(IDC_ST_HOUR10)->MoveWindow(nHourStartX + nHourInterval*10, nHourStartY, 15, 15);
	GetDlgItem(IDC_ST_HOUR11)->MoveWindow(nHourStartX + nHourInterval*11, nHourStartY, 15, 15);
	GetDlgItem(IDC_ST_HOUR12)->MoveWindow(nHourStartX + nHourInterval*12, nHourStartY, 15, 15);
	GetDlgItem(IDC_ST_HOUR13)->MoveWindow(nHourStartX + nHourInterval*13, nHourStartY, 15, 15);
	GetDlgItem(IDC_ST_HOUR14)->MoveWindow(nHourStartX + nHourInterval*14, nHourStartY, 15, 15);
	GetDlgItem(IDC_ST_HOUR15)->MoveWindow(nHourStartX + nHourInterval*15, nHourStartY, 15, 15);
	GetDlgItem(IDC_ST_HOUR16)->MoveWindow(nHourStartX + nHourInterval*16, nHourStartY, 15, 15);
	GetDlgItem(IDC_ST_HOUR17)->MoveWindow(nHourStartX + nHourInterval*17, nHourStartY, 15, 15);
	GetDlgItem(IDC_ST_HOUR18)->MoveWindow(nHourStartX + nHourInterval*18, nHourStartY, 15, 15);
	GetDlgItem(IDC_ST_HOUR19)->MoveWindow(nHourStartX + nHourInterval*19, nHourStartY, 15, 15);
	GetDlgItem(IDC_ST_HOUR20)->MoveWindow(nHourStartX + nHourInterval*20, nHourStartY, 15, 15);
	GetDlgItem(IDC_ST_HOUR21)->MoveWindow(nHourStartX + nHourInterval*21, nHourStartY, 15, 15);
	GetDlgItem(IDC_ST_HOUR22)->MoveWindow(nHourStartX + nHourInterval*22, nHourStartY, 15, 15);
	GetDlgItem(IDC_ST_HOUR23)->MoveWindow(nHourStartX + nHourInterval*23, nHourStartY, 15, 15);
	GetDlgItem(IDC_ST_HOUR24)->MoveWindow(nHourStartX + nHourInterval*24, nHourStartY, 15, 15);

	//분 바
	int nMinStartX = nLeftbarWidth + nCalendarWidth + 65;
	int nMinStartY = nTopbarHeight + nScreenHeight + 57 + 35;
	int nMinInterval = 40;
	GetDlgItem(IDC_ST_MIN0)->MoveWindow(nMinStartX + nMinInterval*0, nMinStartY, 15, 15);
	GetDlgItem(IDC_ST_MIN5)->MoveWindow(nMinStartX + nMinInterval*1, nMinStartY, 15, 15);
	GetDlgItem(IDC_ST_MIN10)->MoveWindow(nMinStartX + nMinInterval*2, nMinStartY, 15, 15);
	GetDlgItem(IDC_ST_MIN15)->MoveWindow(nMinStartX + nMinInterval*3, nMinStartY, 15, 15);
	GetDlgItem(IDC_ST_MIN20)->MoveWindow(nMinStartX + nMinInterval*4, nMinStartY, 15, 15);
	GetDlgItem(IDC_ST_MIN25)->MoveWindow(nMinStartX + nMinInterval*5, nMinStartY, 15, 15);
	GetDlgItem(IDC_ST_MIN30)->MoveWindow(nMinStartX + nMinInterval*6, nMinStartY, 15, 15);
	GetDlgItem(IDC_ST_MIN35)->MoveWindow(nMinStartX + nMinInterval*7, nMinStartY, 15, 15);
	GetDlgItem(IDC_ST_MIN40)->MoveWindow(nMinStartX + nMinInterval*8, nMinStartY, 15, 15);
	GetDlgItem(IDC_ST_MIN45)->MoveWindow(nMinStartX + nMinInterval*9, nMinStartY, 15, 15);
	GetDlgItem(IDC_ST_MIN50)->MoveWindow(nMinStartX + nMinInterval*10, nMinStartY, 15, 15);
	GetDlgItem(IDC_ST_MIN55)->MoveWindow(nMinStartX + nMinInterval*11, nMinStartY, 15, 15);
	GetDlgItem(IDC_ST_MIN60)->MoveWindow(nMinStartX + nMinInterval*12, nMinStartY, 15, 15);
}

void CCCTVFullRecDlg::RefreshControls()
{
	m_backBrush.CreateSolidBrush(RGB(0, 0, 0));
	m_TextBrush.CreateSolidBrush(RGB(45, 45, 45));
	m_TimerBrush.CreateSolidBrush(RGB(33, 33, 33));

	m_ctl_BtnPlay.LoadBitmap(IDB_FULLREC_PLAY);
	m_ctl_BtnPause.LoadBitmap(IDB_FULLREC_PAUSE);
	m_ctl_BtnStop.LoadBitmap(IDB_FULLREC_STOP);
	m_ctl_BtnFull.LoadBitmap(IDB_FULLREC_FULL);
	m_ctl_BtnClose.LoadBitmap(IDB_FULLREC_EXIT);

	SetSliderPosition(0, TRUE);

	m_ctl_BtnPlay.EnableWindow(FALSE);

	COLORREF logRgb, schRgb, focusRgb;
	logRgb = RGB(213,213,213);
	schRgb = RGB(92,209,229);
	//focusRgb = RGB(255,167,167);
	focusRgb = RGB(255,90,90);

	//m_Slider_Hour.SetResizeEnable(TRUE);
	int nWidth = 480;
	int nHeight = 25;
	int nTopbarHeight = 21;
	int nLeftbarWidth = 21;
	int nCalendarWidth = 200;
	int nScreenHeight = 450;	
	
	m_Slider_Hour.SetTick(1, 24, &logRgb, &schRgb, &focusRgb, nLeftbarWidth + nCalendarWidth + 26, nTopbarHeight + nScreenHeight + 57, nWidth, nHeight);
	m_Slider_Hour.SetTickEnable(TRUE);
	m_Slider_Min.SetTick(1, 60, &logRgb, &schRgb, &focusRgb, nLeftbarWidth + nCalendarWidth + 26, nTopbarHeight + nScreenHeight + 108, nWidth, nHeight);
	m_Slider_Min.SetTickEnable(TRUE);

	GetDlgItem(IDC_IMG_STATUS)->ShowWindow(SW_HIDE);


	CTime time = CTime::GetCurrentTime();
	m_SelectDate.wYear = time.GetYear();
	m_SelectDate.wMonth = time.GetMonth();
	m_SelectDate.wDay = time.GetDay();
	GetRecFilePeriod(0);
	GetRecFilePeriod(1);
}

HBRUSH CCCTVFullRecDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);

	if(nCtlColor == CTLCOLOR_STATIC)
	{
		if(pWnd->m_hWnd == GetDlgItem(IDC_ST_TIMER)->m_hWnd)
		{
			pDC->SetBkMode(TRANSPARENT);				
			pDC->SetTextColor(RGB(255, 255, 255));
			return m_TimerBrush;
		}
		else
		{
			pDC->SetBkMode(TRANSPARENT);				
			pDC->SetTextColor(RGB(255, 255, 255));
			return m_TextBrush;
		}
	}
	else
	{			
		pDC->SetBkMode(TRANSPARENT);	
		return m_backBrush;
	}
	// TODO: Change any attributes of the DC here
	
	// TODO: Return a different brush if the default is not desired
	return hbr;
}

void CCCTVFullRecDlg::SetSliderPosition(int nValue, BOOL bApply)
{
#if 1
	int nHour = nValue / 60;
	int nMin = nValue % 60;
	int nSec = 0;
#else
	int nHour = nValue / 3600;
	int nMin = (nValue % 3600) / 60;
	int nSec = (nValue % 3600) % 60;
#endif
	CString tmpTime;
	tmpTime.Format("%02d:%02d:%02d", nHour, nMin, nSec);
	GetDlgItem(IDC_ST_TIMER)->SetWindowText(tmpTime);
//	GetDlgItem(IDC_ED_HOUR)->SetWindowText(tmpTime.Mid(0, 2));
//	GetDlgItem(IDC_ED_MIN)->SetWindowText(tmpTime.Mid(2, 2));
//	GetDlgItem(IDC_ED_SEC)->SetWindowText(tmpTime.Mid(4, 2));

	if(bApply)
	{
		m_SelectDate.wHour = nHour;
		m_SelectDate.wMinute = nMin;
		m_SelectDate.wSecond = nSec;
		
		COleDateTime NewTime;
		NewTime.SetDateTime(m_SelectDate.wYear, m_SelectDate.wMonth, m_SelectDate.wDay, m_SelectDate.wHour, m_SelectDate.wMinute, m_SelectDate.wSecond);
		
	//	COleDateTimeSpan tSpan(0, 0, 0, 15);
	//	NewTime += tSpan;
		
		m_SelectDate.wHour = NewTime.GetHour();
		m_SelectDate.wMinute = NewTime.GetMinute();
		m_SelectDate.wSecond = NewTime.GetSecond();
	}
}

BOOL CCCTVFullRecDlg::PreTranslateMessage(MSG* pMsg) 
{
	// TODO: Add your specialized code here and/or call the base class

	if(pMsg->message == WM_KEYDOWN)
	{
		if(pMsg->wParam == VK_RETURN || pMsg->wParam == VK_ESCAPE)
		{
			/*
			if( GetDlgItem(IDC_ED_HOUR)->GetFocus() ||
				GetDlgItem(IDC_ED_MIN)->GetFocus() ||
				GetDlgItem(IDC_ED_SEC)->GetFocus() )
			{
				CString strHour, strMin, strSec;
				GetDlgItem(IDC_ED_HOUR)->GetWindowText(strHour);
				GetDlgItem(IDC_ED_MIN)->GetWindowText(strMin);
				GetDlgItem(IDC_ED_SEC)->GetWindowText(strSec);

				if( atoi(strHour) >= 0 && atoi(strHour) <= 23 &&
					atoi(strMin) >= 0 && atoi(strMin) <= 59 &&
					atoi(strSec) >= 0 && atoi(strSec) <= 59 )
				{
					m_nPlayValue = atoi(strHour) * 3600 + atoi(strMin) * 60 + atoi(strSec);
					m_ctl_Slider.SetPos(m_nPlayValue);
					SetSliderPosition(m_nPlayValue);
					if(m_bPlayback)
					{
						if(((CMainFrame *)theApp.m_pMainWnd)->m_ClientApi.StopPlayback())
						{
							KillTimer(PLAYRUNNING);							
							g_fPlaybackEnd = FALSE;
							StartPlay();
						}						
					}
				}
			}
			*/

			return TRUE;
		}
	}	

	return CDialog::PreTranslateMessage(pMsg);
}

void CCCTVFullRecDlg::OnSelchangeCtlCalendar(NMHDR* pNMHDR, LRESULT* pResult) 
{
	// TODO: Add your control notification handler code here
	
	LPNMSELCHANGE pSelChange = reinterpret_cast<LPNMSELCHANGE>(pNMHDR);

	m_SelectDate.wYear = pSelChange->stSelStart.wYear;
	m_SelectDate.wMonth = pSelChange->stSelStart.wMonth;
	m_SelectDate.wDay = pSelChange->stSelStart.wDay;
	
	if(m_bPlayback)
	{
		OnBtnStop();
	}
	memset(&m_recordFileInfo, 0x00, sizeof(m_recordFileInfo));
	SetMinuteTimeLine(m_recordFileInfo.recMinute);
	*pResult = 0;
}

void CCCTVFullRecDlg::OnSelectSlider(WPARAM wParam, LPARAM nIndex)
{
#if 0	//hwang: trackbar
	m_Slider_Hour.Init();	//초기화
	memset(m_HourZone, 0, sizeof(m_HourZone));
	m_Slider_Hour.SetPos(&m_HourZone[0]);
	m_Slider_Hour.Invalidate(TRUE);

	m_Slider_Min.Init();
	memset(m_MinuteZone, 0, sizeof(m_MinuteZone));
	m_Slider_Min.SetPos(&m_MinuteZone[0]);
	m_Slider_Min.Invalidate(TRUE);
#endif
}

void CCCTVFullRecDlg::OnChangeSlider(WPARAM isMoving, LPARAM isTickdown)
{
	return ;	//hwang
}

void CCCTVFullRecDlg::GetTime(int Pos, BYTE *Time)
{
	int TotalMinute = 0;
	int Unit = 5; // 5분단위

	CRect	rc;
	m_Slider_Hour.GetClientRect(&rc);
	int SliderWidth = rc.Width();

	if(Pos < 0) Pos = 0;
	TotalMinute = min((Pos*1440) / SliderWidth, 1440);
	if(TotalMinute >= 1437) TotalMinute = 1440;

	Time[0] = (BYTE)(TotalMinute/60); // Hour
	int Minute = (BYTE)(TotalMinute-(Time[0]*60));
	float fMinute = ((float)Minute) / Unit;
	Minute = (int)(fMinute+0.5) * Unit;
	if(Minute == 60) 
	{
		if(Time[0] != 23) Time[0]++;
		Minute = 0;
	}
	Time[1] = (BYTE)Minute; // 분
}

void CCCTVFullRecDlg::SetHourTimeLine(BYTE (*pHour)[24])
{
	int count = 0;
	memset(&m_HourZone, 0x00, sizeof m_HourZone);
	
	for(int k = 0; k < 24 ; k++)
	{
		m_Slider_Hour.m_tickSch[0][k] = 0;	
	}
	
	for(int j = 0; j < 24; j++)	//시간
	{
		for(int i = 0; i < 4; i++)		//채널
		{			
			if(pHour[i][j] == 1)
			{			
				m_HourZone[j] = 1;
				m_Slider_Hour.m_tickSch[0][j] = 1;
				break;
			}			
		}
	}
	
	m_Slider_Hour.Invalidate();
}

void CCCTVFullRecDlg::OnOutofmemoryProgress1(NMHDR* pNMHDR, LRESULT* pResult) 
{
	// TODO: Add your control notification handler code here
	
	*pResult = 0;
}

void CCCTVFullRecDlg::SetMinuteTimeLine(BYTE (*pMin)[60])
{
	int count = 0;

	memset(&m_MinuteZone, 0x00, sizeof m_MinuteZone);

	for(int i = 0; i < 60 ; i++)
	{		
		m_Slider_Min.m_tickSch[0][i] = 0;
	}

	m_Slider_Min.m_nSchCount = 0;
	CString strValue;
	for(int j = 0; j < 60; j++)	//분
	{
		for(int i = 0; i < 4; i++)		//채널
		{		
			if(pMin[i][j] == 1)
			{
				m_MinuteZone[j] = 1;
				m_Slider_Min.m_tickSch[0][j] = 1;	
				break;
			}
		}
	}

	m_Slider_Min.Invalidate();
}

void CCCTVFullRecDlg::OnLButtonClickTick(WPARAM wParam, LPARAM lParam)
{
	CRect rc;
	int nRow = -1, nCol = -1;
	m_Slider_Hour.GetTickFocus(&nRow, &nCol);

	if(wParam == 24)	//시간바
	{
		if(nRow >= 0 && nCol >= 0)
		{
			BOOL bFind = FALSE;
			
			for(int i = 0; i < 24; i++)
			{
				if(m_HourZone[i])
				{
					if( i == nCol)
					{				
						bFind = TRUE;
						break;
					}
				}
			}
			
			if(bFind)
			{
				if(m_bPlayback)
				{
					OnBtnStop();
				}
				
				m_SelectDate.wHour = nCol;
				
				CString sTime;
				sTime.Format("%02d:%02d:%02d", m_SelectDate.wHour, 0, 0);
				GetDlgItem(IDC_ST_TIMER)->SetWindowText(sTime);
				
				GetRecFilePeriod(2);
			}			
		}
	}
	else				//분 바
	{
		m_Slider_Min.GetTickFocus(&nRow, &nCol);
		m_Slider_Min.GetTickPos(nRow, nCol, &rc);

		if(nRow >= 0 && nCol >= 0)
			
		{
			BOOL bFind = FALSE;
			
			int min = -1, max = -1;
			for(int i = nCol; i >= 0; i--)
			{
				if(m_MinuteZone[i])
				{	
					min = i;				
					if(i == nCol)
					{
						bFind = TRUE;
					}
				}
				else
				{
					break;
				}
			}

			for(i = nCol; i < 60; i++)
			{
				if(m_MinuteZone[i])
				{
					max = i;
					if(i == nCol)
					{
						bFind = TRUE;
					}
				}
				else
				{
					break;
				}
			}
			
			if(bFind)
			{
				m_SelectDate.wMinute = nCol;
				
				m_SelectDate.wSecond = 0;
				//m_SelectDate.wSecond = 45;
				
				m_ctl_BtnPlay.EnableWindow(TRUE);
				
				CString sTime;
				sTime.Format("%02d:%02d:%02d", m_SelectDate.wHour, m_SelectDate.wMinute, m_SelectDate.wSecond);
				GetDlgItem(IDC_ST_TIMER)->SetWindowText(sTime);
				m_nMaxRange = max + 1;
				m_nPlayValue = nCol;			
				if(m_bPlayback)
				{
#if 1	//hwang
					OnBtnStop();
#else
					if(((CMainFrame *)theApp.m_pMainWnd)->m_ClientApi.StopPlayback())
					{
						KillTimer(PLAYRUNNING);
						//			m_bPlayback = FALSE;
						g_fPlaybackEnd = FALSE;
						//			m_nPlayValue = 0;
						//			BtnStatus(1);	//Stop
					}
					else
					{
						AfxMessageBox("StopPlayback() Fail!");
						return ;
					}
#endif
				}
								
				StartPlay();
			}
		}
	}
}

void CCCTVFullRecDlg::OnMonthCommand(WPARAM wParam, LPARAM lParam)
{
	CString str;
	str.Format("%08d", lParam);
	
	m_SelectDate.wYear = atoi(str.Mid(0, 4));
	m_SelectDate.wMonth = atoi(str.Mid(4, 2));
	m_SelectDate.wDay = atoi(str.Mid(6, 2));

	switch(wParam)
	{
	case CM_YEAR:		
	case CM_MONTH:
		{	
			GetRecFilePeriod(0);					
		}
		break;
	case CM_DAY:
		{	
			GetRecFilePeriod(1);			
		}
		break;
	default:
		break;
	}
	
	if(m_bPlayback)
	{
		OnBtnStop();
	}
	Invalidate();
}

#endif	//NVR