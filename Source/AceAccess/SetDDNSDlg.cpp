// SetDDNSDlg.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "SetDDNSDlg.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CSetDDNSDlg dialog


CSetDDNSDlg::CSetDDNSDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CSetDDNSDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CSetDDNSDlg)
	m_strContractNo = _T("");
	m_strUpdateTerm = _T("");
	m_strHostName = _T("");
	//}}AFX_DATA_INIT
}


void CSetDDNSDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CSetDDNSDlg)
	DDX_Control(pDX, IDC_ST_MSG, m_ctlMsg);
	DDX_Control(pDX, IDC_CH_USE, m_chkIsUse);
	DDX_Control(pDX, IDC_CB_UPDATE, m_cbUpdate);
	DDX_Text(pDX, IDC_ED_CONTRACTNO, m_strContractNo);
	DDV_MaxChars(pDX, m_strContractNo, 12);
	DDX_CBString(pDX, IDC_CB_UPDATE, m_strUpdateTerm);
	DDX_Text(pDX, IDC_ED_HOST, m_strHostName);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CSetDDNSDlg, CDialog)
	//{{AFX_MSG_MAP(CSetDDNSDlg)
	ON_BN_CLICKED(IDC_APPLY, OnApply)
	ON_MESSAGE(UM_SOCKET_RECEIVE, OnSocketReceive)
	ON_WM_TIMER()
	ON_BN_CLICKED(IDC_CH_USE, OnChUse)
	ON_WM_CTLCOLOR()
	ON_BN_CLICKED(IDC_INITIALIZE, OnInitialize)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CSetDDNSDlg message handlers
/*
	<string name="error_code_1000">알수 없는 에러입니다</string>
	<string name="error_code_1001">이미 등록된 도메인 입니다</string>
	<string name="error_code_1002">MAC 주소가 틀렸습니다</string>
	<string name="error_code_1003">DataBase Update 오류 입니다</string>
	<string name="error_code_1004">DataBase Insert 오류 입니다</string>
	<string name="error_code_1005">DataBase Read 오류 입니다</string>
	<string name="error_code_1006">IP가 유효하지 않습니다</string>
	<string name="error_code_1007">등록된 호스트 정보가 없습니다</string>
	<string name="error_code_1008">계약번호가 틀렸습니다</string>
	<string name="error_code_1009">도메인이 틀렸습니다</string>



	<string name="error_code_1000">Unknown error</string>
	<string name="error_code_1001">This domain has already been registered</string>
	<string name="error_code_1002">Wrong MAC address</string>
	<string name="error_code_1003">DataBase Update error</string>
	<string name="error_code_1004">DataBase Insert error</string>
	<string name="error_code_1005">DataBase Read error</string>
	<string name="error_code_1006">IP is not valid</string>
	<string name="error_code_1007">No registered host information</string>
	<string name="error_code_1008">Contract number is wrong</string>
	<string name="error_code_1009">Domain is wrong</string>
*/

LRESULT CSetDDNSDlg::OnSocketReceive(BYTE* rcvBuf, long rcvLen)
{
	PACKET_HEADER ph;
//	BYTE	blockData[EXTRA_DATASIZE];
	int		offset=0;
	int		blockLen=0;
	char    temp[1024]={0,};
	CString strStatus;
	
	if (rcvLen >= LEN_HEADER)
		memcpy(&ph, (BYTE*)rcvBuf, LEN_HEADER);

	PK_DDNS_CONFIG ddns;memset(&ddns, 0, sizeof(PK_DDNS_CONFIG));

	UpdateData(TRUE);

	if(ph.Command == CMD_DDNS_CONFIG)
	{
		KillTimer(1);
		if(ph.ExtraDataLen == sizeof(PK_DDNS_CONFIG))
		{
			memcpy(&ddns, &rcvBuf[LEN_HEADER], sizeof(PK_DDNS_CONFIG));
		}

		if(ph.ErrorCode[0] == '0') // 작업 성공
		{
			m_ctlMsg.SetWindowText(theApp.multiLang->GetTextItem(TDS_DONE_PROCESS));
			memcpy(temp, ddns.HostName, SIZE_HOSTNAME);
			m_strHostName = temp; memset(temp, 0, sizeof(temp));
			m_strHostName.Replace("unis", "");
			int idx = m_strHostName.Find(".unioncomm.co.kr", 0);
			if(idx > 0) m_strHostName.SetAt(idx, '\0');
			
			memcpy(temp, ddns.ContractNo, SIZE_CONTRACTNO);
			m_strContractNo = temp;
			m_chkIsUse.SetCheck(ddns.IsUse);

			if(ddns.UpdateTerm < 60)
				m_strUpdateTerm.Format("%d min", ddns.UpdateTerm);
			else
				m_strUpdateTerm.Format("%d hour", ddns.UpdateTerm / 60);
		}
		else
		{
			if(strncmp((char*)ph.ErrorCode, "1000", 4) == 0)
				m_ctlMsg.SetWindowText(theApp.multiLang->GetTextItem(TDS_UNKNOWN_ERROR));
			else if(strncmp((char*)ph.ErrorCode, "1001", 4) == 0)
				m_ctlMsg.SetWindowText(theApp.multiLang->GetTextItem(TDS_REGISTERED_DOMAIN));
			else if(strncmp((char*)ph.ErrorCode, "1002", 4) == 0)
				m_ctlMsg.SetWindowText(theApp.multiLang->GetTextItem(TDS_WRONG_MACADDR));
			else if(strncmp((char*)ph.ErrorCode, "1003", 4) == 0)
				m_ctlMsg.SetWindowText(theApp.multiLang->GetTextItem(TDS_ERR_DBUPDATE));
			else if(strncmp((char*)ph.ErrorCode, "1004", 4) == 0)
				m_ctlMsg.SetWindowText(theApp.multiLang->GetTextItem(TDS_ERR_DBINSERT));
			else if(strncmp((char*)ph.ErrorCode, "1005", 4) == 0)
				m_ctlMsg.SetWindowText(theApp.multiLang->GetTextItem(TDS_ERR_DBREAD));
			else if(strncmp((char*)ph.ErrorCode, "1006", 4) == 0)
				m_ctlMsg.SetWindowText(theApp.multiLang->GetTextItem(TDS_WRONG_IPADDR));
			else if(strncmp((char*)ph.ErrorCode, "1007", 4) == 0)
				m_ctlMsg.SetWindowText(theApp.multiLang->GetTextItem(TDS_NOREGISTERED_HOST));
			else if(strncmp((char*)ph.ErrorCode, "1008", 4) == 0)
				m_ctlMsg.SetWindowText(theApp.multiLang->GetTextItem(TDS_WRONG_CONTRACTNO));
			else if(strncmp((char*)ph.ErrorCode, "1009", 4) == 0)
				m_ctlMsg.SetWindowText(theApp.multiLang->GetTextItem(TDS_WRONG_DOMAIN));
			else if(strncmp((char*)ph.ErrorCode, "1010", 4) == 0)
			{
				CString strMsg;
				strMsg.Format(theApp.multiLang->GetTextItem(TDF_ERR_PROCESS), "1010"); // 작업중 타임아웃(Code:1010)
				m_ctlMsg.SetWindowText(strMsg);
			}
			else
				m_ctlMsg.SetWindowText(theApp.multiLang->GetTextItem(TDS_UNKNOWN_ERROR));

		}
	}

	UpdateData(FALSE);
	return 0;
}

BOOL CSetDDNSDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	// TODO: Add extra initialization here
	theApp.pSocket->RegisterWnd(m_hWnd);

	SetWindowText(theApp.multiLang->GetTextItem(TDS_DDNS_CONFIGRATION));
	GetDlgItem(IDC_CH_USE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_ENABLE));
	CString str; str.Format("%s (1 ... 999999999)", theApp.multiLang->GetTextItem(TDS_HOST));
	GetDlgItem(IDC_ST_HOST)->SetWindowText(str);
	GetDlgItem(IDC_ST_CONTRACTNO)->SetWindowText(theApp.multiLang->GetTextItem(TDS_CONTRACTNO));
	GetDlgItem(IDC_ST_UPDATE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_UPDATE_TERM));
	GetDlgItem(IDC_APPLY)->SetWindowText(theApp.multiLang->GetTextItem(TDM_APPLY));
	GetDlgItem(IDC_INITIALIZE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_INITIALIZATION));
	GetDlgItem(IDCANCEL)->SetWindowText(theApp.multiLang->GetTextItem(TDM_CLOSE));
	
	int d_IsUse = 0;
	int d_UpdateTerm = 0;
	char d_HostName[SIZE_HOSTNAME+1]={0,};
	char d_ContractNo[SIZE_CONTRACTNO+1]={0,};

	int dwLen;
	
	BYTE retVal = theApp.udb.dbRecordRead("tConfig", 4, "",
		"L_DDNS", COL_LONG, &d_IsUse, sizeof LONG, &dwLen,
		"C_HostName", COL_VCHAR, d_HostName, sizeof d_HostName, &dwLen,
		"C_ContractNo", COL_VCHAR, d_ContractNo, sizeof d_ContractNo, &dwLen,
		"L_UpdateTerm", COL_LONG, &d_UpdateTerm, sizeof LONG, &dwLen);
	
	if(retVal == RSP_OK)
	{
		m_chkIsUse.SetCheck(d_IsUse);
		m_strHostName = d_HostName;
		m_strHostName.Replace("unis", "");
		m_strHostName.Replace(".unioncomm.co.kr", "\0");

		//int idx = m_strHostName.Find(".unioncomm.co.kr", 0);
		//if(idx > 0) m_strHostName.SetAt(idx, '\0');
		//m_iHostName = atoi(m_strHostName);

		if(strlen(d_ContractNo) == 0)
			m_strContractNo = "000000000000";
		else
			m_strContractNo = d_ContractNo;
		
		if(d_UpdateTerm == 0) d_UpdateTerm = 120;
		
		if(d_UpdateTerm < 60)
			m_strUpdateTerm.Format("%d min", d_UpdateTerm);
		else
			m_strUpdateTerm.Format("%d hour", d_UpdateTerm / 60);
		
	}
	else
	{
		m_cbUpdate.SetCurSel(3);
		m_strContractNo = "";
	}

	OnChUse();
	UpdateData(FALSE);
	
	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CSetDDNSDlg::OnApply() 
{
	// TODO: Add your control notification handler code here
	UpdateData(TRUE);
	PACKET_HEADER ph; memset(&ph, 0, sizeof(PACKET_HEADER));
	PK_DDNS_CONFIG ddns; memset(&ddns, 0, sizeof(ddns));

	ddns.IsUse = m_chkIsUse.GetCheck();

//	m_HostName.GetWindowText(m_strHostName);

	if(!IsRightId(m_strHostName) || atol(m_strHostName) <= 0 || atol(m_strHostName) > 999999999 || m_strHostName.GetAt(0) == '0')
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_WRONG_DOMAIN));
		GetDlgItem(IDC_ED_HOST)->SetFocus();
		return;
	}

	CString strDomain;
	strDomain.Format("unis%s.unioncomm.co.kr", m_strHostName);
	memcpy(ddns.HostName, strDomain.GetBuffer(0), SIZE_HOSTNAME);
	memcpy(ddns.ContractNo, m_strContractNo.GetBuffer(0), SIZE_CONTRACTNO);
	
	ddns.UpdateTerm = atoi(m_strUpdateTerm);
	int idx = m_strUpdateTerm.Find("hour");
	if(idx > 0)
		ddns.UpdateTerm = ddns.UpdateTerm * 60;

	ph.Start = START_MARK;
	ph.Command = CMD_DDNS_CONFIG;
	ph.Param3[0] = 0x01; // Set
	ph.ExtraDataLen = sizeof(PK_DDNS_CONFIG);
	ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
	ph.ExtraCheckSum = GetExtraCheckSum((BYTE*)&ddns, sizeof(ddns));

	theApp.pSocket->SendPacket(ph, &ddns);

	m_ctlMsg.SetWindowText(theApp.multiLang->GetTextItem(TDS_MSG_PLEASEWAIT));

	SetTimer(1, 10000, NULL);
}

void CSetDDNSDlg::OnTimer(UINT nIDEvent) 
{
	// TODO: Add your message handler code here and/or call default
	if(nIDEvent == 1)
	{
		KillTimer(1);
		PACKET_HEADER	ph;	memset(&ph, 0x00, BLOCKHEADSIZE);
		ph.Start = START_MARK;
		ph.Command = CMD_DDNS_CONFIG;
		ph.ClientID = 0;
		ph.TerminalID = 0;
		ConvertErrorCode(ERR_RESPONSE_TIMEOUT, ph.ErrorCode); // Server Response TimeOut
		ph.ExtraDataLen = 0;
		OnSocketReceive((BYTE*)&ph, BLOCKHEADSIZE);
	}		
	CDialog::OnTimer(nIDEvent);
}

void CSetDDNSDlg::OnChUse() 
{
	// TODO: Add your control notification handler code here
	GetDlgItem(IDC_ED_CONTRACTNO)->EnableWindow(FALSE);

	if(m_chkIsUse.GetCheck())
	{
		GetDlgItem(IDC_ED_HOST)->EnableWindow(TRUE);
		//GetDlgItem(IDC_ED_CONTRACTNO)->EnableWindow(TRUE);
		GetDlgItem(IDC_CB_UPDATE)->EnableWindow(TRUE);
	}
	else
	{
		GetDlgItem(IDC_ED_HOST)->EnableWindow(FALSE);
		//GetDlgItem(IDC_ED_CONTRACTNO)->EnableWindow(FALSE);
		GetDlgItem(IDC_CB_UPDATE)->EnableWindow(FALSE);
	}
}

HBRUSH CSetDDNSDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

void CSetDDNSDlg::OnInitialize() 
{
	// TODO: Add your control notification handler code here
	m_strHostName = _T("");
//	m_HostName.SetWindowText(m_strHostName);
	m_cbUpdate.SetCurSel(3);
	m_strContractNo = "000000000000";
	UpdateData(FALSE);
}
