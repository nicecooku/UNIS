///
/// @brief dav_xxx api 정의
/// @file dav_api.h
///  version 0.5.1.0
///   - wavein 오디오 캡쳐 추가함
///

#ifndef __DAV_API_H
#define __DAV_API_H

#ifdef __cplusplus
extern "C"{

#ifdef STATIC_LIB
#define DAVEXPORT
#else
#ifdef _USRDLL
#define	DAVEXPORT	__declspec(dllexport)
#else
#define	DAVEXPORT	__declspec(dllimport)
#endif
#endif
#endif

#define DAV_SOUND_NONE			0
#define DAV_SOUND_PCM16			1

typedef struct dav_sound_s {
	int		type;
	int		sampling;
	int		len;
	void	*buf;		
} dav_sound_t;


// 공통

typedef int (*exp_dav_get_version)(char *ver, int len);
typedef int (*exp_dav_get_reason)(void *dav, char *reason, int len);

DAVEXPORT int dav_get_version(char *ver, int len);
DAVEXPORT int dav_get_reason(void *dav, char *reason, int len);

// audio
struct dav_audio_s;
typedef struct dav_audio_s dav_audio_t;

typedef dav_audio_t* (*exp_dav_audio_new)();
typedef void (*exp_dav_audio_delete)(dav_audio_t *dav);
typedef int (*exp_dav_audio_start)(dav_audio_t *dav, HWND hWnd, int nSampling);
typedef int (*exp_dav_audio_stop)(dav_audio_t *dav);
typedef int (*exp_dav_audio_fill_buffer)(dav_audio_t *dav, short *pBuf, int nLen, int nTick, int b_pb);

DAVEXPORT dav_audio_t* dav_audio_new();
DAVEXPORT void dav_audio_delete(dav_audio_t *dav);
DAVEXPORT int dav_audio_start(dav_audio_t *dav, HWND hWnd, int nSampling, int nUnitSize=-1);
DAVEXPORT int dav_audio_stop(dav_audio_t *dav);
DAVEXPORT int dav_audio_fill_buffer(dav_audio_t *dav, short *pBuf, int nLen, int nTick, int b_pb);

// audio capture
struct dav_wavein_s;
typedef struct dav_wavein_s dav_wavein_t;

typedef int (*cbf_wavein)(void *p_data, dav_sound_t *snd);

DAVEXPORT dav_wavein_t *dav_wavein_new();
DAVEXPORT void dav_wavein_delete(dav_wavein_t *dav);
DAVEXPORT int dav_wavein_start(dav_wavein_t *dav, int sampling, double durs);
DAVEXPORT int dav_wavein_stop(dav_wavein_t *dav);
DAVEXPORT int dav_wavein_set_cb(dav_wavein_t *dav, cbf_wavein fn_wavein, void *cb_data);


#ifdef __cplusplus
}
#endif

#endif //__DAV_API_H
