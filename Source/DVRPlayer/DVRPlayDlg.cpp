
// DVRPlayDlg.cpp : implementation file
//

#include "stdafx.h"
#include "DVRPlay.h"
#include "DVRPlayDlg.h"

#include "ddrawapi.h"

#include "DVRLiveDlg.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#endif

#define	DBG(x)			TRACE x
#define	TID_DB_STOP				11000

#define WM_DVR_START     WM_USER+105


// CAboutDlg dialog used for App About

class CAboutDlg : public CDialog
{
public:
	CAboutDlg();

// Dialog Data
	enum { IDD = IDD_ABOUTBOX };

	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support

// Implementation
protected:
	DECLARE_MESSAGE_MAP()

};

CAboutDlg::CAboutDlg() : CDialog(CAboutDlg::IDD)
{
}

void CAboutDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
}

BEGIN_MESSAGE_MAP(CAboutDlg, CDialog)
END_MESSAGE_MAP()


// CDVRPlayDlg dialog




CDVRPlayDlg::CDVRPlayDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CDVRPlayDlg::IDD, pParent)
{
	m_hIcon = AfxGetApp()->LoadIcon(IDR_MAINFRAME);

	m_bValid = FALSE;

	m_pBuff	= new BYTE[720 * 576 * 3];
	memset(m_pBuff, 0, 720 * 576 * 3);

	search = dra_search_new(0);
	play = dra_play_new(dra_client_id(search));

	m_staticSlider.search = search;
	m_staticSlider.play = play;
	wave_out = new CWaveOut();
	m_bAudio = FALSE;

}

CDVRPlayDlg::~CDVRPlayDlg()
{
	dra_search_delete(search);
	dra_play_delete(play);

	delete wave_out;
	delete m_pBuff;
}

void CDVRPlayDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	DDX_Control(pDX, IDC_STATIC_SCREEN, m_wndScreen);
	DDX_Control(pDX, IDC_TIME, m_editTime);
	DDX_Control(pDX, IDC_SEARCH_TIME_STATIC, m_staticSlider);
	DDX_Control(pDX, IDC_MEDIA_FB_BUTTON, m_btnFB);
	DDX_Control(pDX, IDC_MEIDA_PB_BUTTON, m_btnPB);
	DDX_Control(pDX, IDC_MEDIA_PAUSE_BUTTON, m_btnPause);
	DDX_Control(pDX, IDC_MEDIA_PF_BUTTON, m_btnPF);
	DDX_Control(pDX, IDC_MEDIA_FF_BUTTON, m_btnFF);
}

BEGIN_MESSAGE_MAP(CDVRPlayDlg, CDialog)
	ON_WM_SYSCOMMAND()
	ON_WM_PAINT()
	ON_WM_QUERYDRAGICON()
	//}}AFX_MSG_MAP
	ON_WM_DESTROY()
	ON_WM_TIMER()
	ON_BN_CLICKED(IDC_MEDIA_FB_BUTTON, &CDVRPlayDlg::OnBnClickedMediaFbButton)
	ON_BN_CLICKED(IDC_MEIDA_PB_BUTTON, &CDVRPlayDlg::OnBnClickedMeidaPbButton)
	ON_BN_CLICKED(IDC_MEDIA_PAUSE_BUTTON, &CDVRPlayDlg::OnBnClickedMediaPauseButton)
	ON_BN_CLICKED(IDC_MEDIA_PF_BUTTON, &CDVRPlayDlg::OnBnClickedMediaPfButton)
	ON_BN_CLICKED(IDC_MEDIA_FF_BUTTON, &CDVRPlayDlg::OnBnClickedMediaFfButton)
	ON_WM_COPYDATA()
	ON_BN_CLICKED(IDC_BT_CLOSE, &CDVRPlayDlg::OnBnClickedBtClose)
	ON_BN_CLICKED(IDC_BT_LIVE, &CDVRPlayDlg::OnBnClickedBtLive)
END_MESSAGE_MAP()


// CDVRPlayDlg message handlers
#define DLG_W	659
#define DLG_H	585

#define	SCREEN_SX		(1)//(24)
#define	SCREEN_SY		(1)//(15)

#define SCREEN_W		650//640
#define	SCREEN_H		500//480

#define MONTH_X			(684)
#define	MONTH_Y			(173)

#define	MONTH_W			(176)
#define MONTH_H			(148)

BOOL CDVRPlayDlg::OnInitDialog()
{
	CDialog::OnInitDialog();

	// Add "About..." menu item to system menu.

	// IDM_ABOUTBOX must be in the system command range.
	ASSERT((IDM_ABOUTBOX & 0xFFF0) == IDM_ABOUTBOX);
	ASSERT(IDM_ABOUTBOX < 0xF000);

	CMenu* pSysMenu = GetSystemMenu(FALSE);
	if (pSysMenu != NULL)
	{
		BOOL bNameValid;
		CString strAboutMenu;
		bNameValid = strAboutMenu.LoadString(IDS_ABOUTBOX);
		ASSERT(bNameValid);
		if (!strAboutMenu.IsEmpty())
		{
			pSysMenu->AppendMenu(MF_SEPARATOR);
			pSysMenu->AppendMenu(MF_STRING, IDM_ABOUTBOX, strAboutMenu);
		}
	}

	// Set the icon for this dialog.  The framework does this automatically
	//  when the application's main window is not a dialog
	SetIcon(m_hIcon, TRUE);			// Set big icon
	SetIcon(m_hIcon, FALSE);		// Set small icon

	// TODO: Add extra initialization here


	int x , y;
	x = GetSystemMetrics(SM_CXSCREEN);
	y = GetSystemMetrics(SM_CYSCREEN);

	SetWindowPos(NULL, (x-DLG_W)/2, (y-DLG_H)/2, DLG_W, DLG_H, SWP_SHOWWINDOW);


	// Control location
	//m_staticSlider.MoveWindow(SCREEN_SX, 505, 640, 10);

	// SCREEN
 	m_wndScreen.MoveWindow(SCREEN_SX, SCREEN_SY, SCREEN_W, SCREEN_H);
 	SetRect(&m_rcScreen, SCREEN_SX, SCREEN_SY, SCREEN_SX+SCREEN_W, SCREEN_SY+SCREEN_H);

	RECT rc;
	SetRect(&rc, MONTH_X, MONTH_Y, MONTH_X+MONTH_W, MONTH_Y+MONTH_H);


	// DVR 관련 초기화

	m_wndScreen.GetClientRect(&rc);
	DDX_Init(m_wndScreen.GetSafeHwnd());

// 	cfg_t	cfg;
// 	CFG_Read(&cfg);

	// 기타
	m_bMsg = FALSE;
	m_dlgMsg.Create(IDD_DLG_MSG, this);


	m_bValid = TRUE;
	m_curch	= 0;
	m_channel	= 1;

	return TRUE;  // return TRUE  unless you set the focus to a control
}

void CDVRPlayDlg::OnSysCommand(UINT nID, LPARAM lParam)
{
	if ((nID & 0xFFF0) == IDM_ABOUTBOX)
	{
		CAboutDlg dlgAbout;
		dlgAbout.DoModal();
	}
	else
	{
		CDialog::OnSysCommand(nID, lParam);
	}
}

// If you add a minimize button to your dialog, you will need the code below
//  to draw the icon.  For MFC applications using the document/view model,
//  this is automatically done for you by the framework.

void CDVRPlayDlg::OnPaint()
{
	if (IsIconic())
	{
		CPaintDC dc(this); // device context for painting

		SendMessage(WM_ICONERASEBKGND, reinterpret_cast<WPARAM>(dc.GetSafeHdc()), 0);

		// Center icon in client rectangle
		int cxIcon = GetSystemMetrics(SM_CXICON);
		int cyIcon = GetSystemMetrics(SM_CYICON);
		CRect rect;
		GetClientRect(&rect);
		int x = (rect.Width() - cxIcon + 1) / 2;
		int y = (rect.Height() - cyIcon + 1) / 2;

		// Draw the icon
		dc.DrawIcon(x, y, m_hIcon);
	}
	else
	{
		CDialog::OnPaint();
	}
}

// The system calls this function to obtain the cursor to display while the user drags
//  the minimized window.
HCURSOR CDVRPlayDlg::OnQueryDragIcon()
{
	return static_cast<HCURSOR>(m_hIcon);
}


void CDVRPlayDlg::OnDestroy()
{	
	m_bValid = FALSE;

	CDialog::OnDestroy();

	// TODO: 여기에 메시지 처리기 코드를 추가합니다.
	dra_play_stop(play);
	dra_search_disconnect(search);

	cfg_t cfg;
	CFG_Read(&cfg);
// 	m_editIp.GetWindowText(cfg.szIp, SIZE_SDK_TEXT);
// 	char szTmp[SIZE_SDK_TEXT+1];
// 	m_editPort.GetWindowText(szTmp, SIZE_SDK_TEXT);
// 	cfg.nPort = atoi(szTmp);
// 	m_editId.GetWindowText(cfg.szId, SIZE_SDK_TEXT);
// 	m_editPwd.GetWindowText(cfg.szPwd, SIZE_SDK_TEXT);

	CFG_Write(&cfg);

	DDX_Term();
}

void CDVRPlayDlg::ConnectDVR()
{
	// TODO: 여기에 컨트롤 알림 처리기 코드를 추가합니다.

	m_bAudio = FALSE;

	cfg_t cfg; 
	memset(&cfg, 0, sizeof(cfg_t));

	//CFG_Read(&cfg);
 	

	// test
// 	sprintf(m_szIp, "106.244.22.124");
// 	sprintf(m_szId, "admin");	
// 	m_nPort=8100;
// 	sprintf(m_szPwd,  "");
// 	m_nChannel=0;
// 	m_nYear = 2014;
// 	m_nMonth=7;
// 	m_nDay=23;
// 	int nTSecond=((2 * 22 + 20) * 60) + 1;			
// 	m_nSecond = nTSecond;
	//

  	sprintf(cfg.szIp, "%s", m_szIp);
  	cfg.nPort=m_nPort;
  	sprintf(cfg.szId, "%s",m_szId);	
  	sprintf(cfg.szPwd, "%s",m_szPwd);

	dra_set_login(search, cfg.szIp, cfg.nPort, cfg.szId, cfg.szPwd, timeout_sec);
	dra_set_cb(search, FnSearchNotify, this);
	dra_search_set_mode(search, DRA_SEARCH_TIME); //: DRA_SEARCH_LIST
	dra_search_connect(search);


	dra_set_cb(play, FnPlayNotify, this);
	dra_play_set_av_cb(play, FnPlayAv, this);
	dra_play_set_event_cb(play, FnDvrEvent, this);

	HideMsg();
}

int CDVRPlayDlg::FnSearchNotify(void *pVoid, int cb_type, long value)
{
	CDVRPlayDlg *pThis = (CDVRPlayDlg *)pVoid;
	return pThis->SearchNotify(cb_type, value);
}


/// CB_DRA_CONNECT
/// CB_DRA_DISCONNECT
/// CB_SEARCH_DI_START
/// CB_SEARCH_DI_END
int CDVRPlayDlg::SearchNotify(int cb_type, int value)
{
	
	switch (cb_type)
	{
	case CB_DRA_CONNECT:
		// 접속 성공
		if (value == 0)
		{
			int	ch	= dra_num_cam(search);
			//setChannel(ch);
			setEventType();
			dra_search_load_date_info(search); // 년/월 데이터 가져오고
		}
		// 접속 실패
		else
		{
		}
		break;
	case CB_DRA_EXIT:
		if (m_bValid)
		{
			if (value)
			{
				char sz_reason[1000];
				dra_get_reason(search, sz_reason, 999);
				MessageBox(sz_reason);
			}
// 			PostMessage(WM_COMMAND, MAKEWPARAM(IDC_VIEWER_DISCONNECT, BN_CLICKED ));
			HideMsg();
		}
		break;

	case CB_SEARCH_DI_START:
		ShowMsg("Download date info");
		break;
	case CB_SEARCH_DI_END:
		HideMsg();
		{
			int num_month = dra_search_num_month(search);

			//m_wndCalendar.m_bViolet = TRUE;

			if (num_month > 0)
			{
				int year, month, mday, nth;
								
				if (dra_search_get_last_date(search, &year, &month, &mday) < 0)
 					break;

				if ((nth=dra_search_month_index(search, year, month)) < 0)
					break;

				COleDateTime dtLast;
				dtLast.SetDate(year, month, mday);
				//m_wndCalendar.DelSpecialday(-1);
/*				dtLast.GetAsSystemTime(m_wndCalendar.m_selday);*/
				//m_wndCalendar.SetMonthofDays(dtLast.GetYear(), dtLast.GetMonth());

				int date_cnt[32];
				memset(date_cnt, 0, 32*sizeof(long));

				int year2, month2;
				if (dra_search_get_month(search, nth, &year2, &month2, date_cnt) < 0)
					break;

				if (mday>=0 && mday<32 && date_cnt[mday]>0)
				{
					year=m_nYear;
					month=m_nMonth;
					mday=m_nDay;

					dra_search_load_rei(search, year, month, mday, date_cnt[mday]-1); // 특정 날짜 호출
				}
			}
			else
			{
				COleDateTime dtLast;
				dtLast.GetCurrentTime();
				//m_wndCalendar.DelSpecialday(-1);
				//m_wndCalendar.SetMonthofDays(dtLast.GetYear(), dtLast.GetMonth());
				MessageBox("No Data");
			}
		}
		break;
	case CB_SEARCH_REI_START:
		ShowMsg("Download record info");
		dra_play_stop(play);
		break;
	case CB_SEARCH_REI_RUNNING:
		{
			char szt[256];
			sprintf(szt, "download record info %d", value);
			ShowMsg(szt);
			DBG((szt));
		}
		break;
	case CB_SEARCH_REI_END:
		HideMsg();
		{
			// TIME
// 			if (m_comboMode.GetCurSel() == 0)
// 			{
				m_staticSlider.DrawRei();
// 			}
// 			else if (m_comboMode.GetCurSel() == 1)
// 			{
// 				m_listEvent.ResetContent();
// 				int num = dra_search_num_list(search);
// 				int k;
// 				for (k=0; k<num; k++)
// 				{
// 					dra_list_t	list;
// 					if (dra_search_get_list(search, k, 1, &list) != 1)
// 						break;
// 					CString	str;
// 					char sztype[100*256];
// 					sprintf(sztype, "%02x", list.type);
// 					switch (list.type)
// 					{
// 					case  DRA_LIST_REC:
// 						strcpy(sztype, "Rec");
// 						break;
// 					case DRA_LIST_SEN:
// 						strcpy(sztype, "Sen");
// 						break;
// 					case DRA_LIST_MD:
// 						strcpy(sztype, "Md");
// 						break;
// 					case DRA_LIST_VL:
// 						if (list.d.vloss.loss)
// 							strcpy(sztype, "VideoLoss");
// 						else
// 							strcpy(sztype, "VideoIn");
// 						break;
// 					case DRA_LIST_TEXTIN:
// 						if (list.d.textin.szbuf)
// 						{
// 							sprintf(sztype, "Textin %s", list.d.textin.szbuf);
// 						}
// 						break;
// 					}
// 					
// 					str.Format("%d %02d:%02d:%02d(%02d) t:%s ch:%d", k, list.hour, list.min, list.sec, list.dur, sztype, list.ch);
// 					int nIdx = m_listEvent.InsertString(k, str);
// 					int pos_secs = list.hour*3600 + list.min*60 + list.sec;
// 					m_listEvent.SetItemData(nIdx, pos_secs);
// 					TRACE("EventList: %s \n", str);
// 				}
// 			}

			int date_id;
			if (dra_search_get_date_id(search, &date_id) == 0)
			{
				dra_play_set_date(play, date_id);
				dra_play_rate(play, 1.0);
				dra_play_pos(play, m_nSecond); // seek
				//dra_play_pos(play, 46800.0); // seek
				
				m_nCams = 0x0001;
				if (!dra_connected(search))
					dra_search_show(search, m_nCams);
				//dra_play_show_ex(play, m_nCams, 0x00);
				dra_play_show_ex(play, m_nCams<<m_nChannel, 0x00);

				dra_play_audio(play, m_nChannel);
				dra_play_set_dec_mode(play, 0);
				dra_play_start(play, search);
			}
		}
		break;
	}

	return 0;
}

int CDVRPlayDlg::FnPlayNotify(void *pVoid, int cb_type, long value)
{
	CDVRPlayDlg *pThis = (CDVRPlayDlg *)pVoid;
	return pThis->PlayNotify(cb_type, value);
}

/// CB_DRA_CONNECT
/// CB_DRA_DISCONNECT
/// CB_PLAY_RATE
/// CB_PLAY_TIME
int CDVRPlayDlg::PlayNotify(int cb_type, int value)
{
	
	switch (cb_type)
	{
	case CB_DRA_CONNECT:
		break;
	case CB_DRA_EXIT:
		if (m_bValid)
		{
		}
		break;
	case CB_PLAY_TIME:
	case CB_PLAY_RATE:
		if (m_bValid)
		{
			char tmp[100];
			dra_time_t dt;
			dra_play_get_time(play, &dt);
			double rate;
			dra_play_get_rate(play, &rate);
//			sprintf(tmp, "%.1f => %04d/%02d/%02d %02d:%02d:%02d", rate, dt.year, dt.month, dt.mday, dt.hour, dt.min, dt.sec);
			sprintf(tmp, "%.1f => %02d:%02d:%02d", rate, dt.hour, dt.min, dt.sec);
			char old_tmp[100];
			m_editTime.GetWindowText(old_tmp, 99);
			if (strcmp(tmp, old_tmp))
				m_editTime.SetWindowText(tmp);

		}
		break;
	case CB_PLAY_NODATA:
		{
			int mask = value;
		}
		break;
	}

	return 0;
}

int CDVRPlayDlg::FnPlayAv(void *pVoid, int ch, dra_time_t *t, dra_image_t *img, dra_stream_t *vstream,  dra_sound_t *snd)
{
	CDVRPlayDlg *pThis = (CDVRPlayDlg *)pVoid;
	pThis->PlayAv(ch, t, img, vstream, snd);
	return 0;
}

int CDVRPlayDlg::PlayAv(int ch, dra_time_t *t, dra_image_t *img, dra_stream_t *vstream, dra_sound_t *snd)
{
	//return -1;

	if (ch<0 || ch>=dra_num_cam(play))
		return -1;

	if (!m_bValid)
		return -1;

//	static int skip_cnt;
//	if ((skip_cnt++%3))
//		return -1;

	m_lock.Lock();
/*
	if (t)
	{
		char tmp[1024];
		sprintf(tmp, "[%02d] %04d/%02d/%02d %02d:%02d:%02d", ch, t->year, t->month, t->mday, t->hour, t->min, t->sec);
		OutputDebugStringA(tmp);
		//m_editTime.SetWindowText(tmp);
	}

	if (vstream)
	{
		char debug[1024];
		sprintf(debug, "[%012d:%02d:%02d:%04d][%02d] receive econded data: type=%d len=%d, width=%d, height=%d, keyframe=%d, show=%d \n", t->hour, t->min, t->sec, t->milli, ch,
			vstream->type, vstream->len, vstream->width, vstream->height, vstream->keyframe, vstream->show);
		OutputDebugStringA(debug);
	}
*/
	if (t)
	{
	} 
	if (img)
	{
		CRect	rt;
		int		sx, sy, cx, cy, row;

		m_wndScreen.GetClientRect(&rt);
		//if (m_channel > 16) row = 5;
		if (m_channel > 20) row = 6;
		else if(m_channel == 20) row = 5;

		else if(m_channel == 16)	row	= 4;
		else if(m_channel == 8) row	= 3;
		else if(m_channel == 4) row	= 2;
		else row = 1;
		cx	= rt.Width() / row;
		cy	= rt.Height() / row;
// 		sx	= cx * (ch % row);
// 		sy	= cy * (ch / row);
 		sx	= cx * (0 % row);
 		sy	= cy * (0 / row);


		// test screen
		cx=SCREEN_W;
		cy=SCREEN_H;



#if 1		// DDRAW

		RECT rcSrc;
		rcSrc.left = rcSrc.top = 0;
		rcSrc.right = img->width;
		rcSrc.bottom = img->height;
				
		RECT rcDst;
		rcDst.left = sx;
		rcDst.top = sy;
		rcDst.right = sx + cx;
		rcDst.bottom = sy + cy;
				
		int pit[3];
		LPBYTE data[3];
		int k;
		for (k=0; k<3; k++)
		{
			pit[k] = img->pitch[k];
			data[k] = (LPBYTE)img->buf[k];
		}
		DDX_ScaleImagePlane(data, pit, &rcSrc, &rcDst);
		DDX_Update(&rcDst);

#else

		int tw = SCREEN_W/4;
		int th = SCREEN_H/4;

		LPBYTE buf[3];
		buf[0] = (LPBYTE)img->buf[0];
		buf[1] = (LPBYTE)img->buf[1];
		buf[2] = (LPBYTE)img->buf[2];
		m_imgWid	= img->width;
		m_imgHi		= img->height;
		

		m_curch		= ch;
		if(m_wndScreen.GetSafeHwnd())
		{
			CDC		*pdc, memdc;
			CBitmap	bm, *oldbm;
			BITMAPINFOHEADER	bmif;


			int r_cx, r_cy;
			r_cx = r_cy = 0;
//			YCbCrtoRGB(m_pBuff, buf[0], buf[1], buf[2], img->width, img->height, img->pitch, cx, cy, &r_cx, &r_cy);
			YCbCrtoRGB(m_pBuff, buf[0], buf[1], buf[2], img->width, img->height, img->pitch, m_imgWid, m_imgHi, &r_cx, &r_cy);

			memset(&bmif, 0, sizeof(bmif));
			bmif.biSize		= sizeof(BITMAPINFOHEADER);
			bmif.biWidth	= r_cx; //m_imgWid;
			bmif.biHeight	= r_cy; //m_imgHi;
			bmif.biPlanes	= 1;
			bmif.biBitCount	= 24;
			bmif.biCompression	= BI_RGB;
			bmif.biSizeImage	= r_cx*r_cy*3; //m_imgWid * m_imgHi * 3;


			pdc	= m_wndScreen.GetDC();
			memdc.CreateCompatibleDC(pdc);
			bm.CreateCompatibleBitmap(pdc, rt.Width(), rt.Height());
			oldbm	= (CBitmap*)memdc.SelectObject(&bm);
			memdc.SetStretchBltMode(COLORONCOLOR);
			::StretchDIBits(memdc.GetSafeHdc(),
				sx, sy,
				cx, cy,//rt.Width(), rt.Height(),
				0, 0, 
				r_cx, r_cy, //m_imgWid, m_imgHi,
				m_pBuff,
				(LPBITMAPINFO)&bmif,
				DIB_RGB_COLORS,
				SRCCOPY);
			pdc->BitBlt(sx, sy, cx, cy, &memdc, sx, sy, SRCCOPY);

			memdc.SelectObject(oldbm);
			bm.DeleteObject();
			memdc.DeleteDC();
			m_wndScreen.ReleaseDC(pdc);
		}
#endif
	}

	m_lock.Unlock();

	if (snd)
	{
#if 1
		if (m_bAudio == FALSE)
		{
			DWORD dwBitPerSample, dwFormat, dwFreq;
			dwFreq = (DWORD)(snd->sampling);
			if (snd->type == DRA_SOUND_PCM16)
			{
				dwBitPerSample = 16;		//16bit
				dwFormat = WAVE_FORMAT_PCM;

				if (wave_out)
				{
					if (!wave_out->WaveOutOpen(dwFormat, 1 /* mono */, dwBitPerSample, dwFreq /*currently*/))
					{
						wave_out->WaveOutClose();
		//				TRACE(DEBUG_APP_NAME"Fail to open wave-out\n");
					}
				}
			}
			m_bAudio = TRUE;
		}
		wave_out->WriteAudioBlock((unsigned char *)snd->buf, snd->len);
#endif
	}


	return 0;
}

int CDVRPlayDlg::FnDvrEvent(void *pVoid, dra_time_t *tm, int event_type, int event_ch, const char *event_text)
{
	CDVRPlayDlg *pThis = (CDVRPlayDlg *)pVoid;
	return pThis->DvrEvent(tm, event_type, event_ch, event_text);
}

int CDVRPlayDlg::DvrEvent(dra_time_t *tm, int event_type, int event_ch, const char *event_text)
{
	if (!m_bValid)
		return -1;

	char szt2[2048];

	switch (event_type)
	{
	case DRA_PET_TEXTIN:
		sprintf(szt2, "Textin%d %s", event_ch+1, event_text);
		break;
	}

	TRACE("szt2:%s", szt2);


	return 0;
}

void CDVRPlayDlg::setEventType()
{
	int eventType =0;// m_comboEventtype.GetCurSel();  // 0: All
	switch (eventType)
	{
	case 0:
		dra_search_set_filter_type(search, -1, -1, -1, -1, -1);
		break;
	case 1:
		dra_search_set_filter_type(search, -1, 0, 0, 0, 0);
		break;
	case 2:
		dra_search_set_filter_type(search, 0, -1, 0, 0, 0);
		break;
	case 3:
		dra_search_set_filter_type(search, 0, 0, -1, 0, 0);
		break;
	case 4:
		dra_search_set_filter_type(search, 0, 0, 0, -1, 0);
		break;
	case 5:
		dra_search_set_filter_type(search, 0, 0, 0, 0, -1);
		break;
	}
}

void CDVRPlayDlg::OnTimer(UINT_PTR nIDEvent)
{
	// TODO: 여기에 메시지 처리기 코드를 추가 및/또는 기본값을 호출합니다.

	if(nIDEvent == 1)
	{
		KillTimer(nIDEvent);

		dra_play_step(play, 1);	
	}	
	else if(nIDEvent == 2)
	{
		KillTimer(nIDEvent);

		PostQuitMessage(WM_CLOSE); 
		//EndDialog(1);
		//CDialog::OnClose();

	}

	CDialog::OnTimer(nIDEvent);
}



void CDVRPlayDlg::OnBnClickedMediaFbButton()
{
	// TODO: 여기에 컨트롤 알림 처리기 코드를 추가합니다.
	m_dRate = m_dRate * 2;
	if (m_dRate > -1.0)
		m_dRate = -1.0;
	if (m_dRate < -64.0)
		m_dRate = -1.0;
	dra_play_rate(play, m_dRate);
}

void CDVRPlayDlg::OnBnClickedMeidaPbButton()
{
	// TODO: 여기에 컨트롤 알림 처리기 코드를 추가합니다.
	m_dRate = -1.0;
	dra_play_rate(play, m_dRate);
}

void CDVRPlayDlg::OnBnClickedMediaPauseButton()
{
	// TODO: 여기에 컨트롤 알림 처리기 코드를 추가합니다.
	dra_play_step(play, 1);
}

void CDVRPlayDlg::OnBnClickedMediaPfButton()
{
	// TODO: 여기에 컨트롤 알림 처리기 코드를 추가합니다.
	m_dRate = 1.0;
	dra_play_rate(play, m_dRate);
}

void CDVRPlayDlg::OnBnClickedMediaFfButton()
{
	// TODO: 여기에 컨트롤 알림 처리기 코드를 추가합니다.
	m_dRate = m_dRate * 2;
	if (m_dRate < 2.0)
		m_dRate = 2.0;
	if (m_dRate > 64.0)
		m_dRate = 2.0;
	dra_play_rate(play, m_dRate);
}

BOOL CDVRPlayDlg::OnCopyData(CWnd* pWnd, COPYDATASTRUCT* pCopyDataStruct)
{
	// TODO: 여기에 메시지 처리기 코드를 추가 및/또는 기본값을 호출합니다.
	switch(pCopyDataStruct->dwData)
	{
		case WM_DVR_START:   // 적용 연속 클릭시 다운 되는 현상 방지 2011.01.18..
		{
			ShowMsg("Loading DVR system information.");

			memcpy(&m_dvrConfig, pCopyDataStruct->lpData, sizeof(stDVRConfig)); 
			//AfxBeginThread((AFX_THREADPROC)PeopleCountThdFunc, this, THREAD_PRIORITY_BELOW_NORMAL);
			sprintf(m_szIp, "%s", m_dvrConfig.ip);
			sprintf(m_szId, "%s",m_dvrConfig.id);
			m_nPort=m_dvrConfig.port;
			sprintf(m_szPwd, "%s",m_dvrConfig.pwd);
			m_nChannel=m_dvrConfig.channel;

			m_nYear=m_dvrConfig.ti.year;
			m_nMonth=m_dvrConfig.ti.mon;
			m_nDay=m_dvrConfig.ti.day;
			int nTSecond=((m_dvrConfig.ti.hour * 60 + m_dvrConfig.ti.min) * 60) + m_dvrConfig.ti.sec;			
			m_nSecond=nTSecond;
			
			cfg_t cfg;
			sprintf(cfg.szIp,"%s", m_dvrConfig.ip);
			cfg.nPort=m_dvrConfig.port;
			sprintf(cfg.szId,"%s",  m_dvrConfig.id);			
			sprintf(cfg.szPwd,"%s", m_dvrConfig.pwd);
			CFG_Write(&cfg);


			ConnectDVR();

			//SetTimer(1, 10000, NULL); // 10초 후 재생 중지

		}
		break;
	}
	return CDialog::OnCopyData(pWnd, pCopyDataStruct);
}

void CDVRPlayDlg::OnBnClickedBtClose()
{
	// TODO: 여기에 컨트롤 알림 처리기 코드를 추가합니다.
	PostQuitMessage(WM_CLOSE); 
}

void CDVRPlayDlg::OnBnClickedBtLive()
{
	// TODO: 여기에 컨트롤 알림 처리기 코드를 추가합니다.

	dra_play_stop(play);
	dra_search_disconnect(search);
	DDX_Term();

	Sleep(200);

	m_btnFB.EnableWindow(FALSE);
	m_btnFF.EnableWindow(FALSE);
	m_btnPause.EnableWindow(FALSE);
	m_btnPB.EnableWindow(FALSE);
	m_btnPF.EnableWindow(FALSE);

	//test
//  	sprintf(m_szIp, "106.244.22.124");
//  	sprintf(m_szId, "admin");	
//  	m_nPort=8100;
//  	sprintf(m_szPwd,  "");
//  	m_nChannel=0;
//  	m_nYear = 2014;
//  	m_nMonth=7;
//  	m_nDay=23;
//  	int nTSecond=((2 * 22 + 20) * 60) + 1;			
//  	m_nSecond = nTSecond;
	//

	CDVRLiveDlg dlg;

	sprintf(dlg.m_szIp, "%s", m_szIp);
	dlg.m_nPort= m_nPort;
	sprintf(dlg.m_szId, "%s",m_szId);	
	sprintf(dlg.m_szPwd, "%s",m_szPwd);
	dlg.m_nChannel = m_nChannel;
	dlg.DoModal();

	PostQuitMessage(WM_CLOSE); 
}

void CDVRPlayDlg::ShowMsg(const char *msg)
{
	EnableWindow(FALSE);

	if (m_bMsg)
	{
		m_dlgMsg.SetMsg((char *)msg);
		//		m_dlgMsg.Invalidate();
	}
	else if (::IsWindow(m_dlgMsg.m_hWnd))
	{
		m_dlgMsg.ShowWindow(SW_SHOW);
		m_dlgMsg.SetMsg((char *)msg);
	}
	m_bMsg = TRUE;

	DBG(("OnShowMsg.. msg:%s\n", msg));
}

int CDVRPlayDlg::HideMsg()
{
	EnableWindow();
	if (m_bMsg && ::IsWindow(m_dlgMsg.m_hWnd))
	{
		m_dlgMsg.ShowWindow(SW_HIDE);
	}
	m_bMsg = FALSE;
	return 0;
}

