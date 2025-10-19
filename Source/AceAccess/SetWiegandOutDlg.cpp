// SetWiegandOutDlg.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "SetWiegandOutDlg.h"
#include "../Common/UCMultiLang/UCMultiLang.h"
#include "../Common/UCSocketClient/UCSocketClient.h"

#include "SyncTerminalDlg.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CSetWiegandOutDlg dialog


CSetWiegandOutDlg::CSetWiegandOutDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CSetWiegandOutDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CSetWiegandOutDlg)
	m_sCode = _T("");
	m_sName = _T("");
	m_nIntervalTime = 0;
	m_nWidthTime = 0;
	m_sTerminal = _T("");
	m_nSiteCode = 0;
	m_nFailData = 0;
	m_nSendFail = -1;
	m_nBypass = -1;
	//}}AFX_DATA_INIT
	// 초기화
	m_nCountItem = 0;
	for(int i=0; i<128; i++)
	{
		pItemField[i] = NULL;
		pItemParity[i] = NULL;
	}
}


void CSetWiegandOutDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CSetWiegandOutDlg)
	DDX_Control(pDX, IDC_ST_MSG, m_stMsg);
	DDX_Control(pDX, IDC_LC_LIST, m_lcList);
	DDX_Control(pDX, IDC_FR_SET_PARITY, m_frSetParity);
	DDX_Control(pDX, IDC_FR_SET_FIELD, m_frSetField);
	DDX_Control(pDX, IDC_FR_FIELD_TYPE, m_frFieldType);
	DDX_Control(pDX, IDC_FR_BASIC, m_frBasic);
	DDX_Control(pDX, IDC_FR_INPUTINFO, m_frInputInfo);
	DDX_Control(pDX, IDC_BT_FIELD_FIX1, m_btnFix1);
	DDX_Control(pDX, IDC_BT_FIELD_FIX0, m_btnFix0);
	DDX_Control(pDX, IDC_BT_FIELD_DATA, m_btnData);
	DDX_Control(pDX, IDC_BT_FIELD_SITE, m_btnSite);
	DDX_Control(pDX, IDC_BT_FIELD_EVEN, m_btnEven);
	DDX_Control(pDX, IDC_BT_FIELD_ODD, m_btnOdd);
	DDX_CBString(pDX, IDC_CB_CUSTOM, m_sCustom);
	DDX_CBIndex(pDX, IDC_CB_PORT_STATE, m_nPortState);
	DDX_CBIndex(pDX, IDC_CB_BIT_LENGTH, m_nBitLength);
	DDX_Text(pDX, IDC_ED_CODE, m_sCode);
	DDV_MaxChars(pDX, m_sCode, 4);
	DDX_Text(pDX, IDC_ED_NAME, m_sName);
	DDV_MaxChars(pDX, m_sName, 30);
	DDX_Text(pDX, IDC_ED_INTERVAL_TIME, m_nIntervalTime);
	DDX_Text(pDX, IDC_ED_WIDTH_TIME, m_nWidthTime);
	DDX_CBString(pDX, IDC_CB_TERMINAL, m_sTerminal);
	DDX_Text(pDX, IDC_ED_SITE_CODE, m_nSiteCode);
	DDX_Text(pDX, IDC_ED_FAIL_DATA, m_nFailData);
	DDX_CBIndex(pDX, IDC_CB_SEND_FAIL, m_nSendFail);
	DDX_CBIndex(pDX, IDC_CB_BYPASS, m_nBypass);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CSetWiegandOutDlg, CDialog)
	//{{AFX_MSG_MAP(CSetWiegandOutDlg)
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
	ON_CBN_SELCHANGE(IDC_CB_SEND_FAIL, OnSelchangeCbSendFail)
	//}}AFX_MSG_MAP
	ON_MESSAGE(UM_SOCKET_RECEIVE, OnSocketReceive)
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CSetWiegandOutDlg message handlers
BOOL CSetWiegandOutDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();

	theApp.pSocket->RegisterWnd(m_hWnd);

	RefreshControls();
	MakeMaskItem();
	
	m_lcList.SetExtendedStyle(LVS_EX_FULLROWSELECT | LVS_EX_GRIDLINES);
	m_lcList.InsertColumn(0, theApp.multiLang->GetTextItem(TDS_CODE), LVCFMT_CENTER, 60);
	m_lcList.InsertColumn(1, theApp.multiLang->GetTextItem(TDS_NAME), LVCFMT_LEFT, 160);
	m_lcList.SetRowHeight(16);

	memset(&wo, 0x00, sizeof(stWiegandOut));

	//메뉴버턴지정
	m_btnSite.SetWindowText(TITLE_SITE);
	m_btnData.SetWindowText(TITLE_DATA);
	m_btnFix0.SetWindowText(TITLE_FIX0);
	m_btnFix1.SetWindowText(TITLE_FIX1);
	m_btnOdd.SetWindowText(TITLE_ODD);
	m_btnEven.SetWindowText(TITLE_EVEN);

	pItemMenu[0] = &m_btnSite;
	pItemMenu[1] = &m_btnData;
	pItemMenu[2] = &m_btnFix0;
	pItemMenu[3] = &m_btnFix1;
	pItemMenu[4] = &m_btnOdd;
	pItemMenu[5] = &m_btnEven;

	clrUndefined = RGB(255,255,255);
	m_btnSite.clrEnableBkgrd = RGB(128, 255, 255);
	m_btnData.clrEnableBkgrd = RGB(255, 255, 128);
	m_btnFix0.clrEnableBkgrd = RGB(255, 255, 255);
	m_btnFix1.clrEnableBkgrd = RGB(255, 255, 255);
	m_btnOdd.clrEnableBkgrd = RGB(185, 255, 185);
	m_btnEven.clrEnableBkgrd = RGB(185, 185, 255);


	int idx;
	for(idx=0; idx<6; idx++)
	{
		pItemMenu[idx]->fEnable = true;
		pItemMenu[idx]->ctrl_class = 0;
		pItemMenu[idx]->ctrl_id = idx;
	}
	m_nSelectMenu = NONE_SELECT; // No Select Meny
	m_nSelectField = NONE_SELECT; // No Select Field
	m_nSelectParity = NONE_SELECT; // No Select Parity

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
	// Send Fail
	((CComboBox*)GetDlgItem(IDC_CB_SEND_FAIL))->AddString("Not Anything");
	((CComboBox*)GetDlgItem(IDC_CB_SEND_FAIL))->AddString("Send Fail Data");
	((CComboBox*)GetDlgItem(IDC_CB_SEND_FAIL))->AddString("Invert Parity");
	((CComboBox*)GetDlgItem(IDC_CB_SEND_FAIL))->AddString("Card Serial");
	// Bypass
	((CComboBox*)GetDlgItem(IDC_CB_BYPASS))->AddString("UserID");
	((CComboBox*)GetDlgItem(IDC_CB_BYPASS))->AddString("Card Serial");
	((CComboBox*)GetDlgItem(IDC_CB_BYPASS))->AddString("UniqueID");

	GetCodeNameToList(GetDlgItem(IDC_LC_LIST), theApp.udb, "tWiegand", "where L_Type = 1 order by C_Code", false);
	GetIdNameToCombo(GetDlgItem(IDC_CB_TERMINAL), theApp.udb, "tTerminal", "order by L_ID", 4, false);
	
	InitializeData();
	OnSelchangeCbBitLength();
	OnSelchangeCbSendFail();
	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CSetWiegandOutDlg::OnDestroy() 
{
	CDialog::OnDestroy();
	
	for(int i=0; i<128; i++)
	{
		if(pItemField[i] != NULL) delete pItemField[i];
		if(pItemParity[i] != NULL) delete pItemParity[i];
	}

	theApp.pSocket->UnRegisterWnd(m_hWnd);	
}

void CSetWiegandOutDlg::RefreshControls() 
{
	SetWindowText(theApp.multiLang->GetTextItem(TDS_SET_WIEGAND_OUT));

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
}

bool CSetWiegandOutDlg::InitializeData()
{
	bWaitResponse = false;

	memset(&wo, 0x00, sizeof(stWiegandOut));
	memset(parityData, 0x00, sizeof(parityData));
	m_nBitLength = 0;	// Bit Length
	m_nPortState = 0;	// Port State
	m_nSendFail = 0; // Not Anything
	m_nBypass = 0; // Send UID

	UpdateData(FALSE);
	return true;
}

bool CSetWiegandOutDlg::RefreshData(LPCSTR strCode)
{
	InitializeData();

	if(strlen(strCode) > 0)
	{
		bool bResult = true;
		long l_wo = sizeof(stWiegandOut);
		memset(&wo, 0x00, l_wo);
		CString strQ;
		strQ.Format("where C_Code = '%s' and L_Type = 1", strCode);
		BYTE retVal = theApp.udb.dbRecordRead("tWiegand", 1, strQ,
						"B_FormatData", COL_LVBINARY, &wo, l_wo, &l_wo);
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

void CSetWiegandOutDlg::SetWiegandFormatData()
{
	// Basic Info
	m_nPortState = wo.portState;
	m_nSiteCode = wo.siteCode;
	m_nSendFail = wo.sendFail;
	m_nFailData = wo.failID;
	m_nBypass = wo.byPass;
	m_nIntervalTime = wo.tpi;
	m_nWidthTime = wo.tpw;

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
		pItemField[i]->clrEnableBkgrd = clrUndefined;
	}

	// 기본정보 셋팅
	if(wo.bitLen == 0)  // Unused
	{
		m_nBitLength = 0;
		GetDlgItem(IDC_CB_CUSTOM)->EnableWindow(FALSE);
		m_nCountItem = 0;
		// 메뉴 아이템 Setting
		for(i=0; i<6;i++)
		{
			pItemMenu[i]->fEnable = false;
			pItemMenu[i]->Invalidate();
		}
	}
	else if(wo.bitLen == 0x81)  // 표준 26
	{
		m_nBitLength = 1;
		m_nCountItem = 0;
		GetDlgItem(IDC_CB_CUSTOM)->EnableWindow(FALSE);
		// 메뉴 아이템 Setting
		for(i=0; i<6;i++)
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
				pItemField[i]->clrEnableBkgrd = clrUndefined;
			}
			pItemField[i]->Invalidate();
		}
		// Parity Item Setting
		EnableParityControl(FALSE);
	}
	else if(wo.bitLen == 0x82)  // 표준 34
	{
		m_nBitLength = 2;
		m_nCountItem = 0;
		GetDlgItem(IDC_CB_CUSTOM)->EnableWindow(FALSE);
		// 메뉴 아이템 Setting
		for(i=0; i<6;i++)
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
				pItemField[i]->clrEnableBkgrd = clrUndefined;
			}
			pItemField[i]->Invalidate();
		}
		// Parity Item Setting
		EnableParityControl(FALSE);
	}
	else // Customize
	{
		m_nBitLength = 3;
		m_nCountItem = wo.bitLen;
		m_sCustom.Format("%d", wo.bitLen);
		GetDlgItem(IDC_CB_CUSTOM)->EnableWindow(TRUE);
		// 메뉴 아이템 Setting
		for(int i=0; i<6;i++)
		{
			pItemMenu[i]->fEnable = true;
			pItemMenu[i]->Invalidate();
		}
		// Site
		for(i=0;i<128;i++)
		{
			if(GetBitMaskValue(wo.maskSiteCode, i))
			{
				pItemField[i]->SetWindowText(TITLE_SITE);
				pItemField[i]->clrEnableBkgrd = m_btnSite.clrEnableBkgrd;
			}
		}
		// Data
		for(i=0;i<128;i++)
		{
			if(GetBitMaskValue(wo.maskUserID, i))
			{
				pItemField[i]->SetWindowText(TITLE_DATA);
				pItemField[i]->clrEnableBkgrd = m_btnData.clrEnableBkgrd;
			}
		}
		// FIX 0
		for(i=0;i<128;i++)
		{
			if(GetBitMaskValue(wo.maskValue0, i))
			{
				pItemField[i]->SetWindowText(TITLE_FIX0);
				pItemField[i]->clrEnableBkgrd = m_btnFix0.clrEnableBkgrd;
			}
		}
		// FIX 1
		for(i=0;i<128;i++)
		{
			if(GetBitMaskValue(wo.maskValue1, i))
			{
				pItemField[i]->SetWindowText(TITLE_FIX1);
				pItemField[i]->clrEnableBkgrd = m_btnFix1.clrEnableBkgrd;
			}
		}
		// Parity
		for(i=0;i<wo.parityBitCnt;i++)
		{
			if(wo.pi[i].type == 1) // ODD Parity
			{
				pItemField[wo.pi[i].position]->SetWindowText(TITLE_ODD);
				pItemField[wo.pi[i].position]->clrEnableBkgrd = m_btnOdd.clrEnableBkgrd;
				memcpy(&parityData[wo.pi[i].position], &wo.pi[i], sizeof(stWiegandParity));
			}
			else if(wo.pi[i].type == 2) // EVEN Parity
			{
				pItemField[wo.pi[i].position]->SetWindowText(TITLE_EVEN);
				pItemField[wo.pi[i].position]->clrEnableBkgrd = m_btnEven.clrEnableBkgrd;
				memcpy(&parityData[wo.pi[i].position], &wo.pi[i], sizeof(stWiegandParity));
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

	OnSelchangeCbSendFail();
}

void CSetWiegandOutDlg::OnClickDownMaskControl(WPARAM wParam, LPARAM lParam)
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
		if(strMenu == TITLE_SITE || strMenu == TITLE_DATA || strMenu == TITLE_FIX0 || strMenu == TITLE_FIX1)
		{
			EnableParityControl(FALSE);
		}
		else if(strMenu == TITLE_ODD || strMenu == TITLE_EVEN) // Parity Item
		{
			EnableParityControl(TRUE);
		}
		else
		{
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

void CSetWiegandOutDlg::GetFieldItemFormat(long idxItem)
{
	CString strItem;
	pItemField[idxItem]->GetWindowText(strItem);
	if(strItem == TITLE_SITE)
	{
	}
	else if(strItem == TITLE_DATA)
	{
	}
	else if(strItem == TITLE_FIX0)
	{
	}
	else if(strItem == TITLE_FIX1)
	{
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

void CSetWiegandOutDlg::GetBitMask(BYTE *pBitMask)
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

void CSetWiegandOutDlg::SetBitMask(BYTE *pBitMask)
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


void CSetWiegandOutDlg::SetFieldItemFormat(long idxItem)
{
	CString strItem;
	pItemField[idxItem]->GetWindowText(strItem);
	if(strItem == TITLE_SITE)
	{
	}
	else if(strItem == TITLE_DATA)
	{
	}
	else if(strItem == TITLE_FIX0)
	{
	}
	else if(strItem == TITLE_FIX1)
	{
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

void CSetWiegandOutDlg::MakeMaskItem() 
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
	GetDlgItem(IDC_BT_FIELD_SITE)->GetWindowRect(&rc);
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
	GetDlgItem(IDC_BT_FIELD_SITE)->GetWindowRect(&rc);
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

long CSetWiegandOutDlg::CreateMaskItemWnd(CSubBtnMask** pItem, long idx, UINT stControl, long side, SIZE sz, DWORD dwStyle, CFont *pFont)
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

void CSetWiegandOutDlg::OnLButtonDown(UINT nFlags, CPoint point) 
{
	if(m_nSelectMenu != NONE_SELECT)
	{
		pItemMenu[m_nSelectMenu]->fSelect = false;
		pItemMenu[m_nSelectMenu]->Invalidate();
		m_nSelectMenu = NONE_SELECT;
	}
	CDialog::OnLButtonDown(nFlags, point);
}


void CSetWiegandOutDlg::OnSelchangeCbCustom() 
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
			pItemField[i]->clrEnableBkgrd = clrUndefined;
		}
		else // Disable
		{
			pItemField[i]->fEnable = false;
			pItemField[i]->SetWindowText(TITLE_NONE);
			pItemField[i]->clrEnableBkgrd = clrUndefined;
		}
		pItemField[i]->Invalidate();
	}
	// Parity Item Setting
	EnableParityControl(FALSE);

	UpdateData(FALSE);
}


void CSetWiegandOutDlg::OnSelchangeCbBitLength() 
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
		m_nCountItem = 0;

		// 메뉴 아이템 Setting
		for(i=0; i<6;i++)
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
				pItemField[i]->clrEnableBkgrd = clrUndefined;
			}
			pItemField[i]->Invalidate();
		}
		// Parity Item Setting
		EnableParityControl(FALSE);
	}
	else if(m_nBitLength == 2)// 표준 34
	{
		GetDlgItem(IDC_CB_CUSTOM)->EnableWindow(FALSE);
		m_nCountItem = 0;
		
		// 메뉴 아이템 Setting
		for(i=0; i<6;i++)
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
				pItemField[i]->clrEnableBkgrd = clrUndefined;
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
		for(int i=0; i<6;i++)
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
		for(int i=0; i<6;i++)
		{
			pItemMenu[i]->fEnable = false;
			pItemMenu[i]->Invalidate();
		}

		// 필드 아이템 Setting
		for(i=0; i<128;i++)
		{
			pItemField[i]->fEnable = false;
			pItemField[i]->SetWindowText(TITLE_NONE);
			pItemField[i]->clrEnableBkgrd = clrUndefined;
			pItemField[i]->Invalidate();
		}
		// Parity Item Setting
		EnableParityControl(FALSE);
	}
	UpdateData(FALSE);
}

void CSetWiegandOutDlg::EnableMaskItem(long enableCount)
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
				pItemField[i]->clrEnableBkgrd = clrUndefined;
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

void CSetWiegandOutDlg::EnableParityControl(BOOL bFlag)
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

HBRUSH CSetWiegandOutDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

bool CSetWiegandOutDlg::GetWiegandFormatData()
{
	UpdateData(TRUE);

	// 최종 작업 자료 얻기
	if(m_nSelectField != NONE_SELECT) GetFieldItemFormat(m_nSelectField);

	// 기본값 초기화
	wo.parityBitCnt = 0;

	// 각 Mask Clear
	memset(wo.maskSiteCode, 0x00, 16);
	memset(wo.maskUserID, 0x00, 16);
	memset(wo.maskValue0, 0x00, 16);
	memset(wo.maskValue1, 0x00, 16);

	// 전체 포멧 자료 얻기
	if(m_nBitLength == 0) wo.bitLen = 0; // Unused
	else if(m_nBitLength == 1) wo.bitLen = 0x81;  // 표준 26
	else if(m_nBitLength == 2) wo.bitLen = 0x82; // 표준 34
	else // Customize
	{
		wo.bitLen = (BYTE)atol(m_sCustom);
	}
	wo.portState = m_nPortState;
	wo.siteCode = m_nSiteCode;
	wo.sendFail = m_nSendFail;
	wo.failID = m_nFailData ;
	wo.byPass = m_nBypass;
	wo.tpi = m_nIntervalTime;
	wo.tpw = m_nWidthTime;
	
	int idx;
	CString strTitle;
	for(idx=0; idx < m_nCountItem; idx++)
	{
		pItemField[idx]->GetWindowText(strTitle);
		if(strTitle == TITLE_NONE)
		{
			CString strTemp;
			strTemp.Format("[%d] Field is not defined.!!!", idx+1);
			AfxMessageBox(strTemp);
			return false;
		}
		else if(strTitle == TITLE_SITE)
		{
			SetBitMaskValue(wo.maskSiteCode, idx, true);
		}
		else if(strTitle == TITLE_DATA)
		{
			SetBitMaskValue(wo.maskUserID, idx, true);
		}
		else if(strTitle == TITLE_FIX0)
		{
			SetBitMaskValue(wo.maskValue0, idx, true);
		}
		else if(strTitle == TITLE_FIX1)
		{
			SetBitMaskValue(wo.maskValue1, idx, true);
		}
		else if(strTitle == TITLE_ODD)
		{
			if(wo.parityBitCnt > 9) 
			{
				AfxMessageBox(theApp.multiLang->GetTextItem(TDS_OVERCOUNT_PARITY));
				return false;
			}
			memcpy(&wo.pi[wo.parityBitCnt], &parityData[idx], sizeof(stWiegandParity));
			wo.parityBitCnt++;
		}
		else if(strTitle == TITLE_EVEN)
		{
			if(wo.parityBitCnt > 9) 
			{
				AfxMessageBox(theApp.multiLang->GetTextItem(TDS_OVERCOUNT_PARITY));
				return false;
			}
			memcpy(&wo.pi[wo.parityBitCnt], &parityData[idx], sizeof(stWiegandParity));
			wo.parityBitCnt++;
		}
		else
		{
		}
	}

	return true;
}

void CSetWiegandOutDlg::OnBtRegist() 
{
	UpdateData(TRUE);
	BYTE retVal;

	if(!IsRightCode(m_sCode, 4)) 
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_CODEINVALID));
		return;
	}

	if(m_sName.GetLength() == 0)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_NAME));
		return;
	}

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
	long	d_type = 1; // 1:Out, 2: In
	long	l_type = 4;
	long	l_wo = sizeof(stWiegandOut);
	retVal = theApp.udb.dbRecordWrite("tWiegand", 4,
			"C_Code", COL_VCHAR, m_sCode.GetBuffer(0), m_sCode.GetLength(),
			"C_Name", COL_VCHAR, m_sName.GetBuffer(0), m_sName.GetLength(),
			"L_Type", COL_LONG, &d_type, l_type,
			"B_FormatData", COL_LVBINARY, &wo, l_wo);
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

void CSetWiegandOutDlg::OnBtModify() 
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
	strQ.Format("where C_Code = '%s' and L_Type = 1", m_sCode);

	long	l_name = m_sName.GetLength();
	long	l_wo = sizeof(stWiegandOut);

	BYTE retVal = theApp.udb.dbRecordUpdate("tWiegand", 2, strQ,
					"c_name", COL_VCHAR, m_sName.GetBuffer(0), l_name,
					"B_FormatData", COL_LVBINARY, &wo, l_wo);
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

void CSetWiegandOutDlg::OnBtDelete() 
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
	strQ.Format("where C_Code = '%s' and L_Type = 1", m_sCode);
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

void CSetWiegandOutDlg::OnItemchangedLcList(NMHDR* pNMHDR, LRESULT* pResult) 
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

void CSetWiegandOutDlg::OnBtReadFromTerminal() 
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
	bh.Param3[1] = 0x01; // Wiegand OUT
	bh.ExtraDataLen = 0; // Get ==> 0
	bh.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&bh);
	bh.ExtraCheckSum = GetExtraCheckSum((BYTE*)&wo, bh.ExtraDataLen);
	theApp.pSocket->SendPacket(bh);
	
	bWaitResponse = true;
	SetTimer(TIMER_EVENT, TRANS_TIMEOUT, NULL);

	m_stMsg.SetWindowText(theApp.multiLang->GetTextItem(TDS_MSG_PLEASEWAIT));
	UpdateData(FALSE);	
}

void CSetWiegandOutDlg::OnBtSendToTerminal() 
{
	// 현재 Wiegand 정보를 단말기로 보냄(단말기 선택 후)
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
	bh.Param3[1] = 0x01; // Wiegand OUT
	bh.ExtraDataLen = sizeof(stWiegandOut);
	bh.ExtraCheckSum = GetExtraCheckSum((BYTE*)&wo, bh.ExtraDataLen);
	CSyncTerminalDlg dlg;
	dlg.m_strTitle = theApp.multiLang->GetTextItem(TDS_SET_WIEGAND_OUT);
	dlg.m_pHeader = &bh;
	dlg.m_pExtraData = (BYTE*)&wo;
	dlg.m_SendType = CMD_WIEGAND_FORMAT;
	dlg.DoModal();

	GetDlgItem(IDC_BT_READFROMTERMINAL)->EnableWindow(TRUE);
	GetDlgItem(IDC_BT_SENDTOTERMINAL)->EnableWindow(TRUE);
	return;
}

LRESULT CSetWiegandOutDlg::OnSocketReceive(BYTE* rcvBuf, long rcvLen)
{
	if(!bWaitResponse) return 0; // 응답 대기 체크
	PACKET_HEADER	bh;
	memcpy(&bh, (BYTE*)rcvBuf, LEN_HEADER);

	switch(bh.Command)
	{
	case 0x41:
		if(bh.Param3[0] == 0x00 && bh.Param3[1] == 0x01)
		{
			KillTimer(TIMER_EVENT);
			bWaitResponse = false;

			GetDlgItem(IDC_BT_READFROMTERMINAL)->EnableWindow(TRUE);
			GetDlgItem(IDC_BT_SENDTOTERMINAL)->EnableWindow(TRUE);
			if(bh.ErrorCode[0] == '0')
			{
				// 성공
				m_stMsg.SetWindowText(theApp.multiLang->GetTextItem(TDS_DONE_PROCESS));
				memcpy(&wo, &rcvBuf[LEN_HEADER], bh.ExtraDataLen);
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

void CSetWiegandOutDlg::OnTimer(UINT nIDEvent) 
{
	if(nIDEvent == TIMER_EVENT)
	{
		KillTimer(nIDEvent);
		CString strMsg;
		strMsg.Format(theApp.multiLang->GetTextItem(TDF_ERR_PROCESS), "1010"); // 작업중 타임아웃(Code:1010)
		AfxMessageBox(strMsg);
		m_stMsg.SetWindowText(strMsg);

		bWaitResponse = false;
		GetDlgItem(IDC_BT_READFROMTERMINAL)->EnableWindow(TRUE);
		GetDlgItem(IDC_BT_SENDTOTERMINAL)->EnableWindow(TRUE);
	}
}

void CSetWiegandOutDlg::OnSelchangeCbSendFail()
{
	UpdateData(TRUE);
	
	if(m_nSendFail == 1)
	{
		GetDlgItem(IDC_ED_FAIL_DATA)->EnableWindow(TRUE);
	}
	else
	{
		GetDlgItem(IDC_ED_FAIL_DATA)->EnableWindow(FALSE);
	}
	UpdateData(FALSE);
}
