// ExternalControl_Paxton.h: interface for the CExternalControl_Paxton class.
//
//////////////////////////////////////////////////////////////////////

#if !defined(AFX_EXTERNALCONTROL_PAXTON_H__C344A4BB_F30B_44DB_9D91_19CFD06D522C__INCLUDED_)
#define AFX_EXTERNALCONTROL_PAXTON_H__C344A4BB_F30B_44DB_9D91_19CFD06D522C__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000


#import "PaxtonInterlock.tlb" no_namespace named_guids

class CExternalControl_Paxton  
{
public:
	CExternalControl_Paxton();
	virtual ~CExternalControl_Paxton();

	IOEMInterlock * m_OEMInterlock;
	HRESULT m_hr;


	int SampleTest(int i, int j);
	bool Initialize(CString remotingHost, long remotingPort);
	void Destroy();

	bool AuthenticateUser(CString userName, CString password);
	UserInfo* GetUsers(long * count);
	ItemList* GetDepartments(long* count);
	ItemList* GetAccessLevels(long* count);
	ItemList* GetCards(long uid, long* count);
	bool AddUserRecord( long accessLevelId, long departmentId, BOOL antiPassbackInd, BOOL alarmUserInd, CString firstName, CString middleName, CString surname, CString telephoneNo, CString telephoneExtension, CString pinCode, CString pictureFileName, CString activationDate, long cardNumber, long cardTypeId, BOOL active, CString faxNo, CString expiryDate, CString * customFields);
	bool UpdateUserRecord( long uID, long accessId, long deptId, BOOL antiPassbackInd, BOOL alarmUserInd, CString fName, CString mName, CString sName,
											   CString telNo, CString telExtension, CString pinCode, CString pictureFileName, CString activateDate, BOOL activeInd, 
											   CString faxNo, CString expiryDate, CString * customFields );
	bool AddCard(long newCardNo, long typeId, long uid);
	bool AddDepartment(string deptName);

	bool DeleteCard(long cardNumber);

	void GetCountInfo(long* totalCount, long* activeCount, long* lastUserID, long* deptCount, long* accessCount);
	CString LastErrorMessage();

};

#endif // !defined(AFX_EXTERNALCONTROL_PAXTON_H__C344A4BB_F30B_44DB_9D91_19CFD06D522C__INCLUDED_)
