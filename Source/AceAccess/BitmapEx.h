#if !defined(AFX_BITMAPEX_H__C49E6B8E_BEFD_4C25_AD01_010943C39A61__INCLUDED_)
#define AFX_BITMAPEX_H__C49E6B8E_BEFD_4C25_AD01_010943C39A61__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// BitmapEx.h : header file
//


/* DIB constants */
#define PALVERSION   0x300

/* DIB Macros*/

#define IS_WIN30_DIB(lpbi)  ((*(LPDWORD)(lpbi)) == sizeof(BITMAPINFOHEADER))
#define RECTWIDTH(lpRect)     ((lpRect)->right - (lpRect)->left)
#define RECTHEIGHT(lpRect)    ((lpRect)->bottom - (lpRect)->top)

#define DIB_HEADER_MARKER   ((WORD) ('M' << 8) | 'B')
#define WIDTHBYTES(bits)    (((bits) + 31) / 32 * 4)

/////////////////////////////////////////////////////////////////////////////
// CBitmapEx command target

class CBitmapEx : public CCmdTarget
{
	DECLARE_DYNCREATE(CBitmapEx)

	CBitmapEx();           // protected constructor used by dynamic creation

// Attributes
public:
	void		*m_bitmap;
	UINT		m_bmpLen;
	UINT		m_nWidth;
	UINT		m_nHeight;
	CPalette	*m_palette;

// Operations
public:
	int ReceiveBitmapData(BYTE* data, UINT len);
	int CopyBitmapData(BYTE *data, UINT len);
	int LoadBitmapFromFile(LPCSTR fname);
	int LoadBitmapFromHandle(HBITMAP hBitmap);
	int LoadBitmapFromMemory(BYTE *data, UINT len);
	void RemoveBitmap();
	BOOL CreateDIBPalette(void*, CPalette*);
	LPSTR FindDIBBits (LPSTR lpbi);
	DWORD DIBWidth (LPSTR lpDIB);
	DWORD DIBHeight (LPSTR lpDIB);
	WORD PaletteSize (LPSTR lpbi);
	WORD DIBNumColors (LPSTR lpbi);
	void DisplayBitmap(HWND hWnd, RECT rcpRC, bool resize = true);
	void DisplayBitmap(HWND hWnd, int x, int y, int w, int h, bool resize = true);
	void DisplayBitmap(HDC hdc, RECT rc, bool resize= true);
	void DisplayBitmap(HDC hdc, int x, int y, int w, int h, bool resize = true);
	BOOL SaveImageToBitmap(LPCSTR fileName);
	void ImageTurnLeft();
	void ImageTurnRight();
	void ImageTurnBottom();
	const CBitmapEx& operator=(const CBitmapEx& bmpSrc);
	void CaptureBitmap(HWND hWnd, int x, int y, int w, int h);

// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CBitmapEx)
	//}}AFX_VIRTUAL

// Implementation
public:
	virtual ~CBitmapEx();

protected:
	// Generated message map functions
	//{{AFX_MSG(CBitmapEx)
		// NOTE - the ClassWizard will add and remove member functions here.
	//}}AFX_MSG

	DECLARE_MESSAGE_MAP()
};

/////////////////////////////////////////////////////////////////////////////

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_BITMAPEX_H__C49E6B8E_BEFD_4C25_AD01_010943C39A61__INCLUDED_)
