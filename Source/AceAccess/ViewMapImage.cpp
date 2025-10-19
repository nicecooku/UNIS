// ViewMapImage.cpp : implementation file
//

#include "stdafx.h"
#include APP_HEADER_FILE
#include "PreDef.h"
#include "ViewMapImage.h"
#include "MainFrm.h"
#include "SetTerminalDlg.h"
#include "ViewMonitor.h"
#include "ViewEmploye.h"
#include "jpegfile.h"
#include "ViewTerminal.h"
#include "ViewBlacklist.h"
#include "MapInfoTerminalDlg.h"

#include "../Common/UCSocketClient/UCSocketClient.h"
#include "../Common/UCMultiLang/UCMultiLang.h"


#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

extern System_Config	sc;
/////////////////////////////////////////////////////////////////////////////
// CViewMapImage

IMPLEMENT_DYNCREATE(CViewMapImage, CFormView)

void CViewMapImage::RefreshControls()
{
	// Button 변경
	m_btnResetColumn.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);

	// View Text 변경
	m_stViewTitle.SetText(theApp.multiLang->GetTextItem(TDS_MAPIMAGE_MONITORING))
		.SetFontSize(16).SetFontBold(true);

	// Text 변경
	if(sc.mapDrawingList)
	{
		GetDlgItem(IDC_ST_DRAWING)->SetWindowText(theApp.multiLang->GetTextItem(TDC_ST_DRAWINGLIST));
		GetDlgItem(IDC_LC_DRAWING)->ShowWindow(SW_NORMAL);
		GetDlgItem(IDC_MAP_DRAWING)->ShowWindow(SW_HIDE);
	}
	else
	{
		GetDlgItem(IDC_ST_DRAWING)->SetWindowText(theApp.multiLang->GetTextItem(TDC_ST_DRAWINGIMAGE));
		GetDlgItem(IDC_LC_DRAWING)->ShowWindow(SW_HIDE);
		GetDlgItem(IDC_MAP_DRAWING)->ShowWindow(SW_NORMAL);
	}
	strTerminalTitle = theApp.multiLang->GetTextItem(TDC_ST_TERMINALIMAGE);
	GetDlgItem(IDC_ST_TERMINAL)->SetWindowText(strTerminalTitle);
	GetDlgItem(IDC_ST_EVENT)->SetWindowText(theApp.multiLang->GetTextItem(TDC_ST_EVENTLIST));
	GetDlgItem(IDC_BT_RESET_COLUMN)->SetWindowText(theApp.multiLang->GetTextItem(TDM_RESET_COLUMN));
}

CViewMapImage::CViewMapImage()
	: CFormView(CViewMapImage::IDD)
{
	//{{AFX_DATA_INIT(CViewMapImage)
	//}}AFX_DATA_INIT
	m_ctlmsg = &((CMainFrame*)AfxGetMainWnd())->m_wndStatusBar;
	after_initial = 0;
}

CViewMapImage::~CViewMapImage()
{
}

void CViewMapImage::DoDataExchange(CDataExchange* pDX)
{
	CFormView::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CViewMapImage)
	DDX_Control(pDX, IDC_MAP_TERMINAL, m_mapTerminal);
	DDX_Control(pDX, IDC_MAP_DRAWING, m_mapDrawing);
	DDX_Control(pDX, IDC_LC_DRAWING, m_lcdrawing);
	DDX_Control(pDX, IDC_LC_EVENT, m_lcevent);
	DDX_Control(pDX, IDC_BT_RESET_COLUMN, m_btnResetColumn);
	DDX_Control(pDX, IDC_ST_VIEW_TITLE, m_stViewTitle);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CViewMapImage, CFormView)
	//{{AFX_MSG_MAP(CViewMapImage)
	ON_WM_SIZE()
	ON_WM_CTLCOLOR()
	ON_WM_DESTROY()
	ON_BN_CLICKED(IDC_BT_RESET_COLUMN, OnBtResetColumn)
	ON_NOTIFY(NM_DBLCLK, IDC_LC_DRAWING, OnDblclkLcDrawing)
	ON_NOTIFY(NM_DBLCLK, IDC_LC_EVENT, OnDblclkLcEvent)
	ON_COMMAND(IDM_OPEN, OnMenuTerminalOpen)
	ON_COMMAND(IDM_DOOR_UNLOCK, OnMenuDoorUnlock)
	ON_COMMAND(IDM_DOOR_LOCK, OnMenuDoorLock)
	//}}AFX_MSG_MAP
	ON_MESSAGE(WM_MAP_PAINT, OnMapPaint)
	ON_MESSAGE(WM_MAP_LBTNDBLCLK, OnMapLBtnDBLCLK)
	ON_MESSAGE(WM_MAP_RBUTTONUP, OnMapRButtonUp)
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CViewMapImage diagnostics

#ifdef _DEBUG
void CViewMapImage::AssertValid() const
{
	CFormView::AssertValid();
}

void CViewMapImage::Dump(CDumpContext& dc) const
{
	CFormView::Dump(dc);
}
#endif //_DEBUG

/////////////////////////////////////////////////////////////////////////////
// CViewMapImage message handlers

void CViewMapImage::ResetColumn_MapDrawing()
{
	m_lcdrawing.SetColumnWidth(0, 65);
	m_lcdrawing.SetColumnWidth(1, 125);
	m_lcdrawing.SetColumnWidth(2, 160);
}
void CViewMapImage::ResetColumn_MapEvent()
{
	m_lcevent.SetColumnWidth(EVL_TIME, 140);
	m_lcevent.SetColumnWidth(EVL_TERMINALID, 90);
	m_lcevent.SetColumnWidth(EVL_TERMINALNAME, 110);
	m_lcevent.SetColumnWidth(EVL_MAP_CODE, 90);
	m_lcevent.SetColumnWidth(EVL_MAP_NAME, 110);
	m_lcevent.SetColumnWidth(EVL_CLASS, 130);
	m_lcevent.SetColumnWidth(EVL_EVENT, 150);
	m_lcevent.SetColumnWidth(EVL_QUALIFIER, 60);
	m_lcevent.SetColumnWidth(EVL_ACCOUNT, 60);
	m_lcevent.SetColumnWidth(EVL_PARTITION, 60);
	m_lcevent.SetColumnWidth(EVL_TARGETID, 60);
	m_lcevent.SetColumnWidth(EVL_REMARK, 150);
}

void CViewMapImage::OnBtResetColumn()
{
	ResetColumn_MapDrawing();
	ResetColumn_MapEvent();
}

void CViewMapImage::OnInitialUpdate() 
{
	CFormView::OnInitialUpdate();
	RefreshControls();

	if(!sc.monitorTerminal)
	{
		GetDlgItem(IDC_ST_TERMINAL)->ShowWindow(SW_HIDE);
		m_lcdrawing.ShowWindow(SW_HIDE);
	}
	
	m_lcdrawing.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT);
	m_lcdrawing.InsertColumn(0, theApp.multiLang->GetTextItem(TDC_SHORTCODE), LVCFMT_CENTER);
	m_lcdrawing.InsertColumn(1, theApp.multiLang->GetTextItem(TDS_NAME), LVCFMT_LEFT);
	m_lcdrawing.InsertColumn(2, theApp.multiLang->GetTextItem(TDC_FILENAME), LVCFMT_LEFT);

	m_lcevent.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT | LVS_EX_HEADERDRAGDROP);
	m_lcevent.InsertColumn(EVL_TIME, theApp.multiLang->GetTextItem(TDS_TIME), LVCFMT_CENTER);
	m_lcevent.InsertColumn(EVL_TERMINALID, theApp.multiLang->GetTextItem(TDS_TERMINALID), LVCFMT_CENTER);
	m_lcevent.InsertColumn(EVL_TERMINALNAME, theApp.multiLang->GetTextItem(TDS_TERMINALNAME), LVCFMT_CENTER);
	m_lcevent.InsertColumn(EVL_MAP_CODE, theApp.multiLang->GetTextItem(TDC_MAPCODE), LVCFMT_CENTER);
	m_lcevent.InsertColumn(EVL_MAP_NAME, theApp.multiLang->GetTextItem(TDC_MAPNAME), LVCFMT_CENTER);
	m_lcevent.InsertColumn(EVL_PARTITION, theApp.multiLang->GetTextItem(TDS_PARTITION), LVCFMT_CENTER);
	m_lcevent.InsertColumn(EVL_ACCOUNT, theApp.multiLang->GetTextItem(TDS_EXCONTROL_ACCOUNT), LVCFMT_CENTER);
	m_lcevent.InsertColumn(EVL_CLASS, theApp.multiLang->GetTextItem(TDS_CLASS), LVCFMT_CENTER);
	m_lcevent.InsertColumn(EVL_EVENT, theApp.multiLang->GetTextItem(TDC_EVENT), LVCFMT_CENTER);
	m_lcevent.InsertColumn(EVL_QUALIFIER, theApp.multiLang->GetTextItem(TDS_QUALIFIER), LVCFMT_CENTER);
	m_lcevent.InsertColumn(EVL_TARGETID, theApp.multiLang->GetTextItem(TDS_ID), LVCFMT_CENTER);
	m_lcevent.InsertColumn(EVL_REMARK, theApp.multiLang->GetTextItem(TDC_REMARK), LVCFMT_CENTER);

	icon_normal.LoadBitmap(IDB_MAPICON_NORMAL);
	icon_worn.LoadBitmap(IDB_MAPICON_WORN);
	icon_error.LoadBitmap(IDB_MAPICON_ERROR);

	bmp_drawing.LoadBitmap(IDB_MAPITEM_DRAWING);
	bmp_drawing.SetBitmapDimension(40, 30);
	bmp_access.LoadBitmap(IDB_MAPITEM_ACCESS);
	bmp_access.SetBitmapDimension(40, 30);
	bmp_school.LoadBitmap(IDB_MAPITEM_SCHOOL);
	bmp_school.SetBitmapDimension(40, 30);
	bmp_work.LoadBitmap(IDB_MAPITEM_WORK);
	bmp_work.SetBitmapDimension(40, 30);
	bmp_meal.LoadBitmap(IDB_MAPITEM_MEAL);
	bmp_meal.SetBitmapDimension(40, 30);

	sign_normal.LoadBitmap(IDB_MAPICON_NORMAL);
	sign_normal.SetBitmapDimension(20, 20);
	sign_worn.LoadBitmap(IDB_MAPICON_WORN);
	sign_worn.SetBitmapDimension(20, 20);
	sign_error.LoadBitmap(IDB_MAPICON_ERROR);
	sign_error.SetBitmapDimension(20, 20);

	sign_disconnect.LoadBitmap(IDB_MAPSIGN_DISCONN);
	sign_disconnect.SetBitmapDimension(20, 20);
	sign_connect.LoadBitmap(IDB_MAPICON_NORMAL);
	sign_connect.SetBitmapDimension(20, 20);
	sign_tlock.LoadBitmap(IDB_MAPSIGN_TLOCK);
	sign_tlock.SetBitmapDimension(20, 20);
	sign_shutdown.LoadBitmap(IDB_MAPSIGN_SHUTDOWN);
	sign_shutdown.SetBitmapDimension(20, 20);
	sign_open.LoadBitmap(IDB_MAPSIGN_OPEN);
	sign_open.SetBitmapDimension(20, 20);
	sign_close.LoadBitmap(IDB_MAPSIGN_CLOSE);
	sign_close.SetBitmapDimension(20, 20);
	sign_unlock.LoadBitmap(IDB_MAPSIGN_UNLOCK);
	sign_unlock.SetBitmapDimension(20, 20);
	sign_notclose.LoadBitmap(IDB_MAPSIGN_NOTCLOSE);
	sign_notclose.SetBitmapDimension(20, 20);
	sign_doorpick.LoadBitmap(IDB_MAPSIGN_DOORPICK);
	sign_doorpick.SetBitmapDimension(20, 20);
	sign_lockerror.LoadBitmap(IDB_MAPSIGN_LOCKERROR);
	sign_lockerror.SetBitmapDimension(20, 20);
	sign_cover.LoadBitmap(IDB_MAPSIGN_COVER);
	sign_cover.SetBitmapDimension(20, 20);
	sign_check.LoadBitmap(IDB_MAPSIGN_CHECK);
	sign_check.SetBitmapDimension(20, 20);
	sign_fire.LoadBitmap(IDB_MAPSIGN_FIRE);
	sign_fire.SetBitmapDimension(20, 20);
	sign_panic.LoadBitmap(IDB_MAPSIGN_PANIC);
	sign_panic.SetBitmapDimension(20, 20);
	sign_crisis.LoadBitmap(IDB_MAPSIGN_CRISIS);
	sign_crisis.SetBitmapDimension(20, 20);

	if ( m_ImageList.Create(20, 20, ILC_COLOR8 | ILC_MASK, 0, 3) 
		&& m_ImageList.Add(&icon_normal, RGB(224,0,192)) != -1 
		&& m_ImageList.Add(&icon_worn, RGB(224,0,192)) != -1 
		&& m_ImageList.Add(&icon_error, RGB(224,0,192)) != -1)
	{
		//m_ImageList.Add(AfxGetApp()->LoadIcon(IDI_ICON_DISCONNECT));
		m_lcdrawing.SetImageList(&m_ImageList, LVSIL_SMALL);
	}

	if ( m_ImageList2.Create(16, 16, ILC_COLOR8 | ILC_MASK, 0, 27) 
		&& m_ImageList2.Add(AfxGetApp()->LoadIcon(IDI_ALARM_UNKNOWN)) != -1 
		&& m_ImageList2.Add(AfxGetApp()->LoadIcon(IDI_ALARM_TERMINAL)) != -1
		&& m_ImageList2.Add(AfxGetApp()->LoadIcon(IDI_ALARM_DOOR)) != -1 
		&& m_ImageList2.Add(AfxGetApp()->LoadIcon(IDI_ALARM_USER_CTRL)) != -1 
		&& m_ImageList2.Add(AfxGetApp()->LoadIcon(IDI_ALARM_MEDICAL)) != -1 
		&& m_ImageList2.Add(AfxGetApp()->LoadIcon(IDI_ALARM_FIRE)) != -1
		&& m_ImageList2.Add(AfxGetApp()->LoadIcon(IDI_ALARM_PANIC)) != -1
		&& m_ImageList2.Add(AfxGetApp()->LoadIcon(IDI_ALARM_BURGLAR)) != -1
		&& m_ImageList2.Add(AfxGetApp()->LoadIcon(IDI_ALARM_GENERAL)) != -1
		&& m_ImageList2.Add(AfxGetApp()->LoadIcon(IDI_ALARM_NONBURGLARY)) != -1
		&& m_ImageList2.Add(AfxGetApp()->LoadIcon(IDI_ALARM_FIRE_SUPER)) != -1
		&& m_ImageList2.Add(AfxGetApp()->LoadIcon(IDI_ALARM_SYSTEM_TROUBLE)) != -1
		&& m_ImageList2.Add(AfxGetApp()->LoadIcon(IDI_ALARM_SOUNDER_TROUBLE)) != -1
		&& m_ImageList2.Add(AfxGetApp()->LoadIcon(IDI_ALARM_PERIPHERAL_TROUBLE)) != -1
		&& m_ImageList2.Add(AfxGetApp()->LoadIcon(IDI_ALARM_COMM_TROUBLE)) != -1
		&& m_ImageList2.Add(AfxGetApp()->LoadIcon(IDI_ALARM_PROTECTION_TROUBLE)) != -1
		&& m_ImageList2.Add(AfxGetApp()->LoadIcon(IDI_ALARM_SENSOR_TROUBLE)) != -1
		&& m_ImageList2.Add(AfxGetApp()->LoadIcon(IDI_ALARM_OPEN_CLOSE)) != -1
		&& m_ImageList2.Add(AfxGetApp()->LoadIcon(IDI_ALARM_REMOTE_ACCESS)) != -1
		&& m_ImageList2.Add(AfxGetApp()->LoadIcon(IDI_ALARM_ACCESS_CONTROL)) != -1
		&& m_ImageList2.Add(AfxGetApp()->LoadIcon(IDI_ALARM_SYSTEM_DISABLE)) != -1
		&& m_ImageList2.Add(AfxGetApp()->LoadIcon(IDI_ALARM_SOUNDER_DISABLE)) != -1
		&& m_ImageList2.Add(AfxGetApp()->LoadIcon(IDI_ALARM_PERIPHERAL_DISABLE)) != -1
		&& m_ImageList2.Add(AfxGetApp()->LoadIcon(IDI_ALARM_COMM_DISABLE)) != -1
		&& m_ImageList2.Add(AfxGetApp()->LoadIcon(IDI_ALARM_BYPASS)) != -1
		&& m_ImageList2.Add(AfxGetApp()->LoadIcon(IDI_ALARM_TEST_MISC)) != -1
		&& m_ImageList2.Add(AfxGetApp()->LoadIcon(IDI_ALARM_TEST_MISC)) != -1)
	{
		//m_ImageList.Add(AfxGetApp()->LoadIcon(IDI_ICON_DISCONNECT));
		m_lcevent.SetImageList(&m_ImageList2, LVSIL_SMALL);
	}
	
	//m_lcevent.SetRowHeight(16);

	// 리스트 정의(Width 수정시 ResetColumn 같이 수정필요)
	if(!LoadListColumnWidth(m_lcdrawing, "MapImage Drawing")) ResetColumn_MapDrawing();
	if(!LoadListColumnWidth(m_lcevent, "MapImage Event")) ResetColumn_MapEvent();

	pItemList = NULL;
	pSelDrawing = pSelTerminal = NULL;
	// 맵 이미지 파일 동기화
	SynchMapImage();

	after_initial = 1;

	UpdateData(FALSE);
}

void CViewMapImage::OnDestroy() 
{
	theApp.pSocket->UnRegisterWnd(this->m_hWnd);

	SaveListColumnWidth(m_lcdrawing, "MapImage Drawing");
	SaveListColumnWidth(m_lcevent, "MapImage Event");

	icon_normal.DeleteObject();
	icon_error.DeleteObject();
	icon_worn.DeleteObject();

	bmp_drawing.DeleteObject();
	bmp_access.DeleteObject();
	bmp_school.DeleteObject();
	bmp_work.DeleteObject();
	bmp_meal.DeleteObject();

	sign_normal.DeleteObject();
	sign_error.DeleteObject();
	sign_worn.DeleteObject();

	sign_disconnect.DeleteObject();
	sign_connect.DeleteObject();
	sign_tlock.DeleteObject();
	sign_shutdown.DeleteObject();
	sign_open.DeleteObject();
	sign_close.DeleteObject();
	sign_unlock.DeleteObject();
	sign_notclose.DeleteObject();
	sign_doorpick.DeleteObject();
	sign_lockerror.DeleteObject();
	sign_cover.DeleteObject();
	sign_check.DeleteObject();
	sign_fire.DeleteObject();
	sign_panic.DeleteObject();
	sign_crisis.DeleteObject();

	// 맵 아디템 삭제
	while(listDrawing.GetCount())
	{
		MapItemSt* pItem = (MapItemSt*)listDrawing.GetTail();
		free(pItem);
		listDrawing.RemoveTail();
	}
	//
	CPtrList *pList;
	int nCount = m_lcdrawing.GetItemCount();
	for(int nItem=0; nItem < nCount; nItem++)
	{
		pList = (CPtrList*)m_lcdrawing.GetItemData(nItem);
		while(pList->GetCount())
		{
			MapItemSt* pItem = (MapItemSt*)pList->GetTail();
			free(pItem);
			pList->RemoveTail();
		}
		delete(pList);
	}
	CFormView::OnDestroy();
}

void CViewMapImage::SynchMapImage()
{
	//CreateDirectory(theApp.m_szMapFold, NULL);
	CreateDirectoryWithFullPath(theApp.m_szMapFold);

	// Connect UDB2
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

	CFile	cf;
	CString	sFilePath;

	CString	strQ;
	char d_code[SIZE_CODE4+1];	long l_code;
	char d_name[SIZE_NAME+1];	long l_name;
	char d_filename[31];	long l_filename;
	long d_filesize;		long l_filesize;
	BYTE retVal = theApp.udb.dbFetchRead("tMapImage", 4, "",
		"C_Code", COL_CHAR, d_code, sizeof d_code, &l_code,
		"C_Name", COL_VCHAR, d_name, sizeof d_name, &l_name,
		"C_FileName", COL_VCHAR, d_filename, sizeof d_filename, &l_filename,
		"L_FileSize", COL_LONG, &d_filesize, sizeof d_filesize, &l_filesize);

	while(retVal == RSP_OK)
	{
		retVal = theApp.udb.dbFetchGet();
		if(retVal == RSP_OK)
		{
			// 맵 이미지 파일 동기화
			sFilePath.Format("%s\\%s", theApp.m_szMapFold, d_filename);
			if(!cf.Open(sFilePath, CFile::modeRead)) // 파일 없음 ==> DB에서 다운받음
			{
				if(!cf.Open(sFilePath, CFile::modeCreate | CFile::modeWrite))
				{
					AfxMessageBox("Fail to create map image file.!!!");
					goto LABEL_END;
				}
				// 파일 저장
				BYTE* fileData = (BYTE*)malloc(d_filesize); long fileLen;
				strQ.Format(" where C_Code = '%s'", d_code);
				retVal = udb2.dbRecordRead("tMapImage", 1, strQ,
					"B_FileData", COL_LVBINARY, fileData, d_filesize, &fileLen);
				if(retVal == RSP_OK)
				{
					cf.WriteHuge(fileData, d_filesize);
				}
				else
				{
					udb2.ErrorMessage("[R:tMapImage] Fail to get File Data.!!!");
				}
				free(fileData);
			}
			cf.Close();
			
			long d_posx;	long l_posx = 4;
			long d_posy;	long l_posy = 4;
			// 맵 리스트 추가 및 맵 아이템 얻기
			if(!strcmp(d_code, NONE_DEFINED)) // 전체도면 ==> 이미지 로딩
			{
				LoadImageFile(bmp_bkDrawing, d_filename);
				// 전체 도면 Item 얻기
				BYTE retVal2 = udb2.dbFetchRead("iMapDrawing", 3, "",
						"C_MapCode", COL_CHAR, d_code, sizeof(d_code), &l_code,
						"L_PosX", COL_LONG, &d_posx, sizeof(d_posx), &l_posx,
						"L_PosY", COL_LONG, &d_posy, sizeof(d_posy), &l_posy);
				while(retVal2 == RSP_OK)
				{
					retVal2 = udb2.dbFetchGet();
					if(retVal2 == RSP_OK)
					{
						MapItemSt* pItem = (MapItemSt*)malloc(sizeof MapItemSt);
						pItem->itemClass = MAPITEM_DRAWING;
						strcpy(pItem->itemCode, d_code);
						pItem->pt.x = d_posx;
						pItem->pt.y = d_posy;
						pItem->mode = MAP_ICON_ERROR; // 최초 에러 상태(단말 DISCONNECT)
						listDrawing.AddTail(pItem);
					}
				}
				if(retVal2 == RSP_ERROR)
				{
					udb2.ErrorMessage("[FR:iMapDrawing] Fail to get Map Item Info(Drawing).!!!");
				}
				udb2.dbFetchEnd();
			}
			else //전체 도면 제외
			{
				// 맵 아이템 링크 저장(리스트에 연결시켜둠)
				CString	strTerminalName;
				CPtrList *pList = new(CPtrList);
				long d_tid;		long l_tid = 4;
				long d_type;	long l_type = 4;
				strQ.Format("where C_MapCode = '%s'", d_code);
				BYTE retVal2 = udb2.dbFetchRead("iMapTerminal", 4, strQ,
					"L_TID", COL_LONG, &d_tid, sizeof(d_tid), &l_tid,
					"L_Type", COL_LONG, &d_type, sizeof(d_type), &l_type,
					"L_PosX", COL_LONG, &d_posx, sizeof(d_posx), &l_posx,
					"L_PosY", COL_LONG, &d_posy, sizeof(d_posy), &l_posy);

				while(retVal2 == RSP_OK)
				{
					retVal2 = udb2.dbFetchGet();
					if(retVal2 == RSP_OK)
					{
						if(((CViewTerminal*)theApp.pChildView[VIEW_TERMINAL])->GetTerminalName(d_tid, strTerminalName)) // 권한 있는 단말기만 
						{
							MapItemSt* pItem = (MapItemSt*)malloc(sizeof MapItemSt);
							pItem->itemID = d_tid;
							pItem->itemClass = MAPITEM_TERMINAL;
							pItem->itemType = d_type;
							pItem->pt.x = d_posx;
							pItem->pt.y = d_posy;
							pItem->mode = LED_MODE_DISCONNECT; // 최초 단절상태
							pList->AddTail(pItem);
						}
					}
				}
				if(retVal2 == RSP_ERROR)
				{
					udb2.ErrorMessage("[FR:iMapTerminal] Fail to get Map Item Info(Terminal).!!!");
				}
				udb2.dbFetchEnd();

				m_lcdrawing.InsertItem(0, d_code);
				m_lcdrawing.SetItemText(0, 1, d_name);
				m_lcdrawing.SetItemText(0, 2, d_filename);
				m_lcdrawing.SetItemData(0, (DWORD)pList);
				// 초기에 경고로 셋팅(단절로 인해)
				m_lcdrawing.SetItem(0, 0, LVIF_IMAGE, NULL, MAP_ICON_ERROR, INDEXTOSTATEIMAGEMASK(MAP_ICON_ERROR), LVIS_STATEIMAGEMASK, 0);
			}
		}
	}
	if(retVal == RSP_ERROR)
	{
		theApp.udb.ErrorMessage("[FR:tMapImage] Fail to Synch Map Image File.!!!");
	}

LABEL_END:
	m_lcdrawing.SortTextItems(0, TRUE);
	theApp.udb.dbFetchEnd();
	// Remove UDB2
	udb2.dbDisconnect();
	udb2.svrDisconnect();
	return;
}

HBRUSH CViewMapImage::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 

	HBRUSH hbr = CFormView::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

void CViewMapImage::OnSize(UINT nType, int cx, int cy) 
{
	CFormView::OnSize(nType, cx, cy);
	
	if(after_initial) // After InitialUpdate
	{
		RECT	rcClient, rcControl;

		GetClientRect(&rcClient);
		long vDivid = rcClient.right * 0.5;

		// View Title Width 확대
		m_stViewTitle.GetWindowRect(&rcControl);
		ScreenToClient(&rcControl);
		m_stViewTitle.MoveWindow(rcControl.left, rcControl.top, rcClient.right-rcClient.left, rcControl.bottom-rcControl.top);

		if(sc.mapDrawingList)
		{
			// 이벤트 리스트 위치
			m_lcevent.GetWindowRect(&rcControl);
			ScreenToClient(&rcControl);
			m_lcevent.MoveWindow(10, rcClient.bottom - 150, rcClient.right- 20, 150 - 10);
			GetDlgItem(IDC_ST_EVENT)->MoveWindow(10, rcClient.bottom - 150 - 15, 200,15);

			// Reset Button 위치
			m_btnResetColumn.GetWindowRect(&rcControl);
			ScreenToClient(&rcControl);
			m_btnResetColumn.MoveWindow(
				rcClient.right-rcClient.left-(rcControl.right-rcControl.left)-10, 
				rcClient.bottom - 150 - (rcControl.bottom-rcControl.top) + 1 , 
				rcControl.right-rcControl.left, rcControl.bottom-rcControl.top);

			m_lcdrawing.MoveWindow(10, 60, 200, rcClient.bottom - 240);
			m_mapTerminal.MoveWindow(200 + 20, 60, 
				rcClient.right-(200+10) - 20,
				rcClient.bottom - 240);
			GetDlgItem(IDC_ST_TERMINAL)->MoveWindow(200 + 20, 60-15,rcClient.right-(200+10) - 20,15);
		}
		else
		{
			// 이벤트 리스트 위치
			m_lcevent.GetWindowRect(&rcControl);
			ScreenToClient(&rcControl);
			m_lcevent.MoveWindow(10, rcClient.bottom - 250, rcClient.right- 20, 250 - 10);
			GetDlgItem(IDC_ST_EVENT)->MoveWindow(10, rcClient.bottom - 250 - 15, 200,15);

			// Reset Button 위치
			m_btnResetColumn.GetWindowRect(&rcControl);
			ScreenToClient(&rcControl);
			m_btnResetColumn.MoveWindow(
				rcClient.right-rcClient.left-(rcControl.right-rcControl.left)-10, 
				rcClient.bottom - 250 - (rcControl.bottom-rcControl.top) + 1, 
				rcControl.right-rcControl.left, rcControl.bottom-rcControl.top);

			m_mapDrawing.MoveWindow(10, 60, vDivid, rcClient.bottom - 340);	
			m_mapTerminal.MoveWindow(vDivid+20, 60, 
				rcClient.right- (vDivid+10) - 20,
				rcClient.bottom - 340);
			GetDlgItem(IDC_ST_TERMINAL)->MoveWindow(vDivid + 20, 60-15, rcClient.right- vDivid - 20, 15);
		}
		GetDlgItem(IDC_ST_DRAWING)->MoveWindow(10, 60-15, 200,15);
	}	
}

void CViewMapImage::LoadImageFile(CBitmapEx& bmp, LPCSTR filepath)
{
	CString	strFile;
	strFile.Format("%s\\%s", theApp.m_szMapFold, filepath);
	strFile.MakeLower(); // 소문자로 변환
	if(strFile.Right(4) == ".bmp")
	{
		bmp.LoadBitmapFromFile(strFile);
	}
	if(strFile.Right(4) == ".jpg") // JPEG 파일
	{
		UINT	len;
		BITMAPINFO	*bi;
		bi = CreateBitmapFromJpeg(strFile, &len);
		bmp.ReceiveBitmapData((BYTE*)bi, len);
	}
}

void CViewMapImage::OnMapPaint(WPARAM wParam, LPARAM lParam)
{
	if(after_initial)
	{
		if(wParam == (WPARAM)&m_mapDrawing)
		{
			CDC* pDC = m_mapDrawing.GetDC();
			PaintDrawingArea(pDC);
			ReleaseDC(pDC);

		}
		if(wParam == (WPARAM)&m_mapTerminal)
		{
			CDC* pDC = m_mapTerminal.GetDC();
			PaintTerminalArea(pDC);
			ReleaseDC(pDC);
		}
	}
}

void CViewMapImage::PaintDrawingArea(CDC *pDC)
{
	RECT	rc;
	m_mapDrawing.GetClientRect(&rc);

	long	board_cx = rc.right - rc.left;
	long	board_cy = rc.bottom - rc.top;
	// 배경이미지 처리
	bmp_bkDrawing.DisplayBitmap(m_mapDrawing.m_hWnd, rc, TRUE);
	// Item 처리
	rc.left = rc.left + MIN_ROUNDPIXEL;
	rc.top = rc.top + MIN_ROUNDPIXEL;
	rc.right = rc.right - MIN_ROUNDPIXEL;
	rc.bottom = rc.bottom - MIN_ROUNDPIXEL;
	MapItemSt *tItem;
	POSITION	pos;
	for(pos=listDrawing.GetHeadPosition(); pos != NULL; )
	{
		tItem = (MapItemSt*)listDrawing.GetAt(pos);
		tItem->rc.left = (tItem->pt.x * board_cx / 0xffff) - (MAPITEM_DRAWING_CX/2);
		tItem->rc.top = (tItem->pt.y * board_cy / 0xffff) - (MAPITEM_DRAWING_CY/2);
		tItem->rc.right = tItem->rc.left + MAPITEM_DRAWING_CX;
		tItem->rc.bottom = tItem->rc.top + MAPITEM_DRAWING_CY;
		// 위치 보정
		int diff;
		if(tItem->rc.left < rc.left) 
		{
			diff = rc.left-tItem->rc.left;
			tItem->rc.left += diff; tItem->rc.right += diff;
		}
		if(tItem->rc.top < rc.top)
		{
			diff = rc.top-tItem->rc.top;
			tItem->rc.top += diff; tItem->rc.bottom += diff;
		}
		if(tItem->rc.right > rc.right)
		{
			diff = tItem->rc.right-rc.right;
			tItem->rc.right -= diff; tItem->rc.left -= diff;
		}
		if(tItem->rc.bottom > rc.bottom)
		{
			diff = tItem->rc.bottom-rc.bottom;
			tItem->rc.bottom -= diff; tItem->rc.top -= diff;
		}

		// Item 표시
		DrawMapItem(pDC, tItem);
		// Item Text 표시
		DrawItemText(pDC, tItem, rc);

		listDrawing.GetNext(pos);
	}
	// 선택 마킹
	DrawSelectMark(pDC, pSelDrawing);
	return;
}

void CViewMapImage::PaintTerminalArea(CDC *pDC)
{
	RECT	rc;
	m_mapTerminal.GetClientRect(&rc);

	long	board_cx = rc.right - rc.left;
	long	board_cy = rc.bottom - rc.top;
	// 배경이미지 처리
	bmp_bkTerminal.DisplayBitmap(m_mapTerminal.m_hWnd, rc, TRUE);
	// Item 처리
	if(pItemList == NULL) return;

	rc.left = rc.left + MIN_ROUNDPIXEL;
	rc.top = rc.top + MIN_ROUNDPIXEL;
	rc.right = rc.right - MIN_ROUNDPIXEL;
	rc.bottom = rc.bottom - MIN_ROUNDPIXEL;
	MapItemSt *tItem;
	POSITION	pos;
	for(pos=pItemList->GetHeadPosition(); pos != NULL; )
	{
		tItem = (MapItemSt*)pItemList->GetAt(pos);
		tItem->rc.left = (tItem->pt.x * board_cx / 0xffff) - (MAPITEM_TERMINAL_CX/2);
		tItem->rc.top = (tItem->pt.y * board_cy / 0xffff) - (MAPITEM_TERMINAL_CY/2);
		tItem->rc.right = tItem->rc.left + MAPITEM_TERMINAL_CX;
		tItem->rc.bottom = tItem->rc.top + MAPITEM_TERMINAL_CY;
		// 위치 보정
		int diff;
		if(tItem->rc.left < rc.left)
		{
			diff = rc.left-tItem->rc.left;
			tItem->rc.left += diff; tItem->rc.right += diff;
		}
		if(tItem->rc.top < rc.top)
		{
			diff = rc.top-tItem->rc.top;
			tItem->rc.top += diff; tItem->rc.bottom += diff;
		}
		if(tItem->rc.right > rc.right)
		{
			diff = tItem->rc.right-rc.right;
			tItem->rc.right -= diff; tItem->rc.left -= diff;
		}
		if(tItem->rc.bottom > rc.bottom)
		{
			diff = tItem->rc.bottom-rc.bottom;
			tItem->rc.bottom -= diff; tItem->rc.top -= diff;
		}

		// Item 표시
		DrawMapItem(pDC, tItem);
		// Item Text 표시
		DrawItemText(pDC, tItem, rc);

		pItemList->GetNext(pos);
	}
	// 선택 Item 처리
	DrawSelectMark(pDC, pSelTerminal);
	return;
}

void CViewMapImage::DrawMapItem(CDC* pDC, MapItemSt* pMapItem)
{
	RECT	signRC;
	SetRect(&signRC, pMapItem->rc.left, pMapItem->rc.top, pMapItem->rc.left + 20, pMapItem->rc.top + 20);

	if(pMapItem->itemClass == MAPITEM_DRAWING) // 도면 Item
	{
		// Item 표시
		DrawTransBitmap(pDC, bmp_drawing, pMapItem->rc, RGB(224,0,192));
		// Sign 표시
		if(pMapItem->mode == MAP_ICON_WORN) DrawTransBitmap(pDC, sign_worn, signRC, RGB(224,0,192));
		else if(pMapItem->mode == MAP_ICON_ERROR) DrawTransBitmap(pDC, sign_error, signRC, RGB(224,0,192));
		else DrawTransBitmap(pDC, sign_normal, signRC, RGB(224,0,192));
		// Select 표시
		DrawSelectMark(pDC, pSelDrawing);
	}
	else // 단말기 ITem
	{
		// Item 표시
		if(pMapItem->itemType == 0) DrawTransBitmap(pDC, bmp_access, pMapItem->rc, RGB(224,0,192));
		if(pMapItem->itemType == 1) DrawTransBitmap(pDC, bmp_school, pMapItem->rc, RGB(224,0,192));
		if(pMapItem->itemType == 2) DrawTransBitmap(pDC, bmp_work, pMapItem->rc, RGB(224,0,192));
		if(pMapItem->itemType == 3) DrawTransBitmap(pDC, bmp_meal, pMapItem->rc, RGB(224,0,192));
		// Sign 표시
		if(pMapItem->mode == LED_MODE_CONNECT) DrawTransBitmap(pDC, sign_connect, signRC, RGB(224,0,192));
		else if(pMapItem->mode == LED_MODE_TLOCK) DrawTransBitmap(pDC, sign_tlock, signRC, RGB(224,0,192));
		else if(pMapItem->mode == LED_MODE_SHUTDOWN) DrawTransBitmap(pDC, sign_shutdown, signRC, RGB(224,0,192));
		else if(pMapItem->mode == LED_MODE_OPEN) DrawTransBitmap(pDC, sign_open, signRC, RGB(224,0,192));
		else if(pMapItem->mode == LED_MODE_CLOSE) DrawTransBitmap(pDC, sign_close, signRC, RGB(224,0,192));
		else if(pMapItem->mode == LED_MODE_UNLOCK) DrawTransBitmap(pDC, sign_unlock, signRC, RGB(224,0,192));
		else if(pMapItem->mode == LED_MODE_NOTCLOSE) DrawTransBitmap(pDC, sign_notclose, signRC, RGB(224,0,192));
		else if(pMapItem->mode == LED_MODE_DOORPICK) DrawTransBitmap(pDC, sign_doorpick, signRC, RGB(224,0,192));
		else if(pMapItem->mode == LED_MODE_LOCKERROR) DrawTransBitmap(pDC, sign_lockerror, signRC, RGB(224,0,192));
		else if(pMapItem->mode == LED_MODE_COVER) DrawTransBitmap(pDC, sign_cover, signRC, RGB(224,0,192));
		else if(pMapItem->mode == LED_MODE_CHECK) DrawTransBitmap(pDC, sign_check, signRC, RGB(224,0,192));
		else if(pMapItem->mode == LED_MODE_FIRE) DrawTransBitmap(pDC, sign_fire, signRC, RGB(224,0,192));
		else if(pMapItem->mode == LED_MODE_PANIC) DrawTransBitmap(pDC, sign_panic, signRC, RGB(224,0,192));
		else if(pMapItem->mode == LED_MODE_CRISIS) DrawTransBitmap(pDC, sign_crisis, signRC, RGB(224,0,192));
		else DrawTransBitmap(pDC, sign_disconnect, signRC, RGB(224,0,192));
		// Select 표시
		DrawSelectMark(pDC, pSelTerminal);
	}
}

void CViewMapImage::DrawItemText(CDC *pDC, MapItemSt* pMapItem,  RECT rcClient)
{
	UINT	fmt = DT_SINGLELINE;
	RECT	rc;
	if(pMapItem->itemClass == MAPITEM_DRAWING) // 도면 Item
	{
		// 도면 코드 표시
		if(pMapItem->rc.bottom < rcClient.bottom - 100)
		{
			rc.top = pMapItem->rc.bottom + 2;
			rc.bottom = rc.top + 50;
			fmt |= DT_TOP;
		}
		else
		{
			rc.bottom = pMapItem->rc.top - 2;
			rc.top = rc.bottom - 50;
			fmt |= DT_BOTTOM;
		}
		if(pMapItem->rc.right < rcClient.right - 100)
		{
			rc.left = pMapItem->rc.left;
			rc.right = rc.left + 100;
			fmt |= DT_LEFT;
		}
		else
		{
			rc.right = pMapItem->rc.right;
			rc.left = rc.right - 100;
			fmt |= DT_RIGHT;
		}
		pDC->SetBkColor(RGB(255, 255, 0));
		pDC->SetTextColor(RGB(0, 0, 255));
		pDC->DrawText(pMapItem->itemCode, &rc, fmt);
	}
	else // 단말기 Item
	{
		// 단말기 ID 표시
		if(pMapItem->rc.bottom < rcClient.bottom - 100)
		{
			rc.top = pMapItem->rc.bottom + 2;
			rc.bottom = rc.top + 50;
			fmt |= DT_TOP;
		}
		else
		{
			rc.bottom = pMapItem->rc.top - 2;
			rc.top = rc.bottom - 50;
			fmt |= DT_BOTTOM;
		}
		if(pMapItem->rc.right < rcClient.right - 100)
		{
			rc.left = pMapItem->rc.left;
			rc.right = rc.left + 100;
			fmt |= DT_LEFT;
		}
		else
		{
			rc.right = pMapItem->rc.right;
			rc.left = rc.right - 100;
			fmt |= DT_RIGHT;
		}
		pDC->SetBkColor(RGB(255, 255, 0));
		pDC->SetTextColor(RGB(0, 0, 255));
		pDC->DrawText(Val2Str(pMapItem->itemID, sc.tidCipher), &rc, fmt);
	}
}

void CViewMapImage::OnMapLBtnDBLCLK(WPARAM wParam, LPARAM lParam)
{
	if(wParam == (WPARAM)&m_mapDrawing)
	{
		// Item 선택 찾기
		POINT pt = MakePoint(lParam);

		MapItemSt* pMapItem = GetMapItemInPoint(listDrawing, pt);
		if(pMapItem == NULL) return; // 해당 Item 없음

		CString strCode;
		strCode = pMapItem->itemCode;
		if(strCode != lastMapCode) // 도면 변경
		{
			lastMapCode = strCode;
			pSelDrawing = pMapItem;
			// 기존 정보 삭제
			bmp_bkTerminal.RemoveBitmap();
			pSelTerminal = NULL;

			// 배경 이미지 처리(List에서 가져오자)
			LVFINDINFO	lvfi;
			lvfi.flags = LVFI_STRING;
			lvfi.psz = strCode.GetBuffer(0);
			int iItem = m_lcdrawing.FindItem(&lvfi);
			if(iItem >= 0) // Exist
			{
				CString strMapName = m_lcdrawing.GetItemText(iItem, 1);
				CString strTitle;
				strTitle.Format("%s (%s : %s)", strTerminalTitle, strCode, strMapName);
				GetDlgItem(IDC_ST_TERMINAL)->SetWindowText(strTitle);
				// 배경이미지 처리
				CString strFileName = m_lcdrawing.GetItemText(iItem, 2);
				LoadImageFile(bmp_bkTerminal, strFileName);
				// Item 가져오기
				pItemList = (CPtrList*)m_lcdrawing.GetItemData(iItem);
				m_mapTerminal.InvalidateRect(NULL, TRUE); // Create WM_PAINT
			}
			m_mapDrawing.InvalidateRect(NULL, TRUE); // Create WM_PAINT
		}
	}
	else if(wParam == (WPARAM)&m_mapTerminal)
	{
		if(pItemList == NULL) return; // 선택된 도면이 없음
		// Item 선택 찾기
		POINT pt = MakePoint(lParam);

		MapItemSt* pMapItem = GetMapItemInPoint(*pItemList, pt);
		if(pMapItem == NULL) return; // 해당 Item 없음
		
		// 선택표시 ==> 이전 선택은 지우고
		pSelTerminal = pMapItem;
		m_mapTerminal.InvalidateRect(NULL, TRUE); // Create WM_PAINT

		// 정보표시 Dialog 띄움
		CMapInfoTerminalDlg	dlg;
		dlg.m_tid = pMapItem->itemID;
		dlg.DoModal();
	}
}

void CViewMapImage::OnDblclkLcDrawing(NMHDR* pNMHDR, LRESULT* pResult) 
{
	NM_LISTVIEW* pNMListView = (NM_LISTVIEW*)pNMHDR;
	if(pNMListView->iItem < 0) return; // 선택없음

	// 해당 도면 띄움
	CString strCode = m_lcdrawing.GetItemText(pNMListView->iItem, 0);
	CString strFileName = m_lcdrawing.GetItemText(pNMListView->iItem, 2);
	if(strCode != lastMapCode) // 도면 변경
	{
		lastMapCode = strCode;
		// 기존 정보 삭제
		bmp_bkTerminal.RemoveBitmap();
		pSelTerminal = NULL;

		CString strMapName = m_lcdrawing.GetItemText(pNMListView->iItem, 1);
		CString strTitle;
		strTitle.Format("%s (%s : %s)", strTerminalTitle, strCode, strMapName);
		GetDlgItem(IDC_ST_TERMINAL)->SetWindowText(strTitle);
		// 배경 이미지 처리
		LoadImageFile(bmp_bkTerminal, strFileName);

		// Item 가져오기(리스트로분터)
		pItemList = (CPtrList*)m_lcdrawing.GetItemData(pNMListView->iItem);
		m_mapTerminal.InvalidateRect(NULL, TRUE); // Create WM_PAINT
	}

	*pResult = 0;
}

void CViewMapImage::OnDblclkLcEvent(NMHDR* pNMHDR, LRESULT* pResult) 
{
	NM_LISTVIEW* pNMListView = (NM_LISTVIEW*)pNMHDR;
	if(pNMListView->iItem < 0) return; // 선택없음


	// 해당 도면 띄움
	long tid = atol(m_lcevent.GetItemText(pNMListView->iItem, 1));
	if(tid <= 0) return; // 해당 단말기 ID 없음
	CString mapCode = m_lcevent.GetItemText(pNMListView->iItem, 3);

	// 해당 맵 리스트 지정
	LVFINDINFO	lvfi;
	lvfi.flags = LVFI_STRING;
	lvfi.psz = mapCode.GetBuffer(0);
	int nItem = m_lcdrawing.FindItem(&lvfi);
	if(nItem < 0) return; // 해당 도면 없음

	m_lcdrawing.SetItemState(nItem, LVIS_SELECTED | LVIS_FOCUSED, LVIS_SELECTED | LVIS_FOCUSED);
	m_lcdrawing.SetFocus();
	CString mapName = m_lcdrawing.GetItemText(nItem, 1);
	CString strFileName = m_lcdrawing.GetItemText(nItem, 2);

	if(mapCode != lastMapCode) // 도면 변경
	{
		lastMapCode = mapCode;
		// 기존 정보 삭제
		bmp_bkTerminal.RemoveBitmap();
		pSelTerminal = NULL;

		CString strTitle;
		strTitle.Format("%s (%s : %s)", strTerminalTitle, mapCode, mapName);
		GetDlgItem(IDC_ST_TERMINAL)->SetWindowText(strTitle);
		// 배경 이미지 처리
		LoadImageFile(bmp_bkTerminal, strFileName);

		// Item 가져오기(리스트로분터)
		pItemList = (CPtrList*)m_lcdrawing.GetItemData(nItem);
	}
	pSelDrawing = FindItemInList(mapCode, listDrawing);
	pSelTerminal = FindItemInList(tid, *pItemList);
	
	m_mapDrawing.InvalidateRect(NULL, TRUE); // Create WM_PAINT
	m_mapTerminal.InvalidateRect(NULL, TRUE); // Create WM_PAINT

	*pResult = 0;
}

void CViewMapImage::OnMapRButtonUp(WPARAM wParam, LPARAM lParam)
{
	if(wParam == (WPARAM)&m_mapTerminal)
	{
		if(sc.doorRemoteCtrl == 1) return;  // 원격제어 사용안함

		if(pItemList == NULL) return;

		// Item 선택 찾기
		POINT pt = MakePoint(lParam);
		MapItemSt* pMapItem = GetMapItemInPoint(*pItemList, pt);
		if(pMapItem == NULL) return; // 해당 Item 없음
		// 선택표시 ==> 이전 선택은 지우고
		pSelTerminal = pMapItem;
		m_mapTerminal.InvalidateRect(NULL, TRUE); // Create WM_PAINT
		
		long tid = pSelTerminal->itemID;
		CString strRemote;
		((CViewTerminal*)theApp.pChildView[VIEW_TERMINAL])->GetListItemWithID(tid, TNL_REMOTE, strRemote);
		if(strRemote == "") strRemote = "0"; // 기본값
	
		if(strRemote == "1") return; // 해당 출입문 원격제어 기능 사용 막음

		// 팝업 메뉴 표시
		POINT pp;
		GetCursorPos(&pp);

		CMenu menu;
		menu.LoadMenu( IDR_POPUP_TERMINAL );
		CMenu *pPopup = menu.GetSubMenu(0);
		pPopup->ModifyMenu(IDM_OPEN, MF_BYCOMMAND | MF_STRING, IDM_OPEN, theApp.multiLang->GetTextItem(TDM_OPEN_DOOR));
		pPopup->ModifyMenu(IDM_DOOR_UNLOCK, MF_BYCOMMAND | MF_STRING, IDM_DOOR_UNLOCK, theApp.multiLang->GetTextItem(TDM_DOOR_UNLOCK));
		pPopup->ModifyMenu(IDM_DOOR_LOCK, MF_BYCOMMAND | MF_STRING, IDM_DOOR_LOCK, theApp.multiLang->GetTextItem(TDM_DOOR_LOCK));
		if(sc.doorRemoteCtrl == 2 || strRemote == "2") // 출입문 일시 개방만 사용 ==> 시정/해정 삭제
		{
			pPopup->DeleteMenu(IDM_DOOR_UNLOCK, MF_BYCOMMAND);
			pPopup->DeleteMenu(IDM_DOOR_LOCK, MF_BYCOMMAND);
		}

		pPopup->TrackPopupMenu(TPM_LEFTALIGN | TPM_RIGHTBUTTON, pp.x, pp.y, this, NULL);
	}
}

void CViewMapImage::OnMenuTerminalOpen() 
{
	SendDoorOpenCommand(pSelTerminal->itemID, sc.logon.uid, 0);
}

void CViewMapImage::OnMenuDoorUnlock() 
{
	SendDoorOpenCommand(pSelTerminal->itemID, sc.logon.uid, 1);
}

void CViewMapImage::OnMenuDoorLock() 
{
	SendDoorOpenCommand(pSelTerminal->itemID, sc.logon.uid, 2);
}

int CViewMapImage::GetMapCodeName(long tid, CString& strMapCode, CString& strMapName)
{
	CPtrList *pList;
	MapItemSt *pItem;

	strMapCode = strMapName = _T("");
	
	int nCount = m_lcdrawing.GetItemCount();
	for(int nItem=0; nItem < nCount; nItem++)
	{
		pList = (CPtrList*)m_lcdrawing.GetItemData(nItem);
		pItem = FindItemInList(tid, *pList);
		if(pItem != NULL)
		{
			strMapCode = m_lcdrawing.GetItemText(nItem, 0);
			strMapName = m_lcdrawing.GetItemText(nItem, 1);
			return nItem;
		}
	}
	return -1;
}

void CViewMapImage::SendDoorOpenCommand(long tid, long uid, BYTE opt, long door)
{
	// 관리자 Audit Log 저장
	long nProc;
	if(opt == 0) nProc = JOB_DOOR_OPEN;
	else if(opt == 1) nProc = JOB_DOOR_UNLOCK;
	else if(opt == 2) nProc = JOB_DOOR_LOCK;
	else nProc = JOB_PROC_ELSE;
	DBSaveAuditServerLog(sc.logon.uid, JOB_CLASS_CONTROL, nProc, Val2Str(tid, sc.tidCipher));

	PACKET_HEADER	ph;
	memset(&ph, 0x00, BLOCKHEADSIZE);
	ph.Start = START_MARK;
	ph.Command = CMD_SEND_OPENDOOR;
	ph.ClientID = sc.cid; 
	ph.TerminalID = tid;
	ph.Param1 = uid;
	ph.Param3[0] = opt;  // open option
	ph.Param3[7] = door; // door 1 ~ 4
	ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
	ph.ExtraCheckSum = 0;
	theApp.pSocket->SendPacket(ph);
}


void CViewMapImage::InsertEventList(TIME_INFO tm, long tid, long uid, long log_class, long log_detail, char* pszEvent)
{
	bool	fAlarm = false;

	// 권한 있는 단말기만 처리
	CString	strTerminalID;
   	CString	strTerminalName;
	if(!((CViewTerminal*)theApp.pChildView[VIEW_TERMINAL])->GetTerminalName(tid, strTerminalName)) return; 

	if(m_lcevent.GetItemCount() >= sc.maxListNum) m_lcevent.DeleteItem(m_lcevent.GetItemCount()-1);

	strTerminalID = Val2Str(tid, sc.tidCipher);

	CString	strClass, strDetail, strRemark;
	strRemark = _T("");
	CString strName;

	CString strSource(pszEvent);

	int nIcon = GetMapEventString(log_class, log_detail, strClass, strDetail, strSource);

	switch (log_class)
	{
		case 3:
		{
			if(log_detail == 39) // 블랙리스트 인증시도
			{
				strClass = theApp.multiLang->GetTextItem(TDC_TLOG_CLASS3);
				if(uid == 0) // 마스타
				{
					strName = theApp.multiLang->GetTextItem(TDS_MASTER_ADMIN);
				}
				else 
				{
					((CViewBlacklist*)theApp.pChildView[VIEW_BLACKLIST])->GetListItemWithID(uid, BLK_NAME, strName);
				}
			}
			else // 일반 출입문 조작
			{
				strClass = theApp.multiLang->GetTextItem(TDC_TLOG_CLASS3);
				if(uid == 0) // 마스타
				{
					strName = theApp.multiLang->GetTextItem(TDS_MASTER_ADMIN);
				}
				else 
				{
					((CViewEmploye*)theApp.pChildView[VIEW_EMPLOYE])->GetListItemWithID(uid, EMP_NAME, strName);
				}
			}			
			strRemark.Format("USER(%s:%s)", Val2Str(uid, sc.uidCipher), strName);
		}	break;
		case 6: // 피플카운트
		{
			if(HIBYTE(log_detail) == 70)
			{
				strDetail = theApp.multiLang->GetTextItem(TDS_COUNTER_ERROR);
				strRemark.Format("ZoneID : %d", LOBYTE(log_detail));
			}
			else if(HIBYTE(log_detail) == 71)
			{
				strDetail = theApp.multiLang->GetTextItem(TDS_COUNTER_RECOVERY);
				strRemark.Format("ZoneID : %d", LOBYTE(log_detail));
			}
			break;
		}
		case 100: // ACU Alarm 이벤트 // Medical Alarm 
		case 110: // ACU Alarm 이벤트 // Fire Alarm
		case 120: // ACU Alarm 이벤트 // Panic Alarm
		case 130: // ACU Alarm 이벤트 // Burglar Alarm
		case 140: // ACU Alarm 이벤트 // General Alarm
		case 150: // ACU Alarm 이벤트 // 24H Non-Burglary
		case 200: // ACU Alarm 이벤트 // Fire Supervisory
		case 300: // ACU Alarm 이벤트 // System Trouble
		case 320: // ACU Alarm 이벤트 // Sounder/Relay Troubles
		case 330: // ACU Alarm 이벤트 // System Peripheral Trouble
		case 350: // ACU Alarm 이벤트 // Communication Troubles
		case 370: // ACU Alarm 이벤트 // Protection Loop Trouble
		case 380: // ACU Alarm 이벤트 // Sensor Trouble
		case 400: // ACU Alarm 이벤트 // Open/Close
		case 410: // ACU Alarm 이벤트 // Remote Access
		case 420: // ACU Alarm 이벤트 // Access Control
		case 500: // ACU Alarm 이벤트 // System Disable
		case 520: // ACU Alarm 이벤트 // Sounder/Relay Disable
		case 530: // ACU Alarm 이벤트 // System Peripheral Disable
		case 550: // ACU Alarm 이벤트 // Communication Disable
		case 570: // ACU Alarm 이벤트 // Bypass
		case 600: // ACU Alarm 이벤트 // Test/Misc.
		case 700: // ACU Alarm 이벤트 // Expand
		{
			CString str(pszEvent);
			strRemark.Format("%s 18 %s %s %s %s", str.Left(4), str.Mid(6,1), str.Mid(7,3), str.Mid(10,2), str.Mid(12,3));
			fAlarm = true;
			break;
		}
	}


	switch (log_detail)
	{
		case 11: if(sc.almDisconnect == 1) fAlarm = true;
			break;
		case 15: if(sc.almCoverOpen == 1) fAlarm = true;
			break;
		case 25: if(sc.almDoorPick == 1) fAlarm = true;
			break;
		case 26: if(sc.almNotClose == 1) fAlarm = true; 
			break;
		case 28: if(sc.almLockError == 1) fAlarm = true; 
			break;
		case 39: if(sc.almBlacklist == 1) fAlarm = true; 
			break;
		case 41: case 42: case 43: case 44: case 45: case 46:
			fAlarm = true; // 무조건 알람(긴급상황)
			break;
		case 48: if(sc.panicDuress == 1) fAlarm = true; 
			break;
		case 51: case 52: case 53: case 54: case 55: case 56: case 57: case 58: 
			fAlarm = true; // 무조건 알람(외부신호)
			break;
		case 65: if(sc.almTailGate == 1) fAlarm = true; 
			break;
		case 70: case 71:
			if(sc.almCounterError == 1) fAlarm = true;
			break;
		default :
			break;
	}

	switch(HIBYTE(log_detail))
	{
		case 70: case 71:
			if(sc.almCounterError == 1) fAlarm = true;
			break;

	}


	CString	strEventTime;
	strEventTime.Format("%04d-%02d-%02d %02d:%02d:%02d", tm.year, tm.mon, tm.day, tm.hour, tm.min, tm.sec);
	CString strMapCode, strMapName;
	GetMapCodeName(tid, strMapCode, strMapName);

	ALARM_DATA data; memset(&data, 0, sizeof(ALARM_DATA));
	CString strQualifier, strAccount, strPartition, strTargetID;
	if(pszEvent)
	{
		ParsingACUAlarmString(pszEvent, &data);
		if(data.Qualifier == 1)
			strQualifier = theApp.multiLang->GetTextItem(TDS_ALARM);
		else if(data.Qualifier == 3)
			strQualifier = theApp.multiLang->GetTextItem(TDS_RESTORE);

		strAccount.Format("%04d", data.Account);
		strPartition.Format("%02d", data.Partition);
		strTargetID.Format("%03d", data.TargetID);
	}
	m_lcevent.InsertItem(0, strEventTime);
	m_lcevent.SetItemText(0, EVL_TERMINALID, strTerminalID);
	m_lcevent.SetItemText(0, EVL_TERMINALNAME, strTerminalName);
	m_lcevent.SetItemText(0, EVL_MAP_CODE, strMapCode);
	m_lcevent.SetItemText(0, EVL_MAP_NAME, strMapName);
	m_lcevent.SetItemText(0, EVL_CLASS, strClass);
	m_lcevent.SetItemText(0, EVL_EVENT, strDetail);
	m_lcevent.SetItemText(0, EVL_QUALIFIER, strQualifier);
	m_lcevent.SetItemText(0, EVL_ACCOUNT, strAccount);
	m_lcevent.SetItemText(0, EVL_PARTITION, strPartition);
	m_lcevent.SetItemText(0, EVL_TARGETID, strTargetID);
	m_lcevent.SetItemText(0, EVL_REMARK, strRemark);
	m_lcevent.SetItem(0, 0, LVIF_IMAGE, NULL, nIcon, INDEXTOSTATEIMAGEMASK(nIcon), LVIS_STATEIMAGEMASK, 0);
	
	// Alarm Process
	if(fAlarm)
	{
		CString strID;
		strID.Format("%s: %s", theApp.multiLang->GetTextItem(TDS_TERMINALID), strTerminalID);
		if(log_class >= 100)
			((CViewMonitor*)theApp.pChildView[VIEW_MONITOR])->StartAlarmProcess(strID, strTerminalName, strEventTime, strDetail, strClass);
		else
			((CViewMonitor*)theApp.pChildView[VIEW_MONITOR])->StartAlarmProcess(strID, strTerminalName, strEventTime, strDetail, strRemark);
	}

	CString strMsg;
	strMsg.Format("%s (%s: %s %s)", strDetail, theApp.multiLang->GetTextItem(TDS_TERMINAL), strTerminalID, strTerminalName);
	CStatusBar *pWndStatusBar = &((CMainFrame*)AfxGetMainWnd())->m_wndStatusBar;
	pWndStatusBar->SetWindowText(strMsg);
}

void CViewMapImage::SetMapSignal(long tid, long mode)
{
	CPtrList *pList;
	MapItemSt *pItem;

	if(after_initial == 0) return; // View 생성전이라 무시
	// 해당 단말기 Sign 조치
	int nCount = m_lcdrawing.GetItemCount();
	for(int nItem=0; nItem < nCount; nItem++)
	{
		pList = (CPtrList*)m_lcdrawing.GetItemData(nItem);
		
		pItem = FindItemInList(tid, *pList);
		if(pItem != NULL)
		{
			// 단말기 아이콘 설정
			pItem->mode = mode;	
			if(m_lcdrawing.GetItemText(nItem, 0) == lastMapCode) // 현재맵상 단말기면 다시그림
			{
				CDC *pDCT = GetDlgItem(IDC_MAP_TERMINAL)->GetDC();
				DrawMapItem(pDCT, pItem);
				ReleaseDC(pDCT);
			}

			// 도면 아이콘 설정 ==> 해당 도면의 모든 단말상태 체크해서 최종값 확정
			long	nMapIcon = GetDrawingMapIcon(*pList);
			// 도면 리스트 아이콘 변경
			m_lcdrawing.SetItem(nItem, 0, LVIF_IMAGE, NULL, nMapIcon, INDEXTOSTATEIMAGEMASK(nMapIcon), LVIS_STATEIMAGEMASK, 0);
			// 도면 아이템 아이콘 설정
			pItem = FindItemInList(m_lcdrawing.GetItemText(nItem, 0), listDrawing);
			if(pItem != NULL) // 전체맵에 해당하는 도면 아이템이 있다면 ==> 도면 아이템 시그널 표시
			{
				pItem->mode = nMapIcon;
				CDC *pDCD = GetDlgItem(IDC_MAP_DRAWING)->GetDC();
				DrawMapItem(pDCD, pItem);
				ReleaseDC(pDCD);
			}
			break;
		}
	}
}