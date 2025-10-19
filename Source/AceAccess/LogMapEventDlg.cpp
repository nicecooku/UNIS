// LogMapEventDlg.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "LogMapEventDlg.h"
#include "LogSearchMainDlg.h"
#include "ViewTerminal.h"
#include "MapFunc.h"
#include "PrePrintView.h"

#include "../Common/UCMultiLang/UCMultiLang.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CLogMapEventDlg dialog

CLogMapEventDlg::CLogMapEventDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CLogMapEventDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CLogMapEventDlg)
	m_time1 = COleDateTime::GetCurrentTime();
	m_time2 = COleDateTime::GetCurrentTime();
	m_status = _T("");
	m_hWait = NULL;
	m_strDetail = _T("");
	m_strTarget = _T("");
	//}}AFX_DATA_INIT
	m_pTemplate = NULL;
	m_bPrintPreview = false;
	m_hWait = NULL; 
}


void CLogMapEventDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CLogMapEventDlg)
	DDX_Control(pDX, IDC_CB_TARGET, m_cbTarget);
	DDX_Control(pDX, IDC_CB_DETAIL, m_cbDetail);
	DDX_Control(pDX, IDC_BT_PRINT, m_btPrint);
	DDX_Control(pDX, IDC_BT_PAPER, m_btPaper);
	DDX_Control(pDX, IDC_BT_FILESAVE, m_btFileSave);
	DDX_Control(pDX, IDC_BT_SEARCH, m_btSearch);
	DDX_Control(pDX, IDC_BT_RESET_COLUMN, m_btResetColumn);
	DDX_Control(pDX, IDC_BT_DELETE, m_btDelete);
	DDX_Control(pDX, IDC_BT_CLOSE, m_btClose);
	DDX_Control(pDX, IDC_LC_LIST, m_lcList);
	DDX_DateTimeCtrl(pDX, IDC_DT_TIME1, m_time1);
	DDX_DateTimeCtrl(pDX, IDC_DT_TIME2, m_time2);
	DDX_Text(pDX, IDC_STATUS, m_status);
	DDX_Control(pDX, IDC_STATUS, m_ctrlStatus);
	DDX_CBString(pDX, IDC_CB_DETAIL, m_strDetail);
	DDX_CBString(pDX, IDC_CB_TARGET, m_strTarget);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CLogMapEventDlg, CDialog)
	//{{AFX_MSG_MAP(CLogMapEventDlg)
	ON_WM_CTLCOLOR()
	ON_BN_CLICKED(IDC_BT_RESET_COLUMN, OnBtResetColumn)
	ON_BN_CLICKED(IDC_BT_SEARCH, OnBtSearch)
	ON_BN_CLICKED(IDC_BT_DELETE, OnBtDelete)
	ON_BN_CLICKED(IDC_BT_CLOSE, OnBtClose)
	ON_WM_DESTROY()
	ON_BN_CLICKED(IDC_BT_PRINT, OnBtPrint)
	ON_BN_CLICKED(IDC_BT_PAPER, OnBtPaper)
	ON_BN_CLICKED(IDC_BT_FILESAVE, OnBtFileSave)
	ON_CBN_SELCHANGE(IDC_CB_TARGET, OnSelchangeCbTarget)
	//}}AFX_MSG_MAP
	ON_MESSAGE(WM_USER_BEGINPRINT,	UserBeginPrint)
	ON_MESSAGE(WM_USER_PRINT,		UserPrint)
	ON_MESSAGE(WM_USER_ENDPRINT,	UserEndPrint)
	ON_MESSAGE(WM_USER_CLOSEPRINT,	UserClosePrint)
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CLogMapEventDlg message handlers

BOOL CLogMapEventDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();

	pDlg = (CLogSearchMainDlg*)GetParent()->GetParent();
	((CLogSearchMainDlg*)pDlg)->pTabDlg[4] = this;

	
	RefreshControls();
	
	if(sc.logon.auth.delResult == 0) // 삭제권한 체크
	{
		GetDlgItem(IDC_BT_DELETE)->EnableWindow(FALSE);
	}

	((CDateTimeCtrl*)GetDlgItem(IDC_DT_TIME1))->SetFormat("yyyy-MM-dd HH:mm");
	((CDateTimeCtrl*)GetDlgItem(IDC_DT_TIME2))->SetFormat("yyyy-MM-dd HH:mm");
	COleDateTime time = COleDateTime::GetCurrentTime();
	m_time1 = COleDateTime(time.GetYear(), time.GetMonth(), time.GetDay(), 0, 0, 0);
	m_time2 = COleDateTime(time.GetYear(), time.GetMonth(), time.GetDay(), 23, 59, 59);

	m_lcList.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT | LVS_EX_HEADERDRAGDROP | LVS_EX_CHECKBOXES);
	//m_lcList.InsertColumn(EVL_CHECK, theApp.multiLang->GetTextItem(TDS_MARK_ALLSELECT), LVCFMT_LEFT); // Check Column
	m_lcList.InsertColumn(EVL_CHECK, theApp.multiLang->GetTextItem(TDS_MARK_ALLCANCEL), LVCFMT_LEFT); // Check Column
	m_lcList.InsertColumn(EVL_TIME, theApp.multiLang->GetTextItem(TDS_TIME), LVCFMT_CENTER);
	m_lcList.InsertColumn(EVL_TERMINALID, theApp.multiLang->GetTextItem(TDS_TERMINALID), LVCFMT_CENTER);
	m_lcList.InsertColumn(EVL_TERMINALNAME, theApp.multiLang->GetTextItem(TDS_TERMINALNAME), LVCFMT_CENTER);
	m_lcList.InsertColumn(EVL_PARTITION, theApp.multiLang->GetTextItem(TDS_PARTITION), LVCFMT_CENTER);
	m_lcList.InsertColumn(EVL_ACCOUNT, theApp.multiLang->GetTextItem(TDS_EXCONTROL_ACCOUNT), LVCFMT_CENTER);
	m_lcList.InsertColumn(EVL_CLASS, theApp.multiLang->GetTextItem(TDS_CLASS), LVCFMT_CENTER);
	m_lcList.InsertColumn(EVL_EVENT, theApp.multiLang->GetTextItem(TDC_EVENT), LVCFMT_CENTER);
	m_lcList.InsertColumn(EVL_QUALIFIER, theApp.multiLang->GetTextItem(TDS_QUALIFIER), LVCFMT_CENTER);
	m_lcList.InsertColumn(EVL_TARGETID, theApp.multiLang->GetTextItem(TDS_ID), LVCFMT_CENTER);
	m_lcList.InsertColumn(EVL_REMARK, theApp.multiLang->GetTextItem(TDC_REMARK), LVCFMT_CENTER);
	
	m_lcList.SetRowHeight(16);

	m_cbTarget.AddString(theApp.multiLang->GetTextItem(TDS_SEARCH_ALL));
	m_cbTarget.AddString(theApp.multiLang->GetTextItem(TDC_TLOG_CLASS1));
	m_cbTarget.AddString(theApp.multiLang->GetTextItem(TDC_TLOG_CLASS2));
	m_cbTarget.AddString(theApp.multiLang->GetTextItem(TDC_TLOG_CLASS3));
	m_cbTarget.AddString(theApp.multiLang->GetTextItem(TDC_TLOG_CLASS4));
	m_cbTarget.AddString(theApp.multiLang->GetTextItem(TDC_TLOG_CLASS5));
	m_cbTarget.SetCurSel(0);
OnBtResetColumn();
//	if(!LoadListColumnWidth(m_lcList, "LogMapEventDlg")) OnBtResetColumn();
	m_status = theApp.multiLang->GetTextItem(TDS_MSG_SEARCH_CONDITION);
	//m_ctrlStatus.SetWindowText(theApp.multiLang->GetTextItem(TDS_MSG_SEARCH_CONDITION));

	UpdateData(FALSE);
	OnSelchangeCbTarget();

	return TRUE;  // return TRUE unless you set the focus to a control
}

void CLogMapEventDlg::OnDestroy() 
{
	SaveListColumnWidth(m_lcList, "LogMapEventDlg");
	CDialog::OnDestroy();
}

void CLogMapEventDlg::RefreshControls()
{
	SetWindowText(theApp.multiLang->GetTextItem(TDC_MAP_EVENT_LOG));

	GetDlgItem(IDC_ST_PERIOD)->SetWindowText(theApp.multiLang->GetTextItem(TDS_PERIOD));
	GetDlgItem(IDC_ST_CONDITION)->SetWindowText(theApp.multiLang->GetTextItem(TDS_CONDITION_SETTING));
	GetDlgItem(IDC_ST_DETAIL)->SetWindowText(theApp.multiLang->GetTextItem(TDS_DETAIL_CONDITION));

	GetDlgItem(IDC_BT_SEARCH)->SetWindowText(theApp.multiLang->GetTextItem(TDM_SEARCH));
	GetDlgItem(IDC_BT_DELETE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_DELETE));
	GetDlgItem(IDC_BT_CLOSE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_CLOSE));
	GetDlgItem(IDC_BT_PRINT)->SetWindowText(theApp.multiLang->GetTextItem(TDM_PRINT));
	GetDlgItem(IDC_BT_PAPER)->SetWindowText(theApp.multiLang->GetTextItem(TDM_PAPER));
	GetDlgItem(IDC_BT_FILESAVE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_FILESAVE));
	GetDlgItem(IDC_BT_RESET_COLUMN)->SetWindowText(theApp.multiLang->GetTextItem(TDM_RESET_COLUMN));

	// 버턴 수정
	VERIFY(m_btSearch.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY));
	VERIFY(m_btDelete.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY));
	VERIFY(m_btPrint.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY));
	VERIFY(m_btPaper.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY));
	VERIFY(m_btFileSave.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY));
	VERIFY(m_btClose.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY));
	VERIFY(m_btResetColumn.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY));
}

HBRUSH CLogMapEventDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}


void CLogMapEventDlg::OnBtResetColumn() 
{
	m_lcList.SetColumnWidth(EVL_CHECK, 30); // Check Column
	m_lcList.SetColumnWidth(EVL_TIME, 140);
	m_lcList.SetColumnWidth(EVL_TERMINALID, 90);
	m_lcList.SetColumnWidth(EVL_TERMINALNAME, 110);
	m_lcList.SetColumnWidth(EVL_CLASS, 130);
	m_lcList.SetColumnWidth(EVL_EVENT, 150);
	m_lcList.SetColumnWidth(EVL_QUALIFIER, 60);
	m_lcList.SetColumnWidth(EVL_ACCOUNT, 60);
	m_lcList.SetColumnWidth(EVL_PARTITION, 60);
	m_lcList.SetColumnWidth(EVL_TARGETID, 60);
	m_lcList.SetColumnWidth(EVL_REMARK, 150);
}

void CLogMapEventDlg::OnBtSearch() 
{
	if(sc.logon.auth.mgrTerminal != 1) // 단말기 관리자 권한
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
		return;
	}
	if(m_hWait) return;

	m_status = theApp.multiLang->GetTextItem(TDS_MSG_PLEASEWAIT);
	m_hWait = CreateDialog(AfxGetInstanceHandle(), MAKEINTRESOURCE(IDD_PLEASEWAIT), this->m_hWnd, dlgProc);

	UpdateData(TRUE);

	m_lcList.DeleteAllItems();
	
	CString strQuery("");
	CString str("");

	SYSTEMTIME st;
	if(((CDateTimeCtrl*)GetDlgItem(IDC_DT_TIME1))->GetTime(&st) == GDT_VALID)
	{
		if(strQuery == "") strQuery += " where";
		str.Format(" C_EventTime > '%04d%02d%02d%02d%02d00' ",
			st.wYear, st.wMonth, st.wDay, st.wHour, st.wMinute);
		strQuery += str;
	}
	if(((CDateTimeCtrl*)GetDlgItem(IDC_DT_TIME2))->GetTime(&st) == GDT_VALID)
	{
		if(strQuery == "") strQuery += " where";
		else strQuery += " and";

		str.Format(" C_EventTime <= '%04d%02d%02d%02d%02d59' ",
			st.wYear, st.wMonth, st.wDay, st.wHour, st.wMinute);
		strQuery += str;
	}

	long codeClass, codeDetail;
	GetMapEventCode(m_strTarget, m_strDetail, codeClass, codeDetail);
	if(codeClass != 0) // 조건 부여
	{
		if(strQuery == "") strQuery += " where";
		else strQuery += " and";
		
		str.Format(" L_Class = %d", codeClass);
		strQuery += str;
	}
	if(codeDetail != 0) // 상세 코드
	{
		if(strQuery == "") strQuery += " where";
		else strQuery += " and";

		str.Format(" L_Detail = %d", codeDetail);
		strQuery += str;
	}
	strQuery += " order by C_EventTime";
	
	long	index = 0;
	char	d_etime[15], d_EventInfo[SIZE_ACU_ALARM_DATA+1];
	long	d_tid, d_uid, d_class, d_detail, d_SensorNo, d_Account, d_TargetID, d_Partition, d_Qualifier;
	long	l_etime, l_tid, l_uid, l_class, l_detail, l_SensorNo, l_long;
	
	CString	strClass, strDetail, strTerminalName;

	// 모든 기록 받기
	BYTE retVal = theApp.udb.dbFetchRead("tTerminalStateLog", 11, strQuery,
		"C_EventTime", COL_CHAR, d_etime, sizeof(d_etime), &l_etime,
		"L_TID", COL_LONG, &d_tid, sizeof(d_tid), &l_tid,
		"L_UID", COL_LONG, &d_uid, sizeof(d_uid), &l_uid,
		"L_Class", COL_LONG, &d_class, sizeof(d_class), &l_class,
		"L_Detail", COL_LONG, &d_detail, sizeof(d_detail), &l_detail,
		"L_SensorNo", COL_LONG, &d_SensorNo, sizeof(d_SensorNo), &l_SensorNo,
		"L_Account", COL_LONG, &d_Account, sizeof LONG, &l_long,
		"L_TargetID", COL_LONG, &d_TargetID, sizeof LONG, &l_long,
		"L_Partition", COL_LONG, &d_Partition, sizeof LONG, &l_long,
		"L_Qualifier", COL_LONG, &d_Qualifier, sizeof LONG, &l_long,
		"C_EventInfo", COL_VCHAR, d_EventInfo, sizeof(d_EventInfo), &l_long);

	while(retVal == RSP_OK && index < sc.maxSearchNum)
	{
		d_tid = d_uid = -1;
		retVal = theApp.udb.dbFetchGet();
		if(retVal == RSP_OK)
		{
			// 권한 있는 단말기에 한해서만 표시
			if(((CViewTerminal*)theApp.pChildView[VIEW_TERMINAL])->GetTerminalName(d_tid, strTerminalName))
			{
				m_lcList.InsertItem(index, "");
				str.Format("%.4s-%.2s-%.2s %.2s:%.2s:%.2s", &d_etime[0], &d_etime[4], &d_etime[6], &d_etime[8], &d_etime[10], &d_etime[12]);
				m_lcList.SetItemText(index, EVL_TIME, str);
				m_lcList.SetItemText(index, EVL_TERMINALID, Val2Str(d_tid, sc.tidCipher));
				m_lcList.SetItemText(index, EVL_TERMINALNAME, strTerminalName);

				GetMapEventString(d_class, d_detail, strClass, strDetail, d_EventInfo);
				m_lcList.SetItemText(index, EVL_CLASS, strClass);
				m_lcList.SetItemText(index, EVL_EVENT, strDetail);

				if(d_Qualifier == 1)
					str = theApp.multiLang->GetTextItem(TDS_ALARM);
				else if(d_Qualifier == 3)
					str = theApp.multiLang->GetTextItem(TDS_RESTORE);
				else str = "";

				m_lcList.SetItemText(index, EVL_QUALIFIER, str);
				if(d_Account < 0) str = "";
				else str.Format("%04d", d_Account);
				m_lcList.SetItemText(index, EVL_ACCOUNT, str);

				if(d_Partition < 0) str = "";
				else str.Format("%02d", d_Partition);
				m_lcList.SetItemText(index, EVL_PARTITION, str);

				if(d_TargetID < 0) str = "";
				else str.Format("%03d", d_TargetID);
				m_lcList.SetItemText(index, EVL_TARGETID, str);
				m_lcList.SetItemText(index, EVL_REMARK, d_EventInfo);
				m_lcList.SetItemData(index, MAKELONG(d_detail, d_class));
				if(d_class == 3) // 사용자 조작
				{
					m_lcList.SetItemText(index, EVL_REMARK, Val2Str(d_uid, sc.uidCipher));
				}


				index++;
			}
		}
	}
	if(retVal == RSP_ERROR)
	{
		theApp.udb.ErrorMessage("[FR:tTerminalStateLog] Fail to get event log.!!!");
	}
	theApp.udb.dbFetchEnd();

	m_status.Format(theApp.multiLang->GetTextItem(TDF_RESULT_SEARCH), m_lcList.GetItemCount());
	m_ctrlStatus.SetWindowText(m_status);

	if(m_hWait) ::EndDialog(m_hWait, TRUE);
	m_hWait = NULL;

	m_lcList.SortTextItems(0, TRUE);
	UpdateData(FALSE);


}

void CLogMapEventDlg::OnBtDelete() 
{
	CString str;

	// 권한 체크
	if(!sc.logon.auth.delResult)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
		return;
	}

	if(m_lcList.GetItemCount() <= 0)		
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_NONE_SEARCH_RESULT));
		return ;
	}

	if(m_lcList.GetCheckedItemCount() > 0)
	{
		str.Format("[%d Log] %s", m_lcList.GetCheckedItemCount(), theApp.multiLang->GetTextItem(TDS_CONF_DEL_LOG));
		if(AfxMessageBox(str, MB_OKCANCEL) == IDCANCEL) return;
	}
	else
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_NONE_SELECTRECORD));
		return;
	}

	if(m_hWait) return;
	m_hWait = CreateDialog(AfxGetInstanceHandle(), MAKEINTRESOURCE(IDD_PLEASEWAIT), this->m_hWnd, dlgProc);

	bool bResult = true;
	CString	strQ;

	char	d_etime[15];
	long	d_tid, d_value, d_class, d_detail;
	int nItem = 0;
	while((nItem = m_lcList.GetNextCheckedItem(nItem)) >= 0)
	{
		str = m_lcList.GetItemText(nItem, 1);
		sprintf(d_etime, "%.4s%.2s%.2s%.2s%.2s%.2s", str.Mid(0,4), str.Mid(5,2), str.Mid(8,2), str.Mid(11,2), str.Mid(14,2), str.Mid(17,2));
		str = m_lcList.GetItemText(nItem, 2);
		d_tid = atol(str);
		str = m_lcList.GetItemText(nItem, 2);
		d_value = m_lcList.GetItemData(nItem);
		d_class = HIWORD(d_value);
		d_detail = LOWORD(d_value);

		strQ.Format("where C_EventTime = '%s' and L_TID = %d and L_Class = %d and L_Detail = %d", d_etime, d_tid, d_class, d_detail);
		if(theApp.udb.dbRecordDelete("tTerminalStateLog", strQ) != RSP_OK)
		{
			theApp.udb.ErrorMessage("[D:tTerminalStateLog] Fail to delete event log.!!!");
			bResult = false;
			break;
		}
		m_lcList.DeleteItem(nItem);
	}
	if(m_hWait) ::EndDialog(m_hWait, TRUE);
	m_hWait = NULL;

	if(bResult) m_ctrlStatus.SetWindowText(theApp.multiLang->GetTextItem(TDS_DONE_DELETE));//AfxMessageBox(theApp.multiLang->GetTextItem(TDS_DONE_DELETE));
	return;
}

void CLogMapEventDlg::OnBtClose() 
{
	EndDialog(0);
}

void CLogMapEventDlg::OnSelchangeCbTarget()
{
	CString str = m_strTarget;
	UpdateData(TRUE);
	if(str == m_strTarget) return; 

	if(m_strTarget == theApp.multiLang->GetTextItem(TDS_SEARCH_ALL))
	{
		m_cbDetail.ResetContent();
		m_cbDetail.AddString(theApp.multiLang->GetTextItem(TDS_SEARCH_ALL));
		m_cbDetail.SetCurSel(0);
		m_cbDetail.EnableWindow(FALSE);
	}
	else if(m_strTarget == theApp.multiLang->GetTextItem(TDC_TLOG_CLASS1))
	{
		m_cbDetail.ResetContent();
		m_cbDetail.AddString(theApp.multiLang->GetTextItem(TDS_SEARCH_ALL));
		m_cbDetail.AddString(theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL11));
		m_cbDetail.AddString(theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL12));
		m_cbDetail.AddString(theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL13));
		m_cbDetail.AddString(theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL14));
		m_cbDetail.AddString(theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL15));
		m_cbDetail.AddString(theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL16));
		m_cbDetail.AddString(theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL17));
		m_cbDetail.SetCurSel(0);
		m_cbDetail.EnableWindow(TRUE);
	}
	else if(m_strTarget == theApp.multiLang->GetTextItem(TDC_TLOG_CLASS2))
	{
		m_cbDetail.ResetContent();
		m_cbDetail.AddString(theApp.multiLang->GetTextItem(TDS_SEARCH_ALL));
		m_cbDetail.AddString(theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL21));
		m_cbDetail.AddString(theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL22));
		m_cbDetail.AddString(theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL23));
		m_cbDetail.AddString(theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL24));
		m_cbDetail.AddString(theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL25));
		m_cbDetail.AddString(theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL26));
		m_cbDetail.AddString(theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL27));
		m_cbDetail.AddString(theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL28));
		m_cbDetail.AddString(theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL29));
		m_cbDetail.SetCurSel(0);
		m_cbDetail.EnableWindow(TRUE);
	}
	else if(m_strTarget == theApp.multiLang->GetTextItem(TDC_TLOG_CLASS3))
	{
		m_cbDetail.ResetContent();
		m_cbDetail.AddString(theApp.multiLang->GetTextItem(TDS_SEARCH_ALL));
		m_cbDetail.AddString(theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL31));
		m_cbDetail.AddString(theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL32));
		m_cbDetail.AddString(theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL33));
		m_cbDetail.AddString(theApp.multiLang->GetTextItem(TDC_BLACKLIST_ATTEMPT));
		m_cbDetail.SetCurSel(0);
		m_cbDetail.EnableWindow(TRUE);
	}
	else if(m_strTarget == theApp.multiLang->GetTextItem(TDC_TLOG_CLASS4))
	{
		m_cbDetail.ResetContent();
		m_cbDetail.AddString(theApp.multiLang->GetTextItem(TDS_SEARCH_ALL));
		m_cbDetail.AddString(theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL41));
		m_cbDetail.AddString(theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL42));
		m_cbDetail.AddString(theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL43));
		m_cbDetail.AddString(theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL44));
		m_cbDetail.AddString(theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL45));
		m_cbDetail.AddString(theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL46));
		m_cbDetail.SetCurSel(0);
		m_cbDetail.EnableWindow(TRUE);
	}
	else if(m_strTarget == theApp.multiLang->GetTextItem(TDC_TLOG_CLASS5))
	{
		m_cbDetail.ResetContent();
		m_cbDetail.AddString(theApp.multiLang->GetTextItem(TDS_SEARCH_ALL));
		m_cbDetail.AddString(theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL51));
		m_cbDetail.AddString(theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL52));
		m_cbDetail.AddString(theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL53));
		m_cbDetail.AddString(theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL54));
		m_cbDetail.AddString(theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL55));
		m_cbDetail.AddString(theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL56));
		m_cbDetail.AddString(theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL57));
		m_cbDetail.AddString(theApp.multiLang->GetTextItem(TDC_TLOG_DETAIL58));
		m_cbDetail.SetCurSel(0);
		m_cbDetail.EnableWindow(TRUE);
	}
}

void CLogMapEventDlg::OnBtPrint() 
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

void CLogMapEventDlg::OnPrintProcess() 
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

void CLogMapEventDlg::OnBtPaper() 
{
	CPrintDialog printDlg(TRUE); //프린터 설정 DLG 생성
	AfxGetApp()->GetPrinterDeviceDefaults(&printDlg.m_pd);
	// 기존 설정값 지정
	LPDEVMODE pDevMode = printDlg.GetDevMode();
	LoadPrinterDevmode(&pDevMode->dmPaperSize, &pDevMode->dmOrientation, "LogMapEventDlg");
	printDlg.m_pd.hDevMode = pDevMode;
	if(printDlg.DoModal() != IDOK) return; // Get printer settings from user
	// 설정값 저장
	SavePrinterDevmode(pDevMode->dmPaperSize, pDevMode->dmOrientation, "LogMapEventDlg");
}

void CLogMapEventDlg::OnBtFileSave() 
{
	m_hWait = CreateDialog(AfxGetInstanceHandle(), MAKEINTRESOURCE(IDD_PLEASEWAIT), this->m_hWnd, dlgProc);

	CString sPath;
	CString sFilter = "Text Files (*.csv;*.txt) |*.csv;*.txt||";
	CTime time = CTime::GetCurrentTime();
	CString sName;
	sName.Format("%04d%02d%02d.csv", time.GetYear(), time.GetMonth(), time.GetDay());

	CFileDialog dlgOpen(FALSE, "CSV", sName, OFN_HIDEREADONLY | OFN_OVERWRITEPROMPT, (LPCTSTR)sFilter, this );

	if(dlgOpen.DoModal() == IDOK)
	{
		sPath = dlgOpen.GetPathName();
		SaveTextFile(sPath);
	}

	if(m_hWait) ::EndDialog(m_hWait, TRUE);
	m_hWait = NULL;
}

void CLogMapEventDlg::UserBeginPrint(UINT wParam, LONG lParam)
{
	CDC *pDC = (CDC*)wParam;
	CPrintInfo *pInfo = (CPrintInfo*)lParam;
	
	PRINTDLG *pPdlg;
	pPdlg = new PRINTDLG;

	AfxGetApp()->GetPrinterDeviceDefaults(pPdlg);
	DEVMODE * lpDevMode = (DEVMODE*)::GlobalLock(pPdlg->hDevMode);
	LoadPrinterDevmode(&lpDevMode->dmPaperSize, &lpDevMode->dmOrientation, "LogMapEventDlg");
	while(!pDC->ResetDC(lpDevMode))
	{
		::GlobalUnlock(pPdlg->hDevMode);
	}

	int tx = pDC->GetDeviceCaps(HORZRES);
	int ty = pDC->GetDeviceCaps(VERTRES);
	int lineNum;
	if(tx > ty) 
		lineNum = 30;  // 가로 출력
	else 
		lineNum = 50; // 세로 출력

	int totline = m_lcList.GetItemCount();
	if(totline % lineNum == 0) 
		m_nMaxPage = max(1, int(totline/lineNum));
	else
		m_nMaxPage = max(1, int(totline/lineNum)+1);
	pInfo->SetMaxPage(m_nMaxPage);
    pInfo->m_nCurPage = 1; // start printing at page# 1
}

void CLogMapEventDlg::UserPrint(UINT wParam, LONG lParam)
{
	CDC *pDC = (CDC*)wParam;
	CPrintInfo *pInfo = (CPrintInfo*)lParam;

	// Page의 가로/세로 Pixel을 구한다.
	int tx = pDC->GetDeviceCaps(HORZRES);
	int ty = pDC->GetDeviceCaps(VERTRES);

	int mx = int(tx/20);
	int my = int(ty/12);
	CString temp;
	int nline=0;
	int lineNum;
	if(tx > ty) lineNum = 30;
	else lineNum = 50;
	int lgab = int((ty-2*my)/lineNum);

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

	//제목 인쇄
	oldfont = (CFont*)pDC->SelectObject(&lfont);
	CRect rect(mx, my-lgab, tx-mx, my);
	pDC->DrawText(theApp.multiLang->GetTextItem(TDC_MAP_EVENT_LOG), &rect, DT_CENTER | DT_SINGLELINE | DT_BOTTOM);
	pDC->SelectObject(&sfont);
	//검색날짜 인쇄
	CString title;
	title.Format("[%s: ", theApp.multiLang->GetTextItem(TDS_PERIOD));

	SYSTEMTIME st;
	if(((CDateTimeCtrl*)GetDlgItem(IDC_DT_TIME1))->GetTime(&st) == GDT_VALID)
	{
		temp.Format("%04d.%02d.%02d %02d:%02d",st.wYear, st.wMonth, st.wDay, st.wHour, st.wMinute);
		title += temp;
	}
	title += " - ";
	if(((CDateTimeCtrl*)GetDlgItem(IDC_DT_TIME2))->GetTime(&st) == GDT_VALID)
	{
		temp.Format("%04d.%02d.%02d %02d:%02d",st.wYear, st.wMonth, st.wDay, st.wHour, st.wMinute);
		title += temp;
	}
	title += "]";
	rect.SetRect(mx, my, tx-mx, my+lgab);
	pDC->DrawText(title, &rect, DT_RIGHT | DT_SINGLELINE | DT_BOTTOM);

	//검색내용 인쇄
	if(m_cbTarget.GetCurSel() == 0)
	{
		title = "[" + m_strTarget + "]";
	}
	else
	{
		title = "[" + m_strTarget + " : ";
		title += m_strDetail + "]";
	}

	pDC->DrawText(title, &rect, DT_LEFT | DT_SINGLELINE | DT_BOTTOM);

	//리스트내용 인쇄
	m_lcList.PrintList(pDC->m_hDC, tx, ty, mx, 1, -1, lineNum, lineNum*(pInfo->m_nCurPage-1)); // 0 컬럼 패스(Select)

	//페이지번호 인쇄
	temp.Format("%d / %d", pInfo->m_nCurPage, m_nMaxPage);
	rect.SetRect(0, my+(lineNum+2)*lgab,tx,my+(lineNum+3)*lgab);
	pDC->DrawText(temp, &rect, DT_CENTER | DT_SINGLELINE | DT_BOTTOM);
	
	pDC->SelectObject(oldfont);
	lfont.DeleteObject();
	sfont.DeleteObject();
}

void CLogMapEventDlg::UserEndPrint(UINT wParam, LONG lParam)
{
	CDC *pDC = (CDC*)wParam;
	CPrintInfo *pInfo = (CPrintInfo*)lParam;

	// 프린팅 폰트 삭제
}
void CLogMapEventDlg::UserClosePrint(UINT wParam, LONG lParam)
{
	m_bPrintPreview = false;
}


void CLogMapEventDlg::SaveTextFile(CString sPath)
{
	HANDLE	hwFile = NULL;
	char	szBuf[1024];
	DWORD	dwActBytes;
	int		i = 0, j = 0;
	int     nTotal = 0 , nTitlePos = 0;

	hwFile = CreateFile(sPath, GENERIC_READ | GENERIC_WRITE,
					   0, //FILE_SHARE_READ,
					   (LPSECURITY_ATTRIBUTES) NULL,
					   CREATE_ALWAYS,
					   FILE_ATTRIBUTE_NORMAL,
					   (HANDLE) NULL);


	if(hwFile == INVALID_HANDLE_VALUE) 
	{
		char *ptr = NULL;
		FormatMessage(
			FORMAT_MESSAGE_ALLOCATE_BUFFER |
			FORMAT_MESSAGE_FROM_SYSTEM,
			0,
			GetLastError(),
			0,
			(char *)&ptr,
			1024,
			NULL);

		AfxMessageBox(ptr);
		LocalFree(ptr);
		return;
	}

	// Title 출력
	memset(szBuf, 0, sizeof(szBuf));
	wsprintf(szBuf, "%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s\r\n",theApp.multiLang->GetTextItem(TDS_DATE),
													  theApp.multiLang->GetTextItem(TDS_TIME), 
													  theApp.multiLang->GetTextItem(TDS_TERMINALID),
													  theApp.multiLang->GetTextItem(TDS_TERMINALNAME),
													  theApp.multiLang->GetTextItem(TDS_PARTITION),
													  theApp.multiLang->GetTextItem(TDS_ACCOUNT),													  
													  theApp.multiLang->GetTextItem(TDS_CLASS),
													  theApp.multiLang->GetTextItem(TDC_EVENT),
													  theApp.multiLang->GetTextItem(TDS_QUALIFIER),
													  theApp.multiLang->GetTextItem(TDS_ID),
													  theApp.multiLang->GetTextItem(TDC_REMARK));

	WriteFile(hwFile, szBuf, strlen(szBuf), &dwActBytes, NULL);


	// List 내용 출력
	char	szCol[EVL_TOTAL][129]; memset(szCol, 0, sizeof(szCol));

	int nCount = m_lcList.GetItemCount();	
	for(i = 0; i < nCount; i ++) 
	{
		for(j = 1; j < EVL_TOTAL; j ++)
		{
			m_lcList.GetItemText(i, j, szCol[j], 128);
		}
		
		char szDate[15], szTime[15];
		memset(szDate, 0, sizeof(szDate));
		memset(szTime, 0, sizeof(szTime));
		memcpy(szDate, szCol[1], 10);
		memcpy(szTime, &szCol[1][11], 8);
		
		wsprintf(szBuf, "%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s\r\n",
			szDate,
			szTime, 
			szCol[EVL_TERMINALID],
			szCol[EVL_TERMINALNAME],
			szCol[EVL_PARTITION],
			szCol[EVL_ACCOUNT],
			szCol[EVL_CLASS],
			szCol[EVL_EVENT],
			szCol[EVL_QUALIFIER],
			szCol[EVL_TARGETID],
			szCol[EVL_REMARK]);
		WriteFile(hwFile, szBuf, strlen(szBuf), &dwActBytes, NULL);
	}

	CloseHandle(hwFile);

	m_status = theApp.multiLang->GetTextItem(TDS_DONE_FILESAVE);
}


BOOL CLogMapEventDlg::PreTranslateMessage(MSG* pMsg) 
{
	if(pMsg->message == WM_KEYDOWN && pMsg->wParam == 0x1B) return FALSE; // ESC key시 전체 닫음
	
	return CDialog::PreTranslateMessage(pMsg);
}
