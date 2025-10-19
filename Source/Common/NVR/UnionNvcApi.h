#if !defined(AFX_UNIONNVCAPI_H__0649543B_4324_43CD_9828_E93F6DDF1ECC__INCLUDED_)
#define AFX_UNIONNVCAPI_H__0649543B_4324_43CD_9828_E93F6DDF1ECC__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// UnionNvcApi.h : header file
//

#include "UnionDefs.h"

/////////////////////////////////////////////////////////////////////////////
// CUnionNvcApi window

class AFX_EXT_CLASS CUnionNvcApi : public CWnd
{
// Construction
public:
	CUnionNvcApi();

// Attributes
private:
	CWnd* m_pDrawWnd[4];
	CWnd* m_pPlaybackWnd[4];

	SERVERINFO m_ServerInfo;

public:

// Operations
public:

	// Apis
	int  Connect(LPSTR ip, UINT port); // connect first of all
	int  Run(BYTE ch[4], int mode); // live start, mode: 0x1=display,0x2=record(not used in client),0x4=transmit(not used in client). ex.) Run(RUN_DISPLAY)
	int  Stop(); // live stop
	int  Playback(BYTE ch[4], SYSTEMTIME start_time, UINT duration, ENDOF_PLAYBACK_CALLBACK eop=0); // playback start
	int  StopPlayback(); // playback stop
	void PausePlayback(); // playback pause
	void ResumePlayback(); // playback resume
	int  SetDrawWindows(CWnd* pWnd[4]); // drawing windows
	int  ChangeDrawWindows(CWnd* pWnd[4]); // change drawing windows
	int  SetPlaybackWindows(CWnd* pWnd[4]); // playback drawing windows
	int  ChangePlaybackWindows(CWnd* pWnd[4]); // change playback windows
	int  UpdateScreenSize(); // resize drawing windows
	int  GetRecordTimeInfo(SYSTEMTIME* oldTm, SYSTEMTIME* newTm); // get record time info
	BOOL IsConnected();

	void SetPreTimes(BYTE pre[4]); // 채널 별 Pre- times
	int  GetRecordDates(int year, int mon, BYTE exists[31]); // 지정 월의 각 날짜 별 레코드 존재 유무. 1:있음. 0: 없음
	int  GetRecordHours(int year, int mon, int day, BYTE exists[4][24]); // 채널 별, 지정 일의 각 시간 별 레코드 존재 유무.
	int  GetRecordMinutes(int year, int mon, int day, int hour, BYTE exists[4][60]); // 채널 별 지정 시간의 각 분 별 레코드 존재 유무.

	// for OSD
	void SetOSDFont(BYTE obj, LOGFONT lf); // obj:1=live,2=playback
	void SetOSD(BYTE obj, int ch, int idx, int x, int y, LPSTR txt, COLORREF txtColor); // idx: 각 채널 당 최대 4개의 OSD 를 지원한다.
	void SetRecordTimeStampOn(BOOL on, int x=0, int y=0, COLORREF txtColor=COLORREF(RGB(255,0,0)));


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CUnionNvcApi)
	//}}AFX_VIRTUAL

// Implementation
public:
	virtual ~CUnionNvcApi();

	// Generated message map functions
protected:
	//{{AFX_MSG(CUnionNvcApi)
		// NOTE - the ClassWizard will add and remove member functions here.
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

/////////////////////////////////////////////////////////////////////////////

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_UNIONNVCAPI_H__0649543B_4324_43CD_9828_E93F6DDF1ECC__INCLUDED_)
