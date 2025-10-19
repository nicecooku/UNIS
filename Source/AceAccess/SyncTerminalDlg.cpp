// SyncTerminalDlg.cpp : implementation file
//
// 주의사항 : 통신중에 프로세서를 잡으면 다음부터 Receive 안됨(특히 MessageBox 사용하면 안됨)

#include "stdafx.h"
#include "aceaccess.h"
#include "../../Inc/UCBioAPI_Export.h"
#include "../Common/UCSocketClient/UCSocketClient.h"
#include "../Common/UCMultiLang/UCMultiLang.h"
#include "PreDef.h"
#include "SyncTerminalDlg.h"
#include "ViewEmploye.h"
#include "ViewTerminal.h"
#include "ViewMonitor.h"
#include "Util.h"


#include "ping.h"
#define TIMER_SYNCH		234	// 수정하지 마세요.(by kks)
#define TIMER_ERRFPID	235	// Finger ID 에러시 메시지 출력하기 위해 사용
#define TIMER_LOG		420	// 10초 이내에 로그 수신없으면 재전송
#define SYNCH_TIMEOUT	30000 // 30초 타임아웃
#define LOG_TIMEOUT		10000 // 로그 10초 타임아웃

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

BYTE ExtraData[EXTRA_DATASIZE];
BYTE FaceData[EXTRA_DATASIZE*2];

FILE* fp;
extern System_Config	sc;
extern void message_logging(char *date, char *time, long gid, long uid, char *name, char *idno, short grpid, char *user, char *mode, char *type, char *result);
/////////////////////////////////////////////////////////////////////////////
// CSyncTerminalDlg dialog

UINT PingTestThreadProc2(LPVOID lpParam)
{
	CSyncTerminalDlg *pDlg = (CSyncTerminalDlg *)lpParam;
	if(pDlg != NULL)
	{
		if(pDlg->m_nPingTestTid > 0)
		{
			CString strIP, strTid;
			char tFormat[20];
			sprintf(tFormat, "%%0%dd", sc.tidCipher);
			strTid.Format(tFormat, pDlg->m_nPingTestTid);						
			int nIdx = ((CViewMonitor *)theApp.pChildView[VIEW_MONITOR])->m_lcterminal.FindItemWithColumnID(TSL_TERMINAL, strTid);
			if(nIdx >= 0)
			{
				strIP = ((CViewMonitor *)theApp.pChildView[VIEW_MONITOR])->m_lcterminal.GetItemText(nIdx, TSL_IP);
				CPing ping;
				ping.Ping(1, strIP, pDlg->m_hWnd, pDlg->m_nPingTestTid);			
			}
		}
	}		
	return 0L;
}

CSyncTerminalDlg::CSyncTerminalDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CSyncTerminalDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CSyncTerminalDlg)
	m_period1 = COleDateTime::GetCurrentTime();
	m_period2 = COleDateTime::GetCurrentTime();
	//}}AFX_DATA_INIT
	m_strTitle = "";
	m_TerminalCheckedIndex = -1;
	m_UserCheckedIndex = -1;
	m_ProcessCount = 0;
	m_ProcessingCount = 0;
	m_SkipCount = 0;
	m_FileSize = 0;
	m_CardType = 0;
	m_ReadType = 0;
	m_pCardData = NULL;
	m_CardDataLen = 0;
	m_pTimezone = NULL;
	m_pHoliday = NULL;
	m_pAccessTime = NULL;
	m_pAccessGroup = NULL;
	m_ResizePacket = 0;
	memset(&m_PeopleCount, 0, sizeof(PK_PEOPLE_COUNT_PARAMETER));
	m_pSynchData = NULL;

	fOccurErrorForFingerID = false;
	fDisplayErrorForFingerID = false;
}

CSyncTerminalDlg::~CSyncTerminalDlg()
{
	if(fp) fclose(fp);
}

void CSyncTerminalDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CSyncTerminalDlg)
	DDX_Control(pDX, IDC_CHK_PERIOD, m_chkPeriod);
	DDX_Control(pDX, IDC_CHK_LOGTYPE, m_chkLogType);
	DDX_Control(pDX, IDC_LIST_TERMINAL, m_lstTerminal);
	DDX_DateTimeCtrl(pDX, IDC_DT_PERIOD1, m_period1);
	DDX_DateTimeCtrl(pDX, IDC_DT_PERIOD2, m_period2);
	//}}AFX_DATA_MAP
}

BEGIN_MESSAGE_MAP(CSyncTerminalDlg, CDialog)
	//{{AFX_MSG_MAP(CSyncTerminalDlg)
	ON_MESSAGE(UM_SOCKET_RECEIVE, OnSocketReceive)
	ON_BN_CLICKED(IDC_BT_SEND, OnBtSend)
	ON_WM_TIMER()
	ON_WM_CTLCOLOR()
	ON_BN_CLICKED(IDC_BT_FIND, OnBtFind)
	ON_EN_SETFOCUS(IDC_EDIT_FIND, OnSetfocusEditFind)
	ON_BN_CLICKED(IDC_CHK_LOGTYPE, OnChkLogtype)
	ON_BN_CLICKED(IDC_CHK_PERIOD, OnChkPeriod)
	ON_BN_CLICKED(IDC_BT_RETRY, OnBtRetry)
	//}}AFX_MSG_MAP
	ON_MESSAGE(1025, OnPingResult_SDS)

END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CSyncTerminalDlg message handlers
BOOL CSyncTerminalDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	if(m_strTitle != "") SetWindowText(m_strTitle);

	RefreshControls();
	SetColorButton();
	
	// TODO: Add extra initialization here

	m_lstTerminal.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT | LVS_EX_CHECKBOXES | LVS_EX_SUBITEMIMAGES);
	m_lstTerminal.InsertColumn(IDX_CHECK, theApp.multiLang->GetTextItem(TDS_MARK_ALLCANCEL), LVCFMT_LEFT, 25); // Check Column
	m_lstTerminal.InsertColumn(IDX_ID, theApp.multiLang->GetTextItem(TDS_ID), LVCFMT_LEFT, 80);
//	m_lstTerminal.InsertColumn(IDX_PING, _T(""), LVCFMT_LEFT, 60);
	m_lstTerminal.InsertColumn(IDX_NAME, theApp.multiLang->GetTextItem(TDS_NAME), LVCFMT_LEFT, 150);
	
	if(m_SendType == CMD_SEND_FW) 
	{
		m_lstTerminal.InsertColumn(IDX_STATUS, theApp.multiLang->GetTextItem(TDS_STATUS), LVCFMT_LEFT, 100);
		m_lstTerminal.InsertColumn(IDX_VERSION, theApp.multiLang->GetTextItem(TDS_VERSION), LVCFMT_LEFT, 250);
	}
	else
	{
		m_lstTerminal.InsertColumn(IDX_STATUS, theApp.multiLang->GetTextItem(TDS_STATUS), LVCFMT_LEFT, 200);
	}

	if ( m_ImageList.Create(16, 16, ILC_COLOR8 | ILC_MASK, 0, 5) 
		&& m_ImageList.Add(AfxGetApp()->LoadIcon(IDI_PING_NONE)) != -1
		&& m_ImageList.Add(AfxGetApp()->LoadIcon(IDI_PING_1)) != -1
		&& m_ImageList.Add(AfxGetApp()->LoadIcon(IDI_PING_2)) != -1
		&& m_ImageList.Add(AfxGetApp()->LoadIcon(IDI_PING_3)) != -1
		&& m_ImageList.Add(AfxGetApp()->LoadIcon(IDI_PING_4)) != -1)
	{
		//m_ImageList.Add(AfxGetApp()->LoadIcon(IDI_ICON_DISCONNECT));
		m_lstTerminal.SetImageList(&m_ImageList, LVSIL_SMALL);
	}
	m_strFind = theApp.multiLang->GetTextItem(TDS_INPUT_ID_OR_NAME);
	GetDlgItem(IDC_EDIT_FIND)->SetWindowText(m_strFind);

	GetDlgItem(IDC_BT_FIND)->SetWindowText(theApp.multiLang->GetTextItem(TDC_FIND));
	GetDlgItem(IDC_BT_RETRY)->SetWindowText(theApp.multiLang->GetTextItem(TDS_RETRY));
	
	
/*
	CListCtrlView* pListView = &((CViewTerminal*)theApp.pChildView[VIEW_TERMINAL])->m_lclist;
	for(int i = 0; i < pListView->GetItemCount(); i ++)
	{
		char szTerminalID[SIZE_TERMINALIDSTR+1]={0};
		sprintf(szTerminalID, "%s", Val2Str(atoi(pListView->GetItemText(i, 1)), sc.tidCipher));
		m_lstTerminal.InsertItem(i, "");
		m_lstTerminal.SetItemText(i, 1, szTerminalID);
		m_lstTerminal.SetItemText(i, 2, pListView->GetItemText(i, 2));
	}
*/
	// 모니터링 단말기 정보 읽어서 표시함
	CString str, strID, strName;
	int pos;
	int nCount = ((CViewMonitor*)theApp.pChildView[VIEW_MONITOR])->m_lcterminal.GetItemCount();

	for(int idx = 0; idx < nCount; idx++)
	{
		str = ((CViewMonitor*)theApp.pChildView[VIEW_MONITOR])->m_lcterminal.GetItemText(idx, 2);

		pos = str.Find(' ');
		if(pos == 0)
		{
			strID = str;
			strName = str;
		}
		else
		{
			strID = str.Left(pos);
			strName = str.Mid(pos+1);
		}

		m_lstTerminal.InsertItem(idx, "", -1);	//첫번째 컬럼에 이미지 삽입 안함.
		m_lstTerminal.SetItemText(idx, IDX_ID, strID);
		m_lstTerminal.SetItemText(idx, IDX_NAME, strName);

		str = ((CViewMonitor*)theApp.pChildView[VIEW_MONITOR])->m_lcterminal.GetItemText(idx, 3);

		if(str != theApp.multiLang->GetTextItem(TDS_DISCONNECT)) 
		{
			m_lstTerminal.SetCheck(idx);
		}

		str = ((CViewTerminal*)theApp.pChildView[VIEW_TERMINAL])->m_lclist.GetItemText(idx, TNL_VERSION);
		m_lstTerminal.SetItemText(idx, IDX_VERSION, str);
	}
	m_lstTerminal.SortTextItems(1, TRUE);

	theApp.pSocket->RegisterWnd(m_hWnd);

	GetDlgItem(IDC_CHK_IMAGE)->SetWindowText(theApp.multiLang->GetTextItem(TDC_ATTACH_PICTURE));
	GetDlgItem(IDC_CHK_IMAGE)->ShowWindow(SW_HIDE);

	switch(m_SendType)
	{
		case CMD_SEND_USER3:
		{
			if(m_strTitle == "") m_strTitle = theApp.multiLang->GetTextItem(TDS_TITLE_USERDOWNLOAD);
			SetWindowText(m_strTitle);

			for(int i = 0; i < m_pListView->GetItemCount(); i ++)
			{
				if(m_pListView->GetCheck(i))
					m_ProcessCount ++;
			}
			break;
		}
		case CMD_SEND_FW:
			SetWindowText(theApp.multiLang->GetTextItem(TDS_TITLE_FWDOWNLOAD));
			
			fp = fopen(m_szFilePath, "rb");
			if(fp)
			{
				fseek(fp, 0, SEEK_END);
				m_FileSize = ftell(fp);
				if(m_FileSize > 1024*1024)
					// 파일 크기가 1MB 보다 크면 Packet Size를 4K로 조절한다.
					m_ResizePacket = 4;
				else
					m_ResizePacket = 1;
				if(fp) fclose(fp);
				fp = NULL;
				if(m_FileSize % (PACKET_DATASIZE*m_ResizePacket) == 0)
					m_ProcessCount = (m_FileSize / (PACKET_DATASIZE*m_ResizePacket));
				else 
					m_ProcessCount = (m_FileSize / (PACKET_DATASIZE*m_ResizePacket)) + 1;
			}
			break;
		case CMD_USER_FILE_DOWNLOAD:
			if(m_fp)
			{
				fseek(m_fp, 0, SEEK_END);
				m_FileSize = ftell(m_fp);
				m_ResizePacket = 1; // 한 Block = 1024;
				if(m_FileSize % (PACKET_DATASIZE*m_ResizePacket) == 0)
					m_ProcessCount = (m_FileSize / (PACKET_DATASIZE*m_ResizePacket));
				else 
					m_ProcessCount = (m_FileSize / (PACKET_DATASIZE*m_ResizePacket)) + 1;
			}
			break;
		case CMD_SEND_CARDLAYOUT:
			SetWindowText(theApp.multiLang->GetTextItem(TDS_TITLE_CARDLAYOUTSEND));
			break;
		case CMD_SEND_ACCESSINFO:
			SetWindowText(theApp.multiLang->GetTextItem(TDS_TITLE_ACCESSINFOSEND));
			break;
		case CMD_NOTIFY_ACCESSLOG2:
			m_chkLogType.ShowWindow(SW_SHOW);
			GetDlgItem(IDC_CHK_PERIOD)->ShowWindow(SW_SHOW);
			GetDlgItem(IDC_DT_PERIOD1)->ShowWindow(SW_SHOW);
			GetDlgItem(IDC_ST_FROMTO)->ShowWindow(SW_SHOW);
			GetDlgItem(IDC_DT_PERIOD2)->ShowWindow(SW_SHOW);

			m_chkLogType.SetWindowText(theApp.multiLang->GetTextItem(TDS_UPLOAD_ALLLOG));
			SetWindowText(theApp.multiLang->GetTextItem(TDS_TITLE_ACCESSLOGUPLOAD));
			((CButton*)GetDlgItem(IDC_BT_SEND))->SetWindowText(theApp.multiLang->GetTextItem(TDS_RECEIVE));

			GetDlgItem(IDC_CHK_IMAGE)->ShowWindow(SW_SHOW);
			break;
		case CMD_NOTIFY_AUDITLOG:
			m_chkLogType.ShowWindow(SW_SHOW);
			m_chkLogType.SetWindowText(theApp.multiLang->GetTextItem(TDS_UPLOAD_ALLLOG));
			SetWindowText(theApp.multiLang->GetTextItem(TDS_TITLE_AUDITLOGUPLOAD));
			((CButton*)GetDlgItem(IDC_BT_SEND))->SetWindowText(theApp.multiLang->GetTextItem(TDS_RECEIVE));
			break;
		case CMD_SEND_CONFIG_EX:
		case CMD_SEND_SIREN:
		case CMD_SEND_MEALCONFIG:
			SetWindowText(theApp.multiLang->GetTextItem(TDS_SETUP_TERMINAL));
			break;
		case CMD_SEND_ACCESS_SCHEDULE:
			SetWindowText(theApp.multiLang->GetTextItem(TDS_GROUP_SHIFT_SETTINS));
			break;
		case CMD_WORKING_TIME: 
			SetWindowText(theApp.multiLang->GetTextItem(TDS_SEND_WORKING_TIME));
			break;
		case CMD_SET_EMERGENCY:
			SetWindowText(theApp.multiLang->GetTextItem(TDS_EMERGENCY_REALSE));
			break;
		case CMD_VOIP_CONFIGURATION:
			SetWindowText(theApp.multiLang->GetTextItem(TDS_ORGANIZATION_SETTING));
			break;
	}

	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CSyncTerminalDlg::RefreshControls()	//by_sohn_20080714
{
	GetDlgItem(IDC_FR_TERMINAL)->SetWindowText(theApp.multiLang->GetTextItem(TDS_SELECT_TERMINAL));
	GetDlgItem(IDC_CHK_LOGTYPE)->SetWindowText(theApp.multiLang->GetTextItem(TDC_CHK_LOGTYPE));
	GetDlgItem(IDC_BT_SEND)->SetWindowText(theApp.multiLang->GetTextItem(TDS_SEND));
	GetDlgItem(IDOK)->SetWindowText(theApp.multiLang->GetTextItem(TDM_CLOSE));
	GetDlgItem(IDC_CHK_PERIOD)->SetWindowText(theApp.multiLang->GetTextItem(TDC_PERIOD));
}

BOOL CSyncTerminalDlg::DestroyWindow() 
{
	// TODO: Add your specialized code here and/or call the base class
	theApp.pSocket->UnRegisterWnd(m_hWnd);	

	if(m_pCardData) free(m_pCardData);
	if(m_pTimezone) free(m_pTimezone);
	if(m_pHoliday) free(m_pHoliday);
	if(m_pAccessTime) free(m_pAccessTime);
	if(m_pAccessGroup) free(m_pAccessGroup);

	return CDialog::DestroyWindow();
}

LRESULT CSyncTerminalDlg::OnSocketReceive(BYTE* rcvBuf, long rcvLen)
{
	PACKET_HEADER ph;
//	BYTE*	pLogData;
	char	szStatus[100]={0,};
	BYTE	blockData[EXTRA_DATASIZE];
	int		offset=0;
	int		blockLen=0;
	CString strStatus;
	
	if (rcvLen >= LEN_HEADER)
		memcpy(&ph, (BYTE*)rcvBuf, LEN_HEADER);

	if(ph.Command == CMD_SEND_USER3 ||
	   ph.Command == CMD_SEND_USER3_FACE)
	{
		// 사용자 다운로드
		KillTimer(TIMER_SYNCH);
		if(ph.ErrorCode[0] == '0') // 작업 성공
		{
			switch(ph.Param3[0]) 
			{
			case 0x01: // 추가
				// Success
				if(ph.Command == CMD_SEND_USER3 && ph.Param3[5] != 0) break; // CMD_SEND_USER3_FACE 데이터 계속 있음
				if(ph.Command == CMD_SEND_USER3_FACE && ph.Param2 != 0) break; // CMD_SEND_USER3_FACE 데이터 계속 있음

				m_ProcessingCount++;
				sprintf(szStatus, "%d/%d (%s:%d)", m_ProcessingCount, m_ProcessCount, theApp.multiLang->GetTextItem(TDS_DELETE), m_SkipCount);
				m_lstTerminal.SetItemText(m_TerminalCheckedIndex, IDX_STATUS, szStatus);
				SendUserData();
				break;
			case 0x02: // 삭제
				m_ProcessingCount++;
				m_SkipCount++;
				sprintf(szStatus, "%d/%d (%s:%d)", m_ProcessingCount, m_ProcessCount, theApp.multiLang->GetTextItem(TDS_DELETE), m_SkipCount);
				m_lstTerminal.SetItemText(m_TerminalCheckedIndex, IDX_STATUS, szStatus);
				SendUserData();
				break;
			}

		}
		else // 작업 실패
		{
			switch(ph.Param3[0]) 
			{
			case 0x01: // 사용자 추가
				// Error
				m_ProcessingCount++;
				sprintf(szStatus, "%d/%d (%s:%d, Error:%s)", m_ProcessingCount, m_ProcessCount, theApp.multiLang->GetTextItem(TDS_DELETE), m_SkipCount, ph.ErrorCode);
				m_lstTerminal.SetItemText(m_TerminalCheckedIndex, IDX_STATUS, szStatus);
				break;
			case 0x02: // 사용자 삭제
				m_ProcessingCount++;
				m_SkipCount++;
				sprintf(szStatus, "%d/%d (%s:%d, Error:%s)", m_ProcessingCount, m_ProcessCount, theApp.multiLang->GetTextItem(TDS_DELETE), m_SkipCount, ph.ErrorCode);
				m_lstTerminal.SetItemText(m_TerminalCheckedIndex, IDX_STATUS, szStatus);
				SendUserData();
				break;
			default:
				sprintf(szStatus, "%s(Error:%s)", theApp.multiLang->GetTextItem(TDS_FAIL), ph.ErrorCode);
				m_lstTerminal.SetItemText(m_TerminalCheckedIndex, IDX_STATUS, szStatus);
				
				// 다음 단말기 진행 by cider 
				m_TerminalCheckedIndex = m_lstTerminal.GetNextCheckedItem(m_TerminalCheckedIndex+1); // From First
				if(m_TerminalCheckedIndex == -1)
				{
					EndProcessUserDownload();  // 비정상이면서 종료
					return 0L;
				}
				m_UserCheckedIndex = -1;
				m_ProcessingCount = 0;
				m_SkipCount = 0;
				m_lstTerminal.SetItemText(m_TerminalCheckedIndex, IDX_STATUS, theApp.multiLang->GetTextItem(TDS_PROCESSING));
				m_lstTerminal.SetItemState(m_TerminalCheckedIndex, LVIS_SELECTED, LVIS_SELECTED);
				m_lstTerminal.EnsureVisible(m_TerminalCheckedIndex, FALSE);

				SendUserData();
				break;
			}
		}
	}
	else if(ph.Command == CMD_SEND_FW)
	{
		// 펌웨어 다운로드
		KillTimer(TIMER_SYNCH);
		if(ph.ErrorCode[0] == '0')
		{
			if(fp == NULL) fp = fopen(m_szFilePath, "rb");
			
			if(ph.Param3[0] == 0x01) // Start
			{
				m_ProcessingCount = 0;
				m_SkipCount = 0;
				offset = m_ProcessingCount * (PACKET_DATASIZE*m_ResizePacket);
				blockLen = m_FileSize - offset;
				if(blockLen > (PACKET_DATASIZE*m_ResizePacket)) blockLen = PACKET_DATASIZE*m_ResizePacket;
				fseek(fp, offset, SEEK_SET);
				if(!fread(blockData, 1, blockLen, fp))
				{
					if(fp) fclose(fp);
					fp = NULL;
					m_lstTerminal.SetItemText(m_TerminalCheckedIndex, IDX_STATUS, theApp.multiLang->GetTextItem(TDS_FAIL));
					return 0L;
				}
				CString	strStatus;
				strStatus.Format("%d/%d", m_ProcessingCount, m_ProcessCount);
				m_lstTerminal.SetItemText(m_TerminalCheckedIndex, IDX_STATUS, strStatus);
				ph.ClientID = m_ClientID;
				//ph.TerminalID = m_gateId;
				ph.Param1 = m_ProcessCount;
				ph.Param2 = m_ProcessingCount;
				ph.Param3[0] = 0x02; // Data
				ph.ExtraDataLen = blockLen;
				ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
				ph.ExtraCheckSum = 0;
				ph.ExtraCheckSum += GetExtraCheckSum((BYTE*)blockData, blockLen);
				theApp.pSocket->SendPacket(ph, blockData);

				SetTimer(TIMER_SYNCH, SYNCH_TIMEOUT, NULL);
			}
			else if(ph.Param3[0] == 0x02) // Data
			{
				if(ph.Param2 == 0) // End
				{
					m_lstTerminal.SetItemText(m_TerminalCheckedIndex, IDX_STATUS, theApp.multiLang->GetTextItem(TDS_SUCCESS));
					SendFirmwareData();
				}
				else // Continue
				{
					m_ProcessingCount = ph.Param2;
					offset = m_ProcessingCount * (PACKET_DATASIZE*m_ResizePacket);
					blockLen = m_FileSize - offset;
					if(blockLen > (PACKET_DATASIZE*m_ResizePacket)) blockLen = PACKET_DATASIZE*m_ResizePacket;
					fseek(fp, offset, SEEK_SET);
					if(!fread(blockData, 1, blockLen, fp))
					{
						if(fp) fclose(fp);
						fp = NULL;
						m_lstTerminal.SetItemText(m_TerminalCheckedIndex, IDX_STATUS, theApp.multiLang->GetTextItem(TDS_FAIL));
						return 0L;
					}
					CString	strStatus;
					strStatus.Format("%d/%d", m_ProcessingCount, m_ProcessCount);
					m_lstTerminal.SetItemText(m_TerminalCheckedIndex, IDX_STATUS, strStatus);
					ph.ClientID = m_ClientID;
					ph.TerminalID = m_TerminalID;
					ph.Param1 = m_ProcessCount;
					ph.Param2 = m_ProcessingCount;
					ph.Param3[0] = 0x02; // Data
					ph.ExtraDataLen = blockLen;
					ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
					ph.ExtraCheckSum = 0;
					ph.ExtraCheckSum += GetExtraCheckSum((BYTE*)blockData, blockLen);
					theApp.pSocket->SendPacket(ph, blockData);

					SetTimer(TIMER_SYNCH, SYNCH_TIMEOUT, NULL);
				}
			}
			
			if(fp) fclose(fp);
			fp = NULL;
		}
		else
		{
			if(IsErrorCode(ph.ErrorCode, ERR_VERSION_ERROR))
				m_lstTerminal.SetItemText(m_TerminalCheckedIndex, IDX_STATUS, "Version Error");
			else
			{
				sprintf(szStatus, "%s(Error:%.4s)", theApp.multiLang->GetTextItem(TDS_FAIL), ph.ErrorCode);
				m_lstTerminal.SetItemText(m_TerminalCheckedIndex, IDX_STATUS, szStatus);
			}

			m_TerminalCheckedIndex = m_lstTerminal.GetNextCheckedItem(m_TerminalCheckedIndex+1);
			if(m_TerminalCheckedIndex < 0) // None Checked ==> End
			{
				return 0L;
			}
			m_lstTerminal.SetItemText(m_TerminalCheckedIndex, IDX_STATUS, theApp.multiLang->GetTextItem(TDS_PROCESSING));
			m_lstTerminal.SetItemState(m_TerminalCheckedIndex, LVIS_SELECTED, LVIS_SELECTED);
			m_lstTerminal.EnsureVisible(m_TerminalCheckedIndex, FALSE);
			m_TerminalID = atoi(m_lstTerminal.GetItemText(m_TerminalCheckedIndex, IDX_ID));
			PACKET_HEADER	ph;
			memset(&ph, 0x00, LEN_HEADER);
			ph.Start = START_MARK;
			ph.Command = CMD_SEND_FW;
			ph.ClientID = m_ClientID;
			ph.TerminalID = m_TerminalID;
			ph.Param1 = m_ProcessCount;
			ph.Param2 = m_FileSize;
			ph.Param3[0] = 0x01; // Start
			ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
			ph.ExtraCheckSum = 0;
			theApp.pSocket->SendPacket(ph);
			SetTimer(TIMER_SYNCH, SYNCH_TIMEOUT, NULL);
		}
	}
	else if(ph.Command == CMD_USER_FILE_DOWNLOAD) // 사용자 파일 다운로드
	{
		KillTimer(TIMER_SYNCH);
		if(ph.ErrorCode[0] == '0')
		{
			if(ph.Param3[0] == 0x01) // Start
			{
				m_ProcessingCount = 0;
				m_SkipCount = 0;
				offset = m_ProcessingCount * (PACKET_DATASIZE*m_ResizePacket);
				blockLen = m_FileSize - offset;
				if(blockLen > (PACKET_DATASIZE*m_ResizePacket)) blockLen = PACKET_DATASIZE*m_ResizePacket;
				fseek(m_fp, offset, SEEK_SET);
				if(!fread(blockData, 1, blockLen, m_fp))
				{
					sprintf(szStatus, "%s(Error:%04d)", theApp.multiLang->GetTextItem(TDS_FAIL), ERR_FILE_ERROR);
					m_lstTerminal.SetItemText(m_TerminalCheckedIndex, IDX_STATUS, szStatus);
					return 0L;
				}
				CString	strStatus;
				strStatus.Format("%d/%d", m_ProcessingCount, m_ProcessCount);
				m_lstTerminal.SetItemText(m_TerminalCheckedIndex, IDX_STATUS, strStatus);
				ph.ClientID = m_ClientID;
				//ph.TerminalID = m_gateId;
				ph.Param1 = m_ProcessCount;
				ph.Param2 = m_ProcessingCount;
				ph.Param3[0] = 0x02; // Data
				ph.ExtraDataLen = blockLen;
				ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
				ph.ExtraCheckSum = 0;
				ph.ExtraCheckSum += GetExtraCheckSum((BYTE*)blockData, blockLen);

				theApp.pSocket->SendPacket(ph, blockData);
				SetTimer(TIMER_SYNCH, SYNCH_TIMEOUT, NULL);
			}
			else if(ph.Param3[0] == 0x02) // Data
			{
				if(ph.Param2 == 0) // End
				{
					m_lstTerminal.SetItemText(m_TerminalCheckedIndex, IDX_STATUS, theApp.multiLang->GetTextItem(TDS_SUCCESS));
					SendUserFileData();
				}
				else // Continue
				{
					m_ProcessingCount = ph.Param2;
					offset = m_ProcessingCount * (PACKET_DATASIZE*m_ResizePacket);
					blockLen = m_FileSize - offset;
					if(blockLen > (PACKET_DATASIZE*m_ResizePacket)) blockLen = PACKET_DATASIZE*m_ResizePacket;
					fseek(m_fp, offset, SEEK_SET);
					if(!fread(blockData, 1, blockLen, m_fp))
					{
						sprintf(szStatus, "%s(Error:%04d)", theApp.multiLang->GetTextItem(TDS_FAIL), ERR_FILE_ERROR);
						m_lstTerminal.SetItemText(m_TerminalCheckedIndex, IDX_STATUS, szStatus);
						return 0L;
					}
					CString	strStatus;
					strStatus.Format("%d/%d", m_ProcessingCount, m_ProcessCount);
					m_lstTerminal.SetItemText(m_TerminalCheckedIndex, IDX_STATUS, strStatus);
					ph.ClientID = m_ClientID;
					ph.TerminalID = m_TerminalID;
					ph.Param1 = m_ProcessCount;
					ph.Param2 = m_ProcessingCount;
					ph.Param3[0] = 0x02; // Data
					ph.ExtraDataLen = blockLen;
					ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
					ph.ExtraCheckSum = 0;
					ph.ExtraCheckSum += GetExtraCheckSum((BYTE*)blockData, blockLen);
					theApp.pSocket->SendPacket(ph, blockData);
					SetTimer(TIMER_SYNCH, SYNCH_TIMEOUT, NULL);
				}
			}
		}
		else
		{
			if(IsErrorCode(ph.ErrorCode, ERR_VERSION_ERROR))
				m_lstTerminal.SetItemText(m_TerminalCheckedIndex, IDX_STATUS, "Version Error");
			else
			{
				sprintf(szStatus, "%s(Error:%.4s)", theApp.multiLang->GetTextItem(TDS_FAIL), ph.ErrorCode);
				m_lstTerminal.SetItemText(m_TerminalCheckedIndex, IDX_STATUS, szStatus);
			}
			SendUserFileData();
		}
	}
	else if(ph.Command == CMD_SEND_CARDLAYOUT)
	{
		KillTimer(TIMER_SYNCH);
		if(ph.ErrorCode[0] == '0')
		{
			// Success
			m_lstTerminal.SetItemText(m_TerminalCheckedIndex, IDX_STATUS, theApp.multiLang->GetTextItem(TDS_SUCCESS));
		}
		else
		{
			// Error
			sprintf(szStatus, "%s(Error:%s)", theApp.multiLang->GetTextItem(TDS_FAIL), ph.ErrorCode);
			m_lstTerminal.SetItemText(m_TerminalCheckedIndex, IDX_STATUS, szStatus);
		}
		SendCardLayoutData();
	}
	else if(ph.Command == CMD_SEND_ACCESSINFO)
	{
		KillTimer(TIMER_SYNCH);
		if(ph.ErrorCode[0] == '0')
		{
			CString	strStatus;
			// Success
			if(ph.Param3[0] == 0x00) // GET
			{
			}
			else if(ph.Param3[0] == 0x01) // SET
			{
				switch(ph.Param3[1]) 
				{
				case 0x00: // 시간구역
					SendHolidaysData();
					m_ProcessingCount++;
					strStatus.Format("%d/%d", m_ProcessingCount, m_ProcessCount);		
					m_lstTerminal.SetItemText(m_TerminalCheckedIndex, IDX_STATUS, strStatus);
					break;
				case 0x01: // 휴일군
					SendAccessTimeData();
					m_ProcessingCount++;
					strStatus.Format("%d/%d", m_ProcessingCount, m_ProcessCount);
					m_lstTerminal.SetItemText(m_TerminalCheckedIndex, IDX_STATUS, strStatus);
					break; 
				case 0x02: // 출입시간
					SendAccessGroupData();
					m_ProcessingCount++;
					strStatus.Format("%d/%d", m_ProcessingCount, m_ProcessCount);
					m_lstTerminal.SetItemText(m_TerminalCheckedIndex, IDX_STATUS, strStatus);
					break;
				case 0x03: // 출입그룹
					m_lstTerminal.SetItemText(m_TerminalCheckedIndex, IDX_STATUS, theApp.multiLang->GetTextItem(TDS_SUCCESS));
					SendTimezoneData();
					break;
				}
			}
		}
		else
		{
			// Error
			sprintf(szStatus, "%s(Error:%s)", theApp.multiLang->GetTextItem(TDS_FAIL), ph.ErrorCode);
			m_lstTerminal.SetItemText(m_TerminalCheckedIndex, IDX_STATUS, szStatus);
			SendTimezoneData();
		}
	}
	else if(ph.Command == CMD_NOTIFY_ACCESSLOG2)
	{
		KillTimer(TIMER_SYNCH);
		KillTimer(TIMER_LOG);
		if(ph.ErrorCode[0] == '0')
		{
			switch(ph.Param3[0]) 
			{
			case 0x01: // Get Log Count
				m_LogCount = ph.Param2;
				//m_LogBase = m_LogCount - 10000;
				if(m_LogCount > 0)
				{
					CString	strStatus;
					strStatus.Format("0/%d", m_LogCount);
					m_lstTerminal.SetItemText(m_TerminalCheckedIndex, IDX_STATUS, strStatus);
					GetTerminalAccessLogData();
				}
				else // None Log Data
				{
					CString	strStatus;
					strStatus.Format("0/0");
					m_lstTerminal.SetItemText(m_TerminalCheckedIndex, IDX_STATUS, strStatus);
					m_LogCount = 0;
					m_LogBase = 0;
					GetTerminalAccessLogCount();
				}
				break;
			case 0x02: // Get Log Data
				if( ((CButton *)GetDlgItem(IDC_CHK_IMAGE))->GetCheck() == FALSE )
				{
					ph.Param3[2] = 0x01;	//이미지 첨부 안함.
				}

				m_LogBase = ph.Param1 + ph.Param2;				
				strStatus.Format("%d/%d", m_LogBase, m_LogCount);
				m_lstTerminal.SetItemText(m_TerminalCheckedIndex, IDX_STATUS, strStatus);
				//실제 저장은 서버에서 한다.
				//pLogData = (BYTE*)rcvBuf;
				//SaveTerminalLogData(rcvBuf, ph.Param2);
				if(ph.Param2 == 0)
				{
					sprintf(szStatus, "%s(Error:%s)", theApp.multiLang->GetTextItem(TDS_FAIL), "EmptyRecord");
					m_lstTerminal.SetItemText(m_TerminalCheckedIndex, IDX_STATUS, szStatus);
					GetDlgItem(IDC_BT_RETRY)->ShowWindow(SW_NORMAL);
				}
				else if(m_LogCount > m_LogBase)
				{

					//memset(&ph, 0x00, BLOCKHEADSIZE);
					ph.Start = START_MARK;
					ph.Command = CMD_NOTIFY_ACCESSLOG2;
					ph.ClientID = m_ClientID;
					ph.TerminalID = m_TerminalID;
					ph.Param1 = m_LogBase;
					if((m_LogCount - m_LogBase) > MAX_GETLOGCOUNT)
						ph.Param2 = MAX_GETLOGCOUNT;
					else
						ph.Param2 = m_LogCount - m_LogBase;
					ph.Param3[0] = 0x02; // User Insert
					if(m_LogType == 3)
					{
						ph.ExtraDataLen = sizeof(Access_Date); // 기간데이타 적용
						ph.ExtraCheckSum = GetExtraCheckSum((BYTE*)&m_accDate, sizeof(Access_Date));
					}
					else
					{
						ph.ExtraDataLen = 0;
						ph.ExtraCheckSum = 0;
					}
					ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);

					theApp.pSocket->SendPacket(ph, &m_accDate);

					SetTimer(TIMER_SYNCH, SYNCH_TIMEOUT, NULL);
					SetTimer(TIMER_LOG, LOG_TIMEOUT, NULL);
				}
				else
				{
					//memset(&ph, 0x00, BLOCKHEADSIZE);
					ph.Start = START_MARK;
					ph.Command = CMD_NOTIFY_ACCESSLOG2;
					ph.ClientID = m_ClientID;
					ph.TerminalID = m_TerminalID;
					ph.Param3[0] = 0x03; // Del Log Count
					ph.ExtraDataLen = 0;
					ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
					ph.ExtraCheckSum = 0;
					theApp.pSocket->SendPacket(ph);

					SetTimer(TIMER_SYNCH, SYNCH_TIMEOUT, NULL);
				}
				break;
			case 0x03: // Delete Log
				m_LogCount = 0;
				m_LogBase = 0;
				GetTerminalAccessLogCount();
				break;
			}
		}
		else
		{
			int CheckedIndex = m_TerminalCheckedIndex; // 마지막 Index 저장
			sprintf(szStatus, "%s(Error:%s)", theApp.multiLang->GetTextItem(TDS_FAIL), ph.ErrorCode);
			m_lstTerminal.SetItemText(m_TerminalCheckedIndex, IDX_STATUS, szStatus);
			int ret = GetTerminalAccessLogCount(); // 다음 단말기로 넘어감
			if(ret == 1)
			{
				// 다음 단말기 없음. 이어받기 버튼 active
				GetDlgItem(IDC_BT_RETRY)->ShowWindow(SW_NORMAL);
				m_TerminalCheckedIndex = CheckedIndex;
			}
			
		}
	}
	else if(ph.Command == CMD_NOTIFY_AUDITLOG)
	{
		KillTimer(TIMER_SYNCH);
		if(ph.ErrorCode[0] == '0')
		{
			switch(ph.Param3[0]) 
			{
			case 0x01: // Get Log Count
				m_LogCount = ph.Param2;
				if(m_LogCount > 0)
				{
					CString	strStatus;
					strStatus.Format("0/%d", m_LogCount);
					m_lstTerminal.SetItemText(m_TerminalCheckedIndex, IDX_STATUS, strStatus);
					GetTerminalAuditLogData();
				}
				else // None Log Data
				{
					CString	strStatus;
					strStatus.Format("0/0");
					m_lstTerminal.SetItemText(m_TerminalCheckedIndex, IDX_STATUS, strStatus);
					m_LogCount = 0;
					m_LogBase = 0;
					GetTerminalAuditLogCount();
				}
				break;
			case 0x02: // Get Log Data
				m_LogBase = ph.Param1 + ph.Param2;
				
				strStatus.Format("%d/%d", m_LogBase, m_LogCount);
				m_lstTerminal.SetItemText(m_TerminalCheckedIndex, IDX_STATUS, strStatus);
				//실제 저장은 서버에서 한다.
				//pLogData = (BYTE*)rcvBuf;
				//SaveTerminalLogData(&pLogData[BLOCKHEADSIZE], ph.Param2);
				if(m_LogCount > m_LogBase)
				{
					//memset(&ph, 0x00, BLOCKHEADSIZE);
					ph.Start = START_MARK;
					ph.Command = CMD_NOTIFY_AUDITLOG;
					ph.ClientID = m_ClientID;
					ph.TerminalID = m_TerminalID;
					ph.Param1 = m_LogBase;
					if((m_LogCount - m_LogBase) > MAX_GETLOGCOUNT)
						ph.Param2 = MAX_GETLOGCOUNT;
					else
						ph.Param2 = m_LogCount - m_LogBase;
					ph.Param3[0] = 0x02; // User Insert
					ph.ExtraDataLen = 0;
					ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
					ph.ExtraCheckSum = 0;
					theApp.pSocket->SendPacket(ph);

					SetTimer(TIMER_SYNCH, SYNCH_TIMEOUT, NULL);
				}
				else
				{
					//memset(&ph, 0x00, BLOCKHEADSIZE);
					ph.Start = START_MARK;
					ph.Command = CMD_NOTIFY_AUDITLOG;
					ph.ClientID = m_ClientID;
					ph.TerminalID = m_TerminalID;
					ph.Param3[0] = 0x03; // Del Log Count
					ph.ExtraDataLen = 0;
					ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
					ph.ExtraCheckSum = 0;
					theApp.pSocket->SendPacket(ph);

					SetTimer(TIMER_SYNCH, SYNCH_TIMEOUT, NULL);
				}
				break;
			case 0x03: // Delete Log
				m_LogCount = 0;
				m_LogBase = 0;
				GetTerminalAuditLogCount();
				break;
			}
		}
		else
		{
			sprintf(szStatus, "%s(Error:%s)", theApp.multiLang->GetTextItem(TDS_FAIL), ph.ErrorCode);
			m_lstTerminal.SetItemText(m_TerminalCheckedIndex, IDX_STATUS, szStatus);

			GetTerminalAuditLogCount();
		}
	}
	else if(ph.Command == CMD_SEND_CONFIG_EX)
	{
		KillTimer(TIMER_SYNCH);
		if(ph.ErrorCode[0] == '0')
		{
			// Success
			m_lstTerminal.SetItemText(m_TerminalCheckedIndex, IDX_STATUS, theApp.multiLang->GetTextItem(TDS_SUCCESS));
		}
		else
		{
			// Error
			sprintf(szStatus, "%s(Error:%s)", theApp.multiLang->GetTextItem(TDS_FAIL), ph.ErrorCode);
			m_lstTerminal.SetItemText(m_TerminalCheckedIndex, IDX_STATUS, szStatus);

		}
		SendOptionData();
	}
	else if(ph.Command == CMD_SEND_SIREN || ph.Command == CMD_SEND_MEALCONFIG)
	{
		KillTimer(TIMER_SYNCH);
		if(ph.ErrorCode[0] == '0')
		{
			// Success
			m_lstTerminal.SetItemText(m_TerminalCheckedIndex, IDX_STATUS, theApp.multiLang->GetTextItem(TDS_SUCCESS));
		}
		else
		{
			// Error
			sprintf(szStatus, "%s(Error:%s)", theApp.multiLang->GetTextItem(TDS_FAIL), ph.ErrorCode);
			m_lstTerminal.SetItemText(m_TerminalCheckedIndex, IDX_STATUS, szStatus);

		}
		SendSirenData();
	}
	else if(ph.Command == CMD_WORKING_TIME)
	{
		KillTimer(TIMER_SYNCH);
		if(ph.ErrorCode[0] == '0')
		{
			// Success
			m_lstTerminal.SetItemText(m_TerminalCheckedIndex, IDX_STATUS, theApp.multiLang->GetTextItem(TDS_SUCCESS));
		}
		else
		{
			// Error
			sprintf(szStatus, "%s(Error:%s)", theApp.multiLang->GetTextItem(TDS_FAIL), ph.ErrorCode);
			m_lstTerminal.SetItemText(m_TerminalCheckedIndex, IDX_STATUS, szStatus);

		}
		SendWorkingTime();
	}
	else if(ph.Command == CMD_WIEGAND_FORMAT)
	{
		KillTimer(TIMER_SYNCH);
		if(ph.ErrorCode[0] == '0')
		{
			// Success
			m_lstTerminal.SetItemText(m_TerminalCheckedIndex, IDX_STATUS, theApp.multiLang->GetTextItem(TDS_SUCCESS));
		}
		else
		{
			// Error
			sprintf(szStatus, "%s(Error:%s)", theApp.multiLang->GetTextItem(TDS_FAIL), ph.ErrorCode);
			m_lstTerminal.SetItemText(m_TerminalCheckedIndex, IDX_STATUS, szStatus);
		}
		SendWiegandFormat();
	}
	else if(ph.Command == CMD_SEND_ACCESS_SCHEDULE)
	{
		KillTimer(TIMER_SYNCH);

		if(ph.Param3[0] == 0x00) // GET
		{
		}
		else if(ph.Param3[0] == 0x01) // SET
		{
			if(ph.ErrorCode[0] == '0') // Success
			{
				CString	strStatus;
				m_lstTerminal.SetItemText(m_TerminalCheckedIndex, IDX_STATUS, theApp.multiLang->GetTextItem(TDS_SUCCESS));
			}
			else // Error
			{
				sprintf(szStatus, "%s(Error:%s)", theApp.multiLang->GetTextItem(TDS_FAIL), ph.ErrorCode);
				m_lstTerminal.SetItemText(m_TerminalCheckedIndex, IDX_STATUS, szStatus);
			}
			SendAccessShiftSchedule();
		}
	}
	else if(ph.Command == CMD_SET_EMERGENCY)
	{
		KillTimer(TIMER_SYNCH);
		if(ph.ErrorCode[0] == '0')
		{
			// Success
			m_lstTerminal.SetItemText(m_TerminalCheckedIndex, IDX_STATUS, theApp.multiLang->GetTextItem(TDS_SUCCESS));
		}
		else
		{
			// Error
			sprintf(szStatus, "%s(Error:%s)", theApp.multiLang->GetTextItem(TDS_FAIL), ph.ErrorCode);
			m_lstTerminal.SetItemText(m_TerminalCheckedIndex, IDX_STATUS, szStatus);

		}
		SendSetEmergency();
	}
	else if(ph.Command == CMD_TERMINAL_LOCK_CONTROL)
	{
		KillTimer(TIMER_SYNCH);
		if(ph.ErrorCode[0] == '0')
		{
			// Success
			m_lstTerminal.SetItemText(m_TerminalCheckedIndex, IDX_STATUS, theApp.multiLang->GetTextItem(TDS_SUCCESS));
		}
		else
		{
			// Error
			sprintf(szStatus, "%s(Error:%s)", theApp.multiLang->GetTextItem(TDS_FAIL), ph.ErrorCode);
			m_lstTerminal.SetItemText(m_TerminalCheckedIndex, IDX_STATUS, szStatus);

		}
		SendTerminalLockControl();
	}
	else if(ph.Command == CMD_REQUEST_FWVERSION)
	{
		char szVer[300] = {0,};
		memcpy(szVer, &rcvBuf[sizeof(PACKET_HEADER)], ph.ExtraDataLen);
		CString strName;
		int nItem = GetListItemWithID(ph.TerminalID, 1, strName);
		if(nItem >= 0)
			m_lstTerminal.SetItemText(nItem, IDX_VERSION, szVer);
	}
	else if(ph.Command == CMD_VOIP_CONFIGURATION)
	{
		KillTimer(TIMER_SYNCH);
		if(ph.ErrorCode[0] == '0')
		{
			// Success
			m_lstTerminal.SetItemText(m_TerminalCheckedIndex, IDX_STATUS, theApp.multiLang->GetTextItem(TDS_SUCCESS));
		}
		else
		{
			// Error
			sprintf(szStatus, "%s(Error:%s)", theApp.multiLang->GetTextItem(TDS_FAIL), ph.ErrorCode);
			m_lstTerminal.SetItemText(m_TerminalCheckedIndex, IDX_STATUS, szStatus);

		}
		SendOrganizationData();
	}
	return 0L;
}

BYTE CSyncTerminalDlg::SaveTerminalLogData(BYTE* pRcvBuf, long RcvLen)
{
	PACKET_HEADER ph;
	memcpy(&ph, pRcvBuf, BLOCKHEADSIZE);
	PK_LOG_DATA_30 LogData30;

	int nIdx = 0;

	for(int i = 0; i < ph.Param2; i ++)
	{
		memcpy(&LogData30, &pRcvBuf[BLOCKHEADSIZE+nIdx], sizeof PK_LOG_DATA_30);

		l_Date = sprintf(d_Date, "%04d%02d%02d", LogData30.TimeInfo.year, LogData30.TimeInfo.mon, LogData30.TimeInfo.day);
		l_Time = sprintf(d_Time, "%02d%02d%02d", LogData30.TimeInfo.hour, LogData30.TimeInfo.min, LogData30.TimeInfo.sec);
		l_Card = sprintf(d_Card, "%s", LogData30.RFID);
		d_TerminalID = m_TerminalID; l_TerminalID = 4;
		d_UserID = LogData30.UserID; l_UserID = 4;
		d_MatchingType = LogData30.MatchingType; l_MatchingType =4;
		d_Result = LogData30.Result; l_Result = 4;
		d_Mode = LogData30.MatchingType; l_Mode = 4;
		
		message_logging(d_Date, d_Time, d_TerminalID, d_UserID, "", "", LogData30.Zone, "0", "", "", "");
		/*
		sprintf(szQuery, "where C_Date = '%s' and C_Time = '%s' and L_TID = %d and L_UID = %d", 
			d_Date, d_Time, m_TerminalID, LogData30.UserID);
		
		DWORD dwError = theApp.udb.dbRecordRead("tEnter", 1, szQuery, 
			"L_UID", COL_LONG, &d_UserID, sizeof LONG, &dwLen);
		
		if(RSP_OK == dwError)
		{
			// 이미 동일한 데이터가 존재 한다.
		}
		else
		{
			sprintf(szQuery, "where L_ID = %d", LogData30.UserID);
			dwError = theApp.udb.dbRecordRead("tUser", 3, szQuery, 
				"C_Name", COL_VCHAR, d_Name, sizeof d_Name, &l_Name,
				"C_Unique", COL_VCHAR, d_Unique, sizeof d_Unique, &l_Unique,
				"L_Type", COL_LONG, &d_UserType, sizeof LONG, &l_UserType);

			if(RSP_OK == dwError)
			{
				if(d_UserType == 0)
				{
					// 사원
					sprintf(szQuery, "where L_UID = %d", LogData30.UserID);
					dwError = theApp.udb.dbRecordRead("tEmploye", 2, szQuery, 
						"C_Office", COL_VCHAR, d_Office, sizeof d_Office, &l_Office,
						"C_Post", COL_VCHAR, d_Post, sizeof d_Post, &l_Post);
				}
				else
				{
					// 방문객
					sprintf(szQuery, "where L_UID = %d", LogData30.UserID);
					dwError = theApp.udb.dbRecordRead("tVisitor", 2, szQuery, 
						"C_Office", COL_VCHAR, d_Office, sizeof d_Office, &l_Office,
						"C_Post", COL_VCHAR, d_Post, sizeof d_Post, &l_Post);
				}

				if(RSP_OK == dwError)
				{
					dwError = theApp.udb.dbRecordWrite("tEnter", 13,
						"C_Date", COL_CHAR, d_Date, l_Date,
						"C_Time", COL_CHAR, d_Time, l_Time,
						"L_TID", COL_LONG, &d_TerminalID, l_TerminalID,
						"L_UID", COL_LONG, &d_UserID, l_UserID,
						"C_Name", COL_VCHAR, d_Name, l_Name,
						"C_Unique", COL_VCHAR, d_Unique, l_Unique,
						"C_Office", COL_VCHAR, d_Office, l_Office,
						"C_Post", COL_VCHAR, d_Post, l_Post,
						"C_Card", COL_VCHAR, d_Card, l_Card,
						"L_UserType", COL_CHAR, &d_UserType, l_UserType,
						"L_Mode", COL_CHAR, &d_Mode, l_Mode,
						"L_MatchingType", COL_CHAR, &d_MatchingType, l_MatchingType,
						"L_Result", COL_CHAR, &d_Result, l_Result);

					if(dwError == RSP_OK) // OK	
					{
						// 저장 성공
					}
				}
			}
		}
		*/

		nIdx += sizeof PK_LOG_DATA_30;
	}
	return 0;
}

void CSyncTerminalDlg::OnBtSend() 
{
	// TODO: Add your control notification handler code here
	GetDlgItem(IDC_BT_RETRY)->ShowWindow(SW_HIDE);

	m_TerminalCheckedIndex = -1;
	m_UserCheckedIndex = -1;
	m_ProcessingCount = 0;
	m_SkipCount = 0;

	int nCount = 0;
	for(int i = 0; i < m_lstTerminal.GetItemCount(); i ++)
	{
		m_lstTerminal.SetItemText(i, IDX_STATUS, _T(""));
		if(m_lstTerminal.GetCheck(i))
			nCount ++;
	}

	if(nCount == 0)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_NOSELECT));
		return;
	}

	switch(m_SendType) 
	{
	case CMD_SEND_USER3:
		if(strlen(sc.fingerOrder) < 10) strcpy(sc.fingerOrder, DEF_FINGER_ORDER);

		m_TerminalCheckedIndex = m_lstTerminal.GetNextCheckedItem(m_TerminalCheckedIndex+1); // From First
		if(m_TerminalCheckedIndex == -1)
		{
			return;
		}

		m_lstTerminal.SetItemText(m_TerminalCheckedIndex, IDX_STATUS, theApp.multiLang->GetTextItem(TDS_PROCESSING));	//시작 단말기가 응답이 없을경우 때문 by cider

		SendUserData();
		break;
	case CMD_SEND_FW:
		SendFirmwareData();
		break;
	case CMD_USER_FILE_DOWNLOAD:
		SendUserFileData();
		break;
	case CMD_SEND_CARDLAYOUT:
		m_CardDataLen = 0;
		if(RSP_OK == MakeCardLayoutData())
			SendCardLayoutData();
		break;
	case CMD_SEND_ACCESSINFO:
		m_ProcessCount = 4;
		SendTimezoneData();
		break;
	case CMD_NOTIFY_ACCESSLOG2:
		if(!m_chkLogType.GetCheck()) m_LogType = 0; // 미전송 로그 업로드
		else // 모든 기록 받기 ==> 전체 or 기간 지정으로 구분
		{
			if(!m_chkPeriod.GetCheck()) m_LogType = 2; // 전체기록받기
			else // 기간지정 ==> 기간 Check
			{
				UpdateData(TRUE);
				if(m_period2 < m_period1)
				{
					AfxMessageBox(theApp.multiLang->GetTextItem(TDS_ERR_PERIOD));
					GetDlgItem(IDC_DT_PERIOD1)->SetFocus();
					return;
				}
				m_LogType = 3; // 기간별 로그
				m_accDate.s_year = m_period1.GetYear();
				m_accDate.s_mon = m_period1.GetMonth();
				m_accDate.s_day = m_period1.GetDay();
				m_accDate.e_year = m_period2.GetYear();
				m_accDate.e_mon = m_period2.GetMonth();
				m_accDate.e_day = m_period2.GetDay();
			}
		}
		GetTerminalAccessLogCount();
		break;
	case CMD_NOTIFY_AUDITLOG:
		m_LogType = m_chkLogType.GetCheck() ? 2 : 0;
		GetTerminalAuditLogCount();
		break;
	case CMD_SEND_CONFIG_EX:
		SendOptionData();
		break;
	case CMD_WORKING_TIME:
		SendWorkingTime();
		break;
	case CMD_WIEGAND_FORMAT:
		SendWiegandFormat();
		break;
	case CMD_SEND_ACCESS_SCHEDULE:
		SendAccessShiftSchedule();
		break;
	case CMD_SEND_SIREN:
	case CMD_SEND_MEALCONFIG:
		SendSirenData();
		break;
	case CMD_SET_EMERGENCY:
		SendSetEmergency();
		break;
	case CMD_TERMINAL_LOCK_CONTROL:
		SendTerminalLockControl();
		break;
	case CMD_VOIP_CONFIGURATION:
		SendOrganizationData();
		break;
	}
}

BYTE CSyncTerminalDlg::GetTerminalAccessLogCount()
{
	UpdateData(TRUE);

	int nCount = 0;
	DWORD dwError = 0, dwLen = 0;

	m_TerminalCheckedIndex = m_lstTerminal.GetNextCheckedItem(m_TerminalCheckedIndex+1); // From First
	if(m_TerminalCheckedIndex == -1)
	{
		return 1;
	}
	
	m_TerminalID = atoi(m_lstTerminal.GetItemText(m_TerminalCheckedIndex, IDX_ID));
	
	m_LogCount = 0;
	m_LogBase = 0;

	PACKET_HEADER ph;
	memset(&ph, 0x00, BLOCKHEADSIZE);
	ph.Start = START_MARK;
	ph.Command = m_SendType;
	ph.ClientID = m_ClientID;
	ph.TerminalID = m_TerminalID;
	ph.Param3[0] = 0x01; // Get Log Count
	ph.Param3[1] = m_LogType;
	if( ((CButton *)GetDlgItem(IDC_CHK_IMAGE))->GetCheck() == FALSE )
	{
		ph.Param3[2] = 0x01;	//이미지 첨부 안함.
	}

	if(m_LogType == 3)
	{
		ph.ExtraDataLen = sizeof(Access_Date); // 기간데이타 적용
		ph.ExtraCheckSum = GetExtraCheckSum((BYTE*)&m_accDate, sizeof(Access_Date));
	}
	else
	{
		ph.ExtraDataLen = 0;
		ph.ExtraCheckSum = 0;
	}
	ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);

	theApp.pSocket->SendPacket(ph, &m_accDate);

	m_lstTerminal.SetItemText(m_TerminalCheckedIndex, IDX_STATUS, theApp.multiLang->GetTextItem(TDS_PROCESSING));
	m_lstTerminal.SetItemState(m_TerminalCheckedIndex, LVIS_SELECTED, LVIS_SELECTED);
	m_lstTerminal.EnsureVisible(m_TerminalCheckedIndex, FALSE);
	SetTimer(TIMER_SYNCH, SYNCH_TIMEOUT, NULL);

	return 0;
}

BYTE CSyncTerminalDlg::GetTerminalAuditLogCount()
{
	UpdateData(TRUE);

	int nCount = 0;
	DWORD dwError = 0, dwLen = 0;

	m_TerminalCheckedIndex = m_lstTerminal.GetNextCheckedItem(m_TerminalCheckedIndex+1); // From First
	if(m_TerminalCheckedIndex == -1)
	{
		return 1;
	}
	
	m_TerminalID = atoi(m_lstTerminal.GetItemText(m_TerminalCheckedIndex, IDX_ID));
	
	m_LogCount = 0;
	m_LogBase = 0;

	PACKET_HEADER ph;
	memset(&ph, 0x00, BLOCKHEADSIZE);
	ph.Start = START_MARK;
	ph.Command = m_SendType;
	ph.ClientID = m_ClientID;
	ph.TerminalID = m_TerminalID;
	ph.Param3[0] = 0x01; // Get Log Count
	ph.Param3[1] = m_LogType;
	ph.ExtraDataLen = 0;
	ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
	ph.ExtraCheckSum = 0;

	theApp.pSocket->SendPacket(ph);

	m_lstTerminal.SetItemText(m_TerminalCheckedIndex, IDX_STATUS, theApp.multiLang->GetTextItem(TDS_PROCESSING));
	m_lstTerminal.SetItemState(m_TerminalCheckedIndex, LVIS_SELECTED, LVIS_SELECTED);
	m_lstTerminal.EnsureVisible(m_TerminalCheckedIndex, FALSE);
	SetTimer(TIMER_SYNCH, SYNCH_TIMEOUT, NULL);

	return 0;
}

BYTE CSyncTerminalDlg::GetTerminalAccessLogData()
{
	UpdateData(TRUE);

	PACKET_HEADER ph;
	memset(&ph, 0x00, BLOCKHEADSIZE);

	ph.Start = START_MARK;
	ph.Command = m_SendType;
	ph.ClientID = m_ClientID;
	ph.TerminalID = m_TerminalID;
	ph.Param1 = m_LogBase;
	if((m_LogCount - m_LogBase) > MAX_GETLOGCOUNT)
		ph.Param2 = MAX_GETLOGCOUNT;
	else
		ph.Param2 = m_LogCount - m_LogBase;
	ph.Param3[0] = 0x02; // Get Log Data
	ph.Param3[1] = m_LogType;
	
	if( ((CButton *)GetDlgItem(IDC_CHK_IMAGE))->GetCheck() == FALSE )
	{
		ph.Param3[2] = 0x01;	//이미지 첨부 안함.
	}
	
	if(m_LogType == 3)
	{
		ph.ExtraDataLen = sizeof(Access_Date); // 기간데이타 적용
		ph.ExtraCheckSum = GetExtraCheckSum((BYTE*)&m_accDate, sizeof(Access_Date));
	}
	else
	{
		ph.ExtraDataLen = 0;
		ph.ExtraCheckSum = 0;
	}


	ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);

	theApp.pSocket->SendPacket(ph, &m_accDate);

	SetTimer(TIMER_SYNCH, SYNCH_TIMEOUT, NULL);

	return 0;
}

BYTE CSyncTerminalDlg::GetTerminalAuditLogData()
{
	UpdateData(TRUE);

	PACKET_HEADER ph;
	memset(&ph, 0x00, BLOCKHEADSIZE);

	ph.Start = START_MARK;
	ph.Command = m_SendType;
	ph.ClientID = m_ClientID;
	ph.TerminalID = m_TerminalID;
	ph.Param1 = m_LogBase;
	if((m_LogCount - m_LogBase) > MAX_GETLOGCOUNT)
		ph.Param2 = MAX_GETLOGCOUNT;
	else
		ph.Param2 = m_LogCount - m_LogBase;
	ph.Param3[0] = 0x02; // User Insert
	ph.Param3[1] = m_LogType;
	ph.ExtraDataLen = 0;
	ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
	ph.ExtraCheckSum = 0;
	theApp.pSocket->SendPacket(ph);

	SetTimer(TIMER_SYNCH, SYNCH_TIMEOUT, NULL);

	return 0;
}

BYTE CSyncTerminalDlg::SendTimezoneData()
{

	int nCount = 0;
	long d_AuthValue = 0;
	BYTE byData;
	AUTH_PROPERTY auth_property;
	char d_Remark[SIZE_REMARK+1]={0,};
	DWORD dwError = 0, dwLen = 0;

	m_TerminalCheckedIndex = m_lstTerminal.GetNextCheckedItem(m_TerminalCheckedIndex+1); // From First
	if(m_TerminalCheckedIndex == -1)
	{
		return 1;
	}
	
	m_TerminalID = atoi(m_lstTerminal.GetItemText(m_TerminalCheckedIndex, IDX_ID));

	dwError = theApp.udb.dbFetchRead("cTimezone", 3, "",
		"C_Code", COL_CHAR, d_Code, sizeof d_Code, &dwLen,
		"L_AuthValue", COL_LONG, &d_AuthValue, sizeof(LONG), &dwLen,
		"C_Remark", COL_VCHAR, d_Remark, sizeof(d_Remark), &dwLen);

	if(RSP_OK == dwError)
	{
		while(theApp.udb.dbFetchGet() == RSP_OK)
		{
			if(strncmp(d_Code, NONE_DEFINED, SIZE_CODE4) == 0) continue;
			BYTE AdaptFlag = 0;
			TIMEZONE tz; memset(&tz, 0, sizeof(TIMEZONE));
			memcpy(&tz.TimezoneCode, d_Code, SIZE_CODE4);
			memcpy(&byData, &d_AuthValue, sizeof(BYTE));
			memcpy(&auth_property, &byData, sizeof(AUTH_PROPERTY));
			memcpy(&tz.AuthValue, &auth_property, sizeof(BYTE));		//Timezone에 인증수단 정보 저장
			if(auth_property.face == 1 && auth_property.mobilekey == 0 && auth_property.fpcard == 0)	//기존의 얼굴인증이 포함된 인증수단이라면
			{
				//기존 인증수단의 설정번호를 셋팅함.
				tz.AuthTypeEx = ConvertAuthValueToAuthTypeEx(d_AuthValue);
			}

			for(int i = 0; i < 12; i ++)
			{
				CString strCheckArrary, strCheck;
				strCheckArrary = d_Remark;
				if(strCheckArrary.GetLength() > 0)
				{
					strCheck = strCheckArrary.Mid(i*3, 3);
					if(atoi(strCheck) > 0)
					{
						switch(i)
						{
							case 0: tz.AdaptFlag.zone1 = 1; break;
							case 1: tz.AdaptFlag.zone2 = 1; break;
							case 2: tz.AdaptFlag.zone3 = 1; break;
							case 3: tz.AdaptFlag.zone4 = 1; break;
							case 4: tz.AdaptFlag.zone5 = 1; break;
							case 5: tz.AdaptFlag.zone6 = 1; break;
							case 6: tz.AdaptFlag.zone7 = 1; break;
							case 7: tz.AdaptFlag.zone8 = 1; break;
							case 8: tz.AdaptFlag.zone9 = 1; break;
							case 9: tz.AdaptFlag.zone10 = 1; break;
							case 10: tz.AdaptFlag.zone11 = 1; break;
							case 11: tz.AdaptFlag.zone12 = 1; break;
						};
					}
				}
			}
			m_pTimezone = (BYTE*)realloc((void*)m_pTimezone, sizeof(TIMEZONE) * (nCount+1));
			//memset(&m_pTimezone[sizeof(TIMEZONE)*nCount], 0, sizeof(TIMEZONE));
			//memcpy(&m_pTimezone[sizeof(TIMEZONE)*nCount], d_Code, SIZE_CODE4);
			memcpy(&m_pTimezone[sizeof(TIMEZONE)*nCount], (BYTE*)&tz, sizeof(TIMEZONE));
			nCount ++;
		}
	}
	theApp.udb.dbFetchEnd();

	for(int i = 0; i < nCount; i ++)
	{
		char szQuery[1024];
		char szCode[5]={0,};
		memcpy(szCode, &m_pTimezone[sizeof(TIMEZONE)*i], SIZE_CODE4);
		sprintf(szQuery, "WHERE C_Code = '%s'", szCode);
		dwError = theApp.udb.dbFetchRead("iTimezone", 1, szQuery,
			"C_Timezone", COL_CHAR, d_Timezone, sizeof d_Timezone, &dwLen);

		if(RSP_OK == dwError)
		{
			int j = 0;
			while(theApp.udb.dbFetchGet() == RSP_OK)
			{
				ConvertTimeInfo(d_Timezone, &m_pTimezone[(i*sizeof(TIMEZONE))+(j*4+4)]);
				j++;
			}
			TIMEZONE tz;
			memcpy(&tz, &m_pTimezone[i*sizeof(TIMEZONE)], sizeof(TIMEZONE));
		}
		theApp.udb.dbFetchEnd();
	}

	PACKET_HEADER ph;
	memset(&ph, 0x00, sizeof PACKET_HEADER);
	ph.Start = START_MARK;
	ph.Command = CMD_SEND_ACCESSINFO;
	ph.ClientID = m_ClientID;
	ph.TerminalID = m_TerminalID;
	ph.Param2 = nCount;
	ph.Param3[0] = 0x01; // Set
	ph.Param3[1] = 0x00; // Timezone
	ph.ExtraDataLen = sizeof(TIMEZONE)*nCount;
	ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
	ph.ExtraCheckSum = 0;
	ph.ExtraCheckSum += GetExtraCheckSum((BYTE*)m_pTimezone, ph.ExtraDataLen);
	theApp.pSocket->SendPacket(ph, m_pTimezone);

	m_lstTerminal.SetItemText(m_TerminalCheckedIndex, IDX_STATUS, theApp.multiLang->GetTextItem(TDS_PROCESSING));
	m_lstTerminal.SetItemState(m_TerminalCheckedIndex, LVIS_SELECTED, LVIS_SELECTED);
	m_lstTerminal.EnsureVisible(m_TerminalCheckedIndex, FALSE);
	SetTimer(TIMER_SYNCH, SYNCH_TIMEOUT, NULL);

	return 0;
}

BYTE CSyncTerminalDlg::SendHolidaysData()
{

	int nCount = 0;
	DWORD dwError = 0, dwLen = 0;

	dwError = theApp.udb.dbFetchRead("cHoliday", 1, "",
		"C_Code", COL_CHAR, d_Code, sizeof d_Code, &dwLen);

	if(RSP_OK == dwError)
	{
		while(theApp.udb.dbFetchGet() == RSP_OK)
		{
			if(strncmp(d_Code, NONE_DEFINED, SIZE_CODE4) == 0) continue;
			
			m_pHoliday = (BYTE*)realloc((void*)m_pHoliday, sizeof(HOLIDAYS) * (nCount+1));
			memset(&m_pHoliday[sizeof(HOLIDAYS)*nCount], 0, sizeof(HOLIDAYS));
			memcpy(&m_pHoliday[sizeof(HOLIDAYS)*nCount], d_Code, SIZE_CODE4);
			nCount ++;
		}
	}
	theApp.udb.dbFetchEnd();

	for(int i = 0; i < nCount; i ++)
	{
		char szQuery[1024];
		char szCode[5]={0,};
		memcpy(szCode, &m_pHoliday[sizeof(HOLIDAYS)*i], SIZE_CODE4);
		sprintf(szQuery, "WHERE C_Code = '%s'", szCode);

		dwError = theApp.udb.dbFetchRead("iHoliday", 1, szQuery,
			"C_Holiday", COL_CHAR, d_Holiday, sizeof d_Holiday, &dwLen);

		if(RSP_OK == dwError)
		{
			int j = 0;
			while(theApp.udb.dbFetchGet() == RSP_OK)
			{
				ConvertHoliday(d_Holiday, &m_pHoliday[(i*sizeof(HOLIDAYS))+(j*4+4)]);
				j++;
			}
		}
		theApp.udb.dbFetchEnd();
	}

	PACKET_HEADER ph;
	memset(&ph, 0x00, sizeof PACKET_HEADER);
	ph.Start = START_MARK;
	ph.Command = CMD_SEND_ACCESSINFO;
	ph.ClientID = m_ClientID;
	ph.TerminalID = m_TerminalID;
	ph.Param2 = nCount;
	ph.Param3[0] = 0x01; // Set
	ph.Param3[1] = 0x01; // Holiday
	ph.ExtraDataLen = sizeof(HOLIDAYS)*nCount;
	ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
	ph.ExtraCheckSum = 0;
	ph.ExtraCheckSum += GetExtraCheckSum((BYTE*)m_pHoliday, ph.ExtraDataLen);
	theApp.pSocket->SendPacket(ph, m_pHoliday);

	m_lstTerminal.SetItemText(m_TerminalCheckedIndex, IDX_STATUS, theApp.multiLang->GetTextItem(TDS_PROCESSING));
	m_lstTerminal.SetItemState(m_TerminalCheckedIndex, LVIS_SELECTED, LVIS_SELECTED);
	m_lstTerminal.EnsureVisible(m_TerminalCheckedIndex, FALSE);

	SetTimer(TIMER_SYNCH, SYNCH_TIMEOUT, NULL);

	return 0;
}

BYTE CSyncTerminalDlg::SendAccessTimeData()
{

	int nCount = 0;
	DWORD dwError = 0, dwLen = 0;

	dwError = theApp.udb.dbFetchRead("cAccessTime", 10, "",
		"C_Code", COL_CHAR, d_Code, sizeof d_Code, &dwLen,
		"C_Holiday", COL_CHAR, d_Holiday, sizeof d_Holiday, &dwLen,
		"C_Sun", COL_CHAR, d_Day[0], sizeof d_Day[0], &dwLen,
		"C_Mon", COL_CHAR, d_Day[1], sizeof d_Day[1], &dwLen,
		"C_The", COL_CHAR, d_Day[2], sizeof d_Day[2], &dwLen,
		"C_Wed", COL_CHAR, d_Day[3], sizeof d_Day[3], &dwLen,
		"C_Thu", COL_CHAR, d_Day[4], sizeof d_Day[4], &dwLen,
		"C_Fri", COL_CHAR, d_Day[5], sizeof d_Day[5], &dwLen,
		"C_Sat", COL_CHAR, d_Day[6], sizeof d_Day[6], &dwLen,
		"C_Hol", COL_CHAR, d_Day[7], sizeof d_Day[7], &dwLen);

	if(RSP_OK == dwError)
	{
		while(theApp.udb.dbFetchGet() == RSP_OK)
		{
			if(strncmp(d_Code, NONE_DEFINED, SIZE_CODE4) == 0) continue;

			m_pAccessTime = (BYTE*)realloc((void*)m_pAccessTime, sizeof(ACCESSCTRL_TIME) * (nCount+1));
			memset(&m_pAccessTime[sizeof(ACCESSCTRL_TIME)*nCount], 0, sizeof(ACCESSCTRL_TIME));
			
			memcpy(&m_pAccessTime[sizeof(ACCESSCTRL_TIME)*nCount], d_Code, SIZE_CODE4);
			memcpy(&m_pAccessTime[sizeof(ACCESSCTRL_TIME)*nCount+4], d_Day[0], SIZE_CODE4);
			memcpy(&m_pAccessTime[sizeof(ACCESSCTRL_TIME)*nCount+8], d_Day[1], SIZE_CODE4);
			memcpy(&m_pAccessTime[sizeof(ACCESSCTRL_TIME)*nCount+12], d_Day[2], SIZE_CODE4);
			memcpy(&m_pAccessTime[sizeof(ACCESSCTRL_TIME)*nCount+16], d_Day[3], SIZE_CODE4);
			memcpy(&m_pAccessTime[sizeof(ACCESSCTRL_TIME)*nCount+20], d_Day[4], SIZE_CODE4);
			memcpy(&m_pAccessTime[sizeof(ACCESSCTRL_TIME)*nCount+24], d_Day[5], SIZE_CODE4);
			memcpy(&m_pAccessTime[sizeof(ACCESSCTRL_TIME)*nCount+28], d_Day[6], SIZE_CODE4);
			memcpy(&m_pAccessTime[sizeof(ACCESSCTRL_TIME)*nCount+32], d_Day[7], SIZE_CODE4);
			memcpy(&m_pAccessTime[sizeof(ACCESSCTRL_TIME)*nCount+36], d_Holiday, SIZE_CODE4);
			nCount ++;
		}
	}
	theApp.udb.dbFetchEnd();

	PACKET_HEADER ph;
	memset(&ph, 0x00, sizeof PACKET_HEADER);
	ph.Start = START_MARK;
	ph.Command = CMD_SEND_ACCESSINFO;
	ph.ClientID = m_ClientID;
	ph.TerminalID = m_TerminalID;
	ph.Param2 = nCount;
	ph.Param3[0] = 0x01; // Set
	ph.Param3[1] = 0x02; // AccessTime
	ph.ExtraDataLen = sizeof(ACCESSCTRL_TIME)*nCount;

	ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
	ph.ExtraCheckSum = 0;
	ph.ExtraCheckSum += GetExtraCheckSum((BYTE*)m_pAccessTime, ph.ExtraDataLen);

	theApp.pSocket->SendPacket(ph, m_pAccessTime);

	m_lstTerminal.SetItemText(m_TerminalCheckedIndex, IDX_STATUS, theApp.multiLang->GetTextItem(TDS_PROCESSING));
	m_lstTerminal.SetItemState(m_TerminalCheckedIndex, LVIS_SELECTED, LVIS_SELECTED);
	m_lstTerminal.EnsureVisible(m_TerminalCheckedIndex, FALSE);

	SetTimer(TIMER_SYNCH, SYNCH_TIMEOUT, NULL);

	return 0;
}


BYTE CSyncTerminalDlg::SendAccessGroupData()
{

	int nCount = 0;
	DWORD dwError = 0, dwLen = 0;
	
	dwError = theApp.udb.dbFetchRead("cAccessGroup", 1, "",
		"C_Code", COL_CHAR, d_Code, sizeof d_Code, &dwLen);

	if(RSP_OK == dwError)
	{
		// Group List
		while(theApp.udb.dbFetchGet() == RSP_OK)
		{
			if(strncmp(d_Code, NONE_DEFINED, SIZE_CODE4) == 0) continue;
			m_pAccessGroup = (BYTE*)realloc((void*)m_pAccessGroup, sizeof(ACCESS_GROUP_C) * (nCount+1));
			memset(&m_pAccessGroup[sizeof(ACCESS_GROUP_C)*nCount], 0, sizeof(ACCESS_GROUP_C));
			memcpy(&m_pAccessGroup[sizeof(ACCESS_GROUP_C)*nCount], d_Code, SIZE_CODE4);
			nCount ++;
		}
	}
	theApp.udb.dbFetchEnd();


	for(int i = 0; i < nCount; i ++)
	{
		// Access Group에 포함 된 Access Time Code list 작성
		char szQuery[1024];
		char szCode[SIZE_CODE4+1]={0,};
		char szAreaCode[SIZE_CODE4+1]={0,};
		char szAccessTime[MAX_ACU_DOOR][SIZE_CODE4+1]={0,};
		memcpy(szCode, &m_pAccessGroup[sizeof(ACCESS_GROUP_C)*i], SIZE_CODE4);
		//L_Type == 1 : Access Area만 조회
		sprintf(szQuery, "Where a.C_Code='%s' and a.L_Type=1 and a.C_AccessCode=b.C_Code and a.C_AccessCode=c.C_Code and b.L_TID=%d", szCode, m_TerminalID);

		dwError = theApp.udb.dbFetchRead("iAccessGroup a, iAccessArea b, cAccessArea c", 5, szQuery,
			"c.C_Code", COL_CHAR, szAreaCode, sizeof szAreaCode, &dwLen,
			"c.C_AccessTime", COL_CHAR, szAccessTime[0], sizeof szAccessTime[0], &dwLen,
			"c.C_AccessTime2", COL_CHAR, szAccessTime[1], sizeof szAccessTime[1], &dwLen,
			"c.C_AccessTime3", COL_CHAR, szAccessTime[2], sizeof szAccessTime[2], &dwLen,
			"c.C_AccessTime4", COL_CHAR, szAccessTime[3], sizeof szAccessTime[3], &dwLen); // Access Area Code

		if(RSP_OK == dwError)
		{
			int j = 0;
			while(theApp.udb.dbFetchGet() == RSP_OK)
			{
				// 해당 단말기에 전송할 그룹에 포함된 출입구역 개수 만큼 반복. 출입 구역당 최대 4개(Door개수) 의 출입 시간 갖음.

				//memcpy(&m_pAccessGroup[(i*sizeof(ACCESS_GROUP_C))+(j*4+4)], szAccessTime[0], SIZE_CODE4); // 기존 코드
				memcpy(&m_pAccessGroup[(i*sizeof(ACCESS_GROUP_C))+(j*4+4)], szAccessTime[0], SIZE_CODE4);
				memcpy(&m_pAccessGroup[(i*sizeof(ACCESS_GROUP_C))+(j*4+8)], szAccessTime[1], SIZE_CODE4);
				memcpy(&m_pAccessGroup[(i*sizeof(ACCESS_GROUP_C))+(j*4+12)], szAccessTime[2], SIZE_CODE4);
				memcpy(&m_pAccessGroup[(i*sizeof(ACCESS_GROUP_C))+(j*4+16)], szAccessTime[3], SIZE_CODE4);
				break; // 2013.4.12 이재우 수정.
				j++;
				if(j == MAX_ACCESSCTRL_TIME) break;
			}
		}
		
		theApp.udb.dbFetchEnd();
	}

	//short a = sizeof(ACCESS_GROUP_C);
	PACKET_HEADER ph;
	memset(&ph, 0x00, sizeof PACKET_HEADER);
	ph.Start = START_MARK;
	ph.Command = CMD_SEND_ACCESSINFO;
	ph.ClientID = m_ClientID;
	ph.TerminalID = m_TerminalID;
	ph.Param2 = nCount;
	ph.Param3[0] = 0x01; // Set
	ph.Param3[1] = 0x03; // AccessGroup
	ph.ExtraDataLen = sizeof(ACCESS_GROUP_C)*nCount;
	ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
	ph.ExtraCheckSum = 0;
	ph.ExtraCheckSum += GetExtraCheckSum((BYTE*)m_pAccessGroup, ph.ExtraDataLen);

	theApp.pSocket->SendPacket(ph, m_pAccessGroup);

	m_lstTerminal.SetItemText(m_TerminalCheckedIndex, IDX_STATUS, theApp.multiLang->GetTextItem(TDS_PROCESSING));
	m_lstTerminal.SetItemState(m_TerminalCheckedIndex, LVIS_SELECTED, LVIS_SELECTED);
	m_lstTerminal.EnsureVisible(m_TerminalCheckedIndex, FALSE);

	SetTimer(TIMER_SYNCH, SYNCH_TIMEOUT, NULL);

	return 0;
}

BYTE CSyncTerminalDlg::MakeCardLayoutData()
{
	
	DWORD	dwLen, dwError;
	long	nCount = 0;
	DATACARDLAYOUT	DataCardLayout;
	//FPCARDLAYOUT	FPCardLayout;

	dwError = theApp.udb.dbRecordRead("iCardInfo", 3, "",
		"L_CardType", COL_LONG, &d_CardType, sizeof LONG, &dwLen,
		"L_ReadType", COL_LONG, &d_ReadType, sizeof LONG, &dwLen,
		"L_TemplateSize", COL_LONG, &d_SerialType, sizeof LONG, &dwLen);
	
	if(RSP_OK != dwError)
	{
		return dwError;
	}

	m_CardType = d_CardType;
	m_ReadType = d_ReadType;
	m_SerialType = d_SerialType;

	dwError = theApp.udb.dbFetchRead("iCardLayout", 7, "",
		"L_Sector", COL_LONG, &d_Sector, sizeof LONG, &dwLen,
		"L_Block", COL_LONG, &d_Block, sizeof LONG, &dwLen,
		"L_Start", COL_LONG, &d_Start, sizeof LONG, &dwLen,
		"L_Length", COL_LONG, &d_Length, sizeof LONG, &dwLen,
		"L_KeyType", COL_LONG, &d_KeyType, sizeof LONG, &dwLen,
		"C_KeyValue", COL_CHAR, d_KeyValue, sizeof d_KeyValue, &dwLen,
		"C_AIDCode", COL_VCHAR, d_AIDCode, sizeof d_AIDCode, &dwLen);

	if(RSP_OK == dwError)
	{
		if(m_pCardData) 
		{
			free(m_pCardData);
			m_pCardData = NULL;
		}
		
		while(theApp.udb.dbFetchGet() == RSP_OK)
		{
			//if(m_CardType == 0)
			{
				memset(&DataCardLayout, 0, sizeof DataCardLayout);
				DataCardLayout.SectorNumber = d_Sector;
				DataCardLayout.BlockNumber = d_Block;
				DataCardLayout.Start = d_Start;
				DataCardLayout.Length = d_Length;
				DataCardLayout.KeyType = d_KeyType;
				StrToHex((BYTE*)d_KeyValue, DataCardLayout.KeyData, 12);
				StrToHex((BYTE*)d_AIDCode, DataCardLayout.AIDCode, 4);
				m_pCardData = (BYTE*)realloc((void*)m_pCardData, sizeof(DATACARDLAYOUT) * (nCount+1));
				memcpy((BYTE*)&m_pCardData[nCount*sizeof(DATACARDLAYOUT)], &DataCardLayout, sizeof(DATACARDLAYOUT));
				m_CardDataLen += sizeof(DATACARDLAYOUT);
			}
			/*
			else
			{
				FPCardLayout.SectorNumber = d_Sector;
				FPCardLayout.KeyType = d_KeyType;
				memcpy(FPCardLayout.KeyData, d_KeyValue, 6);
				m_pCardData = (BYTE*)realloc((void*)m_pCardData, sizeof(FPCARDLAYOUT) * (nCount+1));
				memcpy((BYTE*)&m_pCardData[nCount*sizeof(FPCARDLAYOUT)], &DataCardLayout, sizeof(FPCARDLAYOUT));
				m_CardDataLen += sizeof(FPCARDLAYOUT);
			}
			*/
			nCount++;
		}
	}
	theApp.udb.dbFetchEnd();

	return dwError;
}

void CSyncTerminalDlg::SendCardLayoutData() 
{
	
	m_TerminalCheckedIndex = m_lstTerminal.GetNextCheckedItem(m_TerminalCheckedIndex+1); // From First
	if(m_TerminalCheckedIndex == -1)
	{
		return;
	}
	m_TerminalID = atoi(m_lstTerminal.GetItemText(m_TerminalCheckedIndex, IDX_ID));
	
	PACKET_HEADER ph;
	memset(&ph, 0x00, sizeof PACKET_HEADER);
	ph.Start = START_MARK;
	ph.Command = CMD_SEND_CARDLAYOUT;
	ph.ClientID = m_ClientID;
	ph.TerminalID = m_TerminalID;
	ph.Param1 = m_CardType;
	ph.Param2 = m_ReadType;
	ph.Param3[0] = 0x01; // Set
	ph.Param3[1] = m_SerialType;
	memset(ph.ErrorCode, 0x30, LEN_ERRORCODE);
	ph.ExtraDataLen = m_CardDataLen;
	ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
	ph.ExtraCheckSum = 0;
	ph.ExtraCheckSum += GetExtraCheckSum((BYTE*)m_pCardData, ph.ExtraDataLen);

	theApp.pSocket->SendPacket(ph, m_pCardData);

	m_lstTerminal.SetItemText(m_TerminalCheckedIndex, IDX_STATUS, theApp.multiLang->GetTextItem(TDS_PROCESSING));
	m_lstTerminal.SetItemState(m_TerminalCheckedIndex, LVIS_SELECTED, LVIS_SELECTED);
	m_lstTerminal.EnsureVisible(m_TerminalCheckedIndex, FALSE);

	SetTimer(TIMER_SYNCH, SYNCH_TIMEOUT, NULL);
}

void CSyncTerminalDlg::SendUserData() 
{

	PK_USER_INFO UserInfo;
	memset(&UserInfo, 0, sizeof PK_USER_INFO);
	char szStatus[100]={0,};

	/*
	m_TerminalCheckedIndex = m_lstTerminal.GetNextCheckedItem(m_TerminalCheckedIndex+1); // From First
	if(m_TerminalCheckedIndex == -1)
	{
		return;
		}
	*/
	m_TerminalID = atoi(m_lstTerminal.GetItemText(m_TerminalCheckedIndex, IDX_ID));
	m_UserCheckedIndex = m_pListView->GetNextCheckedItem(m_UserCheckedIndex+1);
	
	int ExtraLen = 0, faceLen = 0;
	if(m_UserCheckedIndex >= 0)
	{
		int UserID = atoi(m_pListView->GetItemText(m_UserCheckedIndex, 1));
	
		// 단말기에서 지원하는 인증 수단 체크
		DWORD dwLen;
		long  d_AuthType = 0;
		CString strQuery;
		memset(&m_AuthType, 0, sizeof(TERMINAL_AUTHTYPE));
		strQuery.Format("where L_Id=%d", m_TerminalID);
		DWORD dwError = theApp.udb.dbRecordRead("tTerminal", 1, strQuery, "L_AuthType", COL_LONG, &d_AuthType, sizeof(d_AuthType), &dwLen);
		if(RSP_OK == dwError)
		{
			unsigned short AuthType = (unsigned short)d_AuthType;
			memcpy(&m_AuthType, &AuthType, sizeof(AuthType)); // 단말기가 지원하는 인증 타입
		}

		memset(&UserInfo, 0, sizeof(PK_USER_INFO));
		ExtraLen += MakeUserInfo(UserID, m_TerminalID, &UserInfo);
		
		memset(ExtraData, 0, sizeof(ExtraData));
		ExtraLen += MakeUserData(UserID, &UserInfo, ExtraData);

		int nMultiPacket = 0;
#ifdef _AC7000_MULTI
		// 얼굴 데이터는 최대 ExtraData 사이즈 보다 큰경우가 있어서 별도로 보낸다.
		memset(FaceData, 0, sizeof(FaceData));
		faceLen  = MakeFaceData(UserID, &UserInfo, FaceData);
		
		int nPacketSize = (EXTRA_DATASIZE) / 2;
		if(faceLen > 0)
		{
			nMultiPacket = faceLen / nPacketSize;
			if(faceLen % nPacketSize) nMultiPacket++;
		}
#endif

		PACKET_HEADER ph;
		memset(&ph, 0x00, sizeof PACKET_HEADER);

		// 출입그룹 미지정자 출입제한 처리 ==> by kks
		if(sc.defNotAccess == 1 && !memcmp(UserInfo.AccessGroup, NONE_DEFINED, SIZE_CODE4))
		{
			ph.Start = START_MARK;
			ph.Command = CMD_SEND_USER3;
			ph.ClientID = m_ClientID;
			ph.TerminalID = m_TerminalID;
			ph.Param1 = UserID;
			ph.Param3[0] = 0x02; // User Delete
			ph.ExtraDataLen = 0;
			ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
			theApp.pSocket->SendPacket(ph);
			SetTimer(TIMER_SYNCH, SYNCH_TIMEOUT, NULL);
			return;
		}

		if(CheckValidUser(UserID, (TCHAR*)d_AccessGroup, m_TerminalID) == FALSE ||
		   (UserInfo.AuthTypeEx == 0 && UserInfo.Property.card+UserInfo.Property.finger+UserInfo.Property.password+UserInfo.Property.fpcard+UserInfo.Property_Ex.mobilekey == 0)) // 인증 수단이 없는 경우 
		{
			//m_UserCheckedIndex++;
			ph.Start = START_MARK;
			ph.Command = CMD_SEND_USER3;
			ph.ClientID = m_ClientID;
			ph.TerminalID = m_TerminalID;
			ph.Param1 = UserID;
			ph.Param3[0] = 0x02; // User Delete
			ph.ExtraDataLen = 0;
			ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
			theApp.pSocket->SendPacket(ph);
			SetTimer(TIMER_SYNCH, SYNCH_TIMEOUT, NULL);
			return;
		}


		ph.Start = START_MARK;
		ph.Command = CMD_SEND_USER3;
		ph.ClientID = m_ClientID;
		ph.TerminalID = m_TerminalID;
		ph.Param1 = UserID;
		ph.Param3[0] = 0x01; // User Insert
		ph.Param3[1] = 0x01;
		ph.Param3[5] = nMultiPacket; // Face Data 패킷 개수
		memset(ph.ErrorCode, 0x30, LEN_ERRORCODE);
		ph.ExtraDataLen = ExtraLen;
		ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
		ph.ExtraCheckSum += GetExtraCheckSum((BYTE*)&UserInfo, sizeof(PK_USER_INFO));
		ph.ExtraCheckSum += GetExtraCheckSum((BYTE*)ExtraData, ExtraLen-sizeof(PK_USER_INFO));

		BYTE exData[MAX_SOCKET_BUFFSIZE]; int exLen = 0;
		memcpy(&exData[exLen], &UserInfo, sizeof(PK_USER_INFO)); exLen += sizeof(PK_USER_INFO);
		memcpy(&exData[exLen], ExtraData, ExtraLen-sizeof(PK_USER_INFO)); exLen += (ExtraLen-sizeof(PK_USER_INFO));

		theApp.pSocket->SendPacket(ph, exData);

#ifdef _AC7000_MULTI
		int idx = 0;
		for(int i = nMultiPacket; i > 0; i --)
		{
			ph.Command = CMD_SEND_USER3_FACE;
			ph.Param2 = i - 1;
	
			if(faceLen > nPacketSize)
			{
				ph.ExtraDataLen = nPacketSize;
				faceLen = faceLen - nPacketSize;
			}
			else
			{
				ph.ExtraDataLen = faceLen;
			}
			ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
			ph.ExtraCheckSum = GetExtraCheckSum((BYTE*)&FaceData[idx], ph.ExtraDataLen);

			theApp.pSocket->SendPacket(ph, &FaceData[idx]);
			idx += ph.ExtraDataLen;
			//Sleep(100);
		}
#endif // _AC7000

		SetTimer(TIMER_SYNCH, SYNCH_TIMEOUT, NULL);
	}
	else
	{
		//m_TerminalCheckedIndex++;
		m_TerminalCheckedIndex = m_lstTerminal.GetNextCheckedItem(m_TerminalCheckedIndex+1); // From First
		if(m_TerminalCheckedIndex == -1)
		{
			EndProcessUserDownload();  // 정상종료
			return; 
		}
		m_ProcessingCount = 0;
		m_SkipCount = 0;
		m_lstTerminal.SetItemText(m_TerminalCheckedIndex, IDX_STATUS, theApp.multiLang->GetTextItem(TDS_PROCESSING));
		m_lstTerminal.SetItemState(m_TerminalCheckedIndex, LVIS_SELECTED, LVIS_SELECTED);
		m_lstTerminal.EnsureVisible(m_TerminalCheckedIndex, FALSE);

		SendUserData();
	}
}

void CSyncTerminalDlg::EndProcessUserDownload() // 사용자 다운로드 종료(정상이든 비정상이든 무조건 처리함)
{
	// 한번만 관리자에게 통보해줌
	if(fOccurErrorForFingerID)
	{
		if(!fDisplayErrorForFingerID)
		{
			SetTimer(TIMER_ERRFPID, 10, NULL); // 통신쪽 리턴해 주어야 함
			fDisplayErrorForFingerID = true;
		}
	}
}

void CSyncTerminalDlg::SendFirmwareData() 
{
	m_TerminalCheckedIndex = m_lstTerminal.GetNextCheckedItem(m_TerminalCheckedIndex+1); // From First
	if(m_TerminalCheckedIndex == -1)
	{
		if(fp) fclose(fp);
		fp = NULL;
		return;
	}
	
	m_TerminalID = atoi(m_lstTerminal.GetItemText(m_TerminalCheckedIndex, IDX_ID));
	PACKET_HEADER ph;
	memset(&ph, 0x00, LEN_HEADER);
	ph.Start = START_MARK;
	ph.Command = CMD_SEND_FW;
	ph.ClientID = m_ClientID;
	ph.TerminalID = m_TerminalID;
	ph.Param1 = m_ProcessCount;
	ph.Param2 = m_FileSize;
	ph.Param3[0] = 0x01; // Start
	ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
	theApp.pSocket->SendPacket(ph);

	m_lstTerminal.SetItemText(m_TerminalCheckedIndex, IDX_STATUS, theApp.multiLang->GetTextItem(TDS_PROCESSING));
	m_lstTerminal.SetItemState(m_TerminalCheckedIndex, LVIS_SELECTED, LVIS_SELECTED);
	m_lstTerminal.EnsureVisible(m_TerminalCheckedIndex, FALSE);

	SetTimer(TIMER_SYNCH, SYNCH_TIMEOUT, NULL);
}

void CSyncTerminalDlg::SendUserFileData()
{
	m_TerminalCheckedIndex = m_lstTerminal.GetNextCheckedItem(m_TerminalCheckedIndex+1); // From First
	if(m_TerminalCheckedIndex == -1) return;
	
	m_TerminalID = atoi(m_lstTerminal.GetItemText(m_TerminalCheckedIndex, IDX_ID));
	PACKET_HEADER ph;
	memset(&ph, 0x00, LEN_HEADER);
	ph.Start = START_MARK;
	ph.Command = CMD_USER_FILE_DOWNLOAD;
	ph.ClientID = m_ClientID;
	ph.TerminalID = m_TerminalID;
	ph.Param1 = m_ProcessCount;
	ph.Param2 = m_FileSize;
	ph.Param3[0] = 0x01; // Start
	ph.ExtraDataLen = 20; // type(4)+filename(15)+NULL(1)
	BYTE	extData[20]={0,};
	memcpy(&extData[0], &m_nFileType, 4);
	memcpy(&extData[4], m_szFileName, SIZE_FILENAME); // 15
	ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
	ph.ExtraCheckSum = GetExtraCheckSum(extData, ph.ExtraDataLen);
	ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
	theApp.pSocket->SendPacket(ph, extData);

	m_lstTerminal.SetItemText(m_TerminalCheckedIndex, IDX_STATUS, theApp.multiLang->GetTextItem(TDS_PROCESSING));
	m_lstTerminal.SetItemState(m_TerminalCheckedIndex, LVIS_SELECTED, LVIS_SELECTED);
	m_lstTerminal.EnsureVisible(m_TerminalCheckedIndex, FALSE);

	SetTimer(TIMER_SYNCH, SYNCH_TIMEOUT, NULL);
}

void CSyncTerminalDlg::SendWiegandFormat() 
{
	m_TerminalCheckedIndex = m_lstTerminal.GetNextCheckedItem(m_TerminalCheckedIndex+1); // From First
	if(m_TerminalCheckedIndex == -1)
	{
		if(fp) fclose(fp);
		fp = NULL;
		return;
	}
	
	m_TerminalID = atoi(m_lstTerminal.GetItemText(m_TerminalCheckedIndex, IDX_ID));
	PACKET_HEADER ph;
	memcpy(&ph, m_pHeader, LEN_HEADER);
	ph.TerminalID = m_TerminalID; // 단말기 ID만 설정
	ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph); // ReCalculate Header CheckSum
	theApp.pSocket->SendPacket(ph, m_pExtraData);
	
	m_lstTerminal.SetItemText(m_TerminalCheckedIndex, IDX_STATUS, theApp.multiLang->GetTextItem(TDS_PROCESSING));
	m_lstTerminal.SetItemState(m_TerminalCheckedIndex, LVIS_SELECTED, LVIS_SELECTED);
	m_lstTerminal.EnsureVisible(m_TerminalCheckedIndex, FALSE);

	SetTimer(TIMER_SYNCH, SYNCH_TIMEOUT, NULL);
}

BOOL CSyncTerminalDlg::IsAdmin(long TerminalID, long UserID)
{
	char szQuery[1025];
	long d_Id = 0;
	DWORD dwLen;

	sprintf(szQuery, "where L_TID = %d and L_UID = %d", TerminalID, UserID);
	DWORD dwError = theApp.udb.dbRecordRead("iTerminalAdmin", 1, szQuery,
		"L_UID", COL_LONG, &d_Id, sizeof LONG, &dwLen);
	
	if(RSP_OK == dwError)
	{
		return TRUE;
	}
	return FALSE;
}

/*
void CSyncTerminalDlg::ConvertDateLimit(BYTE* pDate, BYTE* pDateLimit)
{
	char	szTemp[5]={0};
	short	Year;
	memcpy(szTemp, &pDateLimit[0], 4);
	Year = atoi(szTemp);
	memcpy(pDate, &Year, 2);
	memcpy(szTemp, &pDateLimit[4], 2); szTemp[2] = 0;
	pDate[2] = atoi(szTemp);
	memcpy(szTemp, &pDateLimit[6], 2); szTemp[2] = 0;
	pDate[3] = atoi(szTemp);
}


void CSyncTerminalDlg::ConvertTimeInfo(char* pszTime, BYTE* pTarget)
{
	char	szTemp[5]={0};
	short	start, end;

	memcpy(szTemp, &pszTime[0], 4); szTemp[4] = 0;
	start = atoi(szTemp);
	memcpy(szTemp, &pszTime[4], 4); szTemp[4] = 0;
	end = atoi(szTemp);

	memcpy(pTarget, &start, 2);
	memcpy(&pTarget[2], &end, 2);
}
*/

void CSyncTerminalDlg::ConvertHoliday(char* pszDate, BYTE* pTarget)
{
	char	szTemp[5]={0};
	short	holiday;

	memcpy(szTemp, pszDate, 4);
	holiday = atoi(szTemp);
	memcpy(pTarget, &holiday, 2);
}

int CSyncTerminalDlg::MakeUserInfo(long UserID, long TerminalID, PK_USER_INFO* pUserInfo)
{
	char	szQuery[1025];
	DWORD	dwLen;

	memset(d_Name, 0x00, sizeof(d_Name));
	memset(d_Unique, 0x00, sizeof(d_Unique));
	memset(d_Password, 0x00, sizeof(d_Password));
	memset(d_DuressFinger, 0x00, sizeof(d_DuressFinger)); l_DuressFinger = 0;

	d_blacklist = 0;
	d_exceptpassback = 0;
	sprintf(szQuery, "where L_Id = %d", UserID);

	DWORD dwError = theApp.udb.dbRecordRead("tUser", 14, szQuery,		
		"C_Name", COL_VCHAR, d_Name, sizeof d_Name, &dwLen,
		"C_Unique", COL_VCHAR, d_Unique, sizeof d_Unique, &dwLen,
		"L_OptDateLimit", COL_LONG, &d_OptDateLimit, sizeof LONG, &dwLen,
		"C_DateLimit", COL_CHAR, d_DateLimit, sizeof d_DateLimit, &dwLen,
		"L_AuthValue", COL_LONG, &d_AuthValue, sizeof LONG, &dwLen,
		"C_Password", COL_VCHAR, d_Password, sizeof d_Password, &dwLen,
		"L_Identify", COL_LONG, &d_Identify, sizeof LONG, &dwLen,
		"L_VerifyLevel", COL_LONG, &d_VerifyLevel, sizeof LONG, &dwLen,
		"C_AccessGroup", COL_CHAR, d_AccessGroup, sizeof d_AccessGroup, &dwLen,
		"L_Blacklist", COL_LONG, &d_blacklist, sizeof LONG, &dwLen,
		"L_ExceptPassback", COL_LONG, &d_exceptpassback, sizeof LONG, &dwLen,
		"L_Partition", COL_LONG, &d_Partition, sizeof LONG, &dwLen,
		"L_FaceIdentify", COL_LONG, &d_Face1toN, sizeof LONG, &dwLen,
		"B_DuressFinger", COL_LVBINARY, d_DuressFinger, sizeof(d_DuressFinger), &l_DuressFinger);

	if(RSP_OK == dwError)
	{
		pUserInfo->UserID = UserID;
		pUserInfo->Property.admin = IsAdmin(TerminalID, UserID);

		BYTE data[2];
		USER_PROPERTY up;
		USER_PROPERTY_EX up_ex;
		memset(&data, 0x00, sizeof(data));
		memset(&up, 0x00, sizeof(up));
		memset(&up_ex, 0x00, sizeof(up_ex));

		memcpy(&data, &d_AuthValue, sizeof(data));
		memcpy(&up, &data[0], sizeof(USER_PROPERTY));
		memcpy(&up_ex, &data[1], sizeof(USER_PROPERTY_EX));

		pUserInfo->Property.card = up.card;
		pUserInfo->Property.finger = up.finger;
		pUserInfo->Property.fpcard = up.fpcard;
		pUserInfo->Property.identify = up.identify;
		pUserInfo->Property.operation = up.operation;
		pUserInfo->Property.password = up.password;
		pUserInfo->Property_Ex.face = up_ex.face;
		pUserInfo->Property_Ex.iris = up_ex.iris;
		pUserInfo->Property_Ex.mobilekey = up_ex.mobilekey;		



#ifdef _AC7000

		BYTE bProperty, bPropertyEx;
		memcpy(&bProperty, &pUserInfo->Property, sizeof(BYTE));
		memcpy(&bPropertyEx, &pUserInfo->Property_Ex, sizeof(BYTE));

		if( bPropertyEx == 1)	//얼굴인증수단만 설정되어 있다면(기존 AC7000 방식)
		{
			//admin, Identify 정보를 없애기 위함.
			bProperty = bProperty << 2;
			bProperty = bProperty >> 2;

			BYTE data[2];
			memset(&data, 0x00, sizeof(data));
			memcpy(&data[0], &bProperty, sizeof(BYTE));
			memcpy(&data[1], &bPropertyEx, sizeof(BYTE));
			long nAuthValue;
			nAuthValue = data[0];
			nAuthValue += data[1] << 8;			
	
			pUserInfo->AuthTypeEx = GetUserPropertyFromAuthTypeEx2(nAuthValue) + 1;
			GetUserPropertyFromAuthTypeEx(pUserInfo);
		}	
		else
		{
			pUserInfo->AuthTypeEx = 0;
		}

#endif	//_AC7000

		pUserInfo->SecuLevel.verify = d_VerifyLevel;
		pUserInfo->OptDateLimit = d_OptDateLimit;
		pUserInfo->Property.identify = d_Identify;
		pUserInfo->AccessFlag.Face1toN = d_Face1toN; // 2014.8.28 이재우 추가
		ConvertDateLimit(pUserInfo->StartDate, (BYTE*)&d_DateLimit[0]);
		ConvertDateLimit(pUserInfo->EndDate, (BYTE*)&d_DateLimit[8]);
		memcpy(pUserInfo->AccessGroup, d_AccessGroup, SIZE_CODE4);
		memcpy(pUserInfo->UserName, d_Name, SIZE_TUSERNAME);
		memcpy(pUserInfo->Unique, d_Unique, SIZE_UNIQUEID);
		memcpy(pUserInfo->Password, d_Password, SIZE_PASSWORD);
		if(sc.blacklist && d_blacklist == 1)
			pUserInfo->AccessFlag.blacklist = 1; // blacklist
		else
			pUserInfo->AccessFlag.blacklist = 0; //  일반
		if(d_exceptpassback == 1) pUserInfo->AccessFlag.exceptpassback = 1; // Except Passback Flag
		else pUserInfo->AccessFlag.exceptpassback = 0;

		pUserInfo->Partition = d_Partition;
	}
	return sizeof(PK_USER_INFO);
}

int CSyncTerminalDlg::MakeFaceData(long UserID, PK_USER_INFO* pUserInfo, BYTE* pFaceData)
{
	if(m_AuthType.Face == 0) 
	{
#if 1	//hwang: 20150727 ==> 단말기가 얼굴인증을 지원하지 않으면서 해당사용자의 인증수단이 확장인증수단(얼구포함)만 설정되어 있다면 단말기에 전송을 하지 않는다.
		if( (pUserInfo->Property_Ex.face == 1) && (pUserInfo->Property.finger == 0 && 
											 pUserInfo->Property.card == 0 &&
											 pUserInfo->Property.password == 0 &&
											 pUserInfo->Property.fpcard == 0 &&
											 pUserInfo->Property.cardid == 0) )
		{
			pUserInfo->AuthTypeEx = 0;
		}
#else
		pUserInfo->AuthTypeEx = 0;	
#endif
		return 0; // 얼굴인식 지원하지 않는 단말기
	}

	char    szQuery[1024];
	DWORD	dwError=0;
	DWORD	dwExtraLen=0;
	DWORD   dwLen=0, dwFaceLen=0;
	SHORT	sLen=0;

	// 얼굴 데이터 가져오기
	sprintf(szQuery, "WHERE L_UID = %d", UserID);
	dwError = theApp.udb.dbRecordRead("iUserFace", 1, szQuery, "B_Face", COL_LVBINARY, d_Face, sizeof d_Face, &dwFaceLen);
	
	if(RSP_OK == dwError && dwFaceLen > 0/* && pUserInfo->AuthTypeEx > 13*/)
	{
		int pos = 0;
		int FaceNumber = 0;
		int TotalLen = 0;
		int FaceType = 0;

		// FACE_DATA 구조체 참고 
		memcpy(&TotalLen, &d_Face[pos], 4); pos += 4; // total data length
		memcpy(&FaceType, &d_Face[pos], 4); pos += 4; // Face Type skip
		memcpy(&FaceNumber, &d_Face[pos], 4); pos += 4;

		for(int i = 0; i < FaceNumber; i ++)
		{
			pFaceData[dwExtraLen] = 0x08;							dwExtraLen += 1;	
			long DataLen;
			memcpy(&DataLen, &d_Face[pos], 4); pos += 4;
			sLen = DataLen;
			memcpy(&pFaceData[dwExtraLen], &sLen, 2); dwExtraLen += 2;
			pos += 4; // skip reserved area
			memcpy(&pFaceData[dwExtraLen], &d_Face[pos], DataLen); dwExtraLen += DataLen;
			pos += DataLen;
		}
	}

	return dwExtraLen;

}

int CSyncTerminalDlg::MakeUserData(long UserID, PK_USER_INFO* pUserInfo, BYTE* pExtraData)
{
	char	szQuery[1025];
	DWORD	dwError=0;
	DWORD	dwExtraLen=0;
	DWORD   dwLen=0, dwFingerLen=0, dwFaceLen=0;
	SHORT	sLen=0;
	UCBioAPI_FIR_TEXTENCODE	TextFIR;
	UCBioAPI_INPUT_FIR InputFIR;
	UCBioAPI_EXPORT_DATA ExportData;

	// 얼굴 데이터 가져오기
/*
#ifdef _AC7000
	#ifndef _AC7000_MULTI
		sprintf(szQuery, "WHERE L_UID = %d", UserID);
		dwError = theApp.udb.dbRecordRead("iUserFace", 1, szQuery,
			"B_Face", COL_LVBINARY, d_Face, sizeof d_Face, &dwFaceLen);
		if(RSP_OK == dwError && dwFaceLen > 0 && pUserInfo->AuthTypeEx > 13)
		{
			int pos = 0;
			int FaceNumber = 0;
			int TotalLen = 0;
			int FaceType = 0;

			// FACE_DATA 구조체 참고 
			memcpy(&TotalLen, &d_Face[pos], 4); pos += 4; // total data length
			memcpy(&FaceType, &d_Face[pos], 4); pos += 4; // Face Type skip
			memcpy(&FaceNumber, &d_Face[pos], 4); pos += 4;

			for(int i = 0; i < FaceNumber; i ++)
			{
				pExtraData[dwExtraLen] = 0x08;							dwExtraLen += 1;	
				long DataLen;
				memcpy(&DataLen, &d_Face[pos], 4); pos += 4;
				sLen = DataLen;
				memcpy(&pExtraData[dwExtraLen], &sLen, 2); dwExtraLen += 2;
				pos += 4; // skip reserved area
				memcpy(&pExtraData[dwExtraLen], &d_Face[pos], DataLen); dwExtraLen += DataLen;
				pos += DataLen;
			}
		}
	#endif
#endif
*/
	if(pUserInfo->Property.finger == TRUE)
	{
		sprintf(szQuery, "WHERE L_UID = %d", UserID);
		dwError = theApp.udb.dbRecordRead("iUserFinger", 2, szQuery,
			"L_IsWideChar", COL_LONG, &d_IsWideChar, sizeof LONG, &dwLen,
			"B_TextFIR", COL_LVBINARY, d_Finger, sizeof d_Finger, &dwFingerLen);

		if(RSP_OK == dwError && dwFingerLen > 0)
		{
			// 지문
			TextFIR.IsWideChar = d_IsWideChar;
			TextFIR.TextFIR = (char*)d_Finger;

			InputFIR.Form = UCBioAPI_FIR_FORM_TEXTENCODE;
			InputFIR.InputFIR.TextFIR = &TextFIR;
			DWORD dwRet;
			if(sc.TemplateFormat == UCBioAPI_TEMPLATE_FORMAT_UNION400) // UNION type (400)
				dwRet = UCBioAPI_FIRToTemplate(sc.hUCBioAPI, &InputFIR, &ExportData, UCBioAPI_TEMPLATE_TYPE_SIZE400);
			else if(sc.TemplateFormat == UCBioAPI_TEMPLATE_FORMAT_ISO500) // ISO Standard (500)
				dwRet = UCBioAPI_FIRToTemplate(sc.hUCBioAPI, &InputFIR, &ExportData, UCBioAPI_TEMPLATE_TYPE_SIZE500);
			else if(sc.TemplateFormat == UCBioAPI_TEMPLATE_FORMAT_ISO600) // ISO Extend (600)
				dwRet = UCBioAPI_FIRToTemplate(sc.hUCBioAPI, &InputFIR, &ExportData, UCBioAPI_TEMPLATE_TYPE_SIZE600);
			else  // 기본 UNION Type
				dwRet = UCBioAPI_FIRToTemplate(sc.hUCBioAPI, &InputFIR, &ExportData, UCBioAPI_TEMPLATE_TYPE_SIZE400);

			// 존재하는 손가락에 +1, 내려갈 손가락에 +1; 도합2가 되면 내려감, 1이면 존재하되 내려가지 않는 손가락
			char fpDown[10] = {0,}; // 손가락별 값([0]:오른엄지, [1]:오른검지..[4]오른소지, [5]왼엄지, [6]:왼검지..[9]:왼소지)
			int i;
			for(i=0; i<ExportData.FingerNum; i++)
			{
				if(ExportData.FingerInfo[i].FingerID > UCBioAPI_FINGER_ID_UNKNOWN && ExportData.FingerInfo[i].FingerID < UCBioAPI_FINGER_ID_MAX)
					fpDown[ExportData.FingerInfo[i].FingerID-1] = 1; //Finger ID ==> 1 ~ 10까지 가짐
				else
				{
					fOccurErrorForFingerID = true;
					message_output("Finger ID Error.!!!!(MakeUserData)", UserID);
				}
			}

			long fpCount = 0, fpIdx;
			for(i=0; i<10; i++)
			{
				fpIdx = sc.fingerOrder[i]-'0';
				if(fpIdx < 0 || fpIdx > 9) break;
				if(fpDown[fpIdx] == 1)  // 손가락 존재함
				{
					fpDown[fpIdx] ++;
					fpCount++;
					if(fpCount == sc.downFpNum) break;
				}
			}
			
			for(i =0; i < ExportData.FingerNum; i ++)
			{
				if(fpDown[ExportData.FingerInfo[i].FingerID-1] < 2) continue; // 다운로드 대상이 아님
				if(ExportData.FingerInfo[i].FingerID < UCBioAPI_FINGER_ID_RIGHT_THUMB || ExportData.FingerInfo[i].FingerID > UCBioAPI_FINGER_ID_LEFT_LITTLE) continue; // 1~10 범위 밖의 값은 skip

				pExtraData[dwExtraLen] = 1;							dwExtraLen += 1;
				sLen = ExportData.FingerInfo[i].TemplateInfo->Length*ExportData.SamplesPerFinger;
				memcpy(&pExtraData[dwExtraLen], &sLen, 2);			dwExtraLen += 2;
				memcpy(&pExtraData[dwExtraLen], ExportData.FingerInfo[i].TemplateInfo[0].Data, ExportData.FingerInfo[i].TemplateInfo[0].Length);	dwExtraLen += ExportData.FingerInfo[i].TemplateInfo[0].Length;
				memcpy(&pExtraData[dwExtraLen], ExportData.FingerInfo[i].TemplateInfo[1].Data, ExportData.FingerInfo[i].TemplateInfo[1].Length);	dwExtraLen += ExportData.FingerInfo[i].TemplateInfo[1].Length;

				// 지문정보자료(6)추가하여 보냄(V-Terminal에서만 사용함)
				pExtraData[dwExtraLen] = 6;							dwExtraLen += 1;
				sLen = ExportData.FingerInfo[i].TemplateInfo->Length*ExportData.SamplesPerFinger + 4;
				memcpy(&pExtraData[dwExtraLen], &sLen, 2);			dwExtraLen += 2;
				pExtraData[dwExtraLen] = sc.TemplateFormat;			dwExtraLen += 1;		// 지문타입
				pExtraData[dwExtraLen] = ExportData.FingerInfo[i].FingerID;	dwExtraLen += 1; // 손가락종류
				pExtraData[dwExtraLen] = d_DuressFinger[ExportData.FingerInfo[i].FingerID-1]; dwExtraLen += 1; //Duress Finger
				pExtraData[dwExtraLen] = 0;							dwExtraLen += 1; //Dummy
				memcpy(&pExtraData[dwExtraLen], ExportData.FingerInfo[i].TemplateInfo[0].Data, ExportData.FingerInfo[i].TemplateInfo[0].Length);	dwExtraLen += ExportData.FingerInfo[i].TemplateInfo[0].Length;
				memcpy(&pExtraData[dwExtraLen], ExportData.FingerInfo[i].TemplateInfo[1].Data, ExportData.FingerInfo[i].TemplateInfo[1].Length);	dwExtraLen += ExportData.FingerInfo[i].TemplateInfo[1].Length;

#ifdef _DEBUG
				FILE* fp;
				fp = fopen("d:\\Enroll_1.min", "wb");
				if(fp) 
				{
					fwrite(ExportData.FingerInfo[i].TemplateInfo[0].Data, 1, ExportData.FingerInfo[i].TemplateInfo[0].Length,fp); 
					fclose(fp);
				}
				fp = fopen("d:\\Enroll_2.min", "wb");
				if(fp)
				{
					fwrite(ExportData.FingerInfo[i].TemplateInfo[1].Data, 1, ExportData.FingerInfo[i].TemplateInfo[1].Length,fp);
					fclose(fp);
				}
#endif
			}

			dwRet = UCBioAPI_FreeExportData(&ExportData);
			//free(TextFIR.TextFIR);
		}
	}

	if(pUserInfo->Property.card == TRUE || pUserInfo->Property.cardid == TRUE || pUserInfo->Property.fpcard)
	{
		sprintf(szQuery, "WHERE L_UID = %d", UserID);
		dwError = theApp.udb.dbFetchRead("iUserCard", 1, szQuery,
			"C_CardNum", COL_CHAR, d_Card, sizeof d_Card, &dwLen);

		if(RSP_OK == dwError)
		{
			memset(d_Card, 0, sizeof(d_Card));
			while(theApp.udb.dbFetchGet() == RSP_OK)
			{
				pExtraData[dwExtraLen] = 0x02;						dwExtraLen += 1;
				sLen = SIZE_CARDNUM; // Card 길이는 고정 24바이트 사용. 절대 수정 금지. AC6000 버그로 인해 수정됨. 이재우
				memcpy(&pExtraData[dwExtraLen], &sLen, 2);			dwExtraLen += 2;
				memcpy(&pExtraData[dwExtraLen], d_Card, sLen);		dwExtraLen += sLen;
				memset(d_Card, 0, sizeof(d_Card));
			}
		}
		theApp.udb.dbFetchEnd();
	}
	// 등록 사진 데이타 생성
	memset(d_picture, 0, sizeof(d_picture)); l_picture = 0;
	sprintf(szQuery, "WHERE L_UID = %d", UserID);
	dwError = theApp.udb.dbRecordRead("iUserPicture", 1, szQuery,
		"B_Picture", COL_LVBINARY, d_picture, sizeof d_picture, &l_picture);

	if(RSP_OK == dwError)
	{
		if(l_picture)
		{
			pExtraData[dwExtraLen] = 0x03;						dwExtraLen += 1;
			sLen = l_picture;
			memcpy(&pExtraData[dwExtraLen], &sLen, 2);			dwExtraLen += 2;
			memcpy(&pExtraData[dwExtraLen], d_picture, sLen);	dwExtraLen += sLen;
			memset(d_picture, 0, sizeof(d_picture));
		}
	}

	char d_usermsg[SIZE_MESSAGE+1] = {0,}; 
	// User Message 생성 ==> by kks
	sprintf(szQuery, "WHERE L_ID = %d", UserID);
	BYTE retVal = theApp.udb.dbRecordRead("tUser", 1, szQuery,
			"C_UserMessage", COL_VCHAR, d_usermsg, sizeof(d_usermsg), &dwLen);
	if(retVal == RSP_OK && strlen(d_usermsg) > 0)
	{
		pExtraData[dwExtraLen] = 0x04;						dwExtraLen += 1; // UserMessage
		sLen = strlen(d_usermsg) + 1; // Null 포함
		memcpy(&pExtraData[dwExtraLen], &sLen, 2);			dwExtraLen += 2;
		memcpy(&pExtraData[dwExtraLen], d_usermsg, sLen);	dwExtraLen += sLen;
	}

	long	d_voipused;						long l_voipused;
	long	d_dooropen;						long l_dooropen;
	long	d_autoanswer;					long l_autoanswer;
	long	d_enablemeta[2];				long l_enablemeta[2];	
	long	d_ringcount[2];					long l_ringcount[2];	
	char	d_loginid[2][20];					long l_loginid[2];	
	char	d_sipaddr[2][36];					long l_sipaddr[2];	
	char	d_post[SIZE_DEPTNAME] = {0,};				long l_post;
	char	d_code[SIZE_DEPTNAME] = {0,};				long l_code;
	
	memset(d_loginid[0], 0, sizeof(d_loginid[0]));
	memset(d_loginid[1], 0, sizeof(d_loginid[1]));
	memset(d_sipaddr[0], 0, sizeof(d_loginid[0]));
	memset(d_sipaddr[1], 0, sizeof(d_loginid[1]));
	memset(d_post, 0, sizeof(d_post));

	sprintf(szQuery, "WHERE a.L_ID = %d and a.L_ID = b.L_UID and b.C_Post = c.c_code", UserID);
	retVal = theApp.udb.dbRecordRead("tUser a, tEmploye b, cPost c", 13, szQuery,
			"a.L_VOIPUsed", COL_LONG, &d_voipused, sizeof(d_voipused), &l_voipused,
			"a.L_DoorOpen", COL_LONG, &d_dooropen, sizeof(d_dooropen), &l_dooropen,
			"a.L_AutoAnswer", COL_LONG, &d_autoanswer, sizeof(d_autoanswer), &l_autoanswer,
			"a.L_EnableMeta1", COL_LONG, &d_enablemeta[0], sizeof(d_enablemeta[0]), &l_enablemeta[0],
			"a.L_RingCount1", COL_LONG, &d_ringcount[0], sizeof(d_ringcount[0]), &l_ringcount[0],
			"a.C_LoginID1", COL_VCHAR, d_loginid[0], sizeof(d_loginid[0]), &l_loginid[0],
			"a.C_SipAddr1", COL_VCHAR, d_sipaddr[0], sizeof(d_sipaddr[0]), &l_sipaddr[0],
			"a.L_EnableMeta2", COL_LONG, &d_enablemeta[1], sizeof(LONG), &l_enablemeta[1],
			"a.L_RingCount2", COL_LONG, &d_ringcount[1], sizeof(LONG), &l_ringcount[1],
			"a.C_LoginID2", COL_VCHAR, d_loginid[1], sizeof(d_loginid[1]), &l_loginid[1],
			"a.C_SipAddr2", COL_VCHAR, d_sipaddr[1], sizeof(d_sipaddr[1]), &l_sipaddr[1],
			"c.c_name", COL_VCHAR, d_post, sizeof(d_post), &l_post,
			"c.c_code", COL_VCHAR, d_code, sizeof(d_code), &l_code);	
	
	if(retVal == RSP_ERROR)
	{
		message_output(theApp.udb.ErrorString("[R:tUser] Fail to get download VoipInfo.!!!"));
	}
	else
	{
		
		VOIPDATA_USER_DATA voipdata_user_data;
		voipdata_user_data.header.version[0] = 0;
		voipdata_user_data.header.version[1] = 1;

		voipdata_user_data.header.size = sizeof(VOIPDATA_USER_INFO);
		voipdata_user_data.user_info.Property.permission = NULL;

		int nLen = sizeof(VOIPDATA_USER_DATA);

		//permission
		if(d_voipused > 0)
			voipdata_user_data.user_info.Property.permission |= VOIPDATA_PERMISSION_FLAG_ENABLE;
		if(d_autoanswer > 0)
			voipdata_user_data.user_info.Property.permission |= VOIPDATA_PERMISSION_FLAG_AUTOANSWER;
		if(d_dooropen > 0)
			voipdata_user_data.user_info.Property.permission |= VOIPDATA_PERMISSION_FLAG_DOOROPEN;
		//Reserved
		memset(voipdata_user_data.user_info.Property.reserved, 0x00, sizeof(voipdata_user_data.user_info.Property.reserved));
		
		//department name
		memset(voipdata_user_data.user_info.Property.department, 0x00, SIZE_DEPTNAME);
		memcpy(&voipdata_user_data.user_info.Property.department, &d_post, SIZE_DEPTNAME);

		/*
		for(int j = 0; j < 4; j++)
		{		
			voipdata_user_data.user_info.Property.department_code[j] = d_code[j];
		}
		*/
		memcpy(voipdata_user_data.user_info.Property.department_code, d_code, SIZE_CODE4);
				
		for(int i = 0; i < 2; i++)
		{
			//meta
			memset(voipdata_user_data.user_info.Addr[i].meta, 0, sizeof(voipdata_user_data.user_info.Addr[i].meta));
			if(d_enablemeta[i] > 0)
				voipdata_user_data.user_info.Addr[i].meta[0] = 0;
			if(d_ringcount[i] > 0)
				voipdata_user_data.user_info.Addr[i].meta[1] = d_ringcount[i];
			//login id 1
			memset(voipdata_user_data.user_info.Addr[i].logon_id, 0, sizeof(voipdata_user_data.user_info.Addr[i].logon_id));
			if(strlen(d_loginid[i]) > 0)
				memcpy(&voipdata_user_data.user_info.Addr[i].logon_id, d_loginid[i], strlen(d_loginid[i]));

			//sip addr
			memset(voipdata_user_data.user_info.Addr[i].sip_addr, 0, sizeof(voipdata_user_data.user_info.Addr[i].sip_addr));
			if(strlen(d_sipaddr[i]) > 0)
				memcpy(&voipdata_user_data.user_info.Addr[i].sip_addr, d_sipaddr[i], strlen(d_sipaddr[i]));
		}
		
		pExtraData[dwExtraLen] = 0x07;									dwExtraLen += 1;		
		memcpy(&pExtraData[dwExtraLen], &nLen, 2);						dwExtraLen += 2;
		memcpy(&pExtraData[dwExtraLen], &voipdata_user_data, nLen);		dwExtraLen += nLen;
	}

	//Mobile Key	
	char	d_countrycode[SIZE_COUNTRYCODE + 1] = {0,};			long l_countrycode;	
	char	d_mobilephone[SIZE_MOBILEPHONE + 1] = {0,};			long l_mobilephone;
	long    d_issuecount = 0;									long l_issuecount;
 	byte	d_uuid[SIZE_UUID] = {0,};							long l_uuid;

	sprintf(szQuery, "On (a.L_ID = b.L_UID) where a.L_ID = %d", UserID);
	retVal = theApp.udb.dbRecordRead("tUser a left outer join iUserMobilekey b", 4, szQuery,
		"b.C_CountryCode", COL_VCHAR, d_countrycode, sizeof(d_countrycode), &l_countrycode,						
		"b.L_IssueCount", COL_LONG, &d_issuecount, sizeof(d_issuecount), &l_issuecount,
		"b.C_MobilePhone", COL_VCHAR, d_mobilephone, sizeof(d_mobilephone), &l_mobilephone,
		"b.B_UUID", COL_LVBINARY, d_uuid, sizeof(d_uuid), &l_uuid);
	
	if(retVal == RSP_OK)
	{
		//Mobile Key
		//			if(strlen(d_uuid) > 0)
		if(d_uuid != NULL)
		{	
			int nLen;
			PK_MKEY_INFO pkMobilekeyInfo;
			memset(&pkMobilekeyInfo, 0x00, sizeof(pkMobilekeyInfo));
			
			memcpy(&pkMobilekeyInfo.phone_info.country_code, &d_countrycode, sizeof(pkMobilekeyInfo.phone_info.country_code));
			memcpy(&pkMobilekeyInfo.phone_info.phone_num, &d_mobilephone, sizeof(pkMobilekeyInfo.phone_info.phone_num));
			pkMobilekeyInfo.issue_count = d_issuecount;
			memcpy(&pkMobilekeyInfo.uuid, &d_uuid, sizeof(pkMobilekeyInfo.uuid));
			
			pExtraData[dwExtraLen] = 0x0B;										dwExtraLen += 1;
			nLen = sizeof(PK_MKEY_INFO);
			memcpy(&pExtraData[dwExtraLen], &nLen, 2);							dwExtraLen += 2;
			memcpy(&pExtraData[dwExtraLen], &pkMobilekeyInfo, nLen);	dwExtraLen += nLen;		
		}
	}
	else
	{
		message_output(theApp.udb.ErrorString("[R:tUser a left outer join iUserMobilekey b] Fail to get download MobileKeyInfo.!!!"));
	}

	return dwExtraLen;
}

void CSyncTerminalDlg::OnTimer(UINT nIDEvent) 
{
	// TODO: Add your message handler code here and/or call default
	if(nIDEvent == TIMER_SYNCH)
	{
		KillTimer(TIMER_SYNCH);
		PACKET_HEADER	ph;
		memset(&ph, 0x00, BLOCKHEADSIZE);
		ph.Start = START_MARK;
		ph.Command = m_SendType;
		ph.ClientID = sc.cid;
		ph.TerminalID = m_TerminalID;
		ConvertErrorCode(ERR_RESPONSE_TIMEOUT, ph.ErrorCode); // Server Response TimeOut
		ph.ExtraDataLen = 0;
		OnSocketReceive((BYTE*)&ph, BLOCKHEADSIZE);
	}	
	else if(nIDEvent == TIMER_LOG)
	{
		KillTimer(TIMER_LOG);
		
		PACKET_HEADER ph; memset(&ph, 0, sizeof(PACKET_HEADER));
		if(m_LogCount > m_LogBase)
		{
			//memset(&ph, 0x00, BLOCKHEADSIZE);
			ph.Start = START_MARK;
			ph.Command = CMD_NOTIFY_ACCESSLOG2;
			ph.ClientID = m_ClientID;
			ph.TerminalID = m_TerminalID;
			ph.Param1 = m_LogBase;
			if((m_LogCount - m_LogBase) > MAX_GETLOGCOUNT)
				ph.Param2 = MAX_GETLOGCOUNT;
			else
				ph.Param2 = m_LogCount - m_LogBase;
			ph.Param3[0] = 0x02;
			ph.Param3[1] = m_LogType;
			if(m_LogType == 3)
			{
				ph.ExtraDataLen = sizeof(Access_Date); // 기간데이타 적용
				ph.ExtraCheckSum = GetExtraCheckSum((BYTE*)&m_accDate, sizeof(Access_Date));
			}
			else
			{
				ph.ExtraDataLen = 0;
				ph.ExtraCheckSum = 0;
			}
			memset(ph.ErrorCode, 0x30, LEN_EXTRADATA);
			ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);

			theApp.pSocket->SendPacket(ph, &m_accDate);
		}	
	}
	else if(nIDEvent == TIMER_ERRFPID)
	{
		KillTimer(TIMER_ERRFPID);
		AfxMessageBox("Finger ID Error.!!! Please check log file.!!!");
	}
	CDialog::OnTimer(nIDEvent);
}

void CSyncTerminalDlg::SetColorButton()
{
	VERIFY(m_btnSend.Attach(IDC_BT_SEND, this, BUTTONCOLOR, BLACK, DKGRAY));
	VERIFY(m_btnClose.Attach(IDOK, this, BUTTONCOLOR, BLACK, DKGRAY));
}

HBRUSH CSyncTerminalDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

BYTE CSyncTerminalDlg::SendOptionData()
{

	int nCount = 0;
	DWORD dwError = 0, dwLen = 0;

	m_TerminalCheckedIndex = m_lstTerminal.GetNextCheckedItem(m_TerminalCheckedIndex+1); // From First
	if(m_TerminalCheckedIndex == -1)
	{
		return 1;
	}
	
	m_TerminalID = atoi(m_lstTerminal.GetItemText(m_TerminalCheckedIndex, IDX_ID));

	m_pHeader->TerminalID = m_TerminalID;
	m_pHeader->HeaderCheckSum = GetHeaderCheckSum((BYTE*)m_pHeader);
	m_pHeader->ExtraCheckSum = 0;
	m_pHeader->ExtraCheckSum += GetExtraCheckSum((BYTE*)m_pExtraData, m_pHeader->ExtraDataLen);

	theApp.pSocket->SendPacket(*m_pHeader, m_pExtraData);

	m_lstTerminal.SetItemText(m_TerminalCheckedIndex, IDX_STATUS, theApp.multiLang->GetTextItem(TDS_PROCESSING));
	m_lstTerminal.SetItemState(m_TerminalCheckedIndex, LVIS_SELECTED, LVIS_SELECTED);
	m_lstTerminal.EnsureVisible(m_TerminalCheckedIndex, FALSE);

	SetTimer(TIMER_SYNCH, SYNCH_TIMEOUT, NULL);

	return 0;
}

BYTE CSyncTerminalDlg::SendSirenData()
{

	int nCount = 0;
	DWORD dwError = 0, dwLen = 0;

	m_TerminalCheckedIndex = m_lstTerminal.GetNextCheckedItem(m_TerminalCheckedIndex+1); // From First
	if(m_TerminalCheckedIndex == -1)
	{
		return 1;
	}
	
	m_TerminalID = atoi(m_lstTerminal.GetItemText(m_TerminalCheckedIndex, IDX_ID));

	m_pHeader->TerminalID = m_TerminalID;
	m_pHeader->HeaderCheckSum = GetHeaderCheckSum((BYTE*)m_pHeader);
	m_pHeader->ExtraCheckSum = 0;
	m_pHeader->ExtraCheckSum += GetExtraCheckSum((BYTE*)m_pExtraData, m_pHeader->ExtraDataLen);
	theApp.pSocket->SendPacket(*m_pHeader, m_pExtraData);

	m_lstTerminal.SetItemText(m_TerminalCheckedIndex, IDX_STATUS, theApp.multiLang->GetTextItem(TDS_PROCESSING));
	m_lstTerminal.SetItemState(m_TerminalCheckedIndex, LVIS_SELECTED, LVIS_SELECTED);
	m_lstTerminal.EnsureVisible(m_TerminalCheckedIndex, FALSE);

	SetTimer(TIMER_SYNCH, SYNCH_TIMEOUT, NULL);

	return 0;
}

BOOL CSyncTerminalDlg::CheckValidUser(UINT UserID, TCHAR* pAccessGroup, UINT TerminalID)
{
	if(strncmp(pAccessGroup, NONE_DEFINED, SIZE_CODE4) == 0) return TRUE;
	
	BOOL bResult = FALSE;
	BYTE retVal;
	CString strQuery;
	UINT d_tid; 
	int	 l_tid;
	// 단말기 Admin 체크
	strQuery.Format("where L_UID = %d and L_TID = %d", UserID, TerminalID);
	retVal = theApp.udb.dbRecordRead("iTerminalAdmin", 1, strQuery,
		"L_TID", COL_LONG, &d_tid, sizeof(LONG), &l_tid);
	if(retVal == RSP_OK)
	{
		bResult = TRUE;
		return TRUE;
	}

	// Access Group 단말기 체크
	strQuery.Format("where a.C_Code = '%s' and a.L_Type = 1 and a.C_AccessCode = b.C_Code", pAccessGroup);
	retVal = theApp.udb.dbFetchRead("iAccessGroup a, iAccessArea b", 1, strQuery,
				"b.L_TID", COL_LONG, &d_tid, sizeof LONG, &l_tid);
	while(retVal == RSP_OK)
	{
		retVal = theApp.udb.dbFetchGet();
		if(retVal == RSP_OK)
		{
			if(TerminalID == d_tid)
			{
				bResult = TRUE;
				break;
			}
		}
	}
	retVal = theApp.udb.dbFetchEnd();

	return bResult;
}

BOOL CSyncTerminalDlg::MakeWorkingTime(long TerminalID)
{

	BOOL bResult = true;

	// 사업장 코드를 얻는다.
	CString strQuery;
	char d_Office[SIZE_OFFICE_CODE+1]={0,};
	DWORD dwLen = 0;

	strQuery.Format("where L_Id=%d", TerminalID);
	DWORD dwError = theApp.udb.dbRecordRead("tTerminal", 1, strQuery, 
		"C_Office", COL_VCHAR, d_Office, sizeof(d_Office), &dwLen);
	if(RSP_OK == dwError)
	{
		char d_WorkTime[7][9] = {0,};
		strQuery.Format("where C_Code = '%s'", d_Office);

		dwError = theApp.udb.dbRecordRead("iWorkTime", 7, strQuery,
			"C_Mon", COL_CHAR, d_WorkTime[0], sizeof(d_WorkTime[0]), &dwLen,
			"C_Tue", COL_CHAR, d_WorkTime[1], sizeof(d_WorkTime[1]), &dwLen,
			"C_Wed", COL_CHAR, d_WorkTime[2], sizeof(d_WorkTime[2]), &dwLen,
			"C_Thu", COL_CHAR, d_WorkTime[3], sizeof(d_WorkTime[3]), &dwLen,
			"C_Fri", COL_CHAR, d_WorkTime[4], sizeof(d_WorkTime[4]), &dwLen,
			"C_Sat", COL_CHAR, d_WorkTime[5], sizeof(d_WorkTime[5]), &dwLen,
			"C_Sun", COL_CHAR, d_WorkTime[6], sizeof(d_WorkTime[6]), &dwLen);

		if(RSP_OK == dwError)
		{
			for(int i = 0; i < 7; i ++)
			{
				CString strWorkTime = d_WorkTime[i];
				m_PeopleCount.WorkingTime[i].Open[0] = atoi(strWorkTime.Mid(0, 2)); 
				m_PeopleCount.WorkingTime[i].Open[1] = atoi(strWorkTime.Mid(2, 2)); 
				m_PeopleCount.WorkingTime[i].Close[0] = atoi(strWorkTime.Mid(4, 2)); 
				m_PeopleCount.WorkingTime[i].Close[1] = atoi(strWorkTime.Mid(6, 2)); 
			}
		}
		else if(dwError == RSP_ERROR)
		{
			bResult = false;
		}
	}
	strQuery.Format("where L_TID = %d", TerminalID);
	dwError = theApp.udb.dbFetchRead("iZoneInfo", 2, strQuery,
		"L_Index", COL_LONG, &d_index, sizeof LONG, &l_index,
		"L_Zone", COL_LONG, &d_zone, sizeof LONG, &l_zone);

	int nIndex = 0;
	while(dwError == RSP_OK)
	{
		dwError = theApp.udb.dbFetchGet();
		if(dwError == RSP_OK)
		{
			m_PeopleCount.ZoneID[nIndex] = (BYTE)d_zone;
			nIndex ++;
		}
		else if(dwError == RSP_ERROR)
		{
			bResult = false;
		}
	}
	theApp.udb.dbFetchEnd();
	
	return bResult;
}

void CSyncTerminalDlg::SendWorkingTime()
{
	m_TerminalCheckedIndex = m_lstTerminal.GetNextCheckedItem(m_TerminalCheckedIndex+1); // From First
	if(m_TerminalCheckedIndex == -1)
	{
		return;
	}
	m_TerminalID = atoi(m_lstTerminal.GetItemText(m_TerminalCheckedIndex, IDX_ID));

	if(TRUE == MakeWorkingTime(m_TerminalID))
	{
#ifdef _DEBUG
		m_PeopleCount.NoCountTime = 60;	// 분
#else
		m_PeopleCount.NoCountTime = 60; // 분
#endif
		PACKET_HEADER ph;
		memset(&ph, 0x00, sizeof PACKET_HEADER);
		ph.Start = START_MARK;
		ph.Command = CMD_WORKING_TIME;
		ph.ClientID = m_ClientID;
		ph.TerminalID = m_TerminalID;
		ph.Param3[0] = 0x01; // Set
		ph.Param3[1] = 0x01; // Change working time
		ph.Param3[2] = 0x01; // Change working time 		
		ph.ExtraDataLen = sizeof(PK_PEOPLE_COUNT_PARAMETER);
		ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
		ph.ExtraCheckSum = 0;
		ph.ExtraCheckSum += GetExtraCheckSum((BYTE*)&m_PeopleCount, ph.ExtraDataLen);

		theApp.pSocket->SendPacket(ph, &m_PeopleCount);

		m_lstTerminal.SetItemText(m_TerminalCheckedIndex, IDX_STATUS, theApp.multiLang->GetTextItem(TDS_PROCESSING));
		m_lstTerminal.SetItemState(m_TerminalCheckedIndex, LVIS_SELECTED, LVIS_SELECTED);
		m_lstTerminal.EnsureVisible(m_TerminalCheckedIndex, FALSE);
		SetTimer(TIMER_SYNCH, SYNCH_TIMEOUT, NULL);
	}
	else
	{
		m_lstTerminal.SetItemText(m_TerminalCheckedIndex, IDX_STATUS, theApp.multiLang->GetTextItem(TDS_FAIL));
	}

}

void CSyncTerminalDlg::SendAccessShiftSchedule()
{
	m_TerminalCheckedIndex = m_lstTerminal.GetNextCheckedItem(m_TerminalCheckedIndex+1); // From First
	if(m_TerminalCheckedIndex == -1)
	{
		return;
	}
	m_TerminalID = atoi(m_lstTerminal.GetItemText(m_TerminalCheckedIndex, IDX_ID));

	PACKET_HEADER	ph;
	memset(&ph, 0x00, LEN_HEADER);
	ph.Start = START_MARK;
	ph.Command = CMD_SEND_ACCESS_SCHEDULE;
	ph.ClientID = m_ClientID;
	ph.TerminalID = m_TerminalID;
	ph.Param1 = m_nShiftCount;
	ph.Param3[0] = 0x01; // Set
	ph.ExtraDataLen = m_nSynchLen;
	ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
	ph.ExtraCheckSum = GetExtraCheckSum(m_pSynchData, m_nSynchLen);

	theApp.pSocket->SendPacket(ph, m_pSynchData);

	m_lstTerminal.SetItemText(m_TerminalCheckedIndex, IDX_STATUS, theApp.multiLang->GetTextItem(TDS_PROCESSING));
	m_lstTerminal.SetItemState(m_TerminalCheckedIndex, LVIS_SELECTED, LVIS_SELECTED);
	m_lstTerminal.EnsureVisible(m_TerminalCheckedIndex, FALSE);
	SetTimer(TIMER_SYNCH, SYNCH_TIMEOUT, NULL);
}

void CSyncTerminalDlg::SendSetEmergency()
{
	m_TerminalCheckedIndex = m_lstTerminal.GetNextCheckedItem(m_TerminalCheckedIndex+1); // From First
	if(m_TerminalCheckedIndex == -1)
	{
		return;
	}
	m_TerminalID = atoi(m_lstTerminal.GetItemText(m_TerminalCheckedIndex, IDX_ID));

	PACKET_HEADER	ph;
	memset(&ph, 0x00, LEN_HEADER);
	ph.Start = START_MARK;
	ph.Command = CMD_SET_EMERGENCY;
	ph.ClientID = m_ClientID;
	ph.TerminalID = m_TerminalID;
	ph.Param1 = 0; // 상황 종료(모든 상황에 대해)
	ph.ExtraDataLen = 0;
	ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
	ph.ExtraCheckSum = 0;

	theApp.pSocket->SendPacket(ph);

	m_lstTerminal.SetItemText(m_TerminalCheckedIndex, IDX_STATUS, theApp.multiLang->GetTextItem(TDS_PROCESSING));
	m_lstTerminal.SetItemState(m_TerminalCheckedIndex, LVIS_SELECTED, LVIS_SELECTED);
	m_lstTerminal.EnsureVisible(m_TerminalCheckedIndex, FALSE);
	SetTimer(TIMER_SYNCH, SYNCH_TIMEOUT, NULL);
}

void CSyncTerminalDlg::SendTerminalLockControl()
{
	m_TerminalCheckedIndex = m_lstTerminal.GetNextCheckedItem(m_TerminalCheckedIndex+1); // From First
	if(m_TerminalCheckedIndex == -1)
	{
		return;
	}
	m_TerminalID = atoi(m_lstTerminal.GetItemText(m_TerminalCheckedIndex, IDX_ID));

	PACKET_HEADER	ph;
	memset(&ph, 0x00, LEN_HEADER);
	ph.Start = START_MARK;
	ph.Command = CMD_TERMINAL_LOCK_CONTROL;
	ph.ClientID = m_ClientID;
	ph.TerminalID = m_TerminalID;
	if(m_procType == 1) ph.Param3[0] = 1; // 설정
	else ph.Param3[0] = 0; // 해제
	ph.Param3[1] = 1; // Global Lock
	ph.ExtraDataLen = 0;
	ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
	ph.ExtraCheckSum = 0;

	theApp.pSocket->SendPacket(ph);

	m_lstTerminal.SetItemText(m_TerminalCheckedIndex, IDX_STATUS, theApp.multiLang->GetTextItem(TDS_PROCESSING));
	m_lstTerminal.SetItemState(m_TerminalCheckedIndex, LVIS_SELECTED, LVIS_SELECTED);
	m_lstTerminal.EnsureVisible(m_TerminalCheckedIndex, FALSE);
	SetTimer(TIMER_SYNCH, SYNCH_TIMEOUT, NULL);
}

void CSyncTerminalDlg::OnSetfocusEditFind() 
{
	// TODO: Add your control notification handler code here
	CString str;
	((CEdit*)GetDlgItem(IDC_EDIT_FIND))->GetWindowText(str);
	if(str == m_strFind) ((CEdit*)GetDlgItem(IDC_EDIT_FIND))->SetWindowText("");
}


// fDirection : 검색방향(T:순방향, F:역방향) * 기본 T
bool CSyncTerminalDlg::FindListItem(long baseIndex, bool fDirection)
{
	CString strFindKey;
	GetDlgItem(IDC_EDIT_FIND)->GetWindowText(strFindKey);
	if(strFindKey.GetLength() == 0) return true;
	strFindKey.MakeLower();

	int nFindIdx = -1;
	int nCount = m_lstTerminal.GetItemCount();
	CString strColumn;

	int i;
	if(fDirection) // 순방향
	{
		for(i = baseIndex; i < nCount; i ++)
		{
			for(int col = 1; col <= 2; col++) // ID, 이름만 체크
			{
				strColumn = m_lstTerminal.GetItemText(i, col);
				strColumn.MakeLower();
				if(strColumn.Find(strFindKey) >= 0)
				{
					nFindIdx = i;
					break;
				}
			}
			if(nFindIdx >= 0) break;
		}
	}
	else // 역방향
	{
		for(i = baseIndex; i >= 0; i --)
		{
			for(int col = 1; col <= 2; col++) // ID, 이름만 체크
			{
				strColumn = m_lstTerminal.GetItemText(i, col);
				strColumn.MakeLower();
				if(strColumn.Find(strFindKey) >= 0)
				{
					nFindIdx = i;
					break;
				}
			}
			if(nFindIdx >= 0) break;
		}
	}

	// 선택모두 해제
	for(i = 0; i< nCount; i++)
	{
		m_lstTerminal.SetItemState(i, 0, LVIS_FOCUSED);
		m_lstTerminal.SetItemState(i, 0, LVIS_SELECTED);
	}

	if(nFindIdx >= 0) // 찾는 Item이 존재함
	{
		// 해당것만 선택
		m_lstTerminal.EnsureVisible(nFindIdx, TRUE);
		m_lstTerminal.SetItemState(nFindIdx, LVIS_SELECTED, LVIS_SELECTED);
		m_lstTerminal.SetItemState(nFindIdx, LVIS_FOCUSED, LVIS_FOCUSED);
		m_lstTerminal.SetSelectionMark(nFindIdx);

		m_lstTerminal.SetFocus();
	}
	else // 찾는 Item없음
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FIND_NOMORE));
	}
	return true;
}

BOOL CSyncTerminalDlg::PreTranslateMessage(MSG* pMsg) 
{
	// TODO: Add your specialized code here and/or call the base class
	if(pMsg->message == WM_KEYDOWN)
	{
		if(pMsg->wParam == VK_F3)
		{
			long nSelectedItem;
			long nBaseIndex;
			BYTE  downShift = HIBYTE(GetKeyState(VK_SHIFT));
			if(downShift == 0) //  Key Up ==> 순방향
			{
				nSelectedItem = m_lstTerminal.GetFirstSelectedItem(false); // 역방향 최초 선택 Item
				if(nSelectedItem < 0) nBaseIndex = 0; // 처음부터
				else nBaseIndex = nSelectedItem + 1; // 마지막 선택 다음부터
				FindListItem(nBaseIndex, true);	// 마지막 선택 이후부터 순방향 찾음
			}
			else // Key Down ==> 역방향
			{
				nSelectedItem = m_lstTerminal.GetFirstSelectedItem(true); // 순방향 최초 선택 Item
				if(nSelectedItem < 0) nBaseIndex = m_lstTerminal.GetItemCount()-1; // 마지막 부터
				else nBaseIndex = nSelectedItem - 1; // 처음의 이전부터
				nSelectedItem = FindListItem(nBaseIndex, false); // 처음 선택 이전으로 역방향 찾음
			}
		}
		else if(pMsg->wParam == VK_RETURN)
		{
			if(pMsg->hwnd == GetDlgItem(IDC_EDIT_FIND)->m_hWnd)
			{
				FindListItem(0, true);	// 무조건 처음부터 순방향 찾음
				return FALSE; //
			}
			else if(pMsg->hwnd == m_lstTerminal.m_hWnd)
			{
				// 무시함
			}
		}
		else
		{
			if(pMsg->hwnd == m_lstTerminal.m_hWnd)
			{

				if( (pMsg->wParam >= 0x30 && pMsg->wParam <= 0x5A) ||	// 아스키는 전환
					(pMsg->wParam == VK_PROCESSKEY)	||					// 한글키 전환
					(pMsg->wParam >= VK_KANA && pMsg->wParam <= VK_KANJI)) // 외국키 전환(정확환지는 잘 모르겠음)
				{
					((CEdit*)GetDlgItem(IDC_EDIT_FIND))->SetWindowText("");
					((CEdit*)GetDlgItem(IDC_EDIT_FIND))->SetFocus();
					pMsg->hwnd = GetDlgItem(IDC_EDIT_FIND)->m_hWnd; // Edit로 메세지 전환시킴
				}
			}
		}
	}
	return CDialog::PreTranslateMessage(pMsg);
}

void CSyncTerminalDlg::OnBtFind() 
{
	long nSelectedItem;
	long nBaseIndex;

	nSelectedItem = m_lstTerminal.GetFirstSelectedItem(false); // 역방향 최초 선택 Item
	if(nSelectedItem < 0) nBaseIndex = 0; // 처음부터
	else nBaseIndex = nSelectedItem + 1; // 마지막 선택 다음부터
	FindListItem(nBaseIndex, true);	// 마지막 선택 이후부터 순방향 찾음
}

void CSyncTerminalDlg::OnChkLogtype() 
{
	if(m_chkLogType.GetCheck())
	{
		GetDlgItem(IDC_CHK_PERIOD)->EnableWindow(TRUE);
	}
	else
	{
		GetDlgItem(IDC_CHK_PERIOD)->EnableWindow(FALSE);
		m_chkPeriod.SetCheck(FALSE);
		OnChkPeriod();
	}
}

void CSyncTerminalDlg::OnChkPeriod() 
{
	if(m_chkPeriod.GetCheck())
	{
		GetDlgItem(IDC_DT_PERIOD1)->EnableWindow(TRUE);
		GetDlgItem(IDC_ST_FROMTO)->EnableWindow(TRUE);
		GetDlgItem(IDC_DT_PERIOD2)->EnableWindow(TRUE);
	}
	else
	{
		GetDlgItem(IDC_DT_PERIOD1)->EnableWindow(FALSE);
		GetDlgItem(IDC_ST_FROMTO)->EnableWindow(FALSE);
		GetDlgItem(IDC_DT_PERIOD2)->EnableWindow(FALSE);
	}
}


int	CSyncTerminalDlg::GetListItemWithID(long id, int col, CString &str)
{
	str = "";

	int nItem = m_lstTerminal.GetItemWithID(id);
	if(nItem >= 0)
	{
		str = m_lstTerminal.GetItemText(nItem, col);
	}
	return nItem;
}


void CSyncTerminalDlg::OnBtRetry() 
{
	// TODO: Add your control notification handler code here
	GetDlgItem(IDC_BT_RETRY)->ShowWindow(SW_HIDE);

	PACKET_HEADER ph;

	if(m_LogCount > m_LogBase)
	{
		memset(&ph, 0x00, BLOCKHEADSIZE);
		ph.Start = START_MARK;
		ph.Command = CMD_NOTIFY_ACCESSLOG2;
		ph.ClientID = m_ClientID;
		ph.TerminalID = m_TerminalID;
		ph.Param1 = m_LogBase;
		if((m_LogCount - m_LogBase) > MAX_GETLOGCOUNT)
			ph.Param2 = MAX_GETLOGCOUNT;
		else
			ph.Param2 = m_LogCount - m_LogBase;
		ph.Param3[0] = 0x02;
		ph.Param3[1] = m_LogType;
		if(m_LogType == 3)
		{
			ph.ExtraDataLen = sizeof(Access_Date); // 기간데이타 적용
			ph.ExtraCheckSum = GetExtraCheckSum((BYTE*)&m_accDate, sizeof(Access_Date));
		}
		else
		{
			ph.ExtraDataLen = 0;
			ph.ExtraCheckSum = 0;
		}
		memset(ph.ErrorCode, 0x30, LEN_EXTRADATA);
		ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);

		theApp.pSocket->SendPacket(ph, &m_accDate);

		SetTimer(TIMER_SYNCH, SYNCH_TIMEOUT, NULL);
	}		
}

void CSyncTerminalDlg::SendOrganizationData()
{
	int nCount = 0;
	DWORD dwError = 0, dwLen = 0;

	m_TerminalCheckedIndex = m_lstTerminal.GetNextCheckedItem(m_TerminalCheckedIndex+1); // From First
	if(m_TerminalCheckedIndex == -1)
	{
		return ;
	}
	
	m_TerminalID = atoi(m_lstTerminal.GetItemText(m_TerminalCheckedIndex, IDX_ID));

	m_pHeader->TerminalID = m_TerminalID;
	m_pHeader->HeaderCheckSum = GetHeaderCheckSum((BYTE*)m_pHeader);
	m_pHeader->ExtraCheckSum = 0;
	m_pHeader->ExtraCheckSum += GetExtraCheckSum((BYTE*)m_pExtraData, m_pHeader->ExtraDataLen);
	theApp.pSocket->SendPacket(*m_pHeader, m_pExtraData);

	m_lstTerminal.SetItemText(m_TerminalCheckedIndex, IDX_STATUS, theApp.multiLang->GetTextItem(TDS_PROCESSING));
	m_lstTerminal.SetItemState(m_TerminalCheckedIndex, LVIS_SELECTED, LVIS_SELECTED);
	m_lstTerminal.EnsureVisible(m_TerminalCheckedIndex, FALSE);

	SetTimer(TIMER_SYNCH, SYNCH_TIMEOUT, NULL);
}


LRESULT CSyncTerminalDlg::OnPingResult_SDS(WPARAM wParam, LPARAM lParam)
{
	char szBuffer[30] = {0,};
	long nReplayIdx = 0;
	int nFirstIdx, nLastIdx;
	LPSTR psz = (LPSTR)wParam;
	CString str, sReplay, sTid;
	str = psz;
	
	if(!str.IsEmpty())
	{		
		nFirstIdx = str.Find("time");
		nLastIdx = str.Find("ms");
		sReplay = str.Mid(nFirstIdx + 5, nLastIdx - (nFirstIdx + 5) );
		if(atoi(sReplay) <= 10)
			nReplayIdx = 4;	//4칸
		else if( atoi(sReplay) <= 20 )
			nReplayIdx = 3;
		else if( atoi(sReplay) <= 30 )
			nReplayIdx = 2;
		else if( atoi(sReplay) <= 40 )
			nReplayIdx = 1;
		else
			nReplayIdx = 0;
		sReplay += "ms";
		
		nFirstIdx = str.Find("Tid");
		sTid = str.Mid(nFirstIdx + 4);
		
		sprintf(szBuffer, "%%0%dd", sc.tidCipher);
		str.Format(szBuffer, atoi(sTid));
		
		CString strTid;
		for(int i = 0; i < m_lstTerminal.GetItemCount(); i++)
		{
			strTid = m_lstTerminal.GetItemText(i, IDX_ID);
			if(strcmp(strTid, sTid) == 0)
			{
//				m_lstTerminal.SetItem(i, IDX_PING, LVIF_IMAGE | LVIF_TEXT, sReplay, nReplayIdx, NULL, LVIS_STATEIMAGEMASK, 0);	
				break;
			}
		}
	}

	return 0;
}


void CSyncTerminalDlg::OnOK() 
{
	// TODO: Add extra validation here
	
	CDialog::OnOK();
}
