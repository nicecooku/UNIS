#include "stdafx.h"
#include "RNativeLib.h"
#include "DBFunc.h"
#include "globalFunc.h"
#include <ODBCINST.h>

extern System_Config	sc;

bool CreateAllCodeNameList()
{
	// 관리자 관리권한 제한 적용
	if(!CreateCodeNameList(sc.listHoliday, "cHoliday")) return false;
	if(sc.bUnisWork)
	{
		if(!CreateCodeNameList(sc.listShift, "wWorkShift", CNTYPE_SHIFT)) return false;
		if(!CreateCodeNameList(sc.listWork, "tWorkType", CNTYPE_WORK)) return false;
		if(!CreateCodeNameList(sc.listMoney, "tMoney", CNTYPE_MONEY)) return false;
	}
	else
	{
		if(!CreateCodeNameList(sc.listWork, "tWorkType")) return false;
		if(!CreateCodeNameList(sc.listMoney, "tMoney")) return false;
	}

	// 요일 정보 셋팅
	/*
	sc.yoil[0] = theApp.multiLang->GetTextItem(TDC_DAYOFWEEK0);
	sc.yoil[1] = theApp.multiLang->GetTextItem(TDC_DAYOFWEEK1);
	sc.yoil[2] = theApp.multiLang->GetTextItem(TDC_DAYOFWEEK2);
	sc.yoil[3] = theApp.multiLang->GetTextItem(TDC_DAYOFWEEK3);
	sc.yoil[4] = theApp.multiLang->GetTextItem(TDC_DAYOFWEEK4);
	sc.yoil[5] = theApp.multiLang->GetTextItem(TDC_DAYOFWEEK5);
	sc.yoil[6] = theApp.multiLang->GetTextItem(TDC_DAYOFWEEK6);
	*/
	return true;
}

void RemoveAllCodeNameList()
{
//	RemoveCodeNameList(sc.listAccess);
//	RemoveCodeNameList(sc.listOffice);
//	RemoveCodeNameList(sc.listPost);
//	RemoveCodeNameList(sc.listStaff);
	RemoveCodeNameList(sc.listHoliday);
//	RemoveCodeNameList(sc.listAuthority);
	RemoveCodeNameList(sc.listShift);
	RemoveCodeNameList(sc.listWork);
//	RemoveCodeNameList(sc.listMeal);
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

	// 생성전에는 항상 모든 기록 삭제후 저장함 ===> kks
	RemoveCodeNameList(destList);

	bool bResult = true;
	BYTE	retVal;
	char	d_code[MAX_CODE_SIZE+1];	long l_code;
	char	d_name[SIZE_NAME+1];		long l_name;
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
		theApp.udb.ErrorMessage(str);
		bResult = false;
	}
	theApp.udb.dbFetchEnd();
	return bResult;
}

