// UWorkFunc.cpp : implementation file
//
//#include "stdafx.h"
#include "UWorkFunc.h"

// 해당 Index 의 Content 위치 얻음(단 출력아닌 경우 -1)
int GetPositionInUseContent(stUseContent *pUseContent, long cntContent, long defIndex)
{
	for(int idx=0; idx<cntContent; idx++)
	{
		if(pUseContent[idx].nDefIndex == defIndex)
		{
			if(pUseContent[idx].fOutput == 1) return idx;
			else return (-1);
		}
	}
	return (-1);
}

