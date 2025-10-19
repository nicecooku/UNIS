// ViewerDlg.cpp : 구현 파일입니다.
//

#include "stdafx.h"
#include "DVRPlay.h"
#include "DVRLiveDlg.h"
//#include "DSoundApi.h"
#include "ddrawapi.h"

#define AUD_UNIT_SIZE	2000

#define MSG_TITLE				"Live View"

#define TEST_MULTI

#define WAVE_OUT
//#define TEST_DAVAUDIO

#define	PANTILT_SPEED			1	//DRA_PANTILT_SPEED_MAX

// CDVRLiveDlg 대화 상자입니다.

IMPLEMENT_DYNAMIC(CDVRLiveDlg, CDialog)

CDVRLiveDlg::CDVRLiveDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CDVRLiveDlg::IDD, pParent)
{
	m_hIcon =AfxGetApp()->LoadIcon(IDR_MAINFRAME);

	m_bValid = FALSE;

	int k;
	for (k=0; k<SDK_MAX_CAM; k++)
	{
		m_pBuff[k]	= new BYTE[1920 * 1088 * 3];
		memset(m_pBuff[k], 0xff, 1920 * 1088 * 3);
	}
	live = dra_live_new(0, 0);

	m_bAudio = FALSE;

	//audio = dav_audio_new();
	wave_out = new CWaveOut();

	m_nViewCams = 0xfffff;


}

CDVRLiveDlg::~CDVRLiveDlg()
{
	if (live)
		dra_live_delete(live);
	//dav_audio_delete(audio);

	if (wave_out)
		delete wave_out;

	int k;
	for (k=0; k<SDK_MAX_CAM; k++)
	{
		delete m_pBuff[k];
	}
}


void CDVRLiveDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	DDX_Control(pDX, IDC_VIEWER_CONNECT, m_btnConnect);
	DDX_Control(pDX, IDC_VIEWER_DISCONNECT, m_btnDisconnect);
	DDX_Control(pDX, IDC_VIEWER_IP, m_editIp);
	DDX_Control(pDX, IDC_VIEWER_PORT, m_editPort);
	DDX_Control(pDX, IDC_VIEWER_ID, m_editId);
	DDX_Control(pDX, IDC_VIEWER_PW, m_editPwd);
	DDX_Control(pDX, IDC_STATIC_SCREEN, m_wndScreen);

	DDX_Control(pDX, IDC_LAYOUT_1x1_BUTTON, m_btnDiv01);
	DDX_Control(pDX, IDC_LAYOUT_2x2_BUTTON, m_btnDiv04);
	DDX_Control(pDX, IDC_LAYOUT_3x3_BUTTON, m_btnDiv09);
	DDX_Control(pDX, IDC_LAYOUT_4x4_BUTTON, m_btnDiv16);
	DDX_Control(pDX, IDC_LAYOUT_5x5_BUTTON, m_btnDiv25);

	DDX_Control(pDX, IDC_CH01_BUTTON, m_btnCam01);
	DDX_Control(pDX, IDC_CH02_BUTTON, m_btnCam02);
	DDX_Control(pDX, IDC_CH03_BUTTON, m_btnCam03);
	DDX_Control(pDX, IDC_CH04_BUTTON, m_btnCam04);
	DDX_Control(pDX, IDC_CH05_BUTTON, m_btnCam05);
	DDX_Control(pDX, IDC_CH06_BUTTON, m_btnCam06);
	DDX_Control(pDX, IDC_CH07_BUTTON, m_btnCam07);
	DDX_Control(pDX, IDC_CH08_BUTTON, m_btnCam08);
	DDX_Control(pDX, IDC_CH09_BUTTON, m_btnCam09);
	DDX_Control(pDX, IDC_CH10_BUTTON, m_btnCam10);
	DDX_Control(pDX, IDC_CH11_BUTTON, m_btnCam11);
	DDX_Control(pDX, IDC_CH12_BUTTON, m_btnCam12);
	DDX_Control(pDX, IDC_CH13_BUTTON, m_btnCam13);
	DDX_Control(pDX, IDC_CH14_BUTTON, m_btnCam14);
	DDX_Control(pDX, IDC_CH15_BUTTON, m_btnCam15);
	DDX_Control(pDX, IDC_CH16_BUTTON, m_btnCam16);
	DDX_Control(pDX, IDC_CH17_BUTTON, m_btnCam17);
	DDX_Control(pDX, IDC_CH18_BUTTON, m_btnCam18);
	DDX_Control(pDX, IDC_CH19_BUTTON, m_btnCam19);
	DDX_Control(pDX, IDC_CH20_BUTTON, m_btnCam20);
	DDX_Control(pDX, IDC_PTZ_CAM, m_editPtzCam);

	DDX_Control(pDX, IDC_PTZ_UP, m_btnPtzUp);
	DDX_Control(pDX, IDC_PTZ_DOWN, m_btnPtzDown);
	DDX_Control(pDX, IDC_PTZ_LEFT, m_btnPtzLeft);
	DDX_Control(pDX, IDC_PTZ_RIGHT, m_btnPtzRight);

	DDX_Control(pDX, IDC_PTZ_FOCUSP, m_btnPtzFocusP);
	DDX_Control(pDX, IDC_PTZ_FOCUSM, m_btnPtzFocusM);
	DDX_Control(pDX, IDC_PTZ_ZOOMP, m_btnPtzZoomP);
	DDX_Control(pDX, IDC_PTZ_ZOOMM, m_btnPtzZoomM);
	DDX_Control(pDX, IDC_TIME, m_editTime);
	DDX_Control(pDX, IDC_EVENT, m_listEvent);
	DDX_Control(pDX, IDC_SDINFO, m_btnSdInfo);
	DDX_Control(pDX, IDC_SD_INFO, m_editSdInfo);
}

BEGIN_MESSAGE_MAP(CDVRLiveDlg, CDialog)
	ON_WM_PAINT()
	ON_WM_LBUTTONDOWN()
	ON_WM_DESTROY()
	//ON_BN_CLICKED(IDC_VIEWER_CONNECT, &CDVRLiveDlg::OnBnClickedViewerConnect)
	ON_BN_CLICKED(IDC_VIEWER_DISCONNECT, &CDVRLiveDlg::OnBnClickedViewerDisconnect)
	ON_BN_CLICKED(IDC_LAYOUT_1x1_BUTTON, &CDVRLiveDlg::OnBnClickedLayout1x1Button)
	ON_BN_CLICKED(IDC_LAYOUT_2x2_BUTTON, &CDVRLiveDlg::OnBnClickedLayout2x2Button)
	ON_BN_CLICKED(IDC_LAYOUT_3x3_BUTTON, &CDVRLiveDlg::OnBnClickedLayout3x3Button)
	ON_BN_CLICKED(IDC_LAYOUT_4x4_BUTTON, &CDVRLiveDlg::OnBnClickedLayout4x4Button)
	ON_BN_CLICKED(IDC_CH01_BUTTON, &CDVRLiveDlg::OnBnClickedCh01Button)
	ON_BN_CLICKED(IDC_CH02_BUTTON, &CDVRLiveDlg::OnBnClickedCh02Button)
	ON_BN_CLICKED(IDC_CH03_BUTTON, &CDVRLiveDlg::OnBnClickedCh03Button)
	ON_BN_CLICKED(IDC_CH04_BUTTON, &CDVRLiveDlg::OnBnClickedCh04Button)
	ON_BN_CLICKED(IDC_CH05_BUTTON, &CDVRLiveDlg::OnBnClickedCh05Button)
	ON_BN_CLICKED(IDC_CH06_BUTTON, &CDVRLiveDlg::OnBnClickedCh06Button)
	ON_BN_CLICKED(IDC_CH07_BUTTON, &CDVRLiveDlg::OnBnClickedCh07Button)
	ON_BN_CLICKED(IDC_CH08_BUTTON, &CDVRLiveDlg::OnBnClickedCh08Button)
	ON_BN_CLICKED(IDC_CH09_BUTTON, &CDVRLiveDlg::OnBnClickedCh09Button)
	ON_BN_CLICKED(IDC_CH10_BUTTON, &CDVRLiveDlg::OnBnClickedCh10Button)
	ON_BN_CLICKED(IDC_CH11_BUTTON, &CDVRLiveDlg::OnBnClickedCh11Button)
	ON_BN_CLICKED(IDC_CH12_BUTTON, &CDVRLiveDlg::OnBnClickedCh12Button)
	ON_BN_CLICKED(IDC_CH13_BUTTON, &CDVRLiveDlg::OnBnClickedCh13Button)
	ON_BN_CLICKED(IDC_CH14_BUTTON, &CDVRLiveDlg::OnBnClickedCh14Button)
	ON_BN_CLICKED(IDC_CH15_BUTTON, &CDVRLiveDlg::OnBnClickedCh15Button)
	ON_BN_CLICKED(IDC_CH16_BUTTON, &CDVRLiveDlg::OnBnClickedCh16Button)
	ON_WM_LBUTTONDBLCLK()
	ON_WM_TIMER()
	ON_MESSAGE(WM_BTN_DOWN, OnKeyDown)
	ON_MESSAGE(WM_BTN_REPEAT, OnKeyRepeat)
	ON_MESSAGE(WM_BTN_UP, OnKeyUp)
	ON_BN_CLICKED(IDC_CH17_BUTTON, &CDVRLiveDlg::OnBnClickedCh17Button)
	ON_BN_CLICKED(IDC_CH18_BUTTON, &CDVRLiveDlg::OnBnClickedCh18Button)
	ON_BN_CLICKED(IDC_CH19_BUTTON, &CDVRLiveDlg::OnBnClickedCh19Button)
	ON_BN_CLICKED(IDC_CH20_BUTTON, &CDVRLiveDlg::OnBnClickedCh20Button)
	ON_BN_CLICKED(IDC_LAYOUT_5x5_BUTTON, &CDVRLiveDlg::OnBnClickedLayout5x5Button)
	ON_BN_CLICKED(IDC_SDINFO, &CDVRLiveDlg::OnBnClickedSdinfo)
	ON_BN_CLICKED(IDC_BT_CLOSE, &CDVRLiveDlg::OnBnClickedBtClose)
	ON_BN_CLICKED(IDC_BT_MAX, &CDVRLiveDlg::OnBnClickedBtMax)
END_MESSAGE_MAP()




#define DLG_W	840
#define DLG_H	530

#define	SCREEN_SX		(2)
#define	SCREEN_SY		(2)

#define SCREEN_W		640
#define	SCREEN_H		480

BOOL CDVRLiveDlg::OnInitDialog()
{
	CDialog::OnInitDialog();

	SetIcon(m_hIcon, TRUE);			// Set big icon
	SetIcon(m_hIcon, FALSE);		// Set small icon


	// TODO:  여기에 추가 초기화 작업을 추가합니다.

	int x , y;
	x = GetSystemMetrics(SM_CXSCREEN);
	y = GetSystemMetrics(SM_CYSCREEN);

	SetWindowPos(NULL, (x-DLG_W)/2, (y-DLG_H)/2, DLG_W, DLG_H, SWP_SHOWWINDOW);

// 	CButton *pDivBtn[] = {&m_btnDiv01, &m_btnDiv04, &m_btnDiv09, &m_btnDiv16, &m_btnDiv25};
// 	int k;
// 
// 	CButton *pCamBtn[] = {
// 		&m_btnCam01, &m_btnCam02, &m_btnCam03, &m_btnCam04,
// 		&m_btnCam05, &m_btnCam06, &m_btnCam07, &m_btnCam08,
// 		&m_btnCam09, &m_btnCam10, &m_btnCam11, &m_btnCam12,
// 		&m_btnCam13, &m_btnCam14, &m_btnCam15, &m_btnCam16,
// 		&m_btnCam17, &m_btnCam18, &m_btnCam19, &m_btnCam20,
// 	};

	// 위치시키기

// 	CWnd	*pwnd	= GetDlgItem(IDC_TXT_ADDR);
// 	pwnd->MoveWindow(700, 66, 70, 19);
// 	m_editIp.MoveWindow  (770,  66, 188, 19);
// 	pwnd	= GetDlgItem(IDC_TXT_PORT);
// 	pwnd->MoveWindow(700, 87, 70, 19);
// 	m_editPort.MoveWindow(770,  87, 188, 19);
// 	pwnd	= GetDlgItem(IDC_TXT_ID);
// 	pwnd->MoveWindow(700, 109, 70, 19);
// 	m_editId.MoveWindow  (770, 109, 188, 19);
// 	pwnd	= GetDlgItem(IDC_TXT_PW);
// 	pwnd->MoveWindow(700, 129, 70, 19);
// 	m_editPwd.MoveWindow (770, 129, 188, 19);
// 
// 	m_btnConnect.MoveWindow(705, 163, 128, 20);
// 	m_btnDisconnect.MoveWindow(840, 163, 128, 20);
// 	m_btnDisconnect.EnableWindow(FALSE);
// 
// 	m_btnSdInfo.MoveWindow(705, 185, 128, 20);
// 	m_editSdInfo.MoveWindow(840, 185, 128, 20);
// 
// 	m_editPtzCam.MoveWindow(871, 218, 96, 25);
// 
// 	m_btnPtzUp.MoveWindow(761, 229, 38, 25);
// 	m_btnPtzDown.MoveWindow(761, 285, 38, 25);
// 	m_btnPtzLeft.MoveWindow(715, 256, 38, 25);
// 	m_btnPtzRight.MoveWindow(810, 256, 38, 25);
// 
// 	m_btnPtzZoomP.MoveWindow(888, 270, 26, 24);
// 	m_btnPtzZoomM.MoveWindow(888, 294, 26, 24);
// 	m_btnPtzFocusP.MoveWindow(923, 270, 26, 24);
// 	m_btnPtzFocusM.MoveWindow(923, 294, 26, 24);
// 
// 	m_editTime.MoveWindow(705, 330, 256, 24);
// 
// 	m_listEvent.MoveWindow(705, 370, 256, 170);

// #if 1
// 	const int nBmpCamW = 31;
// 	const int nBmpCamH = 24;
// 	for (k=0; k<10; k++)
// 	{
// 		pCamBtn[k]->MoveWindow(366+k*36, 539, nBmpCamW, nBmpCamH);
// 		pCamBtn[k+10]->MoveWindow(366+k*36, 565, nBmpCamW, nBmpCamH);
// 	}
// 
// 	int nBmpDivX[] = {30, 80, 130, 180, 230};
// 	const int nBmpDivW = 39;
// 	const int nBmpDivH = 39;
// 	for (k=0; k<5; k++)
// 	{
// 		pDivBtn[k]->MoveWindow(nBmpDivX[k], 545, nBmpDivW, nBmpDivH);
// 	}
// #endif

	m_btnPtzUp.SetRepeatKey("PTZ", "Up");
	m_btnPtzDown.SetRepeatKey("PTZ", "Down");
	m_btnPtzLeft.SetRepeatKey("PTZ", "Left");
	m_btnPtzRight.SetRepeatKey("PTZ", "Right");
	m_btnPtzZoomP.SetRepeatKey("PTZ", "ZoomP");
	m_btnPtzZoomM.SetRepeatKey("PTZ", "ZoomM");
	m_btnPtzFocusP.SetRepeatKey("PTZ", "FocusP");
	m_btnPtzFocusM.SetRepeatKey("PTZ", "FocusM");

	// SCREEN
	m_cxScreen=SCREEN_W;
	m_cyScreen=SCREEN_H;
	m_wndScreen.MoveWindow(SCREEN_SX, SCREEN_SY, SCREEN_W, SCREEN_H);
	SetRect(&m_rcScreen, SCREEN_SX, SCREEN_SY, SCREEN_SX+SCREEN_W, SCREEN_SY+SCREEN_H);
	//m_wndScreen.ShowWindow(FALSE);


	// list 초기화
	LV_COLUMN		lvcolumn;
	lvcolumn.mask	= LVCF_FMT | LVCF_SUBITEM | LVCF_TEXT | LVCF_WIDTH;
	lvcolumn.fmt	= LVCFMT_LEFT;

	m_listEvent.SetExtendedStyle(LVS_EX_FULLROWSELECT);
	lvcolumn.pszText	= "No";
	lvcolumn.iSubItem	= 0;
	lvcolumn.cx			= 40;
	m_listEvent.InsertColumn(0, &lvcolumn);

	lvcolumn.pszText	= "Text";
	lvcolumn.iSubItem	= 4;
	lvcolumn.cx			= 200;
	m_listEvent.InsertColumn(1, &lvcolumn);



	// DVR 관련 초기화

	RECT rc;
	m_wndScreen.GetClientRect(&rc);
	DDX_Init(m_wndScreen.GetSafeHwnd());

	// ip, port, id, pwd 읽기
	cfg_t	cfg;
	//CFG_Read(&cfg);
 	sprintf(cfg.szIp, "%s", m_szIp);
 	cfg.nPort=m_nPort;
 	sprintf(cfg.szId, "%s",m_szId);	
 	sprintf(cfg.szPwd, "%s",m_szPwd);	

	m_editIp.SetWindowText(cfg.szIp);
	char szTmp[SIZE_SDK_TEXT+1];
	sprintf(szTmp, "%d", cfg.nPort);
	m_editPort.SetWindowText(szTmp);
	m_editId.SetWindowText(cfg.szId);
	m_editPwd.SetWindowText(cfg.szPwd);

	// 기본 변수 초기화
	m_nCam = 0;
	m_bValid = TRUE;

	PtzInit(0);

	// DVR 관련 초기화
	dra_set_cb(live, FnDvrNotify, this);
	dra_live_set_av_cb(live, FnDvrAv, this);
	dra_live_set_event_cb(live, FnDvrEvent, this);
	

	LiveViewerConnect();

	return TRUE;  // return TRUE unless you set the focus to a control
	// 예외: OCX 속성 페이지는 FALSE를 반환해야 합니다.
}

void CDVRLiveDlg::OnPaint()
{
	CPaintDC dc(this); // device context for painting m_rcScreen
	// TODO: 여기에 메시지 처리기 코드를 추가합니다.

	// 그리기 메시지에 대해서는 CDialog::OnPaint()을(를) 호출하지 마십시오.

	if(m_wndScreen.GetSafeHwnd())
	{
		/*
		CDC		*pdc, memdc;
		CBitmap	bm, *oldbm;
		CRect	rt;
		BITMAPINFOHEADER	bmif;

		memset(&bmif, 0, sizeof(bmif));
		bmif.biSize		= sizeof(BITMAPINFOHEADER);
		bmif.biWidth	= m_imgWid;
		bmif.biHeight	= m_imgHi;
		bmif.biPlanes	= 1;
		bmif.biBitCount	= 24;
		bmif.biCompression	= BI_RGB;
		bmif.biSizeImage	= m_imgWid * m_imgHi * 3;

		m_wndScreen.GetClientRect(&rt);
		pdc	= m_wndScreen.GetDC();
		memdc.CreateCompatibleDC(pdc);
		bm.CreateCompatibleBitmap(pdc, rt.Width(), rt.Height());
		oldbm	= (CBitmap*)memdc.SelectObject(&bm);
		memdc.SetStretchBltMode(COLORONCOLOR);
		::StretchDIBits(memdc.GetSafeHdc(),
				0, 0,
				rt.Width(), rt.Height(),
				0, 0, 
				m_imgWid, m_imgHi,
				m_pBuff,
				(LPBITMAPINFO)&bmif,
				DIB_RGB_COLORS,
				SRCCOPY);
		pdc->BitBlt(0, 0, rt.Width(), rt.Height(), &memdc, 0, 0, SRCCOPY);

		memdc.SelectObject(oldbm);
		bm.DeleteObject();
		memdc.DeleteDC();
		m_wndScreen.ReleaseDC(pdc);
		*/
	}
}


void CDVRLiveDlg::OnDestroy()
{
	m_bValid = FALSE;

	if (live)
	{
		dra_live_delete(live);
		live = NULL;
	}
	CDialog::OnDestroy();

// 	cfg_t cfg;
// 	CFG_Read(&cfg);
// 	m_editIp.GetWindowText(cfg.szIp, SIZE_SDK_TEXT);
// 	char szTmp[SIZE_SDK_TEXT+1];
// 	m_editPort.GetWindowText(szTmp, SIZE_SDK_TEXT);
// 	cfg.nPort = atoi(szTmp);
// 	m_editId.GetWindowText(cfg.szId, SIZE_SDK_TEXT);
// 	m_editPwd.GetWindowText(cfg.szPwd, SIZE_SDK_TEXT);
// 
// 	CFG_Write(&cfg);

	DDX_Term();

	// TODO: 여기에 메시지 처리기 코드를 추가합니다.
}

void CDVRLiveDlg::LiveViewerConnect()
{
	// TODO: 여기에 컨트롤 알림 처리기 코드를 추가합니다.

	m_btnConnect.EnableWindow(FALSE);

	cfg_t cfg;
	//CFG_Read(&cfg);
	sprintf(cfg.szIp, "%s", m_szIp);
	cfg.nPort=m_nPort;
	sprintf(cfg.szId, "%s",m_szId);	
	sprintf(cfg.szPwd, "%s",m_szPwd);	

	m_editIp.GetWindowText(cfg.szIp, SIZE_SDK_TEXT);
	char szTmp[SIZE_SDK_TEXT+1];
	m_editPort.GetWindowText(szTmp, SIZE_SDK_TEXT);
	cfg.nPort = atoi(szTmp);
	m_editId.GetWindowText(cfg.szId, SIZE_SDK_TEXT);
	m_editPwd.GetWindowText(cfg.szPwd, SIZE_SDK_TEXT);

	int k;
	for (k=0; k<SDK_MAX_CAM; k++)
	{
		m_strPtz[k] = "";
	}
	dra_set_login(live, cfg.szIp, cfg.nPort, cfg.szId, cfg.szPwd, timeout_sec);
	dra_live_show_ex(live, 0, 0, 0);
	dra_live_audio(live, 0);

	/*	NO_FFMPEG is skip_dec = 1,
		ffmpeg use skip_dec = 0
	*/
	//dra_live_set_dec_mode(live, 1); 
	dra_live_set_dec_mode(live, 0); // 영상 디코딩 함

	dra_live_start(live);

	dra_live_check_sd_info(live);

	m_btnDisconnect.EnableWindow(TRUE);

//	dra_live_set_backup_name(live, "e:\\src\\common\\bin\\BackupPlayer.exe", "e:\\src\\common\\bin\\live_db.exe");
//	dra_live_start_backup(live, DRA_BT_EXE);
	dra_live_set_backup_name(live, NULL, "e:\\src\\common\\bin\\live_avi");
	dra_live_start_backup(live, DRA_BT_AVI);


	// 채널 선택
	SetTimer(1, 2000, NULL);
	
}

void CDVRLiveDlg::OnBnClickedViewerDisconnect()
{
	// TODO: 여기에 컨트롤 알림 처리기 코드를 추가합니다.
	m_btnDisconnect.EnableWindow(FALSE);
	dra_live_stop(live);

	m_btnConnect.EnableWindow(TRUE);

	m_listEvent.DeleteAllItems();

#ifndef TEST_DAVAUDIO
//	DS_Term();
#endif
	m_bAudio = FALSE;

}

void CDVRLiveDlg::OnBnClickedLayout1x1Button()
{
	// TODO: 여기에 컨트롤 알림 처리기 코드를 추가합니다.
	m_nViewCams = 0x0001;
	dra_live_show(live, m_nViewCams);
//	dra_live_show_ex(live, 0, 0, m_nViewCams);
}

void CDVRLiveDlg::OnBnClickedLayout2x2Button()
{
	// TODO: 여기에 컨트롤 알림 처리기 코드를 추가합니다.
	m_nViewCams = 0x000f;
	dra_live_show(live, m_nViewCams);
//	dra_live_show_ex(live, 0, m_nViewCams, 0);
}

void CDVRLiveDlg::OnBnClickedLayout3x3Button()
{
	// TODO: 여기에 컨트롤 알림 처리기 코드를 추가합니다.
	m_nViewCams = 0x00ff;
	dra_live_show(live, m_nViewCams);
//	dra_live_show_ex(live, 0, m_nViewCams, 0);
}

void CDVRLiveDlg::OnBnClickedLayout4x4Button()
{
	// TODO: 여기에 컨트롤 알림 처리기 코드를 추가합니다.
	m_nViewCams = 0xffff;
	dra_live_show(live, m_nViewCams);
//	dra_live_show_ex(live, 0, m_nViewCams, 0);
}



void CDVRLiveDlg::OnBnClickedLayout5x5Button()
{
	// TODO: 여기에 컨트롤 알림 처리기 코드를 추가합니다.
	m_nViewCams = 0xfffff;
	dra_live_show(live, m_nViewCams);
}

void CDVRLiveDlg::OnBnClickedCh01Button()
{
	// TODO: 여기에 컨트롤 알림 처리기 코드를 추가합니다.
	PtzInit(0);
	m_nCam = 0;
	dra_live_audio(live, m_nCam);
	dra_live_show(live, m_nViewCams<<m_nCam);

	static int toggle = 0;
	dra_live_alarm(live, 1<<m_nCam, (!!toggle)<<m_nCam);
	toggle = !toggle;
}

void CDVRLiveDlg::OnBnClickedCh02Button()
{
	// TODO: 여기에 컨트롤 알림 처리기 코드를 추가합니다.
	PtzInit(1);
	m_nCam = 1;
	dra_live_audio(live, m_nCam);
	dra_live_show(live, m_nViewCams<<m_nCam);
}

void CDVRLiveDlg::OnBnClickedCh03Button()
{
	// TODO: 여기에 컨트롤 알림 처리기 코드를 추가합니다.
	PtzInit(2);
	m_nCam = 2;
	dra_live_audio(live, m_nCam);
	dra_live_show(live, m_nViewCams<<m_nCam);
}

void CDVRLiveDlg::OnBnClickedCh04Button()
{
	// TODO: 여기에 컨트롤 알림 처리기 코드를 추가합니다.
	PtzInit(3);
	m_nCam = 3;
	dra_live_audio(live, m_nCam);
	dra_live_show(live, m_nViewCams<<m_nCam);
}

void CDVRLiveDlg::OnBnClickedCh05Button()
{
	// TODO: 여기에 컨트롤 알림 처리기 코드를 추가합니다.
	PtzInit(4);
	m_nCam = 4;
	dra_live_audio(live, m_nCam);
	dra_live_show(live, m_nViewCams<<m_nCam);
}

void CDVRLiveDlg::OnBnClickedCh06Button()
{
	// TODO: 여기에 컨트롤 알림 처리기 코드를 추가합니다.
	PtzInit(5);
	m_nCam = 5;
	dra_live_audio(live, m_nCam);
	dra_live_show(live, m_nViewCams<<m_nCam);
}

void CDVRLiveDlg::OnBnClickedCh07Button()
{
	// TODO: 여기에 컨트롤 알림 처리기 코드를 추가합니다.
	PtzInit(6);
	m_nCam = 6;
	dra_live_audio(live, m_nCam);
	dra_live_show(live, m_nViewCams<<m_nCam);
}

void CDVRLiveDlg::OnBnClickedCh08Button()
{
	// TODO: 여기에 컨트롤 알림 처리기 코드를 추가합니다.
	PtzInit(7);
	m_nCam = 7;
	dra_live_audio(live, m_nCam);
	dra_live_show(live, m_nViewCams<<m_nCam);
}

void CDVRLiveDlg::OnBnClickedCh09Button()
{
	// TODO: 여기에 컨트롤 알림 처리기 코드를 추가합니다.
	PtzInit(8);
	m_nCam = 8;
	dra_live_audio(live, m_nCam);
	dra_live_show(live, m_nViewCams<<m_nCam);
}

void CDVRLiveDlg::OnBnClickedCh10Button()
{
	// TODO: 여기에 컨트롤 알림 처리기 코드를 추가합니다.
	PtzInit(9);
	m_nCam = 9;
	dra_live_audio(live, m_nCam);
	dra_live_show(live, m_nViewCams<<m_nCam);
}

void CDVRLiveDlg::OnBnClickedCh11Button()
{
	// TODO: 여기에 컨트롤 알림 처리기 코드를 추가합니다.
	PtzInit(10);
	m_nCam = 10;
	dra_live_audio(live, m_nCam);
	dra_live_show(live, m_nViewCams<<m_nCam);
}

void CDVRLiveDlg::OnBnClickedCh12Button()
{
	// TODO: 여기에 컨트롤 알림 처리기 코드를 추가합니다.
	PtzInit(11);
	m_nCam = 11;
	dra_live_audio(live, m_nCam);
	dra_live_show(live, m_nViewCams<<m_nCam);
}

void CDVRLiveDlg::OnBnClickedCh13Button()
{
	// TODO: 여기에 컨트롤 알림 처리기 코드를 추가합니다.
	PtzInit(12);
	m_nCam = 12;
	dra_live_audio(live, m_nCam);
	dra_live_show(live, m_nViewCams<<m_nCam);
}

void CDVRLiveDlg::OnBnClickedCh14Button()
{
	// TODO: 여기에 컨트롤 알림 처리기 코드를 추가합니다.
	PtzInit(13);
	m_nCam = 13;
	dra_live_audio(live, m_nCam);
	dra_live_show(live, m_nViewCams<<m_nCam);
}

void CDVRLiveDlg::OnBnClickedCh15Button()
{
	// TODO: 여기에 컨트롤 알림 처리기 코드를 추가합니다.
	PtzInit(14);
	m_nCam = 14;
	dra_live_audio(live, m_nCam);
	dra_live_show(live, m_nViewCams<<m_nCam);
}

void CDVRLiveDlg::OnBnClickedCh16Button()
{
	// TODO: 여기에 컨트롤 알림 처리기 코드를 추가합니다.
	PtzInit(15);
	m_nCam = 15;
	dra_live_audio(live, m_nCam);
	dra_live_show(live, m_nViewCams<<m_nCam);
}

void CDVRLiveDlg::OnBnClickedCh17Button()
{
	// TODO: 여기에 컨트롤 알림 처리기 코드를 추가합니다.
	m_nCam = 16;
	PtzInit(m_nCam);
	dra_live_audio(live, m_nCam);
	dra_live_show(live, m_nViewCams<<m_nCam);
}

void CDVRLiveDlg::OnBnClickedCh18Button()
{
	// TODO: 여기에 컨트롤 알림 처리기 코드를 추가합니다.
	m_nCam = 17;
	PtzInit(m_nCam);
	dra_live_audio(live, m_nCam);
	dra_live_show(live, m_nViewCams<<m_nCam);
}

void CDVRLiveDlg::OnBnClickedCh19Button()
{
	// TODO: 여기에 컨트롤 알림 처리기 코드를 추가합니다.
	m_nCam = 18;
	PtzInit(m_nCam);
	dra_live_audio(live, m_nCam);
	dra_live_show(live, m_nViewCams<<m_nCam);
}

void CDVRLiveDlg::OnBnClickedCh20Button()
{
	// TODO: 여기에 컨트롤 알림 처리기 코드를 추가합니다.
	m_nCam = 19;
	PtzInit(m_nCam);
	dra_live_audio(live, m_nCam);
	dra_live_show(live, m_nViewCams<<m_nCam);
}


void CDVRLiveDlg::PtzInit(int nCam)
{
	m_nCam = nCam;
	if (nCam < 0 || nCam >= 16)
	{
		m_editPtzCam.SetWindowTextA("");
		return;
	}

	CString strEdit;
	strEdit.Format("Cam%d", nCam+1);

	if (m_strPtz[nCam].GetLength() > 0)
	{
		strEdit += " - ";
		strEdit += m_strPtz[nCam];
	}
	m_editPtzCam.SetWindowText(strEdit);
}


static int StrToPtzCmd(LPCTSTR szKey)
{
	CString	strKey = szKey;
	if (strKey == "Up")
	{
		return DRA_PTC_TILT_UP;
	}
	else if (strKey == "Down")
	{
		return DRA_PTC_TILT_DOWN;
	}
	else if (strKey == "Left")
	{
		return DRA_PTC_PAN_LEFT;
	}
	else if (strKey == "Right")
	{
		return DRA_PTC_PAN_RIGHT;
	}
	else if (strKey == "ZoomP")
	{
		return DRA_PTC_ZOOM_IN;
	}
	else if (strKey == "ZoomM")
	{
		return DRA_PTC_ZOOM_OUT;
	}
	else if (strKey == "FocusP")
	{
		return DRA_PTC_FOCUS_IN;
	}
	else if (strKey == "FocusM")
	{
		return DRA_PTC_FOCUS_OUT;
	}
	else if (strKey == "IrisP")
	{
		return DRA_PTC_IRIS_IN;
	}
	else if (strKey == "IrisM")
	{
		return DRA_PTC_IRIS_OUT;
	}
	else
	{
		return DRA_PTC_STOP;
	}
}


LRESULT CDVRLiveDlg::OnKeyDown(WPARAM KeyType, LPARAM Key)
{
	LPCTSTR szKeyType = (LPCTSTR)KeyType;
	LPCTSTR szKey = (LPCTSTR)Key;
	TRACE("OnKeyDown.. szKeyType:%s szKey:%s\n", szKeyType, szKey);
	CString	strKeyType = szKeyType;
	if (strKeyType == "PTZ")
	{
		dra_live_ptz(live, StrToPtzCmd(szKey), m_nCam, (m_nCam+1)*3);
	}
	return 0;
}

LRESULT CDVRLiveDlg::OnKeyRepeat(WPARAM KeyType, LPARAM Key)
{
	LPCTSTR szKeyType = (LPCTSTR)KeyType;
	LPCTSTR szKey = (LPCTSTR)Key;
	TRACE("OnKeyRepeat.. szKeyType:%s szKey:%s\n", szKeyType, szKey);
	CString	strKeyType = szKeyType;
	if (strKeyType == "PTZ")
	{
		dra_live_ptz(live, StrToPtzCmd(szKey), m_nCam, (m_nCam+1)*3);
	}
	return 0;
}

LRESULT CDVRLiveDlg::OnKeyUp(WPARAM KeyType, LPARAM Key)
{
	LPCTSTR szKeyType = (LPCTSTR)KeyType;
	LPCTSTR szKey = (LPCTSTR)Key;
	TRACE("OnKeyUp.. szKeyType:%s szKey:%s\n", szKeyType, szKey);
	CString	strKeyType = szKeyType;
	if (strKeyType == "PTZ")
	{
		dra_live_ptz(live, DRA_PTC_STOP, m_nCam, 0);
	}
	return 0;
}


int CDVRLiveDlg::FnDvrNotify(void *pVoid, int cb_type, long value)
{
	CDVRLiveDlg *pThis = (CDVRLiveDlg *)pVoid;
	return pThis->DvrNotify(cb_type, value);
}


int CDVRLiveDlg::DvrNotify(int cb_type, int value)
{
	
	switch (cb_type)
	{
	case CB_DRA_CONNECT:
		if (value == 0)
		{
			int k;
			char szptz[100] = "";
			for (k=0; k<dra_num_cam(live); k++)
			{
				dra_get_ptz_driver(live, k, szptz, 99);
				m_strPtz[k] = szptz;
			}
			PtzInit(0);

			if ( dra_connected(live) )
			{
				TRACE("connected!!\n");
			}

			for (k=0; k<min(dra_num_cam(live), 16); k++)
			{
				if (dra_cam_valid(live, k))
				{
					char szCam[100] = "";
					dra_get_cam_name(live, k, szCam, 99);
					TRACE("k:%d name:%s\n", k, szCam);
				}
			}
			char szDvrName[100]="";
			dra_get_dvr_name(live, szDvrName, 99);
			TRACE("dvr_name:%s\n", szDvrName);

			unsigned int ver;
			dra_get_data(live, "dvr version", &ver);
			TRACE("ver:%08x\n", ver);

			int audioCount = dra_num_audio(live);
			TRACE("audioCount: %d \n", audioCount);
			int sensorCount = dra_num_sensor(live);
			TRACE("sensorCount: %d \n", sensorCount);
			int alarmcount = dra_num_alarm(live);
			TRACE("alarmCount: %d \n", alarmcount);

			int authority = dra_get_authority(live);

			if (authority & DRA_AUTH_SETUP)
				OutputDebugStringA("[auth] setup \n");
			if (authority & DRA_AUTH_SEARCH)
				OutputDebugStringA("[auth] search \n");
			if (authority & DRA_AUTH_BACKUP)
				OutputDebugStringA("[auth] backup \n");
			if (authority & DRA_AUTH_PTZ)
				OutputDebugStringA("[auth] PTZ \n");
			if (authority & DRA_AUTH_NETWORK)
				OutputDebugStringA("[auth] network \n");

		}
		break;
	case CB_DRA_EXIT:
		if (m_bValid)
		{
			if (value)
			{
				char sz_reason[1000];
				dra_get_reason(live, sz_reason, 999);
				MessageBox(sz_reason);
			}
			PostMessage(WM_COMMAND, MAKEWPARAM(IDC_VIEWER_DISCONNECT, BN_CLICKED ));
		}
		break;
	case CB_LIVE_SD_INFO:
		{
			dra_sd_info_t	*sdinfo = (dra_sd_info_t *)value;
			TRACE("CB_LIVE_SD_INFO.. num_hdd:%d\n", sdinfo->num_hdd);
			TRACE("CB_LIVE_SD_INFO.. mirror:%d\n", sdinfo->mirror);
			TRACE("CB_LIVE_SD_INFO.. smart_on:%d\n", sdinfo->smart_on);
			TRACE("CB_LIVE_SD_INFO.. total_size:%f\n", sdinfo->total_size);
			TRACE("CB_LIVE_SD_INFO.. percent:%f\n", sdinfo->percent);
			for(int it = 0; it < sdinfo->num_hdd; it++)
			{
				TRACE("CB_LIVE_SD_INFO.. hdd_type:%d\n", sdinfo->hdd_type[it]);
				TRACE("CB_LIVE_SD_INFO.. hdd_size:%f\n", sdinfo->hdd_size[it]);
				TRACE("CB_LIVE_SD_INFO.. hdd_used:%f\n", sdinfo->hdd_used[it]);
				TRACE("CB_LIVE_SD_INFO.. smart_num_test:%d\n", sdinfo->smart_num_test[it]);
				TRACE("CB_LIVE_SD_INFO.. smart_num_error:%d\n", sdinfo->smart_num_error[it]);
				TRACE("CB_LIVE_SD_INFO.. smart_temp:%d\n", sdinfo->smart_temp[it]);
			}
		}
		break;
	case CB_LIVE_HEALTH_INFO:
		{
			dra_health_t *health = (dra_health_t*)value;
			TRACE("CB_LIVE_HEALTH_INFO.. num_network_used:%d\n", health->num_network_used);
			TRACE("CB_LIVE_HEALTH_INFO.. total_hdd_size:%f\n", health->total_hdd_size);
			TRACE("CB_LIVE_HEALTH_INFO.. total_hdd_used:%d\n", health->total_hdd_used);
			TRACE("CB_LIVE_HEALTH_INFO.. rec_first %d-%d-%d %d:%d:%d:%d\n", health->rec_first.year, health->rec_first.month, health->rec_first.mday, health->rec_first.hour, health->rec_first.min, health->rec_first.sec, health->rec_first.milli);
			TRACE("CB_LIVE_HEALTH_INFO.. rec_last %d-%d-%d %d:%d:%d:%d\n", health->rec_last.year, health->rec_last.month, health->rec_last.mday, health->rec_last.hour, health->rec_last.min, health->rec_last.sec, health->rec_last.milli);
			TRACE("CB_LIVE_HEALTH_INFO.. num_hdd:%d\n", health->num_hdd);
			for(int it = 0; it < health->num_hdd; it++)
			{
				TRACE("CB_LIVE_HEALTH_INFO.. hdd_type:%d\n", health->hdd_type[it]);
				TRACE("CB_LIVE_HEALTH_INFO.. smart_temp:%d\n", health->smart_temp[it]);
			}
		}
		break;
	case CB_LIVE_COLOR:
		{
			int num_cam = dra_num_cam(live);
			dra_color_t *color = (dra_color_t *)value;
			int ch;
			for (ch=0; ch<num_cam; ch++)
			{
				TRACE("CB_LIVE_COLOR.. ch:%d on:%d bri:%d sat:%d hue:%d con:%d\n", ch, color->on, color->bri, color->sat, color->hue, color->con);
			}
		}
		break;
	case CB_LIVE_PANIC_RECORD:
		{
		}
		break;
	case CB_LIVE_BACKUP_START:
		{
			if (value)
			{
				char sz_reason[1000];
				dra_get_reason(live, sz_reason, 999);
				MessageBox(sz_reason);
			}
		}
		break;
	case CB_LIVE_BACKUP_STOP:
		{
		}
		break;
	case CB_LIVE_BACKUP_PROG:
		{
			double total_size;
			dra_time_t first;
			dra_time_t last;
			dra_live_get_backup_info(live, &total_size, &first, &last);
			TRACE("CB_LIVE_BACKUP_PROG.. total_size:%.1f first(%02d:%02d:%02d) last(%02d:%02d:%02d)\n", 
				total_size,
				first.hour, first.min, first.sec,
				last.hour, last.min, last.sec);
		}
		break;
	case CB_LIVE_DOWNLOAD_BACKUP_PLAYER:
		{
			TRACE("value:%d\n", value);
			char sz_reason[1000];
			dra_get_reason(live, sz_reason, 999);
			MessageBox(sz_reason);
		}
		break;
	case CB_LIVE_ALARM_NAME:
		{
			int num_alarm = dra_num_alarm(live);
			int k;
			for (k=0; k<num_alarm; k++)
			{
				char szname[128];
				dra_live_get_alarm_name(live, k, szname, sizeof(szname));
				TRACE("CB_LIVE_ALARM_NAME.. ch:%d szname:%s\n", k, szname);
			}
		}
		break;
	}

	return 0;
}

int CDVRLiveDlg::FnDvrAv(void *pVoid, int cam, dra_time_t *tm, dra_image_t *img, dra_stream_t *vstream, dra_sound_t *snd)
{
	CDVRLiveDlg *pThis = (CDVRLiveDlg *)pVoid;
	return pThis->DvrAv(cam, tm, img, vstream, snd);
}

int CDVRLiveDlg::DvrAv(int ch, dra_time_t *tm, dra_image_t *img, dra_stream_t *vstream, dra_sound_t *snd)
{
	if (ch<0 || ch>=dra_num_cam(live))
		return -1;

	if (!m_bValid)
		return -1;

	if (tm)
	{
		char tmp[100];
		sprintf(tmp, "%04d/%02d/%02d %02d:%02d:%02d", tm->year, tm->month, tm->mday, tm->hour, tm->min, tm->sec);
		m_editTime.SetWindowText(tmp);
	}

	m_lock.Lock();

	if (vstream)
	{
		char tmp[100];
		sprintf(tmp, "[NO_FFMPEG] ch=%d, width=%d, height=%d, len=%d \n", ch, vstream->width, vstream->height, vstream->len);
		OutputDebugStringA(tmp);
	}

	if (img)
	{
		CRect	rt;
		int		sx, sy, cx, cy, row;

		m_wndScreen.GetClientRect(&rt);
		int count = dra_num_cam(live);
		//if (dra_num_cam(live) > 16) row = 5;
		if (dra_num_cam(live) > 20) row = 6;
		else if(dra_num_cam(live) == 20) row = 5;

		else if(dra_num_cam(live) == 16)	row	= 4;
		else if(dra_num_cam(live) == 8) row	= 3;
		else if(dra_num_cam(live) == 4) row	= 2;
		else row = 1;
		cx	= rt.Width() / row;
		cy	= rt.Height() / row;
// 		sx	= cx * (ch % row);
// 		sy	= cy * (ch / row);

		sx	= cx * (0 % row);
		sy	= cy * (0 / row);

		cx=m_cxScreen;
		cy=m_cyScreen;


#if 1	// DDRAW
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
		RECT rcSrc;
		rcSrc.left = rcSrc.top = 0;
		rcSrc.right = img->width;
		rcSrc.bottom = img->height;

		LPBYTE buf[3];
		buf[0] = (LPBYTE)img->buf[0];
		buf[1] = (LPBYTE)img->buf[1];
		buf[2] = (LPBYTE)img->buf[2];
//		m_imgWid	= img->width;
//		m_imgHi		= img->height;

		if (buf[0] == NULL || buf[1] == NULL || buf[2] == NULL)
			return -1;
		
//		YCbCrtoRGB(m_pBuff, buf[0], buf[1], buf[2], img->width, img->height, img->pitch);
		int r_cx, r_cy;
		r_cx = r_cy = 0;
		YCbCrtoRGB(m_pBuff[ch], buf[0], buf[1], buf[2], img->width, img->height, img->pitch, img->width, img->height, &r_cx, &r_cy);

		if(m_wndScreen.GetSafeHwnd())
		{
			CDC		*pdc, memdc;
			CBitmap	bm, *oldbm;
			BITMAPINFOHEADER	bmif;
			memset(&bmif, 0, sizeof(bmif));
			bmif.biSize		= sizeof(BITMAPINFOHEADER);
			bmif.biWidth	= img->width;
			bmif.biHeight	= img->height;
			bmif.biPlanes	= 1;
			bmif.biBitCount	= 24;
			bmif.biCompression	= BI_RGB;
			bmif.biSizeImage	= img->width * img->height * 3;


			pdc	= m_wndScreen.GetDC();
			memdc.CreateCompatibleDC(pdc);
			bm.CreateCompatibleBitmap(pdc, rt.Width(), rt.Height());
			oldbm	= (CBitmap*)memdc.SelectObject(&bm);
			memdc.SetStretchBltMode(COLORONCOLOR);
			::StretchDIBits(memdc.GetSafeHdc(),
				sx, sy,
				cx, cy,//rt.Width(), rt.Height(),
				0, 0, 
				img->width, img->height,
				m_pBuff[ch],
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
#if defined(WAVE_OUT)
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


#elif defined(TEST_DAVAUDIO)
		if (m_bAudio == FALSE)
		{
			dav_audio_start(audio, m_hWnd, snd->sampling);
			m_bAudio = TRUE;
		}
		short *p = (short *)snd->buf;
		int tick = tm->hour*3600*1000 + tm->min*60*1000 + tm->sec*1000 + tm->milli;
		dav_audio_fill_buffer(audio, p, snd->len, tick, 0);
#else
		if (m_bAudio == FALSE)
		{
			DS_Init(GetSafeHwnd(), 6060, AUD_UNIT_SIZE);
			DS_Play();

			unsigned char nbuf[AUD_UNIT_SIZE];
			memset(nbuf, 0, AUD_UNIT_SIZE);
			DS_FillSound((SHORT *)nbuf, AUD_UNIT_SIZE);
			DS_FillSound((SHORT *)nbuf, AUD_UNIT_SIZE);
			DS_FillSound((SHORT *)nbuf, AUD_UNIT_SIZE);
			m_bAudio = TRUE;
		}
		int nPage = snd->len / AUD_UNIT_SIZE;
		int k;
		unsigned char *p = (unsigned char *)snd->buf;
		TRACE("DvrAv.. len:%d nPage:%d\n", snd->len, nPage);
		for (k=0; k<nPage; k++)
		{
			DS_FillSound((SHORT *)&p[k*AUD_UNIT_SIZE], AUD_UNIT_SIZE);
		}
#endif
	}
	return 0;
}

int CDVRLiveDlg::FnDvrEvent(void *pVoid, dra_time_t *tm, int event_type, int event_ch, const char *event_text)
{
	CDVRLiveDlg *pThis = (CDVRLiveDlg *)pVoid;
	return pThis->DvrEvent(tm, event_type, event_ch, event_text);
}

int CDVRLiveDlg::DvrEvent(dra_time_t *tm, int event_type, int event_ch, const char *event_text)
{
	if (!m_bValid)
		return -1;

	// TBD
//	return 0;

	char szt[1000];
//	sprintf(szt, "%04d/%02d/%02d %02d:%02d:%02d ==> ", tm->year, tm->month, tm->mday, tm->hour, tm->min, tm->sec);
	sprintf(szt, "%02d:%02d:%02d ==> ", tm->hour, tm->min, tm->sec);

	char szt2[1000];
	switch (event_type)
	{
/*	case DRA_LET_SENSOR:
		sprintf(szt2, "Sensor%d %s", event_ch+1, event_text);
		break;
	case DRA_LET_MOTION:
		sprintf(szt2, "Motion%d %s", event_ch+1, event_text);
		break;
	case DRA_LET_TEXTIN:
		sprintf(szt2, "Textin%d %s", event_ch+1, event_text);
		break;
	case DRA_LET_VLOSS:
		sprintf(szt2, "VideoLoss%d %s", event_ch+1, event_text);
		break;
	case DRA_LET_SYSTEM:
		strcpy(szt2, event_text);
		break;
*/	
	case DRA_LET_RECORD:
		sprintf(szt2, "Record%d %s", event_ch+1, event_text);
		break;
	case DRA_LET_CAMOFF:
		sprintf(szt2, "CamOff%d %s", event_ch+1, event_text);
		break;
	case DRA_LET_COVERT:
		sprintf(szt2, "Covert%d %s", event_ch+1, event_text);
		break;
	case DRA_LET_ALARM:
		sprintf(szt2, "Alarm%d %s", event_ch+1, event_text);
		break;
	default:
		return -1;
	}
	strcat(szt, szt2);


	int nNum = m_listEvent.GetItemCount();
	char szCount[100];
	sprintf(szCount, "%d", nNum+1);
	int nIndex = m_listEvent.InsertItem(nNum, szCount);

	m_listEvent.SetItemText(nIndex, 1, szt);


	return 0;
}



void CDVRLiveDlg::OnBnClickedSdinfo()
{
	// TODO: 여기에 컨트롤 알림 처리기 코드를 추가합니다.
	dra_live_check_sd_info(live);
//	dra_live_download_backup_player(live, "BackupXxx.exe");
//	dra_live_download_backup_player(live, "e:\\src\\common\\bin\\BackupPlayer.exe");
	dra_live_check_alarm_name(live);
	

	static int stage = 0;

	if (stage == 0)
	{
		dra_live_check_color(live);
	}
	else if (stage == 1)
	{
		dra_color_t color;
		memset(&color, 0, sizeof(color));
		color.bri = 90;
		color.sat = color.hue = color.con = 50;
		dra_live_set_color(live, 0, &color);
	}
	else if (stage == 2)
	{
		dra_live_apply_color(live, 0);
	}
	else if (stage == 3)
	{
		dra_live_panic_record(live, 1);
	}
	else if (stage == 4)
	{
		dra_live_panic_record(live, 0);
	}

	stage = (stage + 1) % 5;
}

void CDVRLiveDlg::OnTimer(UINT_PTR nIDEvent)
{
	// TODO: 여기에 메시지 처리기 코드를 추가 및/또는 기본값을 호출합니다.

	if(nIDEvent == 1)
	{
		KillTimer(nIDEvent);
		
		// 채널 수 선택
		m_nViewCams = 0x0001;
		dra_live_show(live, m_nViewCams);
		// 카메라 선택		
		PtzInit(m_nChannel);
		m_nCam = m_nChannel;
		dra_live_audio(live, m_nCam);
		dra_live_show(live, m_nViewCams<<m_nCam);
	}	
	else if(nIDEvent == 2)
	{
		KillTimer(nIDEvent);

	}

	CDialog::OnTimer(nIDEvent);
}
void CDVRLiveDlg::OnBnClickedBtClose()
{
	// TODO: 여기에 컨트롤 알림 처리기 코드를 추가합니다.

// 	CDialog::OnClose();
// 	PostQuitMessage(WM_CLOSE); 
	EndDialog(WM_CLOSE);
}

void CDVRLiveDlg::OnBnClickedBtMax()
{
	// TODO: 여기에 컨트롤 알림 처리기 코드를 추가합니다.
	DDX_Term();

	int x , y;
	x = GetSystemMetrics(SM_CXSCREEN);
	y = GetSystemMetrics(SM_CYSCREEN);

	m_cxScreen =x - 12;
	m_cyScreen =y - 35;

	//SetWindowPos(NULL, 0, 0, x, y, SWP_SHOWWINDOW);
	MoveWindow(0, 0, x, y);
 	//m_editTime.MoveWindow(m_cxScreen - 150, 5, 150, 24);	
	m_editTime.ShowWindow(SW_HIDE);
	m_wndScreen.MoveWindow(SCREEN_SX, SCREEN_SY, m_cxScreen, m_cyScreen);
	SetRect(&m_rcScreen, SCREEN_SX, SCREEN_SY, SCREEN_SX+m_cxScreen, SCREEN_SY+m_cyScreen);

	RECT rc;
	m_wndScreen.GetClientRect(&rc);
	DDX_Init(m_wndScreen.GetSafeHwnd());

}
