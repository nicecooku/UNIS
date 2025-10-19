// SetFpCardDlg.cpp : implementation file
//

#include "stdafx.h"
#include APP_HEADER_FILE
#include "SetFpCardDlg.h"
#include "SetCardLayoutDlg.h"
#include "../Common/UCMultiLang/UCMultiLang.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif


/////////////////////////////////////////////////////////////////////////////
// CSetFpCardDlg dialog

CSetFpCardDlg::CSetFpCardDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CSetFpCardDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CSetFpCardDlg)
	m_sTemplateSize = _T("");
	m_sTemplateCount = _T("");
	m_nNeedSector = 0;
	m_sKeyValue1 = _T("");
	m_sKeyValue2 = _T("");
	m_sKeyValue3 = _T("");
	m_sKeyValue4 = _T("");
	m_sKeyValue5 = _T("");
	m_sKeyValue6 = _T("");
	m_nKeyType = -1;
	m_nSetSector = 0;
	m_nSectorNumber = -1;
	//}}AFX_DATA_INIT
}

void CSetFpCardDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CSetFpCardDlg)
	DDX_Control(pDX, IDC_CB_SECTOR, m_cbSector);
	DDX_Control(pDX, IDC_BT_INSERT, m_btnInsert);
	DDX_Control(pDX, IDC_BT_DELETE, m_btnDelete);
	DDX_Control(pDX, IDC_LC_LIST, m_lclist);
	DDX_CBString(pDX, IDC_CB_TEMPLATESIZE, m_sTemplateSize);
	DDX_CBString(pDX, IDC_CB_TEMPLATECOUNT, m_sTemplateCount);
	DDX_Text(pDX, IDC_ED_NEEDSECTOR, m_nNeedSector);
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
	DDX_Radio(pDX, IDC_RB_KEYTYPE0, m_nKeyType);
	DDX_Text(pDX, IDC_ED_SETSECTOR, m_nSetSector);
	DDX_CBIndex(pDX, IDC_CB_SECTOR, m_nSectorNumber);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CSetFpCardDlg, CDialog)
	//{{AFX_MSG_MAP(CSetFpCardDlg)
	ON_CBN_SELCHANGE(IDC_CB_TEMPLATECOUNT, OnSelchangeCbTemplateCount)
	ON_CBN_SELCHANGE(IDC_CB_TEMPLATESIZE, OnSelchangeCbTemplateSize)
	ON_BN_CLICKED(IDC_BT_INSERT, OnBtInsert)
	ON_BN_CLICKED(IDC_BT_DELETE, OnBtDelete)
	ON_NOTIFY(LVN_ITEMCHANGED, IDC_LC_LIST, OnItemchangedLcList)
	ON_WM_CTLCOLOR()
	ON_BN_CLICKED(IDC_BT_INITIALIZE, OnBtInitialize)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CSetFpCardDlg message handlers
void CSetFpCardDlg::RefreshControls() 
{
	m_btnInsert.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btnDelete.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);

	GetDlgItem(IDC_FR_FPINFO)->SetWindowText(theApp.multiLang->GetTextItem(TDS_FP_INFO));
	GetDlgItem(IDC_ST_TEMPLATESIZE)->SetWindowText(theApp.multiLang->GetTextItem(TDC_ST_TEMPLATESIZE));
	GetDlgItem(IDC_ST_TEMPLATECOUNT)->SetWindowText(theApp.multiLang->GetTextItem(TDC_ST_TEMPLATECOUNT));
	GetDlgItem(IDC_ST_MINSECTOR)->SetWindowText(theApp.multiLang->GetTextItem(TDC_ST_MINSECTOR));
	GetDlgItem(IDC_FR_SECTOR_INFO)->SetWindowText(theApp.multiLang->GetTextItem(TDC_FR_SECTORINFO));
	GetDlgItem(IDC_ST_SECTORNUM)->SetWindowText(theApp.multiLang->GetTextItem(TDC_ST_SECTORNUM));
	GetDlgItem(IDC_ST_SECTORCOUNT)->SetWindowText(theApp.multiLang->GetTextItem(TDC_ST_SECTORCOUNT));
	GetDlgItem(IDC_ST_KEYTYPE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_KEYTYPE));
	GetDlgItem(IDC_ST_KEYVALUE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_KEYVALUE));
	GetDlgItem(IDC_BT_INSERT)->SetWindowText(theApp.multiLang->GetTextItem(TDM_ADD));
	GetDlgItem(IDC_BT_DELETE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_DELETE));
	GetDlgItem(IDC_BT_INITIALIZE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_INITIALIZATION));
}

BOOL CSetFpCardDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();

	RefreshControls();

	pDlg = (CSetCardLayoutDlg*)GetParent()->GetParent();
	((CSetCardLayoutDlg*)pDlg)->pTabDlg[1] = this;
	
	// TODO: Add extra initialization here
	m_lclist.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT);
	m_lclist.InsertColumn(0, theApp.multiLang->GetTextItem(TDS_SECTOR), LVCFMT_LEFT, 60);
	m_lclist.InsertColumn(1, theApp.multiLang->GetTextItem(TDS_KEYTYPE), LVCFMT_CENTER, 80);
	m_lclist.InsertColumn(2, theApp.multiLang->GetTextItem(TDS_KEYVALUE), LVCFMT_CENTER, 180);	

	((CComboBox*)GetDlgItem(IDC_CB_TEMPLATESIZE))->AddString("256");
	((CComboBox*)GetDlgItem(IDC_CB_TEMPLATESIZE))->AddString("320");
	((CComboBox*)GetDlgItem(IDC_CB_TEMPLATESIZE))->AddString("400");
	((CComboBox*)GetDlgItem(IDC_CB_TEMPLATESIZE))->AddString("800");
	((CComboBox*)GetDlgItem(IDC_CB_TEMPLATECOUNT))->AddString("1");
	((CComboBox*)GetDlgItem(IDC_CB_TEMPLATECOUNT))->AddString("2");
	((CComboBox*)GetDlgItem(IDC_CB_TEMPLATECOUNT))->AddString("3");
	((CComboBox*)GetDlgItem(IDC_CB_TEMPLATECOUNT))->AddString("4");
	((CComboBox*)GetDlgItem(IDC_CB_TEMPLATECOUNT))->AddString("5");

	m_nSetSector = 0;
	m_nKeyType = 0;
	if(((CSetCardLayoutDlg*)pDlg)->d_cardtype == 1)
	{
		LoadCardLayout();
	}
	else
	{
		// 초기화
		m_sTemplateSize = "256";
		m_sTemplateCount = "1";
	}
	
	UpdateData(FALSE);
	CalculateMinimumSector();
	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

bool CSetFpCardDlg::LoadCardLayout()
{
	// Info 정보는 부모에서 받자
	m_sTemplateSize.Format("%d", ((CSetCardLayoutDlg*)pDlg)->d_templatesize);
	m_sTemplateCount.Format("%d", ((CSetCardLayoutDlg*)pDlg)->d_templatecount);

	// CardLayout 정보 DB에서 불러오기
	CString str;
	bool bResult = true;
	BYTE retVal = theApp.udb.dbFetchRead("iCardLayout", 3, "",
					"L_Sector", COL_LONG, &d_sector, sizeof d_sector, &l_sector,
					"L_KeyType", COL_LONG, &d_keytype, sizeof d_keytype, &l_keytype,
					"C_KeyValue", COL_CHAR, d_keyvalue, sizeof d_keyvalue, &l_keyvalue);
	while(retVal == RSP_OK)
	{
		retVal = theApp.udb.dbFetchGet();
		if(retVal == RSP_OK)
		{
			str.Format("%03d", d_sector);
			m_lclist.InsertItem(0, str);
			if(d_keytype == 0x60) str = "A";
			else str = "B";
			m_lclist.SetItemText(0, 1, str);
			str.Format("%.2s %.2s %.2s %.2s %.2s %.2s", 
				&d_keyvalue[0], &d_keyvalue[2], &d_keyvalue[4], &d_keyvalue[6], &d_keyvalue[8], &d_keyvalue[10]);
			m_lclist.SetItemText(0, 2, str);
			m_nSetSector++;
		}
	}
	if(retVal == RSP_ERROR)
	{
		theApp.udb.ErrorMessage("[FR:iFpCardSector] Fail to get FpCardSector.!!!");
		bResult = false;
	}
	theApp.udb.dbFetchEnd();
	m_lclist.SortTextItems(0, TRUE);

	return bResult;
}

void CSetFpCardDlg::OnBtInsert() 
{
	UpdateData(TRUE);

	//if(m_cbSector.GetCurSel() >= ((CSetCardLayoutDlg*)pDlg)->m_nTotalSector)
	if(m_nSectorNumber	== -1)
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
	
	CString str;
	str.Format("%03d", m_nSectorNumber+1);
	// 기존 등록 리스트 찾기
	LVFINDINFO	lvfi;
	lvfi.flags = LVFI_STRING;
	lvfi.psz = str.GetBuffer(0);
	int nItem = m_lclist.FindItem(&lvfi);
	if(nItem < 0) // None
	{
		m_lclist.InsertItem(0, str);
		if(m_nKeyType == 0) str = "A";
		else str = "B";
		m_lclist.SetItemText(0, 1, str);
		str.Format("%s %s %s %s %s %s", m_sKeyValue1, m_sKeyValue2, m_sKeyValue3, m_sKeyValue4, m_sKeyValue5, m_sKeyValue6);
		m_lclist.SetItemText(0, 2, str);
		m_lclist.SortTextItems(0, TRUE);
		m_nSetSector++;
	}
	else // 이미 등록되어 있음
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_EXIST_SECTOR));
	}
	UpdateData(FALSE);
}

void CSetFpCardDlg::OnBtDelete()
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
		m_lclist.DeleteItem(nItem);
		m_nSetSector--;
	}
	UpdateData(FALSE);
}

void CSetFpCardDlg::CalculateMinimumSector()
{
	UpdateData(TRUE);
	int templateCount, templateSize;
	templateSize = atol(m_sTemplateSize);
	templateCount = atol(m_sTemplateCount);

	int bufferSize = sizeof FpCard_Header + (templateCount * templateSize); // Header 24
	m_nNeedSector = (bufferSize / 48); // 1Sector = 3Block = 48 byte
	//if(m_nNeedSector < bufferSize * 48) m_nNeedSector += 1; // Ceiling
	if(bufferSize%48 > 0) m_nNeedSector += 1; // Ceiling

	UpdateData(FALSE);
}

void CSetFpCardDlg::OnSelchangeCbTemplateCount() 
{
	CalculateMinimumSector();
}

void CSetFpCardDlg::OnSelchangeCbTemplateSize() 
{
	CalculateMinimumSector();
}

void CSetFpCardDlg::OnItemchangedLcList(NMHDR* pNMHDR, LRESULT* pResult) 
{
	NM_LISTVIEW* pNMListView = (NM_LISTVIEW*)pNMHDR;
	if(pNMListView->uNewState == 3)
	{
		CString	str;

		int	nItem = pNMListView->iItem;
		m_nSectorNumber = atoi(m_lclist.GetItemText(nItem, 0))-1;
		str = m_lclist.GetItemText(nItem, 1);
		if(str == "A") m_nKeyType = 0;
		else m_nKeyType = 1;
		str = m_lclist.GetItemText(nItem, 2);
		m_sKeyValue1 = str.Mid(0, 2);
		m_sKeyValue2 = str.Mid(3, 2);
		m_sKeyValue3 = str.Mid(6, 2);
		m_sKeyValue4 = str.Mid(9, 2);
		m_sKeyValue5 = str.Mid(12, 2);
		m_sKeyValue6 = str.Mid(15, 2);
		
		UpdateData(FALSE);
	}
	*pResult = 0;
}

HBRUSH CSetFpCardDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

void CSetFpCardDlg::InitializeSectorNumber()
{
	UpdateData(TRUE);
	m_cbSector.ResetContent();
	for(int i = 0; i < ((CSetCardLayoutDlg*)pDlg)->m_nTotalSector-1; i ++)
	{
		CString str;
		str.Format("%03d", i+1);
		m_cbSector.AddString(str);
	}
	UpdateData(FALSE);
}

void CSetFpCardDlg::OnBtInitialize() 
{
	// TODO: Add your control notification handler code here
	UpdateData(TRUE);
	
	// 선택된 리스트 삭제
	m_lclist.DeleteAllItems();
	m_nSetSector = 0;

	UpdateData(FALSE);	
}
