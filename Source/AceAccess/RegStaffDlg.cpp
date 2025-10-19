// RegStaffDlg.cpp : implementation file
//

#include "stdafx.h"
#include APP_HEADER_FILE
#include "RegStaffDlg.h"
#include "MainFrm.h"
#include "RegCompanyInfoDlg.h"
#include "../Common/UCMultiLang/UCMultiLang.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CRegStaffDlg dialog

void CRegStaffDlg::RefreshControls()
{
	// Title 변경
//	SetWindowText(theApp.multiLang->GetTextItem(TDS_REG_TITLE));

	// Text 변경
	GetDlgItem(IDC_ST_CODE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_CODE));
	GetDlgItem(IDC_ST_NAME)->SetWindowText(theApp.multiLang->GetTextItem(TDS_NAME));
	GetDlgItem(IDC_BT_REGIST)->SetWindowText(theApp.multiLang->GetTextItem(TDM_ADD));
	GetDlgItem(IDC_BT_MODIFY)->SetWindowText(theApp.multiLang->GetTextItem(TDM_MODIFY));
	GetDlgItem(IDC_BT_DELETE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_DELETE));
	GetDlgItem(IDC_BT_CLOSE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_CLOSE));

	// 버턴 변경
	m_btnRegist.Attach(IDC_BT_REGIST, this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btnModify.Attach(IDC_BT_MODIFY, this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btnDelete.Attach(IDC_BT_DELETE, this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btnClose.Attach(IDC_BT_CLOSE, this, BUTTONCOLOR, BLACK, DKGRAY);

	// Frame 변경
	GetDlgItem(IDC_FR_INPUTINFO)->SetWindowText(theApp.multiLang->GetTextItem(TDS_INPUTINFO));

	/*
	m_frInputInfo.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE)
		.SetBackgroundColor(BACKCOLOR).SetBorderColor(FRAMEBORDER);
	*/
}

CRegStaffDlg::CRegStaffDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CRegStaffDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CRegStaffDlg)
	m_code = _T("");
	m_name = _T("");
	//}}AFX_DATA_INIT
}


void CRegStaffDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CRegStaffDlg)
//	DDX_Control(pDX, IDC_FR_INPUTINFO, m_frInputInfo);
	DDX_Control(pDX, IDC_LC_LIST, m_lclist);
	DDX_Text(pDX, IDC_ED_CODE, m_code);
	DDX_Text(pDX, IDC_ED_NAME, m_name);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CRegStaffDlg, CDialog)
	//{{AFX_MSG_MAP(CRegStaffDlg)
	ON_BN_CLICKED(IDC_BT_CLOSE, OnBtClose)
	ON_BN_CLICKED(IDC_BT_DELETE, OnBtDelete)
	ON_BN_CLICKED(IDC_BT_REGIST, OnBtRegist)
	ON_NOTIFY(LVN_ITEMCHANGED, IDC_LC_LIST, OnItemchangedLcList)
	ON_BN_CLICKED(IDC_BT_MODIFY, OnBtModify)
	ON_WM_CTLCOLOR()
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CRegStaffDlg message handlers

BOOL CRegStaffDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	pDlg = (CRegCompanyInfoDlg*)GetParent()->GetParent();
	((CRegCompanyInfoDlg*)pDlg)->pTabDlg[1] = this;

	((CEdit*)GetDlgItem(IDC_ED_CODE))->SetLimitText(SIZE_STAFF_CODE);
	((CEdit*)GetDlgItem(IDC_ED_NAME))->SetLimitText(SIZE_NAME);
	
	RefreshControls();
	m_lclist.SetExtendedStyle(LVS_EX_FULLROWSELECT | LVS_EX_GRIDLINES);
	m_lclist.InsertColumn(0, theApp.multiLang->GetTextItem(TDS_CODE), LVCFMT_CENTER, 60);
	m_lclist.InsertColumn(1, theApp.multiLang->GetTextItem(TDS_NAME), LVCFMT_LEFT, 160);

	RefreshData();

	UpdateData(FALSE);
	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CRegStaffDlg::RefreshData()
{
	SetCodeNameToList(GetDlgItem(IDC_LC_LIST), sc.listStaff);
	m_lclist.DeleteItem(0); 	// 기본코드 삭제
}

void CRegStaffDlg::OnBtRegist() 
{
	UpdateData(TRUE);

	if (!CheckCodeAndName(GetDlgItem(IDC_ED_CODE), SIZE_STAFF_CODE, GetDlgItem(IDC_ED_NAME), SIZE_NAME)) return;

	LVFINDINFO	lvfi;
	lvfi.flags = LVFI_STRING;
	lvfi.psz = m_code.GetBuffer(0);
	int iItem = m_lclist.FindItem(&lvfi);
	if(iItem >= 0) // Exist
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_EXIST_CODE));
		return;
	}
	
	BYTE retVal = theApp.udb.dbRecordWrite("cStaff", 2,
			"c_code", COL_VCHAR, m_code.GetBuffer(0), m_code.GetLength(),
			"c_name", COL_VCHAR, m_name.GetBuffer(0), m_name.GetLength());
	
	if(retVal == RSP_OK)
	{
		m_lclist.InsertItem(m_lclist.GetItemCount(), m_code);
		m_lclist.SetItemText(m_lclist.GetItemCount()-1, 1, m_name);

		InsertCodeNameList(sc.listStaff, m_code, m_name);
		DBSaveAuditServerLog(sc.logon.uid, JOB_CLASS_STAFF, JOB_PROC_INSERT, m_code);
		((CMainFrame*)AfxGetMainWnd())->UpdateRegistCode(JOB_CLASS_STAFF, JOB_PROC_INSERT, m_code);
		BroadcastClientModify(JOB_CLASS_STAFF, JOB_PROC_INSERT, m_code, 0, 0);
	}
	else
	{
		theApp.udb.ErrorMessage("[W:cStaff] Fail to Regist Staff");
		return;
	}
	m_lclist.SortTextItems(0, TRUE);
}

void CRegStaffDlg::OnBtModify() 
{
	UpdateData(TRUE);

	if (!CheckCodeAndName(GetDlgItem(IDC_ED_CODE), SIZE_STAFF_CODE, GetDlgItem(IDC_ED_NAME), SIZE_NAME)) return;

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
	
	char	q[1024];
	long	nameLen = m_name.GetLength();
	sprintf(q, "where c_code = '%s'", m_code);
	BYTE retVal = theApp.udb.dbRecordUpdate("cStaff", 1, q,
					"c_name", COL_VCHAR, m_name.GetBuffer(0), nameLen);
	if(retVal == RSP_OK)
	{
		m_lclist.SetItemText(iItem, 1, m_name);
		stCodeName *pCN = FindCodeNameWithCode(sc.listStaff, m_code);
		strcpy(pCN->name, m_name);
		DBSaveAuditServerLog(sc.logon.uid, JOB_CLASS_STAFF, JOB_PROC_MODIFY, m_code);
		((CMainFrame*)AfxGetMainWnd())->UpdateRegistCode(JOB_CLASS_STAFF, JOB_PROC_MODIFY, m_code);
		BroadcastClientModify(JOB_CLASS_STAFF, JOB_PROC_MODIFY, m_code, 0, 0);
	}
	else
	{
		theApp.udb.ErrorMessage("[U:cStaff] Fail to Modify Staff");
	}
	UpdateData(FALSE);

}

void CRegStaffDlg::OnBtDelete() 
{
	UpdateData(TRUE);

	if(m_code == NONE_DEFINED)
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
	
	char	defcode[5];
	long	codeLen = sprintf(defcode, NONE_DEFINED);
	BYTE	retVal;
	CString str;
	str.Format("where C_Post = '%s'", m_code);
	// 사원정보의 직위코드 미지정으로 변경
	retVal = theApp.udb.dbRecordUpdate("tEmploye", 1, str,
					"C_Staff", COL_VCHAR, defcode, codeLen);
	if(retVal != RSP_OK)
	{
		theApp.udb.ErrorMessage("[U:tEmploye] Fail to Delete Staff");
		return;
	}

	// 실제 직위 삭제
	str.Format("where c_code = '%s'", m_code);
	retVal = theApp.udb.dbRecordDelete("cStaff", str);
	if(retVal == RSP_OK)
	{
		m_lclist.DeleteItem(iItem);
		DBSaveAuditServerLog(sc.logon.uid, JOB_CLASS_STAFF, JOB_PROC_DELETE, m_code);
		((CMainFrame*)AfxGetMainWnd())->UpdateRegistCode(JOB_CLASS_STAFF, JOB_PROC_DELETE, m_code);
		BroadcastClientModify(JOB_CLASS_STAFF, JOB_PROC_DELETE, m_code, 0, 0);
	}
	else
	{
		theApp.udb.ErrorMessage("[D:cStaff] Fail to Delete Staff");
	}
	UpdateData(FALSE);
}

void CRegStaffDlg::OnBtClose() 
{
	CDialog::OnCancel();
}

void CRegStaffDlg::OnItemchangedLcList(NMHDR* pNMHDR, LRESULT* pResult) 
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

HBRUSH CRegStaffDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

BOOL CRegStaffDlg::PreTranslateMessage(MSG* pMsg) 
{
	if(pMsg->message == WM_KEYDOWN && pMsg->wParam == 0x1B) return FALSE; // ESC key시 전체 닫음
	
	return CDialog::PreTranslateMessage(pMsg);
}
