// OutputPeriodSummaryDlg.cpp : implementation file
//

#include "stdafx.h"
#include "AceAccess.h"
#include "OutputPeriodSummaryDlg.h"
#include "ViewEmploye.h"
#include "GridFunc.h"
#include "PrePrintView.h"
#include "OutputConfigDlg.h"

#include "../Common/UWorkProc/UWorkDefine.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

extern System_Config	sc;
/////////////////////////////////////////////////////////////////////////////
// COutputPeriodSummaryDlg dialog

COutputPeriodSummaryDlg::COutputPeriodSummaryDlg(CWnd* pParent /*=NULL*/)
	: CDialog(COutputPeriodSummaryDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(COutputPeriodSummaryDlg)
	m_sOffice = _T("");
	m_sPost = _T("");
	m_tDate = COleDateTime::GetCurrentTime();
	m_nWeek = -1;
	//}}AFX_DATA_INIT
	m_pTemplate = NULL;
	m_bPrintPreview = false;
}


void COutputPeriodSummaryDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(COutputPeriodSummaryDlg)
	DDX_Control(pDX, IDC_GR_LIST, m_grList);             // associate the grid window with a C++ object
	DDX_Control(pDX, IDC_FR_PERIOD, m_frPeriod);
	DDX_CBString(pDX, IDC_CB_OFFICE, m_sOffice);
	DDX_CBString(pDX, IDC_CB_POST, m_sPost);
	DDX_DateTimeCtrl(pDX, IDC_DT_DATE, m_tDate);
	DDX_CBIndex(pDX, IDC_CB_WEEK, m_nWeek);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(COutputPeriodSummaryDlg, CDialog)
	//{{AFX_MSG_MAP(COutputPeriodSummaryDlg)
	ON_BN_CLICKED(IDC_BT_SEARCH, OnBtSearch)
	ON_WM_DESTROY()
	ON_BN_CLICKED(IDC_BT_RESET_COLUMN, OnBtResetColumn)
	ON_WM_CTLCOLOR()
	ON_BN_CLICKED(IDC_BT_FILESAVE, OnBtFileSave)
	ON_BN_CLICKED(IDC_BT_PAPER, OnBtPaper)
	ON_BN_CLICKED(IDC_BT_PRINT, OnBtPrint)
	ON_COMMAND(ID_FILE_PRINT, OnFilePrint)
	ON_BN_CLICKED(IDC_BT_OUTPUT_CONFIG, OnBtOutputConfig)
	//}}AFX_MSG_MAP
	ON_MESSAGE(WM_USER_BEGINPRINT,	UserBeginPrint)
	ON_MESSAGE(WM_USER_PRINT,		UserPrint)
	ON_MESSAGE(WM_USER_ENDPRINT,	UserEndPrint)
	ON_MESSAGE(WM_USER_CLOSEPRINT,	UserClosePrint)
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// COutputPeriodSummaryDlg message handlers

BOOL COutputPeriodSummaryDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();

	CreateDefaultOutputConfig();
	LoadUseOutputConfig(); // 사용자 정의 옵션 읽음

	// Color 지정
	m_crTxtNormal = RGB(0, 0, 0);  // 평일 문자색
	m_crTxtHoliday = RGB(255, 0, 0); // 휴일 문자색
	m_crBkDefault = RGB(255, 255, 255); // 기본 Cell
	m_crBkSpecial = RGB(0, 255, 0);  // 수정 Cell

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

	RefreshListLayout();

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

	if(sc.sumPeriodType == 1)  // 1주간 집계
	{
		m_nWeek = week - 1;
	}
	else if(sc.sumPeriodType == 2)  // 2주간 집계
	{
		m_nWeek = week - 1;
	}
	else //월간 집계
	{
	}

	if(!LoadGridColumnWidth(m_grList, "COutputPeriodSummaryDlg")) OnBtResetColumn();

	tSearchDate = m_tDate; //최초 초기화
	nSearchWeek = m_nWeek+1;
	UpdateData(FALSE);
	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void COutputPeriodSummaryDlg::OnDestroy() 
{
	SaveGridColumnWidth(m_grList, "COutputPeriodSummaryDlg");
	CDialog::OnDestroy();
}

void COutputPeriodSummaryDlg::RefreshControls()
{
	// Title 변경
	SetWindowText(theApp.multiLang->GetTextItem(TDS_OUTPUT_PERIOD_SUMMARY));

	// Text 변경
	GetDlgItem(IDC_BT_SEARCH)->SetWindowText(theApp.multiLang->GetTextItem(TDS_SEARCH));
	GetDlgItem(IDC_BT_FILESAVE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_FILESAVE));
	GetDlgItem(IDC_BT_PRINT)->SetWindowText(theApp.multiLang->GetTextItem(TDM_PRINT));
	GetDlgItem(IDC_BT_PAPER)->SetWindowText(theApp.multiLang->GetTextItem(TDM_PAPER));
	GetDlgItem(IDC_BT_OUTPUT_CONFIG)->SetWindowText(theApp.multiLang->GetTextItem(TDS_SETTINGS));

	GetDlgItem(IDC_ST_SUMMARY_DATE)->SetWindowText(theApp.multiLang->GetTextItem(TDC_SUMMARY_DATE));
	GetDlgItem(IDC_ST_WEEK)->SetWindowText(theApp.multiLang->GetTextItem(TDC_WEEK));

	GetDlgItem(IDC_BT_RESET_COLUMN)->SetWindowText(theApp.multiLang->GetTextItem(TDC_RESET_COLUMN2));

	GetDlgItem(IDC_ST_OFFICE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_BRANCH));
	GetDlgItem(IDC_ST_POST)->SetWindowText(theApp.multiLang->GetTextItem(TDS_DEPARTMENT));


	m_frPeriod.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE)
		.SetBackgroundColor(BACKCOLOR).SetBorderColor(FRAMEBORDER)
		.SetWindowText(theApp.multiLang->GetTextItem(TDC_SEARCH_PERIOD));
}

bool COutputPeriodSummaryDlg::RefreshData(LPCSTR code)
{
	SetCodeNameToCombo(GetDlgItem(IDC_CB_OFFICE), sc.listOffice);
	((CComboBox*)GetDlgItem(IDC_CB_OFFICE))->SetCurSel(0);
	SetCodeNameToCombo(GetDlgItem(IDC_CB_POST), sc.listPost);
	((CComboBox*)GetDlgItem(IDC_CB_POST))->SetCurSel(0);

	if(sc.logon.auth.mgrScope == 0) // 부서관리자
	{
		m_sPost = sc.logon.cPost;
		GetDlgItem(IDC_CB_POST)->EnableWindow(FALSE);
	}
	else if(sc.logon.auth.mgrScope == 1) //사업장 관리자
	{
		m_sOffice = sc.logon.cOffice;
		GetDlgItem(IDC_CB_OFFICE)->EnableWindow(FALSE);
	}
	else // 전체
	{
	}
	UpdateData(FALSE);
	return true;
}

void COutputPeriodSummaryDlg::RefreshListLayout()
{
	// 모든 자료 삭제
	m_grList.DeleteAllItems();
	
	m_grList.SetRowCount(1);
	m_grList.SetFixedRowCount(1);
	// 전체 출력 Column 지정
	int nCol = 0;
	for(int idx=0; idx < cntContent; idx++)
	{
		if(useContent[idx].fOutput != 0)
		{
			m_grList.SetColumnCount(nCol+1);
			m_grList.SetItemText(0, nCol, defContent[useContent[idx].nDefIndex].strTitle);
			m_grList.SetColumnWidth(nCol, defContent[useContent[idx].nDefIndex].nColSize);
			m_grList.SetItemData(0, nCol, SetGridColumnProperty(useContent[idx].nDefIndex));
			nCol++;
		}
	}
	m_grList.SetFixedColumnCount(0);
}

long COutputPeriodSummaryDlg::SetGridColumnProperty(BYTE defIndex)
{
	GridHeadData	gh;

	// 모두 소트가능, 편집 불가능
	gh.fSort = 1; // Sort OK
	gh.nEdit = 0; // Edit NO

	return gh.value;
}

void COutputPeriodSummaryDlg::OnBtResetColumn()
{
	int nCol = 0;
	for(int idx=0; idx < cntContent; idx++)
	{
		if(useContent[idx].fOutput != 0)
		{
			m_grList.SetColumnWidth(nCol, defContent[useContent[idx].nDefIndex].nColSize);
			nCol++;
		}
	}
	m_grList.Invalidate();
}

void COutputPeriodSummaryDlg::CreateDefaultOutputConfig()
{
	nPageContent = 100; // 기본 ID페이지 구분없음
	fSameMerge = 0;  // Merge 사용안함.
	cntContent = 0; 
	// OUPUT_PERIOD_SUMMARY_ID
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDS_ID);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 80; 
	defContent[cntContent].fOutput = 1; // 출력유무
	cntContent++; 
	// OUPUT_PERIOD_SUMMARY_NAME
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDS_NAME);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 80; 
	defContent[cntContent].fOutput = 1; // 출력유무
	cntContent++; 
	// OUPUT_PERIOD_SUMMARY_UNIQUE
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDS_UNIQUEID);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 80; 
	defContent[cntContent].fOutput = 1; // 출력유무
	cntContent++; //OUPUT_PERIOD_SUMMARY_OFFICE
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDS_BRANCH);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 80; 
	defContent[cntContent].fOutput = 1; // 출력유무
	cntContent++; // OUPUT_PERIOD_SUMMARY_POST
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDS_DEPARTMENT);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 80; 
	defContent[cntContent].fOutput = 1; // 출력유무
	cntContent++; // OUPUT_PERIOD_SUMMARY_STAFF
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDS_TITLE);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 80; 
	defContent[cntContent].fOutput = 1; // 출력유무
	cntContent++; // OUPUT_PERIOD_SUMMARY_WORKTYPE
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_WORKNAME);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 80; 
	defContent[cntContent].fOutput = 1; // 출력유무
	cntContent++; // OUPUT_PERIOD_SUMMARY_PERIOD
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_SUM_PERIOD);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 130; 
	defContent[cntContent].fOutput = 1; // 출력유무
	cntContent++; // OUPUT_PERIOD_SUMMARY_LATE
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_LATETIME);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 40; 
	defContent[cntContent].fOutput = 1; // 출력유무
	cntContent++; // OUPUT_PERIOD_SUMMARY_LACK
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_LACKTIME);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 40; 
	defContent[cntContent].fOutput = 1; // 출력유무
	cntContent++;// OUPUT_PERIOD_SUMMARY_ST1LATE
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_WT1LATE);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 40; 
	defContent[cntContent].fOutput = 0; // 출력유무
	cntContent++; //OUPUT_PERIOD_SUMMARY_ST1LACK
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_WT1LACK);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 40; 
	defContent[cntContent].fOutput = 0; // 출력유무
	cntContent++; //OUPUT_PERIOD_SUMMARY_ST1TIME
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_WT1TIME);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 60; 
	defContent[cntContent].fOutput = 1; // 출력유무
	cntContent++;// OUPUT_PERIOD_SUMMARY_ST2LATE
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_WT2LATE);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 40; 
	defContent[cntContent].fOutput = 0; // 출력유무
	cntContent++; //OUPUT_PERIOD_SUMMARY_ST2LACK
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_WT2LACK);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 40; 
	defContent[cntContent].fOutput = 0; // 출력유무
	cntContent++; //OUPUT_PERIOD_SUMMARY_ST2TIME
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_WT2TIME);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 60; 
	defContent[cntContent].fOutput = 1; // 출력유무
	cntContent++;// OUPUT_PERIOD_SUMMARY_ST3LATE
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_WT3LATE);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 40; 
	defContent[cntContent].fOutput = 0; // 출력유무
	cntContent++; //OUPUT_PERIOD_SUMMARY_ST3LACK
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_WT3LACK);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 40; 
	defContent[cntContent].fOutput = 0; // 출력유무
	cntContent++; //OUPUT_PERIOD_SUMMARY_ST3TIME
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_WT3TIME);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 60; 
	defContent[cntContent].fOutput = 1; // 출력유무
	cntContent++;// OUPUT_PERIOD_SUMMARY_ST4LATE
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_WT4LATE);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 40; 
	defContent[cntContent].fOutput = 0; // 출력유무
	cntContent++; //OUPUT_PERIOD_SUMMARY_ST4LACK
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_WT4LACK);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 40; 
	defContent[cntContent].fOutput = 0; // 출력유무
	cntContent++; //OUPUT_PERIOD_SUMMARY_ST4TIME
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_WT4TIME);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 60; 
	defContent[cntContent].fOutput = 1; // 출력유무
	cntContent++;// OUPUT_PERIOD_SUMMARY_ST5LATE
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_WT5LATE);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 40; 
	defContent[cntContent].fOutput = 0; // 출력유무
	cntContent++; //OUPUT_PERIOD_SUMMARY_ST5LACK
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_WT5LACK);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 40; 
	defContent[cntContent].fOutput = 0; // 출력유무
	cntContent++; //OUPUT_PERIOD_SUMMARY_ST5TIME
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_WT5TIME);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 60; 
	defContent[cntContent].fOutput = 1; // 출력유무
	cntContent++;// OUPUT_PERIOD_SUMMARY_ST6LATE
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_WT6LATE);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 40; 
	defContent[cntContent].fOutput = 0; // 출력유무
	cntContent++; //OUPUT_PERIOD_SUMMARY_ST6LACK
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_WT6LACK);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 40; 
	defContent[cntContent].fOutput = 0; // 출력유무
	cntContent++; //OUPUT_PERIOD_SUMMARY_ST6TIME
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_WT6TIME);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 60; 
	defContent[cntContent].fOutput = 1; // 출력유무
	cntContent++; //OUPUT_PERIOD_SUMMARY_MONEY
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_MONEY);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 60; 
	defContent[cntContent].fOutput = 1; // 출력유무
	cntContent++; // OUPUT_PERIOD_SUMMARY_MODIFY
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDS_MODIFY);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 40; 
	defContent[cntContent].fOutput = 1; // 출력유무
	cntContent++; // OUPUT_PERIOD_SUMMARY_REMARK
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_REMARK);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 40; 
	defContent[cntContent].fOutput = 0; // 출력유무
	cntContent++; // 전체 갯수 표시
}

void COutputPeriodSummaryDlg::LoadUseOutputConfig()
{
	CString str;
	str = theApp.GetProfileString("Content Option", "COutputPeriodSummaryDlg", "");
	if(str.GetLength() == (3 * cntContent)) // 전체 갯수 맞을때만 옵션처리
	{
		// Content 옵션 처리
		for(int idx=0; idx<cntContent; idx++)
		{
			useContent[idx].nDefIndex = atol(str.Mid(3*idx, 2));
			useContent[idx].fOutput = atol(str.Mid(3*idx+2, 1));
		}
		// 기타옵션 읽기
		str = theApp.GetProfileString("PageContent", "COutputPeriodSummaryDlg", "100"); // 페이지 구분 index(100:구분없음)
		nPageContent = atol(str);
		str = theApp.GetProfileString("SameMerge Option", "COutputPeriodSummaryDlg", "0");
		fSameMerge = atol(str);
	}
	else // 틀리면 ==> 기본 옵션으로 처리
	{
		for(int idx=0; idx<cntContent; idx++)
		{
			useContent[idx].nDefIndex = defContent[idx].nDefIndex;
			useContent[idx].fOutput = defContent[idx].fOutput;
		}
		nPageContent = 100; // 페이지 구분 index(100:구분없음)
		fSameMerge = 0; // Merge사용 안함.
	}
}

void COutputPeriodSummaryDlg::SaveUseOutputConfig()
{
	CString str, strTemp;
	for(int idx=0; idx<cntContent; idx++)
	{
		strTemp.Format("%02d%d", useContent[idx].nDefIndex, useContent[idx].fOutput);
		str += strTemp;
	}
	theApp.WriteProfileString("Content Option", "COutputPeriodSummaryDlg", str);
	str.Format("%d", nPageContent);
	theApp.WriteProfileString("PageContent", "COutputPeriodSummaryDlg", str);
	str.Format("%d", fSameMerge);
	theApp.WriteProfileString("SameMerge Option", "COutputPeriodSummaryDlg", str);
}

HBRUSH COutputPeriodSummaryDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

// 지정 기간의 근태결과 읽어서 Grid에 표시함.
void COutputPeriodSummaryDlg::OnBtSearch() 
{
	UpdateData(TRUE);

	CString	sPeriod1, sPeriod2;

	// 이전 자료 모두 삭제
	m_grList.DeleteAllRowItem();
	
	CString	str;
	// 조회 Query 문 작성
	CString	strQ;
	if(sc.sumPeriodType == 1 || sc.sumPeriodType == 2) // 주간
	{
		str.Format("%04d%02d9%01d", m_tDate.GetYear(), m_tDate.GetMonth(), m_nWeek+1);
	}
	else // 월간집계
	{
		str.Format("%04d%02d99", m_tDate.GetYear(), m_tDate.GetMonth());
	}
	strQ.Format(" where C_SumDate = '%s'", str);

	//  선택에 따른 출력범위 지정
	if(m_sOffice.Left(GetCodeSize(m_sOffice)) != NONE_DEFINED)
	{
		str.Format(" and C_OfficeCode = '%s'", m_sOffice.Left(GetCodeSize(m_sOffice)));
		strQ += str;
	}
	if(m_sPost.Left(GetCodeSize(m_sPost)) != NONE_DEFINED)
	{
		str.Format(" and C_PostCode = '%s'", m_sPost.Left(GetCodeSize(m_sPost)));
		strQ += str;
	}

	// 출력 순서 정의
	strQ += " order by L_UID ";

	int nCol, nRow;
	stWorkSummary	ws;
	long len, longLen = 4;
	bool bResult = true;
	BYTE retVal = theApp.udb.dbFetchRead("wWorkSummary", 36, strQ,
					"L_UID", COL_LONG, &ws.uid, sizeof(ws.uid), &len,
					"C_Name", COL_VCHAR, ws.name, sizeof(ws.name), &len,
					"C_Unique", COL_VCHAR, ws.unique, sizeof(ws.unique), &len,
					"C_OfficeCode", COL_VCHAR, ws.cOffice, sizeof(ws.cOffice), &len,
					"C_OfficeName", COL_VCHAR, ws.nOffice, sizeof(ws.nOffice), &len,
					"C_PostCode", COL_VCHAR, ws.cPost, sizeof(ws.cPost), &len,
					"C_PostName", COL_VCHAR, ws.nPost, sizeof(ws.nPost), &len,
					"C_StaffCode", COL_VCHAR, ws.cStaff, sizeof(ws.cStaff), &len,
					"C_StaffName", COL_VCHAR, ws.nStaff, sizeof(ws.nStaff), &len,
					"C_WorkCode", COL_CHAR, ws.cWork, sizeof(ws.cWork), &len,
					"C_WorkName", COL_VCHAR, ws.nWork, sizeof(ws.nWork), &len,
					"C_Period1", COL_CHAR, ws.period1, sizeof(ws.period1), &len,
					"C_Period2", COL_CHAR, ws.period2, sizeof(ws.period2), &len,
					"L_LateTime", COL_LONG, &ws.latetime, longLen, &len,
					"L_LackTime", COL_LONG, &ws.lacktime, longLen, &len,
					"L_ST1Late", COL_LONG, &ws.st1late, longLen, &len,
					"L_ST1Lack", COL_LONG, &ws.st1lack, longLen, &len,
					"L_ST1Time", COL_LONG, &ws.st1time, longLen, &len,
					"L_ST2Late", COL_LONG, &ws.st2late, longLen, &len,
					"L_ST2Lack", COL_LONG, &ws.st2lack, longLen, &len,
					"L_ST2Time", COL_LONG, &ws.st2time, longLen, &len,
					"L_ST3Late", COL_LONG, &ws.st3late, longLen, &len,
					"L_ST3Lack", COL_LONG, &ws.st3lack, longLen, &len,
					"L_ST3Time", COL_LONG, &ws.st3time, longLen, &len,
					"L_ST4Late", COL_LONG, &ws.st4late, longLen, &len,
					"L_ST4Lack", COL_LONG, &ws.st4lack, longLen, &len,
					"L_ST4Time", COL_LONG, &ws.st4time, longLen, &len,
					"L_ST5Late", COL_LONG, &ws.st5late, longLen, &len,
					"L_ST5Lack", COL_LONG, &ws.st5lack, longLen, &len,
					"L_ST5Time", COL_LONG, &ws.st5time, longLen, &len,
					"L_ST6Late", COL_LONG, &ws.st6late, longLen, &len,
					"L_ST6Lack", COL_LONG, &ws.st6lack, longLen, &len,
					"L_ST6Time", COL_LONG, &ws.st6time, longLen, &len,
					"D_PayMoney", COL_DOUBLE, &ws.paymoney, sizeof(double), &len,
					"L_Modify", COL_LONG, &ws.fmodify, longLen, &len,
					"C_Remark", COL_VCHAR, ws.remark, sizeof(ws.remark), &len);
	while(retVal == RSP_OK)
	{
		memset(&ws, 0x00, sizeof(stWorkSummary));
	
		nRow = -1; // Insert Row(-1:삽입전)
		retVal = theApp.udb.dbFetchGet();
		if(retVal == RSP_OK)
		{
			nCol = 1;
			for(int idx=0; idx < cntContent; idx++)
			{
				if(useContent[idx].fOutput == 0) continue;
				str = GetContentString(useContent[idx].nDefIndex, ws);
				if(nRow < 0) nRow = m_grList.InsertRow(str);
				else m_grList.SetItemText(nRow, nCol++, str);
			}
		}
	}
	if(retVal == RSP_ERROR)
	{
		theApp.udb.ErrorMessage("[FR:wWorkSummary] Fail to get Period Summary.!!!");
		bResult = false;
	}
	theApp.udb.dbFetchEnd();
	
	m_grList.Invalidate();
	tSearchDate = m_tDate;
	nSearchWeek = m_nWeek+1;
}

CString COutputPeriodSummaryDlg::GetContentString(BYTE idx, stWorkSummary ws)
{
	CString str;

	switch (idx)
	{
		case OUPUT_PERIOD_SUMMARY_ID:
			str = Val2Str(ws.uid, sc.uidCipher);
			break;
		case OUPUT_PERIOD_SUMMARY_NAME:
			str = ws.name;
			break;
		case OUPUT_PERIOD_SUMMARY_UNIQUE:
			str = ws.unique;
			break;
		case OUPUT_PERIOD_SUMMARY_OFFICE:
			str = ws.nOffice;
			break;
		case OUPUT_PERIOD_SUMMARY_POST:
			str = ws.nPost;
			break;
		case OUPUT_PERIOD_SUMMARY_STAFF:
			str = ws.nStaff;
			break;
		case OUPUT_PERIOD_SUMMARY_WORKTYPE:
			str = ws.nWork;
			break;
		case OUPUT_PERIOD_SUMMARY_PERIOD:
			str.Format("%.4s/%.2s/%.2s ~ %.4s/%.2s/%.2s", 
				&ws.period1[0], &ws.period1[4], &ws.period1[6], &ws.period2[0], &ws.period2[4], &ws.period2[6]); 
			break;
		case OUPUT_PERIOD_SUMMARY_LATE:
			str = ConvHHMMfromMinute(ws.latetime, sc.minuteDigit);
			break;
		case OUPUT_PERIOD_SUMMARY_LACK:
			str = ConvHHMMfromMinute(ws.lacktime, sc.minuteDigit);
			break;
		case OUPUT_PERIOD_SUMMARY_ST1LATE:
			str = ConvHHMMfromMinute(ws.st1late, sc.minuteDigit);
			break;
		case OUPUT_PERIOD_SUMMARY_ST1LACK:
			str = ConvHHMMfromMinute(ws.st1lack, sc.minuteDigit);
			break;
		case OUPUT_PERIOD_SUMMARY_ST1TIME:
			str = ConvHHMMfromMinute(ws.st1time, sc.minuteDigit);
			break;
		case OUPUT_PERIOD_SUMMARY_ST2LATE:
			str = ConvHHMMfromMinute(ws.st2late, sc.minuteDigit);
			break;
		case OUPUT_PERIOD_SUMMARY_ST2LACK:
			str = ConvHHMMfromMinute(ws.st2lack, sc.minuteDigit);
			break;
		case OUPUT_PERIOD_SUMMARY_ST2TIME:
			str = ConvHHMMfromMinute(ws.st2time, sc.minuteDigit);
			break;
		case OUPUT_PERIOD_SUMMARY_ST3LATE:
			str = ConvHHMMfromMinute(ws.st3late, sc.minuteDigit);
			break;
		case OUPUT_PERIOD_SUMMARY_ST3LACK:
			str = ConvHHMMfromMinute(ws.st3lack, sc.minuteDigit);
			break;
		case OUPUT_PERIOD_SUMMARY_ST3TIME:
			str = ConvHHMMfromMinute(ws.st3time, sc.minuteDigit);
			break;
		case OUPUT_PERIOD_SUMMARY_ST4LATE:
			str = ConvHHMMfromMinute(ws.st4late, sc.minuteDigit);
			break;
		case OUPUT_PERIOD_SUMMARY_ST4LACK:
			str = ConvHHMMfromMinute(ws.st4lack, sc.minuteDigit);
			break;
		case OUPUT_PERIOD_SUMMARY_ST4TIME:
			str = ConvHHMMfromMinute(ws.st4time, sc.minuteDigit);
			break;
		case OUPUT_PERIOD_SUMMARY_ST5LATE:
			str = ConvHHMMfromMinute(ws.st5late, sc.minuteDigit);
			break;
		case OUPUT_PERIOD_SUMMARY_ST5LACK:
			str = ConvHHMMfromMinute(ws.st5lack, sc.minuteDigit);
			break;
		case OUPUT_PERIOD_SUMMARY_ST5TIME:
			str = ConvHHMMfromMinute(ws.st5time, sc.minuteDigit);
			break;
		case OUPUT_PERIOD_SUMMARY_ST6LATE:
			str = ConvHHMMfromMinute(ws.st6late, sc.minuteDigit);
			break;
		case OUPUT_PERIOD_SUMMARY_ST6LACK:
			str = ConvHHMMfromMinute(ws.st6lack, sc.minuteDigit);
			break;
		case OUPUT_PERIOD_SUMMARY_ST6TIME:
			str = ConvHHMMfromMinute(ws.st6time, sc.minuteDigit);
			break;
		case OUPUT_PERIOD_SUMMARY_MONEY:
		{
			CString strFmt;
			strFmt.Format("%%.%df", sc.moneyDigit);
			str.Format(strFmt, ws.paymoney);
		}	break;
		case OUPUT_PERIOD_SUMMARY_MODIFY:
			if(ws.fmodify == 1) str = theApp.multiLang->GetTextItem(TDS_MODIFY);
			else str = "";
			break;
		case OUPUT_PERIOD_SUMMARY_REMARK:
			str = ws.remark;
			break;
		default:
			str = "error"; //Error 표시
			break;
	}
	return str;
}


void COutputPeriodSummaryDlg::OnBtFileSave() 
{
	CString sPath;
	CString sFilter = "Text Files (*.csv;*.txt) |*.csv;*.txt||";
	CTime time = CTime::GetCurrentTime();
	CString sName;
	sName.Format("OUPUT_PERIOD_SUMMARY_%04d%02d%02d.csv", time.GetYear(), time.GetMonth(), time.GetDay());

	CFileDialog dlgOpen(FALSE, "CSV", sName, OFN_HIDEREADONLY | OFN_OVERWRITEPROMPT, (LPCTSTR)sFilter, this );

	if(dlgOpen.DoModal() == IDOK)
	{
		sPath = dlgOpen.GetPathName();
		if(WriteGridToFile(m_grList, sPath)) AfxMessageBox(theApp.multiLang->GetTextItem(TDS_DONE_FILESAVE));
		else AfxMessageBox("Please, Check file.!!!");
	}
}

void COutputPeriodSummaryDlg::OnBtPaper() 
{
	CPrintDialog printDlg(TRUE); //프린터 설정 DLG 생성
	AfxGetApp()->GetPrinterDeviceDefaults(&printDlg.m_pd);
	// 기존 설정값 지정
	LPDEVMODE pDevMode = printDlg.GetDevMode();
	LoadPrinterDevmode(&pDevMode->dmPaperSize, &pDevMode->dmOrientation, "OutputPeriodSummaryDlg");
	printDlg.m_pd.hDevMode = pDevMode;
	if(printDlg.DoModal() != IDOK) return; // Get printer settings from user
	// 설정값 저장
	SavePrinterDevmode(pDevMode->dmPaperSize, pDevMode->dmOrientation, "OutputPeriodSummaryDlg");
}

void COutputPeriodSummaryDlg::OnBtPrint() 
{
	UpdateData(TRUE);

	if(m_bPrintPreview)
	{
		AfxGetApp()->m_pMainWnd->SetFocus();
		return;
	}

	CFrameWnd* pOldFrame=(CFrameWnd*)AfxGetThread()->m_pMainWnd;

	if (!m_pTemplate)
	{
		m_pTemplate = new CSingleDocTemplate(
			IDR_MAINFRAME,
			NULL,
			RUNTIME_CLASS(CFrameWnd),
			RUNTIME_CLASS(CPrePrintView));
		AfxGetApp()->AddDocTemplate(m_pTemplate);
	}
	CFrameWnd * pFrameWnd = m_pTemplate->CreateNewFrame( NULL, NULL );
	m_bPrintPreview=true;

	m_pTemplate->InitialUpdateFrame( pFrameWnd, NULL);

	CPrePrintView* pView=(CPrePrintView*)pFrameWnd->GetActiveView();
	pView->m_pOldWnd = this;
	pView->m_pOldFrame = pOldFrame;
	AfxGetApp()->m_pMainWnd = pFrameWnd;
	pFrameWnd->SetWindowText(theApp.multiLang->GetTextItem(TDS_PRINT_PREVIEW));
	pFrameWnd->ShowWindow(SW_SHOW);
	pView->OnFilePrintPreview();
}

void COutputPeriodSummaryDlg::OnFilePrint() 
{
    CPrintDialog printDlg(FALSE);
	if(printDlg.DoModal() != IDOK) return; // Get printer settings from user

	CDC dc;
    dc.Attach(printDlg.GetPrinterDC());         // attach a printer DC
    dc.m_bPrinting = TRUE;

    CString strTitle;
    strTitle.LoadString(AFX_IDS_APP_TITLE);

    DOCINFO di;                                 // Initialise print doc details
    memset(&di, 0, sizeof (DOCINFO));
    di.cbSize = sizeof (DOCINFO);
    di.lpszDocName = strTitle;

    BOOL bPrintingOK = dc.StartDoc(&di);        // Begin a new print job

	CPrintInfo Info;
    Info.m_rectDraw.SetRect(0,0, dc.GetDeviceCaps(HORZRES), dc.GetDeviceCaps(VERTRES));

    UserBeginPrint((WPARAM)&dc, (LPARAM)&Info);                // Initialise printing
    for (UINT page = Info.GetMinPage(); page <= Info.GetMaxPage() && bPrintingOK; page++)
    {
        dc.StartPage();                         // begin new page
        Info.m_nCurPage = page;
        UserPrint((WPARAM)&dc, (LPARAM)&Info);  // Print page
        bPrintingOK = (dc.EndPage() > 0);       // end page
    }
    UserEndPrint((WPARAM)&dc, (LPARAM)&Info);   // Clean up after printing

    if (bPrintingOK)
        dc.EndDoc();                            // end a print job
    else
        dc.AbortDoc();                          // abort job.

    dc.Detach();                                // detach the printer DC
}

void COutputPeriodSummaryDlg::UserBeginPrint(UINT wParam, LONG lParam)
{
	CDC *pDC = (CDC*)wParam;
	CPrintInfo *pInfo = (CPrintInfo*)lParam;
	
	PRINTDLG *pPdlg;
	pPdlg = new PRINTDLG;

	AfxGetApp()->GetPrinterDeviceDefaults(pPdlg);
	DEVMODE * lpDevMode = (DEVMODE*)::GlobalLock(pPdlg->hDevMode);
	LoadPrinterDevmode(&lpDevMode->dmPaperSize, &lpDevMode->dmOrientation, "OutputPeriodSummaryDlg");
	while(!pDC->ResetDC(lpDevMode))
	{
		::GlobalUnlock(pPdlg->hDevMode);
	}

	int tx = pDC->GetDeviceCaps(HORZRES);
	int ty = pDC->GetDeviceCaps(VERTRES);
	int nPageLines;
	if(tx > ty) 
		nPageLines = 31;  // 가로 출력
	else 
		nPageLines = 50; // 세로 출력

	int totline = m_grList.GetRowCount()-1; // 헤드 제외
	if(totline % nPageLines == 0) 
		m_nMaxPage = max(1, int(totline/nPageLines));
	else
		m_nMaxPage = max(1, int(totline/nPageLines)+1);
	pInfo->SetMaxPage(m_nMaxPage);
    pInfo->m_nCurPage = 1; // start printing at page# 1
}

void COutputPeriodSummaryDlg::UserPrint(UINT wParam, LONG lParam)
{
	CDC *pDC = (CDC*)wParam;
	CPrintInfo *pInfo = (CPrintInfo*)lParam;

	// Page의 가로/세로 Pixel을 구한다.
	int tx = pDC->GetDeviceCaps(HORZRES);
	int ty = pDC->GetDeviceCaps(VERTRES);

	int mx = int(tx/20);
	int my = int(ty/12);
	int nline=0;
	int nPageLines;
	if(tx > ty) nPageLines = 31; // 가로출력(최대 1개월치 31줄)
	else nPageLines = 50; // 세로출력 50줄
	int lgab = int((ty-2*my)/nPageLines);

	TEXTMETRIC tm;
	pDC->GetTextMetrics(&tm);
	int wi = (int)(tm.tmAveCharWidth*1);
	int hi = (int)(tm.tmHeight*1);

	CFont  lfont, sfont;
	CFont* oldfont;
	lfont.CreateFont(int(hi*1.1), int(wi*1.1), 0, 0, FW_BOLD,0,TRUE,0,DEFAULT_CHARSET,2,
						CLIP_DEFAULT_PRECIS, DEFAULT_QUALITY,
						FF_SCRIPT, sc.printFontName); //
	wi = (int)(tm.tmAveCharWidth*0.9);
	hi = (int)(tm.tmHeight*0.9);
	
	sfont.CreateFont(hi, wi, 0, 0, FW_MEDIUM,0,FALSE,0,DEFAULT_CHARSET,2,
						CLIP_DEFAULT_PRECIS, DEFAULT_QUALITY,
						FF_SCRIPT, sc.printFontName);

	CString strTitle, strTemp;
	//제목 인쇄
	oldfont = (CFont*)pDC->SelectObject(&lfont);
	CRect rect(mx, my-lgab, tx-mx, my);
	GetWindowText(strTitle);
	pDC->DrawText(strTitle, &rect, DT_CENTER | DT_SINGLELINE | DT_BOTTOM);
	pDC->SelectObject(&sfont);
	
	// 검색 내용 인쇄
	rect.SetRect(mx, my, tx-mx, my+lgab);
	strTitle.Format("[%s:%s, %s:%s]", 
		theApp.multiLang->GetTextItem(TDS_BRANCH), m_sOffice.Mid(GetCodeSize(m_sOffice)+3),
		theApp.multiLang->GetTextItem(TDS_DEPARTMENT), m_sPost.Mid(GetCodeSize(m_sPost)+3));
	pDC->DrawText(strTitle, &rect, DT_LEFT | DT_SINGLELINE | DT_BOTTOM);
	
	// 검색 날짜 인쇄
	strTitle.Format("[%s: ", theApp.multiLang->GetTextItem(TDC_SUMMARY_DATE));
	if(sc.sumPeriodType == 1 || sc.sumPeriodType == 2 ) // 주간 지계
	{
		strTemp.Format(theApp.multiLang->GetTextItem(TDF_SUMMARY_PRINTDATE), tSearchDate.GetYear(), tSearchDate.GetMonth());
		strTitle += strTemp;
		strTemp.Format("  %d%s", nSearchWeek, theApp.multiLang->GetTextItem(TDC_WEEK));
		strTitle += strTemp;
	}
	else // 월간일자
	{
		strTemp.Format(theApp.multiLang->GetTextItem(TDF_SUMMARY_PRINTDATE), tSearchDate.GetYear(), tSearchDate.GetMonth());
	}
	strTitle += "]";
	
	pDC->DrawText(strTitle, &rect, DT_RIGHT | DT_SINGLELINE | DT_BOTTOM);

	//리스트내용 인쇄
	m_grList.PrintGrid(pDC->m_hDC, tx, ty, mx, m_grList.GetColumnCount(), nPageLines, nPageLines*(pInfo->m_nCurPage-1));

	//페이지번호 인쇄
	strTemp.Format("%d / %d", pInfo->m_nCurPage, m_nMaxPage);
	rect.SetRect(0, my+(nPageLines+2)*lgab,tx,my+(nPageLines+3)*lgab);
	pDC->DrawText(strTemp, &rect, DT_CENTER | DT_SINGLELINE | DT_BOTTOM);
	
	pDC->SelectObject(oldfont);
	lfont.DeleteObject();
	sfont.DeleteObject();
}

void COutputPeriodSummaryDlg::UserEndPrint(UINT wParam, LONG lParam)
{
	CDC *pDC = (CDC*)wParam;
	CPrintInfo *pInfo = (CPrintInfo*)lParam;

	// 프린팅 폰트 삭제
}
void COutputPeriodSummaryDlg::UserClosePrint(UINT wParam, LONG lParam)
{
	m_bPrintPreview = false;
}

void COutputPeriodSummaryDlg::OnBtOutputConfig() 
{
	COutputConfigDlg	dlg;

	dlg.cntContent = cntContent;
	dlg.pDefContent = defContent;
	memcpy(dlg.useContent, useContent, sizeof(useContent));
	dlg.nPageContent = nPageContent;
	dlg.fSameMerge = fSameMerge;

	if(dlg.DoModal() == IDCANCEL) return;

	memcpy(useContent, dlg.useContent, sizeof(useContent));
	nPageContent = dlg.nPageContent;
	fSameMerge = dlg.fSameMerge;

	// 변경된 설정 처리
	SaveUseOutputConfig(); // 사용자 정의 옵션 저장
	RefreshListLayout();
}
