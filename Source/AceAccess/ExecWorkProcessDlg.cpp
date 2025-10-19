// ExecWorkProcessDlg.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "ExecWorkProcessDlg.h"
#include "ViewEmploye.h"
#include "ListCtrlView.h"

#include "../common/UWorkProc/UWorkProc.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CExecWorkProcessDlg dialog


CExecWorkProcessDlg::CExecWorkProcessDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CExecWorkProcessDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CExecWorkProcessDlg)
	m_tPeriod1 = COleDateTime::GetCurrentTime();
	m_tPeriod2 = COleDateTime::GetCurrentTime();
	m_bIgnoreModify = FALSE;
	//}}AFX_DATA_INIT
}


void CExecWorkProcessDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CExecWorkProcessDlg)
	DDX_Control(pDX, IDC_FR_SET_PERIOD, m_frSetPeriod);
	DDX_Control(pDX, IDC_LC_LIST, m_lcList);
	DDX_Control(pDX, IDC_BT_PROCESS, m_btProcess);
	DDX_Control(pDX, IDC_BT_CLOSE, m_btClose);
	DDX_DateTimeCtrl(pDX, IDC_DT_PERIOD1, m_tPeriod1);
	DDX_DateTimeCtrl(pDX, IDC_DT_PERIOD2, m_tPeriod2);
	DDX_Check(pDX, IDC_CH_IGNORE_MODIFY, m_bIgnoreModify);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CExecWorkProcessDlg, CDialog)
	//{{AFX_MSG_MAP(CExecWorkProcessDlg)
	ON_WM_DESTROY()
	ON_WM_CTLCOLOR()
	ON_BN_CLICKED(IDC_BT_PROCESS, OnBtProcess)
	ON_BN_CLICKED(IDC_BT_CLOSE, OnBtClose)
	ON_BN_CLICKED(IDC_BT_RESET_COLUMN, OnBtResetColumn)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CExecWorkProcessDlg message handlers

void CExecWorkProcessDlg::OnBtResetColumn() 
{
	m_lcList.SetColumnWidth(0, 30);
	m_lcList.SetColumnWidth(1, 70);
	m_lcList.SetColumnWidth(2, 100);
	m_lcList.SetColumnWidth(3, 120);
	m_lcList.SetColumnWidth(4, 120);
	m_lcList.SetColumnWidth(5, 80);
}

BOOL CExecWorkProcessDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	m_lcList.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT | LVS_EX_CHECKBOXES);
	m_lcList.InsertColumn(0, theApp.multiLang->GetTextItem(TDS_MARK_ALLCANCEL), LVCFMT_LEFT); // Check Column
	m_lcList.InsertColumn(1, theApp.multiLang->GetTextItem(TDS_ID), LVCFMT_CENTER);
	m_lcList.InsertColumn(2, theApp.multiLang->GetTextItem(TDS_NAME), LVCFMT_CENTER);
	m_lcList.InsertColumn(3, theApp.multiLang->GetTextItem(TDS_UNIQUEID), LVCFMT_CENTER);
	m_lcList.InsertColumn(4, theApp.multiLang->GetTextItem(TDS_CODE_TA), LVCFMT_LEFT);
	m_lcList.InsertColumn(5, theApp.multiLang->GetTextItem(TDS_RESULT), LVCFMT_CENTER);
	m_lcList.SetRowHeight(16);

	// 시작날짜 Setting ==> 마지막 처리일(로컬 날짜와 DB날짜 중 늦은것으로) 다음날
	CString	str = theApp.GetProfileString("Work_Result", "Last_Proc_Date", "20010101");
	if(str < sc.wLastResultDate) str = sc.wLastResultDate;
	str = GetDiffDate(str, 1);
	m_tPeriod1 = COleDateTime(atoi(str.Mid(0,4)), atoi(str.Mid(4,2)), atoi(str.Mid(6,2)), 0, 0, 0);
	// 종료날짜 Setting ==> 어제 날짜(근태는 금일은 미완성이므로)
	COleDateTimeSpan tSpan(1, 0, 0, 0);
	m_tPeriod2 = COleDateTime::GetCurrentTime() - tSpan;

	if(!LoadListColumnWidth(m_lcList, "CExecWorkProcessDlg")) OnBtResetColumn();
	RefreshControls();
	RefreshData();

	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CExecWorkProcessDlg::OnDestroy() 
{
	SaveListColumnWidth(m_lcList, "CExecWorkProcessDlg");
	CDialog::OnDestroy();
}

void CExecWorkProcessDlg::RefreshControls()
{
	// Title 변경
	SetWindowText(theApp.multiLang->GetTextItem(TDS_EXEC_WORK_PROCESS));

	// Text 변경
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

bool CExecWorkProcessDlg::RefreshData(LPCSTR code)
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

HBRUSH CExecWorkProcessDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

void CExecWorkProcessDlg::OnBtProcess() 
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

	if(GetDiffDays(sPeriod1, sPeriod2) > 31) // 한번에 1달(최대 31일)까지만 허용
	{
		GetDlgItem(IDC_DT_PERIOD2)->SetFocus();
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_BIG_PERIOD_31));
		return;
	}

	// 근태 처리 프로세서 클레스 생성(필요 정보 전달)
	CUWorkProc	uwp;
	if(!uwp.SetProcResultEnv(&theApp.udb, &sc, sPeriod1, sPeriod2))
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
				bResult = false;
				continue;
			}
			memset(&ei, 0x00, sizeof stEmployeInfo);
			ei.uid = atol(m_lcList.GetItemText(nItem, 1));
			strcpy(ei.name, pListView->GetItemText(nRow, EMP_NAME));
			strcpy(ei.unique, pListView->GetItemText(nRow, EMP_UNIQUE));
			
			str = pListView->GetItemText(nRow, EMP_OFFICE);
			nCodeLen = GetCodeSize(str);
			strcpy(ei.cOffice, str.Left(nCodeLen));
			if(str.GetLength() > (nCodeLen + 3)) strcpy(ei.nOffice, str.Mid(nCodeLen + 3));
			else strcpy(ei.nOffice, "");
			if(!strcmp(ei.cOffice, ""))
			{
				strcpy(ei.cOffice, NONE_DEFINED);
				strcpy(ei.nOffice, theApp.multiLang->GetTextItem(TDS_UNASSIGNED_CODE));
			}

			str = pListView->GetItemText(nRow, EMP_POST);
			nCodeLen = GetCodeSize(str);
			strcpy(ei.cPost, str.Left(nCodeLen));
			if(str.GetLength() > (nCodeLen + 3)) strcpy(ei.nPost, str.Mid(nCodeLen + 3));
			else strcpy(ei.nPost, "");
			if(!strcmp(ei.cPost, ""))
			{
				strcpy(ei.cPost, NONE_DEFINED);
				strcpy(ei.nPost, theApp.multiLang->GetTextItem(TDS_UNASSIGNED_CODE));
			}

			str = pListView->GetItemText(nRow, EMP_STAFF);
			nCodeLen = GetCodeSize(str);
			strcpy(ei.cStaff, str.Left(nCodeLen));
			if(str.GetLength() > (nCodeLen + 3)) strcpy(ei.nStaff, str.Mid(nCodeLen + 3));
			else strcpy(ei.nStaff, "");
			if(!strcmp(ei.cStaff, ""))
			{
				strcpy(ei.cStaff, NONE_DEFINED);
				strcpy(ei.nStaff, theApp.multiLang->GetTextItem(TDS_UNASSIGNED_CODE));
			}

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
			if(str.GetLength() > 0)
			{
				strcpy(ei.cMoney, str.Left(4));
			}
			else
			{
				strcpy(ei.cMoney, NONE_DEFINED);
			}

			// 입사일, 퇴사일 조정
			if(strlen(ei.dInclude) < 8) strcpy(ei.dInclude, "20010101");
			if(strlen(ei.dRetired) < 8) strcpy(ei.dRetired, "90090909");

			if(uwp.ProcResultOneEmploye(&ei, m_bIgnoreModify))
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

	if(bResult) // 작업 성공시 로컬 날짜 변경(로그온 관리범위가 전체이면 DB값도 변경)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_DONE_PROCESS));
		theApp.WriteProfileString("Work_Result", "Last_Proc_Date", sPeriod2);
		if(sc.logon.auth.mgrScope == 2) // 관리범위 전체이면 DB 정보 변경
		{
			strcpy(sc.wLastResultDate, sPeriod2);
			BYTE retVal = theApp.udb.dbRecordUpdate("wWorkConfig", 1, "",
				"C_LastResultDate", COL_CHAR, sc.wLastResultDate, strlen(sc.wLastResultDate));
		}
	}
	else
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_PROCESS));
	}
	UpdateData(FALSE);
}

void CExecWorkProcessDlg::OnBtClose() 
{
	EndDialog(0);
}

