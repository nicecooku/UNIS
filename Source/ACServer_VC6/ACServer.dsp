# Microsoft Developer Studio Project File - Name="ACServer" - Package Owner=<4>
# Microsoft Developer Studio Generated Build File, Format Version 6.00
# ** DO NOT EDIT **

# TARGTYPE "Win32 (x86) Application" 0x0101

CFG=ACServer - Win32 Debug_UNIS4
!MESSAGE This is not a valid makefile. To build this project using NMAKE,
!MESSAGE use the Export Makefile command and run
!MESSAGE 
!MESSAGE NMAKE /f "ACServer.mak".
!MESSAGE 
!MESSAGE You can specify a configuration when running NMAKE
!MESSAGE by defining the macro CFG on the command line. For example:
!MESSAGE 
!MESSAGE NMAKE /f "ACServer.mak" CFG="ACServer - Win32 Debug_UNIS4"
!MESSAGE 
!MESSAGE Possible choices for configuration are:
!MESSAGE 
!MESSAGE "ACServer - Win32 Release" (based on "Win32 (x86) Application")
!MESSAGE "ACServer - Win32 Debug" (based on "Win32 (x86) Application")
!MESSAGE "ACServer - Win32 Debug_Crypto" (based on "Win32 (x86) Application")
!MESSAGE "ACServer - Win32 Release_Crypto" (based on "Win32 (x86) Application")
!MESSAGE "ACServer - Win32 Debug_NVR" (based on "Win32 (x86) Application")
!MESSAGE "ACServer - Win32 Release_NVR" (based on "Win32 (x86) Application")
!MESSAGE "ACServer - Win32 Debug_DVR" (based on "Win32 (x86) Application")
!MESSAGE "ACServer - Win32 Release_DVR" (based on "Win32 (x86) Application")
!MESSAGE "ACServer - Win32 Debug_AC7000" (based on "Win32 (x86) Application")
!MESSAGE "ACServer - Win32 Release_AC7000" (based on "Win32 (x86) Application")
!MESSAGE "ACServer - Win32 Debug_Shoprite_Access" (based on "Win32 (x86) Application")
!MESSAGE "ACServer - Win32 Release_Shoprite_Access" (based on "Win32 (x86) Application")
!MESSAGE "ACServer - Win32 Debug_UNIS4" (based on "Win32 (x86) Application")
!MESSAGE "ACServer - Win32 Release_UNIS4" (based on "Win32 (x86) Application")
!MESSAGE 

# Begin Project
# PROP AllowPerConfigDependencies 0
# PROP Scc_ProjName ""
# PROP Scc_LocalPath ""
CPP=cl.exe
MTL=midl.exe
RSC=rc.exe

!IF  "$(CFG)" == "ACServer - Win32 Release"

# PROP BASE Use_MFC 6
# PROP BASE Use_Debug_Libraries 0
# PROP BASE Output_Dir "Release"
# PROP BASE Intermediate_Dir "Release"
# PROP BASE Target_Dir ""
# PROP Use_MFC 5
# PROP Use_Debug_Libraries 0
# PROP Output_Dir "Release"
# PROP Intermediate_Dir "Release"
# PROP Ignore_Export_Lib 0
# PROP Target_Dir ""
# ADD BASE CPP /nologo /MD /W3 /GX /O2 /D "WIN32" /D "NDEBUG" /D "_WINDOWS" /D "_AFXDLL" /Yu"stdafx.h" /FD /c
# ADD CPP /nologo /MD /W3 /GX /O2 /I "./" /I "../../inc" /I "../common/smtp/" /I "../common/smtp/openssl" /I "../../inc/libxl" /D "NDEBUG" /D "WIN32" /D "_WINDOWS" /D "_AFXDLL" /D "_MULTI_THREAD" /D "_AC7000" /D "_AC7000_MULTI" /D "_DDNS" /D "_MULTI_FASTSEARCH" /FR /FD /c
# ADD BASE MTL /nologo /D "NDEBUG" /mktyplib203 /win32
# ADD MTL /nologo /D "NDEBUG" /mktyplib203 /win32
# ADD BASE RSC /l 0x412 /d "NDEBUG" /d "_AFXDLL"
# ADD RSC /l 0x409 /d "NDEBUG"
BSC32=bscmake.exe
# ADD BASE BSC32 /nologo
# ADD BSC32 /nologo
LINK32=link.exe
# ADD BASE LINK32 /nologo /subsystem:windows /machine:I386
# ADD LINK32 wsock32.lib UCBioBSP.lib WSEngine.lib libeay32.lib ssleay32.lib libxl.lib /nologo /subsystem:windows /map /debug /machine:I386 /out:"../../Bin/UNIS_Server.exe" /libpath:"../../lib"

!ELSEIF  "$(CFG)" == "ACServer - Win32 Debug"

# PROP BASE Use_MFC 6
# PROP BASE Use_Debug_Libraries 1
# PROP BASE Output_Dir "Debug"
# PROP BASE Intermediate_Dir "Debug"
# PROP BASE Target_Dir ""
# PROP Use_MFC 6
# PROP Use_Debug_Libraries 1
# PROP Output_Dir "Debug"
# PROP Intermediate_Dir "Debug"
# PROP Ignore_Export_Lib 0
# PROP Target_Dir ""
# ADD BASE CPP /nologo /MDd /W3 /Gm /GX /ZI /Od /D "WIN32" /D "_DEBUG" /D "_WINDOWS" /D "_AFXDLL" /Yu"stdafx.h" /FD /GZ /c
# ADD CPP /nologo /MD /W3 /Gm /GX /ZI /I "../../inc/libxl" /I "./" /I "../../inc" /I "../common/smtp/" /I "../common/smtp/openssl" /D "WIN32" /D "_DEBUG" /D "_WINDOWS" /D "_MBCS" /D "_MULTI_THREAD" /D "_AFXDLL" /D "_AC7000" /D "_AC7000_MULTI" /D "_DDNS" /D "_MULTI_FASTSEARCH" /FR /FD /GZ /c
# ADD BASE MTL /nologo /D "_DEBUG" /mktyplib203 /win32
# ADD MTL /nologo /D "_DEBUG" /mktyplib203 /win32
# ADD BASE RSC /l 0x412 /d "_DEBUG" /d "_AFXDLL"
# ADD RSC /l 0x412 /d "_DEBUG" /d "_AFXDLL"
BSC32=bscmake.exe
# ADD BASE BSC32 /nologo
# ADD BSC32 /nologo
LINK32=link.exe
# ADD BASE LINK32 /nologo /subsystem:windows /debug /machine:I386 /pdbtype:sept
# ADD LINK32 libxl.lib wsock32.lib UCBioBSP.lib WSEngine.lib libeay32.lib ssleay32.lib /nologo /subsystem:windows /debug /machine:I386 /out:"../../Bin/Debug/UNIS_Server.exe" /pdbtype:sept /libpath:"../../lib"

!ELSEIF  "$(CFG)" == "ACServer - Win32 Debug_Crypto"

# PROP BASE Use_MFC 5
# PROP BASE Use_Debug_Libraries 1
# PROP BASE Output_Dir "ACServer___Win32_Debug_Crypto"
# PROP BASE Intermediate_Dir "ACServer___Win32_Debug_Crypto"
# PROP BASE Ignore_Export_Lib 0
# PROP BASE Target_Dir ""
# PROP Use_MFC 5
# PROP Use_Debug_Libraries 1
# PROP Output_Dir "ACServer___Win32_Debug_Crypto"
# PROP Intermediate_Dir "ACServer___Win32_Debug_Crypto"
# PROP Ignore_Export_Lib 0
# PROP Target_Dir ""
# ADD BASE CPP /nologo /MTd /W3 /Gm /GX /ZI /I "../../inc" /D "_DEBUG" /D "_MBCS" /D "WIN32" /D "_WINDOWS" /D "_OKISAN" /FR /FD /GZ /c
# SUBTRACT BASE CPP /YX /Yc /Yu
# ADD CPP /nologo /MTd /W3 /Gm /GX /ZI /I "./" /I "../../inc" /I "../common/smtp/" /I "../common/smtp/openssl" /I "../../inc/libxl" /D "_DEBUG" /D "_MBCS" /D "WIN32" /D "_WINDOWS" /D "_CRYPTO" /FR /FD /GZ /c
# SUBTRACT CPP /YX /Yc /Yu
# ADD BASE MTL /nologo /D "_DEBUG" /mktyplib203 /win32
# ADD MTL /nologo /D "_DEBUG" /mktyplib203 /win32
# ADD BASE RSC /l 0x412 /d "_DEBUG"
# ADD RSC /l 0x412 /d "_DEBUG"
BSC32=bscmake.exe
# ADD BASE BSC32 /nologo
# ADD BSC32 /nologo
LINK32=link.exe
# ADD BASE LINK32 wsock32.lib UCBioBSP.lib WSEngine.lib odbc32.lib /nologo /subsystem:windows /debug /machine:I386 /out:"../../Bin/Debug/UNIS_Server.exe" /pdbtype:sept /libpath:"../../lib"
# ADD LINK32 odbc32.lib wsock32.lib UCBioBSP.lib WSEngine.lib libeay32.lib ssleay32.lib libxl.lib /nologo /subsystem:windows /debug /machine:I386 /out:"../../Bin/Debug/UNIS_Server.exe" /pdbtype:sept /libpath:"../../lib"

!ELSEIF  "$(CFG)" == "ACServer - Win32 Release_Crypto"

# PROP BASE Use_MFC 6
# PROP BASE Use_Debug_Libraries 0
# PROP BASE Output_Dir "ACServer___Win32_Release_Crypto"
# PROP BASE Intermediate_Dir "ACServer___Win32_Release_Crypto"
# PROP BASE Ignore_Export_Lib 0
# PROP BASE Target_Dir ""
# PROP Use_MFC 6
# PROP Use_Debug_Libraries 0
# PROP Output_Dir "ACServer___Win32_Release_Crypto"
# PROP Intermediate_Dir "ACServer___Win32_Release_Crypto"
# PROP Ignore_Export_Lib 0
# PROP Target_Dir ""
# ADD BASE CPP /nologo /MD /W3 /GX /O2 /I "../../inc" /D "NDEBUG" /D "_AFXDLL" /D "WIN32" /D "_WINDOWS" /D "_OKISAN" /FR /FD /c
# SUBTRACT BASE CPP /YX /Yc /Yu
# ADD CPP /nologo /MD /W3 /GX /O2 /I "./" /I "../../inc" /I "../common/smtp/" /I "../common/smtp/openssl" /I "../../inc/libxl" /D "NDEBUG" /D "_AFXDLL" /D "WIN32" /D "_WINDOWS" /D "_CRYPTO" /FR /FD /c
# SUBTRACT CPP /YX /Yc /Yu
# ADD BASE MTL /nologo /D "NDEBUG" /mktyplib203 /win32
# ADD MTL /nologo /D "NDEBUG" /mktyplib203 /win32
# ADD BASE RSC /l 0x409 /d "NDEBUG" /d "_AFXDLL"
# ADD RSC /l 0x409 /d "NDEBUG" /d "_AFXDLL"
BSC32=bscmake.exe
# ADD BASE BSC32 /nologo
# ADD BSC32 /nologo
LINK32=link.exe
# ADD BASE LINK32 wsock32.lib UCBioBSP.lib WSEngine.lib odbc32.lib /nologo /subsystem:windows /debug /machine:I386 /out:"../../Bin/Okisan/UNIS_Server.exe" /libpath:"../../lib"
# ADD LINK32 odbc32.lib wsock32.lib UCBioBSP.lib WSEngine.lib libeay32.lib ssleay32.lib libxl.lib /nologo /subsystem:windows /debug /machine:I386 /out:"../../Bin/Crypto/UNIS_Server.exe" /libpath:"../../lib"

!ELSEIF  "$(CFG)" == "ACServer - Win32 Debug_NVR"

# PROP BASE Use_MFC 6
# PROP BASE Use_Debug_Libraries 1
# PROP BASE Output_Dir "ACServer___Win32_Debug_NVR"
# PROP BASE Intermediate_Dir "ACServer___Win32_Debug_NVR"
# PROP BASE Ignore_Export_Lib 0
# PROP BASE Target_Dir ""
# PROP Use_MFC 6
# PROP Use_Debug_Libraries 1
# PROP Output_Dir "ACServer___Win32_Debug_NVR"
# PROP Intermediate_Dir "ACServer___Win32_Debug_NVR"
# PROP Ignore_Export_Lib 0
# PROP Target_Dir ""
# ADD BASE CPP /nologo /MDd /W3 /Gm /GX /ZI /Od /I "../../inc" /D "WIN32" /D "_DEBUG" /D "_WINDOWS" /D "_MBCS" /D "_MULTI_THREAD" /D "_AFXDLL" /FR /FD /GZ /c
# ADD CPP /nologo /MDd /W3 /Gm /GX /ZI /Od /I "./" /I "../../inc" /I "../common/smtp/" /I "../common/smtp/openssl" /I "../../inc/libxl" /D "WIN32" /D "_DEBUG" /D "_WINDOWS" /D "_MBCS" /D "_MULTI_THREAD" /D "_AFXDLL" /D "_NVR" /FR /FD /GZ /c
# ADD BASE MTL /nologo /D "_DEBUG" /mktyplib203 /win32
# ADD MTL /nologo /D "_DEBUG" /mktyplib203 /win32
# ADD BASE RSC /l 0x412 /d "_DEBUG" /d "_AFXDLL"
# ADD RSC /l 0x412 /d "_DEBUG" /d "_AFXDLL"
BSC32=bscmake.exe
# ADD BASE BSC32 /nologo
# ADD BSC32 /nologo
LINK32=link.exe
# ADD BASE LINK32 imagedbmaker.lib simplenetworktransmitterapi.lib simplenetworkclientapi.lib wsock32.lib UCBioBSP.lib WSEngine.lib /nologo /subsystem:windows /debug /machine:I386 /out:"../../Bin/Debug/UNIS_Server.exe" /pdbtype:sept /libpath:"../../lib"
# ADD LINK32 wsock32.lib UCBioBSP.lib WSEngine.lib libeay32.lib ssleay32.lib libxl.lib /nologo /subsystem:windows /debug /machine:I386 /out:"../../Bin/Debug/NVR/UNIS_Server.exe" /pdbtype:sept /libpath:"../../lib"

!ELSEIF  "$(CFG)" == "ACServer - Win32 Release_NVR"

# PROP BASE Use_MFC 6
# PROP BASE Use_Debug_Libraries 0
# PROP BASE Output_Dir "ACServer___Win32_Release_NVR"
# PROP BASE Intermediate_Dir "ACServer___Win32_Release_NVR"
# PROP BASE Ignore_Export_Lib 0
# PROP BASE Target_Dir ""
# PROP Use_MFC 6
# PROP Use_Debug_Libraries 0
# PROP Output_Dir "ACServer___Win32_Release_NVR"
# PROP Intermediate_Dir "ACServer___Win32_Release_NVR"
# PROP Ignore_Export_Lib 0
# PROP Target_Dir ""
# ADD BASE CPP /nologo /MD /W3 /GX /O2 /I "../../inc" /D "NDEBUG" /D "WIN32" /D "_WINDOWS" /D "_AFXDLL" /FR /FD /c
# SUBTRACT BASE CPP /YX /Yc /Yu
# ADD CPP /nologo /MD /W3 /GX /O2 /I "./" /I "../../inc" /I "../common/smtp/" /I "../common/smtp/openssl" /I "../../inc/libxl" /D "NDEBUG" /D "WIN32" /D "_WINDOWS" /D "_AFXDLL" /D "_NVR" /FR /FD /c
# SUBTRACT CPP /YX /Yc /Yu
# ADD BASE MTL /nologo /D "NDEBUG" /mktyplib203 /win32
# ADD MTL /nologo /D "NDEBUG" /mktyplib203 /win32
# ADD BASE RSC /l 0x409 /d "NDEBUG" /d "_AFXDLL"
# ADD RSC /l 0x409 /d "NDEBUG" /d "_AFXDLL"
BSC32=bscmake.exe
# ADD BASE BSC32 /nologo
# ADD BSC32 /nologo
LINK32=link.exe
# ADD BASE LINK32 simplenetworktransmitterapi.lib imagedbmaker.lib simplenetworkclientapi.lib wsock32.lib UCBioBSP.lib WSEngine.lib /nologo /subsystem:windows /map /debug /machine:I386 /out:"../../Bin/UNIS_Server.exe" /libpath:"../../lib"
# ADD LINK32 wsock32.lib UCBioBSP.lib WSEngine.lib libeay32.lib ssleay32.lib libxl.lib /nologo /subsystem:windows /map /debug /machine:I386 /out:"../../Bin/NVR/UNIS_Server.exe" /libpath:"../../lib"

!ELSEIF  "$(CFG)" == "ACServer - Win32 Debug_DVR"

# PROP BASE Use_MFC 6
# PROP BASE Use_Debug_Libraries 1
# PROP BASE Output_Dir "ACServer___Win32_Debug_DVR"
# PROP BASE Intermediate_Dir "ACServer___Win32_Debug_DVR"
# PROP BASE Ignore_Export_Lib 0
# PROP BASE Target_Dir ""
# PROP Use_MFC 6
# PROP Use_Debug_Libraries 1
# PROP Output_Dir "ACServer___Win32_Debug_DVR"
# PROP Intermediate_Dir "ACServer___Win32_Debug_DVR"
# PROP Ignore_Export_Lib 0
# PROP Target_Dir ""
# ADD BASE CPP /nologo /MDd /W3 /Gm /GX /ZI /Od /I "./" /I "../../inc" /I "../common/smtp/" /I "../common/smtp/openssl" /D "WIN32" /D "_DEBUG" /D "_WINDOWS" /D "_MBCS" /D "_MULTI_THREAD" /D "_AFXDLL" /FR /FD /GZ /c
# ADD CPP /nologo /MDd /W3 /Gm /GX /ZI /Od /I "./" /I "../../inc" /I "../common/smtp/" /I "../common/smtp/openssl" /I "../../inc/libxl" /D "WIN32" /D "_DEBUG" /D "_WINDOWS" /D "_MBCS" /D "_MULTI_THREAD" /D "_AFXDLL" /D "_DVR" /FR /FD /GZ /c
# ADD BASE MTL /nologo /D "_DEBUG" /mktyplib203 /win32
# ADD MTL /nologo /D "_DEBUG" /mktyplib203 /win32
# ADD BASE RSC /l 0x412 /d "_DEBUG" /d "_AFXDLL"
# ADD RSC /l 0x412 /d "_DEBUG" /d "_AFXDLL"
BSC32=bscmake.exe
# ADD BASE BSC32 /nologo
# ADD BSC32 /nologo
LINK32=link.exe
# ADD BASE LINK32 imagedbmaker.lib simplenetworktransmitterapi.lib simplenetworkclientapi.lib wsock32.lib UCBioBSP.lib WSEngine.lib libeay32.lib ssleay32.lib /nologo /subsystem:windows /debug /machine:I386 /out:"../../Bin/Debug/UNIS_Server.exe" /pdbtype:sept /libpath:"../../lib"
# ADD LINK32 wsock32.lib UCBioBSP.lib WSEngine.lib libeay32.lib ssleay32.lib libxl.lib /nologo /subsystem:windows /debug /machine:I386 /out:"../../Bin/Debug/UNIS_Server.exe" /pdbtype:sept /libpath:"../../lib"

!ELSEIF  "$(CFG)" == "ACServer - Win32 Release_DVR"

# PROP BASE Use_MFC 6
# PROP BASE Use_Debug_Libraries 0
# PROP BASE Output_Dir "ACServer___Win32_Release_DVR"
# PROP BASE Intermediate_Dir "ACServer___Win32_Release_DVR"
# PROP BASE Ignore_Export_Lib 0
# PROP BASE Target_Dir ""
# PROP Use_MFC 6
# PROP Use_Debug_Libraries 0
# PROP Output_Dir "ACServer___Win32_Release_DVR"
# PROP Intermediate_Dir "ACServer___Win32_Release_DVR"
# PROP Ignore_Export_Lib 0
# PROP Target_Dir ""
# ADD BASE CPP /nologo /MD /W3 /GX /O2 /I "./" /I "../../inc" /I "../common/smtp/" /I "../common/smtp/openssl" /D "NDEBUG" /D "WIN32" /D "_WINDOWS" /D "_AFXDLL" /FR /FD /c
# SUBTRACT BASE CPP /YX /Yc /Yu
# ADD CPP /nologo /MD /W3 /GX /O2 /I "./" /I "../../inc" /I "../common/smtp/" /I "../common/smtp/openssl" /I "../../inc/libxl" /D "NDEBUG" /D "WIN32" /D "_WINDOWS" /D "_AFXDLL" /D "_DVR" /FR /FD /c
# SUBTRACT CPP /YX /Yc /Yu
# ADD BASE MTL /nologo /D "NDEBUG" /mktyplib203 /win32
# ADD MTL /nologo /D "NDEBUG" /mktyplib203 /win32
# ADD BASE RSC /l 0x409 /d "NDEBUG" /d "_AFXDLL"
# ADD RSC /l 0x409 /d "NDEBUG" /d "_AFXDLL"
BSC32=bscmake.exe
# ADD BASE BSC32 /nologo
# ADD BSC32 /nologo
LINK32=link.exe
# ADD BASE LINK32 simplenetworktransmitterapi.lib imagedbmaker.lib simplenetworkclientapi.lib wsock32.lib UCBioBSP.lib WSEngine.lib libeay32.lib ssleay32.lib /nologo /subsystem:windows /map /debug /machine:I386 /out:"../../Bin/UNIS_Server.exe" /libpath:"../../lib"
# ADD LINK32 wsock32.lib UCBioBSP.lib WSEngine.lib libeay32.lib ssleay32.lib libxl.lib /nologo /subsystem:windows /map /debug /machine:I386 /out:"../../Bin/DVR/UNIS_Server.exe" /libpath:"../../lib"

!ELSEIF  "$(CFG)" == "ACServer - Win32 Debug_AC7000"

# PROP BASE Use_MFC 6
# PROP BASE Use_Debug_Libraries 1
# PROP BASE Output_Dir "ACServer___Win32_Debug_AC7000"
# PROP BASE Intermediate_Dir "ACServer___Win32_Debug_AC7000"
# PROP BASE Ignore_Export_Lib 0
# PROP BASE Target_Dir ""
# PROP Use_MFC 6
# PROP Use_Debug_Libraries 1
# PROP Output_Dir "ACServer___Win32_Debug_AC7000"
# PROP Intermediate_Dir "ACServer___Win32_Debug_AC7000"
# PROP Ignore_Export_Lib 0
# PROP Target_Dir ""
# ADD BASE CPP /nologo /MDd /W3 /Gm /GX /ZI /I "./" /I "../../inc" /I "../common/smtp/" /I "../common/smtp/openssl" /D "WIN32" /D "_DEBUG" /D "_WINDOWS" /D "_MBCS" /D "_MULTI_THREAD" /D "_AFXDLL" /FR /FD /GZ /c
# ADD CPP /nologo /MDd /W3 /Gm /GX /ZI /I "./" /I "../../inc" /I "../common/smtp/" /I "../common/smtp/openssl" /I "../../inc/libxl" /D "WIN32" /D "_DEBUG" /D "_WINDOWS" /D "_MBCS" /D "_MULTI_THREAD" /D "_AFXDLL" /D "_AC7000" /D "_AC7000_MULTI" /FR /FD /GZ /c
# ADD BASE MTL /nologo /D "_DEBUG" /mktyplib203 /win32
# ADD MTL /nologo /D "_DEBUG" /mktyplib203 /win32
# ADD BASE RSC /l 0x412 /d "_DEBUG" /d "_AFXDLL"
# ADD RSC /l 0x412 /d "_DEBUG" /d "_AFXDLL"
BSC32=bscmake.exe
# ADD BASE BSC32 /nologo
# ADD BSC32 /nologo
LINK32=link.exe
# ADD BASE LINK32 imagedbmaker.lib simplenetworktransmitterapi.lib simplenetworkclientapi.lib wsock32.lib UCBioBSP.lib WSEngine.lib libeay32.lib ssleay32.lib /nologo /subsystem:windows /debug /machine:I386 /out:"../../Bin/Debug/UNIS_Server.exe" /pdbtype:sept /libpath:"../../lib"
# ADD LINK32 wsock32.lib UCBioBSP.lib WSEngine.lib libeay32.lib ssleay32.lib libxl.lib /nologo /subsystem:windows /debug /machine:I386 /out:"../../Bin/Debug/UNIS_Server.exe" /pdbtype:sept /libpath:"../../lib"

!ELSEIF  "$(CFG)" == "ACServer - Win32 Release_AC7000"

# PROP BASE Use_MFC 6
# PROP BASE Use_Debug_Libraries 0
# PROP BASE Output_Dir "ACServer___Win32_Release_AC7000"
# PROP BASE Intermediate_Dir "ACServer___Win32_Release_AC7000"
# PROP BASE Ignore_Export_Lib 0
# PROP BASE Target_Dir ""
# PROP Use_MFC 6
# PROP Use_Debug_Libraries 0
# PROP Output_Dir "ACServer___Win32_Release_AC7000"
# PROP Intermediate_Dir "ACServer___Win32_Release_AC7000"
# PROP Ignore_Export_Lib 0
# PROP Target_Dir ""
# ADD BASE CPP /nologo /MD /W3 /GX /O2 /I "./" /I "../../inc" /I "../common/smtp/" /I "../common/smtp/openssl" /D "NDEBUG" /D "WIN32" /D "_WINDOWS" /D "_AFXDLL" /FR /FD /c
# SUBTRACT BASE CPP /YX /Yc /Yu
# ADD CPP /nologo /MD /W3 /GX /O2 /I "./" /I "../../inc" /I "../common/smtp/" /I "../common/smtp/openssl" /I "../../inc/libxl" /D "NDEBUG" /D "WIN32" /D "_WINDOWS" /D "_AFXDLL" /D "_AC7000" /D "_AC7000_MULTI" /FR /FD /c
# SUBTRACT CPP /YX /Yc /Yu
# ADD BASE MTL /nologo /D "NDEBUG" /mktyplib203 /win32
# ADD MTL /nologo /D "NDEBUG" /mktyplib203 /win32
# ADD BASE RSC /l 0x409 /d "NDEBUG" /d "_AFXDLL"
# ADD RSC /l 0x409 /d "NDEBUG" /d "_AFXDLL"
BSC32=bscmake.exe
# ADD BASE BSC32 /nologo
# ADD BSC32 /nologo
LINK32=link.exe
# ADD BASE LINK32 simplenetworktransmitterapi.lib imagedbmaker.lib simplenetworkclientapi.lib wsock32.lib UCBioBSP.lib WSEngine.lib libeay32.lib ssleay32.lib /nologo /subsystem:windows /map /debug /machine:I386 /out:"../../Bin/UNIS_Server.exe" /libpath:"../../lib"
# ADD LINK32 wsock32.lib UCBioBSP.lib WSEngine.lib libeay32.lib ssleay32.lib libxl.lib /nologo /subsystem:windows /map /debug /machine:I386 /out:"../../Bin/AC7000/UNIS_Server.exe" /libpath:"../../lib"

!ELSEIF  "$(CFG)" == "ACServer - Win32 Debug_Shoprite_Access"

# PROP BASE Use_MFC 6
# PROP BASE Use_Debug_Libraries 1
# PROP BASE Output_Dir "ACServer___Win32_Debug_Shoprite_Access0"
# PROP BASE Intermediate_Dir "ACServer___Win32_Debug_Shoprite_Access0"
# PROP BASE Ignore_Export_Lib 0
# PROP BASE Target_Dir ""
# PROP Use_MFC 6
# PROP Use_Debug_Libraries 1
# PROP Output_Dir "ACServer___Win32_Debug_Shoprite_Access"
# PROP Intermediate_Dir "ACServer___Win32_Debug_Shoprite_Access"
# PROP Ignore_Export_Lib 0
# PROP Target_Dir ""
# ADD BASE CPP /nologo /MDd /W3 /Gm /GX /ZI /I "./" /I "../../inc" /I "../common/smtp/" /I "../common/smtp/openssl" /D "WIN32" /D "_DEBUG" /D "_WINDOWS" /D "_MBCS" /D "_MULTI_THREAD" /D "_AFXDLL" /D "_AC7000" /D "_AC7000_MULTI" /FR /FD /GZ /c
# ADD CPP /nologo /MDd /W3 /Gm /GX /ZI /I "./" /I "../../inc" /I "../common/smtp/" /I "../common/smtp/openssl" /I "../../inc/libxl" /D "WIN32" /D "_DEBUG" /D "_WINDOWS" /D "_MBCS" /D "_MULTI_THREAD" /D "_AFXDLL" /D "_AC7000" /D "_AC7000_MULTI" /D "_SHOPRITE_ACCESS" /FR /FD /GZ /c
# ADD BASE MTL /nologo /D "_DEBUG" /mktyplib203 /win32
# ADD MTL /nologo /D "_DEBUG" /mktyplib203 /win32
# ADD BASE RSC /l 0x412 /d "_DEBUG" /d "_AFXDLL"
# ADD RSC /l 0x412 /d "_DEBUG" /d "_AFXDLL"
BSC32=bscmake.exe
# ADD BASE BSC32 /nologo
# ADD BSC32 /nologo
LINK32=link.exe
# ADD BASE LINK32 wsock32.lib UCBioBSP.lib WSEngine.lib libeay32.lib ssleay32.lib /nologo /subsystem:windows /debug /machine:I386 /out:"../../Bin/Debug/UNIS_Server.exe" /pdbtype:sept /libpath:"../../lib"
# ADD LINK32 wsock32.lib UCBioBSP.lib WSEngine.lib libeay32.lib ssleay32.lib libxl.lib /nologo /subsystem:windows /debug /machine:I386 /out:"../../Bin/Debug/UNIS_Server.exe" /pdbtype:sept /libpath:"../../lib"

!ELSEIF  "$(CFG)" == "ACServer - Win32 Release_Shoprite_Access"

# PROP BASE Use_MFC 5
# PROP BASE Use_Debug_Libraries 0
# PROP BASE Output_Dir "ACServer___Win32_Release_Shoprite_Access0"
# PROP BASE Intermediate_Dir "ACServer___Win32_Release_Shoprite_Access0"
# PROP BASE Ignore_Export_Lib 0
# PROP BASE Target_Dir ""
# PROP Use_MFC 5
# PROP Use_Debug_Libraries 0
# PROP Output_Dir "ACServer___Win32_Release_Shoprite_Access"
# PROP Intermediate_Dir "ACServer___Win32_Release_Shoprite_Access"
# PROP Ignore_Export_Lib 0
# PROP Target_Dir ""
# ADD BASE CPP /nologo /MD /W3 /GX /O2 /I "./" /I "../../inc" /I "../common/smtp/" /I "../common/smtp/openssl" /D "NDEBUG" /D "WIN32" /D "_WINDOWS" /D "_AFXDLL" /D "_AC7000" /D "_AC7000_MULTI" /FR /FD /c
# ADD CPP /nologo /MD /W3 /GX /O2 /I "./" /I "../../inc" /I "../common/smtp/" /I "../common/smtp/openssl" /I "../../inc/libxl" /D "NDEBUG" /D "WIN32" /D "_WINDOWS" /D "_AFXDLL" /D "_AC7000" /D "_AC7000_MULTI" /D "_SHOPRITE_ACCESS" /FR /FD /c
# ADD BASE MTL /nologo /D "NDEBUG" /mktyplib203 /win32
# ADD MTL /nologo /D "NDEBUG" /mktyplib203 /win32
# ADD BASE RSC /l 0x409 /d "NDEBUG"
# ADD RSC /l 0x409 /d "NDEBUG"
BSC32=bscmake.exe
# ADD BASE BSC32 /nologo
# ADD BSC32 /nologo
LINK32=link.exe
# ADD BASE LINK32 wsock32.lib UCBioBSP.lib WSEngine.lib libeay32.lib ssleay32.lib /nologo /subsystem:windows /map /debug /machine:I386 /out:"../../Bin/UNIS_Server.exe" /libpath:"../../lib"
# ADD LINK32 wsock32.lib UCBioBSP.lib WSEngine.lib libeay32.lib ssleay32.lib libxl.lib /nologo /subsystem:windows /map /debug /machine:I386 /out:"../../Bin/Shoprite_Access/UNIS_Server.exe" /libpath:"../../lib"

!ELSEIF  "$(CFG)" == "ACServer - Win32 Debug_UNIS4"

# PROP BASE Use_MFC 6
# PROP BASE Use_Debug_Libraries 1
# PROP BASE Output_Dir "ACServer___Win32_Debug_UNIS4"
# PROP BASE Intermediate_Dir "ACServer___Win32_Debug_UNIS4"
# PROP BASE Ignore_Export_Lib 0
# PROP BASE Target_Dir ""
# PROP Use_MFC 6
# PROP Use_Debug_Libraries 1
# PROP Output_Dir "ACServer___Win32_Debug_UNIS4"
# PROP Intermediate_Dir "ACServer___Win32_Debug_UNIS4"
# PROP Ignore_Export_Lib 0
# PROP Target_Dir ""
# ADD BASE CPP /nologo /MD /W3 /Gm /GX /ZI /I "./" /I "../../inc" /I "../common/smtp/" /I "../common/smtp/openssl" /D "WIN32" /D "_DEBUG" /D "_WINDOWS" /D "_MBCS" /D "_MULTI_THREAD" /D "_AFXDLL" /D "_AC7000" /D "_AC7000_MULTI" /D "_DDNS" /D "_MULTI_FASTSEARCH" /FR /FD /GZ /c
# ADD CPP /nologo /MDd /W3 /Gm /GX /ZI /I "../../inc/libxl" /I "./" /I "../../inc" /I "../common/smtp/" /I "../common/smtp/openssl" /D "WIN32" /D "_DEBUG" /D "_WINDOWS" /D "_MBCS" /D "_MULTI_THREAD" /D "_AC7000" /D "_AC7000_MULTI" /D "_DDNS" /D "_MULTI_FASTSEARCH" /D "_UNIS4" /D "_CMD_PROCESS" /D "_FACE_SERVER" /D "_AFXDLL" /FR /FD /GZ /c
# ADD BASE MTL /nologo /D "_DEBUG" /mktyplib203 /win32
# ADD MTL /nologo /D "_DEBUG" /mktyplib203 /win32
# ADD BASE RSC /l 0x412 /d "_DEBUG" /d "_AFXDLL"
# ADD RSC /l 0x412 /d "_DEBUG" /d "_AFXDLL"
BSC32=bscmake.exe
# ADD BASE BSC32 /nologo
# ADD BSC32 /nologo
LINK32=link.exe
# ADD BASE LINK32 wsock32.lib UCBioBSP.lib WSEngine.lib libeay32.lib ssleay32.lib /nologo /subsystem:windows /debug /machine:I386 /out:"../../Bin/Debug/UNIS_Server.exe" /pdbtype:sept /libpath:"../../lib"
# ADD LINK32 libxl.lib wsock32.lib UCBioBSP.lib WSEngine.lib libeay32.lib ssleay32.lib /nologo /subsystem:windows /debug /machine:I386 /out:"../../Bin/Debug/UNIS_Server.exe" /pdbtype:sept /libpath:"../../lib"

!ELSEIF  "$(CFG)" == "ACServer - Win32 Release_UNIS4"

# PROP BASE Use_MFC 5
# PROP BASE Use_Debug_Libraries 0
# PROP BASE Output_Dir "ACServer___Win32_Release_UNIS4"
# PROP BASE Intermediate_Dir "ACServer___Win32_Release_UNIS4"
# PROP BASE Ignore_Export_Lib 0
# PROP BASE Target_Dir ""
# PROP Use_MFC 5
# PROP Use_Debug_Libraries 0
# PROP Output_Dir "ACServer___Win32_Release_UNIS4"
# PROP Intermediate_Dir "ACServer___Win32_Release_UNIS4"
# PROP Ignore_Export_Lib 0
# PROP Target_Dir ""
# ADD BASE CPP /nologo /MD /W3 /GX /O2 /I "./" /I "../../inc" /I "../common/smtp/" /I "../common/smtp/openssl" /D "NDEBUG" /D "WIN32" /D "_WINDOWS" /D "_AFXDLL" /D "_MULTI_THREAD" /D "_AC7000" /D "_AC7000_MULTI" /D "_DDNS" /D "_MULTI_FASTSEARCH" /FR /FD /c
# ADD CPP /nologo /MD /W3 /GX /O2 /I "../../inc/libxl" /I "./" /I "../../inc" /I "../common/smtp/" /I "../common/smtp/openssl" /D "NDEBUG" /D "WIN32" /D "_WINDOWS" /D "_AFXDLL" /D "_MULTI_THREAD" /D "_AC7000" /D "_AC7000_MULTI" /D "_DDNS" /D "_MULTI_FASTSEARCH" /D "_UNIS4" /D "_CMD_PROCESS" /D "_FACE_SERVER" /FR /FD /c
# ADD BASE MTL /nologo /D "NDEBUG" /mktyplib203 /win32
# ADD MTL /nologo /D "NDEBUG" /mktyplib203 /win32
# ADD BASE RSC /l 0x409 /d "NDEBUG"
# ADD RSC /l 0x409 /d "NDEBUG"
BSC32=bscmake.exe
# ADD BASE BSC32 /nologo
# ADD BSC32 /nologo
LINK32=link.exe
# ADD BASE LINK32 wsock32.lib UCBioBSP.lib WSEngine.lib libeay32.lib ssleay32.lib /nologo /subsystem:windows /map /debug /machine:I386 /out:"../../Bin/UNIS_Server.exe" /libpath:"../../lib"
# ADD LINK32 libxl.lib wsock32.lib UCBioBSP.lib WSEngine.lib libeay32.lib ssleay32.lib /nologo /subsystem:windows /map /debug /machine:I386 /out:"../../Bin/UNIS_Server.exe" /libpath:"../../lib"

!ENDIF 

# Begin Target

# Name "ACServer - Win32 Release"
# Name "ACServer - Win32 Debug"
# Name "ACServer - Win32 Debug_Crypto"
# Name "ACServer - Win32 Release_Crypto"
# Name "ACServer - Win32 Debug_NVR"
# Name "ACServer - Win32 Release_NVR"
# Name "ACServer - Win32 Debug_DVR"
# Name "ACServer - Win32 Release_DVR"
# Name "ACServer - Win32 Debug_AC7000"
# Name "ACServer - Win32 Release_AC7000"
# Name "ACServer - Win32 Debug_Shoprite_Access"
# Name "ACServer - Win32 Release_Shoprite_Access"
# Name "ACServer - Win32 Debug_UNIS4"
# Name "ACServer - Win32 Release_UNIS4"
# Begin Group "Source Files"

# PROP Default_Filter "cpp;c;cxx;rc;def;r;odl;idl;hpj;bat"
# Begin Group "JSON"

# PROP Default_Filter ""
# Begin Source File

SOURCE=.\json\jsoncpp.cpp
# End Source File
# End Group
# Begin Source File

SOURCE=.\AccessCtrl.cpp
# End Source File
# Begin Source File

SOURCE=.\AccessGroupShift.cpp
# End Source File
# Begin Source File

SOURCE=.\ACServer.cpp
# End Source File
# Begin Source File

SOURCE=.\ACServer.rc
# End Source File
# Begin Source File

SOURCE=.\AuthThread.cpp
# End Source File
# Begin Source File

SOURCE=.\Branch.cpp
# End Source File
# Begin Source File

SOURCE=.\CheckThread.cpp
# End Source File
# Begin Source File

SOURCE=.\ClientSocket.cpp
# End Source File
# Begin Source File

SOURCE=.\ClientSocketPool.cpp
# End Source File
# Begin Source File

SOURCE=.\CmdDownThread.cpp
# End Source File
# Begin Source File

SOURCE=.\ConvertString.cpp
# End Source File
# Begin Source File

SOURCE=.\Custom_ShopriteAccess.cpp
# End Source File
# Begin Source File

SOURCE=.\Customize.cpp
# End Source File
# Begin Source File

SOURCE=.\DBFunction.cpp
# End Source File
# Begin Source File

SOURCE=.\DDNSSocket.cpp
# End Source File
# Begin Source File

SOURCE=.\ExportData.cpp
# End Source File
# Begin Source File

SOURCE=.\HttpManagerEx.cpp
# End Source File
# Begin Source File

SOURCE=.\MailThread.cpp
# End Source File
# Begin Source File

SOURCE=.\MainFrame.cpp
# End Source File
# Begin Source File

SOURCE=.\MobileKeyProcessor.cpp
# End Source File
# Begin Source File

SOURCE=.\MobileKeySynch.cpp
# End Source File
# Begin Source File

SOURCE=.\MobileKeySyncThread.cpp
# End Source File
# Begin Source File

SOURCE=.\MsgOutThread.cpp
# End Source File
# Begin Source File

SOURCE=.\NTService.cpp
# End Source File
# Begin Source File

SOURCE=.\NTServiceThread.cpp
# End Source File
# Begin Source File

SOURCE=.\OdbcObject.cpp
# End Source File
# Begin Source File

SOURCE=.\PacketData.cpp
# End Source File
# Begin Source File

SOURCE=.\RFID.cpp
# End Source File
# Begin Source File

SOURCE=.\SocketThread.cpp
# End Source File
# Begin Source File

SOURCE=.\SocketThreadForClient.cpp
# End Source File
# Begin Source File

SOURCE=.\StdAfx.cpp
# ADD CPP /Yc"stdafx.h"
# End Source File
# Begin Source File

SOURCE=.\TempLogThread.cpp
# End Source File
# Begin Source File

SOURCE=.\Terminal.cpp
# End Source File
# Begin Source File

SOURCE=.\TerminalSocket.cpp
# End Source File
# Begin Source File

SOURCE=.\TerminalSocketPool.cpp
# End Source File
# Begin Source File

SOURCE=.\Thread.cpp
# End Source File
# Begin Source File

SOURCE=.\TransThread.cpp
# End Source File
# Begin Source File

SOURCE=.\User.cpp
# End Source File
# Begin Source File

SOURCE=.\Util.cpp
# End Source File
# Begin Source File

SOURCE=.\w3c.cpp
# End Source File
# Begin Source File

SOURCE=.\WorkerThread.cpp
# End Source File
# End Group
# Begin Group "Header Files"

# PROP Default_Filter "h;hpp;hxx;hm;inl"
# Begin Source File

SOURCE=.\AccessCtrl.h
# End Source File
# Begin Source File

SOURCE=.\AccessGroupShift.h
# End Source File
# Begin Source File

SOURCE=.\ACServer.h
# End Source File
# Begin Source File

SOURCE=.\AppVersion.h
# End Source File
# Begin Source File

SOURCE=.\AuthThread.h
# End Source File
# Begin Source File

SOURCE=.\Branch.h
# End Source File
# Begin Source File

SOURCE=.\CheckThread.h
# End Source File
# Begin Source File

SOURCE=.\ClientSocket.h
# End Source File
# Begin Source File

SOURCE=.\ClientSocketPool.h
# End Source File
# Begin Source File

SOURCE=.\CmdDownThread.h
# End Source File
# Begin Source File

SOURCE=.\ConvertString.h
# End Source File
# Begin Source File

SOURCE=.\Custom_ShopriteAccess.h
# End Source File
# Begin Source File

SOURCE=.\Customize.h
# End Source File
# Begin Source File

SOURCE=.\Database.h
# End Source File
# Begin Source File

SOURCE=.\DBFunction.h
# End Source File
# Begin Source File

SOURCE=..\..\Inc\DDNS.h
# End Source File
# Begin Source File

SOURCE=.\DDNSSocket.h
# End Source File
# Begin Source File

SOURCE=.\ExportData.h
# End Source File
# Begin Source File

SOURCE=.\HttpManagerEx.h
# End Source File
# Begin Source File

SOURCE=.\MailThread.h
# End Source File
# Begin Source File

SOURCE=.\MainFrame.h
# End Source File
# Begin Source File

SOURCE=.\MemoryLeakFinder.h
# End Source File
# Begin Source File

SOURCE=.\MemoryPool.h
# End Source File
# Begin Source File

SOURCE=.\MobileKeyProcessor.h
# End Source File
# Begin Source File

SOURCE=.\MobileKeySynch.h
# End Source File
# Begin Source File

SOURCE=.\MobileKeySyncThread.h
# End Source File
# Begin Source File

SOURCE=.\MsgOutThread.h
# End Source File
# Begin Source File

SOURCE=.\NTService.h
# End Source File
# Begin Source File

SOURCE=.\NTServiceThread.h
# End Source File
# Begin Source File

SOURCE=.\NTServmsg.h
# End Source File
# Begin Source File

SOURCE=.\OdbcObject.h
# End Source File
# Begin Source File

SOURCE=.\PacketData.h
# End Source File
# Begin Source File

SOURCE=.\Predefine.h
# End Source File
# Begin Source File

SOURCE=.\resource.h
# End Source File
# Begin Source File

SOURCE=.\RFID.h
# End Source File
# Begin Source File

SOURCE=.\SocketThread.h
# End Source File
# Begin Source File

SOURCE=.\SocketThreadForClient.h
# End Source File
# Begin Source File

SOURCE=.\StdAfx.h
# End Source File
# Begin Source File

SOURCE=.\TempLogThread.h
# End Source File
# Begin Source File

SOURCE=.\Terminal.h
# End Source File
# Begin Source File

SOURCE=.\TerminalSocket.h
# End Source File
# Begin Source File

SOURCE=.\TerminalSocketPool.h
# End Source File
# Begin Source File

SOURCE=.\Thread.h
# End Source File
# Begin Source File

SOURCE=.\TransThread.h
# End Source File
# Begin Source File

SOURCE=.\User.h
# End Source File
# Begin Source File

SOURCE=.\Util.h
# End Source File
# Begin Source File

SOURCE=.\w3c.h
# End Source File
# Begin Source File

SOURCE=.\WorkerThread.h
# End Source File
# End Group
# Begin Group "Resource Files"

# PROP Default_Filter "ico;cur;bmp;dlg;rc2;rct;bin;rgs;gif;jpg;jpeg;jpe"
# Begin Source File

SOURCE=..\AceAccess\res\AceAccess.ico
# End Source File
# Begin Source File

SOURCE=.\res\ACServer.ico
# End Source File
# Begin Source File

SOURCE=.\res\ACServer.rc2
# End Source File
# Begin Source File

SOURCE=.\res\ACServer1.ico
# End Source File
# Begin Source File

SOURCE=.\res\bitmap1.bmp
# End Source File
# Begin Source File

SOURCE=..\AceAccess\res\icon_close.ico
# End Source File
# Begin Source File

SOURCE=..\AceAccess\res\icon_con.ico
# End Source File
# Begin Source File

SOURCE=..\AceAccess\res\icon_dis.ico
# End Source File
# Begin Source File

SOURCE=..\AceAccess\res\icon_logon.ico
# End Source File
# Begin Source File

SOURCE=..\AceAccess\res\icon_open.ico
# End Source File
# End Group
# Begin Group "Common"

# PROP Default_Filter ""
# Begin Source File

SOURCE=..\..\Inc\CommonDefine.h
# End Source File
# Begin Source File

SOURCE=..\Common\UCMultiLang\excel9.cpp
# End Source File
# Begin Source File

SOURCE=..\Common\UCMultiLang\excel9.h
# End Source File
# Begin Source File

SOURCE=..\Common\MySocket.cpp
# End Source File
# Begin Source File

SOURCE=..\Common\MySocket.h
# End Source File
# Begin Source File

SOURCE=..\..\Inc\PeopleCountDefine.h
# End Source File
# Begin Source File

SOURCE=..\..\Inc\PeopleCountWebDefine.h
# End Source File
# Begin Source File

SOURCE=..\Common\Cryptography\Seed256\SEED.tab
# End Source File
# Begin Source File

SOURCE=..\Common\Cryptography\Seed256\SEED256.cpp
# End Source File
# Begin Source File

SOURCE=..\Common\Cryptography\Seed256\SEED256.h
# End Source File
# Begin Source File

SOURCE=..\Common\UCMultiLang\SpreadSheet.cpp
# End Source File
# Begin Source File

SOURCE=..\Common\UCMultiLang\SpreadSheet.h
# End Source File
# Begin Source File

SOURCE=..\Common\TimeZoneInformation\TimeZoneInformation.cpp
# End Source File
# Begin Source File

SOURCE=..\Common\TimeZoneInformation\TimeZoneInformation.h
# End Source File
# Begin Source File

SOURCE=..\Common\UCMultiLang\UCMultiLang.cpp
# End Source File
# Begin Source File

SOURCE=..\Common\UCMultiLang\UCMultiLang.h
# End Source File
# Begin Source File

SOURCE=..\Common\UCMultiLang\UCMultiLangDef.h
# End Source File
# Begin Source File

SOURCE=..\Common\UCSocketClient\UCSocketClientType.h
# End Source File
# Begin Source File

SOURCE=..\Common\UDBClient\UDBClient.cpp
# End Source File
# Begin Source File

SOURCE=..\Common\UDBClient\UDBClient.h
# End Source File
# Begin Source File

SOURCE=..\Common\UDBClient\UDBDefine.h
# End Source File
# Begin Source File

SOURCE=..\Common\NVR\UnionDbApi.h
# End Source File
# Begin Source File

SOURCE=..\Common\NVR\UnionDefs.h
# End Source File
# Begin Source File

SOURCE=..\Common\NVR\UnionNvcApi.h
# End Source File
# Begin Source File

SOURCE=..\Common\NVR\UnionNvtApi.h
# End Source File
# End Group
# Begin Group "ZipCompress"

# PROP Default_Filter ""
# Begin Source File

SOURCE=..\Common\ZipCompress\adler32.c
# End Source File
# Begin Source File

SOURCE=..\Common\ZipCompress\compress.c
# End Source File
# Begin Source File

SOURCE=..\Common\ZipCompress\deflate.c
# End Source File
# Begin Source File

SOURCE=..\Common\ZipCompress\deflate.h
# End Source File
# Begin Source File

SOURCE=..\Common\ZipCompress\GZipHelper.h
# End Source File
# Begin Source File

SOURCE=..\Common\ZipCompress\infblock.c
# End Source File
# Begin Source File

SOURCE=..\Common\ZipCompress\infblock.h
# End Source File
# Begin Source File

SOURCE=..\Common\ZipCompress\infcodes.c
# End Source File
# Begin Source File

SOURCE=..\Common\ZipCompress\infcodes.h
# End Source File
# Begin Source File

SOURCE=..\Common\ZipCompress\inffast.c
# End Source File
# Begin Source File

SOURCE=..\Common\ZipCompress\inffast.h
# End Source File
# Begin Source File

SOURCE=..\Common\ZipCompress\inffixed.h
# End Source File
# Begin Source File

SOURCE=..\Common\ZipCompress\inflate.c
# End Source File
# Begin Source File

SOURCE=..\Common\ZipCompress\inftrees.c
# End Source File
# Begin Source File

SOURCE=..\Common\ZipCompress\inftrees.h
# End Source File
# Begin Source File

SOURCE=..\Common\ZipCompress\infutil.c
# End Source File
# Begin Source File

SOURCE=..\Common\ZipCompress\infutil.h
# End Source File
# Begin Source File

SOURCE=..\Common\ZipCompress\trees.c
# End Source File
# Begin Source File

SOURCE=..\Common\ZipCompress\trees.h
# End Source File
# Begin Source File

SOURCE=..\Common\ZipCompress\uncompr.c
# End Source File
# Begin Source File

SOURCE=..\Common\ZipCompress\zconf.h
# End Source File
# Begin Source File

SOURCE=..\Common\ZipCompress\zlib.h
# End Source File
# Begin Source File

SOURCE=..\Common\ZipCompress\zutil.c
# End Source File
# Begin Source File

SOURCE=..\Common\ZipCompress\zutil.h
# End Source File
# End Group
# Begin Group "ImageLib"

# PROP Default_Filter ""
# Begin Source File

SOURCE=..\Common\ImageLib\JCONFIG.H
# End Source File
# Begin Source File

SOURCE=..\Common\ImageLib\JMORECFG.H
# End Source File
# Begin Source File

SOURCE=..\Common\ImageLib\JPEG.CPP
# End Source File
# Begin Source File

SOURCE=..\Common\ImageLib\JPEG.H
# End Source File
# Begin Source File

SOURCE=..\Common\ImageLib\Jpegfile.cpp
# End Source File
# Begin Source File

SOURCE=..\Common\ImageLib\Jpegfile.h
# End Source File
# Begin Source File

SOURCE=..\Common\ImageLib\JPEGLIB.H
# End Source File
# Begin Source File

SOURCE=..\Common\ImageLib\JpegLib.lib
# End Source File
# End Group
# Begin Group "SMTP"

# PROP Default_Filter ""
# Begin Source File

SOURCE=..\Common\SMTP\Base64.cpp
# End Source File
# Begin Source File

SOURCE=..\Common\SMTP\Base64.h
# End Source File
# Begin Source File

SOURCE=..\Common\SMTP\SMTPSender.cpp
# End Source File
# Begin Source File

SOURCE=..\Common\SMTP\SMTPSender.h
# End Source File
# End Group
# Begin Group "USBLock"

# PROP Default_Filter ""
# Begin Source File

SOURCE=..\..\Lib\SETUPAPI.LIB
# End Source File
# Begin Source File

SOURCE=..\..\Lib\whc.lib
# End Source File
# Begin Source File

SOURCE=..\..\Lib\hid.lib
# End Source File
# Begin Source File

SOURCE=..\..\Lib\l_mega.lib
# End Source File
# End Group
# Begin Source File

SOURCE=.\History.txt
# End Source File
# Begin Source File

SOURCE=.\SiteInfo.txt
# End Source File
# End Target
# End Project
