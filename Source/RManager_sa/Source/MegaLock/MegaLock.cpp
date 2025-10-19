#ifndef _MEGA_LOCK_
#define _MEGA_LOCK_
// MegaLock.cpp : Defines the entry point for the DLL application.
//

#include <cstdio>


#include "MegaLock.h"

///////////////////// 메가락 함수 선언부 시작
#ifdef __cplusplus						
	extern "C" {
#endif	
	unsigned int  lock_init_ex(unsigned int op1);
    unsigned char lock_auto(unsigned char op1);    
    unsigned char lock_read(unsigned char op1, unsigned char op2); 
#ifdef __cplusplus
	}
#endif

unsigned int  Lock_Init_Ex(unsigned int op1)
{
	return ::lock_init_ex(op1);
}

unsigned char Lock_Auto(unsigned char op1)  
{
	return ::lock_auto(op1);
}

unsigned char Lock_Read(unsigned char op1, unsigned char op2)
{
	return ::lock_read(op1, op2);
}

#endif