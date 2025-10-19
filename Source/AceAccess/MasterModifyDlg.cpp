// MasterModifyDlg.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "MasterModifyDlg.h"
#include "../Common/UCMultiLang/UCMultiLang.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

extern System_Config	sc;

/////////////////////////////////////////////////////////////////////////////
// CMasterModifyDlg dialog


CMasterModifyDlg::CMasterModifyDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CMasterModifyDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CMasterModifyDlg)
	m_pwd = _T("");
	m_pwd0 = _T("");
	m_pwd1 = _T("");
	//}}AFX_DATA_INIT
}


void CMasterModifyDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CMasterModifyDlg)
//	DDX_Control(pDX, IDCANCEL, m_btnCancel);
//	DDX_Control(pDX, IDOK, m_btnOK);
	DDX_Text(pDX, IDC_ED_PWD, m_pwd);
	DDV_MaxChars(pDX, m_pwd, 30);
	DDX_Text(pDX, IDC_ED_PWD0, m_pwd0);
	DDV_MaxChars(pDX, m_pwd0, 30);
	DDX_Text(pDX, IDC_ED_PWD1, m_pwd1);
	DDV_MaxChars(pDX, m_pwd1, 30);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CMasterModifyDlg, CDialog)
	//{{AFX_MSG_MAP(CMasterModifyDlg)
	ON_WM_CTLCOLOR()
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CMasterModifyDlg message handlers

void CMasterModifyDlg::RefreshControls()	//by_sohn_20080714
{
	SetWindowText(theApp.multiLang->GetTextItem(TDS_TITLE_CHANGEMASTERPW));
	GetDlgItem(IDC_ST_OLDPW)->SetWindowText(theApp.multiLang->GetTextItem(TDS_OLDPWD));
	GetDlgItem(IDC_ST_NEWPW1)->SetWindowText(theApp.multiLang->GetTextItem(TDS_NEWPWD));
	GetDlgItem(IDC_ST_NEWPW2)->SetWindowText(theApp.multiLang->GetTextItem(TDS_CONFIRMPWD));
	GetDlgItem(IDOK)->SetWindowText(theApp.multiLang->GetTextItem(TDM_OK));
	GetDlgItem(IDCANCEL)->SetWindowText(theApp.multiLang->GetTextItem(TDM_CANCEL));
}

void CMasterModifyDlg::OnOK() 
{
	UpdateData(TRUE);
	char currentPwd[129+1] = {0,};
	
#if _CRYPTO
	toSHA256(m_pwd.GetBuffer(0), currentPwd, sizeof(currentPwd));
#else
	strcpy(currentPwd, m_pwd.GetBuffer(0));
#endif

	if(strcmp(currentPwd, sc.masterpwd))
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_PWDMATCH));
		return;
	}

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

	// 마스타 비밀번호 변경
#ifdef _CRYPTO
	char cipher[129+1];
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
		sprintf(sc.masterpwd, cipher);
#else
		sprintf(sc.masterpwd, m_pwd0);
#endif
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_DONE_MODIFY));
		EndDialog(TRUE);
	}
	else
	{
		theApp.udb.ErrorMessage("[U:tConfig] Fail to modify Master Password.!!!");
		EndDialog(FALSE);
	}
}

void CMasterModifyDlg::OnCancel() 
{
	CDialog::OnCancel();
}

BOOL CMasterModifyDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	// TODO: Add extra initialization here
	RefreshControls();

	SetColorButton();		// insert by kkk
	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}


void CMasterModifyDlg::SetColorButton()
{
	VERIFY(m_btnOk.Attach(IDOK, this, BUTTONCOLOR, BLACK, DKGRAY));
	VERIFY(m_btnCancel.Attach(IDCANCEL, this, BUTTONCOLOR, BLACK, DKGRAY));
}

HBRUSH CMasterModifyDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;

}
