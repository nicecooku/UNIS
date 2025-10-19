// SetMCP040SirenTab.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "SetMCP040SirenTab.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CSetMCP040SirenTab dialog


CSetMCP040SirenTab::CSetMCP040SirenTab(CWnd* pParent /*=NULL*/)
	: CDialog(CSetMCP040SirenTab::IDD, pParent)
{
	//{{AFX_DATA_INIT(CSetMCP040SirenTab)
	m_bSun = FALSE;
	m_bMon = FALSE;
	m_bTue = FALSE;
	m_bWed = FALSE;
	m_bThu = FALSE;
	m_bFri = FALSE;
	m_bSat = FALSE;
	m_bOffHoliday = FALSE;
	m_strContent = _T("");
	m_nHour = 0;
	m_nMinute = 0;
	m_nSecond = 0;
	m_bAap0 = FALSE;
	m_bAap1 = FALSE;
	m_bAap2 = FALSE;
	m_bAap3 = FALSE;
	m_bAdap0 = FALSE;
	m_bAdap1 = FALSE;
	m_bAdap2 = FALSE;
	m_bAdap3 = FALSE;
	m_bOutput0 = FALSE;
	m_bOutput1 = FALSE;
	m_bOutput2 = FALSE;
	m_bOutput3 = FALSE;
	m_bOutput4 = FALSE;
	m_bOutput5 = FALSE;
	m_bOutput6 = FALSE;
	m_bOutput7 = FALSE;
	//}}AFX_DATA_INIT
}


void CSetMCP040SirenTab::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CSetMCP040SirenTab)
	DDX_Control(pDX, IDC_SPIN3, m_spinSecond);
	DDX_Control(pDX, IDC_SPIN2, m_spinMin);
	DDX_Control(pDX, IDC_SPIN1, m_spinHour);
	DDX_Control(pDX, IDC_LC_ALARM, m_lcAlarm);
	DDX_Control(pDX, IDC_CB_WEEKDAY, m_cbWeekday);
	DDX_Check(pDX, IDC_CH_WEEKDAY1, m_bSun);
	DDX_Check(pDX, IDC_CH_WEEKDAY2, m_bMon);
	DDX_Check(pDX, IDC_CH_WEEKDAY3, m_bTue);
	DDX_Check(pDX, IDC_CH_WEEKDAY4, m_bWed);
	DDX_Check(pDX, IDC_CH_WEEKDAY5, m_bThu);
	DDX_Check(pDX, IDC_CH_WEEKDAY6, m_bFri);
	DDX_Check(pDX, IDC_CH_WEEKDAY7, m_bSat);
	DDX_Check(pDX, IDC_CH_WEEKDAY8, m_bOffHoliday);
	DDX_Text(pDX, IDC_ED_CONTENT, m_strContent);
	DDX_Text(pDX, IDC_ED_HOUR, m_nHour);
	DDV_MinMaxUInt(pDX, m_nHour, 0, 23);
	DDX_Text(pDX, IDC_ED_MINUTE, m_nMinute);
	DDV_MinMaxUInt(pDX, m_nMinute, 0, 59);
	DDX_Text(pDX, IDC_ED_SECOND, m_nSecond);
	DDV_MinMaxUInt(pDX, m_nSecond, 0, 255);
	DDX_Check(pDX, IDC_CHK_AAP1, m_bAap0);
	DDX_Check(pDX, IDC_CHK_AAP2, m_bAap1);
	DDX_Check(pDX, IDC_CHK_AAP3, m_bAap2);
	DDX_Check(pDX, IDC_CHK_AAP4, m_bAap3);
	DDX_Check(pDX, IDC_CHK_ADAP1, m_bAdap0);
	DDX_Check(pDX, IDC_CHK_ADAP2, m_bAdap1);
	DDX_Check(pDX, IDC_CHK_ADAP3, m_bAdap2);
	DDX_Check(pDX, IDC_CHK_ADAP4, m_bAdap3);
	DDX_Check(pDX, IDC_CHK_OUTPUT1, m_bOutput0);
	DDX_Check(pDX, IDC_CHK_OUTPUT2, m_bOutput1);
	DDX_Check(pDX, IDC_CHK_OUTPUT3, m_bOutput2);
	DDX_Check(pDX, IDC_CHK_OUTPUT4, m_bOutput3);
	DDX_Check(pDX, IDC_CHK_OUTPUT5, m_bOutput4);
	DDX_Check(pDX, IDC_CHK_OUTPUT6, m_bOutput5);
	DDX_Check(pDX, IDC_CHK_OUTPUT7, m_bOutput6);
	DDX_Check(pDX, IDC_CHK_OUTPUT8, m_bOutput7);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CSetMCP040SirenTab, CDialog)
	//{{AFX_MSG_MAP(CSetMCP040SirenTab)
		// NOTE: the ClassWizard will add message map macros here
	ON_WM_CTLCOLOR()
	ON_CBN_SELCHANGE(IDC_CB_WEEKDAY, OnSelchangeCbWeekday)
	ON_BN_CLICKED(IDC_BT_HSAVE, OnBtHsave)
	ON_BN_CLICKED(IDC_BT_HMODIFY, OnBtHmodify)
	ON_BN_CLICKED(IDC_BT_HDELETE, OnBtHdelete)
	ON_BN_CLICKED(IDC_BT_HLOAD, OnBtHload)
	ON_BN_CLICKED(IDC_BT_HFILESAVE, OnBtHfilesave)
	ON_NOTIFY(LVN_ITEMCHANGED, IDC_LC_ALARM, OnItemchangedLcAlarm)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CSetMCP040SirenTab message handlers

BOOL CSetMCP040SirenTab::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	RefreshControls();

	m_lcAlarm.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT);
	m_lcAlarm.InsertColumn(0, theApp.multiLang->GetTextItem(TDS_ALARMTIME), LVCFMT_LEFT, 100);
	m_lcAlarm.InsertColumn(1, theApp.multiLang->GetTextItem(TDC_ST_DURATION), LVCFMT_LEFT, 80);
	m_lcAlarm.InsertColumn(2, theApp.multiLang->GetTextItem(TDC_ST_CONTENT), LVCFMT_LEFT, 180);

	// Row의 간격을 넓이기 위해 사용
	CImageList m_image;
	m_image.Create(1,15,ILC_COLORDDB,1,0); 
	m_lcAlarm.SetImageList(&m_image,LVSIL_SMALL); 

   m_spinHour.SetRange(0, 23);
   m_spinMin.SetRange(0, 59);
   m_spinSecond.SetRange(0, 15);

   m_pAlarmList = new CPtrList;

	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CSetMCP040SirenTab::RefreshControls()	
{
//	if(m_isMcp040Control)
		GetDlgItem(IDC_ST_SETTIME)->SetWindowText(theApp.multiLang->GetTextItem(TDS_MCP040_ONTIME));
//	else
//		GetDlgItem(IDC_ST_SETTIME)->SetWindowText(theApp.multiLang->GetTextItem(TDS_ALARMTIME));
	GetDlgItem(IDC_ST_HOUR)->SetWindowText(theApp.multiLang->GetTextItem(TDC_ST_HOUR));
	GetDlgItem(IDC_ST_MINUTE)->SetWindowText(theApp.multiLang->GetTextItem(TDC_ST_MINUTE));
	GetDlgItem(IDC_ST_SETTING)->SetWindowText(theApp.multiLang->GetTextItem(TDS_SETTINGS));

	GetDlgItem(IDC_CH_WEEKDAY1)->SetWindowText(theApp.multiLang->GetTextItem(TDC_DAYOFWEEK0));
	GetDlgItem(IDC_CH_WEEKDAY2)->SetWindowText(theApp.multiLang->GetTextItem(TDC_DAYOFWEEK1));
	GetDlgItem(IDC_CH_WEEKDAY3)->SetWindowText(theApp.multiLang->GetTextItem(TDC_DAYOFWEEK2));
	GetDlgItem(IDC_CH_WEEKDAY4)->SetWindowText(theApp.multiLang->GetTextItem(TDC_DAYOFWEEK3));
	GetDlgItem(IDC_CH_WEEKDAY5)->SetWindowText(theApp.multiLang->GetTextItem(TDC_DAYOFWEEK4));
	GetDlgItem(IDC_CH_WEEKDAY6)->SetWindowText(theApp.multiLang->GetTextItem(TDC_DAYOFWEEK5));
	GetDlgItem(IDC_CH_WEEKDAY7)->SetWindowText(theApp.multiLang->GetTextItem(TDC_DAYOFWEEK6));
	GetDlgItem(IDC_CH_WEEKDAY8)->SetWindowText(theApp.multiLang->GetTextItem(TDC_OFFHOLIDAY));

	GetDlgItem(IDC_ST_DURATION)->SetWindowText(theApp.multiLang->GetTextItem(TDC_ST_DURATION));
	GetDlgItem(IDC_ST_SECOND)->SetWindowText(theApp.multiLang->GetTextItem(TDC_ST_SECOND));
	GetDlgItem(IDC_ST_CONTENT)->SetWindowText(theApp.multiLang->GetTextItem(TDC_ST_CONTENT));

	GetDlgItem(IDC_BT_HLOAD)->SetWindowText(theApp.multiLang->GetTextItem(TDM_GET));
	GetDlgItem(IDC_BT_HFILESAVE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_FILESAVE));
	GetDlgItem(IDC_BT_HSAVE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_ADD));
	GetDlgItem(IDC_BT_HMODIFY)->SetWindowText(theApp.multiLang->GetTextItem(TDM_MODIFY));
	GetDlgItem(IDC_BT_HDELETE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_DELETE));

	GetDlgItem(IDC_ST_AUTOARM)->SetWindowText(theApp.multiLang->GetTextItem(TDS_AUTOARM_PARTITIOIN));
	GetDlgItem(IDC_ST_AUTODISARM)->SetWindowText(theApp.multiLang->GetTextItem(TDS_AUTODISARM_PARTITIOIN));
	GetDlgItem(IDC_ST_OUTPUT)->SetWindowText(theApp.multiLang->GetTextItem(TDS_PGM_OUTPUT));



   CString str;
	m_cbWeekday.AddString(theApp.multiLang->GetTextItem(TDS_EVERYDAY));
	
	str.Format("%s~%s",theApp.multiLang->GetTextItem(TDC_ST_MON), theApp.multiLang->GetTextItem(TDC_ST_FRI));
	m_cbWeekday.AddString(str);

   str.Format("%s~%s",theApp.multiLang->GetTextItem(TDC_ST_MON), theApp.multiLang->GetTextItem(TDC_ST_SAT));
	m_cbWeekday.AddString(str);
	
   str.Format("%s~%s",theApp.multiLang->GetTextItem(TDC_ST_SAT), theApp.multiLang->GetTextItem(TDC_ST_SUN));
	m_cbWeekday.AddString(str);

   m_cbWeekday.AddString(theApp.multiLang->GetTextItem(TDC_RESET));
	
	m_cbWeekday.SetCurSel(0);
}

HBRUSH CSetMCP040SirenTab::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

void CSetMCP040SirenTab::OnSelchangeCbWeekday() 
{
	UpdateData(TRUE);

   int idx = m_cbWeekday.GetCurSel();
   switch(idx) 
   {
   case 0:
      m_bSun = TRUE;
      m_bMon = TRUE;
      m_bTue = TRUE;
      m_bWed = TRUE;
      m_bThu = TRUE;
      m_bFri = TRUE;
      m_bSat = TRUE;
   	break;
   case 1:
      m_bSun = FALSE;
      m_bMon = TRUE;
      m_bTue = TRUE;
      m_bWed = TRUE;
      m_bThu = TRUE;
      m_bFri = TRUE;
      m_bSat = FALSE;
   	break;
   case 2:
      m_bSun = FALSE;
      m_bMon = TRUE;
      m_bTue = TRUE;
      m_bWed = TRUE;
      m_bThu = TRUE;
      m_bFri = TRUE;
      m_bSat = TRUE;
   	break;
   case 3:
      m_bSun = TRUE;
      m_bMon = FALSE;
      m_bTue = FALSE;
      m_bWed = FALSE;
      m_bThu = FALSE;
      m_bFri = FALSE;
      m_bSat = TRUE;
   	break;
   case 4:
      m_bSun = FALSE;
      m_bMon = FALSE;
      m_bTue = FALSE;
      m_bWed = FALSE;
      m_bThu = FALSE;
      m_bFri = FALSE;
      m_bSat = FALSE;
      m_bOffHoliday = FALSE;
   }
	
   UpdateData(FALSE);
}

void CSetMCP040SirenTab::OnBtHsave() 
{
	if(!UpdateData(TRUE)) return;

	UpdateData(TRUE);
	MCP040_Alarm_Config *pAlarm = NULL;
	pAlarm = new MCP040_Alarm_Config;
	ZeroMemory(pAlarm, sizeof(MCP040_Alarm_Config));

	pAlarm->Duration = m_nSecond;
	pAlarm->Hour = m_nHour;
	pAlarm->Min = m_nMinute;

	pAlarm->wf.Sunday = m_bSun;
	pAlarm->wf.Monday = m_bMon;
	pAlarm->wf.Tuesday = m_bTue;
	pAlarm->wf.Wednesday = m_bWed;
	pAlarm->wf.Thursday = m_bThu;
	pAlarm->wf.Friday = m_bFri;
	pAlarm->wf.Saturday = m_bSat;
	pAlarm->wf.OffHoliday = m_bOffHoliday;

	pAlarm->aap.b0 = m_bAap0;
	pAlarm->aap.b1 = m_bAap1;
	pAlarm->aap.b2 = m_bAap2;
	pAlarm->aap.b3 = m_bAap3;

	pAlarm->adp.b0 = m_bAdap0;
	pAlarm->adp.b1 = m_bAdap1;
	pAlarm->adp.b2 = m_bAdap2;
	pAlarm->adp.b3 = m_bAdap3;

	pAlarm->output.b0 = m_bOutput0;
	pAlarm->output.b1 = m_bOutput1;
	pAlarm->output.b2 = m_bOutput2;
	pAlarm->output.b3 = m_bOutput3;
	pAlarm->output.b4 = m_bOutput4;
	pAlarm->output.b5 = m_bOutput5;
	pAlarm->output.b6 = m_bOutput6;
	pAlarm->output.b7 = m_bOutput7;

	m_pAlarmList->AddTail(pAlarm);

	//리스트에 추가
	CString strTime, strSecond;
	strTime.Format("%02d:%02d",m_nHour,m_nMinute);
	strSecond.Format("%02d", m_nSecond);
	m_lcAlarm.InsertItem(0, strTime);

	int nIdx = FindItemFromList(strTime);
	m_lcAlarm.SetItemText(nIdx, 1, strSecond);
	m_lcAlarm.SetItemText(nIdx, 2, m_strContent);

}

int CSetMCP040SirenTab::FindItemFromList(CString strFind)
{
   LVFINDINFO	lvfi;
	lvfi.flags = LVFI_STRING;
	lvfi.psz = strFind.GetBuffer(0);
	return m_lcAlarm.FindItem(&lvfi);
}

void CSetMCP040SirenTab::RefreshList()
{
   MCP040_Alarm_Config *pAlarm = NULL;
	CString strTime, strSecond;
   m_lcAlarm.DeleteAllItems();
   
   POSITION pos = m_pAlarmList->GetHeadPosition();
	for(;pos != NULL;)
	{
		pAlarm = (MCP040_Alarm_Config *)m_pAlarmList->GetAt(pos);
		if(pAlarm != NULL)
		{
			//리스트에 추가
			strTime.Format("%02d:%02d",pAlarm->Hour,pAlarm->Min);
			strSecond.Format("%02d", pAlarm->Duration);
			m_lcAlarm.InsertItem(0, strTime);

			int nIdx = FindItemFromList(strTime);
			m_lcAlarm.SetItemText(nIdx, 1, strSecond);
			m_lcAlarm.SetItemText(nIdx, 2, "");
		}
		m_pAlarmList->GetNext(pos);
	}
}

void CSetMCP040SirenTab::RemoveAlarmList()
{
	MCP040_Alarm_Config *pAlarm = NULL;
	for(;m_pAlarmList->GetCount() > 0;)
	{
		pAlarm = (MCP040_Alarm_Config *)m_pAlarmList->RemoveHead();
		delete pAlarm;
	}	
}

void CSetMCP040SirenTab::OnBtHmodify() 
{
	if(!UpdateData(TRUE)) return;

	UpdateData(TRUE);

	MCP040_Alarm_Config *pAlarm = NULL;

	POSITION pos = m_pAlarmList->GetHeadPosition();
	for(;pos != NULL;)
	{
		pAlarm = (MCP040_Alarm_Config *)m_pAlarmList->GetAt(pos);
		if(pAlarm != NULL)
		{
			if(pAlarm->Hour == m_nHour && pAlarm->Min == m_nMinute)
			{
				//데이터 변경
			pAlarm->Duration = m_nSecond;
			pAlarm->Hour = m_nHour;
			pAlarm->Min = m_nMinute;

			pAlarm->wf.Sunday = m_bSun;
			pAlarm->wf.Monday = m_bMon;
			pAlarm->wf.Tuesday = m_bTue;
			pAlarm->wf.Wednesday = m_bWed;
			pAlarm->wf.Thursday = m_bThu;
			pAlarm->wf.Friday = m_bFri;
			pAlarm->wf.Saturday = m_bSat;
			pAlarm->wf.OffHoliday = m_bOffHoliday;
        
		   pAlarm->aap.b0 = m_bAap0;
		   pAlarm->aap.b1 = m_bAap1;
		   pAlarm->aap.b2 = m_bAap2;
		   pAlarm->aap.b3 = m_bAap3;

		   pAlarm->adp.b0 = m_bAdap0;
		   pAlarm->adp.b1 = m_bAdap1;
		   pAlarm->adp.b2 = m_bAdap2;
		   pAlarm->adp.b3 = m_bAdap3;

		   pAlarm->output.b0 = m_bOutput0;
		   pAlarm->output.b1 = m_bOutput1;
		   pAlarm->output.b2 = m_bOutput2;
		   pAlarm->output.b3 = m_bOutput3;
		   pAlarm->output.b4 = m_bOutput4;
		   pAlarm->output.b5 = m_bOutput5;
		   pAlarm->output.b6 = m_bOutput6;
		   pAlarm->output.b7 = m_bOutput7;

			CString strTime, strSecond;
			strTime.Format("%02d:%02d",m_nHour, m_nMinute);
			strSecond.Format("%02d", m_nSecond);
			int nIdx = FindItemFromList(strTime);
			m_lcAlarm.SetItemText(nIdx, 1, strSecond);
			m_lcAlarm.SetItemText(nIdx, 2, m_strContent);
        
				return;
			}
		}
		m_pAlarmList->GetNext(pos);
	}
	
}

void CSetMCP040SirenTab::OnBtHdelete() 
{
	UpdateData(TRUE);
   
   CString strTime;
   int nIdx;
   MCP040_Alarm_Config *pAlarm = NULL;
	
   POSITION pos = m_pAlarmList->GetHeadPosition();
	for(;pos != NULL;)
	{
		pAlarm = (MCP040_Alarm_Config *)m_pAlarmList->GetAt(pos);
		if(pAlarm != NULL)
		{
			if(pAlarm->Hour == m_nHour && pAlarm->Min == m_nMinute)
			{
				strTime.Format("%02d:%02d",pAlarm->Hour, pAlarm->Min);
            nIdx = FindItemFromList(strTime);
            m_lcAlarm.DeleteItem(nIdx);
            
            m_pAlarmList->RemoveAt(pos);
            delete pAlarm;
				return;
			}
		}
		m_pAlarmList->GetNext(pos);
	}
	
}

void CSetMCP040SirenTab::OnBtHload() 
{
	char szFilter[] = "Schedule File(*.sch) |*.sch|";
	CFileDialog OpenDlg( TRUE, NULL, NULL, OFN_HIDEREADONLY | OFN_EXPLORER, szFilter, NULL );
	OpenDlg.m_ofn.lpstrTitle = "Open Binary File";

	if(OpenDlg.DoModal() == IDOK)
	{
		CFile file;
		CString strFilename;
		strFilename = OpenDlg.GetPathName();
		//strFilename.Format("%s\\Alarm.dat", theApp.m_szProgramDir);
		if( !file.Open(strFilename, CFile::modeRead))
			return;

		char szContent[50];
		CString strTime, strSecond;
		int nIdx;

		MCP040_Alarm_Config *pAlarm = NULL;
		int nTotalSize = file.GetLength();
		int nCount = nTotalSize / (sizeof(MCP040_Alarm_Config)+50);

		m_lcAlarm.DeleteAllItems();
		RemoveAlarmList();

		for(int i=0; i<nCount; i++)
		{
		  pAlarm = new MCP040_Alarm_Config;
		  ZeroMemory(pAlarm, sizeof(MCP040_Alarm_Config));
		  file.Read(pAlarm, sizeof(MCP040_Alarm_Config));
		  file.Read(szContent, 50);

		  //PtrList에 추가
		  m_pAlarmList->AddTail(pAlarm);

		  //ListCtrl에 추가
		  strTime.Format("%02d:%02d",pAlarm->Hour,pAlarm->Min);
		  strSecond.Format("%02d", pAlarm->Duration);
		  m_lcAlarm.InsertItem(0, strTime);

		  nIdx = FindItemFromList(strTime);
		  m_lcAlarm.SetItemText(nIdx, 1, strSecond);
		  m_lcAlarm.SetItemText(nIdx, 2, szContent);
		}

		file.Close();
	}
	
}

void CSetMCP040SirenTab::OnBtHfilesave() 
{
	// 리스트 내용을 파일에 저장

	CString sFilter = "Schedule Files (*.sch) |*.sch||";
	CString sName;
	CFileDialog dlgOpen(FALSE, "sch", sName, OFN_HIDEREADONLY | OFN_OVERWRITEPROMPT, (LPCTSTR)sFilter, this );

	if(dlgOpen.DoModal() == IDOK)
	{
		CFile file;
		CString strFilename;
		//strFilename.Format("%s\\Alarm.dat", theApp.m_szProgramDir);
		strFilename = dlgOpen.GetPathName();
		if( !file.Open(strFilename, CFile::modeWrite|CFile::modeCreate) )
			return;

		char szContent[50];
		int nIdx;
		CString strTime, strContent;
		MCP040_Alarm_Config *pAlarm = NULL;

		POSITION pos = m_pAlarmList->GetHeadPosition();
		for(;pos != NULL;)
		{
			pAlarm = (MCP040_Alarm_Config *)m_pAlarmList->GetAt(pos);
			if(pAlarm != NULL)
			{
				// 알람 데이터
			 file.Write(pAlarm, sizeof(MCP040_Alarm_Config));
			 // 구분용 텍스트                  
			 strTime.Format("%02d:%02d",pAlarm->Hour,pAlarm->Min);
			 nIdx = FindItemFromList(strTime);
			 strContent = m_lcAlarm.GetItemText(nIdx, 2);
			 ZeroMemory(szContent, sizeof(szContent));
			 sprintf(szContent, "%s", strContent);
			 file.Write(szContent, 50);
			}
			m_pAlarmList->GetNext(pos);
		}

		file.Close();
	}
}


void CSetMCP040SirenTab::OnItemchangedLcAlarm(NMHDR* pNMHDR, LRESULT* pResult) 
{
	NM_LISTVIEW* pNMListView = (NM_LISTVIEW*)pNMHDR;
	CString strTime;

	if(pNMListView->uNewState == 3)
	{
		int iItem = pNMListView->iItem;
		strTime = m_lcAlarm.GetItemText(iItem, 0);
		m_strContent = m_lcAlarm.GetItemText(iItem, 2);
		GetAlarmInfo(strTime);
	}

	*pResult = 0;
}

void CSetMCP040SirenTab::GetAlarmInfo(CString strTime)
{
   MCP040_Alarm_Config *pAlarm = NULL;
	
   POSITION pos = m_pAlarmList->GetHeadPosition();
	for(;pos != NULL;)
	{
		pAlarm = (MCP040_Alarm_Config *)m_pAlarmList->GetAt(pos);
		if(pAlarm != NULL)
		{
			CString strTemp;
         strTemp.Format("%02d:%02d",pAlarm->Hour, pAlarm->Min);
         if(strTemp.Compare(strTime)==0)
			{
				m_nHour = pAlarm->Hour;
				m_nMinute = pAlarm->Min;
				m_nSecond = pAlarm->Duration;

				m_bSun = pAlarm->wf.Sunday;
				m_bMon = pAlarm->wf.Monday;
				m_bTue = pAlarm->wf.Tuesday;
				m_bWed = pAlarm->wf.Wednesday;
				m_bThu = pAlarm->wf.Thursday;
				m_bFri = pAlarm->wf.Friday;
				m_bSat = pAlarm->wf.Saturday;
				m_bOffHoliday = pAlarm->wf.OffHoliday;
            
			   m_bAap0 = pAlarm->aap.b0;
			   m_bAap1 = pAlarm->aap.b1;
			   m_bAap2 = pAlarm->aap.b2;
			   m_bAap3 = pAlarm->aap.b3;

			   m_bAdap0 = pAlarm->adp.b0;
			   m_bAdap1 = pAlarm->adp.b1;
			   m_bAdap2 = pAlarm->adp.b2;
			   m_bAdap3 = pAlarm->adp.b3;

			   m_bOutput0 = pAlarm->output.b0;
			   m_bOutput1 = pAlarm->output.b1;
			   m_bOutput2 = pAlarm->output.b2;
			   m_bOutput3 = pAlarm->output.b3;
			   m_bOutput4 = pAlarm->output.b4;
			   m_bOutput5 = pAlarm->output.b5;
			   m_bOutput6 = pAlarm->output.b6;
			   m_bOutput7 = pAlarm->output.b7;

				UpdateData(FALSE);
				return;
			}
		}
		m_pAlarmList->GetNext(pos);
	}
}

BOOL CSetMCP040SirenTab::DestroyWindow() 
{
	// TODO: Add your specialized code here and/or call the base class
	RemoveAlarmList();
   delete m_pAlarmList;
   
	return CDialog::DestroyWindow();
}

BOOL CSetMCP040SirenTab::PreTranslateMessage(MSG* pMsg) 
{
	// TODO: Add your specialized code here and/or call the base class
	if(pMsg->message == WM_KEYDOWN)
	{
		if(pMsg->wParam == VK_RETURN) return TRUE;
	}		
	return CDialog::PreTranslateMessage(pMsg);
}
