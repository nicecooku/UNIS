

#ifndef _WSEAPIERR_H_
#define _WSEAPIERR_H_

#define WSEAPIERR_NONE			(0x00000000)
#define WSEAPIERR_ERROR			(0x01000000)

#define BSP_ERROR(e)            ((e) | WSEAPIERR_ERROR)

// error has occurred and the system may not be in a known state.
#define WSEAPIERR_INTERNAL_ERROR                            (0x000101)

// A memory error occurred.
#define WSEAPIERR_MEMORY_ERROR                              (0x000102)

// An input/output function parameter or input/output field inside of a data 
// structure is an invalid pointer. 
#define WSEAPIERR_INVALID_POINTER                           (0x000103)

// An input function parameter or input field in a data structure is an invalid pointer
#define WSEAPIERR_INVALID_INPUT_POINTER                     (0x000104)
 
// An output function parameter or output field in a data structure is an invalid pointer
#define WSEAPIERR_INVALID_OUTPUT_POINTER                    (0x000105)

// The data in an input parameter is invalid
#define WSEAPIERR_INVALID_DATA                              (0x00010b)


#endif