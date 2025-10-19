
// DVRPlay.h : main header file for the PROJECT_NAME application
//

#pragma once

#ifndef __AFXWIN_H__
	#error "include 'stdafx.h' before including this file for PCH"
#endif

#include "resource.h"		// main symbols


// CDVRPlayApp:
// See DVRPlay.cpp for the implementation of this class
//

static int timeout_sec = 5;

class CDVRPlayApp : public CWinAppEx
{
public:
	CDVRPlayApp();

// Overrides
	public:
	virtual BOOL InitInstance();

// Implementation

	DECLARE_MESSAGE_MAP()
};

#define SIZE_SDK_TEXT	100

typedef struct {
	// LOGIN
	char	szIp[SIZE_SDK_TEXT+1];
	char	szId[SIZE_SDK_TEXT+1];
	int		nPort;
	char	szPwd[SIZE_SDK_TEXT+1];
} cfg_t;

void CFG_Init(void);
void CFG_Read(cfg_t *pSet);
void CFG_Write(cfg_t *pSet);

void YCbCrtoRGB(BYTE *buf, BYTE *y, BYTE *cb, BYTE *cr, int wid, int hi, int* pitch, int dst_wi, int dst_hi, int *r_wi, int *r_hi);


extern CDVRPlayApp theApp;