// ImportUserDlg.cpp : implementation file
//

#include "stdafx.h"
#include APP_HEADER_FILE
#include "MainFrm.h"
#include "ImportUserDlg.h"
#include "SetCSVFormatDlg.h"
#include "ViewEmploye.h"
#include "../Common/UCMultiLang/UCMultiLang.h"

#if 1	//인증수단 확장
#include "../Common/Base64/base64.h"
#endif

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

extern System_Config sc;
/////////////////////////////////////////////////////////////////////////////
// CImportUserDlg dialog

UINT ImportUserDataCSV(LPVOID pParam)
{
	CImportUserDlg *pImportUserDlg  = (CImportUserDlg *)pParam;
	if(pImportUserDlg != NULL)
	{
		pImportUserDlg->bThreadRun = TRUE;
		pImportUserDlg->LoadUserData();
	}

	pImportUserDlg->bThreadRun = FALSE;
//	AfxEndThread(0, TRUE);	
	return 0;
}

UINT ADDUserDataCSV(LPVOID pParam)
{
	CImportUserDlg *pImportUserDlg  = (CImportUserDlg *)pParam;
	if(pImportUserDlg != NULL)
	{
		pImportUserDlg->bThreadRun = TRUE;
		pImportUserDlg->AddUserData();
	}

	pImportUserDlg->bThreadRun = FALSE;
//	AfxEndThread(0, TRUE);	
	return 0;
}

CImportUserDlg::CImportUserDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CImportUserDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CImportUserDlg)
	//}}AFX_DATA_INIT

	bThreadRun = FALSE;
}


void CImportUserDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CImportUserDlg)
	DDX_Control(pDX, IDC_LC_LIST, m_list);
	//}}AFX_DATA_MAP
}

BEGIN_MESSAGE_MAP(CImportUserDlg, CDialog)
	//{{AFX_MSG_MAP(CImportUserDlg)
	ON_BN_CLICKED(IDC_BT_GET, OnBtGet)
	ON_BN_CLICKED(IDC_BT_SAVE, OnBtSaveUser)
	ON_WM_CTLCOLOR()
	ON_BN_CLICKED(IDC_BT_SET_FORMAT, OnBtSetFormat)
	ON_BN_CLICKED(IDC_CANCEL, OnCancel)
	ON_WM_CLOSE()
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CImportUserDlg message handlers

void CImportUserDlg::RefreshControls()	//by_sohn_20080714
{
	SetWindowText(theApp.multiLang->GetTextItem(TDS_TITLE_GETUSERFROMFILE));

	//GetDlgItem(IDC_FR_OPTION)->SetWindowText(theApp.multiLang->GetTextItem(TDM_ENVIRONMENT_SETTINGS));
	GetDlgItem(IDC_BT_SET_FORMAT)->SetWindowText(theApp.multiLang->GetTextItem(TDM_SETTINGS));
	GetDlgItem(IDC_BT_GET)->SetWindowText(theApp.multiLang->GetTextItem(TDM_OPEN));
	GetDlgItem(IDC_BT_SAVE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_SAVE));
	GetDlgItem(IDC_CANCEL)->SetWindowText(theApp.multiLang->GetTextItem(TDM_CLOSE));
}

void CImportUserDlg::ResetColumn()
{
	m_list.SetColumnWidth(0, 25);
	for(int i = 0; i < sc.arraryIndex; i ++)
	{
		switch(sc.arrayCSVFormat[i])
		{
			case TNU_USERID: // UserID
				m_list.SetColumnWidth(i+1, 80); break;
			case TNU_NAME: // 사용자 이름
				m_list.SetColumnWidth(i+1, 100); break;
			case TNU_UNIQUEID: // 사원번호
				m_list.SetColumnWidth(i+1, 120); break;
			case TNU_BRANCH: // 사업장
			case TNU_DEPARTMENT: // 부서
			case TNU_TITLE: // 직급
			case TNU_AUTHORITY: // 관리권한
			case TNU_ACCESSGROUP: // 출입그룹
			case TNU_CODE_TA: // 근태코드
			case TNU_CODE_MEAL: // 식수코드
			case TNU_CODE_PAYROLL: // 시급코드
				m_list.SetColumnWidth(i+1, 100); break;
			case TNU_AUTH_TYPE: // 인증타입
				m_list.SetColumnWidth(i+1, 140); break;
			case TNU_IDENTIFY: // 1:N
				m_list.SetColumnWidth(i+1, 65); break;
			case TNU_AUTH_PWD: // 비밀번호
			case TNU_CARD: // 카드번호
				m_list.SetColumnWidth(i+1, 120); break;
			case TNU_FP: // 지문
			case TNU_LOGON_PWD: // 로그온 비밀번호
				m_list.SetColumnWidth(i+1, 120); break;
			case TNU_FACEIDENTIFY:
				m_list.SetColumnWidth(i+1, 65);
				break;
			case TNU_AUTH_FACE:	//얼굴데이터
				m_list.SetColumnWidth(i+1, 120); break;			
			default:
				m_list.SetColumnWidth(i+1, 50); break;
				break;
		}
	}
	m_list.SetColumnWidth(i+1, 100);
}

BOOL CImportUserDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();

	RefreshControls();

	int i = 0;
	m_mapFieldName[i++] = theApp.multiLang->GetTextItem(TDS_USERID);
	m_mapFieldName[i++] = theApp.multiLang->GetTextItem(TDS_NAME);
	m_mapFieldName[i++] = theApp.multiLang->GetTextItem(TDS_UNIQUEID);
	m_mapFieldName[i++] = theApp.multiLang->GetTextItem(TDS_BRANCH);
	m_mapFieldName[i++] = theApp.multiLang->GetTextItem(TDS_DEPARTMENT);
	m_mapFieldName[i++] = theApp.multiLang->GetTextItem(TDS_TITLE);

	m_mapFieldName[i++] = theApp.multiLang->GetTextItem(TDS_AUTHORITY);
	m_mapFieldName[i++] = theApp.multiLang->GetTextItem(TDS_ACCESSGROUP);
	m_mapFieldName[i++] = theApp.multiLang->GetTextItem(TDS_CODE_TA);
	m_mapFieldName[i++] = theApp.multiLang->GetTextItem(TDS_CODE_MEAL);
	m_mapFieldName[i++] = theApp.multiLang->GetTextItem(TDS_CODE_PAYROLL);
	m_mapFieldName[i++] = theApp.multiLang->GetTextItem(TDS_AUTH_TYPE);
	m_mapFieldName[i++] = theApp.multiLang->GetTextItem(TDC_EXCEPT_PASSBACK);

	m_mapFieldName[i++] = theApp.multiLang->GetTextItem(TDS_RESULT_TYPE0);
	m_mapFieldName[i++] = theApp.multiLang->GetTextItem(TDC_AUTH_PWD);
	m_mapFieldName[i++] = theApp.multiLang->GetTextItem(TDC_CARD);
	m_mapFieldName[i++] = theApp.multiLang->GetTextItem(TDC_FP);
	m_mapFieldName[i++] = theApp.multiLang->GetTextItem(TDC_LOGON_PWD);	
	m_mapFieldName[i++] = theApp.multiLang->GetTextItem(TDS_RESULT_TYPE5);
	m_mapFieldName[i++] = theApp.multiLang->GetTextItem(TDS_FACE_INFO);

	m_list.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT | LVS_EX_CHECKBOXES);

	m_list.InsertColumn(0, theApp.multiLang->GetTextItem(TDS_MARK_ALLCANCEL), LVCFMT_LEFT, 25); // Check Column
	for(i = 0; i < sc.arraryIndex; i ++)
	{
		m_list.InsertColumn(i+1, m_mapFieldName[sc.arrayCSVFormat[i]-1], LVCFMT_CENTER, 100);
	}
	m_list.InsertColumn(i+1, theApp.multiLang->GetTextItem(TDS_STATUS), LVCFMT_CENTER, 100);
	ResetColumn();
	/*
	m_frm1.SetCatptionTextColor(FRAMETEXT)
	.SetFontBold(TRUE)
	.SetBackgroundColor(BACKCOLOR)
	.SetBorderColor(FRAMEBORDER);

	m_frm2.SetCatptionTextColor(FRAMETEXT)
	.SetFontBold(TRUE)
	.SetBackgroundColor(BACKCOLOR)
	.SetBorderColor(FRAMEBORDER);
	*/
	
	SetColorButton();

	UpdateData(FALSE);
	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CImportUserDlg::OnCancel() 
{
	CDialog::OnCancel();	
}

/* CSV Format(최대)
1=사용자ID,
2=사용자이름,
3=사원번호,
4=사업장코드,
5=소속부서코드,
6=사원직위,
7=관리권한코드,
8=출입그룹코드,
9=근태코드,
10=식수코드,
11=시급코드,
12=인증타입,
13=매칭타입(1:N, 1:1)
14=인증비밀번호,
15=카드번호,
16=지문,
17=로그온비밀번호
18=소프트패스백
*/

void CImportUserDlg::OnBtGet() 
{
	//hwang: 10000명 이상급의 데이터는 응답속도로 인하여 스레드 처리
	AfxBeginThread((AFX_THREADPROC)ImportUserDataCSV, this, THREAD_PRIORITY_BELOW_NORMAL);
}

void CImportUserDlg::OnBtSetFormat() 
{
	// TODO: Add your control notification handler code here
	CSetCSVFormatDlg dlg(this);
	if(dlg.DoModal() == IDOK)
	{
		for(int i = 0; i < MAX_FIELDS+2; i ++) m_list.DeleteColumn(0);

		m_list.InsertColumn(0, theApp.multiLang->GetTextItem(TDS_MARK_ALLCANCEL), LVCFMT_LEFT); // Check Column
		for(i = 0; i < sc.arraryIndex; i ++)
		{
			m_list.InsertColumn(i+1, m_mapFieldName[sc.arrayCSVFormat[i]-1], LVCFMT_CENTER, 100);
		}
		m_list.InsertColumn(i+1, theApp.multiLang->GetTextItem(TDS_STATUS), LVCFMT_CENTER, 100);

		
		m_list.SetAllCheck(false);
		m_list.DeleteAllItems();
		GetDlgItem(IDC_BT_SAVE)->EnableWindow(FALSE);
	}
	ResetColumn();
}

void CImportUserDlg::InitData()
{
	d_id = 0; l_id = sizeof(LONG);
	memset(d_name, 0, sizeof(d_name));
	memset(d_unique, 0, sizeof(d_unique));
	d_type = 0; l_type = sizeof(LONG);
	SYSTEMTIME	st;	GetLocalTime(&st);
	l_regdate = sprintf(d_regdate,"%04d%02d%02d%02d%02d%02d", st.wYear, st.wMonth, st.wDay, st.wHour, st.wMinute, st.wSecond);
	d_optdatelimit = 0; l_optdatelimit = sizeof(LONG);
	l_datelimit = sprintf(d_datelimit, "%04d%02d%02d%04d%02d%02d", st.wYear, st.wMonth, st.wDay, st.wYear, st.wMonth, st.wDay);
	l_passbackstatus = sprintf(d_passbackstatus, NONE_DEFINED);
	l_password = sprintf(d_password, "");
	d_verifylevel = 0; l_verifylevel = sizeof(LONG);
	l_accessgroup = sprintf(d_accessgroup, NONE_DEFINED);
	d_identify = 1;	l_identify = sizeof(LONG); // 기본 1:N
	d_authvalue = 0; l_authvalue = sizeof(LONG);
	d_isnotice = 0;	l_isnotice = sizeof(LONG);
	l_notice = sprintf(d_notice, "");
	l_office = sprintf(d_office, NONE_DEFINED);
	l_post = sprintf(d_post, NONE_DEFINED);
	l_staff = sprintf(d_staff, NONE_DEFINED);
	l_authority = sprintf(d_authority, NONE_DEFINED);
	l_work = sprintf(d_work, NONE_DEFINED);
	l_meal = sprintf(d_meal, NONE_DEFINED);
	l_money = sprintf(d_money, NONE_DEFINED);
	l_phone = sprintf(d_phone, "");
	l_email = sprintf(d_email, "");
	l_address = sprintf(d_address, "");
	l_remark = sprintf(d_remark, "");
	l_textfir = sprintf(d_textfir, "");
	l_logonPwd = sprintf(d_logonPwd, "");
	d_exceptpassback = 0; l_exceptpassback = sizeof(LONG);

	for(int i=0; i< MAX_REG_CARD; i++) strCardNum[i] = "";
}

void CImportUserDlg::OnBtSaveUser()
{
	//hwang: 10000명 이상급의 데이터는 응답속도로 인하여 스레드 처리
	AfxBeginThread((AFX_THREADPROC)ADDUserDataCSV, this, THREAD_PRIORITY_BELOW_NORMAL);
}

HBRUSH CImportUserDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

void CImportUserDlg::SetColorButton()
{
	VERIFY(m_btn1.Attach(IDC_BT_GET, this, BUTTONCOLOR, BLACK, DKGRAY));
	VERIFY(m_btn2.Attach(IDC_BT_SAVE, this, BUTTONCOLOR, BLACK, DKGRAY));
	VERIFY(m_btn3.Attach(IDC_CANCEL, this, BUTTONCOLOR, BLACK, DKGRAY));
}

void CImportUserDlg::LoadUserData()
{
	int			nItem = 0, nCol = 0;;
	CStdioFile  file;
	char tFormat[30] = {0,};
	
	static char szFilter[] = "txt file format(*.csv, *.txt) |*.csv;*.txt|*.txt|All Files (*.*)|*.*||";
	CFileDialog OpenDlg( TRUE, NULL, NULL, OFN_HIDEREADONLY | OFN_EXPLORER, szFilter, NULL );
	OpenDlg.m_ofn.lpstrTitle = "Open TXT File";
	
	if(OpenDlg.DoModal() == IDOK)
	{     
		m_list.DeleteAllItems();
		
		CString strLine;
		m_strPath = OpenDlg.GetPathName();
		if(file.Open(m_strPath, CFile::modeRead) == 0) return;	
	
		GetDlgItem(IDC_BT_SET_FORMAT)->EnableWindow(FALSE);
		GetDlgItem(IDC_BT_GET)->EnableWindow(FALSE);
		GetDlgItem(IDC_CANCEL)->EnableWindow(FALSE);
		GetDlgItem(IDC_BT_SAVE)->EnableWindow(FALSE);
		m_list.GetHeaderCtrl()->EnableWindow(FALSE);

		BYTE retVal;
		while(file.ReadString(strLine))
		{
			CString	str;
			char	seps[]   = ",";
			nCol = 0;
			BOOL	IsCheck = TRUE;
			m_list.InsertItem(nItem, "");

			char szTemp[SIZE_FACE * 2]; // 최대는 지얼굴사이즈 + Base64인코딩 에 맞춤.
			char *pos = strLine.GetBuffer(0);
			while((pos = GetToken(pos, seps, szTemp, sizeof(szTemp))) != NULL)
			{
				// Add Item to List
				if(sc.arrayCSVFormat[nCol] == 1)
				{
					// 존재하는 ID check(DB에서 체크함)
					str.Format("where L_ID = %d", atoi(szTemp));
					retVal = theApp.udb.dbRecordRead("tUser", 1, str, "C_Name", COL_VCHAR, d_name, sizeof(d_name), &l_name);
					if(retVal == RSP_OK) IsCheck = FALSE;
					else IsCheck = TRUE;
					//m_list.SetItemText(nItem, nCol+1, szTemp);
				}
				
				if(sc.arrayCSVFormat[nCol] > 0)
				{		
					if(nCol == 0)
					{
						str.Format("%08d", atoi(szTemp));
						m_list.SetItemText(nItem, nCol + 1, str);
					}
					else
					{				
						m_list.SetItemText(nItem, nCol+1, szTemp);
					}
					nCol ++;
				}				
			}
			m_list.SetCheck(nItem, IsCheck);
			m_list.EnsureVisible(nItem, FALSE);
			m_list.SetItemState(nItem, LVIS_SELECTED, LVIS_SELECTED);			
			
			nItem ++;
		}
		m_list.GetHeaderCtrl()->EnableWindow(TRUE);
	}

	
	if(nItem > 0)
		GetDlgItem(IDC_BT_SAVE)->EnableWindow(TRUE);
	else
		GetDlgItem(IDC_BT_SAVE)->EnableWindow(FALSE);

	GetDlgItem(IDC_BT_SET_FORMAT)->EnableWindow(TRUE);
	GetDlgItem(IDC_BT_GET)->EnableWindow(TRUE);
	GetDlgItem(IDC_CANCEL)->EnableWindow(TRUE);
}

void CImportUserDlg::AddUserData()
{
	CString strText;
	int tmp = 0;

	char d_textFace[SIZE_FACE*2];		
	BYTE d_Face[SIZE_FACE];					unsigned long l_Face;
	unsigned char * pDecodeData = NULL;

	GetDlgItem(IDC_BT_SET_FORMAT)->EnableWindow(FALSE);
	GetDlgItem(IDC_BT_GET)->EnableWindow(FALSE);
	GetDlgItem(IDC_CANCEL)->EnableWindow(FALSE);
	GetDlgItem(IDC_BT_SAVE)->EnableWindow(FALSE);
	
	for(int i = 0; i < m_list.GetItemCount(); i ++)
	{
		m_list.EnsureVisible(i, FALSE);
		m_list.SetItemState(i, LVIS_SELECTED, LVIS_SELECTED);	

		if(m_list.GetCheck(i) == FALSE) continue;
		
		InitData();
		int cntCard = 0;
		for(int j = 0; j < sc.arraryIndex; j ++)
		{
			switch(sc.arrayCSVFormat[j])
			{
				case TNU_USERID: // UserID
					strText = m_list.GetItemText(i, j+1);
					if(strText.GetLength() > 0) d_id = atoi(strText.GetBuffer(0)); break;
				case TNU_NAME: // 사용자 이름
					m_list.GetItemText(i, j+1, d_name, sizeof(d_name)); break;
				case TNU_UNIQUEID: // 사원번호
					m_list.GetItemText(i, j+1, d_unique, sizeof(d_unique)); break;
				case TNU_BRANCH: // 사업장
					m_list.GetItemText(i, j+1, d_office, sizeof(d_office)); if(strncmp(d_office, NONE_DEFINED, SIZE_CODE4)==0) sprintf(d_office,NONE_DEFINED); 
					// 사업장 코드만 뽑아낸다. (2013.03.05 이재우 버그 수정. 기존 사업장 코드 4바이트에서 30바이트로 수정되면서 발생한 버그임)
					strText = d_office; tmp = strText.Find(":", 0);	if(tmp >= 0) d_office[tmp-1] = 0; 
					break;
				case TNU_DEPARTMENT: // 부서
					m_list.GetItemText(i, j+1, d_post, sizeof(d_post)); if(strncmp(d_post, NONE_DEFINED, SIZE_CODE4)==0) sprintf(d_post,NONE_DEFINED); 
					strText = d_post; tmp = strText.Find(":", 0);	if(tmp >= 0) d_post[tmp-1] = 0; 
					break;
				case TNU_TITLE:
					m_list.GetItemText(i, j+1, d_staff, sizeof(d_staff)); if(strncmp(d_staff, NONE_DEFINED, SIZE_CODE4)==0) sprintf(d_staff,NONE_DEFINED); 
					strText = d_staff; tmp = strText.Find(":", 0);	if(tmp >= 0) d_staff[tmp-1] = 0; 
					break;
				case TNU_AUTHORITY:
					m_list.GetItemText(i, j+1, d_authority, sizeof(d_authority)); if(strncmp(d_authority, NONE_DEFINED, SIZE_CODE4)==0) sprintf(d_authority,NONE_DEFINED); 
					strText = d_authority; tmp = strText.Find(":", 0);	if(tmp >= 0) d_authority[tmp-1] = 0; 
					break;
				case TNU_ACCESSGROUP:
					m_list.GetItemText(i, j+1, d_accessgroup, sizeof(d_accessgroup)); if(strncmp(d_accessgroup, NONE_DEFINED, SIZE_CODE4)==0) sprintf(d_accessgroup,NONE_DEFINED); 
					strText = d_accessgroup; tmp = strText.Find(":", 0);	if(tmp >= 0) d_accessgroup[tmp-1] = 0; 
					break;
				case TNU_CODE_TA:
					m_list.GetItemText(i, j+1, d_work, sizeof(d_work)); if(strncmp(d_work, NONE_DEFINED, SIZE_CODE4)==0) sprintf(d_work,NONE_DEFINED); 
					strText = d_work; tmp = strText.Find(":", 0);	if(tmp >= 0) d_work[tmp-1] = 0; 
					break;
				case TNU_CODE_MEAL:
					m_list.GetItemText(i, j+1, d_meal, sizeof(d_meal)); if(strncmp(d_meal, NONE_DEFINED, SIZE_CODE4)==0) sprintf(d_meal,NONE_DEFINED); 
					strText = d_meal; tmp = strText.Find(":", 0);	if(tmp >= 0) d_meal[tmp-1] = 0; 
					break;
				case TNU_CODE_PAYROLL:
					m_list.GetItemText(i, j+1, d_money, sizeof(d_money)); if(strncmp(d_money, NONE_DEFINED, SIZE_CODE4)==0) sprintf(d_money,NONE_DEFINED); 
					strText = d_money; tmp = strText.Find(":", 0);	if(tmp >= 0) d_money[tmp-1] = 0; 
					break;
				case TNU_AUTH_TYPE:
					strText = m_list.GetItemText(i, j+1);
					if(strText.GetLength() > 0)
					{
#if 1	//인증수단 확장
						USER_PROPERTY up;			memset(&up, 0x00, sizeof(USER_PROPERTY));
						USER_PROPERTY_EX up_ex;		memset(&up_ex, 0x00, sizeof(USER_PROPERTY_EX));			
						BYTE data[2];				memset(&data, 0x00, sizeof(data));

						if( strText.Find("FP"/*theApp.multiLang->GetTextItem(TDC_FINGERPRINT)*/) >= 0 )			up.finger = 1;
						if( strText.Find("FP-CARD"/*theApp.multiLang->GetTextItem(TDS_RESULT_TYPE2)*/) >= 0 )		up.fpcard = 1;
						if( strText.Find("PW"/*theApp.multiLang->GetTextItem(TDS_PASSWORD)*/) >= 0 )			up.password = 1;
						if( strText.Find("CARD"/*theApp.multiLang->GetTextItem(TDS_RESULT_TYPE3)*/) >= 0 )		up.card = 1;
						if( strText.Find("FACE"/*theApp.multiLang->GetTextItem(TDC_FACE)*/) >= 0 )				up_ex.face = 1;
						if( strText.Find("IMKEY"/*theApp.multiLang->GetTextItem(TDC_MOBILEKEY)*/) >= 0 )			up_ex.mobilekey = 1;
						if( strText.Find("Iris") >=0 )				up_ex.iris = 1;
						if( strText.Find("and") >= 0 )				up.operation = 1;

						//지문 identify 체크
						strText = m_list.GetItemText(i, TNU_IDENTIFY);
						if(strText == theApp.multiLang->GetTextItem(TDS_RESULT_TYPE1)) up.identify = 0; // 1:1
						else up.identify = 1; // 1:N
						
						//얼굴 face identify 체크는 별도컬럼에서 처리함.

						memcpy(&data[0], &up, sizeof(USER_PROPERTY));
						memcpy(&data[1], &up_ex, sizeof(USER_PROPERTY_EX));
						memcpy(&d_authvalue, &data, sizeof(data));
#else
						if(strText == AUTHTYPE_01_FP) d_accesstype = 0;
						else if(strText == AUTHTYPE_02_FP_CARD)d_accesstype = 1;
						else if(strText == AUTHTYPE_03_PW)d_accesstype = 2;
						else if(strText == AUTHTYPE_04_CD)d_accesstype = 3;
						else if(strText == AUTHTYPE_05_CD_OR_FP)d_accesstype = 4;
						else if(strText == AUTHTYPE_06_CD_AND_FP)d_accesstype = 5;
						else if(strText == AUTHTYPE_07_CD_OR_PW)d_accesstype = 6;
						else if(strText == AUTHTYPE_08_CD_AND_PW)d_accesstype = 7;
						else if(strText == AUTHTYPE_09_ID_OR_CD_AND_FP)d_accesstype = 8;
						else if(strText == AUTHTYPE_10_ID_OR_CD_AND_PW)d_accesstype = 9;
						else if(strText == AUTHTYPE_11_FP_AND_PW)d_accesstype = 10;
						else if(strText == AUTHTYPE_12_FP_OR_PW)d_accesstype = 11;
						else if(strText == AUTHTYPE_13_CD_AND_PW_AND_FP)d_accesstype = 12;

						else if(strText == AUTHTYPE_14_FA)d_accesstype = 13;
						else if(strText == AUTHTYPE_15_FA_OR_PW)d_accesstype = 14;
						else if(strText == AUTHTYPE_16_CD_OR_FA)d_accesstype = 15;
						else if(strText == AUTHTYPE_17_FP_OR_FA)d_accesstype = 16;
						else if(strText == AUTHTYPE_18_CD_OR_FP_OR_FA)d_accesstype = 17;
						else if(strText == AUTHTYPE_19_CD_AND_FA)d_accesstype = 18;
						else if(strText == AUTHTYPE_20_ID_FA_OR_CD_FA)d_accesstype = 19;
						else if(strText == AUTHTYPE_21_FP_AND_FA)d_accesstype = 20;
						else if(strText == AUTHTYPE_22_FA_AND_PW)d_accesstype = 21;
						else if(strText == AUTHTYPE_23_CD_AND_FP_AND_FA)d_accesstype = 22;
						else if(strText == AUTHTYPE_24_CD_AND_FA_AND_PW)d_accesstype = 23;
						else if(strText == AUTHTYPE_25_FP_AND_FA_AND_PW)d_accesstype = 24;
						else if(strText == AUTHTYPE_26_CD_AND_FP_AND_FA_AND_PW)d_accesstype = 25;
						else d_accesstype = 6; // 기본은 카드 or 비비밀번호
#endif	//_인증수단 확장
					}
					break;
				case TNU_EXCEPTPASSBACK:
					strText = m_list.GetItemText(i, j+1);
					if(strText == "N") d_exceptpassback = 0; // No
					else d_exceptpassback = 1; // Yes
				case TNU_IDENTIFY:
					strText = m_list.GetItemText(i, j+1);
					if(strText == theApp.multiLang->GetTextItem(TDS_RESULT_TYPE1)) d_identify = 0; // 1:1
					else d_identify = 1; // 1:N
					break;
				case TNU_AUTH_PWD:
					m_list.GetItemText(i, j+1, d_password, sizeof(d_password)); break;
				case TNU_CARD:
					strText = m_list.GetItemText(i, j+1);
					// 카드번호 낱개로 분리
					if(strText.GetLength() > 0)
					{
						char seps[]   = ":";
						char *token;
						token = strtok(strText.GetBuffer(0), seps);
						while( token != NULL && cntCard < MAX_REG_CARD )
						{
							// Add Item to List
							if(strlen(token) > 0)
							{
								strCardNum[cntCard] = token;
								cntCard++;
							}
							// Get next token: 
							token = strtok( NULL, seps );
						}
					}
					break;
				case TNU_FP:
					m_list.GetItemText(i, j+1, d_textfir, sizeof(d_textfir)); break;
					break;
				case TNU_LOGON_PWD:
					m_list.GetItemText(i, j+1, d_logonPwd, sizeof(d_logonPwd)); break;
					//l_logonPwd = toSHA256(d_logonPwd, d_logonPwd, sizeof(d_logonPwd));
					if(sc.encryptedUserinfo)
					{
						CString strTemp;
						strTemp.Format("%s", d_logonPwd);
						//char szTemp[64]; memset(szTemp,0,sizeof szTemp);		
						EncrytoString(d_logonPwd, strTemp);
						//l_remotepwd = sprintf(d_remotepwd, szTemp);
					}					

				case TNU_FACEIDENTIFY:
					strText = m_list.GetItemText(i, j+1);
					if(strText == theApp.multiLang->GetTextItem(TDS_RESULT_TYPE6)) d_faceidentify = 0; // 1:1
					else d_faceidentify = 1; // 1:N
					break;
				case TNU_AUTH_FACE:
					memset(&d_textFace, 0x00, sizeof(d_textFace));
					m_list.GetItemText(i, j+1, d_textFace, sizeof(d_textFace));						
					break;
			
			}
		}


		BYTE retVal;
		DWORD dwLen;
		char szQuery[1024];
		sprintf(szQuery, "where L_ID = %d", d_id);
		retVal = theApp.udb.dbRecordRead("tUser", 1, szQuery, "C_Name", COL_VCHAR, d_name, sizeof(d_name), &dwLen);
		if(retVal == RSP_OK)
		{
			m_list.SetItemText(i, sc.arraryIndex+1, theApp.multiLang->GetTextItem(TDS_DUPLICATE));
			continue;
		}
		if(strlen(d_unique) > 0)
		{
			retVal = DBRecordGetNameWithUnique("tUser", d_unique, d_name, sizeof d_name);
			if(retVal == RSP_OK)
			{
				m_list.SetItemText(i, sc.arraryIndex+1, theApp.multiLang->GetTextItem(TDS_DUPLICATE));
				continue;
			}
		}
		
		bool bResult = true;
		theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_OFF);
		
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
					"L_FaceIdentify", COL_LONG, &d_faceidentify, sizeof(LONG),
					"C_Password", COL_VCHAR, d_password, strlen(d_password),
					"L_Identify", COL_LONG, &d_identify, sizeof(LONG), 
					"L_VerifyLevel", COL_LONG, &d_verifylevel, sizeof(LONG),
					"C_AccessGroup", COL_CHAR, d_accessgroup, strlen(d_accessgroup),
					"C_PassbackStatus", COL_CHAR, d_passbackstatus, l_passbackstatus,
					"L_IsNotice", COL_LONG, &d_isnotice, l_isnotice,
					"C_Notice", COL_VCHAR, d_notice, l_notice,
					"L_ExceptPassback", COL_LONG, &d_exceptpassback, l_exceptpassback,
#ifdef _CRYPTO
					"P_RemotePW", COL_VCHAR, d_logonPwd, strlen(d_logonPwd)
#else
					"C_RemotePW", COL_VCHAR, d_logonPwd, strlen(d_logonPwd)
#endif
					);
		if(retVal != RSP_OK)
		{
			m_list.SetItemText(i, sc.arraryIndex+1, theApp.multiLang->GetTextItem(TDS_FAIL));
			bResult = false;
			goto LABEL_NEXT;
		}
		// 사원정보 등록
		retVal = theApp.udb.dbRecordWrite("tEmploye", 12,
					"L_UID", COL_LONG, &d_id, l_id,
					"C_Office", COL_VCHAR, d_office, strlen(d_office),
					"C_Post", COL_VCHAR, d_post, strlen(d_post),
					"C_Staff", COL_VCHAR, d_staff, strlen(d_staff),
					"C_Authority", COL_CHAR, d_authority, strlen(d_authority),
					"C_Work", COL_CHAR, d_work, strlen(d_work),
					"C_Meal", COL_CHAR, d_meal, strlen(d_meal),
					"C_Money", COL_CHAR, d_money, strlen(d_money),
					"C_Phone", COL_VCHAR, d_phone, strlen(d_phone),
					"C_Email", COL_VCHAR, d_email, strlen(d_email),
					"C_Address", COL_VCHAR, d_address, strlen(d_address),
					"C_Remark", COL_VCHAR, d_remark, strlen(d_remark));
		if(retVal != RSP_OK)
		{
			m_list.SetItemText(i, sc.arraryIndex+1, theApp.multiLang->GetTextItem(TDS_FAIL));
			bResult = false;
			goto LABEL_NEXT;
		}

	
		// 카드 정보 등록(리스트에서 직접 처리함.)
		if(cntCard > 0)
		{
			long UserID;
			bool bDuplicate = false;
			for(int i=0; i<cntCard;i++)
			{
				sprintf(szQuery, "where C_CardNum = '%s'", strCardNum[i]);
				retVal = theApp.udb.dbRecordRead("iUserCard", 1, szQuery, "L_UID", COL_LONG, &UserID, sizeof(LONG), &dwLen);
				if(retVal == RSP_OK) bDuplicate = true;
				else if(retVal == RSP_NODATA)
				{
					retVal = theApp.udb.dbRecordWrite("iUserCard", 2,
						"C_CardNum", COL_VCHAR, strCardNum[i], strlen(strCardNum[i]),
						"L_UID", COL_LONG, &d_id, sizeof(LONG));
				}
				if(retVal == RSP_ERROR)
				{
					m_list.SetItemText(i, sc.arraryIndex+1, theApp.multiLang->GetTextItem(TDS_FAIL));
					bResult = false;
					goto LABEL_NEXT;
				}
			}

			if(bDuplicate) // 카드 중복 있음
			{
				m_list.SetItemText(i, sc.arraryIndex+1, theApp.multiLang->GetTextItem(TDS_FAIL_CARDDUPLICATE));
				bResult = false;
				goto LABEL_NEXT;
			}
		}

		// 지문 정보 입력
		if(strlen(d_textfir) > 0)
		{
			long	d_iswidechar = 0; // Nomal Type

			retVal = theApp.udb.dbRecordWrite("iUserFinger", 3,
				"L_UID", COL_LONG, &d_id, sizeof(LONG),
				"L_IsWideChar", COL_LONG, &d_iswidechar, sizeof(LONG),
				"B_TextFIR", COL_LVBINARY, d_textfir, strlen(d_textfir));
			if(retVal != RSP_OK)
			{
				m_list.SetItemText(i, sc.arraryIndex+1, theApp.multiLang->GetTextItem(TDS_FAIL));
				bResult = false;
				goto LABEL_NEXT;
			}
		}

		if(strlen(d_textFace) > 0)
		{
			unsigned char *pEncodeData = NULL;
//			pEncodeData = d_textFace;
			pDecodeData = __base64_decode((unsigned char *)d_textFace, strlen(d_textFace), &l_Face);
			memcpy(d_Face, pDecodeData, l_Face);
			retVal = theApp.udb.dbRecordWrite("iUserFace", 2, 
				"L_UID", COL_LONG, &d_id, sizeof(LONG),
				"B_Face", COL_LVBINARY, d_Face, l_Face);
			if(retVal != RSP_OK)
			{
				m_list.SetItemText(i, sc.arraryIndex + 1, theApp.multiLang->GetTextItem(TDS_FAIL));
				bResult = false;
				goto LABEL_NEXT; 
			}
		}

LABEL_NEXT:
		if(bResult)
		{
			theApp.udb.dbExecuteTransact(SQL_COMMIT);

			m_list.SetItemText(i, sc.arraryIndex+1, theApp.multiLang->GetTextItem(TDS_SUCCESS));
			m_list.SetCheck(i, FALSE);
			DBSaveAuditServerLog(sc.logon.uid, JOB_CLASS_EMPLOYE, JOB_PROC_MODIFY, Val2Str(d_id, sc.uidCipher));
			// View List Update
			((CViewEmploye*)theApp.pChildView[VIEW_EMPLOYE])->ModifyViewItemWithID(d_id, false);
			CHANGED_USERDATA_PROPERTY_1 up1; memset(&up1, 0, sizeof(CHANGED_USERDATA_PROPERTY_1));
			if(cntCard) up1.rfid = 1;
			if(strlen(d_textfir) > 0) up1.finger = 1;
			BroadcastClientModify(JOB_CLASS_EMPLOYE, JOB_PROC_INSERT, d_id, &up1, 0);
		}
		else
		{
			theApp.udb.dbExecuteTransact(SQL_ROLLBACK);
		}
		theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_ON);
	}
	
	GetDlgItem(IDC_BT_SET_FORMAT)->EnableWindow(TRUE);
	GetDlgItem(IDC_BT_GET)->EnableWindow(TRUE);
	GetDlgItem(IDC_CANCEL)->EnableWindow(TRUE);
	GetDlgItem(IDC_BT_SAVE)->EnableWindow(TRUE);
}

void CImportUserDlg::OnClose() 
{
	// TODO: Add your message handler code here and/or call default
	
	if(bThreadRun == TRUE)
	{
		return ;
	}
	
	CDialog::OnClose();
}

BOOL CImportUserDlg::PreTranslateMessage(MSG* pMsg) 
{
	// TODO: Add your specialized code here and/or call the base class
	
	if(pMsg->message == WM_KEYDOWN)
	{
		if(pMsg->wParam == VK_ESCAPE || pMsg->wParam == VK_RETURN)
		{
			return TRUE;
		}
	}

	return CDialog::PreTranslateMessage(pMsg);
}
