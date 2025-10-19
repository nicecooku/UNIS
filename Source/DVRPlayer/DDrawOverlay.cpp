/*
 * DDrawOverlay.cpp
 */
#include "stdafx.h"


#include <afxwin.h> 		// MFC core and standard components
#include <afxmt.h>
#include <windows.h>
#include <objbase.h>
#include <initguid.h>
#include <setupapi.h>
#include <winioctl.h>
#include <assert.h>

//#include "stdafx.h"
#include "DDrawOverlay.h"
#include "mmx_memcpy.h"

#define RED_Y		   65
#define RED_CB		   100
#define RED_CR		   212

#define BLUE_Y			35
#define BLUE_CB 	   212
#define BLUE_CR 	   114

#define GREEN_Y 	   112
#define GREEN_CB	   72
#define GREEN_CR	   58


static CMutex					m_mutexScale(FALSE, "Scale");


//
// CDDrawOverlay
//
CDDrawOverlay::CDDrawOverlay()
{
	m_hWnd			= NULL; 	
	m_pDD			= NULL;
	m_pDDSPrimary	= NULL;
	m_pDDSOverlay	= NULL;
	
	
	memset(&m_rcDisp, 0, sizeof(m_rcDisp));
	m_lpBackSurface = NULL;
	
	
}

CDDrawOverlay::~CDDrawOverlay()
{
	CloseDDraw();
}


//
// Initialize
//
DWORD CDDrawOverlay::Initialize(HWND hWnd, DWORD dwFourCC, 
								int FbWidth, int FbHeight, 
								COLORREF crefRGB)
{
	DWORD		dwRv;
	
	m_hWnd = hWnd;
	::GetClientRect(hWnd, &m_rcRestore);
	
	::GetClientRect(hWnd, &m_rcDisp);
	
	dwRv = dw_ObjectOpen(hWnd, FbWidth, FbHeight, dwFourCC);
	
	if (dwRv != DDIOPN_RET_SUCCESS)
		return dwRv;
	
	SetOverlayColorKey(crefRGB);
	
	m_nFbWidth = FbWidth;
	m_nFbHeight = FbHeight;
	m_nSrcWidth = FbWidth;
	m_nSrcHeight = FbHeight;
	
	m_bDDOpen = 1;
	
	OverlayFill(BLACK_Y, BLACK_CB, BLACK_CR);
//	OverlayFill(GREEN_Y, GREEN_CB, GREEN_CR);

	
	RECT rcWnd;
	GetWindowRect(hWnd, &rcWnd);
	bl_OverlayShow(&m_rcDisp, &rcWnd);
	
	return DDIOPN_RET_SUCCESS;
}


void CDDrawOverlay::CloseDDraw()
{
	//	bl_OverlayAreaUpdateA(FALSE);
	ObjectClose();
	m_bDDOpen = 0;
}

//
// UpdateOverlay
//	Description
//		When window moved, call this function
//
BOOL CDDrawOverlay::UpdateOverlay(HWND hWnd)
{
	RECT rcWnd;
	if (hWnd == NULL)
		hWnd = m_hWnd;
	GetWindowRect(hWnd, &rcWnd);

	int nWidth = rcWnd.right - rcWnd.left;
	int nHeight = rcWnd.bottom - rcWnd.top;

	RECT rcSrc, rcDst;
	SetRect(&rcSrc, 0, 0, m_nFbWidth, m_nFbHeight);
	::GetClientRect(hWnd, &rcDst);
	m_hrsltRET = m_pDDSOverlay->UpdateOverlay(&rcSrc, m_pDDSPrimary, &rcWnd,
		DDOVER_SHOW | DDOVER_DDFX | DDOVER_KEYDESTOVERRIDE,
		&m_OverlayFX);
	return TRUE;
}



BOOL CDDrawOverlay::UpdateOverlayEx(HWND hWnd, int nSrcWidth, int nSrcHeight)
{
	RECT rcWnd;
	if (hWnd == NULL)
		hWnd = m_hWnd;
	GetWindowRect(hWnd, &rcWnd);

	int nWidth = rcWnd.right - rcWnd.left;
	int nHeight = rcWnd.bottom - rcWnd.top;

	if (nSrcWidth < 0)
		nSrcWidth = m_nSrcWidth;
	else
		m_nSrcWidth = nSrcWidth;

	if (nSrcHeight < 0)
		nSrcHeight = m_nSrcHeight;
	else
		m_nSrcHeight = nSrcHeight;



	if (nSrcWidth > m_nFbWidth)
		nSrcWidth = m_nFbWidth;
	if (nSrcHeight > m_nFbHeight)
		nSrcHeight = m_nFbHeight;

	RECT rcSrc, rcDst;
	SetRect(&rcSrc, 0, 0, nSrcWidth, nSrcHeight);
	::GetClientRect(hWnd, &rcDst);
	m_hrsltRET = m_pDDSOverlay->UpdateOverlay(&rcSrc, m_pDDSPrimary, &rcWnd,
		DDOVER_SHOW | DDOVER_DDFX | DDOVER_KEYDESTOVERRIDE,
		&m_OverlayFX);
	return TRUE;
}


void CDDrawOverlay::ScaleImagePlane(LPBYTE *lpBuf, int *pPitch, RECT *pRcSrc, RECT *pRcDest)
{
	if(m_pDDSOverlay == NULL)
		return ;

	m_mutexScale.Lock();

	HRESULT hRslt;
	DDSURFACEDESC2 Desc;
	Desc.dwSize = sizeof(Desc);

	RECT rc;
	if (pRcDest == NULL)
	{
		::GetClientRect(m_hWnd, &rc);
		pRcDest = &rc;
	}
	
	SHORT nWidth	= pRcSrc->right - pRcSrc->left;
	SHORT nHeight	= pRcSrc->bottom - pRcSrc->top;
	
	
	
	// Lock the surface for writing
	hRslt = m_lpBackSurface->Lock(NULL, &Desc, DDLOCK_WAIT, NULL);
	if(hRslt != DD_OK)
	{
		m_mutexScale.Unlock();
		if(hRslt == DDERR_SURFACELOST)
			return ;
		return ;
	}
	
	LPBYTE lpDest = (LPBYTE)Desc.lpSurface;
	LPBYTE lpSource = lpBuf[0];
	int dwPitch = Desc.lPitch;
	int dwAdd = pPitch[0];
	int h;
	// Y
	for(h=0; h<nHeight; h++)
	{
		memcpy(lpDest,lpSource, nWidth);
		lpDest += dwPitch;
		lpSource += dwAdd;
	}

	if (m_dwFourCC == MKFOURCC('N','V','1','2'))
	{
		LPBYTE cbbuf = lpBuf[2];
		LPBYTE crbuf = lpBuf[1];

//		TRACE("ScaleImagePlane.. NV12\n");

		// Cb
		lpDest = (LPBYTE)Desc.lpSurface + Desc.lPitch*m_nFbHeight; 
		dwPitch = Desc.lPitch;
		dwAdd = pPitch[2];
		for(h=0; h<(nHeight/2); h++)
		{
			int x;
			for (x=0; x<dwAdd; x++)
			{
				lpDest[(x<<1)+0] = crbuf[x];
				lpDest[(x<<1)+1] = cbbuf[x];
			}
			lpDest += dwPitch;
			cbbuf += dwAdd;
			crbuf += dwAdd;
		}
	}
	else
	{
//		TRACE("ScaleImagePlane.. YV12 m_nFbHeight:%d lPitch:%d pRcDst(%d, %d)\n", \
			m_nFbHeight, Desc.lPitch, pRcDest->left, pRcDest->top);

		// Cb
//		lpDest = (LPBYTE)Desc.lpSurface + Desc.lPitch*m_nFbHeight;
		lpDest = (LPBYTE)Desc.lpSurface + Desc.lPitch*Desc.dwHeight;
		lpSource = lpBuf[2];
		dwPitch = Desc.lPitch/2;
		dwAdd = pPitch[2];
		for(h=0; h<(nHeight/2); h++)
		{
			memcpy(lpDest, lpSource, nWidth>>1);
			lpDest += dwPitch;
			lpSource += dwAdd;
		}

		// Cr
		lpDest = (LPBYTE)Desc.lpSurface + (Desc.lPitch*Desc.dwHeight) + (Desc.lPitch*Desc.dwHeight)/4;
		lpSource = lpBuf[1];
		dwPitch = Desc.lPitch/2;
		dwAdd = pPitch[1];
		for(h=0; h<(nHeight/2); h++)
		{
			memcpy(lpDest, lpSource, nWidth>>1);
			lpDest += dwPitch;
			lpSource += dwAdd;
		}
	}
	
	// Finished writing to the surface, so unlock it
	hRslt = m_lpBackSurface->Unlock (NULL);
	hRslt = m_pDDSOverlay->Blt(pRcDest, m_lpBackSurface, pRcSrc, DDBLT_WAIT, NULL);

	m_mutexScale.Unlock();
}


//==========================================================================
// DirectDraw7 Interface
//==========================================================================

//---------------------------------------------------------------------------
//	DIRECT-DRAW7 MAIN OBJECT
//---------------------------------------------------------------------------
BOOL CDDrawOverlay::bl_DDrawOpen(HWND hwndArg)
{
	if (hwndArg == NULL) return FALSE;
	if (m_pDD != NULL) return FALSE;
	
	//m_hrsltRET = DirectDrawCreateEx(NULL, (void **)&m_pDD, IID_IDirectDraw7, NULL); 
	
	if (m_hrsltRET != DD_OK) return FALSE;
	
	m_hrsltRET = m_pDD->SetCooperativeLevel(hwndArg, DDSCL_NORMAL);
	if (m_hrsltRET != DD_OK) return FALSE;	
	
	return TRUE;
}

void CDDrawOverlay::DDrawClose()
{
	if (m_pDD)
	{
		m_pDD->Release();
		m_pDD = NULL;		
	}
}


//---------------------------------------------------------------------------
//	DIRECT-DRAW7 PRIMARY SURFACE OBJECT
//---------------------------------------------------------------------------
BOOL CDDrawOverlay::bl_PrimaryOpen()
{
	::ZeroMemory(&m_DDSD, sizeof(m_DDSD));	
	m_DDSD.dwSize			= sizeof(m_DDSD);
	m_DDSD.dwFlags			= DDSD_CAPS;
	m_DDSD.ddsCaps.dwCaps	= DDSCAPS_PRIMARYSURFACE;
	
	if(m_pDD == NULL) return FALSE;
	
	m_hrsltRET = m_pDD->CreateSurface(&m_DDSD, &m_pDDSPrimary, NULL);
	if (m_hrsltRET != DD_OK) return FALSE;
	
	return TRUE;
}

void CDDrawOverlay::PrimaryClose()
{	
	if (m_pDDSPrimary)
	{
		m_pDDSPrimary->Release();
		m_pDDSPrimary = NULL;		
	}	
}

//---------------------------------------------------------------------------
//	DIRECT-DRAW7 OVERLAY SURFACE CHECK
//---------------------------------------------------------------------------
BOOL CDDrawOverlay::bl_ISOverlaySupport()
{
	::ZeroMemory(&m_DDCAPS, sizeof(m_DDCAPS));
	m_DDCAPS.dwSize = sizeof(m_DDCAPS);
	
	if (m_pDD->GetCaps(&m_DDCAPS, 0)) return FALSE; 
	if (!(m_DDCAPS.dwCaps & DDCAPS_OVERLAY)) return FALSE;
	if (!(m_DDCAPS.dwCKeyCaps & DDCKEYCAPS_DESTOVERLAY)) return FALSE;
	
	if (m_DDCAPS.dwCaps & DDCAPS_OVERLAYSTRETCH)
	{
		m_dwMinOverlayStretch	= m_DDCAPS.dwMinOverlayStretch;
		m_dwMaxOverlayStretch	= m_DDCAPS.dwMaxOverlayStretch;
	}
	else
	{				
		m_dwMinOverlayStretch	= 1000;
		m_dwMaxOverlayStretch	= 1000;
	}
	if ((m_dwMaxOverlayStretch < 1000) && (m_dwMaxOverlayStretch != 0)) return FALSE;	
	if ((m_dwMinOverlayStretch > 1000) && (m_dwMinOverlayStretch != 0)) return FALSE;
	
	if (m_DDCAPS.dwCaps & DDCAPS_ALIGNBOUNDARYDEST) m_dwAlignBoundaryDst = m_DDCAPS.dwAlignBoundaryDest;
	else m_dwAlignBoundaryDst	= 0;		
	if (m_DDCAPS.dwCaps & DDCAPS_ALIGNBOUNDARYSRC)	m_dwAlignBoundarySrc = m_DDCAPS.dwAlignBoundarySrc; 	
	else m_dwAlignBoundarySrc	= 0;		
	if (m_DDCAPS.dwCaps & DDCAPS_ALIGNSIZEDEST) 	m_dwAlignSizeDst	 = m_DDCAPS.dwAlignSizeDest;
	else m_dwAlignSizeDst		= 0;
	if (m_DDCAPS.dwCaps & DDCAPS_ALIGNSIZESRC)		m_dwAlignSizeSrc	 = m_DDCAPS.dwAlignSizeSrc;
	else m_dwAlignSizeSrc		= 0;
	
	return TRUE;
}


//---------------------------------------------------------------------------
//	DIRECT-DRAW7 OVERLAY SURFACE OBJECT
//---------------------------------------------------------------------------
BOOL CDDrawOverlay::bl_OverlayOpen(
								   DWORD dwFbWidth, DWORD dwFbHeight, DWORD dwFormat)
{
	//	if (dwDispWidth & 7) return FALSE;
//	if (dwFormat >= 2)	return FALSE;
	
	::ZeroMemory(&m_DDSD, sizeof(m_DDSD));
	m_DDSD.dwSize			= sizeof(m_DDSD);
	m_DDSD.dwFlags			= DDSD_CAPS | DDSD_HEIGHT | DDSD_WIDTH | DDSD_PIXELFORMAT;
	m_DDSD.ddsCaps.dwCaps	= DDSCAPS_OVERLAY;
	m_DDSD.ddsCaps.dwCaps  |= DDSCAPS_VIDEOMEMORY;

	m_DDSD.dwWidth			= dwFbWidth;
	m_DDSD.dwHeight 		= dwFbHeight;
	m_DDSD.ddpfPixelFormat.dwSize = sizeof(DDPIXELFORMAT);

	switch (m_dwFourCC)
	{
	case MKFOURCC('Y','U','Y','2'):
		m_DDSD.ddpfPixelFormat.dwFlags = DDPF_FOURCC | DDPF_YUV;
		m_DDSD.ddpfPixelFormat.dwYUVBitCount = 16;
		break;
	case MKFOURCC('Y','V','1','2'):
	case MKFOURCC('N','V','1','2'):
		m_DDSD.ddpfPixelFormat.dwFlags = DDPF_FOURCC | DDPF_YUV;
		m_DDSD.ddpfPixelFormat.dwYUVBitCount = 12;
		break;
	default:
		m_DDSD.ddpfPixelFormat.dwFlags = DDPF_FOURCC | DDPF_RGB;
		m_DDSD.ddpfPixelFormat.dwRGBBitCount = 24;
		break;
	}
	m_DDSD.ddpfPixelFormat.dwFourCC = m_dwFourCC;
	
	if(m_pDD == NULL)
		return FALSE;
	
	m_hrsltRET = m_pDD->CreateSurface(&m_DDSD, &m_pDDSOverlay, NULL);
	if (m_hrsltRET != DD_OK)
	{
	/*		  switch(m_hrsltRET)
	{
	case DERR_INVALIDOBJECT:	break;
	case DERR_INVALIDPARAMS:	break;
	case DERR_OUTOFVIDEOMEMORY: break;
	}
		*/
		return FALSE;
	}
	else
	{
		if (bl_CreateOffsetSurface(dwFbWidth, dwFbHeight) != TRUE || m_lpBackSurface == NULL)
		{
			return FALSE;
		}
	}
	
	::ZeroMemory(&m_DDSD, sizeof(m_DDSD));
	m_DDSD.dwSize			= sizeof(m_DDSD);
	
	if(m_pDDSOverlay == NULL)
		return FALSE;
	
	
	return TRUE;
}

LPVOID CDDrawOverlay::GetOverlaySurface(DWORD &lPitch)
{
	
	DDSURFACEDESC2	Desc;
	::ZeroMemory(&Desc, sizeof(Desc));
	Desc.dwSize = sizeof(Desc);
	
	m_pDDSOverlay->Lock(NULL, &Desc,
								DDLOCK_SURFACEMEMORYPTR | DDLOCK_WAIT,
								NULL);
	m_pDDSOverlay->Unlock(NULL);
	
	lPitch = Desc.lPitch;
	return Desc.lpSurface;
}


void CDDrawOverlay::OverlayFill(UCHAR y, UCHAR cb, UCHAR cr)
{
	DDSURFACEDESC2	Desc;
	::ZeroMemory(&Desc, sizeof(Desc));
	Desc.dwSize = sizeof(Desc);
	
	if(m_pDDSOverlay == NULL)
		return ;
	
	m_pDDSOverlay->Lock(NULL, &Desc, DDLOCK_SURFACEMEMORYPTR, NULL);
	LPBYTE lpDest = (LPBYTE)Desc.lpSurface;
	
	BYTE bwFill[4];
	
	//hans
	switch (m_dwFourCC)
	{
	case MKFOURCC('Y','V','1','2'):
		{
			// Y
			lpDest = (LPBYTE)Desc.lpSurface;
			memset(lpDest, y, Desc.lPitch*m_nFbHeight);
			lpDest = (LPBYTE)Desc.lpSurface + Desc.lPitch*m_nFbHeight;
			memset(lpDest, cr, Desc.lPitch*m_nFbHeight/4);
			lpDest = (LPBYTE)Desc.lpSurface + Desc.lPitch*m_nFbHeight + (Desc.lPitch*m_nFbHeight)/4;
			memset(lpDest, cb, Desc.lPitch*m_nFbHeight/4);
		}
		break;
	case MKFOURCC('N','V','1','2'):
		{
			// Y
			lpDest = (LPBYTE)Desc.lpSurface;
			memset(lpDest, y, Desc.lPitch*m_nFbHeight);
			lpDest = (LPBYTE)Desc.lpSurface + Desc.lPitch*m_nFbHeight;
			memset(lpDest, cr, Desc.lPitch*m_nFbHeight/2);
		}
		break;
	case MKFOURCC('Y','U','Y','2'):
		{
			bwFill[0] = y;		// Y
			bwFill[1] = cb; // U
			bwFill[2] = y;		// Y
			bwFill[3] = cr; // V
			for(DWORD h=0; h<m_nFbHeight; h++)
			{
				for(int w=0; w<Desc.lPitch; w+=4)
				{
					lpDest[0] = bwFill[0];
					lpDest[1] = bwFill[1];
					lpDest[2] = bwFill[2];
					lpDest[3] = bwFill[3];
					lpDest += 4;
				}
			}
		}
		break;
	case MKFOURCC('U','Y','V','Y'):
		{
			bwFill[0] = cb; // U
			bwFill[1] = y;		// Y
			bwFill[2] = cr; // V
			bwFill[3] = y;		// Y
			for(DWORD h=0; h<m_nFbHeight; h++)
			{
				for(int w=0; w<Desc.lPitch; w+=4)
				{
					lpDest[0] = bwFill[0];
					lpDest[1] = bwFill[1];
					lpDest[2] = bwFill[2];
					lpDest[3] = bwFill[3];
					lpDest += 4;
				}
			}
		}
		break;
	}
	
	m_pDDSOverlay->Unlock(NULL);
}

void CDDrawOverlay::OverlayClose()
{
	if (m_pDDSOverlay)
	{
		m_pDDSOverlay->Release();
		m_pDDSOverlay = NULL;		
	}
}


void CDDrawOverlay::OverlayGetImage(UCHAR *y, UCHAR *cb, UCHAR *cr)
{
	DDSURFACEDESC2	Desc;
	::ZeroMemory(&Desc, sizeof(Desc));
	Desc.dwSize = sizeof(Desc);
	
	if(m_pDDSOverlay == NULL)
		return ;
	
	m_pDDSOverlay->Lock(NULL, &Desc, DDLOCK_SURFACEMEMORYPTR, NULL);
	LPBYTE lpDest = (LPBYTE)Desc.lpSurface;
	
	BYTE bwFill[4];
	
	//hans
	switch (m_dwFourCC)
	{
	case MKFOURCC('Y','V','1','2'):
		{
			// Y
			lpDest = (LPBYTE)Desc.lpSurface;
			DWORD h;
			for(h=0; h<m_nSrcHeight; h++)
			{
				memcpy(y, lpDest, m_nSrcWidth);
				y += m_nSrcWidth;
				lpDest += Desc.lPitch;
			}
			lpDest = (LPBYTE)Desc.lpSurface + Desc.lPitch*m_nFbHeight;
			for(h=0; h<m_nSrcHeight/2; h++)
			{
				memcpy(cr, lpDest, m_nSrcWidth/2);
				cr += m_nSrcWidth/2;
				memcpy(cr, lpDest, m_nSrcWidth/2);
				cr += m_nSrcWidth/2;
				lpDest += Desc.lPitch/2;
			}
			lpDest = (LPBYTE)Desc.lpSurface + Desc.lPitch*m_nFbHeight + (Desc.lPitch*m_nFbHeight)/4;
			for(h=0; h<m_nSrcHeight/2; h++)
			{
				memcpy(cb, lpDest, m_nSrcWidth/2);
				cb += m_nSrcWidth/2;
				memcpy(cb, lpDest, m_nSrcWidth/2);
				cb += m_nSrcWidth/2;
				lpDest += Desc.lPitch/2;
			}
		}
		break;
#if 1
	case MKFOURCC('N','V','1','2'):
		{
			// Y
			lpDest = (LPBYTE)Desc.lpSurface;
			DWORD h;
			for(h=0; h<m_nSrcHeight; h++)
			{
				memcpy(y, lpDest, m_nSrcWidth);
				y += m_nSrcWidth;
				lpDest += Desc.lPitch;
			}
			lpDest = (LPBYTE)Desc.lpSurface + Desc.lPitch*m_nFbHeight;
			for(h=0; h<m_nSrcHeight/2; h++)
			{
				int x;
				for (x=0; x<m_nSrcWidth/2; x++)
				{
					cr[x] = lpDest[(x<<1)+1];
					cb[x] = lpDest[(x<<1)+0];
				}
				cr += m_nSrcWidth/2;
				cb += m_nSrcWidth/2;
				memcpy(cr, cr-m_nSrcWidth/2, m_nSrcWidth/2);
				memcpy(cb, cb-m_nSrcWidth/2, m_nSrcWidth/2);
				cr += m_nSrcWidth/2;
				cb += m_nSrcWidth/2;

				lpDest += Desc.lPitch;
			}
		}
		break;
#endif
	case MKFOURCC('Y','U','Y','2'):
		{
			for(DWORD h=0; h<m_nSrcHeight; h++)
			{
				for(int w=0; w<Desc.lPitch; w+=4)
				{
					y[h*m_nSrcWidth + w/2] = lpDest[0];
					cb[h*m_nSrcWidth/2 + w/4] = lpDest[1];
					y[h*m_nSrcWidth + w/2] = lpDest[2];
					cr[h*m_nSrcWidth/2 + w/4] = lpDest[3];
					lpDest += 4;
				}
			}
		}
		break;
	case MKFOURCC('U','Y','V','Y'):
		{
			for(DWORD h=0; h<m_nSrcHeight; h++)
			{
				for(int w=0; w<Desc.lPitch; w+=4)
				{
					y[h*m_nSrcWidth + w/2] = lpDest[1];
					cb[h*m_nSrcWidth/2 + w/4] = lpDest[0];
					y[h*m_nSrcWidth + w/2] = lpDest[3];
					cr[h*m_nSrcWidth/2 + w/4] = lpDest[2];
					lpDest += 4;
				}
			}
		}
		break;
	}
	
	m_pDDSOverlay->Unlock(NULL);
}

//---------------------------------------------------------------------------
//	DIRECT-DRAW7 CREATE OFFSCREEN OBJECT
//---------------------------------------------------------------------------
BOOL CDDrawOverlay::bl_CreateOffsetSurface(int nWidth, int nHeight)
{
	HRESULT ddrval = 0L;
	DDSURFACEDESC2 Desc;
	
	if(m_lpBackSurface)
		m_lpBackSurface->Release();
	
	//
	// Create an offscreen RGB surface.
	///
	memset (&Desc, 0, sizeof(Desc));
	Desc.dwSize = sizeof(Desc);
	Desc.dwFlags = DDSD_CAPS | DDSD_HEIGHT | DDSD_WIDTH | DDSD_PIXELFORMAT;
	Desc.ddsCaps.dwCaps = DDSCAPS_OFFSCREENPLAIN;
	Desc.ddsCaps.dwCaps |= DDSCAPS_VIDEOMEMORY;
	Desc.dwWidth = nWidth;
	Desc.dwHeight = nHeight;
	// Pixel Format
	Desc.ddpfPixelFormat.dwSize = sizeof(DDPIXELFORMAT);
	Desc.ddpfPixelFormat.dwFlags = DDPF_FOURCC | DDPF_YUV;
	Desc.ddpfPixelFormat.dwFourCC = m_dwFourCC;
//	Desc.ddpfPixelFormat.dwFourCC = mmioFOURCC('I','M','C','1');
	Desc.ddpfPixelFormat.dwYUVBitCount = 12;
//	Desc.ddpfPixelFormat.dwYUVBitCount = 16;
	
	ddrval = m_pDD->CreateSurface(&Desc, &m_lpBackSurface, NULL);
	if (ddrval != DD_OK)
	{
		char szr[100];
		switch(ddrval)
		{
		case DDERR_INCOMPATIBLEPRIMARY : 
			strcpy(szr, "DDERR_INCOMPATIBLEPRIMARY");
			break;
		case DDERR_INVALIDCAPS : 
			strcpy(szr, "DDERR_INVALIDCAPS");
			break;
		case DDERR_INVALIDOBJECT : 
			strcpy(szr, "DDERR_INVALIDOBJECT");
			break;
		case DDERR_INVALIDPARAMS : 
			strcpy(szr, "DDERR_INVALIDPARAMS");
			break;
		case DDERR_INVALIDPIXELFORMAT : 
			strcpy(szr, "DDERR_INVALIDPIXELFORMAT");
			break;
		case DDERR_NOALPHAHW :
			strcpy(szr, "DDERR_NOALPHAHW");
			break;
		case DDERR_NOCOOPERATIVELEVELSET : 
			strcpy(szr, "DDERR_NOCOOPERATIVELEVELSET");
			break;
		case DDERR_NODIRECTDRAWHW : 
			strcpy(szr, "DDERR_INCOMPATIBLEPRIMARY");
			break;
		case DDERR_NOEMULATION : 
			strcpy(szr, "DDERR_INCOMPATIBLEPRIMARY");
			break;
		case DDERR_NOEXCLUSIVEMODE : 
			strcpy(szr, "DDERR_NOEXCLUSIVEMODE");
			break;
		case DDERR_NOFLIPHW : 
			strcpy(szr, "DDERR_NOFLIPHW");
			break;
		case DDERR_NOMIPMAPHW  : 
			strcpy(szr, "DDERR_NOMIPMAPHW");
			break; 	
		case DDERR_NOOVERLAYHW	: 
			strcpy(szr, "DDERR_NOOVERLAYHW");
			break;
		case DDERR_NOZBUFFERHW	: 
			strcpy(szr, "DDERR_NOZBUFFERHW");
			break;
		case DDERR_OUTOFMEMORY	: 
			strcpy(szr, "DDERR_OUTOFMEMORY");
			break;
		case DDERR_OUTOFVIDEOMEMORY   : 
			strcpy(szr, "DDERR_OUTOFVIDEOMEMORY");
			break;
		case DDERR_PRIMARYSURFACEALREADYEXISTS : 
			strcpy(szr, "DDERR_PRIMARYSURFACEALREADYEXISTS");
			break;
		case DDERR_UNSUPPORTEDMODE : 
			strcpy(szr, "DDERR_UNSUPPORTEDMODE");
			break;
		case DDERR_UNSUPPORTEDFORMAT:
			strcpy(szr, "DDERR_UNSUPPORTEDFORMAT");
			break;
		default:
			strcpy(szr, "default");
			break;
		}

		char szt[200];
		sprintf(szt, "Create m_lpBackSurface Error!! Err:%08x str:%s", ddrval, szr);
		TRACE(szt);
		TRACE("\n");
//		MessageBox(NULL, szt, "DDrawApi", MB_OK|MB_ICONWARNING);
		return FALSE;
	}
	
	
	return TRUE;
}



BOOL CDDrawOverlay::bl_CloseBackSurface(void)
{
	if (m_lpBackSurface != NULL)
		m_lpBackSurface->Release();
	
	m_lpBackSurface = NULL;
	return TRUE;
}


//---------------------------------------------------------------------------
//	DIRECT-DRAW7 OVERLAY SURFACE CONTROLL
//---------------------------------------------------------------------------
DWORD CDDrawOverlay::dw_DDColorMatch(IDirectDrawSurface7 * pdds, COLORREF rgb)
{
	COLORREF				rgbT;
	HDC 					hdc;
	DWORD					dw = CLR_INVALID;
	DDSURFACEDESC2			ddsd;
	HRESULT 				hres;
	
	//
	//	Use GDI SetPixel to color match for us
	//
	if (rgb != CLR_INVALID && pdds->GetDC(&hdc) == DD_OK)
	{
		rgbT = GetPixel(hdc, 0, 0); 	// Save current pixel value
		SetPixel(hdc, 0, 0, rgb);		// Set our value
		pdds->ReleaseDC(hdc);
	}
	//
	// Now lock the surface so we can read back the converted color
	//
	ddsd.dwSize = sizeof(ddsd);
	while ((hres = pdds->Lock(NULL, &ddsd, 0, NULL)) == DDERR_WASSTILLDRAWING)
		;
	if (hres == DD_OK)
	{
		dw = *(DWORD *) ddsd.lpSurface; 				// Get DWORD
		if (ddsd.ddpfPixelFormat.dwRGBBitCount < 32)
			dw &= (1 << ddsd.ddpfPixelFormat.dwRGBBitCount) - 1;  // Mask it to bpp
		pdds->Unlock(NULL);
	}
	//
	//	Now put the color that was there back.
	//
	if (rgb != CLR_INVALID && pdds->GetDC(&hdc) == DD_OK)
	{
		SetPixel(hdc, 0, 0, rgbT);
		pdds->ReleaseDC(hdc);
	}
	
	return dw;
}


//---------------------------------------------------------------------------
//	DIRECT-DRAW7 OVERLAY COLORKEY SETTING
//---------------------------------------------------------------------------
void CDDrawOverlay::SetOverlayColorKey(COLORREF argRGB)
{
	::ZeroMemory(&m_OverlayFX, sizeof(m_OverlayFX));
	m_OverlayFX.dwSize = sizeof(m_OverlayFX);
	
	m_OverlayFX.dckDestColorkey.dwColorSpaceLowValue	= dw_DDColorMatch(m_pDDSPrimary, argRGB);
	m_OverlayFX.dckDestColorkey.dwColorSpaceHighValue	= dw_DDColorMatch(m_pDDSPrimary, argRGB);
	
	dw_DDColorMatch(m_pDDSPrimary, argRGB);
}


//---------------------------------------------------------------------------
//	DIRECT-DRAW7 OVERLAY HIDE
//---------------------------------------------------------------------------
BOOL CDDrawOverlay::bl_OverlayHide()
{	
	if(m_pDDSOverlay == NULL)
		return FALSE;
	
	m_hrsltRET = m_pDDSOverlay->UpdateOverlay(NULL,m_pDDSPrimary, NULL,DDOVER_HIDE, NULL);
	if (m_hrsltRET != DD_OK) return FALSE;	
	return TRUE;
}

//---------------------------------------------------------------------------
//	DIRECT-DRAW7 OVERLAY HIDE
//---------------------------------------------------------------------------
BOOL CDDrawOverlay::bl_OverlayShow(RECT *rectSrc, RECT *rectDst)
{
	BOOL	Ret = TRUE;
	
	if(m_pDDSOverlay == NULL)
		return FALSE;
	
	m_hrsltRET = m_pDDSOverlay->UpdateOverlay(rectSrc, m_pDDSPrimary, rectDst,
		DDOVER_SHOW | DDOVER_DDFX | DDOVER_KEYDESTOVERRIDE,
		&m_OverlayFX);
	if (m_hrsltRET != DD_OK)
	{
		switch(m_hrsltRET)
		{
		case DDERR_SURFACELOST: 	Ret = FALSE;
			// 2004.04.23 Randy Lee
			m_pDDSPrimary->Restore();
			m_pDDSOverlay->Restore();
			m_pDDSOverlay->UpdateOverlay(rectSrc, m_pDDSPrimary, rectDst,
				DDOVER_SHOW | DDOVER_DDFX | DDOVER_KEYDESTOVERRIDE,
				&m_OverlayFX);
			break;
		case DDERR_INVALIDOBJECT:	Ret = FALSE;
			break;
		case DDERR_INVALIDRECT: 	Ret = FALSE;
			break;
		case DDERR_HEIGHTALIGN: 	Ret = FALSE;
			break;
		case DDERR_XALIGN:			Ret = FALSE;
			break;
		case DDERR_UNSUPPORTED: 	Ret = FALSE;
			break;
		case DDERR_NOSTRETCHHW: 	Ret = FALSE;
			break;
		case DDERR_GENERIC: 		Ret = FALSE;
			break;
		case DDERR_NOTAOVERLAYSURFACE: Ret = FALSE;
			break;
		}
		return Ret;
	}
	
	return Ret;
}



//---------------------------------------------------------------------------
//	DIRECT-DRAW7 ALL OBJECT 
//---------------------------------------------------------------------------
//#define DDIOPN_RET_SUCCESS					0
//#define DDIOPN_RET_DXOPNFAIL					1
//#define DDIOPN_RET_OVRSPRTFAIL				2
//#define DDIOPN_RET_OVROPNFAIL 				3
//---------------------------------------------------------------------------
DWORD CDDrawOverlay::dw_ObjectOpen(HWND hWnd4Overlay, 
								   DWORD dwFbWidth, DWORD dwFbHeight, 
								   DWORD IN_dw4CC)
{	
	DWORD		dwErrorCode;
	int 		i;
	
	m_hWnd				= hWnd4Overlay; 
	m_dwOverlayFormat	= 0;
	
	dwErrorCode = 0;
	if (bl_DDrawOpen(hWnd4Overlay) == FALSE)
	{
		AfxMessageBox("DDrawOpen Fail.");
		dwErrorCode = DDIOPN_RET_DXOPNFAIL;
		goto DIRECTDRAW7_OBJECT_FAIL;
	}
	
	if (bl_PrimaryOpen()	  == FALSE)
	{
		AfxMessageBox("DDrawOpen PrimaryOpen Fail.");
		dwErrorCode = DDIOPN_RET_DXOPNFAIL;
		goto DIRECTDRAW7_OBJECT_FAIL;
	}

	if (bl_ISOverlaySupport() == FALSE)
	{
		AfxMessageBox("Not Support DDraw Overlay Surface.");
		dwErrorCode = DDIOPN_RET_OVRSPRTFAIL;
		goto DIRECTDRAW7_OBJECT_FAIL;
	}
	
	switch (IN_dw4CC)
	{
	case MKFOURCC('U','Y','V','Y'):
		m_dwFourCC = mmioFOURCC('U','Y','V','Y');	//hans
		if (bl_OverlayOpen(dwFbWidth, dwFbHeight, (DWORD)0) == TRUE)
		{
			m_dwOverlayFormat	= (DWORD)i;
			return DDIOPN_RET_SUCCESS;
		}
		break;
	case MKFOURCC('Y','V','1','2'):
		m_dwFourCC = mmioFOURCC('Y','V','1','2');
		if (bl_OverlayOpen(dwFbWidth, dwFbHeight, (DWORD)0) == TRUE)
		{
			m_dwOverlayFormat	= (DWORD)i;
			return DDIOPN_RET_SUCCESS;
		}
		break;
	case MKFOURCC('N','V','1','2'):
		m_dwFourCC = mmioFOURCC('N','V','1','2');
		if (bl_OverlayOpen(dwFbWidth, dwFbHeight, (DWORD)0) == TRUE)
		{
			m_dwOverlayFormat	= (DWORD)i;
			return DDIOPN_RET_SUCCESS;
		}
		break;
	case MKFOURCC('Y','U','Y','2'):
		m_dwFourCC = mmioFOURCC('Y','U','Y','2');	//hans
		if (bl_OverlayOpen(dwFbWidth, dwFbHeight, (DWORD)0) == TRUE)
		{
			m_dwOverlayFormat	= (DWORD)i;
			return DDIOPN_RET_SUCCESS;
		}
		break;
	default:
		m_dwFourCC = IN_dw4CC;	  // RGB
//		for (i = 0; i < 2; i++)
//		{
			if (bl_OverlayOpen(dwFbWidth, dwFbHeight, (DWORD)0) == TRUE)
			{
				m_dwOverlayFormat	= (DWORD)i;
				return DDIOPN_RET_SUCCESS;
			}
//		}
		break;
	}

	
	dwErrorCode = DDIOPN_RET_OVROPNFAIL;
	
DIRECTDRAW7_OBJECT_FAIL:
	ObjectClose();
	return dwErrorCode;
}

void CDDrawOverlay::ObjectClose()
{
//	for(int n=0; n<16; n++)
//		bl_CloseCapSurface(n);
	bl_CloseBackSurface();
	OverlayClose();
	PrimaryClose();
	DDrawClose();
}

void CDDrawOverlay::GetDDrawInfo(tDDrawInfo *pDDI)
{	
	pDDI->pDD				=	m_pDD;
	pDDI->pDDSPrimary		=	m_pDDSPrimary;
	pDDI->pDDSOverlay		=	m_pDDSOverlay;
	pDDI->dwOverlayWidth	=	m_nFbWidth;
	pDDI->dwOverlayHeight	=	m_nFbHeight;
	pDDI->dwFOURCCCODE		=	(m_dwOverlayFormat == 0)? MKFOURCC('Y','U','Y','2') : MKFOURCC('U','Y','V','Y');
}













