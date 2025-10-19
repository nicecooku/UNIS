// SearchUserDlg.cpp : implementation file
//

#include "stdafx.h"
#include APP_HEADER_FILE
#include "SearchUserDlg.h"
#include "InfoVisitorDlg.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CSearchUserDlg dialog


void CSearchUserDlg::RefreshControls()
{
	SetWindowText(theApp.multiLang->GetTextItem(TDM_SEARCH_USER));

	GetDlgItem(IDC_BT_CARD_READ)->SetWindowText(theApp.multiLang->GetTextItem(TDS_CARDREADING));
	GetDlgItem(IDC_BT_SEARCH_CARD)->SetWindowText(theApp.multiLang->GetTextItem(TDC_SEARCH_CARD));
	GetDlgItem(IDC_BT_SEARCH_FP)->SetWindowText(theApp.multiLang->GetTextItem(TDC_SEARCH_FP));

	m_btnCardRead.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btnSearchCard.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btnSearchFP.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);

}

CSearchUserDlg::CSearchUserDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CSearchUserDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CSearchUserDlg)
	m_CardNum = _T("");
	//}}AFX_DATA_INIT
}

void CSearchUserDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CSearchUserDlg)
	DDX_Control(pDX, IDC_BT_SEARCH_FP, m_btnSearchFP);
	DDX_Control(pDX, IDC_BT_SEARCH_CARD, m_btnSearchCard);
	DDX_Control(pDX, IDC_BT_CARD_READ, m_btnCardRead);
	DDX_Control(pDX, IDC_LC_LIST, m_lclist);
	DDX_Text(pDX, IDC_ED_CARDNUM, m_CardNum);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CSearchUserDlg, CDialog)
	//{{AFX_MSG_MAP(CSearchUserDlg)
	ON_WM_CTLCOLOR()
	ON_BN_CLICKED(IDC_BT_CARD_READ, OnBtCardRead)
	ON_BN_CLICKED(IDC_BT_SEARCH_CARD, OnBtSearchCard)
	ON_BN_CLICKED(IDC_BT_SEARCH_FP, OnBtSearchFP)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CSearchUserDlg message handlers

BOOL CSearchUserDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();

	if(sc.initFastSearch == false)
	{
		// 강제로 FastSearchEngine을 사용토록 함
		sc.levelSameFp = 5;
		UCBioAPI_RETURN err = UCBioAPI_InitFastSearchEngine(sc.hUCBioAPI);
		if (err == UCBioAPIERROR_NONE)
		{
			sc.initFastSearch = true;
		}
		else
		{
			BSPErrorMsg(_T("Failed to initialize FastSearch Engine!"), err);
			sc.initFastSearch = false;
		}
		if(sc.initFastSearch) AfxBeginThread((AFX_THREADPROC)CreateFingerDataList, this, THREAD_PRIORITY_BELOW_NORMAL);
	}
	
	RefreshControls();

	m_lclist.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT);
	m_lclist.InsertColumn(0, theApp.multiLang->GetTextItem(TDS_ID), LVCFMT_LEFT, 100);
	m_lclist.InsertColumn(1, theApp.multiLang->GetTextItem(TDS_NAME), LVCFMT_LEFT, 180);
	m_lclist.InsertColumn(2, theApp.multiLang->GetTextItem(TDS_UNIQUEID), LVCFMT_CENTER, 110);
	m_lclist.InsertColumn(3, theApp.multiLang->GetTextItem(TDS_CLASS), LVCFMT_CENTER, 110); // 사원, 방문객, 블랙리스트
	m_lclist.SetRowHeight(16);
	
	UpdateData(FALSE);
	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

HBRUSH CSearchUserDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

bool CSearchUserDlg::DisplayUserInfomation(long uid)
{
	if(uid <= 0)
	{
		AfxMessageBox("Error for user ID.!!!");
		return false;
	}

	char	d_name[SIZE_NAME+1];			long l_name;
	char	d_unique[SIZE_UNIQUEID+1];		long l_unique;
	long	d_type = 0;						long l_type;
	long	d_blacklist = 0;				long l_blacklist;

	CString strQ;
	strQ.Format("where L_ID = %d", uid);

	BYTE retVal = theApp.udb.dbRecordRead("tUser", 4, strQ,
			"C_Name", COL_VCHAR, d_name, sizeof d_name, &l_name,
			"C_Unique", COL_VCHAR, d_unique, sizeof d_unique, &l_unique,
			"L_Type", COL_LONG, &d_type, sizeof(long), &l_type,
			"L_Blacklist", COL_LONG, &d_blacklist, sizeof(long), &l_blacklist);
	if(retVal == RSP_OK)
	{
		long curIdx = m_lclist.GetItemCount();
		m_lclist.InsertItem(curIdx, Val2Str(uid, sc.uidCipher));
		m_lclist.SetItemText(curIdx, 1, d_name);
		m_lclist.SetItemText(curIdx, 2, d_unique);
		CString str;
		if(d_blacklist == 1) str = theApp.multiLang->GetTextItem(TDC_BLACKLIST); // 블랙리스트
		else
		{
			if(d_type == 1 ) str = theApp.multiLang->GetTextItem(TDS_VISITOR); // 방문객
			else str = theApp.multiLang->GetTextItem(TDS_USER); // 사용자
		}
		m_lclist.SetItemText(curIdx, 3, str);
	}
	return true;
}

void CSearchUserDlg::OnBtCardRead() 
{
	UpdateData(TRUE);
	m_CardNum = "Reading...";
	UpdateData(FALSE);
	UpdateWindow();

	CString strCard;
	bool bResult = ReadCardNumber(strCard);
	if(bResult)
	{
		m_CardNum = strCard;
	}
	else
	{
		m_CardNum = "";
	}
	UpdateData(FALSE);
}

void CSearchUserDlg::OnBtSearchCard() 
{
	UpdateData(TRUE);
	
	// 리스트 초기화
	m_lclist.DeleteAllItems();
	UpdateData(FALSE);
	UpdateWindow();


	CString strCard;
	if(m_CardNum == "") // 입력 카드번호 없으면 카드리딩해서 카드 번호 얻음
	{
		ReadCardNumber(strCard);
	}
	else
	{
		strCard = m_CardNum;
	}

	if(strCard == "") return;

	long d_uid; long l_uid;

	CString strQ;
	strQ.Format("Where C_CardNum = '%s'", strCard);
	BYTE retVal = theApp.udb.dbRecordRead("iUserCard", 1, strQ,
			"L_UID", COL_LONG, &d_uid, sizeof LONG, &l_uid);
	if(retVal == RSP_OK)
	{
		DisplayUserInfomation(d_uid);
	}
	else if(retVal == RSP_NODATA)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_NONE_SEARCH_RESULT));
	}
	else
	{
		theApp.udb.ErrorMessage("[R:iUserCard] Fail to Read Card User.!!!");
	}
}

void CSearchUserDlg::OnBtSearchFP() 
{
	UpdateData(TRUE);

	// 리스트 초기화
	m_lclist.DeleteAllItems();

	// 지문 입력받아 매칭하여 사용자 찾아서 표시함
	UCBioAPI_RETURN err;

	if(sc.nDeviceID == UCBioAPI_DEVICE_ID_NONE)
	{
		if((err=UCBioAPI_OpenDevice(sc.hUCBioAPI, UCBioAPI_DEVICE_ID_AUTO)) == UCBioAPIERROR_NONE)
		{
			sc.nDeviceID = UCBioAPI_DEVICE_ID_AUTO;
		}
		else
		{
			BSPErrorMsg(theApp.multiLang->GetTextItem(TDS_MSG_NOTDEVICE), err);
			return; // 등록기 없으면 지문조회 
		}
	}
	
	UCBioAPI_FIR_HANDLE hCapturedFIR;
	err = UCBioAPI_Capture(sc.hUCBioAPI,UCBioAPI_FIR_PURPOSE_VERIFY,&hCapturedFIR, UCBioAPI_USE_DEFAULT_TIMEOUT, NULL, NULL);
	if (err == UCBioAPIERROR_NONE) // Normal Fp Input
	{
		UCBioAPI_INPUT_FIR	inFIR;
		inFIR.Form = UCBioAPI_FIR_FORM_HANDLE;
		inFIR.InputFIR.FIRinBSP = &hCapturedFIR;

		// 패스트 매칭
		UCBioAPI_FASTSEARCH_FP_INFO	fpInfo; fpInfo.ID = 0;
		err = UCBioAPI_IdentifyFIRFromFastSearchDB(sc.hUCBioAPI, &inFIR, sc.levelSameFp, &fpInfo, NULL);
		if(err == UCBioAPIERROR_NONE) // 인증 성공
		{
			DisplayUserInfomation(fpInfo.ID);
		}
		else if(UCBioAPIERROR_FASTSEARCH_IDENTIFY_FAIL) // 인증 실패
		{
			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_NONE_SEARCH_RESULT));  // 조회결과 없음
		}
		else // 인증 에러
		{
			BSPErrorMsg(_T("Failed to identify FastSearch !"), err);
		}
	}
	else if(err == UCBioAPIERROR_USER_CANCEL) // 사용자 Cancel
	{
		// 기냥 통과
	}
	else // Error
	{
		BSPErrorMsg(_T("Failed to get enroll data!"), err);
	}

	UCBioAPI_FreeFIRHandle(hCapturedFIR);

	return;
}

