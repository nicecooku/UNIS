//#include "stdafx.h"
#include "stdafx.h"
#include <windows.h>


//
//
//
void    mmx_memcpy(LPVOID pvDest, LPVOID pvSrc, int nCount)
{
#if 1
    memcpy(pvDest, pvSrc, nCount);
#else
    __asm
    {
        mov     esi, pvSrc
        mov     edi, pvDest
        mov     ecx, nCount
        shr     ecx, 6      // 64 bytes per iteration
    loop1:

        prefetchnta		64[ESI] // prefetch next loop, non-temporal
        prefetchnta		96[ESI]

        movq    mm1, 0[ESI] // read in source data
        movq    mm2, 8[ESI]
        movq    mm3, 16[ESI]
        movq    mm4, 24[ESI]
        movq    mm5, 32[ESI]
        movq    mm6, 40[ESI]
        movq    mm7, 48[ESI]
        movq    mm0, 56[ESI]

        movntq  0[EDI], mm1 // non-temporal stores
        movntq  8[EDI], mm2
        movntq  16[EDI], mm3
        movntq  24[EDI], mm4
        movntq  32[EDI], mm5
        movntq  40[EDI], mm6
        movntq  48[EDI], mm7
        movntq  56[EDI], mm0

        add     esi, 64
        add     edi, 64
        dec     ecx
        jnz     loop1

        //emms
    }
#endif
}


