#if !defined(AFX_WAVEOUT_H__EBD2FFED_D17A_45B0_9E61_5EBDCC3F9898__INCLUDED_)
#define AFX_WAVEOUT_H__EBD2FFED_D17A_45B0_9E61_5EBDCC3F9898__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// WaveOut.h : header file
//

/////////////////////////////////////////////////////////////////////////////
// CWaveOut window

#include <mmsystem.h>
#include <mmreg.h>

#define WF_PCM			WAVE_FORMAT_PCM
#define WF_ADPCM		WAVE_FORMAT_ADPCM

#define WAVE_BLOCK_COUNT		256
#define WAVE_BLOCK_SIZE			1024

class AFX_EXT_CLASS CWaveOut : public CWnd
{
// Construction
public:
	CWaveOut();

// Attributes
public:

// Operations
public:

// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CWaveOut)
	//}}AFX_VIRTUAL

// Implementation
public:
	virtual ~CWaveOut();

	// Generated message map functions
protected:
	//{{AFX_MSG(CWaveOut)
		// NOTE - the ClassWizard will add and remove member functions here.
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()

public:
	BOOL CompareCurrentSetting(DWORD AudioFormat, DWORD AudioChannel, DWORD BitPerSample, DWORD Frequency);
	BOOL WaveOutOpen(DWORD AudioFormat, DWORD AudioChannel, DWORD BitPerSample, DWORD Frequency);
	void WaveOutClose();
	BOOL WriteAudioBlock(BYTE *pBlock, DWORD dwSize);
	void WaveOutProc();
	BOOL IsWaveOutOpen();

	int GetCurrentQueueNumber();

private:
	WAVEFORMATEX wfx;

	HWAVEOUT m_hWaveOut;
	CRITICAL_SECTION m_cs;
	WAVEHDR *m_pWaveHdr;
	int m_nWaveFreeBlockCount;
	int m_nWaveCurrentBlock;
	int m_nWavePlayBlock;
	BOOL m_fPlayBlock;
	BOOL m_fOpenWaveOut;

	WAVEHDR *AllocateBlocks(int nSize, int nCount);
	void FreeBlocks(WAVEHDR *pBlocks);

};

/////////////////////////////////////////////////////////////////////////////

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_WAVEOUT_H__EBD2FFED_D17A_45B0_9E61_5EBDCC3F9898__INCLUDED_)
