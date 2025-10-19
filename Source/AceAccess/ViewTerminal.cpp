// ViewTerminal.cpp : implementation file
//

#include "stdafx.h"
#include APP_HEADER_FILE
#include "ViewTerminal.h"
#include "MainFrm.h"

#include "ViewMonitor.h"

#include "GlobalFunc.h"
#include "Util.h"

#include "InfoTerminalDlg.h"

#include "../Common/UCSocketClient/UCSocketClient.h"
#include "../Common/UCMultiLang/UCMultiLang.h"
#include "PrePrintView.h"
#include "ViewPeopleCount.h"
#include "DeleteConfirmDlg.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

extern System_Config	sc;
/////////////////////////////////////////////////////////////////////////////
// CViewTerminal

IMPLEMENT_DYNCREATE(CViewTerminal, CFormView)

void CViewTerminal::RefreshControls()
{
	// View Text 변경
	m_stViewTitle.SetText(theApp.multiLang->GetTextItem(TDS_TERMINAL_INFO))
		.SetFontSize(16).SetFontBold(true);
	// Button 변경
	m_btnResetColumn.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);

	// Text 변경
	GetDlgItem(IDC_BT_RESET_COLUMN)->SetWindowText(theApp.multiLang->GetTextItem(TDM_RESET_COLUMN));
	GetDlgItem(IDC_EDIT_FIND)->SetWindowText(theApp.multiLang->GetTextItem(TDS_INPUT_ID_OR_NAME));

}

CViewTerminal::CViewTerminal()
	: CFormView(CViewTerminal::IDD)
{
	//{{AFX_DATA_INIT(CViewTerminal)
	//}}AFX_DATA_INIT
	m_ctlmsg = &((CMainFrame*)AfxGetMainWnd())->m_wndStatusBar;
	m_pTemplate = NULL;
	m_bPrintPreview = false;
	after_initial = false;
}

CViewTerminal::~CViewTerminal()
{
}

void CViewTerminal::DoDataExchange(CDataExchange* pDX)
{
	CFormView::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CViewTerminal)
	DDX_Control(pDX, IDC_BT_RESET_COLUMN, m_btnResetColumn);
	DDX_Control(pDX, IDC_ST_VIEW_TITLE, m_stViewTitle);
	DDX_Control(pDX, IDC_LC_LIST, m_lclist);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CViewTerminal, CFormView)
	//{{AFX_MSG_MAP(CViewTerminal)
	ON_MESSAGE(UM_SOCKET_RECEIVE, OnSocketReceive)
	ON_WM_CTLCOLOR()
	ON_WM_SIZE()
	ON_NOTIFY(NM_DBLCLK, IDC_LC_LIST, OnDblclkLcList)
	ON_WM_DESTROY()
	ON_BN_CLICKED(IDC_BT_RESET_COLUMN, OnBtResetColumn)
	ON_COMMAND(ID_FILE_PRINT, OnFilePrint)
	ON_COMMAND(ID_FILE_PRINT_PREVIEW, OnFilePrintPreview)
	ON_COMMAND(ID_FILE_PRINT_SETUP, OnFilePrintSetup)
	ON_EN_CHANGE(IDC_EDIT_FIND, OnChangeEditFind)
	ON_EN_SETFOCUS(IDC_EDIT_FIND, OnSetfocusEditFind)
	//}}AFX_MSG_MAP
	ON_MESSAGE(WM_USER_BEGINPRINT,	UserBeginPrint)
	ON_MESSAGE(WM_USER_PRINT,		UserPrint)
	ON_MESSAGE(WM_USER_ENDPRINT,	UserEndPrint)
	ON_MESSAGE(WM_USER_CLOSEPRINT,	UserClosePrint)
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CViewTerminal diagnostics

#ifdef _DEBUG
void CViewTerminal::AssertValid() const
{
	CFormView::AssertValid();
}

void CViewTerminal::Dump(CDumpContext& dc) const
{
	CFormView::Dump(dc);
}
#endif //_DEBUG

/////////////////////////////////////////////////////////////////////////////
// CViewTerminal message handlers
void CViewTerminal::OnBtResetColumn() 
{
	m_lclist.SetColumnWidth(0, 25); // Check Column
	m_lclist.SetColumnWidth(TNL_ID, 80);
	m_lclist.SetColumnWidth(TNL_NAME, 100);
	m_lclist.SetColumnWidth(TNL_OFFICE, 150);
	m_lclist.SetColumnWidth(TNL_INSTALL, 100);
    m_lclist.SetColumnWidth(TNL_FUNCTION, 80);

	m_lclist.SetColumnWidth(TNL_AREAIN, 130);
	m_lclist.SetColumnWidth(TNL_AREAOUT, 130);

	m_lclist.SetColumnWidth(TNL_REMOTE, 100);
	m_lclist.SetColumnWidth(TNL_PLACE, 120);
	m_lclist.SetColumnWidth(TNL_IPADDR, 100);
	m_lclist.SetColumnWidth(TNL_MACADDR, 100);
	m_lclist.SetColumnWidth(TNL_VERSION, 150);
	m_lclist.SetColumnWidth(TNL_TIMEZONE, 120);
	m_lclist.SetColumnWidth(TNL_TYPE, 120);
}

void CViewTerminal::OnInitialUpdate() 
{
	CFormView::OnInitialUpdate();
	
	RefreshControls();

	theApp.pSocket->RegisterWnd(this->m_hWnd);
	// 리스트 정의(Width 수정시 ResetColumn 같이 수정필요)
	m_lclist.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT | LVS_EX_CHECKBOXES | LVS_EX_HEADERDRAGDROP);
	m_lclist.InsertColumn(0, theApp.multiLang->GetTextItem(TDS_MARK_ALLCANCEL), LVCFMT_LEFT); // Check Column
	m_lclist.InsertColumn(TNL_ID, theApp.multiLang->GetTextItem(TDS_ID), LVCFMT_CENTER);
	m_lclist.InsertColumn(TNL_NAME, theApp.multiLang->GetTextItem(TDS_NAME), LVCFMT_CENTER);
	m_lclist.InsertColumn(TNL_OFFICE, theApp.multiLang->GetTextItem(TDS_BRANCH), LVCFMT_CENTER);
	m_lclist.InsertColumn(TNL_INSTALL, theApp.multiLang->GetTextItem(TDC_INSTALL_TYPE),LVCFMT_CENTER);
	m_lclist.InsertColumn(TNL_FUNCTION, theApp.multiLang->GetTextItem(TDS_FUNCTION), LVCFMT_CENTER);
	m_lclist.InsertColumn(TNL_AREAIN, theApp.multiLang->GetTextItem(TDS_ZONE_ENTER), LVCFMT_CENTER);
	m_lclist.InsertColumn(TNL_AREAOUT, theApp.multiLang->GetTextItem(TDS_ZONE_EXIT), LVCFMT_CENTER);
	m_lclist.InsertColumn(TNL_REMOTE, theApp.multiLang->GetTextItem(TDC_REMOTE_CONTROL), LVCFMT_CENTER);
	m_lclist.InsertColumn(TNL_PLACE, theApp.multiLang->GetTextItem(TDS_LOCATION), LVCFMT_CENTER);
	m_lclist.InsertColumn(TNL_IPADDR, theApp.multiLang->GetTextItem(TDS_IPADDRESS), LVCFMT_CENTER);
	m_lclist.InsertColumn(TNL_MACADDR, theApp.multiLang->GetTextItem(TDS_MACADDR), LVCFMT_CENTER);
	m_lclist.InsertColumn(TNL_VERSION, theApp.multiLang->GetTextItem(TDS_VERSION), LVCFMT_CENTER);
	m_lclist.InsertColumn(TNL_TIMEZONE, theApp.multiLang->GetTextItem(TDS_TIMEZONE), LVCFMT_CENTER);
	m_lclist.InsertColumn(TNL_TYPE, theApp.multiLang->GetTextItem(TDC_TYPE), LVCFMT_CENTER);

	if(!LoadListColumnWidth(m_lclist, "View Terminal")) OnBtResetColumn();

	// Row의 간격을 넓이기 위해 사용
	CImageList m_image;
	m_image.Create(1,15,ILC_COLORDDB,1,0); 
	m_lclist.SetImageList(&m_image,LVSIL_SMALL); 

	m_objTzi.EnumZones();

	CRect rt;
	GetDlgItem(IDC_EDIT_FIND)->GetWindowRect(&rt);
	ScreenToClient(&rt);
	GetDlgItem(IDC_ST_FINDKEY)->MoveWindow(rt.right + 5, rt.top + 2, 100, 17);

	InitializeData();
	after_initial = true;
}

void CViewTerminal::OnDestroy() 
{
	theApp.pSocket->UnRegisterWnd(this->m_hWnd);
	SaveListColumnWidth(m_lclist, "View Terminal");
	CFormView::OnDestroy();
}

void CViewTerminal::InitializeData()
{
	// 단말기 관리권한이 있고 사업장 관리자 이상만 처리가능함.
	if(sc.logon.auth.mgrTerminal == 0) return;

	m_lclist.DeleteAllItems();


	CString str;
	if(sc.logon.auth.mgrScope == 2) //전체
		str = "order by l_id"; // 조건 없음
	else //사업장 ==> 소속 사업장 단말기만 가능
		str.Format("where C_Office = '%s' or C_Office = '%s' order by l_id", NONE_DEFINED, sc.logon.cOffice);

	d_tzBias = 0xFFFFFFFF;
	d_tzIndex = 0xFFFFFFFF;
	memset(d_tzKeyName, 0x00, sizeof(d_tzKeyName));


	//DVR
	long d_dvrID;					long l_dvrID;
	long d_chnl1;					long l_chnl1;
	long d_chnl2;					long l_chnl2;
	//~DVR
	BYTE retVal = theApp.udb.dbFetchRead("tTerminal", 23, str,		//DVR : 20 -> 23
		"L_Id", COL_LONG, &d_id, sizeof d_id, &l_id,
		"C_Name", COL_VCHAR, d_name, sizeof d_name, &l_name,
		"L_InstallType", COL_LONG, &d_install, sizeof d_install, &l_install,
		"L_FnWork", COL_LONG, &d_fnwork, sizeof d_fnwork, &l_fnwork,
		"L_FnMeal", COL_LONG, &d_fnmeal, sizeof d_fnmeal, &l_fnmeal,
		"L_FnSchool", COL_LONG, &d_fnschool, sizeof d_fnschool, &l_fnschool,
		"C_Version", COL_VCHAR, d_version, sizeof d_version, &l_version,
		"C_Office", COL_VCHAR, d_office, sizeof d_office, &l_office,
		"C_Place", COL_VCHAR, d_place, sizeof d_place, &l_place,
		"C_IPAddr", COL_VCHAR, d_ipaddr, sizeof d_ipaddr, &l_ipaddr,
		"L_Passback", COL_LONG, &d_passback, sizeof d_passback, &l_passback,
		"C_AreaIn", COL_CHAR, d_areain, sizeof d_areain, &l_areain,
		"C_AreaOut", COL_CHAR, d_areaout, sizeof d_areaout, &l_areaout,
		"L_RemoteCtrl", COL_LONG, &d_remote, sizeof d_remote, &l_remote,
		"L_tzUseFlag", COL_LONG, &d_tzUseFlag, sizeof LONG, &l_tzUseFlag,
		"L_tzBias", COL_LONG, &d_tzBias, sizeof d_tzBias, &l_tzBias,
		"L_tzIndex", COL_LONG, &d_tzIndex, sizeof d_tzIndex, &l_tzIndex,
		"C_tzKeyName", COL_VCHAR, d_tzKeyName, sizeof d_tzKeyName, &l_tzKeyName,
		"L_Type", COL_LONG, &d_type, sizeof d_type, &l_type,
		"C_MacAddr", COL_CHAR, d_MacAddr, sizeof d_MacAddr, &l_macaddr,
		//DVR
		"L_DVRID", COL_LONG, &d_dvrID, sizeof(d_dvrID), &l_dvrID,
		"L_Chnl1", COL_LONG, &d_chnl1, sizeof(d_chnl1), &l_chnl1,
		"L_Chnl2", COL_LONG, &d_chnl2, sizeof(d_chnl2), &l_chnl2
		//~DVR
		);


	int nItem = 0;
	while(retVal == RSP_OK)
	{
		d_remote = 0;
		retVal = theApp.udb.dbFetchGet();
		if(retVal == RSP_OK)
		{
			//DVR
			TERMINAL_DVR_INFO *pInfo = new TERMINAL_DVR_INFO;
			pInfo->dvrID = d_dvrID;
			pInfo->chnl[0] = d_chnl1;
			pInfo->chnl[1] = d_chnl2;

			theApp.m_mapTerminalDVRInfo[d_id] = pInfo;
			//~DVR
			
			m_lclist.InsertItem(nItem, ""); // Check Mark
			m_lclist.SetItemText(nItem, TNL_ID, Val2Str(d_id, sc.tidCipher));
			m_lclist.SetItemText(nItem, TNL_NAME, d_name);
			m_lclist.SetItemText(nItem, TNL_OFFICE, GetCodeNameString(sc.listOffice, d_office));
			if(d_install == 0) str = theApp.multiLang->GetTextItem(TDC_FIXED); //고정형
			else str = theApp.multiLang->GetTextItem(TDC_PORTABLE); // 이동형
			m_lclist.SetItemText(nItem, TNL_INSTALL, str);
			str = "";
			if(d_fnwork) str += theApp.multiLang->GetTextItem(TDS_TIME_ATTENDANCE);
			if(d_fnmeal) 
			{
				if(str.GetLength() > 0) str += ",";
				str += theApp.multiLang->GetTextItem(TDS_MEAL);
			}
			if(d_fnschool) 
			{
				if(str.GetLength() > 0) str += ",";
				str += theApp.multiLang->GetTextItem(TDS_SCHOOL);
			}

			m_lclist.SetItemText(nItem, TNL_FUNCTION, str);		
			//m_lclist.SetItemText(nItem, TNL_PASSBACK, str);
			m_lclist.SetItemText(nItem, TNL_AREAIN, d_areain);
			m_lclist.SetItemText(nItem, TNL_AREAOUT, d_areaout);

			if(d_passback == 1) str = theApp.multiLang->GetTextItem(TDS_PASSBACK1);
			else if(d_passback == 2) str = theApp.multiLang->GetTextItem(TDS_PASSBACK2);
			else str = theApp.multiLang->GetTextItem(TDS_NOTUSE);
			str.Format("%d", d_remote);
			m_lclist.SetItemText(nItem, TNL_REMOTE, str);
			m_lclist.SetItemText(nItem, TNL_PLACE, d_place);
			m_lclist.SetItemText(nItem, TNL_IPADDR, d_ipaddr);
			m_lclist.SetItemText(nItem, TNL_MACADDR, d_MacAddr);
			m_lclist.SetItemText(nItem, TNL_VERSION, d_version);

			TimeZoneInfo tzi; memset(&tzi, 0, sizeof(TimeZoneInfo));
			if(m_objTzi.FindTimeZoneFromKeyName(d_tzKeyName, d_tzBias, tzi) == TRUE)
				m_lclist.SetItemText(nItem, TNL_TIMEZONE, tzi.szDisplayName);

			switch(d_type)
			{
				case TERMINAL_TYPE_NORMAL: str = theApp.multiLang->GetTextItem(TDS_NORMAL); break;
				case TERMINAL_TYPE_MCP040: str = theApp.multiLang->GetTextItem(TDS_ACU); break;
				case TERMINAL_TYPE_DUMMY: str = theApp.multiLang->GetTextItem(TDC_DUMMY_READER); break;
			}
			m_lclist.SetItemText(nItem, TNL_TYPE, str);
			m_lclist.SetItemData(nItem, d_type);
			nItem ++;

			((CViewMonitor*)theApp.pChildView[VIEW_MONITOR])->SetTerminalStatus('A', d_id, d_name, 0, "","", d_MacAddr);
		}
		d_tzBias = 0xFFFFFFFF;
		d_tzIndex = 0xFFFFFFFF;		
		memset(d_tzKeyName, 0x00, sizeof(d_tzKeyName));
	}
	if(retVal == RSP_ERROR)
	{
		theApp.udb.ErrorMessage("[FR:tTerminal] Fail to get Terminal List.!!!");
	}
	theApp.udb.dbFetchEnd();


	
#ifndef _KOREA_ELECTRIC
	((CViewMonitor*)theApp.pChildView[VIEW_MONITOR])->TerminalListSortTextItems();  // by cider 2012.05.16
	//m_lclist.SortTextItems(1, TRUE);		//쿼리에서 ID순으로 정렬	by cider
#endif
}

int	CViewTerminal::GetListItemWithID(long id, int col, CString &str)
{
	str = "";

	int nItem = m_lclist.GetItemWithID(id);
	if(nItem >= 0)
	{
		str = m_lclist.GetItemText(nItem, col);
	}
	return nItem;
}

HBRUSH CViewTerminal::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CFormView::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

void CViewTerminal::OnSize(UINT nType, int cx, int cy) 
{
	CFormView::OnSize(nType, cx, cy);

	// TODO: Add your message handler code here
	if(after_initial) // After InitialUpdate
	{
		RECT	rcClient, rcControl;
		// View Title Width 확대
		GetClientRect(&rcClient);
		
		m_stViewTitle.GetWindowRect(&rcControl);
		ScreenToClient(&rcControl);
		m_stViewTitle.MoveWindow(rcControl.left, rcControl.top, rcClient.right-rcClient.left, rcControl.bottom-rcControl.top);

		// View List Width, Height 확대
		m_lclist.GetWindowRect(&rcControl);
		ScreenToClient(&rcControl);
		m_lclist.MoveWindow(rcControl.left, rcControl.top, rcClient.right-rcClient.left-rcControl.left-10, rcClient.bottom - rcClient.top - rcControl.top - 10);

		// Reset Button 위치
		m_btnResetColumn.GetWindowRect(&rcControl);
		ScreenToClient(&rcControl);
		m_btnResetColumn.MoveWindow(rcClient.right-rcClient.left-(rcControl.right-rcControl.left)-10, rcControl.top , rcControl.right-rcControl.left, rcControl.bottom-rcControl.top);
	}	
}

void CViewTerminal::OnDblclkLcList(NMHDR* pNMHDR, LRESULT* pResult) 
{
	NM_LISTVIEW* pNMListView = (NM_LISTVIEW*)pNMHDR;
	int nItem = m_lclist.GetNextItem(-1, LVNI_SELECTED);
	if(nItem < 0) return;

	CInfoTerminalDlg	dlg;
	dlg.d_id = atol(m_lclist.GetItemText(pNMListView->iItem, 1));
	dlg.procType = JOB_PROC_MODIFY;
	dlg.DoModal();

	*pResult = 0;
}

bool CViewTerminal::InsertViewItemWithID(long id)
{
	// 추가된놈 정보 읽어서 올리자(단 로그온 권한 체크해서 해당되는 것만 처리)
	d_id = id;
	bool bResult = true;
	CString	str;
	str.Format(" where L_ID = %d order by l_id", d_id);		//order by 추가 by cider 2012.05.16

	d_tzBias = 0xFFFFFFFF;
	d_tzIndex = 0xFFFFFFFF;
	memset(d_tzKeyName, 0, sizeof(d_tzKeyName));
	
	BYTE retVal = theApp.udb.dbRecordRead("tTerminal", 19, str,
			"C_Name", COL_VCHAR, d_name, sizeof d_name, &l_name,
			"L_InstallType", COL_LONG, &d_install, sizeof d_install, &l_install,
			"L_FnWork", COL_LONG, &d_fnwork, sizeof d_fnwork, &l_fnwork,
			"L_FnMeal", COL_LONG, &d_fnmeal, sizeof d_fnmeal, &l_fnmeal,
			"L_FnSchool", COL_LONG, &d_fnschool, sizeof d_fnschool, &l_fnschool,
			"L_PASSBACK", COL_LONG, &d_passback, sizeof d_passback, &l_passback,
			"C_Version", COL_VCHAR, d_version, sizeof d_version, &l_version,
			"C_Office", COL_VCHAR, d_office, sizeof d_office, &l_office,
			"C_Place", COL_VCHAR, d_place, sizeof d_place, &l_place,
			"C_IPAddr", COL_VCHAR, d_ipaddr, sizeof d_ipaddr, &l_ipaddr,
			"C_AreaIn", COL_CHAR, d_areain, sizeof d_areain, &l_areain,
			"C_AreaOut", COL_CHAR, d_areaout, sizeof d_areaout, &l_areaout,
			"L_RemoteCtrl", COL_LONG, &d_remote, sizeof d_remote, &l_remote,
			"L_tzUseFlag", COL_LONG, &d_tzUseFlag, sizeof LONG, &l_tzUseFlag,
			"L_tzBias", COL_LONG, &d_tzBias, sizeof d_tzBias, &l_tzBias,
			"L_tzIndex", COL_LONG, &d_tzIndex, sizeof d_tzIndex, &l_tzIndex,
			"C_tzKeyName", COL_VCHAR, d_tzKeyName, sizeof d_tzKeyName, &l_tzKeyName,
			"L_Type", COL_LONG, &d_type, sizeof d_type, &l_type,
			"C_MacAddr", COL_CHAR, d_MacAddr, sizeof d_MacAddr, &l_macaddr);

	if(retVal == RSP_OK)
	{
		bool bInsert = false;
		
		if(sc.logon.auth.mgrTerminal == 1) //단말관리자만 표시됨
		{
			if(sc.logon.auth.mgrScope == 2) //전체
			{
				bInsert = true;
			}
			else //사업장 ==> 소속 사업장 단말기만 표시
			{
				if(!strcmp(d_office, NONE_DEFINED) || !strcmp(d_office, sc.logon.cOffice)) bInsert = true;
			}
		}
		
		if(bInsert)
		{
			m_lclist.InsertItem(0, ""); // Check Mark
			m_lclist.SetItemText(0, TNL_ID, Val2Str(d_id, sc.tidCipher));
			m_lclist.SetItemText(0, TNL_NAME, d_name);
			m_lclist.SetItemText(0, TNL_OFFICE, GetCodeNameString(sc.listOffice, d_office));
			if(d_install == 0) str = theApp.multiLang->GetTextItem(TDC_FIXED); //고정형
			else str = theApp.multiLang->GetTextItem(TDC_PORTABLE); // 이동형
			m_lclist.SetItemText(0, TNL_INSTALL, str);
			str = "";
			if(d_fnwork) str += theApp.multiLang->GetTextItem(TDS_TIME_ATTENDANCE);
			if(d_fnmeal) 
			{
				if(str.GetLength() > 0) str += ",";
				str += theApp.multiLang->GetTextItem(TDS_MEAL);
			}
			if(d_fnschool) 
			{
				if(str.GetLength() > 0) str += ",";
				str += theApp.multiLang->GetTextItem(TDS_SCHOOL);
			}


			m_lclist.SetItemText(0, TNL_FUNCTION, str);		
			//m_lclist.SetItemText(nItem, TNL_PASSBACK, str);
			m_lclist.SetItemText(0, TNL_AREAIN, d_areain);
			m_lclist.SetItemText(0, TNL_AREAOUT, d_areaout);

			if(d_passback == 1) str = theApp.multiLang->GetTextItem(TDS_PASSBACK1);
			else if(d_passback == 2) str = theApp.multiLang->GetTextItem(TDS_PASSBACK2);
			else str = theApp.multiLang->GetTextItem(TDS_NOTUSE);
			str.Format("%d", d_remote);
			m_lclist.SetItemText(0, TNL_REMOTE, str);
			m_lclist.SetItemText(0, TNL_PLACE, d_place);
			m_lclist.SetItemText(0, TNL_IPADDR, d_ipaddr);
			m_lclist.SetItemText(0, TNL_MACADDR, d_MacAddr);
			m_lclist.SetItemText(0, TNL_VERSION, d_version);

			TimeZoneInfo tzi; memset(&tzi, 0, sizeof(TimeZoneInfo));
			if(m_objTzi.FindTimeZoneFromKeyName(d_tzKeyName, d_tzBias, tzi) == TRUE)
				m_lclist.SetItemText(0, TNL_TIMEZONE, tzi.szDisplayName);

			switch(d_type)
			{
				case TERMINAL_TYPE_NORMAL: str = theApp.multiLang->GetTextItem(TDS_NORMAL); break;
				case TERMINAL_TYPE_MCP040: str = theApp.multiLang->GetTextItem(TDS_ACU); break;
				case TERMINAL_TYPE_DUMMY: str = theApp.multiLang->GetTextItem(TDC_DUMMY_READER); break;
			}
			m_lclist.SetItemText(0, TNL_TYPE, str);
			m_lclist.SetItemData(0, d_type);

			((CViewMonitor*)theApp.pChildView[VIEW_MONITOR])->SetTerminalStatus('A', d_id, d_name, 0, "","", d_MacAddr);

		}
	}
	else
	{
		theApp.udb.ErrorMessage("[R:tTerminal] Fail to Insert Terminal Item.!!!");
		bResult = false;
	}
	return bResult;
}

bool CViewTerminal::ModifyViewItemWithID(long id)
{
	d_id = id;
	bool bResult = true;
	int nItem = m_lclist.GetItemWithID(d_id);
	if(nItem < 0) // 없다 ==>추가해
	{
		bResult = InsertViewItemWithID(d_id);
		return bResult;
	}
	// DB읽어서 기존 정보 수정
	CString	str;
	str.Format(" where L_ID = %d", d_id);

	d_tzBias = 0xFFFFFFFF;
	d_tzIndex = 0xFFFFFFFF;
	memset(d_tzKeyName, 0x00, sizeof(d_tzKeyName));

	BYTE retVal = theApp.udb.dbRecordRead("tTerminal", 19, str,
			"C_Name", COL_VCHAR, d_name, sizeof d_name, &l_name,
			"L_InstallType", COL_LONG, &d_install, sizeof d_install, &l_install,
			"L_FnWork", COL_LONG, &d_fnwork, sizeof d_fnwork, &l_fnwork,
			"L_FnMeal", COL_LONG, &d_fnmeal, sizeof d_fnmeal, &l_fnmeal,
			"L_FnSchool", COL_LONG, &d_fnschool, sizeof d_fnschool, &l_fnschool,
			"C_Version", COL_VCHAR, d_version, sizeof d_version, &l_version,
			"C_Office", COL_VCHAR, d_office, sizeof d_office, &l_office,
			"C_Place", COL_VCHAR, d_place, sizeof d_place, &l_place,
			"L_PASSBACK", COL_LONG, &d_passback, sizeof d_passback, &l_passback,
			"C_IPAddr", COL_VCHAR, d_ipaddr, sizeof d_ipaddr, &l_ipaddr,
			"C_AreaIn", COL_CHAR, d_areain, sizeof d_areain, &l_areain,
			"C_AreaOut", COL_CHAR, d_areaout, sizeof d_areaout, &l_areaout,
			"L_RemoteCtrl", COL_LONG, &d_remote, sizeof d_remote, &l_remote,
			"L_tzUseFlag", COL_LONG, &d_tzUseFlag, sizeof LONG, &l_tzUseFlag,
			"L_tzBias", COL_LONG, &d_tzBias, sizeof d_tzBias, &l_tzBias,
			"L_tzIndex", COL_LONG, &d_tzIndex, sizeof d_tzIndex, &l_tzIndex,
			"C_tzKeyName", COL_VCHAR, d_tzKeyName, sizeof d_tzKeyName, &l_tzKeyName,
			"L_Type", COL_LONG, &d_type, sizeof d_type, &l_type,
			"C_MacAddr", COL_VCHAR, d_MacAddr, sizeof d_MacAddr, &l_macaddr);

	if(retVal == RSP_OK)
	{
		m_lclist.SetItemText(nItem, TNL_NAME, d_name);
		m_lclist.SetItemText(nItem, TNL_OFFICE, GetCodeNameString(sc.listOffice, d_office));
		if(d_install == 0) str = theApp.multiLang->GetTextItem(TDC_FIXED); //고정형
		else str = theApp.multiLang->GetTextItem(TDC_PORTABLE); // 이동형
		m_lclist.SetItemText(nItem, TNL_INSTALL, str);
		str = "";
		if(d_fnwork) str += theApp.multiLang->GetTextItem(TDS_TIME_ATTENDANCE);
		if(d_fnmeal) 
		{
			if(str.GetLength() > 0) str += ",";
			str += theApp.multiLang->GetTextItem(TDS_MEAL);
		}
		if(d_fnschool) 
		{
			if(str.GetLength() > 0) str += ",";
			str += theApp.multiLang->GetTextItem(TDS_SCHOOL);
		}


		m_lclist.SetItemText(nItem, TNL_FUNCTION, str);		
		//m_lclist.SetItemText(nItem, TNL_PASSBACK, str);
		m_lclist.SetItemText(nItem, TNL_AREAIN, d_areain);
		m_lclist.SetItemText(nItem, TNL_AREAOUT, d_areaout);

		if(d_passback == 1) str = theApp.multiLang->GetTextItem(TDS_PASSBACK1);
		else if(d_passback == 2) str = theApp.multiLang->GetTextItem(TDS_PASSBACK2);
		else str = theApp.multiLang->GetTextItem(TDS_NOTUSE);
		str.Format("%d", d_remote);
		m_lclist.SetItemText(nItem, TNL_REMOTE, str);
		m_lclist.SetItemText(nItem, TNL_PLACE, d_place);
		m_lclist.SetItemText(nItem, TNL_IPADDR, d_ipaddr);
		m_lclist.SetItemText(nItem, TNL_MACADDR, d_MacAddr);
		m_lclist.SetItemText(nItem, TNL_VERSION, d_version);

		TimeZoneInfo tzi; memset(&tzi, 0, sizeof(TimeZoneInfo)); 
		if(m_objTzi.FindTimeZoneFromKeyName(d_tzKeyName, d_tzBias, tzi) == TRUE)
			m_lclist.SetItemText(nItem, TNL_TIMEZONE, tzi.szDisplayName);

		switch(d_type)
		{
			case TERMINAL_TYPE_NORMAL: str = theApp.multiLang->GetTextItem(TDS_NORMAL); break;
			case TERMINAL_TYPE_MCP040: str = theApp.multiLang->GetTextItem(TDS_ACU); break;
			case TERMINAL_TYPE_DUMMY: str = theApp.multiLang->GetTextItem(TDC_DUMMY_READER); break;
		}
		m_lclist.SetItemText(nItem, TNL_TYPE, str);
		m_lclist.SetItemData(nItem, d_type);

		((CViewMonitor*)theApp.pChildView[VIEW_MONITOR])->SetTerminalStatus('M', d_id, d_name, 0, "", "");
		
	}
	else
	{
		theApp.udb.ErrorMessage("[R:tTerminal] Fail to Modify Terminal Item.!!!");
		bResult = false;
	}
	return bResult;
}

// 리스트 및 관련 정보(지문)만 삭제함. DB실제 삭제는 수행하는 곳에서 행하세요
bool CViewTerminal::DeleteViewItemWithID(long id)
{
	UpdateData(TRUE);

	d_id = id;
	int nItem = m_lclist.GetItemWithID(d_id);
	if(nItem >= 0)
	{
		CString strBranchCode = m_lclist.GetItemText(nItem, TNL_OFFICE);
		m_lclist.DeleteItem(nItem);

		((CViewMonitor*)theApp.pChildView[VIEW_MONITOR])->SetTerminalStatus('D', d_id, d_name, 0, "", "");

	}
	return true;
}

void CViewTerminal::DeleteCheckedTerminal() 
{
	if(m_lclist.GetNextCheckedItem(0) == -1) {AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_NOSELECT));return;}
	CDeleteConfirmDlg	dlg;
	dlg.jobType = JOB_CLASS_TERMINAL;
	dlg.pViewList = &m_lclist;
	if(dlg.DoModal() == IDCANCEL) return;

	CString str;
	bool bResult = true;
	int nItem = 0;
	while((nItem = m_lclist.GetNextCheckedItem(nItem)) >= 0)
	{
		d_id = atol(m_lclist.GetItemText(nItem, 1));
		str = m_lclist.GetItemText(nItem, TNL_OFFICE);
		strcpy(d_office, str.Left(GetCodeSize(str)));

		// Database 삭제
		if(DBDeleteTerminal(d_id))
		{
			DeleteViewItemWithID(d_id);
			DeleteAutoDownCommand(JOB_CLASS_TERMINAL, d_id);
			InsertAutoDownList(JOB_CLASS_TERMINAL, JOB_PROC_DELETE, d_id, "", d_office);
		}
		else
		{
			bResult = false;
			break;
		}
	}
	if(bResult) AfxMessageBox(theApp.multiLang->GetTextItem(TDS_DONE_DELETE));
	return;
}

int CViewTerminal::GetListItemCount()
{
	return m_lclist.GetItemCount();
}

void CViewTerminal::GetIDName(int nItem, CString& strID, CString& strName)
{
	strID = m_lclist.GetItemText(nItem, TNL_ID);
	strName = m_lclist.GetItemText(nItem, TNL_NAME);
}


LRESULT CViewTerminal::OnSocketReceive(BYTE* rcvBuf, long rcvLen)
{
	if (rcvLen < LEN_HEADER) return 0L;
	
	long	tid;
	PACKET_HEADER ph;
	memcpy(&ph, (BYTE*)rcvBuf, LEN_HEADER);
	if(ph.Command == CMD_BROADCAST_SYNCH_DATA)
	{
		if(ph.ClientID == sc.cid) return 0L;	// 본인것 제외
	
		if(ph.Param1 == JOB_CLASS_TERMINAL)
		{
			memcpy(&tid, ph.Param3, sizeof tid);
			if(ph.Param2 == JOB_PROC_INSERT)  // 추가
			{
				InsertViewItemWithID(tid);
			}
			else if(ph.Param2 == JOB_PROC_MODIFY) // 수정
			{
				ModifyViewItemWithID(tid);
			}
			else if(ph.Param2 == JOB_PROC_DELETE) // 삭제
			{
				DeleteViewItemWithID(tid);
			}
		}
	}
	else if(ph.Command == CMD_REQUEST_FWVERSION)
	{
		char szVer[300] = {0,};
		memcpy(szVer, &rcvBuf[sizeof(PACKET_HEADER)], ph.ExtraDataLen);
		CString strName;
		int nItem = GetListItemWithID(ph.TerminalID, 1, strName);
		if(nItem >= 0)
			m_lclist.SetItemText(nItem, TNL_VERSION, szVer);
	}
	return 0L;
}

void CViewTerminal::OnFilePrintPreview() 
{
	if(m_bPrintPreview)
	{
		AfxGetApp()->m_pMainWnd->SetFocus();
		return;
	}

	CFrameWnd* pOldFrame=(CFrameWnd*)AfxGetThread()->m_pMainWnd;

	if (!m_pTemplate)
	{
		m_pTemplate = new CSingleDocTemplate(
			IDR_MAINFRAME,
			NULL,
			RUNTIME_CLASS(CFrameWnd),
			RUNTIME_CLASS(CPrePrintView));
		AfxGetApp()->AddDocTemplate(m_pTemplate);
	}
	CFrameWnd * pFrameWnd = m_pTemplate->CreateNewFrame( NULL, NULL );
	m_bPrintPreview=true;

	m_pTemplate->InitialUpdateFrame( pFrameWnd, NULL);

	CPrePrintView* pView=(CPrePrintView*)pFrameWnd->GetActiveView();
	pView->m_pOldWnd = this;
	pView->m_pOldFrame = pOldFrame;
	AfxGetApp()->m_pMainWnd = pFrameWnd;
	pFrameWnd->SetWindowText(_T("김광석 만만세"));
	pFrameWnd->ShowWindow(SW_SHOW);
	pView->OnFilePrintPreview();
}

void CViewTerminal::OnFilePrint() 
{
    CPrintDialog printDlg(FALSE);
	if(printDlg.DoModal() != IDOK) return; // Get printer settings from user

	CDC dc;
    dc.Attach(printDlg.GetPrinterDC());         // attach a printer DC
    dc.m_bPrinting = TRUE;

    CString strTitle;
    strTitle.LoadString(AFX_IDS_APP_TITLE);

    DOCINFO di;                                 // Initialise print doc details
    memset(&di, 0, sizeof (DOCINFO));
    di.cbSize = sizeof (DOCINFO);
    di.lpszDocName = strTitle;

    BOOL bPrintingOK = dc.StartDoc(&di);        // Begin a new print job

     CPrintInfo Info;
    Info.m_rectDraw.SetRect(0,0, dc.GetDeviceCaps(HORZRES), dc.GetDeviceCaps(VERTRES));

    UserBeginPrint((WPARAM)&dc, (LPARAM)&Info);                // Initialise printing
    for (UINT page = Info.GetMinPage(); page <= Info.GetMaxPage() && bPrintingOK; page++)
    {
        dc.StartPage();                         // begin new page
        Info.m_nCurPage = page;
        UserPrint((WPARAM)&dc, (LPARAM)&Info);                    // Print page
        bPrintingOK = (dc.EndPage() > 0);       // end page
    }
    UserEndPrint((WPARAM)&dc, (LPARAM)&Info);                  // Clean up after printing

    if (bPrintingOK)
        dc.EndDoc();                            // end a print job
    else
        dc.AbortDoc();                          // abort job.

    dc.Detach();                                // detach the printer DC
}

void CViewTerminal::OnFilePrintSetup() 
{
    CPrintDialog printDlg(TRUE); // 셋업 설정
	// 기존 설정값 지정
	if(printDlg.DoModal() != IDOK) return; // Get printer settings from user
	// 설정값 저장
}

void CViewTerminal::UserBeginPrint(UINT wParam, LONG lParam)
{
	CDC *pDC = (CDC*)wParam;
	CPrintInfo *pInfo = (CPrintInfo*)lParam;
	
	int tx = pDC->GetDeviceCaps(HORZRES);
	int ty = pDC->GetDeviceCaps(VERTRES);
	int lineNum;
	if(tx > ty) lineNum = 30;  // 가로 출력
	else lineNum = 50; // 세로 출력

	int totline = m_lclist.GetItemCount();
	if(totline % lineNum == 0) 
		m_nMaxPage = max(1, int(totline/lineNum));
	else
		m_nMaxPage = max(1, int(totline/lineNum)+1);
	pInfo->SetMaxPage(m_nMaxPage);
}

void CViewTerminal::UserPrint(UINT wParam, LONG lParam)
{
	CDC *pDC = (CDC*)wParam;
	CPrintInfo *pInfo = (CPrintInfo*)lParam;
	int tx = pDC->GetDeviceCaps(HORZRES);
	int ty = pDC->GetDeviceCaps(VERTRES);
	int mx = int(tx/20);
	int my = int(ty/12);
	CString temp;
	int nline=0;
	int lineNum;
	if(tx > ty) lineNum = 30;
	else lineNum = 50;
	int lgab = int((ty-2*my)/lineNum);

	TEXTMETRIC tm;
	pDC->GetTextMetrics(&tm);
	int wi = (int)(tm.tmAveCharWidth*1);
	int hi = (int)(tm.tmHeight*1);

	CFont  lfont, sfont;
	CFont* oldfont;
	lfont.CreateFont(int(hi*1.1), int(wi*1.1), 0, 0, FW_BOLD,0,TRUE,0,DEFAULT_CHARSET,2,
						CLIP_DEFAULT_PRECIS, DEFAULT_QUALITY,
						FF_SCRIPT, sc.printFontName); //
	wi = (int)(tm.tmAveCharWidth*0.9);
	hi = (int)(tm.tmHeight*0.9);
	sfont.CreateFont(hi, wi, 0, 0, FW_MEDIUM,0,FALSE,0,DEFAULT_CHARSET,2,
						CLIP_DEFAULT_PRECIS, DEFAULT_QUALITY,
						FF_SCRIPT, sc.printFontName);

	//제목 인쇄
	oldfont = (CFont*)pDC->SelectObject(&lfont);
	CRect rect(mx, my-lgab, tx-mx, my);
	pDC->DrawText("어 이그 단말기 정본데", &rect, DT_CENTER | DT_SINGLELINE | DT_BOTTOM);
	pDC->SelectObject(&sfont);
	//검색날짜 인쇄
	CString title;
	title.Format("[%s: ", TDS_PERIOD);

	//페이지번호 인쇄
	temp.Format("%d / %d", pInfo->m_nCurPage, m_nMaxPage);
	rect.SetRect(0, my+(lineNum+2)*lgab,tx,my+(lineNum+3)*lgab);
	pDC->DrawText(temp, &rect, DT_CENTER | DT_SINGLELINE | DT_BOTTOM);
	
	pDC->SelectObject(oldfont);
	lfont.DeleteObject();
	sfont.DeleteObject();
}

void CViewTerminal::UserEndPrint(UINT wParam, LONG lParam)
{
	CDC *pDC = (CDC*)wParam;
	CPrintInfo *pInfo = (CPrintInfo*)lParam;

	// 프린팅 폰트 삭제

}
void CViewTerminal::UserClosePrint(UINT wParam, LONG lParam)
{
	m_bPrintPreview = false;
}

bool CViewTerminal::GetTerminalName(long id, CString& strName)
{
	CString	strID = Val2Str(id, sc.tidCipher);

	int nCount = m_lclist.GetItemCount();
	for(int nItem = 0; nItem < nCount; nItem++)
	{
		if(strID == m_lclist.GetItemText(nItem, TNL_ID))
		{
			strName = m_lclist.GetItemText(nItem, TNL_NAME);
			return true;
		}
	}
	strName = "";
	return false;
}

void CViewTerminal::OnChangeEditFind() 
{
	((CMainFrame*)AfxGetMainWnd())->m_wndStatusBar.SetWindowText(theApp.multiLang->GetTextItem(TDS_FIND_INPUT));
	return;
}

void CViewTerminal::OnSetfocusEditFind() 
{
	// TODO: Add your control notification handler code here
	CString str;
	((CEdit*)GetDlgItem(IDC_EDIT_FIND))->GetWindowText(str);
	if(str == theApp.multiLang->GetTextItem(TDS_INPUT_ID_OR_NAME)) ((CEdit*)GetDlgItem(IDC_EDIT_FIND))->SetWindowText("");
}

bool CViewTerminal::FindListItem(long baseIndex, bool fDirection)
{
	CString strFindKey;
	GetDlgItem(IDC_EDIT_FIND)->GetWindowText(strFindKey);
	if(strFindKey.GetLength() == 0) return true;
	strFindKey.MakeLower();

	int nFindColumn = TNL_NAME; // ID/이름 까지만 검색
	int nFindIdx = -1;
	int nCount = m_lclist.GetItemCount();
	CString strColumn;

	int i;
	if(fDirection) // 순방향
	{
		for(i = baseIndex; i < nCount; i ++)
		{
			for(int col = 1; col <= nFindColumn; col++)
			{
				strColumn = m_lclist.GetItemText(i, col);
				strColumn.MakeLower();
				if(strColumn.Find(strFindKey) >= 0)
				{
					nFindIdx = i;
					break;
				}
			}
			if(nFindIdx >= 0) break;
		}
	}
	else // 역방향
	{
		for(i = baseIndex; i >= 0; i --)
		{
			for(int col = 1; col <= nFindColumn; col++)
			{
				strColumn = m_lclist.GetItemText(i, col);
				strColumn.MakeLower();
				if(strColumn.Find(strFindKey) >= 0)
				{
					nFindIdx = i;
					break;
				}
			}
			if(nFindIdx >= 0) break;
		}
	}

	// 선택모두 해제
	for(i = 0; i< nCount; i++)
	{
		m_lclist.SetItemState(i, 0, LVIS_FOCUSED);
		m_lclist.SetItemState(i, 0, LVIS_SELECTED);
	}

	if(nFindIdx >= 0) // 찾는 Item이 존재함
	{
		// 해당것만 선택
		m_lclist.EnsureVisible(nFindIdx, TRUE);
		m_lclist.SetItemState(nFindIdx, LVIS_SELECTED, LVIS_SELECTED);
		m_lclist.SetItemState(nFindIdx, LVIS_FOCUSED, LVIS_FOCUSED);
		m_lclist.SetSelectionMark(nFindIdx);

		m_lclist.SetFocus();
		((CMainFrame*)AfxGetMainWnd())->m_wndStatusBar.SetWindowText(theApp.multiLang->GetTextItem(TDS_FIND_CONTINUE));
	}
	else // 찾는 Item없음
	{
		((CMainFrame*)AfxGetMainWnd())->m_wndStatusBar.SetWindowText(theApp.multiLang->GetTextItem(TDS_FIND_NOMORE));
	}
	return true;
}

BOOL CViewTerminal::PreTranslateMessage(MSG* pMsg) 
{
	// TODO: Add your specialized code here and/or call the base class
	if(pMsg->message == WM_KEYDOWN)
	{
		if(pMsg->wParam == VK_F3)
		{
			long nSelectedItem;
			long nBaseIndex;
			BYTE  downShift = HIBYTE(GetKeyState(VK_SHIFT));
			if(downShift == 0) //  Key Up ==> 순방향
			{
				nSelectedItem = m_lclist.GetFirstSelectedItem(false); // 역방향 최초 선택 Item
				if(nSelectedItem < 0) nBaseIndex = 0; // 처음부터
				else nBaseIndex = nSelectedItem + 1; // 마지막 선택 다음부터
				FindListItem(nBaseIndex, true);	// 마지막 선택 이후부터 순방향 찾음
			}
			else // Key Down ==> 역방향
			{
				nSelectedItem = m_lclist.GetFirstSelectedItem(true); // 순방향 최초 선택 Item
				if(nSelectedItem < 0) nBaseIndex = m_lclist.GetItemCount()-1; // 마지막 부터
				else nBaseIndex = nSelectedItem - 1; // 처음의 이전부터
				nSelectedItem = FindListItem(nBaseIndex, false); // 처음 선택 이전으로 역방향 찾음
			}
		}
		else if(pMsg->wParam == VK_RETURN)
		{
			if(pMsg->hwnd == GetDlgItem(IDC_EDIT_FIND)->m_hWnd)
			{
				FindListItem(0, true);	// 무조건 처음부터 순방향 찾음
				return FALSE;
			}
			else if(pMsg->hwnd == m_lclist.m_hWnd)
			{
				int nItem = m_lclist.GetNextItem(-1, LVNI_SELECTED);
				if(nItem != -1)
				{
					CInfoTerminalDlg	dlg;
					dlg.d_id = atol(m_lclist.GetItemText(nItem, 1));
					dlg.procType = JOB_PROC_MODIFY;
					dlg.DoModal();
					return TRUE;
				}
			}
		}
		else
		{
			if(pMsg->hwnd == m_lclist.m_hWnd)
			{

				if( (pMsg->wParam >= 0x30 && pMsg->wParam <= 0x5A) ||	// 아스키는 전환
					(pMsg->wParam == VK_PROCESSKEY)	||					// 한글키 전환
					(pMsg->wParam >= VK_KANA && pMsg->wParam <= VK_KANJI)) // 외국키 전환(정확환지는 잘 모르겠음)
				{
					((CEdit*)GetDlgItem(IDC_EDIT_FIND))->SetWindowText("");
					((CEdit*)GetDlgItem(IDC_EDIT_FIND))->SetFocus();
					pMsg->hwnd = GetDlgItem(IDC_EDIT_FIND)->m_hWnd; // Edit로 메세지 전환시킴
				}
			}
		}
	}
	return CFormView::PreTranslateMessage(pMsg);
}

