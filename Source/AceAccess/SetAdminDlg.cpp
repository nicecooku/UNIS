// SetAdminDlg.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "SetAdminDlg.h"
#include "ViewEmploye.h"
#include "ViewTerminal.h"
#include "../Common/UCMultiLang/UCMultiLang.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

extern System_Config	sc;

/////////////////////////////////////////////////////////////////////////////
// CSetAdminDlg dialog
CSetAdminDlg::CSetAdminDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CSetAdminDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CSetAdminDlg)
	m_admin = _T("");
	//}}AFX_DATA_INIT
}


void CSetAdminDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CSetAdminDlg)
	DDX_Control(pDX, IDC_LC_SELECT, m_select);
	DDX_Control(pDX, IDC_LC_ABLE, m_able);
	DDX_CBString(pDX, IDC_CB_ADMIN, m_admin);
//	DDX_Control(pDX, IDC_FR_SETTING, m_frmSetting);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CSetAdminDlg, CDialog)
	//{{AFX_MSG_MAP(CSetAdminDlg)
	ON_BN_CLICKED(IDC_BT_SET, OnBtSet)
	ON_BN_CLICKED(IDC_BT_CLOSE, OnBtClose)
	ON_BN_CLICKED(IDC_BT_LISTADD1, OnBtListAdd1)
	ON_BN_CLICKED(IDC_BT_LISTADD2, OnBtListAdd2)
	ON_BN_CLICKED(IDC_BT_LISTDEL1, OnBtListDel1)
	ON_BN_CLICKED(IDC_BT_LISTDEL2, OnBtListDel2)
	ON_WM_CTLCOLOR()
	ON_CBN_SELCHANGE(IDC_CB_ADMIN, OnSelchangeCbAdmin)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CSetAdminDlg message handlers

void CSetAdminDlg::RefreshControls()	//by_sohn_20080710
{
	SetWindowText(theApp.multiLang->GetTextItem(TDS_TITLE_SET_ADMIN)); // Title
	GetDlgItem(IDC_ST_ADMIN)->SetWindowText(theApp.multiLang->GetTextItem(TDS_ADMIN));
	GetDlgItem(IDC_ST_POSSIBLETID)->SetWindowText(theApp.multiLang->GetTextItem(TDS_UNASSIGNED_TERMINAL));
	GetDlgItem(IDC_ST_SELECTIONTID)->SetWindowText(theApp.multiLang->GetTextItem(TDS_ASSIGNED_TERMINAL));
	GetDlgItem(IDC_BT_SET)->SetWindowText(theApp.multiLang->GetTextItem(TDM_APPLY));
	GetDlgItem(IDC_BT_CLOSE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_CLOSE));
	GetDlgItem(IDC_FR_SETTING)->SetWindowText(theApp.multiLang->GetTextItem(TDS_ASSIGN_TERMINAL));
}

BOOL CSetAdminDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();

	RefreshControls();		//by_sohn_20080710

	//출입문 목록 리스트 정의
	m_able.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT | LVS_EX_CHECKBOXES);
	m_able.InsertColumn(0, theApp.multiLang->GetTextItem(TDS_MARK_ALLCANCEL), LVCFMT_LEFT, 25); // Check Column
	m_able.InsertColumn(1, theApp.multiLang->GetTextItem(TDS_TERMINALID), LVCFMT_LEFT, 80);
	m_able.InsertColumn(2, theApp.multiLang->GetTextItem(TDS_NAME), LVCFMT_LEFT, 120);
	// Row의 간격을 넓이기 위해 사용
	CImageList m_image1;
	m_image1.Create(1,15,ILC_COLORDDB,1,0); 
	m_able.SetImageList(&m_image1,LVSIL_SMALL); 

	m_select.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT | LVS_EX_CHECKBOXES);
	m_select.InsertColumn(0, theApp.multiLang->GetTextItem(TDS_MARK_ALLCANCEL), LVCFMT_LEFT, 25); // Check Column
	m_select.InsertColumn(1, theApp.multiLang->GetTextItem(TDS_TERMINALID), LVCFMT_LEFT, 80);
	m_select.InsertColumn(2, theApp.multiLang->GetTextItem(TDS_NAME), LVCFMT_LEFT, 120);
	// Row의 간격을 넓이기 위해 사용
	CImageList m_image2;
	m_image2.Create(1,15,ILC_COLORDDB,1,0); 
	m_select.SetImageList(&m_image2,LVSIL_SMALL); 

	/*
	m_frmSetting.SetCatptionTextColor(FRAMETEXT2).SetFontBold(TRUE); 
	m_frmSetting.SetBackgroundColor(BACKCOLOR);
	m_frmSetting.SetBorderColor(FRAMEBORDER);
	*/

	SetColorButton();		// insert by kkk
	UpdateData(FALSE);

	RefreshData();

	return TRUE;  // return TRUE unless you set the focus to a control
}

void CSetAdminDlg::RefreshData() 
{
	// Admin Combo 등록(사원뷰의 관리자 중 단말관리자만 입력)
	CString	str, strQ;
	CString	strID, strName;

	BYTE	retVal;
	long	d_mgr, len;
	
	CListCtrl *pList = &((CViewEmploye*)theApp.pChildView[VIEW_EMPLOYE])->m_lclist;
	int nCount = pList->GetItemCount();
	for(int idx=0; idx < nCount; idx++)
	{
		str = pList->GetItemText(idx, EMP_AUTHORITY);
		if(str.Mid(0,4) != NONE_DEFINED) // 관리자
		{
			// 관리속성 가져와서 단말기 관리자만 처리
			d_mgr = 0;
			strQ.Format("where c_code = '%s'", str.Mid(0, 4));
			retVal = theApp.udb.dbRecordRead("cAuthority", 1, strQ,
				"L_mgrTerminal", COL_LONG, &d_mgr, sizeof d_mgr, &len);
			if(retVal != RSP_OK)
			{
				theApp.udb.ErrorMessage("[R:cAuthority] Fail to get Admin Authority");
				return;
			}
			if(d_mgr == 1) // 단말 관리권한 있다
			{
				strID = pList->GetItemText(idx, EMP_ID);
				strName = pList->GetItemText(idx, EMP_NAME);
				str.Format("%s : %s", strID, strName);
				((CComboBox*)GetDlgItem(IDC_CB_ADMIN))->AddString(str);
			}
		}
	}
}

void CSetAdminDlg::OnBtSet() 
{
	UpdateData(TRUE);

	if(m_admin.IsEmpty())
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_NONE_SELECT_USER));
		return ;
	}

	// 해당 관리자의 관리단말기 모조리 삭제하고 다시 저장한다.
	CString	strQ;
	strQ.Format("where L_UID = %d", atoi(m_admin.Left(sc.uidCipher)));
	BYTE retVal = theApp.udb.dbRecordDelete("iTerminalAdmin", strQ);
	if(retVal != RSP_OK)
	{
		theApp.udb.ErrorMessage("[D:iTerminalAdmin] Fail to set Terminal Admin");
		return;
	}
	// 새로 설정된 관리자 저장하자
	long	d_uid = atol(m_admin);
	long	d_tid, len = 4;
	for(int idx=0; idx < m_select.GetItemCount(); idx++)
	{
		d_tid = atol(m_select.GetItemText(idx, 1));
		retVal = theApp.udb.dbRecordWrite("iTerminalAdmin", 2,
					"L_TID", COL_LONG, &d_tid, len,
					"L_UID", COL_LONG, &d_uid, len);
		if(retVal != RSP_OK) 
		{
			theApp.udb.ErrorMessage("[W:iTerminalAdmin] Fail to set Terminal Admin");
			return;
		}
	}
	if(theApp.udb.dbType == DB_ACCESS) Sleep(500); // 자료 Commit 시간 확보
	else Sleep(100);
	// 단말관리자 단말기로 자동 다운로드 처리함(사용자 다운 처리함)
	InsertAutoDownList(JOB_CLASS_EMPLOYE, JOB_PROC_MODIFY, d_uid, NONE_DEFINED, NONE_DEFINED);

	AfxMessageBox(theApp.multiLang->GetTextItem(TDS_DONE_SETTING));
	UpdateData(FALSE);
}

void CSetAdminDlg::OnBtClose() 
{
	EndDialog(0);
}

void CSetAdminDlg::OnBtListAdd1() 
{
	int nitem = 0;
	/*
	while((nitem = m_able.GetNextItem(-1, LVNI_SELECTED)) != -1)
	{
		m_select.InsertItem(0, m_able.GetItemText(nitem, 0));
		m_select.SetItemText(0, 1, m_able.GetItemText(nitem, 1));
		m_able.DeleteItem(nitem);
	}
	*/
	for(int i = 0; i < m_able.GetItemCount(); i ++)
	{
		if(m_able.GetCheck(nitem))
		{
			m_select.InsertItem(0, "");
			m_select.SetItemText(0, 1, m_able.GetItemText(nitem, 1));
			m_select.SetItemText(0, 2, m_able.GetItemText(nitem, 2));
			m_able.DeleteItem(nitem);
		}
		else
		{
			nitem++;
		}
	}

	m_select.SortTextItems(1, TRUE);
}

void CSetAdminDlg::OnBtListAdd2() 
{
	int nitem = m_able.GetItemCount();
	for(int i = nitem-1; i >= 0; i--)
	{
		m_select.InsertItem(0, "");
		m_select.SetItemText(0, 1, m_able.GetItemText(i, 1));
		m_select.SetItemText(0, 2, m_able.GetItemText(i, 2));
	}
	m_able.DeleteAllItems();
	m_select.SortTextItems(1, TRUE);
	
}

void CSetAdminDlg::OnBtListDel1() 
{
	int nitem = 0;
	/*
	while((nitem = m_select.GetNextItem(-1, LVNI_SELECTED)) != -1)
	{
		m_able.InsertItem(0, "");
		m_able.SetItemText(0, 1, m_select.GetItemText(nitem, 1));
		m_able.SetItemText(0, 2, m_select.GetItemText(nitem, 2));
		m_select.DeleteItem(nitem);
	}
	*/
	for(int i = 0; i < m_select.GetItemCount(); i ++)
	{
		if(m_select.GetCheck(nitem))
		{
			m_able.InsertItem(0, "");
			m_able.SetItemText(0, 1, m_select.GetItemText(nitem, 1));
			m_able.SetItemText(0, 2, m_select.GetItemText(nitem, 2));
			m_select.DeleteItem(nitem);
		}
		else
		{
			nitem++;
		}
	}
	m_able.SortTextItems(1, TRUE);
}

void CSetAdminDlg::OnBtListDel2() 
{
	int nitem = m_select.GetItemCount();
	for(int i = nitem-1; i >= 0; i--)
	{
		m_able.InsertItem(0, "");
		m_able.SetItemText(0, 1, m_select.GetItemText(i, 1));
		m_able.SetItemText(0, 2, m_select.GetItemText(i, 2));
	}
	m_select.DeleteAllItems();
	m_able.SortTextItems(1, TRUE);
}

HBRUSH CSetAdminDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

void CSetAdminDlg::SetColorButton()
{
	VERIFY(m_btnSet.Attach(IDC_BT_SET, this, BUTTONCOLOR, BLACK, DKGRAY));
	VERIFY(m_btnClose.Attach(IDC_BT_CLOSE, this, BUTTONCOLOR, BLACK, DKGRAY));
	VERIFY(m_btnAdd1.Attach(IDC_BT_LISTADD1, this, BUTTONCOLOR, BLACK, DKGRAY));
	VERIFY(m_btnAdd2.Attach(IDC_BT_LISTADD2, this, BUTTONCOLOR, BLACK, DKGRAY));
	VERIFY(m_btnDel1.Attach(IDC_BT_LISTDEL1, this, BUTTONCOLOR, BLACK, DKGRAY));
	VERIFY(m_btnDel2.Attach(IDC_BT_LISTDEL2, this, BUTTONCOLOR, BLACK, DKGRAY));
}


void CSetAdminDlg::OnSelchangeCbAdmin() 
{
	UpdateData(TRUE);
	// 기존 단말기 정보 Clear
	m_able.DeleteAllItems();
	m_select.DeleteAllItems();
	
	CString str;
	
	// 해당 관리자의 Authority Code 얻기
	char	AuthorityCode[SIZE_CODE4+1];
	((CViewEmploye*)theApp.pChildView[VIEW_EMPLOYE])->GetListItemWithID(atol(m_admin), EMP_AUTHORITY, str);
	strcpy(AuthorityCode, str.Mid(0, 4));

	// 관리자의 관리범위 얻기
	long	mgrScope, len;
	str.Format("where C_Code = '%s'", AuthorityCode);
	BYTE retVal = theApp.udb.dbRecordRead("cAuthority", 1, str,
		"L_MgrScope", COL_LONG, &mgrScope, sizeof mgrScope, &len);
	if(retVal != RSP_OK)
	{
		theApp.udb.ErrorMessage("[R:cAuthority] Fail to get admin mgrScope");
		return;
	}
	// 사업장 범위자인 경우 사업장 코드 얻기
	CString	strMgrOffice;
	if(mgrScope == 1) ((CViewEmploye*)theApp.pChildView[VIEW_EMPLOYE])->GetListItemWithID(atol(m_admin), EMP_OFFICE, strMgrOffice);

	// 현재 뷰에 있는 단말기 중에 해당단말기 리스트 표시
	CListCtrl *pList = &((CViewTerminal*)theApp.pChildView[VIEW_TERMINAL])->m_lclist;
	CString strID, strName, strOffice;
	int nCount = pList->GetItemCount();
	for(int idx = 0; idx < nCount; idx++)
	{
		strID = pList->GetItemText(idx, TNL_ID);
		strName = pList->GetItemText(idx, TNL_NAME);
		strOffice = pList->GetItemText(idx, TNL_OFFICE);

		if(mgrScope == 1) // 사업장 범위==> 미지정 단말기 or 소속 사업장 단말기
		{
			if((strMgrOffice.Mid(0, GetCodeSize(strMgrOffice)) == strOffice.Mid(0, GetCodeSize(strOffice))) || strOffice.Mid(0, GetCodeSize(strOffice)) == NONE_DEFINED)
			{
				m_able.InsertItem(0, "");
				m_able.SetItemText(0, 1, strID);
				m_able.SetItemText(0, 2, strName);
			}
		}
		else // 전체 ==> 모든 단말기
		{
			m_able.InsertItem(0, "");
			m_able.SetItemText(0, 1, strID);
			m_able.SetItemText(0, 2, strName);
		}
	}
	m_able.SortTextItems(1, TRUE);

	// 현재 설정된 리스트 셋팅
	bool bResult = true;
	long d_tid, l_tid = 4;
	str.Format("where L_UID = %d", atol(m_admin));
	retVal = theApp.udb.dbFetchRead("iTerminalAdmin", 1, str,
					"L_TID", COL_LONG, &d_tid, sizeof d_tid, &l_tid);
	while(retVal == RSP_OK)
	{
		retVal = theApp.udb.dbFetchGet();
		if(retVal == RSP_OK)
		{
			str = Val2Str(d_tid, sc.tidCipher);
			/*
			LVFINDINFO	lvfi;
			lvfi.flags = LVFI_STRING;
			lvfi.psz = str.GetBuffer(0);
			int nItem = m_able.FindItem(&lvfi);
			*/
			int nItem = m_able.FindItemWithColumnID(1, str);
			if(nItem >= 0) // Exsit ==> Select 로 이동
			{
				m_select.InsertItem(0, "");
				m_select.SetItemText(0, 1, m_able.GetItemText(nItem, 1));
				m_select.SetItemText(0, 2, m_able.GetItemText(nItem, 2));
				m_able.DeleteItem(nItem);
			}
		}
	}
	if(retVal == RSP_ERROR)
	{
		theApp.udb.ErrorMessage("[FR:iTerminal] Fail to get selected List.!!!");
		bResult = false;
	}
	theApp.udb.dbFetchEnd();
	m_select.SortTextItems(1, TRUE);
}
