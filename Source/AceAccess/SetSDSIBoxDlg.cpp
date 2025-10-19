// SetSDSIBoxDlg.cpp : implementation file
//

#include "stdafx.h"
#include APP_HEADER_FILE
#include "SetSDSIBoxDlg.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CSetSDSIBoxDlg dialog


CSetSDSIBoxDlg::CSetSDSIBoxDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CSetSDSIBoxDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CSetSDSIBoxDlg)
		// NOTE: the ClassWizard will add member initialization here
	//}}AFX_DATA_INIT
}


void CSetSDSIBoxDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CSetSDSIBoxDlg)
	DDX_Control(pDX, IDC_ST_MSG, m_ctmsg);
	DDX_Control(pDX, IDC_CB_VOICE, m_cbVoice);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CSetSDSIBoxDlg, CDialog)
	//{{AFX_MSG_MAP(CSetSDSIBoxDlg)
	ON_MESSAGE(UM_SOCKET_RECEIVE, OnSocketReceive)
	ON_WM_CTLCOLOR()
	ON_BN_CLICKED(IDC_BT_SET_VOICE, OnBtSetVoice)
	ON_BN_CLICKED(IDC_BT_SET_S1, OnBtSetS1)
	ON_BN_CLICKED(IDC_BT_SET_RFID, OnBtSetRfid)
	ON_WM_TIMER()
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CSetSDSIBoxDlg message handlers
LRESULT CSetSDSIBoxDlg::OnSocketReceive(BYTE* rcvBuf, long rcvLen)
{
	PACKET_HEADER	bh;
	PK_SDS_IBOX_CONFIG iBox; memset(&iBox, 0, sizeof(PK_SDS_IBOX_CONFIG));
	CString strMsg;

	memcpy(&bh, (BYTE*)rcvBuf, LEN_HEADER);
	UpdateData(TRUE);

	switch(bh.Command)
	{
		case CMD_SDS_IBOX_INFO:
			KillTimer(TIMER_EVENT);
			GetDlgItem(IDC_BT_SET_VOICE)->EnableWindow(TRUE);
			memcpy(&iBox, &rcvBuf[LEN_HEADER], sizeof(PK_SDS_IBOX_CONFIG));
			if(bh.ErrorCode[0] == '0')
			{
				strMsg.Format(theApp.multiLang->GetTextItem(TDS_DONE_PROCESS));
				m_ctmsg.SetWindowText(strMsg);
			}
			else
			{
				char temp[5];
				memcpy(temp, bh.ErrorCode, 4); temp[4] = 0x00;
				strMsg.Format(theApp.multiLang->GetTextItem(TDF_ERR_PROCESS), temp);
				m_ctmsg.SetWindowText(strMsg);
				return 0;
			}

			if(bh.Param3[0] == 0x00)
			{
				// Get
				m_cbVoice.SetCurSel(atoi(iBox.KeyInfo[0].KeyValue));
			}
			else
			{
				// Set
			}
			break;
	}

	return 0;
}

BOOL CSetSDSIBoxDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	// TODO: Add extra initialization here
	theApp.m_pSocket->RegisterWnd(m_hWnd);
	
	GetDlgItem(IDC_ST_TERMINAL)->SetWindowText(m_strTerminal);
	m_cbVoice.SetCurSel(0);

	GetIBoxConfig();

	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

HBRUSH CSetSDSIBoxDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

void CSetSDSIBoxDlg::OnBtSetVoice() 
{
	// TODO: Add your control notification handler code here
	UpdateData(TRUE);
	
	PK_SDS_IBOX_CONFIG iBox; memset(&iBox, 0, sizeof(PK_SDS_IBOX_CONFIG));
	iBox.KeyInfoNum = 1;
	sprintf(iBox.KeyInfo[0].AppName, "SAMSUNG SDS");
	sprintf(iBox.KeyInfo[0].KeyName, "ALARM FLAG");
	sprintf(iBox.KeyInfo[0].KeyValue, "%d", m_cbVoice.GetCurSel());

	SetIBoxConfig(&iBox);
	GetDlgItem(IDC_BT_SET_VOICE)->EnableWindow(FALSE);
	
}

void CSetSDSIBoxDlg::OnBtSetS1() 
{
	// TODO: Add your control notification handler code here
	
}

void CSetSDSIBoxDlg::OnBtSetRfid() 
{
	// TODO: Add your control notification handler code here
	
}


void CSetSDSIBoxDlg::GetIBoxConfig(void)
{
	PK_SDS_IBOX_CONFIG iBox; memset(&iBox, 0, sizeof(PK_SDS_IBOX_CONFIG));
	iBox.KeyInfoNum = 1;
	sprintf(iBox.KeyInfo[0].AppName, "SAMSUNG SDS");
	sprintf(iBox.KeyInfo[0].KeyName, "ALARM FLAG");

	PACKET_HEADER	bh;
	memset(&bh, 0x00, LEN_HEADER);
	bh.Start = START_MARK;
	bh.Command = m_cmdType = CMD_SDS_IBOX_INFO;
	bh.ClientID = m_ClientID;
	bh.TerminalID = m_TerminalID;
	bh.Param3[0] = m_cmdPara = 0x00; // Get
	memcpy(bh.ErrorCode, "0000", 4); // Server Response TimeOut
	bh.ExtraDataLen = sizeof(PK_SDS_IBOX_CONFIG);
	bh.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&bh);
	bh.ExtraCheckSum = GetExtraCheckSum((BYTE*)&iBox, sizeof(PK_SDS_IBOX_CONFIG));
	theApp.m_pSocket->Send(&bh, LEN_HEADER);
	theApp.m_pSocket->Send(&iBox, sizeof(PK_SDS_IBOX_CONFIG));

	SetTimer(TIMER_EVENT, TRANS_TIMEOUT/2, NULL);

}

void CSetSDSIBoxDlg::SetIBoxConfig(PK_SDS_IBOX_CONFIG* pKeyInfo)
{

	PACKET_HEADER	bh;
	memset(&bh, 0x00, LEN_HEADER);
	bh.Start = START_MARK;
	bh.Command = m_cmdType = CMD_SDS_IBOX_INFO;
	bh.ClientID = m_ClientID;
	bh.TerminalID = m_TerminalID;
	bh.Param3[0] = m_cmdPara = 0x01; // Set
	memcpy(bh.ErrorCode, "0000", 4); // Server Response TimeOut
	bh.ExtraDataLen = sizeof(PK_SDS_IBOX_CONFIG);
	bh.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&bh);
	bh.ExtraCheckSum = GetExtraCheckSum((BYTE*)pKeyInfo, sizeof(PK_SDS_IBOX_CONFIG));
	
	theApp.m_pSocket->Send(&bh, LEN_HEADER);
	theApp.m_pSocket->Send(pKeyInfo, sizeof(PK_SDS_IBOX_CONFIG));

	SetTimer(TIMER_EVENT, TRANS_TIMEOUT/2, NULL);
}

void CSetSDSIBoxDlg::OnTimer(UINT nIDEvent) 
{
	// TODO: Add your message handler code here and/or call default
	if(nIDEvent == TIMER_EVENT)
	{
		KillTimer(nIDEvent);
		PACKET_HEADER	bh;
		memset(&bh, 0x00, LEN_HEADER);
		bh.Start = START_MARK;
		bh.Command = m_cmdType;
		bh.ClientID = m_ClientID;
		bh.TerminalID = m_TerminalID;
		bh.Param3[0] = m_cmdPara;
		memcpy(bh.ErrorCode, "1010", 4); // Server Response TimeOut
		bh.ExtraDataLen = 0;
		OnSocketReceive((BYTE*)&bh, LEN_HEADER);
	}	
	CDialog::OnTimer(nIDEvent);
}
