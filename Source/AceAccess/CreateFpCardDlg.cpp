// CreateFpCardDlg.cpp : implementation file
//

#include "stdafx.h"
#include APP_HEADER_FILE
#include "CreateFpCardDlg.h"
#include "../Common/UCMultiLang/UCMultiLang.h"
#include <mmsystem.h.>

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

extern System_Config	sc;

/////////////////////////////////////////////////////////////////////////////
// CCreateFpCardDlg dialog


CCreateFpCardDlg::CCreateFpCardDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CCreateFpCardDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CCreateFpCardDlg)
		// NOTE: the ClassWizard will add member initialization here
	//}}AFX_DATA_INIT
}


void CCreateFpCardDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CCreateFpCardDlg)
	DDX_Control(pDX, IDC_BT_CREATE, m_btnCreate);
	DDX_Control(pDX, IDC_BT_CLOSE, m_btnClose);
	DDX_Control(pDX, IDC_LC_LIST, m_lclist);
	DDX_Control(pDX, IDC_LC_LAYOUT, m_lclayout);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CCreateFpCardDlg, CDialog)
	//{{AFX_MSG_MAP(CCreateFpCardDlg)
	ON_BN_CLICKED(IDC_BT_CLOSE, OnBtClose)
	ON_BN_CLICKED(IDC_BT_CREATE, OnBtCreate)
	ON_WM_TIMER()
	ON_WM_CTLCOLOR()
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CCreateFpCardDlg message handlers

void CCreateFpCardDlg::RefreshControls()
{
	SetWindowText(theApp.multiLang->GetTextItem(TDS_TITLE_ISSUECARD));
	GetDlgItem(IDC_ST_CARDLAYOUT)->SetWindowText(theApp.multiLang->GetTextItem(TDC_ST_CARDLAYOUT));
	GetDlgItem(IDC_ST_CARDLIST)->SetWindowText(theApp.multiLang->GetTextItem(TDC_ST_CARDLIST));
	GetDlgItem(IDC_BT_CREATE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_ISSUE_CARD));
	GetDlgItem(IDC_BT_CLOSE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_CLOSE));

	// 버턴 변경
	m_btnCreate.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btnStop.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btnClose.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);

}

BOOL CCreateFpCardDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();

	RefreshControls();

	m_lclayout.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT);
	m_lclayout.InsertColumn(0, theApp.multiLang->GetTextItem(TDS_SECTOR), LVCFMT_LEFT, 60);
	m_lclayout.InsertColumn(1, theApp.multiLang->GetTextItem(TDS_KEYTYPE), LVCFMT_CENTER, 70);
	m_lclayout.InsertColumn(2, theApp.multiLang->GetTextItem(TDS_KEYVALUE), LVCFMT_CENTER, 140);	

	m_lclist.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT);
	m_lclist.InsertColumn(0, theApp.multiLang->GetTextItem(TDS_CARDSERIAL), LVCFMT_LEFT, 140);
	m_lclist.InsertColumn(1, theApp.multiLang->GetTextItem(TDS_RESULT), LVCFMT_CENTER, 130);

	RefreshControls();

	if(!DisplayFpCardLayout())
	{
		GetDlgItem(IDC_BT_CREATE)->EnableWindow(FALSE);
	}
	else
	{
		GetDlgItem(IDC_BT_CREATE)->EnableWindow(TRUE);
	}
	UpdateData(FALSE);
	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

bool CCreateFpCardDlg::DisplayFpCardLayout()
{
	// 기존 설정된 지문카드 레이아웃 정보 리스트 디스플레이
	BYTE retVal = theApp.udb.dbRecordRead("iCardInfo", 5, "",
			"L_CardSize", COL_LONG, &d_cardsize, sizeof LONG, &l_cardsize,
			"L_CardType", COL_LONG, &d_cardtype, sizeof LONG, &l_cardtype,
			"L_ReadType", COL_LONG, &d_readtype, sizeof LONG, &l_readtype,
			"L_TemplateSize", COL_LONG, &d_templatesize, sizeof LONG, &l_templatesize,
			"L_TemplateCount", COL_LONG, &d_templatecount, sizeof LONG, &l_templatecount);
	if(retVal == RSP_ERROR) // Error
	{
		theApp.udb.ErrorMessage("[R:iFpCardLayout] Fail to Get CardInfo");
		return false;
	}

	if(d_cardtype != 1)  // 지문카드 아님
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_NONE_FPCARDLAYOUT));
		return false;
	}

	// CardLayout 정보 DB에서 불러오기
	CString str;
	bool bResult = true;
	retVal = theApp.udb.dbFetchRead("iCardLayout", 3, "",
					"L_Sector", COL_LONG, &d_sector, sizeof d_sector, &l_sector,
					"L_KeyType", COL_LONG, &d_keytype, sizeof d_keytype, &l_keytype,
					"C_KeyValue", COL_CHAR, &d_keyvalue, sizeof d_keyvalue, &l_keyvalue);
	while(retVal == RSP_OK)
	{
		retVal = theApp.udb.dbFetchGet();
		if(retVal == RSP_OK)
		{
			str.Format("%03d", d_sector);
			m_lclayout.InsertItem(0, str);
			if(d_keytype == 0x60) str = "A";
			else str = "B";
			m_lclayout.SetItemText(0, 1, str);
			str.Format("%.2s %.2s %.2s %.2s %.2s %.2s", 
				&d_keyvalue[0], &d_keyvalue[2], &d_keyvalue[4], &d_keyvalue[6], &d_keyvalue[8], &d_keyvalue[10]);
			m_lclayout.SetItemText(0, 2, str);
		}
	}
	theApp.udb.dbFetchEnd();

	if(retVal == RSP_ERROR)
	{
		theApp.udb.ErrorMessage("[FR:iFpCardSector] Fail to get Card Layout.!!!");
		bResult = false;
	}
	
	m_lclayout.SortTextItems(0, TRUE);

	if(m_lclayout.GetItemCount() == 0)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_NONE_FPCARDLAYOUT));
		return false;
	}
	else return true;
}

void CCreateFpCardDlg::OnBtClose() 
{
	EndDialog(0);
}

void CCreateFpCardDlg::OnBtCreate() 
{
	// 부저음내면서 연속 발행토록 함
	SetTimer(77, 1, NULL); // 바로 시작
}

void CCreateFpCardDlg::OnTimer(UINT nIDEvent) 
{
	if(nIDEvent == 77)
	{
		KillTimer(77);

		UCBioAPI_RETURN err;

		// 카드 발행 시작 알림
		PlaySound(MAKEINTRESOURCE(IDR_WAV_CARD1), AfxGetResourceHandle(), SND_RESOURCE|SND_ASYNC);
		
		// 카드 시리얼 받아두자
		BYTE	CardSerial[64]={0,};
		BYTE	buff[20];
		WORD	len;
		
		if(sc.nDeviceID == UCBioAPI_DEVICE_ID_NONE)
		{
			if((err=UCBioAPI_OpenDevice(sc.hUCBioAPI, UCBioAPI_DEVICE_ID_AUTO)) == UCBioAPIERROR_NONE)
			{
				sc.nDeviceID = UCBioAPI_DEVICE_ID_AUTO;
			}
			else
			{
				BSPErrorMsg(theApp.multiLang->GetTextItem(TDS_MSG_NOTDEVICE), err);
				return;
			}
		}		
		
		err = UCBioAPI_SC_ReadSerial(sc.hUCBioAPI, buff, &len, UCBioAPI_SC_LED_TOGGLE);
		if (err == UCBioAPIERROR_NONE)
		{
			// 정상 처리
			HexToStr(CardSerial, (BYTE*)buff, len);
			m_lclist.InsertItem(0, (char*)CardSerial);
		}
		else if(err == UCBioAPIERROR_SC_FUNCTION_FAILED) // 시간초과
		{
			// 기타 에러 상황
			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_CREATEFPCARD));
			return;
		}
		else if(err == UCBioAPIERROR_SC_NOT_SUPPORTED_DEVICE || err == UCBioAPIERROR_SC_NOT_SUPPORTED_FIRMWARE)
		{
			// 장비 점검 
			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_CHECK_CARDREADER));
			return;
		}
		else // 기타상황
		{
			// 기타 에러 상황
			BSPErrorMsg(_T("Failed to get Card Serial Number!"), err);
			return;
		}

		err = UCBioAPI_SC_RFPowerOn(sc.hUCBioAPI, UCBioAPI_SC_LED_TOGGLE);
		BYTE newAccBitA[4] = {0xFF, 0x07, 0x80, 0x69};
		BYTE newAccBitB[4] = {0x0F, 0x00, 0xFF, 0x00};
		BYTE newAccBit[4];
		BYTE keyValue[20];
		BYTE newKeyA[6], newKeyB[6];

		bool bResult = true;
		CString str, sKeyType;
		int nCount = m_lclayout.GetItemCount();
		for(int i = 0; i < nCount; i++)
		{
			// Layout 값 얻기
			d_sector = atol(m_lclayout.GetItemText(i, 0)); // Sector Number
			sKeyType = m_lclayout.GetItemText(i, 1); // Key Type
			str = m_lclayout.GetItemText(i, 2); // Key Value
			sprintf((char*)keyValue, "%s%s%s%s%s%s", str.Mid(0, 2), str.Mid(3, 2), str.Mid(6, 2), str.Mid(9, 2), str.Mid(12, 2), str.Mid(15, 2));
			if(sKeyType == "A")
			{
				memcpy(newAccBit, newAccBitA, 4);	// A Key Access Bit
				StrToHex(keyValue, newKeyA, 12);	// A Key Setting
				memset(newKeyB, 0xFF, 6);			// B Key 0xFF
			}
			else
			{
				memcpy(newAccBit, newAccBitB, 4);	// B Key Access Bit
				memset(newKeyA, 0xFF, 6);			// A Key 0xFF
				StrToHex(keyValue, newKeyB, 12);	// B Key Setting
			}
			memset(keyValue, 0xFF, 6);	// Access 할 Key Setting(DEFAULT)

			err = UCBioAPI_SC_WriteSectorTrailer(sc.hUCBioAPI, UCBioAPI_SC_USE_KEY_A, d_sector, keyValue, newAccBit, newKeyA, newKeyB, UCBioAPI_SC_LED_TOGGLE);
			if(err == UCBioAPIERROR_NONE)
			{
				m_lclist.SetItemText(0, 1, theApp.multiLang->GetTextItem(TDS_SUCCESS));
			}
			else if(err == UCBioAPIERROR_SC_FUNCTION_FAILED) // 시간초과
			{
				AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_CREATEFPCARD));
				bResult = false;
				break;
			}
			else if(err == UCBioAPIERROR_SC_NOT_SUPPORTED_DEVICE || err == UCBioAPIERROR_SC_NOT_SUPPORTED_FIRMWARE)
			{
				// 장비 점검 
				AfxMessageBox(theApp.multiLang->GetTextItem(TDS_CHECK_CARDREADER));
				bResult = false;
				break;
			}
			else // 기타상황
			{
				// 기타 에러 상황
				BSPErrorMsg(_T("Failed to get Card Serial Number!"), err);
				bResult = false;
				break;
			}
		}
		
		if(!bResult)
		{
			// 에러 발생 알림
			m_lclist.SetItemText(0, 1, theApp.multiLang->GetTextItem(TDS_FAIL));
			err = UCBioAPI_SC_RFPowerOff(sc.hUCBioAPI, UCBioAPI_SC_LED_TOGGLE);
			return;
		}

		// 카드 발행 성공 ==> 리스트에 기록
		PlaySound(MAKEINTRESOURCE(IDR_WAV_CARD2), AfxGetResourceHandle(), SND_RESOURCE|SND_ASYNC);
		SetTimer(77, 1000, NULL); // 다음카드 1초후 받자
	}
	CDialog::OnTimer(nIDEvent);
}

HBRUSH CCreateFpCardDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 

	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}
