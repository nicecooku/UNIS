// DDNSSocket.cpp: implementation of the CDDNSSocket class.
//
//////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "ACServer.h"
#include "DDNSSocket.h"
#include "../Common/UCSocketClient/UCSocketClientType.h"
//////////////////////////////////////////////////////////////////////
// Construction/Destruction
//////////////////////////////////////////////////////////////////////

CDDNSSocket::CDDNSSocket(CMainFrame& rMain): m_rMain(rMain)
{
	m_ClientID = 0;
	memset(&m_ddns, 0, sizeof(m_ddns));
}


CDDNSSocket::~CDDNSSocket()
{

}

// Do not edit the following lines, which are needed by ClassWizard.
#if 0
BEGIN_MESSAGE_MAP(CDDNSSocket, CMySocket)
	//{{AFX_MSG_MAP(CDDNSSocket)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()
#endif	// 0



void CDDNSSocket::OnClose(int nErrorCode) 
{
	// TODO: Add your specialized code here and/or call the base class
	Close();
	CMySocket::OnClose(nErrorCode);
}

void CDDNSSocket::OnReceive(int nErrorCode) 
{
	CMySocket::OnReceive(nErrorCode);
	CString str;
	char buf[1024]={0,};
	struct sockaddr_in addr;
	int addrlen = sizeof(sockaddr_in);
	char szIP[40]={0,};
	int nLen = ReceiveFrom(buf, 1024, (SOCKADDR*)&addr, &addrlen);
	
	DDNS_PACKET_HEADER dph;
	DDNS_DYNAMIC_UPDATE_RES ureq; memset(&ureq, 0, sizeof(DDNS_DYNAMIC_UPDATE_RES));
	DDNS_GET_HOST_RES greq; memset(&greq, 0, sizeof(DDNS_GET_HOST_RES));
	

	if(nLen > sizeof(DDNS_PACKET_HEADER))
	{
		memcpy(&dph, buf, sizeof(DDNS_PACKET_HEADER));
		char szErr[5]={0,};
		char ContractNo[SIZE_CONTRACTNO+1]={0,}; 
		memcpy(szErr, dph.ErrorCode, 4);
		switch(dph.Command)
		{
			case 0xD1: // Dynamic Update
				memcpy(&ureq, &buf[sizeof(DDNS_PACKET_HEADER)], sizeof(DDNS_DYNAMIC_UPDATE_RES));
				memcpy(ContractNo, ureq.ContractNo, SIZE_CONTRACTNO);
				//m_rMain.m_strContractNo = temp;
				_inet_ntop(AF_INET, ureq.ExternalIP, szIP, sizeof(szIP));
				/*
				str.Format("<----0xD1(Err=%s)", szErr); m_rMain.m_ctlMsg.AddString(str);
				str.Format("      +ContractNo : %s", temp); m_rMain.m_ctlMsg.AddString(str);
				memset(temp, 0, sizeof(temp));memcpy(temp, ureq.HostName, sizeof(ureq.HostName));
				str.Format("      +HostName : %s", temp); m_rMain.m_ctlMsg.AddString(str);
				str.Format("      +Mac Addr : %02x%02x%02x%02x%02x%02x", ureq.MacAddr[0], ureq.MacAddr[1], ureq.MacAddr[2], ureq.MacAddr[3], ureq.MacAddr[4], ureq.MacAddr[5]); m_rMain.m_ctlMsg.AddString(str);
				m_rMain.m_ctlMsg.SetCurSel(m_rMain.m_ctlMsg.GetCount()-1);
				m_rMain.UpdateData(FALSE);
				*/
				//Send Ack
				dph.Param[0] = 0x03;
				dph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&dph);
				memcpy(buf, &dph, sizeof(DDNS_PACKET_HEADER));
				SendTo(buf, sizeof(DDNS_PACKET_HEADER)+dph.ExtraLen, (sockaddr*)&addr, addrlen);

				if(m_ClientID != 0)
				{
					// Client로부터 들어온 요청이기 때문에 Client로 Response 해야한다.
					if(dph.ErrorCode[0] == '0')
					{

						BYTE retVal = theApp.udbMain.dbRecordUpdate("tConfig", 4, "",
							"L_DDNS", COL_LONG, &m_ddns.IsUse, sizeof(LONG),
							"C_HostName", COL_VCHAR, m_ddns.HostName, sizeof(m_ddns.HostName),
							"C_ContractNo", COL_CHAR, ContractNo, sizeof(m_ddns.ContractNo),
							"L_UpdateTerm", COL_LONG, &m_ddns.UpdateTerm, sizeof(LONG));	

						if(retVal != RSP_OK) 
							memcpy(dph.ErrorCode, "1003", 4);
						
					}
					PACKET_HEADER ph2; memset(&ph2, 0, sizeof(PACKET_HEADER));
					ph2.Start = START_MARK;
					ph2.Command = CMD_DDNS_CONFIG;
					ph2.ClientID = m_ClientID;
					ph2.Param3[0] = 0x01; // Set
					memcpy(ph2.ErrorCode, dph.ErrorCode, 4);
					ph2.ExtraDataLen = sizeof(PK_DDNS_CONFIG);
					ph2.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph2);
					ph2.ExtraCheckSum = GetExtraCheckSum((BYTE*)&m_ddns, sizeof(m_ddns));
					memcpy(m_ddns.ContractNo, ureq.ContractNo, SIZE_CONTRACTNO);
					m_rMain.m_pClientPool->SendPacketToClientWithID(m_ClientID, ph2, (BYTE*)&m_ddns);
					m_ClientID = 0;
					memset(&m_ddns, 0, sizeof(m_ddns));
				}
				break;
			case 0xD3: // Get Host IP
				memcpy(&greq, &buf[sizeof(DDNS_PACKET_HEADER)], sizeof(DDNS_GET_HOST_RES));
				memcpy(ContractNo, greq.ContractNo, sizeof(greq.ContractNo));
				_inet_ntop(AF_INET, greq.HostIP, szIP, sizeof(szIP));
				/*
				str.Format("<----0xD3(Err=%s)", szErr); m_rMain.m_ctlMsg.AddString(str);
				str.Format("      +ContractNo : %s", temp); m_rMain.m_ctlMsg.AddString(str);
				memset(temp, 0, sizeof(temp));memcpy(temp, greq.HostName, sizeof(greq.HostName));
				str.Format("      +HostName : %s", temp); m_rMain.m_ctlMsg.AddString(str);
				str.Format("      +Mac Addr : %02x%02x%02x%02x%02x%02x", greq.MacAddr[0], greq.MacAddr[1], greq.MacAddr[2], greq.MacAddr[3], greq.MacAddr[4], greq.MacAddr[5]); m_rMain.m_ctlMsg.AddString(str);
				m_rMain.m_ctlMsg.SetCurSel(m_rMain.m_ctlMsg.GetCount()-1);
				m_rMain.UpdateData(FALSE);
				*/
				//Send Ack
				dph.Param[0] = 0x03;
				dph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&dph);
				memcpy(buf, &dph, sizeof(DDNS_PACKET_HEADER));
				SendTo(buf, sizeof(DDNS_PACKET_HEADER)+dph.ExtraLen, (sockaddr*)&addr, addrlen);
				break;
			case 0xDD: // Test
				/*
				str.Format("<----0xBB");
				m_rMain.m_ctlMsg.AddString(str);
				m_rMain.m_ctlMsg.SetCurSel(m_rMain.m_ctlMsg.GetCount()-1);
				*/
				//Send Ack
				dph.Param[0] = 0x03;
				dph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&dph);
				memcpy(buf, &dph, sizeof(DDNS_PACKET_HEADER));
				SendTo(buf, sizeof(DDNS_PACKET_HEADER)+dph.ExtraLen, (sockaddr*)&addr, addrlen);

				break;

		}
		
	}
}

void CDDNSSocket::SetClient(int ClientID, PK_DDNS_CONFIG& ddns) 
{
	m_ClientID = ClientID;
	memcpy(&m_ddns, &ddns, sizeof(PK_DDNS_CONFIG));
}