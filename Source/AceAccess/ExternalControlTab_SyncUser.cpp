// ExternalControlTab_UserSync.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "ExternalControlTab_SyncUser.h"

#include "ViewEmploye.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif


/////////////////////////////////////////////////////////////////////////////
// CExternalControlTab_SyncUser dialog

CExternalControlTab_SyncUser::CExternalControlTab_SyncUser(CWnd* pParent /*=NULL*/)
	: CDialog(CExternalControlTab_SyncUser::IDD, pParent)
{
	//{{AFX_DATA_INIT(CExternalControlTab_SyncUser)
		// NOTE: the ClassWizard will add member initialization here
	//}}AFX_DATA_INIT
	m_users_ex=NULL;
	m_users_unis=NULL;
	m_count_ex=0;
	m_count_unis=0;

	m_setEx = _T("");
	m_setUnis = _T("");


	m_hWait = NULL; 
} 

CExternalControlTab_SyncUser::~CExternalControlTab_SyncUser()
{
// 	for (int i=0; i<m_count_ex; i++)
// 	{
// 		m_users_ex[i]=ResetSyncUserInfoStruct();

// 	}
// 	for (int j=0; j<m_count_unis; j++)
// 	{
// 		m_users_unis[j]=ResetSyncUserInfoStruct();
// 	}

	delete[] m_users_ex;
	m_users_ex=NULL;
	delete[] m_users_unis;
	m_users_unis=NULL;

	// BSTR 메모리 해제
//  	SysFreeString(m_bstrName);
//  	SysFreeString(m_bstrDept);
//  	SysFreeString(m_bstrPhone);
//  	SysFreeString(m_bstrAccess);
// 		SysFreeString(m_bstrActivateDate);

}


void CExternalControlTab_SyncUser::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CExternalControlTab_SyncUser)
	DDX_Control(pDX, IDC_LC_UNIS, m_lcUnis);
	DDX_Control(pDX, IDC_LC_EXTERNALCONTROL, m_lcExternal);
	DDX_Text(pDX, IDC_ET_SELECTFROMEX, m_setEx);
	DDX_Text(pDX, IDC_ET_SELECTFROMUNIS, m_setUnis);

	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CExternalControlTab_SyncUser, CDialog)
	//{{AFX_MSG_MAP(CExternalControlTab_SyncUser)
	ON_BN_CLICKED(IDC_RD_BOTH, OnRdBoth)
	ON_BN_CLICKED(IDC_RD_ONESIDE, OnRdOneside)
	ON_BN_CLICKED(IDC_BT_REFRESH, OnBtRefresh)
	ON_BN_CLICKED(IDC_BT_SYNCBOTH, OnBtSyncboth)
	ON_BN_CLICKED(IDC_BT_SENDTOUNIS, OnBtSendToUnis)
	ON_BN_CLICKED(IDC_BT_SENDTOEXTERNAL, OnBtSendToExternal)
	ON_BN_CLICKED(IDC_BT_SEARCHFROMUNIS, OnBtSelectFromUnis)
	ON_BN_CLICKED(IDC_BT_SEARCHFROMEX, OnBtSelectFromEx)

	ON_EN_SETFOCUS(IDC_ET_SELECTFROMEX, OnSetfocusEditFind1)
	ON_EN_CHANGE(IDC_ET_SELECTFROMEX, OnChangeEditFind1)
	ON_EN_SETFOCUS(IDC_ET_SELECTFROMUNIS, OnSetfocusEditFind2)
	ON_EN_CHANGE(IDC_ET_SELECTFROMUNIS, OnChangeEditFind2)

	ON_WM_CTLCOLOR()
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CExternalControlTab_SyncUser message handlers

BOOL CExternalControlTab_SyncUser::OnInitDialog() 
{
	CDialog::OnInitDialog();
		
	((CButton *)GetDlgItem(IDC_RD_BOTH))->SetCheck(TRUE);
	((CButton *)GetDlgItem(IDC_RD_ONESIDE))->SetCheck(FALSE);

	CRect rect;
	m_lcExternal.GetClientRect(&rect);
	m_lcExternal.InsertColumn(0, theApp.multiLang->GetTextItem(TDS_MARK_ALLCANCEL), LVCFMT_LEFT, 30);
	m_lcExternal.InsertColumn(1, theApp.multiLang->GetTextItem(TDS_ID), LVCFMT_CENTER, 50); 
	m_lcExternal.InsertColumn(2, theApp.multiLang->GetTextItem(TDS_NAME), LVCFMT_CENTER, 100);  
	m_lcExternal.InsertColumn(3, theApp.multiLang->GetTextItem(TDS_DEPARTMENT), LVCFMT_CENTER, 100);
	m_lcExternal.InsertColumn(4, theApp.multiLang->GetTextItem(TDS_PHONE), LVCFMT_CENTER, 100);
	m_lcExternal.InsertColumn(5, theApp.multiLang->GetTextItem(TDS_ACCESSGROUP), LVCFMT_CENTER, 100);
	m_lcExternal.InsertColumn(6, theApp.multiLang->GetTextItem(TDS_CARDSERIAL), LVCFMT_LEFT, rect.Width()-220);
	m_lcExternal.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT | LVS_EX_CHECKBOXES | LVS_EX_HEADERDRAGDROP);
	m_lcExternal.ModifyStyle(LVS_TYPEMASK, LVS_REPORT);

	m_lcUnis.GetClientRect(&rect);
	m_lcUnis.InsertColumn(0, theApp.multiLang->GetTextItem(TDS_MARK_ALLCANCEL), LVCFMT_LEFT, 30);
	m_lcUnis.InsertColumn(1, theApp.multiLang->GetTextItem(TDS_ID), LVCFMT_CENTER, 50);
	m_lcUnis.InsertColumn(2, theApp.multiLang->GetTextItem(TDS_NAME), LVCFMT_CENTER, 100);
	m_lcUnis.InsertColumn(3, theApp.multiLang->GetTextItem(TDS_DEPARTMENT), LVCFMT_CENTER, 100);
	m_lcUnis.InsertColumn(4, theApp.multiLang->GetTextItem(TDS_PHONE), LVCFMT_CENTER, 100);
	m_lcUnis.InsertColumn(5, theApp.multiLang->GetTextItem(TDS_ACCESSGROUP), LVCFMT_CENTER, 100); //접근레벨
	m_lcUnis.InsertColumn(6, theApp.multiLang->GetTextItem(TDS_CARDSERIAL), LVCFMT_LEFT, rect.Width()-220);
	m_lcUnis.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT | LVS_EX_CHECKBOXES | LVS_EX_HEADERDRAGDROP);
	m_lcUnis.ModifyStyle(LVS_TYPEMASK, LVS_REPORT);

	ResetControl();		
	
	// 외부 컨트롤 초기화
	switch(sc.exControl.controlType)
	{
	case NONE:
		break;
	case PAXTON:
		//paxton.SampleTest(1,1);
		if(!paxton.Initialize(sc.exControl.remoteHost, sc.exControl.remotePort))
		{
			MessageBox(theApp.multiLang->GetTextItem(TDS_EXCONTROL_NOTINIT));		
		}
		if(!paxton.AuthenticateUser(sc.exControl.userName, sc.exControl.userPassword))
		{
			MessageBox(theApp.multiLang->GetTextItem(TDS_EXCONTROL_AUTHENTIFAIL));			
		}
	}

	// 동기화 리스트 초기화
	InitializeSyncList();

	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CExternalControlTab_SyncUser::InitializeSyncList()
{
	if(m_udb2.svrConnect(sc.udbServerIP, sc.udbServerPort) != RSP_OK)
	{
		m_udb2.ErrorMessage("[C:UDB2] Fail to connect UDB_Server");
		return;
	}
	if(m_udb2.dbConnect(theApp.dbMainInfo.OdbcName, theApp.dbMainInfo.LogonID, theApp.dbMainInfo.LogonPW) != RSP_OK)
	{
		m_udb2.ErrorMessage("[C:UDB2] Fail to connect UNIS_Database");
		m_udb2.svrDisconnect();
		return;
	}

	OnBtRefresh();
}

void CExternalControlTab_SyncUser::ResetControl()
{
	GetDlgItem(IDC_GB_OPTION)->SetWindowText(theApp.multiLang->GetTextItem(TDS_EXCONTROL_SYNCOPTION));
	GetDlgItem(IDC_BT_REFRESH)->SetWindowText(theApp.multiLang->GetTextItem(TDM_REFRESH));
	//GetDlgItem(IDC_BT_SYNCBOTH)->SetWindowText(theApp.multiLang->GetTextItem(TDS_EXCONTROL_SYNCHRONIZATIOIN));
 	GetDlgItem(IDC_RD_BOTH)->SetWindowText(theApp.multiLang->GetTextItem(TDS_EXCONTROL_BOTH));
 	GetDlgItem(IDC_RD_ONESIDE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_EXCONTROL_ONSIDE));

	GetDlgItem(IDC_ET_SELECTFROMEX)->SetWindowText(theApp.multiLang->GetTextItem(TDS_INPUT_ID_OR_NAME));
	GetDlgItem(IDC_ET_SELECTFROMUNIS)->SetWindowText(theApp.multiLang->GetTextItem(TDS_INPUT_ID_OR_NAME));

	if(((CButton *)GetDlgItem(IDC_RD_BOTH))->GetCheck())
	{
		GetDlgItem(IDC_BT_SENDTOUNIS)->EnableWindow(FALSE);
		GetDlgItem(IDC_BT_SENDTOEXTERNAL)->EnableWindow(FALSE);
		GetDlgItem(IDC_BT_SYNCBOTH)->EnableWindow(TRUE);
	}
	else
	{
		GetDlgItem(IDC_BT_SENDTOUNIS)->EnableWindow(TRUE);
		GetDlgItem(IDC_BT_SENDTOEXTERNAL)->EnableWindow(TRUE);
		GetDlgItem(IDC_BT_SYNCBOTH)->EnableWindow(FALSE);
	}
}

void CExternalControlTab_SyncUser::OnRdBoth() 
{
	((CButton *)GetDlgItem(IDC_RD_BOTH))->SetCheck(TRUE);
	((CButton *)GetDlgItem(IDC_RD_ONESIDE))->SetCheck(FALSE);

	ResetControl();	
}

void CExternalControlTab_SyncUser::OnRdOneside() 
{
	((CButton *)GetDlgItem(IDC_RD_BOTH))->SetCheck(FALSE);
	((CButton *)GetDlgItem(IDC_RD_ONESIDE))->SetCheck(TRUE);

	ResetControl();	
	
}

void CExternalControlTab_SyncUser::OnBtRefresh() 
{
	// 동기화 목록 새로 고침
	m_lcExternal.DeleteAllItems();
	m_lcUnis.DeleteAllItems();

	Refresh_ExternalControl();
	Refresh_Unis();	
	CheckSynUserList();
}

void CExternalControlTab_SyncUser::Refresh_ExternalControl() 
{
	long count=0; // user count
	m_users_ex=NULL;
	m_count_ex=0;

	switch(sc.exControl.controlType)
	{
		case NONE:
			break;
		case PAXTON:
			UserInfo* users;
			users = paxton.GetUsers(&count);				
			m_users_ex=new SyncUserInfo[count];
			//m_users_ex = (SyncUserInfo*)malloc(sizeof(SyncUserInfo) * count);
			memset(m_users_ex, 0, sizeof(SyncUserInfo)*count);
			for (int i=0; i< (int)count; i++)
			{				
//				m_users_ex[i]=ResetSyncUserInfoStruct();
// 				m_users_ex[i].AccessLevelId=0;
// 				m_users_ex[i].AccessLevelName="";
// 				m_users_ex[i].ActivationDate="";
// 				m_users_ex[i].ActivationDate="";
// 				m_users_ex[i].Active=0;
// 				m_users_ex[i].AlarmUser=0;
// 				m_users_ex[i].AntiPassbackUser=0;
// 				m_users_ex[i].Batch=0;
// 				m_users_ex[i].CardNo="";
// 				m_users_ex[i].DepartmentId=0;
// 				m_users_ex[i].DepartmentName="";
// 				m_users_ex[i].DisplayName="";
// 				m_users_ex[i].expiryDate="";
// 				m_users_ex[i].Extension="";
// 				m_users_ex[i].Fax="";
// 				m_users_ex[i].FirstName="";
// 				m_users_ex[i].Global=0;
// 				m_users_ex[i].LastAccessTime="";
// 				m_users_ex[i].LastArea="";
// 				m_users_ex[i].LastAreaId=0;
// 				m_users_ex[i].LastUpdated="";
// 				m_users_ex[i].MiddleName="";
// 				m_users_ex[i].Picture="";
// 				m_users_ex[i].PIN="";
// 				m_users_ex[i].Surname="";
// 				m_users_ex[i].Telephone="";
// 				m_users_ex[i].UserId=0;
				
				m_users_ex[i].UserId = users[i].UserId;
				sprintf(m_users_ex[i].FirstName,"%s",CString(users[i].FirstName));
				SysFreeString(users[i].FirstName);
				sprintf(m_users_ex[i].MiddleName ,"%s",CString(users[i].MiddleName));
				SysFreeString(users[i].MiddleName);
				sprintf(m_users_ex[i].Surname ,"%s", CString(users[i].Surname));				
				SysFreeString(users[i].Surname);
				sprintf(m_users_ex[i].DisplayName,"%s",CString(users[i].DisplayName));				
				SysFreeString(users[i].DisplayName);
				m_users_ex[i].DepartmentId=users[i].DepartmentId;
				sprintf(m_users_ex[i].DepartmentName ,"%s", CString(users[i].Department));				
				SysFreeString(users[i].Department);
				m_users_ex[i].AccessLevelId=users[i].AccessLevelId;
				sprintf(m_users_ex[i].AccessLevelName ,"%s", CString(users[i].AccessLevel));				
				SysFreeString(users[i].AccessLevel);
				sprintf(m_users_ex[i].ActivationDate ,"%s", CString(users[i].ActivationDate));				
				SysFreeString(users[i].ActivationDate);
				m_users_ex[i].Active=users[i].Active;
				sprintf(m_users_ex[i].CardNo,"%s",GetCardsFromEx(m_users_ex[i].UserId));
				sprintf(m_users_ex[i].Telephone,"%s",CString(users[i].Telephone));
			}
			break;

	}

	m_count_ex=count;
	//ItemList* items= paxton.GetDepartments(&count);

	int ninsertIndex=0;
	for (int i=0; i< (int)count; i++)
	{	
		if(!m_users_ex[i].Active)
			continue;
		CString str,strTemp, strTemp1, strTemp2;
		m_lcExternal.InsertItem(ninsertIndex, "");
		str.Format("%d", m_users_ex[i].UserId);
		//m_lcExternal.SetItemText(ninsertIndex, 1, str);	
		m_lcExternal.SetItemText(ninsertIndex, 1, Val2Str(m_users_ex[i].UserId, sc.uidCipher));			
		strTemp=m_users_ex[i].FirstName;
		strTemp1=m_users_ex[i].MiddleName;
		strTemp2=m_users_ex[i].Surname;
		str="";str.Format("%s%s%s", strTemp, strTemp1, strTemp2);
		m_lcExternal.SetItemText(ninsertIndex, 2, str);
		strTemp=m_users_ex[i].DepartmentName;
		str="";str.Format("%d : %s",m_users_ex[i].DepartmentId,strTemp);
		m_lcExternal.SetItemText(ninsertIndex, 3, str);
		str="";str=m_users_ex[i].Telephone;
		m_lcExternal.SetItemText(ninsertIndex, 4, str);
		strTemp=m_users_ex[i].AccessLevelName;
		str="";str.Format("%d : %s",m_users_ex[i].AccessLevelId,strTemp);
		m_lcExternal.SetItemText(ninsertIndex, 5, str);
		//CString strCards=GetCardsFromEx(m_users_ex[i].UserId);
		m_lcExternal.SetItemText(ninsertIndex, 6, m_users_ex[i].CardNo);
		ninsertIndex++;
	}
}


void CExternalControlTab_SyncUser::Refresh_Unis() 
{
	m_users_unis=NULL;
	m_count_unis=0;

// UNIS 목록 새로 고고침
	BYTE retVal;
	CString	str;
	long	d_id;							long l_id;
	char	d_name[SIZE_NAME+1];			long l_name;
	char    d_unique[SIZE_UNIQUEID+1];		long l_unique;
	char	d_regDate[SIZE_DATETIME+1];		long l_regDate;
	char    d_access[SIZE_CODE4+1];			long l_access;
	char    d_accessName[SIZE_NAME+1];		long l_accessName;
	char    d_office[SIZE_OFFICE_CODE+1];	long l_office;
	char    d_post[SIZE_POST_CODE+1];		long l_post;
	char    d_staff[SIZE_STAFF_CODE+1];		long l_staff;
	char	d_authority[SIZE_CODE4+1];		long l_authority;
	char    d_work[SIZE_CODE4+1];			long l_work;
	char    d_meal[SIZE_CODE4+1];			long l_meal;
	char    d_money[SIZE_CODE4+1];			long l_money;
	char	d_phone[SIZE_PHONE+1];			long l_phone;
//	char	d_cardNo[SIZE_CARDNUM+1];		long l_cardNo;
	char	d_deptName[SIZE_POST_CODE+1];	long l_deptName;
	long    d_count;						long l_count;

//	str.Format("where u.L_Type = %d and u.L_ID = e.L_UID and e.C_Post = p.C_Code and u.C_AccessGroup = a.C_Code", USER_EMPLOYE);
	str.Format("where u.L_Type = %d", USER_EMPLOYE);

	if(sc.blacklist) 
		str += " and u.L_BlackList = 0 ";
	str += " order by u.L_ID"; // ID 순으로 

	retVal = theApp.udb.dbRecordRead("tUser", 1, "where L_Type=0",
			"count(*)", COL_LONG, &d_count, sizeof d_count, &l_count);
	if(d_count<1)
		return;

//	retVal = theApp.udb.dbFetchRead("tUser u, tEmploye e, cPost p, cAccessGroup a", 15, str,
	retVal = theApp.udb.dbFetchRead("tUser u left outer join tEmploye e on(u.L_ID=e.L_UID) \
											left outer join cPost p on(e.C_Post=p.C_Code) \
											left outer join cAccessGroup a on(u.C_AccessGroup=a.C_Code)",15, str,
			"u.L_ID", COL_LONG, &d_id, sizeof d_id, &l_id,
			"u.C_Name", COL_VCHAR, d_name, sizeof d_name, &l_name,
			"u.C_Unique", COL_VCHAR, d_unique, sizeof d_unique, &l_unique,
			"u.C_RegDate", COL_VCHAR, d_regDate, sizeof d_regDate, &l_regDate,
			"u.C_AccessGroup", COL_CHAR, d_access, sizeof d_access, &l_access,
			"e.C_Office", COL_VCHAR, d_office, sizeof d_office, &l_office,
			"e.C_Post", COL_VCHAR, d_post, sizeof d_post, &l_post,
			"e.C_Staff", COL_VCHAR, d_staff, sizeof d_staff, &l_staff,
			"e.C_Authority", COL_CHAR, d_authority, sizeof d_authority, &l_authority,
			"e.C_Work", COL_CHAR, d_work, sizeof d_work, &l_work,
			"e.C_Meal", COL_CHAR, d_meal, sizeof d_meal, &l_meal,
			"e.C_Money", COL_CHAR, d_money, sizeof d_money, &l_money,
			"e.C_Phone", COL_VCHAR, d_phone, sizeof d_phone, &l_phone,
			"p.C_Name", COL_VCHAR, d_deptName, sizeof d_deptName, &l_deptName,
			"a.C_Name", COL_VCHAR, d_accessName, sizeof d_accessName, &l_accessName);

	int nItem = 0;
	m_users_unis=new SyncUserInfo[d_count];
	memset(m_users_unis, 0, sizeof(SyncUserInfo)*d_count);
	while(retVal == RSP_OK)
	{
		retVal = theApp.udb.dbFetchGet();
		if(retVal == RSP_OK)
		{
//			m_users_unis[nItem]=ResetSyncUserInfoStruct();
// 			m_users_unis[nItem].AccessLevelId=0;
// 			m_users_unis[nItem].AccessLevelName="";
// 			m_users_unis[nItem].ActivationDate="";
// 			m_users_unis[nItem].ActivationDate="";
// 			m_users_unis[nItem].Active=0;
// 			m_users_unis[nItem].AlarmUser=0;
// 			m_users_unis[nItem].AntiPassbackUser=0;
// 			m_users_unis[nItem].Batch=0;
// 			m_users_unis[nItem].CardNo="";
// 			m_users_unis[nItem].DepartmentId=0;
// 			m_users_unis[nItem].DepartmentName="";
// 			m_users_unis[nItem].DisplayName="";
// 			m_users_unis[nItem].expiryDate="";
// 			m_users_unis[nItem].Extension="";
// 			m_users_unis[nItem].Fax="";
// 			m_users_unis[nItem].FirstName="";
// 			m_users_unis[nItem].Global=0;
// 			m_users_unis[nItem].LastAccessTime="";
// 			m_users_unis[nItem].LastArea="";
// 			m_users_unis[nItem].LastAreaId=0;
// 			m_users_unis[nItem].LastUpdated="";
// 			m_users_unis[nItem].MiddleName="";
// 			m_users_unis[nItem].Picture="";
// 			m_users_unis[nItem].PIN="";
// 			m_users_unis[nItem].Surname="";
// 			m_users_unis[nItem].Telephone="";
// 			m_users_unis[nItem].UserId=0;

			CString str;
			m_users_unis[nItem].UserId=d_id;
			sprintf(m_users_unis[nItem].FirstName,"%s",d_name);
			sprintf(m_users_unis[nItem].DisplayName,"%s",d_name);
			m_users_unis[nItem].DepartmentId=atoi(d_post);
			sprintf(m_users_unis[nItem].DepartmentName,"%s",d_deptName);
			sprintf(m_users_unis[nItem].Telephone,"%s",d_phone);
			m_users_unis[nItem].AccessLevelId=atoi(d_access);
			sprintf(m_users_unis[nItem].AccessLevelName,"%s",d_accessName);
			sprintf(m_users_unis[nItem].ActivationDate,"%s",d_regDate);
			sprintf(m_users_unis[nItem].CardNo,"%s",GetCardNums(d_id));

			/*
		    BSTR bstr;
			// sTime을 유니코드로 변환하기에 앞서 먼저 그 길이를 알아야 한다.
			int nLen = MultiByteToWideChar(CP_ACP, 0, sTime, lstrlen(sTime), NULL, NULL);
			// 얻어낸 길이만큼 메모리를 할당한다.
			bstr = SysAllocStringLen(NULL, nLen);
			// 이제 변환을 수행한다.
			MultiByteToWideChar(CP_ACP, 0, sTime, lstrlen(sTime), bstr, nLen);
	        // 필요없어지면 제거한다.
		    SysFreeString(bstr);
			*/
			/*
			int nLen = MultiByteToWideChar(CP_ACP, 0, d_name, lstrlen(d_name), NULL, NULL);
			m_bstrName = SysAllocStringLen(NULL, nLen);
			MultiByteToWideChar(CP_ACP, 0, d_name, lstrlen(d_name), m_bstrName, nLen);
			m_users_unis[nItem].Surname=m_bstrName;

			nLen = MultiByteToWideChar(CP_ACP, 0, d_deptName, lstrlen(d_deptName), NULL, NULL);
			m_bstrDept = SysAllocStringLen(NULL, nLen);
			MultiByteToWideChar(CP_ACP, 0, d_deptName, lstrlen(d_deptName), m_bstrDept, nLen);
			m_users_unis[nItem].Department=m_bstrDept;

			nLen = MultiByteToWideChar(CP_ACP, 0, d_phone, lstrlen(d_phone), NULL, NULL);
			m_bstrPhone = SysAllocStringLen(NULL, nLen);
			MultiByteToWideChar(CP_ACP, 0, d_phone, lstrlen(d_phone), m_bstrPhone, nLen);
			m_users_unis[nItem].Telephone=m_bstrPhone;

			nLen = MultiByteToWideChar(CP_ACP, 0, d_accessName, lstrlen(d_accessName), NULL, NULL);
			m_bstrAccess = SysAllocStringLen(NULL, nLen);
			MultiByteToWideChar(CP_ACP, 0, d_accessName, lstrlen(d_accessName), m_bstrAccess, nLen);
			m_users_unis[nItem].AccessLevel=m_bstrAccess;

			nLen = MultiByteToWideChar(CP_ACP, 0, d_regDate, lstrlen(d_regDate), NULL, NULL);
			m_bstrActivateDate = SysAllocStringLen(NULL, nLen);
			MultiByteToWideChar(CP_ACP, 0, d_regDate, lstrlen(d_regDate), m_bstrActivateDate, nLen);
			m_users_unis[nItem].ActivationDate=m_bstrActivateDate;
			// 메모리 해제해 줄것
			*/

			m_lcUnis.InsertItem(nItem, "");
			str.Format("%d",d_id);
			//m_lcUnis.SetItemText(nItem, 1, str);
			m_lcUnis.SetItemText(nItem, 1, Val2Str(d_id, sc.uidCipher));			
			m_lcUnis.SetItemText(nItem, 2, d_name);
			m_lcUnis.SetItemText(nItem, 3, GetPostName(d_post));
			m_lcUnis.SetItemText(nItem, 4, d_phone);
			m_lcUnis.SetItemText(nItem, 5, GetAccessName(d_access));
			//CString cardNo=GetCardNums(d_id);
			m_lcUnis.SetItemText(nItem, 6, m_users_unis[nItem].CardNo);
			nItem++;			
		}
	}
	m_count_unis=nItem;
	if(retVal == RSP_ERROR)
	{
		theApp.udb.ErrorMessage("[R:tUser,tEmploye] Fail to get Employe List.!!!");
	}
	theApp.udb.dbFetchEnd();
}

CString CExternalControlTab_SyncUser::GetCardNums(int uid) 
{
	BYTE retVal;
	char	d_cardNo[SIZE_CARDNUM+1];		long l_cardNo;
	CString	str;

	CString	strCardNo;
	str.Format("where a.L_Type = %d and a.L_ID=%d and a.L_ID = c.L_UID", USER_EMPLOYE,uid);
	if(sc.blacklist) 
		str += " and a.L_BlackList = 0 ";
	str += " order by a.L_ID"; // ID 순으로 
	retVal = m_udb2.dbFetchRead("tUser a,iUserCard c", 1, str,
			"c.C_CardNum", COL_VCHAR, d_cardNo, sizeof d_cardNo, &l_cardNo);
	int count=0;
	while(retVal == RSP_OK)
	{
		retVal = m_udb2.dbFetchGet();
		if(retVal == RSP_OK)
		{
			if(count>0)
				strCardNo+=",";
			strCardNo+=d_cardNo;
			count++;
		}
	}
	m_udb2.dbFetchEnd();

	return strCardNo;
}

void CExternalControlTab_SyncUser::OnBtSelectFromUnis()
{
	int count,i;
	count = m_lcUnis.GetItemCount();
	for(i=0; i<count;i++)
	{
		CString selectText;
		GetDlgItemText(IDC_ET_SELECTFROMUNIS,selectText);
		CString  name = m_lcUnis.GetItemText(i, 2);
		selectText.MakeUpper();
		name.MakeUpper();		
		if(strcmp(selectText,name)==0)
		{
			m_lcUnis.EnsureVisible(i , TRUE);
			m_lcUnis.SetItemState(i,LVIS_SELECTED|LVIS_FOCUSED, LVIS_SELECTED|LVIS_FOCUSED);
			m_lcUnis.SetFocus();
		}
	}
}

void CExternalControlTab_SyncUser::OnBtSelectFromEx()
{
	int count,i;
	count = m_lcExternal.GetItemCount();
	for(i=0; i<count;i++)
	{
		CString selectText;
		GetDlgItemText(IDC_ET_SELECTFROMEX,selectText);
		CString  name = m_lcExternal.GetItemText(i, 2);
		selectText.MakeUpper();
		name.MakeUpper();	
		if(strcmp(selectText,name)==0)
		{
			m_lcExternal.EnsureVisible(i , TRUE);
			m_lcExternal.SetItemState(i,LVIS_SELECTED|LVIS_FOCUSED, LVIS_SELECTED|LVIS_FOCUSED);
			m_lcExternal.SetFocus();
		}
	}
}

void CExternalControlTab_SyncUser::CheckSynUserList()
{
	int count,i;
	count = m_lcExternal.GetItemCount();
	for(i=0; i<count;i++)
	{
		CString  id = m_lcExternal.GetItemText(i, 1);
		CString  name = m_lcExternal.GetItemText(i, 2);
		CString  department = m_lcExternal.GetItemText(i, 3);
		CString  cards = m_lcExternal.GetItemText(i, 6);
		if(!CheckUserExist_Unis(id,name,cards))
			m_lcExternal.SetCheck(i, TRUE);
	}

	count = m_lcUnis.GetItemCount();
	for(i=0; i<count;i++)
	{
		CString  id = m_lcUnis.GetItemText(i, 1);
		CString  name = m_lcUnis.GetItemText(i, 2);
		CString  department = m_lcUnis.GetItemText(i, 3);
		CString  cards = m_lcExternal.GetItemText(i, 6);
		if(!CheckUserExist_Ex(id,name,cards))
			m_lcUnis.SetCheck(i, TRUE);
	}
}

// ture 존재 , false 미존재
bool CExternalControlTab_SyncUser::CheckUserExist_Ex(long id)
{
	for (int i=0; i<m_count_ex; i++)
	{	
		long nID=m_users_ex[i].UserId;

		if(nID==id)
			return true;
	}
	return false;
}

bool CExternalControlTab_SyncUser::CheckUserExist_Ex(CString id, CString name, CString cards)
{
	for (int i=0; i<m_count_ex; i++)
	{	
		long nID=m_users_ex[i].UserId;
		CString strFirstname=m_users_ex[i].FirstName;
		CString strMiddlename=m_users_ex[i].MiddleName;
		CString strSurname=m_users_ex[i].Surname;
		CString strName; strName.Format("%s%s%s", strFirstname, strMiddlename, strSurname);

		CString strCards=m_users_ex[i].CardNo;
//		long nDepartmentID=m_users_ex[i].DepartmentId;
//		CString strDepartmentName=m_users_ex[i].DepartmentName;
// 		CString strDepartment; strDepartment.Format("%d : %s",nDepartmentID,strDepartmentName);

		if(nID==atoi(id) && strcmp(strName,name)==0 && strcmp(strCards,cards)==0)
			return true;
	}
	return false;
}

bool CExternalControlTab_SyncUser::CheckUserExist_Unis(CString id, CString name, CString cards)
{
	for (int i=0; i<m_count_unis; i++)
	{
		long nID=m_users_unis[i].UserId;
		CString strFirstName=m_users_unis[i].FirstName;
		CString strMiddleName=m_users_unis[i].MiddleName;
		CString strSurName=m_users_unis[i].Surname;
		CString strName; strName.Format("%s%s%s", strFirstName, strMiddleName, strSurName);

		CString strCards=m_users_unis[i].CardNo;
//		long nDepartmentID=m_users_unis[i].DepartmentId;
//		CString strDepartmentName=m_users_unis[i].DepartmentName;

//		CString strDepartment; strDepartment.Format("%d : %s",nDepartmentID,strDepartmentName);

		if(nID==atoi(id) && strcmp(strName,name)==0 && strcmp(strCards,cards)==0)
			return true;
	}
	
	return false;
}

CString CExternalControlTab_SyncUser::GetCardsFromEx(long id)
{
	long count=0;
	ItemList* cards= paxton.GetCards(id,&count);


	CString strCards, strTemp;
	for (int i=0; i<count; i++ )
	{
		if(i>0)
			strTemp.Format(",%d",cards[i].key);
		else
			strTemp.Format("%d",cards[i].key);
		strCards+=strTemp;
	}
	return strCards;
}

void CExternalControlTab_SyncUser::OnBtSyncboth() // 외부 장비 <-> UNIS
{
	CheckSynUserList(); // 동기화시 없는 사용자만 Insert, (update,delete는 하지 않음)

	SendToUnis();	
	SendToExternal();
	
	BroadcastClientModify(JOB_CLASS_POST, JOB_PROC_MODIFY, "", 0, 0);
	OnBtRefresh();
	
}

void CExternalControlTab_SyncUser::OnBtSendToUnis() 
{
	if(m_hWait) return;
	m_hWait = CreateDialog(AfxGetInstanceHandle(), MAKEINTRESOURCE(IDD_PLEASEWAIT), this->m_hWnd, dlgProc);
	
	int count,i;
	count = m_lcExternal.GetItemCount();
	for(i=0; i<count;i++)
	{
		if(m_lcExternal.GetCheck(i))
		{
			CString  id = m_lcExternal.GetItemText(i, 1);
			CString  name = m_lcExternal.GetItemText(i, 2);
			CString  department = m_lcExternal.GetItemText(i, 3);
			CString  phone = m_lcExternal.GetItemText(i, 4);
			CString  access = m_lcExternal.GetItemText(i, 5);
			CString  cards = m_lcExternal.GetItemText(i, 6);
			SyncUserInfo user= GetUserFromEx(atol(id),name,cards);

			BYTE retVal;
			long	d_id;							long l_id;
			char	d_name[SIZE_NAME+1];			long l_name;
			char	d_regDate[SIZE_DATETIME];		long l_regDate=0;
			char    d_access[SIZE_CODE4+1];			long l_access=0;
			char    d_post[SIZE_POST_CODE+1];		long l_post;
			char	d_phone[SIZE_PHONE+1];			long l_phone;
			long	d_type;							//long l_type;
			long	d_blackList;					//long l_blackList;
			long	d_verifyLevel;
			long    d_accesstype;		
			long	d_optdatelimit;					//long l_optdatelimit;
			long	d_identify;						//long l_identify;
			char    d_passbackstatus[SIZE_CODE4+1];	long l_passbackstatus;
			long	d_isnotice;						//long l_isnotice;
			long	d_exceptpassback;				//long l_exceptpassback;
			long	d_logonlocked;					//long l_logonlocked;
			char    d_office[SIZE_OFFICE_CODE+1];	long l_office;
			char    d_staff[SIZE_STAFF_CODE+1];		long l_staff;
			char    d_authority[SIZE_CODE4+1];		long l_authority;
			char    d_work[SIZE_CODE4+1];			long l_work;
			char    d_money[SIZE_CODE4+1];			long l_money;
			char    d_meal[SIZE_CODE4+1];			long l_meal;

			d_id=atol(id);
			l_name=sprintf(d_name,"%s",name);
			l_phone=sprintf(d_phone,"%s",phone);
			CString str,strTemp;
			// 부서 코드
			int index=	department.Find(" :");
			str=department.Left(index);
			l_post=sprintf(d_post,"%s",str);
			UpdateDepartment_Unis(department);
			// 출입 그룹 코드
			index=	access.Find(" :");
			str=access.Left(index);
			l_access=sprintf(d_access,"%s",str/*.TrimLeft(" ")*/);
			UpdateAccessGroup_Unis(access);
			str=user.ActivationDate;
			strTemp=str.Replace(" ","");
			strTemp=str.Replace("-","");
			strTemp=str.Replace(":","");
			if(strcmp(str,"")==0)
			{
				COleDateTime dt = COleDateTime::GetCurrentTime();
				str.Format("%04d%02d%02d%02d%02d%02d", 
					dt.GetYear(), dt.GetMonth(), dt.GetDay(), dt.GetHour(), dt.GetMinute(), dt.GetSecond());
			}
			l_regDate=sprintf(d_regDate,"%s",str);
			// 타입
			d_type=0;
			d_blackList=0;
			d_verifyLevel=0;
			d_accesstype=0;
			d_optdatelimit=0;
			d_identify=0;
			l_passbackstatus=sprintf(d_passbackstatus,"****");
			d_isnotice=0;
			d_exceptpassback=0;
			d_logonlocked=0;

			l_office=sprintf(d_office,"****");
			l_staff=sprintf(d_staff,"****");
			l_authority=sprintf(d_authority,"****");	
			l_work=sprintf(d_work,"****");
			l_money=sprintf(d_money,"****");
			l_meal=sprintf(d_meal,"****");


			CString strQuery;
			//strQuery.Format("where L_ID=%d and C_Name='%s'", d_id, d_name);
			strQuery.Format("where L_ID=%d", d_id);
			retVal = theApp.udb.dbRecordRead("tUser", 1, strQuery,
					"L_ID", COL_LONG, &d_id, sizeof(LONG), &l_id
					/*"C_Name", COL_VCHAR, d_name, sizeof d_name, &l_name*/);

			if(retVal == RSP_NODATA)
			{
				retVal = theApp.udb.dbRecordWrite("tUser", 14,
					"L_ID", COL_LONG, &d_id, sizeof(LONG),
					"C_Name", COL_VCHAR, d_name, strlen(d_name),
					"L_Type", COL_LONG, &d_type, sizeof(LONG),
					"C_RegDate", COL_CHAR, d_regDate, strlen(d_regDate),
					"L_Blacklist", COL_LONG, &d_blackList, sizeof(LONG),					
					"C_AccessGroup", COL_VCHAR, d_access, strlen(d_access),
					"L_VerifyLevel", COL_LONG, &d_verifyLevel, sizeof(LONG),
					"L_AccessType", COL_LONG, &d_accesstype, sizeof(LONG),
					"L_OptDateLimit", COL_LONG, &d_optdatelimit, sizeof(LONG),
					"L_Identify", COL_LONG, &d_identify, sizeof(LONG),
					"C_PassbackStatus", COL_CHAR, d_passbackstatus, sizeof(LONG),
					"L_IsNotice", COL_LONG, &d_isnotice, sizeof(LONG),
					"L_LogonLocked", COL_LONG, &d_logonlocked, sizeof(LONG),
					"L_ExceptPassback", COL_LONG, &d_exceptpassback, sizeof(LONG));										
							
				retVal = theApp.udb.dbRecordWrite("tEmploye", 9,
						"L_UID", COL_LONG, &d_id, sizeof(LONG),
						"C_Post", COL_VCHAR, d_post, strlen(d_post),
						"C_Phone",COL_VCHAR, d_phone, strlen(d_phone),
						"C_Office", COL_VCHAR, d_office, l_office,
						"C_Staff", COL_VCHAR, d_staff, l_staff,
						"C_Authority", COL_CHAR, d_authority, l_authority,
						"C_Work", COL_CHAR, d_work, l_work,
						"C_Meal", COL_CHAR, d_meal, l_meal,
						"C_Money", COL_CHAR, d_money, l_money);
				
				InsertUserCards_Unis(cards,d_id);

				// 리스트에 추가
				((CViewEmploye*)theApp.pChildView[VIEW_EMPLOYE])->InsertViewItemWithID(d_id);

			}
			else if(retVal == RSP_OK)
			{
// 				if(atol(id)!=d_id && strcmp(name,d_name)!=0)
// 				{
					strQuery.Format("where L_ID=%s",id);
					retVal = theApp.udb.dbRecordUpdate("tUser", 3, strQuery, 						
							"C_Name", COL_VCHAR, d_name, l_name,
							"C_RegDate", COL_VCHAR, d_regDate, l_regDate,
							"C_AccessGroup", COL_VCHAR, d_access, l_access);
					UpdateEmployee_Unis(d_id,d_post,d_phone);
// 				}
				UpdateUserCards_Unis(cards, d_id); 
			}
			if(retVal!=RSP_ERROR)
				UpdateAccessGroup_Unis(access);

			if(retVal==RSP_OK)
			{
				DBSaveAuditServerLog(sc.logon.uid, JOB_CLASS_EMPLOYE, JOB_PROC_INSERT, Val2Str(d_id, sc.uidCipher));
// 				if(theApp.udb.dbType == DB_ACCESS) Sleep(500); // 자료 Commit 시간 확보
// 				else Sleep(100);
// 				CHANGED_USERDATA_PROPERTY_1 up1;
// 				memset(&up1, 0, sizeof(CHANGED_USERDATA_PROPERTY_1));
// 				up1.finger = m_ChangedFinger;
// 				up1.rfid = m_ChangedRFID;
// 				BroadcastClientModify(JOB_CLASS_EMPLOYE, JOB_PROC_INSERT, d_id, &up1, 0);
// 				m_ChangedFinger = FALSE;
// 				m_ChangedRFID = FALSE;
				InsertAutoDownList(JOB_CLASS_EMPLOYE, JOB_PROC_INSERT, d_id, d_access, d_office);

			}
		}
	}
	OnBtRefresh();

	if(m_hWait) ::EndDialog(m_hWait, TRUE);
	m_hWait = NULL;
}

void CExternalControlTab_SyncUser::OnBtSendToExternal() 
{
	if(m_hWait) return;
	m_hWait = CreateDialog(AfxGetInstanceHandle(), MAKEINTRESOURCE(IDD_PLEASEWAIT), this->m_hWnd, dlgProc);

	int count,i;
	count = m_lcUnis.GetItemCount();
	for(i=0; i<count;i++)
	{
		if(m_lcUnis.GetCheck(i))
		{
			CString  id = m_lcUnis.GetItemText(i, 1);
			CString  name = m_lcUnis.GetItemText(i, 2);
			CString  department = m_lcUnis.GetItemText(i, 3);
			CString  phone = m_lcUnis.GetItemText(i, 4);
			CString  access = m_lcUnis.GetItemText(i, 5);
			CString  card = m_lcUnis.GetItemText(i, 6);
			SyncUserInfo user=GetUserFromUnis(atol(id),name,card);

			long accessLevelId = user.AccessLevelId; 
			long departmentId = user.DepartmentId;
			BOOL antiPassbackInd = FALSE;
			BOOL alarmUserInd = FALSE;
			CString firstName=user.FirstName; 
			CString middleName=user.MiddleName; 
			CString surname=user.Surname;
			CString telephoneNo=user.Telephone; 
			CString telephoneExtension;
			CString pinCode;
			CString pictureFileName; 
			CString activationDate=user.ActivationDate;
			if(strcmp(activationDate,"")==0)
			{
				COleDateTime dt = COleDateTime::GetCurrentTime();
				activationDate.Format("%04d-%02d-%02d %02d:%02d:%02d", 
					dt.GetYear(), dt.GetMonth(), dt.GetDay(), dt.GetHour(), dt.GetMinute(), dt.GetSecond());
			}
			else
			{
				CString str, strTemp;
				str=activationDate;
				activationDate.Format("%s-%s-%s %s:%s:%s", str.Left(4), str.Mid(4,2), str.Mid(6,2), str.Mid(8,2), str.Mid(10,2), str.Mid(12,2));
			}
			long cardNumber = atol(user.CardNo);
			long cardTypeId = 0; 
			BOOL active = TRUE;
			CString faxNo;
			CString expiryDate=""; //"1753-01-01 12:01:01";
			CString *customFields=NULL;

			bool retValue;
			if(CheckUserExist_Ex(atol(id)))
				retValue=	paxton.UpdateUserRecord(atol(id),accessLevelId,departmentId,antiPassbackInd,alarmUserInd,firstName,middleName,surname,
					telephoneNo,telephoneExtension,pinCode,pictureFileName,activationDate,active,faxNo,expiryDate,customFields);
			else
				retValue=	paxton.AddUserRecord(accessLevelId, departmentId, antiPassbackInd, alarmUserInd, firstName, middleName, surname,
					telephoneNo, telephoneExtension, pinCode, pictureFileName, activationDate, cardNumber, cardTypeId, active, faxNo, expiryDate, customFields);
			if(retValue)
			{
				InsertUserCards_Ex(card,atol(id));
			}	
		}
	}
	OnBtRefresh();

	if(m_hWait) ::EndDialog(m_hWait, TRUE);
	m_hWait = NULL;
}

void CExternalControlTab_SyncUser::SendToUnis() 
{
	if(m_hWait) return;
	m_hWait = CreateDialog(AfxGetInstanceHandle(), MAKEINTRESOURCE(IDD_PLEASEWAIT), this->m_hWnd, dlgProc);

	int count,i;
	count = m_lcExternal.GetItemCount();
	for(i=0; i<count;i++)
	{
		if(m_lcExternal.GetCheck(i))
		{
			CString  id = m_lcExternal.GetItemText(i, 1);
			CString  name = m_lcExternal.GetItemText(i, 2);
			CString  department = m_lcExternal.GetItemText(i, 3);
			CString  phone = m_lcExternal.GetItemText(i, 4);
			CString  access = m_lcExternal.GetItemText(i, 5);
			CString  cards = m_lcExternal.GetItemText(i, 6);
			SyncUserInfo user= GetUserFromEx(atol(id),name,cards);


			BYTE retVal;
			long	d_id;							long l_id;
			char	d_name[SIZE_NAME+1];			long l_name;
			char	d_regDate[SIZE_DATETIME];		long l_regdate;
			char    d_access[SIZE_CODE4+1];			long l_access;
			char    d_post[SIZE_POST_CODE+1];		long l_post;
			char	d_phone[SIZE_PHONE+1];			long l_phone;
			long	d_type;							//long l_type;
			long	d_blackList;					//long l_blackList;
			long	d_verifyLevel;
			long    d_accesstype;		
			long	d_optdatelimit;					//long l_optdatelimit;
			long	d_identify;						//long l_identify;
			char    d_passbackstatus[SIZE_CODE4+1];	long l_passbackstatus;
			long	d_isnotice;						//long l_isnotice;
			long	d_exceptpassback;				//long l_exceptpassback;
			long	d_logonlocked;					//long l_logonlocked;
			char    d_office[SIZE_OFFICE_CODE+1];	long l_office;
			char    d_staff[SIZE_STAFF_CODE+1];		long l_staff;
			char    d_authority[SIZE_CODE4+1];		long l_authority;
			char    d_work[SIZE_CODE4+1];			long l_work;
			char    d_money[SIZE_CODE4+1];			long l_money;
			char    d_meal[SIZE_CODE4+1];			long l_meal;

			d_id=atol(id);
			l_name=	sprintf(d_name,"%s",name);
			l_phone=	sprintf(d_phone,"%s",phone);
			CString str,strTemp;
			// 부서 코드
			int index=	department.Find(" :");
			str=department.Left(index);
			l_post=	sprintf(d_post,"%s",str);
			UpdateDepartment_Unis(department);
			// 출입 그룹 코드
			index=	access.Find(" :");
			str=access.Left(index);
			l_access=	sprintf(d_access,"%s",str/*.TrimLeft(" ")*/);
			UpdateAccessGroup_Unis(access);
			str=user.ActivationDate;
			strTemp=str.Replace(" ","");
			strTemp=str.Replace("-","");
			strTemp=str.Replace(":","");
			if(strcmp(str,"")==0)
			{
				COleDateTime dt = COleDateTime::GetCurrentTime();
				str.Format("%04d%02d%02d%02d%02d%02d", 
					dt.GetYear(), dt.GetMonth(), dt.GetDay(), dt.GetHour(), dt.GetMinute(), dt.GetSecond());
			}
			l_regdate=	sprintf(d_regDate,"%s",str);


			// 타입
			d_type=0;
			d_blackList=0;
			d_verifyLevel=0;
			d_accesstype=0;
			d_optdatelimit=0;
			d_identify=0;
			l_passbackstatus=	sprintf(d_passbackstatus,"****");
			d_isnotice=0;
			d_exceptpassback=0;
			d_logonlocked=0;
			l_office=sprintf(d_office,"****");
			l_staff=sprintf(d_staff,"****");
			l_authority=sprintf(d_authority,"****");	
			l_work=sprintf(d_work,"****");
			l_money=sprintf(d_money,"****");
			l_meal=sprintf(d_meal,"****");
			CString strQuery;
			strQuery.Format("where L_ID=%d and C_Name='%s'", d_id, d_name);
			retVal = theApp.udb.dbRecordRead("tUser", 2, strQuery,
					"L_ID", COL_LONG, &d_id, sizeof(LONG), &l_id,
					"C_Name", COL_VCHAR, d_name, sizeof d_name, &l_name);

			if(retVal == RSP_NODATA)
			{
				retVal = theApp.udb.dbRecordWrite("tUser", 14,
					"L_ID", COL_LONG, &d_id, sizeof(LONG),
					"C_Name", COL_VCHAR, d_name, l_name,
					"L_Type", COL_LONG, &d_type, sizeof(LONG),
					"C_RegDate", COL_CHAR, d_regDate, l_regdate,
					"L_Blacklist", COL_LONG, &d_blackList, sizeof(LONG),						
					"C_AccessGroup", COL_VCHAR, d_access, l_access,
					"L_VerifyLevel", COL_LONG, &d_verifyLevel, sizeof(LONG),
					"L_AccessType", COL_LONG, &d_accesstype, sizeof(LONG),
					"L_OptDateLimit", COL_LONG, &d_optdatelimit, sizeof(LONG),
					"L_Identify", COL_LONG, &d_identify, sizeof(LONG),
					"C_PassbackStatus", COL_CHAR, d_passbackstatus, sizeof(LONG),
					"L_IsNotice", COL_LONG, &d_isnotice, sizeof(LONG),
					"L_LogonLocked", COL_LONG, &d_logonlocked, sizeof(LONG),
					"L_ExceptPassback", COL_LONG, &d_exceptpassback, sizeof(LONG));	
				
				if(retVal == RSP_OK)
				{
					retVal = theApp.udb.dbRecordWrite("tEmploye", 9,
						"L_UID", COL_LONG, &d_id, sizeof(LONG),
						"C_Post", COL_VCHAR, d_post, l_post,
						"C_Phone",COL_VCHAR, d_phone, l_phone,
						"C_Office", COL_VCHAR, d_office, l_office,
						"C_Staff", COL_VCHAR, d_staff, l_staff,
						"C_Authority", COL_CHAR, d_authority, l_authority,
						"C_Work", COL_CHAR, d_work, l_work,
						"C_Meal", COL_CHAR, d_meal, l_meal,
						"C_Money", COL_CHAR, d_money, l_money);

					InsertUserCards_Unis(cards,atol(id));
				}
			}
			if(retVal==RSP_OK)
			{
				DBSaveAuditServerLog(sc.logon.uid, JOB_CLASS_EMPLOYE, JOB_PROC_INSERT, Val2Str(d_id, sc.uidCipher));
				if(theApp.udb.dbType == DB_ACCESS) Sleep(500); // 자료 Commit 시간 확보
				else Sleep(100);
				// 리스트에 추가
				((CViewEmploye*)theApp.pChildView[VIEW_EMPLOYE])->InsertViewItemWithID(d_id);
// 				CHANGED_USERDATA_PROPERTY_1 up1;
// 				memset(&up1, 0, sizeof(CHANGED_USERDATA_PROPERTY_1));
// 				up1.finger = m_ChangedFinger;
// 				up1.rfid = m_ChangedRFID;
// 				BroadcastClientModify(JOB_CLASS_EMPLOYE, JOB_PROC_INSERT, d_id, &up1, 0);
// 				m_ChangedFinger = FALSE;
// 				m_ChangedRFID = FALSE;
				InsertAutoDownList(JOB_CLASS_EMPLOYE, JOB_PROC_INSERT, d_id, d_access, d_office);

			}

		}
	}
	
	if(m_hWait) ::EndDialog(m_hWait, TRUE);
	m_hWait = NULL;

}

void CExternalControlTab_SyncUser::SendToExternal() 
{
	if(m_hWait) return;
	m_hWait = CreateDialog(AfxGetInstanceHandle(), MAKEINTRESOURCE(IDD_PLEASEWAIT), this->m_hWnd, dlgProc);

	int count,i;
	count = m_lcUnis.GetItemCount();
	for(i=0; i<count;i++)
	{
		if(m_lcUnis.GetCheck(i))
		{
			CString  id = m_lcUnis.GetItemText(i, 1);
			CString  name = m_lcUnis.GetItemText(i, 2);
			CString  department = m_lcUnis.GetItemText(i, 3);
			CString  phone = m_lcUnis.GetItemText(i, 4);
			CString  access = m_lcUnis.GetItemText(i, 5);
			CString  card = m_lcUnis.GetItemText(i, 6);
			SyncUserInfo user=GetUserFromUnis(atol(id),name,card);

			long accessLevelId = user.AccessLevelId; 
			long departmentId = user.DepartmentId;
			BOOL antiPassbackInd = FALSE;
			BOOL alarmUserInd = FALSE;
			CString firstName=user.FirstName; 
			CString middleName=user.MiddleName; 
			CString surname=user.Surname;
			CString telephoneNo=user.Telephone; 
			CString telephoneExtension;
			CString pinCode;
			CString pictureFileName; 
			CString activationDate=user.ActivationDate;
			if(strcmp(activationDate,"")==0)
			{
				COleDateTime dt = COleDateTime::GetCurrentTime();
				activationDate.Format("%04d-%02d-%02d %02d:%02d:%02d", 
					dt.GetYear(), dt.GetMonth(), dt.GetDay(), dt.GetHour(), dt.GetMinute(), dt.GetSecond());
			}
			else
			{
				CString str, strTemp;
				str=activationDate;
				activationDate.Format("%s-%s-%s %s:%s:%s", str.Left(4), str.Mid(4,2), str.Mid(6,2), str.Mid(8,2), str.Mid(10,2), str.Mid(12,2));
			}
			long cardNumber = atol(user.CardNo);
			long cardTypeId = 0; 
			BOOL active = TRUE;
			CString faxNo;
			CString expiryDate="";//"1753-01-01 12:01:01";
			CString *customFields=NULL;
			bool retValue=	paxton.AddUserRecord(accessLevelId, departmentId, antiPassbackInd, alarmUserInd, firstName, middleName, surname,
				telephoneNo, telephoneExtension, pinCode, pictureFileName, activationDate, cardNumber, cardTypeId, active, faxNo, expiryDate, customFields);
			if(retValue)
			{
				InsertUserCards_Ex(card,atol(id));
			}
		}
	}
	
	if(m_hWait) ::EndDialog(m_hWait, TRUE);
	m_hWait = NULL;

}

void CExternalControlTab_SyncUser::UpdateEmployee_Unis(long uid, LPCSTR post, LPCSTR phone)
{		
	BYTE retVal;
	long	d_id;							long l_id;
	char    d_post[SIZE_POST_CODE+1];		long l_post=0;
	char	d_phone[SIZE_PHONE+1];			long l_phone=0;

	l_post = sprintf(d_post, "%s", post);
	l_phone = sprintf(d_phone, "%s", phone);

	CString strQuery;
	strQuery.Format("where L_UID=%d",uid);

	retVal = theApp.udb.dbRecordRead("tEmploye", 1, strQuery,
			"L_UID", COL_LONG, &d_id, sizeof(LONG), &l_id);

	if(retVal == RSP_NODATA)
	{							
		retVal = theApp.udb.dbRecordWrite("tEmploye", 3,
				"L_UID", COL_LONG, &uid, sizeof(LONG),
				"C_Post", COL_VCHAR, d_post, strlen(d_post),
				"C_Phone",COL_VCHAR, d_phone, strlen(d_phone));		

	}
	else if(retVal == RSP_OK)
	{
			retVal = theApp.udb.dbRecordUpdate("tEmploye", 2, strQuery, 							
					"C_Post", COL_VCHAR, d_post, l_post,
					"C_Phone", COL_VCHAR, d_phone, l_phone);
	}
}

void CExternalControlTab_SyncUser::UpdateDepartment_Unis(CString dept) 
{
	CString strDeptCode, strDeptName;
	int index=	dept.Find(" :");
	strDeptCode=dept.Left(index);
	strDeptName=dept.Right(dept.GetLength()-(index+3));

	BYTE retVal;
	char	d_code[SIZE_VAR_CODE30+1];			long l_code;
	char	d_name[SIZE_NAME+1];				long l_name=0;

	sprintf(d_code,"%s",strDeptCode);
	sprintf(d_name,"%s",strDeptName);

	CString strQuery;
	strQuery.Format("where C_Code='%s'",strDeptCode);
	retVal = theApp.udb.dbRecordRead("cPost", 1, strQuery,
			"C_Code", COL_VCHAR, d_code, sizeof d_code, &l_code);

	if(retVal == RSP_NODATA)
	{	
		retVal = theApp.udb.dbRecordWrite("cPost", 2,
			"C_Code", COL_VCHAR, d_code, strlen(d_code),
			"C_Name", COL_VCHAR, d_name, strlen(d_name));
	}
	else if(retVal == RSP_OK)
	{
		if(strcmp(d_code,strDeptCode)!=0 && strcmp(d_name,strDeptName)!=0)
		{
			retVal = theApp.udb.dbRecordUpdate("cPost", 2, strQuery, 
					"C_Code", COL_VCHAR, d_code, l_code,
					"C_Name", COL_VCHAR, d_name, l_name);
		}
		
	}
}

void CExternalControlTab_SyncUser::UpdateAccessGroup_Unis(CString access)
{
	CString strAccessCode, strAccessName;
	int index=	access.Find(" :");
	strAccessCode=access.Left(index);
	strAccessName=access.Right(access.GetLength()-(index+3));

	BYTE retVal;
	char	d_code[SIZE_CODE4+1];			long l_code;
	char	d_name[SIZE_NAME+1];			long l_name=0;

	sprintf(d_code, "%s", strAccessCode);
	sprintf(d_name, "%s", strAccessName);

	CString strQuery;
	strQuery.Format("where C_Code='%s'",strAccessCode);
	retVal = theApp.udb.dbRecordRead("cAccessGroup", 1, strQuery,
			"C_Code", COL_VCHAR, d_code, sizeof d_code, &l_code);

	if(retVal == RSP_NODATA)
	{
		retVal = theApp.udb.dbRecordWrite("cAccessGroup", 2,
			"C_Code", COL_VCHAR, d_code, strlen(d_code),
			"C_Name", COL_VCHAR, d_name, strlen(d_name));
	}
	else if(retVal == RSP_OK)
	{
		if(strcmp(d_code,strAccessCode)!=0 && strcmp(d_name,strAccessName)!=0)
		{
			retVal = theApp.udb.dbRecordUpdate("cAccessGroup", 2, strQuery, 
					"C_Code", COL_VCHAR, d_code, l_code,
					"C_Name", COL_VCHAR, d_name, l_name);
		}
		
	}
}

void CExternalControlTab_SyncUser::InsertUserCards_Unis(CString cards, long uid) 
{
	while(cards.GetLength()>0)
	{
		CString strCard,strTemp;
		int index=cards.Find(",");
		if(index>0)
		{
			strCard=cards.Left(index);
			strTemp=cards.Right(cards.GetLength()-(index+1));
			cards=strTemp; 
		}
		else
		{
			strCard=cards;
			cards="";
		}		

		BYTE retVal;
		char	d_cardNo[SIZE_CARDNUM+1];		//long l_cardNo;
		sprintf(d_cardNo,"%s",strCard);

		retVal = theApp.udb.dbRecordWrite("iUserCard", 2,
			"C_CardNum", COL_VCHAR, d_cardNo, strlen(d_cardNo),
			"L_UID",COL_LONG, &uid, sizeof(LONG));

	}
}

void CExternalControlTab_SyncUser::InsertUserCards_Ex(CString cards, long uid) 
{
	while(cards.GetLength()>0)
	{
		CString strCard,strTemp;
		int index=cards.Find(",");
		if(index>0)
		{
			strCard=cards.Left(index);
			strTemp=cards.Right(cards.GetLength()-(index+1));
			cards=strTemp; 
		}
		else
		{
			strCard=cards;
			cards="";
		}

		paxton.AddCard(atol(strCard),0,uid);
	}
}

void CExternalControlTab_SyncUser::UpdateUserCards_Unis(CString cards, long uid) 
{
	CString str;
	str.Format("where L_UID = %d", uid);
	theApp.udb.dbRecordDelete("iUserCard", str);
	while(cards.GetLength()>0)
	{
		CString strCard,strTemp;
		int index=cards.Find(",");
		if(index>0)
		{
			strCard=cards.Left(index);
			strTemp=cards.Right(cards.GetLength()-(index+1));
			cards=strTemp; 
		}
		else
		{
			strCard=cards;
			cards="";
		}		

		BYTE retVal;
		char	d_cardNo[SIZE_CARDNUM+1];		//long l_cardNo;
		sprintf(d_cardNo,"%s",strCard);

		retVal = theApp.udb.dbRecordWrite("iUserCard", 2,
			"C_CardNum", COL_VCHAR, d_cardNo, strlen(d_cardNo),
			"L_UID",COL_LONG, &uid, sizeof(LONG));

	}
}

SyncUserInfo CExternalControlTab_SyncUser::GetUserFromEx(long uid, CString name,  CString cards) 
{
	for (int i=0; i<m_count_ex; i++)
	{		
		CString strName, strDept, strTemp, strTemp1, strTemp2;
		strTemp=m_users_ex[i].FirstName;
		strTemp1=m_users_ex[i].MiddleName;
		strTemp2=m_users_ex[i].Surname;
		strName="";strName.Format("%s%s%s", strTemp, strTemp1, strTemp2);

// 		strTemp=m_users_ex[i].DepartmentName;
// 		strDept="";strDept.Format("%d : %s",m_users_ex[i].DepartmentId,strTemp);

		if(m_users_ex[i].UserId==uid && strcmp(strName,name)==0 && m_users_ex[i].CardNo==cards)
			return m_users_ex[i];
	}
	SyncUserInfo user;	memset(&user, 0, sizeof SyncUserInfo);
	user.UserId=uid;
	sprintf(user.FirstName,"%s",name);
	sprintf(user.DisplayName,"%s",name);
	sprintf(user.CardNo,"%s",cards);
	return user;

}

SyncUserInfo CExternalControlTab_SyncUser::GetUserFromUnis(long uid, CString name, CString cards) 
{
	for (int i=0; i<m_count_ex; i++)
	{		
		CString strName, strCmpName, strDept, strTemp, strTemp1, strTemp2;

		strTemp=m_users_unis[i].FirstName;
		strTemp1=m_users_unis[i].MiddleName;
		strTemp2=m_users_unis[i].Surname;
		strCmpName="";strCmpName.Format("%s%s%s", strTemp, strTemp1, strTemp2);

// 		strTemp=m_users_unis[i].Department;
// 		strDept="";strDept.Format("%d : %s",m_users_unis[i].DepartmentId,strTemp);

		if(m_users_unis[i].UserId==uid && strcmp(strCmpName,name)==0 && m_users_unis[i].CardNo==cards)
			return m_users_unis[i];
	}
	SyncUserInfo user; memset(&user, 0, sizeof(SyncUserInfo));
	return user;
}
  


BOOL CExternalControlTab_SyncUser::PreTranslateMessage(MSG* pMsg) 
{
	if(pMsg->wParam ==  VK_RETURN)
    {
        if(::GetDlgCtrlID(pMsg->hwnd) == IDC_ET_SELECTFROMUNIS)
        {
            //OnBtSelectFromUnis();
			FindListItem_Unis(0,true);

        }       
        else if(::GetDlgCtrlID(pMsg->hwnd) == IDC_ET_SELECTFROMEX)
        {
            //OnBtSelectFromEx();
			FindListItem_Ex(0,true);
        }
    }   

	if (pMsg->message == WM_KEYDOWN) 
    {
        if (pMsg->wParam == VK_RETURN) 
        {
            return TRUE;
        }
    }
    return CDialog::PreTranslateMessage(pMsg);
}

CString CExternalControlTab_SyncUser::GetPostName(LPCSTR code) 
{
	BYTE retVal;
	CString strReturnValue;
	char	d_code[SIZE_VAR_CODE30+1];			long l_code;
	char	d_name[SIZE_NAME+1];				long l_name;

	CString strQuery;
	strQuery.Format("where C_Code='%s'",code);
	retVal = m_udb2.dbRecordRead("cPost", 2, strQuery,
			"C_Code", COL_VCHAR, d_code, sizeof d_code, &l_code,
			"C_Name", COL_VCHAR, d_name, sizeof d_name, &l_name);

	if(retVal == RSP_OK)
	{
		strReturnValue.Format("%s : %s", code, d_name);
	}
	return strReturnValue;
}

CString CExternalControlTab_SyncUser::GetAccessName(LPCSTR code) 
{
	BYTE retVal;
	CString strReturnValue;
	char	d_code[SIZE_CODE4+1];			long l_code;
	char	d_name[SIZE_NAME+1];			long l_name;

	CString strQuery;
	strQuery.Format("where C_Code='%s'",code);
	retVal = m_udb2.dbRecordRead("cAccessGroup", 2, strQuery,
			"C_Code", COL_VCHAR, d_code, sizeof d_code, &l_code,
			"C_Name", COL_VCHAR, d_name, sizeof d_name, &l_name);

	if(retVal == RSP_OK)
	{
		strReturnValue.Format("%s : %s", code, d_name);
	}
	return strReturnValue;
}

HBRUSH CExternalControlTab_SyncUser::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;

}


void CExternalControlTab_SyncUser::OnSetfocusEditFind1() 
{
	// TODO: Add your control notification handler code here
	CString str;
	((CEdit*)GetDlgItem(IDC_ET_SELECTFROMEX))->GetWindowText(str);
	if(str == theApp.multiLang->GetTextItem(TDS_INPUT_ID_OR_NAME)) ((CEdit*)GetDlgItem(IDC_ET_SELECTFROMEX))->SetWindowText("");
}

void CExternalControlTab_SyncUser::OnChangeEditFind1() 
{
	//((CMainFrame*)AfxGetMainWnd())->m_wndStatusBar.SetWindowText(theApp.multiLang->GetTextItem(TDS_FIND_INPUT));
	return;
}

void CExternalControlTab_SyncUser::OnSetfocusEditFind2() 
{
	// TODO: Add your control notification handler code here
	CString str;
	((CEdit*)GetDlgItem(IDC_ET_SELECTFROMUNIS))->GetWindowText(str);
	if(str == theApp.multiLang->GetTextItem(TDS_INPUT_ID_OR_NAME)) ((CEdit*)GetDlgItem(IDC_ET_SELECTFROMUNIS))->SetWindowText("");
}

void CExternalControlTab_SyncUser::OnChangeEditFind2() 
{
	//((CMainFrame*)AfxGetMainWnd())->m_wndStatusBar.SetWindowText(theApp.multiLang->GetTextItem(TDS_FIND_INPUT));
	return;
}

// fDirection : 검색방향(T:순방향, F:역방향) * 기본 T
bool CExternalControlTab_SyncUser::FindListItem_Ex(long baseIndex, bool fDirection)
{
	CString strFindKey;
	GetDlgItem(IDC_ET_SELECTFROMEX)->GetWindowText(strFindKey);
	if(strFindKey.GetLength() == 0) return true;
	strFindKey.MakeLower();

	int nFindColumn = 2; // ID/이름 까지만 검색
	int nFindIdx = -1;
	int nCount = m_lcExternal.GetItemCount();
	CString strColumn;

	int i;
	if(fDirection) // 순방향
	{
		for(i = baseIndex; i < nCount; i ++)
		{
			for(int col = 1; col <= nFindColumn; col++)
			{
				strColumn = m_lcExternal.GetItemText(i, col);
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
				strColumn = m_lcExternal.GetItemText(i, col);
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
		m_lcExternal.SetItemState(i, 0, LVIS_FOCUSED);
		m_lcExternal.SetItemState(i, 0, LVIS_SELECTED);
	}

	if(nFindIdx >= 0) // 찾는 Item이 존재함
	{
		// 해당것만 선택
		m_lcExternal.EnsureVisible(nFindIdx, TRUE);
		m_lcExternal.SetItemState(nFindIdx, LVIS_SELECTED, LVIS_SELECTED);
		m_lcExternal.SetItemState(nFindIdx, LVIS_FOCUSED, LVIS_FOCUSED);
		m_lcExternal.SetSelectionMark(nFindIdx);

		m_lcExternal.SetFocus();
		//((CMainFrame*)AfxGetMainWnd())->m_wndStatusBar.SetWindowText(theApp.multiLang->GetTextItem(TDS_FIND_CONTINUE));
	}
	else // 찾는 Item없음
	{
		//((CMainFrame*)AfxGetMainWnd())->m_wndStatusBar.SetWindowText(theApp.multiLang->GetTextItem(TDS_FIND_NOMORE));
	}
	return true;
}

// fDirection : 검색방향(T:순방향, F:역방향) * 기본 T
bool CExternalControlTab_SyncUser::FindListItem_Unis(long baseIndex, bool fDirection)
{
	CString strFindKey;
	GetDlgItem(IDC_ET_SELECTFROMUNIS)->GetWindowText(strFindKey);
	if(strFindKey.GetLength() == 0) return true;
	strFindKey.MakeLower();

	int nFindColumn = 2; // ID/이름 까지만 검색
	int nFindIdx = -1;
	int nCount = m_lcUnis.GetItemCount();
	CString strColumn;

	int i;
	if(fDirection) // 순방향
	{
		for(i = baseIndex; i < nCount; i ++)
		{
			for(int col = 1; col <= nFindColumn; col++)
			{
				strColumn = m_lcUnis.GetItemText(i, col);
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
				strColumn = m_lcUnis.GetItemText(i, col);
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
		m_lcUnis.SetItemState(i, 0, LVIS_FOCUSED);
		m_lcUnis.SetItemState(i, 0, LVIS_SELECTED);
	}

	if(nFindIdx >= 0) // 찾는 Item이 존재함
	{
		// 해당것만 선택
		m_lcUnis.EnsureVisible(nFindIdx, TRUE);
		m_lcUnis.SetItemState(nFindIdx, LVIS_SELECTED, LVIS_SELECTED);
		m_lcUnis.SetItemState(nFindIdx, LVIS_FOCUSED, LVIS_FOCUSED);
		m_lcUnis.SetSelectionMark(nFindIdx);

		m_lcUnis.SetFocus();
		//((CMainFrame*)AfxGetMainWnd())->m_wndStatusBar.SetWindowText(theApp.multiLang->GetTextItem(TDS_FIND_CONTINUE));
	}
	else // 찾는 Item없음
	{
		//((CMainFrame*)AfxGetMainWnd())->m_wndStatusBar.SetWindowText(theApp.multiLang->GetTextItem(TDS_FIND_NOMORE));
	}
	return true;
}
