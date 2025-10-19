#ifndef _BASE64_H
#define _BASE64_H

#ifdef __cplusplus
extern "C" {
#endif

unsigned char *__base64_encode(const unsigned char *str,  unsigned long length,  unsigned long *ret_length);
unsigned char *__base64_decode(const unsigned char *str,  unsigned long length,  unsigned long *ret_length);
void __base64_freebuf(unsigned char* result);

#ifdef __cplusplus
}
#endif

#endif//_BASE64_H
