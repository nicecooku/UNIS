#include "stdafx.h"
#include "RNativeLib.h"
#include "RNativeAPI.h"

extern System_Config	sc;

UINT RNativeAPI RNativeAPI_SetCallbackFunc(
								IN RNativeAPI_CALLBACK_SOCKET_SEND lpCallbackSend,
								IN RNativeAPI_CALLBACK_VIEW_REQUEST CallbackViewRequest,
								IN RNativeAPI_CALLBACK_NOTIFY CallbackNotify)
{
	//AfxMessageBox("RNativeAPI_Initialize");
	theApp.m_pCallbackSend = lpCallbackSend;
	theApp.m_pCallbackViewRequest = CallbackViewRequest;
	theApp.m_pCallbackNotify = CallbackNotify;
	
	return TRUE;
}
UINT RNativeAPI RNativeAPI_SetSystemConfig(IN BYTE* pData, IN int DataLen)
{
	//theApp.uwp.psc = sc;
	memcpy(theApp.uwp.psc, pData, DataLen);
	return 0;
}

UINT RNativeAPI RNativeAPI_UDBConnect(IN LPCSTR pOdbcName, IN LPCSTR pLogonID, IN LPCSTR pLogonPW)
{
	BOOL bResult = theApp.UDBConnect(pOdbcName, pLogonID, pLogonPW);
	
	return bResult;
}

UINT RNativeAPI RNativeAPI_UDBDisconnect()
{
	return theApp.UDBDisconnect();
}

UINT RNativeAPI RNativeAPI_SetProcResultEnv(IN LPCSTR Period1, IN LPCSTR Period2)
{
	BOOL bResult = theApp.uwp.SetProcResultEnv(&theApp.udb, theApp.uwp.psc, Period1, Period2);

	return bResult;
}

UINT RNativeAPI RNativeAPI_ProcResultOneEmployee(IN BYTE* pEmpInfo, IN BOOL fIgnore)
{
	stEmployeInfo EmpInfo; memset(&EmpInfo, 0, sizeof(stEmployeInfo));
	memcpy(&EmpInfo, pEmpInfo, sizeof(stEmployeInfo));

	bool bResult = theApp.uwp.ProcResultOneEmploye(&EmpInfo, fIgnore);

	return bResult;
}

UINT RNativeAPI RNativeAPI_ProcSummaryOneEmployee(IN BYTE* pEmpInfo, IN LPCSTR sumDate, IN BOOL fIgnore)
{
	stEmployeInfo EmpInfo; memset(&EmpInfo, 0, sizeof(stEmployeInfo));
	memcpy(&EmpInfo, pEmpInfo, sizeof(stEmployeInfo));
	
	bool bResult = theApp.uwp.ProcSummaryOneEmploye(&EmpInfo, sumDate, fIgnore);
	
	return bResult;
}

UINT RNativeAPI RNativeAPI_ProcWorkTimeForModify(IN BYTE* pEmpInfo, IN LPCSTR strDate, IN long inTime, IN BOOL fIgnore)
{
	stEmployeInfo EmpInfo; memset(&EmpInfo, 0, sizeof(stEmployeInfo));
	memcpy(&EmpInfo, pEmpInfo, sizeof(stEmployeInfo));
	
	bool bResult = theApp.uwp.ProcWorkTimeForModify(&EmpInfo, strDate, inTime, fIgnore);
	
	return bResult;
}

UINT RNativeAPI RNativeAPI_EncrytoString(char* pDest, IN LPCSTR pSour)
{
	EncrytoString(pDest, pSour);
	return 0;
}	


UINT RNativeAPI RNativeAPI_DecrytoString(char* pDest, IN LPCSTR pSour)
{
	DecrytoString(pDest, pSour);
	return 0;
}	

UINT RNativeAPI RNativeAPI_SeedEncrypt(BYTE* pDest)
{		
	SeedEncrypt(pDest, theApp.pdwRoundKey);
	return 0;
}		

UINT RNativeAPI RNativeAPI_SeedDecrypt(byte* pDest)
{
	SeedDecrypt(pDest, theApp.pdwRoundKey);
	return 0;
}	
	
UINT RNativeAPI RNativeAPI_CreateAllCodeNameList()
{
	return CreateAllCodeNameList();
}

void RNativeAPI RNativeAPI_RemoveAllCodeNameList()
{
	RemoveAllCodeNameList();
}

UINT RNativeAPI RNativeAPI_CreateCodeNameList(IN LPCSTR tName, IN BYTE cnType)
{
	BOOL bResult = FALSE;
	switch(cnType)
	{
		case CNTYPE_SHIFT:
			bResult = CreateCodeNameList(sc.listShift, tName, cnType); break;
		case CNTYPE_WORK:
			bResult = CreateCodeNameList(sc.listWork, tName, cnType); break;
		case CNTYPE_MONEY:
			bResult = CreateCodeNameList(sc.listMoney, tName, cnType); break;
	}

	return bResult;
	
}
void RNativeAPI RNativeAPI_RemoveCodeNameList(IN BYTE cnType)
{
	switch(cnType)
	{
		case CNTYPE_SHIFT:
			RemoveCodeNameList(sc.listShift); break;
		case CNTYPE_WORK:
			RemoveCodeNameList(sc.listWork); break;
		case CNTYPE_MONEY:
			RemoveCodeNameList(sc.listMoney); break;
	}
}