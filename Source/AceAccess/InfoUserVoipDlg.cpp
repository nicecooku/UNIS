// InfoUserVoipDlg.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "InfoUserVoipDlg.h"

#include "InfoEmployeDlg.h"

#include <AfxInet.h>
#include "w3c.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CInfoUserVoipDlg dialog


CInfoUserVoipDlg::CInfoUserVoipDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CInfoUserVoipDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CInfoUserVoipDlg)
		// NOTE: the ClassWizard will add member initialization here
	//}}AFX_DATA_INIT
}


void CInfoUserVoipDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CInfoUserVoipDlg)
		// NOTE: the ClassWizard will add DDX and DDV calls here
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CInfoUserVoipDlg, CDialog)
	//{{AFX_MSG_MAP(CInfoUserVoipDlg)
	ON_BN_CLICKED(IDC_BTN_OK, OnBtnOk)
	ON_BN_CLICKED(IDC_BTN_CANCEL, OnBtnCancel)
	ON_WM_CTLCOLOR()
	ON_BN_CLICKED(IDC_CHK_USE, OnChkUse)
	ON_NOTIFY(UDN_DELTAPOS, IDC_SPIN_RINGCOUNT1, OnDeltaposSpinRingcount1)
	ON_NOTIFY(UDN_DELTAPOS, IDC_SPIN_RINGCOUNT2, OnDeltaposSpinRingcount2)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CInfoUserVoipDlg message handlers

BOOL CInfoUserVoipDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	// TODO: Add extra initialization here
	
	RefreshControls();

	((CComboBox *)GetDlgItem(IDC_CB_SIPADDR1))->AddString("sip.unioncomm.co.kr:9060");
	((CComboBox *)GetDlgItem(IDC_CB_SIPADDR2))->AddString("sip.unioncomm.co.kr:9060");	//hwang
	GetDlgItem(IDC_ED_RINGCOUNT1)->SetWindowText("0");
	GetDlgItem(IDC_ED_RINGCOUNT2)->SetWindowText("0");

	((CSpinButtonCtrl *)GetDlgItem(IDC_SPIN_RINGCOUNT1))->SetRange(0, 255);
	((CSpinButtonCtrl *)GetDlgItem(IDC_SPIN_RINGCOUNT2))->SetRange(0, 255);

	GetVoipData(); 

	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CInfoUserVoipDlg::OnBtnOk() 
{
	// TODO: Add your control notification handler code here

	SaveVoipData();

	CDialog::OnOK();
}

void CInfoUserVoipDlg::OnBtnCancel() 
{
	// TODO: Add your control notification handler code here
	CDialog::OnCancel();
}

void CInfoUserVoipDlg::GetVoipData()
{
	CString str;
	CInfoEmployeDlg *pParent = (CInfoEmployeDlg *)this->GetParent();
	if(pParent)
	{
		if(pParent->d_voipused)
			((CButton *)GetDlgItem(IDC_CHK_USE))->SetCheck(1);
		if(pParent->d_dooropen)
			((CButton *)GetDlgItem(IDC_CK_DOOROPEN))->SetCheck(1);
		if(pParent->d_autoanswer)
			((CButton *)GetDlgItem(IDC_CK_AUTOANSWER))->SetCheck(1);
		GetDlgItem(IDC_ED_LOGINID1)->SetWindowText(pParent->d_loginid1);
		GetDlgItem(IDC_ED_LOGINID2)->SetWindowText(pParent->d_loginid2);
		GetDlgItem(IDC_CB_SIPADDR1)->SetWindowText(pParent->d_sipaddr1);
		GetDlgItem(IDC_CB_SIPADDR2)->SetWindowText(pParent->d_sipaddr2);
		
		str.Format("%d", pParent->d_ringcount1);
		GetDlgItem(IDC_ED_RINGCOUNT1)->SetWindowText(str);
		str.Format("%d", pParent->d_ringcount2);
		GetDlgItem(IDC_ED_RINGCOUNT2)->SetWindowText(str);

		OnChkUse();
	}
}

void CInfoUserVoipDlg::SaveVoipData()
{
	CString str;
	CInfoEmployeDlg *pParent = (CInfoEmployeDlg *)this->GetParent();
	if(pParent)
	{
		if( ((CButton *)GetDlgItem(IDC_CHK_USE))->GetCheck() )
			pParent->d_voipused = 1;
		else
			pParent->d_voipused = 0;

		if( ((CButton *)GetDlgItem(IDC_CK_DOOROPEN))->GetCheck() )
			pParent->d_dooropen = 1;
		else
			pParent->d_dooropen = 0;

		if( ((CButton *)GetDlgItem(IDC_CK_AUTOANSWER))->GetCheck() )		
			pParent->d_autoanswer = 1;
		else
			pParent->d_autoanswer = 0;

		GetDlgItem(IDC_ED_LOGINID1)->GetWindowText(str);
		strcpy(pParent->d_loginid1, str);

		GetDlgItem(IDC_ED_LOGINID2)->GetWindowText(str);
		strcpy(pParent->d_loginid2, str);

		GetDlgItem(IDC_CB_SIPADDR1)->GetWindowText(str);
		strcpy(pParent->d_sipaddr1, str);

		GetDlgItem(IDC_CB_SIPADDR2)->GetWindowText(str);
		strcpy(pParent->d_sipaddr2, str);

		pParent->d_enablemeta1 = 1;
		pParent->d_enablemeta2 = 1;

		GetDlgItem(IDC_ED_RINGCOUNT1)->GetWindowText(str);
		pParent->d_ringcount1 = atoi(str);

		GetDlgItem(IDC_ED_RINGCOUNT2)->GetWindowText(str);
		pParent->d_ringcount2 = atoi(str);
	}
}


void CInfoUserVoipDlg::RefreshControls()
{
	SetWindowText(theApp.multiLang->GetTextItem(TDS_VOIP_CONFIG));
	GetDlgItem(IDC_CHK_USE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_VOIP_USE));
	GetDlgItem(IDC_BTN_OK)->SetWindowText(theApp.multiLang->GetTextItem(TDM_APPLY));
	GetDlgItem(IDC_BTN_CANCEL)->SetWindowText(theApp.multiLang->GetTextItem(TDM_CLOSE));
//	GetDlgItem(IDC_FR_VOIPINFO)->SetWindowText(theApp.multiLang->GetTextItem(TDS_VOIP_INFORMATION));
	GetDlgItem(IDC_FR_PERMISSION)->SetWindowText(theApp.multiLang->GetTextItem(TDS_VOIP_PERMISSION));
	GetDlgItem(IDC_CK_DOOROPEN)->SetWindowText(theApp.multiLang->GetTextItem(TDS_VOIP_DOOROPEN));
	GetDlgItem(IDC_CK_AUTOANSWER)->SetWindowText(theApp.multiLang->GetTextItem(TDS_VOIP_AUTOANSWER));
	GetDlgItem(IDC_FR_SIPADDR1)->SetWindowText(theApp.multiLang->GetTextItem(TDS_VOIP_SIPADDR1));
	GetDlgItem(IDC_FR_SIPADDR2)->SetWindowText(theApp.multiLang->GetTextItem(TDS_VOIP_SIPADDR2));
	GetDlgItem(IDC_ST_RINGCOUNT1)->SetWindowText(theApp.multiLang->GetTextItem(TDS_VOIP_RINGCOUNT));
	GetDlgItem(IDC_ST_RINGCOUNT2)->SetWindowText(theApp.multiLang->GetTextItem(TDS_VOIP_RINGCOUNT));

#if 1	//AC7000 향 voip 기능
	GetDlgItem(IDC_CB_SIPADDR1)->ShowWindow(SW_HIDE);
	GetDlgItem(IDC_ST_RINGCOUNT1)->ShowWindow(SW_HIDE);
	GetDlgItem(IDC_ED_RINGCOUNT1)->ShowWindow(SW_HIDE);
	GetDlgItem(IDC_SPIN_RINGCOUNT1)->ShowWindow(SW_HIDE);
	GetDlgItem(IDC_FR_SIPADDR2)->ShowWindow(SW_HIDE);
	GetDlgItem(IDC_ED_LOGINID2)->ShowWindow(SW_HIDE);
	GetDlgItem(IDC_CB_SIPADDR2)->ShowWindow(SW_HIDE);
	GetDlgItem(IDC_ST_RINGCOUNT2)->ShowWindow(SW_HIDE);
	GetDlgItem(IDC_ED_RINGCOUNT2)->ShowWindow(SW_HIDE);
	GetDlgItem(IDC_SPIN_RINGCOUNT2)->ShowWindow(SW_HIDE);

	GetDlgItem(IDC_FR_SIPADDR1)->SetWindowText(theApp.multiLang->GetTextItem(TDS_PHONE));
#endif
	

}

void CInfoUserVoipDlg::CheckID(int nType, CString sID) 
{
	// TODO: Add your control notification handler code here

	CString	strTemp;
	DWORD	dwServiceType;
	CString	strAddress, strServerName, strObject;
	INTERNET_PORT	nPort;
	
	if(nType == 0)
		GetDlgItem(IDC_CB_SIPADDR1)->GetWindowText(strAddress);
	else
		GetDlgItem(IDC_CB_SIPADDR2)->GetWindowText(strAddress);

	if(!AfxParseURL("http://" + strAddress, dwServiceType, strServerName, strObject, nPort) || dwServiceType != INTERNET_SERVICE_HTTP)
	{
		GetDlgItem(IDC_ST_MESSAGE)->SetWindowText("Fail to Parse URL.!!!");
		return;
	}
	
	HINTERNET hOpen = NULL, hConnect = NULL, hRequest = NULL;
	hOpen = InternetOpen(NULL, INTERNET_OPEN_TYPE_PRECONFIG, NULL, NULL, 0);
	if(hOpen == NULL)
	{
		GetDlgItem(IDC_ST_MESSAGE)->SetWindowText("Fail to Open Internet.!!!");
		return ;
	}

	hConnect = InternetConnect( hOpen, strServerName, INTERNET_DEFAULT_HTTP_PORT, NULL, NULL, INTERNET_SERVICE_HTTP, 0, 0);
	if(hConnect == NULL)
	{
		InternetCloseHandle(hOpen);
		GetDlgItem(IDC_ST_MESSAGE)->SetWindowText("Fail to Connect Internet.!!!");
		return ;
	}
	
	strObject += "duplicate.asp";
	strTemp.Format("?id=%s&pw=1111", sID);
	strObject += strTemp;

	DWORD dwFlags = INTERNET_FLAG_RELOAD | INTERNET_FLAG_NO_CACHE_WRITE | INTERNET_FLAG_NO_COOKIES;

	DWORD Size;
	char buf[10000];
	char buf2[10000] = {0,};
	DWORD dwRead;
	hRequest = HttpOpenRequest(hConnect, "GET", strObject, NULL, NULL, NULL, 0, 0);
	HttpSendRequest(hRequest, NULL, 0, NULL, 0);
	do
	{
		InternetQueryDataAvailable(hRequest, &Size, 0, 0);
		InternetReadFile(hRequest, buf, Size, &dwRead);
		buf[dwRead] = 0;
		strcat(buf2,buf);
	}while(dwRead != 0);

	InternetCloseHandle(hRequest);
	InternetCloseHandle(hConnect);
	InternetCloseHandle(hOpen);	

	if(strcmp(buf2, "1111") == 0)
	{
		GetDlgItem(IDC_ST_MESSAGE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_MSG_AVAILABLE));
	}
	else
	{
		GetDlgItem(IDC_ST_MESSAGE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_MSG_NOT_AVAILABLE));
	}
}

BOOL CInfoUserVoipDlg::PreTranslateMessage(MSG* pMsg) 
{
	// TODO: Add your specialized code here and/or call the base class
	
	CString str, sID;
	if(pMsg->message == WM_KEYDOWN)
	{
		if(pMsg->wParam == VK_ESCAPE)
		{
			return TRUE;
		}
/*	hwang: 응답이 느려서 임시 주석처리
		if(GetDlgItem(IDC_ED_LOGINID1) == GetFocus())
		{
			GetDlgItem(IDC_ED_LOGINID1)->GetWindowText(str);
			sID.Format("%s%c", str, pMsg->wParam);
			CheckID(0, sID);			
		}
		else if(GetDlgItem(IDC_ED_LOGINID2)== GetFocus())
		{
			GetDlgItem(IDC_ED_LOGINID2)->GetWindowText(str);
			sID.Format("%s%c", str, pMsg->wParam);
			CheckID(1, sID);			
		}
*/
	}

	return CDialog::PreTranslateMessage(pMsg);
}

HBRUSH CInfoUserVoipDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

void CInfoUserVoipDlg::OnChkUse() 
{
	// TODO: Add your control notification handler code here
	
	if( ((CButton *)GetDlgItem(IDC_CHK_USE))->GetCheck() )
	{
		GetDlgItem(IDC_CB_SIPADDR1)->EnableWindow(TRUE);
		GetDlgItem(IDC_CB_SIPADDR2)->EnableWindow(TRUE);
		GetDlgItem(IDC_ED_RINGCOUNT1)->EnableWindow(TRUE);
		GetDlgItem(IDC_ED_RINGCOUNT2)->EnableWindow(TRUE);		
		GetDlgItem(IDC_SPIN_RINGCOUNT1)->EnableWindow(TRUE);
		GetDlgItem(IDC_SPIN_RINGCOUNT2)->EnableWindow(TRUE);
		GetDlgItem(IDC_CK_DOOROPEN)->EnableWindow(TRUE);
		GetDlgItem(IDC_CK_AUTOANSWER)->EnableWindow(TRUE);
		GetDlgItem(IDC_ED_LOGINID1)->EnableWindow(TRUE);
		GetDlgItem(IDC_ED_LOGINID2)->EnableWindow(TRUE);
		GetDlgItem(IDC_ED_RINGCOUNT1)->EnableWindow(TRUE);
		GetDlgItem(IDC_ED_RINGCOUNT2)->EnableWindow(TRUE);
	}
	else
	{
		GetDlgItem(IDC_CB_SIPADDR1)->EnableWindow(FALSE);
		GetDlgItem(IDC_CB_SIPADDR2)->EnableWindow(FALSE);
		GetDlgItem(IDC_ED_RINGCOUNT1)->EnableWindow(FALSE);
		GetDlgItem(IDC_ED_RINGCOUNT2)->EnableWindow(FALSE);		
		GetDlgItem(IDC_SPIN_RINGCOUNT1)->EnableWindow(FALSE);
		GetDlgItem(IDC_SPIN_RINGCOUNT2)->EnableWindow(FALSE);
		GetDlgItem(IDC_CK_DOOROPEN)->EnableWindow(FALSE);
		GetDlgItem(IDC_CK_AUTOANSWER)->EnableWindow(FALSE);
		GetDlgItem(IDC_ED_LOGINID1)->EnableWindow(FALSE);
		GetDlgItem(IDC_ED_LOGINID2)->EnableWindow(FALSE);
		GetDlgItem(IDC_ED_RINGCOUNT1)->EnableWindow(FALSE);
		GetDlgItem(IDC_ED_RINGCOUNT2)->EnableWindow(FALSE);
	}
}

void CInfoUserVoipDlg::OnDeltaposSpinRingcount1(NMHDR* pNMHDR, LRESULT* pResult) 
{
	NM_UPDOWN* pNMUpDown = (NM_UPDOWN*)pNMHDR;
	// TODO: Add your control notification handler code here
	
	CString sVal, str;
	GetDlgItem(IDC_ED_RINGCOUNT1)->GetWindowText(sVal);
	if(pNMUpDown->iDelta < 0)
	{
		if( atoi(sVal) - 1 < 0)
		{
			GetDlgItem(IDC_ED_RINGCOUNT1)->SetWindowText("0");
		}
		else
		{
			str.Format("%d", atoi(sVal) - 1);
			GetDlgItem(IDC_ED_RINGCOUNT1)->SetWindowText(str);
		}
	}
	else
	{
		if( atoi(sVal) + 1 > 255 )
		{
			GetDlgItem(IDC_ED_RINGCOUNT1)->SetWindowText("255");
		}
		else
		{
			str.Format("%d", atoi(sVal) + 1);
			GetDlgItem(IDC_ED_RINGCOUNT1)->SetWindowText(str);
		}
	}

	*pResult = 0;
}

void CInfoUserVoipDlg::OnDeltaposSpinRingcount2(NMHDR* pNMHDR, LRESULT* pResult) 
{
	NM_UPDOWN* pNMUpDown = (NM_UPDOWN*)pNMHDR;
	// TODO: Add your control notification handler code here
	
	CString sVal, str;
	GetDlgItem(IDC_ED_RINGCOUNT2)->GetWindowText(sVal);
	if(pNMUpDown->iDelta < 0)
	{
		if( atoi(sVal) - 1 < 0)
		{
			GetDlgItem(IDC_ED_RINGCOUNT2)->SetWindowText("0");
		}
		else
		{
			str.Format("%d", atoi(sVal) - 1);
			GetDlgItem(IDC_ED_RINGCOUNT2)->SetWindowText(str);
		}
	}
	else
	{
		if( atoi(sVal) + 1 > 255 )
		{
			GetDlgItem(IDC_ED_RINGCOUNT2)->SetWindowText("255");
		}
		else
		{
			str.Format("%d", atoi(sVal) + 1);
			GetDlgItem(IDC_ED_RINGCOUNT2)->SetWindowText(str);
		}
	}

	*pResult = 0;
}
