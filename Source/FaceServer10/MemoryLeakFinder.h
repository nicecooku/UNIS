#ifndef ZELDA_MEMORYLEAK_FINDER
#define ZELDA_MEMORYLEAK_FINDER

#include <crtdbg.h>

#ifdef _DEBUG
#define THIS_FILE __FILE__

inline void* __cdecl operator new(size_t size, const char* filename, int line)
{
    return ::operator new(size, 1, filename, line);
}

inline void __cdecl operator delete(void* ptr, const char *filename, int line)
{
    ::operator delete(ptr, _NORMAL_BLOCK, filename, line);
}

#define DEBUG_NEW new(THIS_FILE, __LINE__)
#define malloc(s) _malloc_dbg(s, _NORMAL_BLOCK, THIS_FILE, __LINE__)
#define calloc(c, s) _calloc_dbg(c, s, _NORMAL_BLOCK, THIS_FILE, __LINE__)
#define realloc(p, s) _realloc_dbg(p, s, _NORMAL_BLOCK, THIS_FILE, __LINE__)
#define _expand(p, s) _expand_dbg(p, s, _NORMAL_BLOCK, THIS_FILE, __LINE__)
#define free(p) _free_dbg(p, _NORMAL_BLOCK)
#define _msize(p) _msize_dbg(p, _NORMAL_BLOCK)

#endif // _DEBUG

#endif // ZELDA_MEMORYLEAK_FINDER

/* 사용법
//모든 소스(.cpp) 파일의 마지막 #include 문 아래에다 다음과 같은 코드를 추가한다. 
//또는 stdafx.h 맨 마지막 #include 문 아래에다 다음과 같은 코드를 추가한다. 
#include "MemoryLeakFinder.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

//프로그램 종료 직전에 아래 WinAPI를 호출 한다.
_CrtDumpMemoryLeaks(); // 자세한 내용은 MSDN 참조...

//Memory Leak 위치를 파악할 수 없을때는 아래 WinAPI를 호출 한다.
_CrtSetBreakAlloc(Number); // 자세한 내용은 MSDN 참조...
*/
