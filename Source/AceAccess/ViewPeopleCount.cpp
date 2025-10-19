// ViewPeopleCount.cpp : implementation file
//

#ifdef _PEOPLE_COUNT

#include "stdafx.h"
#include APP_HEADER_FILE
#include "PreDef.h"
#include "ViewTerminal.h"
#include "../../Inc/PeopleCountDefine.h"
#include "ViewPeopleCount.h"
#include "MainFrm.h"
#include "ViewTerminal.h"
#include "ViewMonitor.h"
#include "SetPeriodDlg.h"
#include "../Common/UCSocketClient/UCSocketClient.h"
#include "../Common/UCMultiLang/UCMultiLang.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif


long			g_nZoneCol[MAX_ZONE_NUMBER];
long			g_nZoneCount;
extern CTime	g_StartDate;
extern CTime	g_EndDate;

extern System_Config	sc;


/////////////////////////////////////////////////////////////////////////////
// CViewPeopleCount

IMPLEMENT_DYNCREATE(CViewPeopleCount, CFormView)

CViewPeopleCount::CViewPeopleCount()
	: CFormView(CViewPeopleCount::IDD)
{
	//{{AFX_DATA_INIT(CViewPeopleCount)
	//}}AFX_DATA_INIT
	m_ctlmsg = &((CMainFrame*)AfxGetMainWnd())->m_wndStatusBar;
	m_nColumnNum = 0;
	after_initial = false;

}

CViewPeopleCount::~CViewPeopleCount()
{
}

void CViewPeopleCount::DoDataExchange(CDataExchange* pDX)
{
	CFormView::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CViewPeopleCount)
	DDX_Control(pDX, IDC_CALENDAR, m_ctlCalendar);
	DDX_Control(pDX, IDC_BT_DATE, m_btnDate);
	DDX_Control(pDX, IDC_LC_TERMINAL, m_lcterminal);
	DDX_Control(pDX, IDC_BT_APPLY, m_btnApply);
	DDX_Control(pDX, IDC_ST_VIEW_TITLE, m_stViewTitle);
	DDX_Control(pDX, IDC_TAB, m_tabCtrl);
	//}}AFX_DATA_MAP
}

BEGIN_MESSAGE_MAP(CViewPeopleCount, CFormView)
	//{{AFX_MSG_MAP(CViewPeopleCount)
	ON_MESSAGE(UM_SOCKET_RECEIVE, OnSocketReceive)
	ON_WM_DESTROY()
	ON_WM_SIZE()
	ON_COMMAND(ID_FILE_PRINT, OnFilePrint)
	ON_BN_CLICKED(IDC_BT_APPLY, OnBtApply)
	ON_NOTIFY(NM_CLICK, IDC_LC_TERMINAL, OnClickLcBranch)
	ON_BN_CLICKED(IDC_BT_DATE, OnBtChangeDate)
	ON_NOTIFY(MCN_SELCHANGE, IDC_CALENDAR, OnSelchangeCalendar)
	ON_NOTIFY(MCN_SELECT, IDC_CALENDAR, OnSelectCalendar)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CViewPeopleCount diagnostics

#ifdef _DEBUG
void CViewPeopleCount::AssertValid() const
{
	CFormView::AssertValid();
}

void CViewPeopleCount::Dump(CDumpContext& dc) const
{
	CFormView::Dump(dc);
}
#endif //_DEBUG


void CViewPeopleCount::RefreshControls()
{
	// View Text 변경
	m_stViewTitle.SetText(theApp.multiLang->GetTextItem(TDS_PEOPLECOUNT))
		.SetFontSize(16).SetFontBold(true);
	
	GetDlgItem(IDC_ST_TERMINAL)->SetWindowText(theApp.multiLang->GetTextItem(TDS_BRANCH_INFO));
	GetDlgItem(IDC_BT_APPLY)->SetWindowText(theApp.multiLang->GetTextItem(TDM_APPLY));

}

void CViewPeopleCount::ResetColumn_Zone()
{
	for(int i = m_nColumnNum; i > 3; i --)
	{
		m_lcterminal.DeleteColumn(m_nColumnNum-1);
		m_nColumnNum --;
	}

	memset(g_nZoneCol, 0, sizeof(g_nZoneCol));
	g_nZoneCount = 0;

	///*LHJ
	DWORD	dwLen, dwError;

	CString strQuery;
	strQuery.Format("where L_Zone > 0 and L_Zone <= %d order by L_Zone", MAX_ZONE_NUMBER);
	dwError = theApp.udb.dbFetchRead("iZoneInfo", 2, strQuery,
		"L_Zone", COL_LONG, &d_zone, sizeof LONG, &dwLen,
		"C_Name", COL_VCHAR, d_name, sizeof d_name, &dwLen);

	if(RSP_OK == dwError)
	{
		while(theApp.udb.dbFetchGet() == RSP_OK)
		{
			if(g_nZoneCol[d_zone-1] == 0)
			{
				g_nZoneCol[d_zone-1] = m_nColumnNum + g_nZoneCount;
				CString strZoneName;
				strZoneName.Format("Zone%d IN/OUT/REMAIN", d_zone);
				m_lcterminal.InsertColumn(m_nColumnNum + g_nZoneCount++, strZoneName, LVCFMT_CENTER, 150); // Zone
				
				//CHART_BRANCH_INFO* pBranchInfo = (CHART_BRANCH_INFO*) m_lcterminal.GetItemData(0);
			}
		}
		m_nColumnNum += g_nZoneCount;
	}
	theApp.udb.dbFetchEnd();
}

//매장정보 리스트컬럼 리셋
void CViewPeopleCount::ResetColumn_Terminal()
{
	// 모든 컬럼 삭제
	for(int i = 0; i < m_nColumnNum; i ++)
	{
		m_lcterminal.DeleteColumn(0);
	}

	m_nColumnNum = 0;

	m_lcterminal.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT | LVS_EX_CHECKBOXES);
	m_lcterminal.InsertColumn(m_nColumnNum++, theApp.multiLang->GetTextItem(TDS_MARK_ALLCANCEL), LVCFMT_LEFT); // Check Column
	m_lcterminal.InsertColumn(m_nColumnNum++, theApp.multiLang->GetTextItem(TDS_ID), LVCFMT_LEFT);
	m_lcterminal.InsertColumn(m_nColumnNum++, theApp.multiLang->GetTextItem(TDS_NAME), LVCFMT_LEFT);

	m_lcterminal.SetColumnWidth(0, 25);
	m_lcterminal.SetColumnWidth(1, 50);
	m_lcterminal.SetColumnWidth(2, 100);

	// 줄 간격 조정
	CImageList m_image1;
	m_image1.Create(1,16,ILC_COLORDDB,1,0); 
	m_lcterminal.SetImageList(&m_image1,LVSIL_SMALL); 

	ResetColumn_Zone();


	InitializeData(); 
	InitializeListData();
}

/////////////////////////////////////////////////////////////////////////////
// CViewPeopleCount message handlers

void CViewPeopleCount::OnInitialUpdate() 
{
	CFormView::OnInitialUpdate();

	return;


	// TODO: Add your specialized code here and/or call the base class
	m_BaseDate = CTime::GetCurrentTime();
	
	RefreshControls();
	
	//if(sc.logon.uid == 0)
	if(sc.logon.auth.mgrScope == 2 || sc.logon.auth.mgrScope == 1) //전체
	{
		m_tabCtrl.InsertItem(TAB_REALTIME_CHART, theApp.multiLang->GetTextItem(TDS_REALTIME_CHART));
		m_tabCtrl.InsertItem(TAB_VISITOR_TREND, theApp.multiLang->GetTextItem(TDS_VISITOR_TREND));
		m_tabCtrl.InsertItem(TAB_ANNUAL_TREND, theApp.multiLang->GetTextItem(TDS_ANNUAL_TREND));
		m_tabCtrl.InsertItem(TAB_ANNUAL_COMPARISON, theApp.multiLang->GetTextItem(TDS_ANNUAL_COMPARISON));
		m_tabCtrl.InsertItem(TAB_BRANCH_COMPARISON, theApp.multiLang->GetTextItem(TDS_BRANCH_COMPARISON));
		m_tabCtrl.InsertItem(TAB_SUMMARY_CHART, theApp.multiLang->GetTextItem(TDS_SUMMARY_CHART));
		m_tabCtrl.InsertItem(TAB_PERIOD_SUMMARY_CHART, theApp.multiLang->GetTextItem(TDS_PEROID_SUMMARY_CHART));
		m_tabCtrl.InsertItem(TAB_RAW_DATA, theApp.multiLang->GetTextItem(TDS_RAW_DATA));
		m_tabCtrl.InsertItem(TAB_ROI,theApp.multiLang->GetTextItem(TDS_PEOPLECOUNT_ROI));// _T("ROI"));
	}
	else
	{
		m_tabCtrl.InsertItem(TAB_REALTIME_CHART, theApp.multiLang->GetTextItem(TDS_REALTIME_CHART));
		m_tabCtrl.InsertItem(TAB_VISITOR_TREND, theApp.multiLang->GetTextItem(TDS_VISITOR_TREND));
		m_tabCtrl.InsertItem(TAB_ANNUAL_TREND, theApp.multiLang->GetTextItem(TDS_ANNUAL_TREND));
	}
	
	m_tabCtrl.Init();

	DWORD dwFlags = 0;
	dwFlags |= ETC_FLAT;
	dwFlags |= ETC_COLOR;
	dwFlags |= ETC_SELECTION;
	
	m_tabCtrl.SetBkgndColor(BACKCOLOR);
	m_tabCtrl.EnableDraw(BTC_NONE); 
	m_tabCtrl.EnableCustomLook(TRUE, dwFlags);
	m_tabCtrl.Invalidate();

	after_initial = true;
	theApp.pSocket->RegisterWnd(this->m_hWnd);

	ResetColumn_Terminal();
	//if(!LoadListColumnWidth(m_lcterminal, "PeopleCount Terminal")) ResetColumn_Terminal();

	after_initial = 1;
}

void CViewPeopleCount::OnDestroy() 
{
	CFormView::OnDestroy();
	
	// TODO: Add your message handler code here0
	theApp.pSocket->UnRegisterWnd(this->m_hWnd);
	//SaveListColumnWidth(m_lcterminal, "PeopleCount Terminal");
//	m_pGraphData->RemoveAllData();
//	delete m_pGraphData;
	
	for(int i = 0; i < m_lcterminal.GetItemCount(); i ++)
	{
		CHART_BRANCH_INFO* pBranchInfo = (CHART_BRANCH_INFO*)m_lcterminal.GetItemData(i);
		if(pBranchInfo)
		{
			delete pBranchInfo;
		}
	}
}

void CViewPeopleCount::InitializeData()
{
	m_lcterminal.DeleteAllItems();
	
	long	count = 0;
	stCodeName *pCN = NULL;
	POSITION	pos;
	for(pos=sc.listOffice.GetHeadPosition(); pos != NULL; )
	{
		pCN = (stCodeName*)sc.listOffice.GetAt(pos);
		if(pCN)
		{
			if(strcmp(pCN->code, NONE_DEFINED)==0)
			{
				sc.listOffice.GetNext(pos);
				continue;
			}
			if(sc.logon.uid==0 || IsAbleBranch(pCN->code))
			{
				m_lcterminal.InsertItem(count, "");
				m_lcterminal.SetItemText(count, 1, pCN->code);
				m_lcterminal.SetItemText(count, 2, pCN->name);
				count++;
			}
		}
		sc.listOffice.GetNext(pos);
	}


	/*  2013-02-25 이전 코드 by kyc
	DWORD	dwLen, dwError;
	char	d_Office[SIZE_OFFICE_CODE+1]={0,};
	char	d_Name[SIZE_NAME+1]={0,};
	int		nCount = 0;
	CString colName;
	
	CString str;

	if(sc.logon.auth.mgrScope == 2) //전체
	{
		str.Format("where C_Code <> '%s'", NONE_DEFINED); // 조건 없음
	}
	else //사업장 ==> 소속 사업장 단말기만 가능
	{
		//str.Format("where C_Office = '****' or C_Office = '%s'", sc.logon.cOffice);
		str.Format("where C_Code = '%s'", sc.logon.cOffice);
	}

	dwError = theApp.udb.dbFetchRead("cOffice", 2, str,
		"C_Code", COL_VCHAR, d_Office, sizeof d_Office, &dwLen,
		"C_Name", COL_VCHAR, d_Name, sizeof d_Name, &dwLen);

	if(RSP_OK == dwError)
	{
		while(theApp.udb.dbFetchGet() == RSP_OK)
		{
			if(strcmp(d_Office, NONE_DEFINED) != 0)
			{
				if(!IsAbleBranch(d_Office))
					continue;
				m_lcterminal.InsertItem(nCount, "");
				m_lcterminal.SetItemText(nCount, 1, d_Office);
				m_lcterminal.SetItemText(nCount, 2, d_Name);					
			}
			
			nCount ++;
		}
	}
	theApp.udb.dbFetchEnd();
*/




/*
	CListCtrlView* pListView = &((CViewTerminal*)theApp.pChildView[VIEW_TERMINAL])->m_lclist;
	
	char	tFormat[30];
	sprintf(tFormat, "%%0%dd", sc.tidCipher);
	
	for(int i = 0; i < m_lcterminal.GetItemCount(); i ++)
	{
		char szTerminalID[SIZE_TERMINALIDSTR+1]={0};
		sprintf(szTerminalID, tFormat, atoi(m_lcterminal.GetItemText(i, 1)));
		m_lcterminal.InsertItem(i, "");
		m_lcterminal.SetItemText(i, 1, szTerminalID);
		m_lcterminal.SetItemText(i, 2, m_lcterminal.GetItemText(i, 2));
	}

	int nCount = ((CViewMonitor*)theApp.pChildView[VIEW_MONITOR])->m_lcterminal.GetItemCount();
	for(i = 0; i < nCount; i ++)
	{
		//char szIdName[SIZE_STRID+SIZE_NAME+1]={0,};
		char szStatus[20]={0,};
		//((CViewTerminal*)theApp.pChildView[VIEW_MONITOR])->m_lcterminal.GetItemText(i, 0, szIdName, sizeof(szIdName));
		((CViewMonitor*)theApp.pChildView[VIEW_MONITOR])->m_lcterminal.GetItemText(i, 1, szStatus, sizeof(szStatus));
		if(strcmp(szStatus, theApp.multiLang->GetTextItem(TDS_DISCONNECT)) != 0)
			m_lcterminal.SetCheck(i);
	}*/

	/*
	CString str;
	str = _T("");
	BYTE retVal = theApp.udb.dbFetchRead("tTerminal", 2, str,
		"L_Id", COL_LONG, &d_id, sizeof d_id, &l_id,
		"C_Name", COL_VCHAR, d_name, sizeof d_name, &l_name);	

	int nItem = 0;

	while(retVal == RSP_OK)
	{
		retVal = theApp.udb.dbFetchGet();
		if(retVal == RSP_OK)
		{
			m_lcterminal.InsertItem(nItem, ""); // Check Mark
			m_lcterminal.SetItemText(nItem, 1, Val2Str(d_id, sc.tidCipher));
			m_lcterminal.SetItemText(nItem, 2, d_name);
		}
	}

	if(retVal == RSP_ERROR)
	{
		theApp.udb.ErrorMessage("[FR:tTerminal] Fail to get Terminal List.!!!");
	}

	theApp.udb.dbFetchEnd();
	*/
	m_lcterminal.SortTextItems(1, TRUE);
}

void CViewPeopleCount::InitializeListData()
{
	/*
	for(int i = 0; i < m_lcterminal.GetItemCount(); i ++)
	{
		CHART_BRANCH_INFO* pBranchInfo = (CHART_BRANCH_INFO*)m_lcterminal.GetItemData(i);

		if(pBranchInfo)
		{
			delete pBranchInfo;
			m_lcterminal.SetItemData(i, (DWORD)NULL);
		}
	}
	*/

	CUDBClient	udb2;
	if(udb2.svrConnect(sc.udbServerIP, sc.udbServerPort) != RSP_OK)
	{
		udb2.ErrorMessage("[C:UDB2] Fail to connect UDB_Server");
		return;
	}
	if(udb2.dbConnect(theApp.dbMainInfo.OdbcName, theApp.dbMainInfo.LogonID, theApp.dbMainInfo.LogonPW) != RSP_OK)
	{
		udb2.ErrorMessage("[C:UDB2] Fail to connect UNIS_Database");
		udb2.svrDisconnect();
		return;
	}

	for(int i = 0; i < m_lcterminal.GetItemCount(); i ++)
	{
		CString strText;
		m_lcterminal.GetItemText(i, 2, strText.GetBuffer(0), 100);
		CHART_BRANCH_INFO* pBranchInfo = (CHART_BRANCH_INFO*)m_lcterminal.GetItemData(i);
		if(pBranchInfo == NULL)
		{
			//CGraphSeries* pSeriesData = (CGraphSeries*)pBranchInfo->pSeriesData;
			CHART_BRANCH_INFO* pBranchInfo = new CHART_BRANCH_INFO;
			memset(pBranchInfo, 0, sizeof(CHART_BRANCH_INFO));
			// 사업장에 포함되는 단말기를 찿는다.
			long nTerminal = 0;
			
			CString strQuery;
			CString strCode;
			strCode  = m_lcterminal.GetItemText(i, 1);
			strQuery.Format("where C_Office='%s' order by L_Id", strCode);
			BYTE retVal = theApp.udb.dbFetchRead("tTerminal", 1, strQuery,
				"L_Id", COL_LONG, &d_id, sizeof(LONG), &l_id);	

			while(retVal == RSP_OK)
			{
				retVal = theApp.udb.dbFetchGet();
				if(retVal == RSP_OK)
				{
					sprintf(pBranchInfo->Terminal[nTerminal].BranchCode, "%s", strCode);

					// Zone ID 및 이름을 얻는다.
					CString strQuery;
					strQuery.Format("where L_TID = %d", d_id);
					BYTE retVal2 = udb2.dbFetchRead("iZoneInfo", 3, strQuery,
						"L_Index", COL_LONG, &d_index, sizeof LONG, &l_index,
						"L_Zone", COL_LONG, &d_zone, sizeof LONG, &l_zone,
						"C_Name", COL_VCHAR, d_zonename, sizeof d_zonename, &l_zonename);

					int nIndex = 0;
					while(retVal2 == RSP_OK)
					{
						retVal2 = udb2.dbFetchGet();
						if(retVal2 == RSP_OK)
						{
							CString strZone;
							pBranchInfo->Terminal[nTerminal].ZoneID[nIndex] = d_zone;

							sprintf(pBranchInfo->Terminal[nTerminal].ZoneName[nIndex], "%s", d_zonename);


							nIndex ++;
						}
					}
					udb2.dbFetchEnd();
					
					pBranchInfo->Terminal[nTerminal].TerminalID = d_id;

					nTerminal ++;
				}
			}
			theApp.udb.dbFetchEnd();

			pBranchInfo->nTerminalNum = nTerminal;
			GetWorkingTimeWithBranchCode(strCode, &pBranchInfo->WorkTime);
			m_lcterminal.SetItemData(i, (DWORD)pBranchInfo);
		}
	}

	udb2.dbDisconnect();
	udb2.svrDisconnect();

}

void CViewPeopleCount::OnSize(UINT nType, int cx, int cy) 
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

		// Tab Control 위치
		m_tabCtrl.GetWindowRect(&rcControl);
		ScreenToClient(&rcControl);
		//m_tabCtrl.MoveWindow(rcControl.left, rcControl.top, rcClient.right-rcClient.left-rcControl.left-10, rcClient.bottom - rcClient.top - rcControl.top - 10);
		m_tabCtrl.MoveWindow(rcControl.left, rcControl.top, rcClient.right-rcClient.left-rcControl.left-10, rcClient.bottom - 260);

		// Terminal list 위치
		m_lcterminal.GetWindowRect(&rcControl);
		ScreenToClient(&rcControl);
		//m_lcterminal.MoveWindow(10, rcClient.bottom - 200, rcClient.right- 20, 200 - 10);
		m_lcterminal.MoveWindow(rcControl.left, rcClient.bottom - 200, rcClient.right- 250, 200 - 10);
		GetDlgItem(IDC_ST_TERMINAL)->MoveWindow(10, rcClient.bottom - 200 - 15, 150, 15);


		// Calendar
		m_ctlCalendar.GetWindowRect(&rcControl);
		ScreenToClient(&rcControl);
		m_ctlCalendar.MoveWindow(rcClient.right-rcClient.left-(rcControl.right-rcControl.left)-10,
			rcClient.bottom - 200,
			250 - 20,
			200 - 10);//rcClient.bottom - 200, rcClient.right- 20, 200 - 10);

		m_btnApply.GetWindowRect(&rcControl);
		ScreenToClient(&rcControl);
		m_btnApply.MoveWindow(rcClient.right-rcClient.left-(rcControl.right-rcControl.left)-10, 
			rcClient.bottom - 200 - (rcControl.bottom-rcControl.top) + 1, 
			rcControl.right-rcControl.left, rcControl.bottom-rcControl.top);
		
		m_btnDate.GetWindowRect(&rcControl);
		ScreenToClient(&rcControl);
		m_btnDate.MoveWindow(rcClient.right-rcClient.left-(rcControl.right-rcControl.left)*2-10, 
			rcClient.bottom - 200 - (rcControl.bottom-rcControl.top) + 1, 
			rcControl.right-rcControl.left, rcControl.bottom-rcControl.top);
		
	}
}

void CViewPeopleCount::OnBeginPrinting(CDC* pDC, CPrintInfo* pInfo) 
{
	// TODO: Add your specialized code here and/or call the base class
	
	CFormView::OnBeginPrinting(pDC, pInfo);
}

void CViewPeopleCount::OnEndPrinting(CDC* pDC, CPrintInfo* pInfo) 
{
	// TODO: Add your specialized code here and/or call the base class
	
	CFormView::OnEndPrinting(pDC, pInfo);
}

BOOL CViewPeopleCount::OnPreparePrinting(CPrintInfo* pInfo) 
{
	// TODO: call DoPreparePrinting to invoke the Print dialog box
	
	return CFormView::OnPreparePrinting(pInfo);
}

void CViewPeopleCount::OnPrint(CDC* pDC, CPrintInfo* pInfo) 
{
	// TODO: Add your specialized code here and/or call the base class
	
	CFormView::OnPrint(pDC, pInfo);
}

void CViewPeopleCount::OnFilePrint() 
{
	switch(m_tabCtrl.m_tabCurrent)
	{
		case TAB_VISITOR_TREND: // Visitor Trend
			((CPeopleCountTab2*)(m_tabCtrl.m_tabPages[m_tabCtrl.m_tabCurrent]))->OnPrintProcess();
			break;
		case TAB_ANNUAL_TREND: // Annual Trend
			((CPeopleCountTab3*)(m_tabCtrl.m_tabPages[m_tabCtrl.m_tabCurrent]))->OnPrintProcess();
			break;		
		case TAB_ANNUAL_COMPARISON:
			((CPeopleCountTab6*)(m_tabCtrl.m_tabPages[m_tabCtrl.m_tabCurrent]))->OnPrintProcess();
			break;
		case TAB_BRANCH_COMPARISON: // Branch Comparison
			((CPeopleCountTab4*)(m_tabCtrl.m_tabPages[m_tabCtrl.m_tabCurrent]))->OnPrintProcess();
			break;
		case TAB_SUMMARY_CHART: // Summary Chart
			((CPeopleCountTab5*)(m_tabCtrl.m_tabPages[m_tabCtrl.m_tabCurrent]))->OnPrintProcess();
			break;
		case TAB_PERIOD_SUMMARY_CHART:
			((CPeopleCountTab7*)(m_tabCtrl.m_tabPages[m_tabCtrl.m_tabCurrent]))->OnPrintProcess();
			break;
		case TAB_RAW_DATA: // Raw Data
			((CPeopleCountTab9*)(m_tabCtrl.m_tabPages[m_tabCtrl.m_tabCurrent]))->OnPrintProcess();
			break;	
		case TAB_ROI:
			((CPeopleCountTab_ROI*)(m_tabCtrl.m_tabPages[m_tabCtrl.m_tabCurrent]))->OnPrintProcess();
			break;
	}

}

void CViewPeopleCount::RefreshTabData(int Index)
{
	switch(Index)
	{
		case TAB_REALTIME_CHART:
			((CPeopleCountTab1*)(m_tabCtrl.m_tabPages[Index]))->RefreshChart();
			break;
		case TAB_VISITOR_TREND:
			((CPeopleCountTab2*)(m_tabCtrl.m_tabPages[Index]))->RefreshChart();
			break;
		case TAB_ANNUAL_TREND:
			((CPeopleCountTab3*)(m_tabCtrl.m_tabPages[Index]))->RefreshChart();
			break;
	}
}

void CViewPeopleCount::OnBtApply() 
{
	// TODO: Add your control notification handler code here
	HWND hWait = CreateDialog(AfxGetInstanceHandle(), MAKEINTRESOURCE(IDD_PLEASEWAIT), this->m_hWnd, dlgProc);
	m_btnApply.EnableWindow(FALSE);

	switch(m_tabCtrl.m_tabCurrent)
	{
		case TAB_REALTIME_CHART:	
			m_tabCtrl.m_tab1->ResetGraph(&m_lcterminal);
			break;
		case TAB_BRANCH_COMPARISON:
			m_tabCtrl.m_tab4->Process(&m_lcterminal, &m_BaseDate);		
			break;	
		case TAB_RAW_DATA:
			m_tabCtrl.m_tab9->Process(&m_lcterminal, &m_BaseDate);		
			break;		
		case TAB_ROI:					
			m_tabCtrl.m_tab_roi->LoadAllZoneImageFromIBox();
			Sleep(5000);
			break;
	}

	m_btnApply.EnableWindow(TRUE);
	if(hWait) ::EndDialog(hWait, TRUE);
}


LRESULT CViewPeopleCount::OnSocketReceive(BYTE* rcvBuf, long rcvLen)
{
	if (rcvLen < LEN_HEADER) return 0L;

	BYTE	recvData[SOCKET_BUFFSIZE];
	int		recvLen=0;

	recvLen = rcvLen;
	memcpy(recvData, (void*)rcvBuf, rcvLen);

	PACKET_HEADER ph;
	memcpy(&ph, (BYTE*)rcvBuf, LEN_HEADER);

	switch(ph.Command)
	{
		case CMD_NOTIFY_PEOPLE_COUNT:
		{
			memcpy(&ph, recvData, BLOCKHEADSIZE);
			if(ph.ExtraDataLen == sizeof(PEOPLE_COUNT))
			{
				PEOPLE_COUNT PeopleCount; memset(&PeopleCount, 0, sizeof(PEOPLE_COUNT));
				memcpy(&PeopleCount, &rcvBuf[BLOCKHEADSIZE], sizeof(PEOPLE_COUNT));

				
				m_tabCtrl.m_tab1->ResetValues(&m_lcterminal, ph.TerminalID, &PeopleCount);								
			}
			else if(ph.Param3[0] == 0xA0) // ROI 
			{				
				if(ph.Param3[1] == 0x00) // 실시간
				{
					pk_hzLog_Data_RT roiLog; memset(&roiLog, 0, sizeof(pk_hzLog_Data_RT));
					memcpy(&roiLog, &rcvBuf[BLOCKHEADSIZE], sizeof(pk_hzLog_Data_RT));
					
					m_tabCtrl.m_tab_roi->ResetValues(ph.TerminalID, &roiLog);
				}
				else if(ph.Param3[1] == 0x01) // 카운트 데이터 새로 고침
				{
					pk_hzLog_Data roiLog; memset(&roiLog, 0, sizeof(pk_hzLog_Data));
					memcpy(&roiLog, &rcvBuf[BLOCKHEADSIZE], sizeof(pk_hzLog_Data));
					
					m_tabCtrl.m_tab_roi->ResetValues(&m_lcterminal, ph.TerminalID, roiLog.channelIndex);
				}
			}
			break;
		}
		default:
			break;
	}
	return 0L;
}

bool CViewPeopleCount::TerminalInfoChanged(TERMINAL_PEOPLE_COUNT_INFO* pTerminalInfo, long ChangedType)
{

	int nItem = m_lcterminal.FindItemWithColumnID(1, pTerminalInfo->BranchCode);
	if(nItem == -1) return false;

	ResetColumn_Zone();

	BOOL bResult = FALSE;
	CHART_BRANCH_INFO* pBranchInfo = (CHART_BRANCH_INFO*)m_lcterminal.GetItemData(nItem);
	if(ChangedType == 0)
	{
		// 추가
		if(pBranchInfo)
		{
			memcpy(&pBranchInfo->Terminal[pBranchInfo->nTerminalNum], pTerminalInfo, sizeof(TERMINAL_PEOPLE_COUNT_INFO));
			pBranchInfo->nTerminalNum ++;
			pBranchInfo->pSeriesData = NULL;
		}
	}
	else if(ChangedType == 1)
	{
		// 수정
		for(int i = 0; i < pBranchInfo->nTerminalNum; i ++)
		{
			if(pBranchInfo->Terminal[i].TerminalID == pTerminalInfo->TerminalID)
			{
				bResult = TRUE;
				if(strncmp(pBranchInfo->Terminal[i].BranchCode, pTerminalInfo->BranchCode, SIZE_CODE4) == 0)
				{
					// 사업장은 변경 없다.
					memcpy(pBranchInfo->Terminal[i].ZoneID, pTerminalInfo->ZoneID, sizeof(pTerminalInfo->ZoneID));
					memcpy(pBranchInfo->Terminal[i].ZoneName, pTerminalInfo->ZoneName, sizeof(pTerminalInfo->ZoneName));
				}
				break;
			}
		}

		if(bResult == FALSE)
		{
			// 사업장 변경됨.
			RefreshBranchInfo(pTerminalInfo->BranchCode);

			for(i = 0; i < m_lcterminal.GetItemCount(); i ++)
			{
				CString strCode = m_lcterminal.GetItemText(i, 1);
				if(strncmp(strCode, pTerminalInfo->BranchCode, SIZE_CODE4) != 0)
				{
					pBranchInfo = (CHART_BRANCH_INFO*)m_lcterminal.GetItemData(i);
					if(pBranchInfo)
					{
						for(int j = 0; j < pBranchInfo->nTerminalNum; j ++)
						{
							if(pBranchInfo->Terminal[j].TerminalID == pTerminalInfo->TerminalID)
							{
								RefreshBranchInfo(pBranchInfo->Terminal[j].BranchCode);
								break;
							}
						}
					}
				}
			}
			m_tabCtrl.m_tab1->ResetGraph(&m_lcterminal);

		}
	}
	else if(ChangedType == 2)
	{
		// 삭제
		RefreshBranchInfo(pTerminalInfo->BranchCode);
		if(pBranchInfo->pSeriesData)
			m_tabCtrl.m_tab1->ResetGraph(&m_lcterminal);
	}
	return TRUE;
}

bool CViewPeopleCount::InsertViewItemWithID(CString strCode, CString strName)
{
	bool bResult = true;
		
	if(sc.logon.uid==0 || IsAbleBranch(strCode))
	{
		m_lcterminal.InsertItem(0, ""); // Check Mark
		m_lcterminal.SetItemText(0, TNL_ID, strCode);
		m_lcterminal.SetItemText(0, TNL_NAME, strName);
		m_lcterminal.SortTextItems(1, TRUE);

		RefreshBranchInfo(strCode);	
	}
	return bResult;
}

/*
bool CViewPeopleCount::InsertViewItemWithID(long id)
{
	return true;

	// 추가된놈 정보 읽어서 올리자
	d_id = id;
	bool bResult = true;
	CString	str;
	str.Format("where L_ID = %d", d_id);
	BYTE retVal = theApp.udb.dbRecordRead("tTerminal", 11, str,
			"C_Name", COL_VCHAR, d_name, sizeof d_name, &l_name,
			"L_FnWork", COL_LONG, &d_fnwork, sizeof d_fnwork, &l_fnwork,
			"L_FnMeal", COL_LONG, &d_fnmeal, sizeof d_fnmeal, &l_fnmeal,
			"L_FnSchool", COL_LONG, &d_fnschool, sizeof d_fnschool, &l_fnschool,
			"L_PASSBACK", COL_LONG, &d_passback, sizeof d_passback, &l_passback,
			"C_Version", COL_VCHAR, d_version, sizeof d_version, &l_version,
			"C_Office", COL_CHAR, d_office, sizeof d_office, &l_office,
			"C_Place", COL_VCHAR, d_place, sizeof d_place, &l_place,
			"C_IPAddr", COL_VCHAR, d_ipaddr, sizeof d_ipaddr, &l_ipaddr,
			"C_AreaIn", COL_CHAR, d_areain, sizeof d_areain, &l_areain,
			"C_AreaOut", COL_CHAR, d_areaout, sizeof d_areaout, &l_areaout);
	if(retVal == RSP_OK)
	{
		m_lcterminal.InsertItem(0, ""); // Check Mark
		m_lcterminal.SetItemText(0, TNL_ID, Val2Str(d_id, sc.tidCipher));
		m_lcterminal.SetItemText(0, TNL_NAME, d_name);
		m_lcterminal.SortTextItems(0, TRUE);
	}
	else
	{
		theApp.udb.ErrorMessage("[R:tTerminal] Fail to Insert Terminal Item.!!!");
		bResult = false;
	}

	m_lcterminal.SortTextItems(1, TRUE);
	return bResult;
}
*/

bool CViewPeopleCount::ModifyViewItemWithID(CString strCode, CString strName)
{
	bool bResult = false;

	int nItem = m_lcterminal.FindItemWithColumnID(1, strCode);

	if(nItem >= 0) // Exist
	{
		m_lcterminal.SetItemText(nItem, TNL_NAME, strName);
		bResult = true;
		RefreshBranchInfo(strCode);
	}
	return bResult;
}

/*
bool CViewPeopleCount::ModifyViewItemWithID(long id)
{
	return true;

	d_id = id;
	bool bResult = true;
	int nItem = m_lcterminal.GetItemWithID(d_id);
	if(nItem < 0) // 없다 ==>추가해
	{
		bResult = InsertViewItemWithID(d_id);
		return bResult;
	}
	// DB읽어서 기존 정보 수정
	CString	str;
	str.Format("where L_ID = %d", d_id);
	BYTE retVal = theApp.udb.dbRecordRead("tTerminal", 11, str,
			"C_Name", COL_VCHAR, d_name, sizeof d_name, &l_name,
			"L_FnWork", COL_LONG, &d_fnwork, sizeof d_fnwork, &l_fnwork,
			"L_FnMeal", COL_LONG, &d_fnmeal, sizeof d_fnmeal, &l_fnmeal,
			"L_FnSchool", COL_LONG, &d_fnschool, sizeof d_fnschool, &l_fnschool,
			"C_Version", COL_VCHAR, d_version, sizeof d_version, &l_version,
			"C_Office", COL_CHAR, d_office, sizeof d_office, &l_office,
			"C_Place", COL_VCHAR, d_place, sizeof d_place, &l_place,
			"L_PASSBACK", COL_LONG, &d_passback, sizeof d_passback, &l_passback,
			"C_IPAddr", COL_VCHAR, d_ipaddr, sizeof d_ipaddr, &l_ipaddr,
			"C_AreaIn", COL_CHAR, d_areain, sizeof d_areain, &l_areain,
			"C_AreaOut", COL_CHAR, d_areaout, sizeof d_areaout, &l_areaout);
	if(retVal == RSP_OK)
	{
		m_lcterminal.SetItemText(nItem, TNL_NAME, d_name);
	}
	else
	{
		theApp.udb.ErrorMessage("[R:tTerminal] Fail to Modify Terminal Item.!!!");
		bResult = false;
	}
	return bResult;
}
*/

bool CViewPeopleCount::DeleteViewItemWithID(CString strCode, CString strName)
{
	bool bResult = false;

	int nItem = m_lcterminal.FindItemWithColumnID(1, strCode);
	if(nItem >= 0) // Exist
	{
		CHART_BRANCH_INFO* pBranchInfo = (CHART_BRANCH_INFO*)m_lcterminal.GetItemData(nItem);
		if(pBranchInfo != NULL)
		{
			delete pBranchInfo; pBranchInfo = NULL;
			m_lcterminal.SetItemData(nItem, NULL);
		}
		m_lcterminal.DeleteItem(nItem);
		m_tabCtrl.m_tab1->m_pGraphData->RemoveSeries(strName);
		bResult = true;
	}
	return bResult;
}

// 리스트 및 관련 정보(지문)만 삭제함. DB실제 삭제는 수행하는 곳에서 행하세요
/*
bool CViewPeopleCount::DeleteViewItemWithID(long id)
{
	return true;
	
	d_id = id;
	int nItem = m_lcterminal.GetItemWithID(d_id);
	if(nItem >= 0)
	{
		CString strTerminal;
		strTerminal = m_lcterminal.GetItemText(nItem, 2);
		m_lcterminal.DeleteItem(nItem);
		m_tabCtrl.m_tab1->m_pGraphData->RemoveSeries(strTerminal);
	}
	return true;
}
*/

void CViewPeopleCount::OnClickLcBranch(NMHDR* pNMHDR, LRESULT* pResult) 
{
	// TODO: Add your control notification handler code here

	int selectedRow, selectedSubItem, nZoneCode=0;
	HWND hWnd1 =  ::GetDlgItem (m_hWnd,IDC_LIST1);
	LPNMITEMACTIVATE temp = (LPNMITEMACTIVATE) pNMHDR;
//	RECT rect;
	//get the row number
	selectedRow = temp->iItem;
	//get the column number
	selectedSubItem = temp->iSubItem;

	if(selectedSubItem > 2 && selectedSubItem < 26)
	{	
		LVCOLUMN lvcol;
		char str[256];
		int nCx= 0;
		memset(str, 0, 256);
		lvcol.mask=LVCF_TEXT|LVCF_WIDTH;
		lvcol.pszText=str;
		lvcol.cchTextMax=256;
		lvcol.cx = nCx;     
		ListView_GetColumn(m_lcterminal,selectedSubItem,&lvcol);

		CString strTemp, strZoneCode;
		strTemp.Format("%s",lvcol.pszText);
		strZoneCode=strTemp.Mid(4,2);
		nZoneCode=atoi(strZoneCode);
	}

	
	NM_LISTVIEW* pNMListView = (NM_LISTVIEW*)pNMHDR;
	
	if(pNMListView->iSubItem == 0) return;

	int nItem = m_lcterminal.GetNextItem(-1, LVNI_SELECTED);
	if(nItem < 0) return;

	HWND hWait = NULL;
	CString strBranchCode = m_lcterminal.GetItemText(nItem, 1);
	CString strBranchName = m_lcterminal.GetItemText(nItem, 2);
	switch(m_tabCtrl.m_tabCurrent)
	{
		case TAB_VISITOR_TREND:
			hWait = CreateDialog(AfxGetInstanceHandle(), MAKEINTRESOURCE(IDD_PLEASEWAIT), this->m_hWnd, dlgProc); m_ctlCalendar.EnableWindow(FALSE);
			m_tabCtrl.m_tab2->Process(strBranchCode, strBranchName);
			break;
		case TAB_ANNUAL_TREND:
			hWait = CreateDialog(AfxGetInstanceHandle(), MAKEINTRESOURCE(IDD_PLEASEWAIT), this->m_hWnd, dlgProc); m_ctlCalendar.EnableWindow(FALSE);
			m_tabCtrl.m_tab3->Process(strBranchCode, strBranchName);
			break;
		case TAB_ANNUAL_COMPARISON:
			hWait = CreateDialog(AfxGetInstanceHandle(), MAKEINTRESOURCE(IDD_PLEASEWAIT), this->m_hWnd, dlgProc); m_ctlCalendar.EnableWindow(FALSE);
			m_tabCtrl.m_tab6->Process(strBranchCode, strBranchName);
			break;
		case TAB_SUMMARY_CHART:
			hWait = CreateDialog(AfxGetInstanceHandle(), MAKEINTRESOURCE(IDD_PLEASEWAIT), this->m_hWnd, dlgProc); m_ctlCalendar.EnableWindow(FALSE);
			m_tabCtrl.m_tab5->Process(&m_lcterminal, strBranchCode, strBranchName);
			break;
		case TAB_PERIOD_SUMMARY_CHART:
		{
			CSetPeriodDlg dlg;
			if(dlg.DoModal() == IDOK)
			{
				hWait = CreateDialog(AfxGetInstanceHandle(), MAKEINTRESOURCE(IDD_PLEASEWAIT), this->m_hWnd, dlgProc); m_ctlCalendar.EnableWindow(FALSE);
				m_tabCtrl.m_tab7->Process(&m_lcterminal, &g_StartDate, &g_EndDate);
				//m_tabCtrl.m_tab7->Process(&m_lcterminal, strBranchCode, strBranchName);
			}
			break;
		}
		case TAB_ROI:
			hWait = CreateDialog(AfxGetInstanceHandle(), MAKEINTRESOURCE(IDD_PLEASEWAIT), this->m_hWnd, dlgProc); m_ctlCalendar.EnableWindow(FALSE);
			m_tabCtrl.m_tab_roi->Process(&m_BaseDate, strBranchCode, nZoneCode);
			break;


	}
	m_ctlCalendar.EnableWindow(TRUE);
	if(hWait) ::EndDialog(hWait, TRUE);

	*pResult = 0;
}

void CViewPeopleCount::OnBtChangeDate() 
{
	// TODO: Add your control notification handler code here
	
}

void CViewPeopleCount::OnSelchangeCalendar(NMHDR* pNMHDR, LRESULT* pResult) 
{
	// TODO: Add your control notification handler code here
	
	*pResult = 0;
}

void CViewPeopleCount::OnSelectCalendar(NMHDR* pNMHDR, LRESULT* pResult) 
{
	// TODO: Add your control notification handler code here
	HWND hWait = CreateDialog(AfxGetInstanceHandle(), MAKEINTRESOURCE(IDD_PLEASEWAIT), this->m_hWnd, dlgProc);
	m_ctlCalendar.EnableWindow(FALSE);

	SYSTEMTIME st;
	m_ctlCalendar.GetCurSel(&st);

	CTime OldDate = m_BaseDate;
	m_BaseDate = CTime(st.wYear, st.wMonth, st.wDay, 0, 0, 0);

//	((CPeopleCountTab2*)(m_tabCtrl.m_tabPages[TAB_VISITOR_TREND]))->RefreshChart();
//	((CPeopleCountTab3*)(m_tabCtrl.m_tabPages[TAB_ANNUAL_TREND]))->RefreshChart();
	
	int nItem = m_lcterminal.GetNextItem(-1, LVNI_SELECTED);
	if(nItem < 0) 
	{
		m_ctlCalendar.EnableWindow(TRUE);
		if(hWait) ::EndDialog(hWait, TRUE);
		return;
	}

	//lhj 탭별 
	switch(m_tabCtrl.m_tabCurrent)
	{
		case TAB_VISITOR_TREND:
			m_tabCtrl.m_tab2->RefreshChart();
			break;
		case TAB_ANNUAL_TREND:
			if(OldDate.GetYear() != m_BaseDate.GetYear())
				m_tabCtrl.m_tab3->RefreshChart();
			break;
		case TAB_SUMMARY_CHART:
			m_tabCtrl.m_tab5->RefreshChart();
			break;
	}

	m_ctlCalendar.EnableWindow(TRUE);
	if(hWait) ::EndDialog(hWait, TRUE);
	
	*pResult = 0;
}

void CViewPeopleCount::RefreshBranchInfo(CString strCode)
{
/*
	int nItem = m_lcterminal.FindItemWithColumnID(1, strCode);

	if(nItem == -1) return;

	CHART_BRANCH_INFO* pBranchInfo = (CHART_BRANCH_INFO*)m_lcterminal.GetItemData(nItem);
	if(pBranchInfo == NULL)
	{
		pBranchInfo = new CHART_BRANCH_INFO;
		m_lcterminal.SetItemData(nItem, (DWORD)pBranchInfo);
	}
	memset(pBranchInfo, 0, sizeof(CHART_BRANCH_INFO));

	CUDBClient	udb2;
	if(udb2.svrConnect(sc.udbServerIP, sc.udbServerPort) != RSP_OK)
	{
		udb2.ErrorMessage("[C:UDB2] Fail to connect UDB_Server");
		return;
	}
	if(udb2.dbConnect(theApp.dbMainInfo.OdbcName, theApp.dbMainInfo.LogonID, theApp.dbMainInfo.LogonPW) != RSP_OK)
	{
		udb2.ErrorMessage("[C:UDB2] Fail to connect UNIS_Database");
		udb2.svrDisconnect();
		return;
	}

	long nTerminal = 0;

	CString strQuery;
	strQuery.Format("where C_Office='%s' order by L_Id", strCode);
	BYTE retVal = theApp.udb.dbFetchRead("tTerminal", 1, strQuery,
		"L_Id", COL_LONG, &d_id, sizeof(LONG), &l_id);	

	while(retVal == RSP_OK)
	{
		retVal = theApp.udb.dbFetchGet();
		if(retVal == RSP_OK)
		{
			sprintf(pBranchInfo->Terminal[nTerminal].BranchCode, "%s", strCode);
			// Zone ID 및 이름을 얻는다.
			CString strQuery;
			strQuery.Format("where L_TID = %d", d_id);
			BYTE retVal2 = udb2.dbFetchRead("iZoneInfo", 3, strQuery,
				"L_Index", COL_LONG, &d_index, sizeof LONG, &l_index,
				"L_Zone", COL_LONG, &d_zone, sizeof LONG, &l_zone,
				"C_Name", COL_VCHAR, d_zonename, sizeof d_zonename, &l_zonename);
			
			int nIndex = 0;
			while(retVal2 == RSP_OK)
			{
				retVal2 = udb2.dbFetchGet();
				if(retVal2 == RSP_OK)
				{
					CString strZone;
					pBranchInfo->Terminal[nTerminal].ZoneID[nIndex] = d_zone;
					sprintf(pBranchInfo->Terminal[nTerminal].ZoneName[nIndex], "%s", d_zonename);

					nIndex ++;
				}
			}
			udb2.dbFetchEnd();
			
			pBranchInfo->Terminal[nTerminal].TerminalID = d_id;

			nTerminal ++;
		}
	}
	theApp.udb.dbFetchEnd();

	GetWorkingTimeWithBranchCode(strCode, &pBranchInfo->WorkTime);
	pBranchInfo->nTerminalNum = nTerminal;

	udb2.dbDisconnect();
	udb2.svrDisconnect();
	*/

	// 2012-08-20 modified by kyc 

	CPtrList terminalList;
	struct stTerminal
	{
		long id;
		char name[30];
	};

	stTerminal* tinfo;
	tinfo=NULL;

	int nItem = m_lcterminal.FindItemWithColumnID(1, strCode);

	if(nItem == -1) return;

	CHART_BRANCH_INFO* pBranchInfo = (CHART_BRANCH_INFO*)m_lcterminal.GetItemData(nItem);
	if(pBranchInfo == NULL)
	{
		pBranchInfo = new CHART_BRANCH_INFO;
		m_lcterminal.SetItemData(nItem, (DWORD)pBranchInfo);
	}
	memset(pBranchInfo, 0, sizeof(CHART_BRANCH_INFO));

	CUDBClient	udb2;
	if(udb2.svrConnect(sc.udbServerIP, sc.udbServerPort) != RSP_OK)
	{
		udb2.ErrorMessage("[C:UDB2] Fail to connect UDB_Server");
		return;
	}
	if(udb2.dbConnect(theApp.dbMainInfo.OdbcName, theApp.dbMainInfo.LogonID, theApp.dbMainInfo.LogonPW) != RSP_OK)
	{
		udb2.ErrorMessage("[C:UDB2] Fail to connect UNIS_Database");
		udb2.svrDisconnect();
		return;
	}

	long nTerminal = 0;

	CString strQuery;
	strQuery.Format("where C_Office='%s' order by L_Id", strCode);
	BYTE retVal = theApp.udb.dbFetchRead("tTerminal", 1, strQuery,
		"L_Id", COL_LONG, &d_id, sizeof(LONG), &l_id);	

	while(retVal == RSP_OK)
	{
		retVal = theApp.udb.dbFetchGet();
		if(retVal == RSP_OK)
		{
			sprintf(pBranchInfo->Terminal[nTerminal].BranchCode, "%s", strCode);

			
			pBranchInfo->Terminal[nTerminal].TerminalID = d_id;

			tinfo = (stTerminal*)malloc(sizeof tinfo);
			ZeroMemory(tinfo, sizeof stTerminal);

			tinfo->id=d_id;
			terminalList.AddTail(tinfo);
			nTerminal ++;
		}
	}
	theApp.udb.dbFetchEnd();


			// Zone ID 및 이름을 얻는다.
			tinfo=NULL;

		POSITION pos = terminalList.GetHeadPosition();
		for (int cnt = 0; cnt < terminalList.GetCount(); cnt++)
		{		
			tinfo =(stTerminal*)terminalList.GetAt(pos);
			if(pBranchInfo->Terminal[cnt].TerminalID==tinfo->id)
			{
				//CString strQuery;
				strQuery.Format("where L_TID = %d", tinfo->id);
				BYTE retVal2 = theApp.udb.dbFetchRead("iZoneInfo", 3, strQuery,
					"L_Index", COL_LONG, &d_index, sizeof LONG, &l_index,
					"L_Zone", COL_LONG, &d_zone, sizeof LONG, &l_zone,
					"C_Name", COL_VCHAR, d_zonename, sizeof d_zonename, &l_zonename);
				
				int nIndex = 0;
				while(retVal2 == RSP_OK)
				{
					retVal2 = theApp.udb.dbFetchGet();
					if(retVal2 == RSP_OK)
					{
						CString strZone;
						pBranchInfo->Terminal[cnt].ZoneID[nIndex] = d_zone;
						sprintf(pBranchInfo->Terminal[cnt].ZoneName[nIndex], "%s", d_zonename);

						nIndex ++;
					}
				}
				theApp.udb.dbFetchEnd();	
			}
		}
		terminalList.RemoveAll();



	GetWorkingTimeWithBranchCode(strCode, &pBranchInfo->WorkTime);
	pBranchInfo->nTerminalNum = nTerminal;

// 	udb2.dbDisconnect();
// 	udb2.svrDisconnect();
}

bool CViewPeopleCount::IsAbleBranch(CString branchCode)
{
	CString	str;
	BYTE	retVal;
	long UID;
	long len;

	str.Format("where L_UId = %d and C_BranchCode='%s'", sc.logon.uid, branchCode);
	retVal = theApp.udb.dbRecordRead("iAbleBranch", 1, str,
			"L_UID", COL_LONG, &UID, sizeof(LONG), &len);
	if(retVal == RSP_OK)
	{
		return true;
	}
	else
	{
		return false;
	}
}

#endif //_PEOPLE_COUNT
