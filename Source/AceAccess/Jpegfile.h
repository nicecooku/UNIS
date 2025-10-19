#ifndef _JPEG_FILE_
#define _JPEG_FILE_

BITMAPINFO *CreateBitmapFromJpeg(LPCSTR fileName, UINT *pLen);

BYTE * JpegFileToRGB(CString fileName,			// path to image
							   UINT *width,					// image width in pixels
							   UINT *height);				// image height

////////////////////////////////////////////////////////////////
// write a JPEG file from a 3-component, 1-byte per component buffer

BOOL RGBToJpegFile(CString fileName,				// path
						BYTE *dataBuf,					// RGB buffer
						UINT width,						// pixels
						UINT height,					// rows
						BOOL color,						// TRUE = RGB
														// FALSE = Grayscale
						int quality);					// 0 - 100

////////////////////////////////////////////////////////////////
// fetch width / height of an image

BOOL GetJPGDimensions(CString fileName,			// path
							UINT *width,				// pixels
							UINT *height);

////////////////////////////////////////////////////////////////
//	utility functions
//	to do things like DWORD-align, flip, convert to grayscale, etc.
//

////////////////////////////////////////////////////////////////
// allocates a DWORD-aligned buffer, copies data buffer
// caller is responsible for delete []'ing the buffer

BOOL MakeDwordAlignedBuf(BYTE *sourBuf,			// input buf
								BYTE *destBuf,			// Output Buf
								UINT widthPix,			// input pixels
								UINT height,			// lines
								UINT *uiOutWidthBytes);	// new width bytes

////////////////////////////////////////////////////////////////
// vertically flip a buffer - for BMPs
// in-place

// note, this routine works on a buffer of width widthBytes: not a 
// buffer of widthPixels.
BOOL VertFlipBuf(BYTE * inbuf,						// input buf
				   UINT widthBytes,							// input width bytes
				   UINT height);							// height

// NOTE :
// the following routines do their magic on buffers with a whole number
// of pixels per data row! these are assumed to be non DWORD-aligned buffers.

////////////////////////////////////////////////////////////////
// convert RGB to grayscale	using luminance calculation
// in-place

BOOL MakeGrayScale(BYTE *buf,						// input buf 
					UINT widthPix,							// width in pixels
					UINT height);							// height

////////////////////////////////////////////////////////////////
// swap Red and Blue bytes
// in-place

BOOL BGRFromRGB(BYTE *buf,							// input buf
				UINT widthPix,								// width in pixels
				UINT height);								// lines

BOOL RGB16ToRGB24(BYTE *buf16, BYTE *buf24, UINT width, UINT height);
////////////////////////////////////////////////////////////////
// these do nothing
#endif