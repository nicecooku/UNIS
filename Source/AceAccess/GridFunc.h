
#ifndef _GRID_FUNC_H_
#define _GRID_FUNC_H_

#include "GridCtrl/GridCtrl.h"

bool SaveGridColumnWidth(CGridCtrl &m_grid, LPCSTR sKeyName);
bool LoadGridColumnWidth(CGridCtrl &m_grid, LPCSTR sKeyName, int defColSize = 50);
bool WriteGridToFile(CGridCtrl& m_grid, CString sPath);

#endif
