// GetVisitedDlg.cpp : implementation file
//

#include "stdafx.h"
#include APP_HEADER_FILE
#include "GetVisitedDlg.h"
#include "InfoVisitorDlg.h"
#include "../Common/UCMultiLang/UCMultiLang.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

extern System_Config	sc;
/////////////////////////////////////////////////////////////////////////////
// CGetVisitedDlg dialog


void CGetVisitedDlg::RefreshControls()
{
	SetWindowText(theApp.multiLang->GetTextItem(TDS_TITLE_GETVISITED));

	GetDlgItem(IDC_BT_SELECT)->SetWindowText(theApp.multiLang->GetTextItem(TDM_SELECT));
	GetDlgItem(IDC_BT_DELETE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_DELETE));
	GetDlgItem(IDC_BT_CLOSE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_CLOSE));

	VERIFY(m_btnSelect.Attach(IDC_BT_SELECT, this, BUTTONCOLOR, BLACK, DKGRAY));
	VERIFY(m_btnDelete.Attach(IDC_BT_DELETE, this, BUTTONCOLOR, BLACK, DKGRAY));
	VERIFY(m_btnClose.Attach(IDC_BT_CLOSE, this, BUTTONCOLOR, BLACK, DKGRAY));

}

CGetVisitedDlg::CGetVisitedDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CGetVisitedDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CGetVisitedDlg)
	//}}AFX_DATA_INIT
}

void CGetVisitedDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CGetVisitedDlg)
	DDX_Control(pDX, IDC_LC_LIST, m_lclist);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CGetVisitedDlg, CDialog)
	//{{AFX_MSG_MAP(CGetVisitedDlg)
	ON_BN_CLICKED(IDC_BT_CLOSE, OnBtClose)
	ON_NOTIFY(NM_DBLCLK, IDC_LC_LIST, OnDblclkLcList)
	ON_WM_CTLCOLOR()
	ON_BN_CLICKED(IDC_BT_DELETE, OnBtDelete)
	ON_BN_CLICKED(IDC_BT_SELECT, OnBtSelect)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CGetVisitedDlg message handlers

BOOL CGetVisitedDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	RefreshControls();

	m_lclist.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT);
	m_lclist.InsertColumn(0, theApp.multiLang->GetTextItem(TDS_NAME), LVCFMT_LEFT, 100);
	m_lclist.InsertColumn(1, theApp.multiLang->GetTextItem(TDS_SOCIALID), LVCFMT_CENTER, 110);
	m_lclist.InsertColumn(2, theApp.multiLang->GetTextItem(TDS_LAST_VISITING_DATE), LVCFMT_CENTER, 100);
	m_lclist.InsertColumn(3, theApp.multiLang->GetTextItem(TDS_VISIT_PERSON), LVCFMT_CENTER, 150);
	m_lclist.InsertColumn(4, theApp.multiLang->GetTextItem(TDS_VISITOR_INFO), LVCFMT_CENTER, 180);

	// Row의 간격을 넓이기 위해 사용
	CImageList m_image;
	m_image.Create(1,15,ILC_COLORDDB,1,0); 
	m_lclist.SetImageList(&m_image,LVSIL_SMALL); 
	
	RefreshData();
	UpdateData(FALSE);
	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

bool CGetVisitedDlg::RefreshData()
{
	CString	str;
	bool bResult;

	BYTE retVal = theApp.udb.dbFetchRead("tVisited", 5, "", 
				"C_Name", COL_VCHAR, d_name, sizeof d_name, &l_name,
				"C_Unique", COL_VCHAR, d_unique, sizeof d_unique, &l_unique,
				"C_LastDate", COL_VCHAR, d_lastdate, sizeof d_lastdate, &l_lastdate,
				"C_Company", COL_VCHAR, d_company, sizeof d_company, &l_company,
				"C_Info", COL_VCHAR, d_info, sizeof d_info, &l_info);
	while(retVal == RSP_OK)
	{
		retVal = theApp.udb.dbFetchGet();
		if(retVal == RSP_OK)
		{
			// ListCtrl로 아이템을 Insert한다
			m_lclist.InsertItem(0, d_name);
			m_lclist.SetItemText(0, 1, d_unique);
			str.Format("%.4s / %.2s / %.2s", &d_lastdate[0], &d_lastdate[4], &d_lastdate[6]);
			m_lclist.SetItemText(0, 2, str);
			m_lclist.SetItemText(0, 3, d_company);
			m_lclist.SetItemText(0, 4, d_info);
		}
	}
	if(retVal == RSP_ERROR)
	{
		theApp.udb.ErrorMessage("[FR:tVisited] Fail to Get Visited");
		bResult = false;
	}
	retVal = theApp.udb.dbFetchEnd();
	m_lclist.SortTextItems(0, TRUE);

	return bResult;
}

void CGetVisitedDlg::OnBtDelete() 
{
	int nItem = m_lclist.GetNextItem(-1, LVNI_SELECTED);
	if(nItem < 0) // No Select
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_NONE_SELECTRECORD));
		return;
	}

	if(MessageBox(theApp.multiLang->GetTextItem(TDS_CONF_DELETE), theApp.multiLang->GetTextItem(TDS_OK), MB_YESNO|MB_DEFBUTTON2|MB_ICONEXCLAMATION) == IDNO)
	{
		return;
	}
	else
	{
		// 고유번호를 키로 삭제함
		CString str;
		str.Format("where C_Unique = '%s'", m_lclist.GetItemText(nItem, 1));
		BYTE retVal = theApp.udb.dbRecordDelete("tVisited", str);
		if(retVal == RSP_OK)
		{
			m_lclist.DeleteItem(nItem);
		}
		else
		{
			theApp.udb.ErrorMessage("[D:tVisited] Fail to Delete");
		}
	}
}

void CGetVisitedDlg::OnBtClose() 
{
	EndDialog(FALSE);
}

void CGetVisitedDlg::OnDblclkLcList(NMHDR* pNMHDR, LRESULT* pResult) 
{
	int nItem = m_lclist.GetNextItem(-1, LVNI_SELECTED);
	if(nItem >= 0) OnBtSelect();
}

HBRUSH CGetVisitedDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

void CGetVisitedDlg::OnBtSelect() 
{
	
	int nItem = m_lclist.GetNextItem(-1, LVNI_SELECTED);
	if(nItem < 0) // No Select
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_NONE_SELECTRECORD));
	}
	else
	{
		// 선택된 방문자 정보 얻기
		m_lclist.GetItemText(nItem, 0, d_name, sizeof d_name);
		m_lclist.GetItemText(nItem, 1, d_unique, sizeof d_unique);
		m_lclist.GetItemText(nItem, 2, d_lastdate, sizeof d_lastdate);
		m_lclist.GetItemText(nItem, 3, d_company, sizeof d_company);
		m_lclist.GetItemText(nItem, 4, d_info, sizeof d_info);
		// 선택된 방문자 추가 정보 얻기
		CString str;
		str.Format("Where C_Unique = '%s'", d_unique);
		BYTE retVal = theApp.udb.dbRecordRead("tVisited", 5, str,
						"C_RegDate", COL_CHAR, d_regdate, sizeof d_regdate, &l_regdate,
						"C_Phone", COL_VCHAR, d_phone, sizeof d_phone, &l_phone,
						"C_Email", COL_CHAR, d_email, sizeof d_email, &l_email,
						"C_Address", COL_VCHAR, d_address, sizeof d_address, &l_address,
						"C_Remark", COL_VCHAR, d_remark, sizeof d_remark, &l_remark);
		if(retVal == RSP_OK) // OK
		{
			// Parent 에 내용 처바르자 ==> 레코드 삭제는 등록할때하지뭐
			CInfoVisitorDlg	*pIV = (CInfoVisitorDlg*)GetParent();
			pIV->InitializeData();
			pIV->m_name = d_name;
			pIV->m_unique = d_unique;
			str = d_regdate;
			pIV->m_regdate = COleDateTime(atoi(str.Mid(0,4)), atoi(str.Mid(4,2)), atoi(str.Mid(6,2)),
				atoi(str.Mid(8,2)), atoi(str.Mid(10,2)), atoi(str.Mid(12,2)));
			pIV->m_company = d_company;
			pIV->m_info = d_info;
			pIV->m_phone = d_phone;
			pIV->m_email = d_email;
			pIV->m_address = d_address;
			pIV->m_remark = d_remark;

			pIV->UpdateData(FALSE);
			EndDialog(0);
		}
		else 
		{
			theApp.udb.ErrorMessage("[R:tVisited] Fail to Get Select Visited");
		}
	}
}

