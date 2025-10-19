// SearchMethodDlg.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "SearchMethodDlg.h"
#include "ViewEmploye.h"
#include "ViewVisitor.h"
#include "ViewBlacklist.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CSearchMethodDlg dialog


CSearchMethodDlg::CSearchMethodDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CSearchMethodDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CSearchMethodDlg)
	//}}AFX_DATA_INIT
}


void CSearchMethodDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CSearchMethodDlg)
	DDX_Control(pDX, IDC_BT_SEARCH, m_btSearch);
	DDX_Control(pDX, IDC_BT_CLOSE, m_btClose);
	DDX_Control(pDX, IDC_LC_LIST, m_lcList);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CSearchMethodDlg, CDialog)
	//{{AFX_MSG_MAP(CSearchMethodDlg)
	ON_WM_DESTROY()
	ON_BN_CLICKED(IDC_BT_SEARCH, OnBtSearch)
	ON_BN_CLICKED(IDC_BT_CLOSE, OnBtClose)
	ON_WM_CTLCOLOR()
	ON_EN_SETFOCUS(IDC_EDIT_FIND, OnSetfocusEditFind)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CSearchMethodDlg message handlers

BOOL CSearchMethodDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	GetDlgItem(IDC_ST_FIND)->SetWindowText(theApp.multiLang->GetTextItem(TDC_FIND));
	GetDlgItem(IDC_BT_SEARCH)->SetWindowText(theApp.multiLang->GetTextItem(TDM_SEARCH));
	GetDlgItem(IDC_BT_CLOSE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_CLOSE));
	GetDlgItem(IDC_EDIT_FIND)->SetWindowText(theApp.multiLang->GetTextItem(TDS_INPUT_ID_OR_NAME_UNIQUEID));

	m_btSearch.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btClose.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);


	m_strAuthArray.Add(AUTHTYPE_01_FP);
	m_strAuthArray.Add(AUTHTYPE_02_FP_CARD);
	m_strAuthArray.Add(AUTHTYPE_03_PW);
	m_strAuthArray.Add(AUTHTYPE_04_CD);
	m_strAuthArray.Add(AUTHTYPE_05_CD_OR_FP);
	m_strAuthArray.Add(AUTHTYPE_06_CD_AND_FP);
	m_strAuthArray.Add(AUTHTYPE_07_CD_OR_PW);
	m_strAuthArray.Add(AUTHTYPE_08_CD_AND_PW);
	m_strAuthArray.Add(AUTHTYPE_09_ID_OR_CD_AND_FP);
	m_strAuthArray.Add(AUTHTYPE_10_ID_OR_CD_AND_PW);
	m_strAuthArray.Add(AUTHTYPE_11_FP_AND_PW);
	m_strAuthArray.Add(AUTHTYPE_12_FP_OR_PW);
	m_strAuthArray.Add(AUTHTYPE_13_CD_AND_PW_AND_FP);

	m_strAuthArray.Add(AUTHTYPE_14_FA);
	m_strAuthArray.Add(AUTHTYPE_15_FA_OR_PW);
	m_strAuthArray.Add(AUTHTYPE_16_CD_OR_FA);
	m_strAuthArray.Add(AUTHTYPE_17_FP_OR_FA);
	m_strAuthArray.Add(AUTHTYPE_18_CD_OR_FP_OR_FA);
	m_strAuthArray.Add(AUTHTYPE_19_CD_AND_FA);
	m_strAuthArray.Add(AUTHTYPE_20_ID_FA_OR_CD_FA);
	m_strAuthArray.Add(AUTHTYPE_21_FP_AND_FA);
	m_strAuthArray.Add(AUTHTYPE_22_FA_AND_PW);
	m_strAuthArray.Add(AUTHTYPE_23_CD_AND_FP_AND_FA);
	m_strAuthArray.Add(AUTHTYPE_24_CD_AND_FA_AND_PW);
	m_strAuthArray.Add(AUTHTYPE_25_FP_AND_FA_AND_PW);
	m_strAuthArray.Add(AUTHTYPE_26_CD_AND_FP_AND_FA_AND_PW);

	if(jobType == JOB_CLASS_EMPLOYE)
	{
		SetWindowText(theApp.multiLang->GetTextItem(TDC_SEARCH_METHOD_EMPLOYE));
		m_lcList.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT);
		m_lcList.InsertColumn(1, theApp.multiLang->GetTextItem(TDS_ID), LVCFMT_CENTER, 80);
		m_lcList.InsertColumn(2, theApp.multiLang->GetTextItem(TDS_NAME), LVCFMT_CENTER, 100);
		m_lcList.InsertColumn(3, theApp.multiLang->GetTextItem(TDS_UNIQUEID), LVCFMT_CENTER, 90);
		m_lcList.InsertColumn(4, theApp.multiLang->GetTextItem(TDS_AUTH_TYPE), LVCFMT_CENTER, 80);
		m_lcList.InsertColumn(5, theApp.multiLang->GetTextItem(TDC_AUTH_PWD), LVCFMT_CENTER, 70);
		m_lcList.InsertColumn(6, theApp.multiLang->GetTextItem(TDC_CARD), LVCFMT_CENTER, 70);
		m_lcList.InsertColumn(7, theApp.multiLang->GetTextItem(TDC_FP), LVCFMT_CENTER, 70);

		DisplayEmployeList();
	}
	else // if(jobType == JOB_CLASS_VISITOR)
	{
		SetWindowText(theApp.multiLang->GetTextItem(TDC_SEARCH_METHOD_VISITOR));
		m_lcList.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT);
		m_lcList.InsertColumn(1, theApp.multiLang->GetTextItem(TDS_ID), LVCFMT_CENTER, 80);
		m_lcList.InsertColumn(2, theApp.multiLang->GetTextItem(TDS_NAME), LVCFMT_CENTER, 100);
		m_lcList.InsertColumn(3, theApp.multiLang->GetTextItem(TDS_SOCIALID), LVCFMT_CENTER, 90);
		m_lcList.InsertColumn(4, theApp.multiLang->GetTextItem(TDS_AUTH_TYPE), LVCFMT_CENTER, 80);
		m_lcList.InsertColumn(5, theApp.multiLang->GetTextItem(TDC_AUTH_PWD), LVCFMT_CENTER, 70);
		m_lcList.InsertColumn(6, theApp.multiLang->GetTextItem(TDC_CARD), LVCFMT_CENTER, 70);
		m_lcList.InsertColumn(7, theApp.multiLang->GetTextItem(TDC_FP), LVCFMT_CENTER, 70);

		DisplayVisitorList();
	}
	m_lcList.SetRowHeight(16);

	return TRUE;  // return TRUE unless you set the focus to a control
}

void CSearchMethodDlg::OnDestroy() 
{
	m_strAuthArray.RemoveAll();

	CDialog::OnDestroy();
}

void CSearchMethodDlg::DisplayEmployeList()
{
	int nCount = 0;
	int nTotal = pViewList->GetItemCount();
	for(int idx=0; idx<nTotal; idx++)
	{
		// 정보 복사
		m_lcList.InsertItem(nCount, "");
		m_lcList.SetItemText(nCount, 0, pViewList->GetItemText(idx, EMP_ID));
		m_lcList.SetItemText(nCount, 1, pViewList->GetItemText(idx, EMP_NAME));
		m_lcList.SetItemText(nCount, 2, pViewList->GetItemText(idx, EMP_UNIQUE));
		nCount++;
	}
}

void CSearchMethodDlg::DisplayVisitorList()
{
	int nCount = 0; 
	int nTotal = pViewList->GetItemCount();
	for(int idx=0; idx<nTotal; idx++)
	{
		// 정보 복사
		m_lcList.InsertItem(nCount, "");
		m_lcList.SetItemText(nCount, 0, pViewList->GetItemText(idx, VST_ID));
		m_lcList.SetItemText(nCount, 1, pViewList->GetItemText(idx, VST_NAME));
		m_lcList.SetItemText(nCount, 2, pViewList->GetItemText(idx, VST_UNIQUE));
		nCount++;
	}
}

void CSearchMethodDlg::OnBtSearch() 
{
	bool bResult = true;
	CString strQ;
	BYTE	retVal;
	CString	strPwd;

	long	uid;
	long	nFpCount;
	long	nCardCount;

	UCBioAPI_FIR_TEXTENCODE	TextFIR;
	UCBioAPI_INPUT_FIR InputFIR;
	UCBioAPI_EXPORT_DATA ExportData;

	//long d_authType;					long l_authType;
	long d_authvalue;					long l_authvalue;
	USER_PROPERTY	up;
	USER_PROPERTY_EX up_ex;
	BYTE byData[2];
	
	char d_card[SIZE_CARDNUM+1];		long l_card;
	char d_textfir[SIZE_FINGER+1];		long l_textfir;
	char d_authPwd[SIZE_PASSWORD+1];	long l_authPwd;
	long d_wideChar;					long l_wideChar;
	CString str;

	// 리스트의 모든 UID에 대한 인증수단 출력
	int nCount = m_lcList.GetItemCount(); 
	for(int idx=0; idx<nCount; idx++)
	{
		uid = atol(m_lcList.GetItemText(idx, 0));

		// 비밀번호
		//d_authType = 0;
		d_authvalue = 0;
		memset(&up, 0x00, sizeof(USER_PROPERTY));
		memset(&up_ex, 0x00, sizeof(USER_PROPERTY_EX));

		memset(d_authPwd, 0x00, sizeof(d_authPwd));
		strQ.Format("where L_ID = %d", uid);
		retVal = theApp.udb.dbRecordRead("tUser", 2, strQ,
		//			"L_AccessType", COL_LONG, &d_authType, sizeof d_authType, &l_authType,
					"L_AuthValue", COL_LONG, &d_authvalue, sizeof(LONG), &l_authvalue,
					"C_Password", COL_VCHAR, d_authPwd, sizeof d_authPwd, &l_authPwd);
		if(retVal == RSP_ERROR)
		{
			bResult = false;
			str = "Error";
			m_lcList.SetItemText(idx, 3, str);
			m_lcList.SetItemText(idx, 4, str);
		}
		else
		{
			//m_lcList.SetItemText(idx, 3, m_strAuthArray.GetAt(d_authType));
			m_lcList.SetItemText(idx, 3, GetAuthTypeFromAuthValue(d_authvalue));
			memcpy(&byData, &d_authvalue, sizeof(byData));
			memcpy(&up, &byData[0], sizeof(USER_PROPERTY));
			memcpy(&up_ex, &byData[1], sizeof(USER_PROPERTY_EX));
			
			if(strlen(d_authPwd) > 0) str = "Y";
			else str = "N";
			m_lcList.SetItemText(idx, 4, str);
		}

		// 카드
		nCardCount = 0;
		strQ.Format("where L_UID = %d", uid);
		retVal = theApp.udb.dbFetchRead("iUserCard", 1, strQ,
				"C_CardNum", COL_VCHAR, d_card, sizeof d_card, &l_card);
		while(retVal == RSP_OK)
		{
			memset(d_card, 0x00, sizeof(d_card)); l_card = 0;
			retVal = theApp.udb.dbFetchGet();
			if(retVal == RSP_OK)
			{
				if(strlen(d_card) > 0) nCardCount++;
			}
		}
		if(retVal == RSP_ERROR)
		{
			bResult = false;
			str = "Error";
			m_lcList.SetItemText(idx, 5, str);
		}
		else
		{
			str.Format("%d", nCardCount);
			m_lcList.SetItemText(idx, 5, str);
		}
		theApp.udb.dbFetchEnd();

		// 지문
		nFpCount = 0;
		memset(d_textfir, 0x00, sizeof(d_textfir)); l_textfir = 0;
		strQ.Format("where L_UID = %d", uid);
		retVal = theApp.udb.dbRecordRead("iUserFinger", 2, strQ,
				"L_IsWideChar", COL_LONG, &d_wideChar, sizeof LONG, &l_wideChar,
				"B_TextFIR", COL_LVBINARY, d_textfir, sizeof d_textfir, &l_textfir);
		if(retVal == RSP_ERROR)
		{
			bResult = false;
			str = "Error";
			m_lcList.SetItemText(idx, 6, str);
		}
		else
		{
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
			str.Format("%d", nFpCount);
			m_lcList.SetItemText(idx, 6, str);
		}
	}
}

void CSearchMethodDlg::OnBtClose() 
{
	EndDialog(IDCANCEL);
}

HBRUSH CSearchMethodDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

void CSearchMethodDlg::OnSetfocusEditFind() 
{
	CString str;
	((CEdit*)GetDlgItem(IDC_EDIT_FIND))->GetWindowText(str);
	if(str == theApp.multiLang->GetTextItem(TDS_INPUT_ID_OR_NAME_UNIQUEID)) ((CEdit*)GetDlgItem(IDC_EDIT_FIND))->SetWindowText("");
}

// fDirection : 검색방향(T:순방향, F:역방향) * 기본 T
bool CSearchMethodDlg::FindListItem(long baseIndex, bool fDirection)
{
	CString strFindKey;
	GetDlgItem(IDC_EDIT_FIND)->GetWindowText(strFindKey);
	if(strFindKey.GetLength() == 0) return true;
	strFindKey.MakeLower();

	int nFindColumn = 2;//EMP_UNIQUE; // ID/이름/고유번호 까지만 검색
	int nFindIdx = -1;
	int nCount = m_lcList.GetItemCount();
	CString strColumn;

	int i;
	if(fDirection) // 순방향
	{
		for(i = baseIndex; i < nCount; i ++)
		{
			for(int col = 0; col <= nFindColumn; col++)
			{
				strColumn = m_lcList.GetItemText(i, col);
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
	else // 역방향z
	{
		for(i = baseIndex; i >= 0; i --)
		{
			for(int col = 0; col <= nFindColumn; col++)
			{
				strColumn = m_lcList.GetItemText(i, col);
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
		m_lcList.SetItemState(i, 0, LVIS_FOCUSED);
		m_lcList.SetItemState(i, 0, LVIS_SELECTED);
	}

	if(nFindIdx >= 0) // 찾는 Item이 존재함
	{
		// 해당것만 선택
		m_lcList.EnsureVisible(nFindIdx, TRUE);
		m_lcList.SetItemState(nFindIdx, LVIS_SELECTED, LVIS_SELECTED);
		m_lcList.SetItemState(nFindIdx, LVIS_FOCUSED, LVIS_FOCUSED);
		m_lcList.SetSelectionMark(nFindIdx);

		m_lcList.SetFocus();
	}
	else
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FIND_NOMORE));
	}

	return true;
}

BOOL CSearchMethodDlg::PreTranslateMessage(MSG* pMsg) 
{
	// TODO: Add your specialized code here and/or call the base class
	if(pMsg->message == WM_KEYDOWN)
	{
		if(pMsg->wParam == VK_F3)
		{
			long nSelectedItem;
			long nBaseIndex;
			BYTE  downShift = HIBYTE(GetKeyState(VK_SHIFT));
			if(downShift == 0) //  Key Up ==> 순방향
			{
				nSelectedItem = m_lcList.GetFirstSelectedItem(false); // 역방향 최초 선택 Item
				if(nSelectedItem < 0) nBaseIndex = 0; // 처음부터
				else nBaseIndex = nSelectedItem + 1; // 마지막 선택 다음부터
				FindListItem(nBaseIndex, true);	// 마지막 선택 이후부터 순방향 찾음
			}
			else // Key Down ==> 역방향
			{
				nSelectedItem = m_lcList.GetFirstSelectedItem(true); // 순방향 최초 선택 Item
				if(nSelectedItem < 0) nBaseIndex = m_lcList.GetItemCount()-1; // 마지막 부터
				else nBaseIndex = nSelectedItem - 1; // 처음의 이전부터
				nSelectedItem = FindListItem(nBaseIndex, false); // 처음 선택 이전으로 역방향 찾음
			}
		}
		else if(pMsg->wParam == VK_RETURN)
		{
			if(pMsg->hwnd == GetDlgItem(IDC_EDIT_FIND)->m_hWnd)
			{
				FindListItem(0, true);	// 무조건 처음부터 순방향 찾음
				return FALSE;
			}
		}
		else
		{
			if(pMsg->hwnd == m_lcList.m_hWnd)
			{

				if( (pMsg->wParam >= 0x30 && pMsg->wParam <= 0x5A) ||	// 아스키는 전환
					(pMsg->wParam == VK_PROCESSKEY)	||					// 한글키 전환
					(pMsg->wParam >= VK_KANA && pMsg->wParam <= VK_KANJI)) // 외국키 전환(정확환지는 잘 모르겠음)
				{
					((CEdit*)GetDlgItem(IDC_EDIT_FIND))->SetWindowText("");
					((CEdit*)GetDlgItem(IDC_EDIT_FIND))->SetFocus();
					pMsg->hwnd = GetDlgItem(IDC_EDIT_FIND)->m_hWnd; // Edit로 메세지 전환시킴
				}
			}
		}
	}
	return CDialog::PreTranslateMessage(pMsg);
}
