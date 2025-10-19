
// The following ifdef block is the standard way of creating macros which make exporting 
// from a DLL simpler. All files within this DLL are compiled with the MEGALOCK_EXPORTS
// symbol defined on the command line. this symbol should not be defined on any project
// that uses this DLL. This way any other project whose source files include this file see 
// MEGALOCK_API functions as being imported from a DLL, wheras this DLL sees symbols
// defined with this macro as being exported.
#ifdef MEGALOCK_EXPORTS
#define MEGALOCK_API __declspec(dllexport)
#else
#define MEGALOCK_API __declspec(dllimport)
#endif

extern "C" __declspec(dllexport) unsigned int  Lock_Init_Ex(unsigned int op1);
extern "C" __declspec(dllexport) unsigned char Lock_Auto(unsigned char op1);  
extern "C" __declspec(dllexport) unsigned char Lock_Read(unsigned char op1, unsigned char op2);

