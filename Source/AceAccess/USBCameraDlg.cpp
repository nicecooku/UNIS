// USBCameraDlg.cpp : implementation file
//

#include "stdafx.h"
#include "AceAccess.h"
#include "USBCameraDlg.h"
#include "JpegFile.h"

#pragma comment(lib, "vfw32.lib")

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

#define 	wCapWidth   320
#define 	wCapHeight  240
#define 	wCapBitCount  24
#define 	CaptureInterval  30
#define	WM_USER_MSG_FRAME_DONE (WM_USER + 123)

LRESULT FAR PASCAL FrameCallbackProc(HWND hWnd, LPVIDEOHDR lpVHdr);
LPVIDEOHDR	  _lpLastVHdr = NULL;

////////////// 콜백함수 /////////////////
LRESULT FAR PASCAL FrameCallbackProc(HWND hWnd, LPVIDEOHDR lpVHdr)
{
	_lpLastVHdr= lpVHdr; //save ptr for drawing
	
	::AfxGetMainWnd()->PostMessage(WM_USER_MSG_FRAME_DONE, 0, (LPARAM)lpVHdr);
	
   return TRUE;
}

/////////////////////////////////////////////////////////////////////////////
// CUSBCameraDlg dialog


CUSBCameraDlg::CUSBCameraDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CUSBCameraDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CUSBCameraDlg)
		// NOTE: the ClassWizard will add member initialization here
	//}}AFX_DATA_INIT
}


void CUSBCameraDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CUSBCameraDlg)
		// NOTE: the ClassWizard will add DDX and DDV calls here
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CUSBCameraDlg, CDialog)
	//{{AFX_MSG_MAP(CUSBCameraDlg)
	ON_BN_CLICKED(IDC_BT_SNAPSHOT, OnBtCapture)
	ON_WM_CTLCOLOR()
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CUSBCameraDlg message handlers

void CUSBCameraDlg::OnBtCapture() 
{
	if(m_is_cam)
	{
		int Height = m_InputBmp.bmiHeader.biHeight;
		int Width = m_InputBmp.bmiHeader.biWidth;
		
		if(m_InputBmp.bmiHeader.biCompression > 0)
		{
			LPSTR lpGetData;
			HANDLE m_hDeImg;
			m_hDeImg = ICImageDecompress(m_hID, 0, &m_InputBmp, (void*)_lpLastVHdr->lpData, &m_OutputBmp);
			
			if (m_hDeImg)
			{
				LPBITMAPINFOHEADER lpbm = (LPBITMAPINFOHEADER)GlobalLock(m_hDeImg);
				lpGetData =  (LPSTR)((LPBYTE)lpbm + lpbm->biSize);
				
				if(lpGetData)
				{
					LPBYTE lpData;
					lpData = new BYTE[Height*Width*3];
					ZeroMemory(lpData, Height*Width*3);
					
					if(m_OutputBmp.bmiHeader.biBitCount == 16)
					{
						RGB16ToRGB24((LPBYTE)lpGetData, lpData, Width, Height);       //ViewOne
					}
					else
					{
						memcpy(lpData, lpGetData, m_OutputBmp.bmiHeader.biSizeImage);    //아직모름 ?
						BGRFromRGB(lpData, Width, Height);   
					}
					
					VertFlipBuf(lpData, Width*3, Height);                         // 이미지상하회전
					RGBToJpegFile("c:\\IMGTemp001.jpg", lpData, Width, Height, TRUE, 65);
					delete lpData;
				}
				
				GlobalUnlock(m_hDeImg);
				GlobalFree(m_hDeImg);
			}
		}
		else
		{
			BGRFromRGB(_lpLastVHdr->lpData, Width, Height);                                 // RGB순서로 변환
			VertFlipBuf(_lpLastVHdr->lpData, _lpLastVHdr->dwBufferLength / Height, Height); // 이미지상하회전
			RGBToJpegFile("c:\\IMGTemp001.jpg", _lpLastVHdr->lpData, Width, Height, TRUE, 65);
		}
		
		capDriverDisconnect(m_hWndC);
		m_hWndC = NULL;
		delete(m_hWndC);
	}
	
   CDialog::OnOK();
}

BOOL CUSBCameraDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	SetWindowText(theApp.multiLang->GetTextItem(TDM_CAPTURE));
	GetDlgItem(IDC_BT_SNAPSHOT)->SetWindowText(theApp.multiLang->GetTextItem(TDM_SAVE));
	

	if(!InitVideoCapture())
	{
		CDialog::OnCancel();
	    return FALSE;
	}
	
	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

bool CUSBCameraDlg::InitVideoCapture()
{
   HWND hWndC = NULL;

	hWndC = capCreateCaptureWindow (
		(LPSTR) "User Capture Window", // window name if pop-up 
		WS_CHILD | WS_VISIBLE,       // window style 
		5, 5, wCapWidth, wCapHeight,              // window position and dimensions
		(HWND) m_hWnd, 
		(int) 0 /* child ID */); 

	m_hWndC = hWndC;
	m_is_cam = FALSE;

	//캡쳐할 드라이버를 찾은 후 연결 설정.
	for(int i=0;i<10;i++)
	{
		m_is_cam = capDriverConnect(hWndC, i);
		if (m_is_cam)
		{
			m_driverID = i;
			break;
		}
	}

	if (m_is_cam)
	{
		//캡쳐할 드라이버의 지원능력을 얻는다.
		CAPDRIVERCAPS CapDrvCaps; 
		capDriverGetCaps(hWndC, &CapDrvCaps, sizeof (CAPDRIVERCAPS)); 
		
		//캡쳐할 윈도우의 상태를 얻는다.
		CAPSTATUS CapStatus;
		capGetStatus(hWndC, &CapStatus, sizeof (CAPSTATUS)); 
		
		capGetVideoFormat(hWndC, &m_InputBmp, sizeof(BITMAPINFO));
		m_InputBmp.bmiHeader.biPlanes = 1;
		//m_InputBmp.bmiHeader.biCompression = 0;
		//m_InputBmp.bmiHeader.biBitCount = wCapBitCount;
		m_InputBmp.bmiHeader.biHeight = wCapHeight;
		m_InputBmp.bmiHeader.biWidth = wCapWidth;
		m_InputBmp.bmiHeader.biSizeImage = wCapHeight * wCapWidth * (m_InputBmp.bmiHeader.biBitCount / 8);
		BOOL ret = capSetVideoFormat(hWndC, &m_InputBmp, sizeof(BITMAPINFO));
		if (!ret)
		{
			AfxMessageBox("capSetVideoFormat fail.\n Please check driver");
			return false;
		}
		
		if(m_InputBmp.bmiHeader.biCompression > 0)
		{
			m_hID = GetDeCompressor();
			m_OutputBmp = m_InputBmp;
			m_OutputBmp.bmiHeader.biCompression = 0;
		}

		//콜백 함수 지정.
		capSetCallbackOnFrame(hWndC, FrameCallbackProc);  
		
		//캡쳐윈도우에 프리뷰 모드로 디스플레이 시작.
		capPreviewRate( hWndC, CaptureInterval );
		capPreview( hWndC, true );
		
		m_hDrawDib = DrawDibOpen(); 
	}
	else
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_ERR_WEBCAM));
		return FALSE;
	}


	return true;
}

HIC CUSBCameraDlg::GetDeCompressor()
{
	HIC   hIC;
	hIC = ICOpen(1667524982, m_InputBmp.bmiHeader.biCompression,ICMODE_DECOMPRESS);
	return hIC;
}

HBRUSH CUSBCameraDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}
