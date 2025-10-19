// SetWiegandInDlg.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "SetWiegandInDlg.h"
#include "../Common/UCMultiLang/UCMultiLang.h"
#include "../Common/UCSocketClient/UCSocketClient.h"

#include "SyncTerminalDlg.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CSetWiegandInDlg dialog


CSetWiegandInDlg::CSetWiegandInDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CSetWiegandInDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CSetWiegandInDlg)
	m_nDigitSize = 0;
	m_sCode = _T("");
	m_sName = _T("");
	m_nIntervalTime = 0;
	m_nWidthTime = 0;
	m_nCardType = -1;
	m_nBitOrder = -1;
	m_sTerminal = _T("");
	//}}AFX_DATA_INIT
	// 초기화
	m_nCountItem = 0;
	for(int i=0; i<128; i++)
	{
		pItemField[i] = NULL;
		pItemParity[i] = NULL;
	}
}


void CSetWiegandInDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CSetWiegandInDlg)
	DDX_Control(pDX, IDC_ST_MSG, m_stMsg);
	DDX_Control(pDX, IDC_LC_LIST, m_lcList);
	DDX_Control(pDX, IDC_FR_SET_PARITY, m_frSetParity);
	DDX_Control(pDX, IDC_FR_SET_FIELD, m_frSetField);
	DDX_Control(pDX, IDC_FR_FIELD_TYPE, m_frFieldType);
	DDX_Control(pDX, IDC_FR_CARD_DATA, m_frCardData);
	DDX_Control(pDX, IDC_FR_BASIC, m_frBasic);
	DDX_Control(pDX, IDC_FR_INPUTINFO, m_frInputInfo);
	DDX_Control(pDX, IDC_BT_FIELD_CARD5, m_btnCard5);
	DDX_Control(pDX, IDC_BT_FIELD_CARD4, m_btnCard4);
	DDX_Control(pDX, IDC_BT_FIELD_CARD3, m_btnCard3);
	DDX_Control(pDX, IDC_BT_FIELD_CARD2, m_btnCard2);
	DDX_Control(pDX, IDC_BT_FIELD_CARD1, m_btnCard1);
	DDX_Control(pDX, IDC_BT_FIELD_EVEN, m_btnEven);
	DDX_Control(pDX, IDC_BT_FIELD_ODD, m_btnOdd);
	DDX_Control(pDX, IDC_BT_FIELD_UNUSED, m_btnUnused);
	DDX_CBString(pDX, IDC_CB_CUSTOM, m_sCustom);
	DDX_CBIndex(pDX, IDC_CB_PORT_STATE, m_nPortState);
	DDX_CBIndex(pDX, IDC_CB_BIT_LENGTH, m_nBitLength);
	DDX_Text(pDX, IDC_ED_DIGIT_SIZE, m_nDigitSize);
	DDX_Text(pDX, IDC_ED_CODE, m_sCode);
	DDV_MaxChars(pDX, m_sCode, 4);
	DDX_Text(pDX, IDC_ED_NAME, m_sName);
	DDV_MaxChars(pDX, m_sName, 30);
	DDX_Text(pDX, IDC_ED_INTERVAL_TIME, m_nIntervalTime);
	DDX_Text(pDX, IDC_ED_WIDTH_TIME, m_nWidthTime);
	DDX_CBIndex(pDX, IDC_CB_CARD_TYPE, m_nCardType);
	DDX_CBIndex(pDX, IDC_CB_BIT_ORDER, m_nBitOrder);
	DDX_CBString(pDX, IDC_CB_TERMINAL, m_sTerminal);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CSetWiegandInDlg, CDialog)
	//{{AFX_MSG_MAP(CSetWiegandInDlg)
	ON_WM_DESTROY()
	ON_WM_LBUTTONDOWN()
	ON_CBN_SELCHANGE(IDC_CB_CUSTOM, OnSelchangeCbCustom)
	ON_CBN_SELCHANGE(IDC_CB_BIT_LENGTH, OnSelchangeCbBitLength)
	ON_MESSAGE(UM_CLICK_DOWN, OnClickDownMaskControl)
	ON_WM_CTLCOLOR()
	ON_BN_CLICKED(IDC_BT_REGIST, OnBtRegist)
	ON_BN_CLICKED(IDC_BT_MODIFY, OnBtModify)
	ON_BN_CLICKED(IDC_BT_DELETE, OnBtDelete)
	ON_NOTIFY(LVN_ITEMCHANGED, IDC_LC_LIST, OnItemchangedLcList)
	ON_BN_CLICKED(IDC_BT_READFROMTERMINAL, OnBtReadFromTerminal)
	ON_BN_CLICKED(IDC_BT_SENDTOTERMINAL, OnBtSendToTerminal)
	ON_WM_TIMER()
	//}}AFX_MSG_MAP
	ON_MESSAGE(UM_SOCKET_RECEIVE, OnSocketReceive)
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CSetWiegandInDlg message handlers
BOOL CSetWiegandInDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();

	theApp.pSocket->RegisterWnd(m_hWnd);

	RefreshControls();
	MakeMaskItem();
	
	m_lcList.SetExtendedStyle(LVS_EX_FULLROWSELECT | LVS_EX_GRIDLINES);
	m_lcList.InsertColumn(0, theApp.multiLang->GetTextItem(TDS_CODE), LVCFMT_CENTER, 60);
	m_lcList.InsertColumn(1, theApp.multiLang->GetTextItem(TDS_NAME), LVCFMT_LEFT, 160);
	m_lcList.SetRowHeight(16);

	memset(&wi, 0x00, sizeof(stWiegandIn));

	//메뉴버턴지정
	m_btnUnused.SetWindowText(TITLE_NONE);
	m_btnCard1.SetWindowText(TITLE_CARD1);
	m_btnCard2.SetWindowText(TITLE_CARD2);
	m_btnCard3.SetWindowText(TITLE_CARD3);
	m_btnCard4.SetWindowText(TITLE_CARD4);
	m_btnCard5.SetWindowText(TITLE_CARD5);
	m_btnOdd.SetWindowText(TITLE_ODD);
	m_btnEven.SetWindowText(TITLE_EVEN);

	pItemMenu[0] = &m_btnUnused;
	pItemMenu[1] = &m_btnCard1;
	pItemMenu[2] = &m_btnCard2;
	pItemMenu[3] = &m_btnCard3;
	pItemMenu[4] = &m_btnCard4;
	pItemMenu[5] = &m_btnCard5;
	pItemMenu[6] = &m_btnOdd;
	pItemMenu[7] = &m_btnEven;

	m_btnUnused.clrEnableBkgrd = RGB(255, 255, 255);
	m_btnCard1.clrEnableBkgrd = RGB(255, 255, 128);
	m_btnCard2.clrEnableBkgrd = RGB(255, 255, 128);
	m_btnCard3.clrEnableBkgrd = RGB(255, 255, 128);
	m_btnCard4.clrEnableBkgrd = RGB(255, 255, 128);
	m_btnCard5.clrEnableBkgrd = RGB(255, 255, 128);
	m_btnOdd.clrEnableBkgrd = RGB(185, 255, 185);
	m_btnEven.clrEnableBkgrd = RGB(185, 185, 255);


	int idx;
	for(idx=0; idx<8; idx++)
	{
		pItemMenu[idx]->fEnable = true;
		pItemMenu[idx]->ctrl_class = 0;
		pItemMenu[idx]->ctrl_id = idx;
	}
	m_nSelectMenu = NONE_SELECT; // No Select Meny
	m_nSelectField = NONE_SELECT; // No Select Field
	m_nSelectParity = NONE_SELECT; // No Select Parity
	EnableCardDataControl(FALSE);

	CString str;
	for(int i=1;i<129; i++)
	{
		str.Format("%d", i);
		((CComboBox*)GetDlgItem(IDC_CB_CUSTOM))->AddString(str);
	}
	((CComboBox*)GetDlgItem(IDC_CB_CUSTOM))->SetCurSel(0);
	((CComboBox*)GetDlgItem(IDC_CB_CUSTOM))->EnableWindow(FALSE);
	// Bit Length
	((CComboBox*)GetDlgItem(IDC_CB_BIT_LENGTH))->AddString("Unused");
	((CComboBox*)GetDlgItem(IDC_CB_BIT_LENGTH))->AddString("St. 26bit");
	((CComboBox*)GetDlgItem(IDC_CB_BIT_LENGTH))->AddString("St. 34bit");
	((CComboBox*)GetDlgItem(IDC_CB_BIT_LENGTH))->AddString("Customize");
	// Port State
	((CComboBox*)GetDlgItem(IDC_CB_PORT_STATE))->AddString("Active Low");
	((CComboBox*)GetDlgItem(IDC_CB_PORT_STATE))->AddString("Active High");
	// Card Data Type
	((CComboBox*)GetDlgItem(IDC_CB_CARD_TYPE))->AddString("Unused");
	((CComboBox*)GetDlgItem(IDC_CB_CARD_TYPE))->AddString("Binary");
	((CComboBox*)GetDlgItem(IDC_CB_CARD_TYPE))->AddString("Decimal String");
	((CComboBox*)GetDlgItem(IDC_CB_CARD_TYPE))->AddString("Hexa String");
	// Order
	((CComboBox*)GetDlgItem(IDC_CB_BIT_ORDER))->AddString("MSBit : MSByte");
	((CComboBox*)GetDlgItem(IDC_CB_BIT_ORDER))->AddString("LSBit : MSByte");
	((CComboBox*)GetDlgItem(IDC_CB_BIT_ORDER))->AddString("MSBit : LSByte");
	((CComboBox*)GetDlgItem(IDC_CB_BIT_ORDER))->AddString("LSBit : LSByte");

	GetCodeNameToList(GetDlgItem(IDC_LC_LIST), theApp.udb, "tWiegand", "where L_Type = 2 order by C_Code", false);
	GetIdNameToCombo(GetDlgItem(IDC_CB_TERMINAL), theApp.udb, "tTerminal", "order by L_ID", 4, false);
	
	InitializeData();
	OnSelchangeCbBitLength();
	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CSetWiegandInDlg::OnDestroy() 
{
	CDialog::OnDestroy();
	
	for(int i=0; i<128; i++)
	{
		if(pItemField[i] != NULL) delete pItemField[i];
		if(pItemParity[i] != NULL) delete pItemParity[i];
	}

	theApp.pSocket->UnRegisterWnd(m_hWnd);	
}

void CSetWiegandInDlg::RefreshControls() 
{
	SetWindowText(theApp.multiLang->GetTextItem(TDS_SET_WIEGAND_IN));

	// 텍스트 변경
	GetDlgItem(IDC_ST_CODE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_CODE));
	GetDlgItem(IDC_ST_NAME)->SetWindowText(theApp.multiLang->GetTextItem(TDS_NAME));
	GetDlgItem(IDC_BT_REGIST)->SetWindowText(theApp.multiLang->GetTextItem(TDM_REGIST));
	GetDlgItem(IDC_BT_MODIFY)->SetWindowText(theApp.multiLang->GetTextItem(TDM_MODIFY));
	GetDlgItem(IDC_BT_DELETE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_DELETE));
	GetDlgItem(IDC_BT_READFROMTERMINAL)->SetWindowText(theApp.multiLang->GetTextItem(TDC_READFROMTERMINAL));
	GetDlgItem(IDC_BT_SENDTOTERMINAL)->SetWindowText(theApp.multiLang->GetTextItem(TDC_SENDTOTERMINAL));

	// Frame 변경
	GetDlgItem(IDC_FR_INPUTINFO)->SetWindowText(theApp.multiLang->GetTextItem(TDS_INPUTINFO));
	m_frInputInfo.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE)
		.SetBackgroundColor(BACKCOLOR).SetBorderColor(FRAMEBORDER);
	m_frBasic.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE)
		.SetBackgroundColor(BACKCOLOR).SetBorderColor(FRAMEBORDER);
	m_frSetField.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE)
		.SetBackgroundColor(BACKCOLOR).SetBorderColor(FRAMEBORDER);
	m_frSetParity.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE)
		.SetBackgroundColor(BACKCOLOR).SetBorderColor(FRAMEBORDER);
	m_frFieldType.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE)
		.SetBackgroundColor(BACKCOLOR).SetBorderColor(FRAMEBORDER);
	m_frCardData.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE)
		.SetBackgroundColor(BACKCOLOR).SetBorderColor(FRAMEBORDER);
}

bool CSetWiegandInDlg::InitializeData()
{
	bWaitResponse = false;

	memset(&wi, 0x00, sizeof(stWiegandIn));
	memset(parityData, 0x00, sizeof(parityData));
	m_nBitLength = 0;	// Bit Length
	m_nPortState = 0;	// Port State
	m_nCardType = 0;	// Card Data Type
	m_nBitOrder = 0;	// Bit Order

	UpdateData(FALSE);
	return true;
}

bool CSetWiegandInDlg::RefreshData(LPCSTR strCode)
{
	InitializeData();

	if(strlen(strCode) > 0)
	{
		bool bResult = true;
		long l_wi = sizeof(stWiegandIn);
		memset(&wi, 0x00, l_wi);
		CString strQ;
		strQ.Format("where C_Code = '%s' and L_Type = 2", strCode);
		BYTE retVal = theApp.udb.dbRecordRead("tWiegand", 1, strQ,
						"B_FormatData", COL_LVBINARY, &wi, l_wi, &l_wi);
		if(retVal == RSP_OK)
		{
			SetWiegandFormatData();
			return true;
		}
		else if(retVal == RSP_NODATA)
		{
			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_NONE_CODE));
			return false;
		}
		else // RSP_ERROR
		{
			theApp.udb.ErrorMessage("[R:tWiegand] Fail to get Wiegand Format Data.!!!");
			return false;
		}
		return bResult;
	}
	return true;
}

void CSetWiegandInDlg::SetWiegandFormatData()
{
	// Basic Info
	m_nPortState = wi.portState;
	m_nIntervalTime = wi.tpi;
	m_nWidthTime = wi.tpw;

	int i;
	// Select 모두 해제
	if(m_nSelectMenu != NONE_SELECT)
	{
		pItemMenu[m_nSelectMenu]->fSelect = false;
		m_nSelectMenu = NONE_SELECT;
	}
	if(m_nSelectField != NONE_SELECT) 
	{
		pItemField[m_nSelectField]->fSelect = false;
		m_nSelectField = NONE_SELECT;
	}
	if(m_nSelectParity != NONE_SELECT)
	{
		pItemParity[m_nSelectParity]->fSelect = false;
		m_nSelectParity = NONE_SELECT;
	}

	// 모든 필드 아이템 초기화
	for(i=0;i<128;i++)
	{
		pItemField[i]->SetWindowText(TITLE_NONE);
		pItemField[i]->clrEnableBkgrd = m_btnUnused.clrEnableBkgrd;
	}
	// 기본정보 셋팅
	if(wi.bitLen == 0)  // Unused
	{
		m_nBitLength = 0;
		GetDlgItem(IDC_CB_CUSTOM)->EnableWindow(FALSE);
		m_nCountItem = 0;
		// 메뉴 아이템 Setting
		for(i=0; i<8;i++)
		{
			pItemMenu[i]->fEnable = false;
			pItemMenu[i]->Invalidate();
		}
	}
	else if(wi.bitLen == 0x81)  // 표준 26
	{
		m_nBitLength = 1;
		m_nCountItem = 0;
		GetDlgItem(IDC_CB_CUSTOM)->EnableWindow(FALSE);
		// 메뉴 아이템 Setting
		for(i=0; i<8;i++)
		{
			pItemMenu[i]->fEnable = false;
			pItemMenu[i]->Invalidate();
		}
		// 필드 아이템 Setting
		for(i=0; i<128;i++)
		{
			if(i==0) // EVEN Parity
			{
				pItemField[i]->fEnable = false;
				pItemField[i]->SetWindowText(TITLE_EVEN);
				pItemField[i]->clrEnableBkgrd = m_btnOdd.clrEnableBkgrd;
				SetFieldItemFormat(i);
			}
			else if(i==25) // ODD Parity
			{
				pItemField[i]->fEnable = false;
				pItemField[i]->SetWindowText(TITLE_ODD);
				pItemField[i]->clrEnableBkgrd = m_btnEven.clrEnableBkgrd;
				SetFieldItemFormat(i);
			}
			else // Disable
			{
				pItemField[i]->fEnable = false;
				pItemField[i]->SetWindowText(TITLE_NONE);
				pItemField[i]->clrEnableBkgrd = m_btnUnused.clrEnableBkgrd;
			}
			pItemField[i]->Invalidate();
		}
		// Parity Item Setting
		EnableParityControl(FALSE);
	}
	else if(wi.bitLen == 0x82)  // 표준 34
	{
		m_nBitLength = 2;
		m_nCountItem = 0;
		GetDlgItem(IDC_CB_CUSTOM)->EnableWindow(FALSE);
		// 메뉴 아이템 Setting
		for(i=0; i<8;i++)
		{
			pItemMenu[i]->fEnable = false;
			pItemMenu[i]->Invalidate();
		}
		// 필드 아이템 Setting
		for(i=0; i<128;i++)
		{
			if(i==0) // EVEN Parity
			{
				pItemField[i]->fEnable = false;
				pItemField[i]->SetWindowText(TITLE_EVEN);
				pItemField[i]->clrEnableBkgrd = m_btnOdd.clrEnableBkgrd;
				SetFieldItemFormat(i);
			}
			else if(i==33) // ODD Parity
			{
				pItemField[i]->fEnable = false;
				pItemField[i]->SetWindowText(TITLE_ODD);
				pItemField[i]->clrEnableBkgrd = m_btnEven.clrEnableBkgrd;
				SetFieldItemFormat(i);
			}
			else // Disable
			{
				pItemField[i]->fEnable = false;
				pItemField[i]->SetWindowText(TITLE_NONE);
				pItemField[i]->clrEnableBkgrd = m_btnUnused.clrEnableBkgrd;
			}
			pItemField[i]->Invalidate();
		}
		// Parity Item Setting
		EnableParityControl(FALSE);
	}
	else // Customize
	{
		m_nBitLength = 3;
		m_nCountItem = wi.bitLen;
		m_sCustom.Format("%d", wi.bitLen);
		GetDlgItem(IDC_CB_CUSTOM)->EnableWindow(TRUE);
		// 메뉴 아이템 Setting
		for(int i=0; i<8;i++)
		{
			pItemMenu[i]->fEnable = true;
			pItemMenu[i]->Invalidate();
		}
		// Card Data 1
		for(i=0;i<128;i++)
		{
			if(GetBitMaskValue(wi.ci[0].bitMask, i))
			{
				pItemField[i]->SetWindowText(TITLE_CARD1);
				pItemField[i]->clrEnableBkgrd = m_btnCard1.clrEnableBkgrd;
			}
		}
		// Card Data 2
		for(i=0;i<128;i++)
		{
			if(GetBitMaskValue(wi.ci[1].bitMask, i))
			{
				pItemField[i]->SetWindowText(TITLE_CARD2);
				pItemField[i]->clrEnableBkgrd = m_btnCard2.clrEnableBkgrd;
			}
		}
		// Card Data 3
		for(i=0;i<128;i++)
		{
			if(GetBitMaskValue(wi.ci[2].bitMask, i))
			{
				pItemField[i]->SetWindowText(TITLE_CARD3);
				pItemField[i]->clrEnableBkgrd = m_btnCard3.clrEnableBkgrd;
			}
		}
		// Card Data 4
		for(i=0;i<128;i++)
		{
			if(GetBitMaskValue(wi.ci[3].bitMask, i))
			{
				pItemField[i]->SetWindowText(TITLE_CARD4);
				pItemField[i]->clrEnableBkgrd = m_btnCard4.clrEnableBkgrd;
			}
		}
		// Card Data 5
		for(i=0;i<128;i++)
		{
			if(GetBitMaskValue(wi.ci[4].bitMask, i))
			{
				pItemField[i]->SetWindowText(TITLE_CARD5);
				pItemField[i]->clrEnableBkgrd = m_btnCard5.clrEnableBkgrd;
			}
		}

		// Parity
		for(i=0;i<wi.parityBitCnt;i++)
		{
			if(wi.pi[i].type == 1) // ODD Parity
			{
				pItemField[wi.pi[i].position]->SetWindowText(TITLE_ODD);
				pItemField[wi.pi[i].position]->clrEnableBkgrd = m_btnOdd.clrEnableBkgrd;
				memcpy(&parityData[wi.pi[i].position], &wi.pi[i], sizeof(stWiegandParity));
			}
			else if(wi.pi[i].type == 2) // EVEN Parity
			{
				pItemField[wi.pi[i].position]->SetWindowText(TITLE_EVEN);
				pItemField[wi.pi[i].position]->clrEnableBkgrd = m_btnEven.clrEnableBkgrd;
				memcpy(&parityData[wi.pi[i].position], &wi.pi[i], sizeof(stWiegandParity));
			}
		}

		// Field Item Enable
		for(i=0;i<128;i++)
		{
			if(i<m_nCountItem)
				pItemField[i]->fEnable = true;
			else 
				pItemField[i]->fEnable = false;
			pItemField[i]->Invalidate();
		}
		// Parity Item Disable
		EnableParityControl(FALSE);
	}
	UpdateData(FALSE);
}

void CSetWiegandInDlg::OnClickDownMaskControl(WPARAM wParam, LPARAM lParam)
{
	if(lParam < 0) // Disable Item ==> Menu Ready
	{
		if(m_nSelectMenu != NONE_SELECT)
		{
			pItemMenu[m_nSelectMenu]->fSelect = false;
			pItemMenu[m_nSelectMenu]->Invalidate();
			m_nSelectMenu = NONE_SELECT;
		}
		return;	
	}

	if(wParam == 0) // 메뉴 아이템 선택
	{
		if(m_nSelectMenu == NONE_SELECT)
		{
			m_nSelectMenu = lParam;
			pItemMenu[m_nSelectMenu]->fSelect = true;
			pItemMenu[m_nSelectMenu]->Invalidate();
		}
		else // 이전 선택 있음
		{
			if(m_nSelectMenu == lParam) // 동일메뉴 선택 ==> 토글(No Select)
			{
				pItemMenu[m_nSelectMenu]->fSelect = false;
				pItemMenu[m_nSelectMenu]->Invalidate();
				m_nSelectMenu = NONE_SELECT;
			}
			else
			{
				pItemMenu[m_nSelectMenu]->fSelect = false;
				pItemMenu[m_nSelectMenu]->Invalidate();
				m_nSelectMenu = lParam;
				pItemMenu[m_nSelectMenu]->fSelect = true;
				pItemMenu[m_nSelectMenu]->Invalidate();
			}
		}
	}
	if(wParam == 1) // 필드 아이템 선택
	{
		if(m_nSelectField != NONE_SELECT)
		{
			pItemField[m_nSelectField]->fSelect = false;
			pItemField[m_nSelectField]->Invalidate();
			// 이전 선택된 필드 설정 마무리
			GetFieldItemFormat(m_nSelectField);
		}
		// 신규 필드 처리
		CString strMenu;
		m_nSelectField = lParam;
		pItemField[m_nSelectField]->fSelect = true;
		if(m_nSelectMenu != NONE_SELECT) // 메뉴 선택있음
		{
			pItemMenu[m_nSelectMenu]->GetWindowText(strMenu);
			pItemField[m_nSelectField]->SetWindowText(strMenu);
			pItemField[m_nSelectField]->clrEnableBkgrd =  pItemMenu[m_nSelectMenu]->clrEnableBkgrd;
			pItemField[m_nSelectField]->clrDisableBkgrd =  pItemMenu[m_nSelectMenu]->clrDisableBkgrd;
		}
		pItemField[m_nSelectField]->Invalidate();
		// 신규 선택된 필드에 대한 설정 마무리
		SetFieldItemFormat(m_nSelectField);

		pItemField[m_nSelectField]->GetWindowText(strMenu);
		if(strMenu == TITLE_CARD1 || strMenu == TITLE_CARD2 || strMenu == TITLE_CARD3 || strMenu == TITLE_CARD4 || strMenu == TITLE_CARD5 ) // CardData Item
		{
			EnableCardDataControl(TRUE);
			EnableParityControl(FALSE);
		}
		else if(strMenu == TITLE_ODD || strMenu == TITLE_EVEN) // Parity Item
		{
			EnableCardDataControl(FALSE);
			EnableParityControl(TRUE);
		}
		else
		{
			EnableCardDataControl(FALSE);
			EnableParityControl(FALSE);
		}
	}
	if(wParam == 2) // 페러티 아이템 선택
	{
		// 이전 선택 해제
		if(m_nSelectParity != NONE_SELECT)
		{
			pItemParity[m_nSelectParity]->fSelect = false;
			pItemParity[m_nSelectParity]->Invalidate();
		}

		m_nSelectParity= lParam;
		// 최종 선택된것 마크 토글
		CString strItem;
		pItemParity[m_nSelectParity]->GetWindowText(strItem);
		if(strItem == TITLE_CHECK) 
			strItem = TITLE_NONE;
		else 
			strItem = TITLE_CHECK;
		pItemParity[m_nSelectParity]->SetWindowText(strItem);
		pItemParity[m_nSelectParity]->Invalidate();
	}
}

void CSetWiegandInDlg::GetFieldItemFormat(long idxItem)
{
	CString strItem;
	pItemField[idxItem]->GetWindowText(strItem);
	if(strItem == TITLE_CARD1)
	{
		GetCardInfoData(&wi.ci[0]);
	}
	else if(strItem == TITLE_CARD2)
	{
		GetCardInfoData(&wi.ci[1]);
	}
	else if(strItem == TITLE_CARD3)
	{
		GetCardInfoData(&wi.ci[2]);
	}
	else if(strItem == TITLE_CARD4)
	{
		GetCardInfoData(&wi.ci[3]);
	}
	else if(strItem == TITLE_CARD5)
	{
		GetCardInfoData(&wi.ci[4]);
	}
	else if(strItem == TITLE_ODD)
	{
		memset(&parityData[idxItem], 0x00, sizeof(stWiegandParity));
		parityData[idxItem].type = 1; //Odd Parity
		parityData[idxItem].position = idxItem;
		GetBitMask(parityData[idxItem].bitMask);
	}
	else if(strItem == TITLE_EVEN)
	{
		memset(&parityData[idxItem], 0x00, sizeof(stWiegandParity));
		parityData[idxItem].type = 2; //Even Parity
		parityData[idxItem].position = idxItem;
		GetBitMask(parityData[idxItem].bitMask);
	}
	else // Unused
	{
	}

}

void CSetWiegandInDlg::GetBitMask(BYTE *pBitMask)
{
	CString strTitle;

	for(int idx = 0; idx < m_nCountItem; idx++)
	{
		pItemParity[idx]->GetWindowText(strTitle);
		if(strTitle == TITLE_CHECK) // Checked
		{
			SetBitMaskValue(pBitMask, idx, true);
		}
		else // UnChecked
		{
			SetBitMaskValue(pBitMask, idx, false);
		}
	}
}

void CSetWiegandInDlg::SetBitMask(BYTE *pBitMask)
{
	for(int idx = 0; idx < m_nCountItem; idx++)
	{
		if(GetBitMaskValue(pBitMask, idx))
		{
			pItemParity[idx]->SetWindowText(TITLE_CHECK);
		}
		else
		{
			pItemParity[idx]->SetWindowText(TITLE_NONE);
		}
		pItemParity[idx]->Invalidate();
	}
}


void CSetWiegandInDlg::SetFieldItemFormat(long idxItem)
{
	CString strItem;
	pItemField[idxItem]->GetWindowText(strItem);
	if(strItem == TITLE_CARD1)
	{
		SetCardInfoData(&wi.ci[0]);
	}
	else if(strItem == TITLE_CARD2)
	{
		SetCardInfoData(&wi.ci[1]);
	}
	else if(strItem == TITLE_CARD3)
	{
		SetCardInfoData(&wi.ci[2]);
	}
	else if(strItem == TITLE_CARD4)
	{
		SetCardInfoData(&wi.ci[3]);
	}
	else if(strItem == TITLE_CARD5)
	{
		SetCardInfoData(&wi.ci[4]);
	}
	else if(strItem == TITLE_ODD)
	{
		parityData[idxItem].type = 0x01; // ODD Parity
		parityData[idxItem].position = idxItem;
		SetBitMask(parityData[idxItem].bitMask);

	}
	else if(strItem == TITLE_EVEN)
	{
		parityData[idxItem].type = 0x02; // EVEN Parity
		parityData[idxItem].position = idxItem;
		SetBitMask(parityData[idxItem].bitMask);
	}
	else // Unused
	{
	}

}

void CSetWiegandInDlg::GetCardInfoData(stWiegandCardInfo* pCI)
{
	UpdateData(TRUE);

	pCI->type = m_nCardType;
	pCI->digit = m_nDigitSize;
	pCI->endian = m_nBitOrder;
}

void CSetWiegandInDlg::SetCardInfoData(stWiegandCardInfo* pCI)
{
	m_nCardType = pCI->type;
	m_nDigitSize = pCI->digit;
	m_nBitOrder = pCI->endian;

	UpdateData(FALSE);
}

void CSetWiegandInDlg::MakeMaskItem() 
{
	DWORD	dwStyle = WS_CHILD|WS_VISIBLE|WS_CLIPSIBLINGS|BS_CENTER|BS_VCENTER|BS_FLAT;
	CFont*	pFont = GetFont();
	RECT	rc;
	SIZE	sz;
	
	// Create Field Item
	long	idx;
	for(idx = 0; idx < 128; idx++)
	{
		pItemField[idx] = new CSubBtnMask();
		pItemField[idx]->fEnable = false;
		pItemField[idx]->fSelect = false;
		pItemField[idx]->ctrl_class = 1;
		pItemField[idx]->ctrl_id = idx;

		parityData[idx].type = 0;
		memset(&parityData[idx].bitMask, 0x00, 16);
	}
	GetDlgItem(IDC_BT_FIELD_UNUSED)->GetWindowRect(&rc);
	sz.cx = rc.right - rc.left;
	sz.cy = rc.bottom - rc.top;
	idx = 0;
	idx = CreateMaskItemWnd(pItemField, idx, IDC_ST_FIELD_L1, 0, sz, dwStyle, pFont);
	idx = CreateMaskItemWnd(pItemField, idx, IDC_ST_FIELD_R1, 1, sz, dwStyle, pFont);
	idx = CreateMaskItemWnd(pItemField, idx, IDC_ST_FIELD_L2, 0, sz, dwStyle, pFont);
	idx = CreateMaskItemWnd(pItemField, idx, IDC_ST_FIELD_R2, 1, sz, dwStyle, pFont);
	idx = CreateMaskItemWnd(pItemField, idx, IDC_ST_FIELD_L3, 0, sz, dwStyle, pFont);
	idx = CreateMaskItemWnd(pItemField, idx, IDC_ST_FIELD_R3, 1, sz, dwStyle, pFont);
	idx = CreateMaskItemWnd(pItemField, idx, IDC_ST_FIELD_L4, 0, sz, dwStyle, pFont);
	idx = CreateMaskItemWnd(pItemField, idx, IDC_ST_FIELD_R4, 1, sz, dwStyle, pFont);
	idx = CreateMaskItemWnd(pItemField, idx, IDC_ST_FIELD_L5, 0, sz, dwStyle, pFont);
	idx = CreateMaskItemWnd(pItemField, idx, IDC_ST_FIELD_R5, 1, sz, dwStyle, pFont);
	idx = CreateMaskItemWnd(pItemField, idx, IDC_ST_FIELD_L6, 0, sz, dwStyle, pFont);
	idx = CreateMaskItemWnd(pItemField, idx, IDC_ST_FIELD_R6, 1, sz, dwStyle, pFont);
	idx = CreateMaskItemWnd(pItemField, idx, IDC_ST_FIELD_L7, 0, sz, dwStyle, pFont);
	idx = CreateMaskItemWnd(pItemField, idx, IDC_ST_FIELD_R7, 1, sz, dwStyle, pFont);
	idx = CreateMaskItemWnd(pItemField, idx, IDC_ST_FIELD_L8, 0, sz, dwStyle, pFont);
	idx = CreateMaskItemWnd(pItemField, idx, IDC_ST_FIELD_R8, 1, sz, dwStyle, pFont);
 
	// Create Parity Item
	for(idx = 0; idx < 128; idx++)
	{
		pItemParity[idx] = new CSubBtnMask();
		pItemParity[idx]->fEnable = false;
		pItemParity[idx]->fSelect = false;
		pItemParity[idx]->ctrl_class = 2;
		pItemParity[idx]->ctrl_id = idx;
	}
	GetDlgItem(IDC_BT_FIELD_UNUSED)->GetWindowRect(&rc);
	sz.cx = rc.right - rc.left;
	sz.cy = rc.bottom - rc.top;
	idx = 0;
	idx = CreateMaskItemWnd(pItemParity, idx, IDC_ST_PARITY_L1, 0, sz, dwStyle, pFont);
	idx = CreateMaskItemWnd(pItemParity, idx, IDC_ST_PARITY_R1, 1, sz, dwStyle, pFont);
	idx = CreateMaskItemWnd(pItemParity, idx, IDC_ST_PARITY_L2, 0, sz, dwStyle, pFont);
	idx = CreateMaskItemWnd(pItemParity, idx, IDC_ST_PARITY_R2, 1, sz, dwStyle, pFont);
	idx = CreateMaskItemWnd(pItemParity, idx, IDC_ST_PARITY_L3, 0, sz, dwStyle, pFont);
	idx = CreateMaskItemWnd(pItemParity, idx, IDC_ST_PARITY_R3, 1, sz, dwStyle, pFont);
	idx = CreateMaskItemWnd(pItemParity, idx, IDC_ST_PARITY_L4, 0, sz, dwStyle, pFont);
	idx = CreateMaskItemWnd(pItemParity, idx, IDC_ST_PARITY_R4, 1, sz, dwStyle, pFont);
	idx = CreateMaskItemWnd(pItemParity, idx, IDC_ST_PARITY_L5, 0, sz, dwStyle, pFont);
	idx = CreateMaskItemWnd(pItemParity, idx, IDC_ST_PARITY_R5, 1, sz, dwStyle, pFont);
	idx = CreateMaskItemWnd(pItemParity, idx, IDC_ST_PARITY_L6, 0, sz, dwStyle, pFont);
	idx = CreateMaskItemWnd(pItemParity, idx, IDC_ST_PARITY_R6, 1, sz, dwStyle, pFont);
	idx = CreateMaskItemWnd(pItemParity, idx, IDC_ST_PARITY_L7, 0, sz, dwStyle, pFont);
	idx = CreateMaskItemWnd(pItemParity, idx, IDC_ST_PARITY_R7, 1, sz, dwStyle, pFont);
	idx = CreateMaskItemWnd(pItemParity, idx, IDC_ST_PARITY_L8, 0, sz, dwStyle, pFont);
	idx = CreateMaskItemWnd(pItemParity, idx, IDC_ST_PARITY_R8, 1, sz, dwStyle, pFont);
}

long CSetWiegandInDlg::CreateMaskItemWnd(CSubBtnMask** pItem, long idx, UINT stControl, long side, SIZE sz, DWORD dwStyle, CFont *pFont)
{
	long	i, posX;
	RECT	rc, rcStd;
	GetDlgItem(stControl)->GetWindowRect(&rcStd);
	ScreenToClient(&rcStd);
	if(side == 0) // 좌측기준
	{
		for(i = 0; i < 8; i++)
		{
			posX = rcStd.right + 5 + (i*(sz.cx+2));
			SetRect(&rc, posX, rcStd.top, posX+sz.cx, rcStd.top+sz.cy);
			pItem[idx]->Create("", dwStyle, rc, this, 0);
			pItem[idx]->SetFont(pFont);
			idx++;
		}
	}
	else // 우측기준
	{
		for(i = 8; i > 0; i--)
		{
			posX = rcStd.left - (2 + (i*(sz.cx+2)));
			SetRect(&rc, posX, rcStd.top, posX+sz.cx, rcStd.top+sz.cy);
			pItem[idx]->Create("", dwStyle, rc, this, 0);
			pItem[idx]->SetFont(pFont);
			idx++;
		}
	}
	return idx;
}

void CSetWiegandInDlg::OnLButtonDown(UINT nFlags, CPoint point) 
{
	if(m_nSelectMenu != NONE_SELECT)
	{
		pItemMenu[m_nSelectMenu]->fSelect = false;
		pItemMenu[m_nSelectMenu]->Invalidate();
		m_nSelectMenu = NONE_SELECT;
	}
	CDialog::OnLButtonDown(nFlags, point);
}


void CSetWiegandInDlg::OnSelchangeCbCustom() 
{
	UpdateData(TRUE);
	m_nCountItem = atol(m_sCustom);

	int	i;
	// Select 모두 해제
	if(m_nSelectMenu != NONE_SELECT)
	{
		pItemMenu[m_nSelectMenu]->fSelect = false;
		m_nSelectMenu = NONE_SELECT;
	}
	if(m_nSelectField != NONE_SELECT) 
	{
		pItemField[m_nSelectField]->fSelect = false;
		m_nSelectField = NONE_SELECT;
	}
	if(m_nSelectParity != NONE_SELECT)
	{
		pItemParity[m_nSelectParity]->fSelect = false;
		m_nSelectParity = NONE_SELECT;
	}

	for(i=0; i<128;i++)
	{
		if(i < m_nCountItem) // Enable
		{
			pItemField[i]->fEnable = true;
			pItemField[i]->SetWindowText(TITLE_NONE);
			pItemField[i]->clrEnableBkgrd = m_btnUnused.clrEnableBkgrd;
		}
		else // Disable
		{
			pItemField[i]->fEnable = false;
			pItemField[i]->SetWindowText(TITLE_NONE);
			pItemField[i]->clrEnableBkgrd = m_btnUnused.clrEnableBkgrd;
		}
		pItemField[i]->Invalidate();
	}
	// Parity Item Setting
	EnableParityControl(FALSE);

	UpdateData(FALSE);
}


void CSetWiegandInDlg::OnSelchangeCbBitLength() 
{
	UpdateData(TRUE);

	int	i;
	// Select 모두 해제
	if(m_nSelectMenu != NONE_SELECT)
	{
		pItemMenu[m_nSelectMenu]->fSelect = false;
		m_nSelectMenu = NONE_SELECT;
	}
	if(m_nSelectField != NONE_SELECT) 
	{
		pItemField[m_nSelectField]->fSelect = false;
		m_nSelectField = NONE_SELECT;
	}
	if(m_nSelectParity != NONE_SELECT)
	{
		pItemParity[m_nSelectParity]->fSelect = false;
		m_nSelectParity = NONE_SELECT;
	}

	if(m_nBitLength == 1) // 표준 26
	{
		GetDlgItem(IDC_CB_CUSTOM)->EnableWindow(FALSE);
		m_nCountItem = 26;

		// 메뉴 아이템 Setting
		for(i=0; i<8;i++)
		{
			pItemMenu[i]->fEnable = false;
			pItemMenu[i]->Invalidate();
		}

		// 필드 아이템 Setting
		for(i=0; i<128;i++)
		{
			if(i==0) // EVEN Parity
			{
				pItemField[i]->fEnable = false;
				pItemField[i]->SetWindowText(TITLE_EVEN);
				pItemField[i]->clrEnableBkgrd = m_btnOdd.clrEnableBkgrd;
				SetFieldItemFormat(i);
			}
			else if(i==25) // ODD Parity
			{
				pItemField[i]->fEnable = false;
				pItemField[i]->SetWindowText(TITLE_ODD);
				pItemField[i]->clrEnableBkgrd = m_btnEven.clrEnableBkgrd;
				SetFieldItemFormat(i);
			}
			else // Disable
			{
				pItemField[i]->fEnable = false;
				pItemField[i]->SetWindowText(TITLE_NONE);
				pItemField[i]->clrEnableBkgrd = m_btnUnused.clrEnableBkgrd;
			}
			pItemField[i]->Invalidate();
		}
		// Parity Item Setting
		EnableParityControl(FALSE);
	}
	else if(m_nBitLength == 2)// 표준 34
	{
		GetDlgItem(IDC_CB_CUSTOM)->EnableWindow(FALSE);
		m_nCountItem = 34;
		
		// 메뉴 아이템 Setting
		for(i=0; i<8;i++)
		{
			pItemMenu[i]->fEnable = false;
			pItemMenu[i]->Invalidate();
		}

		// 필드 아이템 Setting
		for(i=0; i<128;i++)
		{
			if(i==0) // EVEN Parity
			{
				pItemField[i]->fEnable = false;
				pItemField[i]->SetWindowText(TITLE_EVEN);
				pItemField[i]->clrEnableBkgrd = m_btnOdd.clrEnableBkgrd;
				SetFieldItemFormat(i);
			}
			else if(i==33) // ODD Parity
			{
				pItemField[i]->fEnable = false;
				pItemField[i]->SetWindowText(TITLE_ODD);
				pItemField[i]->clrEnableBkgrd = m_btnEven.clrEnableBkgrd;
				SetFieldItemFormat(i);
			}
			else // Disable
			{
				pItemField[i]->fEnable = false;
				pItemField[i]->SetWindowText(TITLE_NONE);
				pItemField[i]->clrEnableBkgrd = m_btnUnused.clrEnableBkgrd;
			}
			pItemField[i]->Invalidate();
		}
		// Parity Item Setting
		EnableParityControl(FALSE);
	}
	else if(m_nBitLength == 3)
	{
		GetDlgItem(IDC_CB_CUSTOM)->EnableWindow(TRUE);
		// 메뉴 아이템 Setting
		for(int i=0; i<8;i++)
		{
			pItemMenu[i]->fEnable = true;
			pItemMenu[i]->Invalidate();
		}
		OnSelchangeCbCustom();
	}
	else // No Use
	{
		GetDlgItem(IDC_CB_CUSTOM)->EnableWindow(FALSE);
		m_nCountItem = 0;
		
		// 메뉴 아이템 Setting
		for(int i=0; i<8;i++)
		{
			pItemMenu[i]->fEnable = false;
			pItemMenu[i]->Invalidate();
		}

		// 필드 아이템 Setting
		for(i=0; i<128;i++)
		{
			pItemField[i]->fEnable = false;
			pItemField[i]->SetWindowText(TITLE_NONE);
			pItemField[i]->clrEnableBkgrd = m_btnUnused.clrEnableBkgrd;
			pItemField[i]->Invalidate();
		}
		// Parity Item Setting
		EnableParityControl(FALSE);
	}
	UpdateData(FALSE);
}

void CSetWiegandInDlg::EnableMaskItem(long enableCount)
{
	for(int i=0; i<128; i++)
	{
		if(i<enableCount)
		{
			if(pItemField[i]->fEnable == false)
			{
				pItemField[i]->fEnable = true;
				pItemField[i]->Invalidate();
			}
			if(pItemParity[i]->fEnable == false)
			{
				pItemParity[i]->fEnable = true;
				pItemParity[i]->Invalidate();
			}
		}
		else
		{
			if(pItemField[i]->fEnable == true)
			{
				pItemField[i]->fEnable = false;
				pItemField[i]->SetWindowText(TITLE_NONE);
				pItemField[i]->clrEnableBkgrd = m_btnUnused.clrEnableBkgrd;
				pItemField[i]->Invalidate();
			}
			if(pItemParity[i]->fEnable == true)
			{
				pItemParity[i]->fEnable = false;
				pItemParity[i]->SetWindowText(TITLE_NONE);
				pItemParity[i]->Invalidate();
			}
		}
	}
}

void CSetWiegandInDlg::EnableParityControl(BOOL bFlag)
{
	for(int i=0; i<128; i++)
	{
		if(bFlag)
		{
			if(i < m_nCountItem) // Enable까지만 Enable
			{
				if(pItemParity[i]->fEnable == false)
				{
					pItemParity[i]->fEnable = true;
					pItemParity[i]->Invalidate();
				}
			}
			else
			{
				if(pItemParity[i]->fEnable == true)
				{
					pItemParity[i]->fEnable = false;
					pItemParity[i]->SetWindowText(TITLE_NONE);
					pItemParity[i]->Invalidate();
				}
			}
		}
		else // 모두 Disable
		{
			if(pItemParity[i]->fEnable == true)
			{
				pItemParity[i]->fEnable = false;
				pItemParity[i]->SetWindowText(TITLE_NONE);
				pItemParity[i]->Invalidate();
			}
		}
	}
}

void CSetWiegandInDlg::EnableCardDataControl(BOOL bFlag)
{
	GetDlgItem(IDC_CB_CARD_TYPE)->EnableWindow(bFlag);
	if(!bFlag) m_nCardType = 0;
	GetDlgItem(IDC_ED_DIGIT_SIZE)->EnableWindow(bFlag);
	if(!bFlag) m_nDigitSize = 0;
	GetDlgItem(IDC_CB_BIT_ORDER)->EnableWindow(bFlag);
	if(!bFlag) m_nBitOrder = 0;
	
	UpdateData(FALSE);
}


HBRUSH CSetWiegandInDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

bool CSetWiegandInDlg::GetWiegandFormatData()
{
	UpdateData(TRUE);

	// 최종 작업 자료 얻기
	if(m_nSelectField != NONE_SELECT) GetFieldItemFormat(m_nSelectField);

	// 기본값 초기화
	wi.parityBitCnt = 0;

	// 전체 포멧 자료 얻기
	if(m_nBitLength == 0) wi.bitLen = 0; // Unused
	else if(m_nBitLength == 1) wi.bitLen = 0x81;  // 표준 26
	else if(m_nBitLength == 2) wi.bitLen = 0x82; // 표준 34
	else // Customize
	{
		wi.bitLen = (BYTE)atol(m_sCustom);
	}
	wi.portState = m_nPortState;
	wi.tpi = m_nIntervalTime;
	wi.tpw = m_nWidthTime;
	
	int idx;
	// Card Data Mask Clear
	for(idx=0;idx<5;idx++)
	{
		memset(wi.ci[idx].bitMask, 0x00, 16);
	}

	CString strTitle;
	for(idx=0; idx < m_nCountItem; idx++)
	{
		pItemField[idx]->GetWindowText(strTitle);
		if(strTitle == TITLE_CARD1)
		{
			SetBitMaskValue(wi.ci[0].bitMask, idx, true);
		}
		else if(strTitle == TITLE_CARD2)
		{
			SetBitMaskValue(wi.ci[1].bitMask, idx, true);
		}
		else if(strTitle == TITLE_CARD3)
		{
			SetBitMaskValue(wi.ci[2].bitMask, idx, true);
		}
		else if(strTitle == TITLE_CARD4)
		{
			SetBitMaskValue(wi.ci[3].bitMask, idx, true);
		}
		else if(strTitle == TITLE_CARD5)
		{
			SetBitMaskValue(wi.ci[4].bitMask, idx, true);
		}
		else if(strTitle == TITLE_ODD)
		{
			if(wi.parityBitCnt > 9) 
			{
				AfxMessageBox(theApp.multiLang->GetTextItem(TDS_OVERCOUNT_PARITY));
				return false;
			}
			memcpy(&wi.pi[wi.parityBitCnt], &parityData[idx], sizeof(stWiegandParity));
			wi.parityBitCnt++;
		}
		else if(strTitle == TITLE_EVEN)
		{
			if(wi.parityBitCnt > 9) 
			{
				AfxMessageBox(theApp.multiLang->GetTextItem(TDS_OVERCOUNT_PARITY));
				return false;
			}
			memcpy(&wi.pi[wi.parityBitCnt], &parityData[idx], sizeof(stWiegandParity));
			wi.parityBitCnt++;
		}
		else
		{
		}
	}

	return true;
}

void CSetWiegandInDlg::OnBtRegist() 
{
	UpdateData(TRUE);
	BYTE retVal;

	CheckCodeAndName(GetDlgItem(IDC_ED_CODE), SIZE_CODE4, GetDlgItem(IDC_ED_NAME), SIZE_NAME);

	LVFINDINFO	lvfi;
	lvfi.flags = LVFI_STRING;
	lvfi.psz = m_sCode.GetBuffer(0);
	int nItem = m_lcList.FindItem(&lvfi);
	if(nItem >= 0) // Exist
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_EXIST_CODE));
		return;
	}

	if(!GetWiegandFormatData()) return;

	// 정보 저장
	long	d_type = 2; // 1:Out, 2: In
	long	l_type = 4;
	long	l_wi = sizeof(stWiegandIn);
	retVal = theApp.udb.dbRecordWrite("tWiegand", 4,
			"C_Code", COL_VCHAR, m_sCode.GetBuffer(0), m_sCode.GetLength(),
			"C_Name", COL_VCHAR, m_sName.GetBuffer(0), m_sName.GetLength(),
			"L_Type", COL_LONG, &d_type, l_type,
			"B_FormatData", COL_LVBINARY, &wi, l_wi);
	if(retVal == RSP_OK)
	{
		m_lcList.InsertItem(0, m_sCode);
		m_lcList.SetItemText(0, 1, m_sName);
		DBSaveAuditServerLog(sc.logon.uid, JOB_CLASS_ELSEINFO, JOB_PROC_INSERT, m_sCode);
	}
	else
	{
		theApp.udb.ErrorMessage("[W:tWiegand] Fail to Regist Wiegand Format.!!!");
		return;
	}
	UpdateData(FALSE);
}

void CSetWiegandInDlg::OnBtModify() 
{
	UpdateData(TRUE);

	CheckCodeAndName(GetDlgItem(IDC_ED_CODE), SIZE_CODE4, GetDlgItem(IDC_ED_NAME), SIZE_NAME);

	if(!GetWiegandFormatData()) return;

	LVFINDINFO	lvfi;
	lvfi.flags = LVFI_STRING;
	lvfi.psz = m_sCode.GetBuffer(0);
	int nItem = m_lcList.FindItem(&lvfi);
	if(nItem < 0) // None
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_NONE_CODE));
		return;
	}

	if(AfxMessageBox(theApp.multiLang->GetTextItem(TDS_CONF_MODIFY), MB_OKCANCEL) == IDCANCEL) return;
	
	CString strQ;
	strQ.Format("where C_Code = '%s' and L_Type = 2", m_sCode);

	long	l_name = m_sName.GetLength();
	long	l_wi = sizeof(stWiegandIn);

	BYTE retVal = theApp.udb.dbRecordUpdate("tWiegand", 2, strQ,
					"c_name", COL_VCHAR, m_sName.GetBuffer(0), l_name,
					"B_FormatData", COL_LVBINARY, &wi, l_wi);
	if(retVal == RSP_OK)
	{
		m_lcList.SetItemText(nItem, 1, m_sName);
	}
	else
	{
		theApp.udb.ErrorMessage("[U:tWiegand] Fail to Modify Wiegand Data.!!!");
	}
	UpdateData(FALSE);
}

void CSetWiegandInDlg::OnBtDelete() 
{
	UpdateData(TRUE);

	if(!IsRightCode(m_sCode, 4)) 
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_CODEINVALID));
		GetDlgItem(IDC_ED_CODE)->SetFocus();
		return;
	}

	LVFINDINFO	lvfi;
	lvfi.flags = LVFI_STRING;
	lvfi.psz = m_sCode.GetBuffer(0);
	int nItem = m_lcList.FindItem(&lvfi);
	if(nItem < 0) // None
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_NONE_CODE));
		GetDlgItem(IDC_ED_CODE)->SetFocus();
		return;
	}

	if(AfxMessageBox(theApp.multiLang->GetTextItem(TDS_CONF_DELETE), MB_OKCANCEL) == IDCANCEL) return;
	
	CString strQ;
	strQ.Format("where C_Code = '%s' and L_Type = 2", m_sCode);
	BYTE retVal = theApp.udb.dbRecordDelete("tWiegand", strQ);
	if(retVal == RSP_OK)
	{
		m_lcList.DeleteItem(nItem);
	}
	else
	{
		theApp.udb.ErrorMessage("[D:tWiegand] Fail to Delete Wiegand Data.!!!");
	}
	UpdateData(FALSE);
}

void CSetWiegandInDlg::OnItemchangedLcList(NMHDR* pNMHDR, LRESULT* pResult) 
{
	NM_LISTVIEW* pNMListView = (NM_LISTVIEW*)pNMHDR;
	// TODO: Add your control notification handler code here
	if(pNMListView->uNewState == 3)
	{
		int nItem = m_lcList.GetNextItem(-1, LVNI_SELECTED);
		if(nItem < 0) return;
		
		m_sCode = m_lcList.GetItemText(nItem, 0);
		m_sName = m_lcList.GetItemText(nItem, 1);

		RefreshData(m_sCode);
		UpdateData(FALSE);
	}	
	*pResult = 0;
}

void CSetWiegandInDlg::OnBtReadFromTerminal() 
{
	UpdateData(TRUE);
	m_TerminalID = atol(m_sTerminal);
	if(m_TerminalID == 0) 
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_NOSET_TERMINAL));
		GetDlgItem(IDC_CB_TERMINAL)->SetFocus();
		return;
	}
	// 단말기에서 Wiegand 정보 얻음
	GetDlgItem(IDC_BT_READFROMTERMINAL)->EnableWindow(FALSE);
	GetDlgItem(IDC_BT_SENDTOTERMINAL)->EnableWindow(FALSE);

	m_ClientID = sc.cid;

	PACKET_HEADER	bh;
	memset(&bh, 0x00, LEN_HEADER);
	bh.Start = START_MARK;
	bh.Command = 0x41;
	bh.ClientID = m_ClientID;
	bh.TerminalID = m_TerminalID;
	bh.Param3[0] = 0x00; // Get
	bh.Param3[1] = 0x02; // Wiegand IN
	bh.ExtraDataLen = 0; // Get ==> 0
	bh.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&bh);
	bh.ExtraCheckSum = GetExtraCheckSum((BYTE*)&wi, bh.ExtraDataLen);
	theApp.pSocket->SendPacket(bh);
	
	bWaitResponse = true;
	SetTimer(TIMER_EVENT, TRANS_TIMEOUT, NULL);

	m_stMsg.SetWindowText(theApp.multiLang->GetTextItem(TDS_MSG_PLEASEWAIT));
	UpdateData(FALSE);	
}

void CSetWiegandInDlg::OnBtSendToTerminal() 
{
	// 현재 Wiegna 정보를 단말기로 보냄(단말기 선택 후)
	UpdateData(TRUE);

	if(!GetWiegandFormatData()) return;

	GetDlgItem(IDC_BT_READFROMTERMINAL)->EnableWindow(FALSE);
	GetDlgItem(IDC_BT_SENDTOTERMINAL)->EnableWindow(FALSE);
	m_stMsg.SetWindowText(theApp.multiLang->GetTextItem(TDS_MSG_PLEASEWAIT));

	m_ClientID = sc.cid;

	// 전문 생성
	PACKET_HEADER	bh; ZeroMemory(&bh, LEN_HEADER);
	bh.Start = START_MARK;
	bh.Command = CMD_WIEGAND_FORMAT;
	bh.ClientID = m_ClientID;
	bh.TerminalID = 0;
	bh.Param3[0] = 0x01; // Set Info
	bh.Param3[1] = 0x02; // Wiegand IN
	bh.ExtraDataLen = sizeof(stWiegandIn);
	bh.ExtraCheckSum = GetExtraCheckSum((BYTE*)&wi, bh.ExtraDataLen);
	CSyncTerminalDlg dlg;
	dlg.m_strTitle = theApp.multiLang->GetTextItem(TDS_SET_WIEGAND_IN);
	dlg.m_pHeader = &bh;
	dlg.m_pExtraData = (BYTE*)&wi;
	dlg.m_SendType = CMD_WIEGAND_FORMAT;
	dlg.DoModal();

	GetDlgItem(IDC_BT_READFROMTERMINAL)->EnableWindow(TRUE);
	GetDlgItem(IDC_BT_SENDTOTERMINAL)->EnableWindow(TRUE);
	return;
}

LRESULT CSetWiegandInDlg::OnSocketReceive(BYTE* rcvBuf, long rcvLen)
{
	if(!bWaitResponse) return 0; // 응답 대기 체크
	PACKET_HEADER	bh;
	memcpy(&bh, (BYTE*)rcvBuf, LEN_HEADER);

	switch(bh.Command)
	{
	case 0x41:
		if(bh.Param3[0] == 0x00 && bh.Param3[1] == 0x02)
		{
			KillTimer(TIMER_EVENT);
			bWaitResponse = false;

			GetDlgItem(IDC_BT_READFROMTERMINAL)->EnableWindow(TRUE);
			GetDlgItem(IDC_BT_SENDTOTERMINAL)->EnableWindow(TRUE);
			if(bh.ErrorCode[0] == '0')
			{
				// 성공
				m_stMsg.SetWindowText(theApp.multiLang->GetTextItem(TDS_DONE_PROCESS));
				memcpy(&wi, &rcvBuf[LEN_HEADER], bh.ExtraDataLen);
				SetWiegandFormatData();
			}
			else // 실패
			{
				// 에러
				CString	strMsg;
				char temp[5]={0,};
				memcpy(temp, bh.ErrorCode, 4);
				strMsg.Format(theApp.multiLang->GetTextItem(TDF_ERR_PROCESS), temp);
				m_stMsg.SetWindowText(strMsg);
			}
		}
		break;
	}
	return 0;
}

void CSetWiegandInDlg::OnTimer(UINT nIDEvent) 
{
	if(nIDEvent == TIMER_EVENT)
	{
		KillTimer(nIDEvent);
		CString strMsg;
		strMsg.Format(theApp.multiLang->GetTextItem(TDF_ERR_PROCESS), "1010"); // 작업중 타임아웃(Code:1010)
		m_stMsg.SetWindowText(strMsg);

		bWaitResponse = false;
		GetDlgItem(IDC_BT_READFROMTERMINAL)->EnableWindow(TRUE);
		GetDlgItem(IDC_BT_SENDTOTERMINAL)->EnableWindow(TRUE);
	}
}
