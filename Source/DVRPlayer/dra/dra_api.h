///
/// Definition of @brief dra_xxx api
/// @file dra_api.h
/// @version 0.7.3.2
///	 0.7.3.2
///	  - maximun user connection function, if DVR is supported.
///	 0.7.3.1
///	  - add dra_live_set_backup_name, dra_live_start_backup, dra_live_stop_backup, dra_live_get_backup_info, dra_live_download_backup_player
///	  - add live camera color control function, dra_live_check_color, dra_live_apply_color, dra_live_get_color, dra_live_set_color
///	  - add DVR panic record function, dra_live_panic_record
///   - add dra_live_check_alarm_name, dra_live_get_alarm_name, dra_live_get_alarm_status for alarm control
///   - add CB_LIVE_ALARM_NAME callback which is called when dra_live_check_alarm_name executed
///	 0.7.3.0
///	  - NUL32 remote setup support, setup window auto resize
///	 0.7.2.9
///	  - add dra_get_authority function
///	 0.7.2.8
///	  - add event callback function, dra_play_set_event_cb and DRA_PET_TEXTIN
///   - implement live's event DRA_LET_TEXTIN
///   - implement search's textin data, dra_list_s ==> textin.szbuf
///	 0.7.2.7
///	  - add event search filter function, dra_search_set_filter_type. 
///	 0.7.2.6
///	  - fix dra_play's 1x speed play sync bug
///	 0.7.2.5
///	  - 32 channel DVR device support.
///	 0.7.2.4
///	  - dra_play_start() function's stream disable function is removed. dra_play_show() or dra_play_show_ex() API function is same as all scope.
///	 0.7.2.0
///	  - Add dra_play_show_ex function
///	 0.7.1.2
///	  - Add dra_num_alarm function
///  0.7.1.1
///   - Add dra_live_alar, DRA_LET_ALARM
///  0.7.1.0
///   - Add dra_set_login() timeout seconds parameter.
///	 0.7.0.8
///	  - implement AVI backup
///	 0.7.0.7
///	  - Add dra_live_show_ex api because of network dual stream transmission
///	 0.7.0.6
///	  - Be modified in Android time synchronization does not apply.
///	 0.7.0.5
///	  - 4NSYS recorded data backup scenarios modified.
///  0.7.0.4
///	  - Add the dra_num_audio, dra_num_sensor
///  0.7.0.3
///   - dra_setup_set_dll_path() result value is changed to integer.
///  0.7.0.2
///	  -	 dra_setup_set_dll_path() is added. This function set custom setup dll path.
///	  -  dra_setup_get_qt_version() is added. This function get DVR device qt version.
///	 0.7.0.1
///	  -  dra_get_reason() result value is changed to integer error code
///  0.7.0.0
///   -  Add DRA_SEARCH_LIST and related functions, dra_search_set_mode, dra_search_num_list, dra_search_get_list
///  0.6.9.2
///   -  Fixing the bug which dra_image_t's width is zero in PM08's live callback
///  0.6.9.1
///   -  Fixing the bug which dra_connected(dra_setup_t) return 0 when connected
///  0.6.9.0
///   -  change oem
///  0.6.8.7
///   -  Fixing the bug which UL's dgi_codec_decode return value
///  0.6.8.6
///   -  Fixing the bug which PR's play dra_stream_t.height value
///  0.6.8.5
///   -  Modifing ffmpeg 0.9.2 for win32
///   -  Implement dra_live_send_sound function
///  0.6.8.4
///   -  Modifing ffmpeg 0.8 for iphone
///  0.6.8.3
///   -  Fixing the bug which PM04's live view (live's fn_av)
///  0.6.8.2
///   -  Ignore dra_live_new's f_multi_view arguments which is not used
///  0.6.8.1
///   -  Implement dra_live_reboot_dvr function
///  0.6.8.0
///   -  Add the dra_live_send_sound, dra_live_reboot_dvr, CB_LIVE_HEALTH_INFO, dra_health_t
///  0.6.8.0
///   -  change oem
///  0.6.7.8
///   - Adding the object of oem
///   - Porting DNP_AC_PCMU audio codec for NST
///	 0.6.7.7 (English)
///	  - Fixing the bug which cable unplugged status notification code is not valid, when using live objects.
///	  - When using live objects, regardless of mode does not decode video stream to receive the unconditional change
///  0.6.7.6
///   - fix program shutdown after dra_backup_start api call which no file access authority in windows7
///  0.6.7.5
///   - Fixing the bug which reuse the live/search/setup object between ultima and Prestige/Standard
///  0.6.7.4
///   - Fixing the bug which Prestige/Standard PTZ Preset number mismatch
///  0.6.7.3
///   - NET_DVR_SDINFO porting for TI Standard
///  0.6.7.2
///   - Unifing error message!! (Login failed message)
///  0.6.7.1
///   - Porting Standard DVR
///  0.6.7.0
///   - Add the dra_live_check_sd_info, dra_sd_info_t, CB_LIVE_SD_INFO
///  0.6.6.6
///   - Tuning about the case of high system load and buffering of dra_play
///   - Fixing the bug which is abnormal action upon live viewing when video loss
///   - Adding the DRA_LET_CAMOFF, DRA_LET_COVERT
///  0.6.6.4
///   - Fixing the system down when try to connect or disconnect the illegal IP address of iPhone application
///  0.6.6.3
///   - Fixing the bug of dra_live_show and Improving the DRA_LET_VLOSS of NTIC(argus) live
///  0.6.6.2
///   - To make 'pause' in the case of cams_show is '0' upon playback
///  0.6.6.1
///   - Tuning the system load and syncronizing the screen upon live/play when CPU overload
///  0.6.6.0
///   - Adding the dra_set_oem
///  0.6.5.3
///   - Adding CB_LIVE_PORT_SEARCH, CB_LIVE_PORT_SETUP, CB_LIVE_PORT_WEB to  live call back
///  0.6.5.2
///   - Adding CB_PLAY_EOF and fixing the bug of leo play
///  0.6.5.1
///   - Amending the structure of dra_stream_t
///  0.6.5.0
///   - Adding dra_search_show, dra_play_show, dra_play_audio
///   - Changing the parameter of dra_live_ptz
///   - Adding dra_live_set_dec_mode, dra_play_set_dec_mode
///   - Changing the number of parameter of cbf_live_av, cbf_play_av
///  0.6.4.0
///   - dra_fwr_xxx api
///  0.6.3.2
///   - Fixing the bug which makes error to call the _start/_stop continuously in dra_live_stop
///  0.6.3.1
///   - optiomize for iphone
///  0.6.3.0
///   - Adding the object of dra_ubox_t
///  0.6.2.3
///   - Compiling under the api level-3 in circumstance of android-ndk-r5b
///  0.6.2.2
///   - Adding dl_file_size_ex(in order to know the size of big file)
///  0.6.2.1
///   - Fixing the disconnecting of network in PRXX live 
///  0.6.2.0
///   - Adding the api of controlling the buffering time of live 
///  0.6.1.1
///   - Adding the buffering function upon live/play 
///  0.6.1.0
///   - Adding dra_init/dra_exit
///   - Working on iPhone 
///  0.6.0.2
///   - Adding the backup function of PRXX
///  0.6.0.1
///   - Adding the PR04/08/16 module
///   - Applying the CRC upon PRXX remote setup
///  0.6.0.0
///   - Applying the ffmpeg version 0.52 and including with static
///  0.5.3.3
///   - Fixing the bug which is abnomally showd the channel name up backup play (to change ACP ==> UTF8)
///  0.5.5.2
///   - Adding RA_OEM_DVR1
///

#ifndef __DRA_API_H
#define __DRA_API_H

#ifdef __cplusplus
extern "C"{
#endif

#ifdef STATIC_LIB
	#define DRAEXPORT
#else
	#ifdef _USRDLL
		#define	DRAEXPORT	__declspec(dllexport)
	#else
		#define	DRAEXPORT	__declspec(dllimport)
	#endif
#endif



typedef struct dra_time_s {
	int		year;
	int		month;
	int		mday;
	int		hour;
	int		min;
	int		sec;
	int		milli;
} dra_time_t;

typedef enum {
	DRA_IMAGE_NONE			= 0,
	DRA_IMAGE_YUV420PLANE	= 1,
} DRA_IMAGE_TYPE;

typedef struct dra_image_s {
	int		type;			// DRA_IMAGE_TYPE
	int		width;
	int		height;
	int		pitch[3];
	void	*buf[3];
} dra_image_t;

typedef enum {
	DRA_SOUND_NONE			= 0,
	DRA_SOUND_PCM16			= 1,
	DRA_SOUND_MULAW			= 2,
} DRA_SOUND_TYPE;

typedef struct dra_sound_s {
	int		type;			// DRA_SOUND_TYPE
	int		sampling;
	int		len;
	void	*buf;		
} dra_sound_t;

typedef enum {
	DRA_CODEC_NONE			= 0,
	DRA_CODEC_H264			= 1,
} DRA_CODEC_TYPE;

typedef struct dra_stream_s {
	int		type;		// DRA_CODEC_TYPE
	int		len;
	void	*buf;
	// 부가정보
	int		width;		// 영상 width 
	int		height;		// 영상 height
	int		keyframe;	// 1:intra frame 0:inter frame
	int		show;		// 1:show after decoding, 0:don't show after decoding
} dra_stream_t;

typedef struct dra_sd_info_s {
	int		num_hdd;
	int		mirror;
	int		smart_on;
	double	total_size;
	double	percent;
	int		*hdd_type;			// type.. 0:nohdd 1:notformat 2:ok
	double	*hdd_size;
	double	*hdd_used;
	int		*smart_num_test;
	int		*smart_num_error;
	int		*smart_temp;
	void	*reserved1;
	void	*reserved2;
} dra_sd_info_t;

typedef struct dra_health_s {
	int			num_network_used;			// 네트웍 접속수
	double		total_hdd_size;				// 전체 하드 크기
	double		total_hdd_used;				// 전체 하드 사용량
	dra_time_t	rec_first;					// 녹화 시작 시간
	dra_time_t	rec_last;					// 녹화 끝 시간
	int			num_hdd;					// 장착 가능한 하드디스크 수 (현재 장착되어있는 하드디스크 갯수 아님)
	int			*hdd_type;					// type.. 0:nohdd 1:notformat 2:ok
	int			*smart_temp;				// 하드디스크 온도, DVR의 SMART 기능이 켜져있지 않을경우 0임, 단위는 Celsius
} dra_health_t;

typedef enum {
	DRA_SEARCH_TIME		= 0,
	DRA_SEARCH_LIST		= 1,
} DRA_SEARCH_MODE;

typedef enum {
	DRA_LIST_REC		= 0,
	DRA_LIST_SEN		= 1,
	DRA_LIST_MD			= 2,
	DRA_LIST_VL			= 3,
	DRA_LIST_TEXTIN		= 4,
	DRA_LIST_USER1		= 5,
	DRA_LIST_USER2		= 6,
	DRA_LIST_USER3		= 7,
	DRA_LIST_USER4		= 8,
} DRA_LIST_TYPE;

typedef enum {
	DRA_QUALITY_LOW		= 0,
	DRA_QUALITY_MED		= 1,
	DRA_QUALITY_HIGH	= 2,
	DRA_QUALITY_SUPER	= 3,
} DRA_QUALITY_TYPE;

typedef struct {
	int		on;		// color 컨트롤 가능 여부 (현재 HD 제품은 color 컨트롤 불가능함)
	int		bri;
	int		sat;
	int		hue;
	int		con;
} dra_color_t;

typedef struct dra_list_s {
	DRA_LIST_TYPE	type;
	int			ch;
	int			year;
	int			month;
	int			mday;
	int			hour;
	int			min;
	int			sec;
	int			dur;
	union {
		struct {
				int		xres;
				int		yres;
				double	fps;
				DRA_QUALITY_TYPE	quality;
				int		audio;
		} rec;
		struct {
				char	*szbuf;
		} textin;
		struct {
				int		loss;
		} vloss;
	} d;
} dra_list_t;


// common

#define CB_DRA_BASE				(0x00010000)

#define CB_DRA_CONNECT			(CB_DRA_BASE + 1)		// 0: success / else: fail
#define CB_DRA_EXIT				(CB_DRA_BASE + 2)		// 0: successful exit / else: error exit


#define DRA_AUTH_SETUP		(0x01<<0)	//RA_AUTH_SETUP
#define DRA_AUTH_SEARCH		(0x01<<1)	//RA_AUTH_SEARCH
#define DRA_AUTH_BACKUP		(0x01<<2)	//RA_AUTH_BACKUP
#define DRA_AUTH_PTZ		(0x01<<3)	//RA_AUTH_PTZ
#define DRA_AUTH_NETWORK	(0x01<<4)	//RA_AUTH_NETWORK
#define DRA_AUTH_FULL		(DRA_AUTH_SETUP | DRA_AUTH_SEARCH | DRA_AUTH_BACKUP | DRA_AUTH_PTZ | DRA_AUTH_NETWORK)


// LET: LIVE EVENT TYPE
#define DRA_LET_NONE			0
#define DRA_LET_SENSOR			1
#define DRA_LET_MOTION			2
#define DRA_LET_TEXTIN			3		// event_text ==> textin string
#define DRA_LET_VLOSS			4
#define DRA_LET_RECORD			5
#define DRA_LET_CAMOFF			6
#define DRA_LET_COVERT			7
#define DRA_LET_ALARM			8
#define	DRA_LET_SYSTEM			10

#define DRA_LET_SENSOR_CHANNEL	20
#define DRA_LET_MOTION_CHANNEL	21
#define DRA_LET_TEXTIN_CHANNEL	22


typedef int (*cbf_notify)(void *p_data, int cb_type, long value);

#define CB_LIVE_BASE				(0x00070000)

#define CB_LIVE_PORT_SEARCH			(CB_LIVE_BASE+0x0001)		// Search(Playback) port number
#define CB_LIVE_PORT_SETUP			(CB_LIVE_BASE+0x0002)		// Remote Setup port number
#define CB_LIVE_PORT_WEB			(CB_LIVE_BASE+0x0003)		// web port number
#define CB_LIVE_SD_INFO				(CB_LIVE_BASE+0x0010)		// value	==> (dra_sd_info_t *) type casting
#define CB_LIVE_HEALTH_INFO			(CB_LIVE_BASE+0x0011)		// value	==> (dra_health_t *) type casting
#define CB_LIVE_COLOR				(CB_LIVE_BASE+0x0020)		// value	==> (dra_color_t *) type casting
#define CB_LIVE_PANIC_RECORD		(CB_LIVE_BASE+0x0028)		// value	==> 0:off else:on
#define	CB_LIVE_BACKUP_START		(CB_LIVE_BASE+0x0030)		// value	==> 0: success / else: fail
#define	CB_LIVE_BACKUP_STOP			(CB_LIVE_BASE+0x0031)
#define	CB_LIVE_BACKUP_PROG			(CB_LIVE_BASE+0x0032)
#define	CB_LIVE_DOWNLOAD_BACKUP_PLAYER		(CB_LIVE_BASE+0x0033)		// value	==> 0: success / else: fail
#define CB_LIVE_ALARM_NAME			(CB_LIVE_BASE+0x0034)		// value	==> none


typedef int (*exp_dra_get_version)(char *ver, int len);
typedef void (*exp_dra_init)(void);
typedef void (*exp_dra_exit)(void);
typedef int (*exp_dra_set_login)(void *dra, const char *server, int port, const char *id, const char *pwd, int timeout_sec/* = 10*/);
typedef int (*exp_dra_set_cb)(void *dra, cbf_notify fn, void *cb_data);
typedef int (*exp_dra_num_cam)(void *dra);
typedef int (*exp_dra_num_audio)(void *dra);
typedef int (*exp_dra_num_sensor)(void *dra);
typedef int (*exp_dra_num_alarm)(void *dra);
typedef int (*exp_dra_client_id)(void *dra);
typedef int (*exp_dra_cam_valid)(void *dra, int cam);
typedef int (*exp_dra_get_reason)(void *dra, char *reason, int len);
typedef int (*exp_dra_get_model)(void *dra, char *model, int len);
typedef int (*exp_dra_get_ptz_driver)(void *dra, int cam, char *driver, int len);
typedef int (*exp_dra_get_cam_name)(void *dra, int cam, char *name, int len);
typedef int (*exp_dra_connected)(void *dra);
typedef int (*exp_dra_get_data)(void *dra, const char *item, unsigned int *data);
typedef int (*exp_dra_get_dvr_name)(void *dra, char *name, int len);
typedef int (*exp_dra_get_authority)(void *dra);


DRAEXPORT int dra_get_version(char *ver, int len);
DRAEXPORT void dra_init(void);
DRAEXPORT void dra_exit(void);
DRAEXPORT int dra_set_login(void *dra, const char *server, int port, const char *id, const char *pwd, int timeout_sec/* = 10*/);
DRAEXPORT int dra_set_cb(void *dra, cbf_notify fn, void *cb_data);
DRAEXPORT int dra_num_cam(void *dra);
DRAEXPORT int dra_num_audio(void *dra);
DRAEXPORT int dra_num_sensor(void *dra);
DRAEXPORT int dra_num_alarm(void *dra);
DRAEXPORT int dra_client_id(void *dra);
DRAEXPORT int dra_cam_valid(void *dra, int cam);
DRAEXPORT int dra_get_reason(void *dra, char *reason, int len);
DRAEXPORT int dra_get_model(void *dra, char *model, int len);
DRAEXPORT int dra_get_ptz_driver(void *dra, int cam, char *driver, int len);
DRAEXPORT int dra_get_cam_name(void *dra, int cam, char *name, int len);
DRAEXPORT int dra_connected(void *dra);
/// item ==> "dvr version"   data ==> 0x01000208 ==> 1.0.2.8 버전
DRAEXPORT int dra_get_data(void *dra, const char *item, unsigned int *data);
DRAEXPORT int dra_get_dvr_name(void *dra, char *name, int len);
DRAEXPORT int dra_set_oem(void *dra, char *szoem);
DRAEXPORT int dra_get_authority(void *dra);

// live

struct dra_live_s;
typedef struct dra_live_s dra_live_t;
typedef int (*cbf_live_av)(void *p_data, int cam, dra_time_t *t, dra_image_t *img, dra_stream_t *vstream, dra_sound_t *snd);
typedef int (*cbf_live_event)(void *p_data, dra_time_t *t, int event_type, int event_ch, const char *event_text);

typedef dra_live_t* (*exp_dra_live_new)(int client_id, int f_multi_view);
typedef void (*exp_dra_live_delete)(dra_live_t *dra);
typedef int (*exp_dra_live_start)(dra_live_t *dra);
typedef int (*exp_dra_live_stop)(dra_live_t *dra);
typedef int (*exp_dra_live_set_av_cb)(dra_live_t *dra, cbf_live_av fn_av, void *cb_data);
typedef int (*exp_dra_live_set_event_cb)(dra_live_t *dra, cbf_live_event fn_event, void *cb_data);
typedef int (*exp_dra_live_ptz)(dra_live_t *dra, int cmd, int cam, int data);
typedef int (*exp_dra_live_multi_view)(dra_live_t *dra, int num_cam, int start_cam);
typedef int (*exp_dra_live_show)(dra_live_t *dra, int cams);
typedef int (*exp_dra_live_audio)(dra_live_t *dra, int audio);
typedef int (*exp_dra_live_audio_ex)(dra_live_t *dra, int channel, int on);
typedef int (*exp_dra_live_audio_link)(dra_live_t *dra, int audio);
typedef int (*exp_dra_live_set_max_fps)(dra_live_t *dra, int max_fps);
typedef int (*exp_dra_live_set_buffering)(dra_live_t *dra, int milli);
typedef int (*exp_dra_live_set_dec_mode)(dra_live_t *dra, int skip_dec);
typedef int (*exp_dra_live_check_sd_info)(dra_live_t *dra, int skip_dec);
typedef int (*exp_dra_live_send_sound)(dra_live_t *dra, dra_sound_t *sound);
typedef int (*exp_dra_live_reboot_dvr)(dra_live_t *dra);
typedef int (*exp_dra_live_alarm)(dra_live_t *dra, int ch_bits, int on_bits);
typedef int (*exp_dra_live_check_color)(dra_live_t *dra);
typedef int (*exp_dra_live_apply_color)(dra_live_t *dra, int save);
typedef int (*exp_dra_live_get_color)(dra_live_t *dra, int cam, dra_color_t *color);
typedef int (*exp_dra_live_set_color)(dra_live_t *dra, int cam, dra_color_t *color);	// ignore on field
typedef int (*exp_dra_live_panic_record)(dra_live_t *dra, int on);
typedef int (*exp_dra_live_set_backup_name)(dra_live_t *dra, const char *backup_player_fname, const char *save_fname);
typedef int (*exp_dra_live_start_backup)(dra_live_t *dra, int backup_type);
typedef int (*exp_dra_live_stop_backup)(dra_live_t *dra);
typedef int (*exp_dra_live_get_backup_info)(dra_live_t *dra, double *total_size, dra_time_t *first, dra_time_t *last);
typedef int (*exp_dra_live_download_backup_player)(dra_live_t *dra, const char *backup_player_fname);
typedef int (*exp_dra_live_check_alarm_name)(dra_live_t *dra);
typedef int (*exp_dra_live_get_alarm_name)(dra_live_t *dra, int ch, char *szname, int len);
typedef int (*exp_dra_live_get_alarm_status)(dra_live_t *dra, int *status_bits);

DRAEXPORT dra_live_t* dra_live_new(int client_id, int f_multi_view);
DRAEXPORT void dra_live_delete(dra_live_t *dra);
DRAEXPORT int dra_live_start(dra_live_t *dra);
DRAEXPORT int dra_live_stop(dra_live_t *dra);
DRAEXPORT int dra_live_set_av_cb(dra_live_t *dra, cbf_live_av fn_av, void *cb_data);
DRAEXPORT int dra_live_set_event_cb(dra_live_t *dra, cbf_live_event fn_event, void *cb_data);
DRAEXPORT int dra_live_ptz(dra_live_t *dra, int cmd, int cam, int data);
DRAEXPORT int dra_live_multi_view(dra_live_t *dra, int num_cam, int start_cam);
DRAEXPORT int dra_live_show(dra_live_t *dra, int cams);
DRAEXPORT int dra_live_show_ex(dra_live_t *dra, int cams, int cams_low, int cams_rec);
DRAEXPORT int dra_live_audio(dra_live_t *dra, int audio);
DRAEXPORT int dra_live_audio_ex(dra_live_t *dra, int channel, int on);
DRAEXPORT int dra_live_audio_link(dra_live_t *dra, int audio);
DRAEXPORT int dra_live_set_max_fps(dra_live_t *dra, int max_fps);
DRAEXPORT int dra_live_set_buffering(dra_live_t *dra, int milli);		// range: 0 ~ 5000 0~5 seconds
DRAEXPORT int dra_live_set_dec_mode(dra_live_t *dra, int skip_dec);
DRAEXPORT int dra_live_check_sd_info(dra_live_t *dra);
DRAEXPORT int dra_live_send_sound(dra_live_t *dra, dra_sound_t *sound);	// if sound is NULL, stop send sound!!
DRAEXPORT int dra_live_reboot_dvr(dra_live_t *dra);
DRAEXPORT int dra_live_alarm(dra_live_t *dra, int ch_bits, int on_bits);	// ch: bit mask on_bits:bit mask
DRAEXPORT int dra_live_check_color(dra_live_t *dra);
DRAEXPORT int dra_live_apply_color(dra_live_t *dra, int save);
DRAEXPORT int dra_live_get_color(dra_live_t *dra, int cam, dra_color_t *color);
DRAEXPORT int dra_live_set_color(dra_live_t *dra, int cam, dra_color_t *color);	// ignore on field
DRAEXPORT int dra_live_panic_record(dra_live_t *dra, int on);
DRAEXPORT int dra_live_set_backup_name(dra_live_t *dra, const char *backup_player_fname, const char *save_fname);
DRAEXPORT int dra_live_start_backup(dra_live_t *dra, int backup_type);	// DRA_BT_AUTO, DRA_BT_AVI, DRA_BT_EXE
DRAEXPORT int dra_live_stop_backup(dra_live_t *dra);
DRAEXPORT int dra_live_get_backup_info(dra_live_t *dra, double *total_size, dra_time_t *first, dra_time_t *last);
DRAEXPORT int dra_live_download_backup_player(dra_live_t *dra, const char *backup_player_fname);

DRAEXPORT int dra_live_check_alarm_name(dra_live_t *dra);
DRAEXPORT int dra_live_get_alarm_name(dra_live_t *dra, int ch, char *szname, int len);
DRAEXPORT int dra_live_get_alarm_status(dra_live_t *dra, int *status_bits);


// search
struct dra_search_s;
typedef struct dra_search_s dra_search_t;


#define CB_SEARCH_BASE				(0x00020000)

// DI:DATE INFO
#define CB_SEARCH_DI_START			(CB_SEARCH_BASE+0x0001)
#define CB_SEARCH_DI_RUNNING		(CB_SEARCH_BASE+0x0002)		
#define CB_SEARCH_DI_END			(CB_SEARCH_BASE+0x0003)

// REI:RECORD EVENT INFO
#define CB_SEARCH_REI_START			(CB_SEARCH_BASE+0x0011)
#define CB_SEARCH_REI_RUNNING		(CB_SEARCH_BASE+0x0012)		
#define CB_SEARCH_REI_END			(CB_SEARCH_BASE+0x0013)


typedef dra_search_t* (*exp_dra_search_new)(int client_id);
typedef void (*exp_dra_search_delete)(dra_search_t *dra);
typedef int (*exp_dra_search_connect)(dra_search_t *dra);
typedef int (*exp_dra_search_disconnect)(dra_search_t *dra);

typedef int (*exp_dra_search_load_date_info)(dra_search_t *dra);
typedef int (*exp_dra_search_load_rei)(dra_search_t *dra, long year, long month, long mday, long nth);

typedef int (*exp_dra_search_set_range)(dra_search_t *dra, int event_low, int event_high);
typedef int (*exp_dra_search_show)(dra_search_t *dra, int cams);
typedef int (*exp_dra_search_num_month)(dra_search_t *dra);
typedef int (*exp_dra_search_month_index)(dra_search_t *dra, int year, int month);
typedef int (*exp_dra_search_get_last_date)(dra_search_t *dra, int *year, int *month, int *mday);
typedef int (*exp_dra_search_get_month)(dra_search_t *dra, int nth, int *year, int *month, int dcnt[32]);
typedef int (*exp_dra_search_get_rei_hour)(dra_search_t *dra, int hour, int cam, char rec_min[60], char event_min[60]);
typedef int (*exp_dra_search_get_date_id)(dra_search_t *dra, int *date_id);

DRAEXPORT dra_search_t *dra_search_new(int client_id);
DRAEXPORT void dra_search_delete(dra_search_t *dra);
DRAEXPORT int dra_search_connect(dra_search_t *dra);
DRAEXPORT int dra_search_disconnect(dra_search_t *dra);

DRAEXPORT int dra_search_load_date_info(dra_search_t *dra);
DRAEXPORT int dra_search_load_rei(dra_search_t *dra, int year, int month, int mday, int nth);

DRAEXPORT int dra_search_set_range(dra_search_t *dra, int event_low, int event_high);
DRAEXPORT int dra_search_set_filter_type(dra_search_t *dra, int bits_rec, int bits_sen, int bits_md, int bits_vl, int bits_textin);
DRAEXPORT int dra_search_show(dra_search_t *dra, int cams);
DRAEXPORT int dra_search_num_month(dra_search_t *dra);
DRAEXPORT int dra_search_month_index(dra_search_t *dra, int year, int month);
DRAEXPORT int dra_search_get_last_date(dra_search_t *dra, int *year, int *month, int *mday);
DRAEXPORT int dra_search_get_month(dra_search_t *dra, int nth, int *year, int *month, int dcnt[32]);
DRAEXPORT int dra_search_get_rei_hour(dra_search_t *dra, int hour, int cam, char rec_min[60], char event_min[60]);
DRAEXPORT int dra_search_get_date_id(dra_search_t *dra, int *date_id);

DRAEXPORT int dra_search_set_mode(dra_search_t *dra, DRA_SEARCH_MODE mode);
DRAEXPORT int dra_search_num_list(dra_search_t *dra);
DRAEXPORT int dra_search_get_list(dra_search_t *dra, int list_idx, int num, dra_list_t *list);

		

// play
// PET: PLAY EVENT TYPE
#define DRA_PET_NONE			0
#define DRA_PET_TEXTIN			1		// event_text ==> textin string

struct dra_play_s;
typedef struct dra_play_s dra_play_t;
typedef int (*cbf_play_av)(void *p_data, int cam, dra_time_t *t, dra_image_t *img, dra_stream_t *vstream, dra_sound_t *s);
typedef int (*cbf_play_event)(void *p_data, dra_time_t *t, int event_type, int event_ch, const char *event_text);

#define CB_PLAY_BASE			(0x00030000)
#define CB_PLAY_RATE			(CB_PLAY_BASE+1)
#define CB_PLAY_TIME			(CB_PLAY_BASE+2)
#define CB_PLAY_NODATA			(CB_PLAY_BASE+3)
#define CB_PLAY_EOF				(CB_PLAY_BASE+4)


typedef dra_play_t* (*exp_dra_play_new)(int client_id);
typedef void (*exp_dra_play_delete)(dra_play_t *dra);
typedef int (*exp_dra_play_start)(dra_play_t *dra, void *search);
typedef int (*exp_dra_play_stop)(dra_play_t *dra);
typedef int (*exp_dra_play_rate)(dra_play_t *dra, double rate);
typedef int (*exp_dra_play_pos)(dra_play_t *dra, double pos);
typedef int (*exp_dra_play_step)(dra_play_t *dra, int f_next);
typedef int (*exp_dra_play_show)(dra_play_t *dra, int cams);
typedef int (*exp_dra_play_show_ex)(dra_play_t *dra, int cams, int cams_low);
typedef int (*exp_dra_play_audio)(dra_play_t *dra, int audio);
typedef int (*exp_dra_play_set_av_cb)(dra_play_t *dra, cbf_play_av fn_av, void *cb_data);
typedef int (*exp_dra_play_set_event_cb)(dra_play_t *dra, cbf_play_event fn_event, void *cb_data);
typedef int (*exp_dra_play_set_date)(dra_play_t *dra, int date_id);
typedef int (*exp_dra_play_get_time)(dra_play_t *dra, dra_time_t *dt);
typedef int (*exp_dra_play_get_rate)(dra_play_t *dra, double *rate);
typedef int (*exp_dra_play_get_nodata)(dra_play_t *dra, int *norec_mask);
typedef int (*exp_dra_play_set_dec_mode)(dra_play_t *dra, int skip_dec);

DRAEXPORT dra_play_t *dra_play_new(int client_id);
DRAEXPORT void dra_play_delete(dra_play_t *dra);
DRAEXPORT int dra_play_start(dra_play_t *dra, void *search);
DRAEXPORT int dra_play_stop(dra_play_t *dra);
DRAEXPORT int dra_play_rate(dra_play_t *dra, double rate);
DRAEXPORT int dra_play_pos(dra_play_t *dra, double pos);
DRAEXPORT int dra_play_step(dra_play_t *dra, int f_next);
DRAEXPORT int dra_play_show(dra_play_t *dra, int cams);
DRAEXPORT int dra_play_show_ex(dra_play_t *dra, int cams, int cams_low);
DRAEXPORT int dra_play_audio(dra_play_t *dra, int audio);
DRAEXPORT int dra_play_set_av_cb(dra_play_t *dra, cbf_play_av fn_av, void *cb_data);
DRAEXPORT int dra_play_set_event_cb(dra_play_t *dra, cbf_play_event fn_event, void *cb_data);
DRAEXPORT int dra_play_set_date(dra_play_t *dra, int date_id);
DRAEXPORT int dra_play_get_time(dra_play_t *dra, dra_time_t *dt);
DRAEXPORT int dra_play_get_rate(dra_play_t *dra, double *rate);
DRAEXPORT int dra_play_get_nodata(dra_play_t *dra, int *norec_mask);
DRAEXPORT int dra_play_set_dec_mode(dra_play_t *dra, int skip_dec);

// setup
#define DRA_SETUP_QT_VER_4_3_2	0
#define DRA_SETUP_QT_VER_4_8_1	1
#define DRA_SETUP_QT_VER_5_0_0	2

struct dra_setup_s;
typedef struct dra_setup_s dra_setup_t;

#define CB_SETUP_BASE			(0x00040000)
#define CB_SETUP_LOAD			(CB_SETUP_BASE+1)

typedef dra_setup_t* (*exp_dra_setup_new)(int client_id);
typedef void (*exp_dra_setup_delete)(dra_setup_t *dra);
typedef int (*exp_dra_setup_connect)(dra_setup_t *dra);
typedef int (*exp_dra_setup_disconnect)(dra_setup_t *dra);
typedef int (*exp_dra_setup_run)(dra_setup_t *dra);


DRAEXPORT dra_setup_t *dra_setup_new(int client_id);
DRAEXPORT void dra_setup_delete(dra_setup_t *dra);
DRAEXPORT int dra_setup_get_qt_version(dra_setup_t *dra);
DRAEXPORT int dra_setup_set_dll_path(dra_setup_t *dra, char *path); // Parent directory must be existed.
DRAEXPORT int dra_setup_connect(dra_setup_t *dra);
DRAEXPORT int dra_setup_disconnect(dra_setup_t *dra);
DRAEXPORT int dra_setup_run(dra_setup_t *dra);
DRAEXPORT int dra_setup_set_dll(dra_setup_t *dra, const char *full_name);
DRAEXPORT int dra_setup_set_lang(dra_setup_t *dra, const char *full_name);

//#if defined(WIN32)
#ifndef WIN32
typedef void *HWND;
typedef void *HMODULE;
typedef unsigned int UINT;
typedef struct tagRECT
{
    long left;
    long top;
    long right;
    long bottom;
} RECT, *PRECT;
#define TRUE 1
#endif
typedef int (*exp_dra_setup_set_wnd)(dra_setup_t *dra, void *hwnd, int x, int y, int w, int h);
DRAEXPORT int dra_setup_set_wnd(dra_setup_t *dra, void *hwnd, int x, int y, int w, int h);
//#endif


// backup

// BT: BACKUP TYPE
#define DRA_BT_AUTO			0
#define DRA_BT_AVI			1
#define	DRA_BT_EXE			2

struct dra_backup_s;
typedef struct dra_backup_s dra_backup_t;

#define CB_BACKUP_BASE			(0x00050000)
#define CB_BACKUP_START			(CB_BACKUP_BASE + 1)
#define CB_BACKUP_STOP			(CB_BACKUP_BASE + 2)
#define CB_BACKUP_DATEINFO		(CB_BACKUP_BASE + 3)
#define CB_BACKUP_PROGRESS		(CB_BACKUP_BASE + 4)
#define CB_BACKUP_ESTI_START	(CB_BACKUP_BASE + 5)
#define CB_BACKUP_ESTI_STOP		(CB_BACKUP_BASE + 6)
#define CB_BACKUP_ESTI_PROGRESS	(CB_BACKUP_BASE + 7)

typedef dra_backup_t* (*exp_dra_backup_new)(int client_id, int backup_type);
typedef void (*exp_dra_backup_delete)(dra_backup_t *dra);
typedef int (*exp_dra_backup_connect)(dra_backup_t *dra);
typedef int (*exp_dra_backup_disconnect)(dra_backup_t *dra);
typedef int (*exp_dra_backup_start)(dra_backup_t *dra);
typedef int (*exp_dra_backup_esti)(dra_backup_t *dra);
typedef int (*exp_dra_backup_busy)(dra_backup_t *dra);
typedef int (*exp_dra_backup_stop)(dra_backup_t *dra);
typedef int (*exp_dra_backup_num_date)(dra_backup_t *dra);
typedef int (*exp_dra_backup_get_time)(dra_backup_t *dra, int index, dra_time_t *t);
typedef int (*exp_dra_backup_get_id)(dra_backup_t *dra, int index, int *date_id);
typedef int (*exp_dra_backup_get_name)(dra_backup_t *dra, char *fname, int len);
typedef double (*exp_dra_backup_size)(dra_backup_t *dra);
typedef int (*exp_dra_backup_get_download_time)(dra_backup_t *dra, dra_time_t *t);
typedef int (*exp_dra_backup_get_avi_info)(dra_backup_t *dgi, const char *sz_info, int *p_data);
typedef int (*exp_dra_backup_get_range)(dra_backup_t *dra, int *start_date_idx, double *start_pos, int *end_date_idx, double *end_pos, double *space);

typedef int (*exp_dra_backup_set_name)(dra_backup_t *dra, const char *fname);
typedef int (*exp_dra_backup_set_cam)(dra_backup_t *dra, int cam_on_mask);
typedef int (*exp_dra_backup_set_from)(dra_backup_t *dra, int date_idx, int secs);
typedef int (*exp_dra_backup_set_to)(dra_backup_t *dra, int date_idx, int secs);

DRAEXPORT dra_backup_t *dra_backup_new(int client_id, int backup_type);
DRAEXPORT void dra_backup_delete(dra_backup_t *dra);
DRAEXPORT int dra_backup_connect(dra_backup_t *dra);
DRAEXPORT int dra_backup_disconnect(dra_backup_t *dra);
DRAEXPORT int dra_backup_start(dra_backup_t *dra);
DRAEXPORT int dra_backup_esti(dra_backup_t *dgi);
DRAEXPORT int dra_backup_busy(dra_backup_t *dra);
DRAEXPORT int dra_backup_stop(dra_backup_t *dra);
DRAEXPORT int dra_backup_num_date(dra_backup_t *dra);
DRAEXPORT int dra_backup_get_time(dra_backup_t *dra, int date_index, dra_time_t *t);
DRAEXPORT int dra_backup_get_id(dra_backup_t *dra, int date_index, int *date_id);
DRAEXPORT int dra_backup_get_name(dra_backup_t *dra, char *fname, int len);
DRAEXPORT double dra_backup_size(dra_backup_t *dra);
DRAEXPORT int dra_backup_get_download_time(dra_backup_t *dgi, dra_time_t *dt);
DRAEXPORT int dra_backup_get_avi_info(dra_backup_t *dgi, const char *sz_info, int *p_data);
DRAEXPORT int dra_backup_get_range(dra_backup_t *dra, int *start_date_idx, double *start_pos, int *end_date_idx, double *end_pos, double *space);

DRAEXPORT int dra_backup_set_name(dra_backup_t *dra, const char *fname);
DRAEXPORT int dra_backup_set_cam(dra_backup_t *dra, int cam_on_mask);
DRAEXPORT int dra_backup_set_from(dra_backup_t *dra, int date_idx, int secs);
DRAEXPORT int dra_backup_set_to(dra_backup_t *dra, int date_idx, int secs);

// fwr
struct dra_fwr_s;
typedef struct dra_fwr_s dra_fwr_t;

#define CB_FWR_BASE			(0x00060000)
#define CB_FWR_START		(CB_FWR_BASE + 1)
#define CB_FWR_END			(CB_FWR_BASE + 2)
#define CB_FWR_DOWNLOAD		(CB_FWR_BASE + 3)

typedef dra_fwr_t* (*exp_dra_fwr_new)(int client_id);
typedef void (*exp_dra_fwr_delete)(dra_fwr_t *dra);
typedef int (*exp_dra_fwr_connect)(dra_fwr_t *dra);
typedef int (*exp_dra_fwr_disconnect)(dra_fwr_t *dra);
typedef int (*exp_dra_fwr_start)(dra_fwr_t *dra, const char *fwr);
typedef int (*exp_dra_fwr_stop)(dra_fwr_t *dra);

DRAEXPORT dra_fwr_t *dra_fwr_new(int client_id);
DRAEXPORT void dra_fwr_delete(dra_fwr_t *dgi);
DRAEXPORT int dra_fwr_connect(dra_fwr_t *dgi);
DRAEXPORT int dra_fwr_disconnect(dra_fwr_t *dgi);
DRAEXPORT int dra_fwr_start(dra_fwr_t *dgi, const char *fwr);
DRAEXPORT int dra_fwr_stop(dra_fwr_t *dgi);

// PTZ Command
#define DRA_PTC_PAN_LEFT            0
#define DRA_PTC_PAN_RIGHT           1
#define DRA_PTC_TILT_UP             2
#define DRA_PTC_TILT_DOWN           3
#define DRA_PTC_ZOOM_IN             4
#define DRA_PTC_ZOOM_OUT            5
#define DRA_PTC_FOCUS_IN            6
#define DRA_PTC_FOCUS_OUT           7
#define DRA_PTC_IRIS_IN             8
#define DRA_PTC_IRIS_OUT            9

#define DRA_PTC_PRESET_SET			23
#define DRA_PTC_PRESET_CLEAR		24
#define DRA_PTC_PRESET_GOTO			25

#define	DRA_PTC_STOP				100

typedef enum {
	DRA_PANTILT_SPEED_MIN	= 1,
	DRA_PANTILT_SPEED_MAX	= 7,
} DRA_PANTILT_SPEED;

// dra_get_reason() return value
#define DRA_REASON_SUCCESS							0
#define DRA_REASON_ERROR							1
#define DRA_REASON_STRING							2
#define DRA_REASON_SOCKET_FAIL						3
#define DRA_REASON_GET_HOST_BY_NAME_FAIL			4
#define DRA_REASON_WSA_NOTINITIALISED				5
#define DRA_REASON_WSA_ENETDOWN						6
#define DRA_REASON_WSA_HOST_NOT_FOUND				7
#define DRA_REASON_WSA_TRY_AGAIN					8
#define DRA_REASON_WSA_NO_RECOVERY					9
#define DRA_REASON_WSA_NO_DATA						10
#define DRA_REASON_WSA_EINPROGRESS					11
#define DRA_REASON_WSA_EFAULT						12
#define DRA_REASON_WSA_EINTR						13
#define DRA_REASON_WSA_ERROR						14
#define DRA_REASON_INVALID_IP_PORT					15
#define DRA_REASON_NETWORK_SEND_ERROR				16
#define DRA_REASON_NETWORK_SEND_RETRY_ERROR			17
#define DRA_REASON_NETWORK_RECV_ERROR				18
#define DRA_REASON_NETWORK_RECV_SYNC_ERROR			19
#define DRA_REASON_NETWORK_MALLOC_FAIL				20
#define DRA_REASON_SOCKET_READ_FAIL					21
#define DRA_REASON_INVALID_MODEL					22
#define DRA_REASON_TOO_OLD_VERSION					23
#define DRA_REASON_LOGIN_FAIL						24
#define DRA_REASON_INVALID_ID						25
#define DRA_REASON_INVALID_PASSWORD					26
#define DRA_REASON_NO_AUTHORITY						27
#define DRA_REASON_SOCKET_TIMEOUT					28
#define DRA_REASON_FILE_OPEN_FAIL					29
#define DRA_REASON_DVR_FILE_OPEN_FAIL				30
#define DRA_REASON_PROGRESS_CALLBACK_FAIL			31
#define DRA_REASON_DVR_FILE_GET_INFO_FAIL			32
#define DRA_REASON_EXCESSIVE_NUMBER_OF_CONNECTION	33
#define DRA_REASON_KILL								34
#define DRA_REASON_NET_ERR_NODB						35
#define DRA_REASON_NET_ERR_INVALID_PORT				36
#define DRA_REASON_NET_ERR_INVALID_PARAM			37
#define DRA_REASON_INVALID_PARAM					38
#define DRA_REASON_INVALID_BACKUP_RANGE				39
#define DRA_REASON_NO_CAMERA_SELECT					40
#define DRA_REASON_UNZIP_BACKUP_ERROR				41
#define DRA_REASON_NO_BACKUP_DATA					42
#define DRA_REASON_STOP_BY_USER						43
#define DRA_REASON_STOP_BY_DVR						44
#define DRA_REASON_BACKUP_RANGE_ERROR				45
#define DRA_REASON_ESTIMATE_NOT_SUPPORT				46
#define DRA_REASON_NET_ERROR						47
#define DRA_REASON_BACKUP_ESTIMATE_START_ERROR		48
#define DRA_REASON_NODB								49
#define DRA_REASON_DB_VERSION_MISMATCH				50
#define DRA_REASON_DB_STRUCT_INFO_SIZE_MISMATCH		51
#define DRA_REASON_DB_STRUCT_DAY_SIZE_MISMATCH		52
#define DRA_REASON_DB_STRUCT_ITEM_SIZE_MISMATCH		53
#define DRA_REASON_EXIT								54
#define DRA_REASON_NO_DATA							55
#define DRA_REASON_STOP_BY_DVR_FILE_CHANGE			56
#define DRA_REASON_RA_NEW_FAIL						57
#define DRA_REASON_DISCONNECTED						58
#define DRA_REASON_ONLY_SUPPORT_AVI_OR_AUTO			59
#define DRA_REASON_ONLY_SUPPORT_EXE_OR_AUTO			60
#define DRA_REASON_ERROR_FIRMWARE_VERSION			61
#define DRA_REASON_CB_DRA_CONNECT_ERROR				62
#define DRA_REASON_NO_BACKUP_AUTHORITY				63
#define DRA_REASON_DB_VERSION_NOT_SUPPORT			64
#define DRA_REASON_FILE_NOT_EXIST					65
#define DRA_REASON_INVALID_FILE_NAME				66
#define DRA_REASON_UPGRADE_START_ALREADY			67
#define DRA_REASON_FIRMWARE_FILE_ERROR				68
#define DRA_REASON_FIRMWARE_CHECKSUM_ERROR			69
#define DRA_REASON_NOTIFY_CB_DRA_CONNECT_FAIL		70
#define DRA_REASON_NOT_SUPPORTED_MODEL				71
#define DRA_REASON_H264_DECODER_OPEN_FAIL			72
#define DRA_REASON_NONL								73
#define DRA_REASON_INVALID_PORT						74
#define DRA_REASON_DNPC_WATCH_START_FAIL			75
#define DRA_REASON_BACKUPBUSY						76
#define DRA_REASON_MPEG4_DECODER_OPEN_FAIL			77
#define DRA_REASON_NO_PLAY_AUTHORITY				78
#define DRA_REASON_NOMEM							79
#define DRA_REASON_OPEN_FAILED						80
#define DRA_REASON_NO_SEARCH_AUTHORITY				81
#define DRA_REASON_WINDOW_HANDLE_NULL				82
#define DRA_REASON_DNPC_RS_CAPS_PACKET_ERROR		83
#define DRA_REASON_DNPC_RS_CAPS_FILTER_ERROR		84
#define DRA_REASON_DNPC_RS_CAPS_PARSE_ERROR			85
#define DRA_REASON_DNPC_RS_START_FAIL				86
#define DRA_REASON_LOAD_LIBRARY_FAIL				87
#define DRA_REASON_NEW_IN_NOT_FOUND					88
#define DRA_REASON_DELETE_IN_NOT_FOUND				89
#define DRA_REASON_SETLOGIN_IN_NOT_FOUND			90
#define DRA_REASON_SETCFG2_IN_NOT_FOUND				91
#define DRA_REASON_DOMODEL_IN_NOT_FOUND				92
#define DRA_REASON_EXIT_IN_NOT_FOUND				93
#define DRA_REASON_INIT_IN_NOT_FOUND				94
#define DRA_REASON_NEW_IN_FAIL						95
#define DRA_REASON_SETCFG_IN_NOT_FOUND				96
#define DRA_REASON_SETLANG_IN_NOT_FOUND				97
#define DRA_REASON_DLL_PATH_NOT_INITIALIZE			98
#define DRA_REASON_FILE_NOT_FOUND					99
#define DRA_REASON_CREATE_IN_FAIL					100
#define DRA_REASON_NO_SETUP_AUTHORITY				101
#define DRA_REASON_GET_UBOX_INFO_FAIL				102
#define DRA_REASON_TOO_MANY_USERS					103

#ifdef __cplusplus
}
#endif

#endif //__DRA_API_H
