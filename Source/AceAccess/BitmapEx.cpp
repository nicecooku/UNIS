// BitmapEx.cpp : implementation file
//

#include "stdafx.h"
#include "BitmapEx.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CBitmapEx

IMPLEMENT_DYNCREATE(CBitmapEx, CCmdTarget)

CBitmapEx::CBitmapEx()
{
	m_bitmap = NULL;
	m_palette = NULL;
	m_nWidth = 0;
	m_nHeight = 0;
}

CBitmapEx::~CBitmapEx()
{
	if(m_bitmap)
	{
		free(m_bitmap);
		m_bitmap = NULL;
		m_bmpLen = 0;
	}
	if(m_palette)
	{
		delete(m_palette);
		m_palette = NULL;
	}
}

BEGIN_MESSAGE_MAP(CBitmapEx, CCmdTarget)
	//{{AFX_MSG_MAP(CBitmapEx)
		// NOTE - the ClassWizard will add and remove mapping macros here.
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CBitmapEx message handlers
const CBitmapEx& CBitmapEx::operator=(const CBitmapEx& bmpSrc)
{
	// Old Bitmap Remove
	if(m_bitmap)
	{
		free(m_bitmap);
		m_bitmap = NULL;
		m_bmpLen = 0;
	}
	// Copy New Bitmap Data
	m_bmpLen = bmpSrc.m_bmpLen;
	m_bitmap = malloc(m_bmpLen);
	memcpy(m_bitmap, bmpSrc.m_bitmap, m_bmpLen);
	// Remove Old Palette
	if(m_palette)
	{
		delete(m_palette);
		m_palette = NULL;
	}
	// Create New Palette
	if(bmpSrc.m_palette)
	{
		m_palette = new CPalette;
		CreateDIBPalette(m_bitmap, m_palette);
	}
	return *this;
}

int CBitmapEx::ReceiveBitmapData(BYTE* data, UINT len)
{
	// Old Bitmap Remove
	if(m_bitmap)
	{
		free(m_bitmap);
		m_bitmap = NULL;
		m_bmpLen = 0;
	}
	// Receive New Bitmap Data
	m_bitmap = data;
	m_bmpLen = len;
	// Remove Old Palette
	if(m_palette)
	{
		delete(m_palette);
		m_palette = NULL;
	}
	// Create New Palette
	m_palette = new CPalette;
	CreateDIBPalette(m_bitmap, m_palette);
	return(0);
}

int CBitmapEx::CopyBitmapData(BYTE* data, UINT len)
{
	// Old Bitmap Remove
	if(m_bitmap)
	{
		free(m_bitmap);
		m_bitmap = NULL;
		m_bmpLen = 0;
	}
	// Copy New Bitmap Data
	m_bmpLen = len;
	m_bitmap = malloc(m_bmpLen);
	if(m_bitmap == NULL) return(-1);
	memcpy(m_bitmap, data, m_bmpLen);
	// Remove Old Palette
	if(m_palette)
	{
		delete(m_palette);
		m_palette = NULL;
	}
	// Create New Palette
	m_palette = new CPalette;
	CreateDIBPalette(m_bitmap, m_palette);
	return(0);
}

void CBitmapEx::RemoveBitmap()
{
	// Old Bitmap Remove
	if(m_bitmap) free(m_bitmap);
	m_bitmap = NULL;
	m_bmpLen = 0;
	if(m_palette) delete(m_palette);
	m_palette = NULL;
	return;
}

int CBitmapEx::LoadBitmapFromFile(LPCSTR filename)
{
	CFile file;
	if (!file.Open(filename, CFile::modeRead | CFile::shareDenyWrite))
	{
		return (-1); // File Open Error
	}

	// Old Bitmap Remove
	if(m_bitmap)
	{
		free(m_bitmap);
		m_bitmap = NULL;
	}

	BITMAPFILEHEADER bmfHeader;
	if (file.Read((LPSTR)&bmfHeader, sizeof(bmfHeader)) != sizeof(bmfHeader))
	{
		file.Abort();
		return(-2); // File Read Error
	}

	if (bmfHeader.bfType != DIB_HEADER_MARKER)
	{
		file.Abort();
		return (-3); // Not Bmp File
	}
	m_bmpLen = bmfHeader.bfSize - sizeof(BITMAPFILEHEADER);
	m_bitmap = (LPSTR)malloc(m_bmpLen);
	if(m_bitmap == NULL)
	{
		file.Abort();
		return (-4); // Fail Create Bitmap Buffer
	}

	if(file.ReadHuge(m_bitmap, m_bmpLen) != m_bmpLen)
	{
		free(m_bitmap);
		m_bitmap = NULL;
		return(-5); // Fail To Read File DATA
	}

	// Set up document size
	LPSTR lpDIB = (LPSTR)m_bitmap;
	m_nWidth = DIBWidth(lpDIB);
	m_nHeight = DIBHeight(lpDIB);
	if (m_nWidth > INT_MAX || m_nHeight > INT_MAX)
	{
		free(m_bitmap);
		m_bitmap = NULL;
		return (-6); // File Size Errror
	}

	// Create Palette
	if(m_palette != NULL)
	{
		delete m_palette; // Old Palette Delete
		m_palette = NULL;
	}
	
	m_palette = new CPalette;
	if (m_palette == NULL)
	{
		// we must be really low on memory
		free(m_bitmap);
		m_bitmap = NULL;
		return(-7); // Fail To Create Palette
	}
	
	if (CreateDIBPalette(m_bitmap, m_palette) == NULL)
	{
		// DIB may not have a palette
		delete m_palette;
		m_palette = NULL;
	}
	return(0);
}

int CBitmapEx::LoadBitmapFromHandle(HBITMAP hBitmap)
{
	if(hBitmap == NULL) return -1;
	// Old Bitmap Remove
	
	if(m_bitmap)
	{
		free(m_bitmap);
		m_bitmap = NULL;
	}

    BITMAPFILEHEADER fh;
    BITMAPINFOHEADER ih;
    BITMAP bit;
    BITMAPINFO *pih;
    int PalSize;
    HANDLE hFile=NULL;
    DWORD dwWritten=0, Size=0;
    HDC hdc;

    // 전체화면에 대한 DC를 구한다.
    hdc = ::GetDC(NULL);

    // 비트맵 정보로 부터 정보 구조체를 초기화한다.
    GetObject(hBitmap, sizeof(BITMAP), &bit);
    ih.biSize = sizeof(BITMAPINFOHEADER);
    ih.biWidth = bit.bmWidth;
    ih.biHeight = bit.bmHeight;
    ih.biPlanes = 1;
    ih.biBitCount = bit.bmPlanes * bit.bmBitsPixel;
    if(ih.biBitCount > 8) ih.biBitCount = 24;
    ih.biCompression = BI_RGB;
    ih.biSizeImage = 0;
    ih.biXPelsPerMeter = 0;
    ih.biYPelsPerMeter = 0;
    ih.biClrUsed = 0;
    ih.biClrImportant = 0;
    
    // 정보 구조체 + 팔레트 크기만큼 메모리를 할당하고 이 버퍼에 정보 구조체를 복사한다.
    PalSize = (ih.biBitCount==24 ? 0:1 << ih.biBitCount) * sizeof(RGBQUAD);
    pih = (BITMAPINFO*)malloc(ih.biSize + PalSize);
    pih->bmiHeader = ih;

    // 비트맵의 크기를 구한다.
    GetDIBits(hdc, hBitmap, 0, bit.bmHeight, NULL, pih, DIB_RGB_COLORS);
    ih = pih->bmiHeader;

    // 비트맵의 크기가 구해지지 않았을 경우 수작업으로 직접 계산한다.
    if(ih.biSizeImage==0) {
        ih.biSizeImage = ((((ih.biWidth*ih.biBitCount)+31) & ~31) >> 3) * ih.biHeight;
    }

    // 래스터 데이터를 읽기위해 메모리를 재할당한다.
    Size = ih.biSize + PalSize + ih.biSizeImage;
    pih = (BITMAPINFO *) realloc(pih, Size);

    // 래스터 데이터를 읽어들인다.
    GetDIBits(hdc, hBitmap, 0, bit.bmHeight, (PBYTE)pih+ih.biSize+PalSize, pih, DIB_RGB_COLORS);

    // 파일 헤더를 만든다.
    fh.bfOffBits = sizeof(BITMAPFILEHEADER)+sizeof(BITMAPINFOHEADER)+PalSize;
    fh.bfReserved1 = 0;
    fh.bfReserved2 = 0;
    fh.bfSize = Size+sizeof(BITMAPFILEHEADER);
    fh.bfType = 0x4d42;

    // 파일을 생성하고 파일 헤더와 정보 구조체, 팔레트, 래스터 데이터를 출력한다.
	/*
    hFile = CreateFile(pszPath, GENERIC_WRITE, 0, NULL, CREATE_ALWAYS, FILE_ATTRIBUTE_NORMAL, NULL);
    WriteFile(hFile, &fh, sizeof(fh), &dwWritten, NULL);
    WriteFile(hFile, pih, Size, &dwWritten, NULL);
	CloseHandle(hFile);
	*/
	m_bmpLen = Size;
	m_bitmap = (LPSTR)malloc(m_bmpLen);
	memcpy(m_bitmap, pih, Size);
    ::ReleaseDC(NULL, hdc);
	// 메모리 반환
	free(pih);

	// Set up document size
	LPSTR lpDIB = (LPSTR)m_bitmap;
	m_nWidth = DIBWidth(lpDIB);
	m_nHeight = DIBHeight(lpDIB);
	if (m_nWidth > INT_MAX || m_nHeight > INT_MAX)
	{
		free(m_bitmap);
		m_bitmap = NULL;
		return (-6); // File Size Errror
	}

	// Create Palette
	if(m_palette != NULL)
	{
		delete m_palette; // Old Palette Delete
		m_palette = NULL;
	}
	
	m_palette = new CPalette;
	if (m_palette == NULL)
	{
		// we must be really low on memory
		free(m_bitmap);
		m_bitmap = NULL;
		return(-7); // Fail To Create Palette
	}
	
	if (CreateDIBPalette(m_bitmap, m_palette) == NULL)
	{
		// DIB may not have a palette
		delete m_palette;
		m_palette = NULL;
	}

	return 0;
}

int CBitmapEx::LoadBitmapFromMemory(BYTE *data, UINT len)
{
	// Old Bitmap Remove
	if(m_bitmap)
	{
		free(m_bitmap);
		m_bitmap = NULL;
	}

	BITMAPFILEHEADER bmfHeader;

	memcpy(&bmfHeader, data, sizeof(bmfHeader));

	if (bmfHeader.bfType != DIB_HEADER_MARKER)
	{
		return (-3); // Not Bmp File
	}
	m_bmpLen = bmfHeader.bfSize - sizeof(BITMAPFILEHEADER);
	m_bitmap = (LPSTR)malloc(m_bmpLen);
	if(m_bitmap == NULL)
	{
		return (-4); // Fail Create Bitmap Buffer
	}

	memcpy(m_bitmap, &data[sizeof(bmfHeader)], m_bmpLen);

	// Set up document size
	LPSTR lpDIB = (LPSTR)m_bitmap;
	m_nWidth = DIBWidth(lpDIB);
	m_nHeight = DIBHeight(lpDIB);
	if (m_nWidth > INT_MAX || m_nHeight > INT_MAX)
	{
		free(m_bitmap);
		m_bitmap = NULL;
		return (-6); // File Size Errror
	}

	// Create Palette
	if(m_palette != NULL)
	{
		delete m_palette; // Old Palette Delete
		m_palette = NULL;
	}
	
	m_palette = new CPalette;
	if (m_palette == NULL)
	{
		// we must be really low on memory
		free(m_bitmap);
		m_bitmap = NULL;
		return(-7); // Fail To Create Palette
	}
	
	if (CreateDIBPalette(m_bitmap, m_palette) == NULL)
	{
		// DIB may not have a palette
		delete m_palette;
		m_palette = NULL;
	}
	return(0);
}

BOOL CBitmapEx::CreateDIBPalette(void *lpbi, CPalette* pPal)
{
	LPLOGPALETTE lpPal;      // pointer to a logical palette
	int i;                   // loop index
	WORD wNumColors;         // number of colors in color table
	LPBITMAPINFO lpbmi;      // pointer to BITMAPINFO structure (Win3.0)
	LPBITMAPCOREINFO lpbmc;  // pointer to BITMAPCOREINFO structure (old)
	BOOL bWinStyleDIB;       // flag which signifies whether this is a Win3.0 DIB
	BOOL bResult = FALSE;

	/* if handle to DIB is invalid, return FALSE */

	if (lpbi == NULL) return FALSE;

	/* get pointer to BITMAPINFO (Win 3.0) */
	lpbmi = (LPBITMAPINFO)lpbi;

	/* get pointer to BITMAPCOREINFO (old 1.x) */
	lpbmc = (LPBITMAPCOREINFO)lpbi;

	/* get the number of colors in the DIB */
	wNumColors = DIBNumColors((char*)lpbi);

	if (wNumColors != 0)
	{
		lpPal = (LPLOGPALETTE)malloc(sizeof(LOGPALETTE) + sizeof(PALETTEENTRY)*wNumColors); 
		if(lpPal == NULL) return FALSE;

		/* set version and number of palette entries */
		lpPal->palVersion = PALVERSION;
		lpPal->palNumEntries = (WORD)wNumColors;

		/* is this a Win 3.0 DIB? */
		bWinStyleDIB = IS_WIN30_DIB(lpbi);
		for (i = 0; i < (int)wNumColors; i++)
		{
			if (bWinStyleDIB)
			{
				lpPal->palPalEntry[i].peRed = lpbmi->bmiColors[i].rgbRed;
				lpPal->palPalEntry[i].peGreen = lpbmi->bmiColors[i].rgbGreen;
				lpPal->palPalEntry[i].peBlue = lpbmi->bmiColors[i].rgbBlue;
				lpPal->palPalEntry[i].peFlags = 0;
			}
			else
			{
				lpPal->palPalEntry[i].peRed = lpbmc->bmciColors[i].rgbtRed;
				lpPal->palPalEntry[i].peGreen = lpbmc->bmciColors[i].rgbtGreen;
				lpPal->palPalEntry[i].peBlue = lpbmc->bmciColors[i].rgbtBlue;
				lpPal->palPalEntry[i].peFlags = 0;
			}
		}

		/* create the palette and get handle to it */
		bResult = pPal->CreatePalette(lpPal);
		free(lpPal);
	}
	return bResult;
}

LPSTR CBitmapEx::FindDIBBits(LPSTR lpbi)
{
	return (lpbi + *(LPDWORD)lpbi + PaletteSize(lpbi));
}

DWORD CBitmapEx::DIBWidth(LPSTR lpDIB)
{
	LPBITMAPINFOHEADER lpbmi;  // pointer to a Win 3.0-style DIB
	LPBITMAPCOREHEADER lpbmc;  // pointer to an other-style DIB

	/* point to the header (whether Win 3.0 and old) */

	lpbmi = (LPBITMAPINFOHEADER)lpDIB;
	lpbmc = (LPBITMAPCOREHEADER)lpDIB;

	/* return the DIB width if it is a Win 3.0 DIB */
	if (IS_WIN30_DIB(lpDIB))
		return lpbmi->biWidth;
	else  /* it is an other-style DIB, so return its width */
		return (DWORD)lpbmc->bcWidth;
}

DWORD CBitmapEx::DIBHeight(LPSTR lpDIB)
{
	LPBITMAPINFOHEADER lpbmi;  // pointer to a Win 3.0-style DIB
	LPBITMAPCOREHEADER lpbmc;  // pointer to an other-style DIB

	/* point to the header (whether old or Win 3.0 */

	lpbmi = (LPBITMAPINFOHEADER)lpDIB;
	lpbmc = (LPBITMAPCOREHEADER)lpDIB;

	/* return the DIB height if it is a Win 3.0 DIB */
	if (IS_WIN30_DIB(lpDIB))
		return lpbmi->biHeight;
	else  /* it is an other-style DIB, so return its height */
		return (DWORD)lpbmc->bcHeight;
}

WORD CBitmapEx::PaletteSize(LPSTR lpbi)
{
   /* calculate the size required by the palette */
   if (IS_WIN30_DIB (lpbi))
	  return (WORD)(DIBNumColors(lpbi) * sizeof(RGBQUAD));
   else
	  return (WORD)(DIBNumColors(lpbi) * sizeof(RGBTRIPLE));
}

WORD CBitmapEx::DIBNumColors(LPSTR lpbi)
{
	WORD wBitCount;  // DIB bit count

	/*  If this is a Windows-style DIB, the number of colors in the
	 *  color table can be less than the number of bits per pixel
	 *  allows for (i.e. lpbi->biClrUsed can be set to some value).
	 *  If this is the case, return the appropriate value.
	 */

	if (IS_WIN30_DIB(lpbi))
	{
		DWORD dwClrUsed;

		dwClrUsed = ((LPBITMAPINFOHEADER)lpbi)->biClrUsed;
		if (dwClrUsed != 0)
			return (WORD)dwClrUsed;
	}

	/*  Calculate the number of colors in the color table based on
	 *  the number of bits per pixel for the DIB.
	 */
	if (IS_WIN30_DIB(lpbi))
		wBitCount = ((LPBITMAPINFOHEADER)lpbi)->biBitCount;
	else
		wBitCount = ((LPBITMAPCOREHEADER)lpbi)->bcBitCount;

	/* return number of colors based on bits per pixel */
	switch (wBitCount)
	{
		case 1:
			return 2;

		case 4:
			return 16;

		case 8:
			return 256;

		default:
			return 0;
	}
}

BOOL CBitmapEx::SaveImageToBitmap(LPCSTR fileName)
{
	BITMAPFILEHEADER bmfHdr; // Header for Bitmap file
	LPBITMAPINFOHEADER lpBI;
	DWORD dwDIBSize;

	if (m_bitmap == NULL) return FALSE;
	lpBI = (LPBITMAPINFOHEADER)m_bitmap;

	if (!IS_WIN30_DIB(lpBI))
	{
		AfxMessageBox("It's an other-stysle DIB");
		return FALSE;
	}

	bmfHdr.bfType = DIB_HEADER_MARKER;  // "BM"

	dwDIBSize = *(LPDWORD)lpBI + PaletteSize((LPSTR)lpBI);  // Partial Calculation

	if ((lpBI->biCompression == BI_RLE8) || (lpBI->biCompression == BI_RLE4))
	{
		dwDIBSize += lpBI->biSizeImage;
	}
	else
	{
		DWORD dwBmBitsSize;  // Size of Bitmap Bits only

		// It's not RLE, so size is Width (DWORD aligned) * Height

		dwBmBitsSize = WIDTHBYTES((lpBI->biWidth)*((DWORD)lpBI->biBitCount)) * lpBI->biHeight;

		dwDIBSize += dwBmBitsSize;

		lpBI->biSizeImage = dwBmBitsSize;
	}

	bmfHdr.bfSize = dwDIBSize + sizeof(BITMAPFILEHEADER);
	bmfHdr.bfReserved1 = 0;
	bmfHdr.bfReserved2 = 0;

	bmfHdr.bfOffBits = (DWORD)sizeof(BITMAPFILEHEADER) + lpBI->biSize
											  + PaletteSize((LPSTR)lpBI);
	CFile file;
	if (!file.Open(fileName, CFile::modeCreate | CFile::modeWrite))
	{
		return (-1); // File Open Error
	}

	file.Write((LPSTR)&bmfHdr, sizeof(BITMAPFILEHEADER));
	file.WriteHuge(lpBI, dwDIBSize);
	return TRUE;
}

void CBitmapEx::DisplayBitmap(HWND hWnd, RECT rc, bool resize)
{
	HDC hdc = GetDC(hWnd);
	DisplayBitmap(hdc, rc.left, rc.top, rc.right-rc.left, rc.bottom-rc.top, resize);
	ReleaseDC(hWnd, hdc);
}

void CBitmapEx::DisplayBitmap(HWND hWnd, int x, int y, int w, int h, bool resize)
{
	HDC hdc = GetDC(hWnd);
	DisplayBitmap(hdc, x, y, w, h, resize);
	ReleaseDC(hWnd, hdc);
}

void CBitmapEx::DisplayBitmap(HDC hdc, RECT rc, bool resize)
{
	DisplayBitmap(hdc, rc.left, rc.top, rc.right-rc.left, rc.bottom-rc.top, resize);
}

void CBitmapEx::DisplayBitmap(HDC hdc, int x, int y, int w, int h, bool resize)
{
	if (m_bitmap == NULL) return;

	LPSTR lpDIB = (LPSTR)m_bitmap;
	if(w == 0) w = DIBWidth(lpDIB);
	if(h == 0) h = DIBHeight(lpDIB);

	LPSTR	lpDIBHdr;            // Pointer to BITMAPINFOHEADER
	LPSTR	lpDIBBits;           // Pointer to DIB bits
	HPALETTE	hPal = NULL;           // Our DIB's palette
	HPALETTE	hOldPal = NULL;        // Previous palette

	lpDIBHdr  = (LPSTR)m_bitmap;
	lpDIBBits = FindDIBBits(lpDIBHdr);

	if (m_palette != NULL)
	{
		hPal = (HPALETTE)m_palette->m_hObject;
		hOldPal = SelectPalette(hdc, hPal, TRUE);
	}

	SetStretchBltMode(hdc, COLORONCOLOR);

	int ret;
	if(resize)
	{
		ret = StretchDIBits(hdc,							// hDC
						x,							// DestX
						y,							// DestY
						w,							// nDestWidth
						h,							// nDestHeight
						0,							// SrcX
						0,							// SrcY
						DIBWidth(lpDIB),			// wSrcWidth
						DIBHeight(lpDIB),			// wSrcHeight
						lpDIBBits,					// lpBits
						(LPBITMAPINFO)lpDIBHdr,		// lpBitsInfo
						DIB_RGB_COLORS,				// wUsage
						SRCCOPY);					// dwROP

	}
	else
	{
		SetDIBitsToDevice(hdc,						// hDC
						x,							// DestX
						y,							// DestY
						w,							// nDestWidth
						h,							// nDestHeight
						0,							// SrcX
						0,							// SrcY
						0,							// nStartScan
						(WORD)DIBHeight(lpDIBHdr),	// nNumScans
						lpDIBBits,					// lpBits
						(LPBITMAPINFO)lpDIBHdr,		// lpBitsInfo
						DIB_RGB_COLORS);			// wUsage
	}
	if (hOldPal != NULL)
	{
		SelectPalette(hdc, hOldPal, TRUE);
	}
	return;
}

void CBitmapEx::ImageTurnLeft()
{
	if(!m_bitmap) return;
	DWORD bmpWidthPixel = DIBWidth((LPSTR)m_bitmap);
	DWORD bmpHeightPixel = DIBHeight((LPSTR)m_bitmap);
	LPSTR	lpBits = FindDIBBits((LPSTR)m_bitmap);

	DWORD bmpWidthByte = bmpWidthPixel*3;
	DWORD bmpWidthLen;
	if(bmpWidthByte/4*4 == bmpWidthByte) bmpWidthLen = bmpWidthByte;
	else bmpWidthLen = ((bmpWidthByte/4)+1)*4;

	DWORD	dibWidthPixel = bmpHeightPixel;
	DWORD	dibWidthByte = dibWidthPixel * 3;
	DWORD	dibHeightPixel = bmpWidthPixel;

	char *lpNewDIB = (char*)malloc(dibWidthByte * dibHeightPixel);
	for(DWORD i=0; i <dibHeightPixel; i++)
	{
		for(DWORD j=0; j<dibWidthPixel; j++)
		{
			DWORD nn = i*(dibWidthPixel*3) + j*3;
			DWORD mm = bmpWidthLen*(bmpHeightPixel-1-j) + i*3;
			memcpy(&lpNewDIB[nn], &lpBits[mm], 3);
		}
	}

	// Save New DIB
	bmpHeightPixel = dibHeightPixel;
	bmpWidthPixel = dibWidthPixel;
	if(dibWidthByte/4*4 == dibWidthByte) bmpWidthLen = dibWidthByte;
	else bmpWidthLen = ((dibWidthByte/4)+1)*4;

	m_bitmap = realloc(m_bitmap, (lpBits - (LPSTR)m_bitmap)+(bmpWidthLen*bmpHeightPixel));
	((BITMAPINFO*)m_bitmap)->bmiHeader.biWidth = bmpWidthPixel;
	((BITMAPINFO*)m_bitmap)->bmiHeader.biHeight = bmpHeightPixel;
	lpBits = FindDIBBits((LPSTR)m_bitmap);
	for(i=0;i<dibHeightPixel;i++)
	{
		DWORD nn = i*bmpWidthLen;
		DWORD mm = i*dibWidthByte;
		memcpy(&lpBits[nn], &lpNewDIB[mm], dibWidthByte); //1Line Copy
	}
	free(lpNewDIB);
}

void CBitmapEx::ImageTurnRight()
{
	if(!m_bitmap) return;
	DWORD bmpWidthPixel = DIBWidth((LPSTR)m_bitmap);
	DWORD bmpHeightPixel = DIBHeight((LPSTR)m_bitmap);
	LPSTR	lpBits = FindDIBBits((LPSTR)m_bitmap);

	DWORD bmpWidthByte = bmpWidthPixel*3;
	DWORD bmpWidthLen;
	if(bmpWidthByte/4*4 == bmpWidthByte) bmpWidthLen = bmpWidthByte;
	else bmpWidthLen = ((bmpWidthByte/4)+1)*4;

	DWORD	dibWidthPixel = bmpHeightPixel;
	DWORD	dibWidthByte = dibWidthPixel * 3;
	DWORD	dibHeightPixel = bmpWidthPixel;

	char *lpNewDIB = (char*)malloc(dibWidthByte * dibHeightPixel);
	for(DWORD i=0; i <dibHeightPixel; i++)
	{
		for(DWORD j=0; j<dibWidthPixel; j++)
		{
			DWORD nn = i*(dibWidthPixel*3) + j*3;
			DWORD mm = j*bmpWidthLen + (bmpWidthPixel-i-1)*3;
			memcpy(&lpNewDIB[nn], &lpBits[mm], 3);
		}
	}

	// Save New DIB
	bmpHeightPixel = dibHeightPixel;
	bmpWidthPixel = dibWidthPixel;
	if(dibWidthByte/4*4 == dibWidthByte) bmpWidthLen = dibWidthByte;
	else bmpWidthLen = ((dibWidthByte/4)+1)*4;

	m_bitmap = realloc(m_bitmap, (lpBits - (LPSTR)m_bitmap)+(bmpWidthLen*bmpHeightPixel));
	((BITMAPINFO*)m_bitmap)->bmiHeader.biWidth = bmpWidthPixel;
	((BITMAPINFO*)m_bitmap)->bmiHeader.biHeight = bmpHeightPixel;
	lpBits = FindDIBBits((LPSTR)m_bitmap);
	for(i=0;i<dibHeightPixel;i++)
	{
		DWORD nn = i*bmpWidthLen;
		DWORD mm = i*dibWidthByte;
		memcpy(&lpBits[nn], &lpNewDIB[mm], dibWidthByte); //1Line Copy
	}
	free(lpNewDIB);
}

void CBitmapEx::ImageTurnBottom()
{
	if(!m_bitmap) return;
	DWORD bmpWidthPixel = DIBWidth((LPSTR)m_bitmap);
	DWORD bmpHeightPixel = DIBHeight((LPSTR)m_bitmap);
	LPSTR	lpBits = FindDIBBits((LPSTR)m_bitmap);

	DWORD bmpWidthByte = bmpWidthPixel*3;
	DWORD bmpWidthLen;
	if(bmpWidthByte/4*4 == bmpWidthByte) bmpWidthLen = bmpWidthByte;
	else bmpWidthLen = ((bmpWidthByte/4)+1)*4;

	DWORD	dibWidthPixel = bmpWidthPixel;
	DWORD	dibWidthByte = dibWidthPixel * 3;
	DWORD	dibHeightPixel = bmpHeightPixel;

	char *lpNewDIB = (char*)malloc(dibWidthByte * dibHeightPixel);
	for(DWORD i=0; i <dibHeightPixel; i++)
	{
		for(DWORD j=0; j<dibWidthPixel; j++)
		{
			DWORD nn = i*(dibWidthPixel*3) + j*3;
			DWORD mm = ((dibHeightPixel-i-1)*bmpWidthLen) + j*3;
			memcpy(&lpNewDIB[nn], &lpBits[mm], 3);
		}
	}

	// Save New DIB
	bmpHeightPixel = dibHeightPixel;
	if(dibWidthByte/4*4 == dibWidthByte) bmpWidthLen = dibWidthByte;
	else bmpWidthLen = ((dibWidthByte/4)+1)*4;

	m_bitmap = realloc(m_bitmap, (lpBits - (LPSTR)m_bitmap)+(bmpWidthLen*bmpHeightPixel));
	lpBits = FindDIBBits((LPSTR)m_bitmap);
	for(i=0;i<dibHeightPixel;i++)
	{
		DWORD nn = i*bmpWidthLen;
		DWORD mm = i*dibWidthByte;
		memcpy(&lpBits[nn], &lpNewDIB[mm], dibWidthByte); //1Line Copy
	}
	free(lpNewDIB);
}

void CBitmapEx::CaptureBitmap(HWND hWnd, int x, int y, int w, int h)
{
	HBITMAP hOldBitmap;
	HDC hdc, hMemDC;

    // 메모리 DC를 만들고 메모리 비트맵을 선택한다.
    hdc=GetDC(hWnd);
    hMemDC=CreateCompatibleDC(hdc);
    HBITMAP g_MemBit=CreateCompatibleBitmap(hdc, w, h);
    if(g_MemBit == NULL) return;

	hOldBitmap=(HBITMAP)SelectObject(hMemDC,g_MemBit);
    // 메모리 비트맵으로 복사한다.
    BitBlt(hMemDC, 0, 0, w, h, hdc, x, y, SRCCOPY);
    SelectObject(hMemDC,hOldBitmap);
    DeleteDC(hMemDC);

	// HBITMAP을 파일로 저장
    BITMAPINFOHEADER ih;
    BITMAP	bit;
    BITMAPINFO *pih;
    int PalSize;
    
    // 비트맵 정보로부터 정보 구조체를 초기화한다.
    GetObject(g_MemBit,sizeof(BITMAP),&bit);
    ih.biSize			= sizeof(BITMAPINFOHEADER);
    ih.biWidth			= bit.bmWidth;
    ih.biHeight			= bit.bmHeight;
    ih.biPlanes			= 1;
    ih.biBitCount		= bit.bmPlanes*bit.bmBitsPixel;
    if (ih.biBitCount > 8) ih.biBitCount=24;
    ih.biCompression	= BI_RGB;
    ih.biSizeImage		= 0;
    ih.biXPelsPerMeter	= 0;
    ih.biYPelsPerMeter	= 0;
    ih.biClrUsed		= 0;
    ih.biClrImportant	= 0;

    // 정보 구조체 + 팔레트 크기만큼 메모리를 할당하고 이 버퍼에 
    // 정보 구조체를 복사한다.
    PalSize = (ih.biBitCount==24 ? 0 : 1<<ih.biBitCount) * sizeof(RGBQUAD);
    pih = (BITMAPINFO *)malloc(ih.biSize + PalSize);
    pih->bmiHeader=ih;

    // 비트맵의 크기를 구한다.
    GetDIBits(hdc, g_MemBit, 0, bit.bmHeight, NULL, pih, DIB_RGB_COLORS);
    ih = pih->bmiHeader;

    // 비트맵 크기가 구해지지 않았을 경우 수작업으로 직접 계산한다.
    if (ih.biSizeImage == 0) {
        ih.biSizeImage=((((ih.biWidth*ih.biBitCount)+31) & ~31) >> 3) * ih.biHeight;
    }

    // 래스터 데이터를 읽기위해 메모리를 재할당한다.
    m_bmpLen = ih.biSize+PalSize+ih.biSizeImage;
    pih=(BITMAPINFO *)realloc(pih, m_bmpLen);

    // 래스터 데이터를 읽어들인다.
    GetDIBits(hdc,g_MemBit,0,bit.bmHeight,(PBYTE)pih+ih.biSize+PalSize,pih,DIB_RGB_COLORS);

	m_bitmap = realloc(m_bitmap, m_bmpLen);
	memcpy(m_bitmap, pih, m_bmpLen);

	ReleaseDC(hWnd, hdc);
}

