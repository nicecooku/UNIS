// CCTVDetectDlg.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"

#include "CCTVDetectDlg.h"

#ifdef _NVR

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CCCTVDetectDlg dialog


CCCTVDetectDlg::CCCTVDetectDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CCCTVDetectDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CCCTVDetectDlg)
		// NOTE: the ClassWizard will add member initialization here

	//}}AFX_DATA_INIT

	m_pParent = (CCCTVConfigDlg*)pParent;
}


void CCCTVDetectDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CCCTVDetectDlg)
		// NOTE: the ClassWizard will add DDX and DDV calls here
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CCCTVDetectDlg, CDialog)
	//{{AFX_MSG_MAP(CCCTVDetectDlg)
	ON_BN_CLICKED(IDC_BTN_OK, OnBtnOk)
	ON_BN_CLICKED(IDC_BTN_CANCEL, OnBtnCancel)
	ON_WM_CTLCOLOR()
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()


/////////////////////////////////////////////////////////////////////////////
// CCCTVDetectDlg message handlers

void CCCTVDetectDlg::OnBtnOk() 
{
	// TODO: Add your control notification handler code here
	
	CString strName, strIP, strPort, strID, strPW;

	if( ((CButton *)GetDlgItem(IDC_RD_AUTO))->GetCheck() )
	{
		// Automatic Search
		m_pParent->m_DetectMode = 0;
	}
	else
	{
		// Manual Search
		m_pParent->m_DetectMode = 1;
		
		GetDlgItem(IDC_ED_TITLE)->GetWindowText(strName);
		GetDlgItem(IDC_IPADDR)->GetWindowText(strIP);
		GetDlgItem(IDC_ED_PORT)->GetWindowText(strPort);
		GetDlgItem(IDC_ED_ID)->GetWindowText(strID);
		GetDlgItem(IDC_ED_PW)->GetWindowText(strPW);

		if(strName.IsEmpty())
		{
			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_NAME));
			GetDlgItem(IDC_ED_TITLE)->SetFocus();
			return ;
		}

		if(strIP.IsEmpty())
		{
			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_IPADDR));
			GetDlgItem(IDC_IPADDR)->SetFocus();
			return ;
		}

		if(strPort.IsEmpty())
		{
			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_PORT));
			GetDlgItem(IDC_ED_PORT)->SetFocus();
			return ;
		}

		if(strID.IsEmpty())
		{
			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_IDINVALID));
			GetDlgItem(IDC_ED_ID)->SetFocus();
			return ;
		}
		
		if(strPW.IsEmpty())
		{
			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_PASSWORD));
			GetDlgItem(IDC_ED_PW)->SetFocus();
			return ;
		}

		if(m_pParent)
		{
			m_pParent->SetInputData(strName.GetBuffer(0), strIP.GetBuffer(0), atoi(strPort), strID.GetBuffer(0), strPW.GetBuffer(0));
		}
	}

	CDialog::OnOK();
}

void CCCTVDetectDlg::OnBtnCancel() 
{
	// TODO: Add your control notification handler code here
	
}

BOOL CCCTVDetectDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	// TODO: Add extra initialization here

	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}



HBRUSH CCCTVDetectDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

void CCCTVDetectDlg::RefreshControls()
{
	GetDlgItem(IDC_RD_AUTO)->SetWindowText(theApp.multiLang->GetTextItem(TDS_AUTOMATIC));
	GetDlgItem(IDC_RD_MANUAL)->SetWindowText(theApp.multiLang->GetTextItem(TDS_MANUAL));
	GetDlgItem(IDC_ST_TITLE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_NAME));
	GetDlgItem(IDC_ST_IPADDR)->SetWindowText(theApp.multiLang->GetTextItem(TDS_IPADDRESS));
	GetDlgItem(IDC_ST_PORT)->SetWindowText(theApp.multiLang->GetTextItem(TDS_TCPPORT));
	GetDlgItem(IDC_ST_ID)->SetWindowText(theApp.multiLang->GetTextItem(TDS_ID));
	GetDlgItem(IDC_ST_PW)->SetWindowText(theApp.multiLang->GetTextItem(TDS_PASSWORD));
	GetDlgItem(IDC_BTN_OK)->SetWindowText(theApp.multiLang->GetTextItem(TDM_OK));
	GetDlgItem(IDC_BTN_CANCEL)->SetWindowText(theApp.multiLang->GetTextItem(TDS_CANCEL));
}

#endif //NVR