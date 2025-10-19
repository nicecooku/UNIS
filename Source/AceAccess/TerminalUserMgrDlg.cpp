// TerminalUserMgrDlg.cpp : implementation file
//

#include "stdafx.h"
#include APP_HEADER_FILE
#include "PreDef.h"
#include "TerminalUserMgrDlg.h"
#include "GlobalFunc.h"
#include "MainFrm.h"
#include "ViewTerminal.h"
#include "ViewEmploye.h"
#include "../Common/UCSocketClient/UCSocketClient.h"
#include "../Common/UCMultiLang/UCMultiLang.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

extern System_Config	sc;

extern BYTE FaceData[EXTRA_DATASIZE*2];
int	faceLen;
/////////////////////////////////////////////////////////////////////////////
// CTerminalUserMgrDlg dialog

CTerminalUserMgrDlg::CTerminalUserMgrDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CTerminalUserMgrDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CTerminalUserMgrDlg)
	m_strTerminal = _T("");
	m_strCount = _T("");
	//}}AFX_DATA_INIT
	m_autosend = FALSE;
	m_autocnt = 0;
	m_UserCount = 0;
}


void CTerminalUserMgrDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CTerminalUserMgrDlg)
	DDX_Control(pDX, IDC_LC_USER, m_lstUser);
	DDX_Control(pDX, IDC_ED_MESSAGE, m_ctlMsg);
	DDX_Control(pDX, IDC_CB_GATE, m_cbTerminal);
	DDX_CBString(pDX, IDC_CB_GATE, m_strTerminal);
//	DDX_Control(pDX, IDC_FR_USER, m_frmUser);
	DDX_Text(pDX, IDC_ED_COUNT, m_strCount);
	//}}AFX_DATA_MAP
}

BEGIN_MESSAGE_MAP(CTerminalUserMgrDlg, CDialog)
	//{{AFX_MSG_MAP(CTerminalUserMgrDlg)
	ON_MESSAGE(UM_SOCKET_RECEIVE, OnSocketReceive)
	ON_BN_CLICKED(IDC_BT_DELETE, OnBtDeleteUser)
	ON_BN_CLICKED(IDC_BT_UPLOAD, OnBtTerminalUserUpload)
	ON_WM_DESTROY()
	ON_BN_CLICKED(IDC_BT_CLOSE, OnBtClose)
	ON_WM_TIMER()
	ON_BN_CLICKED(IDC_BT_READFROMTERMINAL, OnBtReadFromTerminal)
	ON_WM_CTLCOLOR()
	ON_CBN_SELCHANGE(IDC_CB_GATE, OnSelchangeCbGate)
	ON_BN_CLICKED(IDC_BT_DELETEALL, OnBtDeleteAll)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CTerminalUserMgrDlg message handlers


void CTerminalUserMgrDlg::RefreshControls()
{
	SetWindowText(theApp.multiLang->GetTextItem(TDS_TERMINAL_USER_MGR)); // Title

	GetDlgItem(IDC_ST_TERMINAL)->SetWindowText(theApp.multiLang->GetTextItem(TDS_TERMINAL));

	GetDlgItem(IDC_FR_USER)->SetWindowText(theApp.multiLang->GetTextItem(TDS_USER_INFO));

	GetDlgItem(IDC_BT_READFROMTERMINAL)->SetWindowText(theApp.multiLang->GetTextItem(TDC_RECALL));
	GetDlgItem(IDC_BT_DELETE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_DELETE));
	GetDlgItem(IDC_BT_DELETEALL)->SetWindowText(theApp.multiLang->GetTextItem(TDC_DELETE_ALL));
	GetDlgItem(IDC_BT_UPLOAD)->SetWindowText(theApp.multiLang->GetTextItem(TDM_GET));
	GetDlgItem(IDC_BT_CLOSE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_CLOSE));
}

BOOL CTerminalUserMgrDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();

	RefreshControls();

	if(!sc.logon.auth.modEmploye) GetDlgItem(IDC_BT_DELETE)->EnableWindow(FALSE);
	if(!sc.logon.auth.regEmploye) GetDlgItem(IDC_BT_UPLOAD)->EnableWindow(FALSE);

	char	tFormat[30];
	sprintf(tFormat, "%%0%dd", sc.tidCipher);

	CString str;
	if(sc.logon.auth.mgrScope == 2) //전체
		str = ""; // 조건 없음
	else //사업장 ==> 소속 사업장 단말기만 가능
		str.Format("where C_Office = '%s' or C_Office = '%s'", NONE_DEFINED, sc.logon.cOffice);

	GetIdNameToCombo(GetDlgItem(IDC_CB_GATE), theApp.udb, "tTerminal", str, sc.tidCipher, TRUE);

	theApp.pSocket->RegisterWnd(m_hWnd);

	m_lstUser.SetExtendedStyle(LVS_EX_FULLROWSELECT | LVS_EX_CHECKBOXES);
	m_lstUser.InsertColumn(0, theApp.multiLang->GetTextItem(TDS_MARK_ALLCANCEL), LVCFMT_LEFT, 25); // Check Column
	m_lstUser.InsertColumn(1, theApp.multiLang->GetTextItem(TDS_ID), LVCFMT_LEFT, 80);
	m_lstUser.InsertColumn(2, theApp.multiLang->GetTextItem(TDS_NAME), LVCFMT_LEFT, 130);
	m_lstUser.InsertColumn(3, theApp.multiLang->GetTextItem(TDS_TYPE), LVCFMT_LEFT, 100);
	m_lstUser.InsertColumn(4, theApp.multiLang->GetTextItem(TDS_ACCESSGROUP), LVCFMT_LEFT, 100);
	m_lstUser.InsertColumn(5, theApp.multiLang->GetTextItem(TDS_CLASS), LVCFMT_LEFT, 80);
	m_lstUser.InsertColumn(6, theApp.multiLang->GetTextItem(TDS_STATUS), LVCFMT_LEFT, 80);

	/*
	m_frmUser.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE) 
	.SetBackgroundColor(BACKCOLOR)
	.SetBorderColor(FRAMEBORDER)
	.SetAlignment(BS_CENTER);
	*/

	SetColorButton();		// insert by kkk

	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE

}

void CTerminalUserMgrDlg::OnBtClose() 
{
	CDialog::OnCancel();
}	

void CTerminalUserMgrDlg::OnDestroy() 
{
	theApp.pSocket->UnRegisterWnd(m_hWnd);

	CDialog::OnDestroy();
}

void CTerminalUserMgrDlg::OnTimer(UINT nIDEvent) 
{
	if(nIDEvent == TIMER_EVENT)
	{
		KillTimer(nIDEvent);
		PACKET_HEADER	bh;
		memset(&bh, 0x00, BLOCKHEADSIZE);
		bh.Start = START_MARK;
		bh.Command = CMD_SEND_USER3;
		bh.Param3[0] = m_CmdFlag;
		bh.ClientID = sc.cid;
		bh.TerminalID = m_TerminalID;
		memcpy(bh.ErrorCode, "1010", 4); // Server Response TimeOut
		bh.ExtraDataLen = 0;
		OnSocketReceive((BYTE*)&bh, BLOCKHEADSIZE);
	}
	CDialog::OnTimer(nIDEvent);
}

void CTerminalUserMgrDlg::OnBtReadFromTerminal() 
{
	// TODO: Add your control notification handler code here
	PACKET_HEADER	bh;
	
	if(m_cbTerminal.GetCurSel() == -1)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_NOSELECT));
		return;
	}

	m_ctlMsg.SetWindowText(theApp.multiLang->GetTextItem(TDS_MSG_PLEASEWAIT));

	m_lstUser.DeleteAllItems();

	m_upbase = 0;
	m_upcount = 0;
	m_UserCount = 0;

	EnableButton(FALSE);

	m_CmdFlag = 0x03; // Get Count
	
	memset(&bh, 0x00, BLOCKHEADSIZE);
	bh.Start = START_MARK;
	bh.Command = CMD_SEND_USER3;
	bh.ClientID = sc.cid;
	bh.TerminalID = m_TerminalID;
	bh.Param3[0] = m_CmdFlag; // Get User Count
	bh.ExtraDataLen = 0;
	bh.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&bh);
	bh.ExtraCheckSum = 0;
	theApp.pSocket->SendPacket(bh);

	SetTimer(TIMER_EVENT, TRANS_TIMEOUT, NULL);	
}

void CTerminalUserMgrDlg::OnBtTerminalUserUpload() 
{
	if(m_cbTerminal.GetCurSel() == -1)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_NOSELECT));
		return;
	}

	m_UserCheckedIndex = -1;
	m_CmdFlag = 0x06; // Get User Data
	GetNextUserData();
}

void CTerminalUserMgrDlg::GetNextUserData()
{

	m_UserCheckedIndex = m_lstUser.GetNextCheckedItem(m_UserCheckedIndex+1); // From First
	if(m_UserCheckedIndex == -1)
	{
		m_ctlMsg.SetWindowText(theApp.multiLang->GetTextItem(TDS_DONE_PROCESS));
		EnableButton(TRUE);
		// 사용자 업로드 완료시 서버의 메모리 DB를 다시 로드 한다
		if(GetCheckItemCount() > 0)
		{
			CHANGED_USERDATA_PROPERTY_1 up1;
			memset(&up1, 0, sizeof(CHANGED_USERDATA_PROPERTY_1));
			up1.finger = TRUE;
			up1.rfid = TRUE;
			BroadcastClientModify(JOB_CLASS_EMPLOYE, JOB_PROC_MODIFY, -1, &up1, 0);
		}
		return;
	}

	m_UserID = atoi(m_lstUser.GetItemText(m_UserCheckedIndex, 1));

	PACKET_HEADER bh;
	memset(&bh, 0x00, BLOCKHEADSIZE);
	bh.Start = START_MARK;
	bh.Command = CMD_SEND_USER3;
	bh.ClientID = sc.cid;
	bh.TerminalID = m_TerminalID;
	bh.Param1 = m_UserID;
	bh.Param3[0] = m_CmdFlag;
	bh.Param3[1] = 0x01; // UserInfo + UserData
	bh.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&bh);
	bh.ExtraCheckSum = 0;

	theApp.pSocket->SendPacket(bh);

	SetTimer(TIMER_EVENT, TRANS_TIMEOUT, NULL);
	m_lstUser.SetItemText(m_UserCheckedIndex, 6, theApp.multiLang->GetTextItem(TDS_PROCESSING));
	m_lstUser.SetItemState(m_UserCheckedIndex, LVIS_SELECTED, LVIS_SELECTED);
	m_lstUser.EnsureVisible(m_UserCheckedIndex, FALSE);
	m_ctlMsg.SetWindowText(theApp.multiLang->GetTextItem(TDS_MSG_PLEASEWAIT));
	EnableButton(FALSE);
}

HBRUSH CTerminalUserMgrDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

void CTerminalUserMgrDlg::SetColorButton()
{
	VERIFY(m_btnClose.Attach(IDC_BT_CLOSE, this, BUTTONCOLOR, BLACK, DKGRAY));
	VERIFY(m_btnSelDel.Attach(IDC_BT_DELETE, this, BUTTONCOLOR, BLACK, DKGRAY));
	VERIFY(m_btnView.Attach(IDC_BT_READFROMTERMINAL, this, BUTTONCOLOR, BLACK, DKGRAY));
	VERIFY(m_btnUpload.Attach(IDC_BT_UPLOAD, this, BUTTONCOLOR, BLACK, DKGRAY));
}

void CTerminalUserMgrDlg::EnableButton(BOOL bVal)
{
	GetDlgItem(IDC_BT_CLOSE)->EnableWindow(bVal);
	
	if(!sc.logon.auth.modEmploye)
	{
		GetDlgItem(IDC_BT_DELETE)->EnableWindow(FALSE);
		GetDlgItem(IDC_BT_DELETEALL)->EnableWindow(FALSE);
	}
	else
	{
		GetDlgItem(IDC_BT_DELETE)->EnableWindow(bVal);
		GetDlgItem(IDC_BT_DELETEALL)->EnableWindow(bVal);
	}
	
	GetDlgItem(IDC_BT_READFROMTERMINAL)->EnableWindow(bVal);

	if(!sc.logon.auth.regEmploye) GetDlgItem(IDC_BT_UPLOAD)->EnableWindow(FALSE);
	else GetDlgItem(IDC_BT_UPLOAD)->EnableWindow(bVal);
}

void CTerminalUserMgrDlg::OnSelchangeCbGate() 
{
	// TODO: Add your control notification handler code here
	UpdateData(TRUE);
	
	m_UserCount = 0;
	
	if(m_strTerminal != "")
	{
		m_TerminalID = atoi(m_strTerminal.Left(sc.tidCipher));
	}
	else
	{
		char tFormat[30];
		sprintf(tFormat, "%%0%dd", sc.tidCipher);
		m_strTerminal.Format(tFormat, m_TerminalID);
		m_cbTerminal.SetCurSel(m_cbTerminal.FindString(0, m_strTerminal));
	}
	m_lstUser.DeleteAllItems();
	m_ctlMsg.SetWindowText(theApp.multiLang->GetTextItem(TDS_PRESS_RECALL));
	m_strCount.Format("%d", m_lstUser.GetItemCount());
	UpdateData(FALSE);
}

BYTE CTerminalUserMgrDlg::AddUserInfo() 
{
	BYTE retVal = 0;

	d_id = m_UserInfo.UserID;

	if(m_UserInfo.Property.identify == 1) d_identify = true;
	else d_identify = false;

	if(m_UserInfo.AccessFlag.Face1toN == 1) d_Face1toN = true;
	else d_Face1toN = false;

	BYTE vtype = 0x00;
	vtype |= m_UserInfo.Property.operation << 5;
	vtype |= m_UserInfo.Property.cardid << 4;
	vtype |= m_UserInfo.Property.card << 3;
	vtype |= m_UserInfo.Property.password << 2;
	vtype |= m_UserInfo.Property.fpcard << 1;
	vtype |= m_UserInfo.Property.finger << 0;

	if(m_UserInfo.AuthTypeEx > 13)
	{
		m_UserInfo.Property_Ex.face = 1;
	}

	BYTE data[2];				
	memcpy(&data[0], &m_UserInfo.Property, sizeof(USER_PROPERTY));
	memcpy(&data[1], &m_UserInfo.Property_Ex, sizeof(USER_PROPERTY_EX));
	d_authvalue = data[0];
	d_authvalue += data[1] << 8;
	l_authvalue = 4;



	memset(d_name, 0, sizeof(d_name));
	memcpy(d_name, m_UserInfo.UserName, SIZE_TUSERNAME); l_name = strlen(d_name);
	memset(d_unique, 0, sizeof(d_unique));
	memcpy(d_unique, m_UserInfo.Unique, SIZE_UNIQUEID); l_unique = strlen(d_unique);
	//l_name = sprintf(d_name, (char*)m_UserInfo.UserName);
	//l_unique = sprintf(d_unique, (char*)m_UserInfo.Unique);
	d_type = 0; l_type = sizeof(LONG);
	SYSTEMTIME	st;
	GetLocalTime(&st);
	l_regdate = sprintf(d_regdate,"%04d%02d%02d%02d%02d%02d", st.wYear, st.wMonth, st.wDay, st.wHour, st.wMinute, st.wSecond);
	
	
	d_optdatelimit = m_UserInfo.OptDateLimit; l_optdatelimit = sizeof(LONG);
	if(d_optdatelimit == 0)
	{
		l_datelimit = sprintf(d_datelimit, "%04d%02d%02d%04d%02d%02d", st.wYear, st.wMonth, st.wDay, st.wYear, st.wMonth, st.wDay);
	}
	else
	{
		short StartYear=0, EndYear=0;
		memcpy(&StartYear, m_UserInfo.StartDate, 2);
		memcpy(&EndYear, m_UserInfo.EndDate, 2);
		l_datelimit = sprintf(d_datelimit, "%04d%02d%02d%04d%02d%02d", StartYear, m_UserInfo.StartDate[2], m_UserInfo.StartDate[3], EndYear, m_UserInfo.EndDate[2], m_UserInfo.EndDate[3]);
	}
	l_passbackstatus = sprintf(d_passbackstatus, NONE_DEFINED);
	
	memset(d_password, 0, sizeof(d_password));

	//if(m_UserInfo.Property.password == 1) 
	//if(m_IsUpdate == TRUE) // 수정 by 이재우 2014.07.21
	{
		/*
		CString strQ;
		strQ.Format("where L_ID=%d", m_UserInfo.UserID);
		retVal = theApp.udb.dbRecordRead("tUser", 1, strQ,
			"C_Password", COL_LONG, &nCount, sizeof LONG, &dwLen);
		*/
		char szPassword[SIZE_PASSWORD+1]={0,};
		memcpy(szPassword, m_UserInfo.Password, SIZE_PASSWORD);
		if(strlen(szPassword) > 0) 
		{
			memcpy(d_password, m_UserInfo.Password, SIZE_PASSWORD);
			//l_password = strlen(d_password);
			l_password = SIZE_PASSWORD;
		}
		else
		{
			l_password = 0; // 서버 데이터 보존
		}
	}		
	//else
	//{
	//	l_password = 0;
	//}
	d_verifylevel = m_UserInfo.SecuLevel.verify; l_verifylevel = sizeof(LONG);
	l_accessgroup = sprintf(d_accessgroup, NONE_DEFINED);
	if(m_UserInfo.AccessGroup[0] != 0)
	{
		memcpy(d_accessgroup, m_UserInfo.AccessGroup, SIZE_CODE4);
	}
	
	d_isnotice = 0;
	l_isnotice = 4;
	l_notice = sprintf(d_notice, "");
	
	d_Partition = m_UserInfo.Partition; l_Partition = 4;
	if(m_IsUpdate == TRUE)
	{
		CString str;
		str.Format("where L_ID = %d", d_id);

		if(strlen(d_name) == 0) 
		{
			// 단말기의 사용자 이름이 NULL인경우 서버의 정보로 설정한다. 이재우-2014-09-30
			CString strName;
			((CViewEmploye*)(theApp.pChildView[VIEW_EMPLOYE]))->GetListItemWithID(d_id, EMP_NAME, strName);
			l_name = sprintf(d_name, "%s", strName);
		}

		if(strlen(d_password) == 0)
		{
			// 서버 비밀번호 유지
			retVal = theApp.udb.dbRecordUpdate("tUser", 10, str,	
						"C_Name", COL_VCHAR, d_name, strlen(d_name),
						"C_Regdate", COL_CHAR, d_regdate, strlen(d_regdate),
						"L_AuthValue", COL_LONG, &d_authvalue, sizeof(LONG),
						"L_Identify", COL_LONG, &d_identify, sizeof(LONG), 
						"L_VerifyLevel", COL_LONG, &d_verifylevel, sizeof(LONG),
						"C_AccessGroup", COL_CHAR, d_accessgroup, strlen(d_accessgroup),
						"C_PassbackStatus", COL_CHAR, d_passbackstatus, l_passbackstatus,
						"L_Partition", COL_LONG, &d_Partition, sizeof(LONG),
						"L_FaceIdentify", COL_LONG, &d_Face1toN, sizeof(LONG),
						"B_DuressFinger", COL_LVBINARY, d_DuressFinger, sizeof(d_DuressFinger)						
						);

		}
		else
		{
			retVal = theApp.udb.dbRecordUpdate("tUser", 11, str,
						"C_Name", COL_VCHAR, d_name, strlen(d_name),
						"C_Regdate", COL_CHAR, d_regdate, strlen(d_regdate),
						"L_AuthValue", COL_LONG, &d_authvalue, sizeof(LONG),
						"C_Password", COL_VCHAR, d_password, strlen(d_password),
						"L_Identify", COL_LONG, &d_identify, sizeof(LONG), 
						"L_VerifyLevel", COL_LONG, &d_verifylevel, sizeof(LONG),
						"C_AccessGroup", COL_CHAR, d_accessgroup, strlen(d_accessgroup),
						"C_PassbackStatus", COL_CHAR, d_passbackstatus, l_passbackstatus,
						"L_Partition", COL_LONG, &d_Partition, sizeof(LONG),
						"L_FaceIdentify", COL_LONG, &d_Face1toN, sizeof(LONG),
						"B_DuressFinger", COL_LVBINARY, d_DuressFinger, sizeof(d_DuressFinger)						
						);
		}

		//MobileKey
		str.Format("where L_UID = %d", d_id);
		retVal = theApp.udb.dbRecordDelete("iUserMobileKey", str);
		
		if(strlen(d_mobilephone) > 0)
		{
			retVal = theApp.udb.dbRecordWrite("iUserMobileKey", 6, 
				"L_UID", COL_LONG, &d_id, sizeof(LONG),
				"L_KeyType", COL_LONG, &d_keytype, sizeof(LONG),
				"C_CountryCode", COL_VCHAR, d_countrycode, strlen(d_countrycode), 						
				"L_IssueCount", COL_LONG, &d_issuecount, sizeof(LONG),
				"C_MobilePhone", COL_VCHAR, d_mobilephone, strlen(d_mobilephone),
				"B_UUID", COL_LVBINARY, d_uuid, sizeof(d_uuid)); 									
		}
	}
	else
	{
		// 사용자 정보 등록
		retVal = theApp.udb.dbRecordWrite("tUser", 18,	
					"L_ID", COL_LONG, &d_id, sizeof(LONG),
					"C_Name", COL_VCHAR, d_name, strlen(d_name),
					"C_Unique", COL_VCHAR, d_unique, strlen(d_unique),
					"L_Type", COL_LONG, &d_type, sizeof(LONG),
					"C_Regdate", COL_CHAR, d_regdate, strlen(d_regdate),
					"L_OptDateLimit", COL_LONG, &d_optdatelimit, sizeof(LONG),
					"C_DateLimit", COL_CHAR, d_datelimit, strlen(d_datelimit),
					"L_AuthValue", COL_LONG, &d_authvalue, sizeof(LONG),
					"C_Password", COL_VCHAR, d_password, strlen(d_password),
					"L_Identify", COL_LONG, &d_identify, sizeof(LONG), 
					"L_VerifyLevel", COL_LONG, &d_verifylevel, sizeof(LONG),
					"C_AccessGroup", COL_CHAR, d_accessgroup, strlen(d_accessgroup),
					"C_PassbackStatus", COL_CHAR, d_passbackstatus, l_passbackstatus,
					"L_IsNotice", COL_LONG, &d_isnotice, l_isnotice,
					"C_Notice", COL_VCHAR, d_notice, l_notice,
					"L_Partition", COL_LONG, &d_Partition, sizeof(LONG),
					"L_FaceIdentify", COL_LONG, &d_Face1toN, sizeof(LONG),
					"B_DuressFinger", COL_LVBINARY, d_DuressFinger, sizeof(d_DuressFinger)					
					);

		//MobileKey
	 	CString str;
		str.Format("where L_UID = %d", d_id);
		retVal = theApp.udb.dbRecordDelete("iUserMobileKey", str);
		
		if(strlen(d_mobilephone) > 0)
		{
			retVal = theApp.udb.dbRecordWrite("iUserMobileKey", 6, 
				"L_UID", COL_LONG, &d_id, sizeof(LONG),
				"L_KeyType", COL_LONG, &d_keytype, sizeof(LONG),
				"C_CountryCode", COL_VCHAR, d_countrycode, strlen(d_countrycode), 						
				"L_IssueCount", COL_LONG, &d_issuecount, sizeof(LONG),
				"C_MobilePhone", COL_VCHAR, d_mobilephone, strlen(d_mobilephone),
				"B_UUID", COL_LVBINARY, d_uuid, sizeof(d_uuid)); 									
		}
	}
	
	if(retVal != RSP_OK)
	{
		m_lstUser.SetItemText(m_UserCheckedIndex, 6, theApp.multiLang->GetTextItem(TDS_FAIL));
		//theApp.udb.ErrorMessage("[W:tUser] Fail to Regist Employe");
	}
	else
	{
		// 사진 저장
		if(l_picture > 0)
		{
			CString str;
			long temp, Len;
			str.Format("where L_UID = %d", d_id);
			retVal = theApp.udb.dbRecordRead("iUserPicture", 1, str, "L_UID", COL_LONG, &temp, sizeof(LONG), &Len);
			if(retVal == RSP_OK)
			{

				retVal = theApp.udb.dbRecordUpdate("iUserPicture", 1, str,
							"B_Picture", COL_LVBINARY, d_picture, l_picture);
			}
			else if(retVal == RSP_NODATA)
			{
				retVal = theApp.udb.dbRecordWrite("iUserPicture", 2,
							"L_UID", COL_LONG, &d_id, sizeof(LONG),
							"B_Picture", COL_LVBINARY, d_picture, l_picture);
			}
			else
			{
				m_lstUser.SetItemText(m_UserCheckedIndex, 6, theApp.multiLang->GetTextItem(TDS_FAIL));
			}		
		}
		
		// 관리자 등록
		if(m_UserInfo.Property.admin == TRUE)
		{
			CString str;
			long UserID, Len;
			str.Format("where L_TID=%d and L_UID = %d", m_TerminalID, d_id);
			
			DWORD ret = theApp.udb.dbRecordRead("iTerminalAdmin", 1, str, "L_TID", COL_LONG, &UserID, sizeof(LONG), &Len);
			if(ret == RSP_NODATA)
			{
				retVal = theApp.udb.dbRecordWrite("iTerminalAdmin", 2,
							"L_TID", COL_LONG, &m_TerminalID, sizeof(LONG),
							"L_UID", COL_LONG, &d_id, sizeof(LONG));
			}
		}
	}

	return retVal;
}

BYTE CTerminalUserMgrDlg::AddEmployeInfo() 
{
	if(m_IsUpdate == TRUE) return RSP_OK;

	BYTE retVal = 0;
	
	l_office = sprintf(d_office, NONE_DEFINED);
	l_post = sprintf(d_post, NONE_DEFINED);
	l_staff = sprintf(d_staff, NONE_DEFINED);
	if(m_UserInfo.Property.admin)
		l_authority = sprintf(d_authority, "2000");
	else
		l_authority = sprintf(d_authority, NONE_DEFINED);
	l_work = sprintf(d_work, NONE_DEFINED);
	l_meal = sprintf(d_meal, NONE_DEFINED);
	l_money = sprintf(d_money, NONE_DEFINED);
	l_phone = sprintf(d_phone, "");
	l_email = sprintf(d_email, "");
	l_address = sprintf(d_address, "");
	l_remark = sprintf(d_remark, "");

	// 사원정보 등록
	retVal = theApp.udb.dbRecordWrite("tEmploye", 12,
				"L_UID", COL_LONG, &d_id, sizeof(LONG),
				"C_Office", COL_VCHAR, d_office, l_office,
				"C_Post", COL_VCHAR, d_post, l_post,
				"C_Staff", COL_VCHAR, d_staff, l_staff,
				"C_Authority", COL_CHAR, d_authority, l_authority,
				"C_Work", COL_CHAR, d_work, l_work,
				"C_Meal", COL_CHAR, d_meal, l_meal,
				"C_Money", COL_CHAR, d_money, l_money,
				"C_Phone", COL_VCHAR, d_phone, l_phone,
				"C_Email", COL_VCHAR, d_email, l_email,
				"C_Address", COL_VCHAR, d_address, l_address,
				"C_Remark", COL_VCHAR, d_remark, l_remark);

	if(retVal != RSP_OK)
	{
		//theApp.udb.ErrorMessage("[W:tEmploye] Fail to Regist Employe");
	}

	return retVal;
}

BYTE CTerminalUserMgrDlg::AddCardInfo() 
{
	BYTE retVal = RSP_OK;

	if(m_IsUpdate == TRUE)
	{
//		if(!m_UserInfo.Property.card && !m_UserInfo.Property.cardid) return RSP_OK;
		CString str;
		str.Format("where L_UID=%d", d_id);
		if(m_nCardCount > 0) theApp.udb.dbRecordDelete("iUserCard", str);
	}

	for(int i = 0; i < m_nCardCount; i ++)
	{
		l_cardnum = sprintf(d_cardnum, "%s", m_szCardNumber[i]);
		
		if(l_cardnum > 0)
		{
			retVal = theApp.udb.dbRecordWrite("iUserCard", 2,
				"C_CardNum", COL_VCHAR, d_cardnum, l_cardnum,
				"L_UID", COL_LONG, &d_id, sizeof(LONG));
			
			if(retVal != RSP_OK) return retVal;
		}
	}

	return retVal;
}

BYTE CTerminalUserMgrDlg::AddFingerInfo() 
{
	BYTE retVal = 0;

	if(m_IsUpdate == TRUE)
	{
//		if(!m_UserInfo.Property.finger) return RSP_OK;
		CString str;
		str.Format("where L_UID=%d", d_id);
		if(strlen(d_textfir) > 0) theApp.udb.dbRecordDelete("iUserFinger", str);
	}
	// 지문 정보 등록
	l_textfir = strlen(d_textfir);
	if(l_textfir > 0)
	{
		retVal = theApp.udb.dbRecordWrite("iUserFinger", 3,
					"L_UID", COL_LONG, &d_id, sizeof(LONG),
					"L_IsWideChar", COL_LONG, &d_iswidechar, sizeof(LONG),
					"B_TextFIR", COL_LVBINARY, d_textfir, l_textfir);
	}

	return retVal;

	/*
	// 사진 정보 등록
	retVal = theApp.udb.dbRecordWrite("iUserPicture", 2,
				"L_UID", COL_LONG, &d_id, l_id,
				"B_Picture", COL_LVBINARY, d_picture, l_picture);
	if(retVal != RSP_OK)
	{
		theApp.udb.ErrorMessage("[W:iUserPicture] Fail to Regist Employe");
	}
	*/

	return retVal;
}
BYTE CTerminalUserMgrDlg::AddFaceInfo() 
{
	BYTE retVal = 0;

	if(m_IsUpdate == TRUE)
	{
//		if(!m_UserInfo.Property.finger) return RSP_OK;
		CString str;
		str.Format("where L_UID=%d", d_id);
		if(l_face > 0) theApp.udb.dbRecordDelete("iUserFace", str);
	}

	if(l_face > 0)
	{
		retVal = theApp.udb.dbRecordWrite("iUserFace", 2,
					"L_UID", COL_LONG, &d_id, sizeof(LONG),
					"B_Face", COL_LVBINARY, d_face, l_face);
	}

	return retVal;

	/*
	// 사진 정보 등록
	retVal = theApp.udb.dbRecordWrite("iUserPicture", 2,
				"L_UID", COL_LONG, &d_id, l_id,
				"B_Picture", COL_LVBINARY, d_picture, l_picture);
	if(retVal != RSP_OK)
	{
		theApp.udb.ErrorMessage("[W:iUserPicture] Fail to Regist Employe");
	}
	*/

	return retVal;
}


BOOL CTerminalUserMgrDlg::ProcessExtraData(BYTE* pExtraData, int ExtraDataLen)
{
	BYTE		bDataType = 0x00;
	DWORD		dwLen = 0;
	UINT		Index = 0;
	int		Pos = 0;
	DWORD		dwRet = 0;
	UCBioAPI_FIR_TEXTENCODE TextFIR;
	UCBioAPI_FIR_HANDLE hFIR = NULL;
	UCBioAPI_EXPORT_DATA ExportData;
	memset(&ExportData, 0, sizeof(UCBioAPI_EXPORT_DATA));

	FACE_DATA fd; memset(&fd, 0, sizeof(FACE_DATA));

	m_nCardCount = 0;
	m_nFPCount = 0;
	m_nFaceCount = 0;
	
	memset(d_textfir, 0, sizeof d_textfir);
	l_iswidechar = sizeof(LONG);
	l_textfir = 0;
	l_picture = 0;
	
	// VoIP 데이터 초기화. 2013.10.230이재우 
	d_voipused = 0;
	d_dooropen = 0;
	d_autoanswer = 0;
	memset(d_ringcount, 0, sizeof(d_ringcount));
	memset(d_loginid, 0, sizeof(d_loginid));
	memset(d_sipaddr, 0, sizeof(d_sipaddr));
	memset(d_enablemeta, 0, sizeof(d_enablemeta));
	memset(d_face, 0, sizeof(d_face));
	memset(d_DuressFinger, 0, sizeof(d_DuressFinger));

	//MobileKey 데이터 초기화	
	memset(&d_countrycode, 0, sizeof(d_countrycode));
	memset(&d_mobilephone, 0, sizeof(d_mobilephone));
	d_issuecount = 0;
 	memset(&d_uuid, 0, sizeof(d_uuid));

	l_face = 0;
	l_DuressFinger = 0;

//	if(m_UserInfo.Property.finger == 1 || m_UserInfo.Property.card == 1)
//	{
		Index += sizeof(PK_USER_INFO);

		if(sc.TemplateFormat == UCBioAPI_TEMPLATE_FORMAT_UNION400) ExportData.TemplateType = UCBioAPI_TEMPLATE_TYPE_SIZE400;
		else if(sc.TemplateFormat == UCBioAPI_TEMPLATE_FORMAT_ISO500) ExportData.TemplateType = UCBioAPI_TEMPLATE_TYPE_SIZE500;
		else if(sc.TemplateFormat == UCBioAPI_TEMPLATE_FORMAT_ISO600) ExportData.TemplateType = UCBioAPI_TEMPLATE_TYPE_SIZE600;
		else ExportData.TemplateType = UCBioAPI_TEMPLATE_TYPE_SIZE400; // 기본 UNION Type (400)

		ExportData.Length = sizeof(UCBioAPI_EXPORT_DATA);
		ExportData.FingerInfo = new UCBioAPI_FINGER_BLOCK[MAX_FINGER];//(UCBioAPI_FINGER_BLOCK*)malloc(ExportData.FingerInfo, MAX_FINGER*sizeof(UCBioAPI_FINGER_BLOCK));

		// 얼굴 데이터 구조체 생성
		fd.Length = sizeof(FACE_DATA);
		fd.FaceInfo = new FACE_BLOCK[MAX_FACE];

		while(ExtraDataLen > Index)
		{
			short DataLen = 0;
			if(ExtraDataLen < 3) break;
			bDataType = pExtraData[Pos]; Pos++;
			memcpy(&DataLen, &pExtraData[Pos], 2); Pos += 2;
			if(ExtraDataLen < DataLen+3) break;


			if(bDataType == 0x01)
			{
				// 지문
				ExportData.FingerNum ++;
				ExportData.SamplesPerFinger = 2;
				//ExportData.FingerInfo = (UCBioAPI_FINGER_BLOCK*)realloc(ExportData.FingerInfo, ExportData.FingerNum*sizeof(UCBioAPI_FINGER_BLOCK));
				ExportData.FingerInfo[m_nFPCount].Length = sizeof(UCBioAPI_FINGER_BLOCK);
				ExportData.FingerInfo[m_nFPCount].FingerID = ExportData.FingerNum;
				ExportData.FingerInfo[m_nFPCount].TemplateInfo = new UCBioAPI_TEMPLATE_BLOCK[ExportData.SamplesPerFinger];
				ExportData.FingerInfo[m_nFPCount].TemplateInfo[0].Length = 400;
				ExportData.FingerInfo[m_nFPCount].TemplateInfo[0].Data = new UCBioAPI_UINT8[400];
				ExportData.FingerInfo[m_nFPCount].TemplateInfo[1].Length = 400;
				ExportData.FingerInfo[m_nFPCount].TemplateInfo[1].Data = new UCBioAPI_UINT8[400];
				memcpy(ExportData.FingerInfo[m_nFPCount].TemplateInfo[0].Data, &pExtraData[Pos], 400); 
				memcpy(ExportData.FingerInfo[m_nFPCount].TemplateInfo[1].Data, &pExtraData[Pos+400], 400);
				m_nFPCount ++;
			}
			else if(bDataType == 0x06) // 지문 정보 자료
			{
				// 지문정보(type:1, finger:1, 지문종류:1, dummy:1, fpdata(n)
				ExportData.FingerNum++;
				ExportData.SamplesPerFinger = 2;
				ExportData.FingerInfo[m_nFPCount].Length = sizeof(UCBioAPI_FINGER_BLOCK);
				ExportData.FingerInfo[m_nFPCount].FingerID = pExtraData[Pos+1];
				d_DuressFinger[ExportData.FingerInfo[m_nFPCount].FingerID-1] = pExtraData[Pos+2];
				ExportData.FingerInfo[m_nFPCount].TemplateInfo = new UCBioAPI_TEMPLATE_BLOCK[ExportData.SamplesPerFinger];
				ExportData.FingerInfo[m_nFPCount].TemplateInfo[0].Length = 400;
				ExportData.FingerInfo[m_nFPCount].TemplateInfo[0].Data = new UCBioAPI_UINT8[400];
				ExportData.FingerInfo[m_nFPCount].TemplateInfo[1].Length = 400;
				ExportData.FingerInfo[m_nFPCount].TemplateInfo[1].Data = new UCBioAPI_UINT8[400];
				memcpy(ExportData.FingerInfo[m_nFPCount].TemplateInfo[0].Data, &pExtraData[Pos+4], 400); 
				memcpy(ExportData.FingerInfo[m_nFPCount].TemplateInfo[1].Data, &pExtraData[Pos+400+4], 400);
				m_nFPCount ++;
			}
			else if(bDataType == 0x02)
			{
				// 카드
				memset(m_szCardNumber[m_nCardCount], 0, sizeof(m_szCardNumber[m_nCardCount]));
				memcpy(m_szCardNumber[m_nCardCount], &pExtraData[Pos], DataLen); 
				m_nCardCount ++;
			}
			else if(bDataType == 0x03)
			{
				// 사진
				memset(d_picture, 0, sizeof(d_picture));
				memcpy(d_picture, &pExtraData[Pos], DataLen); 
				l_picture = DataLen;
			}

			else if(bDataType == 0x07)	//Voip 정보자료
			{
				VOIPDATA_USER_DATA voipdata_user_data;
				memcpy(&voipdata_user_data, &pExtraData[Pos], sizeof(VOIPDATA_USER_DATA));

				if( voipdata_user_data.user_info.Property.permission & VOIPDATA_PERMISSION_FLAG_ENABLE )
					d_voipused = 1;
				else
					d_voipused = 0;

				if( voipdata_user_data.user_info.Property.permission & VOIPDATA_PERMISSION_FLAG_AUTOANSWER )
					d_autoanswer = 1;
				else
					d_autoanswer = 0;

				if( voipdata_user_data.user_info.Property.permission & VOIPDATA_PERMISSION_FLAG_DOOROPEN )
					d_dooropen = 1;
				else
					d_dooropen = 0;

				for(int i = 0; i < 2; i++)
				{
					memset(d_loginid[i], 0, sizeof(d_loginid[i]));
					memset(d_sipaddr[i], 0, sizeof(d_sipaddr[i]));
					d_enablemeta[i] = voipdata_user_data.user_info.Addr[i].meta[0];
					d_ringcount[i] = voipdata_user_data.user_info.Addr[i].meta[1];
					memcpy(&d_loginid[i], &voipdata_user_data.user_info.Addr[i].logon_id, sizeof(voipdata_user_data.user_info.Addr[i].logon_id));		
					memcpy(&d_sipaddr[i], &voipdata_user_data.user_info.Addr[i].sip_addr, sizeof(voipdata_user_data.user_info.Addr[i].sip_addr));		
				}
			}
			else if(bDataType == 0x08)	//Face 정보자료
			{
				fd.FaceNumber ++;
				//fd.FaceInfo[m_nFaceCount].Length = sizeof(FACE_BLOCK);
				fd.FaceInfo[m_nFaceCount].Data = new BYTE[DataLen];
				fd.FaceInfo[m_nFaceCount].Length = DataLen;
				memcpy(fd.FaceInfo[m_nFaceCount].Data, &pExtraData[Pos], DataLen); 

				m_nFaceCount ++;
			}

			//MobileKey
			else if(bDataType == 0x0B)
			{
				PK_MKEY_INFO mkey_info;
				memcpy(&mkey_info, &pExtraData[Pos], sizeof(PK_MKEY_INFO));
				
				memcpy(&d_countrycode, &mkey_info.phone_info.country_code, sizeof(mkey_info.phone_info.country_code));
				memcpy(&d_mobilephone, &mkey_info.phone_info.phone_num, sizeof(mkey_info.phone_info.phone_num));
				d_issuecount = mkey_info.issue_count;// - 48;	//아스키를 변환
				memcpy(&d_uuid, &mkey_info.uuid, sizeof(mkey_info.uuid));
				d_keytype = 1;	//사용자로 간주: 고정값
			}
			//~MobileKey

			Pos += DataLen;
			Index += DataLen + 3;
		}

		if(m_nFPCount)
		{
			dwRet = UCBioAPI_ImportDataToFIR(sc.hUCBioAPI, &ExportData, UCBioAPI_FIR_PURPOSE_ENROLL, &hFIR);
			if(dwRet == UCBioAPIERROR_NONE)
			{
				dwRet = UCBioAPI_GetTextFIRFromHandle(hFIR, &TextFIR, FALSE);
				if(dwRet != UCBioAPIERROR_NONE)
					return FALSE;
			}
			else
			{
				return FALSE;
			}

			if (ExportData.FingerInfo) 
			{
				for (UCBioAPI_UINT8 i = 0; i < ExportData.FingerNum; i++) 
				{
					if (ExportData.FingerInfo[i].TemplateInfo) 
					{
						for (UCBioAPI_UINT8 j = 0; j < ExportData.SamplesPerFinger; j++) 
						{
							if (ExportData.FingerInfo[i].TemplateInfo[j].Data) 
							{
								delete[] ExportData.FingerInfo[i].TemplateInfo[j].Data;
							}
						}
						delete[] ExportData.FingerInfo[i].TemplateInfo;	
					}
				}
				delete[] ExportData.FingerInfo;
			}

			l_textfir = strlen(TextFIR.TextFIR);
			memcpy(d_textfir, TextFIR.TextFIR, l_textfir);
			d_iswidechar = TextFIR.IsWideChar;
			UCBioAPI_FreeTextFIR(&TextFIR);
			UCBioAPI_FreeFIRHandle(hFIR);
		}

		if(m_nFaceCount)
		{
			// Record Format = Total Length(4) + Face Type(4) + Face Count(4) + Data(n)
			// Data Format = Length(4) + Reserved(4) + fd(n)
			int idx = 4;
			memcpy(&d_face[idx], &fd.FaceType, 4); idx += 4;
			memcpy(&d_face[idx], &fd.FaceNumber, 4); idx += 4;
			for(int i = 0; i < fd.FaceNumber; i++)
			{
				memcpy(&d_face[idx], &fd.FaceInfo[i].Length, 4); idx += 4;
				idx += 4; // Reserved
				memcpy(&d_face[idx], fd.FaceInfo[i].Data, fd.FaceInfo[i].Length); idx += fd.FaceInfo[i].Length;
			}
			memcpy(d_face, &idx, sizeof(idx));
			l_face = idx;

			if(fd.FaceInfo)
			{
				for(int i = 0; i < fd.FaceNumber; i++)
				{
					if(fd.FaceInfo[i].Data)
					{
						delete[] fd.FaceInfo[i].Data;
					}
				}
				delete[] fd.FaceInfo;
			}
		}
//	}
	if(m_IsUpdate == TRUE)
	{

		if(m_UserInfo.Property.operation == 1)
		{
			// AND
			if(m_UserInfo.Property.finger)
			{
				if(l_textfir == 0) return FALSE;
			}

			if(m_UserInfo.Property.card || m_UserInfo.Property.cardid)
			{
				if(m_nCardCount == 0) return FALSE;
			}
		}
		else
		{
			// OR
			if(m_UserInfo.Property.finger)
			{
				if(l_textfir > 0) return TRUE;
			}

			if(m_UserInfo.Property.card || m_UserInfo.Property.cardid)
			{
				if(m_nCardCount > 0) return TRUE;
			}

			if(m_UserInfo.Property.password) return TRUE;
			if(m_UserInfo.AuthTypeEx > 13) return TRUE;

			if(m_UserInfo.Property_Ex.mobilekey)	return TRUE;

			return FALSE;
		}
	}
	return TRUE;
}

BOOL CTerminalUserMgrDlg::ProcessFaceData(BYTE* pExtraData, int ExtraDataLen)
{
	BYTE		bDataType = 0x00;
	DWORD		dwLen = 0;
	int			Index = 0;
	int			Pos = 0;
	DWORD		dwRet = 0;

	m_nFaceCount = 0;
		 
	FACE_DATA fd; memset(&fd, 0, sizeof(FACE_DATA));

//	if(m_UserInfo.Property.finger == 1 || m_UserInfo.Property.card == 1)
//	{
		// 얼굴 데이터 구조체 생성
		fd.Length = sizeof(FACE_DATA);
		fd.FaceInfo = new FACE_BLOCK[MAX_FACE];

		while(ExtraDataLen > Index)
		{
			short DataLen = 0;
			if(ExtraDataLen < 3) break;
			bDataType = pExtraData[Pos]; Pos++;
			memcpy(&DataLen, &pExtraData[Pos], 2); Pos += 2;
			if(ExtraDataLen < DataLen+3) break;
			
			if(bDataType == 0x08)	//Face 정보자료
			{
				fd.FaceNumber ++;
				fd.FaceInfo[m_nFaceCount].Length = sizeof(FACE_BLOCK);
				fd.FaceInfo[m_nFaceCount].Data = new BYTE[DataLen];
				fd.FaceInfo[m_nFaceCount].Length = DataLen;
				memcpy(fd.FaceInfo[m_nFaceCount].Data, &pExtraData[Pos], DataLen); 

				m_nFaceCount ++;
			}

			Pos += DataLen;
			Index += DataLen + 3;
		}

		if(m_nFaceCount)
		{
			// Record Format = Total Length(4) + Face Type(4) + Face Count(4) + Data(n)
			// Data Format = Length(4) + Reserved(4) + fd(n)
			int idx = 4;
			memcpy(&d_face[idx], &fd.FaceType, 4); idx += 4;
			memcpy(&d_face[idx], &fd.FaceNumber, 4); idx += 4;
			for(int i = 0; i < fd.FaceNumber; i++)
			{
				memcpy(&d_face[idx], &fd.FaceInfo[i].Length, 4); idx += 4;
				idx += 4; // Reserved
				memcpy(&d_face[idx], fd.FaceInfo[i].Data, fd.FaceInfo[i].Length); idx += fd.FaceInfo[i].Length;
			}
			memcpy(d_face, &idx, sizeof(idx));
			l_face = idx;

			if(fd.FaceInfo)
			{
				for(int i = 0; i < fd.FaceNumber; i++)
				{
					if(fd.FaceInfo[i].Data)
					{
						delete[] fd.FaceInfo[i].Data;
					}
				}
			}
		}

		if(fd.FaceInfo) delete[] fd.FaceInfo;
//	}
	memset(FaceData, 0, sizeof(FaceData));
	faceLen = 0;

	if(m_IsUpdate == TRUE)
	{
		
	}


	return TRUE;
}
int CTerminalUserMgrDlg::GetAuthType(USER_PROPERTY UserProperty)
{
	int AuthType = 0;

	BYTE vtype = 0x00;
	vtype |= UserProperty.operation << 5;
	vtype |= UserProperty.cardid << 4;
	vtype |= UserProperty.card << 3;
	vtype |= UserProperty.password << 2;
	vtype |= UserProperty.fpcard << 1;
	vtype |= UserProperty.finger << 0;

	switch(vtype)
	{
		case 1: // FP
			AuthType = 0;
			break;
		case 2: // FPCard
			AuthType = 1;
			break;
		case 4: // PW
			AuthType = 2;
			break;
		case 8: // Card
			AuthType = 3;
			break;
		case 9: // Card or FP
			AuthType = 4;
			break;
		case 41: // Card and FP
			AuthType = 5;
			break;
		case 12: // Card or PW
			AuthType = 6;
			break;
		case 44: // Card and PW
			AuthType = 7;
			break;
		case 17: // (ID and FP) or (Card and FP)
			AuthType = 8;
			break;
		case 20: // (ID and PW) or (Card and PW)
			AuthType = 9;
			break;
		case 37:
			AuthType = 10;
			break;
		case 5: // FP and PW
			AuthType = 11;
			break;
		case 45: // Car and PW and FP
			AuthType = 12;
		default: 
			AuthType = 12; 
			break;

	}
	return AuthType;
}

void CTerminalUserMgrDlg::GetAuthTypeString(int AuthType, char * pszAuthType)
{
	switch(AuthType)
	{
	case 0:
		sprintf(pszAuthType, "%s", AUTHTYPE_01_FP);
		break;
	case 1:
		sprintf(pszAuthType, "%s", AUTHTYPE_02_FP_CARD);
		break;
	case 2:
		sprintf(pszAuthType, "%s", AUTHTYPE_03_PW);
		break;
	case 3:
		sprintf(pszAuthType, "%s", AUTHTYPE_04_CD);
		break;
	case 4:
		sprintf(pszAuthType, "%s", AUTHTYPE_05_CD_OR_FP);
		break;
	case 5:
		sprintf(pszAuthType, "%s", AUTHTYPE_06_CD_AND_FP);
		break;
	case 6:
		sprintf(pszAuthType, "%s", AUTHTYPE_07_CD_OR_PW);
		break;
	case 7:
		sprintf(pszAuthType, "%s", AUTHTYPE_08_CD_AND_PW);
		break;
	case 8:
		sprintf(pszAuthType, "%s", AUTHTYPE_09_ID_OR_CD_AND_FP);
		break;
	case 9:
		sprintf(pszAuthType, "%s", AUTHTYPE_10_ID_OR_CD_AND_PW);
		break;
	case 10:
		sprintf(pszAuthType, "%s", AUTHTYPE_11_FP_AND_PW);
		break;
	case 11:
		sprintf(pszAuthType, "%s", AUTHTYPE_12_FP_OR_PW);
		break;
	case 12:
		sprintf(pszAuthType, "%s", AUTHTYPE_13_CD_AND_PW_AND_FP);
		break;
	case 13:
		sprintf(pszAuthType, "%s", AUTHTYPE_14_FA);
		break;
	case 14:
		sprintf(pszAuthType, "%s", AUTHTYPE_15_FA_OR_PW);
		break;
	case 15:
		sprintf(pszAuthType, "%s", AUTHTYPE_16_CD_OR_FA);
		break;
	case 16:
		sprintf(pszAuthType, "%s", AUTHTYPE_17_FP_OR_FA);
		break;
	case 17:
		sprintf(pszAuthType, "%s", AUTHTYPE_18_CD_OR_FP_OR_FA);
		break;
	case 18:
		sprintf(pszAuthType, "%s", AUTHTYPE_19_CD_AND_FA);
		break;
	case 19:
		sprintf(pszAuthType, "%s", AUTHTYPE_20_ID_FA_OR_CD_FA);
		break;
	case 20:
		sprintf(pszAuthType, "%s", AUTHTYPE_21_FP_AND_FA);
		break;
	case 21:
		sprintf(pszAuthType, "%s", AUTHTYPE_22_FA_AND_PW);
		break;
	case 22:
		sprintf(pszAuthType, "%s", AUTHTYPE_23_CD_AND_FP_AND_FA);
		break;
	case 23:
		sprintf(pszAuthType, "%s", AUTHTYPE_24_CD_AND_FA_AND_PW);
		break;
	case 24:
		sprintf(pszAuthType, "%s", AUTHTYPE_25_FP_AND_FA_AND_PW);
		break;
	case 25:
		sprintf(pszAuthType, "%s", AUTHTYPE_26_CD_AND_FP_AND_FA_AND_PW);
		break;
	}
}


LRESULT CTerminalUserMgrDlg::OnSocketReceive(BYTE* rcvBuf, long rcvLen)
{
	PACKET_HEADER	bh;
	BOOL			bResult = FALSE;
	char tFormat[30];
	sprintf(tFormat, "%%0%dd", sc.uidCipher);	
	memcpy(&bh, (BYTE*)rcvBuf, BLOCKHEADSIZE);
	char szStatus[128];
	char szQuery[1024];

	if(bh.Command == CMD_SEND_USER3_FACE)
	{
#ifdef _AC7000_MULTI
		if(bh.Param2 > 0)
		{
			// 아직 오는중
			memcpy(&FaceData[faceLen], &rcvBuf[BLOCKHEADSIZE], bh.ExtraDataLen);
			faceLen += bh.ExtraDataLen;
		}
		else
		{
			// 수신 완료
			DWORD dwLen;
			sprintf(szQuery, "where L_ID = %d", m_UserInfo.UserID);
			DWORD dwError = theApp.udb.dbRecordRead("tUser", 1, szQuery, "C_Name", COL_VCHAR, d_name, sizeof(d_name), &dwLen);
			m_IsUpdate = FALSE;
			if(dwError == RSP_OK)
			{
				if(sc.IsUserOverwrite == FALSE)
				{
					m_lstUser.SetItemText(m_UserCheckedIndex, 6, theApp.multiLang->GetTextItem(TDS_DUPLICATE));
					GetNextUserData();
					memset(FaceData, 0, sizeof(FaceData));
					faceLen = 0;
					return 0;
				}
				else
				{
					m_IsUpdate = TRUE;

				}
			}
			memcpy(&FaceData[faceLen], &rcvBuf[BLOCKHEADSIZE], bh.ExtraDataLen);
			faceLen += bh.ExtraDataLen;

			if(ProcessFaceData(FaceData, faceLen) == FALSE)
			{
				sprintf(szStatus, "%s(ExtraData Error)", theApp.multiLang->GetTextItem(TDS_FAIL));
				m_lstUser.SetItemText(m_UserCheckedIndex, 6, szStatus);
				GetNextUserData();
				return 0;
			}
			
			
			BOOL bResult = FALSE;
			theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_OFF);
			if(AddUserInfo() == RSP_OK)
			{
				if(AddEmployeInfo() == RSP_OK)
				{
					if(AddCardInfo() == RSP_OK)
					{
						if(AddFingerInfo() == RSP_OK)
						{
							if(AddFaceInfo() == RSP_OK)
							{
								bResult = TRUE;
								theApp.udb.dbExecuteTransact(SQL_COMMIT);
								theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_ON);
								// View List Update
								((CViewEmploye*)theApp.pChildView[VIEW_EMPLOYE])->ModifyViewItemWithID(d_id, false);
								CHANGED_USERDATA_PROPERTY_1 up1;
								memset(&up1, 0, sizeof(CHANGED_USERDATA_PROPERTY_1));
								if(m_nFPCount) up1.finger = 1;
								if(m_nCardCount) up1.rfid = 1;
								if(m_IsUpdate == TRUE)
								{
									DBSaveAuditServerLog(sc.logon.uid, JOB_CLASS_EMPLOYE, JOB_PROC_MODIFY, Val2Str(d_id, sc.uidCipher));
									BroadcastClientModify(JOB_CLASS_EMPLOYE, JOB_PROC_MODIFY, d_id, &up1, 0);
								}
								else
								{
									DBSaveAuditServerLog(sc.logon.uid, JOB_CLASS_EMPLOYE, JOB_PROC_INSERT, Val2Str(d_id, sc.uidCipher));
									BroadcastClientModify(JOB_CLASS_EMPLOYE, JOB_PROC_INSERT, d_id, &up1, 0);
								}
								m_lstUser.SetItemText(m_UserCheckedIndex, 6, theApp.multiLang->GetTextItem(TDS_SUCCESS));
								m_lstUser.SetCheck(m_UserCheckedIndex, FALSE);
							}
						}
						else sprintf(szStatus, "%s(Add Finger Info)", theApp.multiLang->GetTextItem(TDS_FAIL));
					}
					else sprintf(szStatus, "%s(Add Card Info)", theApp.multiLang->GetTextItem(TDS_FAIL));
				}
				else sprintf(szStatus, "%s(Add Employe Info)", theApp.multiLang->GetTextItem(TDS_FAIL));
#if 1 //hwang: voip
				SetVoipInfo(m_UserInfo.UserID);						
#endif //
			}
			else sprintf(szStatus, "%s(Add User Info)", theApp.multiLang->GetTextItem(TDS_FAIL));

			if(bResult == FALSE)
			{
				theApp.udb.dbExecuteTransact(SQL_ROLLBACK);
				theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_ON);
				m_lstUser.SetItemText(m_UserCheckedIndex, 6, szStatus);
			}
			GetNextUserData();
		}
#endif
	}
	else if(bh.Command == CMD_SEND_USER3)
	{
		KillTimer(TIMER_EVENT);
		switch(bh.Param3[0]) // Sub Parameter
		{
		case 0x01: // Add User
			break;
		case 0x02: // Delete All User
			if(bh.Param1 == 0xffffffff) // Del All
			{
				if(bh.ErrorCode[0] == '0') // Process OK
				{
					m_lstUser.DeleteAllItems();
					m_ctlMsg.SetWindowText(theApp.multiLang->GetTextItem(TDS_DONE_PROCESS));
					m_strCount.Format("%d", m_lstUser.GetItemCount());
					UpdateData(FALSE);
				}
				else
				{
					char temp[10]={0,};
					memcpy(temp, bh.ErrorCode, 4);
					m_msg.Format(theApp.multiLang->GetTextItem(TDF_ERR_PROCESS), temp);
					m_ctlMsg.SetWindowText(m_msg);
				}
				EnableButton(TRUE);
			}
			else // Delete User
			{
				if(bh.ErrorCode[0] == '0') // Process OK
				{
					m_lstUser.SetItemText(m_UserCheckedIndex, 6, theApp.multiLang->GetTextItem(TDS_SUCCESS));
					GetNextDeleteUserData();
				}
				else
				{
					m_lstUser.SetItemText(m_UserCheckedIndex, 6, theApp.multiLang->GetTextItem(TDS_FAIL));
					char temp[10]={0,};
					memcpy(temp, bh.ErrorCode, 4);
					m_msg.Format(theApp.multiLang->GetTextItem(TDF_ERR_PROCESS), temp);
					m_ctlMsg.SetWindowText(m_msg);
					EnableButton(TRUE);
					return 0;
				}

			}
			break;
		case 0x03: // Get User Count
			m_upcount = bh.Param2;
			if(bh.ErrorCode[0] == '0')
			{
				if(m_upcount > m_upbase)
				{
					memset(&bh, 0x00, BLOCKHEADSIZE);
					bh.Start = START_MARK;
					bh.Command = CMD_SEND_USER3;
					bh.ClientID = m_ClientID;
					bh.TerminalID = m_TerminalID;
					bh.Param1 = m_upbase;
					if((m_upcount-m_upbase) > MAX_USERUPCOUNT) bh.Param2 = MAX_USERUPCOUNT;
					else bh.Param2 = m_upcount - m_upbase;
					bh.Param3[0] = 0x04; // Get User Info
					bh.ExtraDataLen = 0;
					bh.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&bh);
					bh.ExtraCheckSum = 0;
					theApp.pSocket->SendPacket(bh);

					SetTimer(TIMER_EVENT, TRANS_TIMEOUT, NULL);
				}
				else
				{
					m_ctlMsg.SetWindowText(theApp.multiLang->GetTextItem(TDS_NONE_TERMINAL_USER));
					EnableButton(TRUE);
				}
			}
			else
			{
				char temp[10]={0,};
				memcpy(temp, bh.ErrorCode, 4);
				m_msg.Format(theApp.multiLang->GetTextItem(TDF_ERR_PROCESS), temp);
				m_ctlMsg.SetWindowText(m_msg);
				EnableButton(TRUE);
			}
			break;
		case 0x04: // Get User Info
			if(bh.ErrorCode[0] == '0')
			{
				m_upbase = bh.Param1 + bh.Param2;
				int	index = BLOCKHEADSIZE;
				for(int i=0; i<bh.Param2;i++)
				{
					memcpy(&m_UserInfo, &rcvBuf[index], sizeof(PK_USER_INFO));
					index += sizeof(PK_USER_INFO);

					char szUserID[SIZE_USERIDSTR+1]={0,};
					char szUserName[SIZE_NAME+1]={0,};
					char szAccessGroup[SIZE_CODE4+1]={0,};
					sprintf(szUserID, tFormat, m_UserInfo.UserID);
					memcpy(szUserName, m_UserInfo.UserName, SIZE_TUSERNAME);
					memcpy(szAccessGroup, m_UserInfo.AccessGroup, SIZE_CODE4);
					m_lstUser.InsertItem(m_lstUser.GetItemCount(), "");
					m_lstUser.SetItemText(m_lstUser.GetItemCount()-1, 1, szUserID);
					m_lstUser.SetItemText(m_lstUser.GetItemCount()-1, 2, szUserName);
					int AuthType = GetAuthType(m_UserInfo.Property);
					

					char szAuthType[200] = {0,};

					// 이 값이 1 ~ 26의 값을 갖는 경우 UserProperty의 AuthType 보다 우선된다.
					// 
					if(m_UserInfo.AuthTypeEx > 0) 
					{
						AuthType = m_UserInfo.AuthTypeEx-1; 
						GetAuthTypeString(AuthType, szAuthType);
						m_lstUser.SetItemText(m_lstUser.GetItemCount()-1, 3, szAuthType);	
					}
					else
					{
						long nAuthValue;
						byte data[2];
						memcpy(&data[0], &m_UserInfo.Property, sizeof(USER_PROPERTY));
						memcpy(&data[1], &m_UserInfo.Property_Ex, sizeof(USER_PROPERTY_EX));
						nAuthValue = data[0] << 0;
						nAuthValue += data[1] << 8;
						CString strAuthValue = GetAuthTypeFromAuthValue(nAuthValue);
						m_lstUser.SetItemText(m_lstUser.GetItemCount()-1, 3, strAuthValue);
					}					
					
					m_lstUser.SetItemText(m_lstUser.GetItemCount()-1, 4, szAccessGroup);
					if(m_UserInfo.Property.admin)
						m_lstUser.SetItemText(m_lstUser.GetItemCount()-1, 5, "Admin");
					else
						m_lstUser.SetItemText(m_lstUser.GetItemCount()-1, 5, "User");
					m_UserCount++;
					m_strCount.Format("%d", m_UserCount);
					UpdateData(FALSE);
				}

				if(m_upcount > m_upbase)
				{
					memset(&bh, 0x00, BLOCKHEADSIZE);
					bh.Start = START_MARK;
					bh.Command = CMD_SEND_USER3;
					bh.ClientID = m_ClientID;
					bh.TerminalID = m_TerminalID;
					bh.Param1 = m_upbase;
					if((m_upcount-m_upbase) > MAX_USERUPCOUNT) bh.Param2 = MAX_USERUPCOUNT;
					else bh.Param2 = m_upcount - m_upbase;
					bh.Param3[0] = 0x04; // Get User Info
					bh.ExtraDataLen = 0;
					bh.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&bh);
					bh.ExtraCheckSum = 0;
					theApp.pSocket->SendPacket(bh);

					SetTimer(TIMER_EVENT, TRANS_TIMEOUT, NULL);
				}
				else
				{
					//CheckDifferentUser();
					m_lstUser.SortTextItems(1, TRUE);
					m_ctlMsg.SetWindowText(theApp.multiLang->GetTextItem(TDS_DONE_PROCESS));
					EnableButton(TRUE);
				}
			}
			else
			{
				char temp[5];
				memcpy(temp, bh.ErrorCode, 4); temp[4] = 0x00;
				m_msg.Format(theApp.multiLang->GetTextItem(TDF_ERR_PROCESS), temp);
				m_ctlMsg.SetWindowText(m_msg);
				EnableButton(TRUE);
			}
			break;

		case 0x06: // Get User Data
			if(bh.ErrorCode[0] == '0') // Process OK
			{
				char		szQuery[1024];
				DWORD		dwLen;

				if(bh.Param3[1] == 0x00)
				{
					// UserInfo

				}
				else
				{
					//if(ph.Command == CMD_SEND_USER3 & ph.Param3[5] != 0) break; // CMD_SEND_USER3_FACE 데이터 계속 있음
					// UserInfo + UserData
					memset(FaceData, 0, sizeof(FaceData));
					faceLen = 0;
					if(rcvLen >= BLOCKHEADSIZE + sizeof(PK_USER_INFO))
					{
						ZeroMemory(&m_UserInfo, sizeof(PK_USER_INFO));
						memcpy(&m_UserInfo, &rcvBuf[BLOCKHEADSIZE], sizeof(PK_USER_INFO));

						sprintf(szQuery, "where L_ID = %d", m_UserInfo.UserID);

						// 이미 등록된 사용자 인지 검사
						if(bh.Param3[5] == 0)
						{
							// 추가 데이터가 없는 경우에만 중복 검사한다.
							// 추가 데이터가 있는 경우에는 CMD_SEND_USER3_FACE에서 중복검사 실행
							DWORD dwError = theApp.udb.dbRecordRead("tUser", 1, szQuery, "C_Name", COL_VCHAR, d_name, sizeof(d_name), &dwLen);
							
							m_IsUpdate = FALSE;
							
							if(dwError == RSP_OK)
							{
								if(sc.IsUserOverwrite == FALSE)
								{
									m_lstUser.SetItemText(m_UserCheckedIndex, 6, theApp.multiLang->GetTextItem(TDS_DUPLICATE));
									GetNextUserData();
									return 0;
								}
								else
								{
									m_IsUpdate = TRUE;
									// 서버 사용자를 단말기 사용자로 덮어쓴다.
									/*
									if(DBDeleteEmploye(m_UserInfo.UserID))
									{
										((CViewEmploye*)theApp.pChildView[VIEW_EMPLOYE])->DeleteViewItemWithID(m_UserInfo.UserID);
									}
									*/
									
								}
							}
						}
						if(ProcessExtraData(&rcvBuf[BLOCKHEADSIZE+sizeof(PK_USER_INFO)], bh.ExtraDataLen) == FALSE)
						{
							sprintf(szStatus, "%s(ExtraData Error)", theApp.multiLang->GetTextItem(TDS_FAIL));
							m_lstUser.SetItemText(m_UserCheckedIndex, 6, szStatus);
							GetNextUserData();
							break;
						}

#ifdef _AC7000
						if(bh.Param3[5] > 0) break; // 추가 데이터 있음. CMD_SEND_MULTI_USERDATA(0x26)에서 처리
#endif
						
						bResult = FALSE;
						theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_OFF);
						if(AddUserInfo() == RSP_OK)
						{
							if(AddEmployeInfo() == RSP_OK)
							{
								if(AddCardInfo() == RSP_OK)
								{
									if(AddFingerInfo() == RSP_OK)
									{
										if(AddFaceInfo() == RSP_OK)
										{
											bResult = TRUE;
											theApp.udb.dbExecuteTransact(SQL_COMMIT);
											theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_ON);
											// View List Update
											((CViewEmploye*)theApp.pChildView[VIEW_EMPLOYE])->ModifyViewItemWithID(d_id, false);
											CHANGED_USERDATA_PROPERTY_1 up1;
											memset(&up1, 0, sizeof(CHANGED_USERDATA_PROPERTY_1));
											if(m_nFPCount) up1.finger = 1;
											if(m_nCardCount) up1.rfid = 1;
											if(m_IsUpdate == TRUE)
											{
												DBSaveAuditServerLog(sc.logon.uid, JOB_CLASS_EMPLOYE, JOB_PROC_MODIFY, Val2Str(d_id, sc.uidCipher));
												BroadcastClientModify(JOB_CLASS_EMPLOYE, JOB_PROC_MODIFY, d_id, &up1, 0);
											}
											else
											{
												DBSaveAuditServerLog(sc.logon.uid, JOB_CLASS_EMPLOYE, JOB_PROC_INSERT, Val2Str(d_id, sc.uidCipher));
												BroadcastClientModify(JOB_CLASS_EMPLOYE, JOB_PROC_INSERT, d_id, &up1, 0);
											}
											m_lstUser.SetItemText(m_UserCheckedIndex, 6, theApp.multiLang->GetTextItem(TDS_SUCCESS));
											m_lstUser.SetCheck(m_UserCheckedIndex, FALSE);
										}
									}
									else sprintf(szStatus, "%s(Add Finger Info)", theApp.multiLang->GetTextItem(TDS_FAIL));
								}
								else sprintf(szStatus, "%s(Add Card Info)", theApp.multiLang->GetTextItem(TDS_FAIL));
							}
							else sprintf(szStatus, "%s(Add Employe Info)", theApp.multiLang->GetTextItem(TDS_FAIL));
#if 1 //hwang: voip
							SetVoipInfo(m_UserInfo.UserID);						
#endif //
						}
						else sprintf(szStatus, "%s(Add User Info)", theApp.multiLang->GetTextItem(TDS_FAIL));

						if(bResult == FALSE)
						{
							theApp.udb.dbExecuteTransact(SQL_ROLLBACK);
							theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_ON);
							m_lstUser.SetItemText(m_UserCheckedIndex, 6, szStatus);
						}
						GetNextUserData();
					}
				}
			}
			else // Error
			{
				sprintf(szStatus, "%s(Error:%.4s)", theApp.multiLang->GetTextItem(TDS_FAIL), bh.ErrorCode);
				m_lstUser.SetItemText(m_UserCheckedIndex, 6, szStatus);
				GetNextUserData();
			}
			break;
		}
	}
	return 0;
}

int CTerminalUserMgrDlg::GetCheckItemCount()
{
	CListCtrlView* pListView = &((CViewTerminal*)theApp.pChildView[VIEW_TERMINAL])->m_lclist;
	int nTotalCount = pListView->GetItemCount();
	int nCheckCount = 0;

	for(int i = 0; i < nTotalCount; i++)
	{
		if(pListView->GetCheck(i)) nCheckCount ++;
	}

	return nCheckCount;
}

void CTerminalUserMgrDlg::OnBtDeleteUser() 
{
	m_UserCheckedIndex = -1;

	int nUserCount = 0;
	for(int i = 0; i < m_lstUser.GetItemCount(); i ++)
	{
		m_lstUser.SetItemText(i, 6, "");
		if(m_lstUser.GetCheck(i)) nUserCount ++;
	}

	if(nUserCount == m_lstUser.GetItemCount()) m_UserID = -1; // 전체삭제
	else m_UserID = 0; // 개별 삭제

	if(nUserCount > 0)
		GetNextDeleteUserData();
	else
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_NOSELECT));
}

void CTerminalUserMgrDlg::OnBtDeleteAll() 
{
	if(m_cbTerminal.GetCurSel() == -1)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_NOSELECT));
		return;
	}

	m_UserCheckedIndex = -1;
	m_UserID = -1; // 무조건 모두 삭제

	GetNextDeleteUserData();
}


void CTerminalUserMgrDlg::GetNextDeleteUserData()
{
	if(m_UserID != -1) // 개별 삭제시만
	{
		m_UserCheckedIndex = m_lstUser.GetNextCheckedItem(m_UserCheckedIndex+1);// From First
		if(m_UserCheckedIndex == -1)
		{
			m_UserID = 0;
			m_ctlMsg.SetWindowText(theApp.multiLang->GetTextItem(TDS_DONE_PROCESS));

			// 삭제완료된 사용자 리스트 삭제(뒤에서 부터 삭제해 올라옴)
			CString  str;
			int nIdx = m_lstUser.GetItemCount() - 1;
			while(nIdx >= 0)
			{
				str = m_lstUser.GetItemText(nIdx, 6);
				if(str == theApp.multiLang->GetTextItem(TDS_SUCCESS)) m_lstUser.DeleteItem(nIdx);
				nIdx--;
			}
			
			m_strCount.Format("%d", m_lstUser.GetItemCount());
			UpdateData(FALSE);

			EnableButton(TRUE);
			return;
		}
		else
		{
			m_UserID = atoi(m_lstUser.GetItemText(m_UserCheckedIndex, 1));
		}
	}	
	EnableButton(FALSE);

	m_CmdFlag = 0x02;

	PACKET_HEADER	bh;
	memset(&bh, 0x00, BLOCKHEADSIZE);
	bh.Start = START_MARK;
	bh.Command = CMD_SEND_USER3;
	bh.ClientID = sc.cid;
	bh.TerminalID = m_TerminalID;
	bh.Param1 = m_UserID;
	bh.Param3[0] = m_CmdFlag; // User Delete
	bh.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&bh);
	bh.ExtraCheckSum = 0;
	theApp.pSocket->SendPacket(bh);

	SetTimer(TIMER_EVENT, TRANS_TIMEOUT, NULL);
}

void CTerminalUserMgrDlg::SetVoipInfo(long uid)
{
//	if(m_IsUpdate)
	{
		CString str;
		str.Format("where L_ID = %d", d_id);
		BYTE retVal = theApp.udb.dbRecordUpdate("tUser", 11, str,
					"L_VOIPUsed", COL_LONG, &d_voipused, sizeof(LONG),
					"L_DoorOpen", COL_LONG, &d_dooropen, sizeof(LONG),
					"L_AutoAnswer", COL_LONG, &d_autoanswer, sizeof(LONG),
					"L_EnableMeta1", COL_LONG, &d_enablemeta[0], sizeof(LONG),
					"L_RingCount1", COL_LONG, &d_ringcount[0], sizeof(LONG),
					"C_LoginID1", COL_VCHAR, d_loginid[0], strlen(d_loginid[0]),
					"C_SipAddr1", COL_VCHAR, d_sipaddr[0], strlen(d_sipaddr[0]),
					"L_EnableMeta2", COL_LONG, &d_enablemeta[1], sizeof(LONG),
					"L_RingCount2", COL_LONG, &d_ringcount[1], sizeof(LONG),
					"C_LoginID2", COL_VCHAR, d_loginid[1], strlen(d_loginid[1]),
					"C_SipAddr2", COL_VCHAR, d_sipaddr[1], strlen(d_sipaddr[1]) );

		if(retVal == RSP_ERROR)
		{
//			theApp.udb.ErrorMessage("[U: tUser] Fail to update Voip Info");
		}
	}
}
