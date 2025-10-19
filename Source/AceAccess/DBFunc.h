#ifndef __DBFUNC_H__
#define __DBFUNC_H__

#include "PreDef.h"

// ODBC DATA TYPE
#define T_INT			0
#define T_SHORT			1
#define T_CHAR			2
#define T_VARCHAR		3
#define T_LONGVARCHAR	4
#define T_BIN			5
#define T_VARBIN		6
#define T_IMAGE			7

bool DBChangeDatabaseLayout(); // 기본코드 랭귀지 처리 등 첫 실행 DB 작업

bool CreateAllCodeNameList();
void RemoveAllCodeNameList();
bool CreateCodeNameList(CPtrList& destList, LPCSTR tName, BYTE cnType = CNTYPE_DEFAULT);
void RemoveCodeNameList(CPtrList& destList);
bool CreateRestrictAccessGroupList(CPtrList& lstAccess);
CString	GetWorkTimeName(long wt);

bool DBDeleteTerminal(long id);
bool DBDeleteEmploye(long id);
bool DBDeleteVisitor(long id);

UINT CreateFingerDataList(LPVOID pParam);
void RemoveFingerDataList();
void DeleteFpDataFromFastSearchDB(long uid);

bool DBGetIdNameSetCombo(HWND hCtrl, char* sqlQuery, int idEditSize);
bool DBGetIdNameSetUploadListCtrl(HWND hCtrl, char* sqlQuery, int idEditSize);
bool DBGetIdNameSetListCtrl(HWND hCtrl, char* sqlQuery, int idEditSize);
bool DBExecuteSql(LPTSTR sqlQuery);
RETCODE DBExecuteSql2(LPTSTR sqlQuery);
bool DBUpdateAdminAllGateRecord(int aid, BYTE mode);

bool DBAddCommandDeleteUser(int uId, int nUser = 1);
bool DBAddCommandInsertGate(int gid, char userctrl, char *passtime, BYTE *admin, int adminLen, int nMod = 0);
bool DBAddCommandInsertGroup(int grpId, BYTE *grpGate, long grpGateLen, char *grpPassTime);
bool DBAddCommandDeleteGroup(int grpId);
bool DBAddCommandInsertAdmin(int uId, short grpId, int gId, char *userctrl, char *passtime);
bool DBAddCommandDeleteAdmin(int uId, short grpId, int gId, char *userctrl, char *passtime);

bool DBSaveGateEnterLog(int gateId, BYTE *logData, int count);
bool DBGetListToGateLogCtrl(HWND hCtrl, char* q, int idEditSize);

bool DBGetErrorLogToListCtrl(HWND hCtrl, char* q);
bool DBChangeLastUploadTime(int gid, CTime& tm);
BYTE DBRecordGetNameWithId(LPCSTR tName, long id, LPSTR nameBuff, long nameSize);
BYTE DBRecordGetNameWithUnique(LPCSTR tName, LPSTR UniqueID, LPSTR nameBuff, long nameSize, LPSTR wh = NULL);
BYTE DBRecordGetWithId(char *tName, int id, int pr1, ...);
BYTE DBRecordInsertWithData(char *tName, int pr1, ...);
BYTE DBRecordUpdateWithId(char *tName, int id, int pr1, ...);
BYTE DBRecordDeleteWithField(LPTSTR table, LPTSTR field, int id);
BOOL DBGetListToCtrlGateCmd(HWND hCtrl, char* sqlQuery, char * uFormat, char * gFormat, int &nTotal);

bool DBSaveAuditServerLog(long logonID, long section, long process, LPCSTR target, long detail = 0);
bool DBSaveClientLog(long logonID, long logType, long result);

bool DBCheckConnectServer();

#endif 
