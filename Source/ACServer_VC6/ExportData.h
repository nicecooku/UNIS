#ifndef EXPORT_DATA_H_HEADER
#define EXPORT_DATA_H_HEADER

#include "Predefine.h"


void ExportDataFromList(void);
BOOL ExportData(long TerminalID, BASIC_LOG_DATA* pBasicData);

// For LgFashion. programming by jae woo, lee 2010.02.12
BOOL ExportData_LgFashion(long TerminalID, BASIC_LOG_DATA* pBasicData);
BOOL ExportData_Visualize(int epDBbIndex, long terminalID, BASIC_LOG_DATA* pBasicData);

BOOL ExportDataFromList_LgFashion(LGFASHION_EXPORT_DATA *pExportData);

#endif