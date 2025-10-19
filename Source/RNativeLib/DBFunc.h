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

bool CreateAllCodeNameList();
void RemoveAllCodeNameList();
bool CreateCodeNameList(CPtrList& destList, LPCSTR tName, BYTE cnType = CNTYPE_DEFAULT);
void RemoveCodeNameList(CPtrList& destList);

#endif 
