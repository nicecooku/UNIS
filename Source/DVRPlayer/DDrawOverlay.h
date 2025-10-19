#ifndef DDRAWOVERLAY_H
#define DDRAWOVERLAY_H

#include <ddraw.h>
#include <vfw.h>

//#define USE_IPP

//#include "ipp.h"

#define BLACK_Y        16
#define BLACK_CB       129
#define BLACK_CR       129


enum DDIOPN_RET {
	DDIOPN_RET_SUCCESS		=	0,
	DDIOPN_RET_DXOPNFAIL	=	1,
	DDIOPN_RET_OVRSPRTFAIL	=	2,
	DDIOPN_RET_OVROPNFAIL	=	3
};

/////////////////////////////////////////////////////////////////////////////
typedef struct _DDRAWOVERLAY_INFO_ {
	LPDIRECTDRAW7			pDD;
	LPDIRECTDRAWSURFACE7	pDDSPrimary;
	LPDIRECTDRAWSURFACE7	pDDSOverlay;

	DWORD					dwOverlayWidth;
	DWORD					dwOverlayHeight;
	DWORD					dwFOURCCCODE;
} tDDrawInfo;


class CDDrawOverlay
{
public:

	CDDrawOverlay();
	virtual ~CDDrawOverlay();

//==========================================================================
// Draw/Update Interface
//
public:
	DWORD	Initialize(HWND	hWnd, DWORD dwFourCC, 
                            int FbWidth, int FbHiehgt, 
							COLORREF crefRGB);
	void	DrawFrame(LPBYTE lpbYC422, RECT rcDest);
	void	DrawField0(LPBYTE lpbYC422, RECT rcDest, BOOL bUpdate);
	void	DrawField1(LPBYTE lpbYC422, RECT rcDest, BOOL bUpdate);
	void    ScaleImage(LPBYTE lpbYC422, int nPitch, RECT rcSrc, RECT rcDest);
	void    ScaleImagePlane(LPBYTE *lpBuf, int *pPitch, RECT *rcSrc, RECT *rcDest);
	void	CloseDDraw();
	BOOL	UpdateOverlay(HWND hWnd);
	BOOL	UpdateOverlayEx(HWND hWnd, int nSrcWidth, int nSrcHeight);


private:
	LPVOID	GetOverlaySurface(DWORD &lPitch);
	DWORD	dw_SetAlignPosition(BYTE bUpDownFlag, DWORD dwNumB, DWORD dwAlign);

public:
	BYTE	m_bDDOpen;
	DWORD	m_dwOpen4CC;

	RECT	m_rcRestore;

	void	CopyImageData(LPBYTE lpbDst, DWORD dwDstPitCH, LPBYTE lpbSrc,
						  DWORD dwWidth, DWORD dwHeight);
	void	OverlayFill();
	void    OverlayFill(UCHAR y, UCHAR cb, UCHAR cr);

	void OverlayGetImage(UCHAR *y, UCHAR *cb, UCHAR *cr);

//==========================================================================
// DirectDraw7 Interface
//
// Operations
public:
	DWORD	dw_ObjectOpen(HWND hWnd4Overlay, DWORD dwFbWidth, DWORD dwFbHeight, DWORD IN_dw4CC);
	void	ObjectClose();
	void	GetDDrawInfo(tDDrawInfo *pDDI);

public:
	void	SetOverlayColorKey(COLORREF);
	BOOL	bl_OverlayHide();
	BOOL	bl_OverlayShow(RECT *rectSrc, RECT *rectDst);
	

public:
	DWORD	dw_AlignBoundaryDst(void) { return m_dwAlignBoundaryDst;	}
	DWORD	dw_AlignBoundarySrc(void) { return m_dwAlignBoundarySrc;	}
	DWORD	dw_AlignSizeDst(void)	  { return m_dwAlignSizeDst;		}
	DWORD	dw_AlignSizeSrc(void)	  { return m_dwAlignSizeSrc;		}										
	DWORD	dw_MinOverlayStretch(void){ return m_dwMinOverlayStretch;	}
	DWORD	dw_MaxOverlayStretch(void){ return m_dwMaxOverlayStretch;	}
	

private:
	BOOL	bl_DDrawOpen(HWND);
	void	DDrawClose();

	BOOL	bl_PrimaryOpen();
	void	PrimaryClose();

	BOOL	bl_ISOverlaySupport();
	BOOL	bl_OverlayOpen(DWORD dwFbWidth, DWORD dwFbHeight, DWORD dwFormat);
	void	OverlayClose();

	BOOL    bl_CreateOffsetSurface(int nWidth, int nHeight);
	BOOL	bl_CloseBackSurface(void);

//	BOOL	bl_CreateCapSurface(int iChannel, int nWidth, int nHeight);
//	BOOL	bl_CloseCapSurface(int iChannel);

	DWORD	dw_DDColorMatch(IDirectDrawSurface7 *, COLORREF);

private:
	LPDIRECTDRAW7			m_pDD;
	LPDIRECTDRAWSURFACE7	m_pDDSPrimary;
	LPDIRECTDRAWSURFACE7	m_pDDSOverlay;

	RECT					m_rcDisp;
	SHORT					m_nFbWidth, m_nFbHeight;
	LPDIRECTDRAWSURFACE7	m_lpBackSurface;
	int						m_nSrcWidth, m_nSrcHeight;

	DDOVERLAYFX				m_OverlayFX;

	HWND					m_hWnd;
	DWORD					m_dwOverlayFormat;

	DWORD					m_dwMinOverlayStretch;
	DWORD					m_dwMaxOverlayStretch;
	DWORD					m_dwAlignBoundaryDst;
	DWORD					m_dwAlignBoundarySrc;
	DWORD					m_dwAlignSizeDst;
	DWORD					m_dwAlignSizeSrc;

	DWORD					m_dwFourCC;


	DDSURFACEDESC2			m_DDSD;			// Surface Descripter
	DDCAPS					m_DDCAPS;		// Capsbility
	HRESULT					m_hrsltRET;		// Return Value

//	CCritSec				m_cMutex;


	// 캡쳐 이미지 관련된 정보..
//	SHORT					m_wCapSurface[16], m_hCapSurface[16];
//	LPDIRECTDRAWSURFACE7	m_lpCapSurface[16];

};

#endif
