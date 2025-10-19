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

long _process;
UINT CopyThdFunc(LPVOID pParam);

BOOL ckTuser = TRUE;
BOOL ckTvisitor = TRUE;
// BOOL ckTgroup = TRUE;
BOOL ckTTerminal = TRUE;
BOOL ckTenter = TRUE;
BOOL ckOffice=TRUE;
BOOL ckPost=TRUE;
BOOL ckStaff=TRUE;
BOOL ckConfig=TRUE;
int _totalSCount;
int _totalFCount;

BOOL bEndFlag= FALSE;
extern System_Config	sc;


/////////////////////////////////////////////////////////////////////////////
// CConvertDBDlg dialog

CConvertDBDlg::CConvertDBDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CConvertDBDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CConvertDBDlg)
	m_bEnter = FALSE;
	m_bTerminal = FALSE;
	m_bVisitor = FALSE;
	m_bUser = FALSE;
	m_bOffice = FALSE;
	m_bPost = FALSE;
	m_bStaff = FALSE;
	m_bConfig = FALSE;
	//}}AFX_DATA_INIT
	// Note that LoadIcon does not require a subsequent DestroyIcon in Win32
	m_hIcon = AfxGetApp()->LoadIcon(IDR_MAINFRAME);
   m_bStartFlag = FALSE;
   m_bSkipFlag = FALSE;
}

void CConvertDBDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CConvertDBDlg)
	DDX_Control(pDX, IDC_LIST_LOG, m_ctlLog);
	DDX_Check(pDX, IDC_CK_ENTER, m_bEnter);
	DDX_Check(pDX, IDC_CK_TERMINAL, m_bTerminal);
	DDX_Check(pDX, IDC_CK_VISITOR, m_bVisitor);
	DDX_Check(pDX, IDC_CK_USER, m_bUser);
	DDX_Check(pDX, IDC_CK_OFFICE, m_bOffice);
	DDX_Check(pDX, IDC_CK_POST, m_bPost);
	DDX_Check(pDX, IDC_CK_STAFF, m_bStaff);
	DDX_Check(pDX, IDC_CK_CONFIG, m_bConfig);
	//}}AFX_DATA_MAP
}

BEGIN_MESSAGE_MAP(CConvertDBDlg, CDialog)
	//{{AFX_MSG_MAP(CConvertDBDlg)
	ON_WM_PAINT()
	ON_WM_QUERYDRAGICON()
	ON_BN_CLICKED(IDC_BT_END, OnBtnEnd)
	ON_WM_NCHITTEST()
	ON_BN_CLICKED(IDC_BT_START, OnBtnStart)
	ON_MESSAGE(WM_THREAD_REQUEST, OnThreadMessage)
	ON_WM_DESTROY()
	ON_BN_CLICKED(IDC_BT_SELECTALL, OnBtSelectall)
	ON_BN_CLICKED(IDC_BT_CANCELALL, OnBtCancelall)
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
      m_ctlLog.InsertString(-1, "> Source DB Connected.");
      nConnected++;
   }
   else
   {
      m_ctlLog.InsertString(-1, "> Source DB Disconnect.");
   }
        
   if(DBConnect_UNIS())  // UNIS ODBC 확인
   {
      m_ctlLog.InsertString(-1, "> Destination UNIS DB Connected.");
      nConnected++;
   }
   else
   {
      m_ctlLog.InsertString(-1, "> Destination UNIS DB Disconnect.");
   }

   if(nConnected == 2) GetDlgItem(IDC_BT_START)->EnableWindow(TRUE);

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

void CConvertDBDlg::OnBtnEnd() 
{
	bEndFlag = TRUE;

	DBDisConnect_Source();
 	DBDisConnect_Dest();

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
	UpdateData(TRUE);

	ckTuser = m_bUser;
	ckTvisitor = m_bVisitor	;
	ckTTerminal = m_bTerminal;
	ckTenter = m_bEnter;
	ckOffice=m_bOffice;
	ckPost=m_bPost;
	ckStaff=m_bStaff;
	ckConfig=m_bConfig;

	
	::EnableWindow(GetDlgItem(IDC_BT_START)->m_hWnd, FALSE);
	::EnableWindow(GetDlgItem(IDC_BT_END)->m_hWnd, TRUE);
	
	_totalSCount=0;
	_totalFCount=0;
	m_ctlLog.InsertString(-1, "Copy Unis Source to Destination Unis!");
	m_pThd = AfxBeginThread((AFX_THREADPROC)CopyThdFunc, this, THREAD_PRIORITY_NORMAL);	




	// TODO: Add your control notification handler code here
// 	if(!m_bStartFlag)
//    {
//       CString szText;
//       szText = "&Skip";
//       m_bStartFlag = TRUE;    
//       GetDlgItem(IDC_BT_START)->SetWindowText(szText);
//       ConvertTUser();
//       ConvertTTerminal();
//       ConvertTEnter();
// 
//       CString szMsg;
//       szMsg.Format("> Complete.");
//       m_ctlLog.InsertString(-1, szMsg);
//       m_bStartFlag = FALSE;
//       szText = "&Start";
//       GetDlgItem(IDC_BT_START)->SetWindowText(szText);
// 	  AfxMessageBox("Please reboot your PC to apply new value");
//    }
//    else
//    {
//       m_bSkipFlag = TRUE;
//    }
   
}

UINT CopyThdFunc(LPVOID pParam)
{
	CConvertDBDlg * pDlg;
	pDlg = (CConvertDBDlg *) pParam;

	if(ckTuser == TRUE)
	{
		_process = 0;
		CopyToEmployee(pDlg->m_hWnd);
	}
	if(ckTvisitor == TRUE)
	{
		_process = 1;
		CopyToVisitor(pDlg->m_hWnd);
	}
	if(ckTTerminal==TRUE)
	{
		_process = 2;
		CopyToTerminal(pDlg->m_hWnd);
	}
	if(ckTenter==TRUE)
	{
		_process = 3;
		CopyToEnter(pDlg->m_hWnd);
	}
	if(ckOffice)
	{
		_process = 4;
		CopyToOffice(pDlg->m_hWnd);
	}
	if(ckPost)
	{
		_process = 5;
		CopyToPost(pDlg->m_hWnd);
	}
	if(ckStaff)
	{
		_process = 6;
		CopyToStaff(pDlg->m_hWnd);
	}
	if(ckConfig)
	{
		_process = 7;
		CopyToConfig(pDlg->m_hWnd);
	}

	_process = 11;
	COPYINFO ci; ZeroMemory(&ci, sizeof COPYINFO);
	ci.nCount =_totalSCount;
	ci.fCount=_totalFCount;
 	::SendMessage(pDlg->m_hWnd, WM_THREAD_REQUEST, (WPARAM)&ci, (LPARAM)TM_COUNT);
// 	::SendMessage(hWnd, WM_THREAD_REQUEST, (WPARAM)&ci, (LPARAM)TM_COUNT);         

// 	COPYINFO ci; ZeroMemory(&ci, sizeof COPYINFO);
// 	::SendMessage(pDlg->m_hWnd, WM_THREAD_REQUEST, (WPARAM)0, (LPARAM)TM_COUNT);

	return 0;


}

LRESULT CConvertDBDlg::OnThreadMessage(WPARAM wParam, LPARAM lParam)
{        
	//szMsg.Format("> Converting tUser (%d / %d)", k+1, nCount);

	COPYINFO * pci = (COPYINFO*)wParam;
	CString strTemp;   

	switch(lParam)
	{
		case TM_COUNT:
		{
			CString msg;

			switch(_process)
			{
				case 0:
					msg.Format("tUser Table Copying... (insert:%d / dump:%d / UserID:%d)", pci->nCount, pci->fCount, pci->id);
					m_ctlLog.InsertString(-1, msg);
					break;
				case 1:
					msg.Format("tVisitor Table Copying... (insert:%d / dump:%d / UserID:%d)", pci->nCount, pci->fCount, pci->id);
					m_ctlLog.InsertString(-1, msg);
					break;
				case 2:
					msg.Format("tTerminal Table Copying... (insert:%d / dump:%d / TerminalID:%d)", pci->nCount, pci->fCount, pci->id);
					m_ctlLog.InsertString(-1, msg);
					break;
				case 3:
					msg.Format("tEnter Table Copying... (insert:%d / dump:%d)", pci->nCount, pci->fCount);
					m_ctlLog.InsertString(-1, msg);
					break;
				case 4:
					msg.Format("cOffice Table Copying... (insert:%d / dump:%d / OfficeCode:%d)", pci->nCount, pci->fCount, pci->id);
					m_ctlLog.InsertString(-1, msg);
					break;
				case 5:
					msg.Format("cPost Table Copying... (insert:%d / dump:%d / PostCode:%d)", pci->nCount, pci->fCount, pci->id);
					m_ctlLog.InsertString(-1, msg);
					break;
				case 6:
					msg.Format("cStaff Table Copying... (insert:%d / dump:%d / StaffCode:%d)", pci->nCount, pci->fCount, pci->id);
					m_ctlLog.InsertString(-1, msg);
					break;
				case 7:
					msg.Format("tConfig Table Updating... (update:%d / dump:%d)", pci->nCount, pci->fCount);
					m_ctlLog.InsertString(-1, msg);
					break;

				case 10:
					::EnableWindow(GetDlgItem(IDC_BT_START)->m_hWnd, TRUE);
					::EnableWindow(GetDlgItem(IDC_BT_END)->m_hWnd, TRUE);
					msg.Format("process is stoped (Total Success Count:%d, Total Fail Count:%d)", pci->nCount, pci->fCount);
					m_ctlLog.InsertString(-1, msg);
					break;
				case 11:				
					::EnableWindow(GetDlgItem(IDC_BT_START)->m_hWnd, TRUE);
					::EnableWindow(GetDlgItem(IDC_BT_END)->m_hWnd, TRUE);
					msg.Format("process is finished (Total Success Count:%d, Total Fail Count:%d)", pci->nCount, pci->fCount);
					m_ctlLog.InsertString(-1, msg);
					break;

// 				case 11:
// 					m_pThd = NULL;
// 					DBDisConnect_Source();
// 					DBDisConnect_Dest();
// 					m_ctlmsg.SetWindowText("process is finished.");
// 					::EnableWindow(GetDlgItem(IDC_COPY)->m_hWnd, TRUE);
// 					::EnableWindow(GetDlgItem(IDC_STOP)->m_hWnd, FALSE);
// 					
// 					strTemp = m_sFile;
// 					strTemp.Replace(".mdb", ".bak");
// 					BOOL bRet1, bRet2, bRet3;
// 					bRet1 = DeleteFile(strTemp);
// 					bRet2 = MoveFile(m_sFile, strTemp);
// 					bRet3 = MoveFile(m_dFile, m_sFile);
// 				case 7:
// 					m_pThd = NULL;
// 					DBDisConnect_Source();
// 					DBDisConnect_Dest();
// 					m_ctlmsg.SetWindowText("process is stoped.");
// 					::EnableWindow(GetDlgItem(IDC_COPY)->m_hWnd, TRUE);
// 					::EnableWindow(GetDlgItem(IDC_STOP)->m_hWnd, FALSE);
// 					break;
			}
			
			break;
		}
		case TM_SUBCOUNT:
		{
			CString msg;

			switch(_process)
			{
				case 0:
					break;
				case 1:
					break;
				case 2:
					msg.Format("iTerminalAdmin Table Copying... (insert:%d / dump:%d / TerminalID:%d)", pci->nCount, pci->fCount, pci->id);
					m_ctlLog.InsertString(-1, msg);
					break;
				case 3:
					break;
				case 4:
					break;
				case 5:
					break;
				case 6:
					break;
				case 7:
					break;
			}			
			break;
		}
	}

	int count;
	count = m_ctlLog.GetCount();
	m_ctlLog.SetCurSel(count-1);

	return 0;
}

void CopyToEmployee(HWND hWnd)
{
	// tUser
	long	d_id;						    long l_id;
	char	d_name[SIZE_USERNAME+1];		long l_name;
	char	d_regdate[SIZE_REGDATE+1];		long l_regdate;
	char	d_datelimit[SIZE_DATELIMIT+1];  long l_datelimit;
	char	d_idno[SIZE_IDNO+1];			long l_idno;
	char	d_pwd[SIZE_PWD+1];				long l_pwd;
	long	d_optdatelimit;					long l_optdatelimit;	
	long	d_accesstype;					long l_accesstype;
	long	d_identify2;					long l_identify2;
	long	d_verifylevel;					long l_verifylevel;
	char	d_accessgroup[5];				long l_accessgroup;
	long	d_type;							long l_type;
	// tEmploye  
   	char	d_office[SIZE_OFFICE+1];		long l_office;
	char	d_post[SIZE_POST+1];			long l_post;
	char	d_staff[SIZE_STAFF+1];			long l_staff;
	char	d_authority[SIZE_AUTHORITY+1];	long l_authority;
	char	d_work[SIZE_WORK+1];			long l_work;
	char	d_money[SIZE_MONEY+1];			long l_money;
	char	d_meal[SIZE_MEAL+1];			long l_meal;
	char	d_phone[SIZE_PHONE+1];			long l_phone;
	char	d_email[SIZE_EMAIL+1];			long l_email;
	char	d_address[SIZE_ADDRESS+1];		long l_address;
	// iUserCard
  	char	d_cardNum[SIZE_CARDNUM+1];		long l_cardNum; 	
	long	d_dataCheck;				    long l_dataCheck;
	// iUserFinger
	long	d_iswidechar;					long l_iswidechar;
	char	d_textfir[SIZE_FINGER];			long l_textfir;
	// iUserPictuer
	BYTE	d_picture[1024*7+8]={0,};			long l_picture = 0;



	COPYINFO ci; ZeroMemory(&ci, sizeof COPYINFO);

	RETCODE	retCode;
	BYTE*   pBuf;
	int     nCount = 0;
	BYTE	rVal;
	char	q[1024];
	HSTMT   hStmt;
	long    len;
   
	pBuf = (BYTE*)malloc(4);

	// Get ID List
	sprintf(q, "Select L_ID From tUser Where L_Type=0");
	EnterCriticalSection(&g_dbcs_UNIS_CUR);
	SQLAllocStmt(g_hdbc_UNIS_CUR, &hStmt);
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
	LeaveCriticalSection(&g_dbcs_UNIS_CUR);

//   MSG		msg;
//    CString szMsg;
//    szMsg.Format("> Begin tUser Table");
//    m_ctlLog.InsertString(-1, szMsg);
//    szMsg.Format("> Converting tUser (0 / %d)", nCount);
//    m_ctlLog.InsertString(-1, szMsg);
 
   for(int k = 0; k < nCount; k++)
   {
// 	   while (::PeekMessage(&msg, NULL, 0, 0, PM_REMOVE)) // 다른 메시지를 받을 경우 사용
// 	   {
// 			TranslateMessage(&msg);
// 			DispatchMessage(&msg);
// 	   }
	
	  if(bEndFlag) break;
      
      CopyMemory(&d_id, &pBuf[k*4], 4);   l_id=4;
      ZeroMemory(d_name, sizeof(d_name));
      ZeroMemory(d_regdate, sizeof(d_regdate));
      d_optdatelimit=0;
      ZeroMemory(d_datelimit, sizeof(d_datelimit));
      ZeroMemory(d_idno, sizeof(d_idno));
      d_accesstype=0;
      ZeroMemory(d_pwd, sizeof(d_pwd));
      d_identify2=0;
      d_verifylevel=0;
      d_type=0;
      ZeroMemory(d_accessgroup, sizeof(d_accessgroup));

	  ZeroMemory(d_office, sizeof(d_office));
	  ZeroMemory(d_post, sizeof(d_post));
	  ZeroMemory(d_staff, sizeof(d_staff));
	  ZeroMemory(d_authority, sizeof(d_authority));
	  ZeroMemory(d_work, sizeof(d_work));
	  ZeroMemory(d_money, sizeof(d_money));
	  ZeroMemory(d_meal, sizeof(d_meal));
	  ZeroMemory(d_phone, sizeof(d_phone));
	  ZeroMemory(d_email, sizeof(d_email));
	  ZeroMemory(d_address, sizeof(d_address));
	  
	  d_dataCheck=0; l_dataCheck=4;

	   //rVal = DBRecordGetWithDataFromCurUnis("tuser a left outer join temploye b  on a.L_ID=b.L_UID left outer join iusercard c on a.L_ID=c.L_UID left outer join iuserfinger d on a.L_ID=d.L_UID left outer join iuserpicture e on a.L_ID=e.L_UID ", d_id, 26,"a.L_ID=b.L_UID",
	   rVal = DBRecordGetWithDataFromCurUnis("(select * from ( select * from (select a.L_id, a.C_Name, a.C_RegDate, a.L_OptDateLimit, a.C_DateLimit, a.C_Unique, a.L_AccessType, a.C_Password, a.L_Identify, a.L_VerifyLevel, a.L_Type , a.C_AccessGroup, b.C_Office, b.C_Post, b.C_Staff, b.C_Authority, b.C_Work, b.C_Money, b.C_Meal, b.C_Phone, b.C_Email, b.C_Address from tuser a left outer join temploye b  on a.L_ID=b.L_UID ) aa left outer join iusercard c on aa.L_ID=c.L_UID ) bb left outer join iuserfinger d on bb.L_ID=d.L_UID) cc left outer join iuserpicture e on cc.L_ID=e.L_UID", d_id, 26,"",
		   "a.C_Name", SQL_C_CHAR, d_name, sizeof(d_name), &l_name,
		   "a.C_RegDate", SQL_C_CHAR, d_regdate, sizeof(d_regdate), &l_regdate,
		   "a.L_OptDateLimit", SQL_C_LONG, &d_optdatelimit, sizeof(d_optdatelimit), &l_optdatelimit,
		   "a.C_DateLimit", SQL_C_CHAR, d_datelimit, sizeof(d_datelimit), &l_datelimit,
		   "a.C_Unique", SQL_C_CHAR, d_idno, sizeof(d_idno), &l_idno,
		   "a.L_AccessType", SQL_C_LONG, &d_accesstype, sizeof(d_accesstype), &l_accesstype,
		   "a.C_Password", SQL_C_CHAR, d_pwd, sizeof(d_pwd), &l_pwd,
		   "a.L_Identify", SQL_C_LONG, &d_identify2, sizeof(d_identify2), &l_identify2,
		   "a.L_VerifyLevel", SQL_C_LONG, &d_verifylevel, sizeof(d_verifylevel), &l_verifylevel,
		   "a.L_Type", SQL_C_LONG, &d_type, sizeof(d_type), &l_type,
		   "a.C_AccessGroup", SQL_C_CHAR, d_accessgroup, sizeof(d_accessgroup), &l_accessgroup,
		   // tEmploye
		   "b.C_Office", SQL_C_CHAR, d_office, sizeof(d_office), &l_office,
		   "b.C_Post", SQL_C_CHAR, d_post, sizeof(d_post), &l_post,
		   "b.C_Staff", SQL_C_CHAR, d_staff, sizeof(d_staff), &l_staff,
		   "b.C_Authority", SQL_C_CHAR, d_authority, sizeof(d_authority), &l_authority,
		   "b.C_Work", SQL_C_CHAR, d_work, sizeof(d_work), &l_work,
		   "b.C_Money", SQL_C_CHAR, d_money, sizeof(d_money), &l_money,
		   "b.C_Meal", SQL_C_CHAR, d_meal, sizeof(d_meal), &l_meal,
		   "b.C_Phone", SQL_C_CHAR, d_phone, sizeof(d_phone), &l_phone,
		   "b.C_Email", SQL_C_CHAR, d_email, sizeof(d_email), &l_email,
		   "b.C_Address", SQL_C_CHAR, d_address, sizeof(d_address), &l_address,
		   // iUserCard
		   "c.C_CardNum", SQL_C_CHAR, d_cardNum, sizeof(d_cardNum), &l_cardNum,
		   "c.L_DataCheck", SQL_C_LONG, &d_dataCheck, sizeof(d_dataCheck), &l_dataCheck,
			// iUserFinger		   
		   "d.L_IsWideChar", SQL_C_LONG, &d_iswidechar, sizeof(d_iswidechar), &l_iswidechar,
		   "d.B_TextFIR", SQL_C_BINARY, d_textfir, sizeof(d_textfir), &l_textfir,
		   // iUserPictuer
			"e.B_Picture", SQL_C_BINARY, d_picture, sizeof(d_picture), &l_picture
		   );

	   if(rVal == 1) // Record Get OK
	   {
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
				"C_Office", SQL_C_CHAR, SQL_VARCHAR, d_office, &l_office,
				"C_Post", SQL_C_CHAR, SQL_VARCHAR, d_post, &l_post,
				"C_Staff", SQL_C_CHAR, SQL_VARCHAR, d_staff, &l_staff,
				"C_Authority", SQL_C_CHAR, SQL_CHAR, d_authority, &l_authority,
				"C_Work", SQL_C_CHAR, SQL_CHAR, d_work, &l_work,
				"C_Meal", SQL_C_CHAR, SQL_CHAR, d_meal, &l_meal,
				"C_Money", SQL_C_CHAR, SQL_CHAR, d_money, &l_money,
				"C_Phone", SQL_C_CHAR, SQL_VARCHAR, d_phone, &l_phone);

            // iUserCard Table
			if(l_cardNum > 0)
			{
				rVal = DBRecordInsertWithData("iUserCard", 2,
					 "L_UID", SQL_C_LONG, SQL_INTEGER, &d_id, &l_id,
					 "C_CardNum", SQL_C_CHAR, SQL_VARCHAR, d_cardNum, &l_cardNum,
					"L_DataCheck", SQL_C_LONG, SQL_INTEGER, d_dataCheck, &l_dataCheck);
			}
			// iUserFinger
			if(l_textfir > 0)
			{
				rVal = DBRecordInsertWithData("iUserFinger", 3,
			         "L_UID", SQL_C_LONG, SQL_INTEGER, &d_id, &l_id,
				      "L_IsWideChar", SQL_C_LONG, SQL_INTEGER, &d_iswidechar, &l_iswidechar,
				      "B_TextFIR", SQL_C_BINARY, SQL_LONGVARBINARY, d_textfir, &l_textfir); 			
			}			
			// iUserPicture
			if(l_picture > 0)
			{
// 				l_picture -= 4;
// 				BYTE d_NewFace[1024*7+8]={0,};
// 				long l_NewFace = 0;
// 				memcpy(d_NewFace, "JPG", 3); l_NewFace += 4;
// 				memcpy(&d_NewFace[4], &l_picture, 4); l_NewFace += 4;
// 				memcpy(&d_NewFace[8], &d_picture[4], l_picture); l_NewFace += l_picture;

				rVal = DBRecordInsertWithData("iUserPicture", 2,
					 "L_UID", SQL_C_LONG, SQL_INTEGER, &d_id, &l_id,
					 "B_PICTURE", SQL_C_BINARY, SQL_LONGVARBINARY, d_picture, &l_picture);
			}
			ci.id=d_id;
			if(rVal == 1) // Record Set OK
			{
				ci.nCount ++;
				_totalSCount++;
			}
			else
			{
				ci.fCount ++;		
				_totalFCount++;
			}
			::SendMessage(hWnd, WM_THREAD_REQUEST, (WPARAM)&ci, (LPARAM)TM_COUNT);         
      }
   }   
   delete pBuf;
}

void CopyToVisitor(HWND hWnd)
{
	// tUser
	long	d_id;						    long l_id;
	char	d_name[SIZE_USERNAME+1];		long l_name;
	char	d_regdate[SIZE_REGDATE+1];		long l_regdate;
	char	d_datelimit[SIZE_DATELIMIT+1];  long l_datelimit;
	char	d_idno[SIZE_IDNO+1];			long l_idno;
	char	d_pwd[SIZE_PWD+1];				long l_pwd;
	long	d_optdatelimit;					long l_optdatelimit;	
	long	d_accesstype;					long l_accesstype;
	long	d_identify2;					long l_identify2;
	long	d_verifylevel;					long l_verifylevel;
	char	d_accessgroup[5];				long l_accessgroup;
	long	d_type;							long l_type;
   
	// tVisitor  
   	char	d_office[SIZE_OFFICE+1];		long l_office;
	char	d_post[SIZE_POST+1];			long l_post;
 	char	d_target[SIZE_OFFICE+1];		long l_target;
	char	d_goal[SIZE_REMARK+1];			long l_goal;
	char	d_company[SIZE_POST+1];			long l_company;
	char	d_info[SIZE_REMARK+1];			long l_info;
	char	d_phone[SIZE_PHONE+1];			long l_phone;
	char	d_email[SIZE_EMAIL+1];			long l_email;
	char	d_address[SIZE_ADDRESS+1];		long l_address;
	// iUserCard
  	char	d_cardNum[SIZE_CARDNUM+1];		long l_cardNum; 	
	long	d_dataCheck;				    long l_dataCheck;
	// iUserFinger
	long	d_iswidechar;					long l_iswidechar;
	char	d_textfir[SIZE_FINGER];			long l_textfir;
	// iUserPictuer
	BYTE d_NewFace[1024*7+8]={0,};			long l_NewFace = 0;

	COPYINFO ci; ZeroMemory(&ci, sizeof COPYINFO);

	RETCODE	retCode;
	BYTE*   pBuf;
	int     nCount = 0;
	BYTE	rVal;
	char	q[1024];
	HSTMT   hStmt;
	long    len;
   
	pBuf = (BYTE*)malloc(4);

	// Get ID List
	sprintf(q, "Select L_ID From tUser Where L_Type=1"); // 방문객 조회
	EnterCriticalSection(&g_dbcs_UNIS_CUR);
	SQLAllocStmt(g_hdbc_UNIS_CUR, &hStmt);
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
	LeaveCriticalSection(&g_dbcs_UNIS_CUR);
 
   for(int k = 0; k < nCount; k++)
   {
      if(bEndFlag) break;

      CopyMemory(&d_id, &pBuf[k*4], 4);   l_id=4;
      ZeroMemory(d_name, sizeof(d_name));
      ZeroMemory(d_regdate, sizeof(d_regdate));
      d_optdatelimit=0;
      ZeroMemory(d_datelimit, sizeof(d_datelimit));
      ZeroMemory(d_idno, sizeof(d_idno));
      d_accesstype=0;
      ZeroMemory(d_pwd, sizeof(d_pwd));
      d_identify2=0;
      d_verifylevel=0;
      d_type=0;
      ZeroMemory(d_accessgroup, sizeof(d_accessgroup));

	  ZeroMemory(d_office, sizeof(d_office));
	  ZeroMemory(d_post, sizeof(d_post));
	  ZeroMemory(d_target, sizeof(d_target));
	  ZeroMemory(d_goal, sizeof(d_goal));
	  ZeroMemory(d_company, sizeof(d_company));
	  ZeroMemory(d_info, sizeof(d_info));
	  ZeroMemory(d_phone, sizeof(d_phone));
	  ZeroMemory(d_email, sizeof(d_email));
	  ZeroMemory(d_address, sizeof(d_address));
	 
	  d_dataCheck=0; l_dataCheck=4;

	   rVal = DBRecordGetWithDataFromCurUnis("(select * from (select * from (select * from tuser a left outer join tvisitor b  on a.L_ID=b.L_UID) aa left outer join iusercard c on aa.L_ID=c.L_UID ) bb left outer join iuserfinger d on bb.L_ID=d.L_UID ) cc left outer join iuserpicture e on cc.L_ID=e.L_UID ", d_id, 25,"",
		   "a.C_Name", SQL_C_CHAR, d_name, sizeof(d_name), &l_name,
		   "a.C_RegDate", SQL_C_CHAR, d_regdate, sizeof(d_regdate), &l_regdate,
		   "a.L_OptDateLimit", SQL_C_LONG, &d_optdatelimit, sizeof(d_optdatelimit), &l_optdatelimit,
		   "a.C_DateLimit", SQL_C_CHAR, d_datelimit, sizeof(d_datelimit), &l_datelimit,
		   "a.C_Unique", SQL_C_CHAR, d_idno, sizeof(d_idno), &l_idno,
		   "a.L_AccessType", SQL_C_LONG, &d_accesstype, sizeof(d_accesstype), &l_accesstype,
		   "a.C_Password", SQL_C_CHAR, d_pwd, sizeof(d_pwd), &l_pwd,
		   "a.L_Identify", SQL_C_LONG, &d_identify2, sizeof(d_identify2), &l_identify2,
		   "a.L_VerifyLevel", SQL_C_LONG, &d_verifylevel, sizeof(d_verifylevel), &l_verifylevel,
		   "a.L_Type", SQL_C_LONG, &d_type, sizeof(d_type), &l_type,
		   "a.C_AccessGroup", SQL_C_CHAR, d_accessgroup, sizeof(d_accessgroup), &l_accessgroup,
		   // tVisitor
		   "b.C_Office", SQL_C_CHAR, d_office, sizeof(d_office), &l_office,
		   "b.C_Post", SQL_C_CHAR, d_post, sizeof(d_post), &l_post,
		   "b.C_Target", SQL_C_CHAR, d_target, sizeof(d_target), &l_target,
		   "b.C_Goal", SQL_C_CHAR, d_goal, sizeof(d_goal), &l_goal,
		   "b.C_Company", SQL_C_CHAR, d_company, sizeof(d_company), &l_company,
		   "b.C_Info", SQL_C_CHAR, d_info, sizeof(d_info), &l_info,		   
		   "b.C_Phone", SQL_C_CHAR, d_phone, sizeof(d_phone), &l_phone,
		   "b.C_Email", SQL_C_CHAR, d_email, sizeof(d_email), &l_email,
		   "b.C_Address", SQL_C_CHAR, d_address, sizeof(d_address), &l_address,
   		   // iUserCard
		   "c.C_CardNum", SQL_C_CHAR, d_cardNum, sizeof(d_cardNum), &l_cardNum,
		   "c.L_DataCheck", SQL_C_LONG, &d_dataCheck, sizeof(d_dataCheck), &l_dataCheck,
			// iUserFinger		   
		   "d.L_IsWideChar", SQL_C_LONG, &d_iswidechar, sizeof(d_iswidechar), &l_iswidechar,
		   "d.B_TextFIR", SQL_C_BINARY, d_textfir, sizeof(d_textfir), &l_textfir,
		   // iUserPictuer
		   "e.B_Picture", SQL_C_BINARY, d_NewFace, sizeof(d_NewFace), &l_NewFace

		   );

	   if(rVal == 1) // Record Get OK
	   {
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
	
   		   rVal = DBRecordInsertWithData("tVisitor", 10,
				"L_UID", SQL_C_LONG, SQL_INTEGER, &d_id, &l_id,
				"C_Office", SQL_C_CHAR, SQL_VARCHAR, d_office, &l_office,
				"C_Post", SQL_C_CHAR, SQL_VARCHAR, d_post, &l_post,
				"C_Target", SQL_C_CHAR, SQL_VARCHAR, d_target, &l_target,
				"C_Goal", SQL_C_CHAR, SQL_VARCHAR, d_goal, &l_goal,
				"C_Company", SQL_C_CHAR, SQL_VARCHAR, d_company, &l_company,
				"C_Info", SQL_C_CHAR, SQL_VARCHAR, d_info, &l_info,
				"C_Email", SQL_C_CHAR, SQL_VARCHAR, d_email, &l_email,
				"C_Address", SQL_C_CHAR, SQL_VARCHAR, d_phone, &l_address,
				"C_Phone", SQL_C_CHAR, SQL_VARCHAR, d_phone, &l_phone);
	
		     // iUserCard Table
			 if(l_cardNum > 0)
			 {
				rVal = DBRecordInsertWithData("iUserCard", 2,
					 "L_UID", SQL_C_LONG, SQL_INTEGER, &d_id, &l_id,
					 "C_CardNum", SQL_C_CHAR, SQL_VARCHAR, d_cardNum, &l_cardNum,
					"L_DataCheck", SQL_C_LONG, SQL_INTEGER, d_dataCheck, &l_dataCheck);
			 }
			 // iUserFinger
			 if(l_textfir > 0)
			 {rVal = DBRecordInsertWithData("iUserFinger", 3,
			         "L_UID", SQL_C_LONG, SQL_INTEGER, &d_id, &l_id,
				      "L_IsWideChar", SQL_C_LONG, SQL_INTEGER, &d_iswidechar, &l_iswidechar,
				      "B_TextFIR", SQL_C_BINARY, SQL_LONGVARBINARY, d_textfir, &l_textfir);
			 }
			 // iUserPicture
			 if(l_NewFace > 0)
			 {
				 rVal = DBRecordInsertWithData("iUserPicture", 2,
					"L_UID", SQL_C_LONG, SQL_INTEGER, &d_id, &l_id,
					"B_Picture", SQL_C_BINARY, SQL_LONGVARBINARY, d_NewFace, &l_NewFace);
			 }
			 ci.id=d_id;
		   if(rVal == 1) // Record Set OK
		   {
			   ci.nCount ++;
			   _totalSCount++;
		   }
			else
			{
				ci.fCount ++;	
				_totalFCount++;
			}
			::SendMessage(hWnd, WM_THREAD_REQUEST, (WPARAM)&ci, (LPARAM)TM_COUNT);         
      }
   } 

   delete pBuf;
}

void CopyToTerminal(HWND hWnd)
{
	char	   q[1024];
    HSTMT    hStmt;
	RETCODE	retCode;
	SDWORD   dwLen = 4;
//     int      nData = 0;
//     int      nCount = 0;
//     int      nTotal = 0; 
    
	long	d_tid;							long l_tid;	    
	long	d_uid;							long l_uid;	    
	char	d_name[SIZE_GROUPNAME+1];		long l_name;
	char    d_regdate[SIZE_REGDATE+1];		long l_regdate;
	char    d_place[SIZE_PLACE+1];			long l_place;	
	char    d_remark[SIZE_REMARK+1];		long l_remark;
	long	d_fnWork;						long l_fnWork;
	long	d_fnMeal;						long l_fnMeal;
	long	d_fnSchool;						long l_fnSchool;
	long	d_passback;						long l_passback;
	char	d_office[SIZE_OFFICE+1];		long l_office;
	char    d_areaIn[SIZE_AREA+1];			long l_areaIn;
	char    d_areaOut[SIZE_AREA+1];			long l_areaOut;	
   
    BYTE	   rVal;
//     int      nIndex;
   	COPYINFO ci; ZeroMemory(&ci, sizeof COPYINFO);

    EnterCriticalSection(&g_dbcs_UNIS_CUR);
	SQLAllocStmt(g_hdbc_UNIS_CUR, &hStmt);

   // 전체갯수
//    sprintf(q, "select count(*) from tTerminal");
//    retCode = SQLExecDirect(hStmt, (UCHAR*)q, SQL_NTS);
// 	retCode = SQLFetch(hStmt);
//    SQLGetData( hStmt, 1, SQL_C_LONG, &nTotal, 4, &dwLen);
//    SQLFreeStmt( hStmt, SQL_CLOSE );

   sprintf(q, "Select L_ID, C_Name, C_RegDate, C_Place, C_Remark, L_FnWork, L_FnMeal, L_FnSchool, L_Passback, C_Office, C_AreaIn, C_AreaOut From tTerminal");
   retCode = SQLExecDirect(hStmt, (UCHAR*)q, SQL_NTS);

   if( retCode == SQL_SUCCESS || retCode == SQL_SUCCESS_WITH_INFO)
	{
		retCode = SQLFetch(hStmt);
		while(retCode == SQL_SUCCESS || retCode == SQL_SUCCESS_WITH_INFO)
		{			
			 if(bEndFlag) break;
         
			ZeroMemory(d_name, sizeof(d_name));
			ZeroMemory(d_regdate, sizeof(d_regdate));
			ZeroMemory(d_place, sizeof(d_place));
			ZeroMemory(d_remark, sizeof(d_remark));
			ZeroMemory(d_office, sizeof(d_office));
			ZeroMemory(d_areaIn, sizeof(d_areaIn));
			ZeroMemory(d_areaOut, sizeof(d_areaOut));
			
			SQLGetData( hStmt, 1, SQL_C_LONG, &d_tid, sizeof(d_tid), &l_tid);
            SQLGetData( hStmt, 2, SQL_C_CHAR, d_name, sizeof(d_name), &l_name);
			SQLGetData( hStmt, 3, SQL_C_CHAR, d_regdate, sizeof(d_regdate), &l_regdate);
			SQLGetData( hStmt, 4, SQL_C_CHAR, d_place, sizeof(d_place), &l_place);
			SQLGetData( hStmt, 5, SQL_C_CHAR, d_remark, sizeof(d_remark), &l_remark);
			SQLGetData( hStmt, 6, SQL_C_LONG, &d_fnWork, sizeof(d_fnWork), &l_fnWork);
			SQLGetData( hStmt, 7, SQL_C_LONG, &d_fnMeal, sizeof(d_fnMeal), &l_fnMeal);
			SQLGetData( hStmt, 8, SQL_C_LONG, &d_fnSchool, sizeof(d_fnSchool), &l_fnSchool);
			SQLGetData( hStmt, 9, SQL_C_LONG, &d_passback, sizeof(d_passback), &l_passback);
			SQLGetData( hStmt, 10, SQL_C_CHAR, d_office, sizeof(d_office), &l_office);
			SQLGetData( hStmt, 11, SQL_C_CHAR, d_areaIn, sizeof(d_areaIn), &l_areaIn);
			SQLGetData( hStmt, 12, SQL_C_CHAR, d_areaOut, sizeof(d_areaOut), &l_areaOut);

			if(l_tid <0) l_tid=0;				
			if(l_name<0) l_name=0;
			if(l_regdate<0) l_regdate=0;
			if(l_place<0) l_place=0;
			if(l_remark<0) l_remark=0;
			if(l_fnWork<0) l_fnWork=0;
			if(l_fnMeal<0) l_fnMeal=0;
			if(l_fnSchool<0) l_fnSchool=0;
			if(l_passback<0) l_passback=0;
			if(l_office<0) l_office=0;
			if(l_areaIn<0) l_areaIn=0;
			if(l_areaOut<0) l_areaOut=0;
			
			rVal = DBRecordInsertWithData("tTerminal", 12,
					"L_Id", SQL_C_LONG, SQL_INTEGER, &d_tid, &l_tid, 
					"C_Name", SQL_C_CHAR, SQL_VARCHAR, d_name, &l_name,
					"C_RegDate", SQL_C_CHAR, SQL_CHAR, d_regdate, &l_regdate,
					"C_Place", SQL_C_CHAR, SQL_VARCHAR, d_place, &l_place,
					"C_Remark", SQL_C_CHAR, SQL_VARCHAR, d_remark, &l_remark,
					"L_FnWork", SQL_C_LONG, SQL_INTEGER, &d_fnWork, &l_fnWork,
					"L_FnMeal", SQL_C_LONG, SQL_INTEGER, &d_fnMeal, &l_fnMeal,
					"L_FnSchool", SQL_C_LONG, SQL_INTEGER, &d_fnSchool, &l_fnSchool,
					"L_passback", SQL_C_LONG, SQL_INTEGER, &d_passback, &l_passback,
					"C_Office", SQL_C_CHAR, SQL_CHAR, d_office, &l_office,
					"C_AreaIn", SQL_C_CHAR, SQL_CHAR, d_areaIn, &l_areaIn,
					"C_AreaOut", SQL_C_CHAR, SQL_CHAR,d_areaOut, &l_areaOut);    

			ci.id=d_tid;
			if(rVal == 1) // Record Set OK
			{
				ci.nCount ++;
				_totalSCount++;
			}
			else
			{
				ci.fCount ++;		
				_totalFCount++;
			}
				::SendMessage(hWnd, WM_THREAD_REQUEST, (WPARAM)&ci, (LPARAM)TM_COUNT);         

			retCode = SQLFetch(hStmt);
		}
	}
	SQLFreeStmt( hStmt, SQL_DROP );

	SQLAllocStmt(g_hdbc_UNIS_CUR, &hStmt);
   ZeroMemory(q,1024);
   ZeroMemory(&ci, sizeof COPYINFO);
   sprintf(q, "Select L_TID, L_UID From iTerminalAdmin");
   retCode = SQLExecDirect(hStmt, (UCHAR*)q, SQL_NTS);

   if( retCode == SQL_SUCCESS || retCode == SQL_SUCCESS_WITH_INFO)
	{
		retCode = SQLFetch(hStmt);
		while(retCode == SQL_SUCCESS || retCode == SQL_SUCCESS_WITH_INFO)
		{			
			 if(bEndFlag) break;       
			
			SQLGetData( hStmt, 1, SQL_C_LONG, &d_tid, sizeof(d_tid), &l_tid);
            SQLGetData( hStmt, 2, SQL_C_LONG, &d_uid, sizeof(d_uid), &l_uid);
			
			if(l_tid < 0) l_tid=0;
			if(l_uid < 0) l_uid = 0;

			rVal = DBRecordInsertWithData("iTerminalAdmin", 2,
					"L_TId", SQL_C_LONG, SQL_INTEGER, &d_tid, &l_tid, 
					"L_UId", SQL_C_LONG, SQL_INTEGER, &d_uid, &l_uid);    

			ci.id=d_tid;
			if(rVal == 1) // Record Set OK
			{
				ci.nCount ++;
				_totalSCount++;
			}
			else
			{
				ci.fCount ++;		
				_totalFCount++;
			}
				::SendMessage(hWnd, WM_THREAD_REQUEST, (WPARAM)&ci, (LPARAM)TM_SUBCOUNT);         

			retCode = SQLFetch(hStmt);
		}
	}
	SQLFreeStmt( hStmt, SQL_DROP );
	LeaveCriticalSection(&g_dbcs_UNIS_CUR);
}

void CopyToEnter(HWND hWnd)
{
	char		q[1024];
	HSTMT	    hStmt;
	RETCODE		retCode;

	SDWORD		dwLen;
	int			tid, uid;
	char		d_date[9];						long l_date;
	char		d_time[7];                      long l_time;
	char		d_name[SIZE_USERNAME+1];        long l_name;
	char		d_unique[SIZE_DST_UNIQUEID+1];  long l_unique;
   	char		d_office[SIZE_OFFICE+1];		long l_office;
	char		d_post[SIZE_POST+1];			long l_post;
  	char		d_cardNum[SIZE_CARDNUM+1];		long l_cardNum; 	
	long		d_userType;						long l_userType;
	long		d_mode;							long l_mode;
	long		d_matchingType;				    long l_matchingType;
	long		d_result;						long l_result;
	long		d_isPicture;				    long l_isPicture;
	char		d_property[LEN_PARAM3+1];		long l_property; 	
	long		d_etc;							long l_etc;
   
	BYTE		rVal;
   	COPYINFO ci; ZeroMemory(&ci, sizeof COPYINFO);

	EnterCriticalSection(&g_dbcs_UNIS_CUR);
	SQLAllocStmt(g_hdbc_UNIS_CUR, &hStmt);

	sprintf(q, "select C_Date, C_Time, L_TID, L_UID, C_Name, C_Unique, C_Office, C_Post, C_Card, L_UserType, L_Mode, L_MatchingType, L_Result, L_IsPicture, C_Property, L_Etc from tenter");
	retCode = SQLExecDirect(hStmt, (UCHAR*)q, SQL_NTS);

	if( retCode == SQL_SUCCESS || retCode == SQL_SUCCESS_WITH_INFO)
	{
		retCode = SQLFetch(hStmt);
		while(retCode == SQL_SUCCESS || retCode == SQL_SUCCESS_WITH_INFO)
		{	
			if(bEndFlag) break;

			ZeroMemory(d_date, sizeof(d_date));
			ZeroMemory(d_time, sizeof(d_time));
			ZeroMemory(d_name, sizeof(d_name));
			ZeroMemory(d_unique, sizeof(d_unique));
			ZeroMemory(d_office, sizeof(d_office));
			ZeroMemory(d_post, sizeof(d_post));
			ZeroMemory(d_cardNum, sizeof(d_cardNum));
			ZeroMemory(d_property, sizeof(d_property));			

			SQLGetData( hStmt, 1, SQL_C_CHAR, d_date, sizeof(d_date), &l_date );
			SQLGetData( hStmt, 2, SQL_C_CHAR, d_time, sizeof(d_time), &l_time );
			SQLGetData( hStmt, 3, SQL_C_LONG, &tid, 4, &dwLen);
			SQLGetData( hStmt, 4, SQL_C_LONG, &uid, 4, &dwLen);
			SQLGetData( hStmt, 5, SQL_C_CHAR, d_name, sizeof(d_name), &l_name);
			SQLGetData( hStmt, 6, SQL_C_CHAR, d_unique, sizeof(d_unique), &l_unique);
			SQLGetData( hStmt, 7, SQL_C_CHAR, d_office,sizeof(d_office), &l_office);
			SQLGetData( hStmt, 8, SQL_C_CHAR, d_post,sizeof(d_post), &l_post);
			SQLGetData( hStmt, 9, SQL_C_CHAR, d_cardNum, sizeof(d_cardNum), &l_cardNum);
			SQLGetData( hStmt, 10, SQL_C_LONG, &d_userType, sizeof(d_userType), &l_userType);
			SQLGetData( hStmt, 11, SQL_C_LONG, &d_mode, sizeof(d_mode), &l_mode);
			SQLGetData( hStmt, 12, SQL_C_LONG, &d_matchingType, sizeof(d_matchingType), &l_matchingType);
			SQLGetData( hStmt, 13, SQL_C_LONG, &d_result, sizeof(d_result), &l_result);
			SQLGetData( hStmt, 14, SQL_C_LONG, &d_isPicture, sizeof(d_isPicture), &l_isPicture);
// 			SQLGetData( hStmt, 15, SQL_C_CHAR, d_property, sizeof(d_property), &l_property);
// 			SQLGetData( hStmt, 16, SQL_C_LONG, &d_etc, sizeof(d_etc), &l_etc);
			//

			if(l_date < 0) l_date=0;
			if(l_time < 0) l_time=0;
			if(l_name < 0) l_name=0;
			if(l_unique < 0) l_unique=0;
			if(l_office < 0) l_office=0;
			if(l_post < 0) l_post=0;
			if(l_cardNum < 0) l_cardNum=0;
			if(l_userType < 0) l_userType=0;
			if(l_mode < 0) l_mode=0;
			if(l_matchingType < 0) l_matchingType=0;
			if(l_result < 0) l_result=0;
			if(l_isPicture < 0) l_isPicture=0;

			dwLen = 4;
			
			rVal = DBRecordInsertWithData("tEnter", 14,
					"C_Date", SQL_C_CHAR, SQL_CHAR, d_date, &l_date,
					"C_Time", SQL_C_CHAR, SQL_CHAR, d_time, &l_time,
					"L_TID", SQL_C_LONG, SQL_INTEGER, &tid, &dwLen,
					"L_UID", SQL_C_LONG, SQL_INTEGER, &uid, &dwLen,
					"C_Name", SQL_C_CHAR, SQL_VARCHAR, d_name, &l_name,
					"C_Unique", SQL_C_CHAR, SQL_VARCHAR, d_unique, &l_unique,
					"C_Office", SQL_C_CHAR, SQL_VARCHAR, d_office, &l_office,
					"C_Post", SQL_C_CHAR, SQL_VARCHAR, d_post, &l_post,
					"C_Card", SQL_C_CHAR, SQL_VARCHAR, d_cardNum, &l_cardNum,
					"L_UserType", SQL_C_LONG, SQL_INTEGER, &d_userType, &l_userType,
					"L_Mode", SQL_C_LONG, SQL_INTEGER, &d_mode, &l_mode,
					"L_MatchingType", SQL_C_LONG, SQL_INTEGER, &d_matchingType, &l_matchingType,
					"L_RESULT", SQL_C_LONG, SQL_INTEGER, &d_result, &l_result,
					"L_ISPICTURE", SQL_C_LONG, SQL_INTEGER, &d_isPicture, &l_isPicture);
// 					"C_PROPERTY", SQL_C_CHAR, SQL_VARCHAR, d_property, &l_property,
// 					"L_ETC", SQL_C_LONG, SQL_INTEGER, &d_etc, &d_etc);

			if(rVal == 1) // Record Set OK
			{
				ci.nCount ++;
				_totalSCount++;
			}
			else
			{
				ci.fCount ++;		
				_totalFCount++;
			}
				::SendMessage(hWnd, WM_THREAD_REQUEST, (WPARAM)&ci, (LPARAM)TM_COUNT);         

			retCode = SQLFetch(hStmt);
		}
	}
	SQLFreeStmt( hStmt, SQL_DROP );
	LeaveCriticalSection(&g_dbcs_UNIS_CUR);
}

void CopyToOffice(HWND hWnd)
{
	char		q[1024];
	HSTMT	    hStmt;
	RETCODE		retCode;

	char		d_code[SIZE_CODE+1];		long l_code;
	char		d_name[SIZE_CODE+1];        long l_name;
   
	BYTE		rVal;
   	COPYINFO ci; ZeroMemory(&ci, sizeof COPYINFO);

	EnterCriticalSection(&g_dbcs_UNIS_CUR);
	SQLAllocStmt(g_hdbc_UNIS_CUR, &hStmt);

	sprintf(q, "select C_Code, C_Name from cOffice where c_code<>'****'");
	retCode = SQLExecDirect(hStmt, (UCHAR*)q, SQL_NTS);

	if( retCode == SQL_SUCCESS || retCode == SQL_SUCCESS_WITH_INFO)
	{
		retCode = SQLFetch(hStmt);
		while(retCode == SQL_SUCCESS || retCode == SQL_SUCCESS_WITH_INFO)
		{	
			if(bEndFlag) break;

			ZeroMemory(d_code, sizeof(d_code));
			ZeroMemory(d_name, sizeof(d_name));

			SQLGetData( hStmt, 1, SQL_C_CHAR, d_code, sizeof(d_code), &l_code );
			SQLGetData( hStmt, 2, SQL_C_CHAR, d_name, sizeof(d_name), &l_name );

			if(l_code < 0) l_code=0;
			if(l_name < 0) l_name=0;
			
			rVal = DBRecordInsertWithData("cOffice", 2,
					"C_Code", SQL_C_CHAR, SQL_CHAR, d_code, &l_code,
					"C_Name", SQL_C_CHAR, SQL_CHAR, d_name, &l_name);

			ci.id=atoi(d_code);
			if(rVal == 1) // Record Set OK
			{
				ci.nCount ++;
				_totalSCount++;
			}
			else
			{
				ci.fCount ++;		
				_totalFCount++;
			}
				::SendMessage(hWnd, WM_THREAD_REQUEST, (WPARAM)&ci, (LPARAM)TM_COUNT);         

			retCode = SQLFetch(hStmt);
		}
	}
	SQLFreeStmt( hStmt, SQL_DROP );
	LeaveCriticalSection(&g_dbcs_UNIS_CUR);
}

void CopyToPost(HWND hWnd)
{
	char		q[1024];
	HSTMT	    hStmt;
	RETCODE		retCode;

	char		d_code[SIZE_CODE+1];		long l_code;
	char		d_name[SIZE_CODE+1];        long l_name;
   
	BYTE		rVal;
   	COPYINFO ci; ZeroMemory(&ci, sizeof COPYINFO);

	EnterCriticalSection(&g_dbcs_UNIS_CUR);
	SQLAllocStmt(g_hdbc_UNIS_CUR, &hStmt);

	sprintf(q, "select C_Code, C_Name from cPost where c_code<>'****'");
	retCode = SQLExecDirect(hStmt, (UCHAR*)q, SQL_NTS);

	if( retCode == SQL_SUCCESS || retCode == SQL_SUCCESS_WITH_INFO)
	{
		retCode = SQLFetch(hStmt);
		while(retCode == SQL_SUCCESS || retCode == SQL_SUCCESS_WITH_INFO)
		{	
			if(bEndFlag) break;

			ZeroMemory(d_code, sizeof(d_code));
			ZeroMemory(d_name, sizeof(d_name));

			SQLGetData( hStmt, 1, SQL_C_CHAR, d_code, sizeof(d_code), &l_code );
			SQLGetData( hStmt, 2, SQL_C_CHAR, d_name, sizeof(d_name), &l_name );

			if(l_code < 0) l_code=0;
			if(l_name < 0) l_name=0;
			
			rVal = DBRecordInsertWithData("cPost", 2,
					"C_Code", SQL_C_CHAR, SQL_CHAR, d_code, &l_code,
					"C_Name", SQL_C_CHAR, SQL_CHAR, d_name, &l_name);

			ci.id=atoi(d_code);
			if(rVal == 1) // Record Set OK
			{
				ci.nCount ++;
				_totalSCount++;
			}
			else
			{
				ci.fCount ++;	
				_totalFCount++;
			}
				::SendMessage(hWnd, WM_THREAD_REQUEST, (WPARAM)&ci, (LPARAM)TM_COUNT);         

			retCode = SQLFetch(hStmt);
		}
	}
	SQLFreeStmt( hStmt, SQL_DROP );
	LeaveCriticalSection(&g_dbcs_UNIS_CUR);
}

void CopyToStaff(HWND hWnd)
{
	char		q[1024];
	HSTMT	    hStmt;
	RETCODE		retCode;

	char		d_code[SIZE_CODE+1];		long l_code;
	char		d_name[SIZE_CODE+1];        long l_name;
   
	BYTE		rVal;
   	COPYINFO ci; ZeroMemory(&ci, sizeof COPYINFO);

	EnterCriticalSection(&g_dbcs_UNIS_CUR);
	SQLAllocStmt(g_hdbc_UNIS_CUR, &hStmt);

	sprintf(q, "select C_Code, C_Name from cStaff where c_code<>'****'");
	retCode = SQLExecDirect(hStmt, (UCHAR*)q, SQL_NTS);

	if( retCode == SQL_SUCCESS || retCode == SQL_SUCCESS_WITH_INFO)
	{
		retCode = SQLFetch(hStmt);
		while(retCode == SQL_SUCCESS || retCode == SQL_SUCCESS_WITH_INFO)
		{	
			if(bEndFlag) break;

			ZeroMemory(d_code, sizeof(d_code));
			ZeroMemory(d_name, sizeof(d_name));

			SQLGetData( hStmt, 1, SQL_C_CHAR, d_code, sizeof(d_code), &l_code );
			SQLGetData( hStmt, 2, SQL_C_CHAR, d_name, sizeof(d_name), &l_name );

			if(l_code < 0) l_code=0;
			if(l_name < 0) l_name=0;
			
			rVal = DBRecordInsertWithData("cStaff", 2,
					"C_Code", SQL_C_CHAR, SQL_CHAR, d_code, &l_code,
					"C_Name", SQL_C_CHAR, SQL_CHAR, d_name, &l_name);

			ci.id=atoi(d_code);
			if(rVal == 1) // Record Set OK
			{
				ci.nCount ++;
				_totalSCount++;
			}
			else 
			{
				ci.fCount ++;		
				_totalFCount++;
			}
				::SendMessage(hWnd, WM_THREAD_REQUEST, (WPARAM)&ci, (LPARAM)TM_COUNT);         

			retCode = SQLFetch(hStmt);
		}
	}
	SQLFreeStmt( hStmt, SQL_DROP );
	LeaveCriticalSection(&g_dbcs_UNIS_CUR);
}

void CopyToConfig(HWND hWnd)
{
	char		q[1024];
	HSTMT	    hStmt;
	RETCODE		retCode;
	
	char		d_masterPWD[SIZE_CODE+1];   long l_masterPWD;
	long		d_uniqueType;				long l_uniqueType;
	long		d_autoDown;					long l_autoDown;
	char		d_downTime[4+1];			long l_downTime;
	long		d_autoUp;					long l_autoUp;
	long		d_regSamFp;					long l_regSamFp;
	long		d_fpNum;					long l_fpNum;
	long		d_uidCipher;				long l_uidCipher;
	long		d_tidCipher;				long l_tidCipher;
	long		d_uniquecipher;				long l_uniquecipher;
	long		d_minVID;					long l_minVID;
	long		d_maxVID;					long l_maxVID;
	long		d_tSocketPort;				long l_tSocketPort;
	long		d_pollTime;					long l_pollTime;
	long		d_saveMode;					long l_saveMode;
	char		d_picturePath[SIZE_REMARK+1];	long l_picturePath;
   
	BYTE		rVal;
   	COPYINFO ci; ZeroMemory(&ci, sizeof COPYINFO);

	EnterCriticalSection(&g_dbcs_UNIS_CUR);
	SQLAllocStmt(g_hdbc_UNIS_CUR, &hStmt);

	sprintf(q, "select C_MasterPWD, L_UniqueType, L_AutoDown, C_DownTime, L_AutoUp, L_RegSameFp, L_FpNum, L_UidCipher, L_TidCipher, L_UniqueCipher, L_MinVID, L_MaxVID, L_tSockPort, L_PollTime, L_SaveMode, C_PicturePath from tConfig");
	retCode = SQLExecDirect(hStmt, (UCHAR*)q, SQL_NTS);

	if( retCode == SQL_SUCCESS || retCode == SQL_SUCCESS_WITH_INFO)
	{
		retCode = SQLFetch(hStmt);
		while(retCode == SQL_SUCCESS || retCode == SQL_SUCCESS_WITH_INFO)
		{	
			if(bEndFlag) break;

			ZeroMemory(d_masterPWD, sizeof(d_masterPWD));
			ZeroMemory(d_downTime, sizeof(d_downTime));
			ZeroMemory(d_picturePath, sizeof(d_picturePath));

			SQLGetData( hStmt, 1,	SQL_C_CHAR, d_masterPWD, sizeof(d_masterPWD), &l_masterPWD );
			SQLGetData( hStmt, 2,	SQL_C_LONG, &d_uniqueType, sizeof(d_uniqueType), &l_uniqueType);
			SQLGetData( hStmt, 3,	SQL_C_LONG, &d_autoDown, sizeof(d_autoDown), &l_autoDown);
			SQLGetData( hStmt, 4,	SQL_C_CHAR, d_downTime, sizeof(d_downTime), &l_downTime );
			SQLGetData( hStmt, 5,	SQL_C_LONG, &d_autoUp, sizeof(d_autoUp), &l_autoUp);
			SQLGetData( hStmt, 6,	SQL_C_LONG, &d_regSamFp, sizeof(d_regSamFp), &l_regSamFp);
			SQLGetData( hStmt, 7,	SQL_C_LONG, &d_fpNum, sizeof(d_fpNum), &l_fpNum);
			SQLGetData( hStmt, 8,	SQL_C_LONG, &d_uidCipher, sizeof(d_uidCipher), &l_uidCipher);
			SQLGetData( hStmt, 9,	SQL_C_LONG, &d_tidCipher, sizeof(d_tidCipher), &l_tidCipher);
			SQLGetData( hStmt, 10,	SQL_C_LONG, &d_uniquecipher, sizeof(d_uniquecipher), &l_uniquecipher);
			SQLGetData( hStmt, 11,	SQL_C_LONG, &d_minVID, sizeof(d_minVID), &l_minVID);
			SQLGetData( hStmt, 12,	SQL_C_LONG, &d_maxVID, sizeof(d_maxVID), &l_maxVID);
			SQLGetData( hStmt, 13,	SQL_C_LONG, &d_tSocketPort, sizeof(d_tSocketPort), &l_tSocketPort);
			SQLGetData( hStmt, 14,	SQL_C_LONG, &d_pollTime, sizeof(d_pollTime), &l_pollTime);
			SQLGetData( hStmt, 15,	SQL_C_LONG, &d_saveMode, sizeof(d_saveMode), &l_saveMode);
			SQLGetData( hStmt, 16,	SQL_C_CHAR, d_picturePath, sizeof(d_picturePath), &l_picturePath );
			
			if(l_masterPWD < 0) l_masterPWD=0;
			if(l_uniqueType < 0) l_uniqueType=0;
			if(l_autoDown < 0) l_autoDown=0;
			if(l_downTime < 0) l_downTime=0;
			if(l_autoUp < 0) l_autoUp=0;
			if(l_regSamFp < 0) l_regSamFp=0;
			if(l_fpNum < 0) l_fpNum=0;
			if(l_uidCipher < 0) l_uidCipher=0;
			if(l_tidCipher < 0) l_tidCipher=0;
			if(l_uniquecipher < 0) l_uniquecipher=0;
			if(l_minVID < 0) l_minVID=0;
			if(l_maxVID < 0) l_maxVID=0;
			if(l_tSocketPort < 0) l_tSocketPort=0;
			if(l_pollTime < 0) l_pollTime=0;
			if(l_saveMode < 0) l_saveMode=0;
			if(l_picturePath < 0) l_picturePath=0;

			rVal = DBRecordUpdateWithData("tConfig","", 16,
					"C_MasterPwd",		SQL_C_CHAR, SQL_VARCHAR, d_masterPWD, &l_masterPWD,
					"L_UniqueType",		SQL_C_LONG, SQL_INTEGER, &d_uniqueType, &l_uniqueType,
					"L_AutoDown",		SQL_C_LONG, SQL_INTEGER, &d_autoDown, &l_autoDown,
					"C_DownTime",		SQL_C_CHAR, SQL_VARCHAR, d_downTime, &l_downTime,
					"L_AutoUp",			SQL_C_LONG, SQL_INTEGER, &d_autoUp, &l_autoUp,
					"L_RegSameFp",		SQL_C_LONG, SQL_INTEGER, &d_regSamFp, &l_regSamFp,
					"L_FpNum",			SQL_C_LONG, SQL_INTEGER, &d_fpNum, &l_fpNum,
					"L_UidCipher",		SQL_C_LONG, SQL_INTEGER, &d_uidCipher, &l_uidCipher,
					"L_TidCipher",		SQL_C_LONG, SQL_INTEGER, &d_tidCipher, &l_tidCipher,
					"L_UniqueCipher",	SQL_C_LONG, SQL_INTEGER, &d_uniquecipher, &l_uniquecipher,
					"L_MinVID",			SQL_C_LONG, SQL_INTEGER, &d_minVID, &l_minVID,
					"L_MaxVID",			SQL_C_LONG, SQL_INTEGER, &d_maxVID, &l_maxVID,
					"L_tSockPort",		SQL_C_LONG, SQL_INTEGER, &d_tSocketPort, &l_tSocketPort,
					"L_PollTime",		SQL_C_LONG, SQL_INTEGER, &d_pollTime, &l_pollTime,
					"L_SaveMode",		SQL_C_LONG, SQL_INTEGER, &d_saveMode, &l_saveMode,
					"C_PicturePath",	SQL_C_CHAR, SQL_VARCHAR, d_picturePath, &l_picturePath);

			if(rVal == 1) // Record Set OK
			{
				ci.nCount ++;
				_totalSCount++;
			}
			else 
			{
				ci.fCount ++;		
				_totalFCount++;
			}
				::SendMessage(hWnd, WM_THREAD_REQUEST, (WPARAM)&ci, (LPARAM)TM_COUNT);         

			retCode = SQLFetch(hStmt);
		}
	}
	SQLFreeStmt( hStmt, SQL_DROP );
	LeaveCriticalSection(&g_dbcs_UNIS_CUR);
}

/*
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
	BYTE  d_fpname[DEFLEN_FPNAME];		   long l_fpname;
	BYTE  d_face[DEFLEN_FACE];			      long l_face;
	BYTE  d_voice[DEFLEN_VOICE];			   long l_voice;
	char  d_remark[SIZE_REMARK+1];		   long l_remark;
	long  d_padmin;						      long l_padmin;
   
   long	d_optdatelimit;                  long l_optdatelimit;	
   long  d_accesstype;					      long l_accesstype;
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
	BYTE	   rVal;
   char	   q[1024];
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
         l_accessgroup = sprintf(d_accessgroup, "****");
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
 
         
         szMsg.Format("> Converting tUser (%d / %d)", k+1, nCount);
         m_ctlLog.DeleteString(m_ctlLog.GetCount()-1);
         m_ctlLog.InsertString(-1, szMsg);
      }
   }
   
   m_bSkipFlag = FALSE;
}
*/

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
   
	EnterCriticalSection(&g_dbcs_UNIS_CUR);
	SQLAllocStmt(g_hdbc_UNIS_CUR, &hStmt);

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
			if(bEndFlag) break;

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
		
		if(l_date < 0) l_date=0;
		if(l_time < 0) l_time=0;
		if(l_name < 0) l_name=0;
		if(l_idno < 0) l_idno=0;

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
	LeaveCriticalSection(&g_dbcs_UNIS_CUR);

   m_bSkipFlag = FALSE;
}


void CConvertDBDlg::OnBtSelectall() 
{
	m_bUser=TRUE;
	m_bVisitor=TRUE;
	m_bTerminal=TRUE;
	m_bEnter=TRUE;
	m_bOffice=TRUE;
	m_bPost=TRUE;
	m_bStaff=TRUE;
	m_bConfig=TRUE;
		
	UpdateData(FALSE);
}

void CConvertDBDlg::OnBtCancelall() 
{
	m_bUser=FALSE;
	m_bVisitor=FALSE;
	m_bTerminal=FALSE;
	m_bEnter=FALSE;
	m_bOffice=FALSE;
	m_bPost=FALSE;
	m_bStaff=FALSE;
	m_bConfig=FALSE;

	UpdateData(FALSE);	
}
