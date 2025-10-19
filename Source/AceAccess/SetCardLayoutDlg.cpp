// SetCardLayoutDlg.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "SetCardLayoutDlg.h"
#include "SetDataCardDlg.h"
#include "SetFpCardDlg.h"
#include "SyncTerminalDlg.h"
#include "../Common/UCMultiLang/UCMultiLang.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CSetCardLayoutDlg dialog


CSetCardLayoutDlg::CSetCardLayoutDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CSetCardLayoutDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CSetCardLayoutDlg)
	m_sCardSize = _T("");
	m_nTotalSector = 0;
	m_nCardType = -1;
	//}}AFX_DATA_INIT
}


void CSetCardLayoutDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CSetCardLayoutDlg)
	DDX_Control(pDX, IDC_BT_SET, m_btnSet);
	DDX_Control(pDX, IDC_BT_CLOSE, m_btnClose);
	DDX_Control(pDX, IDC_TB_CARDLAYOUT, m_tabCtrl);
	DDX_CBString(pDX, IDC_CB_CARDSIZE, m_sCardSize);
	DDX_Text(pDX, IDC_ED_TOTALSECTOR, m_nTotalSector);
	DDX_Radio(pDX, IDC_RB_CARDTYPE0, m_nCardType);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CSetCardLayoutDlg, CDialog)
	//{{AFX_MSG_MAP(CSetCardLayoutDlg)
	ON_BN_CLICKED(IDC_BT_SET, OnBtSet)
	ON_BN_CLICKED(IDC_BT_CLOSE, OnBtClose)
	ON_CBN_SELCHANGE(IDC_CB_CARDSIZE, OnSelchangeCbCardSize)
	ON_BN_CLICKED(IDC_RB_CARDTYPE0, OnRbCardType)
	ON_WM_CTLCOLOR()
	ON_BN_CLICKED(IDC_BT_SENDTOTERMINAL, OnBtSendtoterminal)
	ON_BN_CLICKED(IDC_RB_CARDTYPE1, OnRbCardType)
	//}}AFX_MSG_MAP
	ON_MESSAGE(UM_CHANGE_TAB, OnChangeTab)
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CSetCardLayoutDlg message handlers
void CSetCardLayoutDlg::RefreshControls() 
{
	SetWindowText(theApp.multiLang->GetTextItem(TDS_CARDLAYOUT_INFO)); // Title		
	GetDlgItem(IDC_ST_CARDCAPACITY)->SetWindowText(theApp.multiLang->GetTextItem(TDS_CARD_CAPACITY));
	GetDlgItem(IDC_ST_CARDSECTOR)->SetWindowText(theApp.multiLang->GetTextItem(TDS_CARD_SECTOR));
	GetDlgItem(IDC_ST_CARDVALUE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_CARD_TYPE));
	GetDlgItem(IDC_RB_CARDTYPE0)->SetWindowText(theApp.multiLang->GetTextItem(TDS_CARD_TYPE0));
	GetDlgItem(IDC_RB_CARDTYPE1)->SetWindowText(theApp.multiLang->GetTextItem(TDS_CARD_TYPE1));
	GetDlgItem(IDC_BT_SET)->SetWindowText(theApp.multiLang->GetTextItem(TDM_APPLY));
	GetDlgItem(IDC_FR_CARDINFO)->SetWindowText(theApp.multiLang->GetTextItem(TDS_CARD_INFO));
	GetDlgItem(IDC_BT_CLOSE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_CLOSE));
	GetDlgItem(IDC_BT_SENDTOTERMINAL)->SetWindowText(theApp.multiLang->GetTextItem(TDM_SEND_TO_TERMINAL));
}

BOOL CSetCardLayoutDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();

	RefreshControls();

	SetColorButton();
	
	((CComboBox*)GetDlgItem(IDC_CB_CARDSIZE))->AddString(theApp.multiLang->GetTextItem(TDF_EMT_CARDSIZE1K));
	((CComboBox*)GetDlgItem(IDC_CB_CARDSIZE))->AddString(theApp.multiLang->GetTextItem(TDF_EMT_CARDSIZE4K));
	((CComboBox*)GetDlgItem(IDC_CB_CARDSIZE))->AddString(theApp.multiLang->GetTextItem(TDF_EMT_CARDSIZE8K));

	// 저장된 값 DB에서 불러오기
	CString str;

	BYTE retVal = theApp.udb.dbRecordRead("iCardInfo", 5, "",
			"L_CardSize", COL_LONG, &d_cardsize, sizeof LONG, &l_cardsize,
			"L_CardType", COL_LONG, &d_cardtype, sizeof LONG, &l_cardtype,
			"L_ReadType", COL_LONG, &d_readtype, sizeof LONG, &l_readtype,
			"L_TemplateSize", COL_LONG, &d_templatesize, sizeof LONG, &l_templatesize,
			"L_TemplateCount", COL_LONG, &d_templatecount, sizeof LONG, &l_templatecount);
	
	if(retVal == RSP_ERROR) // Error
	{
		theApp.udb.ErrorMessage("[R:iFpCardLayout] Fail to Get FpCard");
		EndDialog(0);
		return TRUE;
	}
	else if(retVal == RSP_NODATA)
	{
		// 초기값 설정
		d_cardsize = 1;			// 1K 카드
		d_cardtype = 0;			// 일반카드
		d_readtype = 0;			// 시리얼번호
		d_templatesize = 0;		// 지문 크기 0
		d_templatecount = 0;	// 지문 갯수 0
	}

	// CardLayout 탭 생성
	m_tabCtrl.SetDlgPages(2, true);
	m_tabCtrl.AddDlgPages(new CSetDataCardDlg, IDD_SET_DATACARD, theApp.multiLang->GetTextItem(TDS_CARD_TYPE0));
	m_tabCtrl.AddDlgPages(new CSetFpCardDlg, IDD_SET_FPCARD, theApp.multiLang->GetTextItem(TDS_CARD_TYPE1));

//	m_tabCtrl.InsertItem(0, TDS_HEAD_DATACARD);
//	m_tabCtrl.InsertItem(1, TDS_HEAD_FPCARD);
	m_tabCtrl.Init(d_cardtype);

	DWORD dwFlags = 0;
	dwFlags |= ETC_FLAT;
	dwFlags |= ETC_COLOR;
	dwFlags |= ETC_SELECTION;

	m_tabCtrl.SetBkgndColor(BACKCOLOR);
	m_tabCtrl.EnableDraw(BTC_NONE); 
	m_tabCtrl.EnableCustomLook(TRUE, dwFlags);
	m_tabCtrl.Invalidate();

	m_sCardSize.Format("%d", d_cardsize);
	m_nCardType = d_cardtype;
	m_nTotalSector = atol(m_sCardSize) * 16;

	((CSetDataCardDlg*)pTabDlg[0])->InitializeSectorNumber();	
	((CSetFpCardDlg*)pTabDlg[1])->InitializeSectorNumber();	
	
	UpdateData(FALSE);
	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CSetCardLayoutDlg::OnBtSet() 
{
	// TODO: Add extra validation here
	UpdateData(TRUE);

	if(m_nCardType == 0) SaveDataCardLayout(pTabDlg[0]);
	else SaveFpCardLayout(pTabDlg[1]);
	
}

void CSetCardLayoutDlg::SaveDataCardLayout(CWnd *pTab)
{
	CSetDataCardDlg *pDlg = (CSetDataCardDlg*)pTab;

	pDlg->UpdateData(TRUE);

	if(pDlg->m_nDataSize > SIZE_CARDNUM)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_OVER_CARDDATA));
		return;
	}

	// DB 에 등록합시다.(기존값 삭제 ==> 새로 등록)
	bool bResult = true;
	BYTE retVal;
	theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_OFF);
	retVal = theApp.udb.dbRecordDelete("iCardInfo", "");
	if(retVal != RSP_OK)
	{
		theApp.udb.ErrorMessage("[D:iCardInfo] Fail to Set DataCard");
		bResult = false;
	}
	retVal = theApp.udb.dbRecordDelete("iCardLayout", "");
	if(retVal != RSP_OK)
	{
		theApp.udb.ErrorMessage("[D:iCardLayout] Fail to Set DataCard");
		bResult = false;
	}
	// 저장할 값 지정
	d_cardsize = atol(m_sCardSize); l_cardsize = 4;
	d_cardtype = m_nCardType; l_cardtype = 4;
	d_readtype = pDlg->m_nReadType; l_readtype = 4;
	
	if(d_readtype == 0) // 시리얼 번호 정보 입력
	{
		d_templatesize = pDlg->m_nSerialType; l_templatesize = 4;
	}
	else
	{
		d_templatesize = 0; l_templatesize = 4;
	}
	d_templatecount = 0; l_templatecount = 4;
	
	retVal = theApp.udb.dbRecordWrite("iCardInfo", 5,
					"L_CardSize", COL_LONG, &d_cardsize, l_cardsize,
					"L_CardType", COL_LONG, &d_cardtype, l_cardtype,
					"L_ReadType", COL_LONG, &d_readtype, l_readtype,
					"L_TemplateSize", COL_LONG, &d_templatesize, l_templatesize,
					"L_TemplateCount", COL_LONG, &d_templatecount, l_templatecount);

	if(retVal != RSP_OK)
	{
		theApp.udb.ErrorMessage("[W:iCardInfo] Fail to Set DataCard");
		bResult = false;
	}

	CString	str;
	int nItem = 0;
	int nCount = pDlg->m_lclist.GetItemCount();
	while(bResult && nItem < nCount)
	{
		d_index = nItem; l_index = 4;
		str = pDlg->m_lclist.GetItemText(nItem, 0);
		d_sector = atol(str); l_sector = 4;
		str = pDlg->m_lclist.GetItemText(nItem, 1);
		d_block = atol(str); l_block = 4;
		str = pDlg->m_lclist.GetItemText(nItem, 2);
		d_start = atol(str); l_start = 4;
		str = pDlg->m_lclist.GetItemText(nItem, 3);
		d_length = atol(str); l_length = 4;
		str = pDlg->m_lclist.GetItemText(nItem, 4);
		if(str == "A") d_keytype = 0x60;
		else d_keytype = 0x61;
		l_keytype = 4;
		str = pDlg->m_lclist.GetItemText(nItem, 5);
		l_keyvalue = sprintf(d_keyvalue, "%s%s%s%s%s%s", 
			str.Mid(0, 2), str.Mid(3, 2), str.Mid(6, 2), str.Mid(9, 2), str.Mid(12, 2), str.Mid(15, 2));

		if(d_readtype == 2)
			str = pDlg->m_lclist.GetItemText(nItem, 6);
		else
			str = "ff ff";
		
		l_AIDCode = sprintf(d_AIDCode, "%s%s", str.Mid(0, 2), str.Mid(3, 2));
		
		retVal = theApp.udb.dbRecordWrite("iCardLayout", 8,
					"L_Index", COL_LONG, &d_index, l_index,
					"L_Sector", COL_LONG, &d_sector, l_sector,
					"L_Block", COL_LONG, &d_block, l_block,
					"L_Start", COL_LONG, &d_start, l_start,
					"L_Length", COL_LONG, &d_length, l_length,
					"L_KeyType", COL_LONG, &d_keytype, l_keytype,
					"C_KeyValue", COL_CHAR, d_keyvalue, l_keyvalue,
					"C_AIDCode", COL_VCHAR, d_AIDCode, l_AIDCode);

		if(retVal != RSP_OK)
		{
			theApp.udb.ErrorMessage("[W:iCardLayout] Fail to Set DataCard");
			bResult = false;
		}
		nItem++;
	}
	if(bResult)
	{
		retVal = theApp.udb.dbExecuteTransact(SQL_COMMIT);
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_CARDLAYOUT_SETOK));
	}
	else
	{
		retVal = theApp.udb.dbExecuteTransact(SQL_ROLLBACK);
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_CARDLAYOUT_SETNG));
	}
	theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_ON);
}

void CSetCardLayoutDlg::SaveFpCardLayout(CWnd *pTab)
{
	CSetFpCardDlg *pDlg = (CSetFpCardDlg*)pTab;

	pDlg->UpdateData(TRUE);

	if(pDlg->m_lclist.GetItemCount() < pDlg->m_nNeedSector)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_LACK_SECTOR));
		return;
	}
	
	// DB 에 등록합시다.(기존값 삭제 ==> 새로 등록)
	bool bResult = true;
	BYTE retVal;
	theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_OFF);
	retVal = theApp.udb.dbRecordDelete("iCardInfo", "");
	if(retVal != RSP_OK)
	{
		theApp.udb.ErrorMessage("[D:iCardInfo] Fail to Set FpCard");
		bResult = false;
	}
	retVal = theApp.udb.dbRecordDelete("iCardLayout", "");
	if(retVal != RSP_OK)
	{
		theApp.udb.ErrorMessage("[D:iCardLayout] Fail to Set FpCard");
		bResult = false;
	}
	// 저장할 값 지정
	d_cardsize = atol(m_sCardSize); l_cardsize = 4;
	d_cardtype = m_nCardType; l_cardtype = 4;
	d_readtype = 0; l_readtype = 4;
	d_templatesize = atol(pDlg->m_sTemplateSize); l_templatesize = 4;
	d_templatecount = atol(pDlg->m_sTemplateCount); l_templatecount = 4;

	retVal = theApp.udb.dbRecordWrite("iCardInfo", 5,
					"L_CardSize", COL_LONG, &d_cardsize, l_cardsize,
					"L_CardType", COL_LONG, &d_cardtype, l_cardtype,
					"L_ReadType", COL_LONG, &d_readtype, l_readtype,
					"L_TemplateSize", COL_LONG, &d_templatesize, l_templatesize,
					"L_TemplateCount", COL_LONG, &d_templatecount, l_templatecount);
	if(retVal != RSP_OK)
	{
		theApp.udb.ErrorMessage("[W:iCardInfo] Fail to Set FpCard");
		bResult = false;
	}

	CString	str;
	int nItem = 0;
	int nCount = pDlg->m_lclist.GetItemCount();
	while(bResult && nItem < nCount)
	{
		str = pDlg->m_lclist.GetItemText(nItem, 0);
		d_sector = atol(str); l_sector = 4;
		str = pDlg->m_lclist.GetItemText(nItem, 1);
		if(str == "A") d_keytype = 0x60;
		else d_keytype = 0x61;
		l_keytype = 4;
		str = pDlg->m_lclist.GetItemText(nItem, 2);
		l_keyvalue = sprintf(d_keyvalue, "%s%s%s%s%s%s", 
			str.Mid(0, 2), str.Mid(3, 2), str.Mid(6, 2), str.Mid(9, 2), str.Mid(12, 2), str.Mid(15, 2));

		d_block = 0; l_block = 4;
		d_start = 0; l_start = 4;
		d_length = 0; l_length = 4;

		retVal = theApp.udb.dbRecordWrite("iCardLayout", 6,
					"L_Sector", COL_LONG, &d_sector, l_sector,
					"L_Block", COL_LONG, &d_block, l_block,
					"L_Start", COL_LONG, &d_start, l_start,
					"L_Length", COL_LONG, &d_length, l_length,
					"L_KeyType", COL_LONG, &d_keytype, l_keytype,
					"C_KeyValue", COL_CHAR, d_keyvalue, l_keyvalue);

		/*
		retVal = theApp.udb.dbRecordWrite("iCardLayout", 6,
					"L_Sector", COL_LONG, &d_sector, &l_sector,
					"L_Block", COL_LONG, &d_block, l_block,
					"L_Start", COL_LONG, &d_start, l_start,
					"L_Length", COL_LONG, &d_length, l_length,
					"L_KeyType", COL_LONG, &d_keytype, l_keytype,
					"C_KeyValue", COL_CHAR, &d_keyvalue, l_keyvalue);
		*/
		if(retVal != RSP_OK)
		{
			theApp.udb.ErrorMessage("[W:iCardLayout] Fail to Set FpCard");
			bResult = false;
		}
		nItem++;
	}
	if(bResult)
	{
		retVal = theApp.udb.dbExecuteTransact(SQL_COMMIT);
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_CARDLAYOUT_SETOK));
	}
	else
	{
		retVal = theApp.udb.dbExecuteTransact(SQL_ROLLBACK);
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_CARDLAYOUT_SETNG));
	}
	theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_ON);
}


void CSetCardLayoutDlg::OnBtClose() 
{
	EndDialog(0);
}

void CSetCardLayoutDlg::OnSelchangeCbCardSize() 
{
	int oldCardSize = atol(m_sCardSize);
	UpdateData(TRUE);
	if(oldCardSize == atol(m_sCardSize)) return;
	m_nTotalSector = atol(m_sCardSize) * 16;
	((CSetDataCardDlg*)pTabDlg[0])->m_lclist.DeleteAllItems();
	((CSetFpCardDlg*)pTabDlg[1])->m_lclist.DeleteAllItems();
	((CSetDataCardDlg*)pTabDlg[0])->InitializeSectorNumber();
	((CSetFpCardDlg*)pTabDlg[1])->InitializeSectorNumber();
	UpdateData(FALSE);
}

void CSetCardLayoutDlg::OnRbCardType() 
{
	int oldCardType = m_nCardType;
	UpdateData(TRUE);
	if(oldCardType != m_nCardType)
	{
		m_tabCtrl.ChangeTab(m_nCardType);
	}
	UpdateData(FALSE);
}

void CSetCardLayoutDlg::SetColorButton()
{
	m_btnSet.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btnClose.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
}

HBRUSH CSetCardLayoutDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	/*
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	*/
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}


void CSetCardLayoutDlg::OnBtSendtoterminal() 
{
	// TODO: Add your control notification handler code here
	CSyncTerminalDlg dlg;
	dlg.m_pListView = NULL;
	dlg.m_SendType = CMD_SEND_CARDLAYOUT;
	dlg.m_ClientID = sc.cid;
	dlg.m_ProcessCount = 0;
	dlg.DoModal();
	
}

void CSetCardLayoutDlg::OnChangeTab(UINT wParam, LONG lParam)
{
	m_nCardType = wParam;
	UpdateData(FALSE);
}
