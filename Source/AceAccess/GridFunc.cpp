#include "stdafx.h"
#include APP_HEADER_FILE

#include "GridFunc.h"

bool SaveGridColumnWidth(CGridCtrl &m_grid, LPCSTR sKeyName)
{
	CString str;
	CString sWidth; sWidth = "";
	int width;
	int nColCount = m_grid.GetColumnCount();
	for(int nCol = 0;nCol < nColCount; nCol++)
	{
		width = m_grid.GetColumnWidth(nCol);
		if(width > 999) width = 999;
		str.Format("%03d", width);
		sWidth += str;
	}
	theApp.WriteProfileString("Column Width", sKeyName, sWidth);
	return true;
}

bool LoadGridColumnWidth(CGridCtrl &m_grid, LPCSTR sKeyName, int defColSize)
{
	CString str;
	str = theApp.GetProfileString("Column Width", sKeyName, "");
	if(str.IsEmpty()) return false;
	int strLength = str.GetLength();
	int width;
	int nColCount = m_grid.GetColumnCount();
	for(int nCol = 0;nCol < nColCount; nCol++)
	{
		if(nCol * 3 < strLength)
		{
			width = atol(str.Mid(nCol*3, 3));
			m_grid.SetColumnWidth(nCol, width);
		}
		else // 항목에 대한 지정없음(무조건 default Size 로 맞추자)
		{
			m_grid.SetColumnWidth(nCol, defColSize);
		}
	}
	return true;
}

bool WriteGridToFile(CGridCtrl& m_grid, CString sPath)
{
	HANDLE	hwFile = NULL;
	DWORD	dwActBytes;

	hwFile = CreateFile(sPath, GENERIC_READ | GENERIC_WRITE,
					   0, //FILE_SHARE_READ,
					   (LPSECURITY_ATTRIBUTES) NULL,
					   CREATE_ALWAYS,
					   FILE_ATTRIBUTE_NORMAL,
					   (HANDLE) NULL);


	if(hwFile == INVALID_HANDLE_VALUE) 
	{
		char *ptr = NULL;
		FormatMessage(
			FORMAT_MESSAGE_ALLOCATE_BUFFER |
			FORMAT_MESSAGE_FROM_SYSTEM,
			0,
			GetLastError(),
			0,
			(char *)&ptr,
			1024,
			NULL);

		AfxMessageBox(ptr);
		LocalFree(ptr);
		return false;
	}

	CString str;
	// Title 출력
	int nRow, nCol;
	int cntRow = m_grid.GetRowCount();
	int cntCol = m_grid.GetColumnCount();
	for(nRow=0; nRow < cntRow; nRow++)
	{
		str = "";
		for(nCol=0; nCol < cntCol; nCol++)
		{
			if(nCol==0) str += m_grid.GetItemText(nRow, nCol);
			else
			{
				str += ",";
				str += m_grid.GetItemText(nRow, nCol);
			}
		}
		str += "\r\n";
		WriteFile(hwFile, str, str.GetLength(), &dwActBytes, NULL);
	}
	CloseHandle(hwFile);
	return true;
}
