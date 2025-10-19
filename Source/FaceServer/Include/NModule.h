#ifndef N_MODULE_H_INCLUDED
#define N_MODULE_H_INCLUDED

#include <NObject.h>

#ifdef N_CPP
extern "C"
{
#endif

typedef enum NModuleOptions_
{
	nmoNone = 0,
	nmoDebug = 0x01,
	nmoProtected = 0x02,
	nmoUnicode = 0x04,
	nmoNoAnsiFunc = 0x08,
	nmoNoUnicode = 0x10,
	nmoLib = 0x20,
	nmoExe = 0x40,
} NModuleOptions;

N_DECLARE_TYPE(NModuleOptions)

typedef NResult (N_CALLBACK NModuleOfProc)(HNModule * phValue);

NResult N_API NModuleGetLoadedModules(HNModule * * parhValues, NInt * pValueCount);

NResult N_API NModuleGetOptions(HNModule hModule, NModuleOptions * pValue);
NResult N_API NModuleGetDependences(HNModule hModule, HNModule * arhValues, NInt valuesLength);

NResult N_API NModuleGetNameN(HNModule hModule, HNString * phValue);
#ifndef N_NO_ANSI_FUNC
NResult N_API NModuleGetNameA(HNModule hModule, NAChar * szValue, NInt valueSize);
#endif
#ifndef N_NO_UNICODE
NResult N_API NModuleGetNameW(HNModule hModule, NWChar * szValue, NInt valueSize);
#endif
#ifdef N_DOCUMENTATION
NResult N_API NModuleGetName(HNModule hModule, NChar * szValue, NInt valueSize);
#endif
#define NModuleGetName N_FUNC_AW(NModuleGetName)

NResult N_API NModuleGetTitleN(HNModule hModule, HNString * phValue);
#ifndef N_NO_ANSI_FUNC
NResult N_API NModuleGetTitleA(HNModule hModule, NAChar * szValue, NInt valueSize);
#endif
#ifndef N_NO_UNICODE
NResult N_API NModuleGetTitleW(HNModule hModule, NWChar * szValue, NInt valueSize);
#endif
#ifdef N_DOCUMENTATION
NResult N_API NModuleGetTitle(HNModule hModule, NChar * szValue, NInt valueSize);
#endif
#define NModuleGetTitle N_FUNC_AW(NModuleGetTitle)

NResult N_API NModuleGetProductN(HNModule hModule, HNString * phValue);
#ifndef N_NO_ANSI_FUNC
NResult N_API NModuleGetProductA(HNModule hModule, NAChar * szValue, NInt valueSize);
#endif
#ifndef N_NO_UNICODE
NResult N_API NModuleGetProductW(HNModule hModule, NWChar * szValue, NInt valueSize);
#endif
#ifdef N_DOCUMENTATION
NResult N_API NModuleGetProduct(HNModule hModule, NChar * szValue, NInt valueSize);
#endif
#define NModuleGetProduct N_FUNC_AW(NModuleGetProduct)

NResult N_API NModuleGetCompanyN(HNModule hModule, HNString * phValue);
#ifndef N_NO_ANSI_FUNC
NResult N_API NModuleGetCompanyA(HNModule hModule, NAChar * szValue, NInt valueSize);
#endif
#ifndef N_NO_UNICODE
NResult N_API NModuleGetCompanyW(HNModule hModule, NWChar * szValue, NInt valueSize);
#endif
#ifdef N_DOCUMENTATION
NResult N_API NModuleGetCompany(HNModule hModule, NChar * szValue, NInt valueSize);
#endif
#define NModuleGetCompany N_FUNC_AW(NModuleGetCompany)

NResult N_API NModuleGetCopyrightN(HNModule hModule, HNString * phValue);
#ifndef N_NO_ANSI_FUNC
NResult N_API NModuleGetCopyrightA(HNModule hModule, NAChar * szValue, NInt valueSize);
#endif
#ifndef N_NO_UNICODE
NResult N_API NModuleGetCopyrightW(HNModule hModule, NWChar * szValue, NInt valueSize);
#endif
#ifdef N_DOCUMENTATION
NResult N_API NModuleGetCopyright(HNModule hModule, NChar * szValue, NInt valueSize);
#endif
#define NModuleGetCopyright N_FUNC_AW(NModuleGetCopyright)

NResult N_API NModuleGetVersionMajor(HNModule hModule, NInt * pValue);
NResult N_API NModuleGetVersionMinor(HNModule hModule, NInt * pValue);
NResult N_API NModuleGetVersionBuild(HNModule hModule, NInt * pValue);
NResult N_API NModuleGetVersionRevision(HNModule hModule, NInt * pValue);

NResult N_API NModuleGetActivatedN(HNModule hModule, HNString * phValue);
#ifndef N_NO_ANSI_FUNC
NResult N_API NModuleGetActivatedA(HNModule hModule, NAChar * szValue, NInt valueSize);
#endif
#ifndef N_NO_UNICODE
NResult N_API NModuleGetActivatedW(HNModule hModule, NWChar * szValue, NInt valueSize);
#endif
#ifdef N_DOCUMENTATION
NResult N_API NModuleGetActivated(HNModule hModule, NChar * szValue, NInt valueSize);
#endif
#define NModuleGetActivated N_FUNC_AW(NModuleGetActivated)

#define N_DECLARE_MODULE(name) \
	NResult N_API name##ModuleOf(HNModule * phValue);

#define N_MODULE_OF(name) N_JOIN_SYMBOLS(name, ModuleOf)

#ifdef N_CPP
}
#endif

#endif // !N_MODULE_H_INCLUDED
