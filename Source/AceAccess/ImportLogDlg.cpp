// ImportLog.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "MainFrm.h"
#include "ImportLogDlg.h"
#include "../Common/UCMultiLang/UCMultiLang.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CImportLogDlg dialog


CImportLogDlg::CImportLogDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CImportLogDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CImportLogDlg)
	m_strStatus = _T("");
	//}}AFX_DATA_INIT
	m_strInitDir = _T("");
	m_strLogPath = _T("");
	m_nTotalCount = 0;
	m_nSkipCount = 0;
	m_nSaveCount = 0;
	m_hWait = NULL;
	m_ProcessingIndex = 0;
}


void CImportLogDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CImportLogDlg)
	DDX_Control(pDX, IDC_LC_LIST, m_lclist);
	DDX_Text(pDX, IDC_STATUS, m_strStatus);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CImportLogDlg, CDialog)
	//{{AFX_MSG_MAP(CImportLogDlg)
	ON_BN_CLICKED(IDC_BT_GET, OnBtGet)
	ON_WM_CTLCOLOR()
	ON_BN_CLICKED(IDC_BT_SAVE, OnBtSave)
	ON_WM_TIMER()
	ON_MESSAGE(UM_SOCKET_RECEIVE, OnSocketReceive)
	ON_BN_CLICKED(IDC_CANCEL, OnCancel)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CImportLogDlg message handlers

LRESULT CImportLogDlg::OnSocketReceive(BYTE* rcvBuf, long rcvLen)
{
	PACKET_HEADER ph;
	char	szStatus[100]={0,};
	int		offset=0;
	int		blockLen=0;
	
	if (rcvLen >= LEN_HEADER)
		memcpy(&ph, (BYTE*)rcvBuf, LEN_HEADER);

	if(ph.Command == CMD_SEND_USBACCESSLOG)
	{
		// USB 로그 업로드
		KillTimer(TIMER_EVENT);
		if(ph.ErrorCode[0] == '0')
		{
			m_lclist.SetItemText(m_ProcessingIndex, 9, theApp.multiLang->GetTextItem(TDS_SUCCESS));
			m_ProcessingIndex++;
			if(m_ProcessingIndex < m_LogTotalCount) SendLogData();
			else
			{
				m_strStatus = theApp.multiLang->GetTextItem(TDS_DONE_PROCESS);
				UpdateData(FALSE);
			}
		}
		else
		{
			sprintf(szStatus, "%s(Error:%s)", theApp.multiLang->GetTextItem(TDS_FAIL), ph.ErrorCode);
			m_lclist.SetItemText(m_ProcessingIndex, 9, szStatus);
			m_strStatus = theApp.multiLang->GetTextItem(TDS_FAIL_PROCESS);
			UpdateData(FALSE);
		}
	}
	return 0L;
}

void CImportLogDlg::RefreshControls()
{
	SetWindowText(theApp.multiLang->GetTextItem(TDS_TITLE_GETLOGFROMFILE));

	GetDlgItem(IDC_BT_GET)->SetWindowText(theApp.multiLang->GetTextItem(TDM_OPEN));
	GetDlgItem(IDC_BT_SAVE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_SAVE));
	GetDlgItem(IDC_CANCEL)->SetWindowText(theApp.multiLang->GetTextItem(TDM_CLOSE));
}

void CImportLogDlg::OnBtResetColumn() 
{
	m_lclist.SetColumnWidth(0, 140);
	m_lclist.SetColumnWidth(1, 80);
	m_lclist.SetColumnWidth(2, 80);
	m_lclist.SetColumnWidth(3, 90);
	m_lclist.SetColumnWidth(4, 80);
	m_lclist.SetColumnWidth(5, 60);
	m_lclist.SetColumnWidth(6, 60);
	m_lclist.SetColumnWidth(7, 60);
	m_lclist.SetColumnWidth(8, 110);
	m_lclist.SetColumnWidth(9, 100);
}
BOOL CImportLogDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	RefreshControls();

	// TODO: Add extra initialization here
	m_lclist.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT | LVS_EX_HEADERDRAGDROP);
	m_lclist.InsertColumn(0, theApp.multiLang->GetTextItem(TDS_TIME), LVCFMT_LEFT);
	m_lclist.InsertColumn(1, theApp.multiLang->GetTextItem(TDS_TERMINALID), LVCFMT_CENTER);
	m_lclist.InsertColumn(2, theApp.multiLang->GetTextItem(TDS_USERID), LVCFMT_CENTER);
	m_lclist.InsertColumn(3, theApp.multiLang->GetTextItem(TDS_NAME), LVCFMT_CENTER);
	m_lclist.InsertColumn(4, theApp.multiLang->GetTextItem(TDS_UNIQUEID), LVCFMT_CENTER);
	m_lclist.InsertColumn(5, theApp.multiLang->GetTextItem(TDS_CLASS), LVCFMT_CENTER);
	m_lclist.InsertColumn(6, theApp.multiLang->GetTextItem(TDS_MODE), LVCFMT_CENTER);
	m_lclist.InsertColumn(7, theApp.multiLang->GetTextItem(TDS_TYPE), LVCFMT_CENTER);
	m_lclist.InsertColumn(8, theApp.multiLang->GetTextItem(TDS_RESULT), LVCFMT_CENTER);
	m_lclist.InsertColumn(9, theApp.multiLang->GetTextItem(TDS_STATUS), LVCFMT_LEFT);
	m_lclist.SetRowHeight(16); // 줄 간격 조정

	if ( m_ImageList.Create(16, 16, ILC_COLOR8 | ILC_MASK, 0, 1) 
		&& m_ImageList.Add(AfxGetApp()->LoadIcon(IDI_TNL_NOCAMERA)) != -1 
		&& m_ImageList.Add(AfxGetApp()->LoadIcon(IDI_TNL_CAMERA)) != -1)
	{
		m_lclist.SetImageList(&m_ImageList, LVSIL_SMALL);
	}

	if(!LoadListColumnWidth(m_lclist, theApp.multiLang->GetTextItem(TDS_TITLE_GETLOGFROMFILE))) OnBtResetColumn();
	
	theApp.pSocket->RegisterWnd(m_hWnd);
	
	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

BOOL CImportLogDlg::DestroyWindow() 
{
	// TODO: Add your specialized code here and/or call the base class
	theApp.pSocket->UnRegisterWnd(m_hWnd);

	for(int i = 0; i < m_lclist.GetItemCount(); i ++)
	{
		USB_LOG_INFO* pLogInfo = (USB_LOG_INFO*) m_lclist.GetItemData(i);
		if(pLogInfo) delete pLogInfo;
	}
	
	return CDialog::DestroyWindow();
}

HBRUSH CImportLogDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) 
	{
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

void CImportLogDlg::OnBtGet() 
{
	// TODO: Add your control notification handler code here
	m_lclist.DeleteAllItems();

	m_nTotalCount = 0;
	m_nSkipCount = 0;
	m_nSaveCount = 0;
	
	GetDlgItem(IDC_BT_GET)->EnableWindow(FALSE);
	
	if(GetLogPath())
	{
		if(m_hWait) return;
		m_hWait = CreateDialog(AfxGetInstanceHandle(), MAKEINTRESOURCE(IDD_PLEASEWAIT), this->m_hWnd, dlgProc);

		CString strTerminalID;
		int nPos = m_strLogPath.Find("_logdata", 0);
		if(nPos >= 0)
		{
			strTerminalID.Format("%s", m_strLogPath.Mid(nPos-8, 8));
			m_TerminalID = atoi(strTerminalID);
			if(m_TerminalID > 0)
			{
				CString strPath(m_strLogPath.GetBuffer(0));
				strPath += "\\mnt\\nand\\database\\log";
				CString strFindFile(strPath.GetBuffer(0));
				strFindFile += "\\*.dat";

				HANDLE hFindFile = NULL;
				WIN32_FIND_DATA wfd = { 0 };
				hFindFile = FindFirstFile(strFindFile, &wfd);
				if(hFindFile != INVALID_HANDLE_VALUE)
				{
					do {
						CString strFileName(wfd.cFileName);
						if(strFileName.Find(".dat", 0) >= 0)
						{
							CString strFilePath(strPath.GetBuffer(0));
							strFilePath += "\\";
							strFilePath += strFileName;
							ProcessLogData(strFilePath, strTerminalID);
						}
					} while(FindNextFile(hFindFile, &wfd));
					FindClose(hFindFile);
				}
			}
		}
		else
		{
			strTerminalID.Format("%s", m_strLogPath.Right(8));
			m_TerminalID = atoi(strTerminalID);
			if(m_TerminalID > 0) 
			{
				CString strPath(m_strLogPath.GetBuffer(0));
				strPath += "\\log";
				CString strFindFile(strPath.GetBuffer(0));
				strFindFile += "\\*.dat";

				HANDLE hFindFile = NULL;
				WIN32_FIND_DATA wfd = { 0 };
				hFindFile = FindFirstFile(strFindFile, &wfd);
				if(hFindFile != INVALID_HANDLE_VALUE)
				{
					do {
						CString strFileName(wfd.cFileName);
						if(strFileName.Find(".dat", 0) >= 0 || strFileName.Find(".DAT", 0))
						{
							CString strFilePath(strPath.GetBuffer(0));
							strFilePath += "\\";
							strFilePath += strFileName;
							ProcessLogData(strFilePath, strTerminalID);
						}
					} while(FindNextFile(hFindFile, &wfd));
					FindClose(hFindFile);
				}			
			}
		}

		if(m_hWait) ::EndDialog(m_hWait, TRUE);
		m_hWait = NULL;
	}

	GetDlgItem(IDC_BT_GET)->EnableWindow(TRUE);

	if(m_lclist.GetItemCount() > 0 ) GetDlgItem(IDC_BT_SAVE)->EnableWindow(TRUE);
	else GetDlgItem(IDC_BT_SAVE)->EnableWindow(FALSE);
}

void CImportLogDlg::OnCancel() 
{
	// TODO: Add your control notification handler code here
	CDialog::OnCancel();	
}

BOOL CImportLogDlg::GetLogPath()
{
	UpdateData(TRUE);

	BOOL bRet = FALSE;
	
	LPMALLOC pMalloc;

	if(SHGetMalloc (&pMalloc)!= NOERROR) return bRet;

	BROWSEINFO		bInfo;
	LPITEMIDLIST	pidl;

	memset((PVOID) &bInfo, 0, sizeof (BROWSEINFO));

	if(!m_strInitDir.IsEmpty())
	{
		OLECHAR       olePath[MAX_PATH];
		ULONG         chEaten;
		ULONG         dwAttributes;
		HRESULT       hr;
		LPSHELLFOLDER pDesktopFolder;

		if(SUCCEEDED(SHGetDesktopFolder(&pDesktopFolder)))
		{
			MultiByteToWideChar(CP_ACP, MB_PRECOMPOSED, m_strInitDir.GetBuffer(MAX_PATH), -1, olePath, MAX_PATH);

			m_strInitDir.ReleaseBuffer(-1);
			hr = pDesktopFolder->ParseDisplayName(NULL,
												NULL,
												olePath,
												&chEaten,
												&pidl,
												&dwAttributes);
			if(FAILED(hr))
			{
				pMalloc ->Free (pidl);
				pMalloc ->Release ();
				return bRet;
			}

			bInfo.pidlRoot = pidl;
		}
	}

	char szLogPath[MAX_PATH+1] ={0,};
	bInfo.hwndOwner = NULL;
	bInfo.pszDisplayName = szLogPath;//m_strLogPath.GetBuffer(MAX_PATH);
	bInfo.lpszTitle = "";
	bInfo.ulFlags = BIF_RETURNFSANCESTORS|BIF_RETURNONLYFSDIRS;
	bInfo.lpfn = NULL;				// address of callback function
	bInfo.lParam = (LPARAM)this;    // pass address of object to callback function

	if((pidl = ::SHBrowseForFolder(&bInfo)) != NULL)
	{
		if(::SHGetPathFromIDList(pidl, szLogPath) == TRUE)
		{
			bRet = TRUE;
			m_strLogPath = szLogPath;
		}
	}

	pMalloc ->Free(pidl);
	pMalloc ->Release();
	UpdateData(FALSE);

	return bRet;
}

int CImportLogDlg::ProcessLogData(CString strFilePath, CString strTerminalID)
{
	FILE*	fp=NULL;
	fp = fopen(strFilePath.GetBuffer(0), "rb");
	if(fp)
	{
		fseek(fp, 0, SEEK_END);
		int nSize = ftell(fp);
		fseek(fp, 0, SEEK_SET);
		while(nSize)
		{
			PK_LOG_DATA_30 LogData; memset(&LogData, 0, sizeof(PK_LOG_DATA_30));
			fread(&LogData, sizeof(PK_LOG_DATA_30), 1, fp);
			nSize -= sizeof(PK_LOG_DATA_30);

			if(IsExistLog(&LogData, atoi(strTerminalID)) == FALSE)
			{
				if(sc.savemode == 0 || LogData.Result == 0)
				{
					CString strLog;
					if(LogData.UserID == -1)
						strLog.Format("%04d%02d%02d%02d%02d%02d%d", LogData.TimeInfo.year, LogData.TimeInfo.mon, LogData.TimeInfo.day, LogData.TimeInfo.hour, LogData.TimeInfo.min, LogData.TimeInfo.sec, LogData.UserID);
					else
						strLog.Format("%04d%02d%02d%02d%02d%02d%03d", LogData.TimeInfo.year, LogData.TimeInfo.mon, LogData.TimeInfo.day, LogData.TimeInfo.hour, LogData.TimeInfo.min, LogData.TimeInfo.sec, LogData.UserID);

					BYTE* pPictureData = FindPictureFromLocalDisk(strFilePath, strLog);
					SaveTerminalAccessLog(m_TerminalID, &LogData, pPictureData);
					if(pPictureData) delete pPictureData;
					m_nSaveCount ++;
				}
				else
				{
					m_nSkipCount ++;
				}
			}
			else
			{
				m_nSkipCount ++;
			}

			m_nTotalCount ++;
		}
		fclose(fp);
	}

	m_strStatus.Format("Total Log : %d,  Old Log : %d,  New Log : %d", m_nTotalCount, m_nSkipCount, m_nSaveCount);
	UpdateData(FALSE);
	return 0;
}

BYTE* CImportLogDlg::FindPictureFromLocalDisk(CString strFilePath, CString strLog)
{
	BYTE* pPictureData = NULL;
	CString strPath(m_strLogPath.GetBuffer(0));

	int nPos = strPath.Find("_logdata", 0);
	if(nPos >= 0)
		strPath += "\\mnt\\nand\\database\\log\\pictures\\*";
	else
		strPath += "\\log\\pictures\\*";
			
	HANDLE hFindFile = NULL;
	WIN32_FIND_DATA wfd = { 0 };
	hFindFile = FindFirstFile(strPath, &wfd);
	if(hFindFile != INVALID_HANDLE_VALUE)
	{
		do {
			if(wfd.dwFileAttributes == FILE_ATTRIBUTE_DIRECTORY)
			{
				CString strFolderName(wfd.cFileName);
				if(strFolderName.Compare(".") != 0 && strFolderName.Compare("..") != 0)
				{
					CString str(strPath);
					str.Replace("*", strFolderName);
					str += "\\UR" + strLog + ".jpg";
					CFileFind finder;
					BOOL bRet =finder.FindFile(str);
					finder.Close();
					if(bRet == FALSE)
					{
						str.Replace("UR", "UU");
						//CString str2;
						//str2 = str.Left(16) + "-1" + ".jpg";
						bRet =finder.FindFile(str);
						finder.Close();
					}

					if(bRet)
					{
						FILE* fp=NULL;
						fp = fopen(str, "r+b");
						if(fp)
						{
							fseek(fp, 0, SEEK_END);
							int nSize = ftell(fp);
							fseek(fp, 0, SEEK_SET);
							pPictureData = new BYTE[nSize+sizeof(PICTURE_HEADER)];
							fread(&pPictureData[sizeof(PICTURE_HEADER)], nSize, 1, fp);
							PICTURE_HEADER ph; memset(&ph, 0, sizeof(PICTURE_HEADER));
							sprintf((char*)ph.Type, "jpg");
							ph.Size = nSize;
							memcpy(pPictureData, &ph, sizeof(PICTURE_HEADER));
							fclose(fp);
							break;
						}
					}
				}
			}
		} while(FindNextFile(hFindFile, &wfd));
		FindClose(hFindFile);
	}

	return pPictureData;
}

BOOL CImportLogDlg::IsExistLog(PK_LOG_DATA_30 *pLogData, long TerminalID)
{
	char	d_Date[9]={0,};
	char	d_Time[7]={0,};
	long	d_UserID;
	DWORD	dwLen;

	sprintf(d_Date, "%04d%02d%02d", pLogData->TimeInfo.year, pLogData->TimeInfo.mon, pLogData->TimeInfo.day);
	sprintf(d_Time, "%02d%02d%02d", pLogData->TimeInfo.hour, pLogData->TimeInfo.min, pLogData->TimeInfo.sec);

	CString strQuery;
	strQuery.Format("where C_Date = '%s' and C_Time = '%s' and L_TID = %d and L_UID = %d", d_Date, d_Time, TerminalID, pLogData->UserID);
	DWORD dwError = theApp.udb.dbRecordRead("tEnter", 1, strQuery, "L_UID", COL_LONG, &d_UserID, sizeof LONG, &dwLen);
	if(RSP_NODATA == dwError) return FALSE;

	return TRUE;
}

int CImportLogDlg::SaveTerminalAccessLog(long TerminalID, PK_LOG_DATA_30 *pLogData, BYTE *pPictureData)
{
	DWORD	dwRet = 0;
	char    d_UserName[SIZE_NAME+1]={0,};
	char    d_Unique[SIZE_UNIQUEID+1]={0,};
	char	d_Office[SIZE_OFFICE_CODE+1]={0,};
	char	d_Post[SIZE_POST_CODE+1]={0,};
	char	d_Date[9]={0,};
	char	d_Time[7]={0,};
	long	d_UserID;
	long	d_TerminalID;
	long	d_MatchingType;
	long	d_Mode;
	long	d_Result;
	long	d_Type = 1;
	char    d_Card[SIZE_CARDNUM+1]={0,};
	long	d_IsPicture = 0;
	long	d_Etc;
	DWORD	dwError;
	int		nItem = m_lclist.GetItemCount();
	
	if(pLogData->TimeInfo.year != 65535)
	{
		char	szQuery[1025];
		DWORD	dwLen;

		sprintf(d_Date, "%04d%02d%02d", pLogData->TimeInfo.year, pLogData->TimeInfo.mon, pLogData->TimeInfo.day);
		sprintf(d_Time, "%02d%02d%02d", pLogData->TimeInfo.hour, pLogData->TimeInfo.min, pLogData->TimeInfo.sec);
		sprintf(d_Card, "%s", pLogData->RFID);
		d_TerminalID = TerminalID;
		d_UserID = pLogData->UserID;
		d_MatchingType = pLogData->MatchingType;
		d_Result = pLogData->Result;
		d_Mode = pLogData->Mode;
		d_IsPicture = pPictureData ? TRUE : FALSE;
		d_Etc = pLogData->TimeInfo.dummy; // 식수모드
		
		// Access Log
		sprintf(szQuery, "where L_ID = %d", pLogData->UserID);

		dwError = theApp.udb.dbRecordRead("tUser", 3, szQuery, 
			"C_Name", COL_VCHAR, d_UserName, sizeof d_UserName, &dwLen,
			"C_Unique", COL_VCHAR, d_Unique, sizeof d_Unique, &dwLen,
			"L_Type", COL_LONG, &d_Type, sizeof LONG, &dwLen);

		if(RSP_OK == dwError)
		{
			if(d_Type == 0) // User Type
			{
				// 사원
				sprintf(szQuery, "where L_UID = %d", pLogData->UserID);

				dwError = theApp.udb.dbRecordRead("tEmploye", 2, szQuery, 
					"C_Office", COL_VCHAR, d_Office, sizeof d_Office, &dwLen,
					"C_Post", COL_VCHAR, d_Post, sizeof d_Post, &dwLen);
			}
			else
			{
				// 방문객
				sprintf(szQuery, "where L_UID = %d", pLogData->UserID);

				dwError = theApp.udb.dbRecordRead("tVisitor", 2, szQuery, 
					"C_Office", COL_VCHAR, d_Office, sizeof d_Office, &dwLen,
					"C_Post", COL_VCHAR, d_Post, sizeof d_Post, &dwLen);
			}
		}

		CString str;
		str.Format("%.4s-%.2s-%.2s %.2s:%.2s:%.2s", &d_Date[0], &d_Date[4], &d_Date[6], &d_Time[0], &d_Time[2], &d_Time[4]);
		m_lclist.InsertItem(nItem, str);
		m_lclist.SetCheck(nItem, TRUE);
		//출입문 ID
		m_lclist.SetItemText(nItem, 1, Val2Str(d_TerminalID, sc.tidCipher));
		//출입자 ID
		if(d_UserID < 0) str = NONE_DEFINED;
		else str = Val2Str(d_UserID, sc.uidCipher);
		m_lclist.SetItemText(nItem, 2, str);
		//출입자 NAME
		m_lclist.SetItemText(nItem, 3, d_UserName);
		//출입자 주민번호
		m_lclist.SetItemText(nItem, 4, d_Unique);

		//출입자 Class(User or Visitor)
		if(d_Type == 0) str = theApp.multiLang->GetTextItem(TDS_USER);
		else if(d_Type == 1) str = theApp.multiLang->GetTextItem(TDS_VISITOR);
		else str = NONE_DEFINED;
		m_lclist.SetItemText(nItem, 5, str);

		//출입 Mode
		if(d_Mode == 1) str = theApp.multiLang->GetTextItem(TDS_AUTH_MODE_TA_1);
		else if(d_Mode == 2) str = theApp.multiLang->GetTextItem(TDS_AUTH_MODE_TA_2);
		else if(d_Mode == 3) str = theApp.multiLang->GetTextItem(TDS_AUTH_MODE_ACCESS);
		else if(d_Mode == 4) str = theApp.multiLang->GetTextItem(TDS_AUTH_MODE_TA_3);
		else if(d_Mode == 5) str = theApp.multiLang->GetTextItem(TDS_AUTH_MODE_TA_4);
		else if(d_Mode == 48) str = theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F3_0);
		else if(d_Mode == 49) str = theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F3_1);
		else if(d_Mode == 50) str = theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F3_2);
		else if(d_Mode == 51) str = theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F3_3);
		else if(d_Mode == 52) str = theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F3_4);
		else if(d_Mode == 53) str = theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F3_5);
		else if(d_Mode == 54) str = theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F3_6);
		else if(d_Mode == 55) str = theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F3_7);
		else if(d_Mode == 56) str = theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F3_8);
		else if(d_Mode == 57) str = theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F3_9);
		else if(d_Mode == 64) str = theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F4_0);
		else if(d_Mode == 65) str = theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F4_1);
		else if(d_Mode == 66) str = theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F4_2);
		else if(d_Mode == 67) str = theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F4_3);
		else if(d_Mode == 68) str = theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F4_4);
		else if(d_Mode == 69) str = theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F4_5);
		else if(d_Mode == 70) str = theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F4_6);
		else if(d_Mode == 71) str = theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F4_7);
		else if(d_Mode == 72) str = theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F4_8);
		else if(d_Mode == 73) str = theApp.multiLang->GetTextItem(TDS_AUTH_MODE_F4_9);
		else if(d_Mode > 100 && d_Mode <= 160)
		{
			str.Format("Ext:%02d", d_Mode-100);
		}
		else str = NONE_DEFINED;

		m_lclist.SetItemText(nItem, 6, str);
		//출입 Type
		if(d_MatchingType == 0) str = theApp.multiLang->GetTextItem(TDS_RESULT_TYPE0);
		else if(d_MatchingType == 1) str = theApp.multiLang->GetTextItem(TDS_RESULT_TYPE1);
		else if(d_MatchingType == 2) str = theApp.multiLang->GetTextItem(TDS_RESULT_TYPE2);
		else if(d_MatchingType == 3) str = theApp.multiLang->GetTextItem(TDS_RESULT_TYPE3);
		else if(d_MatchingType == 4) str = theApp.multiLang->GetTextItem(TDS_RESULT_TYPE4);
		else if(d_MatchingType == 5) str = theApp.multiLang->GetTextItem(TDS_RESULT_TYPE5);
		else if(d_MatchingType == 6) str = theApp.multiLang->GetTextItem(TDS_RESULT_TYPE6);
		else if(d_MatchingType == 7) str = theApp.multiLang->GetTextItem(TDC_MOBILEKEY);
		else if(d_MatchingType == 8) str = theApp.multiLang->GetTextItem(TDS_RESULT_TYPE_8);
		else if(d_MatchingType == 9) str = theApp.multiLang->GetTextItem(TDS_RESULT_TYPE_9);
		else str = NONE_DEFINED;
		m_lclist.SetItemText(nItem, 7, str);
		//출입 Result
		//itoa(d_result, (char*)str.GetBuffer(0), 10);
		switch(d_Result)
		{
			case 0x00: m_lclist.SetItemText(nItem,8,theApp.multiLang->GetTextItem(TDS_SUCCESS));break;
			case 0x01: m_lclist.SetItemText(nItem,8,theApp.multiLang->GetTextItem(TDS_INVALID_USER));break;
			case 0x02: m_lclist.SetItemText(nItem,8,theApp.multiLang->GetTextItem(TDS_MATCHING_FAILED));break;
			case 0x03: m_lclist.SetItemText(nItem,8,theApp.multiLang->GetTextItem(TDS_NO_PERMISSION));break;
			case 0x04: m_lclist.SetItemText(nItem,8,theApp.multiLang->GetTextItem(TDS_CAPTURE_FAILED));break;
			case 0x05: m_lclist.SetItemText(nItem,8,theApp.multiLang->GetTextItem(TDS_DUPLICATE));break;
			case 0x06: m_lclist.SetItemText(nItem,8,theApp.multiLang->GetTextItem(TDS_BAD_PASSBACK));break;
			case 0x09: m_lclist.SetItemText(nItem,8,theApp.multiLang->GetTextItem(TDS_FACE_DETECTION));break;
			case 0x0a: m_lclist.SetItemText(nItem,8,theApp.multiLang->GetTextItem(TDC_BLACKLIST_ATTEMPT));break;
			case 0x20: m_lclist.SetItemText(nItem,8,theApp.multiLang->GetTextItem(TDS_SOFT_PASSBACK_SUCCESS));break;
			case 0x21: m_lclist.SetItemText(nItem,8,theApp.multiLang->GetTextItem(TDS_DURESS_FINGER));break;
			default:
				m_lclist.SetItemText(nItem,8,theApp.multiLang->GetTextItem(TDS_FAIL));
		}

		if(d_IsPicture > 0)
		{
			m_lclist.SetItem(nItem, 0, LVIF_IMAGE, NULL, 1, INDEXTOSTATEIMAGEMASK(1), LVIS_STATEIMAGEMASK, 0);
		}

		USB_LOG_INFO* pLogInfo; 

		pLogInfo = (USB_LOG_INFO*)m_lclist.GetItemData(nItem);
		if(pLogInfo) delete pLogInfo; pLogInfo = NULL;

		pLogInfo = new USB_LOG_INFO;
		memset(pLogInfo, 0, sizeof(USB_LOG_INFO));
		memcpy(&pLogInfo->LogData, pLogData, sizeof(PK_LOG_DATA_30));
		if(pPictureData)
		{
			PICTURE_HEADER ph;
			memcpy(&ph, pPictureData, sizeof(PICTURE_HEADER)); // 포맷 : Type(4)+Size(4)+Image
			pLogInfo->PictureDataLength = ph.Size + sizeof(PICTURE_HEADER);
			memcpy(pLogInfo->PictureData, pPictureData, pLogInfo->PictureDataLength);
		}

		m_lclist.SetItemData(nItem, (DWORD)pLogInfo);
	}

	return 0;
}

BOOL CImportLogDlg::FindPictureFromLocalDisk(CString strPicName)
{
	CString strIdxName, strFullName;
	strIdxName = strPicName.Left(10);
	
	strFullName.Format("%s\\%s\\%s.idx", sc.picturepath, strPicName.Left(8), strIdxName);

	FILE* IdxPtr = fopen(strFullName, "r+b");
	if(IdxPtr == NULL) return FALSE;

	PICTURE_INDEX pidx; memset(&pidx, 0, sizeof(PICTURE_INDEX));

	fseek(IdxPtr, 0, SEEK_END);
	int FileSize = ftell(IdxPtr);
	if(FileSize < sizeof(PICTURE_INDEX))
	{
		if(IdxPtr) fclose(IdxPtr);
		return NULL;
	}
	fseek(IdxPtr, 4, SEEK_SET);
	for(int i = 0; i < (FileSize-4)/sizeof(PICTURE_INDEX); i ++)
	{
		PICTURE_INDEX idx;
		fread(&idx, 1, sizeof(PICTURE_INDEX), IdxPtr);
		if(strncmp(idx.szPicName, strPicName, 32) == 0)
		{
			memcpy(&pidx, &idx, sizeof(PICTURE_INDEX));
			break;
		}
	}

	strFullName.Replace(".idx", ".dat");

	if(pidx.PicSize)
	{
		if(IdxPtr) fclose(IdxPtr);
		return TRUE;
	}

	if(IdxPtr) fclose(IdxPtr);
	return FALSE;
}


void CImportLogDlg::OnBtSave() 
{
	// TODO: Add your control notification handler code here
	m_LogTotalCount = m_lclist.GetItemCount();
	if(m_LogTotalCount > 0)
	{
		GetDlgItem(IDC_BT_SAVE)->EnableWindow(FALSE);
		m_ProcessingIndex = 0;
		SendLogData();
	}
}


void CImportLogDlg::SendLogData() 
{
	char szStatus[100]={0,};
	int ExtraLen = 0;

	if(m_ProcessingIndex < m_LogTotalCount)
	{
		m_lclist.EnsureVisible(m_ProcessingIndex, FALSE);
		m_lclist.SetItemState(m_ProcessingIndex, LVIS_SELECTED, LVIS_SELECTED);	

		USB_LOG_INFO* pLogInfo = (USB_LOG_INFO*)m_lclist.GetItemData(m_ProcessingIndex);

		ExtraLen = sizeof(pLogInfo->LogData) + pLogInfo->PictureDataLength;
		
		PACKET_HEADER ph;
		memset(&ph, 0x00, sizeof PACKET_HEADER);

		ph.Start = START_MARK;
		ph.Command = CMD_SEND_USBACCESSLOG;
		ph.ClientID = sc.cid;
		ph.TerminalID = m_TerminalID;
		ph.Param1 = 0;
		ph.Param2 = 1;
		ph.Param3[0] = 0x02;
		ph.Param3[1] = 0x00;
		ph.Param3[3] = IsValidPicture(pLogInfo->PictureData, pLogInfo->PictureDataLength);
		memset(ph.ErrorCode, 0x30, LEN_ERRORCODE);
		ph.ExtraDataLen = ExtraLen;
		ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
		ph.ExtraCheckSum += GetExtraCheckSum((BYTE*)&pLogInfo->LogData, sizeof(PK_LOG_DATA_30));
		ph.ExtraCheckSum += GetExtraCheckSum((BYTE*)pLogInfo->PictureData, pLogInfo->PictureDataLength);

		BYTE extData[MAX_SOCKET_BUFFSIZE];
		memcpy(&extData[0], &pLogInfo->LogData, sizeof PK_LOG_DATA_30);
		memcpy(&extData[sizeof PK_LOG_DATA_30], pLogInfo->PictureData, pLogInfo->PictureDataLength);

		theApp.pSocket->SendPacket(ph, extData);
		SetTimer(TIMER_EVENT, TRANS_TIMEOUT, NULL);
	}
}

void CImportLogDlg::OnTimer(UINT nIDEvent) 
{
	// TODO: Add your message handler code here and/or call default
	if(nIDEvent == TIMER_EVENT)
	{
		KillTimer(nIDEvent);
		PACKET_HEADER	ph;
		memset(&ph, 0x00, BLOCKHEADSIZE);
		ph.Start = START_MARK;
		ph.Command = CMD_SEND_USBACCESSLOG;
		ph.ClientID = sc.cid;
		memcpy(ph.ErrorCode, "1010", 4); // Server Response TimeOut
		ph.ExtraDataLen = 0;

		OnSocketReceive((BYTE*)&ph, BLOCKHEADSIZE);
	}	
	CDialog::OnTimer(nIDEvent);
}
