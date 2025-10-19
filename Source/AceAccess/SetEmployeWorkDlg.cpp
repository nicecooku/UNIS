// SetEmployeWorkDlg.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "SetEmployeWorkDlg.h"
#include "ViewEmploye.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CSetEmployeWorkDlg dialog


CSetEmployeWorkDlg::CSetEmployeWorkDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CSetEmployeWorkDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CSetEmployeWorkDlg)
	m_sSetWork = _T("");
	//}}AFX_DATA_INIT
}


void CSetEmployeWorkDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CSetEmployeWorkDlg)
	DDX_Control(pDX, IDC_BT_CLOSE, m_btClose);
	DDX_Control(pDX, IDC_LC_LIST, m_lcList);
	DDX_Control(pDX, IDC_BT_SET, m_btSet);
	DDX_CBString(pDX, IDC_CB_SET_WORK, m_sSetWork);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CSetEmployeWorkDlg, CDialog)
	//{{AFX_MSG_MAP(CSetEmployeWorkDlg)
	ON_WM_CTLCOLOR()
	ON_BN_CLICKED(IDC_BT_SET, OnBtSet)
	ON_BN_CLICKED(IDC_BT_CLOSE, OnBtClose)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CSetEmployeWorkDlg message handlers

BOOL CSetEmployeWorkDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	m_lcList.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT | LVS_EX_CHECKBOXES);
	m_lcList.InsertColumn(0, theApp.multiLang->GetTextItem(TDS_MARK_ALLCANCEL), LVCFMT_LEFT, 25); // Check Column
	m_lcList.InsertColumn(1, theApp.multiLang->GetTextItem(TDS_ID), LVCFMT_CENTER, 70);
	m_lcList.InsertColumn(2, theApp.multiLang->GetTextItem(TDS_NAME), LVCFMT_CENTER, 100);
	m_lcList.InsertColumn(3, theApp.multiLang->GetTextItem(TDS_UNIQUEID), LVCFMT_CENTER, 120);
	m_lcList.InsertColumn(4, theApp.multiLang->GetTextItem(TDS_CODE_TA), LVCFMT_LEFT, 120);
	m_lcList.SetRowHeight(16);

	RefreshControls();
	RefreshData();
	
	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CSetEmployeWorkDlg::RefreshControls()
{
	// Title 변경
	SetWindowText(theApp.multiLang->GetTextItem(TDS_SET_EMPLOYE_WORK));

	// Text 변경
	GetDlgItem(IDC_BT_SET)->SetWindowText(theApp.multiLang->GetTextItem(TDC_SET));
	GetDlgItem(IDC_BT_CLOSE)->SetWindowText(theApp.multiLang->GetTextItem(TDC_CLOSE));
	GetDlgItem(IDC_ST_SET_WORK)->SetWindowText(theApp.multiLang->GetTextItem(TDC_SET_WORK));

	// 버턴 번경
	m_btSet.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btClose.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
}

bool CSetEmployeWorkDlg::RefreshData(LPCSTR code)
{
	SetCodeNameToCombo(GetDlgItem(IDC_CB_SET_WORK), sc.listWork);
	((CComboBox*)GetDlgItem(IDC_CB_SET_WORK))->DeleteString(0); // 미지정은 삭제

	m_lcList.DeleteAllItems();

	CListCtrl *pList = &((CViewEmploye*)theApp.pChildView[VIEW_EMPLOYE])->m_lclist;
	int nCount = pList->GetItemCount();

	CString	str;
	for(int nItem=0; nItem < nCount; nItem++)
	{
		// 하나씩 읽어서 집어넣자
		m_lcList.InsertItem(0, ""); // 선택마크
		str = pList->GetItemText(nItem, EMP_ID); 
		m_lcList.SetItemText(0, 1, str);
		str = pList->GetItemText(nItem, EMP_NAME); 
		m_lcList.SetItemText(0, 2, str);
		str = pList->GetItemText(nItem, EMP_UNIQUE); 
		m_lcList.SetItemText(0, 3, str);
		str = pList->GetItemText(nItem, EMP_WORK); 
		m_lcList.SetItemText(0, 4, str);
	}
	m_lcList.SortTextItems(1, TRUE);

	UpdateData(FALSE);

	return true;
}

void CSetEmployeWorkDlg::OnBtSet() 
{
	UpdateData(TRUE);

	CString	strQ;
	long	codeLen = 4;
	long	uid;

	int nCount = m_lcList.GetItemCount();
	for(int nItem=0; nItem<nCount;nItem++)
	{
		m_lcList.SetItemState(nItem, LVIS_SELECTED | LVIS_FOCUSED, LVIS_SELECTED | LVIS_FOCUSED);
		if(m_lcList.GetCheck(nItem))
		{
			// 근태코드 변경
			uid = atol(m_lcList.GetItemText(nItem, 1));
			strQ.Format("where L_UID = %d", uid);
			BYTE retVal = theApp.udb.dbRecordUpdate("tEmploye", 1, strQ,
					"C_Work", COL_CHAR, m_sSetWork.Left(codeLen), codeLen);
			if(retVal != RSP_OK)
			{
				theApp.udb.ErrorMessage("[U:tEmploye] Fail to Update Work Code.!!!");
				return;
			}
			// 근태 변경 통보 ==> 사용자 정보 변경
			DBSaveAuditServerLog(sc.logon.uid, JOB_CLASS_EMPLOYE, JOB_PROC_MODIFY, Val2Str(uid, sc.uidCipher));
			((CViewEmploye*)theApp.pChildView[VIEW_EMPLOYE])->ModifyViewItemWithID(uid);
			BroadcastClientModify(JOB_CLASS_EMPLOYE, JOB_PROC_MODIFY, uid, 0, 0);

			// 설정된 근태코드 변경하고 체크 해제
			m_lcList.SetItemText(nItem, 4, m_sSetWork);
			m_lcList.SetCheck(nItem, FALSE);
		}
	}
	UpdateData(FALSE);
}

void CSetEmployeWorkDlg::OnBtClose() 
{
	EndDialog(0);
}

HBRUSH CSetEmployeWorkDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}


