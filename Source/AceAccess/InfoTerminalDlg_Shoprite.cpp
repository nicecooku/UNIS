// InfoTerminalDlg_Shoprite.cpp : implementation file
//

#include "stdafx.h"
#include APP_HEADER_FILE
#include "InfoTerminalDlg_Shoprite.h"
#include "MainFrm.h"
#include "ViewTerminal.h"
#include "GlobalFunc.h"
#include "Util.h"
#include "../Common/UCMultiLang/UCMultiLang.h"

#include "ViewEmploye.h"
#include "ViewPeopleCount.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

#define ktx_overchecked_subbranch	"Too many select sub branch...."

extern System_Config	sc;

/////////////////////////////////////////////////////////////////////////////
// CInfoTerminalDlg_Shoprite
void CInfoTerminalDlg_Shoprite::RefreshControls()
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
	GetDlgItem(IDC_ST_SELECTADMIN)->SetWindowText(theApp.multiLang->GetTextItem(TDS_ASSIGNED_ADMIN));
	GetDlgItem(IDC_CH_FNWORK)->SetWindowText(theApp.multiLang->GetTextItem(TDS_TIME_ATTENDANCE));
	GetDlgItem(IDC_CH_FNMEAL)->SetWindowText(theApp.multiLang->GetTextItem(TDS_MEAL));
	GetDlgItem(IDC_CH_FNSCHOOL)->SetWindowText(theApp.multiLang->GetTextItem(TDS_SCHOOL));
	GetDlgItem(IDC_ST_INSTALL_TYPE)->SetWindowText(theApp.multiLang->GetTextItem(TDC_INSTALL_TYPE));
	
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
	GetDlgItem(IDC_FR_FUNCTION)->SetWindowText(theApp.multiLang->GetTextItem(TDS_FUNCTION));
	
	// Button 변경

	VERIFY(m_btnClose.Attach(IDC_BT_CLOSE, this, BUTTONCOLOR, BLACK, DKGRAY));
	VERIFY(m_btnProcess.Attach(IDC_BT_PROCESS, this, BUTTONCOLOR, BLACK, DKGRAY));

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

CInfoTerminalDlg_Shoprite::CInfoTerminalDlg_Shoprite(CWnd* pParent /*=NULL*/)
	: CDialog(CInfoTerminalDlg_Shoprite::IDD, pParent)
{
	//{{AFX_DATA_INIT(CInfoTerminalDlg_Shoprite)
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
	m_ignoreConnect = FALSE;
	m_installType = -1;
	//}}AFX_DATA_INIT
}

void CInfoTerminalDlg_Shoprite::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CInfoTerminalDlg_Shoprite)
	DDX_Control(pDX, IDC_LC_SUBBRANCH, m_lcSubBranch);
	DDX_Control(pDX, IDC_CHK_TIMEZONE, m_chkTimeZone);
	DDX_Control(pDX, IDC_CB_TIME_ZONE, m_cbTimeZone);
	DDX_Control(pDX, IDC_LC_SELECT, m_select);
	DDX_Text(pDX, IDC_ED_ID, m_id);
	DDX_Text(pDX, IDC_ED_NAME, m_name);
	DDX_Text(pDX, IDC_ED_REMARK, m_remark);
	DDV_MaxChars(pDX, m_remark, 250);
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
	DDX_Check(pDX, IDC_CHK_IGNORE_CONNECT, m_ignoreConnect);
	DDX_CBIndex(pDX, IDC_CB_INSTALL_TYPE, m_installType);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CInfoTerminalDlg_Shoprite, CDialog)
	//{{AFX_MSG_MAP(CInfoTerminalDlg_Shoprite)
	ON_BN_CLICKED(IDC_BT_CLOSE, OnBtClose)
	ON_WM_CTLCOLOR()
	ON_BN_CLICKED(IDC_BT_PROCESS, OnBtProcess)
	ON_CBN_SELCHANGE(IDC_CB_OFFICE, OnSelchangeCbOffice)
	ON_WM_TIMER()
	ON_CBN_SELCHANGE(IDC_CB_TIME_ZONE, OnSelchangeCbTimeZone)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CInfoTerminalDlg_Shoprite message handlers
BOOL CInfoTerminalDlg_Shoprite::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	RefreshControls();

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

	m_select.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT);
	m_select.InsertColumn(0, theApp.multiLang->GetTextItem(TDS_ADMINID), LVCFMT_LEFT, 100);
	m_select.InsertColumn(1, theApp.multiLang->GetTextItem(TDS_NAME), LVCFMT_LEFT, 160);
	m_select.SetRowHeight(16); // Row의 간격을 넓이기 위해 사용

	m_lcSubBranch.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT | LVS_EX_CHECKBOXES);
	m_lcSubBranch.InsertColumn(0, theApp.multiLang->GetTextItem(TDS_MARK_ALLCANCEL), LVCFMT_LEFT, 25); // Check Column
	m_lcSubBranch.InsertColumn(1, "Code", LVCFMT_CENTER, 80);
	m_lcSubBranch.InsertColumn(2, "Name", LVCFMT_LEFT, 180);
	m_lcSubBranch.SetRowHeight(16);
	
	RefreshContent();

	memset(d_subBranch, 0x00, sizeof(d_subBranch)); l_subBranch = 0;

	if(procType == JOB_PROC_INSERT) InitializeData();
	else if(procType == JOB_PROC_MODIFY)
	{
		GetDlgItem(IDC_ED_ID)->EnableWindow(FALSE); // 수정시 ID 변경 못함
		RefreshData(d_id);
	}

	// 권한 처리
	if(sc.logon.auth.mgrScope == 1) // 사업장 관리자
	{
		GetDlgItem(IDC_CB_OFFICE)->EnableWindow(FALSE);
	}
	SetTimer(1, 1000, NULL);

	return TRUE;
}

void CInfoTerminalDlg_Shoprite::RefreshContent()
{
	SetCodeNameToCombo(GetDlgItem(IDC_CB_OFFICE), sc.listOffice);
	GetCodeNameToCombo(GetDlgItem(IDC_CB_AREAIN), theApp.udb, "cPassback", "order by c_code");
	GetCodeNameToCombo(GetDlgItem(IDC_CB_AREAOUT), theApp.udb, "cPassback", "order by c_code");

	m_objTzi.SetTimeZoneToCombo(GetDlgItem(IDC_CB_TIME_ZONE));

	UpdateData(FALSE);
}

void CInfoTerminalDlg_Shoprite::OnSelchangeCbOffice() 
{
	// TODO: Add your control notification handler code here
	CString	oldOffice = m_office;
	UpdateData(TRUE);
	if(oldOffice == m_office) return;

	if(m_office.Left(GetCodeSize(m_office)) != NONE_DEFINED)
	{
		SetCheckSubBranch(m_office.Left(GetCodeSize(m_office)), true);
	}
	DisplaySubBranch();
	// 소속 사업장 변경에 따른 관리자 리스트 변경
	DisplayAdminList();
}

void CInfoTerminalDlg_Shoprite::DisplaySubBranch() 
{
	// Home Branch를 제외한 SubBranch 표시 ==> 선택된 SubBranch 체크
	m_lcSubBranch.DeleteAllItems();// 기존 내용 삭제

	CString strHomeBranch;
	strHomeBranch = m_office.Left(GetCodeSize(m_office));

	long	count = 0;
	stCodeName *pCN = NULL;
	POSITION	pos;
	for(pos=sc.listOffice.GetHeadPosition(); pos != NULL; )
	{
		pCN = (stCodeName*)sc.listOffice.GetAt(pos);
		if(pCN)
		{
			if(strcmp(pCN->code, NONE_DEFINED) && strcmp(pCN->code, strHomeBranch)) // 미지정 및 Home Branch 제외
			{
				m_lcSubBranch.InsertItem(count, ""); // Select Mark
				m_lcSubBranch.SetItemText(count, 1, pCN->code);
				m_lcSubBranch.SetItemText(count, 2, pCN->name);
				count++;
			}
		}
		sc.listOffice.GetNext(pos);
	}

	// Home Branch 가 미지정이면 SubBranch Disable
	if(strHomeBranch == NONE_DEFINED)
	{
		m_lcSubBranch.SetAllCheck(false);
		m_lcSubBranch.EnableWindow(FALSE);
	}
	else
	{
		// 선택된 Sub Branch 표시
		m_lcSubBranch.SetAllCheck(false);
		char branchCode[SIZE_VAR_CODE30+1];
		for(int i=0; i<MAX_SUB_BRANCH; i++)
		{
			memset(branchCode, 0x00, sizeof branchCode);
			memcpy(branchCode, &d_subBranch[SIZE_VAR_CODE30*i], SIZE_VAR_CODE30);

			if(strlen(branchCode) > 0) SetCheckSubBranch(branchCode, true);
		}
		m_lcSubBranch.EnableWindow(TRUE);
	}
}


void CInfoTerminalDlg_Shoprite::InitializeData()
{
	m_id = Val2Str(GetBlankID(), sc.tidCipher); // 다음 빈자리 ID
	m_name = "";
	m_ignoreConnect = 0;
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
	UpdateData(FALSE);
	DisplaySubBranch();
	DisplayAdminList(); // 단말관리자 리스트에 표시
}

void CInfoTerminalDlg_Shoprite::RefreshData(long id)
{
	CString	str;

	if(id > 0) // // 기존 단말기 셋팅
	{
		d_id = id;
		d_remote = 0;	// 기본값 지정

		d_tzBias = 0xFFFFFFFF;
		d_tzIndex = 0xFFFFFFFF;
		memset(d_tzKeyName, 0x00, sizeof(d_tzKeyName));
		memset(d_subBranch, 0x00, sizeof(d_subBranch));
		
		CString	str;
		str.Format("where L_ID = %d", d_id);
		BYTE retVal = theApp.udb.dbRecordRead("tTerminal", 19, str,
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
						"B_SubBranch", COL_LVBINARY, d_subBranch, sizeof d_subBranch, &l_subBranch,
						"L_IgnoreConnect", COL_LONG, &d_ignore, sizeof d_ignore, &l_ignore);
		if(retVal == RSP_OK) // Record Get OK
		{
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
	
	// 권한 처리
	if(sc.logon.auth.mgrScope == 1) // 사업장 관리자
	{
		GetDlgItem(IDC_CB_OFFICE)->EnableWindow(FALSE);
	}
	UpdateData(FALSE);
	DisplaySubBranch();
	DisplayAdminList(); // 단말관리자 리스트에 표시
}

void CInfoTerminalDlg_Shoprite::SetCheckSubBranch(LPCSTR branchCode, bool fCheck)
{
	CString str;
	int nCount = m_lcSubBranch.GetItemCount();
	for(int i=0; i<nCount; i++)
	{
		str = m_lcSubBranch.GetItemText(i, 1);
		if(str == branchCode)
		{
			m_lcSubBranch.SetCheck(i, fCheck);
			break;
		}
	}
}

void CInfoTerminalDlg_Shoprite::SetDataToView()
{
	CString	str;

	m_id = Val2Str(d_id, sc.tidCipher);
	m_name = d_name;
	m_ignoreConnect = d_ignore;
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

void CInfoTerminalDlg_Shoprite::GetDataFromView()
{
	d_id = atoi(m_id); l_id = 4;
	l_name = sprintf(d_name, m_name);
	d_ignore = m_ignoreConnect; l_ignore = 4;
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
	
	OnSelchangeCbTimeZone();

	memset(d_subBranch, 0x00, sizeof(d_subBranch)); l_subBranch = 0;
	CString str;
	int idx = 0;
	int nCount = m_lcSubBranch.GetItemCount();
	for(int i=0; i<nCount;i++)
	{
		if(m_lcSubBranch.GetCheck(i))
		{
			if(idx < MAX_SUB_BRANCH)
			{
				str = m_lcSubBranch.GetItemText(i, 1);
				strcpy(&d_subBranch[idx*SIZE_VAR_CODE30], str);
				l_subBranch += SIZE_VAR_CODE30;
				idx++;
			}
		}
	}
}

void CInfoTerminalDlg_Shoprite::OnBtClose() 
{
	KillTimer(1);
	EndDialog(0);
}

bool CInfoTerminalDlg_Shoprite::CheckValidInput(BYTE type)
{
	if(m_lcSubBranch.GetCheckedItemCount() > MAX_SUB_BRANCH)
	{
		AfxMessageBox(ktx_overchecked_subbranch);
		return FALSE;
	}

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

HBRUSH CInfoTerminalDlg_Shoprite::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

long CInfoTerminalDlg_Shoprite::GetBlankID()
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

void CInfoTerminalDlg_Shoprite::OnBtProcess() 
{
	if(procType == JOB_PROC_INSERT) // 단말기 추가
	{
		OnBtRegist();
	}
	else if(procType == JOB_PROC_MODIFY) // 단말기 수정
	{
		OnBtModify();
	}
}

void CInfoTerminalDlg_Shoprite::OnBtRegist() 
{
	UpdateData(TRUE);
	if(!CheckValidInput(JOB_PROC_INSERT)) return;

	d_id = atol(m_id); l_id = 4;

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

		BYTE retVal = theApp.udb.dbRecordWrite("tTerminal", 21,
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
			"B_SubBranch", COL_LVBINARY, d_subBranch, sizeof(d_subBranch),
			"L_IgnoreConnect", COL_LONG, &d_ignore, l_ignore);
		if(retVal == RSP_OK) // OK
		{
			if(theApp.udb.dbType == DB_ACCESS) Sleep(500); // 자료 Commit 시간 확보
			else Sleep(100);
//			DBAddCommandInsertGate(d_id, '1', "00002359", NULL, 0, m_nModify);
			DBSaveAuditServerLog(sc.logon.uid, JOB_CLASS_TERMINAL, JOB_PROC_INSERT, Val2Str(d_id, sc.tidCipher));
			UpdateData(FALSE);

			// 리스트에 추가
			((CViewTerminal*)theApp.pChildView[VIEW_TERMINAL])->InsertViewItemWithID(d_id);
			//((CViewPeopleCount*)theApp.pChildView[VIEW_PEOPLE_COUNT])->RefreshTabData(0);
			BroadcastClientModify(JOB_CLASS_TERMINAL, JOB_PROC_INSERT, d_id, 0, 0);
			DeleteAutoDownCommand(JOB_CLASS_TERMINAL, d_id);

			if(d_installType != 1) InsertAutoDownList(JOB_CLASS_TERMINAL, JOB_PROC_INSERT, d_id, "", d_office); // 이동식 제외

			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_DONE_REGIST));
			InitializeData();
		}
		else
		{
			theApp.udb.ErrorMessage("[W:tTerminal] : Fail to Regist Terminal");
		}
	}
	else if(retVal == RSP_OK) // Exist Record
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_MSG_IDDUPLICATE));
	}
	else
	{
		theApp.udb.ErrorMessage("[R:tTerminal] : Fail to Regist Terminal");
	}
}

void CInfoTerminalDlg_Shoprite::OnBtModify() 
{
	UpdateData(TRUE);
	if(!CheckValidInput(JOB_PROC_MODIFY)) return;

	d_id = atol(m_id); 
	l_id = 4;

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
		retVal = theApp.udb.dbRecordUpdate("tTerminal", 19, str,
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
			"B_SubBranch", COL_LVBINARY, d_subBranch, sizeof(d_subBranch),
			"L_IgnoreConnect", COL_LONG, &d_ignore, l_ignore);
		if(retVal == RSP_OK) // OK
		{
			if(theApp.udb.dbType == DB_ACCESS) Sleep(500); // 자료 Commit 시간 확보
			else Sleep(100);
//			DBRecordDeleteWithField("tcommand", "c_gid", d_id);
//			DBAddCommandInsertGate(d_id, '1', "00002359", NULL, 0, m_nModify);
			DBSaveAuditServerLog(sc.logon.uid, JOB_CLASS_TERMINAL, JOB_PROC_MODIFY, Val2Str(d_id, sc.tidCipher));
			UpdateData(FALSE);

			//View List 수정
			((CViewTerminal*)theApp.pChildView[VIEW_TERMINAL])->ModifyViewItemWithID(d_id);
			BroadcastClientModify(JOB_CLASS_TERMINAL, JOB_PROC_MODIFY, d_id, 0, 0);
			if(d_installType != 1) InsertAutoDownList(JOB_CLASS_TERMINAL, JOB_PROC_MODIFY, d_id, "", d_office);

			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_DONE_MODIFY));
		}
		else // Error
		{
			theApp.udb.ErrorMessage("[U:tTerminal] : Fail to Modify Terminal");
		}
	}
	else
	{
		theApp.udb.ErrorMessage("[R:tTerminal] : Fail to Modify Terminal");
	}
	EndDialog(0); // 변경완료시 닫음
}

void CInfoTerminalDlg_Shoprite::DisplayAdminList()
{
	UpdateData(FALSE);
	// 일단 모조리 삭제 하고
	m_select.DeleteAllItems();

	// 해당 단말기 관리자 표시(단말기 Home Branch와 동일한 Branch 소속 중 단말기 관리권한 있는 사람)
	CString str;
	CString	strUserAuth, strUserOffice;
	CString	strID, strName;
	CString	strQ;

	CString strTerminalOffice;
	strTerminalOffice = m_office.Left(GetCodeSize(m_office));

	// 단말기 Branch 미지정이면 관리자 표시없음
//	if(!strcmp(strTerminalOffice, NONE_DEFINED)) return;

	BYTE	retVal;
	long	d_mgrTerminal, len;
	
	int nItem = 0;
	CListCtrl *pList = &((CViewEmploye*)theApp.pChildView[VIEW_EMPLOYE])->m_lclist;
	int nCount = pList->GetItemCount();
	for(int idx=0; idx < nCount; idx++)
	{
		str = pList->GetItemText(idx, EMP_OFFICE);
		strUserOffice = str.Left(GetCodeSize(str));
		str = pList->GetItemText(idx, EMP_AUTHORITY);
		strUserAuth = str.Left(GetCodeSize(str));

		if(!strcmp(strTerminalOffice, strUserOffice) && strcmp(strUserAuth, NONE_DEFINED))
		{
			// 단말기 관리 속성 있나 체크
			d_mgrTerminal = 0;
			strQ.Format("where c_code = '%s'", strUserAuth);
			retVal = theApp.udb.dbRecordRead("cAuthority", 1, strQ,
				"L_mgrTerminal", COL_LONG, &d_mgrTerminal, sizeof d_mgrTerminal, &len);
			if(retVal != RSP_OK)
			{
				theApp.udb.ErrorMessage("[R:cAuthority] Fail to get Admin Authority");
				return;
			}
			if(d_mgrTerminal == 1) // 단말 관리권한 있다 ==> 관리버위에 따라 
			{
				strID = pList->GetItemText(idx, EMP_ID);
				strName = pList->GetItemText(idx, EMP_NAME);
				m_select.InsertItem(nItem, strID);
				m_select.SetItemText(nItem, 1, strName);
				nItem++;
			}
		}
	}
	m_select.SortTextItems(0, TRUE);
}

void CInfoTerminalDlg_Shoprite::OnTimer(UINT nIDEvent) 
{
	// TODO: Add your message handler code here and/or call default
	SYSTEMTIME utc, local;
	GetSystemTime(&utc);
	SystemTimeToTzSpecificLocalTime(&m_tziNative, &utc, &local);
	m_strLocalTime.Format("%04d/%02d/%02d %02d:%02d:%02d", local.wYear, local.wMonth, local.wDay, local.wHour, local.wMinute, local.wSecond);
	GetDlgItem(IDC_ST_LOCAL_TIME)->SetWindowText(m_strLocalTime);

	CDialog::OnTimer(nIDEvent);
}

void CInfoTerminalDlg_Shoprite::OnSelchangeCbTimeZone() 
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
