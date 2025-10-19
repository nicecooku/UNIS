#include "stdafx.h"
#include "UWorkServer.h"
#include "Util.h"
#include "gpkiapi_main.h"


extern System_Config	sc;
extern char URL_GPKI_ROOT_CERT[2048];
extern long nSaeAllPortNum;
extern char WORK_DIR[2048];
extern CPtrList		g_lstMsgOut;
extern HANDLE			g_hEventMsgOut;
extern char			g_szInstallPath[MAX_PATH+1];
extern CRITICAL_SECTION g_csMsgOut;

void debug_message(LPCSTR msg, long val)
{
	// Debug 모드에서만 저장
	CTime tm = CTime::GetCurrentTime();
	CString	str;
	if(val == -9999)
	{
		str.Format("%02d/%02d %02d:%02d %s\r\n", 
			tm.GetMonth(), tm.GetDay(), tm.GetHour(), tm.GetMinute(), msg);
	}
	else
	{
		str.Format("%02d/%02d %02d:%02d %s(%d)\r\n", 
			tm.GetMonth(), tm.GetDay(), tm.GetHour(), tm.GetMinute(), msg, val);
	}

	FILE*		pf;
	if((pf = fopen(theApp.m_szLogPath, "a+b")) == NULL ) return;
	fwrite(str, str.GetLength(), 1, pf);
	fclose(pf);
	return;
}

BOOL GetProgramDirectory(char* pszDir)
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
		CopyMemory(pszDir, szPath, MAX_PATH);
		sprintf(g_szInstallPath, "%s", szPath);
		
		return TRUE;
	}
	return FALSE;
}

bool CreateAllCodeNameList()
{
	if(!CreateCodeNameList(sc.listAccess, "cAccessGroup")) return false;
	if(!CreateCodeNameList(sc.listOffice, "cOffice")) return false;
	if(!CreateCodeNameList(sc.listPost, "cPost")) return false;
	if(!CreateCodeNameList(sc.listStaff, "cStaff")) return false;
	if(!CreateCodeNameList(sc.listHoliday, "cHoliday")) return false;
	if(!CreateCodeNameList(sc.listAuthority, "cAuthority")) return false;
	if(!CreateCodeNameList(sc.listShift, "wWorkShift", CNTYPE_SHIFT)) return false;
	if(!CreateCodeNameList(sc.listWork, "tWorkType", CNTYPE_WORK)) return false;
	if(!CreateCodeNameList(sc.listMeal, "tMealType")) return false;
	if(!CreateCodeNameList(sc.listMoney, "tMoney", CNTYPE_MONEY)) return false;

	return true;
}

void RemoveAllCodeNameList()
{
	RemoveCodeNameList(sc.listAccess);
	RemoveCodeNameList(sc.listOffice);
	RemoveCodeNameList(sc.listPost);
	RemoveCodeNameList(sc.listStaff);
	RemoveCodeNameList(sc.listHoliday);
	RemoveCodeNameList(sc.listAuthority);
	RemoveCodeNameList(sc.listShift);
	RemoveCodeNameList(sc.listWork);
	RemoveCodeNameList(sc.listMeal);
	RemoveCodeNameList(sc.listMoney);
}

void RemoveCodeNameList(CPtrList& destList)
{
	stCodeName	*pCN;
	while(!destList.IsEmpty())
	{
		pCN = (stCodeName*)destList.RemoveTail();
		if(pCN != NULL)
		{
			if(pCN->pInfo != NULL) free(pCN->pInfo);
			free(pCN);
		}
	}
}

bool CreateCodeNameList(CPtrList& destList, LPCSTR tName, BYTE cnType)
{
	// 코드/이름 을 리스트에 저장하여 필요시 그때그때 사용하자(스피도를 높이기 위해)
	// 매번 추가,수정,삭제시 그때그때 변경하여 최종 리스트 항시 보관하자
	// List 가 비어있지 않으면 먼저 삭제하고 List 만들자
	if(!destList.IsEmpty()) RemoveCodeNameList(destList);

	bool bResult = true;
	BYTE	retVal;
	char	d_code[MAX_CODE_SIZE+1];	long l_code;
	char	d_name[SIZE_NAME+1];	long l_name;
	stCodeName	*pCN;
	long	len;
	long	l_size = 4;

	if(cnType == CNTYPE_SHIFT)
	{
		stShiftData	sd;
		retVal = theApp.udb.dbFetchRead(tName, 83, "order by C_Code",
				"C_Code", COL_CHAR, d_code, sizeof d_code, &l_code,
				"C_Name", COL_VCHAR, d_name, sizeof d_name, &l_name,
				"L_InOutMode", COL_LONG, &sd.InOutMode, l_size, &len,
				"L_RangeTime1", COL_LONG, &sd.RangeTime1, l_size, &len,
				"L_RangeTime2", COL_LONG, &sd.RangeTime2, l_size, &len,
				"L_IgnoreAbsent", COL_LONG, &sd.IgnoreAbsent, l_size, &len,
				"L_MultiRange", COL_LONG, &sd.MultiRange, l_size, &len,
				"L_LateTime", COL_LONG, &sd.LateTime, l_size, &len,
				"L_LackTime", COL_LONG, &sd.LackTime, l_size, &len,
				"L_AutoInTime", COL_LONG, &sd.AutoInTime, l_size, &len,
				"L_AutoOutTime", COL_LONG, &sd.AutoOutTime, l_size, &len,
				"L_Range1TM1", COL_LONG, &sd.Range1tm1, l_size, &len,
				"L_Range1TM2", COL_LONG, &sd.Range1tm2, l_size, &len,
				"L_Range2TM1", COL_LONG, &sd.Range2tm1, l_size, &len,
				"L_Range2TM2", COL_LONG, &sd.Range2tm2, l_size, &len,
				"L_Range3TM1", COL_LONG, &sd.Range3tm1, l_size, &len,
				"L_Range3TM2", COL_LONG, &sd.Range3tm2, l_size, &len,
				"L_Range4TM1", COL_LONG, &sd.Range4tm1, l_size, &len,
				"L_Range4TM2", COL_LONG, &sd.Range4tm2, l_size, &len,
				"L_ExceptExit", COL_LONG, &sd.ExceptExit, l_size, &len,
				"L_ExceptRtnMode", COL_LONG, &sd.ExceptRtnMode, l_size, &len,
				"L_ExceptOut", COL_LONG, &sd.ExceptOut, l_size, &len,
				"L_ExceptInMode", COL_LONG, &sd.ExceptInMode, l_size, &len,
				"L_Except1TM1", COL_LONG, &sd.Except1tm1, l_size, &len,
				"L_Except1TM2", COL_LONG, &sd.Except1tm2, l_size, &len,
				"L_Except2TM1", COL_LONG, &sd.Except2tm1, l_size, &len,
				"L_Except2TM2", COL_LONG, &sd.Except2tm2, l_size, &len,
				"L_Except3TM1", COL_LONG, &sd.Except3tm1, l_size, &len,
				"L_Except3TM2", COL_LONG, &sd.Except3tm2, l_size, &len,
				"L_Except4TM1", COL_LONG, &sd.Except4tm1, l_size, &len,
				"L_Except4TM2", COL_LONG, &sd.Except4tm2, l_size, &len,
				"L_Except5TM1", COL_LONG, &sd.Except5tm1, l_size, &len,
				"L_Except5TM2", COL_LONG, &sd.Except5tm2, l_size, &len,
				"L_SF1Work", COL_LONG, &sd.SF1.Work, l_size, &len,
				"L_SF1Type", COL_LONG, &sd.SF1.Type, l_size, &len,
				"L_SF1Time1", COL_LONG, &sd.SF1.Time1, l_size, &len,
				"L_SF1Time2", COL_LONG, &sd.SF1.Time2, l_size, &len,
				"L_SF1Range", COL_LONG, &sd.SF1.Range, l_size, &len,
				"L_SF1AutoOut", COL_LONG, &sd.SF1.AutoOut, l_size, &len,
				"L_SF1Unit", COL_LONG, &sd.SF1.Unit, l_size, &len,
				"L_SF1Min", COL_LONG, &sd.SF1.Min, l_size, &len,
				"L_SF1Max", COL_LONG, &sd.SF1.Max, l_size, &len,
				"L_SF1Rate", COL_LONG, &sd.SF1.Rate, l_size, &len,
				"L_SF2Work", COL_LONG, &sd.SF2.Work, l_size, &len,
				"L_SF2Type", COL_LONG, &sd.SF2.Type, l_size, &len,
				"L_SF2Time1", COL_LONG, &sd.SF2.Time1, l_size, &len,
				"L_SF2Time2", COL_LONG, &sd.SF2.Time2, l_size, &len,
				"L_SF2Range", COL_LONG, &sd.SF2.Range, l_size, &len,
				"L_SF2AutoOut", COL_LONG, &sd.SF2.AutoOut, l_size, &len,
				"L_SF2Unit", COL_LONG, &sd.SF2.Unit, l_size, &len,
				"L_SF2Min", COL_LONG, &sd.SF2.Min, l_size, &len,
				"L_SF2Max", COL_LONG, &sd.SF2.Max, l_size, &len,
				"L_SF2Rate", COL_LONG, &sd.SF2.Rate, l_size, &len,
				"L_SF3Work", COL_LONG, &sd.SF3.Work, l_size, &len,
				"L_SF3Type", COL_LONG, &sd.SF3.Type, l_size, &len,
				"L_SF3Time1", COL_LONG, &sd.SF3.Time1, l_size, &len,
				"L_SF3Time2", COL_LONG, &sd.SF3.Time2, l_size, &len,
				"L_SF3Range", COL_LONG, &sd.SF3.Range, l_size, &len,
				"L_SF3AutoOut", COL_LONG, &sd.SF3.AutoOut, l_size, &len,
				"L_SF3Unit", COL_LONG, &sd.SF3.Unit, l_size, &len,
				"L_SF3Min", COL_LONG, &sd.SF3.Min, l_size, &len,
				"L_SF3Max", COL_LONG, &sd.SF3.Max, l_size, &len,
				"L_SF3Rate", COL_LONG, &sd.SF3.Rate, l_size, &len,
				"L_SF4Work", COL_LONG, &sd.SF4.Work, l_size, &len,
				"L_SF4Type", COL_LONG, &sd.SF4.Type, l_size, &len,
				"L_SF4Time1", COL_LONG, &sd.SF4.Time1, l_size, &len,
				"L_SF4Time2", COL_LONG, &sd.SF4.Time2, l_size, &len,
				"L_SF4Range", COL_LONG, &sd.SF4.Range, l_size, &len,
				"L_SF4AutoOut", COL_LONG, &sd.SF4.AutoOut, l_size, &len,
				"L_SF4Unit", COL_LONG, &sd.SF4.Unit, l_size, &len,
				"L_SF4Min", COL_LONG, &sd.SF4.Min, l_size, &len,
				"L_SF4Max", COL_LONG, &sd.SF4.Max, l_size, &len,
				"L_SF4Rate", COL_LONG, &sd.SF4.Rate, l_size, &len,
				"L_SF5Work", COL_LONG, &sd.SF5.Work, l_size, &len,
				"L_SF5Type", COL_LONG, &sd.SF5.Type, l_size, &len,
				"L_SF5Time1", COL_LONG, &sd.SF5.Time1, l_size, &len,
				"L_SF5Time2", COL_LONG, &sd.SF5.Time2, l_size, &len,
				"L_SF5Range", COL_LONG, &sd.SF5.Range, l_size, &len,
				"L_SF5AutoOut", COL_LONG, &sd.SF5.AutoOut, l_size, &len,
				"L_SF5Unit", COL_LONG, &sd.SF5.Unit, l_size, &len,
				"L_SF5Min", COL_LONG, &sd.SF5.Min, l_size, &len,
				"L_SF5Max", COL_LONG, &sd.SF5.Max, l_size, &len,
				"L_SF5Rate", COL_LONG, &sd.SF5.Rate, l_size, &len);

		while(retVal == RSP_OK)
		{
			memset(&sd, 0x00, sizeof stShiftData);
			retVal = theApp.udb.dbFetchGet();
			if(retVal == RSP_OK)
			{
				pCN = (stCodeName*)malloc(sizeof stCodeName);
				strcpy(pCN->code, d_code);
				strcpy(pCN->name, d_name);
				pCN->pInfo = (stShiftData*)malloc(sizeof stShiftData);
				memcpy(pCN->pInfo, &sd, sizeof stShiftData);
				destList.AddTail(pCN);
			}
		}
	}
	else if(cnType == CNTYPE_WORK)
	{
		stWorkData	wd;
		retVal = theApp.udb.dbFetchRead(tName, 97, "order by C_Code",
				"C_Code", COL_CHAR, d_code, sizeof d_code, &l_code,
				"C_Name", COL_VCHAR, d_name, sizeof d_name, &l_name,
				"C_BasicDay", COL_CHAR, wd.BasicDay, sizeof wd.BasicDay, &len,
				"L_SpinCount", COL_LONG, &wd.SpinCount, l_size, &len,
				"C_ShiftCode", COL_VCHAR, wd.ShiftCode, sizeof wd.ShiftCode, &len,
				"C_HoliCode", COL_CHAR, wd.HoliCode, sizeof wd.HoliCode, &len,
				"C_HoliShift", COL_CHAR, wd.HoliShift, sizeof wd.HoliShift, &len,
				"L_WT1Unit", COL_LONG, &wd.WT1.Unit, l_size, &len,
				"L_WT1AddTime", COL_LONG, &wd.WT1.AddTime, l_size, &len,
				"L_WT1AddCondi", COL_LONG, &wd.WT1.AddCondi, l_size, &len,
				"L_WT1DelTime", COL_LONG, &wd.WT1.DelTime, l_size, &len,
				"L_WT1DelCondi", COL_LONG, &wd.WT1.DelCondi, l_size, &len,
				"L_WT1Min", COL_LONG, &wd.WT1.Min, l_size, &len,
				"L_WT1Max", COL_LONG, &wd.WT1.Max, l_size, &len,
				"L_WT1Rate", COL_LONG, &wd.WT1.Rate, l_size, &len,
				"L_ST1AddTime", COL_LONG, &wd.ST1.AddTime, l_size, &len,
				"L_ST1AddCondi", COL_LONG, &wd.ST1.AddCondi, l_size, &len,
				"L_ST1DelTime", COL_LONG, &wd.ST1.DelTime, l_size, &len,
				"L_ST1DelCondi", COL_LONG, &wd.ST1.DelCondi, l_size, &len,
				"L_ST1Min", COL_LONG, &wd.ST1.Min, l_size, &len,
				"L_ST1Max", COL_LONG, &wd.ST1.Max, l_size, &len,
				"L_ST1Trans", COL_LONG, &wd.ST1.Trans, l_size, &len,
				"L_WT2Unit", COL_LONG, &wd.WT2.Unit, l_size, &len,
				"L_WT2AddTime", COL_LONG, &wd.WT2.AddTime, l_size, &len,
				"L_WT2AddCondi", COL_LONG, &wd.WT2.AddCondi, l_size, &len,
				"L_WT2DelTime", COL_LONG, &wd.WT2.DelTime, l_size, &len,
				"L_WT2DelCondi", COL_LONG, &wd.WT2.DelCondi, l_size, &len,
				"L_WT2Min", COL_LONG, &wd.WT2.Min, l_size, &len,
				"L_WT2Max", COL_LONG, &wd.WT2.Max, l_size, &len,
				"L_WT2Rate", COL_LONG, &wd.WT2.Rate, l_size, &len,
				"L_ST2AddTime", COL_LONG, &wd.ST2.AddTime, l_size, &len,
				"L_ST2AddCondi", COL_LONG, &wd.ST2.AddCondi, l_size, &len,
				"L_ST2DelTime", COL_LONG, &wd.ST2.DelTime, l_size, &len,
				"L_ST2DelCondi", COL_LONG, &wd.ST2.DelCondi, l_size, &len,
				"L_ST2Min", COL_LONG, &wd.ST2.Min, l_size, &len,
				"L_ST2Max", COL_LONG, &wd.ST2.Max, l_size, &len,
				"L_ST2Trans", COL_LONG, &wd.ST2.Trans, l_size, &len,
				"L_WT3Unit", COL_LONG, &wd.WT3.Unit, l_size, &len,
				"L_WT3AddTime", COL_LONG, &wd.WT3.AddTime, l_size, &len,
				"L_WT3AddCondi", COL_LONG, &wd.WT3.AddCondi, l_size, &len,
				"L_WT3DelTime", COL_LONG, &wd.WT3.DelTime, l_size, &len,
				"L_WT3DelCondi", COL_LONG, &wd.WT3.DelCondi, l_size, &len,
				"L_WT3Min", COL_LONG, &wd.WT3.Min, l_size, &len,
				"L_WT3Max", COL_LONG, &wd.WT3.Max, l_size, &len,
				"L_WT3Rate", COL_LONG, &wd.WT3.Rate, l_size, &len,
				"L_ST3AddTime", COL_LONG, &wd.ST3.AddTime, l_size, &len,
				"L_ST3AddCondi", COL_LONG, &wd.ST3.AddCondi, l_size, &len,
				"L_ST3DelTime", COL_LONG, &wd.ST3.DelTime, l_size, &len,
				"L_ST3DelCondi", COL_LONG, &wd.ST3.DelCondi, l_size, &len,
				"L_ST3Min", COL_LONG, &wd.ST3.Min, l_size, &len,
				"L_ST3Max", COL_LONG, &wd.ST3.Max, l_size, &len,
				"L_ST3Trans", COL_LONG, &wd.ST3.Trans, l_size, &len,
				"L_WT4Unit", COL_LONG, &wd.WT4.Unit, l_size, &len,
				"L_WT4AddTime", COL_LONG, &wd.WT4.AddTime, l_size, &len,
				"L_WT4AddCondi", COL_LONG, &wd.WT4.AddCondi, l_size, &len,
				"L_WT4DelTime", COL_LONG, &wd.WT4.DelTime, l_size, &len,
				"L_WT4DelCondi", COL_LONG, &wd.WT4.DelCondi, l_size, &len,
				"L_WT4Min", COL_LONG, &wd.WT4.Min, l_size, &len,
				"L_WT4Max", COL_LONG, &wd.WT4.Max, l_size, &len,
				"L_WT4Rate", COL_LONG, &wd.WT4.Rate, l_size, &len,
				"L_ST4AddTime", COL_LONG, &wd.ST4.AddTime, l_size, &len,
				"L_ST4AddCondi", COL_LONG, &wd.ST4.AddCondi, l_size, &len,
				"L_ST4DelTime", COL_LONG, &wd.ST4.DelTime, l_size, &len,
				"L_ST4DelCondi", COL_LONG, &wd.ST4.DelCondi, l_size, &len,
				"L_ST4Min", COL_LONG, &wd.ST4.Min, l_size, &len,
				"L_ST4Max", COL_LONG, &wd.ST4.Max, l_size, &len,
				"L_ST4Trans", COL_LONG, &wd.ST4.Trans, l_size, &len,
				"L_WT5Unit", COL_LONG, &wd.WT5.Unit, l_size, &len,
				"L_WT5AddTime", COL_LONG, &wd.WT5.AddTime, l_size, &len,
				"L_WT5AddCondi", COL_LONG, &wd.WT5.AddCondi, l_size, &len,
				"L_WT5DelTime", COL_LONG, &wd.WT5.DelTime, l_size, &len,
				"L_WT5DelCondi", COL_LONG, &wd.WT5.DelCondi, l_size, &len,
				"L_WT5Min", COL_LONG, &wd.WT5.Min, l_size, &len,
				"L_WT5Max", COL_LONG, &wd.WT5.Max, l_size, &len,
				"L_WT5Rate", COL_LONG, &wd.WT5.Rate, l_size, &len,
				"L_ST5AddTime", COL_LONG, &wd.ST5.AddTime, l_size, &len,
				"L_ST5AddCondi", COL_LONG, &wd.ST5.AddCondi, l_size, &len,
				"L_ST5DelTime", COL_LONG, &wd.ST5.DelTime, l_size, &len,
				"L_ST5DelCondi", COL_LONG, &wd.ST5.DelCondi, l_size, &len,
				"L_ST5Min", COL_LONG, &wd.ST5.Min, l_size, &len,
				"L_ST5Max", COL_LONG, &wd.ST5.Max, l_size, &len,
				"L_ST5Trans", COL_LONG, &wd.ST5.Trans, l_size, &len,
				"L_WT6Unit", COL_LONG, &wd.WT6.Unit, l_size, &len,
				"L_WT6AddTime", COL_LONG, &wd.WT6.AddTime, l_size, &len,
				"L_WT6AddCondi", COL_LONG, &wd.WT6.AddCondi, l_size, &len,
				"L_WT6DelTime", COL_LONG, &wd.WT6.DelTime, l_size, &len,
				"L_WT6DelCondi", COL_LONG, &wd.WT6.DelCondi, l_size, &len,
				"L_WT6Min", COL_LONG, &wd.WT6.Min, l_size, &len,
				"L_WT6Max", COL_LONG, &wd.WT6.Max, l_size, &len,
				"L_WT6Rate", COL_LONG, &wd.WT6.Rate, l_size, &len,
				"L_ST6AddTime", COL_LONG, &wd.ST6.AddTime, l_size, &len,
				"L_ST6AddCondi", COL_LONG, &wd.ST6.AddCondi, l_size, &len,
				"L_ST6DelTime", COL_LONG, &wd.ST6.DelTime, l_size, &len,
				"L_ST6DelCondi", COL_LONG, &wd.ST6.DelCondi, l_size, &len,
				"L_ST6Min", COL_LONG, &wd.ST6.Min, l_size, &len,
				"L_ST6Max", COL_LONG, &wd.ST6.Max, l_size, &len,
				"L_ST6Trans", COL_LONG, &wd.ST6.Trans, l_size, &len);
		while(retVal == RSP_OK)
		{
			memset(&wd, 0x00, sizeof stWorkData);
			retVal = theApp.udb.dbFetchGet();
			if(retVal == RSP_OK)
			{
				pCN = (stCodeName*)malloc(sizeof stCodeName);
				strcpy(pCN->code, d_code);
				strcpy(pCN->name, d_name);
				pCN->pInfo = (stWorkData*)malloc(sizeof stWorkData);
				memcpy(pCN->pInfo, &wd, sizeof stWorkData);
				destList.AddTail(pCN);
			}
		}
	}
	else if(cnType == CNTYPE_MONEY)
	{
		stMoneyInfo		mi;
		retVal = theApp.udb.dbFetchRead(tName, 9, "order by C_Code",
				"C_Code", COL_CHAR, d_code, sizeof d_code, &l_code,
				"C_Name", COL_VCHAR, d_name, sizeof d_name, &l_name,
				"L_PayUnit", COL_LONG, &mi.payunit, l_size, &len,
				"D_WT1Money", COL_DOUBLE, &mi.wt1, sizeof(double), &len,
				"D_WT2Money", COL_DOUBLE, &mi.wt2, sizeof(double), &len,
				"D_WT3Money", COL_DOUBLE, &mi.wt3, sizeof(double), &len,
				"D_WT4Money", COL_DOUBLE, &mi.wt4, sizeof(double), &len,
				"D_WT5Money", COL_DOUBLE, &mi.wt5, sizeof(double), &len,
				"D_WT6Money", COL_DOUBLE, &mi.wt6, sizeof(double), &len);
		while(retVal == RSP_OK)
		{
			memset(&mi, 0x00, sizeof stMoneyInfo);
			retVal = theApp.udb.dbFetchGet();
			if(retVal == RSP_OK)
			{
				pCN = (stCodeName*)malloc(sizeof stCodeName);
				strcpy(pCN->code, d_code);
				strcpy(pCN->name, d_name);
				pCN->pInfo = (stMoneyInfo*)malloc(sizeof stMoneyInfo);
				memcpy(pCN->pInfo, &mi, sizeof stMoneyInfo);
				destList.AddTail(pCN);
			}
		}
	}
	else // 기본적인 Code Name 얻기
	{
		retVal = theApp.udb.dbFetchRead(tName, 2, "order by C_Code",
						"C_Code", COL_CHAR, d_code, sizeof d_code, &l_code,
						"C_Name", COL_VCHAR, d_name, sizeof d_name, &l_name);
		while(retVal == RSP_OK)
		{
			retVal = theApp.udb.dbFetchGet();
			if(retVal == RSP_OK)
			{
				pCN = (stCodeName*)malloc(sizeof stCodeName);
				strcpy(pCN->code, d_code);
				strcpy(pCN->name, d_name);
				pCN->pInfo = NULL;
				destList.AddTail(pCN);
			}
		}
	}

	if(retVal == RSP_ERROR)
	{
		CString	str;
		str.Format("[FR:%s] Fail to get Code Name List.!!!", tName);
		message_output(theApp.udb.ErrorString(str));
		bResult = false;
	}
	theApp.udb.dbFetchEnd();
	return bResult;
}

bool CreateEmployeList(CPtrList& lstEmp)
{
	if(!lstEmp.IsEmpty()) RemoveEmployeList(lstEmp);

	bool bResult = true;
	
	// 사원 한명씩 정보 읽어 리스트 구성함.
	stEmployeInfo	ei, *pei;
	long	len;
	BYTE retVal = theApp.udb.dbFetchRead("tUser a, tEmploye b", 10, "where a.L_ID = b.L_UID",
					"a.L_ID", COL_LONG, &ei.uid, sizeof ei.uid, &len,
					"a.C_Name", COL_VCHAR, ei.name, sizeof ei.name, &len,
					"a.C_Unique", COL_VCHAR, ei.unique, sizeof ei.unique, &len,
					"b.C_IncludeDate", COL_CHAR, ei.dInclude, sizeof ei.dInclude, &len,
					"b.C_RetiredDate", COL_CHAR, ei.dRetired, sizeof ei.dRetired, &len,
					"b.C_Office", COL_CHAR, ei.cOffice, sizeof ei.cOffice, &len,
					"b.C_Post", COL_CHAR, ei.cPost, sizeof ei.cPost, &len,
					"b.C_Staff", COL_CHAR, ei.cStaff, sizeof ei.cStaff, &len,
					"b.C_Work", COL_CHAR, ei.cWork, sizeof ei.cWork, &len,
					"b.C_Money", COL_CHAR, ei.cMoney, sizeof ei.cMoney, &len);
	while(retVal == RSP_OK)
	{
		memset(&ei, 0x00, sizeof stEmployeInfo);
		retVal = theApp.udb.dbFetchGet();
		if(retVal == RSP_OK)
		{
			// 입사일, 퇴사일 조정
			if(strlen(ei.dInclude) < 8) strcpy(ei.dInclude, "20010101");
			if(strlen(ei.dRetired) < 8) strcpy(ei.dRetired, "90090909");
			
			// 기타 정보 얻음
			stCodeName *pCN;
			pCN = FindCodeNameWithCode(sc.listOffice, ei.cOffice);
			if(pCN != NULL) strcpy(ei.nOffice, pCN->name); // Office Name
			pCN = FindCodeNameWithCode(sc.listPost, ei.cPost);
			if(pCN != NULL) strcpy(ei.nPost, pCN->name); // Post Name
			pCN = FindCodeNameWithCode(sc.listStaff, ei.cStaff);
			if(pCN != NULL) strcpy(ei.nStaff, pCN->name); // Post Name

			// 사원 리스트에 저장
			pei = (stEmployeInfo*)malloc(sizeof(stEmployeInfo));
			memcpy(pei, &ei, sizeof(stEmployeInfo));
			lstEmp.AddTail(pei);
		}
	}
	if(retVal == RSP_ERROR)
	{
		message_output(theApp.udb.ErrorString("[R:tUser,tEmploye] Fail to get Employe List.!!!"));
		bResult = false;
	}
	theApp.udb.dbFetchEnd();

	return bResult;
}

void RemoveEmployeList(CPtrList& lstEmploye)
{
	stEmployeInfo* pei;
	while(!lstEmploye.IsEmpty())
	{
		pei = (stEmployeInfo*)lstEmploye.RemoveTail();
		if(pei != NULL) free (pei);
	}
}

void ParsingReq(CClientSocket* pCllientSocket, TCHAR *buf)
{
	char szError[1024] = {0,};

	BINSTR bsData;
	BINSTR bsOutData, bsInData, bsOutBase64; ZeroMemory((void*)&bsOutBase64, sizeof(BINSTR));
	void *pClientCtx = NULL;	

	ReqMsg reqMsg;	
	char reqDate[9] = {0,};
	char chTmp[9] = {0,};
	int count=0;
	int nRv = GPKI_OK;
	int msg_len = 0;
	int size = 0;
	char *pSendBuff = NULL;
	int iSendDataTotalLen = 0;

	memcpy(&reqMsg, buf, sizeof(ReqMsg));
	ZeroMemory(reqDate, sizeof(reqDate));
	if(reqMsg.bsn_se[0] == 'A')
	{		
		message_output("Begin Parsing");
		
		AckMsgBody *pAckMsgBody = new AckMsgBody[LENGTH_MAX_ACKMSGBODY];	
		ZeroMemory(pAckMsgBody, sizeof(AckMsgBody) * LENGTH_MAX_ACKMSGBODY);
		
		memcpy(reqDate, reqMsg.inq_ymd, LENGTH_INQYMD);
		if((count = ProcessOvertime(pAckMsgBody, reqDate)) >= 0)
		{
			//성공

			GPKI_BINSTR_Create(&bsData);
			GPKI_BINSTR_Create(&bsOutData);
			GPKI_BINSTR_Create(&bsInData);
			GPKI_BINSTR_Create(&bsOutBase64);
			
			pClientCtx = NULL;	

			//API초기화
			nRv = GPKI_API_Init(&pClientCtx, (char*)WORK_DIR);
			if(nRv != GPKI_OK)
			{
				sprintf(szError, "ErrCode = %d\n", nRv);
				message_output(szError);
				goto GPKI_FREE_MEM;
			}

			//인증서 가져오기
			nRv = GPKI_LDAP_GetAnyDataByURL(pClientCtx, "userCertificate;binary", URL_GPKI_ROOT_CERT, &bsData);
			if(nRv != GPKI_OK)
			{
				sprintf(szError, "ErrCode = %d\n", nRv);
				message_output(szError);
				goto GPKI_FREE_MEM;
			}	

			PublicHeader ph;
			memcpy(&ph, &reqMsg.ph, sizeof(PublicHeader));
			//메시지 총길이
			msg_len = sizeof(AckMsgBody) * count + sizeof(PublicHeader);			

			//성공실패 코드
			memcpy(&ph.res_code, "200", LENGTH_RESCODE);
			//초과 근무 갯수
			sprintf(chTmp, "%08d", count);
			memcpy(&ph.res_cnt, chTmp, LENGTH_RESCNT);			

			//memcpy(pSendBuff+sizeof(PublicHeader), &pAckMsgBody[0], sizeof(AckMsgBody) * count);			
			//	WriteDebugLog(pSendBuff);	
			size = sizeof(AckMsgBody) * count;

			//암호화 데이터 BINSTR형태로 만들기
			nRv = GPKI_BINSTR_SetData((UCHAR*)pAckMsgBody, size, &bsInData);		
			if(nRv != 0)
			{
				sprintf(szError, "GPKI_BINSTR_SetData Error Code = %d", nRv);
				message_output(szError);
			}
			//암호화 하기
			nRv = GPKI_CMS_MakeEnvelopedData(pClientCtx, &bsData, &bsInData, SYM_ALG_NEAT_CBC, &bsOutData);
			if(nRv != 0)
			{
				sprintf(szError, "GPKI_CMS_MakeEnvelopedData Error Code = %d", nRv);
				message_output(szError);
			}
			//암호화된 데이터 BASE64형태로 변환하기ㅣ
			nRv = GPKI_BASE64_Encode(pClientCtx, &bsOutData, &bsOutBase64);			
			if(nRv != 0)
			{
				sprintf(szError, "GPKI_BASE64_Encode Error Code = %d", nRv);
				message_output(szError);
			}

			//헤더에 파일 전체 사이즈 정의
			iSendDataTotalLen = bsOutBase64.nLen + LENGTH_PUBLICHEADER;
			
			sprintf(chTmp, "%08d", iSendDataTotalLen);
			memcpy(&ph.msg_length, chTmp, LENGTH_MSG);

			pSendBuff = new char[iSendDataTotalLen+1];				
			ZeroMemory(pSendBuff, sizeof(BYTE) * iSendDataTotalLen + 1);				
			
			//완성된 헤더 보낼 버퍼에 담기
			memcpy(pSendBuff, &ph, LENGTH_PUBLICHEADER);			

			//완성된 바디 버퍼에 담기
			memcpy(pSendBuff + LENGTH_PUBLICHEADER, bsOutBase64.pData, bsOutBase64.nLen);			

			//완성된 Data전송
			pCllientSocket->Send((BYTE*)pSendBuff, iSendDataTotalLen);						
			
			//메모리해제
			delete pSendBuff;
			pSendBuff = NULL;			

GPKI_FREE_MEM:

			//메모리해제			
			GPKI_BINSTR_Delete(&bsData);
			GPKI_BINSTR_Delete(&bsOutData);
			GPKI_BINSTR_Delete(&bsInData);
			GPKI_BINSTR_Delete(&bsOutBase64);			

			//API종료

			GPKI_API_Finish(&pClientCtx);

		}
		else
		{
			//실패
			PublicHeader ph;
			memcpy(&ph, &reqMsg.ph, sizeof(PublicHeader));			

			sprintf(chTmp, "%08d", 100);
			memcpy(&ph.msg_length, chTmp, LENGTH_MSG);

			//성공실패 코드
			memcpy(&ph.res_code, "200", LENGTH_RESCODE);
			//초과 근무 갯수
			count = 0;
			sprintf(chTmp, "%08d", count);
			memcpy(&ph.res_cnt, chTmp, LENGTH_RESCNT);

			pCllientSocket->Send((BYTE*)&ph, LENGTH_PUBLICHEADER);

			message_output("ERROR Find File ProcessOvertime");						
		}

		delete pAckMsgBody;
		pAckMsgBody = NULL;

		message_output("End Parsing");

	}
	else if(reqMsg.bsn_se[0] == 'B') 
	{
		ProcessEmergency();
	}
	else
	{
		//error
	}
}

int ProcessOvertime(AckMsgBody *pAckMsgBody, char *reqDate)
{
	int count = 0;
	BYTE	retVal = RSP_ERROR;

	CString str;
	
	char inTime[5] = {0,};
	char outTime[5] = {0,};
	char d_unique[SIZE_UNIQUEID+1] = {0,};
	char regno[10] = {0,};
	char d_workDate[SIZE_DATEONLY+1] = {0,};
	long d_intime = 0;
	long d_outtime = 0;
	long d_wt1time = 0;
	long d_wt2time = 0;
	long d_wt3time = 0;
	long d_wt4time = 0;
	long d_wt5time = 0;
	long d_wt6time = 0;
	long nTime = 0;
	long len = 0;

	message_output("Begin ProcessOvertime()");

	str.Format("WHERE C_WorkDate = '%s' and l_complete = 1 ", reqDate);

	retVal = theApp.udb.dbFetchRead("wWorkResult", 10, str,
					"C_Unique", COL_VCHAR, d_unique, sizeof(d_unique), &len,
					"C_WorkDate", COL_CHAR, d_workDate, sizeof(d_workDate), &len,
					"L_InTime", COL_LONG, &d_intime, sizeof(LONG), &len,		// 출근시간
					"L_OutTime", COL_LONG, &d_outtime, sizeof(LONG), &len,		// 퇴근시간
					"L_WT1Time", COL_LONG, &d_wt1time, sizeof(LONG), &len,		// 기본근무
					"L_WT2Time", COL_LONG, &d_wt2time, sizeof(LONG), &len,		// 조기근무
					"L_WT3Time", COL_LONG, &d_wt3time, sizeof(LONG), &len,		// 연장근무
					"L_WT4Time", COL_LONG, &d_wt4time, sizeof(LONG), &len,		// 야간근무
					"L_WT5Time", COL_LONG, &d_wt5time, sizeof(LONG), &len,		// 휴일근무
					"L_WT6Time", COL_LONG, &d_wt6time, sizeof(LONG), &len		// 초과근무
					);

	while (retVal == RSP_OK)
	{

		ZeroMemory(inTime, sizeof(inTime));
		ZeroMemory(outTime, sizeof(outTime));

		retVal = theApp.udb.dbFetchGet();
		if (retVal == RSP_OK)
		{

			nTime = 0;

			ConvHHMMfromMinute2(inTime, d_intime);
			ConvHHMMfromMinute2(outTime, d_outtime);

			if (strlen(inTime) == 0 && strlen(outTime) == 0)   
				continue;
			
			sprintf(pAckMsgBody[count].usr_sid, "%.13s", d_unique);
			pAckMsgBody[count].delimiter1 = ';';

			sprintf(pAckMsgBody[count].exce_work_ymd, "%.8s", d_workDate);
			pAckMsgBody[count].delimiter2 = ';';

			sprintf(pAckMsgBody[count].work_st_tm,"%.4s", inTime);
			pAckMsgBody[count].delimiter3 = ';';

			sprintf(pAckMsgBody[count].work_end_tm, "%.4s", outTime);
			pAckMsgBody[count].delimiter4 = ';';

			pAckMsgBody[count].delimiter5 = ';';

			
			nTime = d_wt2time + d_wt3time + d_wt4time + d_wt6time;
			sprintf(pAckMsgBody[count].exec_work_pd, "%04d", nTime);
			pAckMsgBody[count].delimiter6 = ';';

			nTime -= 60; // 공제시간 60분
			if (nTime <0)
			{
				nTime = 0;
			}
			if (nTime > 240 )
			{
				nTime = 240;  // 4시간 이상이면 4시간.
			}
			sprintf(pAckMsgBody[count].sd_pd, "%04d", nTime);
			pAckMsgBody[count].delimiter7 = ';';
			
			message_output((LPCSTR)&pAckMsgBody[count]);
			
			count++;
		}
	}
	theApp.udb.dbFetchEnd();

	message_output("End ProcessOvertime()");

	if(count  >= 0)
	{
		//성공
		return count;
	}
	else
	{
		//실패
		return -1;
	}
}

void ProcessEmergency()
{

}

void message_output(LPCSTR msg)
{
	SYSTEMTIME st;
	GetLocalTime(&st);

	char oneLine[4096];
	long lenLine = sprintf(oneLine, "%04d-%02d-%02d %02d:%02d:%02d %s\r\n", st.wYear, st.wMonth, st.wDay, st.wHour, st.wMinute, st.wSecond, msg);

	message_thread(oneLine, lenLine);
}
// 일단 메세지 출력 List에 출력할 내용 등록함 ==> Thread에서 하나씩 출력하고 리스트에서 삭제함.
void message_thread(LPCSTR oneLine, long lenLine)
{
	char *pBuff = (char*)malloc(lenLine + 1);
	if(pBuff)
	{
		strcpy(pBuff, oneLine);
		
		EnterCriticalSection(&g_csMsgOut);
		g_lstMsgOut.AddTail(pBuff);
		LeaveCriticalSection(&g_csMsgOut);
		SetEvent(g_hEventMsgOut);
	}
	else
	{
		message_write("Fail Memory allocation for thread message.!!!");
	}
}
// 직접 파일에 메지지 출력함.(Thead를 거치지 않고 직접 File에 Write함. 가능하면 message_output펑션 사용권함)
void message_write(LPCSTR msg)
{
	SYSTEMTIME st;
	GetLocalTime(&st);
	char		sline[4096];
	long len = sprintf(sline, "%04d-%02d-%02d %02d:%02d:%02d %s\r\n", st.wYear, st.wMonth, st.wDay, st.wHour, st.wMinute, st.wSecond, msg);

	CString strDir;
	if(strlen(g_szInstallPath) > 0)
	{
		strDir.Format("%sLog\\UWorkServer_Log_%.10s.txt", g_szInstallPath, sline);
	}
	else
	{
		strDir.Format("C:\\UWorkServer_Log_%.10s.txt", sline);
	}

	FILE *		fplog;
	if((fplog = fopen( strDir, "a+b")) == NULL ) return;
	fwrite(sline, len, 1, fplog);
	fclose( fplog );
}


// 날짜 구분 없이 시간만 (익일 + 24)
CString ConvHHMMfromMinute2(long tm)
{
	CString	str;
	str.GetBuffer(10);
	ConvHHMMfromMinute2(str.GetBuffer(0), tm);
	return str;
}

bool ConvHHMMfromMinute2(char *str, long tm)
{
	char	date;
	if(tm < 0 || tm >= 4320)
	{
		sprintf(str, "");
		return false;
	}

	if(tm < 1440)
	{
		date = '-';
	}
	else if(tm < 2880)
	{
		date = ' ';
		tm = tm - 1440;
	}
	else
	{
		date = '+';
		tm = tm - 2880;
	}
	long	hh = tm / 60;
	if (date == '+')
	{
		hh += 24;
	}
	long	mm = tm % 60;
	sprintf(str, "%02d%02d", hh, mm);
	return true;
}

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

void WatchDog_Check()
{
	SYSTEMTIME	st;
	GetLocalTime(&st);
	
	CString str;
	str.Format("%04d-%02d-%02d %02d:%02d:%02d", st.wYear, st.wMonth, st.wDay, st.wHour, st.wMinute, st.wSecond);
	
	theApp.WriteProfileString("UWORK_WATCHDOG", "WatchDog_MainFrame", str);
}

void WatchDog_Enable(bool fEnable)
{
	if(fEnable) // 사용함
	{
		theApp.WriteProfileString("UWORK_WATCHDOG", "WatchDog_Enable", "T");
	}
	else // 사용안함
	{
		theApp.WriteProfileString("UWORK_WATCHDOG", "WatchDog_Enable", "F");
	}
}