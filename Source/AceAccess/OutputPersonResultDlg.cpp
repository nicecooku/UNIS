// OutputPersonResultDlg.cpp : implementation file
//

#include "stdafx.h"
#include "AceAccess.h"
#include "OutputPersonResultDlg.h"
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
// COutputPersonResultDlg dialog

COutputPersonResultDlg::COutputPersonResultDlg(CWnd* pParent /*=NULL*/)
	: CDialog(COutputPersonResultDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(COutputPersonResultDlg)
	m_tPeriod1 = COleDateTime::GetCurrentTime();
	m_tPeriod2 = COleDateTime::GetCurrentTime();
	m_type = -1;
	m_sEmploye = _T("");
	m_scCdKey = _T("");
	//}}AFX_DATA_INIT
	m_pTemplate = NULL;
	m_bPrintPreview = false;
}


void COutputPersonResultDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(COutputPersonResultDlg)
	DDX_Control(pDX, IDC_CB_EMPLOYE, m_cbUser);
	DDX_Control(pDX, IDC_GR_LIST, m_grList);             // associate the grid window with a C++ object
	DDX_Control(pDX, IDC_FR_PERIOD, m_frPeriod);
	DDX_DateTimeCtrl(pDX, IDC_DT_PERIOD1, m_tPeriod1);
	DDX_DateTimeCtrl(pDX, IDC_DT_PERIOD2, m_tPeriod2);
	DDX_Radio(pDX, IDC_RB_TYPE0, m_type);
	DDX_CBString(pDX, IDC_CB_EMPLOYE, m_sEmploye);
	DDX_Text(pDX, IDC_ED_SCKEY, m_scCdKey);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(COutputPersonResultDlg, CDialog)
	//{{AFX_MSG_MAP(COutputPersonResultDlg)
	ON_BN_CLICKED(IDC_BT_SEARCH, OnBtSearch)
	ON_WM_DESTROY()
	ON_BN_CLICKED(IDC_BT_RESET_COLUMN, OnBtResetColumn)
	ON_WM_CTLCOLOR()
	ON_BN_CLICKED(IDC_BT_FILESAVE, OnBtFileSave)
	ON_BN_CLICKED(IDC_BT_PAPER, OnBtPaper)
	ON_BN_CLICKED(IDC_BT_PRINT, OnBtPrint)
	ON_COMMAND(ID_FILE_PRINT, OnFilePrint)
	ON_BN_CLICKED(IDC_BT_OUTPUT_CONFIG, OnBtOutputConfig)
	ON_EN_CHANGE(IDC_ED_SCKEY, OnChangeEdSckey)
	//}}AFX_MSG_MAP
	ON_MESSAGE(WM_USER_BEGINPRINT,	UserBeginPrint)
	ON_MESSAGE(WM_USER_PRINT,		UserPrint)
	ON_MESSAGE(WM_USER_ENDPRINT,	UserEndPrint)
	ON_MESSAGE(WM_USER_CLOSEPRINT,	UserClosePrint)
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// COutputPersonResultDlg message handlers

BOOL COutputPersonResultDlg::OnInitDialog() 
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

	RefreshListLayout();

	RefreshControls();
	RefreshData();

	CString	str = theApp.GetProfileString("Work_Result", "Last_Proc_Date", "20010101");
	if(str < sc.wLastResultDate) str = sc.wLastResultDate;
	m_tPeriod1 = COleDateTime(atoi(str.Mid(0,4)), atoi(str.Mid(4,2)), atoi(str.Mid(6,2)), 0, 0, 0);
	m_tPeriod2 = m_tPeriod1;

	if(!LoadGridColumnWidth(m_grList, "COutputPersonResultDlg")) OnBtResetColumn();

	RECT	rc;
	GetWindowRect(&rc);
	frMin.cx = rc.right - rc.left;
	frMin.cy = rc.bottom - rc.top;
	UpdateData(FALSE);
	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void COutputPersonResultDlg::OnDestroy() 
{
	SaveGridColumnWidth(m_grList, "COutputPersonResultDlg");
	CDialog::OnDestroy();
}

void COutputPersonResultDlg::RefreshListLayout()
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

long COutputPersonResultDlg::SetGridColumnProperty(BYTE defIndex)
{
	GridHeadData	gh;

	// 모두 소트가능, 편집 불가능
	gh.fSort = 1; // Sort OK
	gh.nEdit = 0; // Edit NO

	return gh.value;
}

void COutputPersonResultDlg::OnBtResetColumn()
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

void COutputPersonResultDlg::CreateDefaultOutputConfig()
{
	nPageContent = 100; // 기본 ID페이지 구분없음
	fSameMerge = 0;  // Merge 사용안함.
	cntContent = 0;

	defContent[cntContent].strTitle = theApp.multiLang->GetTextItem(TDS_ID);
	defContent[cntContent].nDefIndex = cntContent;
	defContent[cntContent].nColSize = 80;
	defContent[cntContent].fOutput = 1; // 출력유무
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

void COutputPersonResultDlg::LoadUseOutputConfig()
{
	CString str;
	str = theApp.GetProfileString("Content Option", "COutputPersonResultDlg", "");
	if(str.GetLength() == (3 * cntContent)) // 전체 갯수 맞을때만 옵션처리
	{
		// Content 옵션 처리
		for(int idx=0; idx<cntContent; idx++)
		{
			useContent[idx].nDefIndex = atol(str.Mid(3*idx, 2));
			useContent[idx].fOutput = atol(str.Mid(3*idx+2, 1));
		}
		// 기타옵션 읽기
		str = theApp.GetProfileString("PageContent", "COutputPersonResultDlg", "100"); // 페이지 구분 index(100:구분없음)
		nPageContent = atol(str);
		str = theApp.GetProfileString("SameMerge Option", "COutputPersonResultDlg", "0");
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

void COutputPersonResultDlg::SaveUseOutputConfig()
{
	CString str, strTemp;
	for(int idx=0; idx<cntContent; idx++)
	{
		strTemp.Format("%02d%d", useContent[idx].nDefIndex, useContent[idx].fOutput);
		str += strTemp;
	}
	theApp.WriteProfileString("Content Option", "COutputPersonResultDlg", str);
	str.Format("%d", nPageContent);
	theApp.WriteProfileString("PageContent", "COutputPersonResultDlg", str);
	str.Format("%d", fSameMerge);
	theApp.WriteProfileString("SameMerge Option", "COutputPersonResultDlg", str);
}

void COutputPersonResultDlg::RefreshControls()
{
	// Title 변경
	SetWindowText(theApp.multiLang->GetTextItem(TDS_OUTPUT_PERSON_RESULT));

	// Text 변경
	GetDlgItem(IDC_BT_SEARCH)->SetWindowText(theApp.multiLang->GetTextItem(TDS_SEARCH));
	GetDlgItem(IDC_BT_FILESAVE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_FILESAVE));
	GetDlgItem(IDC_BT_PRINT)->SetWindowText(theApp.multiLang->GetTextItem(TDM_PRINT));
	GetDlgItem(IDC_BT_PAPER)->SetWindowText(theApp.multiLang->GetTextItem(TDM_PAPER));
	GetDlgItem(IDC_BT_OUTPUT_CONFIG)->SetWindowText(theApp.multiLang->GetTextItem(TDS_SETTINGS));

	GetDlgItem(IDC_BT_RESET_COLUMN)->SetWindowText(theApp.multiLang->GetTextItem(TDC_RESET_COLUMN2));
	GetDlgItem(IDC_ST_EMPLOYE)->SetWindowText(theApp.multiLang->GetTextItem(TDC_SELECT_EMPLOYE));


	// 버턴 번경
	GetDlgItem(IDC_RB_TYPE0)->SetWindowText(theApp.multiLang->GetTextItem(TDC_SEARCH_TYPE0));
	GetDlgItem(IDC_RB_TYPE1)->SetWindowText(theApp.multiLang->GetTextItem(TDC_SEARCH_TYPE1));


	m_frPeriod.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE)
		.SetBackgroundColor(BACKCOLOR).SetBorderColor(FRAMEBORDER)
		.SetWindowText(theApp.multiLang->GetTextItem(TDC_SEARCH_PERIOD));
}

bool COutputPersonResultDlg::RefreshData(LPCSTR code)
{
	// View에 있는 사용자만 Combo에 표시
	CString strID, strName, str;
	long nCount = ((CViewEmploye*)theApp.pChildView[VIEW_EMPLOYE])->m_lclist.GetItemCount();
	for(int i=0; i < nCount; i++)
	{
		strID = ((CViewEmploye*)theApp.pChildView[VIEW_EMPLOYE])->m_lclist.GetItemText(i, EMP_ID);
		strName = ((CViewEmploye*)theApp.pChildView[VIEW_EMPLOYE])->m_lclist.GetItemText(i, EMP_NAME);
		str.Format("%s : %s", strID, strName);
		((CComboBox*)GetDlgItem(IDC_CB_EMPLOYE))->AddString(str);
	}
	return true;
}

HBRUSH COutputPersonResultDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

// 지정 기간의 근태결과 읽어서 Grid에 표시함.
void COutputPersonResultDlg::OnBtSearch() 
{
	UpdateData(TRUE);

	if(m_sEmploye.GetLength() == 0)
	{
		GetDlgItem(IDC_CB_EMPLOYE)->SetFocus();
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_NONE_SELECT_USER));
		return;
	}

	CString	sPeriod1, sPeriod2;
	sPeriod1.Format("%04d%02d%02d", m_tPeriod1.GetYear(), m_tPeriod1.GetMonth(), m_tPeriod1.GetDay());
	sPeriod2.Format("%04d%02d%02d", m_tPeriod2.GetYear(), m_tPeriod2.GetMonth(), m_tPeriod2.GetDay());
	if(sPeriod2 < sPeriod1)
	{
		GetDlgItem(IDC_DT_PERIOD1)->SetFocus();
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_ERR_PERIOD));
		return;
	}

	if(GetDiffDays(sPeriod1, sPeriod2) > 31) // 기간 조회는 최대 한달치만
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
	strQ.Format(" where C_WorkDate >= '%s' and C_WorkDate <= '%s' ", sPeriod1, sPeriod2);
	if(m_type == 1)strQ += " and L_Complete = 0 "; // 미완성 자료출력
	
	//  선택된 사원지정
	str.Format(" and L_UID = %d", atol(m_sEmploye.Left(GetCodeSize(m_sEmploye))));
	strQ += str;
	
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
		theApp.udb.ErrorMessage("[FR:wWorkResult] Fail to get Person Result.!!!");
		bResult = false;
	}
	theApp.udb.dbFetchEnd();
	
	m_grList.Invalidate();
}

CString COutputPersonResultDlg::GetContentString(BYTE idx, stWorkResult wr)
{
	CString str;

	switch (idx)
	{
		case OUPUT_PERSON_RESULT_ID:
			str = Val2Str(wr.uid, sc.uidCipher);
			break;
		case OUPUT_PERSON_RESULT_NAME:
			str = wr.name;
			break;
		case OUPUT_PERSON_RESULT_UNIQUE:
			str = wr.unique;
			break;
		case OUPUT_PERSON_RESULT_OFFICE:
			str = wr.nOffice;
			break;
		case OUPUT_PERSON_RESULT_POST:
			str = wr.nPost;
			break;
		case OUPUT_PERSON_RESULT_STAFF:
			str = wr.nStaff;
			break;
		case OUPUT_PERSON_RESULT_WORKDATE:
			str.Format("%.4s-%.2s-%.2s", &wr.workDate[0], &wr.workDate[4], &wr.workDate[6]);
			break;
		case OUPUT_PERSON_RESULT_WEEKOFDAY:
			str = sc.yoil[GetDayOfWeek(wr.workDate) - 1];
			break;
		case OUPUT_PERSON_RESULT_SHIFT:
			str = wr.nShift;
			break;
		case OUPUT_PERSON_RESULT_IN:
			str = ConvDHHMMfromMinute(wr.intime);
			break;
		case OUPUT_PERSON_RESULT_OUT:
			str = ConvDHHMMfromMinute(wr.outtime);
			break;
		case OUPUT_PERSON_RESULT_LATE:
			str = ConvHHMMfromMinute(wr.latetime, sc.minuteDigit);
			break;
		case OUPUT_PERSON_RESULT_LACK:
			str = ConvHHMMfromMinute(wr.lacktime, sc.minuteDigit);
			break;
		case OUPUT_PERSON_RESULT_WT1IN:
			str = ConvDHHMMfromMinute(wr.wt1in);
			break;
		case OUPUT_PERSON_RESULT_WT1OUT:
			str = ConvDHHMMfromMinute(wr.wt1out);
			break;
		case OUPUT_PERSON_RESULT_WT1LATE:
			str = ConvHHMMfromMinute(wr.wt1late, sc.minuteDigit);
			break;
		case OUPUT_PERSON_RESULT_WT1LACK:
			str = ConvHHMMfromMinute(wr.wt1lack, sc.minuteDigit);
			break;
		case OUPUT_PERSON_RESULT_WT1TIME:
			str = ConvHHMMfromMinute(wr.wt1time, sc.minuteDigit);
			break;
		case OUPUT_PERSON_RESULT_WT2IN:
			str = ConvDHHMMfromMinute(wr.wt2in);
			break;
		case OUPUT_PERSON_RESULT_WT2OUT:
			str = ConvDHHMMfromMinute(wr.wt2out);
			break;
		case OUPUT_PERSON_RESULT_WT2LATE:
			str = ConvHHMMfromMinute(wr.wt2late, sc.minuteDigit);
			break;
		case OUPUT_PERSON_RESULT_WT2LACK:
			str = ConvHHMMfromMinute(wr.wt2lack, sc.minuteDigit);
			break;
		case OUPUT_PERSON_RESULT_WT2TIME:
			str = ConvHHMMfromMinute(wr.wt2time, sc.minuteDigit);
			break;
		case OUPUT_PERSON_RESULT_WT3IN:
			str = ConvDHHMMfromMinute(wr.wt3in);
			break;
		case OUPUT_PERSON_RESULT_WT3OUT:
			str = ConvDHHMMfromMinute(wr.wt3out);
			break;
		case OUPUT_PERSON_RESULT_WT3LATE:
			str = ConvHHMMfromMinute(wr.wt3late, sc.minuteDigit);
			break;
		case OUPUT_PERSON_RESULT_WT3LACK:
			str = ConvHHMMfromMinute(wr.wt3lack, sc.minuteDigit);
			break;
		case OUPUT_PERSON_RESULT_WT3TIME:
			str = ConvHHMMfromMinute(wr.wt3time, sc.minuteDigit);
			break;
		case OUPUT_PERSON_RESULT_WT4IN:
			str = ConvDHHMMfromMinute(wr.wt4in);
			break;
		case OUPUT_PERSON_RESULT_WT4OUT:
			str = ConvDHHMMfromMinute(wr.wt4out);
			break;
		case OUPUT_PERSON_RESULT_WT4LATE:
			str = ConvHHMMfromMinute(wr.wt4late, sc.minuteDigit);
			break;
		case OUPUT_PERSON_RESULT_WT4LACK:
			str = ConvHHMMfromMinute(wr.wt4lack, sc.minuteDigit);
			break;
		case OUPUT_PERSON_RESULT_WT4TIME:
			str = ConvHHMMfromMinute(wr.wt4time, sc.minuteDigit);
			break;
		case OUPUT_PERSON_RESULT_WT5IN:
			str = ConvDHHMMfromMinute(wr.wt5in);
			break;
		case OUPUT_PERSON_RESULT_WT5OUT:
			str = ConvDHHMMfromMinute(wr.wt5out);
			break;
		case OUPUT_PERSON_RESULT_WT5LATE:
			str = ConvHHMMfromMinute(wr.wt5late, sc.minuteDigit);
			break;
		case OUPUT_PERSON_RESULT_WT5LACK:
			str = ConvHHMMfromMinute(wr.wt5lack, sc.minuteDigit);
			break;
		case OUPUT_PERSON_RESULT_WT5TIME:
			str = ConvHHMMfromMinute(wr.wt5time, sc.minuteDigit);
			break;
		case OUPUT_PERSON_RESULT_WT6IN:
			str = ConvDHHMMfromMinute(wr.wt6in);
			break;
		case OUPUT_PERSON_RESULT_WT6OUT:
			str = ConvDHHMMfromMinute(wr.wt6out);
			break;
		case OUPUT_PERSON_RESULT_WT6LATE:
			str = ConvHHMMfromMinute(wr.wt6late, sc.minuteDigit);
			break;
		case OUPUT_PERSON_RESULT_WT6LACK:
			str = ConvHHMMfromMinute(wr.wt6lack, sc.minuteDigit);
			break;
		case OUPUT_PERSON_RESULT_WT6TIME:
			str = ConvHHMMfromMinute(wr.wt6time, sc.minuteDigit);
			break;
		case OUPUT_PERSON_RESULT_MONEY:
		{
			CString strFmt;
			strFmt.Format("%%.%df", sc.moneyDigit);
			str.Format(strFmt, wr.paymoney);
		}	break;
		case OUPUT_PERSON_RESULT_MODIFY:
			if(wr.fmodify == 1) str = theApp.multiLang->GetTextItem(TDS_MODIFY);
			else str = "";
			break;
		case OUPUT_PERSON_RESULT_REMARK:
			str = wr.remark;
			break;
		default:
			str = "error"; //Error 표시
			break;
	}
	return str;
}


void COutputPersonResultDlg::OnBtFileSave() 
{
	CString sPath;
	CString sFilter = "Text Files (*.csv;*.txt) |*.csv;*.txt||";
	CTime time = CTime::GetCurrentTime();
	CString sName;
	sName.Format("OUTPUT_PERSON_RESULT_%04d%02d%02d.csv", time.GetYear(), time.GetMonth(), time.GetDay());

	CFileDialog dlgOpen(FALSE, "CSV", sName, OFN_HIDEREADONLY | OFN_OVERWRITEPROMPT, (LPCTSTR)sFilter, this );

	if(dlgOpen.DoModal() == IDOK)
	{
		sPath = dlgOpen.GetPathName();
		if(WriteGridToFile(m_grList, sPath)) AfxMessageBox(theApp.multiLang->GetTextItem(TDS_DONE_FILESAVE));
		else AfxMessageBox("Please, Check file.!!!");
	}
}

void COutputPersonResultDlg::OnBtPaper() 
{
	CPrintDialog printDlg(TRUE); //프린터 설정 DLG 생성
	AfxGetApp()->GetPrinterDeviceDefaults(&printDlg.m_pd);
	// 기존 설정값 지정
	LPDEVMODE pDevMode = printDlg.GetDevMode();
	LoadPrinterDevmode(&pDevMode->dmPaperSize, &pDevMode->dmOrientation, "OutputPersonResultDlg");
	printDlg.m_pd.hDevMode = pDevMode;
	if(printDlg.DoModal() != IDOK) return; // Get printer settings from user
	// 설정값 저장
	SavePrinterDevmode(pDevMode->dmPaperSize, pDevMode->dmOrientation, "OutputPersonResultDlg");
}

void COutputPersonResultDlg::OnBtPrint() 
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

void COutputPersonResultDlg::OnFilePrint() 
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

void COutputPersonResultDlg::UserBeginPrint(UINT wParam, LONG lParam)
{
	CDC *pDC = (CDC*)wParam;
	CPrintInfo *pInfo = (CPrintInfo*)lParam;
	
	PRINTDLG *pPdlg;
	pPdlg = new PRINTDLG;

	AfxGetApp()->GetPrinterDeviceDefaults(pPdlg);
	DEVMODE * lpDevMode = (DEVMODE*)::GlobalLock(pPdlg->hDevMode);
	LoadPrinterDevmode(&lpDevMode->dmPaperSize, &lpDevMode->dmOrientation, "OutputPersonResultDlg");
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
    pInfo->m_nCurPage = 1; // start printing at page #1
}

void COutputPersonResultDlg::UserPrint(UINT wParam, LONG lParam)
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
	
	// 검색 날짜 인쇄
	rect.SetRect(mx, my, tx-mx, my+lgab);
	strTitle.Format("[%s: ", theApp.multiLang->GetTextItem(TDS_PERIOD));
	strTemp.Format("%04d.%02d.%02d", m_tPeriod1.GetYear(), m_tPeriod1.GetMonth(), m_tPeriod1.GetDay());
	strTitle += strTemp;
	strTitle += " - ";
	strTemp.Format("%04d.%02d.%02d", m_tPeriod2.GetYear(), m_tPeriod2.GetMonth(), m_tPeriod2.GetDay());
	strTitle += strTemp;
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

void COutputPersonResultDlg::UserEndPrint(UINT wParam, LONG lParam)
{
	CDC *pDC = (CDC*)wParam;
	CPrintInfo *pInfo = (CPrintInfo*)lParam;

	// 프린팅 폰트 삭제
}
void COutputPersonResultDlg::UserClosePrint(UINT wParam, LONG lParam)
{
	m_bPrintPreview = false;
}

void COutputPersonResultDlg::OnBtOutputConfig() 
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



void COutputPersonResultDlg::OnChangeEdSckey() 
{
	// TODO: If this is a RICHEDIT control, the control will not
	// send this notification unless you override the CDialog::OnInitDialog()
	// function and call CRichEditCtrl().SetEventMask()
	// with the ENM_CHANGE flag ORed into the mask.
	
	// TODO: Add your control notification handler code here
	

	UpdateData(TRUE);	
	
	int cnt = m_cbUser.GetCount();
	
	CString tmp;
	for (int i = 0; i < cnt; i ++)
	{
		m_cbUser.GetLBText(i, tmp);
		
		if (tmp.Find(m_scCdKey, 0) >=0 )
		{
			m_cbUser.SetCurSel(i);
			break;
		}
	}
}

BOOL COutputPersonResultDlg::PreTranslateMessage(MSG* pMsg) 
{
	// TODO: Add your specialized code here and/or call the base class
	
	if(pMsg->message == WM_KEYDOWN)
	{
		if(pMsg->wParam == VK_RETURN || pMsg->wParam == VK_ESCAPE)
		{
			return TRUE;
		}
	}

	return CDialog::PreTranslateMessage(pMsg);
}
