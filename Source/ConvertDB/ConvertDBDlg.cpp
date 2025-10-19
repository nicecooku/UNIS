// ConvertDBDlg.cpp : implementation file
//

#include "stdafx.h"
#include "ConvertDB.h"
#include "ConvertDBDlg.h"
#include "PreDef.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CConvertDBDlg dialog

CConvertDBDlg::CConvertDBDlg(CWnd* pParent /*=NULL*/)
: CDialog(CConvertDBDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CConvertDBDlg)
	// NOTE: the ClassWizard will add member initialization here
	//}}AFX_DATA_INIT
	// Note that LoadIcon does not require a subsequent DestroyIcon in Win32
	m_hIcon = AfxGetApp()->LoadIcon(IDR_MAINFRAME);
	m_bEndFlag = FALSE;
	m_bStartFlag = FALSE;
	m_bSkipFlag = FALSE;
}

void CConvertDBDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CConvertDBDlg)
	DDX_Control(pDX, IDC_LIST_LOG, m_ctlLog);
	//}}AFX_DATA_MAP
}

BEGIN_MESSAGE_MAP(CConvertDBDlg, CDialog)
//{{AFX_MSG_MAP(CConvertDBDlg)
ON_WM_PAINT()
ON_WM_QUERYDRAGICON()
ON_BN_CLICKED(IDC_BTN_END, OnBtnEnd)
ON_WM_NCHITTEST()
ON_BN_CLICKED(IDC_BTN_START, OnBtnStart)
ON_WM_DESTROY()
//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CConvertDBDlg message handlers

BOOL CConvertDBDlg::OnInitDialog()
{
	CDialog::OnInitDialog();
	
	// Set the icon for this dialog.  The framework does this automatically
	//  when the application's main window is not a dialog
	SetIcon(m_hIcon, TRUE);			// Set big icon
	SetIcon(m_hIcon, FALSE);		// Set small icon
	
	SetWindowText("ConvertDB");
	// TODO: Add extra initialization here
	int nConnected = 0;
	
	if(DBConnect())  // ACCESS ODBC 확인
	{
		m_ctlLog.InsertString(-1, "> ACCESS DB Connected.");
		nConnected++;
	}
	else
	{
		m_ctlLog.InsertString(-1, "> ACCESS DB Disconnect.");
	}
	
	if(DBConnect_UNIS())  // UNIS ODBC 확인
	{
		m_ctlLog.InsertString(-1, "> UNIS DB Connected.");
		nConnected++;
	}
	else
	{
		m_ctlLog.InsertString(-1, "> UNIS DB Disconnect.");
	}
	
	if(nConnected == 2) GetDlgItem(IDC_BTN_START)->EnableWindow(TRUE);
	
	DWORD dwRet = UCBioAPI_Init(&m_hUCBioAPI);
	
	return TRUE;  // return TRUE  unless you set the focus to a control
}

// If you add a minimize button to your dialog, you will need the code below
//  to draw the icon.  For MFC applications using the document/view model,
//  this is automatically done for you by the framework.

void CConvertDBDlg::OnPaint() 
{
	if (IsIconic())
	{
		CPaintDC dc(this); // device context for painting
		
		SendMessage(WM_ICONERASEBKGND, (WPARAM) dc.GetSafeHdc(), 0);
		
		// Center icon in client rectangle
		int cxIcon = GetSystemMetrics(SM_CXICON);
		int cyIcon = GetSystemMetrics(SM_CYICON);
		CRect rect;
		GetClientRect(&rect);
		int x = (rect.Width() - cxIcon + 1) / 2;
		int y = (rect.Height() - cyIcon + 1) / 2;
		
		// Draw the icon
		dc.DrawIcon(x, y, m_hIcon);
	}
	else
	{
		CDialog::OnPaint();
	}
}

// The system calls this to obtain the cursor to display while the user drags
//  the minimized window.
HCURSOR CConvertDBDlg::OnQueryDragIcon()
{
	return (HCURSOR) m_hIcon;
}

void CConvertDBDlg::OnOK() 
{
	// TODO: Add extra validation here
	
	//	CDialog::OnOK();
}

void CConvertDBDlg::OnCancel() 
{
	// TODO: Add extra cleanup here
	
	//	CDialog::OnCancel();
}

void CConvertDBDlg::OnBtnEnd() 
{
	// TODO: Add your control notification handler code here
	m_bEndFlag = TRUE;
	
	CDialog::OnCancel();
}

UINT CConvertDBDlg::OnNcHitTest(CPoint point) 
{
	// TODO: Add your message handler code here and/or call default
	UINT uHit = CDialog::OnNcHitTest(point);
	
	if(HTCLIENT == uHit)
	{
		return HTCAPTION;
	}
	
	return uHit;
}

void CConvertDBDlg::OnBtnStart() 
{
	// TODO: Add your control notification handler code here
	if(!m_bStartFlag)
	{
		CString szText;
		szText = "&Skip";
		m_bStartFlag = TRUE;    
		GetDlgItem(IDC_BTN_START)->SetWindowText(szText);
		ConvertTUser();
		ConvertTGate();
		ConvertTEnter();

		// TimeZone 셋팅
		SettingTimezone();
		
		// AccessTime 셋팅
		SettingAccesstime();
		
		// 출입구역 셋팅
		SettingAccessArea();
		
		// 단말기 전체지정 셋팅
		SettingAllgroup();
		
		// 출입그룹 셋팅
		SettingAccessGroup();
		
		CString szMsg;
		szMsg.Format("> Complete.");
		m_ctlLog.InsertString(-1, szMsg);
		m_bStartFlag = FALSE;
		szText = "&Start";
		GetDlgItem(IDC_BTN_START)->SetWindowText(szText);
		AfxMessageBox("Please reboot your PC to apply new value");
	}
	else
	{
		m_bSkipFlag = TRUE;
	}
	
}

void CConvertDBDlg::ConvertTUser()
{
	long	d_id;							         long l_id;
	char	d_name[SIZE_USERNAME+1];		   long l_name;
	char	d_regdate[SIZE_REGDATE+1];		   long l_regdate;
	char	d_datelimit[SIZE_DATELIMIT+1];   long l_datelimit;
	char	d_idno[SIZE_IDNO+1];			      long l_idno;
	char	d_badmin[2];					      long l_badmin;
	char	d_company[SIZE_COMPANY+1];		   long l_company;
	char	d_dept[SIZE_DEPT+1];			      long l_dept;
	char	d_phone[SIZE_PHONE+1];			   long l_phone;
	short	d_groupid;						      long l_groupid;
	BYTE	d_cantgate[DEFLEN_CANTGATE];	   long l_cantgate;
	BYTE	d_timegate[DEFLEN_TIMEGATE];	   long l_timegate;
	char	d_validtype[2];					   long l_validtype;
	char	d_pwd[SIZE_PWD+1];				   long l_pwd;
	char	d_cancard[2];					      long l_cancard;
	char	d_cardnum[SIZE_CARDNUM+1];		   long l_cardnum;
	char	d_identify[2];					      long l_identify;
	char	d_seculevel[2];					   long l_seculevel;
	BYTE	d_fpdata[DEFLEN_FPDATA];		   long l_fpdata;
	BYTE	d_fpimage[DEFLEN_FPIMAGE];		   long l_fpimage;
	BYTE	d_fpname[DEFLEN_FPNAME];		   long l_fpname;
	BYTE	d_face[DEFLEN_FACE];			   long l_face;
	BYTE	d_voice[DEFLEN_VOICE];			   long l_voice;
	char	d_remark[SIZE_REMARK+1];		   long l_remark;
	long	d_padmin;						   long l_padmin;
	
	long	d_optdatelimit;						long l_optdatelimit;	
	long	d_accesstype;					      long l_accesstype;
	long	d_identify2;						   long l_identify2;
	long	d_verifylevel;					      long l_verifylevel;
	char	d_accessgroup[5];	               long l_accessgroup;
	long	d_type;							      long l_type;
	// Finger Data(textFIR의 BIN Data)
	long	d_iswidechar;					      long l_iswidechar;
	char	d_textfir[SIZE_FINGER];			   long l_textfir;
	   
	RETCODE	retCode;
	BYTE*    pBuf;
	int      nCount = 0;
	BYTE	 rVal;
	char	 q[1024];
	HSTMT    hStmt;
	long     len;
	
	pBuf = (BYTE*)malloc(4);
	
	// Get ID List
	sprintf(q, "select id from tuser");
	EnterCriticalSection(&g_dbcs);
	SQLAllocStmt(g_hdbc, &hStmt);
	retCode = SQLExecDirect(hStmt, (UCHAR*)q, SQL_NTS);
	if( retCode == SQL_SUCCESS || retCode == SQL_SUCCESS_WITH_INFO)
	{
		retCode = SQLFetch(hStmt);
		while(retCode == SQL_SUCCESS || retCode == SQL_SUCCESS_WITH_INFO)
		{
			SQLGetData( hStmt, 1, SQL_C_LONG, &d_id, 4, &len);
			pBuf = (BYTE*)realloc(pBuf, 4*(nCount+1));
			CopyMemory(&pBuf[nCount*4], &d_id, 4);
			nCount ++;
			retCode = SQLFetch(hStmt);
		}
	}
	SQLFreeStmt( hStmt, SQL_DROP );
	LeaveCriticalSection(&g_dbcs);
	
	MSG		msg;
	CString szMsg;
	szMsg.Format("> Begin tUser Table");
	m_ctlLog.InsertString(-1, szMsg);
	szMsg.Format("> Converting tUser (0 / %d)", nCount);
	m_ctlLog.InsertString(-1, szMsg);
	
	for(int k = 0; k < nCount; k++)
	{
		while (::PeekMessage(&msg, NULL, 0, 0, PM_REMOVE))
		{
			TranslateMessage(&msg);
			DispatchMessage(&msg);
		}
		if(m_bEndFlag || m_bSkipFlag) break;
		
		CopyMemory(&d_id, &pBuf[k*4], 4);   
		
		ZeroMemory(d_fpname, sizeof(d_fpname));
		ZeroMemory(d_fpdata, sizeof(d_fpdata));
		ZeroMemory(d_fpimage, sizeof(d_fpimage));
		ZeroMemory(d_face, sizeof(d_face));
		ZeroMemory(d_voice, sizeof(d_voice));
		ZeroMemory(d_regdate, sizeof(d_regdate));
		ZeroMemory(d_textfir, sizeof(l_textfir));
		
		rVal = DBRecordGetWithId("tuser", d_id, 24,
			"name", SQL_C_CHAR, d_name, sizeof(d_name), &l_name,
			"reg_date", SQL_C_CHAR, d_regdate, sizeof(d_regdate), &l_regdate,
			"datelimit", SQL_C_CHAR, d_datelimit, sizeof(d_datelimit), &l_datelimit,
			"idno", SQL_C_CHAR, d_idno, sizeof(d_idno), &l_idno,
			"badmin", SQL_C_CHAR, d_badmin, sizeof(d_badmin), &l_badmin,
			"company", SQL_C_CHAR, d_company, sizeof(d_company), &l_company,
			"dept", SQL_C_CHAR, d_dept, sizeof(d_dept), &l_dept,
			"phone", SQL_C_CHAR, d_phone, sizeof(d_phone), &l_phone,
			"group_id", SQL_C_SHORT, &d_groupid, sizeof(d_groupid), &l_groupid,
			"cantgate", SQL_C_BINARY, d_cantgate, sizeof(d_cantgate), &l_cantgate,
			"timegate", SQL_C_BINARY, d_timegate, sizeof(d_timegate), &l_timegate,
			"validtype", SQL_C_CHAR, d_validtype, sizeof(d_validtype), &l_validtype,
			"cancard", SQL_C_CHAR, d_cancard, sizeof(d_cancard), &l_cancard,
			"cardnum", SQL_C_CHAR, d_cardnum, sizeof(d_cardnum), &l_cardnum,
			"pwd", SQL_C_CHAR, d_pwd, sizeof(d_pwd), &l_pwd,
			"identify", SQL_C_CHAR, d_identify, sizeof(d_identify), &l_identify,
			"seculevel", SQL_C_CHAR, d_seculevel, sizeof(d_seculevel), &l_seculevel,
			"fpdata", SQL_C_BINARY, d_fpdata, sizeof(d_fpdata), &l_fpdata,
			"fpimage", SQL_C_BINARY, d_fpimage, sizeof(d_fpimage), &l_fpimage,
			"fpname", SQL_C_BINARY, d_fpname, sizeof(d_fpname), &l_fpname,
			"face", SQL_C_BINARY, d_face, sizeof(d_face), &l_face,
			"voice", SQL_C_BINARY, d_voice, sizeof(d_voice), &l_voice,
			"remark", SQL_C_CHAR, d_remark, sizeof(d_remark), &l_remark,
			"padmin", SQL_C_LONG, &d_padmin, sizeof LONG, &l_padmin);
		
		if(rVal == 1) // Record Get OK
		{
			// tUser Table
			l_id = 4;
			l_regdate = sprintf(d_regdate, "%s00", d_regdate); //초 추가
			
			l_optdatelimit = 4;
			if(d_datelimit[0] == 'Y')  // 기간설정옵션
				d_optdatelimit = 1;
			else
				d_optdatelimit = 0;
			
			l_datelimit = sprintf(d_datelimit, "%s", &d_datelimit[1]);
			d_accesstype = atoi(d_validtype);   l_accesstype = 4;
			d_identify2 = atoi(d_identify);     l_identify2 = 4;
			d_verifylevel = atoi(d_seculevel);  l_verifylevel = 4;
			//l_accessgroup = sprintf(d_accessgroup, "****");
			//l_accessgroup = sprintf(d_accessgroup, "%04d", d_groupid);
			CString sAccgrp;
			sAccgrp.Format("%04d", d_groupid);
			if(sAccgrp.CompareNoCase("0000") == 0)
				l_accessgroup = sprintf(d_accessgroup, "****");		
			else
				l_accessgroup = sprintf(d_accessgroup, "%04d", d_groupid);
			d_type = 0; l_type = 4;
			
			if(l_idno > SIZE_DST_UNIQUEID) l_idno = SIZE_DST_UNIQUEID;
			if(l_name > SIZE_DST_NAME) l_name = SIZE_DST_NAME;
			if(l_pwd > SIZE_DST_PASSWORD) l_pwd = SIZE_DST_PASSWORD;
			
			
			rVal = DBRecordInsertWithData("tuser", 12,
				"L_Id", SQL_C_LONG, SQL_INTEGER, &d_id, &l_id,
				"C_Name", SQL_C_CHAR, SQL_VARCHAR, d_name, &l_name,
				"C_RegDate", SQL_C_CHAR, SQL_CHAR, d_regdate, &l_regdate,
				"L_OptDateLimit", SQL_C_LONG, SQL_INTEGER, &d_optdatelimit, &l_optdatelimit,
				"C_DateLimit", SQL_C_CHAR, SQL_CHAR, d_datelimit, &l_datelimit,
				"C_Unique", SQL_C_CHAR, SQL_VARCHAR, d_idno, &l_idno,
				"L_AccessType", SQL_C_LONG, SQL_INTEGER, &d_accesstype, &l_accesstype,
				"C_Password", SQL_C_CHAR, SQL_VARCHAR, d_pwd, &l_pwd,
				"L_Identify", SQL_C_LONG, SQL_INTEGER, &d_identify2, &l_identify2,
				"L_VerifyLevel", SQL_C_LONG, SQL_INTEGER, &d_verifylevel, &l_verifylevel,
				"L_Type", SQL_C_LONG, SQL_INTEGER, &d_type, &l_type,
				"C_AccessGroup", SQL_C_CHAR, SQL_VARCHAR, d_accessgroup, &l_accessgroup);
			
			rVal = DBRecordInsertWithData("temploye", 9,
				"L_UID", SQL_C_LONG, SQL_INTEGER, &d_id, &l_id,
				"C_Office", SQL_C_CHAR, SQL_CHAR, "****", &l_id,
				"C_Post", SQL_C_CHAR, SQL_CHAR, "****", &l_id,
				"C_Staff", SQL_C_CHAR, SQL_CHAR, "****", &l_id,
				"C_Authority", SQL_C_CHAR, SQL_CHAR, "****", &l_id,
				"C_Work", SQL_C_CHAR, SQL_CHAR, "****", &l_id,
				"C_Meal", SQL_C_CHAR, SQL_CHAR, "****", &l_id,
				"C_Money", SQL_C_CHAR, SQL_CHAR, "****", &l_id,
				"C_Phone", SQL_C_CHAR, SQL_VARCHAR, &d_phone, &l_phone);
			
			if(l_face > 4 && l_face <= 7*1024)
			{
				l_face -= 4;
				
				BYTE d_NewFace[1024*7+8]={0,};
				long l_NewFace = 0;
				memcpy(d_NewFace, "JPG", 3); l_NewFace += 4;
				memcpy(&d_NewFace[4], &l_face, 4); l_NewFace += 4;
				memcpy(&d_NewFace[8], &d_face[4], l_face); l_NewFace += l_face;
				rVal = DBRecordInsertWithData("iUserPicture", 2,
					"L_UID", SQL_C_LONG, SQL_INTEGER, &d_id, &l_id,
					"B_Picture", SQL_C_BINARY, SQL_LONGVARBINARY, d_NewFace, &l_NewFace);
			}
			
			// iUserCard Table
			if(l_cardnum > 0)
			{
				rVal = DBRecordInsertWithData("iUserCard", 2,
					"L_UID", SQL_C_LONG, SQL_INTEGER, &d_id, &l_id,
					"C_CardNum", SQL_C_CHAR, SQL_VARCHAR, d_cardnum, &l_cardnum);
			}
			
			// tUserFinger Table
			// 지문데이터 변환
			UCBioAPI_FIR_TEXTENCODE TextFIR;
			UCBioAPI_FIR_HANDLE hFIR = NULL;
			UCBioAPI_EXPORT_DATA ExportData;
			
			memset(&ExportData, 0, sizeof(UCBioAPI_EXPORT_DATA));
			memcpy(&ExportData.FingerNum, &d_fpdata[0], 4);
			if(ExportData.FingerNum > 0)
			{
				BYTE* pMinData = &d_fpdata[4];
				
				ExportData.Length = sizeof(UCBioAPI_EXPORT_DATA);
				ExportData.TemplateType = UCBioAPI_TEMPLATE_TYPE_SIZE400;
				ExportData.SamplesPerFinger = 2;
				ExportData.FingerInfo = new UCBioAPI_FINGER_BLOCK[ExportData.FingerNum];
				
				int i, j;
				for(i = 0; i < ExportData.FingerNum; i++)
				{
					ExportData.FingerInfo[i].FingerID = GetFingerID(i+1, (int*)d_fpname);
					ExportData.FingerInfo[i].Length = sizeof(UCBioAPI_FINGER_BLOCK);
					ExportData.FingerInfo[i].TemplateInfo = new UCBioAPI_TEMPLATE_BLOCK[ExportData.SamplesPerFinger];
					for(j = 0; j < ExportData.SamplesPerFinger; j++)
					{
						ExportData.FingerInfo[i].TemplateInfo[j].Length = 400;
						ExportData.FingerInfo[i].TemplateInfo[j].Data = new UCBioAPI_UINT8[400];
						memcpy(ExportData.FingerInfo[i].TemplateInfo[j].Data, pMinData+(i*800)+(j*400), 400); 
					}
				}				
				
				UCBioAPI_RETURN err = UCBioAPI_ImportDataToFIR(m_hUCBioAPI, &ExportData, UCBioAPI_FIR_PURPOSE_ENROLL, &hFIR);
				if(err == UCBioAPIERROR_NONE)
				{
					// Free export data
					//UCBioAPI_FreeExportData(&ExportData);
					for(i = 0; i < ExportData.FingerNum; i++)
					{
						for(j = 0; j < ExportData.SamplesPerFinger; j++)
						{
							delete ExportData.FingerInfo[i].TemplateInfo[j].Data;
						}
						delete ExportData.FingerInfo[i].TemplateInfo;
					}
					delete ExportData.FingerInfo;
					
					err = UCBioAPI_GetTextFIRFromHandle(hFIR, &TextFIR, FALSE);
					l_textfir = strlen(TextFIR.TextFIR);
					memcpy(d_textfir, TextFIR.TextFIR, l_textfir);
					d_iswidechar = TextFIR.IsWideChar;
					l_iswidechar = sizeof(LONG);
					UCBioAPI_FreeTextFIR(&TextFIR);
					UCBioAPI_FreeFIRHandle(hFIR);
				}
				
				rVal = DBRecordInsertWithData("iUserFinger", 3,
					"L_UID", SQL_C_LONG, SQL_INTEGER, &d_id, &l_id,
					"L_IsWideChar", SQL_C_LONG, SQL_INTEGER, &d_iswidechar, &l_iswidechar,
					"B_TextFIR", SQL_C_BINARY, SQL_LONGVARBINARY, d_textfir, &l_textfir);
			}
			
			szMsg.Format("> Converting tUser (%d / %d)", k+1, nCount);
			m_ctlLog.DeleteString(m_ctlLog.GetCount()-1);
			m_ctlLog.InsertString(-1, szMsg);
      }
   }
   
   m_bSkipFlag = FALSE;
}

int CConvertDBDlg::GetFingerID(int index, int* pFpname)
{
	int nCnt = 0;
	int nVal = 0;
	
	for(int i = 0; i < 10; i++)
	{
		if(pFpname[i] > 0) nCnt++;
		if(nCnt == index) break;
	}
	
	if(i<5)
		nVal = 10 - i;
	else
		nVal = i - 4;
	
	return nVal; 
}

void CConvertDBDlg::OnDestroy() 
{
	if(m_hUCBioAPI)
		UCBioAPI_Terminate(m_hUCBioAPI);
	
	CDialog::OnDestroy();
}

void CConvertDBDlg::ConvertTEnter()
{
	char	   q[1024];
	HSTMT    hStmt;
	RETCODE	retCode;
	SDWORD   dwLen;
	int      nCount = 0;
	int      nTotal = 0; 
	int	   gid, uid;
	short    group;
	char	   d_date[9];                               long l_date;
	char	   d_time[7];                               long l_time;
	char	   d_name[SIZE_USERNAME+1];                 long l_name;
	char	   d_idno[SIZE_IDNO+1];                     long l_idno;
	char	   d_flag[5], d_mode[5], d_type[5], d_result[5];
	long     flag, mode, type, result;
	
	BYTE	   rVal;
	
	EnterCriticalSection(&g_dbcs);
	SQLAllocStmt(g_hdbc, &hStmt);
	
	// 전체갯수
	sprintf(q, "select count(*) from tenter");
	retCode = SQLExecDirect(hStmt, (UCHAR*)q, SQL_NTS);
	retCode = SQLFetch(hStmt);
	SQLGetData( hStmt, 1, SQL_C_LONG, &nTotal, 4, &dwLen);
	SQLFreeStmt( hStmt, SQL_CLOSE );
	//
	MSG		msg;
	CString szMsg;
	szMsg.Format("> Begin tEnter Table");
	m_ctlLog.InsertString(-1, szMsg);
	szMsg.Format("> Converting tEnter (0 / %d)", nTotal);
	m_ctlLog.InsertString(-1, szMsg);
	
	sprintf(q, "select * from tenter");
	retCode = SQLExecDirect(hStmt, (UCHAR*)q, SQL_NTS);
	
	if( retCode == SQL_SUCCESS || retCode == SQL_SUCCESS_WITH_INFO)
	{
		retCode = SQLFetch(hStmt);
		while(retCode == SQL_SUCCESS || retCode == SQL_SUCCESS_WITH_INFO)
		{
			while (::PeekMessage(&msg, NULL, 0, 0, PM_REMOVE))
			{
				TranslateMessage(&msg);
				DispatchMessage(&msg);
			}
			if(m_bEndFlag || m_bSkipFlag) break;
			
			ZeroMemory(d_date, sizeof(d_date));
			ZeroMemory(d_time, sizeof(d_time));
			ZeroMemory(d_name, sizeof(d_name));
			ZeroMemory(d_idno, sizeof(d_idno));
			ZeroMemory(d_flag, sizeof(d_flag));
			ZeroMemory(d_mode, sizeof(d_mode));
			ZeroMemory(d_type, sizeof(d_type));
			ZeroMemory(d_result, sizeof(d_result));
			
			SQLGetData( hStmt, 1, SQL_C_CHAR, d_date, sizeof(d_date), &l_date );
			SQLGetData( hStmt, 2, SQL_C_CHAR, d_time, sizeof(d_time), &l_time );
			SQLGetData( hStmt, 3, SQL_C_LONG, &gid, 4, &dwLen);
			SQLGetData( hStmt, 4, SQL_C_LONG, &uid, 4, &dwLen);
			SQLGetData( hStmt, 5, SQL_C_CHAR, d_name, sizeof(d_name), &l_name);
			SQLGetData( hStmt, 6, SQL_C_CHAR, d_idno, sizeof(d_idno), &l_idno);
			SQLGetData( hStmt, 7, SQL_C_SHORT, &group, 4, &dwLen);
			SQLGetData( hStmt, 8, SQL_C_CHAR, d_flag, sizeof(d_flag), &dwLen);
			SQLGetData( hStmt, 9, SQL_C_CHAR, d_mode, sizeof(d_mode), &dwLen);
			SQLGetData( hStmt, 10, SQL_C_CHAR, d_type, sizeof(d_type), &dwLen);
			SQLGetData( hStmt, 11, SQL_C_CHAR, d_result, sizeof(d_result), &dwLen);
			//
			
			flag = atoi(d_flag);
			mode = atoi(d_mode);
			type = atoi(d_type);
			result = atoi(d_result);
			dwLen = 4;
			
			if(l_idno > SIZE_DST_UNIQUEID) l_idno = SIZE_DST_UNIQUEID;
			if(l_name > SIZE_DST_NAME) l_name = SIZE_DST_NAME;
			
			rVal = DBRecordInsertWithData("tEnter", 12,
				"C_Date", SQL_C_CHAR, SQL_CHAR, d_date, &l_date,
				"C_Time", SQL_C_CHAR, SQL_CHAR, d_time, &l_time,
				"L_TID", SQL_C_LONG, SQL_INTEGER, &gid, &dwLen,
				"L_UID", SQL_C_LONG, SQL_INTEGER, &uid, &dwLen,
				"C_Name", SQL_C_CHAR, SQL_VARCHAR, d_name, &l_name,
				"C_Unique", SQL_C_CHAR, SQL_VARCHAR, d_idno, &l_idno,
				"C_Office", SQL_C_CHAR, SQL_CHAR, "****", &dwLen,
				"C_Post", SQL_C_CHAR, SQL_CHAR, "****", &dwLen,
				"L_UserType", SQL_C_LONG, SQL_INTEGER, &flag, &dwLen,
				"L_Mode", SQL_C_LONG, SQL_INTEGER, &mode, &dwLen,
				"L_MatchingType", SQL_C_LONG, SQL_INTEGER, &type, &dwLen,
				"L_Result", SQL_C_LONG, SQL_INTEGER, &result, &dwLen);
			
			nCount ++;
			szMsg.Format("> Converting tEnter (%d / %d)", nCount, nTotal);
			m_ctlLog.DeleteString(m_ctlLog.GetCount()-1);
			m_ctlLog.InsertString(-1, szMsg);
			
			retCode = SQLFetch(hStmt);
		}
	}
	SQLFreeStmt( hStmt, SQL_DROP );
	LeaveCriticalSection(&g_dbcs);
	
	m_bSkipFlag = FALSE;
}

void CConvertDBDlg::ConvertTGate()
{
	char	   q[1024];
	HSTMT    hStmt;
	RETCODE	retCode;
	SDWORD   dwLen = 4;
	int      nData = 0;
	int      nCount = 0;
	int      nTotal = 0; 
	long	   d_id;		
	long	   d_uid;		
	char	   d_name[SIZE_GROUPNAME+1];		long l_name;
	char     d_regdate[SIZE_REGDATE+1];		long l_regdate;
	char     d_place[SIZE_PLACE+1];			long l_place;
	BYTE	   d_admin[DEFLEN_GATEADMIN+1];	long l_admin;
	char     d_remark[SIZE_REMARK+1];		long l_remark;
	
	BYTE	   rVal;
	int      nIndex;
	
	EnterCriticalSection(&g_dbcs);
	SQLAllocStmt(g_hdbc, &hStmt);
	
	// 전체갯수
	sprintf(q, "select count(*) from tgate");
	retCode = SQLExecDirect(hStmt, (UCHAR*)q, SQL_NTS);
	retCode = SQLFetch(hStmt);
	SQLGetData( hStmt, 1, SQL_C_LONG, &nTotal, 4, &dwLen);
	SQLFreeStmt( hStmt, SQL_CLOSE );
	//
	MSG		msg;
	CString szMsg;
	szMsg.Format("> Begin tGate Table");
	m_ctlLog.InsertString(-1, szMsg);
	szMsg.Format("> Converting tGate (0 / %d)", nTotal);
	m_ctlLog.InsertString(-1, szMsg);
	
	sprintf(q, "select id,name,reg_date,place,admin,remark from tgate");
	retCode = SQLExecDirect(hStmt, (UCHAR*)q, SQL_NTS);
	
	if( retCode == SQL_SUCCESS || retCode == SQL_SUCCESS_WITH_INFO)
	{
		retCode = SQLFetch(hStmt);
		while(retCode == SQL_SUCCESS || retCode == SQL_SUCCESS_WITH_INFO)
		{
			while (::PeekMessage(&msg, NULL, 0, 0, PM_REMOVE))
			{
				TranslateMessage(&msg);
				DispatchMessage(&msg);
			}
			if(m_bEndFlag || m_bSkipFlag) break;
			
			ZeroMemory(d_name, sizeof(d_name));
			ZeroMemory(d_regdate, sizeof(d_regdate));
			ZeroMemory(d_place, sizeof(d_place));
			ZeroMemory(d_admin, sizeof(d_admin));
			ZeroMemory(d_remark, sizeof(d_remark));
			
			SQLGetData( hStmt, 1, SQL_C_LONG, &d_id, 4, &dwLen);
			SQLGetData( hStmt, 2, SQL_C_CHAR, d_name, sizeof(d_name), &l_name);
			SQLGetData( hStmt, 3, SQL_C_CHAR, d_regdate, sizeof(d_regdate), &l_regdate);
			SQLGetData( hStmt, 4, SQL_C_CHAR, d_place, sizeof(d_place), &l_place);
			SQLGetData( hStmt, 5, SQL_C_BINARY, d_admin, sizeof(d_admin), &l_admin);
			SQLGetData( hStmt, 6, SQL_C_CHAR, d_remark, sizeof(d_remark), &l_remark);
			//
			
			dwLen = 4;
			nData = 0;
			l_regdate = sprintf(d_regdate, "%s00", d_regdate); //초 추가
			
			rVal = DBRecordInsertWithData("tTerminal", 12,
				"L_Id", SQL_C_LONG, SQL_INTEGER, &d_id, &dwLen, 
				"C_Name", SQL_C_CHAR, SQL_VARCHAR, d_name, &l_name,
				"C_RegDate", SQL_C_CHAR, SQL_CHAR, d_regdate, &l_regdate,
				"C_Place", SQL_C_CHAR, SQL_VARCHAR, d_place, &l_place,
				"C_Remark", SQL_C_CHAR, SQL_VARCHAR, d_remark, &l_remark,
				"L_FnWork", SQL_C_LONG, SQL_INTEGER, &nData, &dwLen,
				"L_FnMeal", SQL_C_LONG, SQL_INTEGER, &nData, &dwLen,
				"L_FnSchool", SQL_C_LONG, SQL_INTEGER, &nData, &dwLen,
				"L_passback", SQL_C_LONG, SQL_INTEGER, &nData, &dwLen,
				"C_Office", SQL_C_CHAR, SQL_CHAR, "****", &dwLen,
				"C_AreaIn", SQL_C_CHAR, SQL_CHAR, "****", &dwLen,
				"C_AreaOut", SQL_C_CHAR, SQL_CHAR, "****", &dwLen);
			
			memcpy(&nIndex, d_admin, 4);
			for(int i=1; i<=nIndex; i++)
			{
				memcpy(&d_uid, &d_admin[i*4], 4);
				rVal = DBRecordInsertWithData("iTerminalAdmin", 2,
					"L_TID", SQL_C_LONG, SQL_INTEGER, &d_id, &dwLen, 
					"L_UID", SQL_C_LONG, SQL_INTEGER, &d_uid, &dwLen);
			}
			
			nCount ++;
			szMsg.Format("> Converting tGate (%d / %d)", nCount, nTotal);
			m_ctlLog.DeleteString(m_ctlLog.GetCount()-1);
			m_ctlLog.InsertString(-1, szMsg);
			
			retCode = SQLFetch(hStmt);
		}
	}
	SQLFreeStmt( hStmt, SQL_DROP );
	LeaveCriticalSection(&g_dbcs);
	
	m_bSkipFlag = FALSE;
}

// TimeZone 셋팅
void CConvertDBDlg::SettingTimezone()
{
	BYTE rVal;
	CString sTimezone = "00002400";
	CString scode = "0001";
	SDWORD	dwLen = 4;
	long l_Timezone;
	l_Timezone = 8;

	rVal = DBRecordInsertWithData("iTimezone", 2,
		"C_Timezone", SQL_C_CHAR, SQL_VARCHAR, sTimezone, &l_Timezone,
		"C_Code", SQL_C_CHAR, SQL_VARCHAR, scode, &dwLen);
	if(rVal == 1)
	{
		CString sname = "Default";
		CString scode = "0001";
		CString sremark = "";
		long authtype = 0;
		long authvalue = 0;
		long flag = 1;

		long l_name = sname.GetLength();

		rVal = DBRecordInsertWithData("cTimezone", 6,
			"C_Name", SQL_C_CHAR, SQL_VARCHAR, sname, &l_name,
			"C_Code", SQL_C_CHAR, SQL_VARCHAR, scode, &dwLen,
			"L_Flag", SQL_C_LONG, SQL_INTEGER, &flag, &dwLen,
			"L_AuthValue", SQL_C_LONG, SQL_INTEGER, &authvalue, &dwLen,
			"L_AuthType", SQL_C_LONG, SQL_INTEGER, &authtype, &dwLen,
			"C_Remark", SQL_C_CHAR, SQL_VARCHAR, sremark, &dwLen);
		if(rVal == 1)
		{
			CString sMsg;
			sMsg.Format("> Converting Timezone OK!!");
			m_ctlLog.InsertString(-1, sMsg);
		}
	}
}

// AccessTime 셋팅
void CConvertDBDlg::SettingAccesstime()
{
	BYTE rVal;
	SDWORD	dwLen = 4;
	CString scode = "0001";
	CString sname = "Default";
	long l_name = sname.GetLength();
	long flag = 1;
	CString sHoliday = "****";
	CString	sWeek = "0001";

	rVal = DBRecordInsertWithData("cAccessTime", 12,
		"C_Name", SQL_C_CHAR, SQL_VARCHAR, sname, &l_name,
		"C_Code", SQL_C_CHAR, SQL_VARCHAR, scode, &dwLen,
		"L_Flag", SQL_C_LONG, SQL_INTEGER, &flag, &dwLen,
		"C_Holiday", SQL_C_CHAR, SQL_VARCHAR, sHoliday, &dwLen,
		"C_Sun", SQL_C_CHAR, SQL_VARCHAR, sWeek, &dwLen,
		"C_Mon", SQL_C_CHAR, SQL_VARCHAR, sWeek, &dwLen,
		"C_The", SQL_C_CHAR, SQL_VARCHAR, sWeek, &dwLen,
		"C_Wed", SQL_C_CHAR, SQL_VARCHAR, sWeek, &dwLen,
		"C_Thu", SQL_C_CHAR, SQL_VARCHAR, sWeek, &dwLen,
		"C_Fri", SQL_C_CHAR, SQL_VARCHAR, sWeek, &dwLen,
		"C_Sat", SQL_C_CHAR, SQL_VARCHAR, sWeek, &dwLen,
		"C_Hol", SQL_C_CHAR, SQL_VARCHAR, sHoliday, &dwLen);
	if(rVal == 1)
	{
		CString szMsg;
		szMsg.Format("> Converting AccessTime OK!!");
		m_ctlLog.InsertString(-1, szMsg);
	}
}

// 출입구역 셋팅
void CConvertDBDlg::SettingAccessArea()
{
	int      nData = 0;
	int      nCount = 0;
	int      nTotal = 0; 

	char	q[1024];
	HSTMT	hStmt;
	RETCODE retCode;
	SDWORD	dwLen = 4;
	
	long d_id;
	char d_name[SIZE_GROUPNAME+1];		long l_name;
	BYTE d_gateid[DEFLEN_GROUPGATE];	long l_gateid;
	
	BYTE	   rVal;
	
	EnterCriticalSection(&g_dbcs);
	SQLAllocStmt(g_hdbc, &hStmt);
	
	// 전체갯수
	sprintf(q, "select count(*) from tgroup");
	retCode = SQLExecDirect(hStmt, (UCHAR*)q, SQL_NTS);
	retCode = SQLFetch(hStmt);
	SQLGetData( hStmt, 1, SQL_C_LONG, &nTotal, 4, &dwLen);
	SQLFreeStmt( hStmt, SQL_CLOSE );
	//
	MSG		msg;
	CString szMsg;
	szMsg.Format("> Begin tgroup Table");
	m_ctlLog.InsertString(-1, szMsg);
	szMsg.Format("> Converting tgroup (0 / %d)", nTotal);
	m_ctlLog.InsertString(-1, szMsg);
	
	sprintf(q, "select id,name,gate_id from tgroup");
	retCode = SQLExecDirect(hStmt, (UCHAR*)q, SQL_NTS);
	
	if( retCode == SQL_SUCCESS || retCode == SQL_SUCCESS_WITH_INFO)
	{
		retCode = SQLFetch(hStmt);
		while(retCode == SQL_SUCCESS || retCode == SQL_SUCCESS_WITH_INFO)
		{
			while (::PeekMessage(&msg, NULL, 0, 0, PM_REMOVE))
			{
				TranslateMessage(&msg);
				DispatchMessage(&msg);
			}
			if(m_bEndFlag || m_bSkipFlag) break;
			
			ZeroMemory(d_name, sizeof(d_name));
			ZeroMemory(d_gateid, sizeof(d_gateid));
			
			SQLGetData( hStmt, 1, SQL_C_LONG, &d_id, 4, &dwLen);
			SQLGetData( hStmt, 2, SQL_C_CHAR, d_name, sizeof(d_name), &l_name);
			SQLGetData( hStmt, 3, SQL_C_BINARY, d_gateid, sizeof(d_gateid), &l_gateid);
			//
			
			int		idx = 0;
			int		sItem;

			long d_flag = 1;
			long l_code = 4;
			CString sCode, sname;
			sname.Format("%s", d_name);
			sCode.Format("%04d",d_id);	

			memcpy(&sItem, &d_gateid[idx], 4);
			idx += 4;
			for(int i = 0; i < sItem; i++)
			{
				int	id = 0;
				memcpy(&id, &d_gateid[idx], 4);
				idx += 4;

				rVal = DBRecordInsertWithData("iAccessArea", 2,
					"L_TID", SQL_C_LONG, SQL_INTEGER, &id, &dwLen, 
					"C_Code", SQL_C_CHAR, SQL_VARCHAR, sCode, &l_code);
			}

			if(sCode.CompareNoCase("0000") == 0 || sCode.CompareNoCase("0001") == 0)
			{
				nCount ++;
				szMsg.Format("> Converting tgroup (%d / %d)", nCount, nTotal);
				m_ctlLog.DeleteString(m_ctlLog.GetCount()-1);
				m_ctlLog.InsertString(-1, szMsg);
				
				retCode = SQLFetch(hStmt);
			}
			else
			{
				rVal = DBRecordInsertWithData("cAccessArea", 7,
					"L_Flag", SQL_C_LONG, SQL_INTEGER, &d_flag, &dwLen,
					"C_Name", SQL_C_CHAR, SQL_VARCHAR, sname, &l_name,
					"C_Code", SQL_C_CHAR, SQL_VARCHAR, sCode, &dwLen,
					"C_AccessTime", SQL_C_CHAR, SQL_CHAR, "****", &dwLen,
					"C_AccessTime2", SQL_C_CHAR, SQL_CHAR, "****", &dwLen,
					"C_AccessTime3", SQL_C_CHAR, SQL_CHAR, "****", &dwLen,
					"C_AccessTime4", SQL_C_CHAR, SQL_CHAR, "****", &dwLen);
			}
			nCount ++;
			szMsg.Format("> Converting tgroup (%d / %d)", nCount, nTotal);
			m_ctlLog.DeleteString(m_ctlLog.GetCount()-1);
			m_ctlLog.InsertString(-1, szMsg);
			
			retCode = SQLFetch(hStmt);
		}
	}
	SQLFreeStmt( hStmt, SQL_DROP );
	LeaveCriticalSection(&g_dbcs);
}

// 단말기 전체지정 셋팅
void CConvertDBDlg::SettingAllgroup()
{
	BYTE rVal;
	SDWORD	dwLen = 4;
	CString sname = "모든단말기";
	long l_UNISname = sname.GetLength();
	CString scode = "0001";
	long d_flag = 1;

	// UNIS 출입구역 코드 생성
	rVal = DBRecordInsertWithData("cAccessArea", 7,
		"L_Flag", SQL_C_LONG, SQL_INTEGER, &d_flag, &dwLen,
		"C_Name", SQL_C_CHAR, SQL_VARCHAR, sname, &l_UNISname,
		"C_Code", SQL_C_CHAR, SQL_VARCHAR, scode, &dwLen,
		"C_AccessTime", SQL_C_CHAR, SQL_CHAR, "****", &dwLen,
		"C_AccessTime2", SQL_C_CHAR, SQL_CHAR, "****", &dwLen,
		"C_AccessTime3", SQL_C_CHAR, SQL_CHAR, "****", &dwLen,
		"C_AccessTime4", SQL_C_CHAR, SQL_CHAR, "****", &dwLen);
	if(rVal == 1)
	{
		CString sMsg;
		sMsg.Format("> Converting AccessArea[step1] OK!!");
		m_ctlLog.InsertString(-1, sMsg);
	}

	int      nData = 0;
	int      nCount = 0;
	int      nTotal = 0; 
	
	char	q[1024];
	HSTMT	hStmt;
	RETCODE retCode;
	
	long d_id;
	
	EnterCriticalSection(&g_dbcs);
	SQLAllocStmt(g_hdbc, &hStmt);
	
	MSG		msg;
	
	sprintf(q, "select id from tgate");
	retCode = SQLExecDirect(hStmt, (UCHAR*)q, SQL_NTS);
	
	if( retCode == SQL_SUCCESS || retCode == SQL_SUCCESS_WITH_INFO)
	{
		retCode = SQLFetch(hStmt);
		while(retCode == SQL_SUCCESS || retCode == SQL_SUCCESS_WITH_INFO)
		{
			while (::PeekMessage(&msg, NULL, 0, 0, PM_REMOVE))
			{
				TranslateMessage(&msg);
				DispatchMessage(&msg);
			}
			if(m_bEndFlag || m_bSkipFlag) break;
					
			SQLGetData( hStmt, 1, SQL_C_LONG, &d_id, 4, &dwLen );

			rVal = DBRecordInsertWithData("iAccessArea", 2,
				"L_TID", SQL_C_LONG, SQL_INTEGER, &d_id, &dwLen, 
				"C_Code", SQL_C_CHAR, SQL_VARCHAR, scode, &dwLen);

			retCode = SQLFetch(hStmt);
		}
		if(rVal == 1)
		{
			CString sMsg;
			sMsg.Format("> Converting AccessArea[step2] OK!!");
			m_ctlLog.InsertString(-1, sMsg);
		}
	}
	SQLFreeStmt( hStmt, SQL_DROP );
	LeaveCriticalSection(&g_dbcs);
}

// 출입그룹 셋팅
void CConvertDBDlg::SettingAccessGroup()
{
	int      nData = 0;
	int      nCount = 0;
	int      nTotal = 0; 

	char	q[1024];
	HSTMT	hStmt;
	RETCODE retCode;
	SDWORD	dwLen = 4;
	
	long d_id;
	char d_name[SIZE_GROUPNAME+1];		long l_name;
	
	BYTE	   rVal;
	
	EnterCriticalSection(&g_dbcs);
	SQLAllocStmt(g_hdbc, &hStmt);

	MSG		msg;
	CString sMsg;
	CString szMsg;
	
	sprintf(q, "select id,name from tgroup");
	retCode = SQLExecDirect(hStmt, (UCHAR*)q, SQL_NTS);
	
	if( retCode == SQL_SUCCESS || retCode == SQL_SUCCESS_WITH_INFO)
	{
		retCode = SQLFetch(hStmt);
		while(retCode == SQL_SUCCESS || retCode == SQL_SUCCESS_WITH_INFO)
		{
			while (::PeekMessage(&msg, NULL, 0, 0, PM_REMOVE))
			{
				TranslateMessage(&msg);
				DispatchMessage(&msg);
			}
			if(m_bEndFlag || m_bSkipFlag) break;
			
			ZeroMemory(d_name, sizeof(d_name));
			
			SQLGetData( hStmt, 1, SQL_C_LONG, &d_id, 4, &dwLen);
			SQLGetData( hStmt, 2, SQL_C_CHAR, d_name, sizeof(d_name), &l_name);

			long flag = 1;
			CString sCode, sname; 
			sCode.Format("%04d", d_id);
			sname.Format("%s", d_name);
			long l_name = sname.GetLength();

			if(sCode.CompareNoCase("0000") == 0)
			{
				retCode = SQLFetch(hStmt);
			}
			else
			{
				rVal = DBRecordInsertWithData("cAccessGroup", 3,
					"C_Name", SQL_C_CHAR, SQL_VARCHAR, d_name, &l_name, 
					"C_Code", SQL_C_CHAR, SQL_VARCHAR, sCode, &dwLen,
					"L_Flag", SQL_C_LONG, SQL_INTEGER, &flag, &dwLen);
				
				rVal = DBRecordInsertWithData("iAccessGroup", 3,
					"C_Code", SQL_C_CHAR, SQL_VARCHAR, sCode, &dwLen,
					"C_AccessCode", SQL_C_CHAR, SQL_VARCHAR, sCode, &dwLen,
					"L_Type", SQL_C_LONG, SQL_INTEGER, &flag, &dwLen);

				retCode = SQLFetch(hStmt);
			}
		}
		if(rVal == 1)
		{
			sMsg.Format("> Converting AccessGroup OK!!");
			m_ctlLog.InsertString(-1, sMsg);
		}
	}
	SQLFreeStmt( hStmt, SQL_DROP );
	LeaveCriticalSection(&g_dbcs);
}