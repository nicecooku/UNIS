#ifndef DDRAWAPI_H
#define  DDRAWAPI_H

//#ifdef __cplusplus
//extern "C" {
//#endif


#define	DDRAW_OK		0
#define	DDRAW_ERR		(-1)


/**********************************************************
 * DDX_Xxx 관련 함수..
 **********************************************************/
BOOL	DDX_IsInit(void);
DWORD	DDX_Init(HWND hWnd);
DWORD	DDX_Term(void);
DWORD	DDX_Update(RECT *rcDest = NULL);
DWORD	DDX_FillColor(RECT *rcDest, COLORREF color);
DWORD   DDX_ScaleImagePlane(LPBYTE *lpBuf, int *pPitch, RECT *rcSrc, RECT *rcDest, BOOL bField=FALSE);
DWORD	DDX_UpdateSize(void);
DWORD	DDX_GetDC(HDC *pDC);
DWORD	DDX_ReleaseDC(HDC hDC);
HWND	DDX_GetHWnd(void);
DWORD   DDX_DrawCellImage(int nCell, LPBYTE *lpBuf, int *pPitch, RECT *rcSrc, RECT *rcDest, BOOL bField=FALSE);
void	DDX_ReleaseImage();

BOOL	DDX2_IsInit(void);
DWORD	DDX2_Init(HWND hWnd);
DWORD	DDX2_Term(void);
DWORD	DDX2_Update(RECT *rcDest = NULL);
DWORD	DDX2_FillColor(RECT *rcDest, COLORREF color);
DWORD   DDX2_ScaleImagePlane(LPBYTE *lpBuf, int *pPitch, RECT *rcSrc, RECT *rcDest, BOOL bField=FALSE);
DWORD	DDX2_UpdateSize(void);
DWORD	DDX2_GetDC(HDC *pDC);
DWORD	DDX2_ReleaseDC(HDC hDC);

//#ifdef __cplusplus
//}
//#endif

#endif   // CAPBOARDLIB_H

