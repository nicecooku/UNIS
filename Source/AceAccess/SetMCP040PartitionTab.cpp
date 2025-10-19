// SetMCP040PartitionTab.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "SetMCP040PartitionTab.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CSetMCP040PartitionTab dialog


CSetMCP040PartitionTab::CSetMCP040PartitionTab(CWnd* pParent /*=NULL*/)
	: CDialog(CSetMCP040PartitionTab::IDD, pParent)
{
	//{{AFX_DATA_INIT(CSetMCP040PartitionTab)
	m_ptEnable = FALSE;
	m_ptAccount = _T("");
	m_ptName = _T("");
	m_ptEntryDelay1 = 0; 
	m_ptEntryDelay2 = 0;
	m_ptExitDelay2 = 0;
	m_ptExitDelay1 = 0;
	m_ptAlarmCount = 0;
	m_ptSirenTime = 0;
	m_ptChime = FALSE;
	m_ptUnlockOnDisarm = FALSE;
	//}}AFX_DATA_INIT
	m_partitionIndex=0;
	memset(m_part,0, sizeof(__partition__)*4);
}


void CSetMCP040PartitionTab::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CSetMCP040PartitionTab)
	DDX_Check(pDX, IDC_CH_PT_ENABLE, m_ptEnable);
	DDX_Text(pDX, IDC_ED_PT_ACCOUNT, m_ptAccount);
	DDV_MaxChars(pDX, m_ptAccount, 4);
	DDX_Text(pDX, IDC_ED_PT_NAME, m_ptName);
	DDV_MaxChars(pDX, m_ptName, 16);
	DDX_Text(pDX, IDC_ED_PT_ENTRYDELAY1, m_ptEntryDelay1);
	DDV_MinMaxInt(pDX, m_ptEntryDelay1, 0, 255);
	DDX_Text(pDX, IDC_ED_PT_ENTRYDELAY2, m_ptEntryDelay2);
	DDV_MinMaxInt(pDX, m_ptEntryDelay2, 0, 255);
	DDX_Text(pDX, IDC_ED_PT_EXITDELAY2, m_ptExitDelay2);
	DDV_MinMaxInt(pDX, m_ptExitDelay2, 0, 255);
	DDX_Text(pDX, IDC_ED_PT_EXITDELAY1, m_ptExitDelay1);
	DDV_MinMaxInt(pDX, m_ptExitDelay1, 0, 255);
	DDX_Text(pDX, IDC_ED_PT_ALARMCOUNT, m_ptAlarmCount);
	DDV_MinMaxInt(pDX, m_ptAlarmCount, 0, 255);
	DDX_Text(pDX, IDC_ED_PT_SIRENTIME, m_ptSirenTime);
	DDV_MinMaxInt(pDX, m_ptSirenTime, 0, 255);
	DDX_Check(pDX, IDC_CH_PT_CHIME, m_ptChime);
	DDX_Check(pDX, IDC_CH_PT_UNLOCK_ON_DISARM, m_ptUnlockOnDisarm);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CSetMCP040PartitionTab, CDialog)
	//{{AFX_MSG_MAP(CSetMCP040PartitionTab)
	ON_WM_CTLCOLOR()
	ON_BN_CLICKED(IDC_BT_PTAPPLY, OnBtPTApply)
	ON_CBN_SELCHANGE(IDC_CB_PARTITION_INDEX, OnSelchangeCbPartitionIndex)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CSetMCP040PartitionTab message handlers

BOOL CSetMCP040PartitionTab::OnInitDialog() 
{
	CDialog::OnInitDialog();
	RefreshControls();
	
	int i;
	CString strTemp;

	for (i=0; i<MAX_ACU_PARTITION ; i++)
	{
		strTemp.Format("%d",i+1);
		((CComboBox*)GetDlgItem(IDC_CB_PARTITION_INDEX))->AddString(strTemp);
	}
	((CComboBox*)GetDlgItem(IDC_CB_PARTITION_INDEX))->SetCurSel(0);

	((CEdit*)GetDlgItem(IDC_ED_PT_NAME))->SetLimitText(16);
	((CEdit*)GetDlgItem(IDC_ED_PT_ACCOUNT))->SetLimitText(4);
	/*
	((CEdit*)GetDlgItem(IDC_ED_PT_ENTRYDELAY1))->SetLimitText(3);
	((CEdit*)GetDlgItem(IDC_ED_PT_ENTRYDELAY2))->SetLimitText(3);
	((CEdit*)GetDlgItem(IDC_ED_PT_EXITDELAY1))->SetLimitText(3);
	((CEdit*)GetDlgItem(IDC_ED_PT_EXITDELAY2))->SetLimitText(3);
	((CEdit*)GetDlgItem(IDC_ED_PT_SIRENTIME))->SetLimitText(3);
	((CEdit*)GetDlgItem(IDC_ED_PT_ALARMCOUNT))->SetLimitText(3);
	*/

	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CSetMCP040PartitionTab::RefreshControls()
{
	GetDlgItem(IDC_BT_PTAPPLY)->SetWindowText(theApp.multiLang->GetTextItem(TDM_SAVE));
	
	GetDlgItem(IDC_ST_PARTITION)->SetWindowText(theApp.multiLang->GetTextItem(TDS_PARTITION));
	GetDlgItem(IDC_CH_PT_ENABLE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_ENABLE));
	GetDlgItem(IDC_ST_PT_NAME)->SetWindowText(theApp.multiLang->GetTextItem(TDS_NAME));
	GetDlgItem(IDC_ST_PT_ACCOUNT)->SetWindowText(theApp.multiLang->GetTextItem(TDS_ACCOUNT));
	GetDlgItem(IDC_ST_PT_ENTRYDELAY1)->SetWindowText(theApp.multiLang->GetTextItem(TDS_ENTRYDELAY1));
	GetDlgItem(IDC_ST_PT_ENTRYDELAY2)->SetWindowText(theApp.multiLang->GetTextItem(TDS_ENTRYDELAY2));
	GetDlgItem(IDC_ST_PT_EXITDELAY1)->SetWindowText(theApp.multiLang->GetTextItem(TDS_EXITDELAY1));
	GetDlgItem(IDC_ST_PT_EXITDELAY2)->SetWindowText(theApp.multiLang->GetTextItem(TDS_EXITDELAY2));
	GetDlgItem(IDC_ST_PT_SIRENTIME)->SetWindowText(theApp.multiLang->GetTextItem(TDS_SIRENTIME));
	GetDlgItem(IDC_ST_PT_ALARMCOUNT)->SetWindowText(theApp.multiLang->GetTextItem(TDS_ALARMCOUNT));
	GetDlgItem(IDC_CH_PT_CHIME)->SetWindowText(theApp.multiLang->GetTextItem(TDS_CHIME));
	GetDlgItem(IDC_CH_PT_UNLOCK_ON_DISARM)->SetWindowText(theApp.multiLang->GetTextItem(TDS_UNLOCK_ON_DISARM));
}

HBRUSH CSetMCP040PartitionTab::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

void CSetMCP040PartitionTab::OnSelchangeCbPartitionIndex() 
{
	m_partitionIndex = ((CComboBox*)GetDlgItem(IDC_CB_PARTITION_INDEX))->GetCurSel();
	m_ptEnable= m_part[m_partitionIndex].Enable;
	//m_ptAccount=m_part[m_partitionIndex].Account;
	m_ptAccount.Format("%0.4s",m_part[m_partitionIndex].Account);
	//m_ptName=m_part[m_partitionIndex].name;
	m_ptName.Format("%0.16s",m_part[m_partitionIndex].name);
	
	m_ptEntryDelay1=m_part[m_partitionIndex].Part_EntryDelay1;
	m_ptEntryDelay2=m_part[m_partitionIndex].Part_EntryDelay2;
	m_ptExitDelay1=m_part[m_partitionIndex].Part_ExitDelay1;
	m_ptExitDelay2=m_part[m_partitionIndex].Part_ExitDelay2;
	m_ptAlarmCount=m_part[m_partitionIndex].alarmCount;
	m_ptSirenTime = m_part[m_partitionIndex].sirenTime;

	m_ptChime=m_part[m_partitionIndex].options;
	byte nOption; nOption=m_part[m_partitionIndex].options;
	m_ptChime=FALSE;
	m_ptUnlockOnDisarm=FALSE;
	if(nOption>2 || nOption==2)
	{
		nOption-=2;
		m_ptUnlockOnDisarm=TRUE;
	}
	if(nOption>0)
	{
		m_ptChime=TRUE;
	}
	UpdateData(FALSE);	
}

void CSetMCP040PartitionTab::OnBtPTApply() 
{
	UpdateData(TRUE);
	m_part[m_partitionIndex].Enable = m_ptEnable;

	//m_part[m_partitionIndex].name = m_ptName;
	memcpy(m_part[m_partitionIndex].name,m_ptName.operator LPCSTR(), 16);
/*	int ret;
	int t_sum = 0;
	char tempstr[17]={0,};
	int i;

	for(i=0; i<16; i++)
	{
	   ret = m_ptName.GetAt(i);
	   t_sum += ret;
	}
	sprintf(tempstr,"%d", t_sum % 100);
	AfxMessageBox(tempstr);
*/
	//m_part[m_partitionIndex].Account=m_ptAccount;
	memcpy(m_part[m_partitionIndex].Account,m_ptAccount.operator LPCSTR(), 4);	

	m_part[m_partitionIndex].Part_EntryDelay1 = m_ptEntryDelay1;
	m_part[m_partitionIndex].Part_EntryDelay2 = m_ptEntryDelay2;
	m_part[m_partitionIndex].Part_ExitDelay1 = m_ptExitDelay1;
	m_part[m_partitionIndex].Part_ExitDelay2 = m_ptExitDelay2;
	m_part[m_partitionIndex].alarmCount = m_ptAlarmCount;
	m_part[m_partitionIndex].sirenTime = m_ptSirenTime;
	byte nOptions;	
	nOptions=0;
	if(m_ptUnlockOnDisarm)
	{
		nOptions+=0x02;
	}
	if(m_ptChime)
	{
		nOptions+=0x01;
	}
	m_part[m_partitionIndex].options = nOptions;	
}

void CSetMCP040PartitionTab::ChangeControlStatus(BOOL status)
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

void CSetMCP040PartitionTab::UpdateTab()
{
	OnSelchangeCbPartitionIndex();
	UpdateData(FALSE);
}

BOOL CSetMCP040PartitionTab::PreTranslateMessage(MSG* pMsg) 
{
	// TODO: Add your specialized code here and/or call the base class
	if(pMsg->message == WM_KEYDOWN)
	{
		if(pMsg->wParam == VK_RETURN) return TRUE;
	}
	return CDialog::PreTranslateMessage(pMsg);
}
