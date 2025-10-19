// ChangeRemotePasswd.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "ChangeRemotePasswd.h"

#include "../Common/Cryptography/SHA256/SHA256.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

extern stPasswordConfig pc;
/////////////////////////////////////////////////////////////////////////////
// CChangeRemotePasswd dialog


CChangeRemotePasswd::CChangeRemotePasswd(CWnd* pParent /*=NULL*/)
	: CDialog(CChangeRemotePasswd::IDD, pParent)
{
	//{{AFX_DATA_INIT(CChangeRemotePasswd)
	m_sPwd0 = _T("");
	m_sPwd1 = _T("");
	//}}AFX_DATA_INIT
}


void CChangeRemotePasswd::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CChangeRemotePasswd)
	DDX_Control(pDX, IDOK, m_btnOk);
	DDX_Control(pDX, IDCANCEL, m_btnCancel);
	DDX_Text(pDX, IDC_ED_PWD0, m_sPwd0);
	DDX_Text(pDX, IDC_ED_PWD1, m_sPwd1);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CChangeRemotePasswd, CDialog)
	//{{AFX_MSG_MAP(CChangeRemotePasswd)
	ON_WM_CTLCOLOR()
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CChangeRemotePasswd message handlers

BOOL CChangeRemotePasswd::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	// TODO: Add extra initialization here
	RefreshControls();
	
	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CChangeRemotePasswd::RefreshControls()	
{
	SetWindowText(theApp.multiLang->GetTextItem(TDS_CHANGE_REMOTE_PWD));

	GetDlgItem(IDC_ST_PWD0)->SetWindowText(theApp.multiLang->GetTextItem(TDS_INPUTPWD));
	GetDlgItem(IDC_ST_PWD1)->SetWindowText(theApp.multiLang->GetTextItem(TDS_CONFIRMPWD));
	GetDlgItem(IDOK)->SetWindowText(theApp.multiLang->GetTextItem(TDM_OK));
	GetDlgItem(IDCANCEL)->SetWindowText(theApp.multiLang->GetTextItem(TDM_CANCEL));
	
	// 버턴 수정
	m_btnOk.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btnCancel.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
}

HBRUSH CChangeRemotePasswd::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

void CChangeRemotePasswd::OnOK() 
{
	// TODO: Add extra validation here
	COleDateTime dtCurrent = COleDateTime::GetCurrentTime();
	char szPwdUpdateDate[15]; long l_szPwdUpdateDate = 0;
	char szAction[2]={0,}; long l_szAction=0;
	long len=4;
	char szWhere[2000] = {0,};
	long d_uid, d_adminid;
	char d_OldRemotePw[65] = {0,};
	char d_NewRemotePw[65] = {0,};
	char d_action[2] = {0,};
	char d_mustchgpwd[2]={0,};	
	BYTE retVal = RSP_ERROR;

	l_szPwdUpdateDate = sprintf(szPwdUpdateDate, "%04d%02d%02d%02d%02d%02d", dtCurrent.GetYear(), dtCurrent.GetMonth(), dtCurrent.GetDay(),
		dtCurrent.GetHour(), dtCurrent.GetMinute(), dtCurrent.GetSecond());

	UpdateData(TRUE);
	if (!CheckRemotePassword()) return;

	d_uid = sc.logon.uid;
	d_adminid = sc.logon.uid;
	sprintf(d_NewRemotePw, m_sPwd0);
	strcpy(d_action, "U");
	strcpy(d_mustchgpwd, "N");

	sprintf(szWhere, "where L_Id = %d", d_uid);
	retVal = theApp.udb.dbRecordRead("tUser", 1, szWhere,
#ifdef _CRYPTO
		"P_RemotePW",	COL_VCHAR,	d_OldRemotePw, sizeof d_OldRemotePw, &len);
#else
		"C_RemotePW",	COL_VCHAR,	d_OldRemotePw, sizeof d_OldRemotePw, &len);
#endif

	len = 4;
#ifdef _CRYPTO
	if(strlen(d_NewRemotePw) != 64) // 입력한 비밀번호 ==> 암호화
	{
		toSHA256(d_NewRemotePw, d_NewRemotePw, sizeof(d_NewRemotePw));
//		BYTE	cryptopwd[32]={0,};
//		sha256_execute((BYTE*)d_NewRemotePw, strlen(d_NewRemotePw), cryptopwd);
//		memset(d_NewRemotePw, 0x00, sizeof(d_NewRemotePw));
//		HexToStr((BYTE*)d_NewRemotePw, cryptopwd, 32);
	}
#endif

	if(sc.encryptedUserinfo) // SEED암호화 적용
	{
		CString strTemp;
		strTemp.Format("%s",d_NewRemotePw);
		//char szTemp[64]; memset(szTemp,0,sizeof szTemp);		
		EncrytoString(d_NewRemotePw, strTemp);
		//sprintf(d_NewRemotePw, szTemp);
	}

	retVal = theApp.udb.dbRecordUpdate("tUser", 3, szWhere,
#ifdef _CRYPTO
				"P_RemotePW", COL_VCHAR, d_NewRemotePw, strlen(d_NewRemotePw),
#else
				"C_RemotePW", COL_VCHAR, d_NewRemotePw, strlen(d_NewRemotePw),
#endif
				"C_UdatePassword", COL_CHAR, szPwdUpdateDate, strlen(szPwdUpdateDate),
				"C_MustChgPwd", COL_CHAR, d_mustchgpwd, strlen(d_mustchgpwd));

	retVal = theApp.udb.dbRecordWrite("tPasswdHistory", 6, 
		"L_UID",			COL_LONG,	&d_uid, len,
		"C_OldRemotePW",	COL_VCHAR,	d_OldRemotePw, strlen(d_OldRemotePw),
		"C_NewRemotePW",	COL_VCHAR,	d_NewRemotePw, strlen(d_NewRemotePw),
		"C_Action",			COL_CHAR,	d_action,		strlen(d_action),
		"L_AdminID",		COL_LONG,	&d_adminid,		len,
		"C_UDateTime",		COL_CHAR,	szPwdUpdateDate, strlen(szPwdUpdateDate));
	
	CDialog::OnOK();
}

void CChangeRemotePasswd::OnCancel() 
{
	// TODO: Add extra cleanup here
	
	CDialog::OnCancel();
}

bool CChangeRemotePasswd::CheckRemotePassword()
{
	char szQuery[10000] = {0,};
	char szMessage[1000] = {0,};
	long nId, len=0;
	BYTE retVal = RSP_ERROR;

	if(m_sPwd0.GetLength() == 0)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_PASSWORD));
		return false;
	}
	if(m_sPwd0 != m_sPwd1)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_PWDCONFIRM));
		return false;
	}

	if(m_sPwd0.GetLength() != 64)
	{
		if (pc.nLengthMin > m_sPwd0.GetLength() || m_sPwd0.GetLength() > pc.nLengthMax)
		{
			sprintf(szMessage, theApp.multiLang->GetTextItem(TDS_INPUT_LENGTH), pc.nLengthMin, pc.nLengthMax);
			AfxMessageBox(szMessage);
			return false;
		}
	}
	if (!stricmp(pc.szNotAllowOldPW, "Y"))
	{
		if(sc.encryptedUserinfo)
		{
			char szTemp[65]; memset(szTemp,0,sizeof szTemp);		
			EncrytoString(szTemp, m_sPwd0);
			m_sPwd0.Format("%s",szTemp);
		}

		// 과거 비밀번호 체크
		sprintf(szQuery, "where L_UID = %d and C_NewRemotePW = '%s' and C_Action <> 'I' ", 
			sc.logon.uid, m_sPwd0.GetBuffer(0));
		retVal = theApp.udb.dbRecordRead("tPasswdHistory", 1, szQuery,
			"L_UID", COL_LONG, &nId, sizeof(nId), &len);
		if (retVal != RSP_NODATA) 
		{
			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_PREV_PWD));
			return false;
		}
	}

	if (!stricmp(pc.szNotAllowDupChar, "Y"))
	{
		CString sOneChar = m_sPwd0.Mid(0,1);

		for (int i = 1; i < m_sPwd0.GetLength(); i++)
		{
			if (!sOneChar.Compare(m_sPwd0.Mid(i,1)))
			{
				AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_DUP_CHAR));
				return false;
			}
			sOneChar = m_sPwd0.Mid(i,1);

		}
	}

	if (!stricmp(pc.szNotAllowSameID, "Y"))
	{
		char szPrtFormat[100] = {0,};
		char szUID[31] = {0,};

		sprintf(szPrtFormat, "%%0%dd", sc.uidCipher);
		sprintf(szUID, szPrtFormat, sc.logon.uid);

		if (!strcmp(szUID, m_sPwd0))
		{
			// ID와 동일한 비밀번호 사용 불가
			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_SAME_ID));
			return false;
		}


	}

	if (!stricmp(pc.szCreateOpt, "Y"))
	{
		if (!stricmp(pc.szOptUpper, "Y"))
		{
			if (m_sPwd0.FindOneOf("ABCDEFGHIJKLMNOPQRSTUVWXYZ") < 0)
			{
				AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_UPPERCASE));
				return false;
			}
		}
		if (!stricmp(pc.szOptLower, "Y"))
		{
			if (m_sPwd0.FindOneOf("abcdefghijklmnopqrstuvwxyz") < 0 )
			{
				AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_LOWERCASE));
				return false;
			}
		}
		if (!stricmp(pc.szOptNumber, "Y"))
		{
			if (m_sPwd0.FindOneOf("0123456789") < 0 )
			{
				AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_NUMERIC));
				return false;
			}
		}
		if (!stricmp(pc.szOptSymbol, "Y"))
		{
			if (m_sPwd0.FindOneOf("~!@#$%^&*()_?") < 0 )
			{
				AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_SYMBOL));
				return false;
			}
		}
	}


	return true;
}
