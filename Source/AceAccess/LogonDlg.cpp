// LogonDlg.cpp : implementation file
//

#include "stdafx.h"
#include APP_HEADER_FILE
#include "LogonDlg.h"
#include "MainFrm.h"
#include "ViewMonitor.h"
#include "../Common/UCMultiLang/UCMultiLang.h"
#include "../Common/Cryptography/SHA256/SHA256.h"

#pragma comment(lib, "msimg32.lib")


#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

extern System_Config	sc;
extern stPasswordConfig	pc;

/////////////////////////////////////////////////////////////////////////////
// CLogonDlg dialog
CLogonDlg::CLogonDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CLogonDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CLogonDlg)
	m_id = _T("");
	m_pwd = _T("");
	m_master = FALSE;
	//}}AFX_DATA_INIT

	m_IsUseXPTheme = FALSE;
	if(GetThemeType() == 1)
		m_IsUseXPTheme = TRUE;

	GdiplusStartup(&gdiplusToken, &gdiplusStartupInput, NULL);
	m_bLoad = FALSE;
	m_nullBrush.CreateStockObject(NULL_BRUSH);
}



void CLogonDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CLogonDlg)
//	DDX_Control(pDX, IDC_ST_MESSAGE, m_ctmsg);
	DDX_Control(pDX, IDC_CH_MASTER, m_ch_Master);
	DDX_Control(pDX, IDOK, m_btnOk);
	DDX_Control(pDX, IDCANCEL, m_btnCancel);
	DDX_Text(pDX, IDC_ED_ID, m_id);
	DDX_Text(pDX, IDC_ED_PWD, m_pwd);
	DDV_MaxChars(pDX, m_pwd, 30);
	DDX_Check(pDX, IDC_CH_MASTER, m_master);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CLogonDlg, CDialog)
	//{{AFX_MSG_MAP(CLogonDlg)
	ON_BN_CLICKED(IDC_CH_MASTER, OnChMaster)
	ON_WM_CTLCOLOR()
	ON_WM_PAINT()
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CLogonDlg message handlers

void CLogonDlg::RefreshControls()	//by_sohn_20080710
{
	SetWindowText(theApp.multiLang->GetTextItem(TDS_ADMIN_LOGON));

	GetDlgItem(IDC_ST_MASTER)->SetWindowText(theApp.multiLang->GetTextItem(TDS_MASTER_LOGON));
//	GetDlgItem(IDC_CH_MASTER)->SetWindowText(theApp.multiLang->GetTextItem(TDS_MASTER_LOGON));
	GetDlgItem(IDC_ST_ADMINID)->SetWindowText(theApp.multiLang->GetTextItem(TDS_ADMINID));
	GetDlgItem(IDC_ST_PASSWORD)->SetWindowText(theApp.multiLang->GetTextItem(TDS_PASSWORD));
	GetDlgItem(IDOK)->SetWindowText(theApp.multiLang->GetTextItem(TDM_OK));
	GetDlgItem(IDCANCEL)->SetWindowText(theApp.multiLang->GetTextItem(TDM_CANCEL));
	
	// 버턴 수정
	m_btnOk.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btnCancel.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);

	m_ch_Master.SetSkin(IDB_CH_NORMAL, IDB_CH_CHECK, IDB_CH_NORMAL, IDB_CH_NORMAL, NULL, NULL, 0, 0, 0);
	m_ch_Master.SetWindowText("");
	m_ch_Master.SetTextColor(RGB(0, 0, 0));	
}

BOOL CLogonDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();

	RefreshControls();
	
	if(startID == -1) //신규 로그온
	{
		logonType = 1; // 신규접속
		m_master = false;
		m_id = "";
	}
	else // 기존 로그온자 재 로그온
	{
		logonType = 4; // 활성화
		GetDlgItem(IDC_CH_MASTER)->EnableWindow(FALSE);
		GetDlgItem(IDC_ED_ID)->EnableWindow(FALSE);
		m_id = Val2Str(startID, sc.uidCipher);
		if(startID == 0) m_master = true; //마스타 로그온
		else m_master = false;
	}

	SetWindowPos(&CWnd::wndTopMost, 0, 0, 0, 0, SWP_NOMOVE|SWP_NOSIZE);

	UpdateData(FALSE);

	OnChMaster();

	CRect WindowRect;
	GetWindowRect(&WindowRect);
	m_y = GetSystemMetrics(SM_CYFRAME) + m_IsUseXPTheme?3:0; 
	m_x = (WindowRect.right - WindowRect.left) - m_y;

	m_bLoad = TRUE;

	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CLogonDlg::OnOK() 
{
	UpdateData(TRUE);

	long	len;
	char	lastLogonTime[15] = {0,};
	long	nUid;
	BYTE	retVal = RSP_ERROR;
	BOOL	bIsValid = FALSE;
	CString strPWD;

#ifdef _CRYPTO
	// 입력한 비밀번호 ==> 암호화 후 비교
	char	inputPWD[65] = {0,};

	toSHA256(m_pwd.GetBuffer(0), inputPWD, sizeof(inputPWD));

	strPWD = inputPWD;
#else
	strPWD = m_pwd;
#endif

	if(m_master) // 마스타 비밀번호 체크
	{
		if(strPWD == sc.masterpwd)
		{
			char szWhere[2000] = {0,};
			sprintf(szWhere, "where L_UID = 0 and C_LogonSuccess = 'S' GROUP by  L_UID");
			
			theApp.udb.dbRecordRead("tLogonHistory", 2, szWhere,
				"L_UID", COL_LONG, &nUid, sizeof nUid, &len,
				"MAX(C_DateTime)", COL_CHAR, lastLogonTime, sizeof lastLogonTime, &len);
			
			
			sc.logon.sLastLogonTime = lastLogonTime;

			sc.logon.uid = atol(m_id); // 마스타로 로그온 한상태로 진행
			m_nLogonLocked = 0;
			m_nWrongCount = 0;
			strcpy(m_szMustChangePwd, "N");
			DBSaveClientLog(atol(m_id), logonType, 1);
			SaveLogonHistory(TRUE);
			EndDialog(IDOK);
		}
		else
		{
			DBSaveClientLog(atol(m_id), logonType, 2);
			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_LOGONPWD));
			SaveLogonHistory(FALSE);
			GetDlgItem(IDC_ED_PWD)->SetFocus();
			((CEdit*)GetDlgItem(IDC_ED_PWD))->SetSel(0, -1);
		}
	}
	else
	{
		char	oldPwd[65] = {0,};
		char	userName[SIZE_NAME+1], userPwd[65];
		char	officeCode[SIZE_OFFICE_CODE+1], postCode[SIZE_POST_CODE+1], authCode[SIZE_CODE4+1];
		char	modifyPasswdDate[15] = {0,};
		AUTHORITYITEM	auth; 
		memset(&auth, 0, sizeof AUTHORITYITEM); // 권한 초기화 (all false)
		long	longSize = 4;
		CString sPwd;

		CString	str;
		str.Format("where a.L_Id = %d and a.L_Type = 0 and a.L_id = b.L_UID and b.C_Authority = c.C_code", atol(m_id));
		
		BYTE	retVal = theApp.udb.dbRecordRead("tUser a, tEmploye b, cAuthority c", 41, str,
						"a.C_Name", COL_VCHAR, userName, sizeof userName, &len,
						"a.C_Password", COL_VCHAR, oldPwd, sizeof oldPwd, &len,
#ifdef _CRYPTO
						"a.P_RemotePW", COL_VCHAR, userPwd, sizeof userPwd, &len,
#else
						"a.C_RemotePW", COL_VCHAR, userPwd, sizeof userPwd, &len,
#endif
						"a.L_LogonLocked", COL_LONG, &m_nLogonLocked, sizeof m_nLogonLocked, &len,
						"a.L_WrongCount", COL_LONG, &m_nWrongCount, sizeof m_nWrongCount, &len,
						"a.C_MustChgPwd", COL_CHAR, m_szMustChangePwd, sizeof m_szMustChangePwd, &len,
						"a.C_UdatePassword", COL_CHAR, modifyPasswdDate, sizeof modifyPasswdDate, &len,
						"a.C_LogonDateTime", COL_CHAR, lastLogonTime, sizeof lastLogonTime, &len,
						"b.C_Office", COL_VCHAR, officeCode, sizeof officeCode, &len,
						"b.C_Post", COL_VCHAR, postCode, sizeof postCode, &len,
						"b.C_Authority", COL_CHAR, authCode, sizeof authCode, &len,
						"c.L_SetLocal", COL_LONG, &auth.setLocal, longSize, &len,
						"c.L_RegInfo", COL_LONG, &auth.regInfo, longSize, &len,
						"c.L_DataBackup", COL_LONG, &auth.dataBackup, longSize, &len,
						"c.L_MgrTerminal", COL_LONG, &auth.mgrTerminal, longSize, &len,
						"c.L_RegControl", COL_LONG, &auth.regControl, longSize, &len,
						"c.L_SetControl", COL_LONG, &auth.delControl, longSize, &len,
						"c.L_SetShutdown", COL_LONG, &auth.setShutdown, longSize, &len,
						"c.L_RegAdmin", COL_LONG, &auth.regAdmin, longSize, &len,
						"c.L_ModAdmin", COL_LONG, &auth.modAdmin, longSize, &len,
						"c.L_RegEmploye", COL_LONG, &auth.regEmploye, longSize, &len,
						"c.L_ModEmploye", COL_LONG, &auth.modEmploye, longSize, &len,
						"c.L_OutEmploye", COL_LONG, &auth.outEmploye, longSize, &len,
						"c.L_RegVisitor", COL_LONG, &auth.regVisitor, longSize, &len,
						"c.L_OutVisitor", COL_LONG, &auth.outVisitor, longSize, &len,
						"c.L_ChgBlacklist", COL_LONG, &auth.chgBlacklist, longSize, &len,
						"c.L_RelBlacklist", COL_LONG, &auth.relBlacklist, longSize, &len,
						"c.L_ModBlacklist", COL_LONG, &auth.modBlacklist, longSize, &len,
						"c.L_DelBlacklist", COL_LONG, &auth.delBlacklist, longSize, &len,
						"c.L_RegMoney", COL_LONG, &auth.regMoney, longSize, &len,
						"c.L_RegWork", COL_LONG, &auth.regWork, longSize, &len,
						"c.L_SetWork", COL_LONG, &auth.setWork, longSize, &len,
						"c.L_ModWork", COL_LONG, &auth.modWork, longSize, &len,
						"c.L_RegMeal", COL_LONG, &auth.regMeal, longSize, &len,
						"c.L_SetMeal", COL_LONG, &auth.setMeal, longSize, &len,
						"c.L_ModMeal", COL_LONG, &auth.modMeal, longSize, &len,
						"c.L_DelResult", COL_LONG, &auth.delResult, longSize, &len,
						"c.L_DelWork", COL_LONG, &auth.delWork, longSize, &len,
						"c.L_DelMeal", COL_LONG, &auth.delMeal, longSize, &len,
						"c.L_MgrScope", COL_LONG, &auth.mgrScope, longSize, &len,
						"c.L_Customized", COL_LONG, &auth.customized, longSize, &len);
		
		if(retVal == RSP_OK) // Record Get OK
		{
			if(!strcmp(authCode, NONE_DEFINED)) //일반 사용자
			{
				DBSaveClientLog(atol(m_id), logonType, 2);
				AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_LOGONAUTH));
				SaveLogonHistory(FALSE);
				GetDlgItem(IDC_ED_ID)->SetFocus();
				((CEdit*)GetDlgItem(IDC_ED_ID))->SetSel(0, -1);
			}
			else // 관리자 ==> 비밀번호 체크
			{
				if(sc.encryptedUserinfo)
				{
					//char szTemp[64];
					CString strTemp;
					strTemp.Format("%s",userPwd);
					//memset(szTemp,0,sizeof szTemp);
					DecrytoString(userPwd, strTemp);						
				}


				if (m_nLogonLocked)
				{
					AfxMessageBox(theApp.multiLang->GetTextItem(TDS_LOCKED_ACCOUNT));
					SaveLogonHistory(FALSE);
					return;
				}
				if (!stricmp(pc.szUpperLowerSame, "Y"))
				{
					if (!strPWD.CompareNoCase(userPwd))
					{
						bIsValid = TRUE;
					}
					else
					{
						bIsValid = FALSE;
					}
				}
				else
				{
					if(strPWD == userPwd)
					{
						bIsValid = TRUE;
					}
					else
					{
						bIsValid = FALSE;
					}
				}
				if(bIsValid)
				{
					sPwd = userPwd;
					sPwd.TrimRight();
					if (!sPwd.Compare(""))
					{
						DBSaveClientLog(atol(m_id), logonType, 2);
						AfxMessageBox(theApp.multiLang->GetTextItem(TDS_EMPTY_PASSWORD));
						GetDlgItem(IDC_ED_ID)->SetFocus();
						((CEdit*)GetDlgItem(IDC_ED_ID))->SetSel(0, -1);
						return;
					}
					if (pc.nDayLimit > 0 && RestChangePasswdDay(modifyPasswdDate) < 0)
					{
						sc.logon.bChangePasswd = TRUE;
					}
					else
					{
						sc.logon.bChangePasswd = (m_szMustChangePwd[0] == 'Y' ? TRUE : FALSE);
					}
					sc.logon.uid = atol(m_id);
					sc.logon.sName = userName;
					sc.logon.cOffice = officeCode;
					sc.logon.cPost = postCode;
					sc.logon.sLastLogonTime = lastLogonTime;
					memcpy(&sc.logon.auth, &auth, sizeof AUTHORITYITEM);
					SaveLogonHistory(TRUE);
					DBSaveClientLog(atol(m_id), logonType, 1);
					EndDialog(IDOK);
				}
				else
				{
					DBSaveClientLog(atol(m_id), logonType, 2);
					AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_LOGONPWD));
					SaveLogonHistory(FALSE);
					GetDlgItem(IDC_ED_PWD)->SetFocus();
					((CEdit*)GetDlgItem(IDC_ED_PWD))->SetSel(0, -1);
				}
			}
		}
		else if(retVal == RSP_NODATA) // Record None
		{
			DBSaveClientLog(atol(m_id), logonType, 2);
			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_LOGONID));
			SaveLogonHistory(FALSE);
			GetDlgItem(IDC_ED_ID)->SetFocus();
			((CEdit*)GetDlgItem(IDC_ED_ID))->SetSel(0, -1);
		}
		else // DB Error
		{
			theApp.udb.ErrorMessage("[R:tUser, cAuthority] Fail to get Authority");
			DBSaveClientLog(atol(m_id), logonType, 2);
			EndDialog(IDCANCEL);
		}
	}
}

void CLogonDlg::OnCancel() 
{
	EndDialog(IDCANCEL);
}

void CLogonDlg::OnChMaster() 
{
	UpdateData(TRUE);
	if(m_master)
	{
		GetDlgItem(IDC_ED_ID)->EnableWindow(FALSE);
		m_id = Val2Str(0, sc.uidCipher);
//		m_ctmsg.SetWindowText(theApp.multiLang->GetTextItem(TDS_INPUT_MASTERPWD));
		GetDlgItem(IDC_ED_PWD)->SetFocus();
		((CEdit*)GetDlgItem(IDC_ED_PWD))->SetSel(0, -1);
	}
	else
	{
		GetDlgItem(IDC_ED_ID)->EnableWindow(TRUE);
		m_id = "";
//		m_ctmsg.SetWindowText(theApp.multiLang->GetTextItem(TDS_INPUT_IDPWD));
		GetDlgItem(IDC_ED_ID)->SetFocus();
		((CEdit*)GetDlgItem(IDC_ED_ID))->SetSel(0, -1);
	}
	UpdateData(FALSE);

	Invalidate();

}


HBRUSH CLogonDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{

	if(pWnd->m_hWnd == GetDlgItem(IDC_CH_MASTER)->m_hWnd ||
	   pWnd->m_hWnd == GetDlgItem(IDC_ST_MASTER)->m_hWnd ||
	   pWnd->m_hWnd == GetDlgItem(IDC_ST_ADMINID)->m_hWnd ||
	   pWnd->m_hWnd == GetDlgItem(IDC_ST_PASSWORD)->m_hWnd ||
	   //pWnd->m_hWnd == GetDlgItem(IDC_ST_MESSAGE)->m_hWnd ||
		nCtlColor == CTLCOLOR_BTN)
	{
		pDC->SetBkMode(TRANSPARENT);
		return m_nullBrush;
	}

	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}


BOOL CLogonDlg::PreCreateWindow(CREATESTRUCT& cs) 
{
	// TODO: Add your specialized code here and/or call the base class
	cs.dwExStyle |= WS_EX_TOPMOST;  // 최상위 윈도우

	return CDialog::PreCreateWindow(cs);
}

BOOL CLogonDlg::SaveLogonHistory(BOOL IsPasswordOK)
{
	char szQuery[10000] = {0,};
	char szToday[15] = {0,};
	char szMessage[1000] = {0,};
	COleDateTime dtToday = COleDateTime::GetCurrentTime();
	BYTE retVal = RSP_ERROR;

	sprintf(szToday, "%04d%02d%02d%02d%02d%02d", 
		dtToday.GetYear(), dtToday.GetMonth(), dtToday.GetDay(), 
		dtToday.GetHour(), dtToday.GetMinute(), dtToday.GetSecond());

	if (IsPasswordOK)
	{
		// 로그온 성공
		sprintf(szQuery, "INSERT into tLogonHistory (C_DateTime, C_AccessType, L_UID, C_IP, C_LogonSuccess) \
			VALUES ('%s', 'REM', %d, '', '%s')",
			szToday, atol(m_id), "S");
		theApp.udb.dbExecuteQuery(szQuery);

		sprintf(szQuery, "UPDATE tUser SET L_WrongCount = 0, C_LogonDateTime = '%s' \
			WHERE L_ID = %d ", szToday, atol(m_id));
		theApp.udb.dbExecuteQuery(szQuery);

	}
	else
	{
		// 로그온 실패
		sprintf(szQuery, "INSERT into tLogonHistory (C_DateTime, C_AccessType, L_UID, C_IP, C_LogonSuccess) \
			VALUES ('%s', 'REM', %d, '', '%s')",
			szToday, atol(m_id), "F");
		theApp.udb.dbExecuteQuery(szQuery);

		if (pc.nWrongLimit > 0 && !m_nLogonLocked && !m_master)
		{ 
			// 계정이 잠기지 않은 경우 
			if (pc.nWrongLimit > 0 && m_nWrongCount + 1 >= pc.nWrongLimit)
			{
				sprintf(szQuery, "UPDATE tUser SET L_WrongCount = L_WrongCount + 1, L_LogonLocked = 1 \
					WHERE L_ID = %d ", atol(m_id));
				theApp.udb.dbExecuteQuery(szQuery);

				sprintf(szMessage, theApp.multiLang->GetTextItem(TDS_WRONG_PWD_LOCKED), pc.nWrongLimit);

			}
			else
			{
				sprintf(szQuery, "UPDATE tUser SET L_WrongCount = L_WrongCount + 1 \
					WHERE L_ID = %d ", atol(m_id));
				theApp.udb.dbExecuteQuery(szQuery);

				sprintf(szMessage, theApp.multiLang->GetTextItem(TDS_PASSWORD_RETRY), pc.nWrongLimit - m_nWrongCount - 1);
			}
			AfxMessageBox(szMessage);
		}

	}

	return TRUE;

}

long CLogonDlg::RestChangePasswdDay(char *lastUDate)
{
	if (strlen(lastUDate) != 14) return 0;


	char szLastUDate[20] = {0,};

	strncpy(&szLastUDate[17], &lastUDate[12], 2); // 초
	strncpy(&szLastUDate[14], &lastUDate[10], 2); // 분
	strncpy(&szLastUDate[11], &lastUDate[8], 2); // 시
	strncpy(&szLastUDate[8], &lastUDate[6], 2); // 일
	strncpy(&szLastUDate[5], &lastUDate[4], 2); // 월
	strncpy(&szLastUDate[0], &lastUDate[0], 4); // 년

	COleDateTime dtToday = COleDateTime::GetCurrentTime();
	COleDateTime dtLastUDate(atoi(&szLastUDate[0]), atoi(&szLastUDate[5]), atoi(&szLastUDate[8]), atoi(&szLastUDate[11]), atoi(&szLastUDate[14]), atoi(&szLastUDate[17]));
	COleDateTimeSpan dtDiffDate = dtToday - dtLastUDate;
TRACE3("%d, %d, %d\n", dtLastUDate.GetYear(), dtLastUDate.GetMonth(), dtLastUDate.GetDay());
TRACE3("%d, %d, %d\n", dtLastUDate.GetHour(), dtLastUDate.GetMinute(), dtLastUDate.GetSecond());

	TRACE1("패스워드 변경까지 남은일수 : %d\n", pc.nDayLimit - dtDiffDate.GetDays());
	return pc.nDayLimit - dtDiffDate.GetDays();

}

void CLogonDlg::OnPaint() 
{
	CPaintDC dc(this); // device context for painting
	
/*
	CRect rcItem;
	GetClientRect(&rcItem);
	CDC MemDC;
	MemDC.CreateCompatibleDC(&dc);	

	CBitmap		m_BitmapMemDC;	
	m_BitmapMemDC.CreateCompatibleBitmap(&dc,
				  rcItem.Width(),rcItem.Height());	

	CBitmap* m_bitmapOld=MemDC.SelectObject(&m_BitmapMemDC);

	Graphics graphics(MemDC.m_hDC);
	
	LinearGradientBrush linGrBrush(
		Rect(0, 0, rcItem.right, rcItem.bottom),
		Color(222, 233, 253),
		Color(36, 70, 138),
		LinearGradientModeForwardDiagonal);
	graphics.FillRectangle(&linGrBrush, rcItem.left, rcItem.top, rcItem.Width(), rcItem.bottom);
	
	dc.BitBlt(0,0,rcItem.Width(),rcItem.Height(),&MemDC,
		      rcItem.left,rcItem.top,SRCCOPY);

	MemDC.SelectObject(m_bitmapOld);
	m_BitmapMemDC.DeleteObject();
	MemDC.DeleteDC();
/*
	
/*
	//Icon Alphablending
	BITMAP bmpInfo;
	CDC ImageMemDC;
	ImageMemDC.CreateCompatibleDC(&dc);
	CBitmap bmp;
	CBitmap *pOldbmp;
	
	bmp.LoadBitmap(IDB_LOGON);
	bmp.GetBitmap(&bmpInfo);
	pOldbmp=ImageMemDC.SelectObject(&bmp);

	::TransparentBlt(dc, 30, 55, bmpInfo.bmWidth, bmpInfo.bmHeight, ImageMemDC.m_hDC,
		0, 0, bmpInfo.bmWidth, bmpInfo.bmHeight, RGB(255, 255, 255));
	ImageMemDC.SelectObject(pOldbmp);
	bmp.DeleteObject();
*/

	// Do not call CDialog::OnPaint() for painting messages
}

int CLogonDlg::GetThemeType()
{
	HKEY openKey;
	wchar_t pszValue[_MAX_PATH];	// 값이 반환될 변수 		
	DWORD dwType	= REG_SZ;		// 찾는값의 TYPE 
	DWORD dwCount	= _MAX_PATH;	// 반환될 값의 길이 

	// 테마의 정보가 들어있는 Path 위치
	CString szRegPath(L"Software\\Microsoft\\Windows\\CurrentVersion\\ThemeManager\\");
	memset(pszValue, 0, sizeof(pszValue));

	RegOpenKey(HKEY_CURRENT_USER, szRegPath, &openKey);
	RegQueryValueEx(openKey, "ThemeActive", 0, &dwType, (LPBYTE)pszValue, &dwCount);
	RegCloseKey(openKey);	

	return _wtoi(pszValue);
}

void CLogonDlg::SetLoadImage()
{
	if(m_IsUseXPTheme)
	{
		m_frmLeftOfTitle.LoadBitmap(IDB_FRM_TOP_LEFT);
		m_frmCenterOfTitle.LoadBitmap(IDB_FRM_TOP_CEN);
		m_frmRightOfTitle.LoadBitmap(IDB_FRM_TOP_RIGHT);	
	}
	else
	{
		m_frmLeftOfTitle.LoadBitmap(IDB_OLDFRM_LEFT);
		m_frmCenterOfTitle.LoadBitmap(IDB_OLDFRM_CEN);
		m_frmRightOfTitle.LoadBitmap(IDB_OLDFRM_RIGHT);
	}

	m_frmLeftOfTitle.GetObject(sizeof(BITMAP), &m_bmLeftOfTitle);
	m_frmCenterOfTitle.GetObject(sizeof(BITMAP), &m_bmCenterOfTitle);
	m_frmRightOfTitle.GetObject(sizeof(BITMAP), &m_bmRightOfTitle);
}

