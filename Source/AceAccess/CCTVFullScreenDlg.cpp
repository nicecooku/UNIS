// CCTVFullScreenDlg.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "CCTVFullScreenDlg.h"
#include "MainFrm.h"

#include "CCTVFullRecDlg.h"
#include "ViewCCTVLive.h"

#ifdef _NVR


#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CCCTVEventRecDlg dialog

extern BOOL g_ePlaybackEnd;
extern BOOL g_fPlaybackEnd;

CCCTVFullScreenDlg::CCCTVFullScreenDlg(int nMode, int nYear, int nMonth, int nDay, int nHour, int nMinute, int nSecond, int nPre, int nPost, CWnd* pParent /*=NULL*/)
	: CDialog(CCCTVFullScreenDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CCCTVFullScreenDlg)
		// NOTE: the ClassWizard will add member initialization here

	m_nMode = nMode;
	m_nYear = nYear;
	m_nMonth = nMonth;
	m_nDay = nDay;
	m_nHour = nHour;
	m_nMinute = nMinute;
	m_nSecond = nSecond;

	m_nPre = nPre;
	m_nPost = nPost;

	m_pParent = pParent;
	//}}AFX_DATA_INIT
}


void CCCTVFullScreenDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CCCTVFullScreenDlg)
		// NOTE: the ClassWizard will add DDX and DDV calls here
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CCCTVFullScreenDlg, CDialog)
	//{{AFX_MSG_MAP(CCCTVFullScreenDlg)
	ON_WM_DESTROY()
	ON_WM_LBUTTONDBLCLK()
	ON_WM_CTLCOLOR()
	ON_WM_TIMER()
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CCCTVFullScreenDlg message handlers

BOOL CCCTVFullScreenDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	// TODO: Add extra initialization here

	CMainFrame* pMainFrm = (CMainFrame *)theApp.m_pMainWnd;

//	m_Api.SetServer(this);

	m_backBrush.CreateSolidBrush(RGB(0, 0, 0));

	m_cxScreen = GetSystemMetrics(SM_CXSCREEN);
	m_cyScreen = GetSystemMetrics(SM_CYSCREEN);

	
	int nWidthGap = 3;
	int nHeightGap = 3;
	MoveWindow(0, 0, m_cxScreen, m_cyScreen);
	
	GetDlgItem(IDC_PICTURE1)->MoveWindow(0, 0, (m_cxScreen - nWidthGap)/2, (m_cyScreen - nHeightGap)/2);
	GetDlgItem(IDC_PICTURE2)->MoveWindow(nWidthGap + (m_cxScreen - nWidthGap)/2, 0, (m_cxScreen - nWidthGap)/2, (m_cyScreen - nHeightGap)/2);
	GetDlgItem(IDC_PICTURE3)->MoveWindow(0, nHeightGap + (m_cyScreen - nHeightGap)/2, (m_cxScreen - nWidthGap)/2, (m_cyScreen - nHeightGap)/2);
	GetDlgItem(IDC_PICTURE4)->MoveWindow(nWidthGap + (m_cxScreen - nWidthGap)/2, nHeightGap + (m_cyScreen - nHeightGap)/ 2, (m_cxScreen - nWidthGap)/2, (m_cyScreen - nHeightGap)/2);	
	
	CWnd * drawWnd[4] = {GetDlgItem(IDC_PICTURE1), GetDlgItem(IDC_PICTURE2), GetDlgItem(IDC_PICTURE3), GetDlgItem(IDC_PICTURE4)};
	if(m_nMode == 0)	//Live
	{
		//StartLive();
		pMainFrm->m_ClientApi.ChangeDrawWindows(drawWnd);
	}
	else
	{
		pMainFrm->m_ClientApi.ChangePlaybackWindows(drawWnd);
		//((CMainFrame *)theApp.m_pMainWnd)->m_ClientApi.SetDrawWindows(drawWnd);	
		pMainFrm->m_ClientApi.SetOSD(2, 0, 0, 10, 10, "CH 1", COLORREF(RGB(0, 183, 0)));
		pMainFrm->m_ClientApi.SetOSD(2, 1, 0, 10, 10, "CH 2", COLORREF(RGB(0, 183, 0)));
		pMainFrm->m_ClientApi.SetOSD(2, 2, 0, 10, 10, "CH 3", COLORREF(RGB(0, 183, 0)));
		pMainFrm->m_ClientApi.SetOSD(2, 3, 0, 10, 10, "CH 4", COLORREF(RGB(0, 183, 0)));

//#ifdef _DEBUG
		((CMainFrame *)theApp.m_pMainWnd)->m_ClientApi.SetRecordTimeStampOn(TRUE, 2, m_cyScreen/2 - 20, COLORREF(RGB(255,0,127))); // 재생 시간 표시
//#endif

		COleDateTimeSpan tSpan(0, 0, 0, m_nPre);
		
		COleDateTime sDate;
		sDate.SetDateTime(m_nYear, m_nMonth, m_nDay,
			m_nHour, m_nMinute, m_nSecond);
		
		//	sDate -= tSpan;
		
		SYSTEMTIME sysTm;
		sysTm.wYear = sDate.GetYear();
		sysTm.wMonth = sDate.GetMonth();
		sysTm.wDay = sDate.GetDay();
		sysTm.wHour = sDate.GetHour();
		sysTm.wMinute = sDate.GetMinute();
		sysTm.wSecond = sDate.GetSecond();
	}

	/*
	LOGFONT txtFont = {0,};
	//GetObject((HFONT)GetStockObject(DEFAULT_GUI_FONT), sizeof(txtFont), &txtFont);
	txtFont.lfHeight = 20;
//	txtFont.lfWidth = 20;
	txtFont.lfEscapement = 0;
	txtFont.lfOrientation = 0;
	txtFont.lfWeight = FW_BOLD;
	txtFont.lfItalic = 0;
	txtFont.lfUnderline = 0;
	txtFont.lfStrikeOut = 0;
	txtFont.lfCharSet = DEFAULT_CHARSET;
	txtFont.lfOutPrecision = OUT_CHARACTER_PRECIS;
	txtFont.lfClipPrecision = CLIP_CHARACTER_PRECIS;
	txtFont.lfQuality = PROOF_QUALITY;
	txtFont.lfPitchAndFamily = DEFAULT_PITCH|FF_ROMAN;
	strcpy(txtFont.lfFaceName, "ms sans serif");
	pMainFrm->SetOSDText(1, 0, 0, 10, 10, "CH 1", COLORREF(RGB(29, 219, 22)));
	pMainFrm->SetOSDText(1, 1, 0, 10, 10, "CH 2", COLORREF(RGB(29, 219, 22)));
	pMainFrm->SetOSDText(1, 2, 0, 10, 10, "CH 3", COLORREF(RGB(29, 219, 22)));
	pMainFrm->SetOSDText(1, 3, 0, 10, 10, "CH 4", COLORREF(RGB(29, 219, 22)));
	*/
	
	return TRUE;
		
	/*
	CFont*	pFont = GetFont();
	if(pFont)
	{
		LOGFONT	lf;
		pFont->GetLogFont(&lf);
		lf.lfHeight = 60;
		lf.lfWeight = FW_BOLD;

		((CMainFrame *)theApp.m_pMainWnd)->m_ClientApi.SetOSDFont(1, lf);
		((CMainFrame *)theApp.m_pMainWnd)->m_ClientApi.SetOSD(1, 0, 0, 10, 10, "CH 1", COLORREF(RGB(127,255,23)));
		((CMainFrame *)theApp.m_pMainWnd)->m_ClientApi.SetOSD(1, 1, 0, 10, 10, "CH 2", COLORREF(RGB(127,255,23)));
		((CMainFrame *)theApp.m_pMainWnd)->m_ClientApi.SetOSD(1, 2, 0, 10, 10, "CH 3", COLORREF(RGB(127,255,23)));
		((CMainFrame *)theApp.m_pMainWnd)->m_ClientApi.SetOSD(1, 3, 0, 10, 10, "CH 4", COLORREF(RGB(127,255,23)));	
	}
	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
	*/
}

void CALLBACK CCCTVFullScreenDlg::EndofPlaybackWrap()
{

}

BOOL CCCTVFullScreenDlg::PreTranslateMessage(MSG* pMsg) 
{
	// TODO: Add your specialized code here and/or call the base class
	
	if(pMsg->message == WM_KEYDOWN)
	{
		if(pMsg->wParam == VK_ESCAPE || pMsg->wParam == VK_RETURN)
		{
			ExitFullMode();
		}
		else
		{
			return TRUE;
		}
	}

	return CDialog::PreTranslateMessage(pMsg);
}

void CCCTVFullScreenDlg::OnDestroy() 
{
	CDialog::OnDestroy();

	m_backBrush.DeleteObject();

	// TODO: Add your message handler code here
	if(m_nMode == 1)
	{
		CCCTVEventRecDlg *pParent = (CCCTVEventRecDlg *)GetParent();
		if(pParent)
		{
			if(pParent->m_bPlayback == TRUE && g_ePlaybackEnd == FALSE) // 전체화면 디스플레이중 m_bPlayback 값 변경 될수 있음
			{
				CWnd * drawWnd[4] = {pParent->m_pView1, pParent->m_pView2, pParent->m_pView3, pParent->m_pView4};
				((CMainFrame *)theApp.m_pMainWnd)->m_ClientApi.ChangePlaybackWindows(drawWnd);
				((CMainFrame *)theApp.m_pMainWnd)->m_ClientApi.SetRecordTimeStampOn(TRUE, 2,m_cyScreen/2 - 20, COLORREF(RGB(255,0,127))); // 재생 시간 표시
			}
		}
	}
	else if(m_nMode == 2)
	{
		CCCTVFullRecDlg *pParent = (CCCTVFullRecDlg *)GetParent();
		if(pParent)
		{
			if(pParent->m_bPlayback == TRUE && g_fPlaybackEnd == FALSE) // 전체화면 디스플레이중 m_bPlayback 값 변경 될수 있음
			{
				CWnd * drawWnd[4] = {pParent->m_pView1, pParent->m_pView2, pParent->m_pView3, pParent->m_pView4};
				((CMainFrame *)theApp.m_pMainWnd)->m_ClientApi.ChangePlaybackWindows(drawWnd);
				((CMainFrame *)theApp.m_pMainWnd)->m_ClientApi.SetRecordTimeStampOn(TRUE, 2,m_cyScreen - 20, COLORREF(RGB(255,0,127))); // 재생 시간 표시
			}
		}
	}	
}

void CCCTVFullScreenDlg::ExitFullMode()
{
	if(m_nMode == 0)	//Live
		((CMainFrame *)theApp.m_pMainWnd)->m_ClientApi.Stop();
//	else
//		((CMainFrame *)theApp.m_pMainWnd)->m_ClientApi.StopPlayback();
	CDialog::OnOK();
}


void CCCTVFullScreenDlg::OnLButtonDblClk(UINT nFlags, CPoint point) 
{
	// TODO: Add your message handler code here and/or call default
	ExitFullMode();	
	CDialog::OnLButtonDblClk(nFlags, point);
}

HBRUSH CCCTVFullScreenDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	
	// TODO: Change any attributes of the DC here
	
	if(m_nMode == 0)	//Live
	{
//		CViewCCTVLive *pParent = (CViewCCTVLive *)m_pParent;
//		if(m_pParent)
		{
			if(GetDlgItem(IDC_PICTURE1)->m_hWnd == pWnd->m_hWnd)
			{
//				if(pParent->m_nActiveChannel[0] == 0)
				{
					pDC->SetBkColor(RGB(255, 0, 0));
					return m_backBrush;
				}
			}
			else if(GetDlgItem(IDC_PICTURE2)->m_hWnd == pWnd->m_hWnd)
			{
//				if(pParent->m_nActiveChannel[1] == 0)
				{
					return m_backBrush;
				}
			}
			else if(GetDlgItem(IDC_PICTURE3)->m_hWnd == pWnd->m_hWnd)
			{
//				if(pParent->m_nActiveChannel[2] == 0)
				{
					return m_backBrush;
				}
			}
			else if(GetDlgItem(IDC_PICTURE4)->m_hWnd == pWnd->m_hWnd)
			{
//				if(pParent->m_nActiveChannel[3] == 0)
				{
					return m_backBrush;
				}
			}	
			else
			{
				return m_backBrush;
			}
		}
	}
	else
	{
		pDC->SetBkColor(TRANSPARENT);
		return m_backBrush;
	}

	// TODO: Return a different brush if the default is not desired
	return hbr;
}

BOOL CCCTVFullScreenDlg::StartLive(BOOL bRestart)
{
	CMainFrame* pMainFrm = (CMainFrame *)theApp.m_pMainWnd;

	if(pMainFrm->m_IsNvrRun)
	{
		if(bRestart == FALSE) return TRUE;
		// 실행중이면 중지한다. Connected 되어 있다면 같이 종료된다.
		if(pMainFrm->m_ClientApi.Stop()) pMainFrm->m_IsNvrRun = FALSE;
	}

	// 접속 중이 아니면 접속 시도
	if(!pMainFrm->m_ClientApi.Connect(sc.unisServerIP, sc.NvrLivePort))
	{
		// 접속 실패
		KillTimer(TIMER_NVR_LIVE_START);
		SetTimer(TIMER_NVR_LIVE_START, 100, NULL);
		return FALSE;
	}

	CWnd * drawWnd[4] = {GetDlgItem(IDC_PICTURE1), GetDlgItem(IDC_PICTURE2), GetDlgItem(IDC_PICTURE3), GetDlgItem(IDC_PICTURE4)};
	pMainFrm->m_ClientApi.SetDrawWindows(drawWnd);
	
	BYTE ch[4] = {1,1,1,1};
	
	if( pMainFrm->m_ClientApi.Run(ch, RUN_DISPLAY) )
	{
		pMainFrm->m_IsNvrRun = TRUE;
	}

	return pMainFrm->m_IsNvrRun;
}

void CCCTVFullScreenDlg::OnTimer(UINT nIDEvent) 
{
	// TODO: Add your message handler code here and/or call default
	if(nIDEvent == TIMER_NVR_LIVE_START)
	{
		KillTimer(nIDEvent);
		if(StartLive(TRUE) == FALSE) SetTimer(TIMER_NVR_LIVE_START, 3000, NULL);
	}		
	CDialog::OnTimer(nIDEvent);
}

#endif //NVR