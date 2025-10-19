#pragma once

#include "CustomButton.h"
#include "afxwin.h"
#include "StaticScreen.h"
#include "MsgDlg.h"
#include "dra_api.h"
#include "dav_api.h"
#include "afxcmn.h"
#include "WaveOut.h"
#include "afxmt.h"

// CDVRLiveDlg 대화 상자입니다.

#define	SDK_MAX_CAM	32

class CDVRLiveDlg : public CDialog
{
	DECLARE_DYNAMIC(CDVRLiveDlg)
	RECT		m_rcScreen;
 
public:
	CDVRLiveDlg(CWnd* pParent = NULL);   // 표준 생성자입니다.
	virtual ~CDVRLiveDlg();

	void PtzInit(int nCam);
	CString		m_strPtz[SDK_MAX_CAM];
	BYTE		*m_pBuff[SDK_MAX_CAM];
	int			m_nCam;
	int			m_nViewCams;

	BOOL			m_bValid;
	BOOL			m_bAudio;
	CMutex			m_lock;

	dra_live_t			*live;
	static int FnDvrNotify(void *pVoid, int cb_type, long value);
	int DvrNotify(int cb_type, int value);
	static int FnDvrAv(void *pVoid, int cam, dra_time_t *tm, dra_image_t *img, dra_stream_t *vstream, dra_sound_t *snd);
	int DvrAv(int cam, dra_time_t *tm, dra_image_t *img, dra_stream_t *vstream, dra_sound_t *snd);
	static int FnDvrEvent(void *pVoid, dra_time_t *tm, int event_type, int event_ch, const char *event_text);
	int DvrEvent(dra_time_t *tm, int event_type, int event_ch, const char *event_text);

	void LiveViewerConnect();

	dav_audio_t			*audio;
	CWaveOut				*wave_out;


	// DVR 접속 정보
	char			m_szIp[SIZE_SDK_TEXT+1];
	char			m_szId[SIZE_SDK_TEXT+1];
	int				m_nPort;
	char			m_szPwd[SIZE_SDK_TEXT+1];
	int				m_nChannel;
	//
	int m_cxScreen;
	int m_cyScreen;


	// 대화 상자 데이터입니다.
	enum { IDD = IDD_DVRLIVE_DLG };

protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV 지원입니다.
	HICON m_hIcon;

	DECLARE_MESSAGE_MAP()
public:
	afx_msg void OnPaint();
public:
	virtual BOOL OnInitDialog();
public:
	CButton m_btnConnect;
public:
	CButton m_btnDisconnect;
public:
	CEdit m_editIp;
public:
	CEdit m_editPort;
public:
	CEdit m_editId;
public:
	CEdit m_editPwd;
public:
	CStaticScreen m_wndScreen;
public:
	afx_msg void OnDestroy();
//public:
	//afx_msg void OnBnClickedViewerConnect();
public:
	afx_msg void OnBnClickedViewerDisconnect();
public:
	CButton m_btnDiv01;
public:
	CButton m_btnDiv04;
public:
	CButton m_btnDiv09;
public:
	CButton m_btnDiv16;
	CButton m_btnDiv25;
public:
	CButton m_btnCam01;
public:
	CButton m_btnCam02;
public:
	CButton m_btnCam03;
public:
	CButton m_btnCam04;
public:
	CButton m_btnCam05;
public:
	CButton m_btnCam06;
public:
	CButton m_btnCam07;
public:
	CButton m_btnCam08;
	CButton m_btnCam09;
	CButton m_btnCam10;
	CButton m_btnCam11;
	CButton m_btnCam12;
	CButton m_btnCam13;
	CButton m_btnCam14;
	CButton m_btnCam15;
	CButton m_btnCam16;
	CButton m_btnCam17;
	CButton m_btnCam18;
	CButton m_btnCam19;
	CButton m_btnCam20;
public:
	afx_msg void OnBnClickedLayout1x1Button();
public:
	afx_msg void OnBnClickedLayout2x2Button();
public:
	afx_msg void OnBnClickedLayout3x3Button();
public:
	afx_msg void OnBnClickedLayout4x4Button();
public:
	afx_msg void OnBnClickedCh01Button();
public:
	afx_msg void OnBnClickedCh02Button();
public:
	afx_msg void OnBnClickedCh03Button();
public:
	afx_msg void OnBnClickedCh04Button();
public:
	afx_msg void OnBnClickedCh05Button();
public:
	afx_msg void OnBnClickedCh06Button();
public:
	afx_msg void OnBnClickedCh07Button();
public:
	afx_msg void OnBnClickedCh08Button();
public:
	afx_msg void OnBnClickedCh09Button();
public:
	afx_msg void OnBnClickedCh10Button();
public:
	afx_msg void OnBnClickedCh11Button();
public:
	afx_msg void OnBnClickedCh12Button();
public:
	afx_msg void OnBnClickedCh13Button();
public:
	afx_msg void OnBnClickedCh14Button();
public:
	afx_msg void OnBnClickedCh15Button();
public:
	afx_msg void OnBnClickedCh16Button();
public:
	CEdit m_editPtzCam;
public:
	CCustomButton m_btnPtzUp;
	CCustomButton m_btnPtzDown;
	CCustomButton m_btnPtzLeft;
	CCustomButton m_btnPtzRight;
	CCustomButton m_btnPtzFocusP;
	CCustomButton m_btnPtzFocusM;
	CCustomButton m_btnPtzZoomP;
	CCustomButton m_btnPtzZoomM;
public:
	LRESULT OnKeyDown(WPARAM KeyType, LPARAM Key); 
	LRESULT OnKeyRepeat(WPARAM KeyType, LPARAM Key);
	LRESULT OnKeyUp(WPARAM KeyType, LPARAM Key);
public:
	CEdit m_editTime;
public:
	CListCtrl m_listEvent;

	afx_msg void OnTimer(UINT_PTR nIDEvent);


	afx_msg void OnBnClickedCh17Button();
	afx_msg void OnBnClickedCh18Button();
	afx_msg void OnBnClickedCh19Button();
	afx_msg void OnBnClickedCh20Button();
	afx_msg void OnBnClickedLayout5x5Button();
	CButton m_btnSdInfo;
	CEdit m_editSdInfo;
	afx_msg void OnBnClickedSdinfo();
	afx_msg void OnBnClickedBtClose();
	afx_msg void OnBnClickedBtMax();
};

