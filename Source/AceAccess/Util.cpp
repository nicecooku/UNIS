
#include "stdafx.h"
#include APP_HEADER_FILE
#include "Util.h"
#include "ViewEmploye.h"
#include "ViewVisitor.h"
#include "../Common/UCMultiLang/UCMultiLang.h"
#include "../Common/UCSocketClient/UCSocketClient.h"

extern System_Config	sc;
extern UCBioAPI_INIT_INFO_0 g_InitInfo0;

long EncrytoString(char* pDest, LPCSTR pSour)
{
	char	sTemp[1024] = {0,};
	strcpy(sTemp, pSour);

	long len = strlen(pSour);
	long nBlock = len / 16; if(len % 16 > 0) nBlock ++;
	for(int i=0; i < nBlock; i++)
	{
		SeedEncrypt((BYTE*)&sTemp[i*16], theApp.pdwRoundKey);
	}
	len = nBlock * 16;

	HexToStr((BYTE*)pDest, (BYTE*)sTemp, len);
	len = len * 2;

	pDest[len] = 0x00; // ADD NTS
	
	return len;
}

long DecrytoString(char* pDest, LPCSTR pSour)
{
	BYTE sTemp[1024] = {0,};
	
	long len = StrToHex((BYTE*)pSour, (BYTE*)sTemp, strlen(pSour));

	long nBlock = len / 16; if(len % 16 > 0) nBlock ++;

	for(int i=0; i < nBlock; i++)
	{
		SeedDecrypt((BYTE*)&sTemp[i*16], theApp.pdwRoundKey);
	}
	
	strcpy(pDest, (char*)sTemp);
	len = strlen(pDest);
	return len;
}

void message_display(LPCSTR msg, long val1)
{
	CString str;
	str.Format("%s (%d)", msg, val1);

	message_display(msg);
}

void message_display(LPCSTR msg, long val1, long val2)
{
	CString str;
	str.Format("%s (%d-%d)", msg, val1, val2);

	message_display(msg);
}

void message_display(LPCSTR msg)
{
#ifdef _DEBUG
	HDC   hdc;
	static  int i=70;

	hdc = GetDC(NULL);

	TextOut(hdc, 20, i, msg, strlen(msg));

	i += 20;

	if (i > 800) i = 0;

	ReleaseDC(NULL, hdc);
#endif
}

void message_output(LPCSTR msg, long val)
{
	CString str;
	str.Format("%s (%d)", msg, val);
	message_output(str);
}

void message_output(LPCSTR msg)
{
	CTime Time = CTime::GetCurrentTime();

	CString strDir;
	strDir.Format("%sLog\\UNIS_Manager_Log_%04d-%02d-%02d.txt", theApp.m_szProgramDir, Time.GetYear(), Time.GetMonth(), Time.GetDay());
      
	char		sline[1024];
	FILE *		fplog;

	if((fplog = fopen( strDir, "a+b")) == NULL )
	{
		return;
	}

	ZeroMemory( sline, sizeof(sline) );
	wsprintf(sline, "%04d/%02d/%02d %02d:%02d:%02d %s\r\n", Time.GetYear(), Time.GetMonth(), Time.GetDay(), Time.GetHour(), Time.GetMinute(), Time.GetSecond(), msg);

	fwrite(sline, strlen(sline), 1, fplog);
	fclose( fplog );
}

void SetMasterInfomation()
{
	if(sc.logon.uid != 0) return;
	// 마스타에 관한 정보 셋팅
	if(sc.logon.masterType == 1)
		sc.logon.sName = "Global Master";
	else
		sc.logon.sName = theApp.multiLang->GetTextItem(TDS_MASTER_ADMIN);
	sc.logon.cOffice = NONE_DEFINED;
	sc.logon.cPost = NONE_DEFINED;
	// 권한에 따른 셋팅 ==> 모두 셋팅, 범위는 전체
	sc.logon.auth.dataBackup = 1;
	sc.logon.auth.setLocal = 1;
	sc.logon.auth.regInfo = 1;
	sc.logon.auth.mgrTerminal = 1;
	sc.logon.auth.regAdmin = 1;
	sc.logon.auth.modAdmin = 1;
	sc.logon.auth.regEmploye = 1;
	sc.logon.auth.modEmploye = 1;
	sc.logon.auth.outEmploye = 1;
	sc.logon.auth.regVisitor = 1;
	sc.logon.auth.outVisitor = 1;
	sc.logon.auth.chgBlacklist = 1;
	sc.logon.auth.relBlacklist = 1;
	sc.logon.auth.modBlacklist = 1;
	sc.logon.auth.delBlacklist = 1;
	sc.logon.auth.regControl = 1;
	sc.logon.auth.delControl = 1;
	sc.logon.auth.setShutdown = 1;
	sc.logon.auth.regMoney = 1;
	sc.logon.auth.regWork = 1;
	sc.logon.auth.setWork = 1;
	sc.logon.auth.modWork = 1;
	sc.logon.auth.regMeal = 1;
	sc.logon.auth.setMeal = 1;
	sc.logon.auth.modMeal = 1;
	sc.logon.auth.delResult = 1;
	sc.logon.auth.delWork = 1;
	sc.logon.auth.delMeal = 1;
	sc.logon.auth.mgrScope = 2; // 0:부서, 1:사업장, 2:전체
	sc.logon.auth.customized = 0; // 커스트마이징 없음
}

void CreateDirectoryWithFullPath(CString strfullPath)
{

    int nPos2 = 0;

    int nPos = strfullPath.Find('\\');

    CString csTmp = strfullPath.Mid(0, nPos);

    while(1)
    {
        nPos2 = strfullPath.Find('\\', nPos+1);
        if (nPos2 < 0)
        {
            ::CreateDirectory((LPCTSTR)strfullPath, NULL);
            SetFileAttributes(csTmp, FILE_ATTRIBUTE_NORMAL);
            break;
        }

        csTmp = strfullPath.Mid(0, nPos2);
        nPos = nPos2;
        ::CreateDirectory((LPCSTR)csTmp, NULL);
         SetFileAttributes(csTmp, FILE_ATTRIBUTE_NORMAL);
    }
}

bool SetBioBSPInfo()  // 일단 현재 BSP 정보 읽고 수정항목 수정한후 다시 설정함.
{
	// UCBioAPI 기본값 셋팅
	memset(&g_InitInfo0, 0, sizeof(UCBioAPI_INIT_INFO_0));

	UCBioAPI_RETURN err = UCBioAPI_GetInitInfo(sc.hUCBioAPI, 0, &g_InitInfo0);
	if (err != UCBioAPIERROR_NONE) 
	{
		BSPErrorMsg(_T("Failed to get init information!"), err);
		return false;
	}
	g_InitInfo0.StructureType = 0;
	g_InitInfo0.MaxFingersForEnroll = sc.regFpNum;	// 최대 지문 등록 갯수
	g_InitInfo0.NecessaryEnrollNum = 0;			// 최소 지문 등록 갯수
	g_InitInfo0.SamplesPerFinger = 2;			//한지문당 저장 템플릿 2개
	g_InitInfo0.DefaultTimeout = 10000;			// 10초내 입력
	g_InitInfo0.SecurityLevelForEnroll = 5;		// 등록 인증 레벨
	g_InitInfo0.SecurityLevelForVerify = 6;		// 1:1 인증 레벨
	g_InitInfo0.SecurityLevelForIdentify = 5;	// 1:N 인증 레벨

	err = UCBioAPI_SetInitInfo(sc.hUCBioAPI, 0, &g_InitInfo0);
	if (err != UCBioAPIERROR_NONE) 
	{
		BSPErrorMsg(_T("Failed to set init information!"), err);
		return false;
	}

	// 지문 등록시 콜백 등록
	UCBioAPI_INIT_INFO_1 initInfo1;
	memset(&initInfo1, 0, sizeof(UCBioAPI_INIT_INFO_1));
	initInfo1.StructureType = 1;  // must be set 1
	initInfo1.CallbackType = 0;
	initInfo1.CallbackFunction = MyEnrollCallbackFunction;
	initInfo1.CallbackUserParam = NULL;
	
	err = UCBioAPI_SetInitInfo(sc.hUCBioAPI, 1, &initInfo1);

	return true;
}

void BSPErrorMsg(LPCTSTR szMsg, UCBioAPI_RETURN err)
{
   CString szFormat;
   szFormat.Format(_T("%s (Error : 0x%02x)"), szMsg, err);
   AfxMessageBox(szFormat, MB_ICONERROR);
}


UCBioAPI_RETURN WINAPI MyEnrollCallbackFunction(UCBioAPI_ENROLL_CALLBACK_PARAM_PTR_0 pEnrollParam0, UCBioAPI_VOID_PTR pUserParam)
{
	if(sc.initFastSearch == false) return UCBioAPIERROR_NONE; // 유사지문 체크안함

	// 유사지문 체크함
	UCBioAPI_RETURN retBioValue = UCBioAPIERROR_NONE;

	// Template FIR 생성
	UCBioAPI_INPUT_FIR inFIR;
	UCBioAPI_FIR_HANDLE hFIR = NULL;

	BYTE	templateData[SIZE_FINGER];

	long templateSize = 0;
	if(sc.TemplateFormat == UCBioAPI_TEMPLATE_FORMAT_UNION400) templateSize = UCBioAPI_TEMPLATE_TYPE_SIZE400;
	else if(sc.TemplateFormat == UCBioAPI_TEMPLATE_FORMAT_ISO500) templateSize = UCBioAPI_TEMPLATE_TYPE_SIZE500;
	else if(sc.TemplateFormat == UCBioAPI_TEMPLATE_FORMAT_ISO600) templateSize = UCBioAPI_TEMPLATE_TYPE_SIZE600;
	else templateSize = UCBioAPI_TEMPLATE_TYPE_SIZE400; // 기본 UNION Type (400)
	
	memcpy(&templateData[0], pEnrollParam0->Template[0], templateSize);
	memcpy(&templateData[templateSize], pEnrollParam0->Template[1], templateSize);
//	UCBioAPI_RETURN err = UCBioAPI_TemplateToFIR(sc.hUCBioAPI, templateData, templateSize, templateSize, UCBioAPI_FIR_PURPOSE_IDENTIFY, &hFIR);
	UCBioAPI_RETURN err = UCBioAPI_TemplateToFIREx(sc.hUCBioAPI, templateData, templateSize*2, templateSize, templateSize, UCBioAPI_FIR_PURPOSE_IDENTIFY, &hFIR);
	if (err == UCBioAPIERROR_NONE) 
	{
		inFIR.Form = UCBioAPI_FIR_FORM_HANDLE;
		inFIR.InputFIR.FIRinBSP = &hFIR;
	}
	else
	{
		BSPErrorMsg(_T("Failed to create checked FIR!"), err);
		retBioValue = 1;
	}
	
	sc.levelSameFp = 5;

	// by kkstest
	DWORD curTick = GetTickCount();

	// 패스트 매칭
	UCBioAPI_FASTSEARCH_FP_INFO	fpInfo;
	err = UCBioAPI_IdentifyFIRFromFastSearchDB(sc.hUCBioAPI, &inFIR, sc.levelSameFp, &fpInfo, NULL);

	CString str;
	str.Format("[RSP:%d] time = %d", err, GetTickCount()-curTick);
	message_output(str);

	if(err == UCBioAPIERROR_NONE) // 인증 성공
	{
		if(sc.EnrollUserID != fpInfo.ID) // 자신 ID 아님 ==> 유사지문 or 블랙리스트 지문 체크
		{
			CString str;

			// 유사지문자 정보 얻기
			str.Format("where L_ID = %d", fpInfo.ID);
			char	d_name[SIZE_NAME+1] = {0,}; long l_name;
			long	d_blacklist = 0; // 기본 사용자
			long	l_blacklist;
			BYTE	retVal = theApp.udb.dbRecordRead("tUser", 2, str,
				"C_Name", COL_VCHAR, d_name, sizeof d_name, &l_name,
				"L_Blacklist", COL_LONG, &d_blacklist, sizeof d_blacklist, &l_blacklist);

			if(sc.blacklist != false && d_blacklist == 1) // 블랙리스트 지문
			{
				str.Format(theApp.multiLang->GetTextItem(TDF_BLACKLIST_FPINFO),
					Val2Str(fpInfo.ID, sc.uidCipher), d_name, GetFingerName((long)fpInfo.FingerID));
				str = "\n" + str;
				str = theApp.multiLang->GetTextItem(TDS_BLACKLIST_FP) + str;
				AfxMessageBox(str);
				retBioValue = 1;
			}
			else if(sc.regSameFp == false) // 유사지문 체크
			{
				str.Format(theApp.multiLang->GetTextItem(TDF_SAMEFP_INFO),
					Val2Str(fpInfo.ID, sc.uidCipher), d_name, GetFingerName((long)fpInfo.FingerID));
				str = "\n" + str;
				str = theApp.multiLang->GetTextItem(TDS_MSG_EXISTSAMEFP) + str;
				AfxMessageBox(str);
				retBioValue = 1;
			}
		}
	}
	else if(UCBioAPIERROR_FASTSEARCH_IDENTIFY_FAIL) // 인증 실패
	{
		retBioValue = UCBioAPIERROR_NONE;
	}
	else // 인증 에러
	{
		BSPErrorMsg(_T("Failed to identify FastSearch !"), err);
		retBioValue = 1;
	}

	// 생성 DB 삭제
	//UCBioAPI_ClearFastSearchDB(sc.hUCBioAPI);

	UCBioAPI_FreeFIRHandle(hFIR);

	return retBioValue;
}

CString GetFingerName(long fingerID)
{
	CString fingerName;

	switch(fingerID)
	{
	case 1:
		fingerName = theApp.multiLang->GetTextItem(TDS_FINGER_1);
		break;
	case 2:
		fingerName = theApp.multiLang->GetTextItem(TDS_FINGER_2);
		break;
	case 3:
		fingerName = theApp.multiLang->GetTextItem(TDS_FINGER_3);
		break;
	case 4:
		fingerName = theApp.multiLang->GetTextItem(TDS_FINGER_4);
		break;
	case 5:
		fingerName = theApp.multiLang->GetTextItem(TDS_FINGER_5);
		break;
	case 6:
		fingerName = theApp.multiLang->GetTextItem(TDS_FINGER_6);
		break;
	case 7:
		fingerName = theApp.multiLang->GetTextItem(TDS_FINGER_7);
		break;
	case 8:
		fingerName = theApp.multiLang->GetTextItem(TDS_FINGER_8);
		break;
	case 9:
		fingerName = theApp.multiLang->GetTextItem(TDS_FINGER_9);
		break;
	default:
		fingerName = theApp.multiLang->GetTextItem(TDS_FINGER_10);
		break;
	}
	return fingerName;
}

bool IsRightId(LPCSTR sID)
{
	int len = strlen(sID);
	for(int i=0; i<len; i++)
	{
		if(!isdigit(sID[i]))
		{
			return false;
		}
	}
	return true;
}

bool IsRightCode(LPCSTR code, int len)
{
	if(len > 0)
	{
		if(strlen(code) != len)
		{
			return false;
		}
		for(int i=0; i<len; i++)
		{
			if(!isalnum(code[i]))
			{
				return false;
			}
		}
	}
	else // 0이면 최대 30자리까지 무조건 받음 ==> by kks
	{
		long nStrLen = strlen(code);
		if(nStrLen > 30)
		{
			return false;
		}
		else if(nStrLen == 0)
		{
			return false;
		}
		for(int i=0; i<nStrLen; i++)
		{
			if(!isalnum(code[i]))
			{
				return false;
			}
		}
	}
	return true;
}

bool GetIdNameToList(CWnd *pWnd, CUDBClient &udb, LPCSTR tName, LPCSTR wh, BYTE idCipher, bool bReset)
{
	if(bReset) ((CListCtrl*)pWnd)->DeleteAllItems(); // 기존 내용 삭제

	long	id;
	char	name[129];
	long	len;
	
	long	count = 0;
	BYTE retVal = udb.dbFetchRead(tName, 2, wh,
		"L_Id", COL_LONG, &id, sizeof id, &len,
		"C_Name", COL_VCHAR, name, sizeof name, &len);

	while(retVal == RSP_OK)
	{
		retVal = udb.dbFetchGet();
		if(retVal == RSP_OK)
		{
			((CListCtrl*)pWnd)->InsertItem(count, Val2Str(id, idCipher));
			((CListCtrl*)pWnd)->SetItemText(count, 1, name);
			count ++;
		}
	}

	udb.dbFetchEnd();
	return 0;
}

bool GetIdNameToCombo(CWnd *pWnd, CUDBClient &udb, LPCSTR tName, LPCSTR wh, BYTE idCipher, bool bReset)
{
	if(bReset) ((CComboBox*)pWnd)->ResetContent(); // 기존 내용 삭제

	long	id;
	char	name[129];
	long	len;
	
	CString	str;
	BYTE retVal = udb.dbFetchRead(tName, 2, wh,
		"L_Id", COL_LONG, &id, sizeof id, &len,
		"C_Name", COL_VCHAR, name, sizeof name, &len);
	while(retVal == RSP_OK)
	{
		retVal = udb.dbFetchGet();
		if(retVal == RSP_OK)
		{
			str.Format("%s : %s", Val2Str(id, idCipher), name);
			((CComboBox*)pWnd)->AddString(str);
		}
	}

	udb.dbFetchEnd();
	return 0;
}


bool GetCodeNameToList(CWnd *pWnd, CUDBClient &udb, LPCSTR tName, LPCSTR wh, bool bReset)
{
	if(bReset) ((CListCtrl*)pWnd)->DeleteAllItems(); // 기존 내용 삭제

	char	code[129], name[129];
	long	codeLen, nameLen;

	long	count = 0;
	BYTE retVal = udb.dbFetchRead(tName, 2, wh,
		"c_code", COL_VCHAR, code, sizeof code, &codeLen,
		"c_name", COL_VCHAR, name, sizeof name, &nameLen);

	while(retVal == RSP_OK)
	{
		retVal = udb.dbFetchGet();
		if(retVal == RSP_OK)
		{
			((CListCtrl*)pWnd)->InsertItem(count, code);
			((CListCtrl*)pWnd)->SetItemText(count, 1, name);

			count ++;
		}
	}

	udb.dbFetchEnd();
	return 0;
}

bool GetCodeNameToCombo(CWnd *pWnd, CUDBClient &udb, LPCSTR tName, LPCSTR wh, bool bReset)
{
	if(bReset) ((CComboBox*)pWnd)->ResetContent(); // 기존 내용 삭제

	CString	str;
	char	code[MAX_CODE_SIZE+1], name[SIZE_NAME+1];
	long	codeLen, nameLen;

	BYTE retVal;
	retVal = udb.dbFetchRead(tName, 2, wh,
		"c_code", COL_VCHAR, code, sizeof code, &codeLen,
		"c_name", COL_VCHAR, name, sizeof name, &nameLen);

	while(retVal == RSP_OK)
	{
		retVal = udb.dbFetchGet();
		if(retVal == RSP_OK)
		{
			str.Format("%s : %s", code, name);
			((CComboBox*)pWnd)->AddString(str);
		}
	}

	udb.dbFetchEnd();
	return true;
}

bool GetCodeNameToComboWithNoneDefine(CWnd *pWnd, CUDBClient &udb, LPCSTR tName, LPCSTR wh, bool bReset)
{
	if(bReset) ((CComboBox*)pWnd)->ResetContent(); // 기존 내용 삭제

	CString	str;
	char	code[129], name[129];
	long	codeLen, nameLen;

	str.Format("%s : %s", NONE_DEFINED, theApp.multiLang->GetTextItem(TDS_UNASSIGNED_CODE));
	((CComboBox*)pWnd)->AddString(str);

	BYTE retVal = udb.dbFetchRead(tName, 2, wh,
		"c_code", COL_VCHAR, code, sizeof code, &codeLen,
		"c_name", COL_VCHAR, name, sizeof name, &nameLen);

	while(retVal == RSP_OK)
	{
		retVal = udb.dbFetchGet();
		if(retVal == RSP_OK)
		{
			str.Format("%s : %s", code, name);
			((CComboBox*)pWnd)->AddString(str);
		}
	}

	udb.dbFetchEnd();
	return true;
}

BYTE GetHeaderCheckSum(BYTE* pHeader)
{
	BYTE CheckSum = 0;

	for(int i = 0; i < sizeof(PACKET_HEADER)-2; i ++)
		CheckSum += pHeader[i];

	return CheckSum;
}

BYTE GetExtraCheckSum(BYTE* pExtraData, int nLength)
{
	BYTE CheckSum = 0;

	for(int i = 0; i < nLength; i ++)
		CheckSum += pExtraData[i];

	return CheckSum;
}

void ConvertDateLimit(BYTE* pDate, BYTE* pDateLimit)
{
	char	szTemp[5]={0};
	short	Year;
	memcpy(szTemp, &pDateLimit[0], 4);
	Year = atoi(szTemp);
	memcpy(pDate, &Year, 2);
	memcpy(szTemp, &pDateLimit[4], 2); szTemp[2] = 0;
	pDate[2] = atoi(szTemp);
	memcpy(szTemp, &pDateLimit[6], 2); szTemp[2] = 0;
	pDate[3] = atoi(szTemp);
}

void ConvertTimeInfo(char* pszTime, BYTE* pTarget)
{
	char	szTemp[5]={0};
	short	start, end;

	memcpy(szTemp, &pszTime[0], 4); szTemp[4] = 0;
	start = atoi(szTemp);
	memcpy(szTemp, &pszTime[4], 4); szTemp[4] = 0;
	end = atoi(szTemp);

	memcpy(pTarget, &start, 2);
	memcpy(&pTarget[2], &end, 2);
}

BOOL GetProgramDirectory(char * pszDir)
{
	HKEY	hKey;
	DWORD   dwType;
	DWORD   dwSize  = MAX_PATH;
	char	szPath[MAX_PATH+1]; ZeroMemory(szPath, sizeof szPath);

	if(RegOpenKey(HKEY_LOCAL_MACHINE, _T("SOFTWARE\\UNIS"), &hKey) == ERROR_SUCCESS)
	{
		RegQueryValueEx(hKey, "PATH", NULL, &dwType, (LPBYTE)szPath, &dwSize);
		RegCloseKey(hKey);
		if(szPath[strlen(szPath)-1] != '\\') strcat(szPath, "\\"); // v.1.4.4 이상에서 수정됨
		memcpy(pszDir, szPath, MAX_PATH);
		return TRUE;
	}
	return FALSE;
}




void message_processlog(char* msg)
{
	return;
	
	SYSTEMTIME st;
	GetLocalTime(&st);
	
	char szPath[1024];
	CString szfolder, szfile;
	GetProgramDirectory(szPath);
	szfolder.Format("%s\\log\\Traffic_%04d%02d", szPath, st.wYear, st.wMonth);
	szfile.Format("\\%02d%02d_dbtimelog.txt", st.wMonth, st.wDay);
	CreateDirectory(szfolder, NULL); // 월별 폴더생성
	
	char		sline[1024];
	FILE *		fplog;
	
	if((fplog = fopen( szfolder+szfile, "a+b")) == NULL )
	{
		return;
	}
	
	CTime currTm = CTime::GetCurrentTime();
	ZeroMemory( sline, sizeof(sline) );
	wsprintf(sline, "%04d/%02d/%02d %02d:%02d:%02d %s\r\n", currTm.GetYear(), currTm.GetMonth(), currTm.GetDay(), currTm.GetHour(), currTm.GetMinute(), currTm.GetSecond(), msg);
//	wsprintf(sline, "%s" , msg);
	
	fwrite(sline, strlen(sline), 1, fplog);
	fclose( fplog );
}


UINT GetDiffTerminalState(TERMINAL_STATE ts0, TERMINAL_STATE ts1)
{
	TERMINAL_STATE	tmask;
	tmask.state = 0;

	tmask.each.conn = (ts0.each.conn ^ ts1.each.conn);
	tmask.each.cover = (ts0.each.cover ^ ts1.each.cover);
	tmask.each.dlock = (ts0.each.dlock ^ ts1.each.dlock);
	tmask.each.door = (ts0.each.door ^ ts1.each.door);
	tmask.each.dopt = (ts0.each.dopt ^ ts1.each.dopt);
	tmask.each.tlock = (ts0.each.tlock ^ ts1.each.tlock);
	tmask.each.fire = (ts0.each.fire ^ ts1.each.fire);
	tmask.each.panic = (ts0.each.panic ^ ts1.each.panic);
	tmask.each.crisis = (ts0.each.crisis ^ ts1.each.crisis);
	tmask.each.extnal1 = (ts0.each.extnal1 ^ ts1.each.extnal1);
	tmask.each.extnal2 = (ts0.each.extnal2 ^ ts1.each.extnal2);
	tmask.each.extnal3 = (ts0.each.extnal3 ^ ts1.each.extnal3);
	tmask.each.extnal4 = (ts0.each.extnal4 ^ ts1.each.extnal4);
	tmask.each.counter1 = (ts0.each.counter1 ^ ts1.each.counter1);
	tmask.each.counter2 = (ts0.each.counter2 ^ ts1.each.counter2);
	tmask.each.counter3 = (ts0.each.counter3 ^ ts1.each.counter3);
	tmask.each.counter4 = (ts0.each.counter4 ^ ts1.each.counter4);

	return tmask.state;
}

long GetBlankValue(LPCSTR strTable, LPCSTR strField, long maxValue, long startValue)
{
	CString	str;
	str.Format("order by %s", strField);

	long	len;
	long	blankVal = startValue;
	long	regVal;

	BYTE retVal = theApp.udb.dbFetchRead(strTable, 1, str,
					strField, COL_LONG, &regVal, sizeof regVal, &len);
	while(retVal == RSP_OK)
	{
		retVal = theApp.udb.dbFetchGet();
		if(retVal == RSP_OK)
		{
			if(regVal != blankVal) break;
			blankVal++;
		}
	}

	if(retVal == RSP_ERROR)
	{
		CString strMsg;
		strMsg.Format("[FR:%s] Fail to get blank %s.!!!", strTable, strField);
		theApp.udb.ErrorMessage(strMsg);
		blankVal = startValue - 1;
	}
	retVal = theApp.udb.dbFetchEnd();

	if(blankVal > maxValue) blankVal = startValue - 1;
	return blankVal;
}

void SetBitMaskValue(BYTE* pBitMask, long idx, bool bValue)
{
	if(bValue) pBitMask[idx/8] |= 0x80>>(idx%8);
	else pBitMask[idx/8] &= ~(0x80>>(idx%8));
}

bool GetBitMaskValue(BYTE* pBitMask, long idx)
{
	if(pBitMask[idx/8]&(0x80>>(idx%8))) return true;
	else return false;
}

bool BroadcastClientModify(long jobClass, long jobType, long jobDest, CHANGED_USERDATA_PROPERTY_1* up1, CHANGED_USERDATA_PROPERTY_2* up2/*BOOL ChangeFinger, BOOL ChangeRFID*/)
{
	if(!theApp.pSocket) return false;

	PACKET_HEADER	bh;
	memset(&bh, 0x00, LEN_HEADER);
	bh.Start = START_MARK;
	bh.Command = CMD_BROADCAST_SYNCH_DATA;
	bh.ClientID = sc.cid;
	bh.Param1 = jobClass;
	bh.Param2 = jobType;
	memcpy(bh.Param3, &jobDest, sizeof(long));
	if(up1) memcpy(&bh.Param3[4], up1, sizeof(CHANGED_USERDATA_PROPERTY_1));
	else bh.Param3[4] = 0;
	if(up2) memcpy(&bh.Param3[5], up2, sizeof(CHANGED_USERDATA_PROPERTY_2));
	else bh.Param3[5] = 0;
	bh.ExtraDataLen = 0;
	bh.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&bh);
	bh.ExtraCheckSum = 0;

	theApp.pSocket->SendPacket(bh);

	return true;
}

bool BroadcastClientModify(long jobClass, long jobType, LPCSTR jobDest, CHANGED_USERDATA_PROPERTY_1* up1, CHANGED_USERDATA_PROPERTY_2* up2/*BOOL ChangeFinger, BOOL ChangeRFID*/)
{
	PACKET_HEADER	bh;
	memset(&bh, 0x00, LEN_HEADER);
	bh.Start = START_MARK;
	bh.Command = CMD_BROADCAST_SYNCH_DATA;
	bh.ClientID = sc.cid;
	bh.Param1 = jobClass;
	bh.Param2 = jobType;
	//hwang: max ==> min 수정함(기존코드 버그임)
	memcpy(bh.Param3, jobDest, min(4, strlen(jobDest))); // 4byte 까지만 넣음 ==> by kks
	if(up1) memcpy(&bh.Param3[4], up1, sizeof(CHANGED_USERDATA_PROPERTY_1));
	else bh.Param3[4] = 0;
	if(up2) memcpy(&bh.Param3[5], up2, sizeof(CHANGED_USERDATA_PROPERTY_2));
	else bh.Param3[5] = 0;
	bh.ExtraDataLen = 0;
	bh.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&bh);
	bh.ExtraCheckSum = 0;

	theApp.pSocket->SendPacket(bh);
	return true;
}

bool SavePrinterDevmode(short PaperSize, short Orientation, LPCSTR sKeyName)
{
	CString strValue, str;

	strValue = "";
	str.Format("%04d", PaperSize);
	strValue += str;
	str.Format("%04d", Orientation);
	strValue += str;

	theApp.WriteProfileString("Printer Devmode", sKeyName, strValue);
	return true;
}

bool LoadPrinterDevmode(short *pPaperSize, short *pOrientation, LPCSTR sKeyName)
{
	CString strValue;
	strValue = theApp.GetProfileString("Printer Devmode", sKeyName, "");
	if(strValue.GetLength() < 8) // 기본값 설정
	{
		*pPaperSize = DMPAPER_A4;
		*pOrientation = DMORIENT_PORTRAIT;
	}
	else
	{
		*pPaperSize = atol(strValue.Mid(0, 4));
		*pOrientation = atol(strValue.Mid(4, 4));
	}
	return true;
}

bool SaveListColumnWidth(CListCtrl &m_lclist, LPCSTR sKeyName)
{
	CString str;
	CString sWidth; sWidth = "";
	int width;
	int nHeadCount = m_lclist.GetHeaderCtrl()->GetItemCount();
	for(int nHead = 0;nHead < nHeadCount; nHead++)
	{
		width = m_lclist.GetColumnWidth(nHead);
		if(width > 999) width = 999;
		str.Format("%03d", m_lclist.GetColumnWidth(nHead));
		sWidth += str;
	}
	theApp.WriteProfileString("List Column Width", sKeyName, sWidth);
	return true;
}

bool LoadListColumnWidth(CListCtrl &m_lclist, LPCSTR sKeyName)
{
	CString str;
	str = theApp.GetProfileString("List Column Width", sKeyName, "");
	if(str.IsEmpty()) return false;
	int strLength = str.GetLength();
	int width;
	int nHeadCount = m_lclist.GetHeaderCtrl()->GetItemCount();
	for(int nHead = 0;nHead < nHeadCount; nHead++)
	{
		if(nHead * 3 < strLength)
		{
			width = atol(str.Mid(nHead*3, 3));
			m_lclist.SetColumnWidth(nHead, width);
		}
		else // 항목에 대한 지정없음(무조건 50으로 맞추자)
		{
			m_lclist.SetColumnWidth(nHead, 50);
		}
	}
	return true;
}

bool IsValidPicture(BYTE* pPictureData, long PictureLen)
{
	if(PictureLen <= sizeof(PICTURE_HEADER)) return false;
	PICTURE_HEADER ph; memcpy(&ph, pPictureData, sizeof(PICTURE_HEADER));
	//if(ph.Size > 7*1024) return false;
	if(strnicmp((char*)ph.Type, "jpg", 3) != 0) return false;
	return true;
}

bool GetAreaTimes(BOOL fCheck, long& tm1, long &tm2, CWnd *pCtrl1, CWnd *pCtrl2, long tmMin, long tmMax, LPCSTR sTimeName)
{
	CString	str;
	CString	strTM1, strTM2;
	pCtrl1->GetWindowText(strTM1);
	pCtrl2->GetWindowText(strTM2);

	if(fCheck) // 범위 사용
	{
		if((tm1 = ConvDHHMMtoMinute(strTM1)) < 0)
		{
			SetFocusEdit(pCtrl1);
			str.Format("[%s] : %s \n%s", sTimeName, theApp.multiLang->GetTextItem(TDS_ERROR_TIME), theApp.multiLang->GetTextItem(TDS_TIME_SAMPLE1));
			AfxMessageBox(str); 
			return false;
		}
		if((tm2 = ConvDHHMMtoMinute(strTM2)) < 0)
		{
			SetFocusEdit(pCtrl2);
			str.Format("[%s] : %s \n%s", sTimeName, theApp.multiLang->GetTextItem(TDS_ERROR_TIME), theApp.multiLang->GetTextItem(TDS_TIME_SAMPLE1));
			AfxMessageBox(str); 
			return false;
		}
		if(tm1 >= tm2)
		{
			SetFocusEdit(pCtrl1);
			str.Format("[%s] : %s", sTimeName, theApp.multiLang->GetTextItem(TDS_ERROR_RANGE));
			AfxMessageBox(str);
			return false;
		}
		if(tm1 < tmMin)
		{
			SetFocusEdit(pCtrl1);
			str.Format("[%s] : %s", sTimeName, theApp.multiLang->GetTextItem(TDS_OUTOF_AREA));
			AfxMessageBox(str);
			return false;
		}
		if(tm2 > tmMax)
		{
			SetFocusEdit(pCtrl2);
			str.Format("[%s] : %s", sTimeName, theApp.multiLang->GetTextItem(TDS_OUTOF_AREA));
			AfxMessageBox(str);
			return false;
		}
	}
	else
	{
		tm1 = tm2 = -1; // 미사용 시간
	}
	return true;
}

bool GetClockTime(BOOL fCheck, long& tm, CWnd *pCtrl, long tmMin, long tmMax, LPCSTR sTimeName)
{
	CString	str;
	CString	strTM;
	pCtrl->GetWindowText(strTM);
	if(fCheck)
	{
		if((tm = ConvDHHMMtoMinute(strTM)) < 0)
		{
			SetFocusEdit(pCtrl);
			str.Format("[%s] : %s \n%s", sTimeName, theApp.multiLang->GetTextItem(TDS_ERROR_TIME), theApp.multiLang->GetTextItem(TDS_TIME_SAMPLE1));
			AfxMessageBox(str); return false;
		}
		if((tm < tmMin) || (tm > tmMax))
		{
			SetFocusEdit(pCtrl);
			str.Format("[%s] : %s", sTimeName, theApp.multiLang->GetTextItem(TDS_OUTOF_AREA));
			AfxMessageBox(str); return false;
		}
	}
	else tm = -1;
	return true;
}

void SaveBMPFile(HBITMAP hBitmap, char* pszPath) //DDB2DIB
{
    BITMAPFILEHEADER fh;
    BITMAPINFOHEADER ih;
    BITMAP bit;
    BITMAPINFO *pih;
    int PalSize;
    HANDLE hFile;
    DWORD dwWritten, Size;
    HDC hdc;


    // 전체화면에 대한 DC를 구한다.
    hdc = ::GetDC(NULL);

    // 비트맵 정보로 부터 정보 구조체를 초기화한다.
    GetObject(hBitmap, sizeof(BITMAP), &bit);
    ih.biSize = sizeof(BITMAPINFOHEADER);
    ih.biWidth = bit.bmWidth;
    ih.biHeight = bit.bmHeight;
    ih.biPlanes = 1;
    ih.biBitCount = bit.bmPlanes * bit.bmBitsPixel;
    if(ih.biBitCount > 8) ih.biBitCount = 24;
    ih.biCompression = BI_RGB;
    ih.biSizeImage = 0;
    ih.biXPelsPerMeter = 0;
    ih.biYPelsPerMeter = 0;
    ih.biClrUsed = 0;
    ih.biClrImportant = 0;
    
    // 정보 구조체 + 팔레트 크기만큼 메모리를 할당하고 이 버퍼에 정보 구조체를 복사한다.
    PalSize = (ih.biBitCount==24 ? 0:1 << ih.biBitCount) * sizeof(RGBQUAD);
    pih = (BITMAPINFO*)malloc(ih.biSize + PalSize);
    pih->bmiHeader = ih;

    // 비트맵의 크기를 구한다.
    GetDIBits(hdc, hBitmap, 0, bit.bmHeight, NULL, pih, DIB_RGB_COLORS);
    ih = pih->bmiHeader;

    // 비트맵의 크기가 구해지지 않았을 경우 수작업으로 직접 계산한다.
    if(ih.biSizeImage==0) {
        ih.biSizeImage = ((((ih.biWidth*ih.biBitCount)+31) & ~31) >> 3) * ih.biHeight;
    }

    // 래스터 데이터를 읽기위해 메모리를 재할당한다.
    Size = ih.biSize + PalSize + ih.biSizeImage;
    pih = (BITMAPINFO *) realloc(pih, Size);

    // 래스터 데이터를 읽어들인다.
    GetDIBits(hdc, hBitmap, 0, bit.bmHeight, (PBYTE)pih+ih.biSize+PalSize, pih, DIB_RGB_COLORS);

    // 파일 헤더를 만든다.
    fh.bfOffBits = sizeof(BITMAPFILEHEADER)+sizeof(BITMAPINFOHEADER)+PalSize;
    fh.bfReserved1 = 0;
    fh.bfReserved2 = 0;
    fh.bfSize = Size+sizeof(BITMAPFILEHEADER);
    fh.bfType = 0x4d42;

    // 파일을 생성하고 파일 헤더와 정보 구조체, 팔레트, 래스터 데이터를 출력한다.
    hFile = CreateFile(pszPath, GENERIC_WRITE, 0, NULL, CREATE_ALWAYS, FILE_ATTRIBUTE_NORMAL, NULL);
    WriteFile(hFile, &fh, sizeof(fh), &dwWritten, NULL);
    WriteFile(hFile, pih, Size, &dwWritten, NULL);

    ::ReleaseDC(NULL, hdc);
    CloseHandle(hFile);

	// 메모리 반환
	free(pih);
}

int GetCodeSize(LPCSTR sCodeName)
{
	CString str;
	str = sCodeName;
	int codeLen = str.Find(" : ", 0);
	if(codeLen < 0) codeLen = str.GetLength(); // 전체가 모두 코드임
	return codeLen;
}


// 전날 00:00기준 3일간 HHMM을 분단위 값으로(0분에서 4319분까지)
long ConvtoDHHMM(CString str) {return(ConvtoDHHMM(str.GetBuffer(0)));}
long ConvtoDHHMM(char *str)
{
	int	length = strlen(str);
	char	hh[3], mm[3];
	memset(hh, 0x00, 3);
	memset(mm, 0x00, 3);
	int	si, di;
	si = 0;
	di = 0;
	while(si < length)
	{
		if(iswdigit(str[si]))
		{
			hh[di++] = str[si++];
		}
		else
		{
			if(di > 0) break;
			si++;
		}
		if(di >= 2) break;
	}
	di = 0;
	while(si < length)
	{
		if(iswdigit(str[si]))
		{
			mm[di++] = str[si++];
		}
		else
		{
			if(di > 0) break;
			si++;
		}
		if(di >= 2) break;
	}
	if(strlen(hh) == 0 || strlen(mm) == 0) return(-1);
	int h, m,  hm;
	h = atoi(hh); m = atoi(mm);
	if(h < 0 || h > 24) return (-1);
	if(m < 0 || m > 59) return (-1);
//	hm = (h * 60) + m; 
	hm = h*100 + m; //lhj People count 시간 그대로 저장
	// 00:00에서 23:59 까지
//	if(hm < 0 || hm >= 1440) return (-1);
	
	// 날짜에 따른 분처리
	if(str[0] == '+') return(2400 + hm);
	else return(hm);
}

// 3일짜리 분값을 전날00:00기준으로 날짜시각처리(-00:00에서 +23:59까지)
bool ConvfromDHHMM(CString& str, long tm)
{
	char s[128];
	bool retVal = ConvfromDHHMM(s, tm);
	str = s;
	return retVal;
}

bool ConvfromDHHMM(char *str, long tm)
{
	char	date;
	if(tm <= 0 || tm >= 4800)
	{
		sprintf(str, " 00:00");
		return false;
	}

	if(tm < 2400)
	{
		date = ' ';
		tm = tm;
	}
	else
	{
		date = '+';
		tm = tm - 2400;
	}
	long	hh = tm / 100;
	long	mm = tm % 100;
	sprintf(str, "%c%02d:%02d", date, hh, mm);
	return true;
}


BYTE ConvertUserPropertyToAuthValue(USER_PROPERTY Property)
{
	BYTE AuthValue = 0;

	AuthValue |= Property.admin << 7;
	AuthValue |= Property.identify << 6;
	AuthValue |= Property.operation << 5;
	AuthValue |= Property.cardid << 4;
	AuthValue |= Property.card << 3;
	AuthValue |= Property.password << 2;
	AuthValue |= Property.fpcard << 1;
	AuthValue |= Property.finger << 0;

	return AuthValue;
}


BYTE ConvertAuthPropertyToAuthValue(AUTH_PROPERTY Property)
{
	BYTE AuthValue = 0;

	AuthValue |= Property.mobilekey << 7;
	AuthValue |= Property.face << 6;
	AuthValue |= Property.operation << 5;
	AuthValue |= Property.cardid << 4;
	AuthValue |= Property.card << 3;
	AuthValue |= Property.password << 2;
	AuthValue |= Property.fpcard << 1;
	AuthValue |= Property.finger << 0;

	return AuthValue;
}


void ConvertAuthTypeToUserProperty(long AuthType, USER_PROPERTY* Property)
{
	switch(AuthType) 
	{
		case 0:
			Property->finger = 1;
			break;
		case 1:
			Property->fpcard = 1;
			break;
		case 2:
			Property->password = 1;
			break;
		case 3:
			Property->card = 1;
			break;
		case 4:
			Property->card = 1;
			Property->finger = 1;
			break;
		case 5:
			Property->operation = 1;
			Property->card = 1;
			Property->finger = 1;
			break;
		case 6:
			Property->card = 1;
			Property->password = 1;
			break;
		case 7:
			Property->operation = 1;
			Property->card = 1;
			Property->password = 1;
			break;
		case 8:
			Property->cardid = 1;
			Property->finger = 1;
			break;
		case 9:
			Property->cardid = 1;
			Property->password = 1;
			break;
		case 10:
			Property->operation = 1;
			Property->finger = 1;
			Property->password = 1;
			break;
		case 11:
			Property->finger = 1;
			Property->password = 1;
			break;
		case 12:
			Property->operation = 1;
			Property->card = 1;
			Property->finger = 1;
			Property->password = 1;
			break;
/************************ New AuthType ***********************************************************/
		case 13: // FA
			break;
		case 14: // FA or PW
			Property->password = 1;
			break;
		case 15: // Card or FA
			Property->card = 1;
			break;
		case 16: // FP or FA
			Property->finger = 1;
			break;
		case 17: // Card or FP or FA
			Property->card = 1;
			Property->finger = 1;
			break;
		case 18: // Card and FA
			Property->card = 1;
			break;
		case 19: // (ID or Card) and FA
			Property->card = 1;
			break;
		case 20: // FP & FA
			Property->finger = 1;
			break;
		case 21: // FA & PW
			Property->password = 1;
			break;
		case 22: // Card & FP & FA
			Property->operation = 1;
			Property->card = 1;
			Property->finger = 1;
			break;
		case 23: // Card & FA & PW
			Property->operation = 1;
			Property->card = 1;
			Property->password = 1;
			break;
		case 24: // FP & FA & PW
			Property->operation = 1;
			Property->finger = 1;
			Property->password = 1;
			break;
		case 25: // Card & FP & FA & PW
			Property->operation = 1;
			Property->card = 1;
			Property->finger = 1;
			Property->password = 1;
			break;			
	};
}

void ConvertAuthTypeToAuthProperty(long AuthType, AUTH_PROPERTY* Property)
{
	switch(AuthType) 
	{
		case 0:
			Property->finger = 1;
			break;
		case 1:
			Property->fpcard = 1;
			break;
		case 2:
			Property->password = 1;
			break;
		case 3:
			Property->card = 1;
			break;
		case 4:
			Property->card = 1;
			Property->finger = 1;
			break;
		case 5:
			Property->operation = 1;
			Property->card = 1;
			Property->finger = 1;
			break;
		case 6:
			Property->card = 1;
			Property->password = 1;
			break;
		case 7:
			Property->operation = 1;
			Property->card = 1;
			Property->password = 1;
			break;
		case 8:
			Property->cardid = 1;
			Property->finger = 1;
			break;
		case 9:
			Property->cardid = 1;
			Property->password = 1;
			break;
		case 10:
			Property->operation = 1;
			Property->finger = 1;
			Property->password = 1;
			break;
		case 11:
			Property->finger = 1;
			Property->password = 1;
			break;
		case 12:
			Property->operation = 1;
			Property->card = 1;
			Property->finger = 1;
			Property->password = 1;
			break;
/************************ New AuthType ***********************************************************/
		case 13: // FA
			Property->face = 1;
			break;
		case 14: // FA or PW
			Property->face = 1;
			Property->password = 1;
			break;
		case 15: // Card or FA
			Property->face = 1;
			Property->card = 1;
			break;
		case 16: // FP or FA
			Property->face = 1;
			Property->finger = 1;
			break;
		case 17: // Card or FP or FA
			Property->face = 1;
			Property->card = 1;
			Property->finger = 1;
			break;
		case 18: // Card and FA
			Property->face = 1;
			Property->card = 1;
			break;
		case 19: // (ID or Card) and FA
			Property->face = 1;
			Property->card = 1;
			break;
		case 20: // FP & FA
			Property->finger = 1;
			Property->face = 1;
			break;
		case 21: // FA & PW
			Property->face = 1;
			Property->password = 1;
			break;
		case 22: // Card & FP & FA
			Property->operation = 1;
			Property->face = 1;
			Property->card = 1;
			Property->finger = 1;
			break;
		case 23: // Card & FA & PW
			Property->operation = 1;
			Property->face = 1;
			Property->card = 1;
			Property->password = 1;
			break;
		case 24: // FP & FA & PW
			Property->operation = 1;
			Property->face = 1;
			Property->finger = 1;
			Property->password = 1;
			break;
		case 25: // Card & FP & FA & PW
			Property->operation = 1;
			Property->face = 1;
			Property->card = 1;
			Property->finger = 1;
			Property->password = 1;
			break;			
	};
}

bool DeleteAutoDownCommand(UINT Target, long id)
{
	bool bResult = true;
	BYTE	retVal;
	CString strQ;

	if(Target == JOB_CLASS_TERMINAL)
	{
		strQ.Format(" where L_TID = %d", id);
		// tAutoDown Table 삭제
		retVal = theApp.udb.dbRecordDelete("tAutoDown", strQ);
		if(retVal != RSP_OK)
		{
			theApp.udb.ErrorMessage("[D:tAutoDown] Fail to remove auto down.!!!");
			bResult = false;
		}
		// tCommandDown Table 삭제
		retVal = theApp.udb.dbRecordDelete("tCommandDown", strQ);
		if(retVal != RSP_OK)
		{
			theApp.udb.ErrorMessage("[D:tCommandDown] Fail to remove command down.!!!");
			bResult = false;
		}
	}

	return bResult;
}

bool InsertAutoDownList(UINT Target, UINT Process, long id, LPCSTR AccessGroup, LPCSTR OffceCode, bool bForce)
{
	if(bForce == false && sc.autodown == 0) return true; // 강제가 아니면 자동 다운로드 안함.

	bool bResult = true;
	SYSTEMTIME st;
	GetLocalTime(&st);
	char	sRegTime[15];
	sprintf(sRegTime, "%04d%02d%02d%02d%02d%02d", st.wYear, st.wMonth, st.wDay, st.wHour, st.wMinute, st.wSecond);
	long nRetryCount = 0;

	long	tid = 0;
	long	uid = 0;
	if(Target == JOB_CLASS_TERMINAL) tid = id;
	if(Target == JOB_CLASS_EMPLOYE) uid = id;

	BYTE retVal = theApp.udb.dbRecordWrite("tAutoDown", 10,
						"C_RegTime", COL_CHAR, sRegTime, strlen(sRegTime),
						"L_CID", COL_LONG, &sc.cid, sizeof(LONG),
						"L_Index", COL_LONG, &sc.idxProcess, sizeof(LONG),
						"L_Target", COL_LONG, &Target, sizeof(LONG),
						"L_Process", COL_LONG, &Process, sizeof(LONG),
						"L_TID", COL_LONG, &tid, sizeof(LONG),
						"L_UID", COL_LONG, &uid, sizeof(LONG),
						"C_AccessGroup", COL_CHAR, AccessGroup, strlen(AccessGroup),
						"C_OfficeCode", COL_VCHAR, OffceCode, strlen(OffceCode),
						"L_RetryCount", COL_LONG, &nRetryCount, sizeof(LONG));
	if(retVal != RSP_OK)
	{
		theApp.udb.ErrorMessage("[W:tAutoDown] Fail to insert list.!!!");
		bResult = false;
	}
	sc.idxProcess++; if(sc.idxProcess > 99999999) sc.idxProcess = 1;
	
	return bResult;
}

void GFSleep(DWORD dwWait)	//jejun1104
{
	DWORD dwLastTime = 0;
	MSG msg;

	dwLastTime = GetTickCount();

	while (GetTickCount() - dwLastTime < dwWait)
	{
		if(PeekMessage(&msg,0,(UINT)NULL,(UINT)NULL,PM_REMOVE)) 
		{
			TranslateMessage(&msg);
			DispatchMessage(&msg);
		}
	}
	return;
}

char* GetToken(char *pSour, char *pSeps, char *pDest, long sizeDest)
{
	if(pSour == NULL || pSour[0] == 0x00)
	{
		pDest[0] = 0x00;
		return NULL;
	}

	int cntSep = strlen(pSeps);
	int sIdx = 0, dIdx = 0;
	while(dIdx < sizeDest-1)
	{
		if(pSour[sIdx] == 0x00) break; // NTS에 의해 절단
		for(int i= 0; i< cntSep; i++)
		{
			if(pSour[sIdx] == pSeps[i]) break;
		}
		if(i < cntSep) // 구분자에 의해 절단 ==> 다음 위해 구분자 건너뜀
		{
			sIdx++;
			break;
		}
		pDest[dIdx++] = pSour[sIdx++];
	}
	pSour = &pSour[sIdx];
	pDest[dIdx]=0x00; // NTS 추가
	return pSour;
}

bool InsertDownloadInfo(CUDBClient& udb, LPCSTR strCenter, LPCSTR strBranch, long jobClass, long jobProc, long uid)
{
	// 만약 center가 미지정이면 통과(다운로드 대상 없음)
	if(!strcmp(strCenter, NONE_DEFINED)) return true;
	bool bResult = true;

	long retryCount = 0;
	char sDateTime[15]={0,};
	SYSTEMTIME st;
	GetLocalTime(&st);
	sprintf(sDateTime, "%04d%02d%02d%02d%02d%02d", st.wYear, st.wMonth, st.wDay, st.wHour, st.wMinute, st.wSecond);
	
	BYTE retVal = udb.dbRecordWrite("tDownloadInfo", 9,
						"C_RegTime", COL_CHAR, sDateTime, strlen(sDateTime),
						"L_CID", COL_LONG, &sc.cid, sizeof(LONG),
						"L_Index", COL_LONG, &sc.idxProcess, sizeof(LONG),
						"C_CenterCode", COL_VCHAR, strCenter, strlen(strCenter),
						"C_BranchCode", COL_VCHAR, strBranch, strlen(strBranch),
						"L_JobClass", COL_LONG, &jobClass, sizeof(LONG),
						"L_JobProc", COL_LONG, &jobProc, sizeof(LONG),
						"L_UID", COL_LONG, &uid, sizeof(LONG),
						"L_RetryCount", COL_LONG, &retryCount, sizeof(LONG));
	if(retVal != RSP_OK)
	{
		udb.ErrorMessage("[W:tDownloadInfo] Fail to write Download Info.!!!");
		bResult = false;
	}
	sc.idxProcess++; if(sc.idxProcess > 99999999) sc.idxProcess = 1;
	return bResult;
}

long GetTimeUnitValueFromString(LPCSTR strTimeUnit)
{
	long valTimeUnit;

	if(!strcmp(strTimeUnit, theApp.multiLang->GetTextItem(TDC_TIME_UNIT1))) valTimeUnit = 1;
	else if(!strcmp(strTimeUnit, theApp.multiLang->GetTextItem(TDC_TIME_UNIT2))) valTimeUnit = 2;
	else if(!strcmp(strTimeUnit, theApp.multiLang->GetTextItem(TDC_TIME_UNIT3))) valTimeUnit = 3;
	else if(!strcmp(strTimeUnit, theApp.multiLang->GetTextItem(TDC_TIME_UNIT4))) valTimeUnit = 4;
	else if(!strcmp(strTimeUnit, theApp.multiLang->GetTextItem(TDC_TIME_UNIT5))) valTimeUnit = 5;
	else if(!strcmp(strTimeUnit, theApp.multiLang->GetTextItem(TDC_TIME_UNIT6))) valTimeUnit = 6;
	else if(!strcmp(strTimeUnit, theApp.multiLang->GetTextItem(TDC_TIME_UNIT7))) valTimeUnit = 7;
	else if(!strcmp(strTimeUnit, theApp.multiLang->GetTextItem(TDC_TIME_UNIT8))) valTimeUnit = 8;
	else valTimeUnit = 0;

	return valTimeUnit;
}

CString GetTimeUnitStringFromValue(long valTimeUnit)
{
	CString strTimeUnit = "";

	if(valTimeUnit == 1) strTimeUnit = theApp.multiLang->GetTextItem(TDC_TIME_UNIT1);
	else if(valTimeUnit == 2) strTimeUnit = theApp.multiLang->GetTextItem(TDC_TIME_UNIT2);
	else if(valTimeUnit == 3) strTimeUnit = theApp.multiLang->GetTextItem(TDC_TIME_UNIT3);
	else if(valTimeUnit == 4) strTimeUnit = theApp.multiLang->GetTextItem(TDC_TIME_UNIT4);
	else if(valTimeUnit == 5) strTimeUnit = theApp.multiLang->GetTextItem(TDC_TIME_UNIT5);
	else if(valTimeUnit == 6) strTimeUnit = theApp.multiLang->GetTextItem(TDC_TIME_UNIT6);
	else if(valTimeUnit == 7) strTimeUnit = theApp.multiLang->GetTextItem(TDC_TIME_UNIT7);
	else if(valTimeUnit == 8) strTimeUnit = theApp.multiLang->GetTextItem(TDC_TIME_UNIT8);
	else strTimeUnit = theApp.multiLang->GetTextItem(TDC_TIME_UNIT0);

	return strTimeUnit;
}

int ParsingACUAlarmString(LPCSTR pszData, ALARM_DATA* pData)
{
	memset(pData, 0, sizeof(ALARM_DATA));

	char szEvent[SIZE_ACU_ALARM_DATA+1]={0,}; 
	memcpy(szEvent, pszData, SIZE_ACU_ALARM_DATA);

	if(strlen(szEvent) == SIZE_ACU_ALARM_DATA)
	{
		CString str(szEvent);
		pData->Account = atoi(str.Left(4));
		pData->Qualifier = atoi(str.Mid(6, 1));
		pData->Event = atoi(str.Mid(7, 3));
		pData->Partition = atoi(str.Mid(10,2));
		pData->TargetID = atoi(str.Mid(12,3));
		memcpy(pData->Source, pszData, SIZE_ACU_ALARM_DATA);
	}
	else
	{
		// Invalid data
		memset(pData, 0, sizeof(ALARM_DATA));
	}

	//memcpy(&pData->time, pkData->time, sizeof(TIME_INFO));
	return 1; // true
}

bool CheckStringLength(CWnd *pWnd, int pSize)
{
	CString sCode("");

	((CEdit*)pWnd)->GetWindowText(sCode);

	if (sCode.GetLength() > pSize)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_DATALENGTH));
		((CEdit*)pWnd)->SetFocus();
		return false;
	}
	return true;
}

bool CheckCodeAndName(CWnd *pWndCode, int pCodeSize, CWnd *pWndName, int pNameSize)
{
	CString sCode(""), sName("");
	
	pWndCode->GetWindowText(sCode);
	pWndName->GetWindowText(sName);

	if(sCode == NONE_DEFINED)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_MSG_DEFAULTCODE));
		pWndCode->SetFocus();
		return false;
	}

	if (pCodeSize == SIZE_CODE2 || pCodeSize == SIZE_CODE4)
	{
		if(!IsRightCode(sCode, pCodeSize))
		{
			if(pCodeSize == SIZE_CODE4)
			{
				AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_CODE4));
			}
			else
			{			
				AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_CODEINVALID));				
			}
			pWndCode->SetFocus();
			return false;
		}
	}
	else
	{
		if(!IsRightCode(sCode))
		{
			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_CODEINVALID));
			pWndCode->SetFocus();
			return false;
		}
	}
	
	if(sName.GetLength() == 0)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_NAME));
		pWndName->SetFocus();
		return false;
	}

	if(!CheckStringLength(pWndCode, pCodeSize))
	{
		return false;
	}
	if(!CheckStringLength(pWndName, pNameSize))
	{
		return false;
	}

	return true;
}

void GetUserPropertyFromAuthTypeEx(PK_USER_INFO* pUserInfo)
{
/*
// New 인증 타입 정의(AC7000)
#define AUTHTYPE_14_FA					"FA"
#define AUTHTYPE_15_FA_OR_PW			"FA or PW"
#define AUTHTYPE_16_CD_OR_FA			"Card or FA"
#define AUTHTYPE_17_FP_OR_FA			"FP or FA"
#define AUTHTYPE_18_CD_OR_FP_OR_FA		"Card or FP or FA"
#define AUTHTYPE_19_CD_AND_FA			"Card & FA"
#define AUTHTYPE_20_ID_FA_OR_CD_FA		"(ID or Card) and FA"
#define AUTHTYPE_21_FP_AND_FA			"FP & FA"
#define AUTHTYPE_22_FA_AND_PW			"FA & PW"
#define AUTHTYPE_23_CD_AND_FP_AND_FA	"Card & FP & FA"
#define AUTHTYPE_24_CD_AND_FA_AND_PW	"Card & FA & PW"
#define AUTHTYPE_25_FP_AND_FA_AND_PW	"FP & FA & PW"
#define AUTHTYPE_26_CD_AND_FP_AND_FA_PW	"Card & FP & FA & PW"
*/
	if(pUserInfo->AuthTypeEx > 0)
	{
		pUserInfo->Property.operation = 0;
		pUserInfo->Property.card = 0;
		pUserInfo->Property.finger = 0;
		pUserInfo->Property.password = 0;

		switch(pUserInfo->AuthTypeEx) 
		{
			case 15: // AUTHTYPE_15_FA_OR_PW
				pUserInfo->Property.password = 1;
				break;
			case 16: // AUTHTYPE_16_CD_OR_FA 
				pUserInfo->Property.card = 1;
				break;
			case 17: // AUTHTYPE_17_FP_OR_FA
				pUserInfo->Property.finger = 1;
				break;
			case 18: // AUTHTYPE_18_CD_OR_FP_OR_FA
				pUserInfo->Property.card = 1;
				pUserInfo->Property.finger = 1;
				break;
			case 19: // AUTHTYPE_19_CD_AND_FA
				pUserInfo->Property.card = 1;
				pUserInfo->Property.operation= 1;
				break;
			case 20: // AUTHTYPE_20_ID_FA_OR_CD_FA
				pUserInfo->Property.card = 1;
				break;
			case 21: // AUTHTYPE_21_FP_AND_FA
				pUserInfo->Property.finger = 1;
				pUserInfo->Property.operation= 1;
				break;
			case 22: // AUTHTYPE_22_FA_AND_PW
				pUserInfo->Property.password = 1;
				pUserInfo->Property.operation= 1;
				break;
			case 23: // AUTHTYPE_23_CD_AND_FP_AND_FA
				pUserInfo->Property.operation= 1;
				pUserInfo->Property.card = 1;
				pUserInfo->Property.finger = 1;
				break;
			case 24: // AUTHTYPE_24_CD_AND_FA_AND_PW
				pUserInfo->Property.operation= 1;
				pUserInfo->Property.card = 1;
				pUserInfo->Property.password = 1;
				break;
			case 25: // AUTHTYPE_25_FP_AND_FA_AND_PW
				pUserInfo->Property.operation= 1;
				pUserInfo->Property.finger = 1;
				pUserInfo->Property.password = 1;
				break;
			case 26: // AUTHTYPE_26_CD_AND_FP_AND_FA_PW
				pUserInfo->Property.operation= 1;
				pUserInfo->Property.card = 1;
				pUserInfo->Property.finger = 1;
				pUserInfo->Property.password = 1;
				break;
		}
		//pUserInfo->AuthTypeEx = 0;
	}

}

// 단순히 카드 읽어서 리턴해줌 (여깃저기에 소스 난발하여 한곳으로 모음 by kks)
bool ReadCardNumber(CString& strCardNumber)
{
	// 카드 레이아웃 얻어서
	// 일반카드(시리얼인증만), 지문카드는 시리얼번호 읽고
	// 데이타 카드는 레이아웃에 맞춰서 읽어들이자
	// 시리얼 번호 인증에 대해서 형식, 길이를 처리함.(단 미지정 or 지문카드 ==> RF:3,5Decimal, SC:Hexa String로 함.
	strCardNumber = "";

	// Card Layout Data
	long d_cardsize;		long l_cardsize;
	long d_cardtype;		long l_cardtype;
	long d_readtype;		long l_readtype;
	long d_templatesize;	long l_templatesize;
	long d_templatecount;	long l_templatecount;
	long d_sector;			long l_sector;
	long d_block;			long l_block;
	long d_start;			long l_start;
	long d_length;			long l_length;
	long d_keytype;			long l_keytype;
	BYTE d_keyvalue[20];	long l_keyvalue;

	long	serialType = 0; // 기본 지정

	BYTE retVal = theApp.udb.dbRecordRead("iCardInfo", 5, "",
			"L_CardSize", COL_LONG, &d_cardsize, sizeof LONG, &l_cardsize,
			"L_CardType", COL_LONG, &d_cardtype, sizeof LONG, &l_cardtype,
			"L_ReadType", COL_LONG, &d_readtype, sizeof LONG, &l_readtype,
			"L_TemplateSize", COL_LONG, &d_templatesize, sizeof LONG, &l_templatesize,
			"L_TemplateCount", COL_LONG, &d_templatecount, sizeof LONG, &l_templatecount);
	if(retVal == RSP_OK)
	{
		serialType = d_templatesize;
		if(d_cardtype == 1) 
		{
			serialType = 0; // 지문카드 ==> 기본으로 처리
		}
		else // 데이타 카드 중 MAD카드도 기본 시리얼로 처리
		{
			if(d_readtype == 2)
			{
				serialType = 0; // MAD 카드 ==> 기본으로 처리
			}
		}
	}
	else if(retVal == RSP_NODATA)
	{
		serialType = 0; // 없음 ==> 기본으로 처리
	}
	else // RSP_ERROR
	{
		theApp.udb.ErrorMessage("[R:iCardInfo] Fail to Read Card");
		return false;
	}

	UCBioAPI_UINT32				nNumDevice = 0;
	UCBioAPI_DEVICE_ID*			pDeviceID;
	UCBioAPI_DEVICE_INFO_EX*	pDeviceInfoEx;
	UCBioAPI_DEVICE_ID			DeviceID = 0;
	
	UCBioAPI_RETURN err = UCBioAPI_EnumerateDevice(sc.hUCBioAPI, &nNumDevice, &pDeviceID, &pDeviceInfoEx);
	if(err == UCBioAPIERROR_NONE)
	{
		for(int i = 0; i < nNumDevice; i++)
		{
			DeviceID = pDeviceID[i];
			break;
		}
	}
	else
	{
		BSPErrorMsg(theApp.multiLang->GetTextItem(TDS_MSG_NOTDEVICE), err);
		return false;
	}

	if(sc.nDeviceID == UCBioAPI_DEVICE_ID_NONE)
	{
		if((err=UCBioAPI_OpenDevice(sc.hUCBioAPI, UCBioAPI_DEVICE_ID_AUTO)) == UCBioAPIERROR_NONE)
		{
			sc.nDeviceID = UCBioAPI_DEVICE_ID_AUTO;
		}
		else
		{
			BSPErrorMsg(theApp.multiLang->GetTextItem(TDS_MSG_NOTDEVICE), err);
			return false;
		}
	}
	
	bool bResult = true;
	if(d_cardtype == 0 && d_readtype == 1) // 데이타 카드 ==> Layout 규약에 맞게 데이타 읽자
	{
		// Card Reader Power On
		err = UCBioAPI_SC_RFPowerOn(sc.hUCBioAPI, UCBioAPI_SC_LED_TOGGLE);
		if(err != UCBioAPIERROR_NONE)
		{
			BSPErrorMsg(_T("Failed to ready Card Reader.!"), err);
			return false;
		}
		BYTE	keyValue[20];
		BYTE	buff[32];
		WORD	buffLen;
		char	carddata[32];
		// Card Layout 데로 카드 읽어서 Data 완성함.
		retVal = theApp.udb.dbFetchRead("iCardLayout", 6, "order by L_Index",
			"L_Sector", COL_LONG, &d_sector, sizeof LONG, &l_sector,
			"L_Block", COL_LONG, &d_block, sizeof LONG, &l_block,
			"L_Start", COL_LONG, &d_start, sizeof LONG, &l_start,
			"L_Length", COL_LONG, &d_length, sizeof LONG, &l_length,
			"L_KeyType", COL_LONG, &d_keytype, sizeof LONG, &l_keytype,
			"C_KeyValue", COL_CHAR, d_keyvalue, sizeof d_keyvalue, &l_keyvalue);
		while(retVal == RSP_OK)
		{
			retVal = theApp.udb.dbFetchGet();
			if(retVal == RSP_OK)
			{
				StrToHex(d_keyvalue, keyValue, 12);
				//카드 Block 읽어 카드값에 저장
				err = UCBioAPI_SC_ReadBlock(sc.hUCBioAPI, d_keytype, d_sector, d_block, keyValue, buff, &buffLen, UCBioAPI_SC_LED_TOGGLE);
				if (err == UCBioAPIERROR_NONE)
				{
					memset(carddata, 0x00, sizeof carddata);
					strncpy(carddata, (char*)&buff[d_start], d_length);
					strCardNumber += carddata;
				}
				else
				{
					// 기타 에러 상황
					BSPErrorMsg(_T("Failed to get Card Data!!!"), err);
					bResult = false;
				}
			}
		}
		if(retVal == RSP_ERROR)
		{
			theApp.udb.ErrorMessage("[FR:iCardLayout] Fail to Read Card");
			bResult = false;
		}
		retVal = theApp.udb.dbFetchEnd();
	
		// Card Reader Power OFF
		UCBioAPI_SC_RFPowerOff(sc.hUCBioAPI, UCBioAPI_SC_LED_TOGGLE);
	}
	else // 일반 시리얼 혹은 지문카드 ==> 시리얼 번호 읽자
	{
		BYTE	buff[SIZE_CARDNUM] = {0,};
		WORD	len=0;
			
		UCBioAPI_RETURN err = UCBioAPI_SC_ReadSerial(sc.hUCBioAPI, buff, &len, UCBioAPI_SC_LED_TOGGLE);
		if (err == UCBioAPIERROR_NONE)
		{
			// 정상 처리
			char sCardNum[SIZE_CARDNUM]={0,};
			if(DeviceID == UCBioAPI_DEVICE_NAME_FOH02RF || DeviceID == UCBioAPI_DEVICE_NAME_FOH02RF_W || DeviceID == UCBioAPI_DEVICE_NAME_FOH02CRF)  // RF 카드리더기
			{
				if(serialType == 0) serialType = 3; // RF 기본 지정 ==> 3,5 Decimal
			}
			else // SC 카드리더기
			{
				if(serialType == 0) serialType = 1; // SC 기본 지정 ==> 8자리 HEX String
			}

			if(serialType == 1) // Hex String
			{
				BYTE temp[SIZE_CARDNUM] = {0,};
				if(sc.TotalSerialBytes > 0)
				{
					for(int i = 0; i < sc.TotalSerialBytes; i++)
					{
						temp[i] = buff[sc.SerialByteIndex[i]];
					}
					HexToStr((BYTE*)sCardNum, (BYTE*)temp, sc.TotalSerialBytes);
				}
				else
				{
					HexToStr((BYTE*)sCardNum, (BYTE*)buff, len);
				}
			}
			else if(serialType == 2) // Decimal String
			{
				BYTE temp[SIZE_CARDNUM] = {0,};
				if(sc.TotalSerialBytes > 0)
				{					
					for(int i = 0; i < sc.TotalSerialBytes; i++)
					{
						temp[i] = buff[sc.SerialByteIndex[i]];
					}
					//HexToStr((BYTE*)sCardNum, (BYTE*)temp, sc.TotalSerialBytes);
					DWORD valSerial = HexToVal(&temp[0], sc.TotalSerialBytes);
					sprintf(sCardNum, "%010u", valSerial);
				}
				else
				{
					int		idxStart = 0;
					if(len > 4)
					{
						idxStart = len - 4; // 앞부분 날리고 4자리를 Decimal로 표시함.
						len = 4;
					}
					DWORD valSerial = HexToVal(&buff[idxStart], len);
					sprintf(sCardNum, "%010u", valSerial);
				}
			}
			else if(serialType == 3) // 3,5 Decimal
			{
				WORD decimal = 0;
				decimal = buff[3];
				decimal = decimal << 8 | buff[4];
				sprintf(sCardNum, "%03d%05d", buff[2], decimal);
			}
			strCardNumber = sCardNum;
		}
		else if(err == UCBioAPIERROR_SC_NOT_SUPPORTED_DEVICE || err == UCBioAPIERROR_SC_NOT_SUPPORTED_FIRMWARE)
		{
			// 장비 점검 
			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_CHECK_CARDREADER));
			bResult = false;
		}
		else if(err == UCBioAPIERROR_SC_FUNCTION_FAILED)
		{
			// 시간 초과
			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_TIMEOVER_CARDREAD));
			bResult = false;
		}
		else
		{
			// 기타 에러 상황
			BSPErrorMsg(_T("Failed to get Card Serial Number!"), err);
			bResult = false;
		}
	}
	return bResult;
}

// 폴더내 모든 폴더 및 파일 삭제
void RemoveAllFolderNFile(CString strDir)
{
	CString m_strMsg;
    CFileFind finder;
    BOOL bWorking = TRUE;
    CString strDirFile = strDir + CString("\\*.*");
    bWorking = finder.FindFile(strDirFile);
    while(bWorking)
    {
        bWorking = finder.FindNextFile();
        if(finder.IsDots()) continue;
        if(finder.IsDirectory())   
			RemoveAllFolderNFile(finder.GetFilePath());
        else    
			::DeleteFile(finder.GetFilePath());
    }
    finder.Close();
    if(::RemoveDirectory(strDir))
	{
		//m_strMsg.Format("%s 폴더삭제 성공", strDir); FileWrite(m_strMsg.GetBuffer(0));
	}
	else
	{
		//m_strMsg.Format("%s 폴더삭제 실패", strDir); FileWrite(m_strMsg.GetBuffer(0));
	}
}

//인증방식 확장
//USER_FLAG 의 값을 기존 인증방식 번호로 변환 ( admin, Identify를 제외한 상태임)
int GetUserPropertyFromAuthTypeEx2(long nAuthValue)
{
	int nConvertVal = 0;
	switch(nAuthValue)
	{
	case 256:		//FA
		nConvertVal = 13;
		break;
	case 260:		//FA or PW
		nConvertVal = 14;
		break;
	case 264:		//Card or FA
		nConvertVal = 15;
		break;
	case 257:		//FP or FA
		nConvertVal = 16;
		break;
	case 265:		//Card or FP or FA
		nConvertVal = 17;
		break;
	case 296:		//Card & FA
		nConvertVal = 18;
		break;
	case 304:		//(ID or Card) and FA
		nConvertVal = 19;
		break;
	case 289:		//FP & FA
		nConvertVal = 20;
		break;
	case 292:		//FA & PW
		nConvertVal = 21;
		break;
	case 297:		//Card & FP & FA
		nConvertVal = 22;
		break;
	case 300:		//Card & FA & PW
		nConvertVal = 23;
		break;
	case 293:		//FP & FA & PW
		nConvertVal = 24;
		break;
	case 301:		//Card & FP & FA & PW
		nConvertVal = 25;
		break;	
	}
	return nConvertVal;
}

void GetPropertyFromTimeZoneAuthValue(long nAuthValue, AUTH_PROPERTY *pAuthProperty)
{
	switch(nAuthValue)
	{
	case 1:		//FP
		pAuthProperty->finger = 1;
		break;
	case 2:		//FP-Card
		pAuthProperty->fpcard = 1;
		break;
	case 4:		//PW
		pAuthProperty->password = 1;
		break;
	case 8:		//Card
		pAuthProperty->card = 1;
		break;
	case 9:		//Card or FP
		pAuthProperty->card = 1;
		pAuthProperty->finger = 1;
		break;
	case 41:	//Card & FP , (ID or Card) & FP
		pAuthProperty->card = 1;
		pAuthProperty->finger = 1;
		pAuthProperty->operation = 1;
		break;
	case 12:	//Card or PW
		pAuthProperty->card = 1;
		pAuthProperty->password = 1;
		break;
	case 44:	//Card & PW , (ID or Card) & PW
		pAuthProperty->card = 1;
		pAuthProperty->password = 1;
		pAuthProperty->operation = 1;
		break;
	case 37:	//FP & PW
		pAuthProperty->finger = 1;
		pAuthProperty->password = 1;
		pAuthProperty->operation = 1;
		break;
	case 5:		//FP or PW
		pAuthProperty->finger = 1;
		pAuthProperty->password = 1;		
		break;
	case 45:	//Card & PW & FP
		pAuthProperty->card = 1;
		pAuthProperty->password = 1;
		pAuthProperty->finger = 1;
		pAuthProperty->operation = 1;
		break;
	case 64:	//FA
		pAuthProperty->face = 1;
		break;
	case 68:	//FA or PW
		pAuthProperty->face = 1;
		pAuthProperty->password = 1;
		break;
	case 72:	//Card or FA
		pAuthProperty->card = 1;
		pAuthProperty->face = 1;
		break;
	case 65:	//FP or FA
		pAuthProperty->finger = 1;
		pAuthProperty->face = 1;
		break;
	case 73:	//Card or FP or FA
		pAuthProperty->card = 1;
		pAuthProperty->finger = 1;
		pAuthProperty->face = 1;
		break;
	case 104:	//Card & FA , (ID or Card) & FA
		pAuthProperty->card = 1;
		pAuthProperty->face = 1;
		pAuthProperty->operation = 1;
		break;
	case 97:	//FP & FA
		pAuthProperty->finger = 1;
		pAuthProperty->face = 1;
		pAuthProperty->operation = 1;
		break;
	case 100:	//FA & PW
		pAuthProperty->face = 1;
		pAuthProperty->password = 1;
		pAuthProperty->operation = 1;
		break;
	case 105:	//Card & FP & FA
		pAuthProperty->card = 1;
		pAuthProperty->finger = 1;
		pAuthProperty->face = 1;
		pAuthProperty->operation = 1;
		break;
	case 108:	//Card & FA & PW
		pAuthProperty->card = 1;
		pAuthProperty->face = 1;
		pAuthProperty->password = 1;
		pAuthProperty->operation = 1;
		break;
	case 101:	//FP & FA & PW
		pAuthProperty->finger = 1;
		pAuthProperty->face = 1;
		pAuthProperty->password = 1;
		pAuthProperty->operation = 1;
		break;
	case 109:	//Card & FP & FA & PW
		pAuthProperty->card = 1;
		pAuthProperty->finger = 1;
		pAuthProperty->face = 1;
		pAuthProperty->password = 1;
		pAuthProperty->operation = 1;
		break;
	}
}

int ConvertAuthValueToAuthTypeEx(long nAuthValue)
{
	int nAuthType = 0;

	switch(nAuthValue)
	{
	case 1:		//FP
		nAuthType = 1;
		break;
	case 2:		//FP-Card
		nAuthType = 2;
		break;
	case 4:		//PW
		nAuthType = 3;
		break;
	case 8:		//Card
		nAuthType = 4;
		break;
	case 9:		//Card or FP
		nAuthType = 5;
		break;
	case 41:	//Card & FP , (ID or Card) & FP
		nAuthType = 6;
		break;
	case 12:	//Card or PW
		nAuthType = 7;
		break;
	case 44:	//Card & PW , (ID or Card) & PW
		nAuthType = 8;		
		break;
	case 37:	//FP & PW
		nAuthType = 11;
		break;
	case 5:		//FP or PW
		nAuthType = 12;
		break;
	case 45:	//Card & PW & FP
		nAuthType = 13;
		break;
	case 64:	//FA
		nAuthType = 14;
		break;
	case 68:	//FA or PW
		nAuthType = 15;
		break;
	case 72:	//Card or FA
		nAuthType = 16;
		break;
	case 65:	//FP or FA
		nAuthType = 17;
		break;
	case 73:	//Card or FP or FA
		nAuthType = 18;
		break;
	case 104:	//Card & FA , (ID or Card) & FA
		nAuthType = 19;
		break;
	case 97:	//FP & FA
		nAuthType = 21;
		break;
	case 100:	//FA & PW
		nAuthType = 22;
		break;
	case 105:	//Card & FP & FA
		nAuthType = 23;
		break;
	case 108:	//Card & FA & PW
		nAuthType = 24;
		break;
	case 101:	//FP & FA & PW
		nAuthType = 25;
		break;
	case 109:	//Card & FP & FA & PW
		nAuthType = 26;
		break;
	}

	return nAuthType;
}

CString GetAuthTypeFromAuthValue(long nAuthValue)
{
	BYTE data[2];
	USER_PROPERTY up;
	USER_PROPERTY_EX up_ex;
	
	memset(&up, 0x00, sizeof(up));
	memset(&up_ex, 0x00, sizeof(up_ex));
	memset(&data, 0x00, sizeof(data));
	
	memcpy(&data, &nAuthValue, sizeof(data));
	memcpy(&up, &data[0], sizeof(USER_PROPERTY));
	memcpy(&up_ex, &data[1], sizeof(USER_PROPERTY_EX));
	
	CString strAuthType, strAndor;
	
	if( up.operation == 1)	strAndor = " and ";
	else					strAndor = " or ";
	
	if( up.finger == 1 )		
	{
		strAuthType += "FP"; //theApp.multiLang->GetTextItem(TDC_FINGERPRINT);
	}
	if( up.fpcard == 1)	
	{
		if(strAuthType.GetLength() > 0)
		{
			strAuthType += strAndor;
		}
		strAuthType += "FP-CARD"; //theApp.multiLang->GetTextItem(TDS_RESULT_TYPE2);
	}
	if( up.password == 1 )
	{
		if(strAuthType.GetLength() > 0)
		{
			strAuthType += strAndor;
		}
		strAuthType += "PW"; //theApp.multiLang->GetTextItem(TDS_PASSWORD);
	}
	if( up.card == 1 )			
	{
		if(strAuthType.GetLength() > 0)
		{
			strAuthType += strAndor;
		}
		strAuthType += "CARD"; //theApp.multiLang->GetTextItem(TDS_RESULT_TYPE3);
	}
	
	if( up_ex.face == 1)		
	{
		if(strAuthType.GetLength() > 0)
		{
			strAuthType += strAndor;
		}
		strAuthType += "FACE"; //theApp.multiLang->GetTextItem(TDC_FACE);
	}
	if( up_ex.mobilekey == 1)
	{
		if(strAuthType.GetLength() > 0)
		{
			strAuthType += strAndor;
		}
		strAuthType += "IMKEY"; //theApp.multiLang->GetTextItem(TDC_MOBILEKEY);
	}
	if( up_ex.iris == 1)	
	{
		if(strAuthType.GetLength() > 0)
		{
			strAuthType += strAndor;
		}
		strAuthType += "Iris";
	}
	
	return strAuthType;
}


CString GetMkeyErrorCode(long err)
{
	CString strMsg;
	switch(err)
	{
	case 0:
		strMsg = "성공";
		break;
	case 10:
		strMsg = "타임존 형식이 틀렸습니다(GMT+HH:MM)";
		break;
	case 101:
		strMsg = "사용자가 존재하지 않습니다";
		break;
	case 102:
		strMsg = "비밀번호가 일치하지 않습니다";
		break;
	case 103:
		strMsg = "사용자 계정 또는 비밀번호가 일치하지 않습니다";
		break;
	case 201:
		strMsg = "사용자 등록이 실패했습니다";
		break;
	case 202:
		strMsg = "이미 등록된 사용자입니다";
		break;
	case 203:
		strMsg = "사용자 수정이 실패했습니다";
		break;
	case 204:
		strMsg = "사용자가 존재하지 않습니다";
		break;
	case 205:
		strMsg = "등록되지 않은 고객사입니다";
		break;
	case 206:
		strMsg = "비밀번호는 필수 입력입니다";
		break;
	case 301:
		strMsg = "단말기 등록이 실패했습니다";
		break;
	case 302:
		strMsg = "이미 등록된 단말기입니다";
		break;
	case 303:
		strMsg = "단말기 수정이 실패했습니다";
		break;
	case 304:
		strMsg = "단말기가 존재하지 않습니다";
		break;
	case 401:
		strMsg = "키 등록이 실패했습니다";
		break;
	case 402:
		strMsg = "등록되지 않은 단말기입니다";
		break;
	case 403:
		strMsg = "키 유효기간을 확인하세요";
		break;
	case 404:
		strMsg = "키가 존재하지 않습니다";
		break;
	case 405:
		strMsg = "키 유효기간이 만료되었습니다";
		break;
	case 406:
		strMsg = "폐기된 키입니다";
		break;
	case 407:
		strMsg = "이미 발급된 모바일키입니다";
		break;
	case 408:
		strMsg = "잘못된 인증번호입니다";
		break;
	case 409:
		strMsg = "갱신은 종료일 기준으로 1개월 전부터 가능합니다";
		break;
	case 501:
		strMsg = "유효하지 않은 token입니다";
		break;
	case 502:
		strMsg = "만료된 token 입니다";
		break;
	case 503:
		strMsg = "client 정보 오류";
		break;
	case 504:
		strMsg = "사용자 정보 오류";
		break;
	case 505:
		strMsg = "grant type 오류";
		break;
	case 506:
		strMsg = "사용정지된 사용자";
		break;
	case 507:
		strMsg = "재발급 5회 초과 시도";
		break;
	case 599:
		strMsg = "기타 인증오류";
		break;
	default:
		strMsg = "기타 오류";
		break;


	}
	return strMsg;
}