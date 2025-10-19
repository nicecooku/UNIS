// OutLookView.cpp: implementation of the COutLookView class.
//
//////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include APP_HEADER_FILE
#include "OutLookView.h"
#include "../Common/UCMultiLang/UCMultiLang.h"

#ifdef _DEBUG
#undef THIS_FILE
static char THIS_FILE[]=__FILE__;
#define new DEBUG_NEW
#endif

//////////////////////////////////////////////////////////////////////
// Construction/Destruction
//////////////////////////////////////////////////////////////////////
IMPLEMENT_DYNCREATE(COutLookView,CGuiOutLookView)

COutLookView::COutLookView()
{

}

COutLookView::~COutLookView()
{
//	int nSelected = cf.GetSelected();
//	AfxGetApp()->WriteProfileInt("Position", "Menu", nSelected);	//최종사용메뉴
}

BEGIN_MESSAGE_MAP(COutLookView, CGuiOutLookView)
	//{{AFX_MSG_MAP(CGuiOutLookView)
	ON_WM_CREATE()
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

void COutLookView::SetStyle(UINT guiStyle)
{

	menu[VIEW_INITMENU].StyleDispl(guiStyle);

	menu[VIEW_MONITOR].StyleDispl(guiStyle);	//CCTVLive

//#ifndef _NO_NVR
#ifdef _NVR	
	menu[VIEW_CCTVLIVE].StyleDispl(guiStyle);
#endif

	menu[VIEW_TERMINAL].StyleDispl(guiStyle);

	menu[VIEW_EMPLOYE].StyleDispl(guiStyle);
	menu[VIEW_VISITOR].StyleDispl(guiStyle);
	menu[VIEW_BLACKLIST].StyleDispl(guiStyle);
	menu[VIEW_ACCESS].StyleDispl(guiStyle);
	menu[VIEW_MAPIMAGE].StyleDispl(guiStyle);
	if(sc.bUnisWork)
	{
		menu[VIEW_WORK].StyleDispl(guiStyle);
	}
	
	if(sc.bUnisMeal)
	{
		menu[VIEW_MEAL].StyleDispl(guiStyle);
	}

	cf.StyleDispl(guiStyle);
}

int COutLookView::OnCreate(LPCREATESTRUCT lpCreateStruct) 
{
	if (CGuiOutLookView::OnCreate(lpCreateStruct) == -1) return -1;


	if (!menu[VIEW_INITMENU].Create(WS_VISIBLE,CRect(0,0,0,0), &cf, VIEW_INITMENU)) return -1;
	cf.AddFolder(&menu[VIEW_INITMENU], theApp.multiLang->GetTextItem(TDS_UNIS_ACCESS_CONTROL));	


	if (!menu[VIEW_MONITOR].Create(WS_VISIBLE,CRect(0,0,0,0), &cf, VIEW_MONITOR)) return -1;
	

	if (!menu[VIEW_CCTVLIVE].Create(WS_VISIBLE,CRect(0,0,0,0), &cf, VIEW_CCTVLIVE)) return -1;


	if (!menu[VIEW_TERMINAL].Create(WS_VISIBLE,CRect(0,0,0,0), &cf, VIEW_TERMINAL)) return -1;

	if (!menu[VIEW_PEOPLE_COUNT].Create(WS_VISIBLE,CRect(0,0,0,0), &cf, VIEW_PEOPLE_COUNT)) return -1;	//hwang:Disable
	if (!menu[VIEW_EMPLOYE].Create(WS_VISIBLE,CRect(0,0,0,0), &cf, VIEW_EMPLOYE)) return -1;
	if (!menu[VIEW_VISITOR].Create(WS_VISIBLE,CRect(0,0,0,0), &cf, VIEW_VISITOR)) return -1;	
	if (!menu[VIEW_BLACKLIST].Create(WS_VISIBLE,CRect(0,0,0,0), &cf, VIEW_BLACKLIST)) return -1;
	if (!menu[VIEW_ACCESS].Create(WS_VISIBLE,CRect(0,0,0,0), &cf, VIEW_ACCESS)) return -1;
	if (!menu[VIEW_MAPIMAGE].Create(WS_VISIBLE,CRect(0,0,0,0), &cf, VIEW_MAPIMAGE)) return -1;
	if(sc.bUnisWork)
	{
		if (!menu[VIEW_WORK].Create(WS_VISIBLE,CRect(0,0,0,0), &cf, VIEW_WORK)) return -1;
	}
	if(sc.bUnisMeal)
	{
		if (!menu[VIEW_MEAL].Create(WS_VISIBLE, CRect(0,0,0,0), &cf, VIEW_MEAL)) return -1;
	}

	cf.AddFolder(&menu[VIEW_MONITOR], theApp.multiLang->GetTextItem(TDS_MANAGEMENT_MONITOR));

#ifdef _NVR
	cf.AddFolder(&menu[VIEW_CCTVLIVE], theApp.multiLang->GetTextItem(TDS_NVR_TITEL));	//CCTV Live
#else
	cf.AddFolder(&menu[VIEW_CCTVLIVE], theApp.multiLang->GetTextItem(TDS_NVR_TITEL), 0);	//CCTV Live
#endif	//_NVR

	cf.AddFolder(&menu[VIEW_TERMINAL], theApp.multiLang->GetTextItem(TDS_MANAGEMENT_TERMINAL));


	cf.AddFolder(&menu[VIEW_PEOPLE_COUNT], theApp.multiLang->GetTextItem(TDS_PEOPLECOUNT), 0);	//hwang: Hide
	cf.AddFolder(&menu[VIEW_EMPLOYE], theApp.multiLang->GetTextItem(TDS_MANAGEMENT_USER));
	cf.AddFolder(&menu[VIEW_VISITOR], theApp.multiLang->GetTextItem(TDS_MANAGEMENT_VISITOR));
	cf.AddFolder(&menu[VIEW_BLACKLIST], theApp.multiLang->GetTextItem(TDS_MANAGEMENT_BLACKLIST));
	cf.AddFolder(&menu[VIEW_ACCESS], theApp.multiLang->GetTextItem(TDS_ACCESS_CONTROL));
	cf.AddFolder(&menu[VIEW_MAPIMAGE], theApp.multiLang->GetTextItem(TDS_MANAGEMENT_MAPIMAGE));

	if(sc.bUnisWork)
	{
		cf.AddFolder(&menu[VIEW_WORK], theApp.multiLang->GetTextItem(TDS_TIME_ATTENDANCE));
	}

	if(sc.bUnisMeal)
	{
		cf.AddFolder(&menu[VIEW_MEAL], theApp.multiLang->GetTextItem(TDS_MEAL_MANAGEMENT));
	}

	menu[VIEW_MONITOR].SetImageList(IDB_MENU_01, 30, 1, RGB(255,0,206));
	menu[VIEW_MONITOR].AddItem(IDM_MONITOR_INITIAL, theApp.multiLang->GetTextItem(TDS_CLEARLIST), 0);


#ifdef _NVR
	menu[VIEW_CCTVLIVE].SetImageList(IDB_MENU_01, 30, 1, RGB(255,0,206));
	menu[VIEW_CCTVLIVE].AddItem(IDM_CCTVLIVE_IMAGEDB, theApp.multiLang->GetTextItem(TDS_CREATE_IMAGEDB), 1);
	menu[VIEW_CCTVLIVE].AddItem(IDM_CCTVLIVE_CONFIG, theApp.multiLang->GetTextItem(TDS_NVR_CONFIG), 2);
	menu[VIEW_CCTVLIVE].AddItem(IDM_CCTVLIVE_FULLREC, theApp.multiLang->GetTextItem(TDS_PLAYBACK), 3);
#endif


	menu[VIEW_TERMINAL].SetImageList(IDB_MENU_02, 30, 6, RGB(255,0,206));
	menu[VIEW_TERMINAL].AddItem(IDM_TERMINAL_INSERT, theApp.multiLang->GetTextItem(TDS_ADD_TERMINAL), 1);
	menu[VIEW_TERMINAL].AddItem(IDM_TERMINAL_DELETE, theApp.multiLang->GetTextItem(TDS_DELETE_TERMINAL), 3);
	menu[VIEW_TERMINAL].AddItem(IDM_FW_DOWNLOAD, theApp.multiLang->GetTextItem(TDS_UPGRADE_FIRMWARE), 7);
	menu[VIEW_TERMINAL].AddItem(IDM_SET_TERMINAL, theApp.multiLang->GetTextItem(TDS_SETUP_TERMINAL), 4);

	//menu2.SetImageList(IDB_MENU_02, 30, 6, RGB(255,0,206));
	//menu2.AddItem(IDM_TERMINAL_INSERT, theApp.multiLang->GetTextItem(TDS_ADD_TERMINAL), 1);
	//menu2.AddItem(IDM_TERMINAL_DELETE, theApp.multiLang->GetTextItem(TDS_DELETE_TERMINAL), 3);
	//menu2.AddItem(IDM_SET_TERMINAL, theApp.multiLang->GetTextItem(TDS_SETUP_TERMINAL), 4);
	menu[VIEW_TERMINAL].AddItem(IDM_SET_ADMIN, theApp.multiLang->GetTextItem(TDS_ASSIGN_TERMINAL), 5);
	//menu2.AddItem(IDM_FW_DOWNLOAD, theApp.multiLang->GetTextItem(TDS_UPGRADE_FIRMWARE), 7);
	menu[VIEW_TERMINAL].AddItem(IDM_USERFILE_DOWNLOAD, theApp.multiLang->GetTextItem(TDC_USERFILE_DOWNLOAD), 8);


	menu[VIEW_EMPLOYE].SetImageList(IDB_MENU_03, 30, 4, RGB(255,0,206));

	menu[VIEW_EMPLOYE].AddItem(IDM_EMPLOYE_INSERT, theApp.multiLang->GetTextItem(TDS_ADD_USER), 1);
	menu[VIEW_EMPLOYE].AddItem(IDM_EMPLOYE_DELETE, theApp.multiLang->GetTextItem(TDS_DELETE_USER), 3);


	menu[VIEW_EMPLOYE].AddItem(IDM_USER_DOWNLOAD, theApp.multiLang->GetTextItem(TDS_SEND_TO_TERMINAL), 2);
	menu[VIEW_EMPLOYE].AddItem(IDM_TERMINAL_USER_MGR, theApp.multiLang->GetTextItem(TDS_TERMINAL_USER_MGR), 4);
	menu[VIEW_EMPLOYE].AddItem(IDM_SEARCH_METHOD_EMPLOYE, theApp.multiLang->GetTextItem(TDC_SEARCH_METHOD_EMPLOYE), 0);
	//Mobilekey
	menu[VIEW_EMPLOYE].AddItem(IDM_MOBILEKEY_BATCH, theApp.multiLang->GetTextItem(TDS_MKEY_MANAGEMENT), 5);
#ifdef _EXT_CONTROLLER
	if(sc.exControl.isUsed)
		menu[VIEW_EMPLOYE].AddItem(IDM_EXTERNALCONTROL, theApp.multiLang->GetTextItem(TDS_EXCONTROL), 0);
#endif
	
	menu[VIEW_VISITOR].SetImageList(IDB_MENU_04, 30, 2, RGB(255,0,206));
	menu[VIEW_VISITOR].AddItem(IDM_VISITOR_INSERT, theApp.multiLang->GetTextItem(TDS_ADD_VISITOR), 1);
	menu[VIEW_VISITOR].AddItem(IDM_VISITOR_DELETE, theApp.multiLang->GetTextItem(TDS_DELETE_VISITOR), 3);
	menu[VIEW_VISITOR].AddItem(IDM_SEARCH_METHOD_VISITOR, theApp.multiLang->GetTextItem(TDC_SEARCH_METHOD_VISITOR), 0);

	menu[VIEW_BLACKLIST].SetImageList(IDB_MENU_09, 30, 2, RGB(255,0,206));
	menu[VIEW_BLACKLIST].AddItem(IDM_BLACKLIST_DELETE, theApp.multiLang->GetTextItem(TDC_BLACKLIST_DELETE), 3);
	menu[VIEW_BLACKLIST].AddItem(IDM_BLACKLIST_DOWNLOAD, theApp.multiLang->GetTextItem(TDC_BLACKLIST_DOWNLOAD), 4);

	menu[VIEW_ACCESS].SetImageList(IDB_MENU_05, 30, 6, RGB(255,0,206));
	menu[VIEW_ACCESS].AddItem(IDM_AC_TIMEZONE, theApp.multiLang->GetTextItem(TDS_ADD_AC_TIMEZONE), 1);
	menu[VIEW_ACCESS].AddItem(IDM_AC_ACCESSTIME, theApp.multiLang->GetTextItem(TDS_ADD_AC_ACCESSTIME), 2);
	menu[VIEW_ACCESS].AddItem(IDM_AC_ACCESSAREA, theApp.multiLang->GetTextItem(TDS_ADD_AC_ACCESSAREA), 3);
	menu[VIEW_ACCESS].AddItem(IDM_AC_ACCESSGROUP, theApp.multiLang->GetTextItem(TDS_ADD_AC_ACCESSGROUP), 4);
	menu[VIEW_ACCESS].AddItem(IDM_AC_DELETE, theApp.multiLang->GetTextItem(TDS_DELETE), 5);
	menu[VIEW_ACCESS].AddItem(IDM_AC_DOWNLOAD, theApp.multiLang->GetTextItem(TDS_SEND_TO_TERMINAL), 6);

	menu[VIEW_MAPIMAGE].SetImageList(IDB_MENU_06, 30, 3, RGB(255,0,206));
	menu[VIEW_MAPIMAGE].AddItem(IDM_MAP_EVENT_LOG, theApp.multiLang->GetTextItem(TDC_MAP_EVENT_LOG), 2);
	menu[VIEW_MAPIMAGE].AddItem(IDM_MAP_SET_TERMINAL, theApp.multiLang->GetTextItem(TDS_TITLE_MAPSETTERMINAL), 0);
	menu[VIEW_MAPIMAGE].AddItem(IDM_MAP_SET_DRAWING, theApp.multiLang->GetTextItem(TDS_TITLE_MAPSETDRAWING), 1);


	if(sc.bUnisWork)
	{
		menu[VIEW_WORK].SetImageList(IDB_MENU_08, 30, 10, RGB(255,0,206));
		menu[VIEW_WORK].AddItem(IDM_SET_SPECIAL_SHIFT, theApp.multiLang->GetTextItem(TDS_SET_SPECIAL_SHIFT), 0);
		menu[VIEW_WORK].AddItem(IDM_EXEC_WORK_PROCESS, theApp.multiLang->GetTextItem(TDS_EXEC_WORK_PROCESS), 1);
		menu[VIEW_WORK].AddItem(IDM_MODIFY_WORK_RESULT, theApp.multiLang->GetTextItem(TDS_MODIFY_WORK_RESULT), 2);
		menu[VIEW_WORK].AddItem(IDM_OUTPUT_PERIOD_RESULT, theApp.multiLang->GetTextItem(TDS_OUTPUT_PERIOD_RESULT), 3);
		menu[VIEW_WORK].AddItem(IDM_OUTPUT_PERSON_RESULT, theApp.multiLang->GetTextItem(TDS_OUTPUT_PERSON_RESULT), 10);
		menu[VIEW_WORK].AddItem(IDM_OUTPUT_WORK_STATE, theApp.multiLang->GetTextItem(TDS_OUTPUT_WORK_STATE), 4);
		menu[VIEW_WORK].AddItem(IDM_OUTPUT_EXCEPT_RECORD, theApp.multiLang->GetTextItem(TDS_OUTPUT_EXCEPT_RECORD), 5);
		menu[VIEW_WORK].AddItem(IDM_EXEC_WORK_SUMMARY, theApp.multiLang->GetTextItem(TDS_EXEC_WORK_SUMMARY), 6);
		menu[VIEW_WORK].AddItem(IDM_MODIFY_WORK_SUMMARY, theApp.multiLang->GetTextItem(TDS_MODIFY_WORK_SUMMARY), 7);
		menu[VIEW_WORK].AddItem(IDM_OUTPUT_PERIOD_SUMMARY, theApp.multiLang->GetTextItem(TDS_OUTPUT_PERIOD_SUMMARY), 8);
		menu[VIEW_WORK].AddItem(IDM_OUTPUT_PERSON_SUMMARY, theApp.multiLang->GetTextItem(TDS_OUTPUT_PERSON_SUMMARY), 11);
		menu[VIEW_WORK].AddItem(IDM_TRANS_WORK_RESULT, theApp.multiLang->GetTextItem(TDS_TRANS_WORK_RESULT), 9);
	}

	if(sc.bUnisMeal)
	{
		menu[VIEW_MEAL].SetImageList(IDB_MENU_10, 30, 5, RGB(255,0,206));
		menu[VIEW_MEAL].AddItem(IDM_OUTPUT_MEAL_HISTORY, theApp.multiLang->GetTextItem(TDS_OUTPUT_MEAL_HISTORY), 0);
		menu[VIEW_MEAL].AddItem(IDM_OUTPUT_MEAL_POST, theApp.multiLang->GetTextItem(TDS_OUTPUT_MEAL_POST),1);
		menu[VIEW_MEAL].AddItem(IDM_OUTPUT_MEAL_PERSON, theApp.multiLang->GetTextItem(TDS_OUTPUT_MEAL_PERSON),1);
		menu[VIEW_MEAL].AddItem(IDM_MEAL_ADD_CODE, theApp.multiLang->GetTextItem(TDS_MEAL_ADD_CODE),2);
		menu[VIEW_MEAL].AddItem(IDM_MEAL_ADD_MEALCODE, theApp.multiLang->GetTextItem(TDS_MEAL_ADD_MEALCODE),3);
		menu[VIEW_MEAL].AddItem(IDM_SET_MEALPAY, theApp.multiLang->GetTextItem(TDS_SET_MEALPAY),4);
	}

//	int nMenu = AfxGetApp()->GetProfileInt("Position", "Menu", 0);
//	cf.SelectFolder(0); // 처음 폴더 무조건 연다

	//menu1.ShowWindow(SW_HIDE);
	//menu1.DestroyWindow();
	return 0;
}



