#ifndef _UNIONDEFS_H_
#define _UNIONDEFS_H_

/////////////////////////////////////////////////////////
// running mode
/////////////////////////////////////////////////////////
#define RUN_DISPLAY		0x1
#define RUN_RECORD		0x2
#define RUN_TRANSMIT	0x4

/////////////////////////////////////////////////////////
// callback
/////////////////////////////////////////////////////////

typedef VOID (CALLBACK*	DEVICE_FOUND_CALLBACK)(LPVOID pCaller, LPVOID lpData);
typedef VOID (CALLBACK*	ENDOF_PLAYBACK_CALLBACK)();
typedef UINT (CALLBACK* CallbackEventHandler) (
     UINT Message,
     UINT Reserved,
     UINT wParam,
     UINT lParam);

/////////////////////////////////////////////////////////
// configuration info
/////////////////////////////////////////////////////////

typedef struct _tagCAMERAINFO
{
	UINT use;
	char ip[16]; // ip address of camera
	UINT port; // http port
	char id[64]; // user id for camera access
	char pwd[64]; // user password for camera access
	UINT width; // image resolution - width
	UINT height; // image resolution - height
	UINT fps; // frame rate of stream
	UINT bps; // bitrate of stream
	char uri[MAX_PATH]; // general service uri. 140226 added. tizone
	char media_uri[MAX_PATH]; // media related service uri. 140226 added. tizone
	char media_addr[128]; // video stream address (media address for rtp/rtsp)

} CAMERAINFO, *LPCAMERAINFO;

typedef struct _tagUNIONCONFIG
{
	CAMERAINFO camera_info[4];
	int pre_record[4]; // channel º° pre-record duration. 1~15sec.
	int post_record[4]; // channel º° post-record duration. 1~15sec.
	int use_full_record[4]; // 0:event record, 1:full record
	int live_port;
	int search_port;

} UNIONCONFIG, *LPUNIONCONFIG;


/////////////////////////////////////////////////////////
// dicovered device info
/////////////////////////////////////////////////////////

typedef struct _tagDEVICEINFO {
	char name[64];
	char ip[16];
	UINT port;
	char id[64];
	char pwd[64];
	char uri[MAX_PATH];
	char device_uri[MAX_PATH];
	char media_uri[MAX_PATH];
	char vendor[32];
	char model[32];
	char fwversion[64];
} DEVICEINFO, *LPDEVICEINFO;

typedef struct _tagOnvifParamProfile
{
	char strName[128];
	char strToken[128];
	int nCodecID;
	int nWidth;
	int nHeight;
	int nQuality;
	int nFramerate;
	int nBitrate;
} OnvifParamProfile, *LPOnvifParamProfile;


/////////////////////////////////////////////////////////
// server info for client
/////////////////////////////////////////////////////////

typedef struct _tagSERVERINFO
{
	char ip[16];
	UINT port;
} SERVERINFO, *LPSERVERINFO;

#endif // _UNIONDEFS_H_
