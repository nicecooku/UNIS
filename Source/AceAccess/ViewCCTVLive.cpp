// ViewCCTVLive.cpp : implementation file
//

#include "stdafx.h"
#include APP_HEADER_FILE
#include "PreDef.h"
#include "aceaccess.h"



#include "MainFrm.h"
#include "ViewCCTVLive.h"

#ifdef _NVR
#include "CCTVEventRecDlg.h"
#include "CCTVFullScreenDlg.h"
#include "Util.h"
#endif //_NVR

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CViewCCTVLive

IMPLEMENT_DYNCREATE(CViewCCTVLive, CFormView)

CViewCCTVLive::CViewCCTVLive()
	: CFormView(CViewCCTVLive::IDD)
{
	//{{AFX_DATA_INIT(CViewCCTVLive)
	//}}AFX_DATA_INIT

	after_initial = 0;
	bLoad = FALSE;
	bFullRecord = FALSE;
	m_nExpandChannel = 0;
	m_bFullScreen = FALSE;

	for(int i = 0; i < 4; i++)
	{
		m_nActiveChannel[i] = 0;
	}
}

CViewCCTVLive::~CViewCCTVLive()
{
}

void CViewCCTVLive::DoDataExchange(CDataExchange* pDX)
{
	CFormView::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CViewCCTVLive)
	DDX_Control(pDX, IDC_BTN_FULL, m_ctl_BtnFull);
	DDX_Control(pDX, IDC_BTN_UP, m_ctl_ArrowUp);
	DDX_Control(pDX, IDC_BTN_STOP, m_ctl_ArrowStop);
	DDX_Control(pDX, IDC_BTN_RIGHTUP, m_ctl_ArrowRightUp);
	DDX_Control(pDX, IDC_BTN_RIGHTDOWN, m_ctl_ArrowRightDown);
	DDX_Control(pDX, IDC_BTN_RIGHT, m_ctl_ArrowRight);
	DDX_Control(pDX, IDC_BTN_LEFTUP, m_ctl_ArrowLeftUp);
	DDX_Control(pDX, IDC_BTN_LEFTDOWN, m_ctl_ArrowLeftDown);
	DDX_Control(pDX, IDC_BTN_LEFT, m_ctl_ArrowLeft);
	DDX_Control(pDX, IDC_BTN_DOWN, m_ctl_ArrowDown);
	DDX_Control(pDX, IDC_BTN_PRESET_SAVE, m_ctl_PresetSave);
	DDX_Control(pDX, IDC_BTN_PRESET_MOVE, m_ctl_PresetMove);
	DDX_Control(pDX, IDC_BTN_PRESET_DELETE, m_ctl_PresetDelete);
	DDX_Control(pDX, IDC_IMG_REALLOG, m_Img_RealLog);
	DDX_Control(pDX, IDC_TREE_CHANNEL, m_ctl_TreeChannel);
	DDX_Control(pDX, IDC_PICTURE3, m_ctl_Picture3);
	DDX_Control(pDX, IDC_PICTURE2, m_ctl_Picture2);
	DDX_Control(pDX, IDC_PICTURE1, m_ctl_Picture1);
	DDX_Control(pDX, IDC_LIST_EVENT, m_lcevent);
	DDX_Control(pDX, IDC_PICTURE4, m_ctl_Picture4);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CViewCCTVLive, CFormView)
	//{{AFX_MSG_MAP(CViewCCTVLive)
	ON_MESSAGE(UM_SOCKET_RECEIVE, OnSocketReceive)
	ON_WM_SIZE()
	ON_NOTIFY(NM_CLICK, IDC_LIST_EVENT, OnClickListEvent)
	ON_WM_TIMER()
	ON_WM_DESTROY()
	ON_WM_CTLCOLOR()
	ON_WM_LBUTTONDBLCLK()
	ON_BN_CLICKED(IDC_BTN_FULL, OnBtnFull)
	ON_NOTIFY(NM_CUSTOMDRAW, IDC_TREE_CHANNEL, OnCustomDrawTree)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()


/////////////////////////////////////////////////////////////////////////////
// CViewCCTVLive diagnostics

#ifdef _DEBUG
void CViewCCTVLive::AssertValid() const
{
	CFormView::AssertValid();
}

void CViewCCTVLive::Dump(CDumpContext& dc) const
{
	CFormView::Dump(dc);
}
#endif //_DEBUG


void CViewCCTVLive::OnInitialUpdate() 
{
	CFormView::OnInitialUpdate();
	
#ifdef _NVR
	after_initial = 1;

	theApp.pSocket->RegisterWnd(this->m_hWnd);

	m_backBrush.CreateSolidBrush(BLACK);
	m_nullBrush.CreateStockObject(NULL_BRUSH);

	RefreshControls();
	GetDeviceInfo();

	m_ctl_TreeChannel.SetBkColor(RGB(0, 0, 0));

	RegisterHotKey(m_hWnd, 3, MOD_ALT, VK_TAB);

	CString strLicense;
	strLicense.Format(_T("Checking License..."));
	UpdateLicenseText(strLicense);
#endif //_NVR
}




/////////////////////////////////////////////////////////////////////////////
// CViewCCTVLive message handlers

void CViewCCTVLive::OnSize(UINT nType, int cx, int cy) 
{
	CFormView::OnSize(nType, cx, cy);
	
	// TODO: Add your message handler code here
	if(after_initial)
	{
		//센터세로 분할바 
		CRect rcControl, rcScreen, rcClient;

		GetClientRect(&rcClient);		
		int nTopbarHeight = 25;		//상단바 높이
		int nLeftbarWidth = 28;		//좌측바 넓이
		int nRightbarWidth = 26;	//우측바 넓이
		int nBottomHeight = 150;	//하단바 높이
		int nBottomSideWidth = 167;		//좌우측만
		int nBottomCenterWidth = 300;
		int nWidthGap = 0;
		int nHeightGap = 0;

		int nCrossWidth = 3;	//라이브영상 십자가의 세로부분의 넓이
		int nCrossHeight = 4;	//라이브영상 십자가의 가로부분의 높이

		int nScreenHeight;
		int nScreenWidth;
		int nBarWidth;
		int nTreeWidth;
		int nBarHeight;

		//가로측정
		int nHorizonScreenHeight = (rcClient.Height()* 5 )/6  - (nBottomHeight + nTopbarHeight);
		int nHorizonScreenWidth = (nHorizonScreenHeight * 16)/9;
		int nHorizonBarWidth = nLeftbarWidth + nRightbarWidth + nHorizonScreenWidth;
		int nHorizonTreeWidth = rcClient.Width() - nHorizonBarWidth;
		int nHorizonBarHeight = nTopbarHeight + nHorizonScreenHeight;		
		//세로 측정
		int nVerticalTreeWidth = rcClient.Width() / 6;	//Tree 컨트롤 넓이		
		int nVerticalBarWidth = rcClient.Width() - (nVerticalTreeWidth + nWidthGap);
		int nVerticalScreenWidth = rcClient.Width() - (nVerticalTreeWidth + nWidthGap) - (nLeftbarWidth + nRightbarWidth);
		int nVerticalScreenHeight = (nVerticalScreenWidth*9)/16;
		int nVerticalBarHeight = nTopbarHeight + nVerticalScreenHeight;

		//가로와 세로중 짧은것 기준으로 설정한다. (해상도에 따라 다르게 처리함)
		if(nHorizonTreeWidth > rcClient.Height() - nVerticalBarHeight)
		{
			nScreenHeight = nHorizonScreenHeight;
			nScreenWidth = nHorizonScreenWidth;
			nBarWidth = nHorizonBarWidth;
			nTreeWidth = nHorizonTreeWidth;
			nBarHeight = nHorizonBarHeight;
		}
		else
		{
			nScreenHeight = nVerticalScreenHeight;
			nScreenWidth = nVerticalScreenWidth;
			nBarWidth = nVerticalBarWidth;
			nTreeWidth = nVerticalTreeWidth;
			nBarHeight = nVerticalBarHeight;
		}


		//테두리
		int nBoxTopPos = nBarHeight - 9;
		GetDlgItem(IDC_IMG_TOPBAR)->MoveWindow(0, 0, nBarWidth, nTopbarHeight);
		GetDlgItem(IDC_IMG_LEFTBAR)->MoveWindow(0, 0, nLeftbarWidth, nBarHeight);
		GetDlgItem(IDC_IMG_RIGHTBAR)->MoveWindow(nBarWidth - nRightbarWidth, 0, nRightbarWidth, nBarHeight);
		//GetDlgItem(IDC_IMG_BOTTOMBAR)->MoveWindow(0, nBarHeight, nBarWidth, nBottomHeight);

		
		GetDlgItem(IDC_IMG_LEFTDOWNBAR)->MoveWindow(0, nBarHeight , nBottomSideWidth, nBottomHeight);
		GetDlgItem(IDC_IMG_CENTERDOWNBAR)->MoveWindow((nBarWidth/2)-(nBottomCenterWidth/2), nBarHeight, nBottomCenterWidth, nBottomHeight);		
		GetDlgItem(IDC_IMG_RIGHTDOWNBAR)->MoveWindow(nBarWidth - nBottomSideWidth, nBarHeight, nBottomSideWidth, nBottomHeight);
		GetDlgItem(IDC_IMG_BAR1)->MoveWindow(nBottomSideWidth, nBarHeight, (nBarWidth/2)-(nBottomCenterWidth/2)-nBottomSideWidth  ,nBottomHeight);
		GetDlgItem(IDC_IMG_BAR2)->MoveWindow(nBarWidth/2 + (nBottomCenterWidth/2), nBarHeight , (nBarWidth - nBottomSideWidth) - (nBarWidth/2 + (nBottomCenterWidth/2)) ,nBottomHeight);
//		m_ctl_PresetMove.MoveWindow(0 + 25, nBoxTopPos + 20 + 30, 24, 18);
//		m_ctl_PresetSave.MoveWindow(0 + 25 + 30, nBoxTopPos + 20 + 30, 24, 18);
//		m_ctl_PresetDelete.MoveWindow(0 + 25 + 30 + 24 + 6, nBoxTopPos + 20 + 30, 24, 18);

		//Control Arrow
		int nBaseX = 7 + nBarWidth - 5;	//우측을 기준
		int nBaseY = 7 + nBoxTopPos;
		int nArrowWidth = 19;
		int nArrowHeight = 21;
		int nArrowWidthGap = 10;
		int nArrowHeightGap = 6;
		m_ctl_ArrowRightUp.MoveWindow(	nBaseX - (nArrowWidthGap*1) - (nArrowWidth*1), nBaseY + (nArrowHeightGap*1), nArrowWidth, nArrowHeight);
		m_ctl_ArrowUp.MoveWindow(		nBaseX - (nArrowWidthGap*2) - (nArrowWidth*2), nBaseY + (nArrowHeightGap*1), nArrowWidth, nArrowHeight);
		m_ctl_ArrowLeftUp.MoveWindow(	nBaseX - (nArrowWidthGap*3) - (nArrowWidth*3), nBaseY + (nArrowHeightGap*1), nArrowWidth, nArrowHeight);
		m_ctl_ArrowRight.MoveWindow(	nBaseX - (nArrowWidthGap*1) - (nArrowWidth*1), nBaseY + (nArrowHeightGap*2) + (nArrowHeight*1), nArrowWidth, nArrowHeight);
		m_ctl_ArrowStop.MoveWindow(		nBaseX - (nArrowWidthGap*2) - (nArrowWidth*2), nBaseY + (nArrowHeightGap*2) + (nArrowHeight*1), nArrowWidth, nArrowHeight);
		m_ctl_ArrowLeft.MoveWindow(		nBaseX - (nArrowWidthGap*3) - (nArrowWidth*3), nBaseY + (nArrowHeightGap*2) + (nArrowHeight*1), nArrowWidth, nArrowHeight);
		//m_ctl_ArrowRightDown.MoveWindow(nBaseX - (nArrowWidthGap*1) - (nArrowWidth*1), nBaseY + (nArrowHeightGap*3) + (nArrowHeight*2), nArrowWidth, nArrowHeight);
		m_ctl_ArrowDown.MoveWindow(		nBaseX - (nArrowWidthGap*2) - (nArrowWidth*2), nBaseY + (nArrowHeightGap*3) + (nArrowHeight*2), nArrowWidth, nArrowHeight);
		m_ctl_ArrowLeftDown.MoveWindow( nBaseX - (nArrowWidthGap*3) - (nArrowWidth*3), nBaseY + (nArrowHeightGap*3) + (nArrowHeight*2), nArrowWidth, nArrowHeight);

		m_ctl_ArrowRightDown.MoveWindow(nBarWidth - 79, nBarHeight + 89, nArrowWidth, nArrowHeight);

		m_ctl_BtnFull.MoveWindow(nBarWidth - 40, nBarHeight + 110,  25, 25);


		//License Text
		HFONT hFontEdit;
		hFontEdit = CreateFont(rcClient.Width()/100 + 4,0,0,0,FW_BLACK,0,0,0,HANGEUL_CHARSET,3,2,1,VARIABLE_PITCH | FF_ROMAN, "Arial");
		GetDlgItem(IDC_ST_LICENSE)->SendMessage(WM_SETFONT, (WPARAM)hFontEdit, MAKELPARAM(FALSE, 0));
		GetDlgItem(IDC_ST_LICENSE)->MoveWindow(0, nBaseY + 10, nBarWidth, 20);
		//GetDlgItem(IDC_ST_LICENSE)->MoveWindow(nBarWidth/2 - (nScreenWidth/2), nBaseY + 10, nScreenWidth, 20);

		//CCTV Viewer
		if(m_nExpandChannel == 0)
		{
			GetDlgItem(IDC_IMG_WIDTH)->ShowWindow(SW_SHOW);
			GetDlgItem(IDC_IMG_HEIGHT)->ShowWindow(SW_SHOW);

			GetDlgItem(IDC_IMG_WIDTH)->MoveWindow(nLeftbarWidth + 2, nTopbarHeight + (nScreenHeight-nCrossHeight)/2, nScreenWidth - 2, 4);
			GetDlgItem(IDC_IMG_HEIGHT)->MoveWindow(nLeftbarWidth + (nScreenWidth-nCrossWidth)/2, nTopbarHeight - 3,  3, nScreenHeight);

			m_ctl_Picture1.MoveWindow(nLeftbarWidth, nTopbarHeight, (nScreenWidth-nCrossHeight)/2, (nScreenHeight-nCrossHeight)/2);
			m_ctl_Picture2.MoveWindow(nLeftbarWidth + nCrossHeight + (nScreenWidth-nCrossHeight)/2, nTopbarHeight, (nScreenWidth-nCrossWidth)/2, (nScreenHeight - nCrossHeight)/2);
			m_ctl_Picture3.MoveWindow(nLeftbarWidth, nTopbarHeight + nCrossHeight + (nScreenHeight-nCrossHeight)/2, (nScreenWidth-nCrossHeight)/2 , (nScreenHeight-nCrossHeight)/2);
			m_ctl_Picture4.MoveWindow(nLeftbarWidth + nCrossHeight + (nScreenWidth-nCrossHeight)/2, nTopbarHeight + nCrossHeight + (nScreenHeight-nCrossHeight)/2 , (nScreenWidth-nCrossWidth)/2, (nScreenHeight - nCrossHeight)/2);			
		}
		else
		{			
			GetDlgItem(IDC_IMG_WIDTH)->ShowWindow(SW_HIDE);
			GetDlgItem(IDC_IMG_HEIGHT)->ShowWindow(SW_HIDE);
			if( m_nExpandChannel == 1)
			{
				m_ctl_Picture1.MoveWindow(nLeftbarWidth, nTopbarHeight, nScreenWidth, nScreenHeight);
				m_ctl_Picture1.BringWindowToTop();
				m_ctl_Picture2.ShowWindow(SW_HIDE);
				m_ctl_Picture3.ShowWindow(SW_HIDE);
				m_ctl_Picture4.ShowWindow(SW_HIDE);
			}
		
			else if( m_nExpandChannel = 2 )
			{
				m_ctl_Picture1.ShowWindow(SW_HIDE);
				m_ctl_Picture2.MoveWindow(nLeftbarWidth, nTopbarHeight, nScreenWidth, nScreenHeight);
				m_ctl_Picture3.ShowWindow(SW_HIDE);
				m_ctl_Picture4.ShowWindow(SW_HIDE);
			}
			else if( m_nExpandChannel = 3 )
			{
				m_ctl_Picture1.ShowWindow(SW_HIDE);
				m_ctl_Picture2.ShowWindow(SW_HIDE);
				m_ctl_Picture3.MoveWindow(nLeftbarWidth, nTopbarHeight, nScreenWidth, nScreenHeight);
				m_ctl_Picture4.ShowWindow(SW_HIDE);
			}
			else if( m_nExpandChannel = 4 )
			{
				m_ctl_Picture1.ShowWindow(SW_HIDE);
				m_ctl_Picture2.ShowWindow(SW_HIDE);
				m_ctl_Picture3.ShowWindow(SW_HIDE);
				m_ctl_Picture4.MoveWindow(nLeftbarWidth, nTopbarHeight, nScreenWidth, nScreenHeight);
			}			
		}

		m_ctl_TreeChannel.MoveWindow(nBarWidth + nWidthGap, 0, nTreeWidth, nBarHeight + nBottomHeight + nHeightGap);

		m_Img_RealLog.MoveWindow(0, nBarHeight + nBottomHeight + nHeightGap, rcClient.Width(), rcClient.Height() - (nBarHeight + nBottomHeight + nHeightGap));
		m_lcevent.MoveWindow(8, nBarHeight + nBottomHeight + nHeightGap + 7 - 3, rcClient.Width() - 14 - 3, rcClient.Height() - (nBarHeight + nBottomHeight + nHeightGap + 14) + 5);

#ifdef _NVR
		((CMainFrame *)theApp.m_pMainWnd)->m_ClientApi.UpdateScreenSize();
#endif
		bLoad = TRUE;		
	}
}

void CViewCCTVLive::RefreshControls()
{
	CImageList m_image1;
	m_image1.Create(1,16,ILC_COLORDDB,1,0); 
	m_lcevent.SetImageList(&m_image1,LVSIL_SMALL); 

	if ( m_ImageList.Create(16, 16, ILC_COLOR8 | ILC_MASK, 0, 1) 
		&& m_ImageList.Add(AfxGetApp()->LoadIcon(IDI_TNL_NOCAMERA)) != -1
		&& m_ImageList.Add(AfxGetApp()->LoadIcon(IDI_VIDEO)) != -1 )		
	{		
		m_lcevent.SetImageList(&m_ImageList, LVSIL_SMALL);
	}

	m_lcevent.m_szListName = "CCTVEvent Result";
	m_lcevent.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT | LVS_EX_HEADERDRAGDROP | LVS_EX_SUBITEMIMAGES);
	m_lcevent.InsertColumn(IDX_RECVIEW, _T("")/*theApp.multiLang->GetTextItem(TDS_CCTV_RECFILE)*/, LVCFMT_LEFT);
	m_lcevent.InsertColumn(IDX_TIME, theApp.multiLang->GetTextItem(TDS_TIME), LVCFMT_LEFT);
	m_lcevent.InsertColumn(IDX_TERMINAL, theApp.multiLang->GetTextItem(TDS_TERMINAL), LVCFMT_CENTER);
	m_lcevent.InsertColumn(IDX_USERID, theApp.multiLang->GetTextItem(TDS_USERID), LVCFMT_CENTER);
	m_lcevent.InsertColumn(IDX_USERNAME, theApp.multiLang->GetTextItem(TDS_NAME), LVCFMT_CENTER);
	m_lcevent.InsertColumn(IDX_UNIQUE, theApp.multiLang->GetTextItem(TDC_UNIQUE_NUMBER), LVCFMT_CENTER);
	m_lcevent.InsertColumn(IDX_GROUP, theApp.multiLang->GetTextItem(TDS_ACCESSGROUP), LVCFMT_CENTER);
	m_lcevent.InsertColumn(IDX_CLASS, theApp.multiLang->GetTextItem(TDS_CLASS), LVCFMT_CENTER);
//	m_lcevent.InsertColumn(IDX_MODE, theApp.multiLang->GetTextItem(TDS_MODE), LVCFMT_CENTER);
	m_lcevent.InsertColumn(IDX_TYPE, theApp.multiLang->GetTextItem(TDS_TYPE), LVCFMT_CENTER);
	m_lcevent.InsertColumn(IDX_RESULT, theApp.multiLang->GetTextItem(TDS_RESULT), LVCFMT_CENTER);
	

	m_lcevent.SetColumnWidth(IDX_RECVIEW, 26);
	m_lcevent.SetColumnWidth(IDX_TIME, 140);
	m_lcevent.SetColumnWidth(IDX_TERMINAL, 85);
	m_lcevent.SetColumnWidth(IDX_USERID, 70);
	m_lcevent.SetColumnWidth(IDX_USERNAME, 100);
	m_lcevent.SetColumnWidth(IDX_UNIQUE, 85);
	m_lcevent.SetColumnWidth(IDX_GROUP, 100);
	m_lcevent.SetColumnWidth(IDX_CLASS, 70);
	//m_lcevent.SetColumnWidth(IDX_MODE, 70);
	m_lcevent.SetColumnWidth(IDX_TYPE, 80);
	m_lcevent.SetColumnWidth(IDX_RESULT, 100);
	
	m_cImageList.Create(16, 16, 0, 1, 0);
	CBitmap bmpImage;
	for(UINT nBitmapId = IDB_CLOSEFOLDER, nIndex = 0; nBitmapId <= IDB_OPENFOLDER; nBitmapId++, nIndex++)
	{
		bmpImage.LoadBitmap(nBitmapId);
		m_cImageList.Add(&bmpImage, (COLORREF)NULL);
		bmpImage.DeleteObject();
	}
//	m_ctl_TreeChannel.SetImageList(&m_cImageList, TVSIL_NORMAL);


//	m_ctl_PresetMove.LoadBitmap(IDB_CCTV_PRESET_MOVE);
//	m_ctl_PresetSave.LoadBitmap(IDB_CCTV_PRESET_SAVE);
//	m_ctl_PresetDelete.LoadBitmap(IDB_CCTV_PRESET_DELETE);
//	m_ctl_ArrowLeftUp.LoadBitmap(IDB_CCTV_LEFTUP);
//	m_ctl_ArrowUp.LoadBitmap(IDB_CCTV_UP);
//	m_ctl_ArrowRightUp.LoadBitmap(IDB_CCTV_RIGHTUP);
//	m_ctl_ArrowLeft.LoadBitmap(IDB_CCTV_LEFT);
//	m_ctl_ArrowStop.LoadBitmap(IDB_CCTV_STOP);
//	m_ctl_ArrowRight.LoadBitmap(IDB_CCTV_RIGHT);
//	m_ctl_ArrowLeftDown.LoadBitmap(IDB_CCTV_LEFTDOWN);
//	m_ctl_ArrowDown.LoadBitmap(IDB_CCTV_DOWN);
	m_ctl_ArrowRightDown.LoadBitmap(IDB_CCTV_RIGHTDOWN);
	m_ctl_BtnFull.LoadBitmap(IDB_CCTV_REC_FULL);
	m_ctl_BtnFull.SetToolTipText(_T("Full Screen"));


	m_ctl_PresetMove.ShowWindow(SW_HIDE);
	m_ctl_PresetSave.ShowWindow(SW_HIDE);
	m_ctl_PresetDelete.ShowWindow(SW_HIDE);
	m_ctl_ArrowLeftUp.ShowWindow(SW_HIDE);
	m_ctl_ArrowUp.ShowWindow(SW_HIDE);
	m_ctl_ArrowRightUp.ShowWindow(SW_HIDE);
	m_ctl_ArrowLeft.ShowWindow(SW_HIDE);
	m_ctl_ArrowStop.ShowWindow(SW_HIDE);
	m_ctl_ArrowRight.ShowWindow(SW_HIDE);
	m_ctl_ArrowLeftDown.ShowWindow(SW_HIDE);
	m_ctl_ArrowDown.ShowWindow(SW_HIDE);
	m_ctl_ArrowRightDown.ShowWindow(SW_HIDE);
	
//	CString strWarningMsg;
//	strWarningMsg.Format("This version can be used until %d/%d/%d only for evaluating of NVR", 17, 12, 2013);
//	strWarningMsg.Format("This version is expired when %d/%d/%d.Please contact to 'http://www.unioncomm.co.kr'.", 17, 12, 2013);
//	GetDlgItem(IDC_ST_LICENSE)->SetWindowText(strWarningMsg);
}

void CViewCCTVLive::InsertEventLog(LPCTSTR strEventTime, LPCTSTR strTerminal, LPCTSTR strUserID, LPCTSTR strUserName, LPCTSTR strUnique, LPCTSTR strGroup, LPCTSTR strClass, LPCTSTR strType, LPCTSTR strResult)
{	
	m_lcevent.InsertItem(0, "", 0);
	m_lcevent.SetItemText(0, IDX_TIME, strEventTime);	
	m_lcevent.SetItemText(0, IDX_TERMINAL, strTerminal);
	m_lcevent.SetItemText(0, IDX_USERID, strUserID);
	m_lcevent.SetItemText(0, IDX_USERNAME, strUserName);
	m_lcevent.SetItemText(0, IDX_UNIQUE, strUnique);
	m_lcevent.SetItemText(0, IDX_GROUP, strGroup);
	m_lcevent.SetItemText(0, IDX_CLASS, strClass);
	m_lcevent.SetItemText(0, IDX_TYPE, strType);
	m_lcevent.SetItemText(0, IDX_RESULT, strResult);


	if(sc.NvrLicense.LicenseFlag.Expire == TRUE) 
		return ;

	if(sc.NvrLicense.LicenseFlag.Evaluation == FALSE && 
	   sc.NvrLicense.LicenseFlag.UsbLock == FALSE)
	{
		return ;
	}



	long d_ch[MAX_NVR_CHANNEL];		long l_ch;

	m_lcevent.SetItem(0, IDX_RECVIEW, LVIF_IMAGE, NULL, 0, INDEXTOSTATEIMAGEMASK(0), LVIS_STATEIMAGEMASK, 0);

	CString strQ, strTid;

	long d_channel;				long l_channel;
	long d_rec;					long l_rec;
	long d_recType[4] = {0,};
	BYTE retVal;
	
	retVal = theApp.udb.dbFetchRead("tNvrChannelConfig", 2, "",
		"L_ChannelID", COL_LONG, &d_channel, sizeof(d_channel), &l_channel,
		"L_RecType", COL_LONG, &d_rec, sizeof(d_rec), &l_rec);
	
	while(retVal == RSP_OK)
	{
		retVal = theApp.udb.dbFetchGet();	
		if(retVal == RSP_OK)
		{
			d_recType[d_channel-1] = d_rec;
		}		
	}
	if(retVal == RSP_ERROR)
	{
		message_output("[R:tNvrChannelConfig] Read Fail");
	}
	theApp.udb.dbFetchEnd();



	strTid.Format("%s", strTerminal);
	strQ.Format("where L_ID = %d", atoi( strTid.Left(sc.tidCipher) ) );
	retVal = theApp.udb.dbRecordRead("tTerminal", 4, strQ,
			"L_NvrChannel1", COL_LONG, &d_ch[0], sizeof(d_ch[0]), &l_ch,
			"L_NvrChannel2", COL_LONG, &d_ch[1], sizeof(d_ch[1]), &l_ch,
			"L_NvrChannel3", COL_LONG, &d_ch[2], sizeof(d_ch[2]), &l_ch,
			"L_NvrChannel4", COL_LONG, &d_ch[3], sizeof(d_ch[3]), &l_ch );

	for(int i = 0; i < MAX_NVR_CHANNEL; i ++)
	{
		if(d_ch[i] == 1 || d_recType[i] == 1)
		{
			m_lcevent.SetItem(0, IDX_RECVIEW, LVIF_IMAGE, NULL, 1, INDEXTOSTATEIMAGEMASK(0), LVIS_STATEIMAGEMASK, 0);
			break;
		}
	}

	/*	hwang: 서버가 인증로그 수신시 처리해야 함.
	BYTE bRec[4] = {d_ch[0], d_ch[1], d_ch[2], d_ch[3]};	
	PACKET_HEADER	bh;
	memset(&bh, 0x00, LEN_HEADER);
	bh.Start = START_MARK;
	bh.Command = 0xA2;				//이벤트 녹화
	bh.ClientID = sc.cid;
	bh.TerminalID = 0;
	bh.Param3[0] = 0x01; // Set
	memcpy(bh.ErrorCode, "0000", 4); // Server Response TimeOut
	bh.ExtraDataLen = sizeof(bRec);
	bh.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&bh);
	bh.ExtraCheckSum = GetExtraCheckSum(bRec, bh.ExtraDataLen);
	theApp.pSocket->SendPacket(bh, bRec);
	*/
}


void CViewCCTVLive::OnClickListEvent(NMHDR* pNMHDR, LRESULT* pResult) 
{
	// TODO: Add your control notification handler code here
	NM_LISTVIEW* pNMListView = (NM_LISTVIEW*)pNMHDR;

	int nItem = pNMListView->iItem;
	if(nItem < 0) return;

	int nCol = pNMListView->iSubItem;
	if(nCol == IDX_RECVIEW)
	{
		CString sDate, sTid, sTidStr;

		LVITEM lv; memset(&lv, 0, sizeof(LVITEM));
		lv.iItem       = nItem;
		lv.iSubItem    = 0;
		lv.mask        = TCIF_IMAGE;
		m_lcevent.GetItem(&lv);

		if(lv.iImage == 0) return;

		sTidStr = m_lcevent.GetItemText(nItem, IDX_TERMINAL);
		sTid = sTidStr.Left(GetCodeSize(sTidStr));
		sDate = m_lcevent.GetItemText(nItem, IDX_TIME);
		sDate.Replace(":", "");
		sDate.Replace("-", "");
		sDate.Replace(" ", "");

#ifdef _NVR
		((CMainFrame *)AfxGetMainWnd())->ShowCCTVRecViewer(atoi(sTid), atoi(sDate.Mid(0, 4)), atoi(sDate.Mid(4, 2)), atoi(sDate.Mid(6, 2)), atoi(sDate.Mid(8, 2)), atoi(sDate.Mid(10, 2)), atoi(sDate.Mid(12, 2)));
#endif	//_NVR
	}

	*pResult = 0;
}
BOOL CViewCCTVLive::StopLive()
{
#ifdef _NVR
	CMainFrame* pMainFrm = (CMainFrame *)theApp.m_pMainWnd;

	if(pMainFrm->m_IsNvrRun)
	{
		// 실행중이면 중지한다.
		if(pMainFrm->m_ClientApi.Stop()) pMainFrm->m_IsNvrRun = FALSE;
	}

	return pMainFrm->m_IsNvrRun;
#else
	return FALSE;
#endif
}

BOOL CViewCCTVLive::StartLive(BOOL bRestart)
{

	CMainFrame* pMainFrm = (CMainFrame *)theApp.m_pMainWnd;

#ifdef _NVR
	if(pMainFrm->m_IsNvrRun)
	{
		if(bRestart == FALSE) return TRUE;
		// 실행중이면 중지한다.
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

	CWnd * drawWnd[4] = {GetDlgItem(IDC_PICTURE1), 
		GetDlgItem(IDC_PICTURE2),
		GetDlgItem(IDC_PICTURE3),
		GetDlgItem(IDC_PICTURE4)};

	pMainFrm->m_ClientApi.SetDrawWindows(drawWnd);
	
	BYTE ch[4] = {1,1,1,1};
	
	if( pMainFrm->m_ClientApi.Run(ch, RUN_DISPLAY) )
	{
		CFont*	pFont = GetFont();
		if(pFont)
		{
			LOGFONT	lf;
			pFont->GetLogFont(&lf);
			lf.lfHeight = 20;
			lf.lfWeight = FW_BOLD;

			pMainFrm->m_ClientApi.SetOSDFont(1, lf);
			pMainFrm->m_ClientApi.SetOSD(1, 0, 0, 10, 10, "CH 1", COLORREF(RGB(0, 183, 0)));
			pMainFrm->m_ClientApi.SetOSD(1, 1, 0, 10, 10, "CH 2", COLORREF(RGB(0, 183, 0)));
			pMainFrm->m_ClientApi.SetOSD(1, 2, 0, 10, 10, "CH 3", COLORREF(RGB(0, 183, 0)));
			pMainFrm->m_ClientApi.SetOSD(1, 3, 0, 10, 10, "CH 4", COLORREF(RGB(0, 183, 0)));
		}

		pMainFrm->m_ClientApi.UpdateScreenSize();
		pMainFrm->m_IsNvrRun = TRUE;
	}	

	return pMainFrm->m_IsNvrRun;
#else
	return FALSE;
#endif 
}
void CViewCCTVLive::SetDrawCCTV()
{
	/*
	CWnd * drawWnd[4] = {GetDlgItem(IDC_PICTURE1), 
						 GetDlgItem(IDC_PICTURE2),
						GetDlgItem(IDC_PICTURE3),
						GetDlgItem(IDC_PICTURE4)};

	if(!((CMainFrame *)AfxGetMainWnd())->m_ClientApi.SetDrawWindows(drawWnd))
	{
		AfxMessageBox("SetDrawWindows Fail");
		return ;
	}
	*/
}

void CViewCCTVLive::OnTimer(UINT nIDEvent) 
{
	// TODO: Add your message handler code here and/or call default
	CMainFrame* pMainFrm = (CMainFrame *)theApp.m_pMainWnd;
	
	if(nIDEvent == TIMER_NVR_LIVE_START && bLoad == TRUE)
	{
		KillTimer(nIDEvent);
		if(StartLive(TRUE) == FALSE) SetTimer(TIMER_NVR_LIVE_START, 3000, NULL);
	}
	else if(nIDEvent == TIMER_NVR_DBCHECK)
	{
		KillTimer(nIDEvent);
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_MSG_CREATE_IMAGEDB));
	}

	CFormView::OnTimer(nIDEvent);
}

void CViewCCTVLive::OnDestroy() 
{
	CFormView::OnDestroy();
	
	// TODO: Add your message handler code here
#ifdef _NVR
	((CMainFrame *)theApp.m_pMainWnd)->m_ClientApi.Stop();	
#endif //_NVR
	m_nullBrush.DeleteObject();
	m_backBrush.DeleteObject();

	theApp.pSocket->UnRegisterWnd(this->m_hWnd);
	UnregisterHotKey(m_hWnd, 3);
}

HBRUSH CViewCCTVLive::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	HBRUSH hbr = CFormView::OnCtlColor(pDC, pWnd, nCtlColor);

	
	if(pWnd->m_hWnd == GetDlgItem(IDC_ST_LICENSE)->m_hWnd)
	{
		pDC->SetTextColor(RGB(255, 0, 0));
		pDC->SetBkMode(TRANSPARENT);
		return m_nullBrush;	
	}

	return m_backBrush;
	// TODO: Return a different brush if the default is not desired
	return hbr;
}

void CViewCCTVLive::OnLButtonDblClk(UINT nFlags, CPoint point) 
{
	// TODO: Add your message handler code here and/or call default
	
	CRect rcClient;
	GetClientRect(&rcClient);		
	
	GetClientRect(&rcClient);		
	int nTopbarHeight = 25;		//상단바 높이
	int nLeftbarWidth = 28;		//좌측바 넓이
	int nRightbarWidth = 26;	//우측바 넓이
	int nBottomHeight = 150;	//하단바 높이
	int nBottomSideWidth = 167;		//좌우측만
	int nBottomCenterWidth = 300;
	int nWidthGap = 0;
	int nHeightGap = 0;
	
	int nCrossWidth = 3;	//라이브영상 십자가의 세로부분의 넓이
	int nCrossHeight = 4;	//라이브영상 십자가의 가로부분의 높이

	int nScreenHeight;
	int nScreenWidth;
	int nBarWidth;
	int nTreeWidth;
	int nBarHeight;
	
	//가로측정
	int nHorizonScreenHeight = (rcClient.Height()* 5 )/6  - (nBottomHeight + nTopbarHeight);
	int nHorizonScreenWidth = (nHorizonScreenHeight * 16)/9;
	int nHorizonBarWidth = nLeftbarWidth + nRightbarWidth + nHorizonScreenWidth;
	int nHorizonTreeWidth = rcClient.Width() - nHorizonBarWidth;
	int nHorizonBarHeight = nTopbarHeight + nHorizonScreenHeight;		
	//세로 측정
	int nVerticalTreeWidth = rcClient.Width() / 6;	//Tree 컨트롤 넓이		
	int nVerticalBarWidth = rcClient.Width() - (nVerticalTreeWidth + nWidthGap);
	int nVerticalScreenWidth = rcClient.Width() - (nVerticalTreeWidth + nWidthGap) - (nLeftbarWidth + nRightbarWidth);
	int nVerticalScreenHeight = (nVerticalScreenWidth*9)/16;
	int nVerticalBarHeight = nTopbarHeight + nVerticalScreenHeight;
	

	//가로와 세로중 짧은것 기준으로 설정한다. (해상도에 따라 다르게 처리함)
	if(nHorizonTreeWidth > rcClient.Height() - nVerticalBarHeight)
	{
		nScreenHeight = nHorizonScreenHeight;
		nScreenWidth = nHorizonScreenWidth;
		nBarWidth = nHorizonBarWidth;
		nTreeWidth = nHorizonTreeWidth;
		nBarHeight = nHorizonBarHeight;
	}
	else
	{
		nScreenHeight = nVerticalScreenHeight;
		nScreenWidth = nVerticalScreenWidth;
		nBarWidth = nVerticalBarWidth;
		nTreeWidth = nVerticalTreeWidth;
		nBarHeight = nVerticalBarHeight;
	}
	
	
	if(m_nExpandChannel == 0)
	{		
		if( (point.x >= nLeftbarWidth) && (point.x <= nScreenWidth/2) && (point.y >= nTopbarHeight) && (point.y <= nTopbarHeight + nScreenHeight/2 ) && m_nActiveChannel[0] == 1)		//ch1
		{			
			m_nExpandChannel = 1;
			m_ctl_Picture1.MoveWindow(nLeftbarWidth, nTopbarHeight, nScreenWidth, nScreenHeight);
			m_ctl_Picture1.BringWindowToTop();
			m_ctl_Picture2.ShowWindow(SW_HIDE);
			m_ctl_Picture3.ShowWindow(SW_HIDE);
			m_ctl_Picture4.ShowWindow(SW_HIDE);
		}
		else if( (point.x >= nScreenWidth/2) && (point.x <= nScreenWidth) && (point.y >= nTopbarHeight) && (point.y <=  nTopbarHeight + nScreenHeight/2) && m_nActiveChannel[1] == 1)		//ch2
		{
			m_nExpandChannel = 2;
			m_ctl_Picture1.ShowWindow(SW_HIDE);
			m_ctl_Picture2.MoveWindow(nLeftbarWidth, nTopbarHeight, nScreenWidth, nScreenHeight);
			m_ctl_Picture3.ShowWindow(SW_HIDE);
			m_ctl_Picture4.ShowWindow(SW_HIDE);
		}
		else if( (point.x >= nLeftbarWidth) && (point.x <= nScreenWidth/2) && (point.y >= nTopbarHeight + nScreenHeight/2) && (point.y <= nTopbarHeight + nScreenHeight) && m_nActiveChannel[2] == 1)	//ch3
		{
			m_nExpandChannel = 3;
			m_ctl_Picture1.ShowWindow(SW_HIDE);
			m_ctl_Picture2.ShowWindow(SW_HIDE);
			m_ctl_Picture3.MoveWindow(nLeftbarWidth, nTopbarHeight, nScreenWidth, nScreenHeight);
			m_ctl_Picture4.ShowWindow(SW_HIDE);
		}
		else if( (point.x >= nLeftbarWidth + nScreenWidth/2 ) && (point.x <= nLeftbarWidth + nScreenWidth) && (point.y >= nTopbarHeight + nScreenHeight/2) && (point.y <= nTopbarHeight + nScreenHeight) && m_nActiveChannel[3] == 1)	//ch4
		{
			m_nExpandChannel = 4;
			m_ctl_Picture1.ShowWindow(SW_HIDE);
			m_ctl_Picture2.ShowWindow(SW_HIDE);
			m_ctl_Picture3.ShowWindow(SW_HIDE);
			m_ctl_Picture4.MoveWindow(nLeftbarWidth, nTopbarHeight, nScreenWidth, nScreenHeight);
		}

		if(m_nExpandChannel > 0)
		{
			GetDlgItem(IDC_IMG_WIDTH)->ShowWindow(SW_HIDE);
			GetDlgItem(IDC_IMG_HEIGHT)->ShowWindow(SW_HIDE);
		}
	}
	else
	{		
		//CCTV Viewer
		m_ctl_Picture1.ShowWindow(SW_SHOW);
		m_ctl_Picture2.ShowWindow(SW_SHOW);
		m_ctl_Picture3.ShowWindow(SW_SHOW);
		m_ctl_Picture4.ShowWindow(SW_SHOW);

		//CCTV Viewer
		m_ctl_Picture1.MoveWindow(nLeftbarWidth, nTopbarHeight, (nScreenWidth-nCrossHeight)/2, (nScreenHeight-nCrossHeight)/2);
		m_ctl_Picture2.MoveWindow(nLeftbarWidth + nCrossHeight + (nScreenWidth-nCrossHeight)/2, nTopbarHeight, (nScreenWidth-nCrossWidth)/2, (nScreenHeight - nCrossHeight)/2);
		m_ctl_Picture3.MoveWindow(nLeftbarWidth, nTopbarHeight + nCrossHeight + (nScreenHeight-nCrossHeight)/2, (nScreenWidth-nCrossHeight)/2 , (nScreenHeight-nCrossHeight)/2);
		m_ctl_Picture4.MoveWindow(nLeftbarWidth + nCrossHeight + (nScreenWidth-nCrossHeight)/2, nTopbarHeight + nCrossHeight + (nScreenHeight-nCrossHeight)/2 , (nScreenWidth-nCrossWidth)/2, (nScreenHeight - nCrossHeight)/2);
		
		GetDlgItem(IDC_IMG_WIDTH)->ShowWindow(SW_SHOW);
		GetDlgItem(IDC_IMG_HEIGHT)->ShowWindow(SW_SHOW);

		GetDlgItem(IDC_IMG_WIDTH)->MoveWindow(nLeftbarWidth + 2, nTopbarHeight + (nScreenHeight-nCrossHeight)/2, nScreenWidth - 2, 4);
		GetDlgItem(IDC_IMG_HEIGHT)->MoveWindow(nLeftbarWidth + (nScreenWidth-nCrossWidth)/2, nTopbarHeight - 3,  3, nScreenHeight);



		m_nExpandChannel = 0;
	}

#ifdef _NVR
	((CMainFrame *)theApp.m_pMainWnd)->m_ClientApi.UpdateScreenSize();
#endif //_NVR

	CFormView::OnLButtonDblClk(nFlags, point);
}

void CViewCCTVLive::ReadNVRINI()
{
	// 사용안함

	CString strNVR;
	strNVR.Format("%s%s", theApp.m_szProgramDir, "nvc.ini");
	char stemp[1000] = {0,};
	GetPrivateProfileString("CH1", "media_addr", "", stemp, sizeof stemp, strNVR);	
	
	if(strlen(stemp) > 0)
	{
		 m_ctl_TreeChannel.AddItem(TVI_ROOT, "CH1", NULL, 0, 0, 0);			
	}
	
	GetPrivateProfileString("CH2", "media_addr", "", stemp, sizeof stemp, strNVR);	
	
	if(strlen(stemp) > 0)
	{
		m_ctl_TreeChannel.AddItem(TVI_ROOT, "CH2", NULL, 0, 0, 0);			
	}
	
	GetPrivateProfileString("CH3", "media_addr", "", stemp, sizeof stemp, strNVR);	
	
	if(strlen(stemp) > 0)
	{
		m_ctl_TreeChannel.AddItem(TVI_ROOT, "CH3", NULL, 0, 0, 0);			
	}
	
	GetPrivateProfileString("CH4", "media_addr", "", stemp, sizeof stemp, strNVR);	
	
	if(strlen(stemp) > 0)
	{
		m_ctl_TreeChannel.AddItem(TVI_ROOT, "CH4", NULL, 0, 0, 0);			
	}
}

BOOL CViewCCTVLive::PreTranslateMessage(MSG* pMsg) 
{
	// TODO: Add your specialized code here and/or call the base class
	
	if(pMsg->message == WM_KEYDOWN)
	{
		if(pMsg->wParam == VK_RETURN)
		{			
#ifdef _NVR
			CCCTVFullScreenDlg dlg(0, 0, 0, 0, 0, 0, 0, 0, 0, this);
			dlg.DoModal();		//0: live, 1:Rec
			
			SetFocus();
			StartLive(TRUE);
#endif	//_NVR
			return TRUE;
		}
	}
	if(pMsg->wParam == WM_HOTKEY)
	{
		return TRUE;
	}

	return CFormView::PreTranslateMessage(pMsg);
}


LRESULT CViewCCTVLive::OnSocketReceive(BYTE* rcvBuf, long rcvLen)
{
	if (rcvLen < LEN_HEADER) return 0L;

	/*
	BYTE	recvData[SOCKET_BUFFSIZE];
	int		recvLen;

	recvLen = rcvLen;
	memcpy(recvData, (void*)rcvBuf, rcvLen);
*/

	PACKET_HEADER ph;
	memcpy(&ph, (BYTE*)rcvBuf, LEN_HEADER);

	switch(ph.Command)
	{
		case 0xA2:
			if(strcmp((char *)ph.ErrorCode, "9999") == 0)
			{
				AfxMessageBox(theApp.multiLang->GetTextItem(TDS_RECORDFAIL));
			}
			break;
		case 0xA4:
			{
				OutputDebugString("~~~~~  0xA4 Receive~~~~\n");
				if(ph.Param3[0] == 1)
				{
					SetTimer(TIMER_NVR_LIVE_START, 100, NULL);
				}
				else
				{	
					SetTimer(TIMER_NVR_DBCHECK, 10, NULL);
					//AfxMessageBox(theApp.multiLang->GetTextItem(TDS_MSG_CREATE_IMAGEDB));
				}
			}
			break;
		case CMD_NOTIFY_TO_CLIENT:
			if(ph.Param3[0] == 0x01)
			{
				// NVR Engine 재시작됨.
				KillTimer(TIMER_NVR_LIVE_START);
				SetTimer(TIMER_NVR_LIVE_START, 1000, NULL);
				message_output("Nvr Restart");
			}
			m_ctl_Picture1.Invalidate();
			m_ctl_Picture2.Invalidate();
			m_ctl_Picture3.Invalidate();
			m_ctl_Picture4.Invalidate();
			break;
		case CMD_NOTIFY_CERTIFIED_RESULT_2:
			break;

	}

	return 0L;
}

void CViewCCTVLive::GetDeviceInfo()
{

	m_ctl_TreeChannel.DeleteAllItems();
	
	for(int i = 0; i < 4; i++)
	{
		m_nActiveChannel[i] = 0;
	}

	long d_channelID;			long l_channelID;
	char d_ipaddr[16 + 1];		long l_ipaddr;
	long d_port;				long l_port;
	char d_vendor[32 + 1];		long l_vendor;
	char d_model[32 + 1];		long l_model;
	char d_firmware[32 + 1];	long l_firmware;	
	long d_imageX;				long l_imageX;
	long d_imageY;				long l_imageY;
	long d_quality;				long l_quality;
	long d_bps;					long l_bps;
	long d_fps;					long l_fps;
	char d_id[64 + 1];			long l_id;
	long d_RecType;				long l_RecType;

	long nTid;
	long nLen;

	CString strQ, str;
	strQ.Format("where A.L_ChannelID = B.L_ChannelID and A.L_ChannelID = C.L_ChannelID and C.L_IsActive = 1");
	BYTE retVal = theApp.udb.dbFetchRead("iNvrDevice A, iNvrCodec B, tNvrChannelConfig C", 13, strQ,
		"A.L_ChannelID", COL_LONG, &d_channelID, sizeof(d_channelID), &l_channelID,
		"A.C_IPAddr", COL_VCHAR, d_ipaddr, sizeof(d_ipaddr), &l_ipaddr,
		"A.L_Port", COL_LONG, &d_port, sizeof(d_port), &l_port,
		"A.C_Vendor", COL_VCHAR, d_vendor, sizeof(d_vendor), &l_vendor,
		"A.C_Model", COL_VCHAR, d_model, sizeof(d_model), &l_model,
		"A.C_FirmwareVer", COL_VCHAR, d_firmware, sizeof(d_firmware), &l_firmware,
		"B.L_ImageX", COL_LONG, &d_imageX, sizeof(d_imageX), &l_imageX,
		"B.L_ImageY", COL_LONG, &d_imageY, sizeof(d_imageY), &l_imageY,
		"B.L_Quality", COL_LONG, &d_quality, sizeof(d_quality), &l_quality, 
		"B.L_BPS", COL_LONG, &d_bps, sizeof(d_bps), &l_bps, 
		"B.L_FPS", COL_LONG, &d_fps, sizeof(d_fps), &l_fps, 
		"C.C_ConnectID", COL_VCHAR, d_id, sizeof(d_id), &l_id,
		"C.L_RecType", COL_LONG, &d_RecType, sizeof(d_RecType), &l_RecType);

	while(retVal == RSP_OK)
	{
		memset(&d_ipaddr, 0, sizeof(d_ipaddr));
		memset(&d_vendor, 0, sizeof(d_vendor));
		memset(&d_model, 0, sizeof(d_model));
		memset(&d_firmware, 0, sizeof(d_firmware));
		memset(&d_imageX, 0, sizeof(d_imageX));
		memset(&d_imageY, 0, sizeof(d_imageY));
		memset(&d_id, 0, sizeof(d_id));

		retVal = theApp.udb.dbFetchGet();
		if(retVal == RSP_OK)
		{
			m_nActiveChannel[d_channelID - 1] = 1;

			//channel ID
			str.Format("[CH%d]", d_channelID);
			m_ctl_TreeChannel.AddItem(TVI_ROOT, str, NULL, 0, 0, 0);		

			HTREEITEM hParent = m_ctl_TreeChannel.GetRootItem();
			hParent = FindTreeItem(hParent, str);

			//IPAddr
			str.Format("IP : %s", d_ipaddr);
			m_ctl_TreeChannel.AddItem(hParent, str, TVI_LAST, 0, 0, 0);

			//Port
			str.Format("Port : %d", d_port);
			m_ctl_TreeChannel.AddItem(hParent, str, TVI_LAST, 0, 0, 0);
			
			//ConnectID
			str.Format("ConnectID : %s", d_id);
			m_ctl_TreeChannel.AddItem(hParent, str, TVI_LAST, 0, 0, 0);

			//Vendor
			str.Format("Vendor : %s", d_vendor);
			m_ctl_TreeChannel.AddItem(hParent, str, TVI_LAST, 0, 0, 0);

			//Model
			str.Format("Model : %s", d_model);
			m_ctl_TreeChannel.AddItem(hParent, str, TVI_LAST, 0, 0, 0);

			//Firmware Ver
			str.Format("Firmware : %s", d_firmware);
			m_ctl_TreeChannel.AddItem(hParent, str, TVI_LAST, 0, 0, 0);

			//Resolution
			str.Format("Resolution : %d * %d", d_imageX, d_imageY);
			m_ctl_TreeChannel.AddItem(hParent, str, TVI_LAST, 0, 0, 0);

			//Bitrate
			str.Format("Bitrate : %d kbps", d_bps);
			m_ctl_TreeChannel.AddItem(hParent, str, TVI_LAST, 0, 0, 0);

			//Framerate
			str.Format("Framerate : %d frame", d_fps);
			m_ctl_TreeChannel.AddItem(hParent, str, TVI_LAST, 0, 0, 0);

			/*
			//Quality
			str.Format("Quality : %d", d_quality);
			m_ctl_TreeChannel.AddItem(hParent, str, TVI_LAST, 0, 0, 0);
			*/
		
			//Terminal List
			str.Format("Terminal List");
			m_ctl_TreeChannel.AddItem(hParent, str, TVI_LAST, 0, 0, 0);
			m_ctl_TreeChannel.Expand(hParent, TVE_EXPAND);	

			//Recording Size
			if(d_bps > 0)
			{
				int bitrate = d_bps * 1024;
				int nbyte = bitrate / 8;
				int perMin = nbyte * 60;
				double perEvent = nbyte * 30;
				double perHour = perMin * 60;
				double perDay = perHour * 24;
				
				str.Format("About recording size");
				HTREEITEM hTree = m_ctl_TreeChannel.AddItem(hParent, str, TVI_LAST, 0, 0, 0);
				//m_ctl_TreeChannel.Expand(hParent, TVE_EXPAND);	

				if(d_RecType == 0)
				{
					str.Format("Event(30sec) : %dKB (%0.2fMB)", (UINT)(perEvent/1024), (perEvent/1024)/1024);
					m_ctl_TreeChannel.AddItem(hTree, str, TVI_LAST, 0, 0, 0);
				}
				else if(d_RecType == 1)
				{
					str.Format("Full(day) : %dMB (%0.2fGB)", (UINT)((perDay/1024)/1024), ((perDay/1024)/1024)/1024);
					m_ctl_TreeChannel.AddItem(hTree, str, TVI_LAST, 0, 0, 0);
				}
				m_ctl_TreeChannel.Expand(hTree, TVE_EXPAND);
			}
			
		}
	}

	if(retVal == RSP_ERROR)
	{
		theApp.udb.ErrorMessage("iNvrDevice, iNvrCodec Read Fail");
	}

	theApp.udb.dbFetchEnd();	


	//CCTV 
	char d_Name[SIZE_NAME+1]={0,};
	for(i = 0; i < 4; i++)
	{		
		if(m_nActiveChannel[i])
		{
			int nCount = 0;
			strQ.Format("where L_NvrChannel%d = 1 order by L_ID", i+1);
			retVal = theApp.udb.dbFetchRead("tTerminal", 2, strQ,
				"L_ID", COL_LONG, &nTid, sizeof(LONG), &nLen,
				"C_Name", COL_VCHAR, d_Name, sizeof(d_Name), &nLen);

			while(retVal == RSP_OK)
			{
				retVal = theApp.udb.dbFetchGet();
				if(retVal == RSP_OK)
				{
					str.Format("[CH%d]", i+1);
					HTREEITEM hParent = m_ctl_TreeChannel.GetRootItem();
					hParent = FindTreeItem(hParent, str);
					
					str.Format("Terminal List");
					hParent = FindTreeItem(hParent, str);

					// TerminalID List
					char	tFormat[30];
					sprintf(tFormat, "%%0%dd %%s", sc.tidCipher);
					str.Format(tFormat, nTid, d_Name);
					m_ctl_TreeChannel.AddItem(hParent, str, TVI_LAST, 0, 0, 0);	
					m_ctl_TreeChannel.Expand(hParent, TVE_EXPAND);	
					nCount ++;
				}
			}

			theApp.udb.dbFetchEnd();
			
			if(nCount == 0)
			{
				str.Format("[CH%d]", i+1);
				HTREEITEM hParent = m_ctl_TreeChannel.GetRootItem();
				hParent = FindTreeItem(hParent, str);
				
				str.Format("Terminal List");
				hParent = FindTreeItem(hParent, str);			
				m_ctl_TreeChannel.AddItem(hParent, "N/A", TVI_LAST, 0, 0, 0);	
				m_ctl_TreeChannel.Expand(hParent, TVE_EXPAND);	
			}
		}
	}
}



HTREEITEM CViewCCTVLive::FindTreeItem(HTREEITEM hItem, CString text)
{
	HTREEITEM hitemFind, hItemChile, hItemSibling;
	hitemFind = hItemChile = hItemSibling = NULL;	
	
	if ( m_ctl_TreeChannel.GetItemText(hItem) == text )
	{
		hitemFind = hItem;
	}
	else 
	{
		// 자식 노드를 찾는다.
		hItemChile = m_ctl_TreeChannel.GetChildItem( hItem );
		if ( hItemChile )
		{
			hitemFind = FindTreeItem( hItemChile, text );
			
		}
		
		// 형제노드를 찾는다.
		hItemSibling = m_ctl_TreeChannel.GetNextSiblingItem( hItem );
		if ( hitemFind==NULL && hItemSibling )
		{
			hitemFind = FindTreeItem( hItemSibling, text );
		}
	}
    
	return hitemFind;
}
/*
int CViewCCTVLive::FindChannelWithTerminalID(int TerminalID)
{
	CString str;
	for(int i=0; i < MAX_NVR_CHANNEL; i ++)
	{
		str.Format("[CH%d]", i+1);
		HTREEITEM hParent = m_ctl_TreeChannel.GetRootItem();
		hParent = FindTreeItem(hParent, str);
		
		str.Format("Terminal List");
		hParent = FindTreeItem(hParent, str);

		if(hParent)
		{
		}
		//IPAddr
		char	tFormat[30];
		sprintf(tFormat, "%%0%dd %%s", sc.tidCipher);
		str.Format(tFormat, nTid, d_Name);
		m_ctl_TreeChannel.AddItem(hParent, str, TVI_LAST, 0, 0, 0);	
		m_ctl_TreeChannel.Expand(hParent, TVE_EXPAND);	
	}
}
*/
void CViewCCTVLive::OnBtnFull() 
{
	if(sc.NvrLicense.LicenseFlag.Expire == TRUE) 
		return ;

	if(sc.NvrLicense.LicenseFlag.Evaluation == FALSE && 
	   sc.NvrLicense.LicenseFlag.UsbLock == FALSE)
	{
		return ;
	}

#ifdef _NVR
	// TODO: Add your control notification handler code here
	CCCTVFullScreenDlg dlg(0, 0, 0, 0, 0, 0, 0, 0, 0, this);
	dlg.DoModal();		//0: live, 1:Rec
	
	SetFocus();
	StartLive(TRUE);	
#endif //NVR
}

void CViewCCTVLive::OnCustomDrawTree(NMHDR *pNMHDR, LRESULT *pResult)
{
	NMTVCUSTOMDRAW* pLVCD = reinterpret_cast<NMTVCUSTOMDRAW*>(pNMHDR);
	HTREEITEM hItemTemp, hDrawItem;
	
	*pResult = CDRF_DODEFAULT;
	
	if(CDDS_PREPAINT == pLVCD->nmcd.dwDrawStage)
	{
		*pResult = CDRF_NOTIFYITEMDRAW;
	}
	else if(CDDS_ITEMPREPAINT == pLVCD->nmcd.dwDrawStage)
	{
		hItemTemp = (HTREEITEM)pLVCD->nmcd.dwItemSpec;
		
		//if(hItemTemp == hDrawItem)
		{
			//pLVCD->clrTextBk = RGB(241,61,22);
			pLVCD->clrTextBk = RGB(0,0,0);
			pLVCD->clrText = WHITE;
			hDrawItem = NULL;
		}
		
		*pResult = CDRF_DODEFAULT;
	}
}

void CViewCCTVLive::CheckImageDBToServer()
{
	PACKET_HEADER	bh;
	memset(&bh, 0x00, LEN_HEADER);
	bh.Start = START_MARK;
	bh.Command = 0xA4;				//IMAGE DB 확인
	bh.ClientID = sc.cid;
	bh.TerminalID = 0;
	bh.Param3[0] = 0x00;			//보낼시는 0, 서버로 받을시 리턴값으로 사용함.
	memcpy(bh.ErrorCode, "0000", 4); // Server Response TimeOut
	bh.ExtraDataLen = 0;
	bh.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&bh);
	bh.ExtraCheckSum = 0;
	theApp.pSocket->SendPacket(bh);

	OutputDebugString("~~~~~  0xA4 Send ~~~~\n");
}


void CViewCCTVLive::UpdateLicenseText(CString& strMsg)
{
	CString str;
	GetDlgItem(IDC_ST_LICENSE)->GetWindowText(str);
	if(str.Compare(strMsg) == 0) return;

	GetDlgItem(IDC_ST_LICENSE)->SetWindowText(strMsg);
	Invalidate();
#ifdef _NVR
	if(((CMainFrame *)theApp.m_pMainWnd)->m_IsNvrLicense == FALSE)
	{
		StopLive();
	}
	else
	{
		SetTimer(TIMER_NVR_LIVE_START, 100, NULL);
	}	
#endif //NVR
}


