// RegBrandDlg.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "RegBrandDlg.h"
#include "RegCompanyInfoDlg.h"
#include "ViewPeopleCount.h"
#include "../Common/UCMultiLang/UCMultiLang.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

extern System_Config sc;

/////////////////////////////////////////////////////////////////////////////
// CRegBrandDlg dialog


CRegBrandDlg::CRegBrandDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CRegBrandDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CRegBrandDlg)
	m_code = _T("");
	m_name = _T("");
	//}}AFX_DATA_INIT
}


void CRegBrandDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CRegBrandDlg)
	DDX_Control(pDX, IDC_BT_REGIST, m_btnRegist);
	DDX_Control(pDX, IDC_BT_MODIFY, m_btnModify);
	DDX_Control(pDX, IDC_BT_DELETE, m_btnDelete);
	DDX_Control(pDX, IDC_BT_CLOSE, m_btnClose);
	DDX_Control(pDX, IDC_LC_LIST, m_lclist);
	DDX_Text(pDX, IDC_ED_CODE, m_code);
	DDV_MaxChars(pDX, m_code, 30);
	DDX_Text(pDX, IDC_ED_NAME, m_name);
	DDV_MaxChars(pDX, m_name, 30);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CRegBrandDlg, CDialog)
	//{{AFX_MSG_MAP(CRegBrandDlg)
	ON_BN_CLICKED(IDC_BT_REGIST, OnBtRegist)
	ON_WM_CTLCOLOR()
	ON_BN_CLICKED(IDC_BT_MODIFY, OnBtModify)
	ON_BN_CLICKED(IDC_BT_DELETE, OnBtDelete)
	ON_NOTIFY(LVN_ITEMCHANGED, IDC_LC_LIST, OnItemchangedLcList)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CRegBrandDlg message handlers

BOOL CRegBrandDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	pDlg = (CRegCompanyInfoDlg*)GetParent()->GetParent();
	((CRegCompanyInfoDlg*)pDlg)->pTabDlg[0] = this;

	defLen = sprintf(defCode, NONE_DEFINED);
	((CEdit*)GetDlgItem(IDC_ED_CODE))->SetLimitText(SIZE_BRAND_CODE);

	RefreshControls();
	m_lclist.SetExtendedStyle(LVS_EX_FULLROWSELECT | LVS_EX_GRIDLINES);
	m_lclist.InsertColumn(0, theApp.multiLang->GetTextItem(TDS_CODE), LVCFMT_CENTER, 60);
	m_lclist.InsertColumn(1, theApp.multiLang->GetTextItem(TDS_NAME), LVCFMT_LEFT, 160);

	RefreshData();

	UpdateData(FALSE);
	
	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CRegBrandDlg::RefreshControls()
{
	// Title 변경
	//SetWindowText(theApp.multiLang->GetTextItem(TDS_REG_BRANCH));

	// Text 변경
	GetDlgItem(IDC_ST_CODE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_CODE));
	GetDlgItem(IDC_ST_NAME)->SetWindowText(theApp.multiLang->GetTextItem(TDS_NAME));
	GetDlgItem(IDC_BT_REGIST)->SetWindowText(theApp.multiLang->GetTextItem(TDM_ADD));
	GetDlgItem(IDC_BT_MODIFY)->SetWindowText(theApp.multiLang->GetTextItem(TDM_MODIFY));
	GetDlgItem(IDC_BT_DELETE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_DELETE));
	GetDlgItem(IDC_BT_CLOSE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_CLOSE));
	// Frame 변경
	GetDlgItem(IDC_FR_INPUTINFO)->SetWindowText(theApp.multiLang->GetTextItem(TDS_INPUTINFO));

}

void CRegBrandDlg::RefreshData()
{
	if(sc.logon.auth.regAdmin!=1)
	{
		return;
	}

	SetCodeNameToList(GetDlgItem(IDC_LC_LIST), sc.listBrand);
	m_lclist.DeleteItem(0); 	// 기본코드 삭제
}

void CRegBrandDlg::OnBtRegist() 
{	
	if(sc.logon.auth.regAdmin!=1)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
		return;
	}

	UpdateData(TRUE);

	if(m_code == defCode)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_MSG_DEFAULTCODE));
		return;
	}
	if(!IsRightCode(m_code)) 
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_CODEINVALID));
		return;
	}

	if(m_name.GetLength() == 0)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_NAME));
		return;
	}
	LVFINDINFO	lvfi;
	lvfi.flags = LVFI_STRING;
	lvfi.psz = m_code.GetBuffer(0);
	int iItem = m_lclist.FindItem(&lvfi);
	if(iItem >= 0) // Exist
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_EXIST_CODE));
		return;
	}	

	BYTE retVal = theApp.udb.dbRecordWrite("cBrand", 2,
			"c_code", COL_VCHAR, m_code.GetBuffer(0), m_code.GetLength(),
			"c_name", COL_VCHAR, m_name.GetBuffer(0), m_name.GetLength());
	
	if(retVal == RSP_OK)
	{
		m_lclist.InsertItem(m_lclist.GetItemCount(), m_code);
		m_lclist.SetItemText(m_lclist.GetItemCount()-1, 1, m_name);
		InsertCodeNameList(sc.listBrand, m_code, m_name);
		m_code=""; m_name="";
	}
	else
	{
		theApp.udb.ErrorMessage("[W:cBrand] Fail to Regist Brand");
		return;
	}

	m_lclist.SortTextItems(0, TRUE);	
}

void CRegBrandDlg::OnBtModify() 
{
	if(sc.logon.auth.regAdmin!=1)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
		return;
	}

	UpdateData(TRUE);

	if(m_code == defCode)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_MSG_DEFAULTCODE));
		return;
	}
	if(!IsRightCode(m_code)) 
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_CODEINVALID));
		return;
	}

	if(m_name.GetLength() == 0)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_NAME));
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

	if(AfxMessageBox(theApp.multiLang->GetTextItem(TDS_CONF_MODIFY), MB_OKCANCEL) == IDCANCEL) return;

	BYTE retVal = theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_OFF);

	bool bResult = true;
	char	q[1024];
	long	nameLen = m_name.GetLength();
	sprintf(q, "where c_code = '%s'", m_code);
	retVal = theApp.udb.dbRecordUpdate("cBrand", 1, q,
					"c_name", COL_VCHAR, m_name.GetBuffer(0), nameLen);
	if(retVal != RSP_OK)
	{
		theApp.udb.ErrorMessage("[U:cBrand] Fail to Modify Office");
		bResult = false;
	}

	if(bResult)
	{
		m_lclist.SetItemText(iItem, 1, m_name);
		stCodeName *pCN = FindCodeNameWithCode(sc.listBrand, m_code);
		strcpy(pCN->name, m_name);
		// 관려정보 삭 고치고 서버로 통보
		//((CMainFrame*)AfxGetMainWnd())->UpdateRegistCode(JOB_CLASS_OFFICE, JOB_PROC_MODIFY, m_code);
		//BroadcastClientModify(JOB_CLASS_OFFICE, JOB_PROC_MODIFY, m_code, 0, 0);
		//((CViewPeopleCount*)theApp.pChildView[VIEW_PEOPLE_COUNT])->ModifyViewItemWithID(m_code, m_name);
		retVal = theApp.udb.dbExecuteTransact(SQL_COMMIT);
		retVal = theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_ON);
	}
	else
	{
		retVal = theApp.udb.dbExecuteTransact(SQL_ROLLBACK);
		retVal = theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_ON);
	}
	UpdateData(FALSE);	
}

void CRegBrandDlg::OnBtDelete() 
{	
	if(sc.logon.auth.regAdmin!=1)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
		return;
	}

	UpdateData(TRUE);

	if(m_code == defCode)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_MSG_DEFAULTCODE));
		return;
	}

	// 잘못된 코드 삭제위해 코드 체크 하지않음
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
	
	bool	bResult = true;
	BYTE	retVal;
	CString str;

	retVal = theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_OFF);
	
	// 사업장 코드 미지정으로 변경
	str.Format("where C_BrandCode = '%s'", m_code);
	retVal = theApp.udb.dbRecordUpdate("cOffice", 1, str,
					"C_BrandCode", COL_VCHAR, defCode, defLen);
	if(retVal != RSP_OK)
	{
		theApp.udb.ErrorMessage("[U:cOffice] Fail to Update Office");
		bResult = false;
		goto LABEL_NEXT;
	}
	// 브랜드 코드 삭제
	str.Format("where c_code = '%s'", m_code);
	retVal = theApp.udb.dbRecordDelete("cBrand", str);
	if(retVal != RSP_OK)
	{
		theApp.udb.ErrorMessage("[D:cBrand] Fail to Delete Brand");
		bResult = false;
		goto LABEL_NEXT;
	}

LABEL_NEXT:
	if(bResult)
	{
		retVal = theApp.udb.dbExecuteTransact(SQL_COMMIT);
		retVal = theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_ON);
		Sleep(100);
		m_lclist.DeleteItem(iItem);
		DeleteCodeNameWithCode(sc.listBrand, m_code);
		//DBSaveAuditServerLog(sc.logon.uid, JOB_CLASS_OFFICE, JOB_PROC_DELETE, m_code);
		// 관련정보 삭 고치고 서버로 통보
		//((CMainFrame*)AfxGetMainWnd())->UpdateRegistCode(JOB_CLASS_OFFICE, JOB_PROC_DELETE, m_code);
		//BroadcastClientModify(JOB_CLASS_OFFICE, JOB_PROC_DELETE, m_code, 0, 0);
		//((CViewPeopleCount*)theApp.pChildView[VIEW_PEOPLE_COUNT])->DeleteViewItemWithID(m_code, m_name);
		m_code=""; m_name="";
	}
	else
	{
		retVal = theApp.udb.dbExecuteTransact(SQL_ROLLBACK);
		retVal = theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_ON);
	}
	UpdateData(FALSE);	
}

HBRUSH CRegBrandDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 

	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);	
	return hbr;
}

BOOL CRegBrandDlg::PreTranslateMessage(MSG* pMsg) 
{
	if(pMsg->message == WM_KEYDOWN && pMsg->wParam == 0x1B) return FALSE; // ESC key시 전체 닫음
	
	return CDialog::PreTranslateMessage(pMsg);
}



void CRegBrandDlg::OnItemchangedLcList(NMHDR* pNMHDR, LRESULT* pResult) 
{
	NM_LISTVIEW* pNMListView = (NM_LISTVIEW*)pNMHDR;
	if(pNMListView->uNewState == 3)
	{
		int	iItem = pNMListView->iItem;
		m_code = m_lclist.GetItemText(iItem, 0);
		m_name = m_lclist.GetItemText(iItem, 1);

		UpdateData(FALSE);
	}
	*pResult = 0;
}
