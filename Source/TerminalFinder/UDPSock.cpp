#include "StdAfx.h"
#include "UDPSock.h"
#include "PreDef.h"
#include "SEED256.h"

//#include "Util.h"
//#include "samsung_sds.h"

#define DEFAULT_PORT 6000

extern BYTE GetHeaderCheckSum(BYTE* pHeader);
extern BYTE GetExtraCheckSum(BYTE* pExtraData, int nLength);
extern DWORD		g_pdwRoundKey[48];

CUDPSock::CUDPSock()
{
	m_strIP = _T("");
	m_iPort = 0;
}

CUDPSock::~CUDPSock()
{
}

BOOL CUDPSock::Create(HWND hWnd, UINT nSocketPort, LPCTSTR lpszSocketAddress, int nSocketType, long lEvent)
{
//	WSADATA wsaData;
	
//	if(WSAStartup(MAKEWORD(2,2), &wsaData) != 0)
//	{
//		ErrorMessage(hWnd, "WSAStartup() Failure!!!", WSAGetLastError());
//		return FALSE;
//	}
			
	m_Sock = socket(AF_INET, nSocketType, 0);

	if(lpszSocketAddress)
	{
		if(strcmp(lpszSocketAddress, "255.255.255.255") == 0)
		{
			char opt = 1; 
			setsockopt(m_Sock, SOL_SOCKET, SO_BROADCAST, (char*)&opt, sizeof(char));
		}
	}

	if(m_Sock == SOCKET_ERROR)
	{
		ErrorMessage(hWnd, "socket() Failure!!!", WSAGetLastError());
		return FALSE;
	}
	
	m_iPort = nSocketPort;
	m_addr.sin_family = AF_INET;
	m_addr.sin_port = htons(nSocketPort);
	
	if(lpszSocketAddress)
	{
		m_addr.sin_addr.s_addr = inet_addr(lpszSocketAddress);
	}
	else
	{
		m_addr.sin_addr.s_addr = htonl(INADDR_ANY);
		if(bind(m_Sock, (struct sockaddr *)&m_addr, sizeof(m_addr)) == SOCKET_ERROR)
		{
			ErrorMessage(hWnd, "bind() Failure!!!", WSAGetLastError());
			Close();
			return FALSE;
		}
		if(WSAAsyncSelect(m_Sock, hWnd, WM_UDP_WINSOCK_SELECT, FD_ACCEPT | FD_READ | FD_CLOSE | FD_OOB) == SOCKET_ERROR) // | FD_READ | FD_CLOSE
		{
			ErrorMessage(hWnd, "WSAAsyncSelect(FD_ACCEPT) Failure!!!", WSAGetLastError());
			return FALSE;
		}
	}
	
	m_iPort = nSocketPort;
	m_strIP = lpszSocketAddress;
	
	CString str; str.Format("IP:%s PORT:%d TYPE:%d",lpszSocketAddress,nSocketPort,nSocketType);
	//FileWrite("Create S1 UDP Server Socket!",str.GetBuffer(0));

	return TRUE;
}

int CUDPSock::SendTo(const void* lpBuf, int nBufLen, LPCTSTR lpszHostAddress, int nFlags)
{
	sockaddr_in addr;
	memset((char *)&addr, 0x00, sizeof(addr));
	addr.sin_family = AF_INET;
	addr.sin_addr.s_addr = inet_addr(lpszHostAddress); 
	addr.sin_port = htons(m_iPort);

	BYTE* pExtraData = (BYTE*)lpBuf + sizeof(PACKET_HEADER);
	//CUDPSock::DATAPACKET DataPacket;
	//memcpy(DataPacket.szData, (char*)lpBuf, nBufLen);
	//DataPacket.SetCheck();
	//int iResult = sendto(m_Sock, (char*)&DataPacket, sizeof(CUDPSock::DATAPACKET), nFlags, (const struct sockaddr *)&addr, sizeof(addr));

	BYTE  cryptoData[MAX_RECV_BUF_SIZE]={0,};
	BYTE  SendData[MAX_RECV_BUF_SIZE]={0,};
	int	  nSendLen = 0;

	
	PACKET_HEADER ph; memset(&ph, 0, sizeof(PACKET_HEADER));
	memcpy(&ph, lpBuf, sizeof(PACKET_HEADER));

	if(ph.Start == '!')
	{
		if(ph.ExtraDataLen > 0)
		{
			ph.Start = '#';
			memcpy(&cryptoData[0], &ph.ExtraDataLen, 2);
			memcpy(&cryptoData[4], pExtraData, ph.ExtraDataLen);
			int targetLen = 4 + ph.ExtraDataLen;
			int cryptoCount = targetLen / 16;
			if((targetLen % 16) > 0) cryptoCount++;

			for(int i=0; i < cryptoCount; i++)
			{
				SeedEncrypt(&cryptoData[i*16], g_pdwRoundKey);
			}
			ph.ExtraDataLen = cryptoCount * 16;
			ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);	
			ph.ExtraCheckSum = GetExtraCheckSum((BYTE*)cryptoData, ph.ExtraDataLen);
			memcpy(SendData, &ph, sizeof(PACKET_HEADER));
			memcpy(&SendData[sizeof(PACKET_HEADER)], cryptoData, ph.ExtraDataLen);
			nSendLen = sizeof(PACKET_HEADER) + ph.ExtraDataLen;

			int iResult = sendto(m_Sock, (char*)SendData, nSendLen, nFlags, (const struct sockaddr *)&addr, sizeof(addr));
		}
	}

	int iResult = sendto(m_Sock, (char*)lpBuf, nBufLen, nFlags, (const struct sockaddr *)&addr, sizeof(addr));

	return 0;
}

int CUDPSock::SendTo(const void* lpBuf, int nBufLen, int nFlags)
{
	sockaddr_in addr;
	memset((char *)&addr, 0x00, sizeof(addr));
	addr.sin_family = AF_INET;
	addr.sin_addr.s_addr = inet_addr(m_strIP); 
	addr.sin_port = htons(m_iPort);

	//CUDPSock::DATAPACKET DataPacket;
	//memcpy(DataPacket.szData, (char*)lpBuf, nBufLen);
	//DataPacket.SetCheck();
	//int iResult = sendto(m_Sock, (char*)&DataPacket, sizeof(CUDPSock::DATAPACKET), nFlags, (const struct sockaddr *)&addr, sizeof(addr));

	BYTE  cryptoData[MAX_RECV_BUF_SIZE]={0,};
	BYTE  SendData[MAX_RECV_BUF_SIZE]={0,};
	int	  nSendLen = 0;

	BYTE* pExtraData = (BYTE*)lpBuf + sizeof(PACKET_HEADER);
	
	PACKET_HEADER ph; memset(&ph, 0, sizeof(PACKET_HEADER));
	memcpy(&ph, lpBuf, sizeof(PACKET_HEADER));

	if(ph.Start == '!')
	{
		if(ph.ExtraDataLen > 0)
		{
			ph.Start = '#';
			memcpy(&cryptoData[0], &ph.ExtraDataLen, 2);
			memcpy(&cryptoData[4], pExtraData, ph.ExtraDataLen);
			int targetLen = 4 + ph.ExtraDataLen;
			int cryptoCount = targetLen / 16;
			if((targetLen % 16) > 0) cryptoCount++;

			for(int i=0; i < cryptoCount; i++)
			{
				SeedEncrypt(&cryptoData[i*16], g_pdwRoundKey);
			}
			ph.ExtraDataLen = cryptoCount * 16;
			ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);	
			ph.ExtraCheckSum = GetExtraCheckSum((BYTE*)cryptoData, ph.ExtraDataLen);
			memcpy(SendData, &ph, sizeof(PACKET_HEADER));
			memcpy(&SendData[sizeof(PACKET_HEADER)], cryptoData, ph.ExtraDataLen);
			nSendLen = sizeof(PACKET_HEADER) + ph.ExtraDataLen;

			int iResult = sendto(m_Sock, (char*)SendData, nSendLen, nFlags, (const struct sockaddr *)&addr, sizeof(addr));

			return 0;
		}
	}

	int iResult = sendto(m_Sock, (char*)lpBuf, nBufLen, nFlags, (const struct sockaddr *)&addr, sizeof(addr));

	return 0;
}
void CUDPSock::Close()
{
	closesocket(m_Sock);
	//WSACleanup();
}

void CUDPSock::ErrorMessage(HWND hwnd, char *error, int err_num)
{
	return;
	char	szError[80];
	
	wsprintf(szError, "%s : %d", error, err_num);
	MessageBox(hwnd, szError, "Chatting Client", MB_OK | MB_ICONERROR);
}

void CUDPSock::OnAccept(HWND hWnd, UINT message, WPARAM wParam, LPARAM lParam)
{
	//FileWrite("S1 UDP Socket Accept");
}

//void CUDPSock::OnRead(HWND hWnd, UINT message, WPARAM wParam, LPARAM lParam)
int CUDPSock::OnRead(char* szRecvBuf)
{
	//CUDPSock::DATAPACKET DataPacket;
	
	int nLen = recv(m_Sock, szRecvBuf, MAX_RECV_BUF_SIZE, 0);
		
	if(nLen > 0)
	{		
		//display_status(szRecvBuf, nLen);
		
	}
	else
	{
		// Receive Failed
	}
	
//	DWORD dword = GetLastError();

	return nLen;

}

void CUDPSock::OnWrite(HWND hWnd, UINT message, WPARAM wParam, LPARAM lParam)
{
	//MessageBox(hWnd, "Check", "Write", 0);
}

void CUDPSock::OnClose(HWND hWnd, UINT message, WPARAM wParam, LPARAM lParam)
{
	//MessageBox(hWnd, "Check", "Close", 0);
}

