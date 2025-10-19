// OutputConfigDlg.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "OutputConfigDlg.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// COutputConfigDlg dialog


COutputConfigDlg::COutputConfigDlg(CWnd* pParent /*=NULL*/)
	: CDialog(COutputConfigDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(COutputConfigDlg)
	//}}AFX_DATA_INIT
}


void COutputConfigDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(COutputConfigDlg)
	DDX_Control(pDX, IDC_BT_MOVE_BOTTOM, m_btnMoveBottom);
	DDX_Control(pDX, IDC_BT_MOVE_TOP, m_btnMoveTop);
	DDX_Control(pDX, IDC_LC_LIST, m_lcList);
	DDX_Control(pDX, IDC_BT_RESET, m_btnReset);
	DDX_Control(pDX, IDC_BT_MOVE_PREV, m_btnMoveNext);
	DDX_Control(pDX, IDC_BT_MOVE_NEXT, m_btnMovePrev);
	DDX_Control(pDX, IDC_BT_CANCEL, m_btnCancel);
	DDX_Control(pDX, IDC_BT_APPLY, m_btnApply);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(COutputConfigDlg, CDialog)
	//{{AFX_MSG_MAP(COutputConfigDlg)
	ON_WM_CTLCOLOR()
	ON_BN_CLICKED(IDC_BT_APPLY, OnBtApply)
	ON_BN_CLICKED(IDC_BT_CANCEL, OnBtCancel)
	ON_BN_CLICKED(IDC_BT_MOVE_PREV, OnBtMovePrev)
	ON_BN_CLICKED(IDC_BT_MOVE_NEXT, OnBtMoveNext)
	ON_BN_CLICKED(IDC_BT_RESET, OnBtReset)
	ON_BN_CLICKED(IDC_BT_MOVE_TOP, OnBtMoveTop)
	ON_BN_CLICKED(IDC_BT_MOVE_BOTTOM, OnBtMoveBottom)
	ON_NOTIFY(NM_DBLCLK, IDC_LC_LIST, OnDblclkLcList)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// COutputConfigDlg message handlers

BOOL COutputConfigDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	RefreshControls();	

	m_lcList.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT | LVS_EX_CHECKBOXES);
	m_lcList.InsertColumn(0, theApp.multiLang->GetTextItem(TDS_MARK_ALLCANCEL), LVCFMT_LEFT, 28); // Check Column
	m_lcList.InsertColumn(1, theApp.multiLang->GetTextItem(TDC_CONTENT), LVCFMT_CENTER, 200);
	m_lcList.InsertColumn(2, theApp.multiLang->GetTextItem(TDC_REMARK), LVCFMT_CENTER, 60);

	m_lcList.SetRowHeight(16);

	RefreshConfigOption();

	UpdateData(FALSE);
	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void COutputConfigDlg::RefreshControls()
{
	// Title 변경
	SetWindowText(theApp.multiLang->GetTextItem(TDS_SEARCH_CONFIG));

	// Text 변경
	GetDlgItem(IDC_ST_SEARCH_COLUMN)->SetWindowText(theApp.multiLang->GetTextItem(TDC_SEARCH_COLUMN));
	GetDlgItem(IDC_BT_APPLY)->SetWindowText(theApp.multiLang->GetTextItem(TDM_APPLY));
	GetDlgItem(IDC_BT_CANCEL)->SetWindowText(theApp.multiLang->GetTextItem(TDM_CANCEL));
	GetDlgItem(IDC_BT_RESET)->SetWindowText(theApp.multiLang->GetTextItem(TDC_RESET));
	GetDlgItem(IDC_BT_MOVE_PREV)->SetWindowText(theApp.multiLang->GetTextItem(TDC_MOVE_PREV));
	GetDlgItem(IDC_BT_MOVE_NEXT)->SetWindowText(theApp.multiLang->GetTextItem(TDC_MOVE_NEXT));
	GetDlgItem(IDC_BT_MOVE_TOP)->SetWindowText(theApp.multiLang->GetTextItem(TDC_MOVE_TOP));
	GetDlgItem(IDC_BT_MOVE_BOTTOM)->SetWindowText(theApp.multiLang->GetTextItem(TDC_MOVE_BOTTOM));

	// 버턴 변경
	m_btnApply.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btnCancel.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btnReset.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btnMovePrev.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btnMoveNext.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btnMoveTop.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btnMoveBottom.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
}

void COutputConfigDlg::RefreshConfigOption()
{
	m_lcList.DeleteAllItems();
	// 사용자 Content 표시
	for(int idx=0; idx<cntContent; idx++)
	{
		m_lcList.InsertItem(idx, "");
		m_lcList.SetItemText(idx, 1, pDefContent[useContent[idx].nDefIndex].strTitle);
		if(useContent[idx].fOutput == 1) 
		{
			m_lcList.SetCheck(idx, TRUE);
		}
		else if(useContent[idx].fOutput == 2) // 필수항목
		{
			m_lcList.SetItemText(idx, 2, theApp.multiLang->GetTextItem(TDC_OBLIGATORY));
			m_lcList.SetCheck(idx, TRUE);
		}
		else
		{
			m_lcList.SetCheck(idx, FALSE);
		}
		m_lcList.SetItemData(idx, useContent[idx].nDefIndex);
	}
}

HBRUSH COutputConfigDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}


void COutputConfigDlg::OnBtReset() 
{
	// def ==> use
	for(int idx=0; idx<cntContent; idx++)
	{
		useContent[idx].nDefIndex = pDefContent[idx].nDefIndex;
		useContent[idx].fOutput = pDefContent[idx].fOutput;
	}
	nPageContent = 100; // 페이지 구분 index(100:구분없음)
	fSameMerge = 0; // Merge사용 안함.

	RefreshConfigOption();
}

void COutputConfigDlg::OnBtMovePrev() 
{
	int nItem = m_lcList.GetNextItem(-1, LVNI_SELECTED);
	if(nItem < 0) return; // 선택된것 없음 ==> 패스
	if(nItem == 0) return ; // 맨앞 ==> 패스

	// 한칸앞에 복사 ==> 해당 Item 삭제
	m_lcList.InsertItem(nItem-1, m_lcList.GetItemText(nItem, 0));
	m_lcList.SetItemText(nItem-1, 1, m_lcList.GetItemText(nItem+1, 1)); // 삽입후는 한칸밀림
	m_lcList.SetItemText(nItem-1, 2, m_lcList.GetItemText(nItem+1, 2)); // 비고란 이동
	m_lcList.SetItemData(nItem-1, m_lcList.GetItemData(nItem+1));
	m_lcList.SetCheck(nItem-1, m_lcList.GetCheck(nItem+1));
	m_lcList.DeleteItem(nItem+1);
	// 선택표시
	m_lcList.SetItemState(nItem-1, LVIS_SELECTED, LVIS_SELECTED);
	m_lcList.EnsureVisible(nItem-1, FALSE);
}

void COutputConfigDlg::OnBtMoveNext() 
{
	int nItem = m_lcList.GetNextItem(-1, LVNI_SELECTED);
	if(nItem < 0) return; // 선택된것 없음 ==> 패스
	int nCount = m_lcList.GetItemCount();
	if(nItem == nCount-1) return ; // 맨뒤 ==> 패스

	// 한칸뒤에 복사 ==> 해당 Item 삭제
	m_lcList.InsertItem(nItem+2, m_lcList.GetItemText(nItem, 0));
	m_lcList.SetItemText(nItem+2, 1, m_lcList.GetItemText(nItem, 1)); // 삽입후는 한칸밀림
	m_lcList.SetItemText(nItem+2, 2, m_lcList.GetItemText(nItem, 2));
	m_lcList.SetItemData(nItem+2, m_lcList.GetItemData(nItem));
	m_lcList.SetCheck(nItem+2, m_lcList.GetCheck(nItem));
	m_lcList.DeleteItem(nItem);
	// 선택표시
	m_lcList.SetItemState(nItem+1, LVIS_SELECTED, LVIS_SELECTED);
	m_lcList.EnsureVisible(nItem+1, FALSE);
}

void COutputConfigDlg::OnBtMoveTop() 
{
	int nItem = m_lcList.GetNextItem(-1, LVNI_SELECTED);
	if(nItem < 0) return; // 선택된것 없음 ==> 패스
	if(nItem == 0) return ; // 맨앞 ==> 패스

	// 맨앞에 복사 ==> 해당 Item 삭제
	m_lcList.InsertItem(0, m_lcList.GetItemText(nItem, 0));
	m_lcList.SetItemText(0, 1, m_lcList.GetItemText(nItem+1, 1)); // 삽입후는 한칸밀림
	m_lcList.SetItemText(0, 2, m_lcList.GetItemText(nItem+1, 2));
	m_lcList.SetItemData(0, m_lcList.GetItemData(nItem+1));
	m_lcList.SetCheck(0, m_lcList.GetCheck(nItem+1));
	m_lcList.DeleteItem(nItem+1);
	// 선택표시
	m_lcList.SetItemState(0, LVIS_SELECTED, LVIS_SELECTED);
	m_lcList.EnsureVisible(0, FALSE);
}

void COutputConfigDlg::OnBtMoveBottom() 
{
	int nItem = m_lcList.GetNextItem(-1, LVNI_SELECTED);
	if(nItem < 0) return; // 선택된것 없음 ==> 패스
	int nCount = m_lcList.GetItemCount();
	if(nItem == nCount-1) return ; // 맨뒤 ==> 패스

	// 맨뒤에 복사 ==> 해당 Item 삭제
	m_lcList.InsertItem(nCount, m_lcList.GetItemText(nItem, 0));
	m_lcList.SetItemText(nCount, 1, m_lcList.GetItemText(nItem, 1)); // 삽입후는 한칸밀림
	m_lcList.SetItemText(nCount, 2, m_lcList.GetItemText(nItem, 2));
	m_lcList.SetItemData(nCount, m_lcList.GetItemData(nItem));
	m_lcList.SetCheck(nCount, m_lcList.GetCheck(nItem));
	m_lcList.DeleteItem(nItem);
	// 선택표시
	m_lcList.SetItemState(nCount-1, LVIS_SELECTED, LVIS_SELECTED);
	m_lcList.EnsureVisible(nCount-1, FALSE);
}

void COutputConfigDlg::OnBtApply() 
{
	UpdateData(TRUE);
	for(int idx=0; idx < cntContent; idx++) // Item Count = cntContent
	{
		// 필수항목 체크
		if(m_lcList.GetItemText(idx, 2) == theApp.multiLang->GetTextItem(TDC_OBLIGATORY))
		{
			if(m_lcList.GetCheck(idx) == FALSE)
			{
				m_lcList.SetItemState(idx, LVIS_SELECTED, LVIS_SELECTED);
				m_lcList.EnsureVisible(idx, FALSE);
				AfxMessageBox(theApp.multiLang->GetTextItem(TDS_CHECK_OBLIGATORY));
				return;
			}
			useContent[idx].fOutput = 2;
		}
		else // 일반항목
		{
			useContent[idx].fOutput = m_lcList.GetCheck(idx);
		}
		useContent[idx].nDefIndex = m_lcList.GetItemData(idx);
	}
	EndDialog(IDOK);
}

void COutputConfigDlg::OnBtCancel() 
{
	EndDialog(IDCANCEL);
}

void COutputConfigDlg::OnDblclkLcList(NMHDR* pNMHDR, LRESULT* pResult) 
{
	NM_LISTVIEW* pNMListView = (NM_LISTVIEW*)pNMHDR;
	int	nItem = pNMListView->iItem;
	if(nItem < 0) return;
	if(m_lcList.GetCheck(nItem)) m_lcList.SetCheck(nItem, FALSE);
	else m_lcList.SetCheck(nItem, TRUE);
	*pResult = 0;
}
