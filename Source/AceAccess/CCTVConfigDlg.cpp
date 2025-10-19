// CCTVConfigDlg.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "CCTVConfigDlg.h"
#include "SetServerDlg.h"

#include "ViewMonitor.h"
#include "CCTVDetectDlg.h"
#include "CCTVLogonDlg.h"

#ifdef _NVR

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CCCTVConfigDlg dialog

#define TIMER_DISCOVERY		10
#define TIMER_PROFILE		11
#define DISCOVERY_TIMEOUT	3000
#define PROFILE_TIMEOUT		5000

CCCTVConfigDlg::CCCTVConfigDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CCCTVConfigDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CCCTVConfigDlg)
	m_strPort = _T("");
	m_strConnectPwd = _T("");
	m_strConnectID = _T("");
	m_strCameraName = _T("");
	m_strLivePort = _T("");
	m_strSearchPort = _T("");
	m_nDeviceCount = 0;
	m_nSelectDevice = -1;
	m_nSelectChannel = 0;
	m_strMediaAddr = _T("");
	//}}AFX_DATA_INIT

	m_bChangedFlag = FALSE;
	m_bAddFlag = FALSE;
}


void CCCTVConfigDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CCCTVConfigDlg)
	DDX_Control(pDX, IDC_IPADDR, m_ctrlIpAddr);
	DDX_Control(pDX, IDC_LIST_DETECT, m_lstDetect);
	DDX_Control(pDX, IDC_CB_RECTYPE, m_cbRecType);
	DDX_Control(pDX, IDC_CB_CHANNEL, m_cbChannel);
	DDX_Control(pDX, IDC_LIST_CODEC, m_lstCodec);
	DDX_Control(pDX, IDC_LIST_DEVICEINFO, m_lstDevice);
	DDX_Control(pDX, IDC_CB_CH1_PREV, m_cbPreRecord);
	DDX_Control(pDX, IDC_CB_CH1_NEXT, m_cbPostRecord);
	DDX_Control(pDX, IDC_LIST_TERMINAL, m_lstTerminal);
	DDX_Control(pDX, IDC_LIST_DEVICE, m_lstCamera);
	DDX_Text(pDX, IDC_ED_PORT, m_strPort);
	DDX_Text(pDX, IDC_ED_CONNECT_PWD, m_strConnectPwd);
	DDX_Text(pDX, IDC_ED_CONNECT_ID, m_strConnectID);
	DDX_Text(pDX, IDC_ED_CAMERA_NAME, m_strCameraName);
	DDX_Text(pDX, IDC_ED_LIVE_STREAM, m_strLivePort);
	DDX_Text(pDX, IDC_ED_SEARCH_STREAM, m_strSearchPort);
	DDX_Text(pDX, IDC_ED_MEDIA_ADDR, m_strMediaAddr);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CCCTVConfigDlg, CDialog)
	//{{AFX_MSG_MAP(CCCTVConfigDlg)
	ON_BN_CLICKED(IDC_BTN_DETECT, OnBtnDetect)
	ON_BN_CLICKED(IDC_RD_AUTODETECT, OnRdAutodetect)
	ON_BN_CLICKED(IDC_RD_MANUALDETECT, OnRdManualdetect)
	ON_BN_CLICKED(IDC_BTN_ADD, OnBtnAdd)
	ON_BN_CLICKED(IDC_BTN_CANCEL, OnBtnCancel)
	ON_NOTIFY(NM_CLICK, IDC_LIST_DEVICE, OnClickListCamera)
	ON_MESSAGE(UM_SOCKET_RECEIVE, OnSocketReceive)
	ON_WM_CTLCOLOR()
	ON_CBN_SELCHANGE(IDC_CB_RECTYPE, OnSelchangeCbRectype)
	ON_WM_TIMER()
	ON_NOTIFY(NM_CLICK, IDC_LIST_DETECT, OnClickListDetect)
	ON_NOTIFY(NM_CLICK, IDC_LIST_CODEC, OnClickListCodec)
	ON_BN_CLICKED(IDC_BTN_DETECT_2, OnBtnDetect2)
	ON_BN_CLICKED(IDC_BTN_APPLY, OnBtnApply)
	ON_BN_CLICKED(IDC_BTN_MODIFY, OnBtnModify)
	ON_BN_CLICKED(IDC_BTN_DELETE, OnBtnDelete)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

LRESULT CCCTVConfigDlg::OnSocketReceive(BYTE* rcvBuf, long rcvLen)
{
	if (rcvLen < LEN_HEADER) return 0L;

	BYTE	recvData[SOCKET_BUFFSIZE];
	int		recvLen;

	recvLen = rcvLen;
	memcpy(recvData, (void*)rcvBuf, rcvLen);

	PACKET_HEADER ph;
	memcpy(&ph, (BYTE*)rcvBuf, LEN_HEADER);

	CString str;

	switch(ph.Command)
	{
		case CMD_REQUEST_DEVICE_DISCOVERY:
		{
			if(ph.Param3[0] == 0)
			{
				KillTimer(TIMER_DISCOVERY);
				GetDlgItem(IDC_BTN_DETECT)->EnableWindow(TRUE);
			}
			else
			{
				KillTimer(TIMER_PROFILE);
				GetDlgItem(IDC_BTN_DETECT_2)->EnableWindow(TRUE);
			}
			
			if(ph.ErrorCode[0] == '0') // 작업 성공
			{
				if(ph.Param3[0] == 0)
				{
					// 자동 (카메라 리스트 가져오기)
					DEVICEINFO FoundCamera; 
					memcpy(&FoundCamera, &rcvBuf[LEN_HEADER], sizeof(FoundCamera));
					CString str;

					for(int i = 0; i < m_lstDetect.GetItemCount(); i ++)
					{
						str = m_lstDetect.GetItemText(i, 1);
						if(str.Compare(FoundCamera.ip) == 0) return 0L;
					}
					m_lstDetect.InsertItem(m_lstDetect.GetItemCount(), FoundCamera.name);
					m_lstDetect.SetItemText(m_lstDetect.GetItemCount()-1, 1, FoundCamera.ip);
					str.Format("%d", FoundCamera.port);
					m_lstDetect.SetItemText(m_lstDetect.GetItemCount()-1, 2, str);
				}
				else
				{
					// 수동
					int nNvrCodec = 0;
					memset(&m_ViewData.NvrDevice, 0, sizeof(m_ViewData.NvrDevice));
					memset(m_curCodecList, 0, sizeof(m_curCodecList));

					int pos = LEN_HEADER;
					memcpy(&m_ViewData.NvrDevice, &rcvBuf[pos], sizeof(m_ViewData.NvrDevice)); pos += sizeof(m_ViewData.NvrDevice);
					memcpy(&nNvrCodec, &rcvBuf[pos], 4); pos += 4;
					if(nNvrCodec > 0) memcpy(m_curCodecList, &rcvBuf[pos], sizeof(PK_NVR_CODEC)*nNvrCodec);

					m_lstDevice.DeleteAllItems();
					m_lstDevice.InsertItem(0, m_ViewData.NvrDevice.vendor);
					m_lstDevice.SetItemText(0, 1, m_ViewData.NvrDevice.model);
					m_lstDevice.SetItemText(0, 2, m_ViewData.NvrDevice.fwversion);
					m_lstDevice.SetItemText(0, 3, m_ViewData.NvrDevice.id);
					m_lstDevice.SetItemData(0, (DWORD)&m_ViewData.NvrDevice);

					m_lstCodec.DeleteAllItems();
					for(int i = 0; i < nNvrCodec; i ++)
					{
						CString str;
						m_lstCodec.InsertItem(i, m_curCodecList[i].onvif.strName);
						m_lstCodec.SetItemText(i, 1, _T("H.264")); // 현재 H.264만 지원한다.
						str.Format("%d * %d", m_curCodecList[i].onvif.nWidth, m_curCodecList[i].onvif.nHeight);
						m_lstCodec.SetItemText(i, 2, str);
						m_lstCodec.SetItemData(i, (DWORD)&m_curCodecList[i]);
					}
					m_strMediaAddr = m_curCodecList[0].media_addr;
					m_lstCodec.SetItemState(0, LVIS_SELECTED | LVIS_FOCUSED, LVIS_SELECTED | LVIS_FOCUSED);

					BYTE ip[16]={0,};
					hostent *hent = gethostbyname(m_ViewData.NvrDevice.ip);
					memcpy(ip, *hent->h_addr_list, hent->h_length);
					m_ctrlIpAddr.SetAddress(ip[0], ip[1], ip[2], ip[3]);
					m_strPort.Format("%d", m_ViewData.NvrDevice.port);
					m_strConnectID = m_ViewData.NvrDevice.id;
					m_strConnectPwd = m_ViewData.NvrDevice.pwd;
					m_strCameraName = m_ViewData.NvrDevice.name;
					m_strMediaAddr = m_curCodecList[0].media_addr;

					m_strUri = m_ViewData.NvrDevice.uri;
					m_strMediaUri = m_ViewData.NvrDevice.media_uri;

					UpdateData(FALSE);
				}
			}
			else
			{
			}
			break;
		}
			
	}

	return 0L;
}
/////////////////////////////////////////////////////////////////////////////
// CCCTVConfigDlg message handlers

BOOL CCCTVConfigDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	// TODO: Add extra initialization here

	theApp.pSocket->RegisterWnd(this->m_hWnd);

	
	RefreshControls();
	RefreshContent();
	LoadFromUDB();

	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}


void CCCTVConfigDlg::RefreshControls()
{
	SetWindowText(theApp.multiLang->GetTextItem(TDS_NVR_CONFIG));

	GetDlgItem(IDC_ST_DEVICELIST)->SetWindowText(theApp.multiLang->GetTextItem(TDS_CAMERA_LIST));
	GetDlgItem(IDC_ST_DETECTLIST)->SetWindowText(theApp.multiLang->GetTextItem(TDS_DETECT_LIST));
	GetDlgItem(IDC_BTN_DETECT)->SetWindowText(theApp.multiLang->GetTextItem(TDS_DETECT));
	GetDlgItem(IDC_BTN_DETECT_2)->SetWindowText(theApp.multiLang->GetTextItem(TDS_DETECT));	
	GetDlgItem(IDC_ST_TERMINAL)->SetWindowText(theApp.multiLang->GetTextItem(TDS_TERMINAL));
	GetDlgItem(IDC_GB_CAMERA_INFO)->SetWindowText(theApp.multiLang->GetTextItem(TDS_CAMERA_INFO));
	GetDlgItem(IDC_ST_DEVICE_INFO)->SetWindowText(theApp.multiLang->GetTextItem(TDS_DEVICE_INFO));
	GetDlgItem(IDC_ST_CODEC)->SetWindowText(theApp.multiLang->GetTextItem(TDS_CODEC_INFO));
	GetDlgItem(IDC_ST_RECTYPE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_RECORD_TYPE));
	GetDlgItem(IDC_ST_PRE_RECORD)->SetWindowText(theApp.multiLang->GetTextItem(TDS_PRE_RECORD));
	GetDlgItem(IDC_ST_POST_RECORD)->SetWindowText(theApp.multiLang->GetTextItem(TDS_POST_RECORD));
	
	GetDlgItem(IDC_ST_IPADDR)->SetWindowText(theApp.multiLang->GetTextItem(TDS_IPADDRESS));
	GetDlgItem(IDC_ST_PORT)->SetWindowText(theApp.multiLang->GetTextItem(TDS_TCPPORT));
	GetDlgItem(IDC_ST_ID)->SetWindowText(theApp.multiLang->GetTextItem(TDS_CONNECT_ID));
	GetDlgItem(IDC_ST_PW)->SetWindowText(theApp.multiLang->GetTextItem(TDS_PASSWORD));
	GetDlgItem(IDC_ST_MEDIA_ADDR)->SetWindowText(theApp.multiLang->GetTextItem(TDS_MEDIA_ADDR));
	GetDlgItem(IDC_ST_CAMERA_NAME)->SetWindowText(theApp.multiLang->GetTextItem(TDS_CAMERA_NAME));
	GetDlgItem(IDC_ST_SEL_CHANNEL)->SetWindowText(theApp.multiLang->GetTextItem(TDS_PEOPLECOUNT_CHANNEL));

	GetDlgItem(IDC_GB_STREAM)->SetWindowText(theApp.multiLang->GetTextItem(TDS_STREAM_PORT));
	GetDlgItem(IDC_ST_LIVE_STREAM)->SetWindowText(theApp.multiLang->GetTextItem(TDS_LIVE_STREAM_PORT));
	GetDlgItem(IDC_ST_SEARCH_STREAM)->SetWindowText(theApp.multiLang->GetTextItem(TDS_SEARCH_STREAM_PORT));
	
	//GetDlgItem(IDC_ST_CHANNEL_LIVE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_CHANNEL_LIVE));
	GetDlgItem(IDC_BTN_ADD)->SetWindowText(theApp.multiLang->GetTextItem(TDM_ADD));
	GetDlgItem(IDC_BTN_MODIFY)->SetWindowText(theApp.multiLang->GetTextItem(TDM_MODIFY));
	GetDlgItem(IDC_BTN_DELETE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_DELETE));
	GetDlgItem(IDC_BTN_CANCEL)->SetWindowText(theApp.multiLang->GetTextItem(TDM_CLOSE));
	GetDlgItem(IDC_BTN_APPLY)->SetWindowText(theApp.multiLang->GetTextItem(TDM_MODIFY));
	
	
	//카메라 정보
	//m_lstCamera.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT | LVS_EX_HEADERDRAGDROP);	
	m_lstCamera.SetExtendedStyle(LVS_EX_FULLROWSELECT | LVS_EX_HEADERDRAGDROP);	
	m_lstCamera.InsertColumn(0, theApp.multiLang->GetTextItem(TDS_CAMERA_NAME), LVCFMT_LEFT, 120);
	m_lstCamera.InsertColumn(1, theApp.multiLang->GetTextItem(TDS_IPADDRESS), LVCFMT_LEFT, 100);
	m_lstCamera.InsertColumn(2, theApp.multiLang->GetTextItem(TDS_EXCONTROL_PORT), LVCFMT_LEFT, 80);
	m_lstCamera.InsertColumn(3, theApp.multiLang->GetTextItem(TDS_PEOPLECOUNT_CHANNEL), LVCFMT_LEFT, 60);
	CImageList m_image;
	m_image.Create(1,15,ILC_COLORDDB,1,0); 
	m_lstCamera.SetImageList(&m_image,LVSIL_SMALL); 

	//m_lstCamera.SetColumnWidth(IDX_NAME, 100);
	//m_lstCamera.SetColumnWidth(IDX_IP, 100);	
	
	//카메라 탐색
	//m_lstDetect.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT | LVS_EX_HEADERDRAGDROP);	
	m_lstDetect.SetExtendedStyle(LVS_EX_FULLROWSELECT | LVS_EX_HEADERDRAGDROP);	
	m_lstDetect.InsertColumn(0, theApp.multiLang->GetTextItem(TDS_CAMERA_NAME), LVCFMT_LEFT, 120);
	m_lstDetect.InsertColumn(1, theApp.multiLang->GetTextItem(TDS_IPADDRESS), LVCFMT_LEFT, 100);
	m_lstDetect.InsertColumn(2, theApp.multiLang->GetTextItem(TDS_EXCONTROL_PORT), LVCFMT_LEFT, 80);
	m_lstDetect.SetImageList(&m_image,LVSIL_SMALL); 	
	
	//장치 정보	
	//m_lstDevice.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT | LVS_EX_HEADERDRAGDROP);	
	m_lstDevice.SetExtendedStyle(LVS_EX_FULLROWSELECT | LVS_EX_HEADERDRAGDROP);	
	m_lstDevice.InsertColumn(0, theApp.multiLang->GetTextItem(TDS_COMPANY_NAME), LVCFMT_LEFT, 120);
	m_lstDevice.InsertColumn(1, theApp.multiLang->GetTextItem(TDS_MODEL), LVCFMT_LEFT, 100);
	m_lstDevice.InsertColumn(2, theApp.multiLang->GetTextItem(TDS_VERSION), LVCFMT_LEFT, 100);
	m_lstDevice.InsertColumn(3, theApp.multiLang->GetTextItem(TDS_CONNECT_ID), LVCFMT_LEFT, 100);
	m_lstDevice.SetImageList(&m_image,LVSIL_SMALL); 
	/*
	CString str; str.Format("%s %s", theApp.multiLang->GetTextItem(TDS_CONNECT), theApp.multiLang->GetTextItem(TDS_ID));
	m_lstDevice.InsertColumn(IDX_ID, str, LVCFMT_CENTER);	
	m_lstDevice.SetColumnWidth(IDX_COMPANY, 100);
	m_lstDevice.SetColumnWidth(IDX_MODEL, 100);
	m_lstDevice.SetColumnWidth(IDX_FIRMWARE, 40);
	m_lstDevice.SetColumnWidth(IDX_ID, 100);
	*/
	
	//코덱	
	//m_lstCodec.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT | LVS_EX_HEADERDRAGDROP);	
	m_lstCodec.SetExtendedStyle(LVS_EX_FULLROWSELECT | LVS_EX_HEADERDRAGDROP);	
	m_lstCodec.InsertColumn(0, theApp.multiLang->GetTextItem(TDS_NAME), LVCFMT_LEFT, 100);
	m_lstCodec.InsertColumn(1, theApp.multiLang->GetTextItem(TDS_CODEC), LVCFMT_LEFT, 100);
	m_lstCodec.InsertColumn(2, theApp.multiLang->GetTextItem(TDS_RESOLUTION), LVCFMT_LEFT,100);		
	m_lstCodec.SetImageList(&m_image,LVSIL_SMALL); 	
	/*
	m_lstDevice.SetColumnWidth(IDX_QUALITY, 100);
	m_lstDevice.SetColumnWidth(IDX_CODEC, 100);
	m_lstDevice.SetColumnWidth(IDX_SCREEN, 40);*/
	
	
	//단말기 정보
	//m_lstTerminal.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT | LVS_EX_HEADERDRAGDROP | LVS_EX_CHECKBOXES);
	m_lstTerminal.SetExtendedStyle(LVS_EX_FULLROWSELECT | LVS_EX_HEADERDRAGDROP | LVS_EX_CHECKBOXES);
	m_lstTerminal.InsertColumn(0, theApp.multiLang->GetTextItem(TDS_TERMINAL), LVCFMT_LEFT, 250);
	m_lstTerminal.InsertColumn(1, theApp.multiLang->GetTextItem(TDS_IPADDRESS), LVCFMT_LEFT, 190);
	//m_lstTerminal.SetColumnWidth(0, 190);	
	
}
void CCCTVConfigDlg::RefreshContent()
{
	//단말기 리스트 등록
	CString strTid, strIp;
	int nCount = ((CViewMonitor*)theApp.pChildView[VIEW_MONITOR])->m_lcterminal.GetItemCount();
	for(int i = 0; i < nCount; i++)
	{
		strTid = ((CViewMonitor*)theApp.pChildView[VIEW_MONITOR])->m_lcterminal.GetItemText(i, TSL_TERMINAL);		
		strIp = ((CViewMonitor*)theApp.pChildView[VIEW_MONITOR])->m_lcterminal.GetItemText(i, TSL_IP);

		m_lstTerminal.InsertItem(i, strTid);
		m_lstTerminal.SetItemText(i, 1, strIp);
	}

	CString str;

	// 채널
	for(i = 0; i < MAX_NVR_CHANNEL; i++)
	{
		str.Format("%d %s", i+1, theApp.multiLang->GetTextItem(TDS_PEOPLECOUNT_CHANNEL));
		m_cbChannel.AddString(str);
		m_cbChannel.SetCurSel(0);
	}

	// 녹화 방식
	str.Format("%s", theApp.multiLang->GetTextItem(TDC_EVENT));
	m_cbRecType.AddString(str);
	str.Format("%s", theApp.multiLang->GetTextItem(TDS_FULL));
	m_cbRecType.AddString(str);
	m_cbRecType.SetCurSel(0);

	//이벤트녹화 범위 설정
	for(i = 0; i < 15; i++)
	{
		str.Format("%d %s", i+1, theApp.multiLang->GetTextItem(TDC_ST_SECOND));
		m_cbPreRecord.AddString(str);
		m_cbPostRecord.AddString(str);
	}	
	m_cbPreRecord.SetCurSel(i-1);
	m_cbPostRecord.SetCurSel(i-1);

	m_strLivePort.Format("%d", sc.NvrLivePort);
	m_strSearchPort.Format("%d", sc.NvrSearchPort);

	UpdateData(FALSE);

}

void CCCTVConfigDlg::CheckSelect(BOOL bAutoCheck)
{

}

void CCCTVConfigDlg::OnBtnDetect() 
{
	// TODO: Add your control notification handler code here
	m_lstDetect.DeleteAllItems();
	m_DetectMode = 0; // 자동

	PACKET_HEADER	ph;	memset(&ph, 0x00, LEN_HEADER);
	ph.Start = START_MARK;
	ph.Command = CMD_REQUEST_DEVICE_DISCOVERY;
	ph.ClientID = sc.cid;
	ph.TerminalID = 0;
	ph.Param3[0] = 0; // Get device info
	memcpy(ph.ErrorCode, "0000", 4); // Server Response TimeOut

	theApp.pSocket->SendPacket(ph);
	
	GetDlgItem(IDC_BTN_DETECT)->EnableWindow(FALSE);

	SetTimer(TIMER_DISCOVERY, DISCOVERY_TIMEOUT, NULL);
}

void CCCTVConfigDlg::OnBtnDetect2() 
{
	// TODO: Add your control notification handler code here
	UpdateData(TRUE);

//	char szConnectIP[16]={0,};
	CString strConnectIP;

	BYTE ip[16]={0,};
	m_ctrlIpAddr.GetAddress(ip[0], ip[1], ip[2], ip[3]);
	strConnectIP.Format("%d.%d.%d.%d", ip[0], ip[1], ip[2], ip[3]);
	
	CCCTVLogonDlg dlg;
	dlg.m_strConnectPort = m_strPort;
	dlg.m_strConnectID = m_strConnectID;
	dlg.m_strConnectPwd = m_strConnectPwd;
	dlg.m_strConnectIP = strConnectIP;
	if(dlg.DoModal() == IDCANCEL) return;

	long Port = atoi(m_strDetectPort);

	GetDlgItem(IDC_BTN_DETECT_2)->EnableWindow(FALSE);
	GetCameraProfile((LPCTSTR)m_strCameraName, (LPCTSTR)m_strDetectIP, Port, (LPCTSTR)m_strDetectID, (LPCTSTR)m_strDetectPwd);
}

void CCCTVConfigDlg::OnRdAutodetect() 
{
	// TODO: Add your control notification handler code here
	CheckSelect(TRUE);
}

void CCCTVConfigDlg::OnRdManualdetect() 
{
	// TODO: Add your control notification handler code here
	CheckSelect(FALSE);
}

int	CCCTVConfigDlg::LoadFromUDB()
{
	// Load Camera Information
	
	memset(&m_NvrConfig, 0, sizeof(m_NvrConfig));
	memset(m_NvrDevice, 0, sizeof(m_NvrDevice));
	memset(m_NvrCodec, 0, sizeof(m_NvrCodec));

	BYTE retVal;
	long d_ChannelID=0;
	DWORD dwLen;
	CString str;


	for(int i = 0; i < MAX_NVR_CHANNEL; i ++)
	{
		str.Format("where L_ChannelID=%d", i + 1);

		retVal = theApp.udb.dbRecordRead("tNvrChannelConfig", 15, str,
			//"L_ChannelID", COL_LONG, &d_ChannelID, sizeof(LONG), &dwLen,
			"L_IsActive", COL_LONG, &m_NvrConfig.camera_info[i].use, sizeof(LONG), &dwLen,
			"C_IPAddr", COL_VCHAR, m_NvrConfig.camera_info[i].ip, sizeof(m_NvrConfig.camera_info[i].ip), &dwLen,
			"L_Port", COL_LONG, &m_NvrConfig.camera_info[i].port, sizeof(LONG), &dwLen,
			"C_ConnectID", COL_VCHAR, m_NvrConfig.camera_info[i].id, sizeof(m_NvrConfig.camera_info[i].id), &dwLen,
			"C_ConnectPwd", COL_VCHAR, m_NvrConfig.camera_info[i].pwd, sizeof(m_NvrConfig.camera_info[i].pwd), &dwLen,
			"L_ImageX", COL_LONG, &m_NvrConfig.camera_info[i].width, sizeof(LONG), &dwLen,
			"L_ImageY", COL_LONG, &m_NvrConfig.camera_info[i].height, sizeof(LONG), &dwLen,
			"L_FPS", COL_LONG, &m_NvrConfig.camera_info[i].fps, sizeof(LONG), &dwLen,
			"L_BPS", COL_LONG, &m_NvrConfig.camera_info[i].bps, sizeof(LONG), &dwLen,
			"C_Uri", COL_VCHAR, m_NvrConfig.camera_info[i].uri, sizeof(m_NvrConfig.camera_info[i].uri), &dwLen,
			"C_MediaUri", COL_VCHAR, m_NvrConfig.camera_info[i].media_uri, sizeof(m_NvrConfig.camera_info[i].media_uri), &dwLen,
			"C_MediaAddr", COL_VCHAR, m_NvrConfig.camera_info[i].media_addr, sizeof(m_NvrConfig.camera_info[i].media_addr), &dwLen,
			"L_PreRecord", COL_LONG, &m_NvrConfig.pre_record[i], sizeof(LONG), &dwLen,
			"L_PostRecord", COL_LONG, &m_NvrConfig.post_record[i], sizeof(LONG), &dwLen,
			"L_RecType", COL_LONG, &m_NvrConfig.use_full_record[i], sizeof(LONG), &dwLen);

		if(retVal == RSP_OK)
		{
			
		}
	}

	char d_Name[128] = {0,};
	char d_IPAddr[16] = {0,};
	UINT d_Port;
	char d_ConnectID[64] = {0,};
	char d_ConnectPwd[64] = {0,};
	char d_uri[MAX_PATH] = {0,};
	char d_Vendor[32] = {0,};
	char d_Model[32] = {0,};
	char d_FirmwareVer[32] = {0,};
	int idx = 0;

	str = "";
	retVal = theApp.udb.dbFetchRead("iNvrDevice", 10, str,
		"L_ChannelID", COL_LONG, &d_ChannelID, sizeof(LONG), &dwLen,
		"C_Name", COL_VCHAR, d_Name, sizeof(d_Name), &dwLen,
		"C_IPAddr", COL_VCHAR, d_IPAddr, sizeof(m_NvrDevice[i].ip), &dwLen,
		"L_Port", COL_LONG, &d_Port, sizeof(LONG), &dwLen,
		"C_ConnectID", COL_VCHAR, d_ConnectID, sizeof(d_ConnectID), &dwLen,
		"C_ConnectPwd", COL_VCHAR, d_ConnectPwd, sizeof(d_ConnectPwd), &dwLen,
		"C_URI", COL_VCHAR, d_uri, sizeof(d_uri), &dwLen,
		"C_Vendor", COL_VCHAR, d_Vendor, sizeof(d_Vendor), &dwLen,
		"C_Model", COL_VCHAR, d_Model, sizeof(d_Model), &dwLen,
		"C_FirmwareVer", COL_VCHAR, d_FirmwareVer, sizeof(d_FirmwareVer), &dwLen);

	while(retVal == RSP_OK)
	{
		retVal = theApp.udb.dbFetchGet();
		if(retVal == RSP_OK)
		{
			idx = d_ChannelID -1;
			memcpy(m_NvrDevice[idx].name, d_Name, sizeof(m_NvrDevice[idx].name));
			memcpy(m_NvrDevice[idx].ip, d_IPAddr, sizeof(m_NvrDevice[idx].ip));
			m_NvrDevice[idx].port = d_Port;
			memcpy(m_NvrDevice[idx].id, d_ConnectID, sizeof(m_NvrDevice[idx].id));
			memcpy(m_NvrDevice[idx].pwd, d_ConnectPwd, sizeof(m_NvrDevice[idx].pwd));
			memcpy(m_NvrDevice[idx].uri, d_uri, sizeof(m_NvrDevice[idx].uri));
			memcpy(m_NvrDevice[idx].vendor, d_Vendor, sizeof(m_NvrDevice[idx].vendor));
			memcpy(m_NvrDevice[idx].model, d_Model, sizeof(m_NvrDevice[idx].model));
			memcpy(m_NvrDevice[idx].fwversion, d_FirmwareVer, sizeof(m_NvrDevice[idx].fwversion));
			
			if(m_NvrConfig.camera_info[idx].use == 1)
			{
				m_lstCamera.InsertItem(m_lstCamera.GetItemCount(), d_Name);
				m_lstCamera.SetItemText(m_lstCamera.GetItemCount()-1, 1, d_IPAddr);
				str.Format("%d", d_Port);
				m_lstCamera.SetItemText(m_lstCamera.GetItemCount()-1, 2, str);
				str.Format("%d %s", d_ChannelID, theApp.multiLang->GetTextItem(TDS_PEOPLECOUNT_CHANNEL));
				m_lstCamera.SetItemText(m_lstCamera.GetItemCount()-1, 3, str);
			}
		}
	}

	theApp.udb.dbFetchEnd();


	memset(&m_NvrCodec, 0, sizeof(m_NvrCodec));
	//char d_Name[128]={0};
	char d_Token[128]={0};
	long d_CodecID, d_Width, d_Height, d_Quality, d_Framerate, d_Bitrate;
	retVal = theApp.udb.dbFetchRead("iNvrCodec", 9, "",
		"L_ChannelID", COL_LONG, &d_ChannelID, sizeof(LONG), &dwLen,
		"C_Name", COL_VCHAR, d_Name, sizeof(d_Name), &dwLen,
		"C_Token", COL_VCHAR, d_Token, sizeof(d_Token), &dwLen,
		"L_CodecID", COL_LONG, &d_CodecID, sizeof(LONG), &dwLen,
		"L_ImageX", COL_LONG, &d_Width, sizeof(LONG), &dwLen,
		"L_ImageY", COL_LONG, &d_Height, sizeof(LONG), &dwLen,
		"L_Quality", COL_LONG, &d_Quality, sizeof(LONG), &dwLen,
		"L_FPS", COL_LONG, &d_Framerate, sizeof(LONG), &dwLen,
		"L_BPS", COL_LONG, &d_Bitrate, sizeof(LONG), &dwLen);

	while(retVal == RSP_OK)
	{
		retVal = theApp.udb.dbFetchGet();
		if(retVal == RSP_OK)
		{
			long idx = d_ChannelID - 1;
			sprintf(m_NvrCodec[idx].strName, "%s", d_Name);
			sprintf(m_NvrCodec[idx].strToken, "%s", d_Token);
			m_NvrCodec[idx].nCodecID = d_CodecID;
			m_NvrCodec[idx].nWidth = d_Width;
			m_NvrCodec[idx].nHeight = d_Height;
			m_NvrCodec[idx].nQuality = d_Quality;
			m_NvrCodec[idx].nFramerate = d_Framerate;
			m_NvrCodec[idx].nBitrate = d_Bitrate;
		}
	}

	theApp.udb.dbFetchEnd();

	return 1;

}

void CCCTVConfigDlg::OnBtnAdd() 
{
	// TODO: Add your control notification handler code here
	if(GetDataFromView() == FALSE) return;

	m_bAddFlag = TRUE;
	long ChannelID = m_ViewData.ChannelID;
	long idx = m_ViewData.ChannelID -1;

	CString str;
	str.Format("where L_ChannelID=%d", ChannelID);
	long d_Active;
	char d_IPAddr[16]={0,};
	DWORD dwLen;

	BYTE retVal = theApp.udb.dbRecordRead("tNvrChannelConfig", 2, str,
		"L_IsActive", COL_LONG, &d_Active, sizeof(LONG), &dwLen,
		"C_IPAddr", COL_VCHAR, d_IPAddr, sizeof(d_IPAddr), &dwLen);

	if(retVal == RSP_OK)
	{
		// 채널이 이미 등록 되어 있음.
		if(d_Active == 0) 
		{
			OnBtnModify();
		}
		else
		{
			str.Format(theApp.multiLang->GetTextItem(TDS_DUP_CAMERA), d_IPAddr);
			int ret = AfxMessageBox(str, MB_OKCANCEL);
			if(ret == IDOK)
			{
				OnBtnModify();
			}
		}
		m_bAddFlag = FALSE;
		return;
	}

	theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_OFF);
	
	retVal = theApp.udb.dbRecordWrite("tNvrChannelConfig", 16,
			"L_ChannelID", COL_LONG, &ChannelID, sizeof(LONG),
			"L_IsActive", COL_LONG, &m_ViewData.NvrConfig.camera_info[idx].use, sizeof(LONG),
			"C_IPAddr", COL_VCHAR, m_ViewData.NvrConfig.camera_info[idx].ip, strlen(m_ViewData.NvrConfig.camera_info[idx].ip),
			"L_Port", COL_LONG, &m_ViewData.NvrConfig.camera_info[idx].port, sizeof(LONG),
			"C_ConnectID", COL_VCHAR, m_ViewData.NvrConfig.camera_info[idx].id, strlen(m_ViewData.NvrConfig.camera_info[idx].id),
			"C_ConnectPwd", COL_VCHAR, m_ViewData.NvrConfig.camera_info[idx].pwd, strlen(m_ViewData.NvrConfig.camera_info[idx].pwd),
			"L_ImageX", COL_LONG, &m_ViewData.NvrConfig.camera_info[idx].width, sizeof(LONG),
			"L_ImageY", COL_LONG, &m_ViewData.NvrConfig.camera_info[idx].height, sizeof(LONG),
			"L_FPS", COL_LONG, &m_ViewData.NvrConfig.camera_info[idx].fps, sizeof(LONG),
			"L_BPS", COL_LONG, &m_ViewData.NvrConfig.camera_info[idx].bps, sizeof(LONG),
			"C_Uri", COL_VCHAR, m_ViewData.NvrConfig.camera_info[idx].uri, strlen(m_ViewData.NvrConfig.camera_info[idx].uri),
			"C_MediaUri", COL_VCHAR, m_ViewData.NvrConfig.camera_info[idx].media_uri, strlen(m_ViewData.NvrConfig.camera_info[idx].media_uri),
			"C_MediaAddr", COL_VCHAR, m_ViewData.NvrConfig.camera_info[idx].media_addr, strlen(m_ViewData.NvrConfig.camera_info[idx].media_addr),
			"L_PreRecord", COL_LONG, &m_ViewData.NvrConfig.pre_record[idx], sizeof(LONG),
			"L_PostRecord", COL_LONG, &m_ViewData.NvrConfig.post_record[idx], sizeof(LONG),
			"L_RecType", COL_LONG, &m_ViewData.NvrConfig.use_full_record[idx], sizeof(LONG));

	if(retVal != RSP_OK)
	{
		//theApp.udb.ErrorMessage("[W:tNvrChannelConfig] Fail to insert NVR configration data.!!!");
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_DB_FAILED));
		theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_ON);
		m_bAddFlag = FALSE;
		return;
	}
	
	retVal = theApp.udb.dbRecordDelete("iNvrDevice", str);
	retVal = theApp.udb.dbRecordWrite("iNvrDevice", 10,
		"L_ChannelID", COL_LONG, &ChannelID, sizeof(LONG),
		"C_Name", COL_VCHAR, m_ViewData.NvrDevice.name, strlen(m_ViewData.NvrDevice.name),
		"C_IPAddr", COL_VCHAR, m_ViewData.NvrDevice.ip, strlen(m_ViewData.NvrDevice.ip),
		"L_Port", COL_LONG, &m_ViewData.NvrDevice.port, sizeof(LONG),
		"C_ConnectID", COL_VCHAR, m_ViewData.NvrDevice.id, strlen(m_ViewData.NvrDevice.id),
		"C_ConnectPwd", COL_VCHAR, m_ViewData.NvrDevice.pwd, strlen(m_ViewData.NvrDevice.pwd),
		"C_URI", COL_VCHAR, m_ViewData.NvrDevice.uri, strlen(m_ViewData.NvrDevice.uri),
		"C_Vendor", COL_VCHAR, m_ViewData.NvrDevice.vendor, strlen(m_ViewData.NvrDevice.vendor),
		"C_Model", COL_VCHAR, m_ViewData.NvrDevice.model, strlen(m_ViewData.NvrDevice.model),
		"C_FirmwareVer", COL_VCHAR, m_ViewData.NvrDevice.fwversion, strlen(m_ViewData.NvrDevice.fwversion));

	if(retVal != RSP_OK)
	{
		theApp.udb.dbExecuteTransact(SQL_ROLLBACK);
		//theApp.udb.ErrorMessage("[W:iNvrDevice] Fail to insert NVR configration data.!!!");
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_DB_FAILED));
		theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_ON);
		m_bAddFlag = FALSE;
		return;
	}

	retVal = theApp.udb.dbRecordDelete("iNvrCodec", str);
	retVal = theApp.udb.dbRecordWrite("iNvrCodec", 9,
		"L_ChannelID", COL_LONG, &ChannelID, sizeof(LONG),
		"C_Name", COL_VCHAR, m_ViewData.pkNvrCodec.onvif.strName, sizeof(m_ViewData.pkNvrCodec.onvif.strName),
		"C_Token", COL_VCHAR, m_ViewData.pkNvrCodec.onvif.strToken, sizeof(m_ViewData.pkNvrCodec.onvif.strToken),
		"L_CodecID", COL_LONG, &m_ViewData.pkNvrCodec.onvif.nCodecID, sizeof(LONG),
		"L_ImageX", COL_LONG, &m_ViewData.pkNvrCodec.onvif.nWidth, sizeof(LONG),
		"L_ImageY", COL_LONG, &m_ViewData.pkNvrCodec.onvif.nHeight, sizeof(LONG),
		"L_Quality", COL_LONG, &m_ViewData.pkNvrCodec.onvif.nQuality, sizeof(LONG),
		"L_FPS", COL_LONG, &m_ViewData.pkNvrCodec.onvif.nFramerate, sizeof(LONG),
		"L_BPS", COL_LONG, &m_ViewData.pkNvrCodec.onvif.nBitrate, sizeof(LONG));

	if(retVal != RSP_OK)
	{
		theApp.udb.dbExecuteTransact(SQL_ROLLBACK);
		//theApp.udb.ErrorMessage("[W:iNvrCodec] Fail to insert NVR configration data.!!!");
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_DB_FAILED));
		theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_ON);
		m_bAddFlag = FALSE;
		return;
	}		

	for(int i = 0; i < m_lstTerminal.GetItemCount(); i ++)
	{
		
		str = m_lstTerminal.GetItemText(i, 0);
		long TerminalID = atoi(str);
		long d_Flag = 0;

		if(m_lstTerminal.GetCheck(i) == TRUE) d_Flag = 1;
		else d_Flag = 0;

		str.Format("where L_ID=%d", TerminalID);
		CString strCol; strCol.Format("L_NvrChannel%d", ChannelID);
		retVal = theApp.udb.dbRecordUpdate("tTerminal", 1, str,	strCol, COL_LONG, &d_Flag, sizeof(LONG));	

		if(retVal != RSP_OK)
		{
			theApp.udb.dbExecuteTransact(SQL_ROLLBACK);
			//theApp.udb.ErrorMessage("[W:tTerminal] Fail to insert NVR configration data.!!!");
			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_DB_FAILED));
			theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_ON);
			m_bAddFlag = FALSE;
			return;
		}		

	}
	

	theApp.udb.dbExecuteTransact(SQL_COMMIT);
	theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_ON);

	//////////////////////////////////////////////////////////////////////////
	// 카메라 ListCtrl 업데이트	
	m_lstCamera.InsertItem(m_lstCamera.GetItemCount(), m_ViewData.NvrDevice.name);
	m_lstCamera.SetItemText(m_lstCamera.GetItemCount()-1, 1, m_ViewData.NvrDevice.ip);
	str; str.Format("%d", m_ViewData.NvrDevice.port);
	m_lstCamera.SetItemText(m_lstCamera.GetItemCount()-1, 2, str);
	m_cbChannel.GetWindowText(str);
	m_lstCamera.SetItemText(m_lstCamera.GetItemCount()-1, 3, str);
	
	//////////////////////////////////////////////////////////////////////////
	// 구조체 업데이트
	memcpy(&m_NvrConfig.camera_info[idx], &m_ViewData.NvrConfig.camera_info[idx], sizeof(CAMERAINFO));
	m_NvrConfig.use_full_record[idx] = m_ViewData.NvrConfig.use_full_record[idx];
	m_NvrConfig.pre_record[idx] = m_ViewData.NvrConfig.pre_record[idx];
	m_NvrConfig.post_record[idx] = m_ViewData.NvrConfig.post_record[idx];
	
	memcpy(&m_NvrDevice[idx], &m_ViewData.NvrDevice, sizeof(DEVICEINFO));

	memcpy(&m_NvrCodec[idx], &m_ViewData.pkNvrCodec.onvif, sizeof(OnvifParamProfile));

	BroadcastClientModify(JOB_CLASS_NVR, JOB_PROC_INSERT, ChannelID, 0, 0);	
	m_bChangedFlag = TRUE;
		
	AfxMessageBox(theApp.multiLang->GetTextItem(TDS_DONE_PROCESS));
	m_bAddFlag = FALSE;
}

void CCCTVConfigDlg::OnBtnModify() 
{
	// TODO: Add your control notification handler code here

	if(GetDataFromView() == FALSE) return;

	long ChannelID = m_ViewData.ChannelID;
	long idx = ChannelID-1;

	CString strChannel;
	int nItem = m_lstCamera.GetNextItem(-1, LVNI_SELECTED);
	strChannel = m_lstCamera.GetItemText(nItem, 3);
	int orgChannelID = atoi(strChannel); // 변경전 Channel ID


	CString str;
	str.Format("where L_ChannelID=%d", ChannelID);
	long d_Active;
	char d_IPAddr[16]={0,};
	DWORD dwLen;

	BYTE retVal = theApp.udb.dbRecordRead("tNvrChannelConfig", 2, str,
		"L_IsActive", COL_LONG, &d_Active, sizeof(LONG), &dwLen,
		"C_IPAddr", COL_VCHAR, d_IPAddr, sizeof(d_IPAddr), &dwLen);

	BOOL bUpdateFlag = FALSE;
	if(retVal == RSP_OK)
	{
		if(ChannelID == orgChannelID)
		{
			// 기존 채널 업데이트
			bUpdateFlag = TRUE;
		}
		else
		{
			// 채널 변경됨.
			if(d_Active == 1)
			{
				str.Format(theApp.multiLang->GetTextItem(TDS_DUP_CAMERA), d_IPAddr);
				int ret = AfxMessageBox(str, MB_OKCANCEL);
				if(ret == IDOK)
					bUpdateFlag = TRUE;
				else
					return;
			}
			else
			{
				bUpdateFlag = TRUE;
			}
		}
	}
	else if(retVal == RSP_NODATA)
	{
		// 채널 추가
		OnBtnAdd();
		if(ChannelID != orgChannelID)
		{
			// 기존 채널 삭제 처리
			if(m_bAddFlag == FALSE)
			{
				str.Format("where L_ChannelID=%d", orgChannelID);
				m_ViewData.NvrConfig.camera_info[orgChannelID-1].use = 0;
				BYTE retVal = theApp.udb.dbRecordUpdate("tNvrChannelConfig", 1, str,
						"L_IsActive", COL_LONG, &m_ViewData.NvrConfig.camera_info[orgChannelID-1].use, sizeof(LONG));
				if(retVal == RSP_OK) m_lstCamera.DeleteItem(nItem);
			}

		}
		return;
	}

	if(bUpdateFlag == TRUE)
	{
		theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_OFF);

		if(ChannelID != orgChannelID && m_bAddFlag == FALSE)
		{
			// 기존 채널 삭제 처리//////////////////////////////////////////////////////////
			str.Format("where L_ChannelID=%d", orgChannelID);
			m_ViewData.NvrConfig.camera_info[orgChannelID-1].use = 0;
			BYTE retVal = theApp.udb.dbRecordUpdate("tNvrChannelConfig", 1, str, "L_IsActive", COL_LONG, &m_ViewData.NvrConfig.camera_info[orgChannelID-1].use, sizeof(LONG));
			if(retVal == RSP_OK) m_lstCamera.DeleteItem(nItem);
			/////////////////////////////////////////////////////////////////////////////////
		}

		CString strQ, str;
		strQ.Format("where L_ChannelID=%d", ChannelID);
		retVal = theApp.udb.dbRecordUpdate("tNvrChannelConfig", 15, strQ,
				"L_IsActive", COL_LONG, &m_ViewData.NvrConfig.camera_info[idx].use, sizeof(LONG),
				"C_IPAddr", COL_VCHAR, m_ViewData.NvrConfig.camera_info[idx].ip, strlen(m_ViewData.NvrConfig.camera_info[idx].ip),
				"L_Port", COL_LONG, &m_ViewData.NvrConfig.camera_info[idx].port, sizeof(LONG),
				"C_ConnectID", COL_VCHAR, m_ViewData.NvrConfig.camera_info[idx].id, strlen(m_ViewData.NvrConfig.camera_info[idx].id),
				"C_ConnectPwd", COL_VCHAR, m_ViewData.NvrConfig.camera_info[idx].pwd, strlen(m_ViewData.NvrConfig.camera_info[idx].pwd),
				"L_ImageX", COL_LONG, &m_ViewData.NvrConfig.camera_info[idx].width, sizeof(LONG),
				"L_ImageY", COL_LONG, &m_ViewData.NvrConfig.camera_info[idx].height, sizeof(LONG),
				"L_FPS", COL_LONG, &m_ViewData.NvrConfig.camera_info[idx].fps, sizeof(LONG),
				"L_BPS", COL_LONG, &m_ViewData.NvrConfig.camera_info[idx].bps, sizeof(LONG),
				"C_Uri", COL_VCHAR, m_ViewData.NvrConfig.camera_info[idx].uri, strlen(m_ViewData.NvrConfig.camera_info[idx].uri),
				"C_MediaUri", COL_VCHAR, m_ViewData.NvrConfig.camera_info[idx].media_uri, strlen(m_ViewData.NvrConfig.camera_info[idx].media_uri),
				"C_MediaAddr", COL_VCHAR, m_ViewData.NvrConfig.camera_info[idx].media_addr, strlen(m_ViewData.NvrConfig.camera_info[idx].media_addr),
				"L_PreRecord", COL_LONG, &m_ViewData.NvrConfig.pre_record[idx], sizeof(LONG),
				"L_PostRecord", COL_LONG, &m_ViewData.NvrConfig.post_record[idx], sizeof(LONG),
				"L_RecType", COL_LONG, &m_ViewData.NvrConfig.use_full_record[idx], sizeof(LONG));

		if(retVal != RSP_OK)
		{
			//theApp.udb.ErrorMessage("[W:tNvrChannelConfig] Fail to update NVR configration data.!!!");
			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_DB_FAILED));
			theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_ON);
			return;
		}
		
		retVal = theApp.udb.dbRecordUpdate("iNvrDevice", 9, strQ,
			"C_Name", COL_VCHAR, m_ViewData.NvrDevice.name, strlen(m_ViewData.NvrDevice.name),
			"C_IPAddr", COL_VCHAR, m_ViewData.NvrDevice.ip, strlen(m_ViewData.NvrDevice.ip),
			"L_Port", COL_LONG, &m_ViewData.NvrDevice.port, sizeof(LONG),
			"C_ConnectID", COL_VCHAR, m_ViewData.NvrDevice.id, strlen(m_ViewData.NvrDevice.id),
			"C_ConnectPwd", COL_VCHAR, m_ViewData.NvrDevice.pwd, strlen(m_ViewData.NvrDevice.pwd),
			"C_URI", COL_VCHAR, m_ViewData.NvrDevice.uri, strlen(m_ViewData.NvrDevice.uri),
			"C_Vendor", COL_VCHAR, m_ViewData.NvrDevice.vendor, strlen(m_ViewData.NvrDevice.vendor),
			"C_Model", COL_VCHAR, m_ViewData.NvrDevice.model, strlen(m_ViewData.NvrDevice.model),
			"C_FirmwareVer", COL_VCHAR, m_ViewData.NvrDevice.fwversion, strlen(m_ViewData.NvrDevice.fwversion));

		if(retVal != RSP_OK)
		{
			theApp.udb.dbExecuteTransact(SQL_ROLLBACK);
			//heApp.udb.ErrorMessage("[W:iNvrDevice] Fail to update NVR configration data.!!!");
			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_DB_FAILED));
			theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_ON);
			return;
		}

		retVal = theApp.udb.dbRecordUpdate("iNvrCodec", 9, strQ,
			"L_ChannelID", COL_LONG, &ChannelID, sizeof(LONG),
			"C_Name", COL_VCHAR, m_ViewData.pkNvrCodec.onvif.strName, sizeof(m_ViewData.pkNvrCodec.onvif.strName),
			"C_Token", COL_VCHAR, m_ViewData.pkNvrCodec.onvif.strToken, sizeof(m_ViewData.pkNvrCodec.onvif.strToken),
			"L_CodecID", COL_LONG, &m_ViewData.pkNvrCodec.onvif.nCodecID, sizeof(LONG),
			"L_ImageX", COL_LONG, &m_ViewData.pkNvrCodec.onvif.nWidth, sizeof(LONG),
			"L_ImageY", COL_LONG, &m_ViewData.pkNvrCodec.onvif.nHeight, sizeof(LONG),
			"L_Quality", COL_LONG, &m_ViewData.pkNvrCodec.onvif.nQuality, sizeof(LONG),
			"L_FPS", COL_LONG, &m_ViewData.pkNvrCodec.onvif.nFramerate, sizeof(LONG),
			"L_BPS", COL_LONG, &m_ViewData.pkNvrCodec.onvif.nBitrate, sizeof(LONG));

		if(retVal != RSP_OK)
		{
			theApp.udb.dbExecuteTransact(SQL_ROLLBACK);
			//theApp.udb.ErrorMessage("[W:iNvrCodec] Fail to update NVR configration data.!!!");
			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_DB_FAILED));
			theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_ON);
			return;
		}		
		
		for(int i = 0; i < m_lstTerminal.GetItemCount(); i ++)
		{
			str = m_lstTerminal.GetItemText(i, 0);
			long TerminalID = atoi(str);
			long d_Flag;

			if(m_lstTerminal.GetCheck(i)) d_Flag = 1;
			else d_Flag = 0;

			str.Format("where L_ID=%d", TerminalID);
			CString strCol; strCol.Format("L_NvrChannel%d", ChannelID);
			retVal = theApp.udb.dbRecordUpdate("tTerminal", 1, str,	strCol, COL_LONG, &d_Flag, sizeof(LONG));	

			if(retVal != RSP_OK)
			{
				theApp.udb.dbExecuteTransact(SQL_ROLLBACK);
				//theApp.udb.ErrorMessage("[W:tTerminal] Fail to insert NVR configration data.!!!");
				AfxMessageBox(theApp.multiLang->GetTextItem(TDS_DB_FAILED));
				theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_ON);
				return;
			}		

		}
			
		theApp.udb.dbExecuteTransact(SQL_COMMIT);
		theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_ON);

		//////////////////////////////////////////////////////////////////////////
		// 카메라 ListCtrl 업데이트	
		CString strChannel;
		m_cbChannel.GetWindowText(strChannel);
		int nItem = m_lstCamera.FindItemWithColumnID(3, 10, strChannel);
		if(nItem >= 0)
		{
			// Update
			m_lstCamera.SetItemText(nItem, 0, m_ViewData.NvrDevice.name);
			m_lstCamera.SetItemText(nItem, 1, m_ViewData.NvrDevice.ip);
			CString str; str.Format("%d", m_ViewData.NvrDevice.port);
			m_lstCamera.SetItemText(nItem, 2, str);
		}
		else
		{
			// Insert
			m_lstCamera.InsertItem(m_lstCamera.GetItemCount(), m_ViewData.NvrDevice.name);
			m_lstCamera.SetItemText(m_lstCamera.GetItemCount()-1, 1, m_ViewData.NvrDevice.ip);
			CString str; str.Format("%d", m_ViewData.NvrDevice.port);
			m_lstCamera.SetItemText(m_lstCamera.GetItemCount()-1, 2, str);
			m_lstCamera.SetItemText(m_lstCamera.GetItemCount()-1, 3, strChannel);
		}

		//////////////////////////////////////////////////////////////////////////
		// 구조체 업데이트
		memcpy(&m_NvrConfig.camera_info[idx], &m_ViewData.NvrConfig.camera_info[idx], sizeof(CAMERAINFO));
		m_NvrConfig.use_full_record[idx] = m_ViewData.NvrConfig.use_full_record[idx];
		m_NvrConfig.pre_record[idx] = m_ViewData.NvrConfig.pre_record[idx];
		m_NvrConfig.post_record[idx] = m_ViewData.NvrConfig.post_record[idx];
		
		memcpy(&m_NvrDevice[idx], &m_ViewData.NvrDevice, sizeof(DEVICEINFO));

		memcpy(&m_NvrCodec[idx], &m_ViewData.pkNvrCodec.onvif, sizeof(OnvifParamProfile));

	//	BroadcastClientModify(JOB_CLASS_NVR, JOB_PROC_MODIFY, ChannelID, 0, 0);	

		m_bChangedFlag = TRUE;
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_DONE_PROCESS));
	}
}

void CCCTVConfigDlg::OnBtnDelete() 
{
	// TODO: Add your control notification handler code here
	if(GetDataFromView() == FALSE) return;

	long ChannelID = m_cbChannel.GetCurSel()+1;
	long idx = ChannelID - 1;
	CString strChannel;
	m_cbChannel.GetWindowText(strChannel);

	CString str; str.Format(theApp.multiLang->GetTextItem(TDS_DELETE_CAMERA), strChannel);
	int ret = AfxMessageBox(str, MB_OKCANCEL);

	if(ret == IDCANCEL) return;

	str.Format("where L_ChannelID=%d", ChannelID);

	//theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_OFF);

	m_ViewData.NvrConfig.camera_info[idx].use = 0;

	theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_OFF);

	BYTE retVal = theApp.udb.dbRecordUpdate("tNvrChannelConfig", 1, str,
			"L_IsActive", COL_LONG, &m_ViewData.NvrConfig.camera_info[idx].use, sizeof(LONG));

	if(retVal == RSP_ERROR)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_DB_FAILED));
		theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_ON);
		return;
	}

	long d_Flag = 0;
	str.Format("L_NvrChannel%d", ChannelID);
	retVal =  theApp.udb.dbRecordUpdate("tTerminal", 1, "",
			str, COL_LONG, &d_Flag, sizeof(LONG));

	if(retVal == RSP_ERROR)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_DB_FAILED));
		theApp.udb.dbExecuteTransact(SQL_ROLLBACK);
		theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_ON);
		return;
	}
	theApp.udb.dbExecuteTransact(SQL_COMMIT);
	theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_ON);

	//////////////////////////////////////////////////////////////////////////
	// 카메라 ListCtrl 업데이트	

	for(;;)
	{
		int nItem = m_lstCamera.FindItemWithColumnID(3, 10, strChannel);
		if(nItem == -1) break;
		m_lstCamera.DeleteItem(nItem);
	}
//	BroadcastClientModify(JOB_CLASS_NVR, JOB_PROC_DELETE, ChannelID, 0, 0);	

	m_bChangedFlag = TRUE;
	
}

void CCCTVConfigDlg::OnBtnApply() 
{
	// TODO: Add your control notification handler code here

	UpdateData(TRUE);
	sc.NvrLivePort = atoi(m_strLivePort);
	sc.NvrSearchPort = atoi(m_strSearchPort);

	if(DBSetServerConfig() == TRUE)
	{

		long ChannelID = 0;
		//BroadcastClientModify(JOB_CLASS_NVR, JOB_PROC_SETTING, ChannelID, 0, 0);
		m_bChangedFlag = TRUE;
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_DONE_PROCESS));
	}
	else
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_DB_FAILED));
	}
}

void CCCTVConfigDlg::OnBtnCancel() 
{
	// TODO: Add your control notification handler code here
	CDialog::OnOK();
}

void CCCTVConfigDlg::SetDataToView(long ChannelID) 
{
	m_lstDevice.DeleteAllItems();
	m_lstCodec.DeleteAllItems();

	long idx = ChannelID - 1;
	
	BYTE ip[16]={0,};
	hostent *hent = gethostbyname(m_NvrConfig.camera_info[idx].ip);
	memcpy(ip, *hent->h_addr_list, hent->h_length);
	m_ctrlIpAddr.SetAddress(ip[0], ip[1], ip[2], ip[3]);

	m_strPort.Format("%d", m_NvrConfig.camera_info[idx].port);
	m_strConnectID.Format("%s", m_NvrConfig.camera_info[idx].id);
	m_strConnectPwd.Format("%s", m_NvrConfig.camera_info[idx].pwd);
	m_strCameraName.Format("%s", m_NvrDevice[idx].name);
	m_strMediaAddr = m_NvrConfig.camera_info[idx].media_addr;
	m_strUri.Format("%s", m_NvrConfig.camera_info[idx].uri);
	m_strMediaUri.Format("%s", m_NvrConfig.camera_info[idx].media_uri);
	
	m_cbChannel.SetCurSel(ChannelID-1);
	m_cbRecType.SetCurSel(m_NvrConfig.use_full_record[idx]);
	m_cbPreRecord.SetCurSel(m_NvrConfig.pre_record[idx]);
	m_cbPostRecord.SetCurSel(m_NvrConfig.post_record[idx]);

	m_lstDevice.InsertItem(0, m_NvrDevice[idx].vendor);
	m_lstDevice.SetItemText(0, 1, m_NvrDevice[idx].model);
	m_lstDevice.SetItemText(0, 2, m_NvrDevice[idx].fwversion);
	m_lstDevice.SetItemText(0, 3, m_NvrDevice[idx].id);
	m_lstDevice.SetItemData(0, (DWORD)&m_NvrDevice[idx]);

	CString str;
	m_lstCodec.InsertItem(0, m_NvrCodec[idx].strName);
	m_lstCodec.SetItemText(0, 1, _T("H.264")); // 현재 H.264만 지원한다.
	str.Format("%d * %d", m_NvrCodec[idx].nWidth, m_NvrCodec[idx].nHeight);
	m_lstCodec.SetItemText(0, 2, str);

	memcpy(&m_ViewData.pkNvrCodec.onvif, &m_NvrCodec[idx], sizeof(OnvifParamProfile));
	sprintf(m_ViewData.pkNvrCodec.media_addr, m_NvrConfig.camera_info[idx].media_addr);
	m_lstCodec.SetItemData(0, (DWORD)&m_ViewData.pkNvrCodec);

	m_lstCodec.SetItemState(0, LVIS_SELECTED | LVIS_FOCUSED, LVIS_SELECTED | LVIS_FOCUSED);
	/////////////////////////////////////////////////////////////////////////////////////////
	// 단말기 체크 정보 
	for(int i = 0; i < m_lstTerminal.GetItemCount(); i++) m_lstTerminal.SetCheck(i, FALSE);
	
	long d_TerminalID=0;
	char d_Name[SIZE_NAME+1]={0,};
	DWORD dwLen;
	str.Format("where L_NvrChannel%d=1", ChannelID);
	BYTE retVal = theApp.udb.dbFetchRead("tTerminal", 2, str,
		"L_ID", COL_LONG, &d_TerminalID, sizeof(LONG), &dwLen,
		"C_Name", COL_VCHAR, d_Name, sizeof(d_Name), &dwLen);

	while(retVal == RSP_OK)
	{
		retVal = theApp.udb.dbFetchGet();
		if(retVal == RSP_OK)
		{
			CString strName;
			char	szTerminalID[10]={0,};
			char	tFormat[30];
			sprintf(tFormat, "%%0%dd", sc.tidCipher);
			sprintf(szTerminalID, tFormat, d_TerminalID);
			strName.Format("%s %s", szTerminalID, d_Name);
			int nItem = m_lstTerminal.FindItemWithColumnID(0, SIZE_NAME+SIZE_STRID, strName);
			if(nItem >= 0)
			{
				m_lstTerminal.SetCheck(nItem, TRUE);
			}
		}
	}
	theApp.udb.dbFetchEnd();

	/////////////////////////////////////////////////////////////////////////////////////////
	// 버튼 활성화
	BOOL bFlag = TRUE;
	if(m_NvrConfig.use_full_record[idx] == 1)
	{
		// 전체
		bFlag = FALSE;
	}
	GetDlgItem(IDC_CB_CH1_PREV)->EnableWindow(bFlag);
	GetDlgItem(IDC_CB_CH1_NEXT)->EnableWindow(bFlag);
	GetDlgItem(IDC_LIST_TERMINAL)->EnableWindow(bFlag);

	UpdateData(FALSE);
}

BOOL CCCTVConfigDlg::GetDataFromView() 
{
	UpdateData(TRUE);

	if(m_lstDevice.GetItemCount() == 0 || m_lstCodec.GetItemCount() == 0) 
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_NOFOUND_CAMERA));
		return FALSE;
	}
	
	long ChannelID = m_cbChannel.GetCurSel()+1;
	long idx = ChannelID-1;
	
	//memset(&m_ViewData, 0, sizeof(m_ViewData));
	m_ViewData.ChannelID = ChannelID;
	
	BYTE ip[16]={0,};
	m_ctrlIpAddr.GetAddress(ip[0], ip[1], ip[2], ip[3]);

	/////////////////////////////////////////////////////////////////////////////////////////
	// 카메라정보 
	DWORD dwNvrDevice = m_lstDevice.GetItemData(0);
	memcpy(&m_ViewData.NvrDevice, (DEVICEINFO*)dwNvrDevice, sizeof(DEVICEINFO));
	
	sprintf(m_ViewData.NvrDevice.name, "%s", m_strCameraName);
	sprintf(m_ViewData.NvrDevice.ip, "%d.%d.%d.%d", ip[0], ip[1], ip[2], ip[3]);
	m_ViewData.NvrDevice.port = atoi(m_strPort);
	sprintf(m_ViewData.NvrDevice.id, "%s", m_strConnectID);
	sprintf(m_ViewData.NvrDevice.pwd, "%s", m_strConnectPwd);

	/////////////////////////////////////////////////////////////////////////////////////////
	// 코덱정보 
	int nItem = m_lstCodec.GetNextItem(-1, LVNI_SELECTED);
	if(nItem >= 0)
	{
		DWORD dwNvrCodec = m_lstCodec.GetItemData(nItem);
		memcpy(&m_ViewData.pkNvrCodec, (PK_NVR_CODEC*)dwNvrCodec, sizeof(PK_NVR_CODEC));
	}

	/////////////////////////////////////////////////////////////////////////////////////////
	// 환경정보 
	m_ViewData.NvrConfig.camera_info[idx].use = 1;
	sprintf(m_ViewData.NvrConfig.camera_info[idx].ip, "%d.%d.%d.%d", ip[0], ip[1], ip[2], ip[3]);
	m_ViewData.NvrConfig.camera_info[idx].port = atoi(m_strPort);
	sprintf(m_ViewData.NvrConfig.camera_info[idx].id, "%s", m_strConnectID);
	sprintf(m_ViewData.NvrConfig.camera_info[idx].pwd, "%s", m_strConnectPwd);

	m_ViewData.NvrConfig.camera_info[idx].width = m_ViewData.pkNvrCodec.onvif.nWidth;
	m_ViewData.NvrConfig.camera_info[idx].height = m_ViewData.pkNvrCodec.onvif.nHeight;
	m_ViewData.NvrConfig.camera_info[idx].fps = m_ViewData.pkNvrCodec.onvif.nFramerate;
	m_ViewData.NvrConfig.camera_info[idx].bps = m_ViewData.pkNvrCodec.onvif.nBitrate;
	//sprintf(m_ViewData.NvrConfig.camera_info[idx].media_addr, "%s", m_ViewData.pkNvrCodec.media_addr);
	sprintf(m_ViewData.NvrConfig.camera_info[idx].media_addr, "%s", m_strMediaAddr);
	
	sprintf(m_ViewData.NvrConfig.camera_info[idx].uri, "%s", m_strUri);
	sprintf(m_ViewData.NvrConfig.camera_info[idx].media_uri, "%s", m_strMediaUri);

	m_ViewData.NvrConfig.pre_record[idx] = m_cbPreRecord.GetCurSel()+1;
	m_ViewData.NvrConfig.post_record[idx] = m_cbPostRecord.GetCurSel()+1;
	m_ViewData.NvrConfig.use_full_record[idx] = m_cbRecType.GetCurSel();
	m_ViewData.NvrConfig.live_port = atoi(m_strLivePort);
	m_ViewData.NvrConfig.search_port = atoi(m_strSearchPort);	

	return TRUE;
}

void CCCTVConfigDlg::OnClickListCamera(NMHDR* pNMHDR, LRESULT* pResult) 
{
	// TODO: Add your control notification handler code here
	
	NM_LISTVIEW* pNMListView = (NM_LISTVIEW*)pNMHDR;

	int nRow = pNMListView->iItem;
	int nCol = pNMListView->iSubItem;

	if(nRow < 0)
	{
		return ;
	}

	CString str;
	str = m_lstCamera.GetItemText(nRow, 3);
	int ChannelID = atoi(str);
	int idx = ChannelID - 1;
	
	SetDataToView(ChannelID);

	m_DetectMode = 1; // 수동
	*pResult = 0;
}

void CCCTVConfigDlg::OnClickListDetect(NMHDR* pNMHDR, LRESULT* pResult) 
{
	// TODO: Add your control notification handler code here
	m_DetectMode = 1; // 수동

	NM_LISTVIEW* pNMListView = (NM_LISTVIEW*)pNMHDR;

	int nRow = pNMListView->iItem;
	int nCol = pNMListView->iSubItem;

	if(nRow < 0)
	{
		return ;
	}

	CString strName, strIP, strPort;
	strName = m_lstDetect.GetItemText(nRow, 0);
	strIP = m_lstDetect.GetItemText(nRow, 1);
	strPort = m_lstDetect.GetItemText(nRow, 2);
	int nPort;
	if(strPort.GetLength() > 0) nPort = atoi(strPort);
	else nPort = 0;

	CCCTVLogonDlg dlg;
	dlg.m_strConnectPort = strPort;
	dlg.m_strConnectIP = strIP;
	if(dlg.DoModal() == IDCANCEL) return;

	SetInputData(strName.GetBuffer(0), strIP.GetBuffer(0), nPort, m_strDetectID, m_strDetectPwd);

	PACKET_HEADER	ph;	memset(&ph, 0x00, LEN_HEADER);
	ph.Start = START_MARK;
	ph.Command = CMD_REQUEST_DEVICE_DISCOVERY;
	ph.ClientID = sc.cid;
	ph.TerminalID = 0;
	ph.Param3[0] = m_DetectMode; // Get device info
	memcpy(ph.ErrorCode, "0000", 4); // Server Response TimeOut

	ph.ExtraDataLen = sizeof(CAMERAINFO);
	ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
	ph.ExtraCheckSum = GetExtraCheckSum((BYTE*)&m_NewCamera, ph.ExtraDataLen);
	theApp.pSocket->SendPacket(ph, (BYTE*)&m_NewCamera);
	theApp.pSocket->SendPacket(ph);
	
	SetTimer(TIMER_PROFILE, DISCOVERY_TIMEOUT, NULL);	
	*pResult = 0;
}



BOOL CCCTVConfigDlg::DestroyWindow() 
{
	// TODO: Add your specialized code here and/or call the base class
	
	//BroadcastClientModify(JOB_CLASS_NVR, JOB_PROC_MODIFY, 0, 0, 0);	
	long ChannelID = 0;
	if(m_bChangedFlag == TRUE)
		BroadcastClientModify(JOB_CLASS_NVR, JOB_PROC_MODIFY, ChannelID, 0, 0);

	theApp.pSocket->UnRegisterWnd(this->m_hWnd);
	return CDialog::DestroyWindow();
}

void CCCTVConfigDlg::SetInputData(LPCTSTR pName, LPCTSTR pIpAddr, int Port, LPCTSTR pID, LPCTSTR pPW)
{
	memset(&m_NewCamera, 0, sizeof(DEVICEINFO));
	
	memcpy(m_NewCamera.name, pName, strlen(pName));
	memcpy(m_NewCamera.ip, pIpAddr, strlen(pIpAddr));
	memcpy(m_NewCamera.id, pID, strlen(pID));
	memcpy(m_NewCamera.pwd, pPW, strlen(pPW));
	sprintf(m_NewCamera.uri, "%s", "/onvif/device_service");
	m_NewCamera.port = Port;
}

HBRUSH CCCTVConfigDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

void CCCTVConfigDlg::OnSelchangeCbRectype() 
{
	// TODO: Add your control notification handler code here

	BOOL bFlag = TRUE;
	if(m_cbRecType.GetCurSel() == 1)
	{
		// 이벤트
		bFlag = FALSE;
		for(int i = 0; i < m_lstTerminal.GetItemCount(); i++)
		{
			m_lstTerminal.SetCheck(i, FALSE);
		}
	}
	GetDlgItem(IDC_CB_CH1_PREV)->EnableWindow(bFlag);
	GetDlgItem(IDC_CB_CH1_NEXT)->EnableWindow(bFlag);
	GetDlgItem(IDC_LIST_TERMINAL)->EnableWindow(bFlag);
}

void CCCTVConfigDlg::OnTimer(UINT nIDEvent) 
{
	// TODO: Add your message handler code here and/or call default
	PACKET_HEADER	ph;
	memset(&ph, 0x00, BLOCKHEADSIZE);

	KillTimer(nIDEvent);

	if(nIDEvent == TIMER_PROFILE)
	{
		// 수동 검색
		ph.Param3[0] = 1;
	}
		
	ph.Start = START_MARK;
	ph.Command = CMD_REQUEST_DEVICE_DISCOVERY;
	ph.ClientID = 0;
	ph.TerminalID = 0;
	ConvertErrorCode(ERR_RESPONSE_TIMEOUT, ph.ErrorCode); // Server Response TimeOut
	ph.ExtraDataLen = 0;
	OnSocketReceive((BYTE*)&ph, BLOCKHEADSIZE);

	CDialog::OnTimer(nIDEvent);
}


void CCCTVConfigDlg::OnClickListCodec(NMHDR* pNMHDR, LRESULT* pResult) 
{
	// TODO: Add your control notification handler code here
	NM_LISTVIEW* pNMListView = (NM_LISTVIEW*)pNMHDR;

	int nRow = pNMListView->iItem;
	int nCol = pNMListView->iSubItem;

	if(nRow < 0)
	{
		return ;
	}	
	DWORD dwNvrCodec = m_lstCodec.GetItemData(nRow);
	PK_NVR_CODEC* pNvrCodec = (PK_NVR_CODEC*)dwNvrCodec;
	m_strMediaAddr = pNvrCodec->media_addr;

	UpdateData(FALSE);
	*pResult = 0;
}

void CCCTVConfigDlg::GetCameraProfile(LPCTSTR pName,LPCTSTR pIPAddr, int Port, LPCTSTR pConnectID, LPCTSTR pConnectPwd)
{
	SetInputData(pName, pIPAddr, Port, pConnectID, pConnectPwd);

	m_DetectMode = 1;
	PACKET_HEADER	ph;	memset(&ph, 0x00, LEN_HEADER);
	ph.Start = START_MARK;
	ph.Command = CMD_REQUEST_DEVICE_DISCOVERY;
	ph.ClientID = sc.cid;
	ph.TerminalID = 0;
	ph.Param3[0] = m_DetectMode; // Get device info
	memcpy(ph.ErrorCode, "0000", 4); // Server Response TimeOut

	ph.ExtraDataLen = sizeof(CAMERAINFO);
	ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
	ph.ExtraCheckSum = GetExtraCheckSum((BYTE*)&m_NewCamera, ph.ExtraDataLen);
	theApp.pSocket->SendPacket(ph, (BYTE*)&m_NewCamera);
	theApp.pSocket->SendPacket(ph);
	
	SetTimer(TIMER_PROFILE, PROFILE_TIMEOUT, NULL);
}

#endif	//_NVR
