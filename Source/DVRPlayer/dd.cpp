#include "stdafx.h"


#include <windows.h>
#include <stdio.h>
#include "ddrawoverlay.h"
#include "ddrawapi.h"

CDDrawOverlay * g_pDDOverlay= NULL ;
//CDXVideoPort *  g_pDxVideoPort = NULL;
BOOL		g_DDAlive = FALSE;



/**********************************************************
 * DDX_Xxx 관련 함수..
 **********************************************************/
#include "DDx.h"
static CDDx		m_ddx;

BOOL	DDX_IsInit(void)
{
	return m_ddx.m_lpDD != NULL;
}

DWORD	DDX_Init(HWND hWnd)
{
	if (m_ddx.m_lpDD != NULL)
		return DDRAW_OK;
	if (m_ddx.InitDDraw(hWnd) == TRUE)
		return DDRAW_OK;
	else
		return DDRAW_ERR;
}

DWORD	DDX_Term(void)
{
	m_ddx.Destroy();
	return DDRAW_OK;
}

DWORD	DDX_Update(RECT *rcDest)
{
	if (m_ddx.Update(rcDest) == TRUE)
		return DDRAW_OK;
	else
		return DDRAW_ERR;
}

DWORD	DDX_FillColor(RECT *rcDest, COLORREF color)
{
	m_ddx.FillColor(rcDest, (DWORD)color);
	return DDRAW_OK;
}

DWORD   DDX_ScaleImagePlane(LPBYTE *lpBuf, int *pPitch, RECT *rcSrc, RECT *rcDest, BOOL bField)
{
	if (m_ddx.ScaleImagePlane(lpBuf, pPitch, rcSrc->right-rcSrc->left, rcSrc->bottom-rcSrc->top, rcDest, bField) == TRUE)
		return DDRAW_OK;
	else
		return DDRAW_ERR;
}

DWORD	DDX_UpdateSize(void)
{
	if (m_ddx.ReInitDDrawOffScr() == TRUE)
		return DDRAW_OK;
	else
		return DDRAW_ERR;
}

DWORD   DDX_DrawCellImage(int nCell, LPBYTE *lpBuf, int *pPitch, RECT *rcSrc, RECT *rcDest, BOOL bField)
{
	if (m_ddx.DrawCellImage(nCell, lpBuf, pPitch, rcSrc->right-rcSrc->left, rcSrc->bottom-rcSrc->top, rcDest, bField) == TRUE)
		return DDRAW_OK;
	else
		return DDRAW_ERR;
}

void	DDX_ReleaseImage()
{
	m_ddx.ReleaseImage();
}

#if 0
DWORD	DDX_GetDC(HDC *pDC)
{
//	m_ddx.m_lpOff->
	if (m_ddx.m_lpOff && m_ddx.m_lpOff->GetDC(pDC) == DD_OK)
		return DDRAW_OK;
	else
		return DDRAW_ERR;
}

DWORD	DDX_ReleaseDC(HDC hDC)
{
	if (m_ddx.m_lpOff)
		m_ddx.m_lpOff->ReleaseDC(hDC);
	return DDRAW_OK;
}
#endif

static CDDx		m_ddx2;

BOOL	DDX2_IsInit(void)
{
	return m_ddx2.m_lpDD != NULL;
}

DWORD	DDX2_Init(HWND hWnd)
{
	if (m_ddx2.m_lpDD != NULL)
		return DDRAW_OK;
	if (m_ddx2.InitDDraw(hWnd) == TRUE)
		return DDRAW_OK;
	else
		return DDRAW_ERR;
}

DWORD	DDX2_Term(void)
{
	m_ddx2.Destroy();
	return DDRAW_OK;
}

DWORD	DDX2_Update(RECT *rcDest)
{
	static BOOL bFirst = TRUE;
	m_ddx2.Update2(rcDest);
	if (bFirst)
	{
		m_ddx2.Update2(rcDest);
		bFirst = FALSE;
	}
//	m_ddx2.DDrawDraw();
	return DDRAW_OK;
}

DWORD	DDX2_FillColor(RECT *rcDest, COLORREF color)
{
	m_ddx2.FillColor(rcDest, (DWORD)color);
	return DDRAW_OK;
}

DWORD   DDX2_ScaleImagePlane(LPBYTE *lpBuf, int *pPitch, RECT *rcSrc, RECT *rcDest, BOOL bField)
{
	if (m_ddx2.ScaleImagePlane(lpBuf, pPitch, rcSrc->right-rcSrc->left, rcSrc->bottom-rcSrc->top, rcDest, bField) == TRUE)
		return DDRAW_OK;
	else
		return DDRAW_ERR;
}

DWORD	DDX2_UpdateSize(void)
{
	if (m_ddx2.ReInitDDrawOffScr() == TRUE)
		return DDRAW_OK;
	else
		return DDRAW_ERR;
}

DWORD	DDX_GetDC(HDC *pDC)
{
//	m_ddx2.m_lpOff->
	if (m_ddx2.m_lpOff && m_ddx2.m_lpOff->GetDC(pDC) == DD_OK)
		return DDRAW_OK;
	else if (m_ddx.m_lpOff && m_ddx.m_lpOff->GetDC(pDC) == DD_OK)
		return DDRAW_OK;
	else
		return DDRAW_ERR;
}

DWORD	DDX_ReleaseDC(HDC hDC)
{
	if (m_ddx2.m_lpOff)
		m_ddx2.m_lpOff->ReleaseDC(hDC);
	else if (m_ddx.m_lpOff)
		m_ddx.m_lpOff->ReleaseDC(hDC);
	return DDRAW_OK;
}


HWND	DDX_GetHWnd(void)
{
	if (m_ddx.m_lpOff)
		return m_ddx.GetHWnd();
	return NULL;
}
