// SetMCP040ConsoleTab.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"

#include "SetMCP040ConsoleTab.h"


#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CSetMCP040ConsoleTab dialog


CSetMCP040ConsoleTab::CSetMCP040ConsoleTab(CWnd* pParent /*=NULL*/)
	: CDialog(CSetMCP040ConsoleTab::IDD, pParent)
{
	//{{AFX_DATA_INIT(CSetMCP040ConsoleTab) 
	m_csReaderType = -1;
	m_csLevel = 0;
	m_csReaderMode = -1;
	m_csOpenTime = 0;
	m_chkPartition1 = FALSE;
	m_chkPartition2 = FALSE;
	m_chkPartition3 = FALSE;
	m_chkPartition4 = FALSE;
	m_nPassbackType = 0;
	m_tLockout = 0;
	//}}AFX_DATA_INIT

	m_readerIndex=0;
	memset(m_reader, 0,sizeof(m_reader));
	memset(&m_partlock, 0 ,sizeof(m_partlock));
}


void CSetMCP040ConsoleTab::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CSetMCP040ConsoleTab)
	DDX_Control(pDX, IDC_PASSBACK_TIME, m_ctlLockout);
	DDX_Control(pDX, IDC_CB_PASSBACKLEVEL, m_cbPassbackType);
	DDX_Control(pDX, IDC_CB_AREAOUT, m_cbAreaOut);
	DDX_Control(pDX, IDC_CB_AREAIN, m_cbAreaIn);
	DDX_Control(pDX, IDC_CB_CONSOLE_READERMODE, m_cbReaderMode);
	DDX_CBIndex(pDX, IDC_CB_CONSOLE_READERTYPE, m_csReaderType);
	DDX_Text(pDX, IDC_ED_CONSOLE_LEVEL, m_csLevel);
	DDV_MinMaxInt(pDX, m_csLevel, 0, 255);
	DDX_CBIndex(pDX, IDC_CB_CONSOLE_READERMODE, m_csReaderMode);
	DDX_Text(pDX, IDC_ED_CONSOLE_OPENTIME, m_csOpenTime);
	DDV_MinMaxInt(pDX, m_csOpenTime, 0, 255);
	DDX_Check(pDX, IDC_CONSOLE_PARTITION1, m_chkPartition1);
	DDX_Check(pDX, IDC_CONSOLE_PARTITION2, m_chkPartition2);
	DDX_Check(pDX, IDC_CONSOLE_PARTITION3, m_chkPartition3);
	DDX_Check(pDX, IDC_CONSOLE_PARTITION4, m_chkPartition4);
	DDX_Check(pDX, IDC_CHK_LOCK1, m_chkLock1);
	DDX_Check(pDX, IDC_CHK_LOCK2, m_chkLock2);
	DDX_Check(pDX, IDC_CHK_LOCK3, m_chkLock3);
	DDX_Check(pDX, IDC_CHK_LOCK4, m_chkLock4);
	DDX_CBIndex(pDX, IDC_CB_PASSBACKLEVEL, m_nPassbackType);
	DDX_DateTimeCtrl(pDX, IDC_PASSBACK_TIME, m_tLockout);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CSetMCP040ConsoleTab, CDialog)
	//{{AFX_MSG_MAP(CSetMCP040ConsoleTab)
	ON_WM_CTLCOLOR()
	ON_CBN_SELCHANGE(IDC_CB_CONSOLE_INDEX, OnSelchangeCbConsoleIndex)
	ON_BN_CLICKED(IDC_BT_CSAPPLY, OnBtCSApply)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CSetMCP040ConsoleTab message handlers

BOOL CSetMCP040ConsoleTab::OnInitDialog() 
{
	CDialog::OnInitDialog();
		
	RefreshControls();

	int i;
	CString strTemp;

	for (i=0; i < 8 ; i++)
	{
		strTemp.Format("%d",i);
		((CComboBox*)GetDlgItem(IDC_CB_CONSOLE_INDEX))->AddString(strTemp);
	}
	((CComboBox*)GetDlgItem(IDC_CB_CONSOLE_INDEX))->AddString("Wiegand 1");
	((CComboBox*)GetDlgItem(IDC_CB_CONSOLE_INDEX))->AddString("Wiegand 2");
	((CComboBox*)GetDlgItem(IDC_CB_CONSOLE_INDEX))->AddString("Wiegand 3");
	((CComboBox*)GetDlgItem(IDC_CB_CONSOLE_INDEX))->AddString("Wiegand 4");

	((CComboBox*)GetDlgItem(IDC_CB_CONSOLE_INDEX))->SetCurSel(0);

	((CComboBox*)GetDlgItem(IDC_CB_CONSOLE_READERTYPE))->AddString("CPMASETER");
	((CComboBox*)GetDlgItem(IDC_CB_CONSOLE_READERTYPE))->AddString("VSR20DSC");
	((CComboBox*)GetDlgItem(IDC_CB_CONSOLE_READERTYPE))->AddString("VSR20DRF");
	((CComboBox*)GetDlgItem(IDC_CB_CONSOLE_READERTYPE))->AddString("ACF100");
	((CComboBox*)GetDlgItem(IDC_CB_CONSOLE_READERTYPE))->AddString("AC1000");
	((CComboBox*)GetDlgItem(IDC_CB_CONSOLE_READERTYPE))->AddString("AC2100");
	((CComboBox*)GetDlgItem(IDC_CB_CONSOLE_READERTYPE))->AddString("AC4000");
	((CComboBox*)GetDlgItem(IDC_CB_CONSOLE_READERTYPE))->AddString("AC5000");
	((CComboBox*)GetDlgItem(IDC_CB_CONSOLE_READERTYPE))->AddString("AC6000");
	((CComboBox*)GetDlgItem(IDC_CB_CONSOLE_READERTYPE))->AddString("SR100");
	((CComboBox*)GetDlgItem(IDC_CB_CONSOLE_READERTYPE))->AddString("WIEGAND");
	((CComboBox*)GetDlgItem(IDC_CB_CONSOLE_READERTYPE))->AddString("UNKNOWN");	
	((CComboBox*)GetDlgItem(IDC_CB_CONSOLE_READERTYPE))->AddString("ENDTYPE");
	((CComboBox*)GetDlgItem(IDC_CB_CONSOLE_READERTYPE))->SetCurSel(0);
	((CComboBox*)GetDlgItem(IDC_CB_CONSOLE_READERTYPE))->EnableWindow(FALSE);
	
	for (i=0; i<MAX_ACU_DOOR ; i++)
	{
		strTemp.Format("%d",i+1);
		//((CComboBox*)GetDlgItem(IDC_CB_CONSOLE_DOORNUM))->AddString(strTemp);
		//((CComboBox*)GetDlgItem(IDC_CB_CONSOLE_PARTITION))->AddString(strTemp);
	}	
	//((CComboBox*)GetDlgItem(IDC_CB_CONSOLE_DOORNUM))->SetCurSel(0);
	//((CComboBox*)GetDlgItem(IDC_CB_CONSOLE_PARTITION))->SetCurSel(0);

	((CComboBox*)GetDlgItem(IDC_CB_CONSOLE_READERMODE))->AddString("ACCESS");
	//((CComboBox*)GetDlgItem(IDC_CB_CONSOLE_READERMODE))->AddString("ARM/DISARM");
	//((CComboBox*)GetDlgItem(IDC_CB_CONSOLE_READERMODE))->AddString("ALL");
	((CComboBox*)GetDlgItem(IDC_CB_CONSOLE_READERMODE))->AddString("ACCESS+SECURITY");
	m_cbReaderMode.SetCurSel(0);
		
	GetCodeNameToCombo(GetDlgItem(IDC_CB_AREAIN), theApp.udb, "cPassback", "order by c_code");
	((CComboBox*)GetDlgItem(IDC_CB_AREAIN))->SetCurSel(0);
	GetCodeNameToCombo(GetDlgItem(IDC_CB_AREAOUT), theApp.udb, "cPassback", "order by c_code");
	((CComboBox*)GetDlgItem(IDC_CB_AREAOUT))->SetCurSel(0);

	((CComboBox*)GetDlgItem(IDC_CB_PASSBACKLEVEL))->AddString("Disabled");
	((CComboBox*)GetDlgItem(IDC_CB_PASSBACKLEVEL))->AddString("Hard");
	((CComboBox*)GetDlgItem(IDC_CB_PASSBACKLEVEL))->AddString("Soft");
	((CComboBox*)GetDlgItem(IDC_CB_PASSBACKLEVEL))->AddString("Timed");
	((CComboBox*)GetDlgItem(IDC_CB_PASSBACKLEVEL))->SetCurSel(0);

	m_ctlLockout.SetFormat("HH:mm:ss");
	CTime time = CTime::GetCurrentTime();
	m_tLockout = CTime(time.GetYear(), time.GetMonth(), time.GetDay(), 0, 0, 0);

	//m_ctlLockout.SetTime()
	
	((CEdit*)GetDlgItem(IDC_ED_CONSOLE_LEVEL))->SetLimitText(3);
	((CEdit*)GetDlgItem(IDC_ED_CONSOLE_OPENTIME))->SetLimitText(3);
	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CSetMCP040ConsoleTab::RefreshControls()
{	
	GetDlgItem(IDC_BT_CSAPPLY)->SetWindowText(theApp.multiLang->GetTextItem(TDM_SAVE));
	GetDlgItem(IDC_ST_CONSOLE_READER)->SetWindowText(theApp.multiLang->GetTextItem(TDS_READER));
	GetDlgItem(IDC_ST_CONSOLE_FIELD)->SetWindowText(theApp.multiLang->GetTextItem(TDS_FIELD));
	GetDlgItem(IDC_ST_LOCK)->SetWindowText(theApp.multiLang->GetTextItem(TDS_LOCK));
	GetDlgItem(IDC_ST_CONSOLE_PARTITION)->SetWindowText(theApp.multiLang->GetTextItem(TDS_PARTITION));
	GetDlgItem(IDC_ST_CONSOLE_LEVEL)->SetWindowText(theApp.multiLang->GetTextItem(TDS_LEVEL));
	GetDlgItem(IDC_ST_CONSOLE_MODE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_MODE));
	GetDlgItem(IDC_ST_CONSOLE_OPENTIME)->SetWindowText(theApp.multiLang->GetTextItem(TDS_OPENTIME));
	
	GetDlgItem(IDC_FR_PASSBACK)->SetWindowText(theApp.multiLang->GetTextItem(TDS_ANTIPASSBACK));
	GetDlgItem(IDC_ST_AREAIN)->SetWindowText(theApp.multiLang->GetTextItem(TDS_ZONE_ENTER));
	GetDlgItem(IDC_ST_AREAOUT)->SetWindowText(theApp.multiLang->GetTextItem(TDS_ZONE_EXIT));
	GetDlgItem(IDC_ST_PASSBACK_TYPE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_TYPE));
	GetDlgItem(IDC_ST_LOCKOUT_TIME)->SetWindowText(theApp.multiLang->GetTextItem(TDS_LOCKOUT_DURATION));
	
}

HBRUSH CSetMCP040ConsoleTab::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

void CSetMCP040ConsoleTab::OnSelchangeCbConsoleIndex() 
{
	m_readerIndex = ((CComboBox*)GetDlgItem(IDC_CB_CONSOLE_INDEX))->GetCurSel();
	m_csReaderType= m_reader[m_readerIndex].type;

	memcpy(&m_partlock, m_reader[m_readerIndex].partlock, 1);

	m_partlock.part1 ? m_chkPartition1 = TRUE : m_chkPartition1 = FALSE;
	m_partlock.part2 ? m_chkPartition2 = TRUE : m_chkPartition2 = FALSE;
	m_partlock.part3 ? m_chkPartition3 = TRUE : m_chkPartition3 = FALSE;
	m_partlock.part4 ? m_chkPartition4 = TRUE : m_chkPartition4 = FALSE;

	m_partlock.lock1 ? m_chkLock1 = TRUE : m_chkLock1 = FALSE;
	m_partlock.lock2 ? m_chkLock2 = TRUE : m_chkLock2 = FALSE;
	m_partlock.lock3 ? m_chkLock3 = TRUE : m_chkLock3 = FALSE;
	m_partlock.lock4 ? m_chkLock4 = TRUE : m_chkLock4 = FALSE;

	//m_csLevel=m_reader[m_readerIndex].level;
	m_csReaderMode=m_reader[m_readerIndex].mode;
	m_csOpenTime=m_reader[m_readerIndex].openTime;

	// Passback 
	char szAreaCode[SIZE_CODE4+1]={0,};
	memcpy(szAreaCode, m_reader[m_readerIndex].pb.entry, SIZE_CODE4);
	int idx = 0;
	if((idx=m_cbAreaIn.FindString(0, szAreaCode)) != -1)
	{
		m_cbAreaIn.SetCurSel(idx);
	}
	else
	{
		m_cbAreaIn.SetCurSel(0);
	}

	memcpy(szAreaCode, m_reader[m_readerIndex].pb.exit, SIZE_CODE4);
	if((idx=m_cbAreaOut.FindString(0, szAreaCode)) != -1)
	{
		m_cbAreaOut.SetCurSel(idx);
	}
	else
	{
		m_cbAreaOut.SetCurSel(0);
	}

	m_cbPassbackType.SetCurSel(m_reader[m_readerIndex].pb.type);
	m_nPassbackType = m_reader[m_readerIndex].pb.type;

	CTime time = CTime::GetCurrentTime();
	m_tLockout = CTime(time.GetYear(), time.GetMonth(), time.GetDay(), m_reader[m_readerIndex].pb.t.hour, m_reader[m_readerIndex].pb.t.min, m_reader[m_readerIndex].pb.t.sec);
	
	
	UpdateData(FALSE);	
}

void CSetMCP040ConsoleTab::OnBtCSApply() 
{	
	UpdateData(TRUE);	
	if(!CheckValidInput()) return;

	m_reader[m_readerIndex].type= (_readerTypes_)m_csReaderType;

	m_partlock.part1 = m_chkPartition1;
	m_partlock.part2 = m_chkPartition2;
	m_partlock.part3 = m_chkPartition3;
	m_partlock.part4 = m_chkPartition4;
	m_partlock.lock1 = m_chkLock1;
	m_partlock.lock2 = m_chkLock2;
	m_partlock.lock3 = m_chkLock3;
	m_partlock.lock4 = m_chkLock4;

	memcpy(m_reader[m_readerIndex].partlock, &m_partlock, 1);

	/*
	BYTE nPartition;
	nPartition=0;


	if(m_chkPartition1)
	{
		nPartition=1;
	}
	if(m_chkPartition2)
	{
		nPartition+=2;
	}
	if(m_chkPartition3)
	{
		nPartition+=4;
	}
	if(m_chkPartition4)
	{
		nPartition+=8;
	}
	*/

//	m_reader[m_readerIndex].partition = nPartition;
//	m_reader[m_readerIndex].level = m_csLevel;
	m_reader[m_readerIndex].mode = (readerMode)m_csReaderMode;
	m_reader[m_readerIndex].openTime = m_csOpenTime;

	// Anti-passback
	CString str;
	m_cbAreaIn.GetWindowText(str);

	memcpy(&m_reader[m_readerIndex].pb.entry, str.GetBuffer(0), SIZE_CODE4);

	/*
	if(strncmp(str, NONE_DEFINED, SIZE_CODE4) == 0)
		m_reader[m_readerIndex].pb.entry = 0; // 미지정
	else
		m_reader[m_readerIndex].pb.entry = atoi(str);
	*/

	m_cbAreaOut.GetWindowText(str);
	memcpy(&m_reader[m_readerIndex].pb.exit, str.GetBuffer(0), SIZE_CODE4);

	/*
	if(strncmp(str, NONE_DEFINED, SIZE_CODE4) == 0)
		m_reader[m_readerIndex].pb.exit = 0; // 미지정
	else
		m_reader[m_readerIndex].pb.exit = atoi(str);
	*/
	m_reader[m_readerIndex].pb.type = m_nPassbackType;

	m_reader[m_readerIndex].pb.t.hour = m_tLockout.GetHour();
	m_reader[m_readerIndex].pb.t.min = m_tLockout.GetMinute();
	m_reader[m_readerIndex].pb.t.sec = m_tLockout.GetSecond();

}

void CSetMCP040ConsoleTab::ChangeControlStatus(BOOL status)
{
	HWND hChild = NULL;

	hChild = ::GetWindow(this->m_hWnd, GW_CHILD);
	while(hChild)
	{
		::EnableWindow(hChild, status);
		hChild = ::GetNextWindow(hChild, GW_HWNDNEXT);
	}
	
	// 삭제함
}

bool CSetMCP040ConsoleTab::CheckValidInput()
{
// 	if(m_csOpenTime<0 || m_csOpenTime > 255)
// 	{
// 		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_DATALENGTH));
// 		GetDlgItem(IDC_ED_CONSOLE_OPENTIME)->SetFocus();
// 		return false;
// 	}
	return true;
	
}

void CSetMCP040ConsoleTab::UpdateTab()
{
	OnSelchangeCbConsoleIndex();
	((CComboBox*)GetDlgItem(IDC_CB_CONSOLE_READERTYPE))->EnableWindow(FALSE);

	//UpdateData(FALSE);	
}

BOOL CSetMCP040ConsoleTab::PreTranslateMessage(MSG* pMsg) 
{
	// TODO: Add your specialized code here and/or call the base class
	if(pMsg->message == WM_KEYDOWN)
	{
		if(pMsg->wParam == VK_RETURN) return TRUE;
	}		
	return CDialog::PreTranslateMessage(pMsg);
}
