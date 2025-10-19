// InfoTerminalDlg.cpp : implementation file
//

#include "stdafx.h"
#include APP_HEADER_FILE
#include "InfoTerminalDlg.h"
#include "MainFrm.h"
#include "ViewTerminal.h"
#include "GlobalFunc.h"
#include "Util.h"
#include "../Common/UCMultiLang/UCMultiLang.h"
#include "ViewMonitor.h"
#include "ViewEmploye.h"
#include "ViewPeopleCount.h"
#include "viewcctvlive.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

extern System_Config	sc;
/////////////////////////////////////////////////////////////////////////////
// CInfoTerminalDlg

void CInfoTerminalDlg::RefreshControls()
{
	// Text 변경
	GetDlgItem(IDC_ST_ID)->SetWindowText(theApp.multiLang->GetTextItem(TDS_ID));
	GetDlgItem(IDC_ST_NAME)->SetWindowText(theApp.multiLang->GetTextItem(TDS_NAME));
	GetDlgItem(IDC_ST_OFFICE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_BRANCH));
	GetDlgItem(IDC_ST_PLACE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_LOCATION));
	GetDlgItem(IDC_ST_REMARK)->SetWindowText(theApp.multiLang->GetTextItem(TDS_OTHER));
	GetDlgItem(IDC_ST_REGDATE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_REGDATE));
	GetDlgItem(IDC_ST_PASSBACK)->SetWindowText(theApp.multiLang->GetTextItem(TDS_ANTIPASSBACK));
	GetDlgItem(IDC_ST_AREAIN)->SetWindowText(theApp.multiLang->GetTextItem(TDS_ZONE_ENTER));
	GetDlgItem(IDC_ST_AREAOUT)->SetWindowText(theApp.multiLang->GetTextItem(TDS_ZONE_EXIT));
	GetDlgItem(IDC_ST_ABLEADMIN)->SetWindowText(theApp.multiLang->GetTextItem(TDS_UNASSIGNED_ADMIN));
	GetDlgItem(IDC_ST_SELECTADMIN)->SetWindowText(theApp.multiLang->GetTextItem(TDS_ASSIGNED_ADMIN));
	GetDlgItem(IDC_CH_FNWORK)->SetWindowText(theApp.multiLang->GetTextItem(TDS_TIME_ATTENDANCE));
	GetDlgItem(IDC_CH_FNMEAL)->SetWindowText(theApp.multiLang->GetTextItem(TDS_MEAL));
	GetDlgItem(IDC_CH_FNSCHOOL)->SetWindowText(theApp.multiLang->GetTextItem(TDS_SCHOOL));
	GetDlgItem(IDC_ST_INSTALL_TYPE)->SetWindowText(theApp.multiLang->GetTextItem(TDC_INSTALL_TYPE));
	GetDlgItem(IDC_ST_TERMINAL_TYPE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_TYPE));

	GetDlgItem(IDC_ST_REMOTE_CTRL)->SetWindowText(theApp.multiLang->GetTextItem(TDC_DOOR_REMOTE_CTRL));
	GetDlgItem(IDC_CHK_TIMEZONE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_TIMEZONE));
	
	GetDlgItem(IDC_BT_CLOSE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_CLOSE));
	
	if(procType == JOB_PROC_INSERT)
	{
		SetWindowText(theApp.multiLang->GetTextItem(TDS_TITLE_TERMINAL_INSERT));
		GetDlgItem(IDC_BT_PROCESS)->SetWindowText(theApp.multiLang->GetTextItem(TDM_ADD));
	}
	else
	{
		SetWindowText(theApp.multiLang->GetTextItem(TDS_TITLE_TERMINAL_MODIFY));
		GetDlgItem(IDC_BT_PROCESS)->SetWindowText(theApp.multiLang->GetTextItem(TDM_MODIFY));
	}

	GetDlgItem(IDC_FR_BASICTERMINAL)->SetWindowText(theApp.multiLang->GetTextItem(TDS_BASIC_INFO));
	GetDlgItem(IDC_FR_PASSBACK)->SetWindowText(theApp.multiLang->GetTextItem(TDS_ANTIPASSBACK));
	GetDlgItem(IDC_FR_ADMIN)->SetWindowText(theApp.multiLang->GetTextItem(TDS_ASSIGN_ADMIN));
	GetDlgItem(IDC_FR_FUNCTION)->SetWindowText(theApp.multiLang->GetTextItem(TDS_FUNCTION));//TDS_TERMINAL_FUNCTION));

	GetDlgItem(IDC_CHK_SOFTPASSBACK)->SetWindowText(theApp.multiLang->GetTextItem(TDS_SOFT_PASSBACK));
	// Button 변경

	VERIFY(m_btnClose.Attach(IDC_BT_CLOSE, this, BUTTONCOLOR, BLACK, DKGRAY));
	VERIFY(m_btnProcess.Attach(IDC_BT_PROCESS, this, BUTTONCOLOR, BLACK, DKGRAY));
	VERIFY(m_btnAdd1.Attach(IDC_BT_LISTADD1, this, BUTTONCOLOR, BLACK, DKGRAY));
	VERIFY(m_btnAdd2.Attach(IDC_BT_LISTADD2, this, BUTTONCOLOR, BLACK, DKGRAY));
	VERIFY(m_btnDel1.Attach(IDC_BT_LISTDEL1, this, BUTTONCOLOR, BLACK, DKGRAY));
	VERIFY(m_btnDel2.Attach(IDC_BT_LISTDEL2, this, BUTTONCOLOR, BLACK, DKGRAY));

	//DVR
	GetDlgItem(IDC_GB_DVRINFO)->SetWindowText(theApp.multiLang->GetTextItem(TDS_SET_DVR));
	GetDlgItem(IDC_ED_DVRIP)->EnableWindow(FALSE);
	//~DVR

	// Frame 변경
	/*
	m_frTerminal.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE) 
		.SetBackgroundColor(BACKCOLOR).SetBorderColor(FRAMEBORDER);
	m_frPassback.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE) 
		.SetBackgroundColor(BACKCOLOR).SetBorderColor(FRAMEBORDER);
	m_frAdmin.SetCatptionTextColor(FRAMETEXT2).SetFontBold(TRUE)
		.SetBackgroundColor(BACKCOLOR).SetBorderColor(FRAMEBORDER);
	m_frFunction.SetCatptionTextColor(FRAMETEXT2).SetFontBold(TRUE)
		.SetBackgroundColor(BACKCOLOR).SetBorderColor(FRAMEBORDER);
	*/
	
}

CInfoTerminalDlg::CInfoTerminalDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CInfoTerminalDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CInfoTerminalDlg)
	m_id = _T("");
	m_name = _T("");
	m_remark = _T("");
	m_office = _T("");
	m_areain = _T("");
	m_areaout = _T("");
	m_passback = -1;
	m_regdate = COleDateTime::GetCurrentTime();
	m_fnmeal = FALSE;
	m_fnwork = FALSE;
	m_fnschool = FALSE;
	m_place = _T("");
	m_remote = -1;
	m_strLocalTime = _T("");
	m_installType = -1;
	m_dvrIP = _T("");
	//}}AFX_DATA_INIT
}

void CInfoTerminalDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CInfoTerminalDlg)
	DDX_Control(pDX, IDC_CB_CH2, m_cbCH2);
	DDX_Control(pDX, IDC_CB_CH1, m_cbCH1);
	DDX_Control(pDX, IDC_CB_DVRID, m_cbDVRID);
	DDX_Control(pDX, IDC_CB_TERMINAL_TYPE, m_cbTerminalType);
	DDX_Control(pDX, IDC_CHK_SOFTPASSBACK, m_chkSoftPassback);
	DDX_Control(pDX, IDC_CHK_TIMEZONE, m_chkTimeZone);
	DDX_Control(pDX, IDC_CB_TIME_ZONE, m_cbTimeZone);
	DDX_Control(pDX, IDC_LC_SELECT, m_select);
	DDX_Control(pDX, IDC_LC_ABLE, m_able);
	DDX_Text(pDX, IDC_ED_ID, m_id);
	DDX_Text(pDX, IDC_ED_NAME, m_name);
	DDX_Text(pDX, IDC_ED_REMARK, m_remark);
	DDX_CBString(pDX, IDC_CB_OFFICE, m_office);
	DDX_CBString(pDX, IDC_CB_AREAIN, m_areain);
	DDX_CBString(pDX, IDC_CB_AREAOUT, m_areaout);
	DDX_CBIndex(pDX, IDC_CB_PASSBACK, m_passback);
	DDX_DateTimeCtrl(pDX, IDC_DT_REGDATE, m_regdate);
	DDX_Check(pDX, IDC_CH_FNMEAL, m_fnmeal);
	DDX_Check(pDX, IDC_CH_FNWORK, m_fnwork);
	DDX_Check(pDX, IDC_CH_FNSCHOOL, m_fnschool);
	DDX_Text(pDX, IDC_ED_PLACE, m_place);
	DDX_CBIndex(pDX, IDC_CB_REMOTE_CTRL, m_remote);
	DDX_Text(pDX, IDC_ST_LOCAL_TIME, m_strLocalTime);
	DDX_CBIndex(pDX, IDC_CB_INSTALL_TYPE, m_installType);
	DDX_Text(pDX, IDC_ED_DVRIP, m_dvrIP);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CInfoTerminalDlg, CDialog)
	//{{AFX_MSG_MAP(CInfoTerminalDlg)
	ON_BN_CLICKED(IDC_BT_CLOSE, OnBtClose)
	ON_NOTIFY(NM_DBLCLK, IDC_LC_ABLE, OnDblclkLcAble)
	ON_NOTIFY(NM_DBLCLK, IDC_LC_SELECT, OnDblclkLcSelect)
	ON_WM_CTLCOLOR()
	ON_BN_CLICKED(IDC_BT_LISTADD1, OnBtListAdd1)
	ON_BN_CLICKED(IDC_BT_LISTADD2, OnBtListAdd2)
	ON_BN_CLICKED(IDC_BT_LISTDEL1, OnBtListDel1)
	ON_BN_CLICKED(IDC_BT_LISTDEL2, OnBtListDel2)
	ON_BN_CLICKED(IDC_BT_PROCESS, OnBtProcess)
	ON_CBN_SELCHANGE(IDC_CB_OFFICE, OnSelchangeCbOffice)
	ON_WM_TIMER()
	ON_CBN_SELCHANGE(IDC_CB_TIME_ZONE, OnSelchangeCbTimeZone)
	ON_CBN_SELCHANGE(IDC_CB_TERMINAL_TYPE, OnSelchangeCbTerminalType)
	ON_CBN_SELCHANGE(IDC_CB_DVRID, OnSelchangeCbDvrid)
	//}}AFX_MSG_MAP
	ON_MESSAGE(UM_SOCKET_RECEIVE, OnSocketReceive)
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CInfoTerminalDlg message handlers
BOOL CInfoTerminalDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	RefreshControls();

	theApp.pSocket->RegisterWnd(this->m_hWnd);

	// Edit 입력 자릿수 결정
	if(sc.uidCipher > 0) ((CEdit*)GetDlgItem(IDC_ED_ID))->SetLimitText(sc.tidCipher);
	else ((CEdit*)GetDlgItem(IDC_ED_ID))->SetLimitText(MAX_GATEIDEDITSIZE);
	((CEdit*)GetDlgItem(IDC_ED_NAME))->SetLimitText(SIZE_NAME);
	((CEdit*)GetDlgItem(IDC_ED_PLACE))->SetLimitText(SIZE_PLACE);
	((CEdit*)GetDlgItem(IDC_ED_REMARK))->SetLimitText(SIZE_REMARK);

	((CComboBox*)GetDlgItem(IDC_CB_PASSBACK))->AddString(theApp.multiLang->GetTextItem(TDS_NOTUSE));
	((CComboBox*)GetDlgItem(IDC_CB_PASSBACK))->AddString(theApp.multiLang->GetTextItem(TDS_PASSBACK1));
	((CComboBox*)GetDlgItem(IDC_CB_PASSBACK))->AddString(theApp.multiLang->GetTextItem(TDS_PASSBACK2));

	((CComboBox*)GetDlgItem(IDC_CB_INSTALL_TYPE))->AddString(theApp.multiLang->GetTextItem(TDC_FIXED));
	((CComboBox*)GetDlgItem(IDC_CB_INSTALL_TYPE))->AddString(theApp.multiLang->GetTextItem(TDC_PORTABLE));

	((CDateTimeCtrl*)GetDlgItem(IDC_DT_REGDATE))->SetFormat(theApp.multiLang->GetTextItem(TDF_SET_DTYMDHMS0));

	((CComboBox*)GetDlgItem(IDC_CB_REMOTE_CTRL))->AddString(theApp.multiLang->GetTextItem(TDC_DOOR_REMOTE_CTRL0));
	((CComboBox*)GetDlgItem(IDC_CB_REMOTE_CTRL))->AddString(theApp.multiLang->GetTextItem(TDC_DOOR_REMOTE_CTRL1));
	((CComboBox*)GetDlgItem(IDC_CB_REMOTE_CTRL))->AddString(theApp.multiLang->GetTextItem(TDC_DOOR_REMOTE_CTRL2));

	((CComboBox*)GetDlgItem(IDC_CB_TERMINAL_TYPE))->AddString(theApp.multiLang->GetTextItem(TDS_NORMAL));
	((CComboBox*)GetDlgItem(IDC_CB_TERMINAL_TYPE))->AddString(theApp.multiLang->GetTextItem(TDS_CONTROLLER));
	((CComboBox*)GetDlgItem(IDC_CB_TERMINAL_TYPE))->AddString(theApp.multiLang->GetTextItem(TDC_DUMMY_READER));

	m_able.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT);
	m_able.InsertColumn(0, theApp.multiLang->GetTextItem(TDS_ADMINID), LVCFMT_LEFT, 100);
	m_able.InsertColumn(1, theApp.multiLang->GetTextItem(TDS_NAME), LVCFMT_LEFT, 160);
	// Row의 간격을 넓이기 위해 사용
	CImageList m_image1;
	m_image1.Create(1,15,ILC_COLORDDB,1,0); 
	m_able.SetImageList(&m_image1,LVSIL_SMALL); 
	
	m_select.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT);
	m_select.InsertColumn(0, theApp.multiLang->GetTextItem(TDS_ADMINID), LVCFMT_LEFT, 100);
	m_select.InsertColumn(1, theApp.multiLang->GetTextItem(TDS_NAME), LVCFMT_LEFT, 160);
	// Row의 간격을 넓이기 위해 사용
	CImageList m_image2;
	m_image2.Create(1,15,ILC_COLORDDB,1,0); 
	m_select.SetImageList(&m_image2,LVSIL_SMALL); 
	
	RefreshContent();

	if(procType == JOB_PROC_INSERT) InitializeData();
	else if(procType == JOB_PROC_MODIFY) RefreshData(d_id);

	// 권한 처리
	if(sc.logon.auth.mgrScope == 1) // 사업장 관리자
	{
		GetDlgItem(IDC_CB_OFFICE)->EnableWindow(FALSE);
	}
	SetTimer(1, 1000, NULL);
	return TRUE;
}

void CInfoTerminalDlg::RefreshContent()
{
	SetCodeNameToCombo(GetDlgItem(IDC_CB_OFFICE), sc.listOffice);
	GetCodeNameToCombo(GetDlgItem(IDC_CB_AREAIN), theApp.udb, "cPassback", "order by c_code");
	GetCodeNameToCombo(GetDlgItem(IDC_CB_AREAOUT), theApp.udb, "cPassback", "order by c_code");

	m_objTzi.SetTimeZoneToCombo(GetDlgItem(IDC_CB_TIME_ZONE));

	m_cbTerminalType.SetCurSel(0);

	//DVR
	CString str;
	m_cbDVRID.AddString(theApp.multiLang->GetTextItem(TDC_WT0TIME));

	theApp.m_DVRInfoIter = theApp.m_mapDVRInfo.begin();
	for( ; theApp.m_DVRInfoIter != theApp.m_mapDVRInfo.end(); )
	{
		DVRINFO *pDVRInfo = theApp.m_DVRInfoIter->second;
		if(pDVRInfo)
		{
			str.Format("%d", pDVRInfo->dvrID);
			m_cbDVRID.AddString(str);
		}		
		theApp.m_DVRInfoIter++;
	}
	m_cbDVRID.SetCurSel(0);
	
	//DVR Channel
	for(int i = 0; i <= 16; i++)
	{
		if(i == 0)
		{
			str.Format("%s", theApp.multiLang->GetTextItem(TDC_WT0TIME));	//지정없음
		}
		else
		{
			str.Format("%d", i);
		}		
		m_cbCH1.AddString(str);
		m_cbCH2.AddString(str);
	}
	m_cbCH1.SetCurSel(0);
	m_cbCH2.SetCurSel(0);	
	//~DVR
	
	UpdateData(FALSE);
}

void CInfoTerminalDlg::InitializeData()
{
//	m_id = Val2Str(GetBlankID(), sc.tidCipher); // 다음 빈자리 ID
	RequestBlankID(); // 다음 빈자리 ID 서버에게 요청함 by kks
	m_name = "";
	m_fnwork = m_fnmeal = m_fnschool = 0;
	m_remote = 0;
	m_regdate = COleDateTime::GetCurrentTime();
	// 권한 처리
	if(sc.logon.auth.mgrScope == 2) // 전체 관리자
	{
		m_office = NONE_DEFINED;
	}
	else if(sc.logon.auth.mgrScope == 1) // 사업장 관리자
	{
		m_office = sc.logon.cOffice;
	}
	m_remark = "";
	m_passback = 0;
	m_installType = 0;
	m_areain = NONE_DEFINED;
	m_areaout = NONE_DEFINED;
	TimeZoneInfo tzi;
	if(m_objTzi.GetCurrentTimeZone(tzi) == TRUE)
	{
		int nItem = m_cbTimeZone.FindString(0, tzi.szDisplayName);
		m_cbTimeZone.SetCurSel(nItem);
		m_tziNative = tzi.TziNative();
	}

	SetAbleAdminList(); // 단말관리자 리스트에 표시
	UpdateData(FALSE);
}

void CInfoTerminalDlg::RefreshData(long id)
{
	CString	str;

	if(id > 0) // // 기존 단말기 셋팅
	{
		d_id = id;
		d_remote = 0;	// 기본값 지정

		d_tzBias = 0xFFFFFFFF;
		d_tzIndex = 0xFFFFFFFF;
		memset(d_tzKeyName, 0x00, sizeof(d_tzKeyName));
		
		CString	str;
		str.Format("where L_ID = %d", d_id);


		BYTE retVal = theApp.udb.dbRecordRead("tTerminal", 22, str,		//DVR : 19->22
						"C_Name", COL_VCHAR, d_name, sizeof d_name, &l_name,
						"L_FnWork", COL_LONG, &d_fnwork, sizeof d_fnwork, &l_fnwork,
						"L_Fnmeal", COL_LONG, &d_fnmeal, sizeof d_fnmeal, &l_fnmeal,
						"L_Fnschool", COL_LONG, &d_fnschool, sizeof d_fnschool, &l_fnschool,
						"C_Office", COL_VCHAR, d_office, sizeof d_office, &l_office,
						"L_Passback", COL_LONG, &d_passback, sizeof d_passback, &l_passback,
						"L_InstallType", COL_LONG, &d_installType, sizeof d_installType, &l_installType,
						"C_AreaIn", COL_CHAR, d_areain, sizeof d_areain, &l_areain,
						"C_AreaOut", COL_CHAR, d_areaout, sizeof d_areaout, &l_areaout,
						"L_RemoteCtrl", COL_LONG, &d_remote, sizeof d_remote, &l_remote,
						"C_Regdate", COL_CHAR, d_regdate, sizeof d_regdate, &l_regdate,
						"C_Place", COL_VCHAR, d_place, sizeof d_place, &l_place,
						"C_Remark", COL_VCHAR, d_remark, sizeof d_remark, &l_remark,
						"L_tzUseFlag", COL_LONG, &d_tzUseFlag, sizeof d_tzBias, &l_tzUseFlag,
						"L_tzBias", COL_LONG, &d_tzBias, sizeof d_tzBias, &l_tzBias,
						"L_tzIndex", COL_LONG, &d_tzIndex, sizeof d_tzIndex, &l_tzIndex,
						"C_tzKeyName", COL_VCHAR, d_tzKeyName, sizeof d_tzKeyName, &l_tzKeyName,
						"L_SoftPassback", COL_LONG, &d_softPassback, sizeof d_softPassback, &l_softPassback,
						"L_Type", COL_LONG, &d_TerminalType, sizeof d_TerminalType, &l_TerminalType,
						//DVR
						"L_DVRID", COL_LONG, &d_dvrID, sizeof d_dvrID, &l_dvrID,
						"L_Chnl1", COL_LONG, &d_chnl1, sizeof d_chnl1, &l_chnl1,
						"L_Chnl2", COL_LONG, &d_chnl2, sizeof d_chnl2, &l_chnl2
						//~DVR
						);

		if(retVal == RSP_OK) // Record Get OK
		{
			//DVR
			SetDVRInfo(1, d_id);
			//~DVR
		}
		else if(retVal == RSP_NODATA) // Record None
		{
			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_MSG_NOTFOUND));
			//관련 자료 삭제
			str.Format("where L_TID = %d", d_id);
			theApp.udb.dbRecordDelete("iTerminalAdmin", str);
			theApp.udb.dbRecordDelete("iCantTerminal", str);
			theApp.udb.dbRecordDelete("iAccessArea", str);
			theApp.udb.dbRecordDelete("iAcceptTime", str);
			theApp.udb.dbRecordDelete("tCmdDown", str);
			theApp.udb.dbRecordDelete("iZoneInfo", str);
			return;
		}
		else //Error
		{
			theApp.udb.ErrorMessage("[R:tTerminal] Fail to Refresh Terminal");
			return;
		}
	}

	SetDataToView();	// View에 단말기 Data Setting
	SetAbleAdminList(); // 단말관리자 리스트에 표시
	MoveSelectedAdminList();
	
	// 권한 처리
	if(sc.logon.auth.mgrScope == 1) // 사업장 관리자
	{
		GetDlgItem(IDC_CB_OFFICE)->EnableWindow(FALSE);
	}


	UpdateData(FALSE);
}

void CInfoTerminalDlg::SetDataToView()
{
	CString	str;

	m_id = Val2Str(d_id, sc.tidCipher);
	m_name = d_name;
	m_fnwork = d_fnwork;
	m_fnmeal = d_fnmeal;
	m_fnschool = d_fnschool;
	str = d_regdate;
	if(str.GetLength() > 0)
		m_regdate = COleDateTime(atoi(str.Mid(0,4)), atoi(str.Mid(4,2)), atoi(str.Mid(6,2)), atoi(str.Mid(8,2)), atoi(str.Mid(10,2)), atoi(str.Mid(12,2)));
	else
		m_regdate= COleDateTime::GetCurrentTime();
	m_office = d_office;
	m_passback = d_passback;
	m_installType = d_installType;
	m_areain = d_areain;
	m_areaout = d_areaout;
	m_remote = d_remote;
	m_place = d_place;
	m_remark = d_remark;
	if(d_tzUseFlag < 0) d_tzUseFlag = 0;
	m_chkTimeZone.SetCheck(d_tzUseFlag);
	m_chkSoftPassback.SetCheck(d_softPassback);

	if(d_TerminalType == 2)
	{
		m_cbTerminalType.SetCurSel(1); // Controller
		((CComboBox*)GetDlgItem(IDC_CB_AREAIN))->EnableWindow(FALSE);
		((CComboBox*)GetDlgItem(IDC_CB_AREAOUT))->EnableWindow(FALSE);
		GetDlgItem(IDC_CHK_SOFTPASSBACK)->EnableWindow(FALSE);
	}
	else
	{
		m_cbTerminalType.SetCurSel(0); // Normal or Dummy
		((CComboBox*)GetDlgItem(IDC_CB_AREAIN))->EnableWindow(TRUE);
		((CComboBox*)GetDlgItem(IDC_CB_AREAOUT))->EnableWindow(TRUE);
		GetDlgItem(IDC_CHK_SOFTPASSBACK)->EnableWindow(TRUE);
	}


	TimeZoneInfo tzi; memset(&tzi, 0, sizeof(TimeZoneInfo));
	//if(m_objTzi.FindTimeZoneFromIndex(d_tzIndex, d_tzBias, tzi) == TRUE)
	if(m_objTzi.FindTimeZoneFromKeyName(d_tzKeyName, d_tzBias, tzi) == TRUE)
	{
		int nItem = m_cbTimeZone.FindString(0, tzi.szDisplayName);
		m_cbTimeZone.SetCurSel(nItem);
		m_tziNative = tzi.TziNative();
	}
	else
	{
		if(m_objTzi.GetCurrentTimeZone(tzi) == TRUE)
		{
			int nItem = m_cbTimeZone.FindString(0, tzi.szDisplayName);
			m_cbTimeZone.SetCurSel(nItem);
			m_tziNative = tzi.TziNative();
		}
	}
	UpdateData(FALSE);

}

void CInfoTerminalDlg::GetDataFromView()
{
	d_id = atoi(m_id); l_id = 4;
	l_name = sprintf(d_name, m_name);
	d_fnwork = m_fnwork; l_fnwork = 4;
	d_fnmeal = m_fnmeal; l_fnmeal = 4;
	d_fnschool = m_fnschool; l_fnschool = 4;
	l_office = sprintf(d_office, m_office.Left(GetCodeSize(m_office)));
	d_passback = m_passback; l_passback = 4;
	d_installType = m_installType; l_installType = 4;
	l_areain = sprintf(d_areain, m_areain.Mid(0, 4));
	l_areaout = sprintf(d_areaout, m_areaout.Mid(0, 4));
	d_remote = m_remote; l_remote = 4;
	l_place = sprintf(d_place, m_place);
	l_regdate = sprintf(d_regdate,"%04d%02d%02d%02d%02d%02d", 
		m_regdate.GetYear(), m_regdate.GetMonth(), m_regdate.GetDay(), 
		m_regdate.GetHour(), m_regdate.GetMinute(), m_regdate.GetSecond());
	l_version = sprintf(d_version, "0000");
	l_remark = sprintf(d_remark, m_remark);

	l_tzUseFlag = l_tzBias = l_tzIndex = 4;
	d_tzUseFlag = m_chkTimeZone.GetCheck();
	d_softPassback = m_chkSoftPassback.GetCheck();
	l_softPassback = sizeof(LONG);

	int cbType = m_cbTerminalType.GetCurSel();
	if(cbType == 0)
		d_TerminalType = 0; // Normal
	else if(cbType == 1) 
		d_TerminalType = 2; // Controller
	else if(cbType == 2) 
		d_TerminalType = 3; // Dummy on controller

	OnSelchangeCbTimeZone();

}

void CInfoTerminalDlg::MoveSelectedAdminList()
{
	m_select.DeleteAllItems();

	bool	bResult = true;
	BYTE	retVal;
	long	d_uid, l_uid;

	CString	str;
	str.Format("where L_TID = %d", atol(m_id));
	retVal = theApp.udb.dbFetchRead("iTerminalAdmin", 1, str,
			"L_UID", COL_LONG, &d_uid, sizeof d_uid, &l_uid);
	while(retVal == RSP_OK)
	{
		retVal = theApp.udb.dbFetchGet();
		if(retVal == RSP_OK)
		{
			// Able List에 있으면  Select List로 이동
			str = Val2Str(d_uid, sc.uidCipher);
			LVFINDINFO	lvfi;
			lvfi.flags = LVFI_STRING;
			lvfi.psz = str.GetBuffer(0);
			int nItem = m_able.FindItem(&lvfi);
			if(nItem >= 0) // Exsit ==> Select 로 이동
			{
				m_select.InsertItem(0, m_able.GetItemText(nItem, 0));
				m_select.SetItemText(0, 1, m_able.GetItemText(nItem, 1));
				m_able.DeleteItem(nItem);
			}
		}
	}
	if(retVal == RSP_ERROR)
	{
		theApp.udb.ErrorMessage("[FR:iTerminalAdmin] Fail to get Terminal Admin.!!!");
		bResult = false;
	}
	theApp.udb.dbFetchEnd();

	m_select.SortTextItems(0, TRUE);
}

void CInfoTerminalDlg::OnBtClose() 
{
	KillTimer(1);
	EndDialog(0);
}

void CInfoTerminalDlg::OnBtListAdd1() 
{
	int nitem;
	while((nitem = m_able.GetNextItem(-1, LVNI_SELECTED)) != -1)
	{
		m_select.InsertItem(0, m_able.GetItemText(nitem, 0));
		m_select.SetItemText(0, 1, m_able.GetItemText(nitem, 1));
		m_able.DeleteItem(nitem);
	}
	m_select.SortTextItems(0, TRUE);
	
}

void CInfoTerminalDlg::OnBtListAdd2() 
{
	int nitem = m_able.GetItemCount();
	for(int i = nitem-1; i >= 0; i--)
	{
		m_select.InsertItem(0, m_able.GetItemText(i, 0));
		m_select.SetItemText(0, 1, m_able.GetItemText(i, 1));
	}
	m_able.DeleteAllItems();
	m_select.SortTextItems(0, TRUE);
	
}

void CInfoTerminalDlg::OnBtListDel1() 
{
	int nitem;
	while((nitem = m_select.GetNextItem(-1, LVNI_SELECTED)) != -1)
	{
		m_able.InsertItem(0, m_select.GetItemText(nitem, 0));
		m_able.SetItemText(0, 1, m_select.GetItemText(nitem, 1));
		m_select.DeleteItem(nitem);
	}
	m_able.SortTextItems(0, TRUE);
}

void CInfoTerminalDlg::OnBtListDel2() 
{
	int nitem = m_select.GetItemCount();
	for(int i = nitem-1; i >= 0; i--)
	{
		m_able.InsertItem(0, m_select.GetItemText(i, 0));
		m_able.SetItemText(0, 1, m_select.GetItemText(i, 1));
	}
	m_select.DeleteAllItems();
	m_able.SortTextItems(0, TRUE);
}

bool CInfoTerminalDlg::CheckValidInput(BYTE type)
{
	switch(type)
	{
	case JOB_PROC_INSERT:
		if(!IsRightId(m_id) || atol(m_id) <= 0 || atol(m_id) > MAX_GATEIDNUM)
		{
			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_IDINVALID));
			return FALSE;
		}
		if(m_name.IsEmpty())
		{
			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_NAME));
			return FALSE;
		}
		
		if(!CheckStringLength(GetDlgItem(IDC_ED_NAME), SIZE_NAME)) return false;
		if(!CheckStringLength(GetDlgItem(IDC_ED_PLACE), SIZE_PLACE)) return false;
		if(!CheckStringLength(GetDlgItem(IDC_ED_REMARK), SIZE_REMARK)) return false;

		break;
	case JOB_PROC_MODIFY:
		if(!IsRightId(m_id) || atol(m_id) <= 0 || atol(m_id) > MAX_GATEIDNUM)
		{
			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_IDINVALID));
			return FALSE;
		}

		if(m_name.IsEmpty())
		{
			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_NAME));
			return FALSE;
		}
		
		if(!CheckStringLength(GetDlgItem(IDC_ED_NAME), SIZE_NAME)) return false;
		if(!CheckStringLength(GetDlgItem(IDC_ED_PLACE), SIZE_PLACE)) return false;
		if(!CheckStringLength(GetDlgItem(IDC_ED_REMARK), SIZE_REMARK)) return false;

		break;
	case JOB_PROC_DELETE:
		if(!IsRightId(m_id) || atol(m_id) <= 0 || atol(m_id) > MAX_GATEIDNUM)
		{
			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_IDINVALID));
			return FALSE;
		}
		break;
	}
	return true;
}

void CInfoTerminalDlg::OnDblclkLcAble(NMHDR* pNMHDR, LRESULT* pResult) 
{
	// TODO: Add your control notification handler code here
	OnBtListAdd1();
	*pResult = 0;
}

void CInfoTerminalDlg::OnDblclkLcSelect(NMHDR* pNMHDR, LRESULT* pResult) 
{
	// TODO: Add your control notification handler code here
	OnBtListDel1();
	*pResult = 0;
}

HBRUSH CInfoTerminalDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}


long CInfoTerminalDlg::GetBlankID()
{
	CString	str;
	long	len;
	long	blankID = 1;
	long	regID;

	str.Format("order by L_ID");

	BYTE retVal = theApp.udb.dbFetchRead("tTerminal", 1, str,
					"L_ID", COL_LONG, &regID, sizeof regID, &len);
	while(retVal == RSP_OK)
	{
		retVal = theApp.udb.dbFetchGet();
		if(retVal == RSP_OK)
		{
			if(regID != blankID) break;
			blankID++;
		}
	}
	retVal = theApp.udb.dbFetchEnd();

	if(blankID > MAX_USERIDNUM) blankID = 0;
	return blankID;
}

bool CInfoTerminalDlg::RequestBlankID()
{
	if(!theApp.pSocket) return false;

	PACKET_HEADER	bh;
	memset(&bh, 0x00, LEN_HEADER);
	bh.Start = START_MARK;
	bh.Command = CMD_REQUEST_BLANKID;
	bh.ClientID = sc.cid;
	bh.Param1 = 1; // 단말기 ID 요청
	bh.Param2 = 0;
	bh.ExtraDataLen = 0;
	bh.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&bh);
	bh.ExtraCheckSum = 0;
	theApp.pSocket->SendPacket(bh);
	return true;
}

void CInfoTerminalDlg::OnBtProcess() 
{
	if(procType == JOB_PROC_INSERT) // 단말기 추가
	{
		if(OnBtRegist()) InitializeData();
	}
	else if(procType == JOB_PROC_MODIFY) // 단말기 수정
	{
		if(OnBtModify()) EndDialog(0); // 성공시만 닫음(실패시 재수정토록) by kks

#ifdef _NVR
		((CViewCCTVLive *)theApp.pChildView[VIEW_CCTVLIVE])->GetDeviceInfo();
#endif
	}
}

bool CInfoTerminalDlg::OnBtRegist() 
{
	UpdateData(TRUE);

	if(!CheckNecessaryField()) return false;
	if(!CheckValidInput(JOB_PROC_INSERT)) return false;

	d_id = atol(m_id); l_id = 4;

	bool bResult = true;
	BYTE	retVal;
	CString str;
	str.Format("where L_ID = %d", d_id);
	retVal = theApp.udb.dbRecordRead("tTerminal", 1, str,
				"C_Name", COL_VCHAR, d_name, sizeof d_name, &l_name);
	if(retVal == RSP_NODATA) // None Record with ID
	{ 
		GetDataFromView();

		long d_status = 0;  // 현재상태 단절

		// 위치형상화 초기화
		char d_mapcode[5];
		long l_mapcode = sprintf(d_mapcode, NONE_DEFINED);

		//DVR
		GetDVRInfo();
		//~DVR

		BYTE retVal = theApp.udb.dbRecordWrite("tTerminal", 24,	//DVR : 21->24
			"L_ID", COL_LONG, &d_id, l_id,
			"C_Name", COL_VCHAR, d_name, l_name,
			"L_FnWork", COL_LONG, &d_fnwork, l_fnwork,
			"L_Fnmeal", COL_LONG, &d_fnmeal, l_fnmeal,
			"L_Fnschool", COL_LONG, &d_fnschool, l_fnschool,
			"C_Office", COL_VCHAR, d_office, l_office,
			"L_Passback", COL_LONG, &d_passback, l_passback,
			"L_InstallType", COL_LONG, &d_installType, l_installType,
			"C_AreaIn", COL_CHAR, d_areain, l_areain,
			"C_AreaOut", COL_CHAR, d_areaout, l_areaout,
			"L_RemoteCtrl", COL_LONG, &d_remote, l_remote,
			"C_Regdate", COL_CHAR, d_regdate, l_regdate,
			"C_Place", COL_VCHAR, d_place, l_place,
			"C_Remark", COL_VCHAR, d_remark, l_remark,
			"L_tzUseFlag", COL_LONG, &d_tzUseFlag, l_tzUseFlag,
			"L_tzBias", COL_LONG, &d_tzBias, l_tzBias,
			"L_tzIndex", COL_LONG, &d_tzIndex, l_tzIndex,
			"C_tzKeyName", COL_VCHAR, d_tzKeyName, l_tzKeyName,
			"L_Status", COL_LONG, &d_status, sizeof(LONG),
			"L_SoftPassback", COL_LONG, &d_softPassback, sizeof(LONG),
			"L_Type", COL_LONG, &d_TerminalType, sizeof(LONG),
			//DVR
			"L_DVRID", COL_LONG, &d_dvrID, sizeof(d_dvrID),			
			"L_Chnl1", COL_LONG, &d_chnl1, sizeof(d_chnl1),
			"L_Chnl2", COL_LONG, &d_chnl2, sizeof(d_chnl2)
			//~DVR
			);

		if(retVal == RSP_OK) // OK
		{
			if(theApp.udb.dbType == DB_ACCESS) Sleep(500); // 자료 Commit 시간 확보
			else Sleep(100);

			//DVR
			SetDVRInfo(0, d_id);
			//~DVR

			RefreshTerminalAdmin(); // 해당 단말기의 관리자 DB갱신
//			DBAddCommandInsertGate(d_id, '1', "00002359", NULL, 0, m_nModify);
			DBSaveAuditServerLog(sc.logon.uid, JOB_CLASS_TERMINAL, JOB_PROC_INSERT, Val2Str(d_id, sc.tidCipher));
			UpdateData(FALSE);

			// 리스트에 추가
			((CViewTerminal*)theApp.pChildView[VIEW_TERMINAL])->InsertViewItemWithID(d_id);
			//((CViewPeopleCount*)theApp.pChildView[VIEW_PEOPLE_COUNT])->RefreshTabData(0);
			BroadcastClientModify(JOB_CLASS_TERMINAL, JOB_PROC_INSERT, d_id, 0, 0);
			DeleteAutoDownCommand(JOB_CLASS_TERMINAL, d_id);
			
			//  이동식은 커맨드 생성안함
			if(d_installType != 1) InsertAutoDownList(JOB_CLASS_TERMINAL, JOB_PROC_INSERT, d_id, "", d_office);

			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_DONE_REGIST));
		}
		else
		{
			theApp.udb.ErrorMessage("[W:tTerminal] : Fail to Regist Terminal");
			bResult = false;
		}
	}
	else if(retVal == RSP_OK) // Exist Record
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_MSG_IDDUPLICATE));
		bResult = false;
	}
	else
	{
		theApp.udb.ErrorMessage("[R:tTerminal] : Fail to Regist Terminal");
		bResult = false;
	}
	return bResult;
}

bool CInfoTerminalDlg::OnBtModify() 
{
	UpdateData(TRUE);
	if(!CheckNecessaryField()) return false;
	if(!CheckValidInput(JOB_PROC_MODIFY)) return false;

	//DVR
	GetDVRInfo();
	//~DVR

	d_id = atol(m_id); 
	l_id = 4;

	bool bResult = true;
	BYTE	retVal;
	CString str;
	str.Format("where L_ID = %d", d_id);
	retVal = theApp.udb.dbRecordRead("tTerminal", 1, str,
				"C_Name", COL_VCHAR, d_name, sizeof d_name, &l_name);
	if(retVal == RSP_NODATA) // None Record
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_MSG_NOTFOUND));
		// 관련 자료들 모두 삭제
		str.Format("where L_TID = %d", d_id);
		theApp.udb.dbRecordDelete("iTerminalAdmin", str);
		theApp.udb.dbRecordDelete("iCantTerminal", str);
		theApp.udb.dbRecordDelete("iAccessArea", str);
		theApp.udb.dbRecordDelete("iAcceptTime", str);
		theApp.udb.dbRecordDelete("tCmdDown", str);
	}
	else if(retVal == RSP_OK) // OK
	{
		GetDataFromView();
		
		if(d_installType == 1) // 이동형 단말기 ==> 기존 Command있으면 모두 삭제
		{
			str.Format("Delete from tAutoDown where L_TID = %d", d_id);
			retVal = theApp.udb.dbExecuteQuery(str);
			str.Format("Delete from tCommandDown where L_TID = %d", d_id);
			retVal = theApp.udb.dbExecuteQuery(str);
		}

		str.Format("where L_ID = %d", d_id);

		//DVR
		GetDVRInfo();
		//~DVR
		retVal = theApp.udb.dbRecordUpdate("tTerminal", 22, str,	//DVR : 19->22	
			"C_Name", COL_VCHAR, d_name, l_name,
			"L_FnWork", COL_LONG, &d_fnwork, l_fnwork,
			"L_Fnmeal", COL_LONG, &d_fnmeal, l_fnmeal,
			"L_Fnschool", COL_LONG, &d_fnschool, l_fnschool,
			"C_Office", COL_VCHAR, d_office, l_office,
			"L_Passback", COL_LONG, &d_passback, l_passback,
			"L_InstallType", COL_LONG, &d_installType, l_installType,
			"C_AreaIn", COL_CHAR, d_areain, l_areain,
			"C_AreaOut", COL_CHAR, d_areaout, l_areaout,
			"L_RemoteCtrl", COL_LONG, &d_remote, l_remote,
			"C_Regdate", COL_CHAR, d_regdate, l_regdate,
			"C_Place", COL_VCHAR, d_place, l_place,
			"C_Remark", COL_VCHAR, d_remark, l_remark,
			"L_tzUseFlag", COL_LONG, &d_tzUseFlag, l_tzUseFlag,
			"L_tzBias", COL_LONG, &d_tzBias, l_tzBias,
			"L_tzIndex", COL_LONG, &d_tzIndex, l_tzIndex,
			"C_tzKeyName", COL_VCHAR, d_tzKeyName, l_tzKeyName,
			"L_SoftPassback", COL_LONG, &d_softPassback, l_softPassback,
			"L_Type", COL_LONG, &d_TerminalType, l_TerminalType,
			//DVR
			"L_DVRID", COL_LONG, &d_dvrID, sizeof(d_dvrID),
			"L_Chnl1", COL_LONG, &d_chnl1, sizeof(d_chnl1),
			"L_Chnl2", COL_LONG, &d_chnl2, sizeof(d_chnl2)
			//~DVR
			);

		if(retVal == RSP_OK) // OK
		{
			if(theApp.udb.dbType == DB_ACCESS) Sleep(500); // 자료 Commit 시간 확보
			else Sleep(100);

			//DVR
			TERMINAL_DVR_INFO *pInfo = theApp.m_mapTerminalDVRInfo[d_id];
			pInfo->dvrID = d_dvrID;			
			pInfo->chnl[0] = m_cbCH1.GetCurSel();
			pInfo->chnl[1] = m_cbCH2.GetCurSel();			
			//~DVR

			RefreshTerminalAdmin(); // 해당 단말기의 관리자 DB갱신
//			DBRecordDeleteWithField("tcommand", "c_gid", d_id);
//			DBAddCommandInsertGate(d_id, '1', "00002359", NULL, 0, m_nModify);
			DBSaveAuditServerLog(sc.logon.uid, JOB_CLASS_TERMINAL, JOB_PROC_MODIFY, Val2Str(d_id, sc.tidCipher));
			UpdateData(FALSE);

			//View List 수정
			((CViewTerminal*)theApp.pChildView[VIEW_TERMINAL])->ModifyViewItemWithID(d_id);
			BroadcastClientModify(JOB_CLASS_TERMINAL, JOB_PROC_MODIFY, d_id, 0, 0);
			//  이동식은 커맨드 생성안함
			if(d_installType != 1) InsertAutoDownList(JOB_CLASS_TERMINAL, JOB_PROC_MODIFY, d_id, "", d_office);
			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_DONE_MODIFY));
		}
		else // Error
		{
			bResult = false;
			theApp.udb.ErrorMessage("[U:tTerminal] : Fail to Modify Terminal");
		}
	}
	else
	{
		bResult = false;
		theApp.udb.ErrorMessage("[R:tTerminal] : Fail to Modify Terminal");
	}
	return bResult;
}

bool CInfoTerminalDlg::RefreshTerminalAdmin() // 해당 단말기의 관리자 DB갱신
{
	// 리스트에 있는 사용자에 대한 삭제 ==> 재등록
	BYTE retVal;
	long uid;
	long tid = atol(m_id);
	int nCount, nItem;

	CString str;
	// Able List 삭제
	nCount = m_able.GetItemCount();
	for(nItem = 0; nItem < nCount; nItem++)
	{
		uid = atol(m_able.GetItemText(nItem, 0));
		str.Format("where L_TID = %d and L_UID = %d", tid, uid);
		retVal = theApp.udb.dbRecordDelete("iTerminalAdmin", str);
		if(retVal == RSP_ERROR) 
		{
			theApp.udb.ErrorMessage("[D:iTerminalAdmin] Fail to delete admin.!!!");
			return false;
		}
	}
	// Select List 삽입(읽어보고 없으면 삽입)
	long	len;
	nCount = m_select.GetItemCount();
	for(nItem = 0; nItem < nCount; nItem++)
	{
		uid = atol(m_select.GetItemText(nItem, 0));
		str.Format("where L_TID = %d and L_UID = %d", tid, uid);
		retVal = theApp.udb.dbRecordRead("iTerminalAdmin", 1, str,
					"L_TID", COL_LONG, &tid, sizeof tid, &len);
		if(retVal == RSP_ERROR)
		{
			theApp.udb.ErrorMessage("[R:iTerminalAdmin] Fail to get Terminal admin.!!!");
			return false;
		}
		else if(retVal == RSP_NODATA) 
		{
			retVal = theApp.udb.dbRecordWrite("iTerminalAdmin", 2,
							"L_TID", COL_LONG, &tid, sizeof tid,
							"L_UID", COL_LONG, &uid, sizeof uid);
			if(retVal == RSP_ERROR)
			{
				theApp.udb.ErrorMessage("[W:iTerminalAdmin] Fail to write Terminal admin.!!!");
				return false;
			}
		}
	}
	return true;
}



void CInfoTerminalDlg::OnSelchangeCbOffice() 
{
	// TODO: Add your control notification handler code here
	CString	oldOffice = m_office;
	UpdateData(TRUE);
	if(oldOffice == m_office) return;

	// 소속 사업장 변경에 따른 관리자 리스트 변경
	SetAbleAdminList();
}

void CInfoTerminalDlg::SetAbleAdminList()
{
	UpdateData(FALSE);
	// 일단 모조리 삭제 하고
	m_able.DeleteAllItems();
	// Admin List 등록(사원뷰의 관리자 중 단말관리자만 입력)
	CString	strAuthority, strOffice;
	CString	strID, strName;
	CString	strQ;

	BYTE	retVal;
	long	d_mgrTerminal, d_mgrScope, len;
	
	int nItem = 0;
	CListCtrl *pList = &((CViewEmploye*)theApp.pChildView[VIEW_EMPLOYE])->m_lclist;
	int nCount = pList->GetItemCount();
	for(int idx=0; idx < nCount; idx++)
	{
		strOffice = pList->GetItemText(idx, EMP_OFFICE);
		strAuthority = pList->GetItemText(idx, EMP_AUTHORITY);
		if(strAuthority.Mid(0,4) != NONE_DEFINED) // 관리자
		{
			// 관리속성 가져와서 단말기 관리자만 처리
			d_mgrTerminal = 0;
			strQ.Format("where c_code = '%s'", strAuthority.Mid(0, 4));
			retVal = theApp.udb.dbRecordRead("cAuthority", 2, strQ,
				"L_mgrTerminal", COL_LONG, &d_mgrTerminal, sizeof d_mgrTerminal, &len,
				"L_mgrScope", COL_LONG, &d_mgrScope, sizeof d_mgrScope, &len);
			if(retVal != RSP_OK)
			{
				theApp.udb.ErrorMessage("[R:cAuthority] Fail to get Admin Authority");
				return;
			}
			if(d_mgrTerminal == 1) // 단말 관리권한 있다 ==> 관리버위에 따라 
			{
				if(d_mgrScope == 2) // 전체 관리자 ==> 다때려 쳐넣자
				{
					strID = pList->GetItemText(idx, EMP_ID);
					strName = pList->GetItemText(idx, EMP_NAME);
					m_able.InsertItem(nItem, strID);
					m_able.SetItemText(nItem, 1, strName);
					nItem++;
				}
				else // 사업장 관리자 ==> 해장 사업장 단말기 혹은 미지정 단말기만 쳐넣자
				{
					if((m_office.Mid(0,GetCodeSize(m_office)) == NONE_DEFINED) || (strOffice.Mid(0,GetCodeSize(m_office)) == m_office.Mid(0,GetCodeSize(m_office))))
					{
						strID = pList->GetItemText(idx, EMP_ID);
						strName = pList->GetItemText(idx, EMP_NAME);
						m_able.InsertItem(nItem, strID);
						m_able.SetItemText(nItem, 1, strName);
						nItem++;
					}
				}
			}
		}
	}
	m_able.SortTextItems(0, TRUE);
}

void CInfoTerminalDlg::OnTimer(UINT nIDEvent) 
{
	// TODO: Add your message handler code here and/or call default
	SYSTEMTIME utc, local;
	GetSystemTime(&utc);
	SystemTimeToTzSpecificLocalTime(&m_tziNative, &utc, &local);
	m_strLocalTime.Format("%04d/%02d/%02d %02d:%02d:%02d", local.wYear, local.wMonth, local.wDay, local.wHour, local.wMinute, local.wSecond);
	GetDlgItem(IDC_ST_LOCAL_TIME)->SetWindowText(m_strLocalTime);

	CDialog::OnTimer(nIDEvent);
}

void CInfoTerminalDlg::OnSelchangeCbTimeZone() 
{
	// TODO: Add your control notification handler code here
	UpdateData(TRUE);
	CString strDisplayName;
	TimeZoneInfo tziNative; memset(&tziNative, 0, sizeof(TimeZoneInfo));
	m_cbTimeZone.GetWindowText(strDisplayName);
	if(m_objTzi.FindTimeZoneFromDisplayName(strDisplayName.GetBuffer(0), tziNative) == TRUE)
	{
		m_tziNative = tziNative.TziNative();
		d_tzBias = tziNative.tzi.Bias;
		d_tzIndex = tziNative.index;
		l_tzKeyName = sprintf(d_tzKeyName, tziNative.szName);
	}
	else 
	{
		if(m_objTzi.GetCurrentTimeZone(tziNative) == TRUE)
		{
			d_tzBias = tziNative.tzi.Bias;
			d_tzIndex = tziNative.index;
			l_tzKeyName = sprintf(d_tzKeyName, tziNative.szName);
		}
	}	
//	UpdateData(FALSE);
}


void CInfoTerminalDlg::OnSelchangeCbTerminalType() 
{
	// TODO: Add your control notification handler code here
	UpdateData(TRUE);
	if(m_cbTerminalType.GetCurSel() == 1)
	{
		((CComboBox*)GetDlgItem(IDC_CB_AREAIN))->EnableWindow(FALSE);
		((CComboBox*)GetDlgItem(IDC_CB_AREAOUT))->EnableWindow(FALSE);
		GetDlgItem(IDC_CHK_SOFTPASSBACK)->EnableWindow(FALSE);
	}
	else
	{
		((CComboBox*)GetDlgItem(IDC_CB_AREAIN))->EnableWindow(TRUE);
		((CComboBox*)GetDlgItem(IDC_CB_AREAOUT))->EnableWindow(TRUE);
		GetDlgItem(IDC_CHK_SOFTPASSBACK)->EnableWindow(TRUE);
	}
}

LRESULT CInfoTerminalDlg::OnSocketReceive(BYTE* rcvBuf, long rcvLen)
{
	if (rcvLen < LEN_HEADER) return 0L;

	PACKET_HEADER ph;
	memcpy(&ph, (BYTE*)rcvBuf, LEN_HEADER);

	if(ph.Command == CMD_REQUEST_BLANKID)
	{
		if(ph.ClientID != sc.cid) return 0L;	// 본인것 아닌경우 제외
		if(procType == JOB_PROC_INSERT && ph.Param1 == 1) // 수정시 ID 변경안함(이전에 요청된 Blank ID임)
		{
			m_id = Val2Str(ph.Param2, sc.tidCipher);
			GetDlgItem(IDC_ED_ID)->SetWindowText(m_id);
		}
	}
	return 0L;
}

bool CInfoTerminalDlg::CheckNecessaryField()
{
	UpdateData(TRUE);

	// 단말기 필수 입력 항목 체크(항목 의미는 반드시 SetNecessityFieldDlg.cpp의 DBGetNecessityField()에서 확인바람)
	long cnt = 0;
	for(int i=0; i<theApp.nfCntTerminal; i++)
	{
		if(theApp.nfTerminal[i].fNecessity == 1) // 필수 입력항목이면
		{
			if(!IsInputNecessityField(i))
			{
				CString str;
				str = theApp.nfTerminal[i].strTitle + ":" + theApp.multiLang->GetTextItem(TDS_INPUT_NECESSITY_FIELD);
				AfxMessageBox(str);
				return false;
			}
		}
	}
	return true;
}

bool CInfoTerminalDlg::IsInputNecessityField(long index) 
{
	// 필수 입력 항목 입력 체크(항목 의미는 반드시 SetNecessityFieldDlg.cpp의 DBGetNecessityField()에서 확인바람)
//	theApp.nfTerminal[cnt].strTitle = theApp.multiLang->GetTextItem(TDS_ID); // ID
//	theApp.nfTerminal[cnt].strTitle = theApp.multiLang->GetTextItem(TDS_NAME); // Name
//	theApp.nfTerminal[cnt].strTitle = theApp.multiLang->GetTextItem(TDS_BRANCH); // 사업장
//	theApp.nfTerminal[cnt].strTitle = theApp.multiLang->GetTextItem(TDS_LOCATION);
//	theApp.nfTerminal[cnt].strTitle = theApp.multiLang->GetTextItem(TDS_ZONE_ENTER);
//	theApp.nfTerminal[cnt].strTitle = theApp.multiLang->GetTextItem(TDS_ZONE_EXIT);
//	theApp.nfTerminal[cnt].strTitle = theApp.multiLang->GetTextItem(TDS_ASSIGNED_ADMIN);

	switch(index)
	{
		case 0: // ID
			if(m_id == "") return false;
			break;
		case 1: // Name
			if(m_name  == "") return false;
			break;
		case 2: // 사업장
			if(m_office == "" || m_office.Left(GetCodeSize(m_office)) == NONE_DEFINED) return false;
			break;
		case 3: // 위치
			if(m_place == "") return false;
			break;
		case 4: // 구역입구
			if(m_areain == "" || m_areain.Left(GetCodeSize(m_areain)) == NONE_DEFINED) return false;
			break;
		case 5: // 구역출구
			if(m_areaout == "" || m_areaout.Left(GetCodeSize(m_areaout)) == NONE_DEFINED) return false;
			break;
		case 6: // 지정된 관리자
			if(m_select.GetItemCount() == 0) return false;
			break;
	}
	return true;
}

//DVR
void CInfoTerminalDlg::SetDVRInfo(int nType, int nTid)
{
	switch(nType)
	{
	case 0:	//신규
		{
			TERMINAL_DVR_INFO *pTerminalDVRInfo = new TERMINAL_DVR_INFO;
			pTerminalDVRInfo->dvrID = m_cbDVRID.GetCurSel();			
			pTerminalDVRInfo->chnl[0] = m_cbCH1.GetCurSel();
			pTerminalDVRInfo->chnl[1] = m_cbCH2.GetCurSel();

			theApp.m_mapTerminalDVRInfo[nTid] = pTerminalDVRInfo;
		}
		break;
	case 1:
		{			
			TERMINAL_DVR_INFO *pTerminalDVRInfo = theApp.m_mapTerminalDVRInfo[nTid];
			if(pTerminalDVRInfo)
			{
				m_cbDVRID.SetCurSel(pTerminalDVRInfo->dvrID);
				m_cbCH1.SetCurSel(pTerminalDVRInfo->chnl[0]);
				m_cbCH2.SetCurSel(pTerminalDVRInfo->chnl[1]);
			}

			DVRINFO *pDVRInfo = theApp.m_mapDVRInfo[pTerminalDVRInfo->dvrID];
			if(pDVRInfo)
			{
				m_dvrIP = pDVRInfo->dvrIP;
			}
		}
		break;
	}
}

void CInfoTerminalDlg::GetDVRInfo()
{
	UpdateData(TRUE);
	d_dvrID = m_cbDVRID.GetCurSel();
	d_chnl1 = m_cbCH1.GetCurSel();
	d_chnl2 = m_cbCH2.GetCurSel();
}
//~DVR

void CInfoTerminalDlg::OnSelchangeCbDvrid() 
{
	// TODO: Add your control notification handler code here
	
	int nSel = m_cbDVRID.GetCurSel();

	if(nSel < 0)
	{
		return ;
	}

	DVRINFO *pDVRInfo = theApp.m_mapDVRInfo[nSel];

	if(pDVRInfo)
	{
		m_dvrIP = pDVRInfo->dvrIP;
		GetDlgItem(IDC_ED_DVRIP)->SetWindowText(m_dvrIP);
	}	
}
