#ifndef _UCCRYPTOAPI_AES_H
#define _UCCRYPTOAPI_AES_H

#ifdef __cplusplus
extern "C" {
#endif

#include "UCSol_Error.h"

//	AES에 관련된 상수들
#define UCCRYPTOAPI_AES_BLOCK_LEN			16		//	in BYTEs
#define UCCRYPTOAPI_AES_USER_KEY_LEN		16		//	(16,24,32) in BYTEs


// AES
DWORD WINAPI UCCryptoAPI_GetAESEncryptSize(DWORD IBLen);

DWORD WINAPI UCCryptoAPI_AESEncrypt(
                                         BYTE*  UserKey, DWORD UKLen,
                                         BYTE*  InBuf,   DWORD IBLen,
                                         BYTE*  OutBuf,  DWORD* OBLen);
DWORD WINAPI UCCryptoAPI_AESDecrypt(
                                         BYTE*  UserKey, DWORD UKLen,
                                         BYTE*  InBuf,   DWORD IBLen,
                                         BYTE*  OutBuf,  DWORD* OBLen);


DWORD WINAPI UCCryptoAPI_AESEncryptEx(
                                         BYTE*  UserKey, DWORD UKLen,
                                         BYTE*  InBuf,   DWORD IBLen,
                                         BYTE*  OutBuf,  DWORD* OBLen, LPBYTE IV);
DWORD WINAPI UCCryptoAPI_AESDecryptEx(
                                         BYTE*  UserKey, DWORD UKLen,
                                         BYTE*  InBuf,   DWORD IBLen,
                                         BYTE*  OutBuf,  DWORD* OBLen, LPBYTE IV);


// 아래 함수는 암호화시 길이값을 저장하지 않기때문에 복호화를 하면
// 원래 길이값을 리턴하지 않는다. 그러므로 원래 길이값은 따로 관리해야 한다.
DWORD WINAPI UCCryptoAPI_AESDecryptNoCBC(
                                         LPBYTE UserKey, DWORD UKLen,
                                         LPBYTE InBuf, DWORD IBLen,
                                         LPBYTE OutBuf, DWORD* OBLen, LPBYTE IV);
DWORD WINAPI UCCryptoAPI_AESEncryptNoCBC(
                                         LPBYTE UserKey, DWORD UKLen,
                                         LPBYTE InBuf, DWORD IBLen,
                                         LPBYTE OutBuf, DWORD* OBLen, LPBYTE IV);

DWORD WINAPI UCCryptoAPI_AESDecryptExNoPad(
                                         LPBYTE UserKey, DWORD UKLen,
                                         LPBYTE InBuf, DWORD IBLen,
                                         LPBYTE OutBuf, DWORD* OBLen, LPBYTE IV);
DWORD WINAPI UCCryptoAPI_AESEncryptExNoPad(
                                         LPBYTE UserKey, DWORD UKLen,
                                         LPBYTE InBuf, DWORD IBLen,
                                         LPBYTE OutBuf, DWORD* OBLen, LPBYTE IV);


#ifdef __cplusplus
}
#endif

#endif//_UCCRYPTOAPI_AES_H
