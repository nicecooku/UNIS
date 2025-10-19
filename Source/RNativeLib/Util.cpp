
#include "stdafx.h"
#include "RNativeLib.h"
#include "Util.h"

long EncrytoString(char* pDest, LPCSTR pSour)
{
	char	sTemp[1024] = {0,};
	strcpy(sTemp, pSour);

	long len = strlen(pSour);
	long nBlock = len / 16; if(len % 16 > 0) nBlock ++;
	for(int i=0; i < nBlock; i++)
	{
		SeedEncrypt((BYTE*)&sTemp[i*16], theApp.pdwRoundKey);
	}
	len = nBlock * 16;

	HexToStr((BYTE*)pDest, (BYTE*)sTemp, len);
	len = len * 2;

	pDest[len] = 0x00; // ADD NTS
	
	return len;
}

long DecrytoString(char* pDest, LPCSTR pSour)
{
	BYTE sTemp[1024] = {0,};
	
	long len = StrToHex((BYTE*)pSour, (BYTE*)sTemp, strlen(pSour));

	long nBlock = len / 16; if(len % 16 > 0) nBlock ++;

	for(int i=0; i < nBlock; i++)
	{
		SeedDecrypt((BYTE*)&sTemp[i*16], theApp.pdwRoundKey);
	}
	
	strcpy(pDest, (char*)sTemp);
	len = strlen(pDest);
	return len;
}
