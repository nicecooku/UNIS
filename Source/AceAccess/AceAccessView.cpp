// AceAccessView.cpp : implementation of the CAceAccessView class
//

#include "stdafx.h"
#include "AceAccess.h"
#include "AceAccessDoc.h"
#include "AceAccessView.h"
#include "MemDC.h"
#include <math.h>

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CAceAccessView

IMPLEMENT_DYNCREATE(CAceAccessView, CView)

BEGIN_MESSAGE_MAP(CAceAccessView, CView)
	//{{AFX_MSG_MAP(CAceAccessView)
	//}}AFX_MSG_MAP
	// Standard printing commands
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CAceAccessView construction/destruction

CAceAccessView::CAceAccessView()
{
	// TODO: add construction code here

}

CAceAccessView::~CAceAccessView()
{
}

BOOL CAceAccessView::PreCreateWindow(CREATESTRUCT& cs)
{
	// TODO: Modify the Window class or styles here by modifying
	//  the CREATESTRUCT cs

	return CView::PreCreateWindow(cs);
}

/////////////////////////////////////////////////////////////////////////////
// CAceAccessView drawing

void CAceAccessView::OnDraw(CDC* pDC)
{
	CAceAccessDoc* pDoc = GetDocument();
	ASSERT_VALID(pDoc);

//	DrawTheBackground(pDC,&m_palette,&m_bitmap);

	// TODO: add draw code for native data here
}

/////////////////////////////////////////////////////////////////////////////
// CAceAccessView diagnostics

#ifdef _DEBUG
void CAceAccessView::AssertValid() const
{
	CView::AssertValid();
}

void CAceAccessView::Dump(CDumpContext& dc) const
{
	CView::Dump(dc);
}

CAceAccessDoc* CAceAccessView::GetDocument() // non-debug version is inline
{
	ASSERT(m_pDocument->IsKindOf(RUNTIME_CLASS(CAceAccessDoc)));
	return (CAceAccessDoc*)m_pDocument;
}
#endif //_DEBUG

/////////////////////////////////////////////////////////////////////////////
// CAceAccessView message handlers

void CAceAccessView::OnInitialUpdate() 
{
	CView::OnInitialUpdate();
	
	// TODO: Add your specialized code here and/or call the base class
//	GetBitmapAndPalette( IDB_INIT_VISUAL, m_bitmap, m_palette );

}

BOOL CAceAccessView::GetBitmapAndPalette(UINT nIDResource, CBitmap &bitmap, CPalette &pal)
{
   LPCTSTR lpszResourceName = (LPCTSTR)nIDResource;
   HBITMAP hBmp = (HBITMAP)::LoadImage( AfxGetInstanceHandle(),
      lpszResourceName, IMAGE_BITMAP, 0,0, LR_CREATEDIBSECTION );
   if( hBmp == NULL )return FALSE;
   bitmap.Attach( hBmp );
   // Create a logical palette for the bitmap
   DIBSECTION ds;
   BITMAPINFOHEADER &bmInfo = ds.dsBmih;
   bitmap.GetObject( sizeof(ds), &ds );
   int nColors = bmInfo.biClrUsed ? bmInfo.biClrUsed : 1
      << bmInfo.biBitCount;
   // Create a halftone palette if colors > 256.
   CClientDC dc(NULL);         // Desktop DC
   if( nColors > 256 )   pal.CreateHalftonePalette( &dc );
   else{
      // Create the palette
      RGBQUAD *pRGB = new RGBQUAD[nColors];
      CDC memDC;
      memDC.CreateCompatibleDC(&dc);
      memDC.SelectObject( &bitmap );
      ::GetDIBColorTable( memDC, 0, nColors, pRGB );
      UINT nSize = sizeof(LOGPALETTE) + (sizeof(PALETTEENTRY)
                                                * nColors);
      LOGPALETTE *pLP = (LOGPALETTE *) new BYTE[nSize];
      pLP->palVersion = 0x300;
      pLP->palNumEntries = nColors;
      for( int i=0; i < nColors; i++){
         pLP->palPalEntry[i].peRed = pRGB[i].rgbRed;
         pLP->palPalEntry[i].peGreen = pRGB[i].rgbGreen;
         pLP->palPalEntry[i].peBlue = pRGB[i].rgbBlue;
         pLP->palPalEntry[i].peFlags = 0;
      }
      pal.CreatePalette( pLP );
      delete[] pLP;
      delete[] pRGB;
   }
   return TRUE;
}

void CAceAccessView::DrawTheBackground(CDC *pDC, CPalette *mp_palette, CBitmap *mp_bitmap)
{
	if(pDC->IsPrinting())return;
	CRect rect;
	CPalette *old_palette=NULL;
	// Select and realize the palette
	if( pDC->GetDeviceCaps(RASTERCAPS) & RC_PALETTE && 
	   mp_palette->m_hObject != NULL )
	{
	  old_palette=pDC->SelectPalette( mp_palette, FALSE );
	  pDC->RealizePalette();
	}
	this->GetClientRect(rect);
	pDC->DPtoLP(rect);
	CMemDC DC(pDC, rect);
	CDC dcImage;
	if (!dcImage.CreateCompatibleDC(pDC)) return;
	BITMAP bm;
	mp_bitmap->GetBitmap(&bm);
	// Paint the image.
	CBitmap* pOldBitmap = dcImage.SelectObject(mp_bitmap);
	//   for(int i=((int)floor((double)rect.left/bm.bmWidth))*bm.bmWidth;
	//       i<=rect.right/*rect.Width()*/;i+=bm.bmWidth)
	//        for(int j=((int)floor((double)rect.top/bm.bmHeight))
	//            *bm.bmHeight;j<=rect.bottom/*rect.Height()
	//            */;j+=bm.bmHeight)
	int i,j;
	i = (rect.right - bm.bmWidth) / 2;
	j = (rect.bottom - bm.bmHeight) / 2;
	
	if(rect.right <= bm.bmWidth) i=0;
	if(rect.bottom <= bm.bmHeight) j=0;
		
	DC->BitBlt(0, 0, rect.right, rect.bottom, &dcImage, 0, 0, WHITENESS);
	DC->BitBlt(i, j, bm.bmWidth, bm.bmHeight, &dcImage, 0, 0, SRCCOPY);

	dcImage.SelectObject(pOldBitmap);
	pDC->SelectPalette(old_palette,FALSE);
	pDC->RealizePalette();
}
