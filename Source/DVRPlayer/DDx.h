// DDx.h: interface for the CDDx class.
//
//////////////////////////////////////////////////////////////////////

#if !defined(AFX_DDX_H__48B28EBD_BF76_4F03_99F2_72C3BF1BD95C__INCLUDED_)
#define AFX_DDX_H__48B28EBD_BF76_4F03_99F2_72C3BF1BD95C__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

#include <objbase.h>
#include "ddraw.h"

#define MAX_DDX_CELL		64

class CDDx  
{
public:
	HWND				m_hParent;
	LPDIRECTDRAW		m_lpDD;
	LPDIRECTDRAWSURFACE	m_lpFront;
	LPDIRECTDRAWSURFACE	m_lpOff;
	LPDIRECTDRAWCLIPPER	m_lpClipper;
	IDirectDrawSurface *m_pdds;
	IDirectDrawSurface	*m_dds[MAX_DDX_CELL];

	CRITICAL_SECTION m_cs;


	int					m_cyTitle;
	BOOL				m_IsLock;
	char				m_szTxt[64];
	int					m_id;
	BOOL				m_isGrid;
	BOOL				m_isBlck;
//	DISP_MD_AREA		m_area;
public:
	void DrawGrid(int sx, int sy, int cx = 0, int cy = 0);
	void DrawBlock(int sx, int sy, int cx = 0, int cy = 0);
	void DrawTxt(int sx, int sy);
	void DDxUnLock();
	void DDxLock();
	void Empty(DWORD color = 0);
	BOOL Draw(BYTE *buff, int cx, int cy, int ch);
	void DDrawDraw();
	BOOL DDrawSetBkBuffer(BYTE *buff, int cx, int cy, int ch);
	BOOL ReInitDDrawOffScr();
	BOOL IsEnable();
	void Destroy();
	BOOL InitDDrawOffScr();
	BOOL InitDDraw(HWND hWnd);
	CDDx();
	virtual ~CDDx();

	HWND GetHWnd(void)
	{
		return m_hParent;
	}

	// Beomsik 새로 추가함
	BOOL ScaleImagePlane(LPBYTE *lpBuf, int *pPitch, int cx, int cy, RECT *rcDest, BOOL bField=FALSE);
	void FillColor(RECT *rcDest, DWORD color);
	BOOL Update(RECT *rcDest);
	BOOL Update2(RECT *rcDest);

	// YUV420 plane 데이타를 UYVY 로 그리기
	BOOL DrawCellImage(int nCell, LPBYTE *lpBuf, int *pPitch, int cx, int cy, RECT *rcDest, BOOL bField=FALSE);
	void ReleaseImage();

};

#endif // !defined(AFX_DDX_H__48B28EBD_BF76_4F03_99F2_72C3BF1BD95C__INCLUDED_)
