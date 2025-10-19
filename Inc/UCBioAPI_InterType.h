#ifndef _UCBioAPI_INTERNAL_TYPE_H
#define _UCBioAPI_INTERNAL_TYPE_H

#include "UCBioAPI_Basic.h"
#include "UCBioAPI_Type.h"
#include "UCBioAPI_ExportType.h"

// Hidden Window Style
#define UCBioAPI_WINDOW_STYLE_CONTINUOUS   (2)

// 만약 타사 디바이스를 사용하고자 할 경우라면 아래 Define을 푼다.
#define USE_NUD_DEVICE

/* UCBioAPI_DEVICE_NAME_NUD (NUD: No UNION Device)*/
#define UCBioAPI_DEVICE_NAME_NUD_URU4KB    (0xA1)   /* UareU4000B */
#define UCBioAPI_DEVICE_NAME_NUD_FPC6410   (0xA2)   /* FPC6410 */

#define UCBioAPI_DEVICE_NAME_NUD_FDP02     (0xF1)   /* NITGEN Parallel type */
#define UCBioAPI_DEVICE_NAME_NUD_FDU01     (0xF2)   /* NITGEN USB type 1 */
#define UCBioAPI_DEVICE_NAME_NUD_FDU11     (0xF3)   /* NITGEN USB type 2 */
#define UCBioAPI_DEVICE_NAME_NUD_FSC01     (0xF4)   /* NITGEN SmartCombo type 1 */
#define UCBioAPI_DEVICE_NAME_NUD_FDU03     (0xF5)   /* NITGEN USB type 3 */
#define UCBioAPI_DEVICE_NAME_NUD_FDU05     (0xF6)   /* NITGEN Flat Sensor */

#define UCBioAPI_DEVICE_NAME_ADDITIONAL     (0xF8)  /* Additional Device */
#define UCBioAPI_DEVICE_NAME_ADDITIONAL_MAX (0xFD)   


// UCBioAPI_INTERNAL_TEMPLATE_SIZE
#define UCBioAPI_INTERNAL_TEMPLATE_SIZE          (1200)//(1000) //(800)
#define UCBioAPI_NSEARCH_TEMPLATE_SIZE           (600)//(500)  //(400)

// UCBioAPI_INTER_DEVICE_INFO
typedef struct UCBioAPI_inter_device_info {
   UCBioAPI_DEVICE_NAME     DeviceName;   // UCBioAPI_UINT8
   UCBioAPI_UINT8           Brightness;
   UCBioAPI_UINT8           Contrast;
   UCBioAPI_UINT8           Gain;
   UCBioAPI_UINT16          ImageWidth;
   UCBioAPI_UINT16          ImageHeight;
} UCBioAPI_INTER_DEVICE_INFO, UCBioAPI_INTER_DEVICE_INFO_PTR;

// UCBioAPI_FINGER_INFO
typedef struct UCBioAPI_finger_info {
   UCBioAPI_UINT8           FingerID;   //UCBioAPI_FINGER_ID
   UCBioAPI_UINT32          SampleOffset;
} UCBioAPI_FINGER_INFO, *UCBioAPI_FINGER_INFO_PTR;

// UCBioAPI_IMAGE_SIZE
typedef struct UCBioAPI_image_size
{
	UCBioAPI_UINT16		imgWidth;
	UCBioAPI_UINT16		imgHeight;
} UCBioAPI_IMAGE_SIZE;

// UCBioAPI_SAMPLE_DATA
typedef struct UCBioAPI_sample_data 
{
	union 
	{
		UCBioAPI_UINT32		SampleSize;
		UCBioAPI_IMAGE_SIZE	ImageSize;		// Data가 ROW Image인 경우만 사용함.  by kks
	};
	UCBioAPI_UINT8*		Data;
} UCBioAPI_SAMPLE_DATA, *UCBioAPI_SAMPLE_DATA_PTR;

// UCBioAPI_FINGERSET_HEADER
typedef struct UCBioAPI_fingerset_header
{
   UCBioAPI_UINT32          Length;
   UCBioAPI_UINT32          SampleDataLength;
   UCBioAPI_UINT8           FingerNum;
   UCBioAPI_UINT8           DefaultFingerID;
   UCBioAPI_UINT8           SamplesPerFinger;
   UCBioAPI_UINT8           Reserved;
} UCBioAPI_FINGERSET_HEADER, *UCBioAPI_FINGERSET_HEADER_PTR;

// UCBioAPI_FINGER_SET
typedef struct UCBioAPI_finger_set {
   UCBioAPI_FINGERSET_HEADER    Header;
   UCBioAPI_FINGER_INFO_PTR     FingerInfo;
   UCBioAPI_SAMPLE_DATA_PTR     SampleData;
} UCBioAPI_FINGER_SET, *UCBioAPI_FINGER_SET_PTR;

// UCBioAPI_INTER_FIR_PAYLOAD
typedef struct UCBioAPI_inter_fir_payload {
   UCBioAPI_UINT32      Length;
   UCBioAPI_UINT8*      Data;
} UCBioAPI_INTER_FIR_PAYLOAD, *UCBioAPI_INTER_FIR_PAYLOAD_PTR;

// UCBioAPI_DATA
typedef struct UCBioAPI_data {
   // Encrypted Area
   UCBioAPI_UINT32              RandomValue;
   UCBioAPI_INTER_DEVICE_INFO   DeviceInfo;
   UCBioAPI_FINGER_SET          FingerSet;
   UCBioAPI_INTER_FIR_PAYLOAD   Payload;
   UCBioAPI_UINT32              Checksum;
} UCBioAPI_DATA, *UCBioAPI_DATA_PTR;


// UCBioAPI_FIR_INTER_HEADER
typedef struct UCBioAPI_fir_inter_header {
   UCBioAPI_UINT32              Length;
   UCBioAPI_UINT32              DataLength;
   UCBioAPI_FIR_VERSION         Version;
   UCBioAPI_FIR_DATA_TYPE       DataType;
   UCBioAPI_FIR_PURPOSE         Purpose;
   UCBioAPI_FIR_QUALITY         Quality;
   UCBioAPI_UINT32              Reserved;
   UCBioAPI_FIR_OPTIONAL_DATA   OptionalData;
} UCBioAPI_FIR_INTER_HEADER, *UCBioAPI_FIR_INTER_HEADER_PTR;


// UCBioAPI_INTER_FIR
typedef struct UCBioAPI_inter_fir {
   UCBioAPI_FIR_FORMAT          Format;     // Standard = 1
   UCBioAPI_FIR_INTER_HEADER    Header;
   UCBioAPI_DATA                Data;
} UCBioAPI_INTER_FIR, *UCBioAPI_INTER_FIR_PTR;


// UCBioAPI_ENROLL_FINGER_DATA
typedef struct UCBioAPI_enroll_finger_data {
   UCBioAPI_BOOL      isRegister;
   UCBioAPI_BOOL      isRemove;
   UCBioAPI_UINT8     fingerID;
   UCBioAPI_UINT8*    image[2];
   UCBioAPI_UINT32    minutiaeSize[2];
   UCBioAPI_UINT8*    minutiae[2];
   UCBioAPI_UINT32    quality[2];
} UCBioAPI_ENROLL_FINGER_DATA;

#endif//_UCBioAPI_INTERNAL_TYPE_H

