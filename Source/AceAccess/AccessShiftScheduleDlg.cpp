// AccessShiftScheduleDlg.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "MainFrm.h"
#include "AccessShiftScheduleDlg.h"
#include "ViewWork.h"
#include "SyncTerminalDlg.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CAccessShiftScheduleDlg dialog


CAccessShiftScheduleDlg::CAccessShiftScheduleDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CAccessShiftScheduleDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CAccessShiftScheduleDlg)
	m_sCode = _T("");
	m_sName = _T("");
	m_tBasicDay = COleDateTime::GetCurrentTime();
	m_sHoliCode = _T("");
	m_sHoliShift = _T("");
	m_nSpinCount = -1;
	m_strAccessGroup = _T("");
	//}}AFX_DATA_INIT
	strCode = "";
	fModify = false;
}


void CAccessShiftScheduleDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CAccessShiftScheduleDlg)
	DDX_Control(pDX, IDC_BT_SENDTOTERMINAL, m_btSend);
	DDX_Control(pDX, IDC_BT_SAVE, m_btSave);
	DDX_Control(pDX, IDC_LC_SCHEDULE, m_lcSchedule);
	DDX_Control(pDX, IDC_LC_LIST, m_lcList);
	DDX_Control(pDX, IDC_FR_SET_SCHEDULE, m_frSetSchedule);
	DDX_Control(pDX, IDC_BT_CLOSE, m_btClose);
	DDX_Control(pDX, IDC_BT_DELETE, m_btDelete);
	DDX_Control(pDX, IDC_BT_MODIFY, m_btModify);
	DDX_Control(pDX, IDC_BT_INSERT, m_btInsert);
	DDX_DateTimeCtrl(pDX, IDC_DT_BASIC_DAY, m_tBasicDay);
	DDX_CBIndex(pDX, IDC_CB_SPIN_COUNT, m_nSpinCount);
	DDX_CBString(pDX, IDC_CB_ACCESS_GROUP, m_strAccessGroup);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CAccessShiftScheduleDlg, CDialog)
	//{{AFX_MSG_MAP(CAccessShiftScheduleDlg)
	ON_WM_CTLCOLOR()
	ON_BN_CLICKED(IDC_BT_INSERT, OnBtInsert)
	ON_BN_CLICKED(IDC_BT_MODIFY, OnBtModify)
	ON_BN_CLICKED(IDC_BT_DELETE, OnBtDelete)
	ON_BN_CLICKED(IDC_BT_CLOSE, OnBtClose)
	ON_CBN_SELCHANGE(IDC_CB_SPIN_COUNT, OnSelchangeCbSpinCount)
	ON_NOTIFY(LVN_ITEMCHANGED, IDC_LC_LIST, OnItemchangedLcList)
	ON_NOTIFY(DTN_DATETIMECHANGE, IDC_DT_BASIC_DAY, OnDatetimechangeDtBasicDay)
	ON_BN_CLICKED(IDC_BT_SAVE, OnBtSave)
	ON_BN_CLICKED(IDC_BT_SENDTOTERMINAL, OnBtSendToTerminal)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CAccessShiftScheduleDlg message handlers

BOOL CAccessShiftScheduleDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	m_lcList.SetExtendedStyle(LVS_EX_FULLROWSELECT | LVS_EX_GRIDLINES);
	m_lcList.InsertColumn(1, theApp.multiLang->GetTextItem(TDS_ACCESSGROUP), LVCFMT_CENTER, 75);
	m_lcList.InsertColumn(2, theApp.multiLang->GetTextItem(TDC_STARTDATE), LVCFMT_CENTER, 80);
	m_lcList.InsertColumn(3, theApp.multiLang->GetTextItem(TDC_SPIN_COUNT), LVCFMT_CENTER, 70);
	m_lcList.InsertColumn(4, theApp.multiLang->GetTextItem(TDC_ACCESS_SHIFT_CODE), LVCFMT_LEFT, 300);

	m_lcList.SetRowHeight(16);

	m_lcSchedule.SetExtendedStyle(LVS_EX_FULLROWSELECT | LVS_EX_GRIDLINES);
	m_lcSchedule.InsertColumn(0, theApp.multiLang->GetTextItem(TDS_DATE), LVCFMT_LEFT, 75);
	m_lcSchedule.InsertColumn(1, theApp.multiLang->GetTextItem(TDC_DAYOFWEEK), LVCFMT_CENTER, 40);
	m_lcSchedule.InsertColumn(2, theApp.multiLang->GetTextItem(TDC_ACCESS_SHIFT_CODE), LVCFMT_LEFT, 160);
	m_lcSchedule.InsertColumn(3, theApp.multiLang->GetTextItem(TDC_DIRECT_INPUT), LVCFMT_LEFT, 45);
	m_lcSchedule.SetRowHeight(16);
	m_lcSchedule.p_cbContents = &sc.listAccess;
	m_lcSchedule.nEditLimitText = SIZE_CODE4;
	m_lcSchedule.strDefault.Format("%s : %s", NONE_DEFINED, theApp.multiLang->GetTextItem(TDC_NONE_DEFINE));

	((CDateTimeCtrl*)GetDlgItem(IDC_DT_BASIC_DAY))->SetFormat("yyyy-MM-dd");
	for(int i=1; i<=30; i++)
	{
		CString str;
		str.Format("%d %s", i, theApp.multiLang->GetTextItem(TDC_DATE));
		((CComboBox*)GetDlgItem(IDC_CB_SPIN_COUNT))->AddString(str);
	}
	GetCodeNameToCombo(GetDlgItem(IDC_CB_ACCESS_GROUP), theApp.udb, "cAccessGroup");
	m_strAccessGroup = NONE_DEFINED;

	RefreshControls();
	LoadAccessShiftSchedule();

	UpdateData(FALSE);
	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CAccessShiftScheduleDlg::RefreshControls()
{
	// Title 변경
	SetWindowText(theApp.multiLang->GetTextItem(TDS_GROUP_SHIFT_SETTINS));

	// Text 변경
	GetDlgItem(IDC_BT_INSERT)->SetWindowText(theApp.multiLang->GetTextItem(TDM_ADD));
	GetDlgItem(IDC_BT_MODIFY)->SetWindowText(theApp.multiLang->GetTextItem(TDM_MODIFY));
	GetDlgItem(IDC_BT_DELETE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_DELETE));
	GetDlgItem(IDC_BT_SAVE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_SAVE));	
	GetDlgItem(IDC_BT_CLOSE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_CLOSE));	
	GetDlgItem(IDC_BT_SENDTOTERMINAL)->SetWindowText(theApp.multiLang->GetTextItem(TDC_SENDTOTERMINAL));

	GetDlgItem(IDC_ST_BASIC_DAY)->SetWindowText(theApp.multiLang->GetTextItem(TDC_STARTDATE));
	GetDlgItem(IDC_ST_SPIN_COUNT)->SetWindowText(theApp.multiLang->GetTextItem(TDC_SPIN_COUNT));
	GetDlgItem(IDC_ST_ACCESS_GROUP)->SetWindowText(theApp.multiLang->GetTextItem(TDC_SET_ACCESS_GROUP));

	// 버턴 변경
	m_btInsert.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btModify.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btDelete.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btSave.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btClose.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btSend.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
	
	// Frame 변경
	GetDlgItem(IDC_FR_SET_SCHEDULE)->SetWindowText(theApp.multiLang->GetTextItem(TDC_ACCESS_SHIFT_SCHEDULE));
	m_frSetSchedule.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE)
		.SetBackgroundColor(BACKCOLOR).SetBorderColor(FRAMEBORDER);
}

bool CAccessShiftScheduleDlg::LoadAccessShiftSchedule()
{
	bool bResult = true;
	CString	str;
	BYTE retVal = theApp.udb.dbFetchRead("tAccessShiftSchedule", 4, "",
					"C_AccessGroup", COL_CHAR, d_AccessGroup, sizeof d_AccessGroup, &l_AccessGroup,
					"C_BasicDate", COL_CHAR, d_BasicDate, sizeof d_BasicDate, &l_BasicDate,
					"L_SpinDays", COL_LONG, &d_SpinDays, sizeof d_SpinDays, &l_SpinDays,
					"C_ShiftCode", COL_VCHAR, d_ShiftCode, sizeof d_ShiftCode, &l_ShiftCode);
	int nItem = 0;
	CString strTemp;
	int idx;
	while(retVal == RSP_OK)
	{
		retVal = theApp.udb.dbFetchGet();
		if(retVal == RSP_OK)
		{
			m_lcList.InsertItem(nItem, d_AccessGroup);
			str.Format("%.4s-%.2s-%.2s", &d_BasicDate[0], &d_BasicDate[4], &d_BasicDate[6]);
			m_lcList.SetItemText(nItem, 1, str);
			str.Format("%d %s", d_SpinDays, theApp.multiLang->GetTextItem(TDC_DATE));
			m_lcList.SetItemText(nItem, 2, str);
			// Shift Code 나열
			str = "";
			for(idx=0; idx < d_SpinDays; idx++)
			{
				strTemp.Format("%.4s,", &d_ShiftCode[idx*4]);
				str += strTemp;
			}
			m_lcList.SetItemText(nItem, 3, str);
			nItem++;
		}
	}
	if(retVal == RSP_ERROR)
	{
		theApp.udb.ErrorMessage("[R:tAccessShiftSchedule] Fail to get Access Shift Schedule.!!!");
		bResult = false;
	}
	theApp.udb.dbFetchEnd();

	m_lcList.SortTextItems(1, TRUE);

	strcpy(d_ShiftCode, "");

	m_strAccessGroup = NONE_DEFINED;
	m_nSpinCount = 6;  // 7일 기본으로 설정
	UpdateData(FALSE);
	OnSelchangeCbSpinCount();
	return bResult;
}

void CAccessShiftScheduleDlg::OnBtInsert() 
{
	UpdateData(TRUE);

	// 기존 코드 체크
	CString	strCode;
	strCode = m_strAccessGroup.Left(SIZE_CODE4);
	if(strCode == NONE_DEFINED)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_SELECT_ACCESS_GROUP));
		GetDlgItem(IDC_CB_ACCESS_GROUP)->SetFocus();
		return;
	}

	LVFINDINFO	lvfi;
	lvfi.flags = LVFI_STRING;
	lvfi.psz = strCode.GetBuffer(0);
	int nItem = m_lcList.FindItem(&lvfi);
	if(nItem >= 0) // Exist
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_EXIST_SHIFT_SCHEDULE));
		SetFocusEdit(GetDlgItem(IDC_CB_ACCESS_GROUP));
		return;
	}
	if(!GetAccessShiftScheduleData()) return;

	CString str;
	m_lcList.InsertItem(0, strCode);
	str.Format("%04d-%02d-%02d", m_tBasicDay.GetYear(), m_tBasicDay.GetMonth(), m_tBasicDay.GetDay());
	m_lcList.SetItemText(0, 1, str);
	str.Format("%d %s", m_nSpinCount + 1, theApp.multiLang->GetTextItem(TDC_DATE));
	m_lcList.SetItemText(0, 2, str);
	m_lcList.SetItemText(0, 3, d_ShiftCode);
	m_lcList.SortTextItems(0, TRUE);

	fModify = true;
}

void CAccessShiftScheduleDlg::OnBtModify() 
{
	UpdateData(TRUE);

	// 기존 코드 체크
	strCode = m_strAccessGroup.Left(SIZE_CODE4);
	if(strCode == NONE_DEFINED)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_SELECT_ACCESS_GROUP));
		GetDlgItem(IDC_CB_ACCESS_GROUP)->SetFocus();
		return;
	}
	LVFINDINFO	lvfi;
	lvfi.flags = LVFI_STRING;
	lvfi.psz = strCode.GetBuffer(0);
	int nItem = m_lcList.FindItem(&lvfi);
	if(nItem < 0) // No Exist
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_NONE_SHIFT_SCHEDULE));
		SetFocusEdit(GetDlgItem(IDC_CB_ACCESS_GROUP));
		return;
	}
	
	if(!GetAccessShiftScheduleData()) return;

	CString str;
	str.Format("%04d-%02d-%02d", m_tBasicDay.GetYear(), m_tBasicDay.GetMonth(), m_tBasicDay.GetDay());
	m_lcList.SetItemText(nItem, 1, str);
	str.Format("%d %s", m_nSpinCount + 1, theApp.multiLang->GetTextItem(TDC_DATE));
	m_lcList.SetItemText(nItem, 2, str);
	m_lcList.SetItemText(nItem, 3, d_ShiftCode);

	fModify = true;
}

void CAccessShiftScheduleDlg::OnBtDelete() 
{
	UpdateData(TRUE);

	strCode = m_strAccessGroup.Left(SIZE_CODE4);
	if(strCode == NONE_DEFINED)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_SELECT_ACCESS_GROUP));
		GetDlgItem(IDC_CB_ACCESS_GROUP)->SetFocus();
		return;
	}
	LVFINDINFO	lvfi;
	lvfi.flags = LVFI_STRING;
	lvfi.psz = strCode.GetBuffer(0);
	int nItem = m_lcList.FindItem(&lvfi);
	if(nItem < 0) // None
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_NONE_SHIFT_SCHEDULE));
		SetFocusEdit(GetDlgItem(IDC_CB_ACCESS_GROUP));
		return;
	}

	if(AfxMessageBox(theApp.multiLang->GetTextItem(TDS_CONF_DELETE), MB_OKCANCEL) == IDCANCEL) return;

	m_lcList.DeleteItem(nItem);
	fModify = true;
}

void CAccessShiftScheduleDlg::OnBtSave()
{
	if(SaveAccessShiftSchedule())
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_DONE_PROCESS));
	}
	else
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_PROCESS));
	}
	return;
}

bool CAccessShiftScheduleDlg::SaveAccessShiftSchedule()
{
	UpdateData(TRUE);

	bool bResult = true;
	// 기존 DB 내용 삭제
	BYTE retVal = theApp.udb.dbExecuteQuery("delete from tAccessShiftSchedule");
	if(retVal != RSP_OK)
	{
		theApp.udb.ErrorMessage("[D:tAccessShiftSchedule] Fail to Save Access Shift Schedule.!!!");
		bResult = false;
		return bResult;
	}

	// 전체 내용 DB 저장
	theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_OFF);
	
	CString str;
	CString strTemp;
	int idx;
	int nCount = m_lcList.GetItemCount();
	for(int nItem=0; nItem < nCount; nItem++)
	{
		str = m_lcList.GetItemText(nItem, 0); // Access Group
		l_AccessGroup = sprintf(d_AccessGroup, "%s", str);
		str = m_lcList.GetItemText(nItem, 1); // Basic Date
		l_BasicDate = sprintf(d_BasicDate, "%s%s%s", str.Mid(0, 4), str.Mid(5,2), str.Mid(8, 2));
		str = m_lcList.GetItemText(nItem, 2); // Spin days
		d_SpinDays = atol(str); l_SpinDays = sizeof(LONG);
		str = m_lcList.GetItemText(nItem, 3); // ShiftCode
		strTemp = "";
		for(idx=0; idx < d_SpinDays; idx++)
		{
			strTemp += str.Mid(idx*5, 4);
		}
		l_ShiftCode = sprintf(d_ShiftCode, "%s", strTemp);

		retVal = theApp.udb.dbRecordWrite("tAccessShiftSchedule", 4,
					"C_AccessGroup", COL_CHAR, d_AccessGroup, l_AccessGroup,
					"C_BasicDate", COL_CHAR, d_BasicDate, l_BasicDate,
					"L_SpinDays", COL_LONG, &d_SpinDays, l_SpinDays,
					"C_ShiftCode", COL_VCHAR, d_ShiftCode, l_ShiftCode);
		if(retVal != RSP_OK)
		{
			theApp.udb.ErrorMessage("[W:tAccessShiftSchedule] Fail to Save Access Shift Schedule.!!!");
			bResult = false;
			break;
		}
	}

	if(bResult == true)
	{
		theApp.udb.dbExecuteTransact(SQL_COMMIT);
		theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_ON);
		DBSaveAuditServerLog(sc.logon.uid, JOB_CLASS_ACCESS_GROUP_SHIFT, JOB_PROC_MODIFY, "", 0);
		BroadcastClientModify(JOB_CLASS_ACCESS_GROUP_SHIFT, JOB_PROC_MODIFY, "", 0, 0);
		fModify = false;
	}
	else
	{
		theApp.udb.dbExecuteTransact(SQL_ROLLBACK);
		theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_ON);
	}
	return bResult;
}

void CAccessShiftScheduleDlg::OnBtClose() 
{
	CDialog::OnCancel();
}

bool CAccessShiftScheduleDlg::GetAccessShiftScheduleData()
{
	CString	str;

	d_SpinDays = m_nSpinCount + 1;
	// 근무 Shift 얻기 (먼저 직접 입력 항목 체크함)
	CString	dayShiftCode;

	// 직접 입력부 체크
	int nItem;
	int nCount = m_lcSchedule.GetItemCount();
	for(nItem=0; nItem < nCount; nItem++) 
	{
		str = m_lcSchedule.GetItemText(nItem, 3);
		if(!str.IsEmpty()) // 직접 입력 있음
		{
			if(!IsRightCode(str, SIZE_CODE4)) // 출입 그룹 코드 체크
			{
				AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_ACCESS_GROUP));
				m_lcSchedule.SetItemState(nItem, LVIS_SELECTED | LVIS_FOCUSED, LVIS_SELECTED | LVIS_FOCUSED);
				GetDlgItem(IDC_LC_SCHEDULE)->SetFocus();
				return false;
			}
			// 직접입력 리스트에 적용
			dayShiftCode = GetCodeNameString(sc.listAccess, str);
			if(dayShiftCode == "")
			{
				AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_ACCESS_GROUP));
				m_lcSchedule.SetItemState(nItem, LVIS_SELECTED | LVIS_FOCUSED, LVIS_SELECTED | LVIS_FOCUSED);
				GetDlgItem(IDC_LC_SCHEDULE)->SetFocus();
				return false;
			}
			m_lcSchedule.SetItemText(nItem, 2, dayShiftCode);
			m_lcSchedule.SetItemText(nItem, 3, "");
		}
	}

	// 리스트의 코드 생성
	strcpy(d_ShiftCode, "");
	for(nItem=0; nItem < nCount; nItem++) 
	{
		str = m_lcSchedule.GetItemText(nItem, 2);
		if(str.GetLength() < SIZE_CODE4 || str.Left(SIZE_CODE4) == NONE_DEFINED)
		{
			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_ACCESS_GROUP));
			m_lcSchedule.SetItemState(nItem, LVIS_SELECTED | LVIS_FOCUSED, LVIS_SELECTED | LVIS_FOCUSED);
			GetDlgItem(IDC_LC_SCHEDULE)->SetFocus();
			return false;
		}
		strcat(d_ShiftCode, str.Left(SIZE_CODE4));
		strcat(d_ShiftCode, ",");
	}
	return true;
}

HBRUSH CAccessShiftScheduleDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

void CAccessShiftScheduleDlg::OnItemchangedLcList(NMHDR* pNMHDR, LRESULT* pResult) 
{
	NM_LISTVIEW* pNMListView = (NM_LISTVIEW*)pNMHDR;
	if(pNMListView->uNewState == 3)
	{
		int	nItem = pNMListView->iItem;

		CString str;
		CString	strTemp;

		str = m_lcList.GetItemText(nItem, 0); // Access Group
		m_strAccessGroup = str;
		str = m_lcList.GetItemText(nItem, 1); // Basic Date
		m_tBasicDay.SetDate(atol(str.Mid(0, 4)), atol(str.Mid(5,2)), atol(str.Mid(8,2)));
		str = m_lcList.GetItemText(nItem, 2); // Spin days
		d_SpinDays = atol(str);
		m_nSpinCount = d_SpinDays - 1;
		str = m_lcList.GetItemText(nItem, 3); // ShiftCode
		strTemp = "";
		for(int idx=0; idx < d_SpinDays; idx++)
		{
			strTemp += str.Mid(idx*5, 4);
		}
		sprintf(d_ShiftCode, "%s", strTemp);

		UpdateData(FALSE);
		OnSelchangeCbSpinCount();
	}
	*pResult = 0;
}

void CAccessShiftScheduleDlg::OnSelchangeCbSpinCount()
{
	UpdateData(TRUE);
	// 모두 삭제하고 갯수 만큼 셋팅
	m_lcSchedule.DeleteAllItems();

	COleDateTime	tDay = m_tBasicDay;
	COleDateTimeSpan tSpan(1, 0, 0, 0);  // 하루 증가
	
	char shiftCode[5] = {0x00,};
	long shiftLen = strlen(d_ShiftCode);
	CString str;

	for(int i=0; i<m_nSpinCount+1; i++)
	{
		str.Format("%04d-%02d-%02d", tDay.GetYear(), tDay.GetMonth(), tDay.GetDay());
		m_lcSchedule.InsertItem(i, str);
		str = sc.yoil[tDay.GetDayOfWeek()-1];
		m_lcSchedule.SetItemText(i, 1, str);
		
		// 기존 근무코드 있으면 넣어주고 없으면 미지정으로
		if((i*4) < shiftLen)
		{
			strncpy(shiftCode, &d_ShiftCode[i*4], 4);
			str = GetCodeNameString(sc.listAccess, shiftCode);
			if(str == "") str.Format("%s : %s", NONE_DEFINED, theApp.multiLang->GetTextItem(TDC_NONE_DEFINE));
		}
		else
		{
			str.Format("%s : %s", NONE_DEFINED, theApp.multiLang->GetTextItem(TDC_NONE_DEFINE));
		}
		m_lcSchedule.SetItemText(i, 2, str);
		
		tDay += tSpan;
	}
	UpdateData(FALSE);
}

void CAccessShiftScheduleDlg::OnDatetimechangeDtBasicDay(NMHDR* pNMHDR, LRESULT* pResult) 
{
	COleDateTime	tDay = m_tBasicDay;
	UpdateData(TRUE);
	if(tDay != m_tBasicDay)
	{
		// 날짜만 다시 셋팅
		CString	str;
		COleDateTimeSpan tSpan(1, 0, 0, 0);  // 하루 증가
		tDay = m_tBasicDay;
		int nCount = m_lcSchedule.GetItemCount();
		for(int i=0; i<nCount; i++)
		{
			str.Format("%04d/%02d/%02d", tDay.GetYear(), tDay.GetMonth(), tDay.GetDay());
			m_lcSchedule.SetItemText(i, 0, str);
			str = sc.yoil[tDay.GetDayOfWeek()-1];
			m_lcSchedule.SetItemText(i, 1, str);
			
			tDay += tSpan;
		}
	}
	*pResult = 0;
}

void CAccessShiftScheduleDlg::OnBtSendToTerminal() 
{
	if(fModify)
	{
		if(!SaveAccessShiftSchedule()) return;
	}
	// TODO: Add your control notification handler code here
	BYTE	pData[65000];
	memset(pData, 0x00, sizeof pData);

	long	idx = 0;

	TIME_INFO ti;

	CString str, strTemp;
	int jjj;
	int nCount = m_lcList.GetItemCount();
	for(int nItem=0; nItem < nCount; nItem++)
	{
		str = m_lcList.GetItemText(nItem, 0); // Access Group
		sprintf(d_AccessGroup, "%s", str);
		memcpy(&pData[idx], d_AccessGroup, 4);		idx+= 4;
		str = m_lcList.GetItemText(nItem, 1); // Basic Date
		ti.year = atol(str.Mid(0, 4));
		ti.mon = atol(str.Mid(5,2));
		ti.day = atol(str.Mid(8,2));
		memcpy(&pData[idx], &ti.year, 2);		idx+= 2;
		memcpy(&pData[idx], &ti.mon, 1);		idx+= 1;
		memcpy(&pData[idx], &ti.day, 1);		idx+= 1;
		
		str = m_lcList.GetItemText(nItem, 2); 
		d_SpinDays = atol(str);
		pData[idx] = d_SpinDays;				idx+= 1; // Spin Days
												idx += 3; // Dummay
		str = m_lcList.GetItemText(nItem, 3); // ShiftCode
		strTemp = "";
		for(jjj=0; jjj < d_SpinDays; jjj++)
		{
			strTemp += str.Mid(jjj*5, 4);
		}
		l_ShiftCode = sprintf(d_ShiftCode, "%s", strTemp);
		memcpy(&pData[idx], d_ShiftCode, 4*d_SpinDays); idx+= (4*d_SpinDays);
	}

	CSyncTerminalDlg dlg;
	dlg.m_pListView = NULL;
	dlg.m_SendType = CMD_SEND_ACCESS_SCHEDULE;
	dlg.m_nShiftCount = nCount;
	dlg.m_ClientID = sc.cid;
	dlg.m_ProcessCount = 0;
	dlg.m_pSynchData = pData;
	dlg.m_nSynchLen = idx;
	dlg.DoModal();
}
