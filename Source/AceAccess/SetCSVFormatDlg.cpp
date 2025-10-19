// SetCSVFormatDlg.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "ImportUserDlg.h"
#include "SetCSVFormatDlg.h"
#include "../Common/UCMultiLang/UCMultiLang.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CSetCSVFormatDlg dialog


CSetCSVFormatDlg::CSetCSVFormatDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CSetCSVFormatDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CSetCSVFormatDlg)
		// NOTE: the ClassWizard will add member initialization here
	//}}AFX_DATA_INIT
	m_pParent = (CImportUserDlg*) pParent;
}


void CSetCSVFormatDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CSetCSVFormatDlg)
	DDX_Control(pDX, IDC_LC_SELECT, m_select);
	DDX_Control(pDX, IDC_LC_ABLE, m_able);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CSetCSVFormatDlg, CDialog)
	//{{AFX_MSG_MAP(CSetCSVFormatDlg)
	ON_BN_CLICKED(IDC_BT_LISTADD1, OnBtListadd1)
	ON_BN_CLICKED(IDC_BT_LISTADD2, OnBtListadd2)
	ON_BN_CLICKED(IDC_BT_LISTDEL1, OnBtListdel1)
	ON_BN_CLICKED(IDC_BT_LISTDEL2, OnBtListdel2)
	ON_WM_CTLCOLOR()
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CSetCSVFormatDlg message handlers

void CSetCSVFormatDlg::RefreshControls()
{
	SetWindowText(theApp.multiLang->GetTextItem(TDS_TITLE_SET_CSV_FORMAT)); // Title
	GetDlgItem(IDC_ST_POSSIBLETID)->SetWindowText(theApp.multiLang->GetTextItem(TDS_UNASSIGNED_FIELD));
	GetDlgItem(IDC_ST_SELECTIONTID)->SetWindowText(theApp.multiLang->GetTextItem(TDS_ASSIGNED_FIELD));
	GetDlgItem(IDOK)->SetWindowText(theApp.multiLang->GetTextItem(TDM_APPLY));
	GetDlgItem(IDCANCEL)->SetWindowText(theApp.multiLang->GetTextItem(TDM_CLOSE));
	GetDlgItem(IDC_FR_SETTING)->SetWindowText(theApp.multiLang->GetTextItem(TDS_INPUTINFO));

}

BOOL CSetCSVFormatDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	// TODO: Add extra initialization here
	RefreshControls();		//by_sohn_20080710

	//출입문 목록 리스트 정의
	m_able.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT);
	m_able.InsertColumn(0, theApp.multiLang->GetTextItem(TDS_CLASS), LVCFMT_LEFT, 80);
	m_able.InsertColumn(1, theApp.multiLang->GetTextItem(TDS_NAME), LVCFMT_LEFT, 120);
	// Row의 간격을 넓이기 위해 사용
	CImageList m_image1;
	m_image1.Create(1,15,ILC_COLORDDB,1,0); 
	m_able.SetImageList(&m_image1,LVSIL_SMALL); 

	m_select.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT);
	m_select.InsertColumn(0, theApp.multiLang->GetTextItem(TDS_CLASS), LVCFMT_LEFT, 80);
	m_select.InsertColumn(1, theApp.multiLang->GetTextItem(TDS_NAME), LVCFMT_LEFT, 120);
	// Row의 간격을 넓이기 위해 사용
	CImageList m_image2;
	m_image2.Create(1,15,ILC_COLORDDB,1,0); 
	m_select.SetImageList(&m_image2,LVSIL_SMALL); 

	/*
	m_frmSetting.SetCatptionTextColor(FRAMETEXT2).SetFontBold(TRUE); 
	m_frmSetting.SetBackgroundColor(BACKCOLOR);
	m_frmSetting.SetBorderColor(FRAMEBORDER);
	*/

//	SetColorButton();		// insert by kkk
	UpdateData(FALSE);

	RefreshData();	
	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CSetCSVFormatDlg::RefreshData() 
{
	for(int i = 0; i < m_pParent->m_mapFieldName.size(); i ++)
	{
		char szIndex[3];
		sprintf(szIndex, "%02d", i+1);

		BOOL bSelect = FALSE;
		for(int j = 0; j < sc.arraryIndex; j ++)
		{
			if(sc.arrayCSVFormat[j] == i+1)
			{
				m_select.InsertItem(m_select.GetItemCount(), szIndex);
				m_select.SetItemText(m_select.GetItemCount()-1, 1, m_pParent->m_mapFieldName[i]);
				bSelect = TRUE;
				break;
			}
		}
		if(bSelect == FALSE)
		{
			m_able.InsertItem(m_able.GetItemCount(), szIndex);
			m_able.SetItemText(m_able.GetItemCount()-1, 1, m_pParent->m_mapFieldName[i]);
		}
	}
}

void CSetCSVFormatDlg::OnBtListadd1() 
{
	// TODO: Add your control notification handler code here
	int nitem;
	while((nitem = m_able.GetNextItem(-1, LVNI_SELECTED)) != -1)
	{
		m_select.InsertItem(m_select.GetItemCount(), m_able.GetItemText(nitem, 0));
		m_select.SetItemText(m_select.GetItemCount()-1, 1, m_able.GetItemText(nitem, 1));
		m_able.DeleteItem(nitem);
	}
	m_select.SortTextItems(0, TRUE);	
}

void CSetCSVFormatDlg::OnBtListadd2() 
{
	// TODO: Add your control notification handler code here
	int nitem = m_able.GetItemCount();
	for(int i = nitem-1; i >= 0; i--)
	{
		m_select.InsertItem(m_select.GetItemCount(), m_able.GetItemText(i, 0));
		m_select.SetItemText(m_select.GetItemCount()-1, 1, m_able.GetItemText(i, 1));
	}
	m_able.DeleteAllItems();
	m_select.SortTextItems(0, TRUE);	
}

void CSetCSVFormatDlg::OnBtListdel1() 
{
	// TODO: Add your control notification handler code here
	int nItem;
	while((nItem = m_select.GetNextItem(0, LVNI_SELECTED)) != -1)
	{
		m_able.InsertItem(0, m_select.GetItemText(nItem, 0));
		m_able.SetItemText(0, 1, m_select.GetItemText(nItem, 1));
		m_select.DeleteItem(nItem);
	}
	m_able.SortTextItems(0, TRUE);	
}

void CSetCSVFormatDlg::OnBtListdel2() 
{
	// TODO: Add your control notification handler code here
	int nitem = m_select.GetItemCount();
	for(int i = nitem-1; i >= 0; i--)
	{
		if(atoi(m_select.GetItemText(i, 0)) != 1)
		{
			m_able.InsertItem(0, m_select.GetItemText(i, 0));
			m_able.SetItemText(0, 1, m_select.GetItemText(i, 1));
			m_select.DeleteItem(i);
		}
	}
//	m_select.DeleteAllItems();
//	m_select.InsertItem(m_select.GetItemCount(), "01");
//	m_select.SetItemText(m_select.GetItemCount()-1, 1, m_pParent->m_mapFieldName[0]);
	m_able.SortTextItems(0, TRUE);	
}


HBRUSH CSetCSVFormatDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

void CSetCSVFormatDlg::OnOK() 
{
	// TODO: Add extra validation here
	int cnt = m_select.GetItemCount();
	memset(sc.arrayCSVFormat, 0, sizeof(sc.arrayCSVFormat));
	sc.arraryIndex = 0;
	char szID[3]={0,};
	CString strTemp;
	for(int i = 0;  i < cnt; i++)
	{
		m_select.GetItemText(i, 0, szID, sizeof(szID));
		sc.arrayCSVFormat[i] = atoi(szID);
		sc.arraryIndex++;
		strTemp = strTemp + szID + ";";
	}
	WritePrivateProfileString("CSV Format", "Fields", strTemp, theApp.m_szINIPath);
	AfxMessageBox(theApp.multiLang->GetTextItem(TDS_DONE_MODIFY));
	CDialog::OnOK();
}
