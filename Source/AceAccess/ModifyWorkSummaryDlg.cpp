// ModifyWorkSummaryDlg.cpp : implementation file
//

#include "stdafx.h"
#include "AceAccess.h"
#include "ModifyWorkSummaryDlg.h"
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
// CModifyWorkSummaryDlg dialog

CModifyWorkSummaryDlg::CModifyWorkSummaryDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CModifyWorkSummaryDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CModifyWorkSummaryDlg)
	m_sOffice = _T("");
	m_sPost = _T("");
	m_tDate = COleDateTime::GetCurrentTime();
	m_nWeek = -1;
	//}}AFX_DATA_INIT
	m_pTemplate = NULL;
	m_bPrintPreview = false;
}


void CModifyWorkSummaryDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CModifyWorkSummaryDlg)
	DDX_Control(pDX, IDC_GR_LIST, m_grList);             // associate the grid window with a C++ object
	DDX_Control(pDX, IDC_FR_PERIOD, m_frPeriod);
	DDX_CBString(pDX, IDC_CB_OFFICE, m_sOffice);
	DDX_CBString(pDX, IDC_CB_POST, m_sPost);
	DDX_DateTimeCtrl(pDX, IDC_DT_DATE, m_tDate);
	DDX_CBIndex(pDX, IDC_CB_WEEK, m_nWeek);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CModifyWorkSummaryDlg, CDialog)
	//{{AFX_MSG_MAP(CModifyWorkSummaryDlg)
	ON_BN_CLICKED(IDC_BT_SEARCH, OnBtSearch)
	ON_WM_DESTROY()
	ON_BN_CLICKED(IDC_BT_RESET_COLUMN, OnBtResetColumn)
	ON_WM_CTLCOLOR()
	ON_BN_CLICKED(IDC_BT_OUTPUT_CONFIG, OnBtOutputConfig)
	ON_BN_CLICKED(IDC_BT_SAVE, OnBtSave)
	//}}AFX_MSG_MAP
	ON_NOTIFY(GVN_ENDLABELEDIT, IDC_GR_LIST, OnGridEndEdit)
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CModifyWorkSummaryDlg message handlers

BOOL CModifyWorkSummaryDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();

	CreateDefaultOutputConfig();
	LoadUseOutputConfig(); // 사용자 정의 옵션 읽음

	// Color 지정
	m_crTxtNormal = RGB(0, 0, 0);  // 평일 문자색
	m_crTxtHoliday = RGB(255, 0, 0); // 휴일 문자색
	m_crBkDefault = RGB(255, 255, 255); // 기본 Cell
	m_crBkSpecial = RGB(0, 255, 0);  // 수정 Cell

	colUserID = colModify = -1;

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
		m_nWeek = week -1;
	}
	else if(sc.sumPeriodType == 2)  // 2주간 집계
	{
		m_nWeek = week -1;
	}
	else //월간 집계
	{
	}

	if(!LoadGridColumnWidth(m_grList, "CModifyWorkSummaryDlg")) OnBtResetColumn();

	UpdateData(FALSE);
	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CModifyWorkSummaryDlg::OnDestroy() 
{
	SaveGridColumnWidth(m_grList, "CModifyWorkSummaryDlg");
	CDialog::OnDestroy();
}

void CModifyWorkSummaryDlg::RefreshControls()
{
	// Title 변경
	SetWindowText(theApp.multiLang->GetTextItem(TDS_MODIFY_WORK_SUMMARY));

	// Text 변경
	GetDlgItem(IDC_BT_SEARCH)->SetWindowText(theApp.multiLang->GetTextItem(TDS_SEARCH));
	GetDlgItem(IDC_BT_SAVE)->SetWindowText(theApp.multiLang->GetTextItem(TDC_SAVE));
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

bool CModifyWorkSummaryDlg::RefreshData(LPCSTR code)
{
	SetCodeNameToCombo(GetDlgItem(IDC_CB_OFFICE), sc.listOffice);
	((CComboBox*)GetDlgItem(IDC_CB_OFFICE))->SetCurSel(0);
	SetCodeNameToCombo(GetDlgItem(IDC_CB_POST), sc.listPost);
	((CComboBox*)GetDlgItem(IDC_CB_POST))->SetCurSel(0);

	UpdateData(FALSE);
	return true;
}

void CModifyWorkSummaryDlg::RefreshListLayout()
{
	// 모든 자료 삭제
	m_grList.DeleteAllItems();
	
	m_grList.SetRowCount(1);
	m_grList.SetFixedRowCount(1);
	// 전체 출력 Column 지정
	int nCol = 0;
	for(int idx=0; idx < cntContent; idx++)
	{
		// 필수 index  저장
		if(useContent[idx].nDefIndex == MODIFY_WORKSUMMARY_ID) colUserID = nCol;
		if(useContent[idx].nDefIndex == MODIFY_WORKSUMMARY_MODIFY) colModify = nCol;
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

long CModifyWorkSummaryDlg::SetGridColumnProperty(BYTE defIndex)
{
	GridHeadData	gh;
	gh.nShort = defIndex;
	switch (defIndex)
	{
		case MODIFY_WORKSUMMARY_ID:
		case MODIFY_WORKSUMMARY_NAME:
		case MODIFY_WORKSUMMARY_UNIQUE:
		case MODIFY_WORKSUMMARY_OFFICE:
		case MODIFY_WORKSUMMARY_POST:
		case MODIFY_WORKSUMMARY_STAFF:
		case MODIFY_WORKSUMMARY_WORKTYPE:
		case MODIFY_WORKSUMMARY_MODIFY:
			gh.fSort = 1; // Sort OK
			gh.nEdit = 0; // Edit NO
			break;
		case MODIFY_WORKSUMMARY_LATE:
		case MODIFY_WORKSUMMARY_LACK:
		case MODIFY_WORKSUMMARY_ST1LATE:
		case MODIFY_WORKSUMMARY_ST1LACK:
		case MODIFY_WORKSUMMARY_ST1TIME:
		case MODIFY_WORKSUMMARY_ST2LATE:
		case MODIFY_WORKSUMMARY_ST2LACK:
		case MODIFY_WORKSUMMARY_ST2TIME:
		case MODIFY_WORKSUMMARY_ST3LATE:
		case MODIFY_WORKSUMMARY_ST3LACK:
		case MODIFY_WORKSUMMARY_ST3TIME:
		case MODIFY_WORKSUMMARY_ST4LATE:
		case MODIFY_WORKSUMMARY_ST4LACK:
		case MODIFY_WORKSUMMARY_ST4TIME:
		case MODIFY_WORKSUMMARY_ST5LATE:
		case MODIFY_WORKSUMMARY_ST5LACK:
		case MODIFY_WORKSUMMARY_ST5TIME:
		case MODIFY_WORKSUMMARY_ST6LATE:
		case MODIFY_WORKSUMMARY_ST6LACK:
		case MODIFY_WORKSUMMARY_ST6TIME:
			gh.fSort = 1; // Sort OK
			gh.nEdit = 10; // Edit 10 digit
			break;
		case MODIFY_WORKSUMMARY_MONEY:
			gh.fSort = 1; // Sort OK
			gh.nEdit = 20; // Edit 10 digit
			break;
		case MODIFY_WORKSUMMARY_REMARK:
			gh.fSort = 1; // Sort OK
			gh.nEdit = 255; // Edit 255 digit
			break;
		default:
			gh.fSort = 0; // Sort NO
			gh.nEdit = 0; // Edit NO
			break;
	}
	return gh.value;
}

void CModifyWorkSummaryDlg::OnBtResetColumn()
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

void CModifyWorkSummaryDlg::CreateDefaultOutputConfig()
{
	nPageContent = 100; // 기본 ID페이지 구분없음
	fSameMerge = 0;  // Merge 사용안함.

	cntContent = 0; // MODIFY_WORKSUMMARY_ID
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDS_ID);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 80; 
	defContent[cntContent].fOutput = 2; // 필수항목
	cntContent++; // MODIFY_WORKSUMMARY_NAME
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDS_NAME);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 80; 
	defContent[cntContent].fOutput = 1; // 출력유무
	cntContent++; // MODIFY_WORKSUMMARY_UNIQUE
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDS_UNIQUEID);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 80; 
	defContent[cntContent].fOutput = 1; // 출력유무
	cntContent++; //MODIFY_WORKSUMMARY_OFFICE
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDS_BRANCH);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 80; 
	defContent[cntContent].fOutput = 1; // 출력유무
	cntContent++; // MODIFY_WORKSUMMARY_POST
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDS_DEPARTMENT);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 80; 
	defContent[cntContent].fOutput = 1; // 출력유무
	cntContent++; // MODIFY_WORKSUMMARY_STAFF
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDS_TITLE);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 80; 
	defContent[cntContent].fOutput = 1; // 출력유무
	cntContent++; // MODIFY_WORKSUMMARY_WORKTYPE
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_WORKNAME);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 80; 
	defContent[cntContent].fOutput = 1; // 출력유무
	cntContent++; // MODIFY_WORKSUMMARY_PERIOD
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_SUM_PERIOD);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 130; 
	defContent[cntContent].fOutput = 1; // 출력유무
	cntContent++; // MODIFY_WORKSUMMARY_LATE
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_LATETIME);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 40; 
	defContent[cntContent].fOutput = 1; // 출력유무
	cntContent++; // MODIFY_WORKSUMMARY_LACK
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_LACKTIME);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 40; 
	defContent[cntContent].fOutput = 1; // 출력유무
	cntContent++;// MODIFY_WORKSUMMARY_ST1LATE
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_WT1LATE);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 40; 
	defContent[cntContent].fOutput = 0; // 출력유무
	cntContent++; //MODIFY_WORKSUMMARY_ST1LACK
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_WT1LACK);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 40; 
	defContent[cntContent].fOutput = 0; // 출력유무
	cntContent++; //MODIFY_WORKSUMMARY_ST1TIME
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_WT1TIME);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 60; 
	defContent[cntContent].fOutput = 1; // 출력유무
	cntContent++;// MODIFY_WORKSUMMARY_ST2LATE
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_WT2LATE);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 40; 
	defContent[cntContent].fOutput = 0; // 출력유무
	cntContent++; //MODIFY_WORKSUMMARY_ST2LACK
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_WT2LACK);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 40; 
	defContent[cntContent].fOutput = 0; // 출력유무
	cntContent++; //MODIFY_WORKSUMMARY_ST2TIME
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_WT2TIME);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 60; 
	defContent[cntContent].fOutput = 1; // 출력유무
	cntContent++;// MODIFY_WORKSUMMARY_ST3LATE
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_WT3LATE);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 40; 
	defContent[cntContent].fOutput = 0; // 출력유무
	cntContent++; //MODIFY_WORKSUMMARY_ST3LACK
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_WT3LACK);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 40; 
	defContent[cntContent].fOutput = 0; // 출력유무
	cntContent++; //MODIFY_WORKSUMMARY_ST3TIME
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_WT3TIME);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 60; 
	defContent[cntContent].fOutput = 1; // 출력유무
	cntContent++;// MODIFY_WORKSUMMARY_ST4LATE
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_WT4LATE);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 40; 
	defContent[cntContent].fOutput = 0; // 출력유무
	cntContent++; //MODIFY_WORKSUMMARY_ST4LACK
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_WT4LACK);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 40; 
	defContent[cntContent].fOutput = 0; // 출력유무
	cntContent++; //MODIFY_WORKSUMMARY_ST4TIME
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_WT4TIME);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 60; 
	defContent[cntContent].fOutput = 1; // 출력유무
	cntContent++;// MODIFY_WORKSUMMARY_ST5LATE
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_WT5LATE);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 40; 
	defContent[cntContent].fOutput = 0; // 출력유무
	cntContent++; //MODIFY_WORKSUMMARY_ST5LACK
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_WT5LACK);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 40; 
	defContent[cntContent].fOutput = 0; // 출력유무
	cntContent++; //MODIFY_WORKSUMMARY_ST5TIME
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_WT5TIME);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 60; 
	defContent[cntContent].fOutput = 1; // 출력유무
	cntContent++;// MODIFY_WORKSUMMARY_ST6LATE
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_WT6LATE);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 40; 
	defContent[cntContent].fOutput = 0; // 출력유무
	cntContent++; //MODIFY_WORKSUMMARY_ST6LACK
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_WT6LACK);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 40; 
	defContent[cntContent].fOutput = 0; // 출력유무
	cntContent++; //MODIFY_WORKSUMMARY_ST6TIME
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_WT6TIME);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 60; 
	defContent[cntContent].fOutput = 1; // 출력유무
	cntContent++; //MODIFY_WORKSUMMARY_MONEY
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_MONEY);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 60; 
	defContent[cntContent].fOutput = 1; // 출력유무
	cntContent++; // MODIFY_WORKSUMMARY_MODIFY
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDS_MODIFY);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 40; 
	defContent[cntContent].fOutput = 1; // 출력유무
	cntContent++; // MODIFY_WORKSUMMARY_REMARK
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_REMARK);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 40; 
	defContent[cntContent].fOutput = 0; // 출력유무

	cntContent++; // 전체 갯수 표시
}

void CModifyWorkSummaryDlg::LoadUseOutputConfig()
{
	CString str;
	str = theApp.GetProfileString("Content Option", "CModifyWorkSummaryDlg", "");
	if(str.GetLength() == (3 * cntContent)) // 전체 갯수 맞을때만 옵션처리
	{
		// Content 옵션 처리
		for(int idx=0; idx<cntContent; idx++)
		{
			useContent[idx].nDefIndex = atol(str.Mid(3*idx, 2));
			useContent[idx].fOutput = atol(str.Mid(3*idx+2, 1));
		}
		// 기타옵션 읽기
		str = theApp.GetProfileString("PageContent", "CModifyWorkSummaryDlg", "100"); // 페이지 구분 index(100:구분없음)
		nPageContent = atol(str);
		str = theApp.GetProfileString("SameMerge Option", "CModifyWorkSummaryDlg", "0");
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

void CModifyWorkSummaryDlg::SaveUseOutputConfig()
{
	CString str, strTemp;
	for(int idx=0; idx<cntContent; idx++)
	{
		strTemp.Format("%02d%d", useContent[idx].nDefIndex, useContent[idx].fOutput);
		str += strTemp;
	}
	theApp.WriteProfileString("Content Option", "CModifyWorkSummaryDlg", str);
	str.Format("%d", nPageContent);
	theApp.WriteProfileString("PageContent", "CModifyWorkSummaryDlg", str);
	str.Format("%d", fSameMerge);
	theApp.WriteProfileString("SameMerge Option", "CModifyWorkSummaryDlg", str);
}

HBRUSH CModifyWorkSummaryDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

// 지정 기간의 근태결과 읽어서 Grid에 표시함.
void CModifyWorkSummaryDlg::OnBtSearch() 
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
	sLastSearchDate = str;

	// 미지정 사업장/부서 코드 생성
	char defOfficeCode[SIZE_OFFICE_CODE+1] = {0,};
	memset(defOfficeCode, '*', SIZE_CODE4);
	char defPostCode[SIZE_POST_CODE+1] = {0,};
	memset(defPostCode, '*', SIZE_CODE4);
	
	// 로그인 출력 범위 지정
	if(sc.logon.auth.mgrScope == 2) // 전체
	{
		str = "";
	}
	else if(sc.logon.auth.mgrScope == 1) //사업장
	{
		str.Format(" and (C_OfficeCode = '%s' or C_OfficeCode = '%s')", defOfficeCode, sc.logon.cOffice);
	}
	else // 부서
	{
		str.Format(" and (C_PostCode = '%s' or C_PostCode = '%s')", defPostCode, sc.logon.cPost);
	}
	strQ += str;

	//  선택에 따른 출력범위 지정
	if(m_sOffice.Left(GetCodeSize(m_sOffice)) != defOfficeCode)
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
		theApp.udb.ErrorMessage("[FR:wWorkSummary] Fail to get Work_Summary.!!!");
		bResult = false;
	}
	theApp.udb.dbFetchEnd();
	
	m_grList.Invalidate();
}

CString CModifyWorkSummaryDlg::GetContentString(BYTE idx, stWorkSummary ws)
{
	CString str;

	switch (idx)
	{
		case MODIFY_WORKSUMMARY_ID:
			str = Val2Str(ws.uid, sc.uidCipher);
			break;
		case MODIFY_WORKSUMMARY_NAME:
			str = ws.name;
			break;
		case MODIFY_WORKSUMMARY_UNIQUE:
			str = ws.unique;
			break;
		case MODIFY_WORKSUMMARY_OFFICE:
			str = ws.nOffice;
			break;
		case MODIFY_WORKSUMMARY_POST:
			str = ws.nPost;
			break;
		case MODIFY_WORKSUMMARY_STAFF:
			str = ws.nStaff;
			break;
		case MODIFY_WORKSUMMARY_WORKTYPE:
			str = ws.nWork;
			break;
		case MODIFY_WORKSUMMARY_PERIOD:
			str.Format("%.4s/%.2s/%.2s ~ %.4s/%.2s/%.2s", 
				&ws.period1[0], &ws.period1[4], &ws.period1[6], &ws.period2[0], &ws.period2[4], &ws.period2[6]); 
			break;
		case MODIFY_WORKSUMMARY_LATE:
			str = ConvHHMMfromMinute(ws.latetime);
			break;
		case MODIFY_WORKSUMMARY_LACK:
			str = ConvHHMMfromMinute(ws.lacktime);
			break;
		case MODIFY_WORKSUMMARY_ST1LATE:
			str = ConvHHMMfromMinute(ws.st1late);
			break;
		case MODIFY_WORKSUMMARY_ST1LACK:
			str = ConvHHMMfromMinute(ws.st1lack);
			break;
		case MODIFY_WORKSUMMARY_ST1TIME:
			str = ConvHHMMfromMinute(ws.st1time);
			break;
		case MODIFY_WORKSUMMARY_ST2LATE:
			str = ConvHHMMfromMinute(ws.st2late);
			break;
		case MODIFY_WORKSUMMARY_ST2LACK:
			str = ConvHHMMfromMinute(ws.st2lack);
			break;
		case MODIFY_WORKSUMMARY_ST2TIME:
			str = ConvHHMMfromMinute(ws.st2time);
			break;
		case MODIFY_WORKSUMMARY_ST3LATE:
			str = ConvHHMMfromMinute(ws.st3late);
			break;
		case MODIFY_WORKSUMMARY_ST3LACK:
			str = ConvHHMMfromMinute(ws.st3lack);
			break;
		case MODIFY_WORKSUMMARY_ST3TIME:
			str = ConvHHMMfromMinute(ws.st3time);
			break;
		case MODIFY_WORKSUMMARY_ST4LATE:
			str = ConvHHMMfromMinute(ws.st4late);
			break;
		case MODIFY_WORKSUMMARY_ST4LACK:
			str = ConvHHMMfromMinute(ws.st4lack);
			break;
		case MODIFY_WORKSUMMARY_ST4TIME:
			str = ConvHHMMfromMinute(ws.st4time);
			break;
		case MODIFY_WORKSUMMARY_ST5LATE:
			str = ConvHHMMfromMinute(ws.st5late);
			break;
		case MODIFY_WORKSUMMARY_ST5LACK:
			str = ConvHHMMfromMinute(ws.st5lack);
			break;
		case MODIFY_WORKSUMMARY_ST5TIME:
			str = ConvHHMMfromMinute(ws.st5time);
			break;
		case MODIFY_WORKSUMMARY_ST6LATE:
			str = ConvHHMMfromMinute(ws.st6late);
			break;
		case MODIFY_WORKSUMMARY_ST6LACK:
			str = ConvHHMMfromMinute(ws.st6lack);
			break;
		case MODIFY_WORKSUMMARY_ST6TIME:
			str = ConvHHMMfromMinute(ws.st6time);
			break;
		case MODIFY_WORKSUMMARY_MONEY:
		{
			CString strFmt;
			strFmt.Format("%%.%df", sc.moneyDigit);
			str.Format(strFmt, ws.paymoney);
		}	break;
		case MODIFY_WORKSUMMARY_MODIFY:
			if(ws.fmodify == 1) str = theApp.multiLang->GetTextItem(TDS_MODIFY);
			else str = "";
			break;
		case MODIFY_WORKSUMMARY_REMARK:
			str = ws.remark;
			break;
		default:
			str = "error"; //Error 표시
			break;
	}
	return str;
}

void CModifyWorkSummaryDlg::OnBtOutputConfig() 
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

void CModifyWorkSummaryDlg::OnGridEndEdit(NMHDR *pNotifyStruct, LRESULT* pResult)
{
	// 수정시 User ID 컬럼에 수정 플래그 저장
	NM_GRIDVIEW* pItem = (NM_GRIDVIEW*) pNotifyStruct;
	int nRow = pItem->iRow, nCol = pItem->iColumn;
	if(colUserID >= 0)
	{
		m_grList.SetItemData(nRow, colUserID, 1); // 첫 칼럼에 수정 플레그 처리
		m_grList.SetItemData(nRow, nCol, 1);	// 해당 컬럼에도 수정 플레그 처리
	}
	*pResult = 0;
}

bool CModifyWorkSummaryDlg::AddQueryForModifyContent(int nRow, int nCol, CString& strQuery)
{
	CString	strCol, strTemp;
	GridHeadData	gh;
	long	tm;

	strCol = m_grList.GetItemText(nRow, nCol);
	gh.value = m_grList.GetItemData(0, nCol); // 헤드부 정보얻음
	strTemp = "";
	switch (gh.nShort)
	{
		case MODIFY_WORKSUMMARY_LATE:
			if((tm = ConvHHMMtoMinute(strCol)) >= 0) strTemp.Format(", L_LateTime = %d", tm); break;
		case MODIFY_WORKSUMMARY_LACK:
			if((tm = ConvHHMMtoMinute(strCol)) >= 0) strTemp.Format(", L_LackTime = %d", tm); break;
		case MODIFY_WORKSUMMARY_ST1LATE:
			if((tm = ConvHHMMtoMinute(strCol)) >= 0) strTemp.Format(", L_ST1Late = %d", tm); break;
		case MODIFY_WORKSUMMARY_ST1LACK:
			if((tm = ConvHHMMtoMinute(strCol)) >= 0) strTemp.Format(", L_ST1Lack = %d", tm); break;
		case MODIFY_WORKSUMMARY_ST1TIME:
			if((tm = ConvHHMMtoMinute(strCol)) >= 0) strTemp.Format(", L_ST1Time = %d", tm); break;
		case MODIFY_WORKSUMMARY_ST2LATE:
			if((tm = ConvHHMMtoMinute(strCol)) >= 0) strTemp.Format(", L_ST2Late = %d", tm); break;
		case MODIFY_WORKSUMMARY_ST2LACK:
			if((tm = ConvHHMMtoMinute(strCol)) >= 0) strTemp.Format(", L_ST2Lack = %d", tm); break;
		case MODIFY_WORKSUMMARY_ST2TIME:
			if((tm = ConvHHMMtoMinute(strCol)) >= 0) strTemp.Format(", L_ST2Time = %d", tm); break;
		case MODIFY_WORKSUMMARY_ST3LATE:
			if((tm = ConvHHMMtoMinute(strCol)) >= 0) strTemp.Format(", L_ST3Late = %d", tm); break;
		case MODIFY_WORKSUMMARY_ST3LACK:
			if((tm = ConvHHMMtoMinute(strCol)) >= 0) strTemp.Format(", L_ST3Lack = %d", tm); break;
		case MODIFY_WORKSUMMARY_ST3TIME:
			if((tm = ConvHHMMtoMinute(strCol)) >= 0) strTemp.Format(", L_ST3Time = %d", tm); break;
		case MODIFY_WORKSUMMARY_ST4LATE:
			if((tm = ConvHHMMtoMinute(strCol)) >= 0) strTemp.Format(", L_ST4Late = %d", tm); break;
		case MODIFY_WORKSUMMARY_ST4LACK:
			if((tm = ConvHHMMtoMinute(strCol)) >= 0) strTemp.Format(", L_ST4Lack = %d", tm); break;
		case MODIFY_WORKSUMMARY_ST4TIME:
			if((tm = ConvHHMMtoMinute(strCol)) >= 0) strTemp.Format(", L_ST4Time = %d", tm); break;
		case MODIFY_WORKSUMMARY_ST5LATE:
			if((tm = ConvHHMMtoMinute(strCol)) >= 0) strTemp.Format(", L_ST5Late = %d", tm); break;
		case MODIFY_WORKSUMMARY_ST5LACK:
			if((tm = ConvHHMMtoMinute(strCol)) >= 0) strTemp.Format(", L_ST5Lack = %d", tm); break;
		case MODIFY_WORKSUMMARY_ST5TIME:
			if((tm = ConvHHMMtoMinute(strCol)) >= 0) strTemp.Format(", L_ST5Time = %d", tm); break;
		case MODIFY_WORKSUMMARY_ST6LATE:
			if((tm = ConvHHMMtoMinute(strCol)) >= 0) strTemp.Format(", L_ST6Late = %d", tm); break;
		case MODIFY_WORKSUMMARY_ST6LACK:
			if((tm = ConvHHMMtoMinute(strCol)) >= 0) strTemp.Format(", L_ST6Lack = %d", tm); break;
		case MODIFY_WORKSUMMARY_ST6TIME:
			if((tm = ConvHHMMtoMinute(strCol)) >= 0) strTemp.Format(", L_ST6Time = %d", tm); break;
		case MODIFY_WORKSUMMARY_MONEY:
			strTemp.Format(", D_PayMoney = %f", atof(strCol)); break;
		case MODIFY_WORKSUMMARY_REMARK:
			strTemp.Format(", C_Remark = '%s'", strCol); break;
	}
	if(strTemp == "") return false;
	strQuery += strTemp;
	return true;
}

void CModifyWorkSummaryDlg::OnBtSave() 
{
	if(colUserID < 0 ) // 필수 항목 없음 ==> Update 못함.
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_ERROR_OBLIGATORY));
		return;
	}
	bool	bResult = true;
	CString	strQ;
	CString	strMsg;
	CString	str;
	CString	strCode;
	int nRow, nCol;
	int nCntRow = m_grList.GetRowCount();
	int nCntCol = m_grList.GetColumnCount();

	// 수정된 코드 이상 체크
	for(nRow=1; nRow < nCntRow; nRow++)
	{
		if(m_grList.GetItemData(nRow, colUserID) == 0) continue; // 수정된것 없음
		str = "";
		for(nCol=0; nCol<nCntCol; nCol++)
		{
			if(nCol == colUserID || m_grList.GetItemData(nRow, nCol) == 0) continue; // 미수정 항목 건너뜀(ID 컬럼은 수정플레그임)
			if(!AddQueryForModifyContent(nRow, nCol, str))
			{
				AfxMessageBox(theApp.multiLang->GetTextItem(TDS_ERROR_CONTENT));
				m_grList.SetSelectCell(nRow, nCol);
				return;
			}
		}
		if(str == "") continue; // 수정항목 없음
		
		// 실제 자료 Update(SumDate는 최종 서치 날짜에서 생성함)
		CString sUserID;
		sUserID = m_grList.GetItemText(nRow, colUserID);
		strQ.Format("update wWorkSummary set L_Modify = 1 %s where L_UID = %d and C_SumDate = '%s'", str, atol(sUserID), sLastSearchDate);
		
		BYTE retVal = theApp.udb.dbExecuteQuery(strQ);
		if(retVal == RSP_OK)
		{
			// 수정표시
			if(colModify >= 0) m_grList.SetItemText(nRow, colModify, theApp.multiLang->GetTextItem(TDS_MODIFY));
		}
		else
		{
			theApp.udb.ErrorMessage("[E:wWorkSummary] Fail to Update Work Summary.!!!");
			return;
		}
	}
	AfxMessageBox(theApp.multiLang->GetTextItem(TDS_DONE_PROCESS));
}
