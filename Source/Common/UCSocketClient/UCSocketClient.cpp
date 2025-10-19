// UCSocketClient.cpp : implementation file
//
#include "stdafx.h"
#include APP_HEADER_FILE
//#include "CommonDefine.h"
#include "UCSocketClient.h"
#include "Util.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CSocketClient
extern void display_status( char *str, int len );

CUCSocketClient::CUCSocketClient()
{
	m_ClientID = 0;
	m_nRecvLen = 0;
	m_nRecvIndex = 0;
	m_BadPacket = FALSE;
	fConnSvr = false;

	BYTE pbUserKey[32] ={0xcc, 0x16, 0x9a, 0x29, 0xc0, 0x5f, 0xb8, 0xd4, 0x93, 0x19, 0x9c, 0x47, 0xfe, 0xbf, 0x9e, 0x84,
						 0xee, 0x12, 0xbe, 0x91, 0xc4, 0xea, 0xFD, 0x8A, 0x07, 0xA9, 0xB1, 0x1C, 0xaf, 0x1f, 0x8B, 0x59};
	SeedRoundKey(pdwRoundKey, pbUserKey);
}

CUCSocketClient::~CUCSocketClient()
{
}


// Do not edit the following lines, which are needed by ClassWizard.
#if 0
BEGIN_MESSAGE_MAP(CUCSocketClient, CSocket)
	//{{AFX_MSG_MAP(CUCSocketClient)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()
#endif	// 0

/////////////////////////////////////////////////////////////////////////////
// CUCSocketClient member functions

void CUCSocketClient::OnReceive(int nErrorCode) 
{
	// TODO: Add your specialized code here and/or call the base class
	CMySocket::OnReceive(nErrorCode);

	//BYTE	rcvBuf[SOCKET_BUFFSIZE];
	BOOL bResult = ProcessPendingRead(m_RecvData);
	if(bResult == FALSE) 
		OnClose(0);
}

void CUCSocketClient::OnClose(int nErrorCode) 
{
	// TODO: Add your specialized code here and/or call the base class
	fConnSvr = false;
	std::list<HWND>::iterator iter = m_listWND.begin();
	for (; iter != m_listWND.end(); *iter++)
	{
		HWND hWnd = *iter;
		::SendMessage(hWnd, UM_SOCKET_CLOSE, (WPARAM)NULL, (LPARAM)NULL);
	}	
	CMySocket::OnClose(nErrorCode);
}

void CUCSocketClient::OnConnect(int nErrorCode) 
{
	// TODO: Add your specialized code here and/or call the base class
	CMySocket::OnConnect(nErrorCode);
	fConnSvr = true;
}

void CUCSocketClient::OnAccept(int nErrorCode) 
{
	// TODO: Add your specialized code here and/or call the base class
	CMySocket::OnAccept(nErrorCode);
}

BOOL CUCSocketClient::ConnectServer(LPCTSTR lpszHostAddress, UINT nHostPort)
{

	if(!Create()) return FALSE;

	// Recv TimeOut 지정
	int nRecvTimeout = 180000; // 수신 Timeout 180초(3분)
	SetSockOpt(SO_RCVTIMEO, (char *)&nRecvTimeout, sizeof(nRecvTimeout), SOL_SOCKET);

	int		buffSize = SOCKET_BUFFSIZE;
	if (!SetSockOpt(SO_RCVBUF, &buffSize, 4, SOL_SOCKET))
	{
		Close();
		return FALSE;
	}
	if (!SetSockOpt(SO_SNDBUF, &buffSize, 4, SOL_SOCKET))
	{
		Close();
		return FALSE;
	}

	if(!Connect(lpszHostAddress, nHostPort))
	{
		Close();
		return FALSE;
	}

	AsyncSelect(m_hSocket, m_hWnd);

	// Send Logon Packet
	/*
	PACKET_HEADER	ph;
	char name[MAX_COMPUTERNAME_LENGTH+1];
	gethostname(name, sizeof name);
	hostent *hent = gethostbyname(name);

	ph.start = START_MARK;
	ph.cmd = 0xC1;
	memcpy(&ph.pr3, *hent->h_addr_list, 4);
	ph.ExtraDataLen = 0;
	Send(&ph, LEN_HEADER);
	*/
	
	fConnSvr = true;
	return TRUE;	
}

BOOL CUCSocketClient::ProcessPendingRead(BYTE *recvData)
{
	long	nLen = 0;

	if(m_BadPacket == TRUE) 
	{
		// 잘못된 Packet 수신한 경우 초기화
		nLen = Receive(&recvData[0], SOCKET_BUFFSIZE);
		memset(m_RecvData, 0, sizeof(m_RecvData));
		m_BadPacket = FALSE;
		return TRUE;
	}

	if(m_nRecvLen == 0) // 패킷 처음 ==> Length 부분을 일단 받자
	{
		m_nRecvIndex = 0;

		while(m_nRecvIndex < sizeof(PACKET_HEADER))
		{
			nLen = Receive(&recvData[m_nRecvIndex], sizeof(PACKET_HEADER) - m_nRecvIndex);
			if(nLen == 0) // Socket Closed
			{
				return FALSE;
			}
			if(nLen == SOCKET_ERROR)
			{
				if(WSAGetLastError() == WSAEWOULDBLOCK) 
					return TRUE; // 다음에 다시 받자
				else
					return FALSE;
			}
			m_nRecvIndex += nLen;
		}
		
		PACKET_HEADER ph;
		memcpy(&ph, recvData, sizeof(PACKET_HEADER));
		
		m_nRecvLen = m_nRecvIndex + ph.ExtraDataLen;

		if(m_nRecvIndex == m_nRecvLen) // 패킷 수신완료
		{
			if(recvData[0] == '!')
			{
				std::list<HWND>::iterator iter = m_listWND.begin();
				for (; iter != m_listWND.end(); *iter++)
				{
					HWND hWnd = *iter;
					::SendMessage(hWnd, UM_SOCKET_RECEIVE, (WPARAM)recvData, (LPARAM)m_nRecvLen);
				}
			}
			else if(recvData[0] == '#') // SEED256 암호화 ==> 풀어서 전송
			{
				DecrypAndSend(recvData, m_nRecvLen);
			}
			else
			{
				m_BadPacket = TRUE;
			}
			m_nRecvLen = 0; 
			m_nRecvIndex = 0;
			memset(m_RecvData, 0, sizeof(m_RecvData));
		}
	}
	else // 패킷 전송 중 ==> 패킷 완성때 까정 데이타 받자
	{
		if(m_nRecvLen > m_nRecvIndex)
		{
			//sprintf(szMSG, "++++%d / %d", m_nRecvIndex, m_nRecvLen); message_output(szMSG);
			nLen = Receive(&recvData[m_nRecvIndex], m_nRecvLen - m_nRecvIndex);

			if(nLen == 0)
			{
				PACKET_HEADER ph; memcpy(&ph, recvData, 32);
				return FALSE;
			}
			if(nLen == SOCKET_ERROR)
			{
				if(WSAGetLastError() == WSAEWOULDBLOCK) 
					return TRUE; // 다음에 다시 받자
				else
					return FALSE;
			}
			m_nRecvIndex += nLen;
		}

		if(m_nRecvIndex == m_nRecvLen) // 패킷 수신완료
		{
			if(recvData[0] == '!')
			{
				std::list<HWND>::iterator iter = m_listWND.begin();
				for (; iter != m_listWND.end(); *iter++)
				{
					HWND hWnd = *iter;
					::SendMessage(hWnd, UM_SOCKET_RECEIVE, (WPARAM)recvData, (LPARAM)m_nRecvLen);
				}
			}
			else if(recvData[0] == '#') // SEED256 암호화 ==> 풀어서 전송
			{
				DecrypAndSend(recvData, m_nRecvLen);
			}
			else
			{
				m_BadPacket = TRUE;
			}

			m_nRecvLen = 0; 
			m_nRecvIndex = 0;
			memset(m_RecvData, 0, sizeof(m_RecvData));
		}
	}
	return TRUE;
}

void CUCSocketClient::DecrypAndSend(BYTE *pData, int nLen)
{
	PACKET_HEADER ph;
	memcpy(&ph, pData, LEN_HEADER);

	BYTE sendData[40000];
	int  sendLen = 0;
	if(ph.ExtraDataLen > 0) // 복호화 진행
	{
		if(ph.Start == '#') // SEED256
		{
			int idx = LEN_HEADER;
			int cryptoCount = ph.ExtraDataLen / 16;

			for(int i=0; i<cryptoCount; i++)
			{
				SeedDecrypt(&pData[idx], pdwRoundKey);
				idx+= 16;
			}
			ph.Start = '!'; // 일반 전문으로 전환
			memcpy(&ph.ExtraDataLen, &pData[LEN_HEADER], 2);
			ph.ExtraCheckSum = GetExtraCheckSum((BYTE*)&pData[LEN_HEADER], ph.ExtraDataLen);
			memcpy(&sendData[sendLen], &ph, LEN_HEADER); sendLen += LEN_HEADER;
			memcpy(&sendData[sendLen], &pData[LEN_HEADER+4], ph.ExtraDataLen); sendLen += ph.ExtraDataLen;
		}
		else // 미규정 암호화==>그냥 전송
		{
			memcpy(&sendData[sendLen], &ph, LEN_HEADER); sendLen += LEN_HEADER;
			memcpy(&sendData[sendLen], &pData[LEN_HEADER], ph.ExtraDataLen); sendLen += ph.ExtraDataLen;
		}
	}
	else // 헤드부만 전송(일반 전문으로 전환)
	{
		ph.Start = '!';
		memcpy(&sendData[sendLen], &ph, LEN_HEADER); sendLen += LEN_HEADER;
	}

	std::list<HWND>::iterator iter = m_listWND.begin();
	for (; iter != m_listWND.end(); *iter++)
	{
		HWND hWnd = *iter;
		::SendMessage(hWnd, UM_SOCKET_RECEIVE, (WPARAM)sendData, (LPARAM)sendLen);
	}					
}

void CUCSocketClient::RegisterWnd(HWND hWnd)
{
	m_listWND.push_back(hWnd);
	int size = m_listWND.size();
}

void CUCSocketClient::UnRegisterWnd(HWND hWnd)
{
	m_listWND.remove(hWnd);
	int size = m_listWND.size();
}

// 암호화처리위해 중간 생성 by kks
bool CUCSocketClient::SendPacket(PACKET_HEADER ph, void *pExtraData) 
{
	
//	return TRUE; //임시

	if(ph.ExtraDataLen < 0) return false;
	if(ph.ExtraDataLen > 0 && pExtraData == NULL) return false;

	int nRet = 0;
	int totLen = 0;
	if(ph.Start == '!') //일반전문
	{
		totLen += LEN_HEADER;
		nRet += Send((BYTE*)&ph, LEN_HEADER);
		if(ph.ExtraDataLen > 0)
		{
			totLen += ph.ExtraDataLen;
			nRet += Send((BYTE*)pExtraData, ph.ExtraDataLen);
		}
	}
	else if(ph.Start == '#') // SEED256 암호화 by kks
	{
		if(ph.ExtraDataLen == 0) // 암호화 필요없음
		{
			totLen += LEN_HEADER;

			nRet += Send((BYTE*)&ph, LEN_HEADER);
		}
		else
		{
			// 암호화 작업함
			BYTE cryptoData[40000] = {0,};
			memcpy(&cryptoData[0], &ph.ExtraDataLen, 2);
			memcpy(&cryptoData[4], pExtraData, ph.ExtraDataLen);
			int targetLen = 4 + ph.ExtraDataLen;
			int cryptoCount = targetLen / 16;
			if((targetLen % 16) > 0) cryptoCount++;

			for(int i=0; i < cryptoCount; i++)
			{
				SeedEncrypt(&cryptoData[i*16], pdwRoundKey);
			}
			ph.ExtraDataLen = cryptoCount * 16;
			ph.ExtraCheckSum = GetExtraCheckSum((BYTE*)cryptoData, ph.ExtraDataLen);
			ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
			// 전문 전송함
			totLen += LEN_HEADER;
			nRet += Send((BYTE*)&ph, LEN_HEADER);
			totLen += ph.ExtraDataLen;
			nRet += Send(cryptoData, ph.ExtraDataLen);
		}
	}

	if(nRet == totLen) return true;
	else return false;
}

#ifdef _UNIS_4
	////////////////////////////////////////////////////////////////////////////////////////////////////////////
	// C# MainFrame을 위한 함수
	int CUCSocketClient::Send(BYTE* lpBuf, int nBufLen, int nFlags)
	{

		theApp.m_pCallbackSend((UINT)lpBuf, (UINT)nBufLen);
		return nBufLen;
	}

	void CUCSocketClient::SocketReceive(BYTE* pRecvBuf, int nRecvLen)
	{
		std::list<HWND>::iterator iter = m_listWND.begin();
		for (; iter != m_listWND.end(); *iter++)
		{
			HWND hWnd = *iter;
			::SendMessage(hWnd, UM_SOCKET_RECEIVE, (WPARAM)pRecvBuf, (LPARAM)nRecvLen);
		}
	}
#endif