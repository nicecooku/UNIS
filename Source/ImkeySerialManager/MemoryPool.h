///////////////////////////////////////////////////////////////////////////////////////////////////////
//
//	Name		:	MemoryPool V1.0
//	Author		:	Lee, Jae - Woo
//	Files		:	MemoryPool.h
//	Version		:	1.0
//	Last Update :	2006.08.29
//
//	Description	:
//		1.방식  : 
//					- Pool 사이즈 자동 확장 방식
//					- template 사용		
//					- Memory Blocks 관리를 위해 std::list 사용
//		2.특징	:	
//					- Pools 단위로 메모리 할당 방식으로 메모리 단편화(Fragmentation)를 최소화 한다.
//					- Pool이 고갈 되었을 경우 자동 확장이 가능하다.
//		3.사용	:
//					- CMemoryPool Object를 생성한다.
//					- Create() Method를 이용 하여 Memory Pool를 생성한다.
//						+ nNumberOfBlocks	:	초기에 생성할 블럭의 수이며 생략시 DEFAULT_EXPANTION_SIZE로 할당
//						+ nSizeofBlock		:	블럭의 크기. 생략시 Type의 크기로 할당
//					
//
///////////////////////////////////////////////////////////////////////////////////////////////////////

#pragma once

#ifndef __MEMORYPOOL_H__
#define __MEMORYPOOL_H__

#include <malloc.h>
#include <list>

using namespace std;

template <class Type>
class CMemoryPool
{
public:
	CMemoryPool();
	~CMemoryPool(void);
	
	BOOL	Create(int nNumberOfBlocks = DEFAULT_EXPANTION_SIZE);
	BOOL	Create(int nNumberOfBlocks, int nSizeofBlock);
	void	Destroy();
	void	Reset();
	
	Type*	Allocate();
	void	DeAllocate(Type* pMemoryBlock);

	int					m_nTotalofBlock;
protected:
	list<void*>			m_lstMemoryPool;	// 
	list<Type*>			m_lstMemoryBlock;	// 할당 가능한 메모리 블럭 리스트
	int					m_nSizeofBlock;
	
	CRITICAL_SECTION	m_cs;

	enum { DEFAULT_EXPANTION_SIZE = 1000 };
	
	BOOL ExpandPool(int nNumberOfBlocks);

};

template <class Type>
CMemoryPool<Type>::CMemoryPool()
{
	m_nTotalofBlock = 0;
	m_nSizeofBlock  = 0;
}


template <class Type>
CMemoryPool<Type>::~CMemoryPool(void)
{
	if(m_lstMemoryPool.size() > 0)
	{
		Destroy();
	}
}


template <class Type>
BOOL CMemoryPool<Type>::Create(int nNumberOfBlocks)
{
	InitializeCriticalSection(&m_cs);

	if(nNumberOfBlocks < 0) nNumberOfBlocks = DEFAULT_EXPANTION_SIZE;
	m_nTotalofBlock = 0;
	m_nSizeofBlock  = sizeof(Type);
	return ExpandPool(nNumberOfBlocks);
}

template <class Type>
BOOL CMemoryPool<Type>::Create(int nNumberOfBlocks, int nSizeofBlock)
{
	InitializeCriticalSection(&m_cs);
	if(nNumberOfBlocks < 0) nNumberOfBlocks = DEFAULT_EXPANTION_SIZE;
	m_nTotalofBlock = 0;
	if(nSizeofBlock > 0) 
		m_nSizeofBlock = nSizeofBlock;
	else 
		m_nSizeofBlock = sizeof(Type);

	return ExpandPool(nNumberOfBlocks);
}

template <class Type>
void CMemoryPool<Type>::Destroy()
{
	m_lstMemoryBlock.clear();

	list<void*>::iterator iter = m_lstMemoryPool.begin();
	for (; iter != m_lstMemoryPool.end(); *iter++)
	{
		void * lpMemoryPool = *iter;
		if(lpMemoryPool) {delete lpMemoryPool; lpMemoryPool=NULL;}//if(lpTypeObject) {free(lpTypeObject); lpTypeObject=NULL;}
	}
	m_lstMemoryPool.clear();
	
	m_nTotalofBlock = 0;
	DeleteCriticalSection(&m_cs);
}

template <class Type>
void CMemoryPool<Type>::Reset()
{
	list<void*>::iterator iter = m_lstMemoryPool.begin();
	for (; iter != m_lstMemoryPool.end(); *iter++)
	{
		void * lpMemoryPool = *iter;
		int msize = 0;
		if(lpMemoryPool) 
		{
			msize = _msize(lpMemoryPool);
			memset(lpMemoryPool, 0, msize);
		}//if(lpTypeObject) {free(lpTypeObject); lpTypeObject=NULL;}
	}
}

template <class Type>
Type* CMemoryPool<Type>::Allocate()
{
	Type* pRet = NULL;
	if(m_nTotalofBlock == 0) return pRet;
	EnterCriticalSection(&m_cs);
	try
	{
		if(m_lstMemoryBlock.empty())
		{
			ExpandPool(DEFAULT_EXPANTION_SIZE);
		}

		if(!m_lstMemoryBlock.empty())
		{
			pRet = m_lstMemoryBlock.front();
			m_lstMemoryBlock.pop_front();
		}
	}
	catch(...)
	{
	}
	LeaveCriticalSection(&m_cs);
	return pRet;
}

template <class Type>
void CMemoryPool<Type>::DeAllocate(Type* pMemoryBlock)
{
	if(m_nTotalofBlock == 0) return;
	EnterCriticalSection(&m_cs);
	try
	{
		m_lstMemoryBlock.push_back(pMemoryBlock);
	}
	catch(...)
	{
	}
	LeaveCriticalSection(&m_cs);
}

template <class Type>
BOOL CMemoryPool<Type>::ExpandPool(int nNumberOfBlocks)
{
	if(nNumberOfBlocks<0) 	return FALSE;
	
	LPVOID lpMemoryPool = NULL;

	EnterCriticalSection(&m_cs);

	_try
	{
		lpMemoryPool = new BYTE[nNumberOfBlocks * m_nSizeofBlock];
		
		if(lpMemoryPool)
		{
			memset(lpMemoryPool, 0x00, nNumberOfBlocks * m_nSizeofBlock);
			m_lstMemoryPool.push_back(lpMemoryPool);

			for(int i=0;i<nNumberOfBlocks; i++)
			{
				m_lstMemoryBlock.push_back(reinterpret_cast<Type*>(reinterpret_cast<DWORD>(lpMemoryPool)+m_nSizeofBlock*i));
				m_nTotalofBlock++;
			}		
		}
		else
		{
			return FALSE;
		}
	}
	_finally
	{
		LeaveCriticalSection(&m_cs);
	}

	return TRUE;
}

#endif