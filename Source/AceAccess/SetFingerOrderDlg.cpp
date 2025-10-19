// SetFingerOrderDlg.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "SetFingerOrderDlg.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CSetFingerOrderDlg dialog


CSetFingerOrderDlg::CSetFingerOrderDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CSetFingerOrderDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CSetFingerOrderDlg)
	//}}AFX_DATA_INIT
}


void CSetFingerOrderDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CSetFingerOrderDlg)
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


BEGIN_MESSAGE_MAP(CSetFingerOrderDlg, CDialog)
	//{{AFX_MSG_MAP(CSetFingerOrderDlg)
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
// CSetFingerOrderDlg message handlers

BOOL CSetFingerOrderDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	RefreshControls();	

	m_lcList.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT);
	m_lcList.InsertColumn(0, theApp.multiLang->GetTextItem(TDC_FINGER_NAME), LVCFMT_CENTER, 220);

	m_lcList.SetRowHeight(16);

	RefreshFingerOrder();

	UpdateData(FALSE);

	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CSetFingerOrderDlg::RefreshControls()
{
	// Title 변경
	SetWindowText(theApp.multiLang->GetTextItem(TDC_SET_FINGER_ORDER));

	// Text 변경
	GetDlgItem(IDC_ST_SETTING)->SetWindowText(theApp.multiLang->GetTextItem(TDS_SET_TOP_ORDER));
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

void CSetFingerOrderDlg::RefreshFingerOrder()
{
	m_lcList.DeleteAllItems();

	// 손가락 명칭 입력
	CString str;
	long fpIdx;
	for(int i=0; i<10;i++)
	{
		fpIdx = sFingerOrder[i] - '0' + 1;
		str = GetFingerName(fpIdx);
		m_lcList.InsertItem(i, str);
		m_lcList.SetItemData(i, fpIdx);
	}
}

HBRUSH CSetFingerOrderDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}


void CSetFingerOrderDlg::OnBtReset() 
{
	strcpy(sFingerOrder,  DEF_FINGER_ORDER);
	RefreshFingerOrder();
}

void CSetFingerOrderDlg::OnBtMovePrev() 
{
	int nItem = m_lcList.GetNextItem(-1, LVNI_SELECTED);
	if(nItem < 0) return; // 선택된것 없음 ==> 패스
	if(nItem == 0) return ; // 맨앞 ==> 패스

	// 한칸앞에 복사 ==> 해당 Item 삭제
	m_lcList.InsertItem(nItem-1, m_lcList.GetItemText(nItem, 0));
	m_lcList.SetItemData(nItem-1, m_lcList.GetItemData(nItem+1));
	m_lcList.DeleteItem(nItem+1);
	// 선택표시
	m_lcList.SetItemState(nItem-1, LVIS_SELECTED, LVIS_SELECTED);
	m_lcList.EnsureVisible(nItem-1, FALSE);
}

void CSetFingerOrderDlg::OnBtMoveNext() 
{
	int nItem = m_lcList.GetNextItem(-1, LVNI_SELECTED);
	if(nItem < 0) return; // 선택된것 없음 ==> 패스
	int nCount = m_lcList.GetItemCount();
	if(nItem == nCount-1) return ; // 맨뒤 ==> 패스

	// 한칸뒤에 복사 ==> 해당 Item 삭제
	m_lcList.InsertItem(nItem+2, m_lcList.GetItemText(nItem, 0));
	m_lcList.SetItemData(nItem+2, m_lcList.GetItemData(nItem));
	m_lcList.DeleteItem(nItem);
	// 선택표시
	m_lcList.SetItemState(nItem+1, LVIS_SELECTED, LVIS_SELECTED);
	m_lcList.EnsureVisible(nItem+1, FALSE);
}

void CSetFingerOrderDlg::OnBtMoveTop() 
{
	int nItem = m_lcList.GetNextItem(-1, LVNI_SELECTED);
	if(nItem < 0) return; // 선택된것 없음 ==> 패스
	if(nItem == 0) return ; // 맨앞 ==> 패스

	// 맨앞에 복사 ==> 해당 Item 삭제
	m_lcList.InsertItem(0, m_lcList.GetItemText(nItem, 0));
	m_lcList.SetItemData(0, m_lcList.GetItemData(nItem+1));
	m_lcList.DeleteItem(nItem+1);
	// 선택표시
	m_lcList.SetItemState(0, LVIS_SELECTED, LVIS_SELECTED);
	m_lcList.EnsureVisible(0, FALSE);
}

void CSetFingerOrderDlg::OnBtMoveBottom() 
{
	int nItem = m_lcList.GetNextItem(-1, LVNI_SELECTED);
	if(nItem < 0) return; // 선택된것 없음 ==> 패스
	int nCount = m_lcList.GetItemCount();
	if(nItem == nCount-1) return ; // 맨뒤 ==> 패스

	// 맨뒤에 복사 ==> 해당 Item 삭제
	m_lcList.InsertItem(nCount, m_lcList.GetItemText(nItem, 0));
	m_lcList.SetItemData(nCount, m_lcList.GetItemData(nItem));
	m_lcList.DeleteItem(nItem);
	// 선택표시
	m_lcList.SetItemState(nCount-1, LVIS_SELECTED, LVIS_SELECTED);
	m_lcList.EnsureVisible(nCount-1, FALSE);
}

void CSetFingerOrderDlg::OnBtApply() 
{
	UpdateData(TRUE);

	memset(sFingerOrder, 0x00, sizeof(sFingerOrder));
	long fpIdx;
	for(int idx=0; idx < 10; idx++) // Item Count = cntContent
	{
		fpIdx = m_lcList.GetItemData(idx);
		sFingerOrder[idx] = fpIdx - 1 + '0';
	}
	EndDialog(IDOK);
}

void CSetFingerOrderDlg::OnBtCancel() 
{
	EndDialog(IDCANCEL);
}

void CSetFingerOrderDlg::OnDblclkLcList(NMHDR* pNMHDR, LRESULT* pResult) 
{
	NM_LISTVIEW* pNMListView = (NM_LISTVIEW*)pNMHDR;
	int	nItem = pNMListView->iItem;
	if(nItem < 0) return;
	if(m_lcList.GetCheck(nItem)) m_lcList.SetCheck(nItem, FALSE);
	else m_lcList.SetCheck(nItem, TRUE);
	*pResult = 0;
}
