#ifndef _UDPSOCK_H_
#define _UDPSOCK_H_

#include "StdAfx.h"
//#include "Structs.h"

#define WM_UDP_WINSOCK_SELECT		(WM_USER+120)

#define MAX_RECV_BUF_SIZE			4096

class CUDPSock
{
/*	
public:
	typedef struct tagDataPaket
	{
		tagDataPaket()
		{
			iDataLen = BUFSIZE + 8; // 4 is long, 1 is checksum, 3 is dumy
			nCheckSum = 0;
			memset(szData, 0, BUFSIZE);
		}
		void SetCheck()
		{
			nCheckSum = 0;
			for(int i=0; i<BUFSIZE; i++)
			{
				nCheckSum ^= szData[i];
			}
		}
		BOOL GetCheck()
		{
			BYTE nTmp = 0;
			for(int i=0; i<BUFSIZE; i++)
			{
				nTmp ^= szData[i];
			}
			
			return (nCheckSum == nTmp);
		}
		long iDataLen;	// reserved
		
		BYTE szData[BUFSIZE];
		BYTE nCheckSum;
		BYTE nDumy[3];	// dumy
	} DATAPACKET;
*/	
public:
	SOCKET				m_Sock;
	unsigned short		m_iPort;
	SOCKADDR_IN			m_addr;
	CString				m_strIP;
	
	CUDPSock();
	~CUDPSock();
	
	BOOL Create(HWND hWnd,
		UINT nSocketPort = 0,
		LPCTSTR lpszSocketAddress = NULL, 
		int nSocketType = SOCK_DGRAM,
		long lEvent = FD_READ | FD_WRITE | FD_OOB | FD_ACCEPT | FD_CONNECT | FD_CLOSE);
	void Close();
	int SendTo(const void* lpBuf, int nBufLen, LPCTSTR lpszHostAddress = NULL, int nFlags = 0);
	int SendTo(const void* lpBuf, int nBufLen, int nFlags = 0);
	
	void OnAccept(HWND hWnd, UINT message, WPARAM wParam, LPARAM lParam);
	int OnRead(char* szBuf);
	//   void OnRead(HWND hWnd, UINT message, WPARAM wParam, LPARAM lParam);
	void OnWrite(HWND hWnd, UINT message, WPARAM wParam, LPARAM lParam);
	void OnClose(HWND hWnd, UINT message, WPARAM wParam, LPARAM lParam);
	
	void ErrorMessage(HWND hwnd, char *error, int err_num = 0);
};

#endif