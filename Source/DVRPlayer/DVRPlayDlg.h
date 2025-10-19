
// DVRPlayDlg.h : header file
//

#pragma once

#include "StaticScreen.h"
#include "dra_api.h"
#include "afxwin.h"
#include "SliderStatic.h"
#include "WaveOut.h"
#include "MsgDlg.h"


struct Time_Info
{
	WORD	year;
	BYTE	mon;
	BYTE	day;
	BYTE	hour;
	BYTE	min;
	BYTE	sec;
	BYTE	dummy;
};

struct stDVRConfig
{
	char ip[20];
	int  port;
	char id[20];
	char pwd[20];
	int  channel;          //ComboList    	

	Time_Info ti;

// 	int  year;            
// 	int  month;
// 	int  day;
// 	int  second;
	//BYTE Reserved[128];
};

// CDVRPlayDlg dialog
class CDVRPlayDlg : public CDialog
{
// Construction
public:
	CDVRPlayDlg(CWnd* pParent = NULL);	// standard constructor
	virtual ~CDVRPlayDlg();

	RECT			m_rcScreen;

	double			m_dRate;
	int				m_nCams;


	CMutex			m_lock;
	BOOL			m_bValid;
	BYTE			*m_pBuff;

	// DVR 접속 정보
	char			m_szIp[SIZE_SDK_TEXT+1];
	char			m_szId[SIZE_SDK_TEXT+1];
	int				m_nPort;
	char			m_szPwd[SIZE_SDK_TEXT+1];
	int				m_nChannel;
	//
	// 영상 정보
	int				m_nYear;
	int				m_nMonth;
	int				m_nDay;
	int				m_nSecond;
	//

	dra_search_t	*search;
	dra_play_t		*play;
	int				m_channel;
	int				m_curch;

	BOOL			m_bAudio;
	CWaveOut				*wave_out;

	stDVRConfig		m_dvrConfig;

	// message box
	int HideMsg(void);
	void ShowMsg(const char *pMsg);
	CMsgDlg			m_dlgMsg;
	BOOL			m_bMsg;
	//

public:
	void ConnectDVR();
	static int FnSearchNotify(void *pVoid, int cb_type, long value);
	int SearchNotify(int cb_type, int value);
	static int FnPlayNotify(void *pVoid, int cb_type, long value);
	int PlayNotify(int cb_type, int value);
	static int FnPlayAv(void *pVoid, int ch, dra_time_t *t, dra_image_t *img, dra_stream_t *vstream, dra_sound_t *snd);
	int PlayAv(int ch, dra_time_t *t, dra_image_t *img, dra_stream_t *vstream, dra_sound_t *snd);
	static int FnDvrEvent(void *pVoid, dra_time_t *tm, int event_type, int event_ch, const char *event_text);
	int DvrEvent(dra_time_t *tm, int event_type, int event_ch, const char *event_text);


	void setEventType();


// Dialog Data
	enum { IDD = IDD_DVRPLAY_DIALOG };

	protected:
	virtual void DoDataExchange(CDataExchange* pDX);	// DDX/DDV support


// Implementation
protected:
	HICON m_hIcon;

	// Generated message map functions
	virtual BOOL OnInitDialog();
	afx_msg void OnSysCommand(UINT nID, LPARAM lParam);
	afx_msg void OnPaint();
	afx_msg HCURSOR OnQueryDragIcon();
	DECLARE_MESSAGE_MAP()
public:
	CStaticScreen m_wndScreen;
	afx_msg void OnDestroy();
	afx_msg void OnTimer(UINT_PTR nIDEvent);
	CEdit m_editTime;
	CSliderStatic m_staticSlider;
	CButton m_btnFB;
	CButton m_btnPB;
	CButton m_btnPause;
	CButton m_btnPF;
	CButton m_btnFF;
	afx_msg void OnBnClickedMediaFbButton();
	afx_msg void OnBnClickedMeidaPbButton();
	afx_msg void OnBnClickedMediaPauseButton();
	afx_msg void OnBnClickedMediaPfButton();
	afx_msg void OnBnClickedMediaFfButton();
	afx_msg BOOL OnCopyData(CWnd* pWnd, COPYDATASTRUCT* pCopyDataStruct);
	afx_msg void OnBnClickedBtClose();
	afx_msg void OnBnClickedBtLive();
};
