// SetDataCardDlg.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "SetDataCardDlg.h"
#include "SetCardLayoutDlg.h"
#include "../Common/UCMultiLang/UCMultiLang.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif


/////////////////////////////////////////////////////////////////////////////
// CSetDataCardDlg dialog

CSetDataCardDlg::CSetDataCardDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CSetDataCardDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CSetDataCardDlg)
	m_nLength = 0;
	m_nStart = 0;
	m_nDataSize = 0;
	m_sKeyValue1 = _T("");
	m_sKeyValue2 = _T("");
	m_sKeyValue3 = _T("");
	m_sKeyValue4 = _T("");
	m_sKeyValue5 = _T("");
	m_sKeyValue6 = _T("");
	m_nReadType = -1;
	m_nKeyType = -1;
	m_nBlock = -1;
	m_sSectorNumber = _T("");
	m_strAIDCode1 = _T("");
	m_strAIDCode2 = _T("");
	m_nSerialType = -1;
	//}}AFX_DATA_INIT
}


void CSetDataCardDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CSetDataCardDlg)
	DDX_Control(pDX, IDC_BT_INITIALIZE, m_btnInitialize);
	DDX_Control(pDX, IDC_CB_SECTOR, m_cbSector);
	DDX_Control(pDX, IDC_BT_INSERT, m_btnInsert);
	DDX_Control(pDX, IDC_BT_DELETE, m_btnDelete);
	DDX_Control(pDX, IDC_LC_LIST, m_lclist);
	DDX_Text(pDX, IDC_ED_LENGTH, m_nLength);
	DDV_MinMaxInt(pDX, m_nLength, 0, 16);
	DDX_Text(pDX, IDC_ED_START, m_nStart);
	DDV_MinMaxInt(pDX, m_nStart, 0, 16);
	DDX_Text(pDX, IDC_ED_DATASIZE, m_nDataSize);
	DDX_Text(pDX, IDC_ED_KEYVALUE1, m_sKeyValue1);
	DDV_MaxChars(pDX, m_sKeyValue1, 2);
	DDX_Text(pDX, IDC_ED_KEYVALUE2, m_sKeyValue2);
	DDV_MaxChars(pDX, m_sKeyValue2, 2);
	DDX_Text(pDX, IDC_ED_KEYVALUE3, m_sKeyValue3);
	DDV_MaxChars(pDX, m_sKeyValue3, 2);
	DDX_Text(pDX, IDC_ED_KEYVALUE4, m_sKeyValue4);
	DDV_MaxChars(pDX, m_sKeyValue4, 2);
	DDX_Text(pDX, IDC_ED_KEYVALUE5, m_sKeyValue5);
	DDV_MaxChars(pDX, m_sKeyValue5, 2);
	DDX_Text(pDX, IDC_ED_KEYVALUE6, m_sKeyValue6);
	DDV_MaxChars(pDX, m_sKeyValue6, 2);
	DDX_Radio(pDX, IDC_RB_READTYPE0, m_nReadType);
	DDX_Radio(pDX, IDC_RB_KEYTYPE0, m_nKeyType);
	DDX_CBIndex(pDX, IDC_CB_BLOCK, m_nBlock);
	DDX_CBString(pDX, IDC_CB_SECTOR, m_sSectorNumber);
	DDX_Text(pDX, IDC_ED_AID_CODE1, m_strAIDCode1);
	DDV_MaxChars(pDX, m_strAIDCode1, 2);
	DDX_Text(pDX, IDC_ED_AID_CODE2, m_strAIDCode2);
	DDV_MaxChars(pDX, m_strAIDCode2, 2);
	DDX_Radio(pDX, IDC_RB_SERIAL_TYPE0, m_nSerialType);
	//}}AFX_DATA_MAP
}

BEGIN_MESSAGE_MAP(CSetDataCardDlg, CDialog)
	//{{AFX_MSG_MAP(CSetDataCardDlg)
	ON_BN_CLICKED(IDC_BT_INSERT, OnBtInsert)
	ON_BN_CLICKED(IDC_BT_DELETE, OnBtDelete)
	ON_NOTIFY(LVN_ITEMCHANGED, IDC_LC_LIST, OnItemchangedLcList)
	ON_WM_CTLCOLOR()
	ON_CBN_SELCHANGE(IDC_CB_SECTOR, OnSelchangeCbSector)
	ON_BN_CLICKED(IDC_BT_INITIALIZE, OnBtInitialize)
	ON_BN_CLICKED(IDC_RB_READTYPE0, OnRbReadType)
	ON_BN_CLICKED(IDC_RB_READTYPE1, OnRbReadType)
	ON_BN_CLICKED(IDC_RB_READTYPE2, OnRbReadType)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CSetDataCardDlg message handlers
void CSetDataCardDlg::RefreshControls() 
{
	// 버턴 변경
	m_btnInitialize.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btnInsert.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btnDelete.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);

	GetDlgItem(IDC_FR_READTYPE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_AUTH_TYPE));

	GetDlgItem(IDC_FR_SERIAL_TYPE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_SERIAL_TYPE));

	GetDlgItem(IDC_FR_SECTOR_INFO)->SetWindowText(theApp.multiLang->GetTextItem(TDC_FR_SECTORINFO));
	GetDlgItem(IDC_ST_SECTOR)->SetWindowText(theApp.multiLang->GetTextItem(TDS_SECTOR));
	GetDlgItem(IDC_ST_BLOCK)->SetWindowText(theApp.multiLang->GetTextItem(TDS_BLOCK));
	GetDlgItem(IDC_ST_DATASTART)->SetWindowText(theApp.multiLang->GetTextItem(TDS_START));
	GetDlgItem(IDC_ST_DATALENGTH)->SetWindowText(theApp.multiLang->GetTextItem(TDS_LENGTH));
	GetDlgItem(IDC_ST_KEYTYPE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_KEYTYPE));
	GetDlgItem(IDC_ST_KEYVALUE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_KEYVALUE));
	GetDlgItem(IDC_ST_CARDSIZE)->SetWindowText(theApp.multiLang->GetTextItem(TDC_ST_CARDSIZE));
	GetDlgItem(IDC_RB_READTYPE0)->SetWindowText(theApp.multiLang->GetTextItem(TDS_READ_TYPE0));
	GetDlgItem(IDC_RB_READTYPE1)->SetWindowText(theApp.multiLang->GetTextItem(TDS_READ_TYPE1));
	GetDlgItem(IDC_BT_INSERT)->SetWindowText(theApp.multiLang->GetTextItem(TDM_ADD));
	GetDlgItem(IDC_BT_DELETE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_DELETE));
	GetDlgItem(IDC_BT_INITIALIZE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_INITIALIZATION));
}

BOOL CSetDataCardDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();

	RefreshControls();

	pDlg = (CSetCardLayoutDlg*)GetParent()->GetParent();
	((CSetCardLayoutDlg*)pDlg)->pTabDlg[0] = this;

//	((CComboBox*)GetDlgItem(IDC_CB_SERIAL_TYPE))->AddString(theApp.multiLang->GetTextItem(TDC_SERIAL_TYPE0));
//	((CComboBox*)GetDlgItem(IDC_CB_SERIAL_TYPE))->AddString(theApp.multiLang->GetTextItem(TDC_SERIAL_TYPE1));
//	((CComboBox*)GetDlgItem(IDC_CB_SERIAL_TYPE))->AddString(theApp.multiLang->GetTextItem(TDC_SERIAL_TYPE2));

	m_lclist.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT);
	m_lclist.InsertColumn(0, theApp.multiLang->GetTextItem(TDS_SECTOR), LVCFMT_LEFT, 60);
	m_lclist.InsertColumn(1, theApp.multiLang->GetTextItem(TDS_BLOCK), LVCFMT_CENTER, 55);
	m_lclist.InsertColumn(2, theApp.multiLang->GetTextItem(TDS_START), LVCFMT_CENTER, 55);
	m_lclist.InsertColumn(3, theApp.multiLang->GetTextItem(TDS_LENGTH), LVCFMT_CENTER, 55);
	m_lclist.InsertColumn(5, theApp.multiLang->GetTextItem(TDS_KEYTYPE), LVCFMT_CENTER, 70);
	m_lclist.InsertColumn(6, theApp.multiLang->GetTextItem(TDS_KEYVALUE), LVCFMT_CENTER, 120);	
	m_lclist.InsertColumn(7, _T("AID Code"), LVCFMT_CENTER, 70);	

	((CComboBox*)GetDlgItem(IDC_CB_BLOCK))->AddString("0");
	((CComboBox*)GetDlgItem(IDC_CB_BLOCK))->AddString("1");
	((CComboBox*)GetDlgItem(IDC_CB_BLOCK))->AddString("2");

	m_nKeyType = 0;
	m_nDataSize = 0;

	if(((CSetCardLayoutDlg*)pDlg)->d_cardtype == 0) // 일반카드
	{
		LoadCardLayout();
	}
	else // DB 자료 없음 ==> 기본값 셋팅
	{
		m_nReadType = 0; // 시리얼번호
		m_nSerialType = 0; // Default
		m_nBlock = 0;
	}
	UpdateData(FALSE);
	OnRbReadType();
	OnSelchangeCbSector();
	return TRUE;  // return TRUE unless you set the focus to a control
}

bool CSetDataCardDlg::LoadCardLayout()
{
	// Info 정보는 부모에서 받자(시리얼 정보도 부모에서 받음)
	m_nReadType = ((CSetCardLayoutDlg*)pDlg)->d_readtype;
	m_nSerialType = ((CSetCardLayoutDlg*)pDlg)->d_templatesize;

	// CardLayout 정보 DB에서 불러오기
	CString str;
	int nItem = 0;
	bool bResult = true;
	BYTE retVal = theApp.udb.dbFetchRead("iCardLayout", 7, "order by L_Index",
					"L_Sector", COL_LONG, &d_sector, sizeof d_sector, &l_sector,
					"L_Block", COL_LONG, &d_block, sizeof d_block, &l_block,
					"L_Start", COL_LONG, &d_start, sizeof d_start, &l_start,
					"L_Length", COL_LONG, &d_length, sizeof d_length, &l_length,
					"L_KeyType", COL_LONG, &d_keytype, sizeof d_keytype, &l_keytype,
					"C_KeyValue", COL_CHAR, d_keyvalue, sizeof d_keyvalue, &l_keyvalue,
					"C_AIDCode", COL_VCHAR, d_AIDCode, sizeof d_AIDCode, &l_AIDCode);

	while(retVal == RSP_OK)
	{
		retVal = theApp.udb.dbFetchGet();
		if(retVal == RSP_OK)
		{
			str.Format("%03d", d_sector);
			m_lclist.InsertItem(nItem, str);
			str.Format("%d", d_block);
			m_lclist.SetItemText(nItem, 1, str);
			str.Format("%d", d_start);
			m_lclist.SetItemText(nItem, 2, str);
			str.Format("%d", d_length);
			m_lclist.SetItemText(nItem, 3, str);
			if(d_keytype == 0x60) str = "A";
			else str = "B";
			m_lclist.SetItemText(nItem, 4, str);
			str.Format("%.2s %.2s %.2s %.2s %.2s %.2s", 
				&d_keyvalue[0], &d_keyvalue[2], &d_keyvalue[4], &d_keyvalue[6], &d_keyvalue[8], &d_keyvalue[10]);
			m_lclist.SetItemText(nItem, 5, str);
			str.Format("%.2s %.2s", &d_AIDCode[0], &d_AIDCode[2]);
			m_lclist.SetItemText(nItem, 6, str);

			m_nDataSize += d_length;
			nItem++;
		}
	}
	if(retVal == RSP_ERROR)
	{
		theApp.udb.ErrorMessage("[FR:iFpCardSector] Fail to get FpCardSector.!!!");
		bResult = false;
	}
	theApp.udb.dbFetchEnd();
	return bResult;
}


void CSetDataCardDlg::OnBtInsert() 
{
	UpdateData(TRUE);

	if(m_sSectorNumber	== "")
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_SECTOR));
		return;
	}

	if( m_sKeyValue1.GetLength() != 2 || 
		m_sKeyValue2.GetLength() != 2 || 
		m_sKeyValue3.GetLength() != 2 ||
		m_sKeyValue4.GetLength() != 2 ||
		m_sKeyValue5.GetLength() != 2 ||
		m_sKeyValue6.GetLength() != 2)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_KEYVALUE));
		return;
	}
	if(m_nStart >= 16)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_DATASTART));
		return;
	}
	if(m_nStart + m_nLength > 16)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_DATALENGTH));
		return;
	}
	if(m_nReadType == 2) // MAD
	{
		if( m_strAIDCode1.GetLength() != 2 || 
			m_strAIDCode2.GetLength() != 2)
		{
			AfxMessageBox(_T("Please input AID code value"));
			return;
		}
	}

	// 맨뒤에 추가하자
	int nCount = m_lclist.GetItemCount();
	CString str;
	m_cbSector.GetWindowText(str);
	str.Format("%03d", atoi(str));
	m_lclist.InsertItem(nCount, str);
	str.Format("%d", m_nBlock);
	m_lclist.SetItemText(nCount, 1, str);
	str.Format("%d", m_nStart);
	m_lclist.SetItemText(nCount, 2, str);
	str.Format("%d", m_nLength);
	m_lclist.SetItemText(nCount, 3, str);
	if(m_nKeyType == 0) str = "A";
	else str = "B";
	m_lclist.SetItemText(nCount, 4, str);
	str.Format("%s %s %s %s %s %s", m_sKeyValue1, m_sKeyValue2, m_sKeyValue3, m_sKeyValue4, m_sKeyValue5, m_sKeyValue6);
	m_lclist.SetItemText(nCount, 5, str);

	if(m_nReadType == 2) // MAD
	{
		str.Format("%s %s", m_strAIDCode1, m_strAIDCode2);
		m_lclist.SetItemText(nCount, 6, str);
	}
	m_nDataSize += m_nLength;

	UpdateData(FALSE);
}

void CSetDataCardDlg::OnBtDelete() 
{
	UpdateData(TRUE);

	// 선택된 리스트 삭제
	int nItem = m_lclist.GetNextItem(-1, LVNI_SELECTED);
	if(nItem < 0) // No Select
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_NONE_SELECTRECORD));
	}
	else
	{
		m_nDataSize -= atol(m_lclist.GetItemText(nItem, 3));
		m_lclist.DeleteItem(nItem);
	}
	UpdateData(FALSE);
}

void CSetDataCardDlg::OnRbReadType() 
{
	UpdateData(TRUE);
	if(m_nReadType == 0) // 시리얼
	{
		GetDlgItem(IDC_FR_SERIAL_TYPE)->EnableWindow(TRUE);
		GetDlgItem(IDC_RB_SERIAL_TYPE0)->EnableWindow(TRUE);
		GetDlgItem(IDC_RB_SERIAL_TYPE1)->EnableWindow(TRUE);
		GetDlgItem(IDC_RB_SERIAL_TYPE2)->EnableWindow(TRUE);
		GetDlgItem(IDC_RB_SERIAL_TYPE3)->EnableWindow(TRUE);

		GetDlgItem(IDC_FR_SECTOR_INFO)->EnableWindow(FALSE);
		GetDlgItem(IDC_ST_SECTOR)->EnableWindow(FALSE);
		GetDlgItem(IDC_ST_CARDSIZE)->EnableWindow(FALSE);
		GetDlgItem(IDC_ST_DATASTART)->EnableWindow(FALSE);
		GetDlgItem(IDC_ST_BLOCK)->EnableWindow(FALSE);
		GetDlgItem(IDC_ST_DATALENGTH)->EnableWindow(FALSE);
		GetDlgItem(IDC_ST_KEYTYPE)->EnableWindow(FALSE);
		GetDlgItem(IDC_ST_KEYVALUE)->EnableWindow(FALSE);
		GetDlgItem(IDC_ST_APP_CODE)->EnableWindow(FALSE);
		GetDlgItem(IDC_ED_DATASIZE)->EnableWindow(FALSE);
		GetDlgItem(IDC_LC_LIST)->EnableWindow(FALSE);

		GetDlgItem(IDC_CB_SECTOR)->EnableWindow(FALSE);
		GetDlgItem(IDC_CB_BLOCK)->EnableWindow(FALSE);
		GetDlgItem(IDC_ED_START)->EnableWindow(FALSE);
		GetDlgItem(IDC_ED_LENGTH)->EnableWindow(FALSE);
		GetDlgItem(IDC_RB_KEYTYPE0)->EnableWindow(FALSE);
		GetDlgItem(IDC_RB_KEYTYPE1)->EnableWindow(FALSE);
		GetDlgItem(IDC_ED_KEYVALUE1)->EnableWindow(FALSE);
		GetDlgItem(IDC_ED_KEYVALUE2)->EnableWindow(FALSE);
		GetDlgItem(IDC_ED_KEYVALUE3)->EnableWindow(FALSE);
		GetDlgItem(IDC_ED_KEYVALUE4)->EnableWindow(FALSE);
		GetDlgItem(IDC_ED_KEYVALUE5)->EnableWindow(FALSE);
		GetDlgItem(IDC_ED_KEYVALUE6)->EnableWindow(FALSE);

		GetDlgItem(IDC_BT_INITIALIZE)->EnableWindow(FALSE);
		GetDlgItem(IDC_BT_INSERT)->EnableWindow(FALSE);
		GetDlgItem(IDC_BT_DELETE)->EnableWindow(FALSE);
		GetDlgItem(IDC_ST_APP_CODE)->ShowWindow(SW_HIDE);
		GetDlgItem(IDC_ED_AID_CODE1)->ShowWindow(SW_HIDE);
		GetDlgItem(IDC_ED_AID_CODE2)->ShowWindow(SW_HIDE);
	}
	else if(m_nReadType == 1) // 데이타 사용
	{
		GetDlgItem(IDC_FR_SERIAL_TYPE)->EnableWindow(FALSE);
		GetDlgItem(IDC_RB_SERIAL_TYPE0)->EnableWindow(FALSE);
		GetDlgItem(IDC_RB_SERIAL_TYPE1)->EnableWindow(FALSE);
		GetDlgItem(IDC_RB_SERIAL_TYPE2)->EnableWindow(FALSE);
		GetDlgItem(IDC_RB_SERIAL_TYPE3)->EnableWindow(FALSE);

		InitializeSectorNumber();
		GetDlgItem(IDC_FR_SECTOR_INFO)->EnableWindow(TRUE);
		GetDlgItem(IDC_ST_SECTOR)->EnableWindow(TRUE);
		GetDlgItem(IDC_ST_CARDSIZE)->EnableWindow(TRUE);
		GetDlgItem(IDC_ST_DATASTART)->EnableWindow(TRUE);
		GetDlgItem(IDC_ST_BLOCK)->EnableWindow(TRUE);
		GetDlgItem(IDC_ST_DATALENGTH)->EnableWindow(TRUE);
		GetDlgItem(IDC_ST_KEYTYPE)->EnableWindow(TRUE);
		GetDlgItem(IDC_ST_KEYVALUE)->EnableWindow(TRUE);
		GetDlgItem(IDC_ST_APP_CODE)->EnableWindow(TRUE);
		GetDlgItem(IDC_ED_DATASIZE)->EnableWindow(TRUE);
		GetDlgItem(IDC_LC_LIST)->EnableWindow(TRUE);

		GetDlgItem(IDC_CB_SECTOR)->EnableWindow(TRUE);
		GetDlgItem(IDC_CB_BLOCK)->EnableWindow(TRUE);
		GetDlgItem(IDC_ED_START)->EnableWindow(TRUE);
		GetDlgItem(IDC_ED_LENGTH)->EnableWindow(TRUE);
		GetDlgItem(IDC_RB_KEYTYPE0)->EnableWindow(TRUE);
		GetDlgItem(IDC_RB_KEYTYPE1)->EnableWindow(TRUE);
		GetDlgItem(IDC_ED_KEYVALUE1)->EnableWindow(TRUE);
		GetDlgItem(IDC_ED_KEYVALUE2)->EnableWindow(TRUE);
		GetDlgItem(IDC_ED_KEYVALUE3)->EnableWindow(TRUE);
		GetDlgItem(IDC_ED_KEYVALUE4)->EnableWindow(TRUE);
		GetDlgItem(IDC_ED_KEYVALUE5)->EnableWindow(TRUE);
		GetDlgItem(IDC_ED_KEYVALUE6)->EnableWindow(TRUE);

		GetDlgItem(IDC_BT_INITIALIZE)->EnableWindow(TRUE);
		GetDlgItem(IDC_BT_INSERT)->EnableWindow(TRUE);
		GetDlgItem(IDC_BT_DELETE)->EnableWindow(TRUE);
		GetDlgItem(IDC_ST_APP_CODE)->ShowWindow(SW_HIDE);
		GetDlgItem(IDC_ED_AID_CODE1)->ShowWindow(SW_HIDE);
		GetDlgItem(IDC_ED_AID_CODE2)->ShowWindow(SW_HIDE);
	}
	else if(m_nReadType == 2) // MAD
	{
		GetDlgItem(IDC_FR_SERIAL_TYPE)->EnableWindow(FALSE);
		GetDlgItem(IDC_RB_SERIAL_TYPE0)->EnableWindow(FALSE);
		GetDlgItem(IDC_RB_SERIAL_TYPE1)->EnableWindow(FALSE);
		GetDlgItem(IDC_RB_SERIAL_TYPE2)->EnableWindow(FALSE);
		GetDlgItem(IDC_RB_SERIAL_TYPE3)->EnableWindow(FALSE);

		InitializeSectorNumber();

		GetDlgItem(IDC_CB_SECTOR)->EnableWindow(TRUE);
		GetDlgItem(IDC_CB_BLOCK)->EnableWindow(TRUE);
		GetDlgItem(IDC_ED_START)->EnableWindow(TRUE);
		GetDlgItem(IDC_ED_LENGTH)->EnableWindow(TRUE);
		GetDlgItem(IDC_RB_KEYTYPE0)->EnableWindow(TRUE);
		GetDlgItem(IDC_RB_KEYTYPE1)->EnableWindow(TRUE);
		GetDlgItem(IDC_ED_KEYVALUE1)->EnableWindow(TRUE);
		GetDlgItem(IDC_ED_KEYVALUE2)->EnableWindow(TRUE);
		GetDlgItem(IDC_ED_KEYVALUE3)->EnableWindow(TRUE);
		GetDlgItem(IDC_ED_KEYVALUE4)->EnableWindow(TRUE);
		GetDlgItem(IDC_ED_KEYVALUE5)->EnableWindow(TRUE);
		GetDlgItem(IDC_ED_KEYVALUE6)->EnableWindow(TRUE);

		GetDlgItem(IDC_BT_INSERT)->EnableWindow(TRUE);
		GetDlgItem(IDC_BT_DELETE)->EnableWindow(TRUE);
		GetDlgItem(IDC_ST_APP_CODE)->ShowWindow(SW_NORMAL);
		GetDlgItem(IDC_ED_AID_CODE1)->ShowWindow(SW_NORMAL);
		GetDlgItem(IDC_ED_AID_CODE2)->ShowWindow(SW_NORMAL);

		// AID  값은 0 번섹터 에서만 의미있음
		CString str;
		m_cbSector.GetWindowText(str);
		if(atoi(str) == 0 && str.GetLength() > 0)
		{
			GetDlgItem(IDC_ST_APP_CODE)->ShowWindow(SW_NORMAL);
			GetDlgItem(IDC_ED_AID_CODE1)->ShowWindow(SW_NORMAL);
			GetDlgItem(IDC_ED_AID_CODE2)->ShowWindow(SW_NORMAL);
		}
		else
		{
			m_strAIDCode1 = "ff";
			m_strAIDCode2 = "ff";
			GetDlgItem(IDC_ST_APP_CODE)->ShowWindow(SW_HIDE);
			GetDlgItem(IDC_ED_AID_CODE1)->ShowWindow(SW_HIDE);
			GetDlgItem(IDC_ED_AID_CODE2)->ShowWindow(SW_HIDE);
		}

	}
	UpdateData(FALSE);
}

void CSetDataCardDlg::OnItemchangedLcList(NMHDR* pNMHDR, LRESULT* pResult) 
{
	NM_LISTVIEW* pNMListView = (NM_LISTVIEW*)pNMHDR;
	if(pNMListView->uNewState == 3)
	{
		CString	str;

		int	nItem = pNMListView->iItem;
		m_sSectorNumber = m_lclist.GetItemText(nItem, 0);
		m_nBlock = atol(m_lclist.GetItemText(nItem, 1));
		m_nStart = atol(m_lclist.GetItemText(nItem, 2));
		m_nLength = atol(m_lclist.GetItemText(nItem, 3));
		str = m_lclist.GetItemText(nItem, 4);
		if(str == "A") m_nKeyType = 0;
		else m_nKeyType = 1;
		str = m_lclist.GetItemText(nItem, 5);
		m_sKeyValue1 = str.Mid(0, 2);
		m_sKeyValue2 = str.Mid(3, 2);
		m_sKeyValue3 = str.Mid(6, 2);
		m_sKeyValue4 = str.Mid(9, 2);
		m_sKeyValue5 = str.Mid(12, 2);
		m_sKeyValue6 = str.Mid(15, 2);
		
		UpdateData(FALSE);
		OnSelchangeCbSector();
	}
	*pResult = 0;
}

HBRUSH CSetDataCardDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}


void CSetDataCardDlg::InitializeSectorNumber()
{
	UpdateData(TRUE);
	m_cbSector.ResetContent();

	// 0번섹터부터 사용가능 ==> by kks
	for(int i = 0; i < ((CSetCardLayoutDlg*)pDlg)->m_nTotalSector; i ++)
	{
		CString str;
		str.Format("%03d", i);
		m_cbSector.AddString(str);
	}
	UpdateData(FALSE);
}

void CSetDataCardDlg::OnSelchangeCbSector() 
{
	// TODO: Add your control notification handler code here
	UpdateData(TRUE);

	if(m_nReadType == 2) // MAD
	{
		CString str;
		m_cbSector.GetWindowText(str);
		if(atoi(str) == 0 && str.GetLength() > 0)
		{
//			m_nBlock = 0;
//			m_nStart = 0;
//			m_nLength = 0;

			GetDlgItem(IDC_ST_APP_CODE)->ShowWindow(SW_NORMAL);
			GetDlgItem(IDC_ED_AID_CODE1)->ShowWindow(SW_NORMAL);
			GetDlgItem(IDC_ED_AID_CODE2)->ShowWindow(SW_NORMAL);
			
			/*
			GetDlgItem(IDC_ST_BLOCK)->EnableWindow(FALSE);
			GetDlgItem(IDC_CB_BLOCK)->EnableWindow(FALSE);
			GetDlgItem(IDC_ST_DATASTART)->EnableWindow(FALSE);
			GetDlgItem(IDC_ED_START)->EnableWindow(FALSE);
			GetDlgItem(IDC_ST_DATALENGTH)->EnableWindow(FALSE);
			GetDlgItem(IDC_ED_LENGTH)->EnableWindow(FALSE);
			*/
		}
		else
		{
			m_strAIDCode1 = "ff";
			m_strAIDCode2 = "ff";
			GetDlgItem(IDC_ST_APP_CODE)->ShowWindow(SW_HIDE);
			GetDlgItem(IDC_ED_AID_CODE1)->ShowWindow(SW_HIDE);
			GetDlgItem(IDC_ED_AID_CODE2)->ShowWindow(SW_HIDE);

			/*
			GetDlgItem(IDC_ST_BLOCK)->EnableWindow(TRUE);
			GetDlgItem(IDC_CB_BLOCK)->EnableWindow(TRUE);
			GetDlgItem(IDC_ST_DATASTART)->EnableWindow(TRUE);
			GetDlgItem(IDC_ED_START)->EnableWindow(TRUE);
			GetDlgItem(IDC_ST_DATALENGTH)->EnableWindow(TRUE);
			GetDlgItem(IDC_ED_LENGTH)->EnableWindow(TRUE);
			*/
		}
	}

	UpdateData(FALSE);
}

void CSetDataCardDlg::OnBtInitialize() 
{
	// TODO: Add your control notification handler code here
	UpdateData(TRUE);

	m_nDataSize = 0;
	m_lclist.DeleteAllItems();

	UpdateData(FALSE);	
}

