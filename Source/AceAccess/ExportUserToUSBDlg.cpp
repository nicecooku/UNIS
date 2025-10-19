// ExportUserToUSBDlg.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "ExportUserToUSBDlg.h"
#include "../Common/UCMultiLang/UCMultiLang.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CExportUserToUSBDlg dialog
extern BYTE ExtraData[EXTRA_DATASIZE];
extern BYTE FaceData[EXTRA_DATASIZE*2];

CExportUserToUSBDlg::CExportUserToUSBDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CExportUserToUSBDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CExportUserToUSBDlg)
		// NOTE: the ClassWizard will add member initialization here
	//}}AFX_DATA_INIT
}


void CExportUserToUSBDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CExportUserToUSBDlg)
	DDX_Control(pDX, IDC_LIST_ADMIN, m_lcAdmin);
	DDX_Control(pDX, IDC_PROGRESS1, m_ProgressBar);
	DDX_Control(pDX, IDC_CB_DRIVE, m_cbDrive);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CExportUserToUSBDlg, CDialog)
	//{{AFX_MSG_MAP(CExportUserToUSBDlg)
	ON_BN_CLICKED(IDC_BT_SAVE, OnBtSave)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CExportUserToUSBDlg message handlers

BOOL CExportUserToUSBDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	// TODO: Add extra initialization here
	GetDlgItem(IDC_BT_SAVE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_COPY));
	GetDlgItem(IDOK)->SetWindowText(theApp.multiLang->GetTextItem(TDM_CLOSE));
	GetDlgItem(IDC_ST_ADMIN)->SetWindowText(theApp.multiLang->GetTextItem(TDS_UNASSIGNED_ADMIN));

	SetWindowText(theApp.multiLang->GetTextItem(TDS_USER_COPYTO_USB));

	// 관리자 목록 생성
	m_lcAdmin.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT | LVS_EX_CHECKBOXES);
	m_lcAdmin.InsertColumn(0, theApp.multiLang->GetTextItem(TDS_MARK_ALLCANCEL), LVCFMT_LEFT, 25); // Check Column
	m_lcAdmin.InsertColumn(1, theApp.multiLang->GetTextItem(TDS_ID), LVCFMT_LEFT, 80);
	m_lcAdmin.InsertColumn(2, theApp.multiLang->GetTextItem(TDS_NAME), LVCFMT_LEFT, 120);

	char szAuthority[30]={0,};
	int nCount = m_pList->GetItemCount();
	m_nSelRecord = 0;
	for(int i = 0; i < nCount; i ++)
	{
		if(m_pList->GetCheck(i)) 
		{
			m_nSelRecord ++;
			CString str;
			str = m_pList->GetItemText(i, TNU_AUTHORITY);
			//m_pList->GetItemText(i, TNU_AUTHORITY, szAuthority, sizeof(szAuthority));
			//CString str(szAuthority);
			if(str.Find("2000", 0) != -1)
			{
				// 관리자
				m_lcAdmin.InsertItem(m_lcAdmin.GetItemCount(), "");
				m_lcAdmin.SetItemText(m_lcAdmin.GetItemCount()-1, 1, (LPCTSTR)m_pList->GetItemText(i, TNU_USERID));
				m_lcAdmin.SetItemText(m_lcAdmin.GetItemCount()-1, 2, (LPCTSTR)m_pList->GetItemText(i, TNU_NAME));
			}
		}
	}

	// 이동식 드라이브를 찾아서 추가한다.
	char szCurrentDrive[MAX_PATH];
	char szName[80];
	UINT nDriveType;
	
	char cRemoveable[30][1]={0,};
	
	nCount = 0;
	for (int nDrives = 0; nDrives < 30; nDrives ++)
	{
        wsprintf (szCurrentDrive, "%c", nDrives + 'A');
        strcpy (szName, szCurrentDrive);
        strcat (szCurrentDrive, _T (":\\"));
        nDriveType = ::GetDriveType (szCurrentDrive);
        switch(nDriveType)
        {
        case DRIVE_UNKNOWN:
            break;
        case DRIVE_NO_ROOT_DIR:
            break;
        case DRIVE_REMOVABLE:
            wsprintf (cRemoveable[nCount],"%c:",nDrives + 'A');
			m_cbDrive.AddString(cRemoveable[nCount]);
            nCount++;
            break;
        case  DRIVE_FIXED:
            break;
        case DRIVE_REMOTE:
            break;
        case DRIVE_CDROM:
            break;
        case DRIVE_RAMDISK:
            break;
        default:
            break;
		}
		
	}
	
	m_cbDrive.SetCurSel(0);

	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CExportUserToUSBDlg::OnBtSave() 
{
	// TODO: Add your control notification handler code here
	UpdateData(TRUE);

	GetDlgItem(IDC_BT_SAVE)->EnableWindow(FALSE);
	
	unsigned short HeaderLen=0;
	long DataLen=0;
	USB_USER_INFO usbUserInfo; memset(&usbUserInfo, 0 ,sizeof(usb_user_info));
	long TerminalID = 0;
	long nSelRecord = m_nSelRecord, nRecord = 0, nTotalSize = 0, nMaxReocrds = 100;
	long nProgress = 0;
	char szPath[MAX_PATH+1]={0,};
	CString strDrive;

	USB_FILE_HEADER fh; memset(&fh, 0, sizeof(USB_FILE_HEADER));
	fh.Format = 0x01;
	fh.Encryption = 1;
	fh.RecordNum = 0; // 나중에 계산
	fh.UserInfoSize = sizeof(USB_USER_INFO);
	fh.TotalSize = 0; // 나중에 계산

	m_cbDrive.GetWindowText(strDrive);

	if(strDrive.GetLength() == 0) 
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_FILECOPY));
		return;
	}

	CString strPath;
	strPath.Format("%s\\unisuser", strDrive);

	//CString strDirFile = strPath + CString("\\*.*");
	RemoveAllFolderNFile(strPath);
	CreateDirectoryWithFullPath(strPath);

	// 레코드 개수를 미리 구한다.

	m_ProgressBar.SetRange(0, nSelRecord);

	nRecord = 0;

	BYTE* pBuffer = (BYTE*)malloc(30000*1024);
	UINT  pos = 0;

	int nCount = m_pList->GetItemCount();

	int nIdx = 0;
	for(int i = 0; i < nCount; i ++)
	{
		if(m_pList->GetCheck(i))
		{
			sprintf(szPath, "%s\\unisuser\\%04d.dat", strDrive, i>0 ? i/nMaxReocrds : 0);
			//sprintf(szPath, "%s\\unisuser\\%04d.dat", strDrive, nIdx>0 ? nIdx/nMaxReocrds : 0);

			int UserID = atoi(m_pList->GetItemText(i, TNU_USERID));	
			
			memset(&usbUserInfo, 0 ,sizeof(USB_USER_INFO));
			usbUserInfo.Type[0] = 'U';
			usbUserInfo.Type[1] = 'R';
			MakeUserInfo(UserID, TerminalID, &usbUserInfo.pkUserInfo);
			memset(ExtraData, 0, sizeof(ExtraData));
			DataLen = MakeUserData(UserID, &usbUserInfo.pkUserInfo, ExtraData);
			usbUserInfo.Length = sizeof(USB_USER_INFO) + DataLen;
			nTotalSize += usbUserInfo.Length; // 파일헤더를 제외한 길이

			memcpy(&pBuffer[sizeof(USB_FILE_HEADER)+pos], (BYTE*)&usbUserInfo, sizeof(USB_USER_INFO)); pos += sizeof(USB_USER_INFO);
			memcpy(&pBuffer[sizeof(USB_FILE_HEADER)+pos], (BYTE*)ExtraData, DataLen); pos += DataLen;

			nRecord ++;
			nSelRecord --;
			m_ProgressBar.SetPos(++nProgress);

			if(i != 0)
			{
				if((i / nMaxReocrds != (i+1) / nMaxReocrds) || nSelRecord == 0)				
				{
					// 레코드 마지막
					fh.RecordNum = nRecord;
					fh.TotalSize = nTotalSize;
					memcpy(&pBuffer[0], (BYTE*)&fh, sizeof(USB_FILE_HEADER));

					CreateDirectoryWithFullPath(strPath);
					SaveUserData(szPath, pBuffer, nTotalSize);
					nRecord=0;
					nTotalSize=0;
					pos=0;
				}
			}
			else
			{
				if(nSelRecord == 0)
				{
					fh.RecordNum = nRecord;
					fh.TotalSize = nTotalSize;
					memcpy(&pBuffer[0], (BYTE*)&fh, sizeof(USB_FILE_HEADER));
					
					CreateDirectoryWithFullPath(strPath);
					SaveUserData(szPath, pBuffer, nTotalSize);

					nRecord=0;
					nTotalSize=0;
					pos=0;
				}
			}

			/*
#ifdef _AC7000_MULTI
			// 얼굴 데이터는 최대 ExtraData 사이즈 보다 큰경우가 있어서 별도로 보낸다.
			memset(FaceData, 0, sizeof(FaceData));
			int faceLen  = MakeFaceData(UserID, &usbUserInfo.pkUserInfo, FaceData);
#endif
			*/
		}
	}
	if(pBuffer) free(pBuffer);

	GetDlgItem(IDC_BT_SAVE)->EnableWindow(TRUE);
}

void CExportUserToUSBDlg::OnOK() 
{
	// TODO: Add extra validation here
	
	CDialog::OnOK();
}


int CExportUserToUSBDlg::MakeUserInfo(long UserID, long TerminalID, PK_USER_INFO* pUserInfo)
{
	char	szQuery[1025];
	DWORD	dwLen;

	memset(d_Name, 0x00, sizeof(d_Name));
	memset(d_Unique, 0x00, sizeof(d_Unique));
	memset(d_Password, 0x00, sizeof(d_Password));
	memset(d_DuressFinger, 0x00, sizeof(d_DuressFinger)); l_DuressFinger = 0;

	d_blacklist = 0;
	d_exceptpassback = 0;
	sprintf(szQuery, "where L_Id = %d", UserID);

	DWORD dwError = theApp.udb.dbRecordRead("tUser", 14, szQuery,
		"C_Name", COL_VCHAR, d_Name, sizeof d_Name, &dwLen,
		"C_Unique", COL_VCHAR, d_Unique, sizeof d_Unique, &dwLen,
		"L_OptDateLimit", COL_LONG, &d_OptDateLimit, sizeof LONG, &dwLen,
		"C_DateLimit", COL_CHAR, d_DateLimit, sizeof d_DateLimit, &dwLen,
		"L_AccessType", COL_LONG, &d_AccessType, sizeof LONG, &dwLen,
		"C_Password", COL_VCHAR, d_Password, sizeof d_Password, &dwLen,
		"L_Identify", COL_LONG, &d_Identify, sizeof LONG, &dwLen,
		"L_VerifyLevel", COL_LONG, &d_VerifyLevel, sizeof LONG, &dwLen,
		"C_AccessGroup", COL_CHAR, d_AccessGroup, sizeof d_AccessGroup, &dwLen,
		"L_Blacklist", COL_LONG, &d_blacklist, sizeof LONG, &dwLen,
		"L_ExceptPassback", COL_LONG, &d_exceptpassback, sizeof LONG, &dwLen,
		"L_Partition", COL_LONG, &d_Partition, sizeof LONG, &dwLen,
		"L_FaceIdentify", COL_LONG, &d_Face1toN, sizeof LONG, &dwLen,
		"B_DuressFinger", COL_LVBINARY, d_DuressFinger, sizeof(d_DuressFinger), &l_DuressFinger);

	if(RSP_OK == dwError)
	{
		pUserInfo->UserID = UserID;

		char szUserID[SIZE_USERIDSTR];
		char tFormat[30]; 
		sprintf(tFormat, "%%0%dd", sc.uidCipher);
		sprintf(szUserID, tFormat, UserID);

		int nItem = m_lcAdmin.FindItemWithColumnID(1, szUserID);
		if(nItem >= 0 && m_lcAdmin.GetCheck(nItem)) 
			pUserInfo->Property.admin = 1;
		else
			pUserInfo->Property.admin = 0;

		//pUserInfo->Property.admin = IsAdmin(TerminalID, UserID);  // 사용안함
		switch(d_AccessType) {
		case 0:
			pUserInfo->Property.finger = 1;
			break;
		case 1:
			pUserInfo->Property.fpcard = 1;
			break;
		case 2:
			pUserInfo->Property.password = 1;
			break;
		case 3:
			pUserInfo->Property.card = 1;
			break;
		case 4:
			pUserInfo->Property.card = 1;
			pUserInfo->Property.finger = 1;
			break;
		case 5:
			pUserInfo->Property.operation = 1;
			pUserInfo->Property.card = 1;
			pUserInfo->Property.finger = 1;
			break;
		case 6:
			pUserInfo->Property.card = 1;
			pUserInfo->Property.password = 1;
			break;
		case 7:
			pUserInfo->Property.operation = 1;
			pUserInfo->Property.card = 1;
			pUserInfo->Property.password = 1;
			break;
		case 8:
			pUserInfo->Property.cardid = 1;
			pUserInfo->Property.finger = 1;
			break;
		case 9:
			pUserInfo->Property.cardid = 1;
			pUserInfo->Property.password = 1;
			break;
		case 10:
			pUserInfo->Property.operation = 1;
			pUserInfo->Property.finger = 1;
			pUserInfo->Property.password = 1;
			break;
		case 11:
			pUserInfo->Property.finger = 1;
			pUserInfo->Property.password = 1;
			break;
		case 12:
			pUserInfo->Property.operation = 1;
			pUserInfo->Property.card = 1;
			pUserInfo->Property.finger = 1;
			pUserInfo->Property.password = 1;
			break;
		};
		
#ifdef _AC7000
		if(d_AccessType > 12)
		{
			// AuthTypeEx > 0 경우 pUserInfo->Property는 단말기에 사용되지 않으나
			// 단말기로 인증 데이터 전송시 pUserInfo->Property를 체크하기 대문에 일단 설정 해준다. by 이재우
			pUserInfo->AuthTypeEx = d_AccessType + 1;
			GetUserPropertyFromAuthTypeEx(pUserInfo);
		}
#endif

		pUserInfo->SecuLevel.verify = d_VerifyLevel;
		pUserInfo->OptDateLimit = d_OptDateLimit;
		pUserInfo->Property.identify = d_Identify;
		pUserInfo->AccessFlag.Face1toN = d_Face1toN; // 2014.8.28 이재우 추가
		ConvertDateLimit(pUserInfo->StartDate, (BYTE*)&d_DateLimit[0]);
		ConvertDateLimit(pUserInfo->EndDate, (BYTE*)&d_DateLimit[8]);
		memcpy(pUserInfo->AccessGroup, d_AccessGroup, SIZE_CODE4);
		memcpy(pUserInfo->UserName, d_Name, SIZE_TUSERNAME);
		memcpy(pUserInfo->Unique, d_Unique, SIZE_UNIQUEID);
		memcpy(pUserInfo->Password, d_Password, SIZE_PASSWORD);
		if(sc.blacklist && d_blacklist == 1)
			pUserInfo->AccessFlag.blacklist = 1; // blacklist
		else
			pUserInfo->AccessFlag.blacklist = 0; //  일반
		if(d_exceptpassback == 1) pUserInfo->AccessFlag.exceptpassback = 1; // Except Passback Flag
		else pUserInfo->AccessFlag.exceptpassback = 0;

		pUserInfo->Partition = d_Partition;
	}
	return sizeof(PK_USER_INFO);
}


int CExportUserToUSBDlg::MakeUserData(long UserID, PK_USER_INFO* pUserInfo, BYTE* pExtraData)
{
	char	szQuery[1025];
	DWORD	dwError=0;
	DWORD	dwExtraLen=0;
	DWORD   dwLen=0, dwFingerLen=0, dwFaceLen=0;
	SHORT	sLen=0;
	UCBioAPI_FIR_TEXTENCODE	TextFIR;
	UCBioAPI_INPUT_FIR InputFIR;
	UCBioAPI_EXPORT_DATA ExportData;

	// 얼굴 데이터 가져오기
#ifdef _AC7000
//	#ifndef _AC7000_MULTI
		sprintf(szQuery, "WHERE L_UID = %d", UserID);
		dwError = theApp.udb.dbRecordRead("iUserFace", 1, szQuery,
			"B_Face", COL_LVBINARY, d_Face, sizeof d_Face, &dwFaceLen);
		if(RSP_OK == dwError && dwFaceLen > 0 && pUserInfo->AuthTypeEx > 13)
		{
			int pos = 0;
			int FaceNumber = 0;
			int TotalLen = 0;
			int FaceType = 0;

			// FACE_DATA 구조체 참고 
			memcpy(&TotalLen, &d_Face[pos], 4); pos += 4; // total data length
			memcpy(&FaceType, &d_Face[pos], 4); pos += 4; // Face Type skip
			memcpy(&FaceNumber, &d_Face[pos], 4); pos += 4;

			for(int i = 0; i < FaceNumber; i ++)
			{
				pExtraData[dwExtraLen] = 0x08;							dwExtraLen += 1;	
				long DataLen;
				memcpy(&DataLen, &d_Face[pos], 4); pos += 4;
				sLen = DataLen;
				memcpy(&pExtraData[dwExtraLen], &sLen, 2); dwExtraLen += 2;
				pos += 4; // skip reserved area
				memcpy(&pExtraData[dwExtraLen], &d_Face[pos], DataLen); dwExtraLen += DataLen;
				pos += DataLen;
			}
		}
//	#endif
#endif

	if(pUserInfo->Property.finger == TRUE)
	{
		sprintf(szQuery, "WHERE L_UID = %d", UserID);
		dwError = theApp.udb.dbRecordRead("iUserFinger", 2, szQuery,
			"L_IsWideChar", COL_LONG, &d_IsWideChar, sizeof LONG, &dwLen,
			"B_TextFIR", COL_LVBINARY, d_Finger, sizeof d_Finger, &dwFingerLen);

		if(RSP_OK == dwError && dwFingerLen > 0)
		{
			// 지문
			TextFIR.IsWideChar = d_IsWideChar;
			TextFIR.TextFIR = (char*)d_Finger;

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

			// 존재하는 손가락에 +1, 내려갈 손가락에 +1; 도합2가 되면 내려감, 1이면 존재하되 내려가지 않는 손가락
			char fpDown[10] = {0,}; // 손가락별 값([0]:오른엄지, [1]:오른검지..[4]오른소지, [5]왼엄지, [6]:왼검지..[9]:왼소지)
			int i;
			for(i=0; i<ExportData.FingerNum; i++)
			{
				if(ExportData.FingerInfo[i].FingerID > UCBioAPI_FINGER_ID_UNKNOWN && ExportData.FingerInfo[i].FingerID < UCBioAPI_FINGER_ID_MAX)
					fpDown[ExportData.FingerInfo[i].FingerID-1] = 1; //Finger ID ==> 1 ~ 10까지 가짐
				else
				{
					//fOccurErrorForFingerID = true;
					message_output("Finger ID Error.!!!!(MakeUserData)", UserID);
				}
			}

			long fpCount = 0, fpIdx;
			for(i=0; i<10; i++)
			{
				fpIdx = sc.fingerOrder[i]-'0';
				if(fpIdx < 0 || fpIdx > 9) break;
				if(fpDown[fpIdx] == 1)  // 손가락 존재함
				{
					fpDown[fpIdx] ++;
					fpCount++;
					if(fpCount == sc.downFpNum) break;
				}
			}
			
			for(i =0; i < ExportData.FingerNum; i ++)
			{
				if(fpDown[ExportData.FingerInfo[i].FingerID-1] < 2) continue; // 다운로드 대상이 아님
				if(ExportData.FingerInfo[i].FingerID < UCBioAPI_FINGER_ID_RIGHT_THUMB || ExportData.FingerInfo[i].FingerID > UCBioAPI_FINGER_ID_LEFT_LITTLE) continue; // 1~10 범위 밖의 값은 skip

				/*
				pExtraData[dwExtraLen] = 1;							dwExtraLen += 1;
				sLen = ExportData.FingerInfo[i].TemplateInfo->Length*ExportData.SamplesPerFinger;
				memcpy(&pExtraData[dwExtraLen], &sLen, 2);			dwExtraLen += 2;
				memcpy(&pExtraData[dwExtraLen], ExportData.FingerInfo[i].TemplateInfo[0].Data, ExportData.FingerInfo[i].TemplateInfo[0].Length);	dwExtraLen += ExportData.FingerInfo[i].TemplateInfo[0].Length;
				memcpy(&pExtraData[dwExtraLen], ExportData.FingerInfo[i].TemplateInfo[1].Data, ExportData.FingerInfo[i].TemplateInfo[1].Length);	dwExtraLen += ExportData.FingerInfo[i].TemplateInfo[1].Length;
				*/

				// 지문정보자료(6)추가하여 보냄(V-Terminal에서만 사용함)
				pExtraData[dwExtraLen] = 6;							dwExtraLen += 1;
				sLen = ExportData.FingerInfo[i].TemplateInfo->Length*ExportData.SamplesPerFinger + 4;
				memcpy(&pExtraData[dwExtraLen], &sLen, 2);			dwExtraLen += 2;
				pExtraData[dwExtraLen] = sc.TemplateFormat;			dwExtraLen += 1;		// 지문타입
				pExtraData[dwExtraLen] = ExportData.FingerInfo[i].FingerID;	dwExtraLen += 1; // 손가락종류
				pExtraData[dwExtraLen] = d_DuressFinger[ExportData.FingerInfo[i].FingerID-1]; dwExtraLen += 1; //Duress Finger
				pExtraData[dwExtraLen] = 0;							dwExtraLen += 1; //Dummy
				memcpy(&pExtraData[dwExtraLen], ExportData.FingerInfo[i].TemplateInfo[0].Data, ExportData.FingerInfo[i].TemplateInfo[0].Length);	dwExtraLen += ExportData.FingerInfo[i].TemplateInfo[0].Length;
				memcpy(&pExtraData[dwExtraLen], ExportData.FingerInfo[i].TemplateInfo[1].Data, ExportData.FingerInfo[i].TemplateInfo[1].Length);	dwExtraLen += ExportData.FingerInfo[i].TemplateInfo[1].Length;
			}

			dwRet = UCBioAPI_FreeExportData(&ExportData);
			//free(TextFIR.TextFIR);
		}
	}

	if(pUserInfo->Property.card == TRUE || pUserInfo->Property.cardid == TRUE || pUserInfo->Property.fpcard)
	{
		sprintf(szQuery, "WHERE L_UID = %d", UserID);
		dwError = theApp.udb.dbFetchRead("iUserCard", 1, szQuery,
			"C_CardNum", COL_CHAR, d_Card, sizeof d_Card, &dwLen);

		if(RSP_OK == dwError)
		{
			memset(d_Card, 0, sizeof(d_Card));
			while(theApp.udb.dbFetchGet() == RSP_OK)
			{
				pExtraData[dwExtraLen] = 0x02;						dwExtraLen += 1;
				sLen = SIZE_CARDNUM; // Card 길이는 고정 24바이트 사용. 절대 수정 금지. AC6000 버그로 인해 수정됨. 이재우
				memcpy(&pExtraData[dwExtraLen], &sLen, 2);			dwExtraLen += 2;
				memcpy(&pExtraData[dwExtraLen], d_Card, sLen);		dwExtraLen += sLen;
				memset(d_Card, 0, sizeof(d_Card));
			}
		}
		theApp.udb.dbFetchEnd();
	}
	// 등록 사진 데이타 생성
	memset(d_picture, 0, sizeof(d_picture)); l_picture = 0;
	sprintf(szQuery, "WHERE L_UID = %d", UserID);
	dwError = theApp.udb.dbRecordRead("iUserPicture", 1, szQuery,
		"B_Picture", COL_LVBINARY, d_picture, sizeof d_picture, &l_picture);

	if(RSP_OK == dwError)
	{
		if(l_picture)
		{
			pExtraData[dwExtraLen] = 0x03;						dwExtraLen += 1;
			sLen = l_picture;
			memcpy(&pExtraData[dwExtraLen], &sLen, 2);			dwExtraLen += 2;
			memcpy(&pExtraData[dwExtraLen], d_picture, sLen);	dwExtraLen += sLen;
			memset(d_picture, 0, sizeof(d_picture));
		}
	}

	char d_usermsg[SIZE_MESSAGE+1] = {0,}; 
	// User Message 생성 ==> by kks
	sprintf(szQuery, "WHERE L_ID = %d", UserID);
	BYTE retVal = theApp.udb.dbRecordRead("tUser", 1, szQuery,
			"C_UserMessage", COL_VCHAR, d_usermsg, sizeof(d_usermsg), &dwLen);
	if(retVal == RSP_OK && strlen(d_usermsg) > 0)
	{
		pExtraData[dwExtraLen] = 0x04;						dwExtraLen += 1; // UserMessage
		sLen = strlen(d_usermsg) + 1; // Null 포함
		memcpy(&pExtraData[dwExtraLen], &sLen, 2);			dwExtraLen += 2;
		memcpy(&pExtraData[dwExtraLen], d_usermsg, sLen);	dwExtraLen += sLen;
	}

	long	d_voipused;						long l_voipused;
	long	d_dooropen;						long l_dooropen;
	long	d_autoanswer;					long l_autoanswer;
	long	d_enablemeta[2];				long l_enablemeta[2];	
	long	d_ringcount[2];					long l_ringcount[2];	
	char	d_loginid[2][20];					long l_loginid[2];	
	char	d_sipaddr[2][36];					long l_sipaddr[2];	
	char	d_post[SIZE_DEPTNAME] = {0,};				long l_post;
	char	d_code[SIZE_DEPTNAME] = {0,};				long l_code;

	
	memset(d_loginid[0], 0, sizeof(d_loginid[0]));
	memset(d_loginid[1], 0, sizeof(d_loginid[1]));
	memset(d_sipaddr[0], 0, sizeof(d_loginid[0]));
	memset(d_sipaddr[1], 0, sizeof(d_loginid[1]));
	memset(d_post, 0, sizeof(d_post));

	sprintf(szQuery, "WHERE a.L_ID = %d and a.L_ID = b.L_UID and b.C_Post = c.c_code", UserID);
	retVal = theApp.udb.dbRecordRead("tUser a, tEmploye b, cPost c", 13, szQuery,
			"a.L_VOIPUsed", COL_LONG, &d_voipused, sizeof(d_voipused), &l_voipused,
			"a.L_DoorOpen", COL_LONG, &d_dooropen, sizeof(d_dooropen), &l_dooropen,
			"a.L_AutoAnswer", COL_LONG, &d_autoanswer, sizeof(d_autoanswer), &l_autoanswer,
			"a.L_EnableMeta1", COL_LONG, &d_enablemeta[0], sizeof(d_enablemeta[0]), &l_enablemeta[0],
			"a.L_RingCount1", COL_LONG, &d_ringcount[0], sizeof(d_ringcount[0]), &l_ringcount[0],
			"a.C_LoginID1", COL_VCHAR, d_loginid[0], sizeof(d_loginid[0]), &l_loginid[0],
			"a.C_SipAddr1", COL_VCHAR, d_sipaddr[0], sizeof(d_sipaddr[0]), &l_sipaddr[0],
			"a.L_EnableMeta2", COL_LONG, &d_enablemeta[1], sizeof(LONG), &l_enablemeta[1],
			"a.L_RingCount2", COL_LONG, &d_ringcount[1], sizeof(LONG), &l_ringcount[1],
			"a.C_LoginID2", COL_VCHAR, d_loginid[1], sizeof(d_loginid[1]), &l_loginid[1],
			"a.C_SipAddr2", COL_VCHAR, d_sipaddr[1], sizeof(d_sipaddr[1]), &l_sipaddr[1],
			"c.c_name", COL_VCHAR, d_post, sizeof(d_post), &l_post,
			"c.c_code", COL_VCHAR, d_code, sizeof(d_code), &l_code);	
	
	if(retVal == RSP_ERROR)
	{
		message_output(theApp.udb.ErrorString("[R:tUser] Fail to get download VoipInfo.!!!"));
	}
	else
	{
		
		VOIPDATA_USER_DATA voipdata_user_data;
		voipdata_user_data.header.version[0] = 0;
		voipdata_user_data.header.version[1] = 1;

		voipdata_user_data.header.size = sizeof(VOIPDATA_USER_INFO);
		voipdata_user_data.user_info.Property.permission = NULL;

		int nLen = sizeof(VOIPDATA_USER_DATA);

		//permission
		if(d_voipused > 0)
			voipdata_user_data.user_info.Property.permission |= VOIPDATA_PERMISSION_FLAG_ENABLE;
		if(d_autoanswer > 0)
			voipdata_user_data.user_info.Property.permission |= VOIPDATA_PERMISSION_FLAG_AUTOANSWER;
		if(d_dooropen > 0)
			voipdata_user_data.user_info.Property.permission |= VOIPDATA_PERMISSION_FLAG_DOOROPEN;
		//Reserved
		memset(voipdata_user_data.user_info.Property.reserved, 0x00, sizeof(voipdata_user_data.user_info.Property.reserved));
		
		//department name
		memset(voipdata_user_data.user_info.Property.department, 0x00, SIZE_DEPTNAME);
		memcpy(&voipdata_user_data.user_info.Property.department, &d_post, SIZE_DEPTNAME);

		/*
		for(int j = 0; j < 4; j++)
		{		
			voipdata_user_data.user_info.Property.department_code[j] = d_code[j];
		}
		*/
		memcpy(voipdata_user_data.user_info.Property.department_code, d_code, SIZE_CODE4);
				
		for(int i = 0; i < 2; i++)
		{
			//meta
			memset(voipdata_user_data.user_info.Addr[i].meta, 0, sizeof(voipdata_user_data.user_info.Addr[i].meta));
			if(d_enablemeta[i] > 0)
				voipdata_user_data.user_info.Addr[i].meta[0] = 0;
			if(d_ringcount[i] > 0)
				voipdata_user_data.user_info.Addr[i].meta[1] = d_ringcount[i];
			//login id 1
			memset(voipdata_user_data.user_info.Addr[i].logon_id, 0, sizeof(voipdata_user_data.user_info.Addr[i].logon_id));
			if(strlen(d_loginid[i]) > 0)
				memcpy(&voipdata_user_data.user_info.Addr[i].logon_id, d_loginid[i], strlen(d_loginid[i]));

			//sip addr
			memset(voipdata_user_data.user_info.Addr[i].sip_addr, 0, sizeof(voipdata_user_data.user_info.Addr[i].sip_addr));
			if(strlen(d_sipaddr[i]) > 0)
				memcpy(&voipdata_user_data.user_info.Addr[i].sip_addr, d_sipaddr[i], strlen(d_sipaddr[i]));
		}
		
		pExtraData[dwExtraLen] = 0x07;									dwExtraLen += 1;		
		memcpy(&pExtraData[dwExtraLen], &nLen, 2);						dwExtraLen += 2;
		memcpy(&pExtraData[dwExtraLen], &voipdata_user_data, nLen);		dwExtraLen += nLen;
	}

	return dwExtraLen;
}

int CExportUserToUSBDlg::MakeFaceData(long UserID, PK_USER_INFO* pUserInfo, BYTE* pExtraData)
{
	char    szQuery[1024];
	DWORD	dwError=0;
	DWORD	dwExtraLen=0;
	DWORD   dwLen=0, dwFaceLen=0;
	SHORT	sLen=0;

	// 얼굴 데이터 가져오기
	sprintf(szQuery, "WHERE L_UID = %d", UserID);
	dwError = theApp.udb.dbRecordRead("iUserFace", 1, szQuery, "B_Face", COL_LVBINARY, d_Face, sizeof d_Face, &dwFaceLen);
	
	if(RSP_OK == dwError && dwFaceLen > 0 && pUserInfo->AuthTypeEx > 13)
	{
		int pos = 0;
		int FaceNumber = 0;
		int TotalLen = 0;
		int FaceType = 0;
		
		// FACE_DATA 구조체 참고 
		memcpy(&TotalLen, &d_Face[pos], 4); pos += 4; // total data length
		memcpy(&FaceType, &d_Face[pos], 4); pos += 4; // Face Type skip
		memcpy(&FaceNumber, &d_Face[pos], 4); pos += 4;
		
		for(int i = 0; i < FaceNumber; i ++)
		{
			pExtraData[dwExtraLen] = 0x08;							dwExtraLen += 1;	
			long DataLen;
			memcpy(&DataLen, &d_Face[pos], 4); pos += 4;
			sLen = DataLen;
			memcpy(&pExtraData[dwExtraLen], &sLen, 2); dwExtraLen += 2;
			pos += 4; // skip reserved area
			memcpy(&pExtraData[dwExtraLen], &d_Face[pos], DataLen); dwExtraLen += DataLen;
			pos += DataLen;
		}
	}
	
	return dwExtraLen;
	
}

BOOL CExportUserToUSBDlg::SaveUserData(char* szPath, BYTE* pBuffer, int len)
{
	USB_FILE_HEADER fh; memcpy(&fh, pBuffer, sizeof(USB_FILE_HEADER));

	if(fh.Encryption == 1)
	{
		// 암호화 진행
		int cryptoCount = len / 16;
		if((len % 16) > 0) cryptoCount++;
		for(int i=0; i < cryptoCount; i++)
		{
			SeedEncrypt(&pBuffer[sizeof(USB_FILE_HEADER)+i*16], theApp.pdwRoundKey);
		}
		fh.TotalSize = cryptoCount * 16;
		memcpy(pBuffer, &fh, sizeof(USB_FILE_HEADER));
	}

	FILE* fp = fopen(szPath, "wb");
	if(fp)
	{
		fwrite ((BYTE*)pBuffer, 1, sizeof(USB_FILE_HEADER)+fh.TotalSize, fp);
		if(fp) fclose(fp);

		return TRUE;
	}
	else
	{
		m_ProgressBar.SetPos(0);
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_FILECOPY));
	}

	return FALSE;
}
