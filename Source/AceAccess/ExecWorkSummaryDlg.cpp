// ExecWorkSummaryDlg.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "ExecWorkSummaryDlg.h"
#include "ViewEmploye.h"
#include "ListCtrlView.h"

#include "../common/UWorkProc/UWorkProc.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CExecWorkSummaryDlg dialog


CExecWorkSummaryDlg::CExecWorkSummaryDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CExecWorkSummaryDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CExecWorkSummaryDlg)
	m_tPeriod1 = COleDateTime::GetCurrentTime();
	m_tPeriod2 = COleDateTime::GetCurrentTime();
	m_bIgnoreModify = FALSE;
	m_tDate = COleDateTime::GetCurrentTime();
	m_nWeek = -1;
	//}}AFX_DATA_INIT
}


void CExecWorkSummaryDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CExecWorkSummaryDlg)
	DDX_Control(pDX, IDC_FR_SET_PERIOD, m_frSetPeriod);
	DDX_Control(pDX, IDC_LC_LIST, m_lcList);
	DDX_Control(pDX, IDC_BT_PROCESS, m_btProcess);
	DDX_Control(pDX, IDC_BT_CLOSE, m_btClose);
	DDX_DateTimeCtrl(pDX, IDC_DT_PERIOD1, m_tPeriod1);
	DDX_DateTimeCtrl(pDX, IDC_DT_PERIOD2, m_tPeriod2);
	DDX_Check(pDX, IDC_CH_IGNORE_MODIFY, m_bIgnoreModify);
	DDX_DateTimeCtrl(pDX, IDC_DT_DATE, m_tDate);
	DDX_CBIndex(pDX, IDC_CB_WEEK, m_nWeek);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CExecWorkSummaryDlg, CDialog)
	//{{AFX_MSG_MAP(CExecWorkSummaryDlg)
	ON_WM_DESTROY()
	ON_WM_CTLCOLOR()
	ON_BN_CLICKED(IDC_BT_PROCESS, OnBtProcess)
	ON_BN_CLICKED(IDC_BT_CLOSE, OnBtClose)
	ON_BN_CLICKED(IDC_BT_RESET_COLUMN, OnBtResetColumn)
	ON_NOTIFY(DTN_DATETIMECHANGE, IDC_DT_DATE, OnDatetimechangeDtDate)
	ON_CBN_SELCHANGE(IDC_CB_WEEK, OnSelchangeCbWeek)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CExecWorkSummaryDlg message handlers

void CExecWorkSummaryDlg::OnBtResetColumn() 
{
	m_lcList.SetColumnWidth(0, 30);
	m_lcList.SetColumnWidth(1, 70);
	m_lcList.SetColumnWidth(2, 100);
	m_lcList.SetColumnWidth(3, 120);
	m_lcList.SetColumnWidth(4, 120);
	m_lcList.SetColumnWidth(5, 80);
}

BOOL CExecWorkSummaryDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();

	((CDateTimeCtrl*)GetDlgItem(IDC_DT_DATE))->SetFormat(theApp.multiLang->GetTextItem(TDF_SUMMARY_DATE));
	((CComboBox*)GetDlgItem(IDC_CB_WEEK))->AddString("1");
	((CComboBox*)GetDlgItem(IDC_CB_WEEK))->AddString("2");
	((CComboBox*)GetDlgItem(IDC_CB_WEEK))->AddString("3");
	((CComboBox*)GetDlgItem(IDC_CB_WEEK))->AddString("4");
	((CComboBox*)GetDlgItem(IDC_CB_WEEK))->AddString("5");

	if(sc.sumPeriodType == 0)
	{
		GetDlgItem(IDC_ST_WEEK)->EnableWindow(FALSE);
		GetDlgItem(IDC_CB_WEEK)->EnableWindow(FALSE);
	}
	else
	{
		GetDlgItem(IDC_ST_WEEK)->EnableWindow(TRUE);
		GetDlgItem(IDC_CB_WEEK)->EnableWindow(TRUE);
	}
	
	m_lcList.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT | LVS_EX_CHECKBOXES);
	m_lcList.InsertColumn(0, theApp.multiLang->GetTextItem(TDS_MARK_ALLCANCEL), LVCFMT_LEFT); // Check Column
	m_lcList.InsertColumn(1, theApp.multiLang->GetTextItem(TDS_ID), LVCFMT_CENTER);
	m_lcList.InsertColumn(2, theApp.multiLang->GetTextItem(TDS_NAME), LVCFMT_CENTER);
	m_lcList.InsertColumn(3, theApp.multiLang->GetTextItem(TDS_UNIQUEID), LVCFMT_CENTER);
	m_lcList.InsertColumn(4, theApp.multiLang->GetTextItem(TDS_CODE_TA), LVCFMT_LEFT);
	m_lcList.InsertColumn(5, theApp.multiLang->GetTextItem(TDS_RESULT), LVCFMT_CENTER);
	m_lcList.SetRowHeight(16);

	RefreshControls();
	RefreshData();

	// 기준 날짜만 잡자 ==> 나머지는 Refresh에서 처리
	// 시작날짜 Setting ==> 마지막 처리일(로컬 날짜와 DB날짜 중 늦은것으로) 다음날
	CString	str = theApp.GetProfileString("Work_Summary", "Last_Proc_Date", "20010101");
	long week = atol(theApp.GetProfileString("Work_Summary", "Last_Proc_Week", "1"));
	if(str < sc.wLastSumDate) // 전체 처리가 후일이면 전체 처리일을 최종일로 함.
	{
		str = sc.wLastSumDate;
		week = sc.wLastSumWeek;
	}
	// 마지막 처리일 다음날을 기준날로 잡음
	long yy = atoi(str.Mid(0,4));
	long mm = atoi(str.Mid(4,2));
	long dd = atoi(str.Mid(6,2));
	m_tDate.SetDate(yy, mm, dd);
	COleDateTimeSpan tSpan(1, 0, 0, 0); // 다음날로 이동
	m_tDate += tSpan;

	// 집계 날짜에 따라 기간 셋팅 ==> 집계 단위에 따라 다르게 적용
	if(sc.sumPeriodType == 1) // 1주단위 집계
	{
		week += 1;
		if(week > 5 || mm != m_tDate.GetMonth())  // 5주차 이후거나 1주차후 월이 달라지면 ==> 다음달 1주차로 이동
		{
			week = 1;
		}
		m_nWeek = week -1;
	}
	else if(sc.sumPeriodType == 2) // 2주단위 집계
	{
		week += 2;
		if(week > 5 || mm != m_tDate.GetMonth())  // 5주차 이후거나 1주차후 월이 달라지면 ==> 다음달 1주차로 이동
		{
			week = 1;
		}
		m_nWeek = week -1;
	}
	else // 월간단위 집계
	{
		mm = mm + 1; // 최종 처리 다음 달 시작을을 기준으로함.
		if(mm > 12) { yy += 1; mm = 1; } // 12월은 다음해 1월로
		m_tDate = COleDateTime(yy, mm, sc.sumStartDay, 0, 0, 0);
	}

	if(!LoadListColumnWidth(m_lcList, "CExecWorkSummaryDlg")) OnBtResetColumn();

	UpdateData(FALSE);
	RefreshSummaryPeriod(); // 기간 Refresh
	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CExecWorkSummaryDlg::RefreshSummaryPeriod()
{
	// 기준 일자 변경시 마다 처리함.
	UpdateData(TRUE);

	long yy = m_tDate.GetYear();
	long mm = m_tDate.GetMonth();
	long dd = m_tDate.GetDay();

	// 집계 날짜에 따라 기간 셋팅 ==> 집계 단위에 따라 다르게 적용
	if(sc.sumPeriodType == 1) // 1주단위 집계
	{
		// 해당월 해당주차 요일의 날짜 찾기
		m_tPeriod1 = GetDateWithDayOfWeek(yy, mm, m_nWeek+1, sc.sumStartDay);
		COleDateTimeSpan tSpan(6, 0, 0, 0);
		m_tPeriod2 = m_tPeriod1 + tSpan;
	}
	else if(sc.sumPeriodType == 2) // 2주단위 집계
	{
		// 해당월 해당주차 요일의 날짜 찾기
		m_tPeriod1 = GetDateWithDayOfWeek(yy, mm, m_nWeek+1, sc.sumStartDay);
		COleDateTimeSpan tSpan(13, 0, 0, 0);
		m_tPeriod2 = m_tPeriod1 + tSpan;
	}
	else // 월간단위 집계
	{
		m_tPeriod1.SetDate(yy, mm, sc.sumStartDay); // 시작일은 해당월 집계 시작일 부터
		mm = mm + 1;		// 종료일은 다음달 집계 시작일 하루전까지
		if(mm > 12) { yy += 1; mm = 1; }
		m_tPeriod2.SetDate(yy, mm, sc.sumStartDay);
		COleDateTimeSpan tSpan(1, 0, 0, 0);
		m_tPeriod2 -= tSpan; // 다음달 시작일 하루 전으로 이동
	}

	UpdateData(FALSE);
}

void CExecWorkSummaryDlg::OnDatetimechangeDtDate(NMHDR* pNMHDR, LRESULT* pResult) 
{
	UpdateData(TRUE);
	RefreshSummaryPeriod(); // 기간 Refresh
	UpdateData(FALSE);
}

void CExecWorkSummaryDlg::OnSelchangeCbWeek() 
{
	UpdateData(TRUE);
	RefreshSummaryPeriod(); // 기간 Refresh
	UpdateData(FALSE);
}

void CExecWorkSummaryDlg::OnDestroy() 
{
	SaveListColumnWidth(m_lcList, "CExecWorkSummaryDlg");
	CDialog::OnDestroy();
}

void CExecWorkSummaryDlg::RefreshControls()
{
	// Title 변경
	SetWindowText(theApp.multiLang->GetTextItem(TDS_EXEC_WORK_SUMMARY));

	// Text 변경
	GetDlgItem(IDC_ST_SUMMARY_DATE)->SetWindowText(theApp.multiLang->GetTextItem(TDC_SUMMARY_DATE));
	GetDlgItem(IDC_ST_WEEK)->SetWindowText(theApp.multiLang->GetTextItem(TDC_WEEK));
	GetDlgItem(IDC_BT_PROCESS)->SetWindowText(theApp.multiLang->GetTextItem(TDC_PROCESS));
	GetDlgItem(IDC_BT_CLOSE)->SetWindowText(theApp.multiLang->GetTextItem(TDC_CLOSE));
	GetDlgItem(IDC_ST_FROMTO)->SetWindowText(theApp.multiLang->GetTextItem(TDC_FROMTO));
	GetDlgItem(IDC_ST_SELECT)->SetWindowText(theApp.multiLang->GetTextItem(TDC_SELECT_EMPLOYE));
	GetDlgItem(IDC_CH_IGNORE_MODIFY)->SetWindowText(theApp.multiLang->GetTextItem(TDC_IGNORE_MODIFY));
	GetDlgItem(IDC_BT_RESET_COLUMN)->SetWindowText(theApp.multiLang->GetTextItem(TDC_RESET_COLUMN2));

	// 버턴 번경
	m_btClose.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btProcess.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);

	m_frSetPeriod.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE)
		.SetBackgroundColor(BACKCOLOR).SetBorderColor(FRAMEBORDER)
		.SetWindowText(theApp.multiLang->GetTextItem(TDC_SET_PERIOD));

}

bool CExecWorkSummaryDlg::RefreshData(LPCSTR code)
{
	m_lcList.DeleteAllItems();

	CListCtrlView *pList = &((CViewEmploye*)theApp.pChildView[VIEW_EMPLOYE])->m_lclist;
	int nCount = pList->GetItemCount();

	CString	str;
	for(int nItem=0; nItem < nCount; nItem++)
	{
		// 하나씩 읽어서 집어넣자
		m_lcList.InsertItem(nItem, ""); // 선택마크
		str = pList->GetItemText(nItem, EMP_ID); 
		m_lcList.SetItemText(nItem, 1, str);
		str = pList->GetItemText(nItem, EMP_NAME); 
		m_lcList.SetItemText(nItem, 2, str);
		str = pList->GetItemText(nItem, EMP_UNIQUE); 
		m_lcList.SetItemText(nItem, 3, str);
		str = pList->GetItemText(nItem, EMP_WORK); 
		m_lcList.SetItemText(nItem, 4, str);
		// 초기 모든 사원을 체크상태로
		m_lcList.SetCheck(nItem, TRUE);
	}
	m_lcList.SortTextItems(1, TRUE);

	UpdateData(FALSE);

	return true;
}

HBRUSH CExecWorkSummaryDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

void CExecWorkSummaryDlg::OnBtProcess() 
{
	UpdateData(TRUE);

	CString	sPeriod1, sPeriod2;
	sPeriod1.Format("%04d%02d%02d", m_tPeriod1.GetYear(), m_tPeriod1.GetMonth(), m_tPeriod1.GetDay());
	sPeriod2.Format("%04d%02d%02d", m_tPeriod2.GetYear(), m_tPeriod2.GetMonth(), m_tPeriod2.GetDay());
	if(sPeriod2 < sPeriod1)
	{
		GetDlgItem(IDC_DT_PERIOD1)->SetFocus();
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_ERR_PERIOD));
		return;
	}
	CString sDate;
	if(sc.sumPeriodType == 0) // 월간 집계
	{
		sDate.Format("%04d%02d99", m_tDate.GetYear(), m_tDate.GetMonth());
	}
	else // 주단위 집계
	{
		sDate.Format("%04d%02d9%01d", m_tDate.GetYear(), m_tDate.GetMonth(), m_nWeek+1);
	}

	// 집계 처리 프로세서 클레스 생성(필요 정보 전달)
	CUWorkProc	uwp;
	if(!uwp.SetProcSummaryEnv(&theApp.udb, &sc, sPeriod1, sPeriod2))
	{
		AfxMessageBox(uwp.GetLastErrorString());
		return;
	}
	CListCtrlView *pListView = &((CViewEmploye*)theApp.pChildView[VIEW_EMPLOYE])->m_lclist;

	bool	bResult = true;
	stEmployeInfo	ei;
	int nCodeLen;
	int nRow;
	CString	str;

	int nCount = m_lcList.GetItemCount();
	for(int nItem=0; nItem<nCount;nItem++)
	{
		if(m_lcList.GetCheck(nItem))
		{
			// 근태 처리 위한 사원 정보 획득
			nRow = pListView->FindItemWithString(1, m_lcList.GetItemText(nItem, 1));
			if(nRow < 0) // List 변경됬음 ==> Error 처리 후 계속
			{
				m_lcList.SetItemText(nItem, 5, theApp.multiLang->GetTextItem(TDC_PROC_NO));
				m_lcList.SetCheck(nItem, FALSE);
				continue;
			}
			ei.uid = atol(m_lcList.GetItemText(nItem, 1));
			strcpy(ei.name, pListView->GetItemText(nRow, EMP_NAME));
			strcpy(ei.unique, pListView->GetItemText(nRow, EMP_UNIQUE));
			
			str = pListView->GetItemText(nRow, EMP_OFFICE);
			nCodeLen = GetCodeSize(str);
			strcpy(ei.cOffice, str.Left(nCodeLen));
			if(str.GetLength() > (nCodeLen + 3)) strcpy(ei.nOffice, str.Mid(nCodeLen + 3));
			else strcpy(ei.nOffice, "");

			str = pListView->GetItemText(nRow, EMP_POST);
			nCodeLen = GetCodeSize(str);
			strcpy(ei.cPost, str.Left(nCodeLen));
			if(str.GetLength() > (nCodeLen + 3)) strcpy(ei.nPost, str.Mid(nCodeLen + 3));
			else strcpy(ei.nPost, "");

			str = pListView->GetItemText(nRow, EMP_STAFF);
			nCodeLen = GetCodeSize(str);
			strcpy(ei.cStaff, str.Left(nCodeLen));
			if(str.GetLength() > (nCodeLen + 3)) strcpy(ei.nStaff, str.Mid(nCodeLen + 3));
			else strcpy(ei.nStaff, "");

			str = pListView->GetItemText(nRow, EMP_WORK);
			if(str.GetLength() > 0)
			{
				strcpy(ei.cWork, str.Left(4));
				strcpy(ei.nWork, str.Mid(7));
			}
			else // 근태 미지정자로 처리
			{
				strcpy(ei.cWork, NONE_DEFINED);
				strcpy(ei.nWork, theApp.multiLang->GetTextItem(TDS_UNASSIGNED_CODE));
			}
			str = pListView->GetItemText(nRow, EMP_MONEY);
			strcpy(ei.cMoney, str.Left(4));

			if(uwp.ProcSummaryOneEmploye(&ei, sDate, m_bIgnoreModify))
			{
				m_lcList.SetItemText(nItem, 5, theApp.multiLang->GetTextItem(TDC_PROC_OK));
				m_lcList.SetCheck(nItem, FALSE);
			}
			else
			{
				AfxMessageBox(uwp.strLastError);
				m_lcList.SetItemText(nItem, 5, theApp.multiLang->GetTextItem(TDC_PROC_NG));
				bResult = false;
			}
			m_lcList.EnsureVisible(nItem, FALSE);
			m_lcList.SetItemState(nItem, LVIS_SELECTED | LVIS_FOCUSED, LVIS_SELECTED | LVIS_FOCUSED);
			m_lcList.UpdateWindow();
		}
		else
		{
			m_lcList.SetItemText(nItem, 5, "");
		}
	}
	AfxMessageBox(theApp.multiLang->GetTextItem(TDS_DONE_PROCESS));
	if(bResult) // 작업 성공시 로컬 날짜 변경(로그온 관리범위가 전체이면 DB값도 변경)
	{
		strcpy(sc.wLastSumDate, sPeriod2);
		theApp.WriteProfileString("Work_Summary", "Last_Proc_Date", sc.wLastSumDate);
		str.Format("%d", m_nWeek+1);
		theApp.WriteProfileString("Work_Summary", "Last_Proc_Week", str);


		if(sc.logon.auth.mgrScope == 2) // 관리범위 전체이면 DB 정보 변경
		{
			BYTE retVal = theApp.udb.dbRecordUpdate("wWorkConfig", 2, "",
				"C_LastSumDate", COL_CHAR, sc.wLastSumDate, strlen(sc.wLastSumDate),
				"L_LastSumWeek", COL_LONG, &sc.wLastSumWeek, sizeof(long));
		}
	}

	UpdateData(FALSE);
}

void CExecWorkSummaryDlg::OnBtClose() 
{
	EndDialog(0);
}

