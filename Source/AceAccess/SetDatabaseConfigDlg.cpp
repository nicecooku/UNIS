
// SetDatabaseConfigDlg.cpp : implementation file
//

#include "stdafx.h"
#include APP_HEADER_FILE
#include "SetDatabaseConfigDlg.h"
#include "ViewEmploye.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

bool GetDatabaseInfo()
{
	bool bResult = true;
	char	szTemp[256];
	// Get Main Databse Info
	GetPrivateProfileString("Main Database Info", "ODBCName", "UNIS", theApp.dbMainInfo.OdbcName, sizeof(theApp.dbMainInfo.OdbcName), theApp.m_szINIPath);
	GetPrivateProfileString("Main Database Info", "IsEncrypt", "N", szTemp, sizeof(szTemp), theApp.m_szINIPath);
	if(szTemp[0] == 'y' || szTemp[0] == 'Y') theApp.dbMainInfo.IsEncrypt = TRUE;
	else theApp.dbMainInfo.IsEncrypt = FALSE;
	if(theApp.dbMainInfo.IsEncrypt == FALSE) 
	{
		// 평문은 그대로 저장함
		GetPrivateProfileString("Main Database Info", "LogonID", "unisuser", theApp.dbMainInfo.LogonID, sizeof(theApp.dbMainInfo.LogonID), theApp.m_szINIPath);
		GetPrivateProfileString("Main Database Info", "LogonPW", "unisamho", theApp.dbMainInfo.LogonPW, sizeof(theApp.dbMainInfo.LogonPW), theApp.m_szINIPath);
	}
	else
	{
		// 암호문은 평문으로 전환하여 저장함
		GetPrivateProfileString("Main Database Info", "LogonID", "", szTemp, sizeof(szTemp), theApp.m_szINIPath);
		DecrytoString(theApp.dbMainInfo.LogonID, szTemp);
		GetPrivateProfileString("Main Database Info", "LogonPW", "", szTemp, sizeof(szTemp), theApp.m_szINIPath);
		DecrytoString(theApp.dbMainInfo.LogonPW, szTemp);
	}

	theApp.dbExportInfo.ExportNum = GetPrivateProfileInt("Export Database Info", "ExportNum", 0, theApp.m_szINIPath);

	for(int i=0; i < theApp.dbExportInfo.ExportNum; i++)
	{
		CString strAppName;
		
		strAppName.Format("Export Database %d", i+1);
	
		GetPrivateProfileString(strAppName, "ODBCName", "", theApp.dbExportInfo.info[i].OdbcName, sizeof(theApp.dbExportInfo.info[i].OdbcName), theApp.m_szINIPath);
		GetPrivateProfileString(strAppName, "IsEncrypt", "N", szTemp, sizeof(szTemp), theApp.m_szINIPath);
		if(szTemp[0] == 'y' || szTemp[0] == 'Y') theApp.dbExportInfo.info[i].IsEncrypt = true;
		else theApp.dbExportInfo.info[i].IsEncrypt = false;
		if(theApp.dbExportInfo.info[i].IsEncrypt == false) 
		{
			// 평문은 그대로 저장함
			GetPrivateProfileString(strAppName, "LogonID", "", theApp.dbExportInfo.info[i].LogonID, sizeof(theApp.dbExportInfo.info[i].LogonID), theApp.m_szINIPath);
			GetPrivateProfileString(strAppName, "LogonPW", "", theApp.dbExportInfo.info[i].LogonPW, sizeof(theApp.dbExportInfo.info[i].LogonPW), theApp.m_szINIPath);
		}
		else
		{
			// 암호문은 평문으로 전환하여 저장함
			GetPrivateProfileString(strAppName, "LogonID", "", szTemp, sizeof(szTemp), theApp.m_szINIPath);
			DecrytoString(theApp.dbExportInfo.info[i].LogonID, szTemp);
			GetPrivateProfileString(strAppName, "LogonPW", "", szTemp, sizeof(szTemp), theApp.m_szINIPath);
			DecrytoString(theApp.dbExportInfo.info[i].LogonPW, szTemp);
		}
	}
	return bResult;
}

bool SetDatabaseInfo()
{
	bool bResult = true;
	char	szTemp[256];
	// Get Main Databse Info
	WritePrivateProfileString("Main Database Info", "ODBCName", theApp.dbMainInfo.OdbcName, theApp.m_szINIPath);
	if(theApp.dbMainInfo.IsEncrypt != 0) strcpy(szTemp, "Y");
	else strcpy(szTemp, "N");
	WritePrivateProfileString("Main Database Info", "IsEncrypt", szTemp, theApp.m_szINIPath);

	if(theApp.dbMainInfo.IsEncrypt != 0) 
	{
		// 암호문으로 전환하여 저장함
		EncrytoString(szTemp, theApp.dbMainInfo.LogonID);
		WritePrivateProfileString("Main Database Info", "LogonID", szTemp, theApp.m_szINIPath);
		EncrytoString(szTemp, theApp.dbMainInfo.LogonPW);
		WritePrivateProfileString("Main Database Info", "LogonPW", szTemp, theApp.m_szINIPath);
	}
	else
	{
		// 평문은 그대로 저장함
		WritePrivateProfileString("Main Database Info", "LogonID", theApp.dbMainInfo.LogonID, theApp.m_szINIPath);
		WritePrivateProfileString("Main Database Info", "LogonPW", theApp.dbMainInfo.LogonPW, theApp.m_szINIPath);
	}

	for(int i = 0; i < theApp.dbExportInfo.ExportNum; i++)
	{
		CString strAppName;
		
		strAppName.Format("Export Database %d", i+1);
		
		WritePrivateProfileString(strAppName, "ODBCName", theApp.dbExportInfo.info[i].OdbcName, theApp.m_szINIPath);
		if(theApp.dbExportInfo.info[i].IsEncrypt != 0) strcpy(szTemp, "Y");
		else strcpy(szTemp, "N");
		WritePrivateProfileString(strAppName, "IsEncrypt", szTemp, theApp.m_szINIPath);

		if(theApp.dbExportInfo.info[i].IsEncrypt != 0) 
		{
			// 암호문으로 전환하여 저장함
			EncrytoString(szTemp, theApp.dbExportInfo.info[i].LogonID);
			WritePrivateProfileString(strAppName, "LogonID", szTemp, theApp.m_szINIPath);
			EncrytoString(szTemp, theApp.dbExportInfo.info[i].LogonPW);
			WritePrivateProfileString(strAppName, "LogonPW", szTemp, theApp.m_szINIPath);
		}
		else
		{
			// 평문은 그대로 저장함
			WritePrivateProfileString(strAppName, "LogonID", theApp.dbExportInfo.info[i].LogonID, theApp.m_szINIPath);
			WritePrivateProfileString(strAppName, "LogonPW", theApp.dbExportInfo.info[i].LogonPW, theApp.m_szINIPath);
		}
	}
	return bResult;
}

/////////////////////////////////////////////////////////////////////////////
// CSetDatabaseConfigDlg dialog

CSetDatabaseConfigDlg::CSetDatabaseConfigDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CSetDatabaseConfigDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CSetDatabaseConfigDlg)
	m_isEncrypt = FALSE;
	m_logonID = _T("");
	m_logonPW = _T("");
	m_odbcName = _T("");
	m_nDatabase = -1;
	//}}AFX_DATA_INIT
}


void CSetDatabaseConfigDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CSetDatabaseConfigDlg)
	DDX_Control(pDX, IDC_BT_CLOSE, m_btClose);
	DDX_Control(pDX, IDC_BT_SET, m_btSet);
	DDX_Check(pDX, IDC_CH_IS_ENCRYPT, m_isEncrypt);
	DDX_Text(pDX, IDC_ED_LOGON_ID, m_logonID);
	DDV_MaxChars(pDX, m_logonID, 128);
	DDX_Text(pDX, IDC_ED_LOGON_PW, m_logonPW);
	DDV_MaxChars(pDX, m_logonPW, 128);
	DDX_Text(pDX, IDC_ED_ODBC_NAME, m_odbcName);
	DDV_MaxChars(pDX, m_odbcName, 128);
	DDX_CBIndex(pDX, IDC_CB_DATABASE, m_nDatabase);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CSetDatabaseConfigDlg, CDialog)
	//{{AFX_MSG_MAP(CSetDatabaseConfigDlg)
	ON_WM_CTLCOLOR()
	ON_BN_CLICKED(IDC_BT_SET, OnBtSet)
	ON_BN_CLICKED(IDC_BT_CLOSE, OnBtClose)
	ON_CBN_SELCHANGE(IDC_CB_DATABASE, OnSelchangeCbDatabase)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CSetDatabaseConfigDlg message handlers

BOOL CSetDatabaseConfigDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	RefreshControls();

	// 설정값 local 변수로 복사해 둠 (원본 손상없게)
	memcpy(&dbMainInfo, &theApp.dbMainInfo, sizeof(DATABASE_INFO));
	int i;
	for(i=0; i< MAX_EXPORT_DATABASE; i++)
	{
		memcpy(&dbExportInfo.info[i], &theApp.dbExportInfo.info[i], sizeof(DATABASE_INFO));
	}

	CString str;
	((CComboBox*)GetDlgItem(IDC_CB_DATABASE))->AddString("Main Database");
	for(i=0; i < theApp.dbExportInfo.ExportNum; i++)
	{
		str.Format("Export Database %d", i+1);
		((CComboBox*)GetDlgItem(IDC_CB_DATABASE))->AddString(str);
	}
	// 초기는 기본 데이타베이스 정보 표시
	m_nDatabase = 0;
	ShowDatabaseInfo(m_nDatabase);

	UpdateData(FALSE);
	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CSetDatabaseConfigDlg::RefreshControls()
{
	// Title 변경
	SetWindowText(theApp.multiLang->GetTextItem(TDS_SET_DATABASE_CONFIG));

	// Text 변경
	GetDlgItem(IDC_CH_IS_ENCRYPT)->SetWindowText(theApp.multiLang->GetTextItem(TDC_ENCRYPT_LOGON));
	GetDlgItem(IDC_ST_ODBC_NAME)->SetWindowText(theApp.multiLang->GetTextItem(TDC_ODBC_NAME));
	GetDlgItem(IDC_ST_LOGON_ID)->SetWindowText(theApp.multiLang->GetTextItem(TDC_LOGON_ID));
	GetDlgItem(IDC_ST_LOGON_PW)->SetWindowText(theApp.multiLang->GetTextItem(TDC_LOGON_PWD));
	GetDlgItem(IDC_CH_IS_ENCRYPT)->SetWindowText(theApp.multiLang->GetTextItem(TDC_ENCRYPT_LOGON));
	
	GetDlgItem(IDC_BT_SET)->SetWindowText(theApp.multiLang->GetTextItem(TDC_SET));
	GetDlgItem(IDC_BT_CLOSE)->SetWindowText(theApp.multiLang->GetTextItem(TDC_CLOSE));

	// 버턴 번경
	m_btSet.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btClose.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
}

void CSetDatabaseConfigDlg::OnBtClose() 
{
	EndDialog(0);
}

HBRUSH CSetDatabaseConfigDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

void CSetDatabaseConfigDlg::OnSelchangeCbDatabase() 
{
	// 선택 이전 자료값 저장
	int oldDatabase = m_nDatabase;
	UpdateData(TRUE);
	SaveDatabaseInfo(oldDatabase);

	// 새로 바뀐 내용 Display
	ShowDatabaseInfo(m_nDatabase);
	UpdateData(FALSE);
}

bool CSetDatabaseConfigDlg::SaveDatabaseInfo(int nDatabase)
{
	if(nDatabase < 0 || nDatabase > MAX_EXPORT_DATABASE) return false;

	if(nDatabase == 0) // Main DB
	{
		strcpy(dbMainInfo.OdbcName, m_odbcName);
		strcpy(dbMainInfo.LogonID, m_logonID);
		strcpy(dbMainInfo.LogonPW, m_logonPW);
		dbMainInfo.IsEncrypt = m_isEncrypt;
	}
	else // Export DB
	{
		int idx = nDatabase - 1;
		strcpy(dbExportInfo.info[idx].OdbcName, m_odbcName);
		strcpy(dbExportInfo.info[idx].LogonID, m_logonID);
		strcpy(dbExportInfo.info[idx].LogonPW, m_logonPW);
		dbExportInfo.info[idx].IsEncrypt = m_isEncrypt;
	}
	return true;
} 

bool CSetDatabaseConfigDlg::ShowDatabaseInfo(int nDatabase)
{
	if(nDatabase < 0 || nDatabase > MAX_EXPORT_DATABASE) return false;

	if(nDatabase == 0) // Main DB
	{
		m_odbcName = dbMainInfo.OdbcName;
		m_logonID = dbMainInfo.LogonID;
		m_logonPW = dbMainInfo.LogonPW;
		m_isEncrypt = dbMainInfo.IsEncrypt;
	}
	else // Export DB
	{
		int idx = nDatabase - 1;
		m_odbcName = dbExportInfo.info[idx].OdbcName;
		m_logonID = dbExportInfo.info[idx].LogonID;
		m_logonPW = dbExportInfo.info[idx].LogonPW;
		m_isEncrypt = dbExportInfo.info[idx].IsEncrypt;
	}
	return true;
} 

void CSetDatabaseConfigDlg::OnBtSet() 
{
	// 현재값 최종으로 저장
	UpdateData(TRUE);
	SaveDatabaseInfo(m_nDatabase);

	// 변경 정보 저장
	memcpy(&theApp.dbMainInfo, &dbMainInfo, sizeof(DATABASE_INFO));
	for(int i=0; i< MAX_EXPORT_DATABASE; i++)
	{
		memcpy(&theApp.dbExportInfo.info[i], &dbExportInfo.info[i], sizeof(DATABASE_INFO));
	}

	// ini 파일에 변경 정보 Write
	SetDatabaseInfo();

	AfxMessageBox(theApp.multiLang->GetTextItem(TDS_RESTART_SYSTEM));

	return;
}

