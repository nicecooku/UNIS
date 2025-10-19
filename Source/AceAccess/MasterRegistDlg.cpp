// MasterRegistDlg.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "MasterRegistDlg.h"
#include "../Common/UCMultiLang/UCMultiLang.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

extern System_Config	sc;
/////////////////////////////////////////////////////////////////////////////
// CMasterRegistDlg dialog


CMasterRegistDlg::CMasterRegistDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CMasterRegistDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CMasterRegistDlg)
	m_pwd0 = _T("");
	m_pwd1 = _T("");
	//}}AFX_DATA_INIT
}


void CMasterRegistDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CMasterRegistDlg)
	DDX_Text(pDX, IDC_ED_PWD0, m_pwd0);
	DDV_MaxChars(pDX, m_pwd0, 30);
	DDX_Text(pDX, IDC_ED_PWD1, m_pwd1);
	DDV_MaxChars(pDX, m_pwd1, 30);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CMasterRegistDlg, CDialog)
	//{{AFX_MSG_MAP(CMasterRegistDlg)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CMasterRegistDlg message handlers

void CMasterRegistDlg::RefreshControls()	//by_sohn_20080714
{
	SetWindowText(theApp.multiLang->GetTextItem(TDS_TITLE_REGMASTERPW));
	GetDlgItem(IDC_ST_NEWPW1)->SetWindowText(theApp.multiLang->GetTextItem(TDS_INPUTPWD));
	GetDlgItem(IDC_ST_NEWPW2)->SetWindowText(theApp.multiLang->GetTextItem(TDS_CONFIRMPWD));
	GetDlgItem(IDOK)->SetWindowText(theApp.multiLang->GetTextItem(TDM_OK));
	GetDlgItem(IDCANCEL)->SetWindowText(theApp.multiLang->GetTextItem(TDM_CANCEL));
}

BOOL CMasterRegistDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();

	RefreshControls();
	
	UpdateData(FALSE);
	return TRUE;  // return TRUE unless you set the focus to a control
}

void CMasterRegistDlg::OnOK() 
{
	UpdateData(TRUE);

	if(m_pwd0.IsEmpty())
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_PASSWORD));
		return;
	}
	if(m_pwd0 != m_pwd1)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_PWDCONFIRM));
		return;
	}

	// tConfig에 마스타 비밀번호 저장
#ifdef _CRYPTO
	char cipher[129+1] = {0,};
	long cipherLen = 0;

	cipherLen = toSHA256(m_pwd0.GetBuffer(0), cipher, sizeof(cipher));
	BYTE retVal = theApp.udb.dbRecordUpdate("tConfig", 1, "",
					"P_MasterPwd", COL_VCHAR, cipher, cipherLen);
#else
	BYTE retVal = theApp.udb.dbRecordUpdate("tConfig", 1, "",
					"C_MasterPwd", COL_VCHAR, m_pwd0, m_pwd0.GetLength());
#endif
	if(retVal == RSP_OK)
	{
#ifdef _CRYPTO
		strcpy(sc.masterpwd, cipher);
#else
		strcpy(sc.masterpwd, m_pwd0);
#endif
		sc.logon.uid = 0; // 마스타로 로그온 한상태로 인정
		EndDialog(TRUE);
	}
	else
	{
		theApp.udb.ErrorMessage("[U:tConfig] Fail to regist Master Password");
		EndDialog(FALSE);
	}
}

void CMasterRegistDlg::OnCancel() 
{
	EndDialog(FALSE);
}
