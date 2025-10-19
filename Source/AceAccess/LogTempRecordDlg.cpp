// LogTempRecordDlg.cpp : implementation file
//

#include "stdafx.h"
#include APP_HEADER_FILE
#include "LogTempRecordDlg.h"
#include "GlobalFunc.h"
#include "ViewEmploye.h"
#include "LogSearchMainDlg.h"
#include "../Common/UCMultiLang/UCMultiLang.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

extern System_Config	sc;

/////////////////////////////////////////////////////////////////////////////
// CLogTempRecordDlg dialog


CLogTempRecordDlg::CLogTempRecordDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CLogTempRecordDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CLogTempRecordDlg)
	m_status = _T("");
	//}}AFX_DATA_INIT
}


void CLogTempRecordDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CLogTempRecordDlg)
	DDX_Control(pDX, IDC_BT_RESET_COLUMN, m_btResetColumn);
	DDX_Control(pDX, IDC_BT_SEARCH, m_btnSearch);
	DDX_Control(pDX, IDC_BT_DELETE, m_btnDelete);
	DDX_Control(pDX, IDC_LC_LIST, m_lclist);
	DDX_Text(pDX, IDC_STATUS, m_status);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CLogTempRecordDlg, CDialog)
	//{{AFX_MSG_MAP(CLogTempRecordDlg)
	ON_BN_CLICKED(IDC_BT_SEARCH, OnBtSearch)
	ON_BN_CLICKED(IDC_BT_DELETE, OnBtDelete)
	ON_WM_CTLCOLOR()
	ON_BN_CLICKED(IDC_BT_RESET_COLUMN, OnBtResetColumn)
	ON_WM_DESTROY()
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CLogTempRecordDlg message handlers
BOOL CLogTempRecordDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	pDlg = (CLogSearchMainDlg*)GetParent()->GetParent();
	((CLogSearchMainDlg*)pDlg)->pTabDlg[5] = this;

	RefreshControls();
	
	if(!sc.logon.auth.delResult) // 삭제 권한 없음
	{
		GetDlgItem(IDC_BT_DELETE)->EnableWindow(FALSE);
	}

	m_lclist.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT | LVS_EX_HEADERDRAGDROP);
	m_lclist.InsertColumn(0, theApp.multiLang->GetTextItem(TDS_TIME), LVCFMT_LEFT);
	m_lclist.InsertColumn(1, theApp.multiLang->GetTextItem(TDS_TERMINALID), LVCFMT_CENTER);
	m_lclist.InsertColumn(2, theApp.multiLang->GetTextItem(TDS_USERID), LVCFMT_CENTER);
	m_lclist.InsertColumn(3, theApp.multiLang->GetTextItem(TDS_NAME), LVCFMT_LEFT);
	m_lclist.InsertColumn(4, theApp.multiLang->GetTextItem(TDS_UNIQUEID), LVCFMT_CENTER);
	m_lclist.InsertColumn(5, theApp.multiLang->GetTextItem(TDS_CLASS), LVCFMT_CENTER);
	m_lclist.InsertColumn(6, theApp.multiLang->GetTextItem(TDS_MODE), LVCFMT_CENTER);
	m_lclist.InsertColumn(7, theApp.multiLang->GetTextItem(TDS_TYPE), LVCFMT_CENTER);
	m_lclist.InsertColumn(8, theApp.multiLang->GetTextItem(TDS_RESULT), LVCFMT_CENTER);
	m_lclist.SetRowHeight(16);

	if(!LoadListColumnWidth(m_lclist, "LogTempRecordDlg")) OnBtResetColumn();

	m_status = "";

	UpdateData(FALSE);

	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CLogTempRecordDlg::OnDestroy() 
{
	SaveListColumnWidth(m_lclist, "LogTempRecordDlg");

	CDialog::OnDestroy();
}

void CLogTempRecordDlg::OnBtResetColumn() 
{
	m_lclist.SetColumnWidth(0, 140);
	m_lclist.SetColumnWidth(1, 80);
	m_lclist.SetColumnWidth(2, 80);
	m_lclist.SetColumnWidth(3, 100);
	m_lclist.SetColumnWidth(4, 80);
	m_lclist.SetColumnWidth(5, 60);
	m_lclist.SetColumnWidth(6, 60);
	m_lclist.SetColumnWidth(7, 60);
	m_lclist.SetColumnWidth(8, 130);
}

void CLogTempRecordDlg::RefreshControls()	//by_sohn_20080714
{
	//SetWindowText(theApp.multiLang->GetTextItem(TDS_TITLE_AUDITSERVER)); // Title

	GetDlgItem(IDC_BT_SEARCH)->SetWindowText(theApp.multiLang->GetTextItem(TDM_SEARCH));
	GetDlgItem(IDC_BT_DELETE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_DELETE));
	GetDlgItem(IDC_BT_RESET_COLUMN)->SetWindowText(theApp.multiLang->GetTextItem(TDM_RESET_COLUMN));

	m_btnSearch.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btnDelete.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btResetColumn.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
}

void CLogTempRecordDlg::OnBtSearch() 
{
	if(sc.logon.uid != 0) // 마스타 권한
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
		return;
	}
	// UNIS_Temp Database 연결
	CUDBClient	udbTemp;
	bool	bConnectTemp = true;
	BYTE retVal;
	if(udbTemp.svrConnect(sc.udbServerIP, sc.udbServerPort) == RSP_OK)
	{
		retVal = udbTemp.dbGetSource(ODBC_UNISTEMP_NAME, ODBC_UNISTEMP_USER, ODBC_UNISTEMP_PSWD);
		if(retVal == RSP_OK)
		{
			if(udbTemp.dbConnect(ODBC_UNISTEMP_NAME, ODBC_UNISTEMP_USER, ODBC_UNISTEMP_PSWD) == RSP_OK)
			{
				bConnectTemp = true;
			}
			else
			{
				udbTemp.ErrorMessage("[UNIS_Work] Fail to connect Database.!!!");
				bConnectTemp = false;
			}
		}
		else
		{
			udbTemp.ErrorMessage("[UNIS_Temp] Not registed at ODBC Management.!!!");
			bConnectTemp = false;
		}
	}
	else
	{
		udbTemp.ErrorMessage("[C:UDB] Fail to connect UDB_Server");
		bConnectTemp = false;
	}

	if(!bConnectTemp)
	{
		udbTemp.dbDisconnect();
		udbTemp.svrDisconnect();
		return;
	}

	// 실제 데이타 조회
	m_status = theApp.multiLang->GetTextItem(TDS_MSG_PLEASEWAIT);

	UpdateData(TRUE);
	m_lclist.DeleteAllItems();

	CString str;
	str.Format("order by C_Date, C_Time");

	char d_date[SIZE_DATEONLY+1]={0,};		long l_date;
	char d_time[SIZE_TIMEONLY+1]={0,};		long l_time;
	long d_tid;								long l_tid;
	long d_uid;								long l_uid;
	char d_name[SIZE_NAME+1]={0,};			long l_name;
	char d_unique[SIZE_UNIQUEID+1]={0,};	long l_unique;
	char d_card[SIZE_CARDNUM+1];			long l_card;
	long d_user;							long l_user;
	long d_mode;							long l_mode;
	long d_type;							long l_type;
	long d_result;							long l_result;

	int idx = 0;
	retVal = udbTemp.dbFetchRead("tEnter", 11, str,
						"C_Date", COL_CHAR, d_date, sizeof d_date, &l_date,
						"C_Time", COL_CHAR, d_time, sizeof d_time, &l_time,
						"L_TID", COL_LONG, &d_tid, sizeof d_tid, &l_tid,
						"L_UID", COL_LONG, &d_uid, sizeof d_uid, &l_uid,
						"C_Name", COL_VCHAR, d_name, sizeof d_name, &l_name,
						"C_Unique", COL_VCHAR, d_unique, sizeof d_unique, &l_unique,
						"C_Card", COL_VCHAR, d_card, sizeof d_card, &l_card,
						"L_UserType", COL_LONG, &d_user, sizeof LONG, &l_user,
						"L_Mode", COL_LONG, &d_mode, sizeof LONG, &l_mode,
						"L_MatchingType", COL_LONG, &d_type, sizeof LONG, &l_type,
						"L_Result", COL_LONG, &d_result, sizeof LONG, &l_result);
	while(retVal == RSP_OK)
	{
		retVal = udbTemp.dbFetchGet();
		if(retVal == RSP_OK)
		{
			// 리스트 추가
			// List에 아이템을 Insert한다
			str.Format("%.4s-%.2s-%.2s %.2s:%.2s:%.2s", 
				&d_date[0], &d_date[4], &d_date[6], &d_time[0], &d_time[2], &d_time[4]);
			m_lclist.InsertItem(idx, str);
			//출입문 ID
			m_lclist.SetItemText(idx, 1, Val2Str(d_tid, sc.tidCipher));
			//출입자 ID
			if(d_uid < 0) str = NONE_DEFINED;
			else str = Val2Str(d_uid, sc.uidCipher);
			m_lclist.SetItemText(idx, 2, str);
			//출입자 NAME
			m_lclist.SetItemText(idx, 3, d_name);
			//출입자 주민번호
			m_lclist.SetItemText(idx, 4, d_unique);

			//출입자 Class(User or Visitor)
			if(d_user == 0) str = theApp.multiLang->GetTextItem(TDS_USER);
			else if(d_user == 1) str = theApp.multiLang->GetTextItem(TDS_VISITOR);
			else str = NONE_DEFINED;
			m_lclist.SetItemText(idx, 5, str);

			// 메뉴구분
			str.Format("%d", d_mode);
			m_lclist.SetItemText(idx, 6, str);

			//출입 Type
			if(d_type == 0) str = theApp.multiLang->GetTextItem(TDS_RESULT_TYPE0);
			else if(d_type == 1) str = theApp.multiLang->GetTextItem(TDS_RESULT_TYPE1);
			else if(d_type == 2) str = theApp.multiLang->GetTextItem(TDS_RESULT_TYPE2);
			else if(d_type == 3) str = theApp.multiLang->GetTextItem(TDS_RESULT_TYPE3);
			else if(d_type == 4) str = theApp.multiLang->GetTextItem(TDS_RESULT_TYPE4);
			else if(d_type == 16) str = "RFID";  // RFID for People Count
			else str = NONE_DEFINED;
			m_lclist.SetItemText(idx, 7, str);
			//출입 Result
			switch(d_result)
			{
				case 0x00: m_lclist.SetItemText(idx,8,theApp.multiLang->GetTextItem(TDS_SUCCESS));break;
				case 0x01: m_lclist.SetItemText(idx,8,theApp.multiLang->GetTextItem(TDS_INVALID_USER));break;
				case 0x02: m_lclist.SetItemText(idx,8,theApp.multiLang->GetTextItem(TDS_MATCHING_FAILED));break;
				case 0x03: m_lclist.SetItemText(idx,8,theApp.multiLang->GetTextItem(TDS_NO_PERMISSION));break;
				case 0x04: m_lclist.SetItemText(idx,8,theApp.multiLang->GetTextItem(TDS_CAPTURE_FAILED));break;
				case 0x05: m_lclist.SetItemText(idx,8,theApp.multiLang->GetTextItem(TDS_DUPLICATE));break;
				case 0x06: m_lclist.SetItemText(idx,8,theApp.multiLang->GetTextItem(TDS_BAD_PASSBACK));break;
				case 0x09: m_lclist.SetItemText(idx,8,theApp.multiLang->GetTextItem(TDS_FACE_DETECTION));break;
				case 0x0a: m_lclist.SetItemText(idx,8,theApp.multiLang->GetTextItem(TDC_BLACKLIST_ATTEMPT));break;
				case 0x20: m_lclist.SetItemText(idx,8,theApp.multiLang->GetTextItem(TDS_SOFT_PASSBACK_SUCCESS));break;
				case 0x21: m_lclist.SetItemText(idx,8,theApp.multiLang->GetTextItem(TDS_DURESS_FINGER));break;
				default:
					m_lclist.SetItemText(idx,8,theApp.multiLang->GetTextItem(TDS_FAIL));
			}
			
			idx ++;
		}
	}
	if(retVal == RSP_ERROR)
	{
		udbTemp.ErrorMessage("[UNIS_TEMP FR:tEnter] Fail to get unis_temp record");
	}
	retVal = udbTemp.dbFetchEnd();

	udbTemp.dbDisconnect();
	udbTemp.svrDisconnect();

	m_status.Format(theApp.multiLang->GetTextItem(TDF_RESULT_SEARCH), m_lclist.GetItemCount());
	UpdateData(FALSE);
}

void CLogTempRecordDlg::OnBtDelete() 
{
	if(!sc.logon.auth.delResult)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
		return;
	}
	
	UpdateData(TRUE);

	if(m_lclist.GetItemCount() <= 0)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_NONE_SEARCH_RESULT));
		return ;
	}

	if(AfxMessageBox(theApp.multiLang->GetTextItem(TDS_CONF_DELETE), MB_OKCANCEL) == IDCANCEL) return;
	
	// UNIS_Temp Database 연결
	CUDBClient	udbTemp;
	bool	bConnectTemp = true;
	BYTE retVal;
	if(udbTemp.svrConnect(sc.udbServerIP, sc.udbServerPort) == RSP_OK)
	{
		retVal = udbTemp.dbGetSource(ODBC_UNISTEMP_NAME, ODBC_UNISTEMP_USER, ODBC_UNISTEMP_PSWD);
		if(retVal == RSP_OK)
		{
			if(udbTemp.dbConnect(ODBC_UNISTEMP_NAME, ODBC_UNISTEMP_USER, ODBC_UNISTEMP_PSWD) == RSP_OK)
			{
				bConnectTemp = true;
			}
			else
			{
				udbTemp.ErrorMessage("[UNIS_Work] Fail to connect Database.!!!");
				bConnectTemp = false;
			}
		}
		else
		{
			udbTemp.ErrorMessage("[UNIS_Temp] Not registed at ODBC Management.!!!");
			bConnectTemp = false;
		}
	}
	else
	{
		udbTemp.ErrorMessage("[C:UDB] Fail to connect UDB_Server");
		bConnectTemp = false;
	}

	if(!bConnectTemp)
	{
		udbTemp.dbDisconnect();
		udbTemp.svrDisconnect();
		return;
	}

	CString str;
	str.Format("delete from tEnter");
	retVal = udbTemp.dbExecuteQuery(str);
	if(retVal == RSP_OK)
	{
		m_lclist.DeleteAllItems();
		m_status = theApp.multiLang->GetTextItem(TDS_DONE_DELETE);
	}
	else
	{
		udbTemp.ErrorMessage("[UNIS_TEMP D:tEnter] Fail to delete unis_temp record");
		m_status = theApp.multiLang->GetTextItem(TDS_FAIL_PROCESS);
	}

	udbTemp.dbDisconnect();
	udbTemp.svrDisconnect();

	UpdateData(FALSE);
}


HBRUSH CLogTempRecordDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}



BOOL CLogTempRecordDlg::PreTranslateMessage(MSG* pMsg) 
{
	if(pMsg->message == WM_KEYDOWN && pMsg->wParam == 0x1B) return FALSE; // ESC key시 전체 닫음
	
	return CDialog::PreTranslateMessage(pMsg);
}
