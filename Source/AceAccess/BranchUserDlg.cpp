
// BranchUserDlg.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "BranchUserDlg.h"
#include "ViewEmploye.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CBranchUserDlg dialog


CBranchUserDlg::CBranchUserDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CBranchUserDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CBranchUserDlg)
	m_branch = _T("");
	//}}AFX_DATA_INIT
}


void CBranchUserDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CBranchUserDlg)
	DDX_Control(pDX, IDC_LC_LIST, m_lcList);
	DDX_Control(pDX, IDC_BT_SEARCH, m_btSearch);
	DDX_CBString(pDX, IDC_CB_BRANCH, m_branch);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CBranchUserDlg, CDialog)
	//{{AFX_MSG_MAP(CBranchUserDlg)
	ON_WM_CTLCOLOR()
	ON_BN_CLICKED(IDC_BT_SEARCH, OnBtSearch)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CBranchUserDlg message handlers

BOOL CBranchUserDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	m_lcList.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT);
	m_lcList.InsertColumn(0, "Branch Info", LVCFMT_LEFT, 200);
	m_lcList.InsertColumn(1, "User Info", LVCFMT_LEFT, 190);
	m_lcList.InsertColumn(2, "Authority", LVCFMT_CENTER, 110);

	m_lcList.SetRowHeight(16);

	RefreshControls();
	RefreshData();
	
	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CBranchUserDlg::RefreshControls()
{
	// Title 변경
	SetWindowText("Search Branch User");

	// Text 변경
	GetDlgItem(IDC_BT_SEARCH)->SetWindowText(theApp.multiLang->GetTextItem(TDS_SEARCH));

	// 버턴 번경
	m_btSearch.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
}

bool CBranchUserDlg::RefreshData(LPCSTR code)
{
	// Branch 정보 표시
	char d_code[SIZE_VAR_CODE30+1];
	char d_name[SIZE_NAME+1];
	long nItem = 0;
	DWORD	dwLen;

	CString str, strQ;
	strQ.Format("order by C_Code");
	BYTE retVal = theApp.udb.dbFetchRead("cOffice", 2, strQ,
		"C_Code", COL_VCHAR, d_code, sizeof d_code, &dwLen,
		"C_Name", COL_VCHAR, d_name, sizeof d_name, &dwLen);
	while(retVal == RSP_OK)
	{
		retVal = theApp.udb.dbFetchGet();
		if(retVal == RSP_OK)
		{
			str.Format("%s : %s", d_code, d_name);
			((CComboBox*)GetDlgItem(IDC_CB_BRANCH))->AddString(str);
		}
	}
	if(retVal == RSP_ERROR)
	{
		theApp.udb.ErrorMessage("[FR:tOffice] Fail to get Branch Info.!!!");
	}
	theApp.udb.dbFetchEnd();

	((CComboBox*)GetDlgItem(IDC_CB_BRANCH))->SetCurSel(0);

	UpdateData(FALSE);
	return true;
}

HBRUSH CBranchUserDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}


void CBranchUserDlg::OnBtSearch() 
{
	UpdateData(TRUE);
	m_lcList.DeleteAllItems();

	CString strBranch;
	strBranch = m_branch.Left(GetCodeSize(m_branch));
	
	CString strQ;
	if(strBranch == NONE_DEFINED)
	{
		strQ.Format("where iUserBranch.L_UID = tUser.L_ID and iUserBranch.C_BranchCode = cOffice.C_Code and tUser.L_ID = tEmploye.L_UID and tEmploye.C_Authority = cAuthority.C_Code ");
	}
	else
	{
		strQ.Format("where iUserBranch.C_BranchCode = '%s' and iUserBranch.L_UID = tUser.L_ID and iUserBranch.C_BranchCode = cOffice.C_Code and tUser.L_ID = tEmploye.L_UID and tEmploye.C_Authority = cAuthority.C_Code", strBranch);
	}
	strQ += " order by iUserBranch.C_BranchCode, iUserBranch.L_UID";

	CString str;
	long userId;
	char userName[SIZE_NAME+1];
	char branchCode[SIZE_VAR_CODE30+1];
	char branchName[SIZE_NAME+1];
	char authCode[SIZE_VAR_CODE30+1];
	char authName[SIZE_NAME+1];
	long dwLen;

	long nItem = 0;
	BYTE retVal = theApp.udb.dbFetchRead("iUserBranch, tUser, cOffice, tEmploye, cAuthority", 6, strQ,
		"iUserBranch.L_UID", COL_LONG, &userId, sizeof(LONG), &dwLen,
		"tUser.C_Name", COL_VCHAR, userName, sizeof(userName), &dwLen,
		"iUserBranch.C_BranchCode", COL_VCHAR, branchCode, sizeof(branchCode), &dwLen,
		"cOffice.C_Name", COL_VCHAR, branchName, sizeof(branchName), &dwLen,
		"cAuthority.C_Code", COL_VCHAR, authCode, sizeof(authCode), &dwLen,
		"cAuthority.C_Name", COL_VCHAR, authName, sizeof(authName), &dwLen);
	while(retVal == RSP_OK)
	{
		userId = 0;
		memset(userName, 0x00, sizeof(userName));
		memset(branchCode, 0x00, sizeof(branchCode));
		memset(branchName, 0x00, sizeof(branchName));
		memset(authCode, 0x00, sizeof(branchCode));
		memset(authName, 0x00, sizeof(branchName));

		retVal = theApp.udb.dbFetchGet();
		if(retVal == RSP_OK)
		{
			str.Format("%s : %s", branchCode, branchName);
			m_lcList.InsertItem(nItem, str);
			str.Format("%s : %s", Val2Str(userId, sc.uidCipher), userName);
			m_lcList.SetItemText(nItem, 1, str);
			str.Format("%s : %s", authCode, authName);
			m_lcList.SetItemText(nItem, 2, str);
			nItem++;
		}
	}
	if(retVal == RSP_ERROR)
	{
		theApp.udb.ErrorMessage("Fail to get Branch User Info.!!!");
	}
	theApp.udb.dbFetchEnd();



	
}

