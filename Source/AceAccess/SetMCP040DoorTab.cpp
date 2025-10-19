// SetMCP040DoorTab.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "SetMCP040DoorTab.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CSetMCP040DoorTab dialog


CSetMCP040DoorTab::CSetMCP040DoorTab(CWnd* pParent /*=NULL*/)
	: CDialog(CSetMCP040DoorTab::IDD, pParent)
{
	//{{AFX_DATA_INIT(CSetMCP040DoorTab)
	m_drZone = -1;
	m_forcedEnabled = FALSE;
	m_otlWarn = 0;
	//}}AFX_DATA_INIT
	m_doorIndex=0;
}


void CSetMCP040DoorTab::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CSetMCP040DoorTab)
	DDX_CBIndex(pDX, IDC_CB_DOOR_ZONE, m_drZone);
	DDX_Check(pDX, IDC_CH_DOOR_FORCED_ENABLED, m_forcedEnabled);
	DDX_Text(pDX, IDC_ED_DOOR_OPEN, m_otlWarn);
	DDV_MinMaxInt(pDX, m_otlWarn, 0, 255);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CSetMCP040DoorTab, CDialog)
	//{{AFX_MSG_MAP(CSetMCP040DoorTab)
	ON_WM_CTLCOLOR()
	ON_BN_CLICKED(IDC_BT_DRAPPLY, OnBtDoorApply)
	ON_CBN_SELCHANGE(IDC_CB_DOOR_INDEX, OnSelchangeCbDoorIndex)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CSetMCP040DoorTab message handlers

BOOL CSetMCP040DoorTab::OnInitDialog() 
{
	CDialog::OnInitDialog();
	RefreshControls();

	int i;
	CString strTemp;	
	for (i=1; i<MAX_ACU_DOOR+1 ; i++)
	{
		strTemp.Format("%d",i);
		((CComboBox*)GetDlgItem(IDC_CB_DOOR_INDEX))->AddString(strTemp);
	}
	((CComboBox*)GetDlgItem(IDC_CB_DOOR_INDEX))->SetCurSel(0);

	((CComboBox*)GetDlgItem(IDC_CB_DOOR_ZONE))->AddString(theApp.multiLang->GetTextItem(TDS_UNASSIGNED_CODE));
	for (i=1; i<MAX_ACU_ZONE+1 ; i++)
	{
		strTemp.Format("%d",i);
		((CComboBox*)GetDlgItem(IDC_CB_DOOR_ZONE))->AddString(strTemp);
	}
	((CComboBox*)GetDlgItem(IDC_CB_DOOR_ZONE))->SetCurSel(0);
		
	((CEdit*)GetDlgItem(IDC_ED_DOOR_OPEN))->SetLimitText(3);

	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CSetMCP040DoorTab::RefreshControls()
{
	GetDlgItem(IDC_BT_DRAPPLY)->SetWindowText(theApp.multiLang->GetTextItem(TDM_SAVE));
	GetDlgItem(IDC_ST_DOOR)->SetWindowText(theApp.multiLang->GetTextItem(TDS_MCP040_DOORNUMBER));
	//GetDlgItem(IDC_FR_DOOR)->SetWindowText(theApp.multiLang->GetTextItem(TDS_DOOR));
	GetDlgItem(IDC_ST_DOOR_ZONE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_ZONEDOOR_MONITOR));
	//GetDlgItem(IDC_ST_DOOR_OPTION)->SetWindowText(theApp.multiLang->GetTextItem(TDS_OPTION));
	GetDlgItem(IDC_ST_DOOR_OPEN)->SetWindowText(theApp.multiLang->GetTextItem(TDS_MCP040_DOOROPEN));	//#Open to long warning
	GetDlgItem(IDC_CH_DOOR_FORCED_ENABLED)->SetWindowText(theApp.multiLang->GetTextItem(TDS_MCP040_DOOROPTION));
}

HBRUSH CSetMCP040DoorTab::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

void CSetMCP040DoorTab::OnSelchangeCbDoorIndex() 
{
	m_doorIndex = ((CComboBox*)GetDlgItem(IDC_CB_DOOR_INDEX))->GetCurSel();
	if(m_door[m_doorIndex].zone == 0xff) m_drZone = 0;
	else m_drZone=m_door[m_doorIndex].zone + 1;

	m_forcedEnabled=m_door[m_doorIndex].option;
	m_otlWarn=m_door[m_doorIndex].otlwarn;
	UpdateData(FALSE);	
}

void CSetMCP040DoorTab::OnBtDoorApply() 
{
	UpdateData(TRUE);
	if(m_drZone == 0) m_door[m_doorIndex].zone = 0xff;
	else m_door[m_doorIndex].zone = m_drZone - 1;

	m_door[m_doorIndex].option = m_forcedEnabled;	
	m_door[m_doorIndex].otlwarn=m_otlWarn;

}

void CSetMCP040DoorTab::ChangeControlStatus(BOOL status)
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

void CSetMCP040DoorTab::UpdateTab()
{
	OnSelchangeCbDoorIndex();
	UpdateData(FALSE);
}

BOOL CSetMCP040DoorTab::PreTranslateMessage(MSG* pMsg) 
{
	// TODO: Add your specialized code here and/or call the base class
	if(pMsg->message == WM_KEYDOWN)
	{
		if(pMsg->wParam == VK_RETURN) return TRUE;
	}	
	return CDialog::PreTranslateMessage(pMsg);
}
