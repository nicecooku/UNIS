#if !defined(AFX_MCISOUND_H__BB0175BD_78E1_27E2_A4B7_597894E3B3E3__INCLUDED_)
#define AFX_MCISOUND_H__BB0175BD_78E1_27E2_A4B7_597894E3B3E3__INCLUDED_

#include "mmsystem.h"

class CMciSound
{ 
    public:
		
		//출력용 생성자
     	CMciSound       (HWND hWnd, LPSTR lpszFileName);
		//녹음용 생성자
     	CMciSound       (LPSTR lpszFileName,DWORD Sec);
		//소멸자
     	~CMciSound      ();
		//재생
        BOOL Play();
		//멈춤
		void Pause();
		//처음으로
		BOOL Home();
		//마지막으로
		BOOL End();
		//데이타의 총 시간
        UINT m_nTime;
	protected:	      
		MCI_OPEN_PARMS mciOpenParms;
		MCI_PLAY_PARMS mciPlayParms;
		MCI_RECORD_PARMS mciRecordParms;
		MCI_SAVE_PARMS mciSaveParms;
		DWORD wDeviceID;
};

#endif // !defined(AFX_MCISOUND_H__BB0175BD_78E1_27E2_A4B7_597894E3B3E3__INCLUDED_)
