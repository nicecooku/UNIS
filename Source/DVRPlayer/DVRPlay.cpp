
// DVRPlay.cpp : Defines the class behaviors for the application.
//

#include "stdafx.h"
#include "DVRPlay.h"
#include "DVRPlayDlg.h"


#include "dra_api.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#endif


// CDVRPlayApp

BEGIN_MESSAGE_MAP(CDVRPlayApp, CWinAppEx)
	ON_COMMAND(ID_HELP, &CWinApp::OnHelp)
END_MESSAGE_MAP()


// CDVRPlayApp construction

CDVRPlayApp::CDVRPlayApp()
{
	// TODO: add construction code here,
	// Place all significant initialization in InitInstance
}


// The one and only CDVRPlayApp object

CDVRPlayApp theApp;


// CDVRPlayApp initialization

BOOL CDVRPlayApp::InitInstance()
{
	// InitCommonControlsEx() is required on Windows XP if an application
	// manifest specifies use of ComCtl32.dll version 6 or later to enable
	// visual styles.  Otherwise, any window creation will fail.
	INITCOMMONCONTROLSEX InitCtrls;
	InitCtrls.dwSize = sizeof(InitCtrls);
	// Set this to include all the common control classes you want to use
	// in your application.
	InitCtrls.dwICC = ICC_WIN95_CLASSES;
	InitCommonControlsEx(&InitCtrls);

	CWinAppEx::InitInstance();

	AfxEnableControlContainer();

	// Standard initialization
	// If you are not using these features and wish to reduce the size
	// of your final executable, you should remove from the following
	// the specific initialization routines you do not need
	// Change the registry key under which our settings are stored
	// TODO: You should modify this string to be something appropriate
	// such as the name of your company or organization
	SetRegistryKey(_T("Local AppWizard-Generated Applications"));

 	CFG_Init();

	dra_init();

	CDVRPlayDlg dlg;
	m_pMainWnd = &dlg;
	INT_PTR nResponse = dlg.DoModal();
	if (nResponse == IDOK)
	{
		// TODO: Place code here to handle when the dialog is
		//  dismissed with OK
	}
	else if (nResponse == IDCANCEL)
	{
		// TODO: Place code here to handle when the dialog is
		//  dismissed with Cancel
	}
	
	dra_exit();

	// Since the dialog has been closed, return FALSE so that we exit the
	//  application, rather than start the application's message pump.
	return FALSE;
}


#define FNAME_SETTING			m_strFile

#define	SEC_LOGIN				"LOGIN"

#define KEY_IP					"IP"
#define KEY_PORT				"PORT"
#define KEY_ID					"ID"
#define KEY_PWD					"PWD"

static CString	m_strFile = "c:\\DvrConInfo.cfg";



void CFG_Init(void)
{
	m_strFile = "";

	char *HOMEDRIVE = getenv("HOMEDRIVE");
	char *HOMEPATH  = getenv("HOMEPATH");
	if (HOMEDRIVE)
	{
		m_strFile = HOMEDRIVE;
	}
	if (HOMEPATH)
	{
		m_strFile += HOMEPATH;
	}
	m_strFile += "\\DvrSdk.cfg";
}

void CFG_Read(cfg_t *pSet)
{
	memset(pSet, 0, sizeof(cfg_t));
	// IP
	GetPrivateProfileString(SEC_LOGIN, KEY_IP, "", pSet->szIp, SIZE_SDK_TEXT, FNAME_SETTING);
	pSet->szIp[SIZE_SDK_TEXT] = 0;
	// PORT
	pSet->nPort = GetPrivateProfileInt(SEC_LOGIN, KEY_PORT, 8000, FNAME_SETTING);
	// ID
	GetPrivateProfileString(SEC_LOGIN, KEY_ID, "", pSet->szId, SIZE_SDK_TEXT, FNAME_SETTING);
	pSet->szId[SIZE_SDK_TEXT] = 0;
	// PWD
	GetPrivateProfileString(SEC_LOGIN, KEY_PWD, "", pSet->szPwd, SIZE_SDK_TEXT, FNAME_SETTING);
	pSet->szPwd[SIZE_SDK_TEXT] = 0;
}

void CFG_Write(cfg_t *pSet)
{
	char	szTmp[SIZE_SDK_TEXT+1];
	// IP
	WritePrivateProfileString(SEC_LOGIN, KEY_IP, pSet->szIp, FNAME_SETTING);
	// PORT
	sprintf(szTmp, "%d", pSet->nPort);
	WritePrivateProfileString(SEC_LOGIN, KEY_PORT, szTmp, FNAME_SETTING);
	// ID
	WritePrivateProfileString(SEC_LOGIN, KEY_ID, pSet->szId, FNAME_SETTING);
	// PWD
	WritePrivateProfileString(SEC_LOGIN, KEY_PWD, pSet->szPwd, FNAME_SETTING);
}


//#define TEST_SCALE
// 헤더파일
// 라이브러리 libswscale.a libgcc.a libmingwex.a libavutil.a
// c:/msys/1.0/local/lib; c:/mingw/lib; c:/mingw/lib/gcc/mingw32/3.4.5; c:/mingw/lib/gcc/mingw32/4.5.0

#ifdef TEST_SCALE
#ifdef __cplusplus
extern "C" {
#endif

#define __STDC_CONSTANT_MACROS

#include "libswscale/swscale.h"

#ifdef __cplusplus
}
#endif
#endif


void YCbCrtoRGB(BYTE *buf, BYTE *y, BYTE *cb, BYTE *cr, int wid, int hi, int* pitch, int dst_wid, int dst_hi, int *r_wi, int *r_hi)
{
#ifndef TEST_SCALE
	int		r, x, idx, cx;
	double	Y, Cb, Cr;

	cx	= wid * 3;

	for(r = 0; r < hi; r++)
	{
		for(x = 0; x < wid; x++)
		{
			Y  = (double)y[(r*(pitch[0])) + x];
			Cb = (double)cb[((r>>1)*pitch[1]) + (x>>1)] - 128.0;
			Cr = (double)cr[((r>>1)*pitch[2]) + (x>>1)] - 128.0;	
			idx	= ((hi - 1 - r) * cx) + (x * 3);
			buf[idx + 2]	= (BYTE)(min(255,(max(0,(Y + 1.40200*Cr))))); // r
			buf[idx + 1]	= (BYTE)(min(255,(max(0,(Y - 0.34414*Cb - 0.71414*Cr))))); // g
			buf[idx + 0]	= (BYTE)(min(255,(max(0,(Y + 1.77200*Cb))))); // b
		}
	}
	*r_wi = wid;
	*r_hi = hi;
#else	// 위, 아래 뒤집혔음
	struct SwsContext *sws;

	//	unsigned char tbuf[1024*768*6];
	unsigned char *tbuf = (unsigned char *)malloc(1024*768*6);

	// 포맷 변환
	sws= sws_getContext(wid, hi, PIX_FMT_YUV420P, wid, hi, PIX_FMT_BGR24, SWS_BILINEAR, NULL, NULL, NULL);

	uint8_t *rgb_dst[3]= {tbuf, NULL, NULL};
	int rgb_stride[3]={wid*3, 0, 0};

	uint8_t *yuv_src[4]= {y, cb, cr, NULL};

	sws_scale(sws, yuv_src, pitch, 0, hi, rgb_dst, rgb_stride);
	sws_freeContext(sws);



	// 스케일
	sws= sws_getContext(wid, hi, PIX_FMT_BGR24, dst_wid, dst_hi, PIX_FMT_BGR24, SWS_BILINEAR, NULL, NULL, NULL);

	uint8_t *rgb_dst1[3]= {buf, NULL, NULL};

	uint8_t *yuv_src1[4]= {tbuf, NULL};

	int rgb_stride1[3]={dst_wid*3, 0, 0};
	sws_scale(sws, yuv_src1, rgb_stride, 0, hi, rgb_dst1, rgb_stride1);
	sws_freeContext(sws);

	*r_wi = dst_wid;
	*r_hi = dst_hi;

	free(tbuf);

#endif
}
