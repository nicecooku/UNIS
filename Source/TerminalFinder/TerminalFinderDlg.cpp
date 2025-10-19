// TerminalFinderDlg.cpp : implementation file
//

#include "stdafx.h"
#include "TerminalFinder.h"
#include "TerminalFinderDlg.h"
#include "SEED256.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

extern DWORD		g_pdwRoundKey[48];

char szMsg[1024];

BYTE GetHeaderCheckSum(BYTE* pHeader);
BYTE GetExtraCheckSum(BYTE* pExtraData, int nLength);

BYTE GetHeaderCheckSum(BYTE* pHeader)
{
	BYTE CheckSum = 0;

	for(int i = 0; i < sizeof(PACKET_HEADER)-2; i ++)
		CheckSum += pHeader[i];

	return CheckSum;
}

BYTE GetExtraCheckSum(BYTE* pExtraData, int nLength)
{
	BYTE CheckSum = 0;

	for(int i = 0; i < nLength; i ++)
		CheckSum += pExtraData[i];

	return CheckSum;
}

/////////////////////////////////////////////////////////////////////////////
// CTerminalFinderDlg dialog

CTerminalFinderDlg::CTerminalFinderDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CTerminalFinderDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CTerminalFinderDlg)
	m_ipType = -1;
	m_strTerminalID = _T("");
	m_strPort = _T("");
	m_strSiteKey = _T("");
	m_strPassword = _T("");
	m_strNewPassword = _T("");
	//}}AFX_DATA_INIT
	// Note that LoadIcon does not require a subsequent DestroyIcon in Win32
	m_hIcon = AfxGetApp()->LoadIcon(IDR_MAINFRAME);
}

void CTerminalFinderDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CTerminalFinderDlg)
	DDX_Control(pDX, IDC_CHK_LOCKING, m_chkLocking);
	DDX_Control(pDX, IDC_CHK_NEW_PWD, m_chkNewPassword);
	DDX_Control(pDX, IDC_ST_MSG, m_ctlMsg);
	DDX_Control(pDX, IDC_SERVERIP, m_ctlServerIP);
	DDX_Control(pDX, IDC_GATEWAY, m_ctlGateway);
	DDX_Control(pDX, IDC_SUBNETMASK, m_ctlSubnetmask);
	DDX_Control(pDX, IDC_TERMINAL_IP, m_ctlTerminalIP);
	DDX_Control(pDX, IDC_LIST_TERMINAL, m_lcTerminal);
	DDX_Radio(pDX, IDC_NETWORK_MODE1, m_ipType);
	DDX_Text(pDX, IDC_ED_TERMINALID, m_strTerminalID);
	DDV_MaxChars(pDX, m_strTerminalID, 8);
	DDX_Text(pDX, IDC_ED_PORT, m_strPort);
	DDX_Text(pDX, IDC_ED_SITEKEY, m_strSiteKey);
	DDV_MaxChars(pDX, m_strSiteKey, 24);
	DDX_Text(pDX, IDC_ED_PWD, m_strPassword);
	DDV_MaxChars(pDX, m_strPassword, 16);
	DDX_Text(pDX, IDC_ED_NEW_PWD, m_strNewPassword);
	DDV_MaxChars(pDX, m_strNewPassword, 16);
	//}}AFX_DATA_MAP
}

BEGIN_MESSAGE_MAP(CTerminalFinderDlg, CDialog)
	//{{AFX_MSG_MAP(CTerminalFinderDlg)
	ON_WM_PAINT()
	ON_WM_QUERYDRAGICON()
	ON_BN_CLICKED(IDC_BT_SEARCH, OnBtSearch)
	ON_NOTIFY(NM_CLICK, IDC_LIST_TERMINAL, OnClickListTerminal)
	ON_BN_CLICKED(IDC_NETWORK_MODE1, OnNetworkMode)
	ON_BN_CLICKED(IDC_BT_APPLY, OnBtApply)
	ON_BN_CLICKED(IDC_CHK_LOCKING, OnChkLocking)
	ON_BN_CLICKED(IDC_NETWORK_MODE2, OnNetworkMode)
	ON_BN_CLICKED(IDC_CHK_NEW_PWD, OnChkNewPwd)
	//}}AFX_MSG_MAP

	ON_MESSAGE(WM_UDP_WINSOCK_SELECT, OnUDPSocketRecv)
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CTerminalFinderDlg message handlers
LRESULT CTerminalFinderDlg::OnUDPSocketRecv(WPARAM wParam, LPARAM lParam)
{
	CString		strMsg;
	BYTE		recvData[MAX_RECV_BUF_SIZE]; memset(recvData, 0 ,sizeof(recvData));
	int			recvLen = 0;
	switch(lParam)
	{
		case FD_CONNECT:
			break;
		case FD_CLOSE:
			break;
		case FD_READ:
			recvLen = m_udpRecv.OnRead((char*)recvData);
			if(recvLen >= sizeof(PACKET_HEADER))
			{
				// 에스원 주장치에서 수신된 데이터를 처리.
				// 에스원 주장치로 데이터 전송 시 m_udpSend Object 사용하면 됨.
				// ex) m_udpSend.SendTo(...)
				ProcessReceiveData(recvData, recvLen);
			}
			break;
	}
	
	return 0;
}
BOOL CTerminalFinderDlg::OnInitDialog()
{
	CDialog::OnInitDialog();

	// Set the icon for this dialog.  The framework does this automatically
	//  when the application's main window is not a dialog
	SetIcon(m_hIcon, TRUE);			// Set big icon
	SetIcon(m_hIcon, FALSE);		// Set small icon
	
	// TODO: Add extra initialization here
	m_lcTerminal.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT);
	m_lcTerminal.InsertColumn(0, _T("TerminalID"), LVCFMT_LEFT, 80);
	m_lcTerminal.InsertColumn(1, _T("IP"), LVCFMT_LEFT, 100);
	m_lcTerminal.InsertColumn(2, _T("Version"), LVCFMT_LEFT, 170);
	m_lcTerminal.InsertColumn(3, _T("MacAddr"), LVCFMT_LEFT, 110);
	m_lcTerminal.InsertColumn(4, _T("SiteKey"), LVCFMT_LEFT, 140);
	// 줄 간격 조정
	CImageList m_image1;
	m_image1.Create(1,16,ILC_COLORDDB,1,0); 
	m_lcTerminal.SetImageList(&m_image1,LVSIL_SMALL); 
/*
	
	m_lcTerminal.InsertItem(0, "00000001");
	m_lcTerminal.SetItemText(0, 1, "AC60001");
	m_lcTerminal.SetItemText(0, 2, "AC60002");
	m_lcTerminal.SetItemText(0, 3, "AC60003");
*/

	m_udpRecv.Create(m_hWnd, 9870);

	m_ipType = 0;
	UpdateData(FALSE);
	
	OnNetworkMode();

	return TRUE;  // return TRUE  unless you set the focus to a control
}

// If you add a minimize button to your dialog, you will need the code below
//  to draw the icon.  For MFC applications using the document/view model,
//  this is automatically done for you by the framework.

void CTerminalFinderDlg::OnPaint() 
{
	if (IsIconic())
	{
		CPaintDC dc(this); // device context for painting

		SendMessage(WM_ICONERASEBKGND, (WPARAM) dc.GetSafeHdc(), 0);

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

// The system calls this to obtain the cursor to display while the user drags
//  the minimized window.
HCURSOR CTerminalFinderDlg::OnQueryDragIcon()
{
	return (HCURSOR) m_hIcon;
}

void CTerminalFinderDlg::OnBtSearch() 
{
	// TODO: Add your control notification handler code here
	m_ctlMsg.SetWindowText("");

	POSITION pos = m_lstTerminal.GetHeadPosition();
	for(;pos != NULL;)
	{
		TERMINAL_BASIC_INFO_PTR pBasic = (TERMINAL_BASIC_INFO_PTR)m_lstTerminal.GetAt(pos);
		delete pBasic;
		m_lstTerminal.GetNext(pos);
	}
	m_lstTerminal.RemoveAll();

	m_lcTerminal.DeleteAllItems();

	char szHostName[1024]={0,};
	gethostname(szHostName, sizeof(szHostName));
	hostent* host = gethostbyname(szHostName);

	UINT nIPAddr = *((UINT*)(host)->h_addr); 
	char *ipTemp = (char*)&nIPAddr;
	BYTE localIP[4];

	*(localIP + 0) = (UCHAR)*(ipTemp + 0);
	*(localIP + 1) = (UCHAR)*(ipTemp + 1);
	*(localIP + 2) = (UCHAR)*(ipTemp + 2);
	*(localIP + 3) = (UCHAR)*(ipTemp + 3);


	char szDestIP[64];
	if(host)
	{
		sprintf(szDestIP, "%d.%d.%d.%d", localIP[0], localIP[1], localIP[2], 255);
	}

	//ULONG s_addr1 = inet_addr("255.255.255.255");
	//m_udpSend.Create(m_hWnd, 9870, szDestIP, SOCK_DGRAM);
	m_udpSend.Create(m_hWnd, 9870, "255.255.255.255", SOCK_DGRAM);

	PACKET_HEADER ph; memset(&ph, 0 ,sizeof(PACKET_HEADER));

	ph.Start = '!';
	ph.Command = 0xA1;
	ph.Param3[0] = 0; // Search
	memcpy(ph.ErrorCode, "0000", 4);
	ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
	m_udpSend.SendTo((BYTE*)&ph, sizeof(PACKET_HEADER), 0);

	m_udpSend.Close();
}

BOOL CTerminalFinderDlg::DestroyWindow() 
{
	// TODO: Add your specialized code here and/or call the base class
	m_udpRecv.Close();

	POSITION pos = m_lstTerminal.GetHeadPosition();
	for(;pos != NULL;)
	{
		TERMINAL_BASIC_INFO_PTR pBasic = (TERMINAL_BASIC_INFO_PTR)m_lstTerminal.GetAt(pos);
		delete pBasic;
		m_lstTerminal.GetNext(pos);
	}
	m_lstTerminal.RemoveAll();

	return CDialog::DestroyWindow();
}

void CTerminalFinderDlg::InsertTerminalToList(TERMINAL_BASIC_INFO *pBasic)
{
	CString strTerminalID, strTerminalIP, strVersion, strMacAddr, strSiteKey, strPassword;

	strTerminalID.Format("%08d", pBasic->TerminalID);
	strTerminalIP.Format("%d.%d.%d.%d", pBasic->Terminal.IP[0], pBasic->Terminal.IP[1], pBasic->Terminal.IP[2], pBasic->Terminal.IP[3]);
	strVersion.Format("%s", pBasic->Version);
	strMacAddr.Format("%02X:%02X:%02X:%02X:%02X:%02X", pBasic->MacAddr[0], pBasic->MacAddr[1], pBasic->MacAddr[2], pBasic->MacAddr[3], pBasic->MacAddr[4], pBasic->MacAddr[5]);
	strSiteKey.Format("%s", pBasic->SiteKey);
	strPassword.Format("%s", pBasic->Password);

	int nItem = m_lcTerminal.GetItemCount();
	m_lcTerminal.InsertItem(nItem, strTerminalID);
	m_lcTerminal.SetItemText(nItem, 1, strTerminalIP);
	m_lcTerminal.SetItemText(nItem, 2, strVersion);
	m_lcTerminal.SetItemText(nItem, 3, strMacAddr);
	m_lcTerminal.SetItemText(nItem, 4, strSiteKey);


	m_lstTerminal.AddTail(pBasic);
}

void CTerminalFinderDlg::ProcessReceiveData(BYTE *pRecvData, int nRecvDataLen)
{
	PACKET_HEADER ph; memcpy(&ph, pRecvData, sizeof(PACKET_HEADER));
	TERMINAL_BASIC_INFO* pBasic; 

	BYTE	RecvData[MAX_RECV_BUF_SIZE]={0,};
	int		nRecvLen = 0;

	int size = sizeof(TERMINAL_BASIC_INFO);

	if(ph.Start == '#')
	{
		if(ph.ExtraDataLen > 0) // 암호화 풀어서 처리하자
		{
			BYTE tempBuff[1024];
			memcpy(tempBuff, pRecvData, nRecvDataLen);
			int idx = sizeof(PACKET_HEADER);
			int cryptoCount = ph.ExtraDataLen / 16;

			for(int i=0; i<cryptoCount; i++)
			{
				SeedDecrypt(&tempBuff[idx], g_pdwRoundKey);
				idx+= 16;
			}

			ph.Start = '!'; // 일반 전문으로 전환
			memcpy(&ph.ExtraDataLen, &tempBuff[sizeof(PACKET_HEADER)], 2);
			memcpy(&RecvData[nRecvLen], &ph, sizeof(PACKET_HEADER)); nRecvLen += sizeof(PACKET_HEADER);
			memcpy(&RecvData[nRecvLen], &tempBuff[sizeof(PACKET_HEADER)+4], ph.ExtraDataLen); nRecvLen += ph.ExtraDataLen;
		}
		else // 헤드부만 전송(일반 전문으로 전환)
		{
			ph.Start = '!';
			memcpy(RecvData, &ph, sizeof(PACKET_HEADER));
			nRecvLen = sizeof(PACKET_HEADER);
		}
	}

	if(ph.Command == 0xA1)
	{
		switch(ph.Param3[0]) {
		case 0x00: // Search
			if(nRecvLen > sizeof(PACKET_HEADER))
			{
				pBasic = new TERMINAL_BASIC_INFO;
				memset(pBasic, 0, sizeof(TERMINAL_BASIC_INFO));
				memcpy(pBasic, &RecvData[sizeof(PACKET_HEADER)], ph.ExtraDataLen);
				InsertTerminalToList(pBasic);
			}
			break;
		case 0x01: // Set config
			if(ph.ExtraDataLen == 0)
			{
				if(ph.ErrorCode[0] == '0')
				{
					m_ctlMsg.SetWindowText("Configuration settings succeed !!!");
				}
				else
				{
					CString strErrorText;
					if(memcmp(ph.ErrorCode, "5100", 4) == 0)
						strErrorText = "Locking Error";
					else if(memcmp(ph.ErrorCode, "5101", 4) == 0)
						strErrorText = "Password Error";
					else if(memcmp(ph.ErrorCode, "5102", 4) == 0)
						strErrorText = "Mac Address Error";
					else strErrorText = "Unknown";

					sprintf(szMsg, "Configuration setting failed !!! [%s]", strErrorText);
					m_ctlMsg.SetWindowText(szMsg);
				}
				break;
			}
		}
	}

}

void CTerminalFinderDlg::OnClickListTerminal(NMHDR* pNMHDR, LRESULT* pResult) 
{
	// TODO: Add your control notification handler code here
	NM_LISTVIEW* pNMListView = (NM_LISTVIEW*)pNMHDR;
	int nItem = m_lcTerminal.GetNextItem(-1, LVNI_SELECTED);
	
	if(nItem == -1) return;

	char szTerminalID[9] = {0,};
	m_lcTerminal.GetItemText(nItem, 0, szTerminalID, sizeof(szTerminalID));
	
	long TerminalID = m_selTerminal = atoi(szTerminalID);
	
	TERMINAL_BASIC_INFO* pTerminal = GetTerminalInfo(TerminalID);
	if(pTerminal)
	{
		m_ipType = !pTerminal->Terminal.NetworkType;
		m_strTerminalID.Format("%08d", pTerminal->TerminalID);
		m_ctlTerminalIP.SetAddress(pTerminal->Terminal.IP[0], pTerminal->Terminal.IP[1], pTerminal->Terminal.IP[2], pTerminal->Terminal.IP[3]);
		m_ctlSubnetmask.SetAddress(pTerminal->Terminal.Subnet[0], pTerminal->Terminal.Subnet[1], pTerminal->Terminal.Subnet[2], pTerminal->Terminal.Subnet[3]);
		m_ctlGateway.SetAddress(pTerminal->Terminal.Gateway[0], pTerminal->Terminal.Gateway[1], pTerminal->Terminal.Gateway[2], pTerminal->Terminal.Gateway[3]);
		m_ctlServerIP.SetAddress(pTerminal->Server.IP[0], pTerminal->Server.IP[1], pTerminal->Server.IP[2], pTerminal->Server.IP[3]);
		m_strPort.Format("%d", pTerminal->Server.Port);
		m_strSiteKey.Format("%s", pTerminal->SiteKey);
		m_strPassword = "";
		m_strNewPassword = "";
		m_chkLocking.SetCheck(pTerminal->LockingFlag);
		UpdateData(FALSE);
	}

	OnNetworkMode();

	*pResult = 0;
}

TERMINAL_BASIC_INFO* CTerminalFinderDlg::GetTerminalInfo(long TerminalID)
{
	POSITION pos = m_lstTerminal.GetHeadPosition();
	for(;pos != NULL;)
	{
		TERMINAL_BASIC_INFO_PTR pBasic = (TERMINAL_BASIC_INFO_PTR)m_lstTerminal.GetAt(pos);
		if(pBasic->TerminalID == (unsigned long)TerminalID)	return pBasic;
		m_lstTerminal.GetNext(pos);
	}

	return NULL;
}

void CTerminalFinderDlg::OnNetworkMode() 
{
	// TODO: Add your control notification handler code here

	UpdateData(TRUE);

	if(m_ipType == 0)
	{
		// 자동ip일때
		GetDlgItem(IDC_TERMINAL_IP)->EnableWindow(FALSE);
		GetDlgItem(IDC_SUBNETMASK)->EnableWindow(FALSE);
		GetDlgItem(IDC_GATEWAY)->EnableWindow(FALSE);
	}
	else
	{
		// 수동ip일때
		GetDlgItem(IDC_TERMINAL_IP)->EnableWindow(TRUE);
		GetDlgItem(IDC_SUBNETMASK)->EnableWindow(TRUE);
		GetDlgItem(IDC_GATEWAY)->EnableWindow(TRUE);
	}

	if(m_chkNewPassword.GetCheck())
	{
		GetDlgItem(IDC_ED_NEW_PWD)->EnableWindow(TRUE);
	}
	else
	{
		GetDlgItem(IDC_ED_NEW_PWD)->EnableWindow(FALSE);
	}

	if(m_chkLocking.GetCheck())
	{
		GetDlgItem(IDC_BT_APPLY)->EnableWindow(FALSE);
	}
	else
	{
		GetDlgItem(IDC_BT_APPLY)->EnableWindow(TRUE);
	}
	UpdateData(FALSE);
}

void CTerminalFinderDlg::OnBtApply() 
{
	// TODO: Add your control notification handler code here
	UpdateData(TRUE);

	m_ctlMsg.SetWindowText("");
	
	TERMINAL_BASIC_INFO* pTerminal = GetTerminalInfo(m_selTerminal);
	if(pTerminal)
	{		
		TERMINAL_BASIC_INFO Basic; memset(&Basic, 0, sizeof(TERMINAL_BASIC_INFO));

		Basic.TerminalID = atoi(m_strTerminalID);
		Basic.Terminal.NetworkType = !m_ipType;
		m_ctlTerminalIP.GetAddress(Basic.Terminal.IP[0], Basic.Terminal.IP[1], Basic.Terminal.IP[2], Basic.Terminal.IP[3]);
		m_ctlSubnetmask.GetAddress(Basic.Terminal.Subnet[0], Basic.Terminal.Subnet[1], Basic.Terminal.Subnet[2], Basic.Terminal.Subnet[3]);
		m_ctlGateway.GetAddress(Basic.Terminal.Gateway[0], Basic.Terminal.Gateway[1], Basic.Terminal.Gateway[2], Basic.Terminal.Gateway[3]);
		m_ctlServerIP.GetAddress(Basic.Server.IP[0], Basic.Server.IP[1], Basic.Server.IP[2], Basic.Server.IP[3]);
		Basic.Server.Port = atoi(m_strPort);
		memcpy(Basic.Password, m_strPassword.GetBuffer(0), m_strPassword.GetLength());

		memcpy(Basic.MacAddr, pTerminal->MacAddr, sizeof(pTerminal->MacAddr));
		memcpy(Basic.Version, pTerminal->Version, sizeof(pTerminal->Version));

		memcpy(Basic.SiteKey, m_strSiteKey.GetBuffer(0), m_strSiteKey.GetLength());
	
		if(m_chkNewPassword.GetCheck() == TRUE)
		{
			memcpy(Basic.NewPassword, m_strNewPassword.GetBuffer(0), m_strNewPassword.GetLength());
		}
		else
		{
			memcpy(Basic.NewPassword, Basic.Password, sizeof(Basic.Password));
		}

		Basic.LockingFlag = m_chkLocking.GetCheck();

		PACKET_HEADER ph; memset(&ph, 0, sizeof(PACKET_HEADER));
		
		ph.Start = '!';
		ph.Command = 0xA1;
		ph.Param3[0] = 0x01;
		memcpy(ph.ErrorCode, "0000", 4);
		ph.ExtraDataLen = sizeof(TERMINAL_BASIC_INFO);
		ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
		ph.ExtraCheckSum = GetExtraCheckSum((BYTE*)&Basic, sizeof(TERMINAL_BASIC_INFO));

		char szTerminalIP[64];
		sprintf(szTerminalIP, "%d.%d.%d.%d", pTerminal->Terminal.IP[0], pTerminal->Terminal.IP[1], pTerminal->Terminal.IP[2], pTerminal->Terminal.IP[3]);
		int ret = m_udpSend.Create(m_hWnd, 9870, szTerminalIP, SOCK_DGRAM);
		if(ret != 0)
		{
			BYTE sendData[MAX_RECV_BUF_SIZE] = {0,};
			memcpy(sendData, &ph, sizeof(PACKET_HEADER));
			memcpy(&sendData[sizeof(PACKET_HEADER)], &Basic, sizeof(TERMINAL_BASIC_INFO));
			m_udpSend.SendTo(sendData, sizeof(PACKET_HEADER)+ph.ExtraDataLen, 0);
		}
		m_udpSend.Close();
	}
}

void CTerminalFinderDlg::OnChkLocking() 
{
	// TODO: Add your control notification handler code here
/*
	if(m_chkLocking.GetCheck())
	{
		GetDlgItem(IDC_BT_APPLY)->EnableWindow(FALSE);
	}
	else
	{
		GetDlgItem(IDC_BT_APPLY)->EnableWindow(TRUE);
	}
*/

}

void CTerminalFinderDlg::OnChkNewPwd() 
{
	// TODO: Add your control notification handler code here
	if(m_chkNewPassword.GetCheck())
	{
		GetDlgItem(IDC_ED_NEW_PWD)->EnableWindow(TRUE);
	}
	else
	{
		GetDlgItem(IDC_ED_NEW_PWD)->EnableWindow(FALSE);
	}	
}
