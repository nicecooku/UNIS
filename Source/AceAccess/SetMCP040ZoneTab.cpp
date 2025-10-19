// SetMCP040ZoneTab.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "SetMCP040ZoneTab.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CSetMCP040ZoneTab dialog


CSetMCP040ZoneTab::CSetMCP040ZoneTab(CWnd* pParent /*=NULL*/)
	: CDialog(CSetMCP040ZoneTab::IDD, pParent)
{
	//{{AFX_DATA_INIT(CSetMCP040ZoneTab)
	m_znNum = 0;
	m_znName = _T("");
	m_znType = -1;
	m_znResp = FALSE;
	m_znDble = FALSE;
	m_bPartition1 = FALSE;
	m_bPartition2 = FALSE;
	m_bPartition3 = FALSE;
	m_bPartition4 = FALSE;
	//}}AFX_DATA_INIT
	m_zoneIndex=0;
	memset(m_zone,0,sizeof(__zoneconfig__)*8);
}


void CSetMCP040ZoneTab::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CSetMCP040ZoneTab)
	DDX_Text(pDX, IDC_ED_ZONE_NUMBER, m_znNum);
	DDX_Text(pDX, IDC_ED_ZONE_NAME, m_znName);
	DDV_MaxChars(pDX, m_znName, 10);
	DDX_CBIndex(pDX, IDC_CB_ZONE_TYPE, m_znType);
	DDX_Check(pDX, IDC_CH_ZONE_RESP, m_znResp);
	DDX_Check(pDX, IDC_CH_ZONE_DOUBLE, m_znDble);
	DDX_Check(pDX, IDC_ZONE_PARTITION1, m_bPartition1);
	DDX_Check(pDX, IDC_ZONE_PARTITION2, m_bPartition2);
	DDX_Check(pDX, IDC_ZONE_PARTITION3, m_bPartition3);
	DDX_Check(pDX, IDC_ZONE_PARTITION4, m_bPartition4);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CSetMCP040ZoneTab, CDialog)
	//{{AFX_MSG_MAP(CSetMCP040ZoneTab)
	ON_WM_CTLCOLOR()
	ON_BN_CLICKED(IDC_BT_ZNAPPLY, OnBtZNApply)
	ON_CBN_SELCHANGE(IDC_CB_ZONE_INDEX, OnSelchangeCbZoneIndex)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CSetMCP040ZoneTab message handlers

BOOL CSetMCP040ZoneTab::OnInitDialog() 
{
	CDialog::OnInitDialog();
	RefreshControls();

	int i;
	CString strTemp;
	for (i=0; i<MAX_ACU_ZONE ; i++)
	{
		strTemp.Format("%d",i+1);
		((CComboBox*)GetDlgItem(IDC_CB_ZONE_INDEX))->AddString(strTemp);		
	}
	((CComboBox*)GetDlgItem(IDC_CB_ZONE_INDEX))->SetCurSel(0);

	((CComboBox*)GetDlgItem(IDC_CB_ZONE_TYPE))->AddString("UNUSED");
	((CComboBox*)GetDlgItem(IDC_CB_ZONE_TYPE))->AddString("EXIT1");
	((CComboBox*)GetDlgItem(IDC_CB_ZONE_TYPE))->AddString("EXIT2");
	((CComboBox*)GetDlgItem(IDC_CB_ZONE_TYPE))->AddString("INSTANT");
	((CComboBox*)GetDlgItem(IDC_CB_ZONE_TYPE))->AddString("INTERIOR");
	((CComboBox*)GetDlgItem(IDC_CB_ZONE_TYPE))->AddString("EMERGENCY24");
	((CComboBox*)GetDlgItem(IDC_CB_ZONE_TYPE))->AddString("SILENTPANIC");
	((CComboBox*)GetDlgItem(IDC_CB_ZONE_TYPE))->AddString("WATER");
	((CComboBox*)GetDlgItem(IDC_CB_ZONE_TYPE))->AddString("GAS");
	((CComboBox*)GetDlgItem(IDC_CB_ZONE_TYPE))->AddString("FIRE");
// 	((CComboBox*)GetDlgItem(IDC_CB_ZONE_TYPE))->AddString("ENTRYEXIT");
// 	((CComboBox*)GetDlgItem(IDC_CB_ZONE_TYPE))->AddString("EASALARM");
// 	((CComboBox*)GetDlgItem(IDC_CB_ZONE_TYPE))->AddString("EASACLOSS");
// 	((CComboBox*)GetDlgItem(IDC_CB_ZONE_TYPE))->AddString("EASFIRE");
//	((CComboBox*)GetDlgItem(IDC_CB_ZONE_TYPE))->AddString("ATM");
	((CComboBox*)GetDlgItem(IDC_CB_ZONE_TYPE))->AddString("ARMDIS");
//	((CComboBox*)GetDlgItem(IDC_CB_ZONE_TYPE))->AddString("ENDNOTYPE");
	((CComboBox*)GetDlgItem(IDC_CB_ZONE_TYPE))->SetCurSel(0);

// 	((CComboBox*)GetDlgItem(IDC_CB_ZONE_RESP))->AddString("fast");
// 	((CComboBox*)GetDlgItem(IDC_CB_ZONE_RESP))->AddString("slow");
//	m_cbZoneResp.SetCurSel(0);
// 	((CComboBox*)GetDlgItem(IDC_CB_ZONE_DBLE))->AddString("enable");
// 	((CComboBox*)GetDlgItem(IDC_CB_ZONE_DBLE))->AddString("disable");
//	m_cbZoneDble.SetCurSel(0);
	for (i=0; i < MAX_ACU_PARTITION ; i++)
	{
		strTemp.Format("%d",i);
		//((CComboBox*)GetDlgItem(IDC_CB_ZONE_PARTITION))->AddString(strTemp);		
	}
	//((CComboBox*)GetDlgItem(IDC_CB_ZONE_PARTITION))->SetCurSel(0);

	((CEdit*)GetDlgItem(IDC_ED_ZONE_NAME))->SetLimitText(10);

	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CSetMCP040ZoneTab::RefreshControls()
{	
	GetDlgItem(IDC_BT_ZNAPPLY)->SetWindowText(theApp.multiLang->GetTextItem(TDM_SAVE));
	//GetDlgItem(IDC_FR_ZONE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_ZONE));
	
	GetDlgItem(IDC_ST_ZONE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_ZONE));
	GetDlgItem(IDC_ST_ZONE_NUM)->SetWindowText(theApp.multiLang->GetTextItem(TDS_NUMBER));
	GetDlgItem(IDC_ST_ZONE_NAME)->SetWindowText(theApp.multiLang->GetTextItem(TDS_NAME));
	GetDlgItem(IDC_ST_ZONE_TYPE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_TYPE));
	GetDlgItem(IDC_CH_ZONE_RESP)->SetWindowText(theApp.multiLang->GetTextItem(TDS_RESPONSE));
	GetDlgItem(IDC_CH_ZONE_DOUBLE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_DOUBLE));
	GetDlgItem(IDC_ST_ZONE_PARTITION)->SetWindowText(theApp.multiLang->GetTextItem(TDS_PARTITION));
}

HBRUSH CSetMCP040ZoneTab::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

void CSetMCP040ZoneTab::OnSelchangeCbZoneIndex() 
{
	m_zoneIndex = ((CComboBox*)GetDlgItem(IDC_CB_ZONE_INDEX))->GetCurSel();		
// 	m_znEnable=m_appConfig.zone[m_zoneIndex].;
	m_znNum=m_zone[m_zoneIndex].num;
	m_znName=m_zone[m_zoneIndex].name;
	m_znType=m_zone[m_zoneIndex].type;
	m_znResp=m_zone[m_zoneIndex].resp;
	m_znDble=m_zone[m_zoneIndex].dble;
	
	byte nPartition; nPartition=m_zone[m_zoneIndex].partition;
	m_bPartition1=FALSE;
	m_bPartition2=FALSE;
	m_bPartition3=FALSE;
	m_bPartition4=FALSE;
	if(nPartition>8 || nPartition==8)
	{
		nPartition-=8;
		m_bPartition4=TRUE;
	}
	if(nPartition>4 || nPartition==4)
	{
		nPartition-=4;
		m_bPartition3=TRUE;
	}
	if(nPartition>2 || nPartition==2)
	{
		nPartition-=2;
		m_bPartition2=TRUE;
	}
	if(nPartition>0)
	{
		//nPartition-=2;
		m_bPartition1=TRUE;
	}
//	m_znPartition=m_appConfig.zone[m_zoneIndex].partition > 0 ? - 1: 0;

	UpdateData(FALSE);	

}

void CSetMCP040ZoneTab::OnBtZNApply() 
{
	UpdateData(TRUE);
	//m_appConfig.zone[m_zoneIndex].dble = m_znEnable;
	m_zone[m_zoneIndex].num = m_znNum;
	//m_appConfig.zone[m_zoneIndex].name = m_znName;
	memcpy(m_zone[m_zoneIndex].name,m_znName.operator LPCSTR(), 16);

	m_zone[m_zoneIndex].type = (Zone_TypeDef)m_znType;
	m_zone[m_zoneIndex].resp = m_znResp;
	m_zone[m_zoneIndex].dble = m_znDble;
	byte nPartition;
	nPartition=0;
	if(m_bPartition1)
	{
		nPartition=1;
	}
	if(m_bPartition2)
	{
		nPartition+=2;
	}
	if(m_bPartition3)
	{
		nPartition+=4;
	}
	if(m_bPartition4)
	{
		nPartition+=8;
	}
	m_zone[m_zoneIndex].partition = nPartition;
}

void CSetMCP040ZoneTab::ChangeControlStatus(BOOL status)
{
	HWND hChild = NULL;

	hChild = ::GetWindow(this->m_hWnd, GW_CHILD);
	while(hChild)
	{
		::EnableWindow(hChild, status);
		hChild = ::GetNextWindow(hChild, GW_HWNDNEXT);
	}
	
	// »èÁ¦ÇÔ
}

void CSetMCP040ZoneTab::UpdateTab()
{
	OnSelchangeCbZoneIndex();
	//UpdateData(FALSE);
}

BOOL CSetMCP040ZoneTab::PreTranslateMessage(MSG* pMsg) 
{
	// TODO: Add your specialized code here and/or call the base class
	if(pMsg->message == WM_KEYDOWN)
	{
		if(pMsg->wParam == VK_RETURN) return TRUE;
	}		
	return CDialog::PreTranslateMessage(pMsg);
}
