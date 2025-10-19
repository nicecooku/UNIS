// MergeLogFileDlg.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "MergeLogFileDlg.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CMergeLogFileDlg dialog


CMergeLogFileDlg::CMergeLogFileDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CMergeLogFileDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CMergeLogFileDlg)
	m_strStatus = _T("");
	m_strPath = _T("");
	//}}AFX_DATA_INIT
}


void CMergeLogFileDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CMergeLogFileDlg)
	DDX_Control(pDX, IDC_BT_FIND, m_btFind);
	DDX_Text(pDX, IDC_ST_STATUS, m_strStatus);
	DDX_Text(pDX, IDC_ED_PATH, m_strPath);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CMergeLogFileDlg, CDialog)
	//{{AFX_MSG_MAP(CMergeLogFileDlg)
	ON_WM_DESTROY()
	ON_WM_CTLCOLOR()
	ON_BN_CLICKED(IDC_BT_FIND, OnBtFind)
	ON_BN_CLICKED(IDC_BT_MERGE, OnBtMerge)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CMergeLogFileDlg message handlers

BOOL CMergeLogFileDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();

	RefreshControls();

	UpdateData(FALSE);
	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CMergeLogFileDlg::OnDestroy()
{
	CDialog::OnDestroy();
}

void CMergeLogFileDlg::RefreshControls()
{
	// Title 변경
	SetWindowText(theApp.multiLang->GetTextItem(TDC_MERGE_LOG_FILE));

	// Text 변경
	GetDlgItem(IDC_ST_FILE)->SetWindowText(theApp.multiLang->GetTextItem(TDC_FILENAME));
	GetDlgItem(IDC_BT_FIND)->SetWindowText(theApp.multiLang->GetTextItem(TDC_FIND));
	GetDlgItem(IDC_BT_MERGE)->SetWindowText(theApp.multiLang->GetTextItem(TDC_MERGE));

	// 버턴 번경
	m_btFind.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
}

HBRUSH CMergeLogFileDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX)
	{
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

void CMergeLogFileDlg::OnBtFind() 
{
	CFileDialog dlg( TRUE, "Open log file", "*.dat",
					 OFN_PATHMUSTEXIST |OFN_FILEMUSTEXIST,
					 "Data files (*.dat)|*.dat||",
					 this ) ;

	if (dlg.DoModal() == IDOK)
	{
		m_strPath = dlg.GetPathName();
		UpdateData(FALSE);
	}
}

void CMergeLogFileDlg::OnBtMerge() 
{
	UpdateData(TRUE);

	if(m_strPath.GetLength() == 0)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_FILEOPEN));
		return;
	}

	FILE	*fp = fopen(m_strPath, "rb");
	if(fp == NULL)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_FILEOPEN));
		return;
	}

	GetDlgItem(IDC_BT_MERGE)->EnableWindow(FALSE);

	// 통상은 UNIS에 직접 넣음(단 커스트마이징등 데이타 입력시 별도 처리가 필요한 곳은 Temp에 삽입함 ==> 서버가 프로세서 처리하면서 넣음)
	bool bUnisTemp = false;


	CUDBClient	unisTemp;
	if(bUnisTemp)
	{
		if(unisTemp.svrConnect(sc.udbServerIP, sc.udbServerPort) == RSP_OK)
		{
			if(unisTemp.dbConnect(ODBC_UNISTEMP_NAME, ODBC_UNISTEMP_USER, ODBC_UNISTEMP_PSWD) == RSP_OK)
			{
			}
			else bUnisTemp = false;
		}
		else bUnisTemp = false;

	}

	bool bResult = true;
	BYTE	checksum = 0;
	BYTE	bufRec[256]; // 1Record size = 180
	long	bufIdx;
	long	bufSize = 180;
	long	totCount = 0, curCount = 0;
	int		idx;

	m_strStatus.Format("File checking ...");
	SetText(GetDlgItem(IDC_ST_STATUS), m_strStatus);

	// 파일 사이즈 얻기
	fseek(fp, 0, SEEK_END);
	int FileSize = ftell(fp);

	// 전체 갯수 얻기
	fseek(fp, 0, SEEK_SET);
	if(fread(&totCount, 1, 4, fp) != 4)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_FILEREAD));
		bResult = false;
		goto LABEL_FINISH;
	}
	// 파일 사이즈 체크
	if(FileSize != (4 + (totCount * bufSize) + 1))
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_FILEREAD));
		bResult = false;
		goto LABEL_FINISH;
	}
	checksum += GetExtraCheckSum((BYTE*)&totCount, 4);

	for(idx=0; idx<totCount;idx++)
	{
		if(fread(bufRec, 1, bufSize, fp) != bufSize)
		{
			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_FILEREAD));
			bResult = false;
			goto LABEL_FINISH;
		}
		checksum += GetExtraCheckSum(bufRec, bufSize);
	}
	// Check Sum
	if(fread(bufRec, 1, 1, fp) != 1)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_FILEREAD));
		bResult = false;
		goto LABEL_FINISH;
	}
	if(checksum != bufRec[0])
	{
		if(AfxMessageBox(theApp.multiLang->GetTextItem(TDS_CONFIRM_MODIFIED_FILE), MB_YESNO|MB_ICONEXCLAMATION|MB_DEFBUTTON2) == IDNO)
		{
			bResult = false;
			goto LABEL_FINISH;
		}
	}
	fseek(fp, 4, SEEK_SET); // 실 데이타 부분

	// 데이타 읽어서 반영 ==> udbTemp에 넣음(다른 작업 그대로 수행토록)
	BYTE retVal;
	char d_date[SIZE_DATEONLY+1];
	char d_time[SIZE_TIMEONLY+1];
	long d_tid;
	long d_uid;
	char d_name[SIZE_NAME+1];
	char d_unique[SIZE_UNIQUEID+1];
	char d_office[SIZE_OFFICE_CODE+1];
	char d_post[SIZE_POST_CODE+1];
	char d_card[SIZE_CARDNUM+1];
	long d_user;
	long d_mode;
	long d_type;
	long d_result;
	long d_ispicture;
	long d_etc;
	long len;

	for(idx=0; idx<totCount;idx++)
	{
		if(fread(bufRec, 1, bufSize, fp) != bufSize)
		{
			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_FILEREAD));
			bResult = false;
			goto LABEL_FINISH;
		}
		// 버퍼 초기화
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
		d_ispicture = 0;
		d_etc = 0;

		bufIdx = 0;
		memcpy(d_date, &bufRec[bufIdx], 8); bufIdx += 8;
		memcpy(d_time, &bufRec[bufIdx], 6); bufIdx += 6;
		memcpy(&d_tid, &bufRec[bufIdx], 4); bufIdx += 4;
		memcpy(&d_uid, &bufRec[bufIdx], 4); bufIdx += 4;
		memcpy(d_name, &bufRec[bufIdx], 30); bufIdx += 30;
		memcpy(d_unique, &bufRec[bufIdx], 20); bufIdx += 20;
		memcpy(d_office, &bufRec[bufIdx], 30); bufIdx += 30;
		memcpy(d_post, &bufRec[bufIdx], 30); bufIdx += 30;
		memcpy(d_card, &bufRec[bufIdx], 24); bufIdx += 24;
		memcpy(&d_user,&bufRec[bufIdx],  4); bufIdx += 4;
		memcpy(&d_mode,&bufRec[bufIdx],  4); bufIdx += 4;
		memcpy(&d_type,&bufRec[bufIdx],  4); bufIdx += 4;
		memcpy(&d_result, &bufRec[bufIdx], 4); bufIdx += 4;
		memcpy(&d_ispicture, &bufRec[bufIdx], 4); bufIdx += 4;
		memcpy(&d_etc, &bufRec[bufIdx], 4); bufIdx += 4;
		if(bUnisTemp) // UNIS_Temp에 넣어둠 ==> 서버에서 알아서 진행함
		{
			retVal = unisTemp.dbRecordWrite("tEnter", 15,
						"C_Date", COL_CHAR, d_date, strlen(d_date),
						"C_Time", COL_CHAR, d_time, strlen(d_time),
						"L_TID", COL_LONG, &d_tid, sizeof LONG,
						"L_UID", COL_LONG, &d_uid, sizeof LONG,
						"C_Name", COL_VCHAR, d_name, strlen(d_name),
						"C_Unique", COL_VCHAR, d_unique, strlen(d_unique),
						"C_Office", COL_VCHAR, d_office, strlen(d_office),
						"C_Post", COL_VCHAR, d_post, strlen(d_post),
						"C_Card", COL_VCHAR, d_card, strlen(d_card),
						"L_UserType", COL_LONG, &d_user, sizeof LONG,
						"L_Mode", COL_LONG, &d_mode, sizeof LONG,
						"L_MatchingType", COL_LONG, &d_type, sizeof LONG,
						"L_Result", COL_LONG, &d_result, sizeof LONG,
						"L_IsPicture", COL_LONG, &d_ispicture, sizeof LONG,
						"L_Etc", COL_LONG, &d_etc, sizeof LONG);
			if(retVal == RSP_OK)
			{
				curCount++;
			}
			else
			{
				theApp.udb.ErrorMessage("[W:tEnter] Fail to insert record at UNIS_Temp");
				bResult = false;
			}
		}
		else // UNIS에 직접 기록함
		{
			// 기존 기록 있는지 확인
			CString strQ;
			strQ.Format(" where C_Date = '%s' and C_Time = '%s' and L_TID = %d and L_UID = %d", d_date, d_time, d_tid, d_uid);
			retVal = theApp.udb.dbRecordRead("tEnter", 1, strQ,
				"L_TID", COL_LONG, &d_tid, sizeof(LONG), &len);
			if(retVal == RSP_OK) // 있으면 패스
			{
				curCount++;
			}
			else if(retVal == RSP_NODATA) // 없으면 삽입
			{
				retVal = theApp.udb.dbRecordWrite("tEnter", 15,
							"C_Date", COL_CHAR, d_date, strlen(d_date),
							"C_Time", COL_CHAR, d_time, strlen(d_time),
							"L_TID", COL_LONG, &d_tid, sizeof LONG,
							"L_UID", COL_LONG, &d_uid, sizeof LONG,
							"C_Name", COL_VCHAR, d_name, strlen(d_name),
							"C_Unique", COL_VCHAR, d_unique, strlen(d_unique),
							"C_Office", COL_VCHAR, d_office, strlen(d_office),
							"C_Post", COL_VCHAR, d_post, strlen(d_post),
							"C_Card", COL_VCHAR, d_card, strlen(d_card),
							"L_UserType", COL_LONG, &d_user, sizeof LONG,
							"L_Mode", COL_LONG, &d_mode, sizeof LONG,
							"L_MatchingType", COL_LONG, &d_type, sizeof LONG,
							"L_Result", COL_LONG, &d_result, sizeof LONG,
							"L_IsPicture", COL_LONG, &d_ispicture, sizeof LONG,
							"L_Etc", COL_LONG, &d_etc, sizeof LONG);
				

				if(retVal == RSP_OK)
				{
					curCount++;
				}
				else
				{
					theApp.udb.ErrorMessage("[W:tEnter] Fail to insert record");
					bResult = false;
				}
			}
			else
			{
				theApp.udb.ErrorMessage("[R:tEnter] Fail to get record");
				bResult = false;
			}
		}
		m_strStatus.Format("Prcess... %d / %d", curCount, totCount);
		SetText(GetDlgItem(IDC_ST_STATUS), m_strStatus);

		if(!bResult) goto LABEL_FINISH;
	}

LABEL_FINISH:

	fclose(fp);

	if(bResult) m_strStatus = theApp.multiLang->GetTextItem(TDS_DONE_PROCESS);
	else m_strStatus = theApp.multiLang->GetTextItem(TDS_FAIL_PROCESS);

	GetDlgItem(IDC_BT_MERGE)->EnableWindow(TRUE);

	unisTemp.dbDisconnect();
	unisTemp.svrDisconnect();

	UpdateData(FALSE);
}
