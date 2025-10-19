/*
// BufferDC.h: interface for the CBufferDC class.
//
//////////////////////////////////////////////////////////////////////

#if !defined(AFX_BUFFERDC_H__DBAD5D99_5420_415C_A6CD_248694BA8A1D__INCLUDED_)
#define AFX_BUFFERDC_H__DBAD5D99_5420_415C_A6CD_248694BA8A1D__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

#include "afxwin.h"

class CBufferDC  
{
	
	DECLARE_DYNAMIC(CBufferDC)
private:
	HDC m_hOutputDC;
	HDC m_hAttributeDC;
	HDC m_hMemoryDC;

	HBITMAP  m_hPaintBitmap;
	HBITMAP  m_hOldBitmap;

	RECT m_ClientRect;

	BOOL m_bBoundsUpdated;

public:
	CBufferDC(CWnd* pWnd);
	virtual ~CBufferDC(void);

private:
	void Flush();

public:
	UINT SetBoundsRect(LPCRECT lpRectBounds, UINT flags);
	virtual BOOL RestoreDC(int nSavedDC);

};

#endif // !defined(AFX_BUFFERDC_H__DBAD5D99_5420_415C_A6CD_248694BA8A1D__INCLUDED_)
*/

#pragma once
#include "afxwin.h"

class CBufferDC :
	public CPaintDC
{
	DECLARE_DYNAMIC(CBufferDC)

private:
	HDC m_hOutputDC;
	HDC m_hAttributeDC;
	HDC m_hMemoryDC;

	HBITMAP  m_hPaintBitmap;
	HBITMAP  m_hOldBitmap;

	RECT m_ClientRect;

	BOOL m_bBoundsUpdated;

public:
	CBufferDC(CWnd* pWnd);
	~CBufferDC(void);

private:
	void Flush();

public:
	UINT SetBoundsRect(LPCRECT lpRectBounds, UINT flags);
	virtual BOOL RestoreDC(int nSavedDC);
};
