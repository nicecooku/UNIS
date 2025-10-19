// SetDBConnection.cpp : implementation file
//

#include "stdafx.h"
#include "ConvertDB.h"
#include "SetDBConnection.h"
#include "PreDef.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

extern System_Config	sc;


/////////////////////////////////////////////////////////////////////////////
// CSetDBConnection dialog


CSetDBConnection::CSetDBConnection(CWnd* pParent /*=NULL*/)
	: CDialog(CSetDBConnection::IDD, pParent)
{
	//{{AFX_DATA_INIT(CSetDBConnection)
	m_destOdbcName = _T("");
	m_destUserID = _T("");
	m_destUserPwd = _T("");
	m_odbcName = _T("");
	m_userID = _T("");
	m_userPwd = _T("");
	//}}AFX_DATA_INIT
}


void CSetDBConnection::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CSetDBConnection)
	DDX_Text(pDX, IDC_ED_DEST_NAME, m_destOdbcName);
	DDX_Text(pDX, IDC_ED_DEST_USERID, m_destUserID);
	DDX_Text(pDX, IDC_ED_DEST_USERPWD, m_destUserPwd);
	DDX_Text(pDX, IDC_ED_NAME, m_odbcName);
	DDX_Text(pDX, IDC_ED_USERID, m_userID);
	DDX_Text(pDX, IDC_ED_USERPWD, m_userPwd);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CSetDBConnection, CDialog)
	//{{AFX_MSG_MAP(CSetDBConnection)
	ON_BN_CLICKED(IDC_BT_APPLY, OnBtApply)
	ON_BN_CLICKED(IDC_BT_CANCEL, OnBtCancel)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CSetDBConnection message handlers

BOOL CSetDBConnection::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	m_odbcName="UNIS";
	m_userID="unisuser";
	m_userPwd="unisamho";

	m_destOdbcName="UNIS_DES";
	m_destUserID="unisuser";
	m_destUserPwd="unisamho";

	UpdateData(FALSE);
	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CSetDBConnection::OnBtApply() 
{
	UpdateData(TRUE);
// 	sprintf(sc.strODBCName,"%s",m_odbcName);
// 	sprintf(sc.strUserId,"%s",m_userID);
// 	sprintf(sc.strUserPassword,"%s",m_userPwd);
// 
// 	sprintf(sc.strDestODBCName,"%s",m_destOdbcName);
// 	sprintf(sc.strDestUserId,"%s",m_destUserID);
// 	sprintf(sc.strDestUserPassword,"%s",m_destUserPwd);
	
}

void CSetDBConnection::OnBtCancel() 
{
	OnBtCancel();	
}
