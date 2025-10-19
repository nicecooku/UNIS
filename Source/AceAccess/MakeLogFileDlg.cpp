// MakeLogFileDlg.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "MakeLogFileDlg.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CMakeLogFileDlg dialog


CMakeLogFileDlg::CMakeLogFileDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CMakeLogFileDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CMakeLogFileDlg)
	m_strStatus = _T("");
	m_date1 = COleDateTime::GetCurrentTime();
	m_date2 = COleDateTime::GetCurrentTime();
	//}}AFX_DATA_INIT
}


void CMakeLogFileDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CMakeLogFileDlg)
	DDX_Control(pDX, IDC_BT_CREATE, m_btCreate);
	DDX_Text(pDX, IDC_ST_STATUS, m_strStatus);
	DDX_DateTimeCtrl(pDX, IDC_DT_DATE1, m_date1);
	DDX_DateTimeCtrl(pDX, IDC_DT_DATE2, m_date2);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CMakeLogFileDlg, CDialog)
	//{{AFX_MSG_MAP(CMakeLogFileDlg)
	ON_WM_DESTROY()
	ON_WM_CTLCOLOR()
	ON_BN_CLICKED(IDC_BT_CREATE, OnBtCreate)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CMakeLogFileDlg message handlers

BOOL CMakeLogFileDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();

	RefreshControls();

	((CDateTimeCtrl*)GetDlgItem(IDC_DT_DATE1))->SetFormat("yyyy-MM-dd");
	((CDateTimeCtrl*)GetDlgItem(IDC_DT_DATE2))->SetFormat("yyyy-MM-dd");
	m_date1 = m_date2 = COleDateTime::GetCurrentTime();

	UpdateData(FALSE);
	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CMakeLogFileDlg::OnDestroy()
{
	CDialog::OnDestroy();
}

void CMakeLogFileDlg::RefreshControls()
{
	// Title 변경
	SetWindowText(theApp.multiLang->GetTextItem(TDC_MAKE_LOG_FILE));

	// Text 변경
	GetDlgItem(IDC_ST_FROMTO)->SetWindowText(theApp.multiLang->GetTextItem(TDC_FROMTO));
	GetDlgItem(IDC_ST_PERIOD)->SetWindowText(theApp.multiLang->GetTextItem(TDS_PERIOD));
	GetDlgItem(IDC_BT_CREATE)->SetWindowText(theApp.multiLang->GetTextItem(TDC_CREATE));

	// 버턴 번경
	m_btCreate.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
}

HBRUSH CMakeLogFileDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX)
	{
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

void CMakeLogFileDlg::OnBtCreate() 
{
	UpdateData(TRUE);

	COleDateTimeSpan tSpan;
	tSpan = m_date2 - m_date1;
	long nDays = tSpan.GetDays();
	if(nDays < 0)
	{
		GetDlgItem(IDC_DT_DATE1)->SetFocus();
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_ERR_PERIOD));
		return;
	}
	if(nDays > 99) // 최대 99일 적용
	{
		GetDlgItem(IDC_DT_DATE2)->SetFocus();
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_BIG_PERIOD_99));
		return;
	}

	SetText(GetDlgItem(IDC_ST_STATUS), theApp.multiLang->GetTextItem(TDS_MSG_PLEASEWAIT));

	// 기간 지정
	CString strPeriod1, strPeriod2;
	strPeriod1.Format("%04d%02d%02d", m_date1.GetYear(), m_date1.GetMonth(), m_date1.GetDay());
	strPeriod2.Format("%04d%02d%02d", m_date2.GetYear(), m_date2.GetMonth(), m_date2.GetDay());

	// 전체 로그 카운트 읽기
	CString strQ;
	strQ.Format(" where C_Date >= '%s' and C_Date <= '%s' ", strPeriod1, strPeriod2);

	long totCount = 0, len;
	BYTE retVal = theApp.udb.dbRecordRead("tEnter", 1, strQ,
							"COUNT(*)", COL_LONG, &totCount, sizeof(LONG), &len);
	if(retVal != RSP_OK)
	{
		theApp.udb.ErrorMessage("[R:tEnter] Fail to get record count");
		return;
	}
	
	if(totCount == 0)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_NODATA_PROCESS));
		SetText(GetDlgItem(IDC_ST_STATUS), "");
		return;
	}

	// 파일 지정
	CString sPath;
	CString sFilter = "Data Files (*.dat) |*.dat||";
	CTime time = CTime::GetCurrentTime();
	CString sName;
	sName.Format("%04d%02d%02d.dat", time.GetYear(), time.GetMonth(), time.GetDay());

	CFileDialog dlgOpen(FALSE, "Save log data", sName, OFN_HIDEREADONLY | OFN_OVERWRITEPROMPT, (LPCTSTR)sFilter, this );

	if(dlgOpen.DoModal() == IDOK)
	{
		sPath = dlgOpen.GetPathName();
	}
	else return;

	HANDLE	hwFile = CreateFile(sPath, GENERIC_READ | GENERIC_WRITE,
					   0, //FILE_SHARE_READ,
					   (LPSECURITY_ATTRIBUTES) NULL,
					   CREATE_ALWAYS,
					   FILE_ATTRIBUTE_NORMAL,
					   (HANDLE) NULL);

	if(hwFile == INVALID_HANDLE_VALUE) 
	{
		char *ptr = NULL;
		FormatMessage(
			FORMAT_MESSAGE_ALLOCATE_BUFFER |
			FORMAT_MESSAGE_FROM_SYSTEM,
			0,
			GetLastError(),
			0,
			(char *)&ptr,
			1024,
			NULL);

		AfxMessageBox(ptr);
		LocalFree(ptr);
		return;
	}

	GetDlgItem(IDC_BT_CREATE)->EnableWindow(FALSE);
	UpdateWindow(); // 화면 다시 완성

	// 전체 로그 갯수 저장(4자리)
	DWORD	dwActBytes;
	BYTE	checksum = 0;
	WriteFile(hwFile, &totCount, 4, &dwActBytes, NULL);

	checksum += GetExtraCheckSum((BYTE*)&totCount, 4);

	// 기록을 모두 읽어들이면서 저장함
	long curCount = 0;
	bool bResult = true;
	BYTE	bufRec[256]; // 1Record size = 180
	long	bufIdx;

	// 사용되는 Buffer
	char d_date[SIZE_DATEONLY+1];			long l_date;
	char d_time[SIZE_TIMEONLY+1];			long l_time;
	long d_tid;								long l_tid;
	long d_uid;								long l_uid;
	char d_name[SIZE_NAME+1];				long l_name;
	char d_unique[SIZE_UNIQUEID+1];			long l_unique;
	char d_office[SIZE_OFFICE_CODE+1];		long l_office;
	char d_post[SIZE_POST_CODE+1];			long l_post;
	char d_card[SIZE_CARDNUM+1];			long l_card;
	long d_user;							long l_user;
	long d_mode;							long l_mode;
	long d_type;							long l_type;
	long d_result;							long l_result;
	long d_etc;								long l_etc;

	long d_ispicture = 0; // 사진은 무조건 없음으로 처리함

	retVal = theApp.udb.dbFetchRead("tEnter", 14, strQ,
						"C_Date", COL_CHAR, d_date, sizeof d_date, &l_date,
						"C_Time", COL_CHAR, d_time, sizeof d_time, &l_time,
						"L_TID", COL_LONG, &d_tid, sizeof LONG, &l_tid,
						"L_UID", COL_LONG, &d_uid, sizeof LONG, &l_uid,
						"C_Name", COL_VCHAR, d_name, sizeof d_name, &l_name,
						"C_Unique", COL_VCHAR, d_unique, sizeof d_unique, &l_unique,
						"C_Office", COL_VCHAR, d_office, sizeof d_office, &l_office,
						"C_Post", COL_VCHAR, d_post, sizeof d_post, &l_post,
						"C_Card", COL_VCHAR, d_card, sizeof d_card, &l_card,
						"L_UserType", COL_LONG, &d_user, sizeof LONG, &l_user,
						"L_Mode", COL_LONG, &d_mode, sizeof LONG, &l_mode,
						"L_MatchingType", COL_LONG, &d_type, sizeof LONG, &l_type,
						"L_Result", COL_LONG, &d_result, sizeof LONG, &l_result,
						"L_Etc", COL_LONG, &d_etc, sizeof LONG, &l_etc);
	while(retVal == RSP_OK)
	{
		memset(d_date, 0x00, sizeof(d_date));
		memset(d_time, 0x00, sizeof(d_time));
		d_tid = 0;
		d_uid = 0;
		memset(d_name, 0x00, sizeof(d_name));
		memset(d_unique, 0x00, sizeof(d_unique));
		memset(d_office, 0x00, sizeof(d_office));
		memset(d_post, 0x00, sizeof(d_post));
		memset(d_card, 0x00, sizeof(d_card));
		d_user = 0;
		d_mode = 0;
		d_type = 0;
		d_result = 0;
		d_etc = 0;

		retVal = theApp.udb.dbFetchGet();
		if(retVal == RSP_OK)
		{
			bufIdx = 0;
			memcpy(&bufRec[bufIdx], d_date, 8); bufIdx += 8;
			memcpy(&bufRec[bufIdx], d_time, 6); bufIdx += 6;
			memcpy(&bufRec[bufIdx], &d_tid, 4); bufIdx += 4;
			memcpy(&bufRec[bufIdx], &d_uid, 4); bufIdx += 4;
			memcpy(&bufRec[bufIdx], d_name, 30); bufIdx += 30;
			memcpy(&bufRec[bufIdx], d_unique, 20); bufIdx += 20;
			memcpy(&bufRec[bufIdx], d_office, 30); bufIdx += 30;
			memcpy(&bufRec[bufIdx], d_post, 30); bufIdx += 30;
			memcpy(&bufRec[bufIdx], d_card, 24); bufIdx += 24;
			memcpy(&bufRec[bufIdx], &d_user, 4); bufIdx += 4;
			memcpy(&bufRec[bufIdx], &d_mode, 4); bufIdx += 4;
			memcpy(&bufRec[bufIdx], &d_type, 4); bufIdx += 4;
			memcpy(&bufRec[bufIdx], &d_result, 4); bufIdx += 4;
			memcpy(&bufRec[bufIdx], &d_ispicture, 4); bufIdx += 4;
			memcpy(&bufRec[bufIdx], &d_etc, 4); bufIdx += 4;

			checksum += GetExtraCheckSum(bufRec, bufIdx);
			WriteFile(hwFile, bufRec, bufIdx, &dwActBytes, NULL);
			curCount++;

			m_strStatus.Format("Prcess... %d / %d", curCount, totCount);
			SetText(GetDlgItem(IDC_ST_STATUS), m_strStatus);
		}
	}
	if(retVal == RSP_ERROR)
	{
		theApp.udb.ErrorMessage("[FR:tEnter] Fail to read Access_LOG");
		bResult = false;
	}
	retVal = theApp.udb.dbFetchEnd();

	// Write Check Sum
	WriteFile(hwFile, &checksum, 1, &dwActBytes, NULL);

	CloseHandle(hwFile);

	if(bResult) m_strStatus = theApp.multiLang->GetTextItem(TDS_DONE_FILESAVE);
	else
	{
		DeleteFile(sPath);
		m_strStatus = theApp.multiLang->GetTextItem(TDS_FAIL_PROCESS);
	}

	GetDlgItem(IDC_BT_CREATE)->EnableWindow(TRUE);

	UpdateData(FALSE);
}
