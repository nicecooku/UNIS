// ExternalControlTab_Set.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "ExternalControlTab_Set.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CExternalControlTab_Set dialog
 

CExternalControlTab_Set::CExternalControlTab_Set(CWnd* pParent /*=NULL*/)
	: CDialog(CExternalControlTab_Set::IDD, pParent)
{
	//{{AFX_DATA_INIT(CExternalControlTab_Set)
	m_strBatchTime = _T("");
	m_strRemoteHost = _T("");
	m_nRemotePort = 0;
	m_strUserName = _T("");
	m_strUserPassword = _T("");
	m_status = _T("");
	//}}AFX_DATA_INIT
}
 

void CExternalControlTab_Set::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CExternalControlTab_Set)
	DDX_Control(pDX, IDC_CHK_BATCH, m_chkBatch);
	DDX_Control(pDX, IDC_CB_CONTROLTYPE, m_cbControlType);
	DDX_Text(pDX, IDC_ED_BATCHTIME, m_strBatchTime);
	DDX_Text(pDX, IDC_ED_REMOTEHOST, m_strRemoteHost);
	DDX_Text(pDX, IDC_ED_REMOTEPORT, m_nRemotePort);
	DDX_Text(pDX, IDC_ED_USERNAME, m_strUserName);
	DDX_Text(pDX, IDC_ED_USERPASSWORD, m_strUserPassword);
	DDX_Text(pDX, IDC_ST_STATUS, m_status);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CExternalControlTab_Set, CDialog)
	//{{AFX_MSG_MAP(CExternalControlTab_Set)
	ON_BN_CLICKED(IDC_BT_APPLY, OnBtApply)
	ON_BN_CLICKED(IDC_BT_CANCEL, OnBtCancel)
	ON_WM_CTLCOLOR()
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CExternalControlTab_Set message handlers

BOOL CExternalControlTab_Set::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	m_cbControlType.InsertString(0,"None");
	m_cbControlType.InsertString(1,"Paxton");
	m_cbControlType.SetCurSel(0);
	m_strBatchTime = _T("00:00");

	GetConfig();
//	m_status="Ready";


	GetDlgItem(IDC_BT_APPLY)->SetWindowText(theApp.multiLang->GetTextItem(TDM_APPLY));
	GetDlgItem(IDC_ST_CONTROLTYPE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_EXCONTROL_CONTROLLERTYPE));
	GetDlgItem(IDC_GB_REMOTE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_EXCONTROL_REMOTE));
	GetDlgItem(IDC_ST_HOSTNAME)->SetWindowText(theApp.multiLang->GetTextItem(TDS_EXCONTROL_HOSTNAME));
	GetDlgItem(IDC_ST_PORT)->SetWindowText(theApp.multiLang->GetTextItem(TDS_EXCONTROL_PORT));
	GetDlgItem(IDC_ST_ACCOUNT)->SetWindowText(theApp.multiLang->GetTextItem(TDS_EXCONTROL_ACCOUNT));
	GetDlgItem(IDC_ST_NAME)->SetWindowText(theApp.multiLang->GetTextItem(TDS_EXCONTROL_NAME));
	GetDlgItem(IDC_ST_PASSWORD)->SetWindowText(theApp.multiLang->GetTextItem(TDS_EXCONTROL_PASSWORD));


	UpdateData(FALSE);
	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CExternalControlTab_Set::OnBtApply() 
{
	SetConfig();	
	m_status = theApp.multiLang->GetTextItem(TDS_DONE_SETTING);
	UpdateData(FALSE);
}

void CExternalControlTab_Set::OnBtCancel() 
{
	// TODO: Add your control notification handler code here
	 
}

void CExternalControlTab_Set::GetConfig() 
{
	//m_chkUse.SetCheck(sc.exControl.isUsed);
	m_cbControlType.SetCurSel(sc.exControl.controlType);
	m_strRemoteHost=sc.exControl.remoteHost;
	m_nRemotePort=sc.exControl.remotePort;
	m_strUserName=sc.exControl.userName;
	m_strUserPassword=sc.exControl.userPassword;

	m_chkBatch.SetCheck(sc.exControl.isBatch);
		
	ConvfromDHHMM(m_strBatchTime, sc.exControl.batchTime);

}

void CExternalControlTab_Set::SetConfig() 
{	
	//sc.exControl.isUsed=m_chkUse.GetCheck();
	sc.exControl.controlType=m_cbControlType.GetCurSel();
	sc.exControl.remoteHost=m_strRemoteHost;
	sc.exControl.remotePort=m_nRemotePort;
	sc.exControl.userName=m_strUserName;
	sc.exControl.userPassword=m_strUserPassword;
	sc.exControl.isBatch=m_chkBatch.GetCheck();
	//sc.exControl.batchType=
	sc.exControl.batchTime = ConvtoDHHMM(m_strBatchTime);

	char stemp[256];
	//sprintf(stemp, "%d", sc.exControl.isUsed);
	//WritePrivateProfileString("External Controller", "IsUsed", stemp, theApp.m_szINIPath);
	sprintf(stemp, "%d", sc.exControl.controlType);
	WritePrivateProfileString("External Controller", "ControllerType", stemp, theApp.m_szINIPath);
	WritePrivateProfileString("External Controller", "RemoteHost", sc.exControl.remoteHost, theApp.m_szINIPath);
	sprintf(stemp, "%d", sc.exControl.remotePort);
	WritePrivateProfileString("External Controller", "RemotePort", stemp, theApp.m_szINIPath);
	WritePrivateProfileString("External Controller", "UserName", sc.exControl.userName, theApp.m_szINIPath);
	WritePrivateProfileString("External Controller", "UserPassword", sc.exControl.userPassword, theApp.m_szINIPath);
}

BOOL CExternalControlTab_Set::PreTranslateMessage(MSG* pMsg) 
{
	if (pMsg->message == WM_KEYDOWN) 
    {
        if (pMsg->wParam == VK_RETURN) 
        {
            return TRUE;
        }
    }	
	return CDialog::PreTranslateMessage(pMsg);
}

HBRUSH CExternalControlTab_Set::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;

}
