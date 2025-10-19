// DDx.cpp: implementation of the CDDx class.
//
//////////////////////////////////////////////////////////////////////

#include "stdafx.h"
//#include "Display.h"
#include "DDx.h"

#ifdef _DEBUG
#undef THIS_FILE
static char THIS_FILE[]=__FILE__;
#define new DEBUG_NEW
#endif


#ifdef __cplusplus
extern "C" {
#endif

#define __STDC_CONSTANT_MACROS

#include "libswscale/swscale.h"

#ifdef __cplusplus
}
#endif


//#undef TRACE
//int dprintf(char *str, ...);
//#define TRACE dprintf

#pragma comment(lib, "ddraw.lib");
#pragma comment(lib, "dsound.lib");
#pragma comment(lib, "dxguid.lib");

#define	MAX_IMG_WIDTH		1920//720
#define	MAX_IMG_HEIGHT		1080//576

#define TRACE

#include "mmsystem.h"
//////////////////////////////////////////////////////////////////////
// Construction/Destruction
//////////////////////////////////////////////////////////////////////
/*
void strdebug(int ch, int idx, char* sz)
{
	HDC hdc = GetDC(0);
	TextOut(hdc, 1300 + (idx * 200), 20 + (ch * 20), sz, strlen(sz));
	ReleaseDC(0, hdc);
}
*/
CDDx::CDDx()
{
	m_hParent	= NULL;
	m_lpDD		= NULL;
	m_lpFront	= NULL;
	m_lpOff		= NULL;
	m_lpClipper	= NULL;
	m_IsLock	= FALSE;
	m_isGrid	= FALSE;
	m_isBlck	= FALSE;

	m_cyTitle	= 0;
	m_szTxt[0]	= '\0';
	m_id = 0;
//	ZeroMemory(&m_area, sizeof(DISP_MD_AREA));

	m_pdds = NULL;
	int cell;
	for (cell=0; cell<MAX_DDX_CELL; cell++)
	{
		m_dds[cell] = NULL;
	}

	::InitializeCriticalSection(&m_cs);

}

CDDx::~CDDx()
{
//	::EnterCriticalSection(&m_cs);

	Destroy();

//	::LeaveCriticalSection(&m_cs);


	::DeleteCriticalSection(&m_cs);
}

BOOL CDDx::InitDDraw(HWND hWnd)
{
	DDSURFACEDESC	ddsd;
    HRESULT			ddrval;
	RECT			rect;
	int				cx, cy;


	if(hWnd == NULL)
		return FALSE;
	m_hParent	= hWnd;

	GetClientRect(hWnd, &rect);
	cx	= rect.right - rect.left;
	cy	= rect.bottom - rect.top;

	ddrval = DirectDrawCreate( NULL, &m_lpDD, NULL );
    if( ddrval != DD_OK )
	{
		TRACE("DirectDrawCreate Failed!!\n");
		return FALSE;
	}

	ddrval = m_lpDD->SetCooperativeLevel( hWnd, DDSCL_NORMAL );

	// Create the primary surface
    ddsd.dwSize  = sizeof( ddsd );
    ddsd.dwFlags = DDSD_CAPS;
    ddsd.ddsCaps.dwCaps = DDSCAPS_PRIMARYSURFACE;

    ddrval = m_lpDD->CreateSurface( &ddsd, &m_lpFront, NULL );
	if( ddrval != DD_OK )
	{
		TRACE("CreateSurface Failed!!\n");
		Destroy();
		return FALSE;
	}

	ddrval = m_lpDD->CreateClipper( 0, &m_lpClipper, NULL );
	if( ddrval != DD_OK )
	{
		TRACE("CreateClipper Failed!!\n");
		Destroy();
		return FALSE;
	}

	ddrval = m_lpClipper->SetHWnd( 0, hWnd );
	if( ddrval != DD_OK )
	{
		TRACE("SetHWnd Failed!!\n");
		Destroy();
		return FALSE;
	}

	ddrval = m_lpFront->SetClipper( m_lpClipper );
	if( ddrval != DD_OK )
	{
		TRACE("SetClipper Failed!!\n");
		Destroy();
		return FALSE;
	}

	if(!InitDDrawOffScr())
	{
		Destroy();
		return FALSE;
	}

	Empty();
	return TRUE;
}

BOOL CDDx::InitDDrawOffScr()
{
	DDSURFACEDESC	ddsd;
    HRESULT			ddrval;
	RECT			rect;
	int				cx, cy;

	GetClientRect(m_hParent, &rect);
	cx	= (rect.right - rect.left);
	cy	= (rect.bottom - rect.top);

	ZeroMemory(&ddsd, sizeof(ddsd));  
	ddsd.dwSize		= sizeof(ddsd); 
	ddsd.dwWidth	= cx;
	ddsd.dwHeight	= cy;
	ddsd.dwFlags	= DDSD_CAPS| DDSD_HEIGHT | DDSD_WIDTH;
	ddsd.dwBackBufferCount			= 0;
	ddsd.ddsCaps.dwCaps				= DDSCAPS_OFFSCREENPLAIN|DDSCAPS_VIDEOMEMORY;
	ddsd.ddpfPixelFormat.dwSize		= sizeof(DDPIXELFORMAT); 
	ddsd.ddpfPixelFormat.dwFlags	= DDPF_FOURCC;
	ddsd.ddpfPixelFormat.dwFourCC	= mmioFOURCC('Y','U','Y','2');

//	m_cs.Lock();
	if(m_lpDD == NULL)
	{
//		m_cs.Unlock();
		return FALSE;
	}

	ddrval = m_lpDD->CreateSurface( &ddsd, &m_lpOff, NULL );
	if(ddrval != DD_OK) 
	{
		m_lpOff	= NULL;
//		m_cs.Unlock();
		return FALSE;
	}
//	m_cs.Unlock();

	return TRUE;
}

void CDDx::Destroy()
{
//	m_cs.Lock();

	if (m_pdds)
		m_pdds->Release();
	m_pdds = NULL;

	int cell;
	for (cell=0; cell<MAX_DDX_CELL; cell++)
	{
		if (m_dds[cell])
			m_dds[cell]->Release();
		m_dds[cell] = NULL;
	}

	if( m_lpClipper != NULL )	m_lpClipper->Release();	m_lpClipper = NULL;
	if( m_lpOff != NULL )		m_lpOff->Release();		m_lpOff = NULL;
	if( m_lpFront != NULL )		m_lpFront->Release();	m_lpFront = NULL;
	if( m_lpDD != NULL )		m_lpDD->Release();		m_lpDD = NULL;	


//	m_cs.Unlock();
}

BOOL CDDx::IsEnable()
{
	TRACE("CDDx::IsEnable Clipper:%p Off:%p Front:%p DD:%p\n", m_lpClipper, m_lpOff, m_lpFront, m_lpDD);

	if( m_lpClipper == NULL )	return FALSE;
	if( m_lpOff == NULL )		return FALSE;
	if( m_lpFront == NULL )		return FALSE;
	if( m_lpDD == NULL )		return FALSE;

	return TRUE;
}

BOOL CDDx::ReInitDDrawOffScr()
{
//	m_cs.Lock();
	if(m_lpOff != NULL)
		m_lpOff->Release();
	m_lpOff	= NULL;
//	m_cs.Unlock();

	int		cntkill = 0;
	BOOL	bsucc	= FALSE;
	bsucc	= InitDDrawOffScr();
	while(!bsucc)
	{
		bsucc	= InitDDrawOffScr();
		Sleep(1);
		cntkill++;
		if(cntkill >= 100)
		{
			Destroy();
			return FALSE;
		}
	}
	return TRUE;
}

BOOL CDDx::DDrawSetBkBuffer(BYTE *buff, int cx, int cy, int ch)
{
	if(!IsEnable())
		return FALSE;

	DDSURFACEDESC	ddsd;
	HRESULT         hr;
	RECT			d_frame;
	IDirectDrawSurface *pdds;
	
	ZeroMemory( &ddsd, sizeof(ddsd) ); 
	ddsd.dwSize						= sizeof(ddsd); 
	ddsd.dwWidth					= cx;
	ddsd.dwHeight					= cy;
	ddsd.dwFlags					= DDSD_CAPS | DDSD_HEIGHT | DDSD_WIDTH| DDSD_PIXELFORMAT;  
	ddsd.dwBackBufferCount			= 0;
	ddsd.ddsCaps.dwCaps				= DDSCAPS_OFFSCREENPLAIN|DDSCAPS_VIDEOMEMORY;
	ddsd.ddpfPixelFormat.dwSize		= sizeof(DDPIXELFORMAT); 
	ddsd.ddpfPixelFormat.dwFlags	= DDPF_FOURCC;
	ddsd.ddpfPixelFormat.dwFourCC	= mmioFOURCC('Y','U','Y','2');

//	m_cs.Lock();
	if(!IsEnable())
	{
//		m_cs.Unlock();
		//Destroy();
		return FALSE;
	}
	hr = m_lpDD->CreateSurface( &ddsd, &pdds, NULL );
//	m_cs.Unlock();
	if( hr != DD_OK )
	{
		//Destroy();
		return FALSE;
	}

	//char bug[64];
	//wsprintf(bug, "%02d - %02d:%02d", ch, cx, cy);
	//strdebug(ch, 0, bug);


	BYTE	*pd;
	ZeroMemory(&ddsd, sizeof(ddsd));  
	ddsd.dwSize	= sizeof(ddsd);
	pdds->Lock(NULL, &ddsd, DDLOCK_WAIT|DDLOCK_SURFACEMEMORYPTR, 0);
	//CopyMemory(ddsd.lpSurface, buff, (ddsd.lPitch * cy));
	pd	= (BYTE*)ddsd.lpSurface;
	//*
	for(int line = 0; line < cy; line++)
	{
		CopyMemory(pd + (line * ddsd.lPitch), buff + (line * (cx * 2)), cx * 2);
	}//*/
	pdds->Unlock(NULL);

	SetRect(&d_frame, 0, 0, cx, cy);
		
//	m_cs.Lock();
	if(!IsEnable())
	{
		pdds->Release();
//		m_cs.Unlock();
		return FALSE;
	}
		
	hr = m_lpOff->Blt( NULL, pdds, &d_frame, DDBLT_WAIT, NULL );

	
	/*
	if(m_isBlck)
		DrawBlock(0, 0, cx, cy);
	if(m_isGrid)
		DrawGrid(0, 0, cx, cy);
		*/
//	m_cs.Unlock();

	pdds->Release();
	
	return TRUE;
}

void CDDx::DDrawDraw()
{
	if(!IsEnable())
		return;
	
	HRESULT         hr;
	RECT			r_draw;
	POINT			pt;
	int				sx, sy, cx, cy;

	pt.x	= 0;
	pt.y	= 0;
	GetClientRect(m_hParent, &r_draw);
	ClientToScreen(m_hParent, &pt);
	OffsetRect(&r_draw, pt.x, pt.y);

	sx	= r_draw.left + 2;
	cx	= (r_draw.right - r_draw.left) - 4;
	if(m_cyTitle > 0)
	{
		sy	= r_draw.top + m_cyTitle;
		cy	= (r_draw.bottom - r_draw.top) - (m_cyTitle + 2);
	}
	else
	{
		sy	= r_draw.top + 2;
		cy	= (r_draw.bottom - r_draw.top) - 4;

		DrawTxt(sx, sy);
	}	

	SetRect(&r_draw, sx, sy, sx + cx, sy + cy);

//	m_cs.Lock();
	if(!IsEnable())
	{
//		m_cs.Unlock();
		//Destroy();
		return;
	}
	if(m_isBlck)
		DrawBlock(0, 0, cx, cy);
	if(m_isGrid)
		DrawGrid(0, 0, cx, cy);

	hr = m_lpFront->Blt( &r_draw, m_lpOff, NULL, DDBLT_WAIT, NULL );
	if( hr == DDERR_SURFACELOST )
		m_lpFront->Restore();
//	m_cs.Unlock();
}

BOOL CDDx::Draw(BYTE *buff, int cx, int cy, int ch)
{
	if(DDrawSetBkBuffer(buff, cx, cy, ch))
	{
		DDrawDraw();
	}
	else
		return FALSE;
	return TRUE;
}

void CDDx::Empty(DWORD color)
{
	if(!IsEnable())
		return;

	HRESULT         hr;
	DDBLTFX			ddbltfx;
	COLORREF		col = (COLORREF)color;
	RECT			r_draw;
	POINT			pt;
	int				sx, sy, cx, cy;

	pt.x	= 0;
	pt.y	= 0;
	GetClientRect(m_hParent, &r_draw);
	ClientToScreen(m_hParent, &pt);
	OffsetRect(&r_draw, pt.x, pt.y);
	cx	= (r_draw.right - r_draw.left) - 4;
	if(m_cyTitle > 0)
	{
		sy	= r_draw.top + m_cyTitle;
		cy	= (r_draw.bottom - r_draw.top) - (m_cyTitle + 2);
	}
	else
	{
		sy	= r_draw.top + 2;
		cy	= (r_draw.bottom - r_draw.top) - 4;
	}

	sx	= r_draw.left + 2;

	SetRect(&r_draw, sx, sy, sx + cx, sy + cy);
	
	memset(&ddbltfx, 0, sizeof(ddbltfx)); 
	ddbltfx.dwSize		= sizeof(ddbltfx); 
	ddbltfx.dwFillColor = col; 

	if(!IsEnable())
	{
		return;
	}
	hr = m_lpOff->Blt(NULL, NULL, NULL, DDBLT_COLORFILL| DDBLT_WAIT, &ddbltfx );
	if( hr == DDERR_SURFACELOST )
		m_lpOff->Restore();

	if(!IsEnable())
	{
		return;
	}
	hr = m_lpFront->Blt( &r_draw, m_lpOff, NULL, DDBLT_WAIT, NULL );
	if( hr == DDERR_SURFACELOST )
	{
		m_lpFront->Restore();
	}
}

void CDDx::DDxLock()
{
	m_IsLock	= TRUE;
}

void CDDx::DDxUnLock()
{
	m_IsLock	= FALSE;
}

void CDDx::DrawTxt(int sx, int sy)
{
	RECT	rt, rw;
	HRESULT hr;
	HDC		hdc;
	LOGFONT	lf;
	HFONT	font, oldft;
	char	sztxt[64];
	
	wsprintf(sztxt, "%d. %s", m_id + 1, m_szTxt);
	if((hr = m_lpOff->GetDC(&hdc)) == DD_OK)
	{
		GetClientRect(m_hParent, &rw);
		memset(&lf, 0, sizeof(lf));
		lf.lfHeight	= 12;
		lf.lfWeight	= 700;
		lf.lfCharSet	= ANSI_CHARSET;
		strcpy(lf.lfFaceName,"MS sans serif");
		font	= ::CreateFontIndirect(&lf);
		
		oldft	= (HFONT)::SelectObject(hdc, font);
		SetRect(&rt, 5, 5, rw.right, 25 );
		SetBkMode( hdc, TRANSPARENT );
		SetTextColor( hdc, RGB( 0, 0, 0 ) );
		DrawText( hdc, sztxt, strlen(sztxt), &rt, DT_LEFT | DT_VCENTER );
		
		OffsetRect(&rt, -1, -1);
		SetTextColor( hdc, RGB( 220, 220, 255 ) );
		DrawText( hdc, sztxt, strlen(sztxt), &rt, DT_LEFT | DT_VCENTER );
		
		m_lpOff->ReleaseDC(hdc);
		
		::DeleteObject(font);
	}
}

void CDDx::DrawBlock(int sx, int sy, int cx, int cy)
{
	HDC			ddc;
	HBRUSH		br, oldbr;
	HPEN		pen, oldpen;
	COLORREF	red;
	RECT		prect, crect;
	int			wid, hi;
	int			rop2, opt;
	int			c_cx, c_cy;
	DDSURFACEDESC	ddsd;
	BYTE		blck;
	
	::GetClientRect(m_hParent, &prect);

	ZeroMemory(&ddsd, sizeof(ddsd));  
	ddsd.dwSize	= sizeof(ddsd);
	m_lpOff->Lock(NULL, &ddsd, DDLOCK_WAIT|DDLOCK_SURFACEMEMORYPTR, 0);
	m_lpOff->Unlock(NULL);
	
	wid	= ddsd.dwWidth;
	hi	= ddsd.dwHeight;
	red	= RGB(255, 0, 0);

	c_cx	= wid / 16;
	c_cy	= hi / 12;
	m_lpOff->GetDC(&ddc);

	pen	= ::CreatePen(PS_SOLID, 1, red);
	br	= ::CreateSolidBrush(red);
	oldpen	= (HPEN)::SelectObject(ddc, pen);
	oldbr	= (HBRUSH)::SelectObject(ddc, br);

	opt		= R2_MERGEPEN;//R2_NOTMASKPEN;
	rop2	= ::SetROP2(ddc,opt);

//	for(int v = 0; v < 12; v++)
//	{
//		for(int h = 0; h < 16; h++)
//		{
//			if(!(m_area.AREA.aBlock1[v][h/8] & (0x01 << (h%8))))
//				Rectangle(ddc, sx + (h * c_cx) + 1, sy + (v * c_cy) + 1, sx + ((h + 1) * c_cx), sy + ((v + 1) * c_cy));
//		}
//	}

	::SetROP2(ddc,rop2);
	::SelectObject(ddc, oldpen);
	::SelectObject(ddc, oldbr);
	::DeleteObject(pen);
	::DeleteObject(br);
	m_lpOff->ReleaseDC(ddc);
}

void CDDx::DrawGrid(int sx, int sy, int cx, int cy)
{
	HDC			ddc;
	HBRUSH		br, oldbr;
	HPEN		pen, oldpen;
	COLORREF	red;
	RECT		prect, crect;
	int			wid, hi;
	int			rop2, opt;
	int			c_cx, c_cy;
	DDSURFACEDESC	ddsd;
	
	::GetClientRect(m_hParent, &prect);

	ZeroMemory(&ddsd, sizeof(ddsd));  
	ddsd.dwSize	= sizeof(ddsd);
	m_lpOff->Lock(NULL, &ddsd, DDLOCK_WAIT|DDLOCK_SURFACEMEMORYPTR, 0);
	m_lpOff->Unlock(NULL);
	
	wid	= ddsd.dwWidth;
	hi	= ddsd.dwHeight;
	red	= RGB(0, 0, 255);

	c_cx	= wid / 16;
	c_cy	= hi / 12;
	m_lpOff->GetDC(&ddc);

	pen	= ::CreatePen(PS_SOLID, 1, red);
	br	= ::CreateSolidBrush(red);
	oldpen	= (HPEN)::SelectObject(ddc, pen);
	oldbr	= (HBRUSH)::SelectObject(ddc, br);

	opt		= R2_MERGEPEN;//R2_NOTXORPEN;
	rop2	= ::SetROP2(ddc,opt);	
	for(int h = 0; h <= 12; h++)
	{			
		::MoveToEx(ddc, sx, sy + (h * c_cy), 0);
		::LineTo(ddc, sx + (16 * c_cx), sy + (h * c_cy));
	}
	
	for(int v = 0; v <= 16; v++)
	{
		::MoveToEx(ddc, sx + (v * c_cx), sy, 0);
		::LineTo(ddc, sx + (v * c_cx), sy + (12 * c_cy));		
	}

	::SetROP2(ddc,rop2);
	::SelectObject(ddc, oldpen);
	::SelectObject(ddc, oldbr);
	::DeleteObject(pen);
	::DeleteObject(br);
	m_lpOff->ReleaseDC(ddc);
}

BOOL CDDx::ScaleImagePlane(LPBYTE *lpBuf, int *pPitch, int cx, int cy, RECT *rcDest, BOOL bField)
{
	TRACE("[CDDx::ScaleImagePlane] Enter.. cx:%d cy:%d IsEnable:%d m_lpOff:%p\n", cx, cy, IsEnable(), m_lpOff);

	if(!IsEnable())
	{
		if (InitDDraw(m_hParent) != TRUE)
			return FALSE;
	}

#if 1	// 강제로 쓰기
	DDSURFACEDESC	ddsd;
	HRESULT         hr;

	BYTE	*pd;
	ZeroMemory(&ddsd, sizeof(ddsd));  
	ddsd.dwSize	= sizeof(ddsd);
	hr = m_lpOff->Lock(NULL, &ddsd, DDLOCK_WAIT|DDLOCK_SURFACEMEMORYPTR, 0);
	pd	= (BYTE*)ddsd.lpSurface;

	if (hr != DD_OK)
	{
		TRACE("ScaleImagePlane.. pdds->Lock Failed!! hr:%08x\n, hr");
		return FALSE;
	}

#if 0 // 수동 변환
	if (rcDest->left == 0 && rcDest->top == 0)
	{
		int y;
		LPBYTE lpDest = (LPBYTE)ddsd.lpSurface;

		for (int y=0; y<240; y++)
		{
			LPBYTE lpDest = (LPBYTE)ddsd.lpSurface + y*ddsd.lPitch;
#if 0	// YUY2
			for (int x=0; x<(352/2); x++)
			{
				*lpDest++ = lpBuf[0][y*pPitch[0]+x*2+0];
				*lpDest++ = lpBuf[1][y/2*pPitch[1]+x];
				*lpDest++ = lpBuf[0][y*pPitch[0]+x*2+1];
				*lpDest++ = lpBuf[2][y/2*pPitch[2]+x];
			}
#else	// RGB
			double	Y, Cb, Cr;
			for (int x=0; x<(352); x++)
			{
				Y  = (double)lpBuf[0][y*pPitch[0]+x];
				Cr = (double)lpBuf[1][y/2*pPitch[1]+x/2];
				Cb = (double)lpBuf[2][y/2*pPitch[2]+x/2];

				lpDest[2] = (BYTE)(min(255,(max(0,(Y + 1.40200*Cr))))); // r
				lpDest[1] = (BYTE)(min(255,(max(0,(Y - 0.34414*Cb - 0.71414*Cr))))); // g
				lpDest[0] = (BYTE)(min(255,(max(0,(Y + 1.77200*Cb))))); // b
//				lpDest[0] = 0;	// B
//				lpDest[1] = 0;	// G
//				lpDest[2] = 255;// R
				lpDest+=4;
			}
#endif
		}
	}
#else	// 자동 변환
	::EnterCriticalSection(&m_cs);

    struct SwsContext *sws;

	unsigned char *tbuf = (unsigned char *)malloc(1920*1080*6);

	DDPIXELFORMAT pf;
	memset(&pf, 0, sizeof(pf));
	pf.dwSize = sizeof(pf);
	m_lpOff->GetPixelFormat(&pf);

	int bps = pf.dwRGBBitCount / 8;
	if (bps <= 0)
		bps = 4;


	// 포맷 변환
	PixelFormat fmt = PIX_FMT_BGRA;
	if (bps == 3)
	{
		fmt = PIX_FMT_BGR32;
	}
	else if (bps == 2)
	{
		fmt = PIX_FMT_RGB565LE;
	}

    sws= sws_getContext(cx, cy, PIX_FMT_YUV420P, cx, cy, fmt, SWS_BILINEAR, NULL, NULL, NULL);

    uint8_t *rgb_dst[3]= {tbuf, NULL, NULL};
    int rgb_stride[3]={cx*bps, 0, 0};

    uint8_t *yuv_src[4]= {lpBuf[0], lpBuf[1], lpBuf[2], NULL};

    sws_scale(sws, yuv_src, pPitch, 0, cy, rgb_dst, rgb_stride);
    sws_freeContext(sws);

	int dst_wid = rcDest->right - rcDest->left;
	int dst_hi = rcDest->bottom - rcDest->top;

	
	// 스케일
	sws= sws_getContext(cx, cy, fmt, dst_wid, dst_hi, fmt, SWS_BILINEAR, NULL, NULL, NULL);


    uint8_t *rgb_dst1[3]= {(uint8_t *)ddsd.lpSurface, NULL, NULL};
	rgb_dst1[0] += rcDest->top * ddsd.lPitch + rcDest->left * bps;

    uint8_t *yuv_src1[4]= {tbuf, NULL};

    int rgb_stride1[3]={ddsd.lPitch, 0, 0};
    sws_scale(sws, yuv_src1, rgb_stride, 0, cy, rgb_dst1, rgb_stride1);
    sws_freeContext(sws);
	

	free(tbuf);

	::LeaveCriticalSection(&m_cs);
#endif

	m_lpOff->Unlock(NULL);
	return TRUE;

#else	// 원래 방식

	DDSURFACEDESC	ddsd;
	HRESULT         hr;
	RECT			d_frame;

	if (m_pdds == NULL)
	{
		ZeroMemory( &ddsd, sizeof(ddsd) ); 
		ddsd.dwSize						= sizeof(ddsd); 
		ddsd.dwWidth					= MAX_IMG_WIDTH; //cx;
		ddsd.dwHeight					= MAX_IMG_HEIGHT; //cy;
		ddsd.dwFlags					= DDSD_CAPS | DDSD_HEIGHT | DDSD_WIDTH| DDSD_PIXELFORMAT;  
		ddsd.dwBackBufferCount			= 0;
		ddsd.ddsCaps.dwCaps				= DDSCAPS_OFFSCREENPLAIN|DDSCAPS_VIDEOMEMORY;
		ddsd.ddpfPixelFormat.dwSize		= sizeof(DDPIXELFORMAT);
		
		ddsd.ddpfPixelFormat.dwFlags	= DDPF_FOURCC;// | DDPF_YUV;
		ddsd.ddpfPixelFormat.dwFourCC	= mmioFOURCC('Y','U','Y','2');

		hr = m_lpDD->CreateSurface( &ddsd, &m_pdds, NULL );

		if( hr != DD_OK )
		{
			TRACE("ScaleImagePlane.. CreateSurface Failed!! hr:%08x\n", hr);
			Destroy();
			InitDDraw(m_hParent);
			return FALSE;
		}
	}

	BYTE	*pd;
	ZeroMemory(&ddsd, sizeof(ddsd));  
	ddsd.dwSize	= sizeof(ddsd);
	hr = m_pdds->Lock(NULL, &ddsd, DDLOCK_WAIT|DDLOCK_SURFACEMEMORYPTR, 0);
	pd	= (BYTE*)ddsd.lpSurface;

	if (hr != DD_OK)
	{
		TRACE("ScaleImagePlane.. pdds->Lock Failed!! hr:%08x\n, hr");
		Destroy();
		InitDDraw(m_hParent);
		return FALSE;
	}

	// 이미지 메모리와 surface 메모리 구조가 틀림
	if (1)
	{
		// YUV 420 plane ==> UYVY 방식으로 변경함
		if (bField && cy>=480)
		{
			LPBYTE lpDest = (LPBYTE)ddsd.lpSurface;
			int y;
			for (y=0; y<cy/2; y++)
			{
				LPBYTE lpDest = (LPBYTE)ddsd.lpSurface + (y*2)*ddsd.lPitch;
				for (int x=0; x<(cx/2); x++)
				{
					*lpDest++ = lpBuf[0][y*pPitch[0]+x*2+0];
					*lpDest++ = lpBuf[1][y/2*pPitch[1]+x];
					*lpDest++ = lpBuf[0][y*pPitch[0]+x*2+1];
					*lpDest++ = lpBuf[2][y/2*pPitch[2]+x];
				}
			}
			for (; y<cy; y++)
			{
				LPBYTE lpDest = (LPBYTE)ddsd.lpSurface + ((y-(cy/2))*2+1)*ddsd.lPitch;
				for (int x=0; x<(cx/2); x++)
				{
					*lpDest++ = lpBuf[0][y*pPitch[0]+x*2+0];
					*lpDest++ = lpBuf[1][y/2*pPitch[1]+x];
					*lpDest++ = lpBuf[0][y*pPitch[0]+x*2+1];
					*lpDest++ = lpBuf[2][y/2*pPitch[2]+x];
				}
			}
		}
		else
		{
			LPBYTE lpDest = (LPBYTE)ddsd.lpSurface;
			for (int y=0; y<cy; y++)
			{
				LPBYTE lpDest = (LPBYTE)ddsd.lpSurface + y*ddsd.lPitch;
				for (int x=0; x<(cx/2); x++)
				{
					*lpDest++ = lpBuf[0][y*pPitch[0]+x*2+0];
					*lpDest++ = lpBuf[1][y/2*pPitch[1]+x];
					*lpDest++ = lpBuf[0][y*pPitch[0]+x*2+1];
					*lpDest++ = lpBuf[2][y/2*pPitch[2]+x];
				}
			}
		}
	}
	// 구조가 같음..
	else
	{
		int h;
		
		// Y
		LPBYTE lpDest = (LPBYTE)ddsd.lpSurface;
		LPBYTE lpSource = lpBuf[0];
		int dwPitch = ddsd.lPitch;
		int dwAdd = pPitch[0];

		for(h=0; h<cy; h++)
		{
			memcpy(lpDest,lpSource, cx*2);
			lpDest += dwPitch;
			lpSource += dwAdd;
		}

	}

	m_pdds->Unlock(NULL);

	SetRect(&d_frame, 0, 0, cx, cy);


	hr = m_lpOff->Blt(rcDest, m_pdds, &d_frame, DDBLT_WAIT, NULL );

	if (hr != DD_OK)
	{
		TRACE("ScaleImagePlane.. Blt Failed!! hr:%08x\n", hr);

		Destroy();
		InitDDraw(m_hParent);
		return FALSE;
	}

	return TRUE;
#endif
}

void CDDx::FillColor(RECT *rcDest, DWORD color)
{
	if(!IsEnable())
		return;

	HRESULT         hr;
	DDBLTFX			ddbltfx;
	COLORREF		col = (COLORREF)color;

	memset(&ddbltfx, 0, sizeof(ddbltfx)); 
	ddbltfx.dwSize		= sizeof(ddbltfx); 
	ddbltfx.dwFillColor = col; 
//	ddbltfx.dwFillColor = RGB(5, 5, 200); 

	hr = m_lpOff->Blt(rcDest, NULL, NULL, DDBLT_COLORFILL| DDBLT_WAIT, &ddbltfx );
	if( hr == DDERR_SURFACELOST )
	{
		m_lpOff->Restore();
	}
}

BOOL CDDx::Update(RECT *rcDest)
{
	TRACE("CDDx::Update IsEnable:%d\n", IsEnable());

	if(!IsEnable())
		return FALSE;

//	::EnterCriticalSection(&m_cs);

	RECT rcWnd;
	RECT rcDst;
	RECT rcSrc;

	GetWindowRect(m_hParent, &rcWnd);

	if (rcDest == NULL)
	{
		rcDst = rcWnd;
		GetClientRect(m_hParent, &rcSrc);
	}
	else
	{
		rcDst = *rcDest;
		rcSrc = *rcDest;
		OffsetRect(&rcDst, rcWnd.left, rcWnd.top);
	}
	HRESULT hr = m_lpFront->Blt(&rcDst, m_lpOff, &rcSrc, DDBLT_WAIT, NULL );

	if (hr)
	{
		TRACE("[CDDx::Update] hr:%08x\n", hr);
		Destroy();
		InitDDraw(m_hParent);
		return FALSE;
	}

	return TRUE;
//	::LeaveCriticalSection(&m_cs);



}

BOOL CDDx::Update2(RECT *rcDest)
{
	TRACE("CDDx::Update IsEnable:%d\n", IsEnable());

	if(!IsEnable())
		return FALSE;

//	::EnterCriticalSection(&m_cs);

	RECT rcWnd;
	RECT rcDst;
	RECT rcSrc;

	GetWindowRect(m_hParent, &rcWnd);

	if (rcDest == NULL)
	{
		rcDst = rcWnd;
		GetClientRect(m_hParent, &rcSrc);
	}
	else
	{
		rcDst = *rcDest;
		rcSrc = *rcDest;
		OffsetRect(&rcDst, rcWnd.left, rcWnd.top);
	}

	HRESULT hr = m_lpFront->Blt(&rcDst, m_lpOff, &rcSrc, DDBLT_WAIT, NULL );

	if (hr)
	{
		TRACE("[CDDx::Update] hr:%08x\n", hr);
		Destroy();
		InitDDraw(m_hParent);
		return FALSE;
	}


	
	DDSURFACEDESC	ddsd;
    ddsd.dwSize  = sizeof( ddsd );
    ddsd.dwFlags = DDSD_CAPS;
    ddsd.ddsCaps.dwCaps = DDSCAPS_PRIMARYSURFACE;

	BYTE	*pd;
	ZeroMemory(&ddsd, sizeof(ddsd));  
	ddsd.dwSize	= sizeof(ddsd);
	hr = m_lpFront->Lock(NULL, &ddsd, DDLOCK_WAIT|DDLOCK_SURFACEMEMORYPTR, 0);
	pd	= (BYTE*)ddsd.lpSurface;

	if (hr != DD_OK)
	{
		m_lpFront->Release();
		TRACE("ScaleImagePlane.. m_lpFront->Lock Failed!! hr:%08x\n, hr");
		return FALSE;
	}

#if 0
	// 이미지 메모리와 surface 메모리 구조가 같음
	{

		if (bField && cy>=480)
		{
			LPBYTE lpDest = (LPBYTE)ddsd.lpSurface;
			int y;
			for (y=0; y<cy/2; y++)
			{
				LPBYTE lpDest = (LPBYTE)ddsd.lpSurface + (y*2)*ddsd.lPitch;
				for (int x=0; x<(cx/2); x++)
				{
					*lpDest++ = lpBuf[0][y*pPitch[0]+x*2+0];
					*lpDest++ = lpBuf[1][y/2*pPitch[1]+x];
					*lpDest++ = lpBuf[0][y*pPitch[0]+x*2+1];
					*lpDest++ = lpBuf[2][y/2*pPitch[2]+x];
				}
			}
			for (; y<cy; y++)
			{
				LPBYTE lpDest = (LPBYTE)ddsd.lpSurface + ((y-(cy/2))*2+1)*ddsd.lPitch;
				for (int x=0; x<(cx/2); x++)
				{
					*lpDest++ = lpBuf[0][y*pPitch[0]+x*2+0];
					*lpDest++ = lpBuf[1][y/2*pPitch[1]+x];
					*lpDest++ = lpBuf[0][y*pPitch[0]+x*2+1];
					*lpDest++ = lpBuf[2][y/2*pPitch[2]+x];
				}
			}
		}
		else
		{
			LPBYTE lpDest = (LPBYTE)ddsd.lpSurface;
			for (int y=0; y<cy; y++)
			{
				LPBYTE lpDest = (LPBYTE)ddsd.lpSurface + y*ddsd.lPitch;
				for (int x=0; x<(cx/2); x++)
				{
					*lpDest++ = lpBuf[0][y*pPitch[0]+x*2+0];
					*lpDest++ = lpBuf[1][y/2*pPitch[1]+x];
					*lpDest++ = lpBuf[0][y*pPitch[0]+x*2+1];
					*lpDest++ = lpBuf[2][y/2*pPitch[2]+x];
				}
			}
		}
	}
#endif
	m_lpFront->Unlock(NULL);


	return TRUE;
//	::LeaveCriticalSection(&m_cs);



}


BOOL CDDx::DrawCellImage(int nCell, LPBYTE *lpBuf, int *pPitch, int cx, int cy, RECT *rcDest, BOOL bField)
{
	TRACE("[CDDx::DrawCellImage] Enter.. nCell:%d cx:%d cy:%d IsEnable:%d m_lpOff:%p\n", nCell, cx, cy, IsEnable(), m_lpOff);

	if(!IsEnable())
	{
		if (InitDDraw(m_hParent) != TRUE)
			return FALSE;
	}
	if (nCell<0 || nCell>= MAX_DDX_CELL)
	{
		return FALSE;
	}

	DDSURFACEDESC	ddsd;
	HRESULT         hr;
	RECT			d_frame;

	if (m_dds[nCell] == NULL)
	{
		ZeroMemory( &ddsd, sizeof(ddsd) ); 
		ddsd.dwSize						= sizeof(ddsd); 
		ddsd.dwWidth					= MAX_IMG_WIDTH; //cx;
		ddsd.dwHeight					= MAX_IMG_HEIGHT; //cy;
		ddsd.dwFlags					= DDSD_CAPS | DDSD_HEIGHT | DDSD_WIDTH| DDSD_PIXELFORMAT;  
		ddsd.dwBackBufferCount			= 0;
		ddsd.ddsCaps.dwCaps				= DDSCAPS_OFFSCREENPLAIN;
		ddsd.ddpfPixelFormat.dwSize		= sizeof(DDPIXELFORMAT);
		
		ddsd.ddpfPixelFormat.dwFlags	= DDPF_FOURCC;// | DDPF_YUV;
		ddsd.ddpfPixelFormat.dwFourCC	= mmioFOURCC('Y','U','Y','2');

		hr = m_lpDD->CreateSurface( &ddsd, &m_dds[nCell], NULL );

		if( hr != DD_OK )
		{
			TRACE("ScaleImagePlane.. CreateSurface Failed!! hr:%08x\n", hr);
			Destroy();
			InitDDraw(m_hParent);
			return FALSE;
		}
	}

	BYTE	*pd;
	ZeroMemory(&ddsd, sizeof(ddsd));  
	ddsd.dwSize	= sizeof(ddsd);
	hr = m_dds[nCell]->Lock(NULL, &ddsd, DDLOCK_WAIT|DDLOCK_SURFACEMEMORYPTR, 0);
	pd	= (BYTE*)ddsd.lpSurface;

	if (hr != DD_OK)
	{
		TRACE("ScaleImagePlane.. pdds->Lock Failed!! hr:%08x\n, hr");
		Destroy();
		InitDDraw(m_hParent);
		return FALSE;
	}

	// 이미지 메모리와 surface 메모리 구조가 틀림
	// YUV 420 plane ==> UYVY 방식으로 변경함
	if (bField && cy>=480)
	{
		LPBYTE lpDest = (LPBYTE)ddsd.lpSurface;
		int y;
		for (y=0; y<cy/2; y++)
		{
			LPBYTE lpDest = (LPBYTE)ddsd.lpSurface + (y*2)*ddsd.lPitch;
			for (int x=0; x<(cx/2); x++)
			{
				*lpDest++ = lpBuf[0][y*pPitch[0]+x*2+0];
				*lpDest++ = lpBuf[1][y/2*pPitch[1]+x];
				*lpDest++ = lpBuf[0][y*pPitch[0]+x*2+1];
				*lpDest++ = lpBuf[2][y/2*pPitch[2]+x];
			}
		}
		for (; y<cy; y++)
		{
			LPBYTE lpDest = (LPBYTE)ddsd.lpSurface + ((y-(cy/2))*2+1)*ddsd.lPitch;
			for (int x=0; x<(cx/2); x++)
			{
				*lpDest++ = lpBuf[0][y*pPitch[0]+x*2+0];
				*lpDest++ = lpBuf[1][y/2*pPitch[1]+x];
				*lpDest++ = lpBuf[0][y*pPitch[0]+x*2+1];
				*lpDest++ = lpBuf[2][y/2*pPitch[2]+x];
			}
		}
	}
	else
	{
		LPBYTE lpDest = (LPBYTE)ddsd.lpSurface;
		for (int y=0; y<cy; y++)
		{
			LPBYTE lpDest = (LPBYTE)ddsd.lpSurface + y*ddsd.lPitch;
			for (int x=0; x<(cx/2); x++)
			{
				*lpDest++ = lpBuf[0][y*pPitch[0]+x*2+0];
				*lpDest++ = lpBuf[1][y/2*pPitch[1]+x];
				*lpDest++ = lpBuf[0][y*pPitch[0]+x*2+1];
				*lpDest++ = lpBuf[2][y/2*pPitch[2]+x];
			}
		}
	}

	m_dds[nCell]->Unlock(NULL);

	SetRect(&d_frame, 0, 0, cx, cy);

	hr = m_lpOff->Blt(rcDest, m_dds[nCell], &d_frame, DDBLT_WAIT, NULL );

	if (hr != DD_OK)
	{
		TRACE("ScaleImagePlane.. Blt Failed!! hr:%08x\n", hr);

		Destroy();
		InitDDraw(m_hParent);
		return FALSE;
	}

	return TRUE;
}

void CDDx::ReleaseImage()
{
	if (m_pdds)
		m_pdds->Release();
	m_pdds = NULL;

	int cell;
	for (cell=0; cell<MAX_DDX_CELL; cell++)
	{
		if (m_dds[cell])
			m_dds[cell]->Release();
		m_dds[cell] = NULL;
	}

}

