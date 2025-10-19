// ExternalControl_Paxton.cpp: implementation of the CExternalControl_Paxton class.
//
//////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "aceaccess.h"
#include "ExternalControl_Paxton.h"

#ifdef _DEBUG
#undef THIS_FILE
static char THIS_FILE[]=__FILE__;
#define new DEBUG_NEW
#endif

#import "PaxtonInterlock.tlb" no_namespace named_guids

//////////////////////////////////////////////////////////////////////
// Construction/Destruction
//////////////////////////////////////////////////////////////////////

CExternalControl_Paxton::CExternalControl_Paxton()
{
	m_OEMInterlock=NULL;
	m_hr=S_FALSE;
	CoInitialize(NULL);
}

CExternalControl_Paxton::~CExternalControl_Paxton()
{
	Destroy();
}

int CExternalControl_Paxton::SampleTest(int i, int j)
{
	HRESULT hr1;
	CoInitialize(NULL);
	IOEMInterlock * oemInterlock=NULL;
	
	hr1 = CoCreateInstance(IID_IOEMInterlock,
		NULL, CLSCTX_INPROC_SERVER, IID__OEMInterlock, reinterpret_cast<void**>(&oemInterlock));
	
	if(S_OK==hr1)
	{
		//printf("The COM library was initialized successfully on this thread. \n");
	}
	else if(REGDB_E_CLASSNOTREG==hr1)
	{ 
		//printf("REGDB_E_CLASSNOTREG");		
		//system("d:\\windows\\microsoft.net\\framework\\v2.0.50727\\regasm PaxtonInterlock.dll");
		system("c:\\windows\\system32\\PaxtonInterlock.dll");
		
		hr1 = CoCreateInstance(CLSID_OEMInterlock,
			NULL, CLSCTX_INPROC_SERVER, IID_IOEMInterlock, reinterpret_cast<void**>(&oemInterlock));
		
	}
	else if(CLASS_E_NOAGGREGATION==hr1)
	{
		//printf("CLASS_E_NOAGGREGATION");
	}
	else if(E_NOINTERFACE==hr1)
	{ 
		//printf("E_NOINTERFACE");
	}
	else if(E_POINTER==hr1)
	{
		//printf("E_POINTER");
	}	
	if(S_FALSE)
	{
		//printf("The COM library is already initialized on this thread.");		
	}
	if (FAILED(hr1))
	{
		//printf("Couldn't create the instance!... 0x%x\n", hr1);
	}
	else
	{	
		long nSum;
		nSum=	oemInterlock->SampleTest(1, 2);				
		//printf("Returned from function.\n");
		
		oemInterlock->Release();
		oemInterlock = NULL;
	}	
	// Be a good citizen and clean up COM:
	CoUninitialize();
	
	return 0;
}

bool CExternalControl_Paxton::Initialize(CString remotingHost, long remotingPort)
{	
	if(S_OK!=m_hr)
		//m_hr = CoCreateInstance(IID_IOEMInterlock, NULL, CLSCTX_INPROC_SERVER, IID__OEMInterlock, reinterpret_cast<void**>(&m_OEMInterlock));
		m_hr = CoCreateInstance(CLSID_OEMInterlock,	NULL, CLSCTX_INPROC_SERVER, IID_IOEMInterlock, reinterpret_cast<void**>(&m_OEMInterlock));

	if(S_OK==m_hr)
	{
		int i=0;
		//printf("The COM library was initialized successfully on this thread. \n");
	}
	else if(REGDB_E_CLASSNOTREG==m_hr)
	{ 
		//printf("REGDB_E_CLASSNOTREG");		
		char regComCmd[MAX_PATH];
		GetSystemDirectory(regComCmd, sizeof(regComCmd));
		sprintf(&regComCmd[11], "microsoft.net\\framework\\v2.0.50727\\regasm PaxtonInterlock.dll");

// 		system("d:\\windows\\microsoft.net\\framework\\v2.0.50727\\regasm PaxtonInterlock.dll");
		system(regComCmd);

		
		m_hr = CoCreateInstance(CLSID_OEMInterlock,	NULL, CLSCTX_INPROC_SERVER, IID_IOEMInterlock, reinterpret_cast<void**>(&m_OEMInterlock));
		
	}
	else if(CLASS_E_NOAGGREGATION==m_hr)
	{		
		//printf("CLASS_E_NOAGGREGATION");
	}
	else if(E_NOINTERFACE==m_hr)
	{
		//printf("E_NOINTERFACE");
	}
	else if(E_POINTER==m_hr)
	{int i=0;
		//printf("E_POINTER");
	}
	
	if(S_FALSE)
	{int i=0;
		//printf("The COM library is already initialized on this thread.");
		
	}
	if (FAILED(m_hr))
	{int i=0;
		//printf("Couldn't create the instance!... 0x%x\n", m_hr);
	}
	else
	{	
		if(m_OEMInterlock->Initialize( (LPCTSTR)remotingHost, remotingPort)!=0)
			return true;				
		else
			return false;
		
		//printf("Returned from function.\n");
		
	}	
	return 0;
}

bool CExternalControl_Paxton::AuthenticateUser(CString userName, CString password)
{
	if(S_OK==m_hr)
	{		
		if(m_OEMInterlock->AuthenticateUser( (LPCTSTR)userName,  (LPCTSTR)password))
			return true;				
		else
			return false;		
	}
	
	return 0;
}

UserInfo* CExternalControl_Paxton::GetUsers(long* count)
{	
	if(S_OK==m_hr)
	{
		UserInfo HUGEP *pUsers;		
		long nGetcount=0;
		SAFEARRAY * pSA;
		pSA=m_OEMInterlock->GetUsers(&nGetcount);
// 		SafeArrayAccessData(m_OEMInterlock->GetUsers(&nGetcount),(void HUGEP* FAR*)&pUsers);				
		SafeArrayAccessData(pSA,(void HUGEP* FAR*)&pUsers);

		*count=nGetcount;
		SafeArrayDestroy(pSA); // 메모리 해제1
		//SafeArrayUnaccessData(pSA); // 메모리 해제2
		return pUsers;		
	}
	return 0;
}

ItemList* CExternalControl_Paxton::GetDepartments(long* count)
{
	if(S_OK==m_hr)
	{
		ItemList HUGEP *pDepartments;		
		long nGetcount=0;
		SAFEARRAY * pSA;
		pSA=m_OEMInterlock->GetDepartments(&nGetcount);

		SafeArrayAccessData(pSA,(void HUGEP* FAR*)&pDepartments);
		*count=nGetcount;
		SafeArrayDestroy(pSA); // 메모리 해제1
		return pDepartments;
	}
	return 0;
}

ItemList* CExternalControl_Paxton::GetAccessLevels(long* count)
{
	if(S_OK==m_hr)
	{
		ItemList HUGEP *pAccessLevels;		
		long nGetcount=0;
		SAFEARRAY * pSA;
		pSA=m_OEMInterlock->GetDepartments(&nGetcount);
		SafeArrayAccessData(pSA,(void HUGEP* FAR*)&pAccessLevels);
		*count=nGetcount;
		SafeArrayDestroy(pSA); // 메모리 해제1

		return pAccessLevels;
	}
	return 0;
}

ItemList* CExternalControl_Paxton::GetCards(long uid, long* count)
{
	if(S_OK==m_hr)
	{
		ItemList HUGEP *pCards;
		long nGetcount=0;		
		SAFEARRAY * pSA;
		pSA=m_OEMInterlock->GetCards(uid, &nGetcount);
		SafeArrayAccessData(pSA,(void HUGEP* FAR*)&pCards);
		*count=nGetcount;		
		SafeArrayDestroy(pSA); // 메모리 해제1
		return pCards;

	}
	return 0;
}

bool CExternalControl_Paxton::AddUserRecord( long accessLevelId, long departmentId, BOOL antiPassbackInd, BOOL alarmUserInd, 
											CString firstName, CString middleName, CString surname, CString telephoneNo, CString telephoneExtension,
											CString pinCode, CString pictureFileName, CString activationDate, long cardNumber, long cardTypeId, 
											BOOL active, CString faxNo, CString expiryDate, CString * customFields)
{
	if(m_OEMInterlock->AddUserRecord( accessLevelId,  departmentId,  antiPassbackInd,  alarmUserInd,  
		(LPCTSTR)firstName,  (LPCTSTR)middleName,  (LPCTSTR)surname,  (LPCTSTR)telephoneNo,  (LPCTSTR)telephoneExtension,  
		(LPCTSTR)pinCode,  (LPCTSTR)pictureFileName,  (LPCTSTR)activationDate,  cardNumber,  cardTypeId,  
		active,  (LPCTSTR)faxNo,  (LPCTSTR)expiryDate,  /*(LPCTSTR)customFields*/NULL))
		return true;				
	else
		return false;
}

bool CExternalControl_Paxton::AddCard(long newCardNo, long typeId, long uid)
{
	if(m_OEMInterlock->AddCard(newCardNo,typeId, uid))
		return true;				
	else
		return false;	
}

bool CExternalControl_Paxton::AddDepartment(string deptName)
{
	bool retValue = TRUE;
	//retValue=	m_OEMInterlock->AddDepartment((LPCTSTR)deptName);
	return retValue;
}

bool CExternalControl_Paxton::UpdateUserRecord( long uID, long accessId, long deptId, BOOL antiPassbackInd, BOOL alarmUserInd, CString fName, CString mName, CString sName,
											   CString telNo, CString telExtension, CString pinCode, CString pictureFileName, CString activateDate, BOOL activeInd, 
											   CString faxNo, CString expiryDate, CString * customFields )

{
	if(m_OEMInterlock->UpdateUserRecord(  uID,  accessId,  deptId,  antiPassbackInd,  alarmUserInd, (LPCTSTR) fName, (LPCTSTR) mName, (LPCTSTR) sName, 
		(LPCTSTR) telNo, (LPCTSTR) telExtension, (LPCTSTR) pinCode, (LPCTSTR) pictureFileName, (LPCTSTR) activateDate,  activeInd, 
		(LPCTSTR) faxNo, (LPCTSTR) expiryDate, /*(LPCTSTR*)customFields*/NULL ))
		return true;				
	else
		return false;
}

bool CExternalControl_Paxton::DeleteCard(long cardNumber)
{
	if(m_OEMInterlock->DeleteCard(cardNumber))
		return true;				
	else
		return false;
}

CString CExternalControl_Paxton::LastErrorMessage()
{
	CString retValue;
	retValue= (LPCTSTR)m_OEMInterlock->LastErrorMessage;
	return retValue;
}

void CExternalControl_Paxton::GetCountInfo(long* totalCount, long* activeCount, long* lastUserID, long* deptCount, long* accessCount)
{
	long tCount=0;
	long aCount=0;
	long lCount=0;
	long dCount=0;
	long cCount=0;

	m_OEMInterlock->GetCountInfo(&tCount, &aCount, &lCount, &dCount, &cCount);	
	*totalCount=tCount;		
	*activeCount=aCount;		
	*lastUserID=lCount;
	*deptCount=dCount;		
	*accessCount=cCount;		
}

void CExternalControl_Paxton::Destroy()
{
	//SafeArrayDestroy(); 
	if(m_OEMInterlock!=NULL)
	{		
		m_OEMInterlock->Release();
		//delete[] m_OEMInterlock;
		m_OEMInterlock = NULL;
		CoUninitialize();
	}
	
}
