#include "stdafx.h"
#include "Util.h"

void SetBitMaskValue(BYTE* pBitMask, long idx, bool bValue)
{
	if(bValue) pBitMask[idx/8] |= 0x80>>(idx%8);
	else pBitMask[idx/8] &= ~(0x80>>(idx%8));
}

bool GetBitMaskValue(BYTE* pBitMask, long idx)
{
	if(pBitMask[idx/8]&(0x80>>(idx%8))) return true;
	else return false;
}
