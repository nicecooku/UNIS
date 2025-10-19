// InfoBlacklistDlg.cpp : implementation file
//

#include "stdafx.h"
#include APP_HEADER_FILE
#include "InfoBlacklistDlg.h"
#include "MainFrm.h"
#include "PacketType.h"
#include "GlobalFunc.h"
#include "IssueCardDlg.h"
#include "Util.h"
#include "ViewBlacklist.h"
#include "../Common/UCMultiLang/UCMultiLang.h"
#include "USBCameraDlg.h"
#include "ViewEmploye.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

extern System_Config	sc;
extern UCBioAPI_INIT_INFO_0 g_InitInfo0;
/////////////////////////////////////////////////////////////////////////////
// CInfoBlacklistDlg dialog

void CInfoBlacklistDlg::RefreshControls()
{
	SetWindowText(theApp.multiLang->GetTextItem(TDS_BLACKLIST_INFO));
	
	// Text 변경
	GetDlgItem(IDC_ST_ID)->SetWindowText(theApp.multiLang->GetTextItem(TDS_ID));
	GetDlgItem(IDC_ST_NAME)->SetWindowText(theApp.multiLang->GetTextItem(TDS_NAME));
	GetDlgItem(IDC_ST_UNIQUE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_UNIQUEID));
	GetDlgItem(IDC_ST_CLASS)->SetWindowText(theApp.multiLang->GetTextItem(TDS_CLASS));
	GetDlgItem(IDC_ST_ACCESSGROUP)->SetWindowText(theApp.multiLang->GetTextItem(TDS_ACCESSGROUP));

	GetDlgItem(IDC_ST_REGDATE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_REGDATE));

	GetDlgItem(IDC_BT_CLOSE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_CLOSE));
	GetDlgItem(IDC_BT_RELEASE)->SetWindowText(theApp.multiLang->GetTextItem(TDC_BLACKLIST_RELEASE));

	GetDlgItem(IDC_FR_BASIC)->SetWindowText(theApp.multiLang->GetTextItem(TDS_BASIC_INFO));
	// 버턴 변경
	m_btnClose.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btnCapture.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);

	GetDlgItem(IDC_DT_REGDATE)->EnableWindow(FALSE);
}

CInfoBlacklistDlg::CInfoBlacklistDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CInfoBlacklistDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CInfoBlacklistDlg)
	m_id = _T("");
	m_name = _T("");
	m_unique = _T("");
	m_regdate = COleDateTime::GetCurrentTime();
	m_class = _T("");
	m_accessgroup = _T("");
	//}}AFX_DATA_INIT
}

void CInfoBlacklistDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CInfoBlacklistDlg)
	DDX_Control(pDX, IDC_BT_RELEASE, m_btRelease);
	DDX_Control(pDX, IDC_BT_CLOSE, m_btClose);
	DDX_Text(pDX, IDC_ED_ID, m_id);
	DDX_Text(pDX, IDC_ED_NAME, m_name);
	DDX_Text(pDX, IDC_ED_UNIQUE, m_unique);
	DDX_DateTimeCtrl(pDX, IDC_DT_REGDATE, m_regdate);
	DDX_Text(pDX, IDC_ED_CLASS, m_class);
	DDX_CBString(pDX, IDC_CB_ACCESSGROUP, m_accessgroup);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CInfoBlacklistDlg, CDialog)
	//{{AFX_MSG_MAP(CInfoBlacklistDlg)
	ON_BN_CLICKED(IDC_BT_CLOSE, OnBtClose)
	ON_WM_CTLCOLOR()
	ON_WM_DESTROY()
	ON_BN_CLICKED(IDC_BT_RELEASE, OnBtRelease)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CInfoBlacklistDlg message handlers
BOOL CInfoBlacklistDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();

	if(!sc.blacklist) GetDlgItem(IDC_BT_RELEASE)->ShowWindow(SW_HIDE); // 블랙리스트 관리시만 보임
	
	if(sc.logon.auth.relBlacklist) 
		GetDlgItem(IDC_BT_RELEASE)->EnableWindow(TRUE); // 해제권한 있음
	else
		GetDlgItem(IDC_BT_RELEASE)->EnableWindow(FALSE); // 해제권한 없음

	RefreshControls();
	
	// Edit 입력 자릿수 결정
	if(sc.uidCipher > 0) ((CEdit*)GetDlgItem(IDC_ED_ID))->SetLimitText(sc.uidCipher);
	else ((CEdit*)GetDlgItem(IDC_ED_ID))->SetLimitText(MAX_USERIDEDITSIZE);
	if(sc.uniqueCipher > 0) ((CEdit*)GetDlgItem(IDC_ED_UNIQUE))->SetLimitText(sc.uniqueCipher);
	else ((CEdit*)GetDlgItem(IDC_ED_UNIQUE))->SetLimitText(SIZE_UNIQUEID);
	((CEdit*)GetDlgItem(IDC_ED_NAME))->SetLimitText(SIZE_NAME);

	((CDateTimeCtrl*)GetDlgItem(IDC_DT_REGDATE))->SetFormat(theApp.multiLang->GetTextItem(TDF_SET_DTYMDHMS0));

	RefreshContent();

	RefreshData(d_id);

	return TRUE;
}

void CInfoBlacklistDlg::OnDestroy() 
{
	CDialog::OnDestroy();
}

void CInfoBlacklistDlg::RefreshContent()
{
	SetCodeNameToCombo(GetDlgItem(IDC_CB_ACCESSGROUP), sc.listAccess);
	UpdateData(FALSE);
}

void CInfoBlacklistDlg::InitializeData()
{
	m_id = Val2Str(GetBlankID(), sc.uidCipher); // 다음 빈자리 ID

	m_name = "";
	m_accessgroup = NONE_DEFINED; // 미지정
	strOldAccessGroup = NONE_DEFINED; // 미지정
	m_regdate = COleDateTime::GetCurrentTime();
	if(sc.uniquetype == 1)  // 사용자ID 동일사용
	{
		GetDlgItem(IDC_ED_UNIQUE)->EnableWindow(FALSE);
		m_unique = m_id;
	}
	else
	{
		m_unique = "";
	}

	UpdateData(FALSE);
}

void CInfoBlacklistDlg::RefreshData(long id)
{
	if(id > 0) // // 기존 사원 정보 셋팅
	{
		d_id =	id;
		CString	str;
		bool	bResult = true;
		BYTE	retVal;

		// [tUser]에서 정보 얻기

		memset(d_name, 0, sizeof(d_name));
		memset(d_unique, 0, sizeof(d_unique));
		memset(d_password, 0, sizeof(d_password));
		memset(d_usermsg, 0, sizeof(d_usermsg));
		memset(d_indexno, 0, sizeof(d_indexno));
		memset(d_accessgroup, 0, sizeof(d_accessgroup));
		str.Format("where L_Id = %d", d_id);
		long nCol = 15;
		retVal = theApp.udb.dbRecordRead("tUser", nCol, str,
					"C_Name", COL_VCHAR, d_name, sizeof d_name, &l_name,
					"C_Unique", COL_VCHAR, d_unique, sizeof d_unique, &l_unique,
					"L_Type", COL_LONG, &d_type, sizeof d_type, &l_type,
					"C_Regdate", COL_CHAR, d_regdate, sizeof d_regdate, &l_regdate,
					"L_OptDateLimit", COL_LONG, &d_optdatelimit, sizeof d_optdatelimit, &l_optdatelimit,
					"C_DateLimit", COL_CHAR, d_datelimit, sizeof d_datelimit, &l_datelimit,
					"L_AccessType", COL_LONG, &d_accesstype, sizeof d_accesstype, &l_accesstype,
					"C_Password", COL_VCHAR, d_password, sizeof d_password, &l_password,
					"L_Identify", COL_LONG, &d_identify, sizeof d_identify, &l_identify, 
					"L_VerifyLevel", COL_LONG, &d_verifylevel, sizeof d_verifylevel, &l_verifylevel,
					"C_AccessGroup", COL_CHAR, d_accessgroup, sizeof d_accessgroup, &l_accessgroup,
					"C_PassbackStatus", COL_CHAR, d_passbackstatus, sizeof d_passbackstatus, &l_passbackstatus,
					"L_IsNotice", COL_LONG, &d_isnotice, sizeof d_isnotice, &l_isnotice,
					"C_UserMessage", COL_VCHAR, d_usermsg, sizeof d_usermsg, &l_usermsg,
					"C_Notice", COL_VCHAR, d_notice, sizeof d_notice, &l_notice);

		if(retVal == RSP_NODATA)
		{
			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_NONE_ID));
			// 관련 자료들 모두 삭제
			str.Format("where L_UID = %d", d_id);
			theApp.udb.dbRecordDelete("tEmploye", str);
			theApp.udb.dbRecordDelete("tVisitor", str);
			theApp.udb.dbRecordDelete("iUserFinger", str);
			theApp.udb.dbRecordDelete("iUserCard", str);
			theApp.udb.dbRecordDelete("iUserPicture", str);
			theApp.udb.dbRecordDelete("iUserFace", str);
			bResult = false;
		}
		else if(retVal == RSP_ERROR)
		{
			theApp.udb.ErrorMessage("[R:tUser] Fail to Refresh Employe");
			bResult = false;
		}

		if(bResult)
		{
			// View에 사원 Data Setting
			SetDataToView();
		}
	}
	return;
}

void CInfoBlacklistDlg::SetDataToView()
{
	CString	str;

	m_id = Val2Str(d_id, sc.uidCipher);
	m_name = d_name;
	str = d_regdate;
	if(str.GetLength() == 14)
		m_regdate = COleDateTime(atoi(str.Mid(0,4)), atoi(str.Mid(4,2)), atoi(str.Mid(6,2)), atoi(str.Mid(8,2)), atoi(str.Mid(10,2)), atoi(str.Mid(12,2)));
	else
		m_regdate = COleDateTime::GetCurrentTime();
	m_unique = d_unique;
	if(d_type == USER_EMPLOYE)
	{
		m_class = theApp.multiLang->GetTextItem(TDS_USER);
	}
	else if(d_type == USER_VISITOR)
	{
		m_class = theApp.multiLang->GetTextItem(TDS_VISITOR);
	}
	m_accessgroup = d_accessgroup;
	strOldAccessGroup = d_accessgroup; // 권한 밖의 출입그룹 지정자의 정보변경시 이전 출입그룹을 그대로 지정해주기 위해 이전코드 보관함.

	UpdateData(FALSE);
}

void CInfoBlacklistDlg::GetDataFromView()
{
	UpdateData(TRUE);

	d_id = atoi(m_id); l_id = 4;
	l_name = sprintf(d_name, m_name);
	l_unique = sprintf(d_unique, m_unique);
	
	// 관리권한 밖의 출입그룹으로 이미 지정된 경우 Combo에서 선택되지 않고 넘어옴 ==> 이전값 그대로 유지시켜 줌
	if(m_accessgroup == "") l_accessgroup = sprintf(d_accessgroup, strOldAccessGroup);
	else l_accessgroup= sprintf(d_accessgroup, m_accessgroup.Mid(0,4));

	l_regdate = sprintf(d_regdate,"%04d%02d%02d%02d%02d%02d", 
		m_regdate.GetYear(), m_regdate.GetMonth(), m_regdate.GetDay(), 
		m_regdate.GetHour(), m_regdate.GetMinute(), m_regdate.GetSecond());

	UpdateData(FALSE);
}

void CInfoBlacklistDlg::OnBtClose() 
{
	EndDialog(0);
}

HBRUSH CInfoBlacklistDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

long CInfoBlacklistDlg::GetBlankID()
{
	CString	str;
	long	len;
	long	blankID = 1;
	long	regID;

	str.Format("order by L_ID");

	BYTE retVal = theApp.udb.dbFetchRead("tUser", 1, str,
					"L_ID", COL_LONG, &regID, sizeof regID, &len);
	while(retVal == RSP_OK)
	{
		retVal = theApp.udb.dbFetchGet();
		if(retVal == RSP_OK)
		{
			if(regID != blankID) break;
			blankID++;
			if(blankID == sc.minVid) blankID = sc.maxVid+1;//주석되어있었음
		}
	}
	retVal = theApp.udb.dbFetchEnd();

	if(blankID > MAX_USERIDNUM) blankID = 0;
	return blankID;
}

void CInfoBlacklistDlg::OnBtRelease() 
{
	if(AfxMessageBox(theApp.multiLang->GetTextItem(TDS_CONFIRM_RELEASE), MB_YESNO) == IDNO) return;

	UpdateData(TRUE);

	d_id = atol(m_id); l_id = 4;

	BYTE	retVal;
	CString	strQ;
	strQ.Format("where L_ID = %d", d_id);
	retVal = theApp.udb.dbRecordRead("tUser", 1, strQ,
				"L_Type", COL_LONG, &d_type, sizeof d_type, &l_type);
	if(retVal == RSP_NODATA) // None Record
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_MSG_NOTFOUND));
		return;
	}
	else if(retVal == RSP_OK) // Exist Record
	{
		GetDataFromView();
		bool bResult = true;
		retVal = theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_OFF);
		if(retVal != RSP_OK)
		{
			theApp.udb.ErrorMessage("[SetTransact] Fail to Release Blacklist");
			return;
		}
		
		// 블랙리스트 플래그 해제(출입 그룹은 변경될수 있음)
		long	d_blacklist = 0;
		m_regdate = COleDateTime::GetCurrentTime();
		l_regdate = sprintf(d_regdate,"%04d%02d%02d%02d%02d%02d", 
			m_regdate.GetYear(), m_regdate.GetMonth(), m_regdate.GetDay(), 
			m_regdate.GetHour(), m_regdate.GetMinute(), m_regdate.GetSecond());

		CString	strQ;
		strQ.Format("where L_ID = %d", d_id);
		retVal = theApp.udb.dbRecordUpdate("tUser", 3, strQ,
					"L_Blacklist", COL_LONG, &d_blacklist, sizeof(long),
					"C_AccessGroup", COL_CHAR, d_accessgroup, l_accessgroup,
					"C_RegDate", COL_CHAR, d_regdate, l_regdate);
		if(retVal != RSP_OK)
		{
			theApp.udb.ErrorMessage("[U:tUser] Fail to Release Blacklist");
			bResult = false;
			goto labelProcStop;
		}

labelProcStop:		
		if(bResult) // All Process OK
		{
			retVal = theApp.udb.dbExecuteTransact(SQL_COMMIT);
			retVal = theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_ON);
			if(theApp.udb.dbType == DB_ACCESS) Sleep(500); // 자료 Commit 시간 확보
			else Sleep(100);

			DBSaveAuditServerLog(sc.logon.uid, JOB_CLASS_BLACKLIST, JOB_PROC_RELEASE, Val2Str(d_id, sc.uidCipher));
			((CViewBlacklist*)theApp.pChildView[VIEW_BLACKLIST])->ReleaseBlacklistWithID(d_id);
			BroadcastClientModify(JOB_CLASS_BLACKLIST, JOB_PROC_RELEASE, d_id, NULL, 0);

			if(d_type == USER_EMPLOYE) // 사원 ==> 단말기 동기화
			{
				InsertAutoDownList(JOB_CLASS_EMPLOYE, JOB_PROC_MODIFY, d_id, NONE_DEFINED, NONE_DEFINED);
			}
			else if(d_type == USER_VISITOR) // 방문객은 단말기에서 삭제
			{
				InsertAutoDownList(JOB_CLASS_EMPLOYE, JOB_PROC_DELETE, d_id, NONE_DEFINED, NONE_DEFINED);
			}
			EndDialog(TRUE);
		}
		else
		{
			retVal = theApp.udb.dbExecuteTransact(SQL_ROLLBACK);
			retVal = theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_ON);
		}
		return;
	}
	else // Access Error
	{
		theApp.udb.ErrorMessage("[R:tUser] Fail to Release Blacklist");
		return;
	}
	UpdateData(FALSE);
}
