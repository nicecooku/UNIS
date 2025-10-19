// RegFaceDlg.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "RegFaceDlg.h"
#include "ViewMonitor.h"
#include "InfoEmployeDlg.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CRegFaceDlg dialog

CRegFaceDlg::CRegFaceDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CRegFaceDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CRegFaceDlg)
		// NOTE: the ClassWizard will add member initialization here
	mouse_down = false;
	m_nStepNum = 0;
	m_nCurrStep = 0;
	m_pFaceData = NULL;
	m_pFaceLen = NULL;
	//}}AFX_DATA_INIT

	memset(&m_fd, 0, sizeof(m_fd));
}

void CRegFaceDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CRegFaceDlg)
	DDX_Control(pDX, IDC_ST_FACE_IMAGE, m_stFaceImage);
	DDX_Control(pDX, IDC_PROGRESS1, m_ProgCtrl);
	DDX_Control(pDX, IDC_CB_TERMINAL, m_cbTerminal);
	//}}AFX_DATA_MAP
}

BEGIN_MESSAGE_MAP(CRegFaceDlg, CDialog)
	//{{AFX_MSG_MAP(CRegFaceDlg)
	ON_MESSAGE(UM_SOCKET_RECEIVE, OnSocketReceive)
	ON_BN_CLICKED(IDC_BT_START, OnBtStart)
	ON_WM_LBUTTONDOWN()
	ON_WM_LBUTTONUP()
	ON_WM_MOUSEMOVE()
	ON_CBN_SELCHANGE(IDC_CB_TERMINAL, OnSelchangeCbTerminal)
	ON_BN_CLICKED(IDC_BT_CANCEL, OnBtCancel)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CRegFaceDlg message handlers
LRESULT CRegFaceDlg::OnSocketReceive(BYTE* rcvBuf, long rcvLen)
{
	PACKET_HEADER ph;
	memcpy(&ph, rcvBuf, LEN_HEADER);
	int idx = 0;

	switch(ph.Command)
	{
		case CMD_SEND_FACE_REG:
			m_nStepNum = ph.Param1;
			m_nCurrStep = ph.Param2;

			if(m_nCurrStep == 0)
			{
				// 시작
				m_ProgCtrl.SetRange(m_nCurrStep, m_nStepNum);
				memset(&m_fd, 0, sizeof(m_fd));
				m_fd.Length = sizeof(FACE_DATA);
				m_fd.FaceInfo = new FACE_BLOCK[m_nStepNum];
				m_fd.FaceNumber = 0;
			}
			if(rcvBuf[LEN_HEADER] == 0x08)
			{
				// Face
				int len = 0;
				memcpy(&len, &rcvBuf[LEN_HEADER+1], 2);
				m_fd.FaceInfo[m_nCurrStep].Data = new BYTE[len];
				m_fd.FaceInfo[m_nCurrStep].Length = len;
				memcpy(m_fd.FaceInfo[m_nCurrStep].Data, &rcvBuf[LEN_HEADER+3], len); 
				m_fd.FaceNumber ++;
				//m_ProgCtrl.StepIt();
				m_ProgCtrl.SetPos(m_fd.FaceNumber);

				if(m_nStepNum == 3)
				{
					// 간편 등록
					switch(m_nCurrStep)
					{
						case 0 : m_stFaceImage.SetBitmap((HBITMAP)m_img_uup); break;
						case 1 : m_stFaceImage.SetBitmap((HBITMAP)m_img_ddown); break;
						//case 2 : m_stFaceImage.SetBitmap((HBITMAP)m_img_ddown); break;
					}
				}
				else
				{
					// 일반 등록
					switch(m_nCurrStep)
					{
						case 0 : m_stFaceImage.SetBitmap((HBITMAP)m_img_up); break;
						case 1 : m_stFaceImage.SetBitmap((HBITMAP)m_img_uup); break;
						case 2 : m_stFaceImage.SetBitmap((HBITMAP)m_img_down); break;
						case 3 : m_stFaceImage.SetBitmap((HBITMAP)m_img_ddown); break;
						//case 4 : m_stFaceImage.SetBitmap((HBITMAP)m_img_ddown); break;
					}
				}
				
			}
			if(m_nCurrStep == m_nStepNum-1)
			{
				// 완료
				int idx = 4;
				memcpy(&m_pFaceData[idx], &m_fd.FaceType, 4); idx += 4;
				memcpy(&m_pFaceData[idx], &m_fd.FaceNumber, 4); idx += 4;
				for(int i = 0; i < m_fd.FaceNumber; i++)
				{
					memcpy(&m_pFaceData[idx], &m_fd.FaceInfo[i].Length, 4); idx += 4;
					idx += 4; // Reserved
					memcpy(&m_pFaceData[idx], m_fd.FaceInfo[i].Data, m_fd.FaceInfo[i].Length); idx += m_fd.FaceInfo[i].Length;
				}
				memcpy(m_pFaceData, &idx, sizeof(idx));
				*m_pFaceLen = idx;

				InitFaceData(&m_fd);
				GetDlgItem(IDC_BT_START)->EnableWindow(TRUE);
				GetDlgItem(IDC_BT_CANCEL)->EnableWindow(FALSE);
				
			}
			break;
	}
	return 0L;
}

BOOL CRegFaceDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	// TODO: Add extra initialization here
	//GetIdNameToCombo(GetDlgItem(IDC_CB_TERMINAL), theApp.udb, "tTerminal", "where L_Type <> 2", sc.tidCipher, TRUE);

	GetDlgItem(IDC_BT_START)->SetWindowText(theApp.multiLang->GetTextItem(TDM_START));
	GetDlgItem(IDC_BT_CANCEL)->SetWindowText(theApp.multiLang->GetTextItem(TDM_CANCEL));
	GetDlgItem(IDOK)->SetWindowText(theApp.multiLang->GetTextItem(TDM_EXIT));

	GetDlgItem(IDC_BT_START)->EnableWindow(TRUE);
	GetDlgItem(IDC_BT_CANCEL)->EnableWindow(FALSE);

	m_img_start.LoadBitmap(IDB_FACE_START);
	m_img_up.LoadBitmap(IDB_FACE_UP);
	m_img_uup.LoadBitmap(IDB_FACE_UUP);
	m_img_down.LoadBitmap(IDB_FACE_DOWN);
	m_img_ddown.LoadBitmap(IDB_FACE_DDOWN);

	m_stFaceImage.SetBitmap((HBITMAP)m_img_start);

	//hwang: 이미지 사이즈 고정
	int nBtnWidth = 93;
	int nBtnHeight = 23;
	int nBtnGap = 10;
	int nImgWidth = 300;
	int nImgHeight = 200;
	CRect dlgRect, screenRect;
	GetWindowRect(&dlgRect);
	ScreenToClient(&dlgRect);	
	MoveWindow(dlgRect.left, dlgRect.top, 319, 306);
		
	GetDlgItem(IDC_ST_FACE_IMAGE)->MoveWindow(6, 12, nImgWidth, nImgHeight);

	GetDlgItem(IDC_PROGRESS1)->MoveWindow(6, 12 + nImgHeight + 10, nImgWidth, 18);

	GetDlgItem(IDC_CB_TERMINAL)->MoveWindow(6, 12 + nImgHeight + 10 + 18 + 5, nImgWidth, 20);

	GetDlgItem(IDC_BT_START)->MoveWindow(6 , 12 + nImgHeight + 12 + 18 + 3 + 20 + 5, nBtnWidth, nBtnHeight);
	GetDlgItem(IDC_BT_CANCEL)->MoveWindow(6 + nBtnWidth + nBtnGap, 12 + nImgHeight + 12 + 18 + 3 + 20 + 5, nBtnWidth, nBtnHeight);
	GetDlgItem(IDOK)->MoveWindow(6 + nBtnWidth*2 + nBtnGap*2 , 12 + nImgHeight + 12 + 18 + 3 + 20 + 5, nBtnWidth, nBtnHeight);
	
	CInfoEmployeDlg *pParent = (CInfoEmployeDlg *)GetParent();
	if(pParent != NULL)
	{
		this->CenterWindow(pParent);
	}	
	//~hwang
	
	m_ProgCtrl.SetRange(0, 0); 

	theApp.pSocket->RegisterWnd(m_hWnd);

	// 모니터링 단말기 정보에서 연결된 단말기만 읽어서 추가함
	CString strQ;
	strQ="where L_AuthType > 3 and L_AuthType < 8";	
	BYTE retVal = theApp.udb.dbFetchRead("tTerminal", 5, strQ,
		"L_ID", COL_LONG, &d_id, sizeof d_id, &l_id,
		"C_Name", COL_VCHAR, d_name, sizeof d_name, &l_name,
		"C_IPAddr", COL_VCHAR, d_ipAddr, sizeof d_ipAddr, &l_ipAddr,
		"L_Status", COL_LONG, &d_status, sizeof d_status, &l_status,
		"L_AuthType", COL_LONG, &d_AuthType, sizeof d_AuthType, &l_AuthType);

	while(retVal == RSP_OK)
	{
		retVal = theApp.udb.dbFetchGet();
		if(retVal == RSP_OK)
		{
			TERMINAL_AUTHTYPE at; memset(&at, 0, sizeof(at));
			memcpy(&at, &d_AuthType, sizeof(at));

			char szTerminalID[10];
			strcpy(szTerminalID, Val2Str(d_id, sc.tidCipher));
			int nItem = ((CViewMonitor*)theApp.pChildView[VIEW_MONITOR])->m_lcterminal.FindItemWithColumnID(TSL_TERMINAL, szTerminalID, LVFI_PARTIAL);
			if(nItem < 0) continue; // 해당 단말기 없음

			CString str;
			str = ((CViewMonitor*)theApp.pChildView[VIEW_MONITOR])->m_lcterminal.GetItemText(nItem, TSL_STATUS);
			if(str != theApp.multiLang->GetTextItem(TDS_DISCONNECT))
			{
				str.Format("%s : %s", szTerminalID, d_name);
				m_cbTerminal.AddString(str);
			}
		}
	}

	retVal = theApp.udb.dbFetchEnd();


	/*
	CString str, strID, strName;
	int pos;

	int nCount = ((CViewMonitor*)theApp.pChildView[VIEW_MONITOR])->m_lcterminal.GetItemCount();
	for(int idx = 0; idx < nCount; idx++)
	{
		str = ((CViewMonitor*)theApp.pChildView[VIEW_MONITOR])->m_lcterminal.GetItemText(idx, 3);
		if(str != theApp.multiLang->GetTextItem(TDS_DISCONNECT)) 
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

			str.Format("%s : %s", strID, strName);
			m_cbTerminal.AddString(str);
		}
	}
	*/

	// INI 에서 마지막 연결된 단말기를 가져온다.
	char szTerminal[64]={0,};
	GetPrivateProfileString("Client Config", "FaceRegTerminal", "", szTerminal, sizeof(szTerminal), theApp.m_szINIPath);
	if(strlen(szTerminal) == 0)
		m_cbTerminal.SetCurSel(0);
	else
		m_cbTerminal.SetCurSel(m_cbTerminal.FindString(0, szTerminal));

	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CRegFaceDlg::OnSelchangeCbTerminal() 
{
	// TODO: Add your control notification handler code here
}


void CRegFaceDlg::OnBtStart() 
{
	// TODO: Add your control notification handler code here
	UpdateData(TRUE);

	GetDlgItem(IDC_BT_START)->EnableWindow(FALSE);
	GetDlgItem(IDC_BT_CANCEL)->EnableWindow(TRUE);

	m_stFaceImage.SetBitmap((HBITMAP)m_img_start);

	m_nCurrStep = 0; 
	m_nStepNum = 0;
	memset(m_pFaceData, 0, SIZE_FACE);
	m_ProgCtrl.SetRange(0, 0); 

	char szTerminal[64]={0,};
	m_cbTerminal.GetWindowText(szTerminal, sizeof(szTerminal));
	WritePrivateProfileString("Client Config", "FaceRegTerminal", szTerminal, theApp.m_szINIPath);

	PACKET_HEADER ph; memset(&ph, 0, sizeof(PACKET_HEADER));

	ph.Start = START_MARK;
	ph.Command = CMD_SEND_FACE_REG;
	ph.ClientID = sc.cid;;
	ph.TerminalID = atoi(szTerminal);
	ph.Param1 = 0;
	ph.Param2 = 0;
	ph.Param3[0] = 0x00; // Registration Type (N/A)
	ph.Param3[1] = 0x00; // Start
	memset(ph.ErrorCode, 0x30, LEN_ERRORCODE);
	ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
	ph.ExtraCheckSum = 0;
	theApp.pSocket->SendPacket(ph);

	GetDlgItem(IDC_BT_START)->EnableWindow(FALSE);

}

void CRegFaceDlg::OnBtCancel() 
{
	// TODO: Add your control notification handler code here
	UpdateData(TRUE);

	GetDlgItem(IDC_BT_START)->EnableWindow(TRUE);
	GetDlgItem(IDC_BT_CANCEL)->EnableWindow(FALSE);

	// 진행중이던 작업이 있는 경우 메모리 초기화
	InitFaceData(&m_fd);

	m_nCurrStep = 0;
	m_ProgCtrl.SetRange(0, 0); 

	char szTerminal[64]={0,};
	m_cbTerminal.GetWindowText(szTerminal, sizeof(szTerminal));

	PACKET_HEADER ph; memset(&ph, 0, sizeof(PACKET_HEADER));

	ph.Start = START_MARK;
	ph.Command = CMD_SEND_FACE_REG;
	ph.ClientID = sc.cid;;
	ph.TerminalID = atoi(szTerminal);
	ph.Param1 = 0;
	ph.Param2 = 0;
	ph.Param3[0] = 0x00; // Registration Type (N/A)
	ph.Param3[1] = 0x01; // Cancel
	memset(ph.ErrorCode, 0x30, LEN_ERRORCODE);
	ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
	ph.ExtraCheckSum = 0;
	theApp.pSocket->SendPacket(ph);

}


void CRegFaceDlg::OnOK() 
{
	// TODO: Add extra validation here
	
	CDialog::OnOK();
}

void CRegFaceDlg::OnLButtonDown(UINT nFlags, CPoint point) 
{
	// TODO: Add your message handler code here and/or call default
	mouse_down = true;	
	SetCapture();

	GetWindowRect(&curRect);
	ptMouseDown = point;

	SetCursor(AfxGetApp()->LoadStandardCursor(IDC_SIZEALL));	
	CDialog::OnLButtonDown(nFlags, point);
}

void CRegFaceDlg::OnLButtonUp(UINT nFlags, CPoint point) 
{
	// TODO: Add your message handler code here and/or call default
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

void CRegFaceDlg::OnMouseMove(UINT nFlags, CPoint point) 
{
	// TODO: Add your message handler code here and/or call default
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

BOOL CRegFaceDlg::DestroyWindow() 
{
	// TODO: Add your specialized code here and/or call the base class
	theApp.pSocket->UnRegisterWnd(m_hWnd);	

	DeleteObject(m_img_start);
	DeleteObject(m_img_up);
	DeleteObject(m_img_uup);
	DeleteObject(m_img_down);
	DeleteObject(m_img_ddown);
	//m_img_up.LoadBitmap(IDB_FACE_UP);
	//m_img_uup.LoadBitmap(IDB_FACE_UUP);
	//m_img_down.LoadBitmap(IDB_FACE_DOWN);
	//m_img_ddown.LoadBitmap(IDB_FACE_DDOWN);

	// 진행중이던 작업이 있는 경우 메모리 초기화
	InitFaceData(&m_fd);

	return CDialog::DestroyWindow();
}

void CRegFaceDlg::InitFaceData(FACE_DATA* fd)
{
	m_nStepNum = 0;
	m_nCurrStep = 0;

	if(fd->FaceInfo)
	{
		for(int i = 0; i < fd->FaceNumber; i++)
		{
			if(fd->FaceInfo[i].Data)
			{
				delete[] fd->FaceInfo[i].Data;
				m_fd.FaceInfo[i].Data = NULL;
			}
		}
		delete[] fd->FaceInfo;
		fd->FaceInfo = NULL;
	}
}
