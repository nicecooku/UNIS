// MultiLang.cpp: implementation of the CMultiLang class.
//
//////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "UCMultiLang.h"
#include "SpreadSheet.h"
#include "libxl.h"
using namespace libxl;

//#define USE_AUTOMATION

#ifdef _DEBUG
#undef THIS_FILE
static char THIS_FILE[]=__FILE__;
#define new DEBUG_NEW
#endif

//////////////////////////////////////////////////////////////////////
// Construction/Destruction
//////////////////////////////////////////////////////////////////////
#define	DEFAULT_SHEET_NO	1
#define MAX_TEXT			1024
//ole variant declare
COleVariant vTrue((short)TRUE),  vFalse((short)FALSE), VOptional((long)DISP_E_PARAMNOTFOUND, VT_ERROR);

CUCMultiLang::CUCMultiLang()
{
	m_nSheetNumber = DEFAULT_SHEET_NO;
	m_nLanguage = 0; // 디폴트
}

CUCMultiLang::~CUCMultiLang()
{
	FreeItem();
	//if(m_pSS) delete m_pSS; m_pSS=NULL;
}
/*
bool CUCMultiLang::Load(LPCSTR pFileName, int nLanguage)
{
#ifdef USE_AUTOMATION
	if (!m_app.CreateDispatch("Excel.Application"))	//Create Excel application
	{
        return FALSE;
    }

	m_books = m_app.GetWorkbooks();

	CString fname = pFileName;

	if( !fname.IsEmpty())
	{
		m_book = m_books.Open( pFileName,        // 기존 파일 Open 할때
								VOptional, VOptional, VOptional, VOptional,
								VOptional, VOptional, VOptional, VOptional,
								VOptional, VOptional, VOptional, VOptional);
	}
	else
	{
		//m_book = m_books.Add(VOptional);         // 새파일을 열 경우
		return FALSE;
	}

	m_sheets = m_book.GetWorksheets();
	m_sheet	= m_sheets.GetItem(COleVariant((short)m_nSheetNumber));
	m_sheet.Activate();

	m_nLanguage = nLanguage + 5;

	LoadItem();

	Close();
#else
	#ifdef _UNIS4
		m_nLanguage = nLanguage + 3;
	#else
		m_nLanguage = nLanguage + 5;
	#endif	//_UNIS4

	m_pSS = new CSpreadSheet(pFileName, "UCMultiLangDef");
	LoadItem();
	if(m_pSS) delete m_pSS; m_pSS=NULL;
#endif

	return TRUE;
}
*/
bool CUCMultiLang::Load(LPCSTR pFileName, int nLanguage)
{
	Book* book = xlCreateBook();
	book->load(pFileName);
	book->setKey("Byung KEun Oh","windows-282c2d0104cfea0f69b56565a4jbc2p0");

	int itemID = 0;

	if(book)
	{
		Sheet* sheet = book->getSheet(0);	
		if(sheet)
		{
			int nTotalRow = sheet->lastRow();
#ifdef _UNIS4
			m_nLanguage = nLanguage + 2;
			for(int i = 3; i < nTotalRow; i++)
			{
				CString strKey;
				CString strItemText;
				
				strItemText = sheet->readStr(i, 0);	
				if(strlen(strItemText) == 0) continue;
				strKey = strItemText;

				strItemText = sheet->readStr(i, m_nLanguage);
				char* pText = (char*)malloc(strItemText.GetLength()+1);
				memset(pText, 0, strItemText.GetLength()+1);
				memcpy(pText, strItemText.GetBuffer(0), strItemText.GetLength());
				m_mapRes[strKey] = pText;
			
			}
#else
			m_nLanguage = nLanguage + 4;
			for(int i = 1; i < nTotalRow; i++)
			{
				itemID = sheet->readNum(i, 0);	
				if(itemID > 0)
				{
					CString strItemText = sheet->readStr(i, m_nLanguage);
					char* pText = (char*)malloc(strItemText.GetLength()+1);
					memset(pText, 0, strItemText.GetLength()+1);
					memcpy(pText, strItemText.GetBuffer(0), strItemText.GetLength());
					m_mapRes[itemID] = pText;
				}
			}
#endif
		}
		
		book->release();
	}

	return TRUE;
}

void CUCMultiLang::Close()
{
	m_app.Quit();
	m_app.m_bAutoRelease = TRUE;
	m_app.ReleaseDispatch();
	m_app.DetachDispatch();
}

CString CUCMultiLang::GetValue(LPCSTR pCellsrt, LPCSTR pCell2end)
{
	m_range = m_sheet.GetRange(COleVariant(pCellsrt),COleVariant(pCell2end));
	VARIANT value = m_range.GetValue();

	switch(value.vt)
	{
		case VT_R8:     //VT_R8   :   8-byte real.
		{
			m_szValue.Format("%f", value.dblVal);
			break;
		}
        case VT_BSTR:   //VT_BSTR  :  Binary string
		{
			m_szValue = (CString)value.bstrVal;
			break;
		}
		case VT_EMPTY:
		{
			m_szValue = _T("");
		    break;
		}

	}

	return m_szValue;
}

void CUCMultiLang::LoadItem(void)
{
#ifdef USE_AUTOMATION
	for(int i = 2; ;i++)
	{
		TCHAR szColA[5] = {0,};
		TCHAR szColD[5] = {0,};
		sprintf(szColA, "A%d", i);
		//sprintf(szColD, "E%d", i);
		if(m_nLanguage == 6)
			sprintf(szColD, "F%d", i);
		else if(m_nLanguage == 7)
			sprintf(szColD, "G%d", i);
		else
			sprintf(szColD, "E%d", i);

		CString strItemText = GetValue(szColA, szColA);
		if(strlen(strItemText) == 0) break;
		int itemID = atoi(strItemText);
		//if(itemID == 0) break;
		strItemText = GetValue(szColD, szColD);
		char* pText = (char*)malloc(strItemText.GetLength()+1);
		memset(pText, 0, strItemText.GetLength()+1);
		memcpy(pText, strItemText.GetBuffer(0), strItemText.GetLength());
		if(itemID > 0)
			m_mapRes[itemID] = pText;
	}
#else

#ifdef _UNIS4
	long nTotalRow = m_pSS->GetTotalRows();
	for(int i = 4; i < nTotalRow; i++)
	{
		CString strKey;
		CString strItemText;
		m_pSS->ReadCell(strItemText, 1, i);
		if(strlen(strItemText) == 0) continue;
		//int itemID = atoi(strItemText);
		//if(itemID > 0)		
		{
			//memset(sKey, 0, sizeof(sKey));
			//strcpy(sKey, strItemText);
			strKey = strItemText;
			
			m_pSS->ReadCell(strItemText, m_nLanguage, i);
			char* pText = (char*)malloc(strItemText.GetLength()+1);
			memset(pText, 0, strItemText.GetLength()+1);
			memcpy(pText, strItemText.GetBuffer(0), strItemText.GetLength());
			m_mapRes[strKey] = pText;
//			m_mapRes[strKey] = strItemText.GetBuffer(0);
		}
	}
#else
	for(int i = 2; m_pSS->GetTotalRows(); i++)
	{
		CString strItemText;
		m_pSS->ReadCell(strItemText, 1, i);
		if(strlen(strItemText) == 0) break;
		int itemID = atoi(strItemText);
		if(itemID > 0)
		{
			m_pSS->ReadCell(strItemText, m_nLanguage, i);
			char* pText = (char*)malloc(strItemText.GetLength()+1);
			memset(pText, 0, strItemText.GetLength()+1);
			memcpy(pText, strItemText.GetBuffer(0), strItemText.GetLength());
			m_mapRes[itemID] = pText;
		}
	}
#endif	//_UNIS4

#endif
}

void CUCMultiLang::FreeItem(void)
{
#ifdef _UNIS4
	map<CString , char *>::iterator iter = m_mapRes.begin();
#else
	map<int, char*>::iterator iter = m_mapRes.begin();
#endif //_UNIS4
	while(iter != m_mapRes.end())
	{
		char* pText = iter->second;

		if(pText) free(pText);
		*iter++; 
	}
	
	m_mapRes.clear();
}

#ifdef _UNIS4
char* CUCMultiLang::GetTextItem(char *pItemText)   
{
	map<CString, char*>::iterator iter = m_mapRes.begin();
	while( iter != m_mapRes.end())
	{
		CString strKey = iter->first;
		char* pText = iter->second;
		*iter++;
	}

	return m_mapRes[pItemText];
}
#else
char* CUCMultiLang::GetTextItem(int nIDItem)   
{
	return m_mapRes[nIDItem];
}
#endif //_UNIS4

