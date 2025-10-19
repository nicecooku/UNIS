// ModifyWorkResultDlg.cpp : implementation file
//

#include "stdafx.h"
#include "AceAccess.h"
#include "ModifyWorkResultDlg.h"
#include "ViewEmploye.h"
#include "GridFunc.h"
#include "PrePrintView.h"
#include "OutputConfigDlg.h"


#include "../Common/UWorkProc/UWorkDefine.h"
#include "../common/UWorkProc/UWorkProc.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

extern System_Config	sc;
/////////////////////////////////////////////////////////////////////////////
// CModifyWorkResultDlg dialog

CModifyWorkResultDlg::CModifyWorkResultDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CModifyWorkResultDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CModifyWorkResultDlg)
	m_sOffice = _T("");
	m_sPost = _T("");
	m_tPeriod1 = COleDateTime::GetCurrentTime();
	m_tPeriod2 = COleDateTime::GetCurrentTime();
	m_type = -1;
	//}}AFX_DATA_INIT
	m_pTemplate = NULL;
	m_bPrintPreview = false;
}


void CModifyWorkResultDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CModifyWorkResultDlg)
	DDX_Control(pDX, IDC_GR_LIST, m_grList);             // associate the grid window with a C++ object
	DDX_Control(pDX, IDC_FR_PERIOD, m_frPeriod);
	DDX_CBString(pDX, IDC_CB_OFFICE, m_sOffice);
	DDX_CBString(pDX, IDC_CB_POST, m_sPost);
	DDX_DateTimeCtrl(pDX, IDC_DT_PERIOD1, m_tPeriod1);
	DDX_DateTimeCtrl(pDX, IDC_DT_PERIOD2, m_tPeriod2);
	DDX_Radio(pDX, IDC_RB_TYPE0, m_type);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CModifyWorkResultDlg, CDialog)
	//{{AFX_MSG_MAP(CModifyWorkResultDlg)
	ON_BN_CLICKED(IDC_BT_SEARCH, OnBtSearch)
	ON_WM_DESTROY()
	ON_BN_CLICKED(IDC_BT_RESET_COLUMN, OnBtResetColumn)
	ON_WM_CTLCOLOR()
	ON_BN_CLICKED(IDC_BT_OUTPUT_CONFIG, OnBtOutputConfig)
	ON_BN_CLICKED(IDC_BT_SAVE, OnBtSave)
	ON_BN_CLICKED(IDC_BT_PROCESS, OnBtProcess)
	//}}AFX_MSG_MAP
	ON_NOTIFY(GVN_ENDLABELEDIT, IDC_GR_LIST, OnGridEndEdit)
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CModifyWorkResultDlg message handlers

BOOL CModifyWorkResultDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();

	CreateDefaultOutputConfig();
	LoadUseOutputConfig(); // 사용자 정의 옵션 읽음

	m_type = 0;
	// Color 지정
	m_crTxtNormal = RGB(0, 0, 0);  // 평일 문자색
	m_crTxtHoliday = RGB(255, 0, 0); // 휴일 문자색
	m_crBkDefault = RGB(255, 255, 255); // 기본 Cell
	m_crBkSpecial = RGB(0, 255, 0);  // 수정 Cell

	colUserID = colWorkDate = colModify = -1;
	colWorkIn = colWorkOut = -1;

	RefreshListLayout();

	RefreshControls();
	RefreshData();

	CString	str = theApp.GetProfileString("Work_Result", "Last_Proc_Date", "20010101");
	if(str < sc.wLastResultDate) str = sc.wLastResultDate;
	m_tPeriod1 = COleDateTime(atoi(str.Mid(0,4)), atoi(str.Mid(4,2)), atoi(str.Mid(6,2)), 0, 0, 0);
	m_tPeriod2 = m_tPeriod1;

	if(!LoadGridColumnWidth(m_grList, "CModifyWorkResultDlg")) OnBtResetColumn();

	UpdateData(FALSE);
	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CModifyWorkResultDlg::OnDestroy() 
{
	SaveGridColumnWidth(m_grList, "CModifyWorkResultDlg");
	CDialog::OnDestroy();
}

void CModifyWorkResultDlg::RefreshControls()
{
	// Title 변경
	SetWindowText(theApp.multiLang->GetTextItem(TDS_MODIFY_WORK_RESULT));

	// Text 변경
	GetDlgItem(IDC_BT_SEARCH)->SetWindowText(theApp.multiLang->GetTextItem(TDS_SEARCH));
	GetDlgItem(IDC_BT_OUTPUT_CONFIG)->SetWindowText(theApp.multiLang->GetTextItem(TDS_SETTINGS));
	GetDlgItem(IDC_BT_SAVE)->SetWindowText(theApp.multiLang->GetTextItem(TDC_SAVE));
	GetDlgItem(IDC_BT_PROCESS)->SetWindowText(theApp.multiLang->GetTextItem(TDC_PROCESS));

	GetDlgItem(IDC_BT_RESET_COLUMN)->SetWindowText(theApp.multiLang->GetTextItem(TDC_RESET_COLUMN2));
	GetDlgItem(IDC_ST_OFFICE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_BRANCH));
	GetDlgItem(IDC_ST_POST)->SetWindowText(theApp.multiLang->GetTextItem(TDS_DEPARTMENT));


	// 버턴 번경
	GetDlgItem(IDC_RB_TYPE0)->SetWindowText(theApp.multiLang->GetTextItem(TDC_SEARCH_TYPE0));
	GetDlgItem(IDC_RB_TYPE1)->SetWindowText(theApp.multiLang->GetTextItem(TDC_SEARCH_TYPE1));


	m_frPeriod.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE)
		.SetBackgroundColor(BACKCOLOR).SetBorderColor(FRAMEBORDER)
		.SetWindowText(theApp.multiLang->GetTextItem(TDC_SEARCH_PERIOD));
}

bool CModifyWorkResultDlg::RefreshData(LPCSTR code)
{
	SetCodeNameToCombo(GetDlgItem(IDC_CB_OFFICE), sc.listOffice);
	((CComboBox*)GetDlgItem(IDC_CB_OFFICE))->SetCurSel(0);
	SetCodeNameToCombo(GetDlgItem(IDC_CB_POST), sc.listPost);
	((CComboBox*)GetDlgItem(IDC_CB_POST))->SetCurSel(0);

	UpdateData(FALSE);
	return true;
}

void CModifyWorkResultDlg::RefreshListLayout()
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
		if(useContent[idx].nDefIndex == MODIFY_WORKRESULT_ID) colUserID = nCol;
		if(useContent[idx].nDefIndex == MODIFY_WORKRESULT_WORKDATE) colWorkDate = nCol;
		if(useContent[idx].nDefIndex == MODIFY_WORKRESULT_MODIFY) colModify = nCol;

		if(useContent[idx].nDefIndex == MODIFY_WORKRESULT_IN) colWorkIn = nCol;
		if(useContent[idx].nDefIndex == MODIFY_WORKRESULT_OUT) colWorkOut = nCol;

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

long CModifyWorkResultDlg::SetGridColumnProperty(BYTE defIndex)
{
	GridHeadData	gh;
	gh.nShort = defIndex;
	switch (defIndex)
	{
		case MODIFY_WORKRESULT_ID:
		case MODIFY_WORKRESULT_NAME:
		case MODIFY_WORKRESULT_UNIQUE:
		case MODIFY_WORKRESULT_OFFICE:
		case MODIFY_WORKRESULT_POST:
		case MODIFY_WORKRESULT_STAFF:
		case MODIFY_WORKRESULT_WORKDATE:
		case MODIFY_WORKRESULT_WEEKOFDAY:
		case MODIFY_WORKRESULT_SHIFT:
		case MODIFY_WORKRESULT_MODIFY:
			gh.fSort = 1; // Sort OK
			gh.nEdit = 0; // No Edit
			break;
		case MODIFY_WORKRESULT_IN:
		case MODIFY_WORKRESULT_OUT:
		case MODIFY_WORKRESULT_LATE:
		case MODIFY_WORKRESULT_LACK:
		case MODIFY_WORKRESULT_WT1IN:
		case MODIFY_WORKRESULT_WT1OUT:
		case MODIFY_WORKRESULT_WT1LATE:
		case MODIFY_WORKRESULT_WT1LACK:
		case MODIFY_WORKRESULT_WT1TIME:
		case MODIFY_WORKRESULT_WT2IN:
		case MODIFY_WORKRESULT_WT2OUT:
		case MODIFY_WORKRESULT_WT2LATE:
		case MODIFY_WORKRESULT_WT2LACK:
		case MODIFY_WORKRESULT_WT2TIME:
		case MODIFY_WORKRESULT_WT3IN:
		case MODIFY_WORKRESULT_WT3OUT:
		case MODIFY_WORKRESULT_WT3LATE:
		case MODIFY_WORKRESULT_WT3LACK:
		case MODIFY_WORKRESULT_WT3TIME:
		case MODIFY_WORKRESULT_WT4IN:
		case MODIFY_WORKRESULT_WT4OUT:
		case MODIFY_WORKRESULT_WT4LATE:
		case MODIFY_WORKRESULT_WT4LACK:
		case MODIFY_WORKRESULT_WT4TIME:
		case MODIFY_WORKRESULT_WT5IN:
		case MODIFY_WORKRESULT_WT5OUT:
		case MODIFY_WORKRESULT_WT5LATE:
		case MODIFY_WORKRESULT_WT5LACK:
		case MODIFY_WORKRESULT_WT5TIME:
		case MODIFY_WORKRESULT_WT6IN:
		case MODIFY_WORKRESULT_WT6OUT:
		case MODIFY_WORKRESULT_WT6LATE:
		case MODIFY_WORKRESULT_WT6LACK:
		case MODIFY_WORKRESULT_WT6TIME:
		case MODIFY_WORKRESULT_MONEY:
			gh.fSort = 1; // Sort OK
			gh.nEdit = 10; // Edit 10
			break;
		case MODIFY_WORKRESULT_REMARK:
			gh.fSort = 1; // Sort OK
			gh.nEdit = 255; // Edit 255
			break;
		default:
			gh.fSort = 0; // Sort NO
			gh.nEdit = 0; // Edit NO
			break;
	}
	return gh.value;
}


void CModifyWorkResultDlg::OnBtResetColumn()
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

void CModifyWorkResultDlg::CreateDefaultOutputConfig()
{
	nPageContent = 100; // 기본 ID페이지 구분없음
	fSameMerge = 0;  // Merge 사용안함.
	cntContent = 0;

	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDS_ID);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 80;
	defContent[cntContent].fOutput = 2; // 필수항목
	cntContent++;
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDS_NAME);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 80;
	defContent[cntContent].fOutput = 1; // 출력유무
	cntContent++;
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDS_UNIQUEID);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 80;
	defContent[cntContent].fOutput = 1; // 출력유무
	cntContent++;
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDS_BRANCH);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 80;
	defContent[cntContent].fOutput = 1; // 출력유무
	cntContent++;
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDS_DEPARTMENT);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 80;
	defContent[cntContent].fOutput = 1; // 출력유무
	cntContent++;
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDS_TITLE);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 80;
	defContent[cntContent].fOutput = 1; // 출력유무
	cntContent++;
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_WORKDATE);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 80;
	defContent[cntContent].fOutput = 2; // 필수항목
	cntContent++;
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_DAYOFWEEK);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 40;
	defContent[cntContent].fOutput = 1; // 출력유무
	cntContent++;
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_SHIFTNAME);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 80;
	defContent[cntContent].fOutput = 1; // 출력유무
	cntContent++;
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_INTIME);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 40;
	defContent[cntContent].fOutput = 1; // 출력유무
	cntContent++;
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_OUTTIME);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 40;
	defContent[cntContent].fOutput = 1; // 출력유무
	cntContent++;
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_LATETIME);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 40;
	defContent[cntContent].fOutput = 1; // 출력유무
	cntContent++;
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_LACKTIME);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 40;
	defContent[cntContent].fOutput = 1; // 출력유무
	cntContent++;
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_WT1IN);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 40;
	defContent[cntContent].fOutput = 0; // 출력유무
	cntContent++;
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_WT1OUT);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 40;
	defContent[cntContent].fOutput = 0; // 출력유무
	cntContent++;
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_WT1LATE);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 40;
	defContent[cntContent].fOutput = 0; // 출력유무
	cntContent++;
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_WT1LACK);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 40;
	defContent[cntContent].fOutput = 0; // 출력유무
	cntContent++;
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_WT1TIME);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 60;
	defContent[cntContent].fOutput = 1; // 출력유무
	cntContent++;
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_WT2IN);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 40;
	defContent[cntContent].fOutput = 0; // 출력유무
	cntContent++;
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_WT2OUT);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 40;
	defContent[cntContent].fOutput = 0; // 출력유무
	cntContent++;
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_WT2LATE);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 40;
	defContent[cntContent].fOutput = 0; // 출력유무
	cntContent++;
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_WT2LACK);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 40;
	defContent[cntContent].fOutput = 0; // 출력유무
	cntContent++;
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_WT2TIME);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 60;
	defContent[cntContent].fOutput = 1; // 출력유무
	cntContent++;
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_WT3IN);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 40;
	defContent[cntContent].fOutput = 0; // 출력유무
	cntContent++;
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_WT3OUT);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 40;
	defContent[cntContent].fOutput = 0; // 출력유무
	cntContent++;
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_WT3LATE);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 40; 
	defContent[cntContent].fOutput = 0; // 출력유무
	cntContent++;
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_WT3LACK);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 40; 
	defContent[cntContent].fOutput = 0; // 출력유무
	cntContent++;
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_WT3TIME);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 60; 
	defContent[cntContent].fOutput = 1; // 출력유무
	cntContent++;
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_WT4IN);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 40; 
	defContent[cntContent].fOutput = 0; // 출력유무
	cntContent++;
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_WT4OUT);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 40; 
	defContent[cntContent].fOutput = 0; // 출력유무
	cntContent++;
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_WT4LATE);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 40; 
	defContent[cntContent].fOutput = 0; // 출력유무
	cntContent++;
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_WT4LACK);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 40; 
	defContent[cntContent].fOutput = 0; // 출력유무
	cntContent++;
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_WT4TIME);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 60; 
	defContent[cntContent].fOutput = 1; // 출력유무
	cntContent++;
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_WT5IN);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 40; 
	defContent[cntContent].fOutput = 0; // 출력유무
	cntContent++;
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_WT5OUT);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 40; 
	defContent[cntContent].fOutput = 0; // 출력유무
	cntContent++;
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_WT5LATE);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 40; 
	defContent[cntContent].fOutput = 0; // 출력유무
	cntContent++;
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_WT5LACK);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 40; 
	defContent[cntContent].fOutput = 0; // 출력유무
	cntContent++;
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_WT5TIME);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 60; 
	defContent[cntContent].fOutput = 1; // 출력유무
	cntContent++;
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_WT6IN);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 40; 
	defContent[cntContent].fOutput = 0; // 출력유무
	cntContent++;
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_WT6OUT);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 40; 
	defContent[cntContent].fOutput = 0; // 출력유무
	cntContent++;
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_WT6LATE);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 40; 
	defContent[cntContent].fOutput = 0; // 출력유무
	cntContent++;
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_WT6LACK);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 40; 
	defContent[cntContent].fOutput = 0; // 출력유무
	cntContent++;
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_WT6TIME);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 60; 
	defContent[cntContent].fOutput = 1; // 출력유무
	cntContent++;
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_MONEY);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 60;
	defContent[cntContent].fOutput = 1; // 출력유무
	cntContent++;
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDS_MODIFY);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 40;
	defContent[cntContent].fOutput = 1; // 출력유무
	cntContent++;
	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDC_REMARK);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 80;
	defContent[cntContent].fOutput = 0; // 출력유무
	cntContent++; // 전체 갯수 표시
}

CString CModifyWorkResultDlg::GetContentString(BYTE idx, stWorkResult wr)
{
	CString str;

	switch (idx)
	{
		case MODIFY_WORKRESULT_ID:
			str = Val2Str(wr.uid, sc.uidCipher);
			break;
		case MODIFY_WORKRESULT_NAME:
			str = wr.name;
			break;
		case MODIFY_WORKRESULT_UNIQUE:
			str = wr.unique;
			break;
		case MODIFY_WORKRESULT_OFFICE:
			str = wr.nOffice;
			break;
		case MODIFY_WORKRESULT_POST:
			str = wr.nPost;
			break;
		case MODIFY_WORKRESULT_STAFF:
			str = wr.nStaff;
			break;
		case MODIFY_WORKRESULT_WORKDATE:
			str.Format("%.4s-%.2s-%.2s", &wr.workDate[0], &wr.workDate[4], &wr.workDate[6]);
			break;
		case MODIFY_WORKRESULT_WEEKOFDAY:
			str = sc.yoil[GetDayOfWeek(wr.workDate) - 1];
			break;
		case MODIFY_WORKRESULT_SHIFT:
			str = wr.nShift;
			break;
		case MODIFY_WORKRESULT_IN:
			str = ConvDHHMMfromMinute(wr.intime);
			break;
		case MODIFY_WORKRESULT_OUT:
			str = ConvDHHMMfromMinute(wr.outtime);
			break;
		case MODIFY_WORKRESULT_LATE:
			str = ConvHHMMfromMinute(wr.latetime);
			break;
		case MODIFY_WORKRESULT_LACK:
			str = ConvHHMMfromMinute(wr.lacktime);
			break;
		case MODIFY_WORKRESULT_WT1IN:
			str = ConvDHHMMfromMinute(wr.wt1in);
			break;
		case MODIFY_WORKRESULT_WT1OUT:
			str = ConvDHHMMfromMinute(wr.wt1out);
			break;
		case MODIFY_WORKRESULT_WT1LATE:
			str = ConvHHMMfromMinute(wr.wt1late);
			break;
		case MODIFY_WORKRESULT_WT1LACK:
			str = ConvHHMMfromMinute(wr.wt1lack);
			break;
		case MODIFY_WORKRESULT_WT1TIME:
			str = ConvHHMMfromMinute(wr.wt1time);
			break;
		case MODIFY_WORKRESULT_WT2IN:
			str = ConvDHHMMfromMinute(wr.wt2in);
			break;
		case MODIFY_WORKRESULT_WT2OUT:
			str = ConvDHHMMfromMinute(wr.wt2out);
			break;
		case MODIFY_WORKRESULT_WT2LATE:
			str = ConvHHMMfromMinute(wr.wt2late);
			break;
		case MODIFY_WORKRESULT_WT2LACK:
			str = ConvHHMMfromMinute(wr.wt2lack);
			break;
		case MODIFY_WORKRESULT_WT2TIME:
			str = ConvHHMMfromMinute(wr.wt2time);
			break;
		case MODIFY_WORKRESULT_WT3IN:
			str = ConvDHHMMfromMinute(wr.wt3in);
			break;
		case MODIFY_WORKRESULT_WT3OUT:
			str = ConvDHHMMfromMinute(wr.wt3out);
			break;
		case MODIFY_WORKRESULT_WT3LATE:
			str = ConvHHMMfromMinute(wr.wt3late);
			break;
		case MODIFY_WORKRESULT_WT3LACK:
			str = ConvHHMMfromMinute(wr.wt3lack);
			break;
		case MODIFY_WORKRESULT_WT3TIME:
			str = ConvHHMMfromMinute(wr.wt3time);
			break;
		case MODIFY_WORKRESULT_WT4IN:
			str = ConvDHHMMfromMinute(wr.wt4in);
			break;
		case MODIFY_WORKRESULT_WT4OUT:
			str = ConvDHHMMfromMinute(wr.wt4out);
			break;
		case MODIFY_WORKRESULT_WT4LATE:
			str = ConvHHMMfromMinute(wr.wt4late);
			break;
		case MODIFY_WORKRESULT_WT4LACK:
			str = ConvHHMMfromMinute(wr.wt4lack);
			break;
		case MODIFY_WORKRESULT_WT4TIME:
			str = ConvHHMMfromMinute(wr.wt4time);
			break;
		case MODIFY_WORKRESULT_WT5IN:
			str = ConvDHHMMfromMinute(wr.wt5in);
			break;
		case MODIFY_WORKRESULT_WT5OUT:
			str = ConvDHHMMfromMinute(wr.wt5out);
			break;
		case MODIFY_WORKRESULT_WT5LATE:
			str = ConvHHMMfromMinute(wr.wt5late);
			break;
		case MODIFY_WORKRESULT_WT5LACK:
			str = ConvHHMMfromMinute(wr.wt5lack);
			break;
		case MODIFY_WORKRESULT_WT5TIME:
			str = ConvHHMMfromMinute(wr.wt5time);
			break;
		case MODIFY_WORKRESULT_WT6IN:
			str = ConvDHHMMfromMinute(wr.wt6in);
			break;
		case MODIFY_WORKRESULT_WT6OUT:
			str = ConvDHHMMfromMinute(wr.wt6out);
			break;
		case MODIFY_WORKRESULT_WT6LATE:
			str = ConvHHMMfromMinute(wr.wt6late);
			break;
		case MODIFY_WORKRESULT_WT6LACK:
			str = ConvHHMMfromMinute(wr.wt6lack);
			break;
		case MODIFY_WORKRESULT_WT6TIME:
			str = ConvHHMMfromMinute(wr.wt6time);
			break;
		case MODIFY_WORKRESULT_MONEY:
		{
			CString strFmt;
			strFmt.Format("%%.%df", sc.moneyDigit);
			str.Format(strFmt, wr.paymoney);
		}	break;
		case MODIFY_WORKRESULT_MODIFY:
			if(wr.fmodify == 1) str = theApp.multiLang->GetTextItem(TDS_MODIFY);
			else str = "";
			break;
		case MODIFY_WORKRESULT_REMARK:
			str = wr.remark;
			break;
		default:
			str = "error"; //Error 표시
			break;
	}
	return str;
}

void CModifyWorkResultDlg::OnBtOutputConfig() 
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

void CModifyWorkResultDlg::LoadUseOutputConfig()
{
	CString str;
	str = theApp.GetProfileString("Content Option", "CModifyWorkResultDlg", "");
	if(str.GetLength() == (3 * cntContent)) // 전체 갯수 맞을때만 옵션처리
	{
		// Content 옵션 처리
		for(int idx=0; idx<cntContent; idx++)
		{
			useContent[idx].nDefIndex = atol(str.Mid(3*idx, 2));
			useContent[idx].fOutput = atol(str.Mid(3*idx+2, 1));
		}
		// 기타옵션 읽기
		str = theApp.GetProfileString("PageContent", "CModifyWorkResultDlg", "100"); // 페이지 구분 index(100:구분없음)
		nPageContent = atol(str);
		str = theApp.GetProfileString("SameMerge Option", "CModifyWorkResultDlg", "0");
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

void CModifyWorkResultDlg::SaveUseOutputConfig()
{
	CString str, strTemp;
	for(int idx=0; idx<cntContent; idx++)
	{
		strTemp.Format("%02d%d", useContent[idx].nDefIndex, useContent[idx].fOutput);
		str += strTemp;
	}
	theApp.WriteProfileString("Content Option", "CModifyWorkResultDlg", str);
	str.Format("%d", nPageContent);
	theApp.WriteProfileString("PageContent", "CModifyWorkResultDlg", str);
	str.Format("%d", fSameMerge);
	theApp.WriteProfileString("SameMerge Option", "CModifyWorkResultDlg", str);
}

HBRUSH CModifyWorkResultDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

// 지정 기간의 근태결과 읽어서 Grid에 표시함.
void CModifyWorkResultDlg::OnBtSearch() 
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

	if(GetDiffDays(sPeriod1, sPeriod2) > 31) // 기간 조회는 최대 한달치만 ==> 나중에 근태처리 및 수정시 제한이 필요함
	{
		GetDlgItem(IDC_DT_PERIOD2)->SetFocus();
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_BIG_PERIOD_31));
		return;
	}

	// 이전 자료 모두 삭제
	m_grList.DeleteAllRowItem();
	
	CString	str;
	// 조회 Query 문 작성
	CString	strQ;
	strQ.Format(" where C_WorkDate >= '%s' and C_WorkDate <= '%s'", sPeriod1, sPeriod2);
	if(m_type == 1) strQ += " and L_Complete = 0"; // 미완성 자료출력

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
	strQ += " order by L_UID, C_WorkDate";

	int nCol, nRow;
	stWorkResult	wr;
	long len, longLen = 4;
	bool bResult = true;
	BYTE retVal = theApp.udb.dbFetchRead("wWorkResult", 51, strQ,
					"L_UID", COL_LONG, &wr.uid, sizeof(wr.uid), &len,
					"C_Name", COL_VCHAR, wr.name, sizeof(wr.name), &len,
					"C_Unique", COL_VCHAR, wr.unique, sizeof(wr.unique), &len,
					"C_OfficeCode", COL_VCHAR, wr.cOffice, sizeof(wr.cOffice), &len,
					"C_OfficeName", COL_VCHAR, wr.nOffice, sizeof(wr.nOffice), &len,
					"C_PostCode", COL_VCHAR, wr.cPost, sizeof(wr.cPost), &len,
					"C_PostName", COL_VCHAR, wr.nPost, sizeof(wr.nPost), &len,
					"C_StaffCode", COL_VCHAR, wr.cStaff, sizeof(wr.cStaff), &len,
					"C_StaffName", COL_VCHAR, wr.nStaff, sizeof(wr.nStaff), &len,
					"C_WorkDate", COL_CHAR, wr.workDate, sizeof(wr.workDate), &len,
					"C_ShiftCode", COL_CHAR, wr.cShift, sizeof(wr.cShift), &len,
					"C_ShiftName", COL_VCHAR, wr.nShift, sizeof(wr.nShift), &len,
					"L_WorkState", COL_LONG, &wr.workState, longLen, &len,
					"L_Complete", COL_LONG, &wr.complete, longLen, &len,
					"L_InTime", COL_LONG, &wr.intime, longLen, &len,
					"L_OutTime", COL_LONG, &wr.outtime, longLen, &len,
					"L_LateTime", COL_LONG, &wr.latetime, longLen, &len,
					"L_LackTime", COL_LONG, &wr.lacktime, longLen, &len,
					"L_WT1In", COL_LONG, &wr.wt1in, longLen, &len,
					"L_WT1Out", COL_LONG, &wr.wt1out, longLen, &len,
					"L_WT1Late", COL_LONG, &wr.wt1late, longLen, &len,
					"L_WT1Lack", COL_LONG, &wr.wt1lack, longLen, &len,
					"L_WT1Time", COL_LONG, &wr.wt1time, longLen, &len,
					"L_WT2In", COL_LONG, &wr.wt2in, longLen, &len,
					"L_WT2Out", COL_LONG, &wr.wt2out, longLen, &len,
					"L_WT2Late", COL_LONG, &wr.wt2late, longLen, &len,
					"L_WT2Lack", COL_LONG, &wr.wt2lack, longLen, &len,
					"L_WT2Time", COL_LONG, &wr.wt2time, longLen, &len,
					"L_WT3In", COL_LONG, &wr.wt3in, longLen, &len,
					"L_WT3Out", COL_LONG, &wr.wt3out, longLen, &len,
					"L_WT3Late", COL_LONG, &wr.wt3late, longLen, &len,
					"L_WT3Lack", COL_LONG, &wr.wt3lack, longLen, &len,
					"L_WT3Time", COL_LONG, &wr.wt3time, longLen, &len,
					"L_WT4In", COL_LONG, &wr.wt4in, longLen, &len,
					"L_WT4Out", COL_LONG, &wr.wt4out, longLen, &len,
					"L_WT4Late", COL_LONG, &wr.wt4late, longLen, &len,
					"L_WT4Lack", COL_LONG, &wr.wt4lack, longLen, &len,
					"L_WT4Time", COL_LONG, &wr.wt4time, longLen, &len,
					"L_WT5In", COL_LONG, &wr.wt5in, longLen, &len,
					"L_WT5Out", COL_LONG, &wr.wt5out, longLen, &len,
					"L_WT5Late", COL_LONG, &wr.wt5late, longLen, &len,
					"L_WT5Lack", COL_LONG, &wr.wt5lack, longLen, &len,
					"L_WT5Time", COL_LONG, &wr.wt5time, longLen, &len,
					"L_WT6In", COL_LONG, &wr.wt6in, longLen, &len,
					"L_WT6Out", COL_LONG, &wr.wt6out, longLen, &len,
					"L_WT6Late", COL_LONG, &wr.wt6late, longLen, &len,
					"L_WT6Lack", COL_LONG, &wr.wt6lack, longLen, &len,
					"L_WT6Time", COL_LONG, &wr.wt6time, longLen, &len,
					"D_PayMoney", COL_DOUBLE, &wr.paymoney, sizeof(double), &len,
					"L_Modify", COL_LONG, &wr.fmodify, longLen, &len,
					"C_Remark", COL_VCHAR, wr.remark, sizeof(wr.remark), &len);
	while(retVal == RSP_OK)
	{
		memset(&wr, 0x00, sizeof(stWorkResult));
	
		nRow = -1; // Insert Row(-1:삽입전)
		retVal = theApp.udb.dbFetchGet();
		if(retVal == RSP_OK)
		{
			nCol = 1;
			for(int idx=0; idx < cntContent; idx++)
			{
				if(useContent[idx].fOutput == 0) continue;
				str = GetContentString(useContent[idx].nDefIndex, wr);
				if(nRow < 0) nRow = m_grList.InsertRow(str);
				else m_grList.SetItemText(nRow, nCol++, str);
			}
		}
	}
	if(retVal == RSP_ERROR)
	{
		theApp.udb.ErrorMessage("[FR:wWorkResult] Fail to get Work_Result.!!!");
		bResult = false;
	}
	theApp.udb.dbFetchEnd();
	
	m_grList.Invalidate();
}


void CModifyWorkResultDlg::OnGridEndEdit(NMHDR *pNotifyStruct, LRESULT* pResult)
{
	// 수정시 User ID 컬럼에 수정 플래그 저장
	NM_GRIDVIEW* pItem = (NM_GRIDVIEW*) pNotifyStruct;
	int nRow = pItem->iRow, nCol = pItem->iColumn;
	if(colUserID >= 0)
	{
		m_grList.SetItemData(nRow, colUserID, 1); // 첫 칼럼에 수정 플레그 처리
		m_grList.SetItemData(nRow, nCol, 1);	// 해당 컬럼에도 수정 플레그 처리

		if((colWorkIn > 0 && nCol == colWorkIn) || (colWorkOut > 0 && nCol == colWorkOut)) // 출퇴근시간 변경
		{
			m_grList.SetItemData(nRow, colUserID, 2); // 첫 칼럼에 수정 플레그 처리
		}
	}
	*pResult = 0;
}

bool CModifyWorkResultDlg::AddQueryForModifyContent(int nRow, int nCol, CString& strQuery)
{
	CString	strCol, strTemp;
	GridHeadData	gh;
	long	tm;

	strCol = m_grList.GetItemText(nRow, nCol);
	gh.value = m_grList.GetItemData(0, nCol); // 헤드부 정보얻음
	strTemp = "";
	switch (gh.nShort)
	{
		case MODIFY_WORKRESULT_IN:
			if((tm = ConvDHHMMtoMinute(strCol)) >= 0) strTemp.Format(", L_InTime = %d", tm); break;
		case MODIFY_WORKRESULT_OUT:
			if((tm = ConvDHHMMtoMinute(strCol)) >= 0) strTemp.Format(", L_OutTime = %d", tm); break;
		case MODIFY_WORKRESULT_LATE:
			if((tm = ConvHHMMtoMinute(strCol)) >= 0) strTemp.Format(", L_LateTime = %d", tm); break;
		case MODIFY_WORKRESULT_LACK:
			if((tm = ConvHHMMtoMinute(strCol)) >= 0) strTemp.Format(", L_LackTime = %d", tm); break;
		case MODIFY_WORKRESULT_WT1IN:
			if((tm = ConvDHHMMtoMinute(strCol)) >= 0) strTemp.Format(", L_WT1In = %d", tm); break;
		case MODIFY_WORKRESULT_WT1OUT:
			if((tm = ConvDHHMMtoMinute(strCol)) >= 0) strTemp.Format(", L_WT1Out = %d", tm); break;
		case MODIFY_WORKRESULT_WT1LATE:
			if((tm = ConvHHMMtoMinute(strCol)) >= 0) strTemp.Format(", L_WT1Late = %d", tm); break;
		case MODIFY_WORKRESULT_WT1LACK:
			if((tm = ConvHHMMtoMinute(strCol)) >= 0) strTemp.Format(", L_WT1Lack = %d", tm); break;
		case MODIFY_WORKRESULT_WT1TIME:
			if((tm = ConvHHMMtoMinute(strCol)) >= 0) strTemp.Format(", L_WT1Time = %d", tm); break;
		case MODIFY_WORKRESULT_WT2IN:
			if((tm = ConvDHHMMtoMinute(strCol)) >= 0) strTemp.Format(", L_WT2In = %d", tm); break;
		case MODIFY_WORKRESULT_WT2OUT:
			if((tm = ConvDHHMMtoMinute(strCol)) >= 0) strTemp.Format(", L_WT2Out = %d", tm); break;
		case MODIFY_WORKRESULT_WT2LATE:
			if((tm = ConvHHMMtoMinute(strCol)) >= 0) strTemp.Format(", L_WT2Late = %d", tm); break;
		case MODIFY_WORKRESULT_WT2LACK:
			if((tm = ConvHHMMtoMinute(strCol)) >= 0) strTemp.Format(", L_WT2Lack = %d", tm); break;
		case MODIFY_WORKRESULT_WT2TIME:
			if((tm = ConvHHMMtoMinute(strCol)) >= 0) strTemp.Format(", L_WT2Time = %d", tm); break;
		case MODIFY_WORKRESULT_WT3IN:
			if((tm = ConvDHHMMtoMinute(strCol)) >= 0) strTemp.Format(", L_WT3In = %d", tm); break;
		case MODIFY_WORKRESULT_WT3OUT:
			if((tm = ConvDHHMMtoMinute(strCol)) >= 0) strTemp.Format(", L_WT3Out = %d", tm); break;
		case MODIFY_WORKRESULT_WT3LATE:
			if((tm = ConvHHMMtoMinute(strCol)) >= 0) strTemp.Format(", L_WT3Late = %d", tm); break;
		case MODIFY_WORKRESULT_WT3LACK:
			if((tm = ConvHHMMtoMinute(strCol)) >= 0) strTemp.Format(", L_WT3Lack = %d", tm); break;
		case MODIFY_WORKRESULT_WT3TIME:
			if((tm = ConvHHMMtoMinute(strCol)) >= 0) strTemp.Format(", L_WT3Time = %d", tm); break;
		case MODIFY_WORKRESULT_WT4IN:
			if((tm = ConvDHHMMtoMinute(strCol)) >= 0) strTemp.Format(", L_WT4In = %d", tm); break;
		case MODIFY_WORKRESULT_WT4OUT:
			if((tm = ConvDHHMMtoMinute(strCol)) >= 0) strTemp.Format(", L_WT4Out = %d", tm); break;
		case MODIFY_WORKRESULT_WT4LATE:
			if((tm = ConvHHMMtoMinute(strCol)) >= 0) strTemp.Format(", L_WT4Late = %d", tm); break;
		case MODIFY_WORKRESULT_WT4LACK:
			if((tm = ConvHHMMtoMinute(strCol)) >= 0) strTemp.Format(", L_WT4Lack = %d", tm); break;
		case MODIFY_WORKRESULT_WT4TIME:
			if((tm = ConvHHMMtoMinute(strCol)) >= 0) strTemp.Format(", L_WT4Time = %d", tm); break;
		case MODIFY_WORKRESULT_WT5IN:
			if((tm = ConvDHHMMtoMinute(strCol)) >= 0) strTemp.Format(", L_WT5In = %d", tm); break;
		case MODIFY_WORKRESULT_WT5OUT:
			if((tm = ConvDHHMMtoMinute(strCol)) >= 0) strTemp.Format(", L_WT5Out = %d", tm); break;
		case MODIFY_WORKRESULT_WT5LATE:
			if((tm = ConvHHMMtoMinute(strCol)) >= 0) strTemp.Format(", L_WT5Late = %d", tm); break;
		case MODIFY_WORKRESULT_WT5LACK:
			if((tm = ConvHHMMtoMinute(strCol)) >= 0) strTemp.Format(", L_WT5Lack = %d", tm); break;
		case MODIFY_WORKRESULT_WT5TIME:
			if((tm = ConvHHMMtoMinute(strCol)) >= 0) strTemp.Format(", L_WT5Time = %d", tm); break;
		case MODIFY_WORKRESULT_WT6IN:
			if((tm = ConvDHHMMtoMinute(strCol)) >= 0) strTemp.Format(", L_WT6In = %d", tm); break;
		case MODIFY_WORKRESULT_WT6OUT:
			if((tm = ConvDHHMMtoMinute(strCol)) >= 0) strTemp.Format(", L_WT6Out = %d", tm); break;
		case MODIFY_WORKRESULT_WT6LATE:
			if((tm = ConvHHMMtoMinute(strCol)) >= 0) strTemp.Format(", L_WT6Late = %d", tm); break;
		case MODIFY_WORKRESULT_WT6LACK:
			if((tm = ConvHHMMtoMinute(strCol)) >= 0) strTemp.Format(", L_WT6Lack = %d", tm); break;
		case MODIFY_WORKRESULT_WT6TIME:
			if((tm = ConvHHMMtoMinute(strCol)) >= 0) strTemp.Format(", L_WT6Time = %d", tm); break;
		case MODIFY_WORKRESULT_MONEY:
			strTemp.Format(", D_PayMoney = %f", atof(strCol)); break;
		case MODIFY_WORKRESULT_REMARK:
			strTemp.Format(", C_Remark = '%s'", strCol); break;
	}
	if(strTemp == "") return false;
	strQuery += strTemp;
	return true;
}

void CModifyWorkResultDlg::OnBtSave() 
{
	if(colUserID < 0 || colWorkDate < 0) // 필수 항목 없음 ==> Update 못함.
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_ERROR_OBLIGATORY));
		return;
	}
	bool	bResult = true;
	CString	strQ;
	CString	str;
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
//			m_grList.RedrawCell(nRow, nCol);
		}
		if(str == "") continue; // 수정항목 없음
		
		// 실제 자료 Update
		CString sUserID, sWorkDate, strTemp;
		sUserID = m_grList.GetItemText(nRow, colUserID);
		strTemp = m_grList.GetItemText(nRow, colWorkDate);
		sWorkDate.Format("%s%s%s", strTemp.Mid(0,4), strTemp.Mid(5,2), strTemp.Mid(8,2));

		strQ.Format("update wWorkResult set L_Modify = 1 %s where L_UID = %d and C_WorkDate = '%s'", str, atol(sUserID), sWorkDate);
		
		BYTE retVal = theApp.udb.dbExecuteQuery(strQ);
		if(retVal == RSP_OK)
		{
			// 수정표시
			if(colModify >= 0)
			{
				m_grList.SetItemText(nRow, colModify, theApp.multiLang->GetTextItem(TDS_MODIFY));
				m_grList.RedrawCell(nRow, colModify);
			}
		}
		else
		{
			bResult = false;
			theApp.udb.ErrorMessage("[E:wWorkResult] Fail to Update Work Result.!!!");
			return;
		}
	}

	if(bResult)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_DONE_PROCESS), MB_OK | MB_ICONINFORMATION);
	}
}


void CModifyWorkResultDlg::OnBtProcess() 
{
	// 출퇴근 시간 수정된 기록에 대해서만 다시 근태처리함.
	// 근태 처리 프로세서 클레스 생성(필요 정보 전달)
	CString	sPeriod1, sPeriod2;
	sPeriod1.Format("%04d%02d%02d", m_tPeriod1.GetYear(), m_tPeriod1.GetMonth(), m_tPeriod1.GetDay());
	sPeriod2.Format("%04d%02d%02d", m_tPeriod2.GetYear(), m_tPeriod2.GetMonth(), m_tPeriod2.GetDay());
	if(sPeriod2 < sPeriod1)
	{
		GetDlgItem(IDC_DT_PERIOD1)->SetFocus();
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_ERR_PERIOD));
		return;
	}

	if(GetDiffDays(sPeriod1, sPeriod2) > 31) // 한번에 1달(최대 31일)까지만 허용
	{
		GetDlgItem(IDC_DT_PERIOD2)->SetFocus();
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_BIG_PERIOD_31));
		return;
	}

	CUWorkProc	uwp;
	if(!uwp.SetProcResultEnv(&theApp.udb, &sc, sPeriod1, sPeriod2))
	{
		AfxMessageBox(uwp.GetLastErrorString());
		return;
	}

	CListCtrlView *pListView = &((CViewEmploye*)theApp.pChildView[VIEW_EMPLOYE])->m_lclist;

	bool	bResult = true;
	stEmployeInfo	ei;
	long	inTime, outTime;
	CString	strCol, strUID, str;
	CString strWorkDate;
	int		nRow;
	int		nEmpRow;
	int		nCntRow = m_grList.GetRowCount();
	int		nCntCol = m_grList.GetColumnCount();
	long	nCodeLen;

	// 수정된 레코드만 근태 재처리함(colUserID 값에 따라 0:미수정, 1:일반 수정, 2:출퇴근 수정)
	for(nRow=1; nRow < nCntRow; nRow++)
	{
		if(m_grList.GetItemData(nRow, colUserID) != 2) continue; // 출퇴근 수정없음

		strCol = m_grList.GetItemText(nRow, colWorkIn);
		inTime = ConvDHHMMtoMinute(strCol);
		strCol = m_grList.GetItemText(nRow, colWorkOut);
		outTime = ConvDHHMMtoMinute(strCol);
		str = m_grList.GetItemText(nRow, colWorkDate);
		strWorkDate.Format("%s%s%s", str.Mid(0,4), str.Mid(5,2), str.Mid(8,2));
	
		// 근태 처리 위한 사원 정보 획득
		strUID = m_grList.GetItemText(nRow, colUserID);
		nEmpRow = pListView->FindItemWithString(EMP_ID, strUID);
		if(nEmpRow < 0) // List 변경됬음 ==> Error 처리 후 계속
		{
			m_grList.SetItemText(nRow, colModify, theApp.multiLang->GetTextItem(TDC_PROC_NO));
			m_grList.RedrawCell(nRow, colModify);
			bResult = false;
			m_grList.SetItemData(nRow, colUserID, 0); // 미수정으로 전환 ==> 추후 재 처리 안함
			continue;
		}
		memset(&ei, 0x00, sizeof stEmployeInfo);
		// 사원 기본 정보 얻기
		ei.uid = atol(strUID);
		strcpy(ei.name, pListView->GetItemText(nEmpRow, EMP_NAME));
		strcpy(ei.unique, pListView->GetItemText(nEmpRow, EMP_UNIQUE));
		// 사원 Office 정보얻기
		str = pListView->GetItemText(nEmpRow, EMP_OFFICE);
		nCodeLen = GetCodeSize(str);
		strcpy(ei.cOffice, str.Left(nCodeLen));
		if(str.GetLength() > (nCodeLen + 3)) strcpy(ei.nOffice, str.Mid(nCodeLen + 3));
		else strcpy(ei.nOffice, "");
		if(!strcmp(ei.cOffice, ""))
		{
			strcpy(ei.cOffice, NONE_DEFINED);
			strcpy(ei.nOffice, theApp.multiLang->GetTextItem(TDS_UNASSIGNED_CODE));
		}
		// 사원 Post 정보얻기
		str = pListView->GetItemText(nEmpRow, EMP_POST);
		nCodeLen = GetCodeSize(str);
		strcpy(ei.cPost, str.Left(nCodeLen));
		if(str.GetLength() > (nCodeLen + 3)) strcpy(ei.nPost, str.Mid(nCodeLen + 3));
		else strcpy(ei.nPost, "");
		if(!strcmp(ei.cPost, ""))
		{
			strcpy(ei.cPost, NONE_DEFINED);
			strcpy(ei.nPost, theApp.multiLang->GetTextItem(TDS_UNASSIGNED_CODE));
		}
		// 사원 Staff 정보얻기
		str = pListView->GetItemText(nEmpRow, EMP_STAFF);
		nCodeLen = GetCodeSize(str);
		strcpy(ei.cStaff, str.Left(nCodeLen));
		if(str.GetLength() > (nCodeLen + 3)) strcpy(ei.nStaff, str.Mid(nCodeLen + 3));
		else strcpy(ei.nStaff, "");
		if(!strcmp(ei.cStaff, ""))
		{
			strcpy(ei.cStaff, NONE_DEFINED);
			strcpy(ei.nStaff, theApp.multiLang->GetTextItem(TDS_UNASSIGNED_CODE));
		}
		// 사원 근태코드 얻기
		str = pListView->GetItemText(nEmpRow, EMP_WORK);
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
		// 사원 시급 코드 얻기
		str = pListView->GetItemText(nEmpRow, EMP_MONEY);
		if(str.GetLength() > 0)
		{
			strcpy(ei.cMoney, str.Left(4));
		}
		else
		{
			strcpy(ei.cMoney, NONE_DEFINED);
		}

		if(uwp.ProcWorkTimeForModify(&ei, strWorkDate, inTime, outTime))
		{
			// 항목 다시 읽어서 표시함
			ReloadGridItem(nRow, ei.uid, strWorkDate);
			m_grList.SetItemData(nRow, colUserID, 0); // 저장까지 완료된것으로 처리 ==> 추후 처리 및 저장에서 제외
		}
		else
		{
			AfxMessageBox(uwp.strLastError);
			m_grList.SetItemText(nRow, colModify, theApp.multiLang->GetTextItem(TDC_PROC_NG));
			m_grList.RedrawCell(nRow, colModify);
			bResult = false;
		}
	}

	if(bResult) // 작업 성공시 로컬 날짜 변경(로그온 관리범위가 전체이면 DB값도 변경)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_DONE_PROCESS), MB_OK | MB_ICONINFORMATION);
	}
	else
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_PROCESS));
	}
}

bool CModifyWorkResultDlg::ReloadGridItem(int nRow, long uid, LPCSTR strDate)
{

	CString	str;
	// 조회 Query 문 작성
	CString	strQ;
	strQ.Format(" where L_UID = %d and C_WorkDate = '%s'", uid, strDate);

	int nCol;
	long len, longLen = 4;
	bool bResult = true;
	stWorkResult	wr;
	memset(&wr, 0x00, sizeof(stWorkResult));

	BYTE retVal = theApp.udb.dbRecordRead("wWorkResult", 51, strQ,
					"L_UID", COL_LONG, &wr.uid, sizeof(wr.uid), &len,
					"C_Name", COL_VCHAR, wr.name, sizeof(wr.name), &len,
					"C_Unique", COL_VCHAR, wr.unique, sizeof(wr.unique), &len,
					"C_OfficeCode", COL_VCHAR, wr.cOffice, sizeof(wr.cOffice), &len,
					"C_OfficeName", COL_VCHAR, wr.nOffice, sizeof(wr.nOffice), &len,
					"C_PostCode", COL_VCHAR, wr.cPost, sizeof(wr.cPost), &len,
					"C_PostName", COL_VCHAR, wr.nPost, sizeof(wr.nPost), &len,
					"C_StaffCode", COL_VCHAR, wr.cStaff, sizeof(wr.cStaff), &len,
					"C_StaffName", COL_VCHAR, wr.nStaff, sizeof(wr.nStaff), &len,
					"C_WorkDate", COL_CHAR, wr.workDate, sizeof(wr.workDate), &len,
					"C_ShiftCode", COL_CHAR, wr.cShift, sizeof(wr.cShift), &len,
					"C_ShiftName", COL_VCHAR, wr.nShift, sizeof(wr.nShift), &len,
					"L_WorkState", COL_LONG, &wr.workState, longLen, &len,
					"L_Complete", COL_LONG, &wr.complete, longLen, &len,
					"L_InTime", COL_LONG, &wr.intime, longLen, &len,
					"L_OutTime", COL_LONG, &wr.outtime, longLen, &len,
					"L_LateTime", COL_LONG, &wr.latetime, longLen, &len,
					"L_LackTime", COL_LONG, &wr.lacktime, longLen, &len,
					"L_WT1In", COL_LONG, &wr.wt1in, longLen, &len,
					"L_WT1Out", COL_LONG, &wr.wt1out, longLen, &len,
					"L_WT1Late", COL_LONG, &wr.wt1late, longLen, &len,
					"L_WT1Lack", COL_LONG, &wr.wt1lack, longLen, &len,
					"L_WT1Time", COL_LONG, &wr.wt1time, longLen, &len,
					"L_WT2In", COL_LONG, &wr.wt2in, longLen, &len,
					"L_WT2Out", COL_LONG, &wr.wt2out, longLen, &len,
					"L_WT2Late", COL_LONG, &wr.wt2late, longLen, &len,
					"L_WT2Lack", COL_LONG, &wr.wt2lack, longLen, &len,
					"L_WT2Time", COL_LONG, &wr.wt2time, longLen, &len,
					"L_WT3In", COL_LONG, &wr.wt3in, longLen, &len,
					"L_WT3Out", COL_LONG, &wr.wt3out, longLen, &len,
					"L_WT3Late", COL_LONG, &wr.wt3late, longLen, &len,
					"L_WT3Lack", COL_LONG, &wr.wt3lack, longLen, &len,
					"L_WT3Time", COL_LONG, &wr.wt3time, longLen, &len,
					"L_WT4In", COL_LONG, &wr.wt4in, longLen, &len,
					"L_WT4Out", COL_LONG, &wr.wt4out, longLen, &len,
					"L_WT4Late", COL_LONG, &wr.wt4late, longLen, &len,
					"L_WT4Lack", COL_LONG, &wr.wt4lack, longLen, &len,
					"L_WT4Time", COL_LONG, &wr.wt4time, longLen, &len,
					"L_WT5In", COL_LONG, &wr.wt5in, longLen, &len,
					"L_WT5Out", COL_LONG, &wr.wt5out, longLen, &len,
					"L_WT5Late", COL_LONG, &wr.wt5late, longLen, &len,
					"L_WT5Lack", COL_LONG, &wr.wt5lack, longLen, &len,
					"L_WT5Time", COL_LONG, &wr.wt5time, longLen, &len,
					"L_WT6In", COL_LONG, &wr.wt6in, longLen, &len,
					"L_WT6Out", COL_LONG, &wr.wt6out, longLen, &len,
					"L_WT6Late", COL_LONG, &wr.wt6late, longLen, &len,
					"L_WT6Lack", COL_LONG, &wr.wt6lack, longLen, &len,
					"L_WT6Time", COL_LONG, &wr.wt6time, longLen, &len,
					"D_PayMoney", COL_DOUBLE, &wr.paymoney, sizeof(double), &len,
					"L_Modify", COL_LONG, &wr.fmodify, longLen, &len,
					"C_Remark", COL_VCHAR, wr.remark, sizeof(wr.remark), &len);
	if(retVal == RSP_OK)
	{
		nCol = 0;
		for(int idx=0; idx < cntContent; idx++)
		{
			if(useContent[idx].fOutput == 0) continue; // 표시안하는 아이템 ==> 통과
			str = GetContentString(useContent[idx].nDefIndex, wr);
			m_grList.SetItemText(nRow, nCol, str);
			m_grList.RedrawCell(nRow, nCol);
			nCol++;
		}
	}
	else if(retVal == RSP_ERROR)
	{
		theApp.udb.ErrorMessage("[R:wWorkResult] Fail to get Work_Result for process.!!!");
		bResult = false;
	}
	return bResult;
}

