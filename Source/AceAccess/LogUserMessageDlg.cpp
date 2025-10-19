// LogUserMessageDlg.cpp : implementation file
//

#include "stdafx.h"
#include APP_HEADER_FILE
#include "LogUserMessageDlg.h"
#include "GlobalFunc.h"
#include "ViewEmploye.h"
#include "LogSearchMainDlg.h"
#include "../Common/UCMultiLang/UCMultiLang.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

extern System_Config	sc;

/////////////////////////////////////////////////////////////////////////////
// CLogUserMessageDlg dialog


CLogUserMessageDlg::CLogUserMessageDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CLogUserMessageDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CLogUserMessageDlg)
	m_status = _T("");
	//}}AFX_DATA_INIT
}


void CLogUserMessageDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CLogUserMessageDlg)
	DDX_Control(pDX, IDC_BT_RESET_COLUMN, m_btResetColumn);
	DDX_Control(pDX, IDC_LC_LIST, m_lclist);
	DDX_Text(pDX, IDC_STATUS, m_status);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CLogUserMessageDlg, CDialog)
	//{{AFX_MSG_MAP(CLogUserMessageDlg)
	ON_WM_CTLCOLOR()
	ON_BN_CLICKED(IDC_BT_RESET_COLUMN, OnBtResetColumn)
	ON_WM_DESTROY()
	ON_BN_CLICKED(IDC_BT_SEARCH, OnBtSearch)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CLogUserMessageDlg message handlers
BOOL CLogUserMessageDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	pDlg = (CLogSearchMainDlg*)GetParent()->GetParent();
	((CLogSearchMainDlg*)pDlg)->pTabDlg[7] = this;

	RefreshControls();
	
	m_lclist.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT | LVS_EX_HEADERDRAGDROP);
	m_lclist.InsertColumn(0, "", LVCFMT_CENTER);
	m_lclist.InsertColumn(1, theApp.multiLang->GetTextItem(TDS_ID), LVCFMT_CENTER);
	m_lclist.InsertColumn(2, theApp.multiLang->GetTextItem(TDS_NAME), LVCFMT_CENTER);
	m_lclist.InsertColumn(3, theApp.multiLang->GetTextItem(TDS_BRANCH), LVCFMT_CENTER);
	m_lclist.InsertColumn(4, "FpCnt", LVCFMT_CENTER);
	m_lclist.InsertColumn(5, "User Message", LVCFMT_LEFT);
	m_lclist.SetRowHeight(16);

	if(!LoadListColumnWidth(m_lclist, "LogUserMessageDlg")) OnBtResetColumn();

	m_status = "";

	UpdateData(FALSE);

	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CLogUserMessageDlg::OnDestroy() 
{
	SaveListColumnWidth(m_lclist, "LogUserMessageDlg");

	CDialog::OnDestroy();
}

void CLogUserMessageDlg::OnBtResetColumn() 
{
	m_lclist.SetColumnWidth(0, 0);
	m_lclist.SetColumnWidth(1, 80);
	m_lclist.SetColumnWidth(2, 150);
	m_lclist.SetColumnWidth(3, 200);
	m_lclist.SetColumnWidth(4, 60);
	m_lclist.SetColumnWidth(5, 350);
}

void CLogUserMessageDlg::RefreshControls()
{
	GetDlgItem(IDC_BT_SEARCH)->SetWindowText(theApp.multiLang->GetTextItem(TDM_SEARCH));
	GetDlgItem(IDC_BT_RESET_COLUMN)->SetWindowText(theApp.multiLang->GetTextItem(TDM_RESET_COLUMN));

	m_btResetColumn.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
}

void CLogUserMessageDlg::OnBtSearch() 
{
	// 실제 데이타 조회
	UpdateData(TRUE);
	m_lclist.DeleteAllItems();

	bool bResult = true;
	BYTE retVal;
	// User Message 있는 사람조회하여 List 추가(View Employe에 있는조건)
	CString strQ;
	strQ.Format("where C_UserMessage <> '' order by L_ID");

	long d_uid;							long l_uid;
	char d_name[SIZE_NAME+1];			long l_name;
	char d_msg[SIZE_MESSAGE+1];			long l_msg;
	CString strBranch;

	int idx = 0;
	retVal = theApp.udb.dbFetchRead("tUser", 3, strQ,
				"L_ID", COL_LONG, &d_uid, sizeof(d_uid), &l_uid,
				"C_Name", COL_VCHAR, d_name, sizeof(d_name), &l_name,
				"C_UserMessage", COL_VCHAR, d_msg, sizeof(d_msg), &l_msg);
	while(retVal == RSP_OK)
	{
		d_uid = 0;
		memset(d_name, 0x00, sizeof(d_name));
		memset(d_msg, 0x00, sizeof(d_msg));

		retVal = theApp.udb.dbFetchGet();
		if(retVal == RSP_OK)
		{
			if(d_uid < 0) continue;
			int nItem = ((CViewEmploye*)theApp.pChildView[VIEW_EMPLOYE])->GetListItemWithID(d_uid, EMP_OFFICE, strBranch);
			if(nItem < 0) continue;
			// 리스트 추가
			m_lclist.InsertItem(idx, "");
			m_lclist.SetItemText(idx, 1, Val2Str(d_uid, sc.uidCipher));
			m_lclist.SetItemText(idx, 2, d_name);
			m_lclist.SetItemText(idx, 3, strBranch);
			m_lclist.SetItemText(idx, 5, d_msg);
			idx ++;
		}
	}
	if(retVal == RSP_ERROR)
	{
		theApp.udb.ErrorMessage("[FR:tUser] Fail to get User Mesage.!!!");
		bResult = false;
	}
	retVal = theApp.udb.dbFetchEnd();

	if(!bResult) return;

	// List의 사원에 대해 지문 갯수 조회
	UCBioAPI_FIR_TEXTENCODE	TextFIR;
	UCBioAPI_INPUT_FIR InputFIR;
	UCBioAPI_EXPORT_DATA ExportData;
	char d_textfir[SIZE_FINGER+1];		long l_textfir;
	long d_wideChar;					long l_wideChar;
	long	nFpCount;
	CString strFpCount;

	long nCount = m_lclist.GetItemCount();
	for(idx=0; idx<nCount; idx++)
	{
		l_textfir = 0;
		strQ.Format("where L_UID = %d", atol(m_lclist.GetItemText(idx, 1)));
		retVal = theApp.udb.dbRecordRead("iUserFinger", 2, strQ,
					"L_IsWideChar", COL_LONG, &d_wideChar, sizeof LONG, &l_wideChar,
					"B_TextFIR", COL_LVBINARY, d_textfir, sizeof d_textfir, &l_textfir);
		if(retVal == RSP_ERROR)
		{
			theApp.udb.ErrorMessage("[R:iUserFinger] Fail to get Finger Info.!!!");
			bResult = false;
			break;
		}
		// 지문 갯수 얻기
		nFpCount = 0;
		if(l_textfir > 0)
		{
			TextFIR.IsWideChar = d_wideChar;
			TextFIR.TextFIR = (char*)d_textfir;

			InputFIR.Form = UCBioAPI_FIR_FORM_TEXTENCODE;
			InputFIR.InputFIR.TextFIR = &TextFIR;
			DWORD dwRet;
			if(sc.TemplateFormat == UCBioAPI_TEMPLATE_FORMAT_UNION400) // UNION type (400)
				dwRet = UCBioAPI_FIRToTemplate(sc.hUCBioAPI, &InputFIR, &ExportData, UCBioAPI_TEMPLATE_TYPE_SIZE400);
			else if(sc.TemplateFormat == UCBioAPI_TEMPLATE_FORMAT_ISO500) // ISO Standard (500)
				dwRet = UCBioAPI_FIRToTemplate(sc.hUCBioAPI, &InputFIR, &ExportData, UCBioAPI_TEMPLATE_TYPE_SIZE500);
			else if(sc.TemplateFormat == UCBioAPI_TEMPLATE_FORMAT_ISO600) // ISO Extend (600)
				dwRet = UCBioAPI_FIRToTemplate(sc.hUCBioAPI, &InputFIR, &ExportData, UCBioAPI_TEMPLATE_TYPE_SIZE600);
			else  // 기본 UNION Type
				dwRet = UCBioAPI_FIRToTemplate(sc.hUCBioAPI, &InputFIR, &ExportData, UCBioAPI_TEMPLATE_TYPE_SIZE400);
			nFpCount = ExportData.FingerNum;
			dwRet = UCBioAPI_FreeExportData(&ExportData);
		}
		strFpCount.Format("%d", nFpCount);
		m_lclist.SetItemText(idx, 4, strFpCount);
	}

	if(bResult) 
	{
		m_status.Format(theApp.multiLang->GetTextItem(TDF_RESULT_SEARCH), m_lclist.GetItemCount());
	}
	UpdateData(FALSE);
}

HBRUSH CLogUserMessageDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}



BOOL CLogUserMessageDlg::PreTranslateMessage(MSG* pMsg) 
{
	if(pMsg->message == WM_KEYDOWN && pMsg->wParam == 0x1B) return FALSE; // ESC key시 전체 닫음
	
	return CDialog::PreTranslateMessage(pMsg);
}

