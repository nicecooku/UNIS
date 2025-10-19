// PopupPictureDlg.cpp : implementation file
//

#include "stdafx.h"
#include APP_HEADER_FILE
#include "PopupPictureDlg.h"
#include "../Common/UCMultiLang/UCMultiLang.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

#define MAX_FONT_SIZE	20
#define IMAGE_X			320
#define IMAGE_Y			240

extern System_Config	sc;

/////////////////////////////////////////////////////////////////////////////
// CPopupPictureDlg dialog


CPopupPictureDlg::CPopupPictureDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CPopupPictureDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CPopupPictureDlg)
	m_szID = _T("1");
	m_szName = _T("");
	m_szTerminal = _T("");
	m_szTime = _T("");
	//}}AFX_DATA_INIT
	m_Index = 0;
	m_pParent = pParent;
//	m_pImage = NULL;
	m_ImageType = 0;
	m_UserID = -1;
	m_TerminalID = -1;
	
	startY = 0;

	mouse_down = false;
}


void CPopupPictureDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CPopupPictureDlg)
	DDX_Control(pDX, IDC_USER_REGPICTURE, m_ctlRegPicture);
	DDX_Control(pDX, IDC_USER_PICTURE, m_ctlPicture);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CPopupPictureDlg, CDialog)
	//{{AFX_MSG_MAP(CPopupPictureDlg)
	ON_WM_PAINT()
	ON_WM_TIMER()
	ON_WM_CTLCOLOR()
	ON_WM_NCHITTEST()
	ON_WM_LBUTTONDOWN()
	ON_WM_LBUTTONUP()
	ON_WM_MOUSEMOVE()
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CPopupPictureDlg message handlers

void CPopupPictureDlg::RefreshControls()
{
	GetDlgItem(IDOK)->SetWindowText(theApp.multiLang->GetTextItem(TDM_OK));
}

BOOL CPopupPictureDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();

	//m_br1 = CreateSolidBrush(RGB(0,192,0)); 
	m_br1 = CreateSolidBrush(RGB(0,0,0)); 
	//m_br2 = CreateSolidBrush(RGB(192,255,192)); 
	m_br2 = CreateSolidBrush(RGB(100,100,100)); 
   	//m_br3 = CreateSolidBrush(RGB(0,255,255)); 
	m_br3 = CreateSolidBrush(RGB(0,0,0)); 

	RefreshControls();
	
	// TODO: Add extra initialization here
	DisplayWindow();
	SetColorButton();
	ModifyStyleEx(WS_EX_APPWINDOW, WS_EX_TOOLWINDOW, 0); // 작업표시줄에 안나오게
	
	if(sc.closetime > 0) SetTimer(1, sc.closetime*1000, NULL);
	
	ClearImage();
	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

BOOL CPopupPictureDlg::DestroyWindow() 
{
	if(m_br1) DeleteObject(m_br1);
	if(m_br2) DeleteObject(m_br2);
	if(m_br3) DeleteObject(m_br3);
	
	return CDialog::DestroyWindow();
}

void CPopupPictureDlg::OnPaint() 
{
	CPaintDC dc(this); // device context for painting

	ClearImage();

	char data[MAX_PATH];
	memset(data, 0, MAX_PATH);
	GetLocaleInfo(LOCALE_SYSTEM_DEFAULT, LOCALE_ICOUNTRY, data, MAX_PATH);	// data에 OS를 구분하여 각 국가의 전화 국가코드 얻음
	
	RECT rc;
	m_ctlPicture.GetClientRect(&rc);

	int nXPos, nYPos, nFontSize, nStep;
	nXPos = 10;
	nYPos = rc.bottom + 25;

	switch(sc.popupsize)
	{
	case 0:
		nFontSize = MAX_FONT_SIZE * 0.7;
		nStep = nFontSize+2;
		break;
	case 1:
		nFontSize = MAX_FONT_SIZE * 0.9;
		nStep = nFontSize+2;
		break;
	case 2:
		nFontSize = MAX_FONT_SIZE;
		nStep = nFontSize+2;
		break;
	}

	CDC *pDC = GetDC();
	pDC->SetBkMode(TRANSPARENT);
	CFont MyFont1, MyFont2;
	

	/*
	if( strcmp(data, "81") == 0 )
	{
		MyFont1.CreateFont(nFontSize, 0, 0, 0, FW_BOLD, FALSE, TRUE, 0,
				DEFAULT_CHARSET, OUT_DEFAULT_PRECIS, CLIP_DEFAULT_PRECIS,
				DEFAULT_QUALITY, DEFAULT_PITCH | FF_SWISS, "MS UI Gothic");
	}
	else 
	{
		MyFont1.CreateFont(nFontSize, 0, 0, 0, FW_SEMIBOLD, FALSE, TRUE, 0,
				DEFAULT_CHARSET, OUT_DEFAULT_PRECIS, CLIP_DEFAULT_PRECIS,
				DEFAULT_QUALITY, DEFAULT_PITCH | FF_SWISS, "Arial");
		
	}
	CFont* pOldFont = pDC->SelectObject(&MyFont1);
	*/

	/*
	CFont   font;
	LOGFONT lf;
	BOOL	bBold = TRUE;

	::GetObject((HFONT)GetStockObject(DEFAULT_GUI_FONT), sizeof(lf), &lf);
	lf.lfCharSet = DEFAULT_CHARSET;
	lf.lfWeight = bBold ? FW_BOLD : FW_NORMAL;
	lf.lfHeight = nFontSize;

	//strcpy(lf.lfFaceName, "Arial");
	strcpy(lf.lfFaceName, "MS Sans Serif");

	font.CreateFontIndirect(&lf);
	CFont* pOldFont = pDC->SelectObject(&font);
	
	//pDC->SetBkMode(RGB(255,255,255));
	*/

	CFont*	pFont;

	pFont = GetFont();
	LOGFONT	lf;
	pFont->GetLogFont(&lf);
	lf.lfHeight = nFontSize;
	lf.lfWeight = FW_BOLD;
	CFont	myFont;
	myFont.CreateFontIndirect(&lf);
	CFont* pOldFont = pDC->SelectObject(&myFont);
	pDC->SetBkMode(TRANSPARENT);
	
	//단말기 ID
	pDC->SetTextColor(RGB(255,255,255));
	pDC->TextOut(nXPos,nYPos,m_szTerminal);
	//사용자 ID
	//pDC->SetTextColor(RGB(0,0,160));  
	pDC->TextOut(nXPos,nYPos+(nStep),m_szID);
	//사용자 이름
	pDC->TextOut(nXPos,nYPos+(nStep*2),m_szName);
	//시각
	//pDC->SetTextColor(RGB(255,0,0));
	pDC->TextOut(nXPos,nYPos+(nStep*3),m_szTime.Right(8));
	
	CString strIndex;
	GetClientRect(&rc);
	strIndex.Format("%d", m_Index+1);
	pDC->SetTextColor(RGB(255,255,255));
	pDC->TextOut(rc.right/2-2, 2, strIndex);

	pDC->SelectObject(pOldFont);
	myFont.DeleteObject();

	ReleaseDC (pDC);

	if(m_RegPicture.IsValidImage() == FALSE)
		m_ctlRegPicture.ShowWindow(SW_HIDE);
	else
		m_ctlRegPicture.ShowWindow(SW_NORMAL);

}

void CPopupPictureDlg::OnTimer(UINT nIDEvent) 
{
	// TODO: Add your message handler code here and/or call default
	KillTimer(1);
		
	OnOK();

	CDialog::OnTimer(nIDEvent);
}

void CPopupPictureDlg::ClearImage()
{
	RECT rect;	
	HDC  hDC;     	
	
	hDC = ::GetDC(m_ctlPicture.m_hWnd);
	::GetClientRect(m_ctlPicture.m_hWnd, &rect);

	int WindowX = 0;
	int WindowY = 0;

	switch(sc.popupsize) 
	{
	case 0:
		WindowX = IMAGE_X*0.7 - 10;
		WindowY = IMAGE_Y*0.7;
		break;
	case 1:
		WindowX = IMAGE_X*0.85 - 10;
		WindowY = IMAGE_Y*0.85;
		break;
	case 2:
		WindowX = IMAGE_X*0.9 - 10;
		WindowY = IMAGE_Y*0.9;
		break;
	}
	m_ctlPicture.SetWindowPos(NULL, 10, 20, WindowX, WindowY, SWP_NOREDRAW);
	m_ctlRegPicture.SetWindowPos(NULL, 10+rect.right-WindowX*0.4, rect.bottom+25, WindowX*0.4, WindowY*0.4, SWP_NOREDRAW);
	
//	CBrush brush;
//	CBrush* pOldBrush;
//	brush.CreateSolidBrush(RGB (255,255,255));
//	pOldBrush = (CBrush*) SelectObject (hDC, &brush);
//	FillRect(hDC, &rect, brush);
//	SelectObject (hDC, pOldBrush);
//	brush.DeleteObject();


///	FCWin32::DrawImage(m_Picture, hDC, 2, 2);
	// Stretch image on central of hdc's region and keeping image's aspect
	//::GetClientRect(m_ctlPicture.m_hWnd, &rect);
	FCWin32::DrawImageAspect (m_Picture, hDC, rect);
	::ReleaseDC(m_ctlPicture.m_hWnd, hDC);


	hDC = ::GetDC(m_ctlRegPicture.m_hWnd);
	::GetClientRect(m_ctlRegPicture.m_hWnd, &rect);

	FCWin32::DrawImageAspect (m_RegPicture, hDC, rect);
	::ReleaseDC(m_ctlRegPicture.m_hWnd, hDC);

}

void CPopupPictureDlg::OnOK() 
{
	// TODO: Add extra validation here
	SavePosition();

	KillTimer(1);

	m_Picture.Destroy();
	m_RegPicture.Destroy();

	// 부모 윈도우에 알림
	if(m_ImageType)
		m_pParent->PostMessage(UM_SAVED_PICTURE_WINDOW_CLOSED, 0, m_Index);	
	else
		m_pParent->PostMessage(UM_PICTURE_WINDOW_CLOSED, 0, m_Index);	
	
	DestroyWindow();
}

void CPopupPictureDlg::SavePosition()
{
	RECT rect;	
	GetWindowRect(&rect);

	// 위치 이동이 있으면 저장
	if(rect.left != m_xPos || rect.top != m_yPos)	
	{
		m_xPos = rect.left;
		m_yPos = rect.top;
		SetPopupPosition();
	}
}

void CPopupPictureDlg::InitImage(BYTE* pPicData)
{
	PICTURE_HEADER PicHeader; memset(&PicHeader, 0, sizeof(PICTURE_HEADER));
	if(pPicData)
	{
		memcpy(&PicHeader, pPicData, sizeof(PICTURE_HEADER));
		long ImageLen = PicHeader.Size;

		if(ImageLen > 0)
		{
			m_Picture.Destroy();
			memcpy(m_JPGImage, &pPicData[8], ImageLen);
			m_Picture.Load((BYTE*)m_JPGImage, ImageLen, IMG_JPG);
			//m_RegPicture.Destroy();
			//LoadRegPicture(m_UserID, &m_RegPicture);
			Invalidate();
		}
	}
}

void CPopupPictureDlg::InitData(long TerminalID, int UserID, LPCSTR UserName, CString DateTime, BYTE* pPictureData)
{
	m_UserID = UserID;
	m_TerminalID = TerminalID;
	
	char tFormat1[30]={0,};
	PICTURE_HEADER PicHeader; memset(&PicHeader, 0, sizeof(PICTURE_HEADER));
	if(pPictureData || m_ImageType)
	{
		if(pPictureData)
		{
			memcpy(&PicHeader, pPictureData, sizeof(PICTURE_HEADER));
			long JPGImageLen = PicHeader.Size;

#ifdef _DEBUG
			char szOut[1024];
			sprintf(szOut, "RealPicture Length : %d", JPGImageLen);
			message_output(szOut);
#endif
			if(JPGImageLen > sizeof(PICTURE_HEADER) && JPGImageLen <= SIZE_PICTURE)
			{
				memcpy(m_JPGImage, &pPictureData[sizeof(PICTURE_HEADER)], JPGImageLen);
				m_Picture.Load((BYTE*)m_JPGImage, JPGImageLen, IMG_JPG);
				//LoadRegPicture(UserID, &m_RegPicture);
			}
		}
	}
	
	if(UserID == -1)
		m_szID.Format("%s: ********", theApp.multiLang->GetTextItem(TDS_USERID));
	else
	{
		sprintf(tFormat1, "%s: %%0%dd", theApp.multiLang->GetTextItem(TDS_USERID),	sc.uidCipher);
		m_szID.Format(tFormat1, UserID);

	}
	m_szName.Format("%s: %s", theApp.multiLang->GetTextItem(TDS_NAME),	UserName);

	sprintf(tFormat1, "%s: %%0%dd", theApp.multiLang->GetTextItem(TDS_TERMINALID),
		sc.tidCipher);
	m_szTerminal.Format(tFormat1, TerminalID);

	m_szTime = DateTime;
}

void CPopupPictureDlg::DisplayWindow()
{
	// 저장되어 있는 윈도우 위치 가져오기
	GetPopupPosition();

	// 기록이 없으면 화면 상단에 표시
	if(m_xPos==0 && m_yPos==0)
	{
		RECT rect;	
		GetClientRect(&rect);
		m_xPos = (rect.right + 5) * m_Index + 1; 
	}

	int WindowX = 0;
	int WindowY = 0;

	RECT rc;
	
	switch(sc.popupsize) 
	{
	case 0:
		WindowX = IMAGE_X*0.7 + 10;
		WindowY = IMAGE_Y*0.7 + 130;
		break;
	case 1:
		WindowX = IMAGE_X*0.85 + 10;
		WindowY = IMAGE_Y*0.85 + 160;
		break;
	case 2:
		WindowX = IMAGE_X*0.9 + 10;
		WindowY = IMAGE_Y*0.9 + 160;
		break;
	}
	SetWindowPos(&wndTopMost, m_xPos, m_yPos, WindowX, WindowY, SWP_NOOWNERZORDER);  // 100%
	GetClientRect(&rc);
	GetDlgItem(IDOK)->SetWindowPos(NULL, rc.left+10, rc.bottom-30, rc.right-20, 20, SWP_NOOWNERZORDER);	// 버튼

	if(m_ImageType)
	{
		SetWindowPos(&wndTopMost, m_xPos, m_yPos, WindowX, WindowY, SWP_NOOWNERZORDER);  // 70%
		GetClientRect(&rc);
		GetDlgItem(IDOK)->SetWindowPos(NULL, rc.left+10, rc.bottom-30, rc.right-20, 20, SWP_NOOWNERZORDER);	// 버튼
		return;
	}

	Invalidate(TRUE);
}

UINT CPopupPictureDlg::OnNcHitTest(CPoint point) 
{
	UINT uHit = CDialog::OnNcHitTest(point);

//    if(HTCLIENT == uHit)
//	{
//		return HTCAPTION;
//	}

    return uHit;
}

void CPopupPictureDlg::SetPopupPosition()
{
	CString szSection;
	szSection.Format("Popup%d", m_Index+1);
	// 현재 윈도우 위치 저장
	//AfxGetApp()->WriteProfileInt( szSection, "XPos", m_xPos);
	//AfxGetApp()->WriteProfileInt( szSection, "YPos", m_yPos);
}

void CPopupPictureDlg::GetPopupPosition()
{
	CString szSection;
	szSection.Format("Popup%d", m_Index+1);
	// 저장된 윈도우 위치 가져오기
//	m_xPos = AfxGetApp()->GetProfileInt( szSection, "XPos", 0);
//	m_yPos = AfxGetApp()->GetProfileInt( szSection, "YPos", 0);

	
	RECT rect;	
	GetWindowRect(&rect);
	if(m_ImageType)
	{
		RECT rc, rc2;

		m_pParentClient->GetWindowRect(&rc);
		GetClientRect(&rc2);
		m_xPos = rc.right-rc2.right;
		m_yPos = rc.top;
		return;
	}

	int cxScreen, cyScreen;
	cxScreen = GetSystemMetrics(SM_CXSCREEN);
	cyScreen = GetSystemMetrics(SM_CYSCREEN);

	// 알람 사용시 공간 줄어듦 by kks
	if(sc.almPopupMax > 10) cyScreen -= 350;
	else if(sc.almPopupMax > 0) cyScreen -= 250;

	int NumberPerLine = cxScreen / (rect.right-rect.left);
	int NumberPerRow = cyScreen / (rect.bottom-rect.top);
	int CurIndex = m_Index >= NumberPerLine ? m_Index % NumberPerLine : m_Index; 
	int CurRow = m_Index >= NumberPerLine ? m_Index / NumberPerLine : 0; 

	if(m_Index != 0)
	{
		// 실제 화면 사이즈를 계산해서 maxpopup을 설정한다.
		sc.maxpopup = min(sc.maxpopup, NumberPerLine * NumberPerRow);
	}

	m_xPos = (rect.right-rect.left)*CurIndex + 10;
	m_yPos = (rect.bottom-rect.top)*CurRow + 10;
	m_yPos += startY; // 알람사용시 지정 Y 이상부터 사용(by kks)

}

BOOL CPopupPictureDlg::LoadRegPicture(long UserID, FCObjImage* pObjImage)
{
	BYTE	retVal;
	ZeroMemory(m_PictureData, sizeof(m_PictureData));

	CString strQuery;
	DWORD	dwLen = 0;
	strQuery.Format("where L_UId = %d", UserID);
	retVal = theApp.udb.dbRecordRead("iUserPicture", 1, strQuery,
				"B_Picture", COL_LVBINARY, m_PictureData, sizeof m_PictureData, &dwLen);

	if(RSP_OK == retVal)
	{
		if(IsValidPicture(m_PictureData, dwLen))
		{
			pObjImage->Load((BYTE*)m_PictureData, dwLen, IMG_JPG);
		}

		return TRUE;
	}
	return FALSE;
}

BOOL CPopupPictureDlg::LoadRegPicture(BYTE* pRegPictureData, int RegPictureLen)
{
	m_RegPicture.Load(pRegPictureData, RegPictureLen, IMG_JPG);
	
	return TRUE;
}

HBRUSH CPopupPictureDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		HBRUSH B;
		if(m_ImageType == 0)
		{
			if(m_Index == 0)
	   			B = m_br1; 
			else
	   			B = m_br2; 
		}
		else
		{
   			B = m_br3; 
		}
     	return (HBRUSH) B;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

void CPopupPictureDlg::SetColorButton()
{
	VERIFY(m_btnOK.Attach(IDOK, this, BUTTONCOLOR, BLACK, DKGRAY));
}

void CPopupPictureDlg::OnLButtonDown(UINT nFlags, CPoint point) 
{
	mouse_down = true;	
	SetCapture();

	GetWindowRect(&curRect);
	ptMouseDown = point;

	SetCursor(AfxGetApp()->LoadStandardCursor(IDC_SIZEALL));
	CDialog::OnLButtonDown(nFlags, point);
}

void CPopupPictureDlg::OnLButtonUp(UINT nFlags, CPoint point) 
{
	mouse_down = false;	
	ReleaseCapture();
	SetCursor(AfxGetApp()->LoadStandardCursor(IDC_ARROW));
	
	SetRect(&curRect, curRect.left + (point.x - ptMouseDown.x),
					  curRect.top + (point.y - ptMouseDown.y),
					  curRect.right + (point.x - ptMouseDown.x),
					  curRect.bottom + (point.y - ptMouseDown.y));
	MoveWindow(&curRect, TRUE);
	
	CDialog::OnLButtonUp(nFlags, point);
}

void CPopupPictureDlg::OnMouseMove(UINT nFlags, CPoint point) 
{
	if(mouse_down)
	{
		SetRect(&curRect, curRect.left + (point.x - ptMouseDown.x),
						  curRect.top + (point.y - ptMouseDown.y),
						  curRect.right + (point.x - ptMouseDown.x),
						  curRect.bottom + (point.y - ptMouseDown.y));
		MoveWindow(&curRect, TRUE);
	}
	CDialog::OnMouseMove(nFlags, point);
}

