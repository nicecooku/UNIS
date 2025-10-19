// UCMultiLang.h: interface for the CMultiLang class.
//
//////////////////////////////////////////////////////////////////////

#if !defined(AFX_MULTILANG_H__818D1581_4C53_4C90_8FBC_C36E9F392C99__INCLUDED_)
#define AFX_MULTILANG_H__818D1581_4C53_4C90_8FBC_C36E9F392C99__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

#pragma warning (disable: 4786)

#include "./Excel9.h"
#include "SpreadSheet.h"
#include <map>
using namespace std;


class CUCMultiLang
{
public:
	CUCMultiLang();
	virtual ~CUCMultiLang();

private:
	//Excel Automation Objects
	_Application	m_app;
    Workbooks		m_books;
    _Workbook		m_book;
    Worksheets		m_sheets;
    _Worksheet		m_sheet;
    Range			m_range;
//  Font			font;

	int				m_nSheetNumber;
	CString			m_szValue;

	CSpreadSheet*    m_pSS;
#ifdef _UNIS4
	map<CString,char*> m_mapRes;		//hwang: char * 는 적용이 잘 안되서 CString로 처리함.
#else
	map<int, char*>	m_mapRes;
#endif	//_UNIS4
	int				m_nLanguage; // 0=디폴트(영어), 1=한국어, 2=일본어

	CString GetValue(LPCSTR pCellsrt, LPCSTR pCell2end);
	void LoadItem(void);
	
	void Close();
public:
	void FreeItem(void);
	bool Load(LPCSTR pFileName, int nLanguage = 0);
	bool Load_Libxl(LPCSTR pFileName, int nLanguage = 0);

#ifdef _UNIS4
	char* GetTextItem(char *pItemText);   
#else
	char* GetTextItem(int nIDItem);   
#endif

protected:
	
};

#endif // !defined(AFX_MULTILANG_H__818D1581_4C53_4C90_8FBC_C36E9F392C99__INCLUDED_)
