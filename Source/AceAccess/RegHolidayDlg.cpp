// RegHolidayDlg.cpp : implementation file
//

#include "stdafx.h"
#include APP_HEADER_FILE
#include "RegHolidayDlg.h"
#include "MainFrm.h"
#include "../Common/UCMultiLang/UCMultiLang.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CRegHolidayDlg dialog

void CRegHolidayDlg::RefreshControls()
{
	// Title 변경
	SetWindowText(theApp.multiLang->GetTextItem(TDS_HOLIDAY_INFO));

	// Text 변경
	GetDlgItem(IDC_ST_CODE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_CODE));
	GetDlgItem(IDC_ST_NAME)->SetWindowText(theApp.multiLang->GetTextItem(TDS_NAME));
	GetDlgItem(IDC_BT_REGIST)->SetWindowText(theApp.multiLang->GetTextItem(TDM_REGIST));
	GetDlgItem(IDC_BT_MODIFY)->SetWindowText(theApp.multiLang->GetTextItem(TDM_MODIFY));
	GetDlgItem(IDC_BT_DELETE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_DELETE));
	GetDlgItem(IDC_BT_CLOSE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_CLOSE));
	GetDlgItem(IDC_BT_ADDDATE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_ADD));
	GetDlgItem(IDC_BT_MODIFYDATE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_MODIFY));
	GetDlgItem(IDC_BT_DELDATE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_DELETE));
	GetDlgItem(IDC_ST_SETDATE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_DATE));
	GetDlgItem(IDC_ST_DATENAME)->SetWindowText(theApp.multiLang->GetTextItem(TDS_NAME));
	
	// Frame 변경
	GetDlgItem(IDC_FR_INPUTINFO)->SetWindowText(theApp.multiLang->GetTextItem(TDS_INPUTINFO));
	GetDlgItem(IDC_FR_HOLIDAY_ADDDEL)->SetWindowText(theApp.multiLang->GetTextItem(TDS_HOLIDAY));	

	/*
	m_frInputInfo.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE)
		.SetBackgroundColor(BACKCOLOR).SetBorderColor(FRAMEBORDER);
	*/

	// 버턴 변경
	m_btnRegist.Attach(IDC_BT_REGIST, this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btnModify.Attach(IDC_BT_MODIFY, this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btnDelete.Attach(IDC_BT_DELETE, this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btnClose.Attach(IDC_BT_CLOSE, this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btnAddDate.Attach(IDC_BT_ADDDATE, this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btnDelDate.Attach(IDC_BT_DELDATE, this, BUTTONCOLOR, BLACK, DKGRAY);
}

CRegHolidayDlg::CRegHolidayDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CRegHolidayDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CRegHolidayDlg)
	m_name = _T("");
	m_date = COleDateTime::GetCurrentTime();
	m_datename = _T("");
	m_code = _T("");
	//}}AFX_DATA_INIT
}


void CRegHolidayDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CRegHolidayDlg)
	DDX_Control(pDX, IDC_LC_DAY, m_lcday);
	DDX_Control(pDX, IDC_LC_LIST, m_lclist);
	DDX_Text(pDX, IDC_ED_NAME, m_name);
	DDX_DateTimeCtrl(pDX, IDC_DT_DATE, m_date);
	DDX_Text(pDX, IDC_ED_DATENAME, m_datename);
	DDX_Text(pDX, IDC_ED_CODE, m_code);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CRegHolidayDlg, CDialog)
	//{{AFX_MSG_MAP(CRegHolidayDlg)
	ON_BN_CLICKED(IDC_BT_REGIST, OnBtRegist)
	ON_BN_CLICKED(IDC_BT_CLOSE, OnBtClose)
	ON_BN_CLICKED(IDC_BT_DELETE, OnBtDelete)
	ON_BN_CLICKED(IDC_BT_ADDDATE, OnBtAddDate)
	ON_BN_CLICKED(IDC_BT_DELDATE, OnBtDelDate)
	ON_BN_CLICKED(IDC_BT_MODIFY, OnBtModify)
	ON_NOTIFY(LVN_ITEMCHANGED, IDC_LC_LIST, OnItemchangedLcList)
	ON_NOTIFY(LVN_ITEMCHANGED, IDC_LC_DAY, OnItemchangedLcDay)
	ON_WM_CTLCOLOR()
	ON_BN_CLICKED(IDC_BT_MODIFYDATE, OnBtModifydate)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CRegHolidayDlg message handlers

BOOL CRegHolidayDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();

	RefreshControls();

	((CEdit*)GetDlgItem(IDC_ED_CODE))->SetLimitText(SIZE_CODE4);
	((CEdit*)GetDlgItem(IDC_ED_NAME))->SetLimitText(SIZE_NAME);
	((CEdit*)GetDlgItem(IDC_ED_DATENAME))->SetLimitText(SIZE_NAME);

	((CDateTimeCtrl*)GetDlgItem(IDC_DT_DATE))->SetFormat(theApp.multiLang->GetTextItem(TDF_SET_DTYYMMDD1));
	m_date = COleDateTime::GetCurrentTime();

	m_lclist.SetExtendedStyle(LVS_EX_FULLROWSELECT | LVS_EX_GRIDLINES);
	m_lclist.InsertColumn(0, theApp.multiLang->GetTextItem(TDS_CODE), LVCFMT_CENTER, 65);
	m_lclist.InsertColumn(1, theApp.multiLang->GetTextItem(TDS_NAME), LVCFMT_LEFT, 125);

	m_lcday.SetExtendedStyle(LVS_EX_FULLROWSELECT | LVS_EX_GRIDLINES);
	m_lcday.InsertColumn(0, theApp.multiLang->GetTextItem(TDS_DATE), LVCFMT_CENTER, 75);
	m_lcday.InsertColumn(1, theApp.multiLang->GetTextItem(TDS_NAME), LVCFMT_LEFT, 110);

	RefreshData();

	UpdateData(FALSE);
	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CRegHolidayDlg::RefreshData()
{
	SetCodeNameToList(GetDlgItem(IDC_LC_LIST), sc.listHoliday);
	m_lclist.DeleteItem(0); 	// 기본코드 삭제
}

void CRegHolidayDlg::OnBtClose() 
{
	CDialog::OnCancel();
}

void CRegHolidayDlg::OnBtRegist() 
{
	UpdateData(TRUE);

	BYTE retVal;

	if (!CheckValidInput(JOB_PROC_INSERT)) return;

	LVFINDINFO	lvfi;
	lvfi.flags = LVFI_STRING;
	lvfi.psz = m_code.GetBuffer(0);
	int iItem = m_lclist.FindItem(&lvfi);
	if(iItem >= 0) // Exist
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_EXIST_CODE));
		return;
	}

	// 공휴일 날짜 저장
	char	str[10], sHoliday[5], sDayName[31];
	long	lHolidayLen=0, lDayNameLen=0;
	long	lCodeLen = m_code.GetLength();
	retVal = theApp.udb.dbFetchWrite("iHoliday", 3,
			"C_Code", COL_VCHAR, m_code.GetBuffer(0), 5, &lCodeLen,
			"C_Holiday", COL_VCHAR, sHoliday, 5, &lHolidayLen,
			"C_DayName", COL_VCHAR, sDayName, 31, &lDayNameLen);

	for(int i=0; i<m_lcday.GetItemCount(); i++)
	{
		m_lcday.GetItemText(i, 0, str, sizeof(str));
		lHolidayLen = sprintf(sHoliday, "%.2s%.2s", &str[0], &str[3]);
		lDayNameLen = m_lcday.GetItemText(i, 1, sDayName, sizeof(sDayName));

		retVal = theApp.udb.dbFetchPut();
	}

	retVal = theApp.udb.dbFetchEnd();

	// 공휴일 코드 저장
	retVal = theApp.udb.dbRecordWrite("cHoliday", 2,
			"c_code", COL_VCHAR, m_code.GetBuffer(0), m_code.GetLength(),
			"c_name", COL_VCHAR, m_name.GetBuffer(0), m_name.GetLength());

	if(retVal == RSP_OK)
	{
		m_lclist.InsertItem(0, m_code);
		m_lclist.SetItemText(0, 1, m_name);

		InsertCodeNameList(sc.listHoliday, m_code, m_name);
		DBSaveAuditServerLog(sc.logon.uid, JOB_CLASS_HOLIDAY, JOB_PROC_INSERT, m_code);
		((CMainFrame*)AfxGetMainWnd())->UpdateRegistCode(JOB_CLASS_HOLIDAY, JOB_PROC_INSERT, m_code);
		BroadcastClientModify(JOB_CLASS_HOLIDAY, JOB_PROC_INSERT, m_code, 0, 0);
	}
	else
	{
		theApp.udb.ErrorMessage("[W:cHoliday] Fail to Regist Holiday");
		return;
	}

	m_lclist.SortTextItems(0, TRUE);
	
	BroadcastClientModify(JOB_CLASS_HOLIDAY, JOB_PROC_INSERT, m_code, 0, 0);
}

void CRegHolidayDlg::OnBtModify() 
{
	UpdateData(TRUE);

	LVFINDINFO	lvfi;
	lvfi.flags = LVFI_STRING;
	lvfi.psz = m_code.GetBuffer(0);
	int iItem = m_lclist.FindItem(&lvfi);
	if(iItem < 0) // None
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_NONE_CODE));
		return;
	}

	if (!CheckValidInput(JOB_PROC_MODIFY)) return;

	BYTE	retVal;
	long	lCodeLen = m_code.GetLength();
	// 해당 공휴일 날짜 모두 삭제후 공휴일 날짜 저장
	char	q[1024];
	sprintf(q, "delete from iHoliday where c_code = '%s'", m_code);
	retVal = theApp.udb.dbExecuteQuery(q);
	if(retVal != RSP_OK)
	{
		theApp.udb.ErrorMessage("[D:iHoliday] Fail to Modify Holiday");
		return;
	}
	char	str[10], sHoliday[5], sDayName[31];
	long	lHolidayLen=0, lDayNameLen=0;
	
	retVal = theApp.udb.dbFetchWrite("iHoliday", 3,
			"C_Code", COL_VCHAR, m_code.GetBuffer(0), 5, &lCodeLen,
			"C_Holiday", COL_VCHAR, sHoliday, 5, &lHolidayLen,
			"C_DayName", COL_VCHAR, sDayName, 31, &lDayNameLen);

	for(int i=0; i<m_lcday.GetItemCount(); i++)
	{
		m_lcday.GetItemText(i, 0, str, sizeof(str));
		lHolidayLen = sprintf(sHoliday, "%.2s%.2s", &str[0], &str[3]);
		lDayNameLen = m_lcday.GetItemText(i, 1, sDayName, sizeof(sDayName));

		retVal = theApp.udb.dbFetchPut();
	}

	retVal = theApp.udb.dbFetchEnd();

	// 공휴일 코드 저장
	sprintf(q, "where c_code = '%s'", m_code);
	retVal = theApp.udb.dbRecordUpdate("cHoliday", 1, q,
			"c_name", COL_VCHAR, m_name.GetBuffer(0), m_name.GetLength());
	if(retVal == RSP_OK)
	{
		m_lclist.SetItemText(iItem, 1, m_name);
		stCodeName *pCN = FindCodeNameWithCode(sc.listHoliday, m_code);
		strcpy(pCN->name, m_name);
		DBSaveAuditServerLog(sc.logon.uid, JOB_CLASS_HOLIDAY, JOB_PROC_MODIFY, m_code);
		((CMainFrame*)AfxGetMainWnd())->UpdateRegistCode(JOB_CLASS_HOLIDAY, JOB_PROC_MODIFY, m_code);
		BroadcastClientModify(JOB_CLASS_HOLIDAY, JOB_PROC_MODIFY, m_code, 0, 0);
	}
	else
	{
		theApp.udb.ErrorMessage("[U:cHoliday] Fail to Modify Holiday");
		return;
	}

//	BroadcastClientModify(JOB_CLASS_HOLIDAY, JOB_PROC_MODIFY, m_code, 0, 0);
}

void CRegHolidayDlg::OnBtDelete() 
{
	UpdateData(TRUE);

	LVFINDINFO	lvfi;
	lvfi.flags = LVFI_STRING;
	lvfi.psz = m_code.GetBuffer(0);
	int iItem = m_lclist.FindItem(&lvfi);
	if(iItem < 0) // None
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_NONE_CODE));
		return;
	}
	
	if(AfxMessageBox(theApp.multiLang->GetTextItem(TDS_CONF_DELETE), MB_OKCANCEL) == IDCANCEL) return;

	BYTE	retVal;
	CString	str;
	
	// 연관된 모든 테이블의 공휴일 코드 초기화

	// iHoliday 테이블 해당 콩휴일 삭제
	str.Format("where C_Code = '%s'", m_code);
	retVal = theApp.udb.dbRecordDelete("iHoliday", str);
	if(retVal != RSP_OK)
	{
		theApp.udb.ErrorMessage("[D:iHoliday] Fail to Delete Holiday");
		return;
	}

	// cHoliday 테이블 실제 코드 삭제
	//str.Format("C_Code = '%s'", m_code);
	retVal = theApp.udb.dbRecordDelete("cHoliday", str);
	if(retVal == RSP_OK)
	{
		m_lclist.DeleteItem(iItem);
		DeleteCodeNameWithCode(sc.listHoliday, m_code);
		DBSaveAuditServerLog(sc.logon.uid, JOB_CLASS_HOLIDAY, JOB_PROC_DELETE, m_code);
		((CMainFrame*)AfxGetMainWnd())->UpdateRegistCode(JOB_CLASS_HOLIDAY, JOB_PROC_DELETE, m_code);
		BroadcastClientModify(JOB_CLASS_HOLIDAY, JOB_PROC_DELETE, m_code, 0, 0);
	}
	else
	{
		theApp.udb.ErrorMessage("[D:cHoliday] Fail to Delete Holiday");
		return;
	}

//	BroadcastClientModify(JOB_CLASS_HOLIDAY, JOB_PROC_DELETE, m_code, 0, 0);
}

void CRegHolidayDlg::OnBtAddDate() 
{
	UpdateData(TRUE);

	if(m_datename.IsEmpty())
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_DATENAME));
		return;
	}
	// 최대 32개 까지만 등록 받음
	if(m_lcday.GetItemCount() > MAX_HOLIDAYS)
	{
		CString str;
		str.Format(theApp.multiLang->GetTextItem(TDF_OVERCOUNT_HOLIDAYS), MAX_HOLIDAYS);
		AfxMessageBox(str);
		return;
	}

	char str[50];
	sprintf(str, theApp.multiLang->GetTextItem(TDF_FMT_DTMMDD0), m_date.GetMonth(), m_date.GetDay());

	LVFINDINFO	lvfi;
	lvfi.flags = LVFI_STRING;
	lvfi.psz = str;
	if(m_lcday.FindItem(&lvfi) < 0) // None
	{
		m_lcday.InsertItem(0, str);
		m_lcday.SetItemText(0, 1, m_datename);
	}
	else
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_EXIST_DATE));
		return;
	}

	m_lcday.SortTextItems(0, TRUE);
}

void CRegHolidayDlg::OnBtDelDate() 
{
	UpdateData(TRUE);

	char	str[10];
	sprintf(str, theApp.multiLang->GetTextItem(TDF_FMT_DTMMDD0), m_date.GetMonth(), m_date.GetDay());

	int		iItem;
	LVFINDINFO	lvfi;
	lvfi.flags = LVFI_STRING;
	lvfi.psz = str;
	iItem = m_lcday.FindItem(&lvfi);
	if(iItem < 0) // None
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_NONE_DATE));
		return;
	}
	m_lcday.DeleteItem(iItem);
}

void CRegHolidayDlg::OnItemchangedLcList(NMHDR* pNMHDR, LRESULT* pResult) 
{
	NM_LISTVIEW* pNMListView = (NM_LISTVIEW*)pNMHDR;
	if(pNMListView->uNewState == 3)
	{
		int	iItem = pNMListView->iItem;
		m_code = m_lclist.GetItemText(iItem, 0);
		m_name = m_lclist.GetItemText(iItem, 1);

		// 등록된 공휴일 날짜 불러서 리스트에 쳐박자
		m_lcday.DeleteAllItems();
		CString	str;
		char	holiday[10], dayname[31];
		long	len;

		str.Format("where c_code = '%s' order by c_holiday desc", m_code);
		BYTE retVal = theApp.udb.dbFetchRead("iHoliday", 2, str,
			"C_Holiday", COL_VCHAR, holiday, sizeof holiday, &len,
			"C_DayName", COL_VCHAR, dayname, sizeof dayname, &len);
		while(retVal == RSP_OK)
		{
			retVal = theApp.udb.dbFetchGet();
			if(retVal == RSP_OK)
			{
				str.Format(theApp.multiLang->GetTextItem(TDF_FMT_DTMMDD1), &holiday[0], &holiday[2]);
				m_lcday.InsertItem(0, str);
				m_lcday.SetItemText(0, 1, dayname);
			}
		}

		theApp.udb.dbFetchEnd();
		// Clear Day Area
		m_date = COleDateTime::GetCurrentTime();
		m_datename = "";
		UpdateData(FALSE);
	}
	*pResult = 0;
}

void CRegHolidayDlg::OnItemchangedLcDay(NMHDR* pNMHDR, LRESULT* pResult) 
{
	NM_LISTVIEW* pNMListView = (NM_LISTVIEW*)pNMHDR;
	if(pNMListView->uNewState == 3)
	{
		CString	str;

		int	iItem = pNMListView->iItem;
		str = m_lcday.GetItemText(iItem, 0);
		m_date = COleDateTime(m_date.GetYear(), atoi(str.Mid(0,2)), atoi(str.Mid(3,2)), 0, 0, 0);
		m_datename = m_lcday.GetItemText(iItem, 1);
		UpdateData(FALSE);
	}
	*pResult = 0;
}


HBRUSH CRegHolidayDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

void CRegHolidayDlg::OnBtModifydate() 
{
	// TODO: Add your control notification handler code here
	UpdateData(TRUE);

	if(m_datename.IsEmpty())
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_DATENAME));
		return;
	}
	
	char str[50];
	sprintf(str, theApp.multiLang->GetTextItem(TDF_FMT_DTMMDD0), m_date.GetMonth(), m_date.GetDay());

	LVFINDINFO	lvfi;
	lvfi.flags = LVFI_STRING;
	lvfi.psz = str;
	int nItem = m_lcday.FindItem(&lvfi);
	if(nItem >= 0) // None
	{
		//m_lcday.InsertItem(0, str);
		m_lcday.SetItemText(nItem, 1, m_datename);
	}
	else
	{
		//AfxMessageBox(theApp.multiLang->GetTextItem(TDS_EXIST_DATE));
		return;
	}	
}

bool CRegHolidayDlg::CheckValidInput(BYTE type)
{
	switch (type)
	{
	case JOB_PROC_INSERT:
	case JOB_PROC_MODIFY:
		if (!CheckCodeAndName(GetDlgItem(IDC_ED_CODE), SIZE_CODE4, GetDlgItem(IDC_ED_NAME), SIZE_NAME)) return false;
		if (!CheckStringLength(GetDlgItem(IDC_ED_DATENAME), SIZE_NAME)) return false;
		
		break;
	default:
		return false;
	}
	
	return true;
}
