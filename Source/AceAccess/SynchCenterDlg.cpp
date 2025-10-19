// SynchCenterDlg.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "SynchCenterDlg.h"
#include "ViewEmploye.h"
#include "MainFrm.h"
#include "ViewEmploye.h"
#include "ViewBlacklist.h"
#include "ViewTerminal.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

extern System_Config	sc;

#ifdef _SHOPRITE_ACCESS

#define ktx_synch_center	"Synch from center"
#define ktx_job_process		"Job Process"

#define ktx_clear_changed_info		"Clear Changed User Info"
#define ktx_create_synch_list		"Create Synch List"
#define ktx_synch_user_info			"Synch User Info"
#define	ktx_finish_synch_center		"Finish synch process. Please restart program.!!!"

/////////////////////////////////////////////////////////////////////////////
// CSynchCenterDlg dialog


CSynchCenterDlg::CSynchCenterDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CSynchCenterDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CSynchCenterDlg)
	//}}AFX_DATA_INIT
}


void CSynchCenterDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CSynchCenterDlg)
	DDX_Control(pDX, IDC_BT_PROCESS, m_btProcess);
	DDX_Control(pDX, IDC_BT_CLOSE, m_btClose);
	DDX_Control(pDX, IDC_LC_LIST, m_lcList);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CSynchCenterDlg, CDialog)
	//{{AFX_MSG_MAP(CSynchCenterDlg)
	ON_WM_CTLCOLOR()
	ON_BN_CLICKED(IDC_BT_CLOSE, OnBtClose)
	ON_WM_DESTROY()
	ON_BN_CLICKED(IDC_BT_PROCESS, OnBtProcess)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CSynchCenterDlg message handlers

BOOL CSynchCenterDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	m_lcList.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT);
	m_lcList.InsertColumn(0, ktx_job_process, LVCFMT_LEFT, 300);
	m_lcList.InsertColumn(1, theApp.multiLang->GetTextItem(TDS_STATUS), LVCFMT_CENTER, 150);
	m_lcList.SetRowHeight(16);

	RefreshControls();

	// 자료의 안정성을 위해 서버를 먼저 중단시킨후 처리함(서버의 자동 동기화로 인해 데이타 꼬일수 있음)
	if(sc.cid != 0)
	{
		AfxMessageBox("Please. First stopping the UNIS_Server.!!!");
		EndDialog(FALSE);
		return TRUE;
	}
	// Center DB는 Export Databse 1에 지정되어 있음
	if(theApp.dbExportInfo.ExportNum < 1)
	{
		AfxMessageBox("Not set Center Database Info in UNIS.ini file(Export Database 1).!!!");
		EndDialog(FALSE);
		return TRUE;
	}

	// Center 리스트 표시(Global DB에 있는것 직접 연결)
	if(cudb.svrConnect(sc.udbServerIP, sc.udbServerPort) != RSP_OK)
	{
		cudb.ErrorMessage("[C:CUDB] Fail to connect UDB_Server.!!!");
		EndDialog(FALSE);
		return TRUE;
	}
	if(cudb.dbConnect(theApp.dbExportInfo.info[0].OdbcName, theApp.dbExportInfo.info[0].LogonID, theApp.dbExportInfo.info[0].LogonPW) != RSP_OK)
	{
		cudb.ErrorMessage("[C:CUDB] Fail to connect UNIS_Center Database.!!!");
		EndDialog(FALSE);
		return TRUE;
	}

	// 작업 항목 표시
	m_lcList.InsertItem(0, ktx_clear_changed_info);
	m_lcList.InsertItem(1, ktx_create_synch_list);
	m_lcList.InsertItem(2, ktx_synch_user_info);

	UpdateData(FALSE);

	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CSynchCenterDlg::OnDestroy() 
{
	CDialog::OnDestroy();
	
	cudb.dbDisconnect();
	cudb.svrDisconnect();

}

void CSynchCenterDlg::RefreshControls()
{
	// Title 변경
	SetWindowText(ktx_synch_center);

	// Text 변경
	GetDlgItem(IDC_BT_PROCESS)->SetWindowText(theApp.multiLang->GetTextItem(TDC_PROCESS));
	GetDlgItem(IDC_BT_CLOSE)->SetWindowText(theApp.multiLang->GetTextItem(TDC_CLOSE));

	// 버턴 번경
	m_btProcess.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btClose.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
}

void CSynchCenterDlg::OnBtClose() 
{
	EndDialog(0);
}

HBRUSH CSynchCenterDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

void CSynchCenterDlg::OnBtProcess() 
{
	UpdateData(TRUE);

	for(int i=0; i < m_lcList.GetItemCount();i++) m_lcList.SetItemText(i, 1, "");

	if(ProcessSynchCenterUser())
	{
		AfxMessageBox(ktx_finish_synch_center);
		EndDialog(TRUE);
		return;
	}
	else
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_PROCESS));
	}
	UpdateData(FALSE);
}

bool CSynchCenterDlg::ProcessSynchCenterUser()
{
// 0. Clear Changed User Info(사원변경 자료 삭제 *Center측 tChagnedUser 삭제)
// 1. 동기화 필요사원(전체사원) 리스트생성
// 2. 리스트된 모든 사원의 정보 동기화(사원정보 & 인증수단 정보 받기)
//     (정보 변경시 단말기 다운로드 동시 예약함)
	bool bResult = true;
	BYTE retC; // Center UNIS 용

	CString strQ;
	CString strStatus;
	DWORD dwLen;
	long nCount;
	long nIdx = 0;
	long jobList = 0;
	long uid;

// 0. Clear Changed User Info(사원변경 자료 삭제 *Center측 tChagnedUser 삭제)
	m_lcList.SetItemState(jobList, LVIS_SELECTED | LVIS_FOCUSED, LVIS_SELECTED | LVIS_FOCUSED);
	strQ.Format("delete from tChangedUser");
	retC = cudb.dbExecuteQuery(strQ);
	if(retC == RSP_OK)
	{
		strStatus.Format(theApp.multiLang->GetTextItem(TDS_SUCCESS));
		m_lcList.SetItemText(jobList, 1, strStatus);
		m_lcList.UpdateWindow();
	}
	else
	{
		strStatus.Format(theApp.multiLang->GetTextItem(TDS_FAIL));
		m_lcList.SetItemText(jobList, 1, strStatus);
		return false;
	}
	jobList++;
	
// 1. 동기화 필요사원 리스트생성(전체 사원)
	m_lcList.SetItemState(jobList, LVIS_SELECTED | LVIS_FOCUSED, LVIS_SELECTED | LVIS_FOCUSED);
	bResult = true;
	CPtrList	lstUID;
	retC = cudb.dbFetchRead("tUser", 1, "where L_Type = 0",
				"L_ID", COL_LONG, &uid, sizeof(uid), &dwLen);
	while(retC == RSP_OK)
	{
		uid = 0;
		retC = cudb.dbFetchGet();
		if(retC == RSP_OK)
		{
			if(uid > 0) lstUID.AddTail((void*)uid);
		}
	}
	if(retC == RSP_ERROR)
	{
		cudb.ErrorMessage("[FR:tUser] Fail to get User ID.!!!");
		bResult = false;
	}
	cudb.dbFetchEnd();
	if(bResult)
	{
		strStatus.Format(theApp.multiLang->GetTextItem(TDS_SUCCESS));
		m_lcList.SetItemText(jobList, 1, strStatus);
		m_lcList.UpdateWindow();
	}
	else
	{
		strStatus.Format(theApp.multiLang->GetTextItem(TDS_FAIL));
		m_lcList.SetItemText(jobList, 1, strStatus);
		m_lcList.UpdateWindow();
		lstUID.RemoveAll();
		return false;
	}
	jobList++;

// 2. 리스트된 모든 사원의 정보 동기화(단말기 다운로드 같이 예약함)
	nIdx = 0;
	nCount = lstUID.GetCount();
	POSITION	pos;
	for(pos=lstUID.GetHeadPosition(); pos != NULL; )
	{
		nIdx++;

		uid = (long)lstUID.GetAt(pos);
		
		strStatus.Format("(%d / %d)[%d]", nIdx, nCount, uid);
		m_lcList.SetItemText(jobList, 1, strStatus);
		m_lcList.UpdateWindow();
		if(uid > 0)
		{
			if(SynchUserInfoFromCenter(uid) == 0) // 장애
			{
				bResult = false;
				break;
			}
		}
		lstUID.GetNext(pos);
	}
	lstUID.RemoveAll();
	if(bResult)
	{
		strStatus.Format(theApp.multiLang->GetTextItem(TDS_SUCCESS));
		m_lcList.SetItemText(jobList, 1, strStatus);
		m_lcList.UpdateWindow();
	}
	else
	{
		strStatus.Format(theApp.multiLang->GetTextItem(TDS_FAIL));
		m_lcList.SetItemText(jobList, 1, strStatus);
		m_lcList.UpdateWindow();
		return false;
	}
	jobList++;

	return bResult;
}

// Center DB 에서 사원정보만 받아 동기화 시킴(정보 변경시 단말기로 다운로드 예약함)
// 0:장애발생, 1:변경함, 2:변경없음
BYTE CSynchCenterDlg::SynchUserInfoFromCenter(long uid)
{
	BYTE	returnValue = 2; // 0:장애, 1:수정, 2:무시
	
	// 없으면 추가하고 있으면 수정일자 비교하여 다른 경우만 변경함(RegDate사용)
	// 변경시 단말기 자동 다운로드 처리 예약함
	// 수정시 하기 정보는 변경에서 제외시킴
	// 출입통제와 관련된 정보 : C_AccessGroup, L_OptDateLimit, C_DateLimit
	// 안티패스백 정보 : C_PassbackStatus

	bool	bResult = true;
	// Source Info(Center User Info)
	char	sd_name[SIZE_NAME+1];				long	sl_name;
	char    sd_unique[SIZE_UNIQUEID+1];			long	sl_unique;
	long	sd_type;							long	sl_type;
	char    sd_regdate[SIZE_DATETIME+1];		long	sl_regdate;
	long	sd_optdatelimit;					long	sl_optdatelimit;
	char    sd_datelimit[SIZE_PERIOD+1];		long	sl_datelimit;
	char    sd_office[SIZE_OFFICE_CODE+1];		long	sl_office;
	char    sd_post[SIZE_POST_CODE+1];			long	sl_post;
	char    sd_staff[SIZE_STAFF_CODE+1];		long	sl_staff;
	char	sd_accessgroup[SIZE_CODE4+1];		long	sl_accessgroup;
	char    sd_authority[SIZE_CODE4+1];			long	sl_authority;
	char    sd_work[SIZE_CODE4+1];				long	sl_work;
	char    sd_meal[SIZE_CODE4+1];				long	sl_meal;
	char    sd_money[SIZE_CODE4+1];				long	sl_money;
	char    sd_phone[SIZE_PHONE+1];				long	sl_phone;
	char    sd_email[SIZE_EMAIL+1];				long	sl_email;
	char    sd_address[SIZE_ADDRESS+1];			long	sl_address;
	long    sd_accesstype;						long	sl_accesstype;
	char	sd_password[SIZE_PASSWORD+1];		long	sl_password;
	long	sd_identify;						long	sl_identify;
	long	sd_verifylevel;						long	sl_verifylevel;
	char    sd_remark[SIZE_REMARK+1];			long	sl_remark;
	char    sd_passbackstatus[SIZE_CODE4+1];	long	sl_passbackstatus;
	char	sd_notice[SIZE_MESSAGE+1];			long	sl_notice;
	long	sd_isnotice;						long	sl_isnotice;
	char	sd_usermsg[SIZE_MESSAGE+1];			long	sl_usermsg;
	//char	sd_remotepwd[SIZE_REMOTEPWD+1];		long	sl_remotepwd;
	char	sd_remotepwd[64+1];		long	sl_remotepwd; // 암호화 적용
	long	sd_logonlocked;						long	sl_logonlocked;
	long	sd_blacklist;						long	sl_blacklist;
	long	sd_useraccess;						long	sl_useraccess;
	long	sd_userhost;						long	sl_userhost;
	long	sd_useroverride;					long	sl_useroverride;
	
	// Target Info(UNS Access USer Info)
	char    td_regdate[SIZE_DATETIME+1];		long	tl_regdate;
	
	CString strQ;
	strQ.Format("where tUser.L_ID = tEmploye.L_UID and tUser.L_ID = %d", uid);
	// Source(Global)에 해당 정보 있는지 체크
	BYTE retC = cudb.dbRecordRead("tUser, tEmploye", 32, strQ,
				"tUser.C_Name",				COL_VCHAR,	sd_name,			sizeof sd_name,				&sl_name,
				"tUser.C_Unique",			COL_VCHAR,	sd_unique,			sizeof sd_unique,			&sl_unique,
				"tUser.L_Type",				COL_LONG,	&sd_type,			sizeof sd_type,				&sl_type,
				"tUser.C_Regdate",			COL_CHAR,	sd_regdate,			sizeof sd_regdate,			&sl_regdate,
				"tUser.L_OptDateLimit",		COL_LONG,	&sd_optdatelimit,	sizeof sd_optdatelimit,		&sl_optdatelimit,
				"tUser.C_DateLimit",		COL_CHAR,	sd_datelimit,		sizeof sd_datelimit,		&sl_datelimit,
				"tUser.L_AccessType",		COL_LONG,	&sd_accesstype,		sizeof sd_accesstype,		&sl_accesstype,
				"tUser.C_Password",			COL_VCHAR,	sd_password,		sizeof sd_password,			&sl_password,
				"tUser.L_Identify",			COL_LONG,	&sd_identify,		sizeof sd_identify,			&sl_identify, 
				"tUser.L_VerifyLevel",		COL_LONG,	&sd_verifylevel,	sizeof sd_verifylevel,		&sl_verifylevel,
				"tUser.C_AccessGroup",		COL_CHAR,	sd_accessgroup,		sizeof sd_accessgroup,		&sl_accessgroup,
				"tUser.C_PassbackStatus",	COL_CHAR,	sd_passbackstatus,	sizeof sd_passbackstatus,	&sl_passbackstatus,
				"tUser.L_IsNotice",			COL_LONG,	&sd_isnotice,		sizeof sd_isnotice,			&sl_isnotice,
				"tUser.C_UserMessage",		COL_VCHAR,	sd_usermsg,			sizeof sd_usermsg,			&sl_usermsg,
				"tUser.C_RemotePW",			COL_VCHAR,	sd_remotepwd,		sizeof sd_remotepwd,		&sl_remotepwd,
				"tUser.L_LogonLocked",		COL_LONG,	&sd_logonlocked,	sizeof sd_logonlocked,		&sl_logonlocked,
				"tUser.C_Notice",			COL_VCHAR,	sd_notice,			sizeof sd_notice,			&sl_notice,
				"tUser.L_Blacklist",		COL_LONG,	&sd_blacklist,		sizeof sd_blacklist,		&sl_blacklist,
				"tUser.L_UserAccess",		COL_LONG,	&sd_useraccess,		sizeof sd_useraccess,		&sl_useraccess,
				"tUser.L_UserHost",			COL_LONG,	&sd_userhost,		sizeof sd_userhost,			&sl_userhost,
				"tUser.L_UserOverride",		COL_LONG,	&sd_useroverride,	sizeof sd_useroverride,		&sl_useroverride,
				"tEmploye.C_Office",		COL_VCHAR,	sd_office,			sizeof sd_office,			&sl_office,
				"tEmploye.C_Post",			COL_VCHAR,	sd_post,			sizeof sd_post,				&sl_post,
				"tEmploye.C_Staff",			COL_VCHAR,	sd_staff,			sizeof sd_staff,			&sl_staff,
				"tEmploye.C_Authority",		COL_CHAR,	sd_authority,		sizeof sd_authority,		&sl_authority,
				"tEmploye.C_Work",			COL_CHAR,	sd_work,			sizeof sd_work,				&sl_work,
				"tEmploye.C_Meal",			COL_CHAR,	sd_meal,			sizeof sd_meal,				&sl_meal,
				"tEmploye.C_Money",			COL_CHAR,	sd_money,			sizeof sd_money,			&sl_money,
				"tEmploye.C_Phone",			COL_VCHAR,	sd_phone,			sizeof sd_phone,			&sl_phone,
				"tEmploye.C_Email",			COL_VCHAR,	sd_email,			sizeof sd_email,			&sl_email,
				"tEmploye.C_Address",		COL_VCHAR,	sd_address,			sizeof sd_address,			&sl_address,
				"tEmploye.C_Remark",		COL_VCHAR,	sd_remark,			sizeof sd_remark,			&sl_remark);
	if(retC != RSP_OK)
	{
		cudb.ErrorMessage("[R:tUser,tEmploye] Fail to read Global User_Info for Download.!!!");
		return 0; // 장애
	}
	// Targer(Center) 정보 읽기
	strQ.Format("where L_ID = %d", uid);
	BYTE retVal = theApp.udb.dbRecordRead("tUser", 1, strQ,
				"C_Regdate", COL_CHAR, td_regdate, sizeof td_regdate, &tl_regdate);
	if(retVal == RSP_OK) // 기존 존재함 ==> 변경(인증수단은 제외)
	{
		bool bModify = false;
		if(strcmp(sd_regdate, td_regdate)) bModify = true; // 다른 일자 ==> 변경처리

		if(bModify)
		{
			returnValue = 1; // 수정
			bResult = true;
			theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_OFF);
			// Center 정보 변경(사원정보)
			strQ.Format("where L_ID = %d", uid);
			retVal = theApp.udb.dbRecordUpdate("tUser" , 14, strQ,
					"C_Name", COL_VCHAR, sd_name, sl_name,
					"C_Unique", COL_VCHAR, sd_unique, sl_unique,
					"L_Type", COL_LONG, &sd_type, sl_type,
					"C_Regdate", COL_CHAR, sd_regdate, sl_regdate,
//					"L_OptDateLimit", COL_LONG, &sd_optdatelimit, sl_optdatelimit,
//					"C_DateLimit", COL_CHAR, sd_datelimit, sl_datelimit,
					"L_AccessType", COL_LONG, &sd_accesstype, sl_accesstype,
					"C_Password", COL_VCHAR, sd_password, sl_password,
					"L_Identify", COL_LONG, &sd_identify, sl_identify, 
					"L_VerifyLevel", COL_LONG, &sd_verifylevel, sl_verifylevel,
//					"C_AccessGroup", COL_CHAR, sd_accessgroup, sl_accessgroup,
//					"C_PassbackStatus", COL_CHAR, sd_passbackstatus, sl_passbackstatus,
					"L_IsNotice", COL_LONG, &sd_isnotice, sl_isnotice,
					"C_UserMessage", COL_VCHAR, sd_usermsg, sl_usermsg,
					"C_RemotePW", COL_VCHAR, sd_remotepwd, sl_remotepwd,
					"L_LogonLocked", COL_LONG, &sd_logonlocked, sl_logonlocked,
					"C_Notice", COL_VCHAR, sd_notice, sl_notice,
					"L_Blacklist", COL_LONG, &sd_blacklist, sl_blacklist);
			if(retVal != RSP_OK)
			{
				bResult = false;
				theApp.udb.ErrorMessage("[U:tUser] Fail to update Center User_Info for Download.!!!");
				goto LABEL_NEXT_1;
			}
			strQ.Format("where L_UID = %d", uid);
			retVal = theApp.udb.dbRecordUpdate("tEmploye" , 11, strQ,
					"C_Office", COL_VCHAR, sd_office, sl_office,
					"C_Post", COL_VCHAR, sd_post, sl_post,
					"C_Staff", COL_VCHAR, sd_staff, sl_staff,
					"C_Authority", COL_CHAR, sd_authority, sl_authority,
					"C_Work", COL_CHAR, sd_work, sl_work,
					"C_Meal", COL_CHAR, sd_meal, sl_meal,
					"C_Money", COL_CHAR, sd_money, sl_money,
					"C_Phone", COL_VCHAR, sd_phone, sl_phone,
					"C_Email", COL_VCHAR, sd_email, sl_email,
					"C_Address", COL_VCHAR, sd_address, sl_address,
					"C_Remark", COL_VCHAR, sd_remark, sl_remark);
			if(retVal != RSP_OK)
			{
				bResult = false;
				theApp.udb.ErrorMessage("[U:tEmploye] Fail to update Center User_Info for Download.!!!");
				goto LABEL_NEXT_1;
			}
			// Center 정보 변경(인증 수단) 기존삭제 ==> 추가
			strQ.Format("where L_UID = %d", uid);
			retVal = theApp.udb.dbRecordDelete("iUserFinger", strQ);
			if(retVal != RSP_OK)
			{
				theApp.udb.ErrorMessage("[D:iUserFinger] Fail to delete Center Old User Method for Download.!!!");
				bResult = false;
			}
			retVal = theApp.udb.dbRecordDelete("iUserPicture", strQ);
			if(retVal != RSP_OK)
			{
				theApp.udb.ErrorMessage("[D:iUserPicture] Fail to delete Center Old User Method for Download.!!!");
				bResult = false;
			}
			retVal = theApp.udb.dbRecordDelete("iUserCard", strQ);
			if(retVal != RSP_OK)
			{
				theApp.udb.ErrorMessage("[D:iUserCard] Fail to delete Center Old User Method for Download.!!!");
				bResult = false;
			}
			retVal = theApp.udb.dbRecordDelete("iUserFace", strQ);
			if(retVal != RSP_OK)
			{
				theApp.udb.ErrorMessage("[D:iUserFace] Fail to delete Center Old User Method for Download.!!!");
				bResult = false;
			}
			if(bResult == false) // 처리 실패시 장애처리
			{
				goto LABEL_NEXT_1;
			}

			char    d_cardnum[SIZE_CARDNUM+1];		long l_cardnum;
			long	d_iswidechar;					long l_iswidechar; // Finger Data(textFIR의 BIN Data)
			char	d_textfir[SIZE_FINGER+1];		long l_textfir;
			BYTE	d_picture[SIZE_PICTURE_BUFF];	long l_picture; // Picture Data(Binary)

			strQ.Format("where L_UID = %d", uid);
			// iUserFinger 동기화
			l_textfir = 0;
			retC = cudb.dbRecordRead("iUserFinger", 2, strQ,
						"L_IsWideChar", COL_LONG, &d_iswidechar, sizeof d_iswidechar, &l_iswidechar,
						"B_TextFIR", COL_LVBINARY, d_textfir, sizeof d_textfir, &l_textfir);
			if(retC == RSP_ERROR)
			{
				bResult = false;
				cudb.ErrorMessage("[R:iUserFinger] Fail to read Center User Method for Download.!!!");
				goto LABEL_NEXT_1;
			}
			if(l_textfir > 0)
			{
				retVal = theApp.udb.dbRecordWrite("iUserFinger", 3,
							"L_UID", COL_LONG, &uid, sizeof(LONG),
							"L_IsWideChar", COL_LONG, &d_iswidechar, l_iswidechar,
							"B_TextFIR", COL_LVBINARY, d_textfir, l_textfir);
				if(retVal != RSP_OK)
				{
					bResult = false;
					theApp.udb.ErrorMessage("[W:iUserFinger] Fail to write Center User Method for Download.!!!");
					goto LABEL_NEXT_1;
				}
			}
			// iuserPicture 동기화
			l_picture = 0;
			retC = cudb.dbRecordRead("iUserPicture", 1, strQ,
						"B_Picture", COL_LVBINARY, d_picture, sizeof d_picture, &l_picture);
			if(retC == RSP_ERROR)
			{
				bResult = false;
				cudb.ErrorMessage("[R:iUserPicture] Fail to read Center User Method for Download.!!!");
				goto LABEL_NEXT_1;
			}
			if(l_picture > 0)
			{
				retVal = theApp.udb.dbRecordWrite("iUserPicture", 2,
							"L_UID", COL_LONG, &uid, sizeof(LONG),
							"B_Picture", COL_LVBINARY, d_picture, l_picture);
				if(retVal != RSP_OK)
				{
					bResult = false;
					theApp.udb.ErrorMessage("[W:iUserPicture] Fail to write Center User Method for Download.!!!");
					goto LABEL_NEXT_1;
				}
			}
			// iUserCard 동기화
			long	idx, nCardCount;
			nCardCount = 0;
			char	arrayCard[MAX_REG_CARD][SIZE_CARDNUM+1];
			retC = cudb.dbFetchRead("iUserCard", 1, strQ,
				"C_CardNum", COL_VCHAR, d_cardnum, sizeof d_cardnum, &l_cardnum);
			while(retC == RSP_OK && nCardCount < MAX_REG_CARD)
			{
				memset(d_cardnum, 0x00, sizeof d_cardnum); l_cardnum = 0;
				retC = cudb.dbFetchGet();
				if(retC == RSP_OK)
				{
					if(l_cardnum > 0)
					{
						strcpy(arrayCard[nCardCount], d_cardnum);
						nCardCount++;
					}
				}
			}
			if(retC == RSP_ERROR)
			{
				cudb.ErrorMessage("[FR:iUserCard] Fail to read User Method for Download.!!!");
				bResult = false;
			}
			cudb.dbFetchEnd();
			// 카드값 쓰기
			for(idx=0; idx<nCardCount; idx++)
			{
				retVal = theApp.udb.dbRecordWrite("iUserCard", 2,
								"L_UID", COL_LONG, &uid, sizeof(LONG),
								"C_CardNum", COL_VCHAR, arrayCard[idx], strlen(arrayCard[idx]));
				if(retVal != RSP_OK)
				{
					theApp.udb.ErrorMessage("[W:iUserCard] Fail to write User Method for Download.!!!");
					bResult = false;
					break;
				}
			}
LABEL_NEXT_1:
			if(bResult)
			{
				theApp.udb.dbExecuteTransact(SQL_COMMIT);
				theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_ON);
				if(theApp.udb.dbType == DB_ACCESS) Sleep(500); // 자료 Commit 시간 확보
				else Sleep(100);
			}
			else
			{
				theApp.udb.dbExecuteTransact(SQL_ROLLBACK);
				theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_ON);
			}
		}
		else
		{
			returnValue = 2; // 무시
		}
	}
	else if(retVal == RSP_NODATA) // 없음 ==> 신규 추가
	{
		returnValue = 1; // 추가 ==> 수정

		theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_OFF);
		retVal = theApp.udb.dbRecordWrite("tUser" , 19,
				"L_ID", COL_LONG, &uid, sizeof(LONG),
				"C_Name", COL_VCHAR, sd_name, sl_name,
				"C_Unique", COL_VCHAR, sd_unique, sl_unique,
				"L_Type", COL_LONG, &sd_type, sl_type,
				"C_Regdate", COL_CHAR, sd_regdate, sl_regdate,
				"L_OptDateLimit", COL_LONG, &sd_optdatelimit, sl_optdatelimit,
				"C_DateLimit", COL_CHAR, sd_datelimit, sl_datelimit,
				"L_AccessType", COL_LONG, &sd_accesstype, sl_accesstype,
				"C_Password", COL_VCHAR, sd_password, sl_password,
				"L_Identify", COL_LONG, &sd_identify, sl_identify, 
				"L_VerifyLevel", COL_LONG, &sd_verifylevel, sl_verifylevel,
				"C_AccessGroup", COL_CHAR, sd_accessgroup, sl_accessgroup,
				"C_PassbackStatus", COL_CHAR, sd_passbackstatus, sl_passbackstatus,
				"L_IsNotice", COL_LONG, &sd_isnotice, sl_isnotice,
				"C_UserMessage", COL_VCHAR, sd_usermsg, sl_usermsg,
				"C_RemotePW", COL_VCHAR, sd_remotepwd, sl_remotepwd,
				"L_LogonLocked", COL_LONG, &sd_logonlocked, sl_logonlocked,
				"C_Notice", COL_VCHAR, sd_notice, sl_notice,
				"L_Blacklist", COL_LONG, &sd_blacklist, sl_blacklist);

		if(retVal != RSP_OK)
		{
			bResult = false;
			theApp.udb.ErrorMessage("[W:tUser] Fail to write Center User_Info for Download.!!!");
			goto LABEL_NEXT_2;
		}
		retVal = theApp.udb.dbRecordWrite("tEmploye" , 12,
				"L_UID", COL_LONG, &uid, sizeof(LONG),
				"C_Office", COL_VCHAR, sd_office, sl_office,
				"C_Post", COL_VCHAR, sd_post, sl_post,
				"C_Staff", COL_VCHAR, sd_staff, sl_staff,
				"C_Authority", COL_CHAR, sd_authority, sl_authority,
				"C_Work", COL_CHAR, sd_work, sl_work,
				"C_Meal", COL_CHAR, sd_meal, sl_meal,
				"C_Money", COL_CHAR, sd_money, sl_money,
				"C_Phone", COL_VCHAR, sd_phone, sl_phone,
				"C_Email", COL_VCHAR, sd_email, sl_email,
				"C_Address", COL_VCHAR, sd_address, sl_address,
				"C_Remark", COL_VCHAR, sd_remark, sl_remark);
		if(retVal != RSP_OK)
		{
			bResult = false;
			theApp.udb.ErrorMessage("[W:tEmploye] Fail to write Center User_Info for Download.!!!");
			goto LABEL_NEXT_2;
		}
		// 인증 수단 정보 삽입
		char    d_cardnum[SIZE_CARDNUM+1];		long l_cardnum;
		long	d_iswidechar;					long l_iswidechar; // Finger Data(textFIR의 BIN Data)
		char	d_textfir[SIZE_FINGER+1];		long l_textfir;
		BYTE	d_picture[SIZE_PICTURE_BUFF];	long l_picture; // Picture Data(Binary)

		strQ.Format("where L_UID = %d", uid);
		// iUserFinger 동기화
		l_textfir = 0;
		retC = cudb.dbRecordRead("iUserFinger", 2, strQ,
					"L_IsWideChar", COL_LONG, &d_iswidechar, sizeof d_iswidechar, &l_iswidechar,
					"B_TextFIR", COL_LVBINARY, d_textfir, sizeof d_textfir, &l_textfir);
		if(retC == RSP_ERROR)
		{
			bResult = false;
			cudb.ErrorMessage("[R:iUserFinger] Fail to read Center User Method for Download.!!!");
			goto LABEL_NEXT_2;
		}
		if(l_textfir > 0)
		{
			retVal = theApp.udb.dbRecordWrite("iUserFinger", 3,
						"L_UID", COL_LONG, &uid, sizeof(LONG),
						"L_IsWideChar", COL_LONG, &d_iswidechar, l_iswidechar,
						"B_TextFIR", COL_LVBINARY, d_textfir, l_textfir);
			if(retVal != RSP_OK)
			{
				bResult = false;
				theApp.udb.ErrorMessage("[W:iUserFinger] Fail to write Center User Method for Download.!!!");
				goto LABEL_NEXT_2;
			}
		}
		// iuserPicture 동기화
		l_picture = 0;
		retC = cudb.dbRecordRead("iUserPicture", 1, strQ,
					"B_Picture", COL_LVBINARY, d_picture, sizeof d_picture, &l_picture);
		if(retC == RSP_ERROR)
		{
			bResult = false;
			cudb.ErrorMessage("[R:iUserPicture] Fail to read Center User Method for Download.!!!");
			goto LABEL_NEXT_2;
		}
		if(l_picture > 0)
		{
			retVal = theApp.udb.dbRecordWrite("iUserPicture", 2,
						"L_UID", COL_LONG, &uid, sizeof(LONG),
						"B_Picture", COL_LVBINARY, d_picture, l_picture);
			if(retVal != RSP_OK)
			{
				bResult = false;
				theApp.udb.ErrorMessage("[W:iUserPicture] Fail to write Center User Method for Download.!!!");
				goto LABEL_NEXT_2;
			}
		}
		// iUserCard 동기화
		long	idx, nCardCount;
		nCardCount = 0;
		char	arrayCard[MAX_REG_CARD][SIZE_CARDNUM+1];
		retC = cudb.dbFetchRead("iUserCard", 1, strQ,
			"C_CardNum", COL_VCHAR, d_cardnum, sizeof d_cardnum, &l_cardnum);
		while(retC == RSP_OK && nCardCount < MAX_REG_CARD)
		{
			memset(d_cardnum, 0x00, sizeof d_cardnum); l_cardnum = 0;
			retC = cudb.dbFetchGet();
			if(retC == RSP_OK)
			{
				if(l_cardnum > 0)
				{
					strcpy(arrayCard[nCardCount], d_cardnum);
					nCardCount++;
				}
			}
		}
		if(retC == RSP_ERROR)
		{
			cudb.ErrorMessage("[FR:iUserCard] Fail to read User Method for Download.!!!");
			bResult = false;
		}
		cudb.dbFetchEnd();
		// 카드값 쓰기
		for(idx=0; idx<nCardCount; idx++)
		{
			retVal = theApp.udb.dbRecordWrite("iUserCard", 2,
							"L_UID", COL_LONG, &uid, sizeof(LONG),
							"C_CardNum", COL_VCHAR, arrayCard[idx], strlen(arrayCard[idx]));
			if(retVal != RSP_OK)
			{
				theApp.udb.ErrorMessage("[W:iUserCard] Fail to write User Method for Download.!!!");
				bResult = false;
				break;
			}
		}
LABEL_NEXT_2:
		if(bResult)
		{
			theApp.udb.dbExecuteTransact(SQL_COMMIT);
			theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_ON);
			if(theApp.udb.dbType == DB_ACCESS) Sleep(500); // 자료 Commit 시간 확보
			else Sleep(100);
			if(sd_blacklist == 1) 
				((CViewBlacklist*)theApp.pChildView[VIEW_BLACKLIST])->InsertViewItemWithID(uid); // 블랙리스트 추가
			else
				((CViewEmploye*)theApp.pChildView[VIEW_EMPLOYE])->InsertViewItemWithID(uid); // 사원 추가
		}
		else
		{
			theApp.udb.dbExecuteTransact(SQL_ROLLBACK);
			theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_ON);

		}
	}
	else // Error
	{
		theApp.udb.ErrorMessage("[R:tUser, tEmploye] Fail to read Center User_Info for Download.!!!");
		bResult = false;
	}
	if(bResult == false) returnValue = 0; // 장애
	return returnValue;
}


#endif

