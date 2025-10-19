// RegAntipassbackDlg.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "RegAntipassbackDlg.h"
#include "MainFrm.h"
#include "ViewPeopleCount.h"
#include "../Common/UCMultiLang/UCMultiLang.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CRegAntipassbackDlg dialog



CRegAntipassbackDlg::CRegAntipassbackDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CRegAntipassbackDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CRegAntipassbackDlg)
	m_code = _T("");
	m_name = _T("");
	m_bZoneOut = FALSE;
	//}}AFX_DATA_INIT
}


void CRegAntipassbackDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CRegAntipassbackDlg)
	DDX_Control(pDX, IDC_CH_ZONE_OUT, m_chkZoneOut);
	DDX_Control(pDX, IDC_LC_LIST, m_lclist);
	DDX_Text(pDX, IDC_ED_CODE, m_code);
	DDX_Text(pDX, IDC_ED_NAME, m_name);
	DDX_Check(pDX, IDC_CH_ZONE_OUT, m_bZoneOut);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CRegAntipassbackDlg, CDialog)
	//{{AFX_MSG_MAP(CRegAntipassbackDlg)
		// NOTE: the ClassWizard will add message map macros here
	ON_BN_CLICKED(IDC_BT_CLOSE, OnBtClose)
	ON_BN_CLICKED(IDC_BT_DELETE, OnBtDelete)
	ON_BN_CLICKED(IDC_BT_REGIST, OnBtRegist)
	ON_NOTIFY(LVN_ITEMCHANGED, IDC_LC_LIST, OnItemchangedLcList)
	ON_BN_CLICKED(IDC_BT_MODIFY, OnBtModify)
	ON_WM_CTLCOLOR()
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CRegAntipassbackDlg message handlers

void CRegAntipassbackDlg::RefreshControls()
{
	// Title 변경
	SetWindowText(theApp.multiLang->GetTextItem(TDS_ANTIPASSBACK));


	// Text 변경
	GetDlgItem(IDC_ST_CODE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_CODE));
	GetDlgItem(IDC_ST_NAME)->SetWindowText(theApp.multiLang->GetTextItem(TDS_NAME));
	GetDlgItem(IDC_CH_ZONE_OUT)->SetWindowText(theApp.multiLang->GetTextItem(TDS_ZONE_OUT));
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

BOOL CRegAntipassbackDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	RefreshControls();
	m_lclist.SetExtendedStyle(LVS_EX_FULLROWSELECT | LVS_EX_GRIDLINES);
	m_lclist.InsertColumn(0, theApp.multiLang->GetTextItem(TDS_CODE), LVCFMT_CENTER, 60);
	m_lclist.InsertColumn(1, theApp.multiLang->GetTextItem(TDS_NAME), LVCFMT_LEFT, 110);
	m_lclist.InsertColumn(2, theApp.multiLang->GetTextItem(TDS_ZONE_OUT), LVCFMT_CENTER, 70);

	((CEdit*)GetDlgItem(IDC_ED_CODE))->SetLimitText(SIZE_CODE4);
	((CEdit*)GetDlgItem(IDC_ED_NAME))->SetLimitText(SIZE_NAME);

	RefreshData();

	UpdateData(FALSE);
	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CRegAntipassbackDlg::RefreshData()
{
	//SetCodeNameToList(GetDlgItem(IDC_LC_LIST), sc.listStaff);
	DWORD	dwLen, dwError;
	char	d_Code[SIZE_CODE4+1]={0,};
	char	d_Name[SIZE_NAME+1]={0,};
	int		d_ZoneOut = 0;
	int		nCount = 0;

	m_lclist.DeleteAllItems();

	dwError = theApp.udb.dbFetchRead("cPassback", 3, "",
		"C_Code", COL_CHAR, d_Code, sizeof d_Code, &dwLen,
		"C_Name", COL_VCHAR, d_Name, sizeof d_Name, &dwLen,
		"L_ZoneOut", COL_LONG, &d_ZoneOut, sizeof(LONG), &dwLen);

	if(RSP_OK == dwError)
	{
		while(theApp.udb.dbFetchGet() == RSP_OK)
		{
//			if(strcmp(d_Code, NONE_DEFINED) != 0)
//			{
//				m_lclist.InsertItem(nCount, ""); // Check Mark
				m_lclist.InsertItem(nCount, d_Code);
				m_lclist.SetItemText(nCount, 1, d_Name);
				if(d_ZoneOut) m_lclist.SetItemText(nCount, 2, "v");
				nCount ++;
//			}
		}
	}
	theApp.udb.dbFetchEnd();
}

void CRegAntipassbackDlg::OnBtRegist() 
{
	UpdateData(TRUE);

	if (!CheckCodeAndName(GetDlgItem(IDC_ED_CODE), SIZE_CODE4, GetDlgItem(IDC_ED_NAME), SIZE_NAME)) return;

	LVFINDINFO	lvfi;
	lvfi.flags = LVFI_STRING;
	lvfi.psz = m_code.GetBuffer(0);
	int iItem = m_lclist.FindItem(&lvfi);
	if(iItem >= 0) // Exist
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_EXIST_CODE));
		return;
	}
	
	BYTE retVal = theApp.udb.dbRecordWrite("cPassback", 3,
			"c_code", COL_VCHAR, m_code.GetBuffer(0), m_code.GetLength(),
			"c_name", COL_VCHAR, m_name.GetBuffer(0), m_name.GetLength(),
			"L_ZoneOut", COL_LONG, &m_bZoneOut, sizeof(LONG));
	
	if(retVal == RSP_OK)
	{
		m_lclist.InsertItem(0, m_code);
		m_lclist.SetItemText(0, 1, m_name);
		if(m_bZoneOut) m_lclist.SetItemText(0, 2, "v");
		
//		InsertCodeNameList(sc.listStaff, m_code, m_name);
		InsertCodeNameList(sc.listPassback, m_code, m_name);
		DBSaveAuditServerLog(sc.logon.uid, JOB_CLASS_ANTIPASSBACK, JOB_PROC_INSERT, m_code);
		BroadcastClientModify(JOB_CLASS_ANTIPASSBACK, JOB_PROC_INSERT, m_code, 0, 0);
//		((CViewPeopleCount*)theApp.pChildView[VIEW_PEOPLE_COUNT])->ResetColumn_Terminal();
	}
	else
	{
		theApp.udb.ErrorMessage("[W:cPassback] Fail to Regist Antipassback");
		return;
	}

	m_lclist.SortTextItems(0, TRUE);
}

void CRegAntipassbackDlg::OnBtModify() 
{
	UpdateData(TRUE);

	if (!CheckCodeAndName(GetDlgItem(IDC_ED_CODE), SIZE_CODE4, GetDlgItem(IDC_ED_NAME), SIZE_NAME)) return;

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
	BYTE retVal = theApp.udb.dbRecordUpdate("cPassback", 2, q,
					"c_name", COL_VCHAR, m_name.GetBuffer(0), nameLen,
					"L_ZoneOut", COL_LONG, &m_bZoneOut, sizeof(LONG));
	if(retVal == RSP_OK)
	{
		m_lclist.SetItemText(iItem, 1, m_name);
		if(m_bZoneOut) m_lclist.SetItemText(iItem, 2, "v");
		else m_lclist.SetItemText(iItem, 2, " ");
		//stCodeName *pCN = FindCodeNameWithCode(sc.listPassback, m_code);
		//if(pCN) strcpy(pCN->name, m_name);
		DBSaveAuditServerLog(sc.logon.uid, JOB_CLASS_ANTIPASSBACK, JOB_PROC_MODIFY, m_code);
		//((CMainFrame*)AfxGetMainWnd())->UpdateRegistCode(JOB_CLASS_ANTIPASSBACK, JOB_PROC_MODIFY, m_code);
		BroadcastClientModify(JOB_CLASS_ANTIPASSBACK, JOB_PROC_MODIFY, m_code, 0, 0);
//		((CViewPeopleCount*)theApp.pChildView[VIEW_PEOPLE_COUNT])->ResetColumn_Terminal();
	}
	else
	{
		theApp.udb.ErrorMessage("[U:cPassback] Fail to Modify Antipassback");
	}
	
	UpdateData(FALSE);

}

void CRegAntipassbackDlg::OnBtDelete() 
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
	
	char	defcode[5];
	long	codeLen = sprintf(defcode, NONE_DEFINED);
	BYTE	retVal;
	CString str;

	/*
	str.Format("where C_Post = '%s'", m_code);
	// 사원정보의 직위코드 미지정으로 변경
	retVal = theApp.udb.dbRecordUpdate("tEmploye", 1, str,
					"C_Staff", COL_CHAR, defcode, codeLen);
	if(retVal != RSP_OK)
	{
		theApp.udb.ErrorMessage("[U:tEmploye] Fail to Delete Staff");
		return;
	}
	*/
	
	// 실제 직위 삭제
	str.Format("where c_code = '%s'", m_code);
	retVal = theApp.udb.dbRecordDelete("cPassback", str);
	if(retVal == RSP_OK)
	{
		m_lclist.DeleteItem(iItem);
		DBSaveAuditServerLog(sc.logon.uid, JOB_CLASS_ANTIPASSBACK, JOB_PROC_DELETE, m_code);
		//((CMainFrame*)AfxGetMainWnd())->UpdateRegistCode(JOB_CLASS_STAFF, JOB_PROC_DELETE, m_code);
		BroadcastClientModify(JOB_CLASS_ANTIPASSBACK, JOB_PROC_DELETE, m_code, 0, 0);

#ifdef _PEOPEL_COUNT
		((CViewPeopleCount*)theApp.pChildView[VIEW_PEOPLE_COUNT])->ResetColumn_Terminal();
#endif
	}
	else
	{
		theApp.udb.ErrorMessage("[D:cPassback] Fail to Delete Antipassback");
	}
	UpdateData(FALSE);
}

void CRegAntipassbackDlg::OnBtClose() 
{
	CDialog::OnCancel();
}

void CRegAntipassbackDlg::OnItemchangedLcList(NMHDR* pNMHDR, LRESULT* pResult) 
{
	NM_LISTVIEW* pNMListView = (NM_LISTVIEW*)pNMHDR;
	if(pNMListView->uNewState == 3)
	{
		int	iItem = pNMListView->iItem;
		m_code = m_lclist.GetItemText(iItem, 0);
		m_name = m_lclist.GetItemText(iItem, 1);
		CString str; str = m_lclist.GetItemText(iItem, 2);
		if(str == "v") m_bZoneOut = TRUE;
		else m_bZoneOut = FALSE;

		UpdateData(FALSE);
	}
	*pResult = 0;
}

HBRUSH CRegAntipassbackDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 

	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}
