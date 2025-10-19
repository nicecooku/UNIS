// RegPayMoneyDlg.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "RegPayMoneyDlg.h"
#include "MainFrm.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CRegPayMoneyDlg message handlers

/////////////////////////////////////////////////////////////////////////////
// CRegPayMoneyDlgDlg dialog


CRegPayMoneyDlg::CRegPayMoneyDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CRegPayMoneyDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CRegPayMoneyDlg)
	m_nPayUnit = -1;
	m_dMoney1 = 0.0;
	m_dMoney2 = 0.0;
	m_dMoney3 = 0.0;
	m_dMoney4 = 0.0;
	m_code = _T("");
	m_name = _T("");
	m_dMoney6 = 0.0;
	m_dMoney5 = 0.0;
	//}}AFX_DATA_INIT
}


void CRegPayMoneyDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CRegPayMoneyDlg)
	DDX_Control(pDX, IDC_ED_MONEY6, m_edMoney6);
	DDX_Control(pDX, IDC_ED_MONEY5, m_edMoney5);
	DDX_Control(pDX, IDC_LC_LIST, m_lclist);
	DDX_Control(pDX, IDC_FR_PAYUNIT, m_frPayUnit);
	DDX_Control(pDX, IDC_FR_MONEY, m_frMoney);
	DDX_Control(pDX, IDC_FR_INPUTINFO, m_frInputInfo);
	DDX_Control(pDX, IDC_BT_REGIST, m_btRegist);
	DDX_Control(pDX, IDC_BT_MODIFY, m_btModify);
	DDX_Control(pDX, IDC_BT_DELETE, m_btDelete);
	DDX_Control(pDX, IDC_BT_CLOSE, m_btClose);
	DDX_Control(pDX, IDC_ED_MONEY4, m_edMoney4);
	DDX_Control(pDX, IDC_ED_MONEY3, m_edMoney3);
	DDX_Control(pDX, IDC_ED_MONEY2, m_edMoney2);
	DDX_Control(pDX, IDC_ED_MONEY1, m_edMoney1);
	DDX_Radio(pDX, IDC_RB_PAYUNIT0, m_nPayUnit);
	DDX_Text(pDX, IDC_ED_MONEY1, m_dMoney1);
	DDX_Text(pDX, IDC_ED_MONEY2, m_dMoney2);
	DDX_Text(pDX, IDC_ED_MONEY3, m_dMoney3);
	DDX_Text(pDX, IDC_ED_MONEY4, m_dMoney4);
	DDX_Text(pDX, IDC_ED_CODE, m_code);
	DDV_MaxChars(pDX, m_code, 4);
	DDX_Text(pDX, IDC_ED_NAME, m_name);
	DDV_MaxChars(pDX, m_name, 30);
	DDX_Text(pDX, IDC_ED_MONEY6, m_dMoney6);
	DDX_Text(pDX, IDC_ED_MONEY5, m_dMoney5);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CRegPayMoneyDlg, CDialog)
	//{{AFX_MSG_MAP(CRegPayMoneyDlg)
	ON_BN_CLICKED(IDC_BT_CLOSE, OnBtClose)
	ON_BN_CLICKED(IDC_BT_REGIST, OnBtRegist)
	ON_BN_CLICKED(IDC_BT_MODIFY, OnBtModify)
	ON_BN_CLICKED(IDC_BT_DELETE, OnBtDelete)
	ON_WM_CTLCOLOR()
	ON_NOTIFY(LVN_ITEMCHANGED, IDC_LC_LIST, OnItemchangedLcList)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CRegPayMoneyDlg message handlers

BOOL CRegPayMoneyDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	m_lclist.SetExtendedStyle(LVS_EX_FULLROWSELECT | LVS_EX_GRIDLINES);
	m_lclist.InsertColumn(0, theApp.multiLang->GetTextItem(TDS_CODE), LVCFMT_CENTER, 70);
	m_lclist.InsertColumn(1, theApp.multiLang->GetTextItem(TDS_NAME), LVCFMT_LEFT, 140);
	m_lclist.SetRowHeight(16);

	RefreshControls();

	RefreshData();

	// TODO: Add extra initialization here
	
	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CRegPayMoneyDlg::RefreshControls()
{
	// Title 변경
	SetWindowText(theApp.multiLang->GetTextItem(TDS_REG_PAYMONEY));

	// Text 변경
	GetDlgItem(IDC_ST_CODE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_CODE));
	GetDlgItem(IDC_ST_NAME)->SetWindowText(theApp.multiLang->GetTextItem(TDS_NAME));	
	GetDlgItem(IDC_BT_REGIST)->SetWindowText(theApp.multiLang->GetTextItem(TDM_ADD));
	GetDlgItem(IDC_BT_MODIFY)->SetWindowText(theApp.multiLang->GetTextItem(TDM_MODIFY));
	GetDlgItem(IDC_BT_DELETE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_DELETE));
	GetDlgItem(IDC_BT_CLOSE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_CLOSE));	

	GetDlgItem(IDC_RB_PAYUNIT0)->SetWindowText(theApp.multiLang->GetTextItem(TDC_PAYUNIT0));
	GetDlgItem(IDC_RB_PAYUNIT1)->SetWindowText(theApp.multiLang->GetTextItem(TDC_PAYUNIT1));
	GetDlgItem(IDC_RB_PAYUNIT2)->SetWindowText(theApp.multiLang->GetTextItem(TDC_PAYUNIT2));
	GetDlgItem(IDC_RB_PAYUNIT3)->SetWindowText(theApp.multiLang->GetTextItem(TDC_PAYUNIT3));
	GetDlgItem(IDC_RB_PAYUNIT4)->SetWindowText(theApp.multiLang->GetTextItem(TDC_PAYUNIT4));
	
	GetDlgItem(IDC_ST_WORKTIME1)->SetWindowText(theApp.multiLang->GetTextItem(TDC_WT1TIME));
	GetDlgItem(IDC_ST_WORKTIME2)->SetWindowText(theApp.multiLang->GetTextItem(TDC_WT2TIME));
	GetDlgItem(IDC_ST_WORKTIME3)->SetWindowText(theApp.multiLang->GetTextItem(TDC_WT3TIME));
	GetDlgItem(IDC_ST_WORKTIME4)->SetWindowText(theApp.multiLang->GetTextItem(TDC_WT4TIME));
	GetDlgItem(IDC_ST_WORKTIME5)->SetWindowText(theApp.multiLang->GetTextItem(TDC_WT5TIME));
	GetDlgItem(IDC_ST_WORKTIME6)->SetWindowText(theApp.multiLang->GetTextItem(TDC_WT6TIME));

	// 버턴 변경
	m_btRegist.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btModify.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btDelete.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btClose.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
	
	// Frame 변경
	GetDlgItem(IDC_FR_INPUTINFO)->SetWindowText(theApp.multiLang->GetTextItem(TDS_INPUTINFO));
	GetDlgItem(IDC_FR_PAYUNIT)->SetWindowText(theApp.multiLang->GetTextItem(TDS_PAYUNIT));
	GetDlgItem(IDC_FR_MONEY)->SetWindowText(theApp.multiLang->GetTextItem(TDS_MONEY));
	m_frInputInfo.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE)
		.SetBackgroundColor(BACKCOLOR).SetBorderColor(FRAMEBORDER);
	m_frPayUnit.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE)
		.SetBackgroundColor(BACKCOLOR).SetBorderColor(FRAMEBORDER);
	m_frMoney.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE)
		.SetBackgroundColor(BACKCOLOR).SetBorderColor(FRAMEBORDER);
}

void CRegPayMoneyDlg::RefreshData()
{
	SetCodeNameToList(GetDlgItem(IDC_LC_LIST), sc.listMoney);
	m_lclist.DeleteItem(0); 	// 기본코드 삭제

	m_nPayUnit = 0;
	m_dMoney1 = 0;
	m_dMoney2 = 0;
	m_dMoney3 = 0;
	m_dMoney4 = 0;
	m_dMoney5 = 0;
	m_dMoney6 = 0;

	UpdateData(FALSE);
}

void CRegPayMoneyDlg::OnBtClose() 
{
	CDialog::OnCancel();
}

void CRegPayMoneyDlg::OnBtRegist() 
{
	if(!UpdateData(TRUE)) return;

	CheckCodeAndName(GetDlgItem(IDC_ED_CODE), SIZE_CODE4, GetDlgItem(IDC_ED_NAME), SIZE_NAME);

	LVFINDINFO	lvfi;
	lvfi.flags = LVFI_STRING;
	lvfi.psz = m_code.GetBuffer(0);
	int iItem = m_lclist.FindItem(&lvfi);
	if(iItem >= 0) // Exist
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_EXIST_CODE));
		return;
	}
	
	// 값 얻기
	if(!GetMoneyInfoValue()) return;

	BYTE retVal = theApp.udb.dbRecordWrite("tMoney", 9,
			"c_code", COL_VCHAR, m_code.GetBuffer(0), m_code.GetLength(),
			"c_name", COL_VCHAR, m_name.GetBuffer(0), m_name.GetLength(),
			"L_PayUnit", COL_LONG, &mi.payunit, sizeof mi.payunit,
			"D_WT1Money", COL_DOUBLE, &mi.wt1, sizeof mi.wt1,
			"D_WT2Money", COL_DOUBLE, &mi.wt2, sizeof mi.wt2,
			"D_WT3Money", COL_DOUBLE, &mi.wt3, sizeof mi.wt3,
			"D_WT4Money", COL_DOUBLE, &mi.wt4, sizeof mi.wt4,
			"D_WT5Money", COL_DOUBLE, &mi.wt5, sizeof mi.wt5,
			"D_WT6Money", COL_DOUBLE, &mi.wt6, sizeof mi.wt6);
	
	if(retVal == RSP_OK)
	{
		m_lclist.InsertItem(0, m_code);
		m_lclist.SetItemText(0, 1, m_name);
		
		InsertCodeNameList(sc.listMoney, m_code, m_name, &mi, sizeof(stMoneyInfo));
		DBSaveAuditServerLog(sc.logon.uid, JOB_CLASS_MONEY, JOB_PROC_INSERT, m_code);
		// 관련 정보 삭 다시 고치자 ==> 서버로 변경내용 전파요청
		((CMainFrame*)AfxGetMainWnd())->UpdateRegistCode(JOB_CLASS_MONEY, JOB_PROC_INSERT, m_code);
		BroadcastClientModify(JOB_CLASS_MONEY, JOB_PROC_INSERT, m_code, 0, 0);
	}
	else
	{
		theApp.udb.ErrorMessage("[W:tMoney] Fail to Regist Money");
		return;
	}

	m_lclist.SortTextItems(0, TRUE);
}

void CRegPayMoneyDlg::OnBtModify() 
{
	if(!UpdateData(TRUE)) return;

	CheckCodeAndName(GetDlgItem(IDC_ED_CODE), SIZE_CODE4, GetDlgItem(IDC_ED_NAME), SIZE_NAME);

	LVFINDINFO	lvfi;
	lvfi.flags = LVFI_STRING;
	lvfi.psz = m_code.GetBuffer(0);
	int iItem = m_lclist.FindItem(&lvfi);
	if(iItem < 0) // None
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_NONE_CODE));
		return;
	}

	if(AfxMessageBox(theApp.multiLang->GetTextItem(TDS_CONF_MODIFY), MB_OKCANCEL) == IDCANCEL) return;
	
	// 값 얻기
	if(!GetMoneyInfoValue()) return;

	char	q[1024];
	long	nameLen = m_name.GetLength();
	sprintf(q, "where c_code = '%s'", m_code);
	BYTE retVal = theApp.udb.dbRecordUpdate("tMoney", 8, q,
					"c_name", COL_VCHAR, m_name.GetBuffer(0), nameLen,
					"L_PayUnit", COL_LONG, &mi.payunit, sizeof mi.payunit,
					"D_WT1Money", COL_DOUBLE, &mi.wt1, sizeof mi.wt1,
					"D_WT2Money", COL_DOUBLE, &mi.wt2, sizeof mi.wt2,
					"D_WT3Money", COL_DOUBLE, &mi.wt3, sizeof mi.wt3,
					"D_WT4Money", COL_DOUBLE, &mi.wt4, sizeof mi.wt4,
					"D_WT5Money", COL_DOUBLE, &mi.wt5, sizeof mi.wt5,
					"D_WT6Money", COL_DOUBLE, &mi.wt6, sizeof mi.wt6);
	if(retVal == RSP_OK)
	{
		m_lclist.SetItemText(iItem, 1, m_name);
		stCodeName *pCN = FindCodeNameWithCode(sc.listMoney, m_code);
		strcpy(pCN->name, m_name);
		memcpy(pCN->pInfo, &mi, sizeof stMoneyInfo);
		DBSaveAuditServerLog(sc.logon.uid, JOB_CLASS_MONEY, JOB_PROC_MODIFY, m_code);
		// 관려정보 삭 고치고 서버로 통보
		((CMainFrame*)AfxGetMainWnd())->UpdateRegistCode(JOB_CLASS_MONEY, JOB_PROC_MODIFY, m_code);
		BroadcastClientModify(JOB_CLASS_MONEY, JOB_PROC_MODIFY, m_code, 0, 0);
	}
	else
	{
		theApp.udb.ErrorMessage("[U:tMoney] Fail to Modify Money");
	}
	UpdateData(FALSE);
}

bool CRegPayMoneyDlg::GetMoneyInfoValue()
{
	mi.payunit = m_nPayUnit;
	// 소숫점 자리수 체크
	if(!IsRightFloatDigit(GetDlgItem(IDC_ED_MONEY1), sc.moneyDigit, theApp.multiLang->GetTextItem(TDC_WT1TIME))) return false;
	if(!IsRightFloatDigit(GetDlgItem(IDC_ED_MONEY2), sc.moneyDigit, theApp.multiLang->GetTextItem(TDC_WT2TIME))) return false;
	if(!IsRightFloatDigit(GetDlgItem(IDC_ED_MONEY3), sc.moneyDigit, theApp.multiLang->GetTextItem(TDC_WT3TIME))) return false;
	if(!IsRightFloatDigit(GetDlgItem(IDC_ED_MONEY4), sc.moneyDigit, theApp.multiLang->GetTextItem(TDC_WT4TIME))) return false;
	if(!IsRightFloatDigit(GetDlgItem(IDC_ED_MONEY5), sc.moneyDigit, theApp.multiLang->GetTextItem(TDC_WT5TIME))) return false;
	if(!IsRightFloatDigit(GetDlgItem(IDC_ED_MONEY6), sc.moneyDigit, theApp.multiLang->GetTextItem(TDC_WT6TIME))) return false;

	mi.wt1 = m_dMoney1;
	mi.wt2 = m_dMoney2;
	mi.wt3 = m_dMoney3;
	mi.wt4 = m_dMoney4;
	mi.wt5 = m_dMoney5;
	mi.wt6 = m_dMoney6;
	return true;
}

bool CRegPayMoneyDlg::IsRightFloatDigit(CWnd *pWnd, long digitPoint, LPCSTR strName)
{
	CString str;
	pWnd->GetWindowText(str);
	int idxPoint = str.Find('.');
	int lenNumber = str.GetLength();
	if(idxPoint > 0)
	{
		if((lenNumber-idxPoint-1) > digitPoint)
		{
			str.Format("%s(%s) \n%s", theApp.multiLang->GetTextItem(TDS_INPUT_ERROR), strName, theApp.multiLang->GetTextItem(TDS_ERROR_MONEY));
			AfxMessageBox(str);
			SetFocusEdit(pWnd);
			return false;
		}
	}
	return true;
}

void CRegPayMoneyDlg::OnBtDelete() 
{
	UpdateData(TRUE);

	if(m_code == NONE_DEFINED)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_MSG_DEFAULTCODE));
		return;
	}
	if(!IsRightCode(m_code, 4)) 
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_CODEINVALID));
		return;
	}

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

	// 실제 삭제 작업(해당코드 관련정보 미지정으로 변경시킴)
	bool bResult = true;
	BYTE retVal = theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_OFF);

	char	defcode[5];
	long	codeLen = sprintf(defcode, NONE_DEFINED);
	CString strQ;
	strQ.Format("where C_Money = '%s'", m_code);
	
	// 사원정보의 시급액코드 미지정으로 변경
	retVal = theApp.udb.dbRecordUpdate("tEmploye", 1, strQ,
					"C_Money", COL_CHAR, defcode, codeLen);
	if(retVal != RSP_OK)
	{
		theApp.udb.ErrorMessage("[U:tEmploye] Fail to Delete Money");
		bResult = false;
	}
	// 실제 시급액 코드 삭제
	strQ.Format("where c_code = '%s'", m_code);
	retVal = theApp.udb.dbRecordDelete("tMoney", strQ);
	if(retVal != RSP_OK)
	{
		theApp.udb.ErrorMessage("[D:tMoney] Fail to Delete Money");
		bResult = false;
	}

	if(bResult)
	{
		retVal = theApp.udb.dbExecuteTransact(SQL_COMMIT);
		m_lclist.DeleteItem(iItem);
		DeleteCodeNameWithCode(sc.listMoney, m_code);
		DBSaveAuditServerLog(sc.logon.uid, JOB_CLASS_MONEY, JOB_PROC_DELETE, m_code);
		// 관련정보 삭 고치고 서버로 통보
		((CMainFrame*)AfxGetMainWnd())->UpdateRegistCode(JOB_CLASS_MONEY, JOB_PROC_DELETE, m_code);
		BroadcastClientModify(JOB_CLASS_MONEY, JOB_PROC_DELETE, m_code, 0, 0);
	}
	else
	{
		retVal = theApp.udb.dbExecuteTransact(SQL_ROLLBACK);
	}
	retVal = theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_ON);
}

HBRUSH CRegPayMoneyDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

void CRegPayMoneyDlg::OnItemchangedLcList(NMHDR* pNMHDR, LRESULT* pResult) 
{
	NM_LISTVIEW* pNMListView = (NM_LISTVIEW*)pNMHDR;
	if(pNMListView->uNewState == 3)
	{
		CString	str;

		int	nItem = pNMListView->iItem;
		m_code = m_lclist.GetItemText(nItem, 0);
		m_name = m_lclist.GetItemText(nItem, 1);

		// 기타 정보 DB에서 읽어서 표시함.
		CString	strQ;
		long	len, len1, len2, len3, len4, len5, len6;

		strQ.Format("where c_code = '%s'", m_code);
		BYTE retVal = theApp.udb.dbRecordRead("tMoney", 7, strQ,
			"L_PayUnit", COL_LONG, &m_nPayUnit, sizeof m_nPayUnit, &len,
			"D_WT1Money", COL_DOUBLE, &m_dMoney1, sizeof m_dMoney1, &len1,
			"D_WT2Money", COL_DOUBLE, &m_dMoney2, sizeof m_dMoney2, &len2,
			"D_WT3Money", COL_DOUBLE, &m_dMoney3, sizeof m_dMoney3, &len3,
			"D_WT4Money", COL_DOUBLE, &m_dMoney4, sizeof m_dMoney4, &len4,
			"D_WT5Money", COL_DOUBLE, &m_dMoney5, sizeof m_dMoney5, &len5,
			"D_WT6Money", COL_DOUBLE, &m_dMoney6, sizeof m_dMoney6, &len6);

		if(retVal == RSP_OK)
		{
			UpdateData(FALSE);
		}
		else
		{
			theApp.udb.ErrorMessage("[R:tMoney] Fail to Get Money Info.!!!");
		}
	}
	*pResult = 0;
}
