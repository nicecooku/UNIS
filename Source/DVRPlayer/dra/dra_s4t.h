/// S4TECH OEM

#ifndef __DRA_S4T_H
#define __DRA_S4T_H

#include "dra_api.h"

/// @version 0.7.3.0
///  0.7.3.0

#ifdef __cplusplus
extern "C"{
#endif

// s4t
struct dra_s4t_s;
typedef struct dra_s4t_s dra_s4t_t;

#define CB_S4T_BASE				(0x00070000)

#define CB_S4T_START				(CB_S4T_BASE + 1)
#define CB_S4T_STOP					(CB_S4T_BASE + 2)

#define CB_S4T_SET_MOTION			(CB_S4T_BASE + 11)		// value: upper 16bit ==> ch, lower 16 bit ==> on

typedef dra_s4t_t* (*exp_dra_s4t_new)(int client_id);
typedef void (*exp_dra_s4t_delete)(dra_s4t_t *dra);
typedef int (*exp_dra_s4t_start)(dra_s4t_t *dra);
typedef int (*exp_dra_s4t_stop)(dra_s4t_t *dra);
typedef int (*exp_dra_s4t_set_motion)(dra_s4t_t *dgi, int ch, int on);


DRAEXPORT dra_s4t_t *dra_s4t_new(int client_id);
DRAEXPORT void dra_s4t_delete(dra_s4t_t *dgi);
DRAEXPORT int dra_s4t_start(dra_s4t_t *dgi);
DRAEXPORT int dra_s4t_stop(dra_s4t_t *dgi);
DRAEXPORT int dra_s4t_set_motion(dra_s4t_t *dgi, int ch, int on);

#ifdef __cplusplus
}
#endif

#endif //__DRA_S4T_H
