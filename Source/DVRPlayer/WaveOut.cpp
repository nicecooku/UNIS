// WaveOut.cpp : implementation file
//

#include "stdafx.h"
#include "WaveOut.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif


void CALLBACK _WaveOutProc(HWAVEOUT hWaveOut, UINT uMsg, DWORD dwInstance, DWORD dwParam1, DWORD dwParam2);
/////////////////////////////////////////////////////////////////////////////
// CWaveOut

CWaveOut::CWaveOut()
{
	m_hWaveOut = NULL;
	m_pWaveHdr = NULL;
	InitializeCriticalSection(&m_cs);

	wfx.wFormatTag = 0;
	wfx.nChannels = 1;
	wfx.wBitsPerSample = 0;
	wfx.nSamplesPerSec = 0;

	m_fOpenWaveOut = FALSE;

}

CWaveOut::~CWaveOut()
{
	DeleteCriticalSection(&m_cs);
}


BEGIN_MESSAGE_MAP(CWaveOut, CWnd)
	//{{AFX_MSG_MAP(CWaveOut)
		// NOTE - the ClassWizard will add and remove mapping macros here.
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()


/////////////////////////////////////////////////////////////////////////////
// CWaveOut message handlers

BOOL CWaveOut::CompareCurrentSetting(DWORD AudioFormat, DWORD AudioChannel, DWORD BitPerSample, DWORD Frequency)
{
	if (wfx.wFormatTag != (WORD)AudioFormat)
		return TRUE;
	if (wfx.nChannels != (WORD)AudioChannel)
		return TRUE;
	if (wfx.wBitsPerSample != (WORD)BitPerSample)
		return TRUE;
	if (wfx.nSamplesPerSec != Frequency)
		return TRUE;
	return FALSE;
}

BOOL CWaveOut::WaveOutOpen(DWORD AudioFormat, DWORD AudioChannel, DWORD BitPerSample, DWORD Frequency)
{
	MMRESULT mmRet;

	m_nWaveFreeBlockCount = WAVE_BLOCK_COUNT;

	wfx.wFormatTag = (WORD)AudioFormat;
	wfx.nChannels = (WORD)AudioChannel;		//mono? stereo?
	//wfx.cbSize = 0;						//sizeof _extra_ info
	wfx.cbSize = 32;
	wfx.wBitsPerSample = (WORD)BitPerSample;
	if (BitPerSample<8)
		wfx.nBlockAlign = 1;
	else
		wfx.nBlockAlign = (WORD)BitPerSample/8;
	wfx.nSamplesPerSec = Frequency;
	wfx.nAvgBytesPerSec = BitPerSample*Frequency/8;

	mmRet = waveOutOpen(&m_hWaveOut, WAVE_MAPPER, &wfx, (DWORD)_WaveOutProc, (DWORD)this, CALLBACK_FUNCTION);
	if (mmRet != MMSYSERR_NOERROR)
	{
		TRACE("waveOutOpen fail - %08X\n", mmRet);
		return FALSE;
	}
	m_pWaveHdr = AllocateBlocks(WAVE_BLOCK_SIZE, WAVE_BLOCK_COUNT);
	if (!m_pWaveHdr)
	{
		TRACE("AllocateBlocks fail\n");
		WaveOutClose();
		return FALSE;
	}
	m_nWaveCurrentBlock = 0;
	m_nWavePlayBlock = 0;
	m_fPlayBlock = FALSE;
	m_fOpenWaveOut = TRUE;
	return TRUE;
}

void CWaveOut::WaveOutClose()
{
	int i;
	if (m_hWaveOut)
	{
		while (m_nWaveFreeBlockCount<WAVE_BLOCK_COUNT)
		{
			//waiting until all audio block is played
			Sleep(10);
		}

		for (i=0;i<WAVE_BLOCK_COUNT;i++)
		{
			if (m_pWaveHdr[i].dwFlags&WHDR_PREPARED)
				waveOutUnprepareHeader(m_hWaveOut, &m_pWaveHdr[i], sizeof(WAVEHDR));
		}
		waveOutClose(m_hWaveOut);
		m_hWaveOut = NULL;
	}
	
	if (m_pWaveHdr)
	{
		FreeBlocks(m_pWaveHdr);
		m_pWaveHdr = NULL;
	}
	m_fOpenWaveOut = FALSE;
}

BOOL CWaveOut::WriteAudioBlock(BYTE *pBlock, DWORD dwSize)
{
	WAVEHDR *current;
	CHAR *pSrc = (CHAR *)pBlock;

	static int nBlockCount = 0;

	if (!m_pWaveHdr || !m_hWaveOut)		return FALSE;


	current = &m_pWaveHdr[m_nWaveCurrentBlock];

	while (dwSize>0)
	{
		if (current->dwFlags&WHDR_PREPARED)
			waveOutUnprepareHeader(m_hWaveOut, current, sizeof(WAVEHDR));

		if (dwSize>WAVE_BLOCK_SIZE)
		{
			current->dwBufferLength = WAVE_BLOCK_SIZE;
			dwSize -= WAVE_BLOCK_SIZE;
			memcpy(current->lpData, pSrc, WAVE_BLOCK_SIZE);
			pSrc += WAVE_BLOCK_SIZE;
		}
		else
		{
			current->dwBufferLength = dwSize;
			memcpy(current->lpData, pSrc, dwSize);
			dwSize = 0;
		}

		waveOutPrepareHeader(m_hWaveOut, current, sizeof(WAVEHDR));
		waveOutWrite(m_hWaveOut, current, sizeof(WAVEHDR));

		EnterCriticalSection(&m_cs);
		m_nWaveFreeBlockCount--;
		LeaveCriticalSection(&m_cs);

	//		while (m_nWaveFreeBlockCount<=0)
//			Sleep(5);
		m_nWaveCurrentBlock++;
		m_nWaveCurrentBlock %= WAVE_BLOCK_COUNT;

		current = &m_pWaveHdr[m_nWaveCurrentBlock];
		current->dwUser = 0;

		if (m_nWaveFreeBlockCount<=0)
			return FALSE;
	}
//	TRACE("....out WriteAudioBlock:%d\n", m_nWaveFreeBlockCount);
	return TRUE;
}

//////////////////////////////////////////////////////////////////////////
BOOL CWaveOut::IsWaveOutOpen()
{
	return m_fOpenWaveOut;
}

//////////////////////////////////////////////////////////////////////////
WAVEHDR *CWaveOut::AllocateBlocks(int nSize, int nCount)
{
	WAVEHDR *pBlocks;
	BYTE *pBuffer;
	int i;

	DWORD totalBufferSize = (nSize+sizeof(WAVEHDR))*nCount;
	if ((pBuffer = (BYTE *)HeapAlloc(GetProcessHeap(), HEAP_ZERO_MEMORY, totalBufferSize)) == NULL)
	{
		TRACE("CWaveOut::AllocateBlocks, allocate block buffer failed\n");
		return NULL;
	}
	pBlocks = (WAVEHDR *)pBuffer;
	pBuffer += sizeof(WAVEHDR)*nCount;
	for (i=0;i<nCount;i++)
	{
		pBlocks[i].dwBufferLength = nSize;
		pBlocks[i].lpData = (char *)pBuffer;
		pBuffer += nSize;
	}
	return pBlocks;
}

void CWaveOut::FreeBlocks(WAVEHDR *pBlocks)
{
	HeapFree(GetProcessHeap(), 0, pBlocks);
}
///////////////////////////////////////////////////////////////////////////////////////////////
void CALLBACK _WaveOutProc(HWAVEOUT hWaveOut, UINT uMsg, DWORD dwInstance, DWORD dwParam1, DWORD dwParam2)
{
	CWaveOut *pWaveOut = (CWaveOut *)dwInstance;
	if (uMsg == WOM_DONE)
		pWaveOut->WaveOutProc();
}

void CWaveOut::WaveOutProc()
{
	EnterCriticalSection(&m_cs);
	m_nWaveFreeBlockCount++;
	LeaveCriticalSection(&m_cs);
}

int CWaveOut::GetCurrentQueueNumber()
{
	return m_nWaveFreeBlockCount;
}