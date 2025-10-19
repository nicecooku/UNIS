# Microsoft Developer Studio Project File - Name="AceAccess" - Package Owner=<4>
# Microsoft Developer Studio Generated Build File, Format Version 6.00
# ** DO NOT EDIT **

# TARGTYPE "Win32 (x86) Application" 0x0101

CFG=AceAccess - Win32 Debug_Shoprite_Access
!MESSAGE This is not a valid makefile. To build this project using NMAKE,
!MESSAGE use the Export Makefile command and run
!MESSAGE 
!MESSAGE NMAKE /f "AceAccess.mak".
!MESSAGE 
!MESSAGE You can specify a configuration when running NMAKE
!MESSAGE by defining the macro CFG on the command line. For example:
!MESSAGE 
!MESSAGE NMAKE /f "AceAccess.mak" CFG="AceAccess - Win32 Debug_Shoprite_Access"
!MESSAGE 
!MESSAGE Possible choices for configuration are:
!MESSAGE 
!MESSAGE "AceAccess - Win32 Release" (based on "Win32 (x86) Application")
!MESSAGE "AceAccess - Win32 Debug" (based on "Win32 (x86) Application")
!MESSAGE "AceAccess - Win32 Debug_Crypto" (based on "Win32 (x86) Application")
!MESSAGE "AceAccess - Win32 Release_Crypto" (based on "Win32 (x86) Application")
!MESSAGE "AceAccess - Win32 Release_EXTERNAL_CONTROL" (based on "Win32 (x86) Application")
!MESSAGE "AceAccess - Win32 Release_MAKE_TEMPLATE" (based on "Win32 (x86) Application")
!MESSAGE "AceAccess - Win32 Debug_AC7000" (based on "Win32 (x86) Application")
!MESSAGE "AceAccess - Win32 Release_AC7000" (based on "Win32 (x86) Application")
!MESSAGE "AceAccess - Win32 Debug_NVR" (based on "Win32 (x86) Application")
!MESSAGE "AceAccess - Win32 Release_NVR" (based on "Win32 (x86) Application")
!MESSAGE "AceAccess - Win32 Debug_DVR" (based on "Win32 (x86) Application")
!MESSAGE "AceAccess - Win32 Release_DVR" (based on "Win32 (x86) Application")
!MESSAGE "AceAccess - Win32 Debug_Shoprite_Access" (based on "Win32 (x86) Application")
!MESSAGE "AceAccess - Win32 Release_Shoprite_Access" (based on "Win32 (x86) Application")
!MESSAGE 

# Begin Project
# PROP AllowPerConfigDependencies 0
# PROP Scc_ProjName ""
# PROP Scc_LocalPath ""
CPP=cl.exe
MTL=midl.exe
RSC=rc.exe

!IF  "$(CFG)" == "AceAccess - Win32 Release"

# PROP BASE Use_MFC 6
# PROP BASE Use_Debug_Libraries 0
# PROP BASE Output_Dir "Release"
# PROP BASE Intermediate_Dir "Release"
# PROP BASE Target_Dir ""
# PROP Use_MFC 6
# PROP Use_Debug_Libraries 0
# PROP Output_Dir "Release"
# PROP Intermediate_Dir "Release"
# PROP Ignore_Export_Lib 0
# PROP Target_Dir ""
# ADD BASE CPP /nologo /MD /W3 /GX /O2 /D "WIN32" /D "NDEBUG" /D "_WINDOWS" /D "_AFXDLL" /Yu"stdafx.h" /FD /c
# ADD CPP /nologo /MD /W3 /GX /O2 /I "./" /I "../../inc" /I "./GuiLib" /I "./GraphBrianChart" /I "./Controls" /I "../../inc/libxl" /D "NDEBUG" /D "WIN32" /D "_WINDOWS" /D "_AFXDLL" /D "_AC7000" /D "_AC7000_MULTI" /FR /FD /c
# SUBTRACT CPP /YX /Yc /Yu
# ADD BASE MTL /nologo /D "NDEBUG" /mktyplib203 /win32
# ADD MTL /nologo /D "NDEBUG" /mktyplib203 /win32
# ADD BASE RSC /l 0x412 /d "NDEBUG" /d "_AFXDLL"
# ADD RSC /l 0x412 /d "NDEBUG" /d "_AFXDLL"
BSC32=bscmake.exe
# ADD BASE BSC32 /nologo
# ADD BSC32 /nologo
LINK32=link.exe
# ADD BASE LINK32 /nologo /subsystem:windows /machine:I386
# ADD LINK32 version.lib winmm.lib msimg32.lib UCBioBSP.lib JpegLib.lib HtmlHelp.lib libxl.lib /nologo /subsystem:windows /machine:I386 /out:"../../Bin/UNIS_Access.exe" /libpath:"../../Lib"
# SUBTRACT LINK32 /map

!ELSEIF  "$(CFG)" == "AceAccess - Win32 Debug"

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
# ADD CPP /nologo /MDd /W3 /Gm /GX /ZI /Od /I "../../inc/libxl" /I "./" /I "../../inc" /I "./GuiLib" /I "./GraphBrianChart" /I "./Controls" /D "_DEBUG" /D "_MBCS" /D "WIN32" /D "_WINDOWS" /D "_AC7000" /D "_AC7000_MULTI" /D "_AFXDLL" /FR /FD /GZ /c
# SUBTRACT CPP /YX /Yc /Yu
# ADD BASE MTL /nologo /D "_DEBUG" /mktyplib203 /win32
# ADD MTL /nologo /D "_DEBUG" /mktyplib203 /win32
# ADD BASE RSC /l 0x412 /d "_DEBUG" /d "_AFXDLL"
# ADD RSC /l 0x409 /d "_DEBUG" /d "_AFXDLL"
BSC32=bscmake.exe
# ADD BASE BSC32 /nologo
# ADD BSC32 /nologo
LINK32=link.exe
# ADD BASE LINK32 /nologo /subsystem:windows /debug /machine:I386 /pdbtype:sept
# ADD LINK32 ws2_32.lib libxl.lib version.lib winmm.lib msimg32.lib UCBioBSP.lib JpegLib.lib HtmlHelp.lib /nologo /subsystem:windows /debug /machine:I386 /out:"../../Bin/Debug/UNIS_Access.exe" /pdbtype:sept /libpath:"../../Lib"
# SUBTRACT LINK32 /incremental:no

!ELSEIF  "$(CFG)" == "AceAccess - Win32 Debug_Crypto"

# PROP BASE Use_MFC 6
# PROP BASE Use_Debug_Libraries 1
# PROP BASE Output_Dir "AceAccess___Win32_Debug_Crypto0"
# PROP BASE Intermediate_Dir "AceAccess___Win32_Debug_Crypto0"
# PROP BASE Ignore_Export_Lib 0
# PROP BASE Target_Dir ""
# PROP Use_MFC 6
# PROP Use_Debug_Libraries 1
# PROP Output_Dir "AceAccess___Win32_Debug_Crypto"
# PROP Intermediate_Dir "AceAccess___Win32_Debug_Crypto"
# PROP Ignore_Export_Lib 0
# PROP Target_Dir ""
# ADD BASE CPP /nologo /MDd /W3 /Gm /GX /ZI /Od /I "./" /I "../../inc" /I "./GuiLib" /I "./GraphBrianChart" /I "./Controls" /D "_DEBUG" /D "_MBCS" /D "WIN32" /D "_WINDOWS" /D "_AFXDLL" /D "_OKISAN" /FR /FD /GZ /c
# SUBTRACT BASE CPP /YX /Yc /Yu
# ADD CPP /nologo /MDd /W3 /Gm /GX /ZI /Od /I "./" /I "../../inc" /I "./GuiLib" /I "./GraphBrianChart" /I "./Controls" /I "../../inc/libxl" /D "_DEBUG" /D "_MBCS" /D "WIN32" /D "_WINDOWS" /D "_AFXDLL" /D "_CRYPTO" /FR /FD /GZ /c
# SUBTRACT CPP /YX /Yc /Yu
# ADD BASE MTL /nologo /D "_DEBUG" /mktyplib203 /win32
# ADD MTL /nologo /D "_DEBUG" /mktyplib203 /win32
# ADD BASE RSC /l 0x409 /d "_DEBUG" /d "_AFXDLL"
# ADD RSC /l 0x409 /d "_DEBUG" /d "_AFXDLL"
BSC32=bscmake.exe
# ADD BASE BSC32 /nologo
# ADD BSC32 /nologo
LINK32=link.exe
# ADD BASE LINK32 version.lib winmm.lib msimg32.lib UCBioBSP.lib JpegLib.lib HtmlHelp.lib /nologo /subsystem:windows /debug /machine:I386 /out:"../../Bin/Debug/UNIS_Access.exe" /pdbtype:sept /libpath:"../../Lib"
# SUBTRACT BASE LINK32 /incremental:no
# ADD LINK32 ws2_32.lib version.lib winmm.lib msimg32.lib UCBioBSP.lib JpegLib.lib HtmlHelp.lib libxl.lib /nologo /subsystem:windows /debug /machine:I386 /out:"../../Bin/Debug/UNIS_Access.exe" /pdbtype:sept /libpath:"../../Lib"
# SUBTRACT LINK32 /incremental:no

!ELSEIF  "$(CFG)" == "AceAccess - Win32 Release_Crypto"

# PROP BASE Use_MFC 6
# PROP BASE Use_Debug_Libraries 0
# PROP BASE Output_Dir "AceAccess___Win32_Release_Crypto0"
# PROP BASE Intermediate_Dir "AceAccess___Win32_Release_Crypto0"
# PROP BASE Ignore_Export_Lib 0
# PROP BASE Target_Dir ""
# PROP Use_MFC 6
# PROP Use_Debug_Libraries 0
# PROP Output_Dir "AceAccess___Win32_Release_Crypto"
# PROP Intermediate_Dir "AceAccess___Win32_Release_Crypto"
# PROP Ignore_Export_Lib 0
# PROP Target_Dir ""
# ADD BASE CPP /nologo /MD /W3 /GX /O2 /I "./" /I "../../inc" /I "./GuiLib" /I "./GraphBrianChart" /I "./Controls" /D "NDEBUG" /D "WIN32" /D "_WINDOWS" /D "_AFXDLL" /D "_OKISAN" /FR /FD /c
# SUBTRACT BASE CPP /YX /Yc /Yu
# ADD CPP /nologo /MD /W3 /GX /O2 /I "./" /I "../../inc" /I "./GuiLib" /I "./GraphBrianChart" /I "./Controls" /I "../../inc/libxl" /D "NDEBUG" /D "WIN32" /D "_WINDOWS" /D "_AFXDLL" /D "_CRYPTO" /FR /FD /c
# SUBTRACT CPP /YX /Yc /Yu
# ADD BASE MTL /nologo /D "NDEBUG" /mktyplib203 /win32
# ADD MTL /nologo /D "NDEBUG" /mktyplib203 /win32
# ADD BASE RSC /l 0x412 /d "NDEBUG" /d "_AFXDLL"
# ADD RSC /l 0x412 /d "NDEBUG" /d "_AFXDLL"
BSC32=bscmake.exe
# ADD BASE BSC32 /nologo
# ADD BSC32 /nologo
LINK32=link.exe
# ADD BASE LINK32 version.lib winmm.lib msimg32.lib UCBioBSP.lib JpegLib.lib HtmlHelp.lib /nologo /subsystem:windows /machine:I386 /out:"../../Bin/Okisan/UNIS_Access.exe" /libpath:"../../Lib"
# ADD LINK32 ws2_32.lib version.lib winmm.lib msimg32.lib UCBioBSP.lib JpegLib.lib HtmlHelp.lib libxl.lib /nologo /subsystem:windows /machine:I386 /out:"../../Bin/Crypto/UNIS_Access.exe" /libpath:"../../Lib"

!ELSEIF  "$(CFG)" == "AceAccess - Win32 Release_EXTERNAL_CONTROL"

# PROP BASE Use_MFC 6
# PROP BASE Use_Debug_Libraries 0
# PROP BASE Output_Dir "AceAccess___Win32_Release_EXTERNAL_CONTROL"
# PROP BASE Intermediate_Dir "AceAccess___Win32_Release_EXTERNAL_CONTROL"
# PROP BASE Ignore_Export_Lib 0
# PROP BASE Target_Dir ""
# PROP Use_MFC 6
# PROP Use_Debug_Libraries 0
# PROP Output_Dir "AceAccess___Win32_Release_EXTERNAL_CONTROL"
# PROP Intermediate_Dir "AceAccess___Win32_Release_EXTERNAL_CONTROL"
# PROP Ignore_Export_Lib 0
# PROP Target_Dir ""
# ADD BASE CPP /nologo /MD /W3 /GX /O2 /I "./" /I "../../inc" /I "./GuiLib" /I "./GraphBrianChart" /I "./Controls" /D "NDEBUG" /D "WIN32" /D "_WINDOWS" /D "_AFXDLL" /FR /FD /c
# SUBTRACT BASE CPP /YX /Yc /Yu
# ADD CPP /nologo /MD /W3 /GX /O2 /I "./" /I "../../inc" /I "./GuiLib" /I "./GraphBrianChart" /I "./Controls" /I "../../inc/libxl" /D "NDEBUG" /D "WIN32" /D "_WINDOWS" /D "_AFXDLL" /D "_EXT_CONTROLLER" /FR /FD /c
# SUBTRACT CPP /YX /Yc /Yu
# ADD BASE MTL /nologo /D "NDEBUG" /mktyplib203 /win32
# ADD MTL /nologo /D "NDEBUG" /mktyplib203 /win32
# ADD BASE RSC /l 0x412 /d "NDEBUG" /d "_AFXDLL"
# ADD RSC /l 0x412 /d "NDEBUG" /d "_AFXDLL"
BSC32=bscmake.exe
# ADD BASE BSC32 /nologo
# ADD BSC32 /nologo
LINK32=link.exe
# ADD BASE LINK32 version.lib winmm.lib msimg32.lib UCBioBSP.lib JpegLib.lib HtmlHelp.lib /nologo /subsystem:windows /machine:I386 /out:"../../Bin/UNIS_Access.exe" /libpath:"../../Lib"
# SUBTRACT BASE LINK32 /map
# ADD LINK32 version.lib winmm.lib msimg32.lib UCBioBSP.lib JpegLib.lib HtmlHelp.lib libxl.lib /nologo /subsystem:windows /machine:I386 /out:"../../Bin/UNIS_Access.exe" /libpath:"../../Lib"
# SUBTRACT LINK32 /map

!ELSEIF  "$(CFG)" == "AceAccess - Win32 Release_MAKE_TEMPLATE"

# PROP BASE Use_MFC 6
# PROP BASE Use_Debug_Libraries 0
# PROP BASE Output_Dir "AceAccess___Win32_Release_MAKE_TEMPLATE"
# PROP BASE Intermediate_Dir "AceAccess___Win32_Release_MAKE_TEMPLATE"
# PROP BASE Ignore_Export_Lib 0
# PROP BASE Target_Dir ""
# PROP Use_MFC 6
# PROP Use_Debug_Libraries 0
# PROP Output_Dir "AceAccess___Win32_Release_MAKE_TEMPLATE"
# PROP Intermediate_Dir "AceAccess___Win32_Release_MAKE_TEMPLATE"
# PROP Ignore_Export_Lib 0
# PROP Target_Dir ""
# ADD BASE CPP /nologo /MD /W3 /GX /O2 /I "./" /I "../../inc" /I "./GuiLib" /I "./GraphBrianChart" /I "./Controls" /D "NDEBUG" /D "WIN32" /D "_WINDOWS" /D "_AFXDLL" /FR /FD /c
# SUBTRACT BASE CPP /YX /Yc /Yu
# ADD CPP /nologo /MD /W3 /GX /O2 /I "./" /I "../../inc" /I "./GuiLib" /I "./GraphBrianChart" /I "./Controls" /I "../../inc/libxl" /D "NDEBUG" /D "WIN32" /D "_WINDOWS" /D "_AFXDLL" /D "_MAKE_TEMPLATE" /FR /FD /c
# SUBTRACT CPP /YX /Yc /Yu
# ADD BASE MTL /nologo /D "NDEBUG" /mktyplib203 /win32
# ADD MTL /nologo /D "NDEBUG" /mktyplib203 /win32
# ADD BASE RSC /l 0x412 /d "NDEBUG" /d "_AFXDLL"
# ADD RSC /l 0x412 /d "NDEBUG" /d "_AFXDLL"
BSC32=bscmake.exe
# ADD BASE BSC32 /nologo
# ADD BSC32 /nologo
LINK32=link.exe
# ADD BASE LINK32 version.lib winmm.lib msimg32.lib UCBioBSP.lib JpegLib.lib HtmlHelp.lib /nologo /subsystem:windows /machine:I386 /out:"../../Bin/UNIS_Access.exe" /libpath:"../../Lib"
# SUBTRACT BASE LINK32 /map
# ADD LINK32 version.lib winmm.lib msimg32.lib UCBioBSP.lib JpegLib.lib HtmlHelp.lib libxl.lib /nologo /subsystem:windows /machine:I386 /out:"../../Bin/MakeTemplate/UNIS_Access.exe" /libpath:"../../Lib"
# SUBTRACT LINK32 /map

!ELSEIF  "$(CFG)" == "AceAccess - Win32 Debug_AC7000"

# PROP BASE Use_MFC 6
# PROP BASE Use_Debug_Libraries 1
# PROP BASE Output_Dir "AceAccess___Win32_Debug_AC7000"
# PROP BASE Intermediate_Dir "AceAccess___Win32_Debug_AC7000"
# PROP BASE Ignore_Export_Lib 0
# PROP BASE Target_Dir ""
# PROP Use_MFC 6
# PROP Use_Debug_Libraries 1
# PROP Output_Dir "AceAccess___Win32_Debug_AC7000"
# PROP Intermediate_Dir "AceAccess___Win32_Debug_AC7000"
# PROP Ignore_Export_Lib 0
# PROP Target_Dir ""
# ADD BASE CPP /nologo /MDd /W3 /Gm /GX /ZI /Od /I "./" /I "../../inc" /I "./GuiLib" /I "./GraphBrianChart" /I "./Controls" /D "_DEBUG" /D "_MBCS" /D "WIN32" /D "_WINDOWS" /D "_AFXDLL" /FR /FD /GZ /c
# SUBTRACT BASE CPP /YX /Yc /Yu
# ADD CPP /nologo /MDd /W3 /Gm /GX /ZI /Od /I "./" /I "../../inc" /I "./GuiLib" /I "./GraphBrianChart" /I "./Controls" /I "../../inc/libxl" /D "_DEBUG" /D "_MBCS" /D "WIN32" /D "_WINDOWS" /D "_AFXDLL" /D "_AC7000" /D "_AC7000_MULTI" /FR /FD /GZ /c
# SUBTRACT CPP /YX /Yc /Yu
# ADD BASE MTL /nologo /D "_DEBUG" /mktyplib203 /win32
# ADD MTL /nologo /D "_DEBUG" /mktyplib203 /win32
# ADD BASE RSC /l 0x409 /d "_DEBUG" /d "_AFXDLL"
# ADD RSC /l 0x409 /d "_DEBUG" /d "_AFXDLL"
BSC32=bscmake.exe
# ADD BASE BSC32 /nologo
# ADD BSC32 /nologo
LINK32=link.exe
# ADD BASE LINK32 ws2_32.lib simplenetworktransmitterapi.lib imagedbmaker.lib simplenetworkclientapi.lib version.lib winmm.lib msimg32.lib UCBioBSP.lib JpegLib.lib HtmlHelp.lib ImageDBMaker.lib SimpleNetworkClientApi.lib SimpleNetworkTransmitterApi.lib /nologo /subsystem:windows /debug /machine:I386 /out:"../../Bin/Debug/UNIS_Access.exe" /pdbtype:sept /libpath:"../../Lib"
# SUBTRACT BASE LINK32 /incremental:no
# ADD LINK32 ws2_32.lib version.lib winmm.lib msimg32.lib UCBioBSP.lib JpegLib.lib HtmlHelp.lib libxl.lib /nologo /subsystem:windows /debug /machine:I386 /out:"../../Bin/Debug/UNIS_Access.exe" /pdbtype:sept /libpath:"../../Lib"
# SUBTRACT LINK32 /incremental:no

!ELSEIF  "$(CFG)" == "AceAccess - Win32 Release_AC7000"

# PROP BASE Use_MFC 6
# PROP BASE Use_Debug_Libraries 0
# PROP BASE Output_Dir "AceAccess___Win32_Release_AC7000"
# PROP BASE Intermediate_Dir "AceAccess___Win32_Release_AC7000"
# PROP BASE Ignore_Export_Lib 0
# PROP BASE Target_Dir ""
# PROP Use_MFC 6
# PROP Use_Debug_Libraries 0
# PROP Output_Dir "AceAccess___Win32_Release_AC7000"
# PROP Intermediate_Dir "AceAccess___Win32_Release_AC7000"
# PROP Ignore_Export_Lib 0
# PROP Target_Dir ""
# ADD BASE CPP /nologo /MD /W3 /GX /O2 /I "./" /I "../../inc" /I "./GuiLib" /I "./GraphBrianChart" /I "./Controls" /D "NDEBUG" /D "WIN32" /D "_WINDOWS" /D "_AFXDLL" /FR /FD /c
# SUBTRACT BASE CPP /YX /Yc /Yu
# ADD CPP /nologo /MD /W3 /GX /O2 /I "./" /I "../../inc" /I "./GuiLib" /I "./GraphBrianChart" /I "./Controls" /I "../../inc/libxl" /D "NDEBUG" /D "WIN32" /D "_WINDOWS" /D "_AFXDLL" /D "_AC7000" /D "_AC7000_MULTI" /FR /FD /c
# SUBTRACT CPP /YX /Yc /Yu
# ADD BASE MTL /nologo /D "NDEBUG" /mktyplib203 /win32
# ADD MTL /nologo /D "NDEBUG" /mktyplib203 /win32
# ADD BASE RSC /l 0x412 /d "NDEBUG" /d "_AFXDLL"
# ADD RSC /l 0x412 /d "NDEBUG" /d "_AFXDLL"
BSC32=bscmake.exe
# ADD BASE BSC32 /nologo
# ADD BSC32 /nologo
LINK32=link.exe
# ADD BASE LINK32 simplenetworktransmitterapi.lib imagedbmaker.lib simplenetworkclientapi.lib version.lib winmm.lib msimg32.lib UCBioBSP.lib JpegLib.lib HtmlHelp.lib ImageDBMaker.lib SimpleNetworkClientApi.lib SimpleNetworkTransmitterApi.lib /nologo /subsystem:windows /machine:I386 /out:"../../Bin/UNIS_Access.exe" /libpath:"../../Lib"
# SUBTRACT BASE LINK32 /map
# ADD LINK32 version.lib winmm.lib msimg32.lib UCBioBSP.lib JpegLib.lib HtmlHelp.lib libxl.lib /nologo /subsystem:windows /machine:I386 /out:"../../Bin/AC7000/UNIS_Access.exe" /libpath:"../../Lib"
# SUBTRACT LINK32 /map

!ELSEIF  "$(CFG)" == "AceAccess - Win32 Debug_NVR"

# PROP BASE Use_MFC 6
# PROP BASE Use_Debug_Libraries 1
# PROP BASE Output_Dir "AceAccess___Win32_Debug_NVR"
# PROP BASE Intermediate_Dir "AceAccess___Win32_Debug_NVR"
# PROP BASE Ignore_Export_Lib 0
# PROP BASE Target_Dir ""
# PROP Use_MFC 6
# PROP Use_Debug_Libraries 1
# PROP Output_Dir "AceAccess___Win32_Debug_NVR"
# PROP Intermediate_Dir "AceAccess___Win32_Debug_NVR"
# PROP Ignore_Export_Lib 0
# PROP Target_Dir ""
# ADD BASE CPP /nologo /MDd /W3 /Gm /GX /ZI /Od /I "./" /I "../../inc" /I "./GuiLib" /I "./GraphBrianChart" /I "./Controls" /D "_DEBUG" /D "_MBCS" /D "WIN32" /D "_WINDOWS" /D "_AFXDLL" /FR /FD /GZ /c
# SUBTRACT BASE CPP /YX /Yc /Yu
# ADD CPP /nologo /MDd /W3 /Gm /GX /ZI /Od /I "./" /I "../../inc" /I "./GuiLib" /I "./GraphBrianChart" /I "./Controls" /I "../../inc/libxl" /D "_DEBUG" /D "_MBCS" /D "WIN32" /D "_WINDOWS" /D "_AFXDLL" /D "_NVR" /FR /FD /GZ /c
# SUBTRACT CPP /YX /Yc /Yu
# ADD BASE MTL /nologo /D "_DEBUG" /mktyplib203 /win32
# ADD MTL /nologo /D "_DEBUG" /mktyplib203 /win32
# ADD BASE RSC /l 0x409 /d "_DEBUG" /d "_AFXDLL"
# ADD RSC /l 0x409 /d "_DEBUG" /d "_AFXDLL"
BSC32=bscmake.exe
# ADD BASE BSC32 /nologo
# ADD BSC32 /nologo
LINK32=link.exe
# ADD BASE LINK32 ws2_32.lib simplenetworktransmitterapi.lib imagedbmaker.lib simplenetworkclientapi.lib version.lib winmm.lib msimg32.lib UCBioBSP.lib JpegLib.lib HtmlHelp.lib ImageDBMaker.lib SimpleNetworkClientApi.lib SimpleNetworkTransmitterApi.lib /nologo /subsystem:windows /debug /machine:I386 /out:"../../Bin/Debug/UNIS_Access.exe" /pdbtype:sept /libpath:"../../Lib"
# SUBTRACT BASE LINK32 /incremental:no
# ADD LINK32 ws2_32.lib SimpleNetworkClientApi.lib version.lib winmm.lib msimg32.lib UCBioBSP.lib JpegLib.lib HtmlHelp.lib libxl.lib /nologo /subsystem:windows /debug /machine:I386 /out:"../../Bin/Debug/NVR/UNIS_Access.exe" /pdbtype:sept /libpath:"../../Lib"
# SUBTRACT LINK32 /incremental:no

!ELSEIF  "$(CFG)" == "AceAccess - Win32 Release_NVR"

# PROP BASE Use_MFC 6
# PROP BASE Use_Debug_Libraries 0
# PROP BASE Output_Dir "AceAccess___Win32_Release_NVR"
# PROP BASE Intermediate_Dir "AceAccess___Win32_Release_NVR"
# PROP BASE Ignore_Export_Lib 0
# PROP BASE Target_Dir ""
# PROP Use_MFC 6
# PROP Use_Debug_Libraries 0
# PROP Output_Dir "AceAccess___Win32_Release_NVR"
# PROP Intermediate_Dir "AceAccess___Win32_Release_NVR"
# PROP Ignore_Export_Lib 0
# PROP Target_Dir ""
# ADD BASE CPP /nologo /MD /W3 /GX /O2 /I "./" /I "../../inc" /I "./GuiLib" /I "./GraphBrianChart" /I "./Controls" /D "NDEBUG" /D "WIN32" /D "_WINDOWS" /D "_AFXDLL" /FR /FD /c
# SUBTRACT BASE CPP /YX /Yc /Yu
# ADD CPP /nologo /MD /W3 /GX /O2 /I "./" /I "../../inc" /I "./GuiLib" /I "./GraphBrianChart" /I "./Controls" /I "../../inc/libxl" /D "NDEBUG" /D "WIN32" /D "_WINDOWS" /D "_AFXDLL" /D "_NVR" /FR /FD /c
# SUBTRACT CPP /YX /Yc /Yu
# ADD BASE MTL /nologo /D "NDEBUG" /mktyplib203 /win32
# ADD MTL /nologo /D "NDEBUG" /mktyplib203 /win32
# ADD BASE RSC /l 0x412 /d "NDEBUG" /d "_AFXDLL"
# ADD RSC /l 0x412 /d "NDEBUG" /d "_AFXDLL"
BSC32=bscmake.exe
# ADD BASE BSC32 /nologo
# ADD BSC32 /nologo
LINK32=link.exe
# ADD BASE LINK32 simplenetworktransmitterapi.lib imagedbmaker.lib simplenetworkclientapi.lib version.lib winmm.lib msimg32.lib UCBioBSP.lib JpegLib.lib HtmlHelp.lib ImageDBMaker.lib SimpleNetworkClientApi.lib SimpleNetworkTransmitterApi.lib /nologo /subsystem:windows /machine:I386 /out:"../../Bin/UNIS_Access.exe" /libpath:"../../Lib"
# SUBTRACT BASE LINK32 /map
# ADD LINK32 ImageDBMaker.lib SimpleNetworkClientApi.lib SimpleNetworkTransmitterApi.lib version.lib winmm.lib msimg32.lib UCBioBSP.lib JpegLib.lib HtmlHelp.lib libxl.lib /nologo /subsystem:windows /machine:I386 /out:"../../Bin/NVR/UNIS_Access.exe" /libpath:"../../Lib"
# SUBTRACT LINK32 /map

!ELSEIF  "$(CFG)" == "AceAccess - Win32 Debug_DVR"

# PROP BASE Use_MFC 6
# PROP BASE Use_Debug_Libraries 1
# PROP BASE Output_Dir "AceAccess___Win32_Debug_DVR"
# PROP BASE Intermediate_Dir "AceAccess___Win32_Debug_DVR"
# PROP BASE Ignore_Export_Lib 0
# PROP BASE Target_Dir ""
# PROP Use_MFC 6
# PROP Use_Debug_Libraries 1
# PROP Output_Dir "AceAccess___Win32_Debug_DVR"
# PROP Intermediate_Dir "AceAccess___Win32_Debug_DVR"
# PROP Ignore_Export_Lib 0
# PROP Target_Dir ""
# ADD BASE CPP /nologo /MDd /W3 /Gm /GX /ZI /Od /I "./" /I "../../inc" /I "./GuiLib" /I "./GraphBrianChart" /I "./Controls" /D "_DEBUG" /D "_MBCS" /D "WIN32" /D "_WINDOWS" /D "_AFXDLL" /FR /FD /GZ /c
# SUBTRACT BASE CPP /YX /Yc /Yu
# ADD CPP /nologo /MDd /W3 /Gm /GX /ZI /Od /I "./" /I "../../inc" /I "./GuiLib" /I "./GraphBrianChart" /I "./Controls" /I "../../inc/libxl" /D "_DEBUG" /D "_MBCS" /D "WIN32" /D "_WINDOWS" /D "_AFXDLL" /D "_DVR" /FR /FD /GZ /c
# SUBTRACT CPP /YX /Yc /Yu
# ADD BASE MTL /nologo /D "_DEBUG" /mktyplib203 /win32
# ADD MTL /nologo /D "_DEBUG" /mktyplib203 /win32
# ADD BASE RSC /l 0x409 /d "_DEBUG" /d "_AFXDLL"
# ADD RSC /l 0x409 /d "_DEBUG" /d "_AFXDLL"
BSC32=bscmake.exe
# ADD BASE BSC32 /nologo
# ADD BSC32 /nologo
LINK32=link.exe
# ADD BASE LINK32 ws2_32.lib simplenetworktransmitterapi.lib imagedbmaker.lib simplenetworkclientapi.lib version.lib winmm.lib msimg32.lib UCBioBSP.lib JpegLib.lib HtmlHelp.lib ImageDBMaker.lib SimpleNetworkClientApi.lib SimpleNetworkTransmitterApi.lib /nologo /subsystem:windows /debug /machine:I386 /out:"../../Bin/Debug/UNIS_Access.exe" /pdbtype:sept /libpath:"../../Lib"
# SUBTRACT BASE LINK32 /incremental:no
# ADD LINK32 ws2_32.lib version.lib winmm.lib msimg32.lib UCBioBSP.lib JpegLib.lib HtmlHelp.lib libxl.lib /nologo /subsystem:windows /debug /machine:I386 /out:"../../Bin/Debug/UNIS_Access.exe" /pdbtype:sept /libpath:"../../Lib"
# SUBTRACT LINK32 /incremental:no

!ELSEIF  "$(CFG)" == "AceAccess - Win32 Release_DVR"

# PROP BASE Use_MFC 6
# PROP BASE Use_Debug_Libraries 0
# PROP BASE Output_Dir "AceAccess___Win32_Release_DVR"
# PROP BASE Intermediate_Dir "AceAccess___Win32_Release_DVR"
# PROP BASE Ignore_Export_Lib 0
# PROP BASE Target_Dir ""
# PROP Use_MFC 6
# PROP Use_Debug_Libraries 0
# PROP Output_Dir "AceAccess___Win32_Release_DVR"
# PROP Intermediate_Dir "AceAccess___Win32_Release_DVR"
# PROP Ignore_Export_Lib 0
# PROP Target_Dir ""
# ADD BASE CPP /nologo /MD /W3 /GX /O2 /I "./" /I "../../inc" /I "./GuiLib" /I "./GraphBrianChart" /I "./Controls" /D "NDEBUG" /D "WIN32" /D "_WINDOWS" /D "_AFXDLL" /FR /FD /c
# SUBTRACT BASE CPP /YX /Yc /Yu
# ADD CPP /nologo /MD /W3 /GX /O2 /I "./" /I "../../inc" /I "./GuiLib" /I "./GraphBrianChart" /I "./Controls" /I "../../inc/libxl" /D "NDEBUG" /D "WIN32" /D "_WINDOWS" /D "_AFXDLL" /D "_DVR" /FR /FD /c
# SUBTRACT CPP /YX /Yc /Yu
# ADD BASE MTL /nologo /D "NDEBUG" /mktyplib203 /win32
# ADD MTL /nologo /D "NDEBUG" /mktyplib203 /win32
# ADD BASE RSC /l 0x412 /d "NDEBUG" /d "_AFXDLL"
# ADD RSC /l 0x412 /d "NDEBUG" /d "_AFXDLL"
BSC32=bscmake.exe
# ADD BASE BSC32 /nologo
# ADD BSC32 /nologo
LINK32=link.exe
# ADD BASE LINK32 simplenetworktransmitterapi.lib imagedbmaker.lib simplenetworkclientapi.lib version.lib winmm.lib msimg32.lib UCBioBSP.lib JpegLib.lib HtmlHelp.lib ImageDBMaker.lib SimpleNetworkClientApi.lib SimpleNetworkTransmitterApi.lib /nologo /subsystem:windows /machine:I386 /out:"../../Bin/UNIS_Access.exe" /libpath:"../../Lib"
# SUBTRACT BASE LINK32 /map
# ADD LINK32 version.lib winmm.lib msimg32.lib UCBioBSP.lib JpegLib.lib HtmlHelp.lib libxl.lib /nologo /subsystem:windows /machine:I386 /out:"../../Bin/DVR/UNIS_Access.exe" /libpath:"../../Lib"
# SUBTRACT LINK32 /map

!ELSEIF  "$(CFG)" == "AceAccess - Win32 Debug_Shoprite_Access"

# PROP BASE Use_MFC 6
# PROP BASE Use_Debug_Libraries 1
# PROP BASE Output_Dir "AceAccess___Win32_Debug_Shoprite_Access"
# PROP BASE Intermediate_Dir "AceAccess___Win32_Debug_Shoprite_Access"
# PROP BASE Ignore_Export_Lib 0
# PROP BASE Target_Dir ""
# PROP Use_MFC 6
# PROP Use_Debug_Libraries 1
# PROP Output_Dir "AceAccess___Win32_Debug_Shoprite_Access"
# PROP Intermediate_Dir "AceAccess___Win32_Debug_Shoprite_Access"
# PROP Ignore_Export_Lib 0
# PROP Target_Dir ""
# ADD BASE CPP /nologo /MDd /W3 /Gm /GX /ZI /Od /I "./" /I "../../inc" /I "./GuiLib" /I "./GraphBrianChart" /I "./Controls" /D "_DEBUG" /D "_MBCS" /D "WIN32" /D "_WINDOWS" /D "_AFXDLL" /D "_AC7000" /D "_AC7000_MULTI" /FR /FD /GZ /c
# SUBTRACT BASE CPP /YX /Yc /Yu
# ADD CPP /nologo /MDd /W3 /Gm /GX /ZI /Od /I "./" /I "../../inc" /I "./GuiLib" /I "./GraphBrianChart" /I "./Controls" /I "../../inc/libxl" /D "_DEBUG" /D "_MBCS" /D "WIN32" /D "_WINDOWS" /D "_AFXDLL" /D "_AC7000" /D "_AC7000_MULTI" /D "_SHOPRITE_ACCESS" /FR /FD /GZ /c
# SUBTRACT CPP /YX /Yc /Yu
# ADD BASE MTL /nologo /D "_DEBUG" /mktyplib203 /win32
# ADD MTL /nologo /D "_DEBUG" /mktyplib203 /win32
# ADD BASE RSC /l 0x409 /d "_DEBUG" /d "_AFXDLL"
# ADD RSC /l 0x409 /d "_DEBUG" /d "_AFXDLL"
BSC32=bscmake.exe
# ADD BASE BSC32 /nologo
# ADD BSC32 /nologo
LINK32=link.exe
# ADD BASE LINK32 ws2_32.lib version.lib winmm.lib msimg32.lib UCBioBSP.lib JpegLib.lib HtmlHelp.lib /nologo /subsystem:windows /debug /machine:I386 /out:"../../Bin/Debug/UNIS_Access.exe" /pdbtype:sept /libpath:"../../Lib"
# SUBTRACT BASE LINK32 /incremental:no
# ADD LINK32 ws2_32.lib version.lib winmm.lib msimg32.lib UCBioBSP.lib JpegLib.lib HtmlHelp.lib libxl.lib /nologo /subsystem:windows /debug /machine:I386 /out:"../../Bin/Debug/UNIS_Access.exe" /pdbtype:sept /libpath:"../../Lib"
# SUBTRACT LINK32 /incremental:no

!ELSEIF  "$(CFG)" == "AceAccess - Win32 Release_Shoprite_Access"

# PROP BASE Use_MFC 6
# PROP BASE Use_Debug_Libraries 0
# PROP BASE Output_Dir "AceAccess___Win32_Release_Shoprite_Access0"
# PROP BASE Intermediate_Dir "AceAccess___Win32_Release_Shoprite_Access0"
# PROP BASE Ignore_Export_Lib 0
# PROP BASE Target_Dir ""
# PROP Use_MFC 6
# PROP Use_Debug_Libraries 0
# PROP Output_Dir "AceAccess___Win32_Release_Shoprite_Access"
# PROP Intermediate_Dir "AceAccess___Win32_Release_Shoprite_Access"
# PROP Ignore_Export_Lib 0
# PROP Target_Dir ""
# ADD BASE CPP /nologo /MD /W3 /GX /O2 /I "./" /I "../../inc" /I "./GuiLib" /I "./GraphBrianChart" /I "./Controls" /D "NDEBUG" /D "WIN32" /D "_WINDOWS" /D "_AFXDLL" /D "_AC7000" /D "_AC7000_MULTI" /FR /FD /c
# SUBTRACT BASE CPP /YX /Yc /Yu
# ADD CPP /nologo /MD /W3 /GX /O2 /I "./" /I "../../inc" /I "./GuiLib" /I "./GraphBrianChart" /I "./Controls" /I "../../inc/libxl" /D "NDEBUG" /D "WIN32" /D "_WINDOWS" /D "_AFXDLL" /D "_AC7000" /D "_AC7000_MULTI" /D "_SHOPRITE_ACCESS" /FR /FD /c
# SUBTRACT CPP /YX /Yc /Yu
# ADD BASE MTL /nologo /D "NDEBUG" /mktyplib203 /win32
# ADD MTL /nologo /D "NDEBUG" /mktyplib203 /win32
# ADD BASE RSC /l 0x412 /d "NDEBUG" /d "_AFXDLL"
# ADD RSC /l 0x412 /d "NDEBUG" /d "_AFXDLL"
BSC32=bscmake.exe
# ADD BASE BSC32 /nologo
# ADD BSC32 /nologo
LINK32=link.exe
# ADD BASE LINK32 version.lib winmm.lib msimg32.lib UCBioBSP.lib JpegLib.lib HtmlHelp.lib /nologo /subsystem:windows /machine:I386 /out:"../../Bin/UNIS_Access.exe" /libpath:"../../Lib"
# SUBTRACT BASE LINK32 /map
# ADD LINK32 version.lib winmm.lib msimg32.lib UCBioBSP.lib JpegLib.lib HtmlHelp.lib libxl.lib /nologo /subsystem:windows /machine:I386 /out:"../../Bin/Shoprite_Access/UNIS_Access.exe" /libpath:"../../Lib"
# SUBTRACT LINK32 /map

!ENDIF 

# Begin Target

# Name "AceAccess - Win32 Release"
# Name "AceAccess - Win32 Debug"
# Name "AceAccess - Win32 Debug_Crypto"
# Name "AceAccess - Win32 Release_Crypto"
# Name "AceAccess - Win32 Release_EXTERNAL_CONTROL"
# Name "AceAccess - Win32 Release_MAKE_TEMPLATE"
# Name "AceAccess - Win32 Debug_AC7000"
# Name "AceAccess - Win32 Release_AC7000"
# Name "AceAccess - Win32 Debug_NVR"
# Name "AceAccess - Win32 Release_NVR"
# Name "AceAccess - Win32 Debug_DVR"
# Name "AceAccess - Win32 Release_DVR"
# Name "AceAccess - Win32 Debug_Shoprite_Access"
# Name "AceAccess - Win32 Release_Shoprite_Access"
# Begin Group "Source Files"

# PROP Default_Filter "cpp;c;cxx;rc;def;r;odl;idl;hpj;bat"
# Begin Source File

SOURCE=.\AboutDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\ACAccessAreaDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\ACAccessGroupDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\ACAccessTimeDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\AccessShiftScheduleDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\AccessTab1.cpp
# End Source File
# Begin Source File

SOURCE=.\AccessTab2.cpp
# End Source File
# Begin Source File

SOURCE=.\AccessTab3.cpp
# End Source File
# Begin Source File

SOURCE=.\AccessTab4.cpp
# End Source File
# Begin Source File

SOURCE=.\AccessTabCtrl.cpp
# End Source File
# Begin Source File

SOURCE=.\AccessTypeTab_CARD.cpp
# End Source File
# Begin Source File

SOURCE=.\AccessTypeTab_FACE.cpp
# End Source File
# Begin Source File

SOURCE=.\AccessTypeTab_FP.cpp
# End Source File
# Begin Source File

SOURCE=.\AccessTypeTab_IRIS.cpp
# End Source File
# Begin Source File

SOURCE=.\AccessTypeTab_MOBILEKEY.cpp
# End Source File
# Begin Source File

SOURCE=.\AccessTypeTab_PW.cpp
# End Source File
# Begin Source File

SOURCE=.\AceAccess.cpp
# End Source File
# Begin Source File

SOURCE=.\AceAccess.rc
# End Source File
# Begin Source File

SOURCE=.\AceAccessDoc.cpp
# End Source File
# Begin Source File

SOURCE=.\AceAccessView.cpp
# End Source File
# Begin Source File

SOURCE=.\ACTimezoneDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\ACUDetailStatusDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\BaseTabCtrl.cpp
# End Source File
# Begin Source File

SOURCE=.\BitmapEx.cpp
# End Source File
# Begin Source File

SOURCE=.\BranchUserDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\BufferDC.cpp
# End Source File
# Begin Source File

SOURCE=.\CCTVConfigDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\CCTVDetectDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\CCTVEventRecDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\CCTVFullRecDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\CCTVFullScreenDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\CCTVImageDB.cpp
# End Source File
# Begin Source File

SOURCE=.\CCTVLogonDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\ChangeRemotePasswd.cpp
# End Source File
# Begin Source File

SOURCE=.\ChartBoard.cpp
# End Source File
# Begin Source File

SOURCE=.\ColorButton.cpp
# End Source File
# Begin Source File

SOURCE=.\ConnectDatabaseDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\ConnectServerDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\ConvertString.cpp
# End Source File
# Begin Source File

SOURCE=.\CreateFpCardDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\DataQueryDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\DBFunc.cpp
# End Source File
# Begin Source File

SOURCE=.\DeleteConfirmDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\DetailInoutDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\DetailWorkShiftDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\DetailWorkTimeDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\DlgTabCtrl.cpp
# End Source File
# Begin Source File

SOURCE=.\DragDropTreeCtrl.cpp
# End Source File
# Begin Source File

SOURCE=.\DuressInfoDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\DVRConfigDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\EditFloat.cpp
# End Source File
# Begin Source File

SOURCE=.\ExecWorkProcessDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\ExecWorkSummaryDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\ExportUserToUSBDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\ExternalControl_Paxton.cpp
# End Source File
# Begin Source File

SOURCE=.\ExternalControlTab_Set.cpp
# End Source File
# Begin Source File

SOURCE=.\ExternalControlTab_SyncUser.cpp
# End Source File
# Begin Source File

SOURCE=.\ExternalControlTabCtrl.cpp
# End Source File
# Begin Source File

SOURCE=.\FindItemDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\GetVisitedDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\GlobalFunc.cpp
# End Source File
# Begin Source File

SOURCE=.\GridFunc.cpp
# End Source File
# Begin Source File

SOURCE=.\ImportLogDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\ImportUserDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\InactiveUserDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\InfoBlacklistDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\InfoEmployeDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\InfoTerminalDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\InfoTerminalDlg_DVR.cpp
# End Source File
# Begin Source File

SOURCE=.\InfoUserVoipDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\InfoVisitorDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\IssueCardDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\Jpegfile.cpp
# End Source File
# Begin Source File

SOURCE=.\ListAlarmSchedule.cpp
# End Source File
# Begin Source File

SOURCE=.\ListColumnCombo.cpp
# End Source File
# Begin Source File

SOURCE=.\ListColumnEdit.cpp
# End Source File
# Begin Source File

SOURCE=.\ListCtrlEx.cpp
# End Source File
# Begin Source File

SOURCE=.\ListCtrlView.cpp
# End Source File
# Begin Source File

SOURCE=.\ListSchedule.cpp
# End Source File
# Begin Source File

SOURCE=.\ListTerminalAlarm.cpp
# End Source File
# Begin Source File

SOURCE=.\LogAccessDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\LogAdminLogonDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\LogAuditServerDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\LogAuditTerminalDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\LogMapEventDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\LogonDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\LogPictureDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\LogSearchMainDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\LogSynchUserDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\LogTempRecordDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\LogTerminalCommandDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\LogUserMessageDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\MainFrm.cpp
# End Source File
# Begin Source File

SOURCE=.\MakeLogFileDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\MapBoard.cpp
# End Source File
# Begin Source File

SOURCE=.\MapFunc.cpp
# End Source File
# Begin Source File

SOURCE=.\MapInfoDrawingDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\MapInfoTerminalDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\MapItemDrawingDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\MapItemTerminalDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\MapSetDrawingDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\MapSetTerminalDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\MasterModifyDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\MasterRegistDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\MciSound.CPP
# End Source File
# Begin Source File

SOURCE=.\MealAddCodeDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\MealAddMealCodeDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\MealHistory.cpp
# End Source File
# Begin Source File

SOURCE=.\MergeLogFileDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\MobileKeyBatchDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\MobileKeyHistoryDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\MobileKeyManageDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\ModifyWorkResultDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\ModifyWorkSummaryDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\NoticeDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\OutLookView.cpp
# End Source File
# Begin Source File

SOURCE=.\OutputConfigDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\OutputExceptRecordDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\OutputMealPersonDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\OutputMealResult.cpp
# End Source File
# Begin Source File

SOURCE=.\OutputPeriodResultDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\OutputPeriodSummaryDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\OutputPersonResultDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\OutputPersonSummaryDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\OutputStateAbsentDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\OutputStateLackDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\OutputStateLateDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\OutputWorkStateDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\Picture.cpp
# End Source File
# Begin Source File

SOURCE=.\ping.cpp
# End Source File
# Begin Source File

SOURCE=.\PleaseWaitDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\PopupAlarmDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\PopupIntroDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\PopupOverCountWarning.cpp
# End Source File
# Begin Source File

SOURCE=.\PopupPictureDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\PrePrintView.cpp
# End Source File
# Begin Source File

SOURCE=.\RegAntipassbackDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\RegAuthorityDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\RegBrandDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\RegCompanyInfoDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\RegFaceDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\RegHolidayDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\RegMealpay.cpp
# End Source File
# Begin Source File

SOURCE=.\RegOfficeDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\RegPayMoneyDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\RegPostDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\RegPostTreeDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\RegStaffDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\RegWorkShiftDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\RegWorkTypeDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\RulerDayEx.cpp
# End Source File
# Begin Source File

SOURCE=.\RulerSliderEx.cpp
# End Source File
# Begin Source File

SOURCE=.\SearchMethodDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\SearchUserDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\SelectShiftDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\SetAdminDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\SetAdminRestrictDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\SetAlarmDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\SetAlarmSchedule.cpp
# End Source File
# Begin Source File

SOURCE=.\SetCardLayoutDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\SetCSVFormatDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\SetDatabaseConfigDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\SetDataCardDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\SetDDNSDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\SetElseConfigDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\SetEmployeWorkDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\SetFingerOrderDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\SetFpCardDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\SetLocalDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\SetMailDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\SetMCP040ConsoleTab.cpp
# End Source File
# Begin Source File

SOURCE=.\SetMCP040Dlg.cpp
# End Source File
# Begin Source File

SOURCE=.\SetMCP040DoorTab.cpp
# End Source File
# Begin Source File

SOURCE=.\SetMCP040LockTab.cpp
# End Source File
# Begin Source File

SOURCE=.\SetMCP040NetTab.cpp
# End Source File
# Begin Source File

SOURCE=.\SetMCP040PartitionTab.cpp
# End Source File
# Begin Source File

SOURCE=.\SetMCP040PGMTab.cpp
# End Source File
# Begin Source File

SOURCE=.\SetMCP040SirenTab.cpp
# End Source File
# Begin Source File

SOURCE=.\SetMCP040SystemTab.cpp
# End Source File
# Begin Source File

SOURCE=.\SetMCP040TabCtrl.cpp
# End Source File
# Begin Source File

SOURCE=.\SetMCP040ZoneTab.cpp
# End Source File
# Begin Source File

SOURCE=.\SetMKeyRenewalListDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\SetMobileKeyDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\SetNecessityFieldDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\SetNecessityTabDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\SetOptionDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\SetPasswordDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\SetPeriodDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\SetRegionAdminDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\SetServerDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\SetSpecialShiftDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\SetTab1.cpp
# End Source File
# Begin Source File

SOURCE=.\SetTab2.cpp
# End Source File
# Begin Source File

SOURCE=.\SetTab3.cpp
# End Source File
# Begin Source File

SOURCE=.\SetTab4.cpp
# End Source File
# Begin Source File

SOURCE=.\SetTab5.cpp
# End Source File
# Begin Source File

SOURCE=.\SetTab6.cpp
# End Source File
# Begin Source File

SOURCE=.\SetTab7.cpp
# End Source File
# Begin Source File

SOURCE=.\SetTabCtrl.cpp
# End Source File
# Begin Source File

SOURCE=.\SetTerminalDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\SetWiegandInDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\SetWiegandOutDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\ShiftGroupDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\SplitterControl.cpp
# End Source File
# Begin Source File

SOURCE=.\StaticViewTitle.cpp
# End Source File
# Begin Source File

SOURCE=.\StdAfx.cpp
# ADD CPP /Yc"stdafx.h"
# End Source File
# Begin Source File

SOURCE=.\SubBtnMask.cpp
# End Source File
# Begin Source File

SOURCE=.\SynchCenterDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\SyncTerminalDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\SystemTray.cpp
# End Source File
# Begin Source File

SOURCE=.\TerminalUserMgrDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\TransWorkResultDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\TreeDroptarget.cpp
# End Source File
# Begin Source File

SOURCE=.\USBCameraDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\UserFileDownloadDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\Util.cpp
# End Source File
# Begin Source File

SOURCE=.\ViewAccess.cpp
# End Source File
# Begin Source File

SOURCE=.\ViewBlacklist.cpp
# End Source File
# Begin Source File

SOURCE=.\ViewCCTVLive.cpp
# End Source File
# Begin Source File

SOURCE=.\ViewEmploye.cpp
# End Source File
# Begin Source File

SOURCE=.\ViewExternalControl.cpp
# End Source File
# Begin Source File

SOURCE=.\ViewInitMenu.cpp
# End Source File
# Begin Source File

SOURCE=.\ViewMapImage.cpp
# End Source File
# Begin Source File

SOURCE=.\ViewMeal.cpp
# End Source File
# Begin Source File

SOURCE=.\ViewMonitor.cpp
# End Source File
# Begin Source File

SOURCE=.\ViewPeopleCount.cpp
# End Source File
# Begin Source File

SOURCE=.\ViewTerminal.cpp
# End Source File
# Begin Source File

SOURCE=.\ViewVisitor.cpp
# End Source File
# Begin Source File

SOURCE=.\ViewWork.cpp
# End Source File
# Begin Source File

SOURCE=.\w3c.cpp
# End Source File
# Begin Source File

SOURCE=.\XPGroupBox.cpp
# End Source File
# Begin Source File

SOURCE=.\xSkinButton.cpp
# End Source File
# End Group
# Begin Group "Header Files"

# PROP Default_Filter "h;hpp;hxx;hm;inl"
# Begin Source File

SOURCE=.\AboutDlg.h
# End Source File
# Begin Source File

SOURCE=.\ACAccessAreaDlg.h
# End Source File
# Begin Source File

SOURCE=.\ACAccessGroupDlg.h
# End Source File
# Begin Source File

SOURCE=.\ACAccessTimeDlg.h
# End Source File
# Begin Source File

SOURCE=.\AccessShiftScheduleDlg.h
# End Source File
# Begin Source File

SOURCE=.\AccessTab1.h
# End Source File
# Begin Source File

SOURCE=.\AccessTab2.h
# End Source File
# Begin Source File

SOURCE=.\AccessTab3.h
# End Source File
# Begin Source File

SOURCE=.\AccessTab4.h
# End Source File
# Begin Source File

SOURCE=.\AccessTabCtrl.h
# End Source File
# Begin Source File

SOURCE=.\AccessTypeTab_CARD.h
# End Source File
# Begin Source File

SOURCE=.\AccessTypeTab_FACE.h
# End Source File
# Begin Source File

SOURCE=.\AccessTypeTab_FP.h
# End Source File
# Begin Source File

SOURCE=.\AccessTypeTab_IRIS.h
# End Source File
# Begin Source File

SOURCE=.\AccessTypeTab_MOBILEKEY.h
# End Source File
# Begin Source File

SOURCE=.\AccessTypeTab_PW.h
# End Source File
# Begin Source File

SOURCE=.\AceAccess.h
# End Source File
# Begin Source File

SOURCE=.\AceAccessDoc.h
# End Source File
# Begin Source File

SOURCE=.\AceAccessView.h
# End Source File
# Begin Source File

SOURCE=.\ACTimezoneDlg.h
# End Source File
# Begin Source File

SOURCE=.\ACUDetailStatusDlg.h
# End Source File
# Begin Source File

SOURCE=.\AppVersion.h
# End Source File
# Begin Source File

SOURCE=.\BaseTabCtrl.h
# End Source File
# Begin Source File

SOURCE=.\BitmapEx.h
# End Source File
# Begin Source File

SOURCE=.\BranchUserDlg.h
# End Source File
# Begin Source File

SOURCE=.\BufferDC.h
# End Source File
# Begin Source File

SOURCE=.\CCTVConfigDlg.h
# End Source File
# Begin Source File

SOURCE=.\CCTVDetectDlg.h
# End Source File
# Begin Source File

SOURCE=.\CCTVEventRecDlg.h
# End Source File
# Begin Source File

SOURCE=.\CCTVFullRecDlg.h
# End Source File
# Begin Source File

SOURCE=.\CCTVFullScreenDlg.h
# End Source File
# Begin Source File

SOURCE=.\CCTVImageDB.h
# End Source File
# Begin Source File

SOURCE=.\CCTVLogonDlg.h
# End Source File
# Begin Source File

SOURCE=.\ChangeRemotePasswd.h
# End Source File
# Begin Source File

SOURCE=.\ChartBoard.h
# End Source File
# Begin Source File

SOURCE=.\ColorButton.h
# End Source File
# Begin Source File

SOURCE=.\ConnectDatabaseDlg.h
# End Source File
# Begin Source File

SOURCE=.\ConnectServerDlg.h
# End Source File
# Begin Source File

SOURCE=.\ConvertString.h
# End Source File
# Begin Source File

SOURCE=.\CreateFpCardDlg.h
# End Source File
# Begin Source File

SOURCE=.\Customize.h
# End Source File
# Begin Source File

SOURCE=.\DataQueryDlg.h
# End Source File
# Begin Source File

SOURCE=.\DBFunc.h
# End Source File
# Begin Source File

SOURCE=.\DeleteConfirmDlg.h
# End Source File
# Begin Source File

SOURCE=.\DetailInoutDlg.h
# End Source File
# Begin Source File

SOURCE=.\DetailWorkShiftDlg.h
# End Source File
# Begin Source File

SOURCE=.\DetailWorkTimeDlg.h
# End Source File
# Begin Source File

SOURCE=.\DlgTabCtrl.h
# End Source File
# Begin Source File

SOURCE=.\DownWaitListDlg.h
# End Source File
# Begin Source File

SOURCE=.\DragDropTreeCtrl.h
# End Source File
# Begin Source File

SOURCE=.\DuressInfoDlg.h
# End Source File
# Begin Source File

SOURCE=.\DVRConfigDlg.h
# End Source File
# Begin Source File

SOURCE=.\EditFloat.h
# End Source File
# Begin Source File

SOURCE=.\ExecWorkProcessDlg.h
# End Source File
# Begin Source File

SOURCE=.\ExecWorkSummaryDlg.h
# End Source File
# Begin Source File

SOURCE=.\ExportUserToUSBDlg.h
# End Source File
# Begin Source File

SOURCE=.\ExternalControl_Paxton.h
# End Source File
# Begin Source File

SOURCE=.\ExternalControlTab_Set.h
# End Source File
# Begin Source File

SOURCE=.\ExternalControlTab_SyncUser.h
# End Source File
# Begin Source File

SOURCE=.\ExternalControlTabCtrl.h
# End Source File
# Begin Source File

SOURCE=.\FindItemDlg.h
# End Source File
# Begin Source File

SOURCE=.\GetVisitedDlg.h
# End Source File
# Begin Source File

SOURCE=.\GlobalFunc.h
# End Source File
# Begin Source File

SOURCE=.\GridFunc.h
# End Source File
# Begin Source File

SOURCE=.\ImageStone.h
# End Source File
# Begin Source File

SOURCE=.\ImportLogDlg.h
# End Source File
# Begin Source File

SOURCE=.\ImportUserDlg.h
# End Source File
# Begin Source File

SOURCE=.\InactiveUserDlg.h
# End Source File
# Begin Source File

SOURCE=.\InfoBlacklistDlg.h
# End Source File
# Begin Source File

SOURCE=.\InfoEmployeDlg.h
# End Source File
# Begin Source File

SOURCE=.\InfoTerminalDlg.h
# End Source File
# Begin Source File

SOURCE=.\InfoTerminalDlg_DVR.h
# End Source File
# Begin Source File

SOURCE=.\InfoUserVoipDlg.h
# End Source File
# Begin Source File

SOURCE=.\InfoVisitorDlg.h
# End Source File
# Begin Source File

SOURCE=.\IssueCardDlg.h
# End Source File
# Begin Source File

SOURCE=.\Jpegfile.h
# End Source File
# Begin Source File

SOURCE=.\JpegLib\Jpeglib.h
# End Source File
# Begin Source File

SOURCE=.\ListAlarmSchedule.h
# End Source File
# Begin Source File

SOURCE=.\ListColumnCombo.h
# End Source File
# Begin Source File

SOURCE=.\ListColumnEdit.h
# End Source File
# Begin Source File

SOURCE=.\ListCtrlEx.h
# End Source File
# Begin Source File

SOURCE=.\ListCtrlView.h
# End Source File
# Begin Source File

SOURCE=.\ListSchedule.h
# End Source File
# Begin Source File

SOURCE=.\ListTerminalAlarm.h
# End Source File
# Begin Source File

SOURCE=.\LogAccessDlg.h
# End Source File
# Begin Source File

SOURCE=.\LogAdminLogonDlg.h
# End Source File
# Begin Source File

SOURCE=.\LogAuditServerDlg.h
# End Source File
# Begin Source File

SOURCE=.\LogAuditTerminalDlg.h
# End Source File
# Begin Source File

SOURCE=.\LogMapEventDlg.h
# End Source File
# Begin Source File

SOURCE=.\LogonDlg.h
# End Source File
# Begin Source File

SOURCE=.\LogPictureDlg.h
# End Source File
# Begin Source File

SOURCE=.\LogSearchMainDlg.h
# End Source File
# Begin Source File

SOURCE=.\LogSynchUserDlg.h
# End Source File
# Begin Source File

SOURCE=.\LogTempRecordDlg.h
# End Source File
# Begin Source File

SOURCE=.\LogTerminalCommandDlg.h
# End Source File
# Begin Source File

SOURCE=.\LogUserMessageDlg.h
# End Source File
# Begin Source File

SOURCE=.\MainFrm.h
# End Source File
# Begin Source File

SOURCE=.\MakeLogFileDlg.h
# End Source File
# Begin Source File

SOURCE=.\MapBoard.h
# End Source File
# Begin Source File

SOURCE=.\MapFunc.h
# End Source File
# Begin Source File

SOURCE=.\MapInfoDrawingDlg.h
# End Source File
# Begin Source File

SOURCE=.\MapInfoTerminalDlg.h
# End Source File
# Begin Source File

SOURCE=.\MapItemDrawingDlg.h
# End Source File
# Begin Source File

SOURCE=.\MapItemTerminalDlg.h
# End Source File
# Begin Source File

SOURCE=.\MapSetDrawingDlg.h
# End Source File
# Begin Source File

SOURCE=.\MapSetTerminalDlg.h
# End Source File
# Begin Source File

SOURCE=.\MasterModifyDlg.h
# End Source File
# Begin Source File

SOURCE=.\MasterRegistDlg.h
# End Source File
# Begin Source File

SOURCE=.\MciSound.h
# End Source File
# Begin Source File

SOURCE=.\MCP040Define.h
# End Source File
# Begin Source File

SOURCE=.\MealAddCodeDlg.h
# End Source File
# Begin Source File

SOURCE=.\MealAddMealCodeDlg.h
# End Source File
# Begin Source File

SOURCE=.\MealHistory.h
# End Source File
# Begin Source File

SOURCE=.\MemDC.h
# End Source File
# Begin Source File

SOURCE=.\MergeLogFileDlg.h
# End Source File
# Begin Source File

SOURCE=.\MobileKeyBatchDlg.h
# End Source File
# Begin Source File

SOURCE=.\MobileKeyHistoryDlg.h
# End Source File
# Begin Source File

SOURCE=.\MobileKeyManageDlg.h
# End Source File
# Begin Source File

SOURCE=.\ModifyWorkResultDlg.h
# End Source File
# Begin Source File

SOURCE=.\ModifyWorkSummaryDlg.h
# End Source File
# Begin Source File

SOURCE=.\NoticeDlg.h
# End Source File
# Begin Source File

SOURCE=.\OutLookView.h
# End Source File
# Begin Source File

SOURCE=.\OutputConfigDlg.h
# End Source File
# Begin Source File

SOURCE=.\OutputExceptRecordDlg.h
# End Source File
# Begin Source File

SOURCE=.\OutputMealPersonDlg.h
# End Source File
# Begin Source File

SOURCE=.\OutputMealResult.h
# End Source File
# Begin Source File

SOURCE=.\OutputPeriodResultDlg.h
# End Source File
# Begin Source File

SOURCE=.\OutputPeriodSummaryDlg.h
# End Source File
# Begin Source File

SOURCE=.\OutputPersonResultDlg.h
# End Source File
# Begin Source File

SOURCE=.\OutputPersonSummaryDlg.h
# End Source File
# Begin Source File

SOURCE=.\OutputStateAbsentDlg.h
# End Source File
# Begin Source File

SOURCE=.\OutputStateLackDlg.h
# End Source File
# Begin Source File

SOURCE=.\OutputStateLateDlg.h
# End Source File
# Begin Source File

SOURCE=.\OutputWorkStateDlg.h
# End Source File
# Begin Source File

SOURCE=.\PacketType.h
# End Source File
# Begin Source File

SOURCE=.\PaxtonInterlock.tlh
# End Source File
# Begin Source File

SOURCE=.\Picture.h
# End Source File
# Begin Source File

SOURCE=.\ping.h
# End Source File
# Begin Source File

SOURCE=.\PleaseWaitDlg.h
# End Source File
# Begin Source File

SOURCE=.\PopupAlarmDlg.h
# End Source File
# Begin Source File

SOURCE=.\PopupIntroDlg.h
# End Source File
# Begin Source File

SOURCE=.\PopupOverCountWarning.h
# End Source File
# Begin Source File

SOURCE=.\PopupPictureDlg.h
# End Source File
# Begin Source File

SOURCE=.\Predef.h
# End Source File
# Begin Source File

SOURCE=.\PrePrintView.h
# End Source File
# Begin Source File

SOURCE=.\rapitypes.h
# End Source File
# Begin Source File

SOURCE=.\RegAntipassbackDlg.h
# End Source File
# Begin Source File

SOURCE=.\RegAuthorityDlg.h
# End Source File
# Begin Source File

SOURCE=.\RegBrandDlg.h
# End Source File
# Begin Source File

SOURCE=.\RegCompanyInfo.h
# End Source File
# Begin Source File

SOURCE=.\RegCompanyInfoDlg.h
# End Source File
# Begin Source File

SOURCE=.\RegFaceDlg.h
# End Source File
# Begin Source File

SOURCE=.\RegHolidayDlg.h
# End Source File
# Begin Source File

SOURCE=.\RegMealpay.h
# End Source File
# Begin Source File

SOURCE=.\RegOfficeDlg.h
# End Source File
# Begin Source File

SOURCE=.\RegPayMoneyDlg.h
# End Source File
# Begin Source File

SOURCE=.\RegPostDlg.h
# End Source File
# Begin Source File

SOURCE=.\RegPostTreeDlg.h
# End Source File
# Begin Source File

SOURCE=.\RegStaffDlg.h
# End Source File
# Begin Source File

SOURCE=.\RegWorkShiftDlg.h
# End Source File
# Begin Source File

SOURCE=.\RegWorkTypeDlg.h
# End Source File
# Begin Source File

SOURCE=.\Resource.h
# End Source File
# Begin Source File

SOURCE=.\RulerDayEx.h
# End Source File
# Begin Source File

SOURCE=.\RulerSliderEx.h
# End Source File
# Begin Source File

SOURCE=.\SearchMethodDlg.h
# End Source File
# Begin Source File

SOURCE=.\SearchUserDlg.h
# End Source File
# Begin Source File

SOURCE=.\SelectShiftDlg.h
# End Source File
# Begin Source File

SOURCE=.\SendMobileKeyDlg.h
# End Source File
# Begin Source File

SOURCE=.\SetAdminDlg.h
# End Source File
# Begin Source File

SOURCE=.\SetAdminRestrictDlg.h
# End Source File
# Begin Source File

SOURCE=.\SetAlarmDlg.h
# End Source File
# Begin Source File

SOURCE=.\SetAlarmSchedule.h
# End Source File
# Begin Source File

SOURCE=.\SetCardLayoutDlg.h
# End Source File
# Begin Source File

SOURCE=.\SetCSVFormatDlg.h
# End Source File
# Begin Source File

SOURCE=.\SetDatabaseConfigDlg.h
# End Source File
# Begin Source File

SOURCE=.\SetDataCardDlg.h
# End Source File
# Begin Source File

SOURCE=.\SetDDNSDlg.h
# End Source File
# Begin Source File

SOURCE=.\SetElseConfigDlg.h
# End Source File
# Begin Source File

SOURCE=.\SetEmployeWorkDlg.h
# End Source File
# Begin Source File

SOURCE=.\SetFingerOrderDlg.h
# End Source File
# Begin Source File

SOURCE=.\SetFpCardDlg.h
# End Source File
# Begin Source File

SOURCE=.\SetLocalDlg.h
# End Source File
# Begin Source File

SOURCE=.\SetMailDlg.h
# End Source File
# Begin Source File

SOURCE=.\SetMCP040ConsoleTab.h
# End Source File
# Begin Source File

SOURCE=.\SetMCP040Dlg.h
# End Source File
# Begin Source File

SOURCE=.\SetMCP040DoorTab.h
# End Source File
# Begin Source File

SOURCE=.\SetMCP040LockTab.h
# End Source File
# Begin Source File

SOURCE=.\SetMCP040NetTab.h
# End Source File
# Begin Source File

SOURCE=.\SetMCP040PartitionTab.h
# End Source File
# Begin Source File

SOURCE=.\SetMCP040PGMTab.h
# End Source File
# Begin Source File

SOURCE=.\SetMCP040SirenTab.h
# End Source File
# Begin Source File

SOURCE=.\SetMCP040SystemTab.h
# End Source File
# Begin Source File

SOURCE=.\SetMCP040TabCtrl.h
# End Source File
# Begin Source File

SOURCE=.\SetMCP040ZoneTab.h
# End Source File
# Begin Source File

SOURCE=.\SetMKeyRenewalListDlg.h
# End Source File
# Begin Source File

SOURCE=.\SetMobileKeyDlg.h
# End Source File
# Begin Source File

SOURCE=.\SetNecessityFieldDlg.h
# End Source File
# Begin Source File

SOURCE=.\SetNecessityTabDlg.h
# End Source File
# Begin Source File

SOURCE=.\SetOptionDlg.h
# End Source File
# Begin Source File

SOURCE=.\SetPasswordDlg.h
# End Source File
# Begin Source File

SOURCE=.\SetPeriodDlg.h
# End Source File
# Begin Source File

SOURCE=.\SetRegionAdminDlg.h
# End Source File
# Begin Source File

SOURCE=.\SetServerDlg.h
# End Source File
# Begin Source File

SOURCE=.\SetSpecialShiftDlg.h
# End Source File
# Begin Source File

SOURCE=.\SetTab1.h
# End Source File
# Begin Source File

SOURCE=.\SetTab2.h
# End Source File
# Begin Source File

SOURCE=.\SetTab3.h
# End Source File
# Begin Source File

SOURCE=.\SetTab4.h
# End Source File
# Begin Source File

SOURCE=.\SetTab5.h
# End Source File
# Begin Source File

SOURCE=.\SetTab6.h
# End Source File
# Begin Source File

SOURCE=.\SetTab7.h
# End Source File
# Begin Source File

SOURCE=.\SetTabCtrl.h
# End Source File
# Begin Source File

SOURCE=.\SetTerminalDlg.h
# End Source File
# Begin Source File

SOURCE=.\SetWiegandInDlg.h
# End Source File
# Begin Source File

SOURCE=.\SetWiegandOutDlg.h
# End Source File
# Begin Source File

SOURCE=.\ShiftGroupDlg.h
# End Source File
# Begin Source File

SOURCE=.\SplitterControl.h
# End Source File
# Begin Source File

SOURCE=.\StaticViewTitle.h
# End Source File
# Begin Source File

SOURCE=.\StdAfx.h
# End Source File
# Begin Source File

SOURCE=.\SubBtnMask.h
# End Source File
# Begin Source File

SOURCE=.\SynchCenterDlg.h
# End Source File
# Begin Source File

SOURCE=.\SyncTerminalDlg.h
# End Source File
# Begin Source File

SOURCE=.\SystemTray.h
# End Source File
# Begin Source File

SOURCE=.\TerminalUserMgrDlg.h
# End Source File
# Begin Source File

SOURCE=.\TransWorkResultDlg.h
# End Source File
# Begin Source File

SOURCE=.\TreeDroptarget.h
# End Source File
# Begin Source File

SOURCE=.\USBCameraDlg.h
# End Source File
# Begin Source File

SOURCE=.\UserFileDownloadDlg.h
# End Source File
# Begin Source File

SOURCE=.\Util.h
# End Source File
# Begin Source File

SOURCE=.\ViewAccess.h
# End Source File
# Begin Source File

SOURCE=.\ViewAccessLog.h
# End Source File
# Begin Source File

SOURCE=.\ViewBlacklist.h
# End Source File
# Begin Source File

SOURCE=.\ViewCCTVLive.h
# End Source File
# Begin Source File

SOURCE=.\ViewEmploye.h
# End Source File
# Begin Source File

SOURCE=.\ViewExternalControl.h
# End Source File
# Begin Source File

SOURCE=.\ViewInitMenu.h
# End Source File
# Begin Source File

SOURCE=.\ViewMapImage.h
# End Source File
# Begin Source File

SOURCE=.\ViewMeal.h
# End Source File
# Begin Source File

SOURCE=.\ViewMonitor.h
# End Source File
# Begin Source File

SOURCE=.\ViewPeopleCount.h
# End Source File
# Begin Source File

SOURCE=.\ViewTerminal.h
# End Source File
# Begin Source File

SOURCE=.\ViewVisitor.h
# End Source File
# Begin Source File

SOURCE=.\ViewWork.h
# End Source File
# Begin Source File

SOURCE=.\w3c.h
# End Source File
# Begin Source File

SOURCE=.\XPGroupBox.h
# End Source File
# Begin Source File

SOURCE=.\xSkinButton.h
# End Source File
# End Group
# Begin Group "Resource Files"

# PROP Default_Filter "ico;cur;bmp;dlg;rc2;rct;bin;rgs;gif;jpg;jpeg;jpe"
# Begin Source File

SOURCE=.\res\01_Menu.bmp
# End Source File
# Begin Source File

SOURCE=.\res\02_Menu.bmp
# End Source File
# Begin Source File

SOURCE=.\res\03_Menu.bmp
# End Source File
# Begin Source File

SOURCE=.\res\04_Menu.bmp
# End Source File
# Begin Source File

SOURCE=.\res\05_menu.bmp
# End Source File
# Begin Source File

SOURCE=.\res\06_menu.bmp
# End Source File
# Begin Source File

SOURCE=.\res\07_menu.bmp
# End Source File
# Begin Source File

SOURCE=.\res\08_menu.bmp
# End Source File
# Begin Source File

SOURCE=.\res\09_Menu.bmp
# End Source File
# Begin Source File

SOURCE=.\res\10_Menu.bmp
# End Source File
# Begin Source File

SOURCE=.\res\AceAccess.ico
# End Source File
# Begin Source File

SOURCE=.\res\AceAccess.rc2
# End Source File
# Begin Source File

SOURCE=.\res\AceAccessDoc.ico
# End Source File
# Begin Source File

SOURCE=.\res\ADT_16.ico
# End Source File
# Begin Source File

SOURCE=.\res\ADT_32.ico
# End Source File
# Begin Source File

SOURCE=.\res\alarm_ac.ico
# End Source File
# Begin Source File

SOURCE=.\res\alarm_burg.ico
# End Source File
# Begin Source File

SOURCE=.\res\alarm_by.ico
# End Source File
# Begin Source File

SOURCE=.\res\alarm_co.ico
# End Source File
# Begin Source File

SOURCE=.\res\alarm_do.ico
# End Source File
# Begin Source File

SOURCE=.\res\alarm_fi.ico
# End Source File
# Begin Source File

SOURCE=.\res\alarm_gene.ico
# End Source File
# Begin Source File

SOURCE=.\res\alarm_me.ico
# End Source File
# Begin Source File

SOURCE=.\res\alarm_no.ico
# End Source File
# Begin Source File

SOURCE=.\res\alarm_op.ico
# End Source File
# Begin Source File

SOURCE=.\res\alarm_pa.ico
# End Source File
# Begin Source File

SOURCE=.\res\alarm_pe.ico
# End Source File
# Begin Source File

SOURCE=.\res\alarm_pr.ico
# End Source File
# Begin Source File

SOURCE=.\res\alarm_re.ico
# End Source File
# Begin Source File

SOURCE=.\res\alarm_se.ico
# End Source File
# Begin Source File

SOURCE=.\res\alarm_so.ico
# End Source File
# Begin Source File

SOURCE=.\res\alarm_sy.ico
# End Source File
# Begin Source File

SOURCE=.\res\alarm_systrou.ico
# End Source File
# Begin Source File

SOURCE=.\res\alarm_te.ico
# End Source File
# Begin Source File

SOURCE=.\res\alarm_unkn.ico
# End Source File
# Begin Source File

SOURCE=.\res\alarm_us.ico
# End Source File
# Begin Source File

SOURCE=.\res\CARD_1.wav
# End Source File
# Begin Source File

SOURCE=.\res\CARD_2.wav
# End Source File
# Begin Source File

SOURCE=".\CCTVRes\CCTV 대기화면.bmp"
# End Source File
# Begin Source File

SOURCE=.\res\cctv.ico
# End Source File
# Begin Source File

SOURCE=.\res\closefolder.bmp
# End Source File
# Begin Source File

SOURCE=.\res\cursor1.cur
# End Source File
# Begin Source File

SOURCE=.\DuressFinger\duress_01_check.bmp
# End Source File
# Begin Source File

SOURCE=.\DuressFinger\duress_01_uncheck.bmp
# End Source File
# Begin Source File

SOURCE=.\DuressFinger\duress_02_check.bmp
# End Source File
# Begin Source File

SOURCE=.\DuressFinger\duress_02_uncheck.bmp
# End Source File
# Begin Source File

SOURCE=.\DuressFinger\duress_03_check.bmp
# End Source File
# Begin Source File

SOURCE=.\DuressFinger\duress_03_uncheck.bmp
# End Source File
# Begin Source File

SOURCE=.\DuressFinger\duress_04_check.bmp
# End Source File
# Begin Source File

SOURCE=.\DuressFinger\duress_04_uncheck.bmp
# End Source File
# Begin Source File

SOURCE=.\DuressFinger\duress_05_check.bmp
# End Source File
# Begin Source File

SOURCE=.\DuressFinger\duress_05_uncheck.bmp
# End Source File
# Begin Source File

SOURCE=.\DuressFinger\duress_06_check.bmp
# End Source File
# Begin Source File

SOURCE=.\DuressFinger\duress_06_uncheck.bmp
# End Source File
# Begin Source File

SOURCE=.\DuressFinger\duress_07_check.bmp
# End Source File
# Begin Source File

SOURCE=.\DuressFinger\duress_07_uncheck.bmp
# End Source File
# Begin Source File

SOURCE=.\DuressFinger\duress_08_check.bmp
# End Source File
# Begin Source File

SOURCE=.\DuressFinger\duress_08_uncheck.bmp
# End Source File
# Begin Source File

SOURCE=.\DuressFinger\duress_09_check.bmp
# End Source File
# Begin Source File

SOURCE=.\DuressFinger\duress_09_uncheck.bmp
# End Source File
# Begin Source File

SOURCE=.\DuressFinger\duress_10_check.bmp
# End Source File
# Begin Source File

SOURCE=.\DuressFinger\duress_10_uncheck.bmp
# End Source File
# Begin Source File

SOURCE=.\DuressFinger\DuressFinger_Background.bmp
# End Source File
# Begin Source File

SOURCE=.\res\Face_Registration.bmp
# End Source File
# Begin Source File

SOURCE=.\res\frm_oldtop_left.bmp
# End Source File
# Begin Source File

SOURCE=.\res\frm_oldtop_middle.bmp
# End Source File
# Begin Source File

SOURCE=.\res\frm_oldtop_right.bmp
# End Source File
# Begin Source File

SOURCE=.\res\frm_top_left.bmp
# End Source File
# Begin Source File

SOURCE=.\res\frm_top_middle.bmp
# End Source File
# Begin Source File

SOURCE=.\res\frm_top_right.bmp
# End Source File
# Begin Source File

SOURCE=.\res\guidockbar.bmp
# End Source File
# Begin Source File

SOURCE=.\res\guidockoffice.bmp
# End Source File
# Begin Source File

SOURCE=.\res\guimdiicons.bmp
# End Source File
# Begin Source File

SOURCE=.\res\ico00001.ico
# End Source File
# Begin Source File

SOURCE=.\res\ico00002.ico
# End Source File
# Begin Source File

SOURCE=.\res\ico00003.ico
# End Source File
# Begin Source File

SOURCE=.\res\ico00004.ico
# End Source File
# Begin Source File

SOURCE=.\res\ico00005.ico
# End Source File
# Begin Source File

SOURCE=.\KOREAELECTRIC\icon.bmp
# End Source File
# Begin Source File

SOURCE=.\res\icon_check.ico
# End Source File
# Begin Source File

SOURCE=.\res\icon_close.ico
# End Source File
# Begin Source File

SOURCE=.\res\icon_con.ico
# End Source File
# Begin Source File

SOURCE=.\res\icon_cover.ico
# End Source File
# Begin Source File

SOURCE=.\res\icon_crisis.ico
# End Source File
# Begin Source File

SOURCE=.\res\icon_dis.ico
# End Source File
# Begin Source File

SOURCE=.\res\icon_doorpick.ico
# End Source File
# Begin Source File

SOURCE=.\res\icon_fire.ico
# End Source File
# Begin Source File

SOURCE=.\res\icon_lockerror.ico
# End Source File
# Begin Source File

SOURCE=.\res\icon_logon.bmp
# End Source File
# Begin Source File

SOURCE=.\res\icon_logon.ico
# End Source File
# Begin Source File

SOURCE=.\res\icon_notclose.ico
# End Source File
# Begin Source File

SOURCE=.\res\icon_open.ico
# End Source File
# Begin Source File

SOURCE=.\res\icon_panic.ico
# End Source File
# Begin Source File

SOURCE=.\res\icon_shutdown.ico
# End Source File
# Begin Source File

SOURCE=.\res\icon_tlock.ico
# End Source File
# Begin Source File

SOURCE=.\res\icon_unlock.ico
# End Source File
# Begin Source File

SOURCE=.\res\idr_came.ico
# End Source File
# Begin Source File

SOURCE=.\res\idr_main.ico
# End Source File
# Begin Source File

SOURCE=.\res\img_face_ddown.bmp
# End Source File
# Begin Source File

SOURCE=.\res\img_face_down.bmp
# End Source File
# Begin Source File

SOURCE=.\res\img_face_start.bmp
# End Source File
# Begin Source File

SOURCE=.\res\img_face_up.bmp
# End Source File
# Begin Source File

SOURCE=.\res\img_face_uup.bmp
# End Source File
# Begin Source File

SOURCE=.\res\Init_visual.bmp
# End Source File
# Begin Source File

SOURCE=.\res\item_access.bmp
# End Source File
# Begin Source File

SOURCE=.\res\item_drawing.bmp
# End Source File
# Begin Source File

SOURCE=.\res\item_meal.bmp
# End Source File
# Begin Source File

SOURCE=.\res\Item_school.bmp
# End Source File
# Begin Source File

SOURCE=.\res\Item_work.bmp
# End Source File
# Begin Source File

SOURCE=.\res\main_monitoring.bmp
# End Source File
# Begin Source File

SOURCE=.\res\main_terminal.bmp
# End Source File
# Begin Source File

SOURCE=.\CCTVRes\Marker.bmp
# End Source File
# Begin Source File

SOURCE=.\mdi.ico
# End Source File
# Begin Source File

SOURCE=.\res\menu_07.bmp
# End Source File
# Begin Source File

SOURCE=.\res\No3_32x32x256.ico
# End Source File
# Begin Source File

SOURCE=.\res\openfolder.bmp
# End Source File
# Begin Source File

SOURCE=.\res\Ping_1.ico
# End Source File
# Begin Source File

SOURCE=.\res\Ping_2.ico
# End Source File
# Begin Source File

SOURCE=.\res\Ping_3.ico
# End Source File
# Begin Source File

SOURCE=.\res\Ping_4.ico
# End Source File
# Begin Source File

SOURCE=.\res\Ping_None.ico
# End Source File
# Begin Source File

SOURCE=.\res\scanner.bmp
# End Source File
# Begin Source File

SOURCE=.\res\sign_check.bmp
# End Source File
# Begin Source File

SOURCE=.\res\sign_close.bmp
# End Source File
# Begin Source File

SOURCE=.\res\sign_cover.bmp
# End Source File
# Begin Source File

SOURCE=.\res\sign_crisis.bmp
# End Source File
# Begin Source File

SOURCE=.\res\sign_disconn.bmp
# End Source File
# Begin Source File

SOURCE=.\res\sign_door.bmp
# End Source File
# Begin Source File

SOURCE=.\res\sign_doorpick.bmp
# End Source File
# Begin Source File

SOURCE=.\res\sign_error.bmp
# End Source File
# Begin Source File

SOURCE=.\res\sign_fire.bmp
# End Source File
# Begin Source File

SOURCE=.\res\sign_lockerror.bmp
# End Source File
# Begin Source File

SOURCE=.\res\sign_normal.bmp
# End Source File
# Begin Source File

SOURCE=.\res\sign_notclose.bmp
# End Source File
# Begin Source File

SOURCE=.\res\sign_open.bmp
# End Source File
# Begin Source File

SOURCE=.\res\sign_panic.bmp
# End Source File
# Begin Source File

SOURCE=.\res\sign_shutdown.bmp
# End Source File
# Begin Source File

SOURCE=.\res\sign_tlock.bmp
# End Source File
# Begin Source File

SOURCE=.\res\sign_unlock.bmp
# End Source File
# Begin Source File

SOURCE=.\res\sign_worn.bmp
# End Source File
# Begin Source File

SOURCE=.\res\tnl_burg.ico
# End Source File
# Begin Source File

SOURCE=.\res\tnl_came.ico
# End Source File
# Begin Source File

SOURCE=.\res\tnl_gene.ico
# End Source File
# Begin Source File

SOURCE=.\res\tnl_mdic.ico
# End Source File
# Begin Source File

SOURCE=.\res\tnl_noca.ico
# End Source File
# Begin Source File

SOURCE=.\res\tnl_trou.ico
# End Source File
# Begin Source File

SOURCE=.\res\tnl_unkn.ico
# End Source File
# Begin Source File

SOURCE=.\res\video.ico
# End Source File
# Begin Source File

SOURCE=.\res\VrdCert_eng.exe.manifest
# End Source File
# Begin Source File

SOURCE=".\CCTVRes\녹화_상단프레임.bmp"
# End Source File
# Begin Source File

SOURCE=".\CCTVRes\녹화_우측프레임.bmp"
# End Source File
# Begin Source File

SOURCE=".\CCTVRes\녹화_우측하단바.BMP"
# End Source File
# Begin Source File

SOURCE=".\CCTVRes\녹화_우측하단여백.BMP"
# End Source File
# Begin Source File

SOURCE=".\CCTVRes\녹화_일시정지.bmp"
# End Source File
# Begin Source File

SOURCE=".\CCTVRes\녹화_재생버튼.bmp"
# End Source File
# Begin Source File

SOURCE=".\CCTVRes\녹화_전체화면.bmp"
# End Source File
# Begin Source File

SOURCE=".\CCTVRes\녹화_정지버튼.bmp"
# End Source File
# Begin Source File

SOURCE=".\CCTVRes\녹화_종료버튼.bmp"
# End Source File
# Begin Source File

SOURCE=".\CCTVRes\녹화_좌측프레임.bmp"
# End Source File
# Begin Source File

SOURCE=".\CCTVRes\녹화_좌측하단바.BMP"
# End Source File
# Begin Source File

SOURCE=".\CCTVRes\녹화_좌측하단여백.BMP"
# End Source File
# Begin Source File

SOURCE=".\CCTVRes\녹화_하단중앙바.BMP"
# End Source File
# Begin Source File

SOURCE=".\CCTVRes\녹화_하단프레임.bmp"
# End Source File
# Begin Source File

SOURCE=".\res\도움말.bmp"
# End Source File
# Begin Source File

SOURCE=".\res\로그관리.bmp"
# End Source File
# Begin Source File

SOURCE=".\res\로그인 열쇠.bmp"
# End Source File
# Begin Source File

SOURCE=".\CCTVRes\마이너스.bmp"
# End Source File
# Begin Source File

SOURCE=".\res\모니터링.bmp"
# End Source File
# Begin Source File

SOURCE=".\res\방문자관리.bmp"
# End Source File
# Begin Source File

SOURCE=".\CCTVRes\버디로고.bmp"
# End Source File
# Begin Source File

SOURCE=".\res\버디로고.bmp"
# End Source File
# Begin Source File

SOURCE=".\res\사용자관리.bmp"
# End Source File
# Begin Source File

SOURCE=".\CCTVRes\상단바.bmp"
# End Source File
# Begin Source File

SOURCE=".\res\상단바작업.bmp"
# End Source File
# Begin Source File

SOURCE=".\CCTVRes\상단프레임.bmp"
# End Source File
# Begin Source File

SOURCE=".\CCTVRes\슬라이더배경.bmp"
# End Source File
# Begin Source File

SOURCE=".\CCTVRes\슬라이더위치.bmp"
# End Source File
# Begin Source File

SOURCE=".\CCTVRes\슬라이더진행.bmp"
# End Source File
# Begin Source File

SOURCE=".\res\식수관리.bmp"
# End Source File
# Begin Source File

SOURCE=".\res\실시간로그.bmp"
# End Source File
# Begin Source File

SOURCE=".\CCTVRes\십자가-가로.bmp"
# End Source File
# Begin Source File

SOURCE=".\CCTVRes\십자가-세로.bmp"
# End Source File
# Begin Source File

SOURCE=".\CCTVRes\우측바.bmp"
# End Source File
# Begin Source File

SOURCE=".\CCTVRes\우측프레임.bmp"
# End Source File
# Begin Source File

SOURCE=".\CCTVRes\일시정지.bmp"
# End Source File
# Begin Source File

SOURCE=".\CCTVRes\재생.bmp"
# End Source File
# Begin Source File

SOURCE=".\CCTVRes\전체녹화_상단바.bmp"
# End Source File
# Begin Source File

SOURCE=".\CCTVRes\전체녹화_슬라이더배경.bmp"
# End Source File
# Begin Source File

SOURCE=".\CCTVRes\전체녹화_슬라이더위치.bmp"
# End Source File
# Begin Source File

SOURCE=".\CCTVRes\전체녹화_슬라이더진행.bmp"
# End Source File
# Begin Source File

SOURCE=".\CCTVRes\전체녹화영상_상태창.bmp"
# End Source File
# Begin Source File

SOURCE=".\CCTVRes\전체녹화영상_우측바.bmp"
# End Source File
# Begin Source File

SOURCE=".\CCTVRes\전체녹화영상_일시정지.bmp"
# End Source File
# Begin Source File

SOURCE=".\CCTVRes\전체녹화영상_재생버튼.bmp"
# End Source File
# Begin Source File

SOURCE=".\CCTVRes\전체녹화영상_전체화면.bmp"
# End Source File
# Begin Source File

SOURCE=".\CCTVRes\전체녹화영상_정지버튼.bmp"
# End Source File
# Begin Source File

SOURCE=".\CCTVRes\전체녹화영상_종료버튼.bmp"
# End Source File
# Begin Source File

SOURCE=".\CCTVRes\전체녹화영상_좌측바.bmp"
# End Source File
# Begin Source File

SOURCE=".\CCTVRes\전체녹화영상_타임바.BMP"
# End Source File
# Begin Source File

SOURCE=".\CCTVRes\전체녹화영상_하단우측바.bmp"
# End Source File
# Begin Source File

SOURCE=".\CCTVRes\전체녹화영상_하단좌측바.bmp"
# End Source File
# Begin Source File

SOURCE=".\CCTVRes\전체녹화영상_화면.bmp"
# End Source File
# Begin Source File

SOURCE=".\CCTVRes\정지.bmp"
# End Source File
# Begin Source File

SOURCE=".\CCTVRes\제어바_가변1.bmp"
# End Source File
# Begin Source File

SOURCE=".\CCTVRes\제어바_가변2.bmp"
# End Source File
# Begin Source File

SOURCE=".\CCTVRes\종료.bmp"
# End Source File
# Begin Source File

SOURCE=".\CCTVRes\좌측바.bmp"
# End Source File
# Begin Source File

SOURCE=".\CCTVRes\좌측프레임.bmp"
# End Source File
# Begin Source File

SOURCE=".\CCTVRes\줌_포커스.bmp"
# End Source File
# Begin Source File

SOURCE=".\res\중간바작업.bmp"
# End Source File
# Begin Source File

SOURCE=".\res\중앙이미지.bmp"
# End Source File
# Begin Source File

SOURCE=".\res\체크.bmp"
# End Source File
# Begin Source File

SOURCE=".\res\체크선택.bmp"
# End Source File
# Begin Source File

SOURCE=".\res\출입근태.bmp"
# End Source File
# Begin Source File

SOURCE=".\res\출입통제.bmp"
# End Source File
# Begin Source File

SOURCE=".\res\출입통제열쇠.bmp"
# End Source File
# Begin Source File

SOURCE=".\res\카메라.bmp"
# End Source File
# Begin Source File

SOURCE=".\CCTVRes\프리셋_삭제.bmp"
# End Source File
# Begin Source File

SOURCE=".\CCTVRes\프리셋_이동.bmp"
# End Source File
# Begin Source File

SOURCE=".\CCTVRes\프리셋_저장.bmp"
# End Source File
# Begin Source File

SOURCE=".\CCTVRes\플러스.bmp"
# End Source File
# Begin Source File

SOURCE=".\CCTVRes\하단 줌버튼.bmp"
# End Source File
# Begin Source File

SOURCE=".\CCTVRes\하단바_배경.BMP"
# End Source File
# Begin Source File

SOURCE=".\CCTVRes\하단박스.bmp"
# End Source File
# Begin Source File

SOURCE=".\CCTVRes\하단우측.bmp"
# End Source File
# Begin Source File

SOURCE=".\CCTVRes\하단전체.bmp"
# End Source File
# Begin Source File

SOURCE=".\CCTVRes\하단좌측.bmp"
# End Source File
# Begin Source File

SOURCE=".\CCTVRes\하단중앙.bmp"
# End Source File
# Begin Source File

SOURCE=".\CCTVRes\하단프레임.bmp"
# End Source File
# Begin Source File

SOURCE=".\CCTVRes\화면1.bmp"
# End Source File
# Begin Source File

SOURCE=".\CCTVRes\화면2.bmp"
# End Source File
# Begin Source File

SOURCE=".\CCTVRes\화면3.bmp"
# End Source File
# Begin Source File

SOURCE=".\CCTVRes\화면4.bmp"
# End Source File
# Begin Source File

SOURCE=".\res\화살표.bmp"
# End Source File
# Begin Source File

SOURCE=".\CCTVRes\화살표_상.bmp"
# End Source File
# Begin Source File

SOURCE=".\CCTVRes\화살표_우.bmp"
# End Source File
# Begin Source File

SOURCE=".\CCTVRes\화살표_우상.bmp"
# End Source File
# Begin Source File

SOURCE=".\CCTVRes\화살표_우하.bmp"
# End Source File
# Begin Source File

SOURCE=".\CCTVRes\화살표_정지.bmp"
# End Source File
# Begin Source File

SOURCE=".\CCTVRes\화살표_좌.bmp"
# End Source File
# Begin Source File

SOURCE=".\CCTVRes\화살표_좌상.bmp"
# End Source File
# Begin Source File

SOURCE=".\CCTVRes\화살표_좌하.bmp"
# End Source File
# Begin Source File

SOURCE=".\CCTVRes\화살표_하.bmp"
# End Source File
# Begin Source File

SOURCE=".\res\화살표_회전.bmp"
# End Source File
# Begin Source File

SOURCE=".\res\환경설정.bmp"
# End Source File
# End Group
# Begin Group "Common"

# PROP Default_Filter ""
# Begin Source File

SOURCE=..\Common\Base64\base64.cpp
# End Source File
# Begin Source File

SOURCE=..\Common\Base64\base64.h
# End Source File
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

SOURCE=..\..\Inc\rapitypes.h
# End Source File
# Begin Source File

SOURCE=..\Common\Cryptography\SEED256\SEED256.cpp
# End Source File
# Begin Source File

SOURCE=..\Common\Cryptography\SEED256\SEED256.h
# End Source File
# Begin Source File

SOURCE=..\Common\Cryptography\SHA256\sha256.cpp
# End Source File
# Begin Source File

SOURCE=..\Common\Cryptography\SHA256\sha256.h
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

SOURCE=..\Common\UCSocketClient\UCSocketClient.cpp
# End Source File
# Begin Source File

SOURCE=..\Common\UCSocketClient\UCSocketClient.h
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
# Begin Source File

SOURCE=..\Common\UWorkProc\UWorkDefine.h
# End Source File
# Begin Source File

SOURCE=..\Common\UWorkProc\UWorkFunc.cpp
# End Source File
# Begin Source File

SOURCE=..\Common\UWorkProc\UWorkFunc.h
# End Source File
# Begin Source File

SOURCE=..\Common\UWorkProc\UWorkProc.cpp
# End Source File
# Begin Source File

SOURCE=..\Common\UWorkProc\UWorkProc.h
# End Source File
# End Group
# Begin Group "GuiLib"

# PROP Default_Filter ""
# Begin Source File

SOURCE=.\GuiLib\CBaseTab.h
# End Source File
# Begin Source File

SOURCE=.\GuiLib\CoolMenu.cpp
# End Source File
# Begin Source File

SOURCE=.\GuiLib\CoolMenu.h
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiBaseTab.h
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiButton.cpp
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiButton.h
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiButtonDoc.cpp
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiButtonDoc.h
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiButtonTimer.cpp
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiButtonTimer.h
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiCapOutBar.cpp
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiCapOutBar.h
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuicheckBox.cpp
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuicheckBox.h
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiColors.h
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiComboBoxExt.cpp
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiComboBoxExt.h
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiComboFont.cpp
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiComboFont.h
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiContainer.cpp
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiContainer.h
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiControlBar.cpp
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiControlBar.h
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiDocBarExten.cpp
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiDocBarExten.h
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiDocBarExtenEx.cpp
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiDocBarExtenEx.h
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiDockContext.cpp
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiDockContext.h
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiDockToolBar.cpp
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiDockToolBar.h
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiDockToolBarEx.cpp
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiDockToolBarEx.h
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiDocSpecial.cpp
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiDocSpecial.h
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiDrawLayer.cpp
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiDrawLayer.h
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiDropDownEdit.cpp
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiDropDownEdit.h
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiEdit.cpp
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiEdit.h
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiFDir.cpp
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiFDir.h
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiFile.cpp
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiFile.h
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiFolder.cpp
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiFolder.h
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiFolderFlat.cpp
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiFolderFlat.h
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiFrameWnd.cpp
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiFrameWnd.h
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiGroupBox.cpp
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiGroupBox.h
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiHeaderCtrl.cpp
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiHeaderCtrl.h
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiImageLinkButton.cpp
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiImageLinkButton.h
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiLabelButton.cpp
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiLabelButton.h
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiLib.cpp
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiLib.h
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiLibRes.h
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiLinkButton.cpp
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiLinkButton.h
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiListCtrl.cpp
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiListCtrl.h
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiListEdit.cpp
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiListEdit.h
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiMDIFrame.cpp
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiMDIFrame.h
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiMDITabbed.cpp
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiMDITabbed.h
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiMDIWindowsDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiMDIWindowsDlg.h
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiMiniFrame.cpp
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiMiniFrame.h
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiMiniFrameWnd.cpp
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiMiniFrameWnd.h
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiMiniSplitter.cpp
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiMiniSplitter.h
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiMiniTool.cpp
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiMiniTool.h
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiNormalButton.cpp
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiNormalButton.h
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiOfficeBar.cpp
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiOfficeBar.h
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiOutLook.cpp
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiOutLook.h
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiOutLookView.cpp
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiOutLookView.h
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiPanelAccess.cpp
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiPanelAccess.h
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiPanelWnd.cpp
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiPanelWnd.h
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiPowerPointView.cpp
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiPowerPointView.h
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiRadioButton.cpp
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiRadioButton.h
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiSliderCtrl.cpp
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiSliderCtrl.h
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiSplitter.cpp
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiSplitter.h
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiSplitterWnd.cpp
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiSplitterWnd.h
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiStaticStandar.cpp
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiStaticStandar.h
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiStatusBar.cpp
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiStatusBar.h
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiSysTray.cpp
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiSysTray.h
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiTabbed.cpp
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiTabbed.h
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiTabPowerPoint.cpp
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiTabPowerPoint.h
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiTabWnd.cpp
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiTabWnd.h
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiToolBarWnd.cpp
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiToolBarWnd.h
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiToolButton.cpp
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiToolButton.h
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiView.cpp
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiView.h
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiViewWorkTab.cpp
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiViewWorkTab.h
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiVisioFolder.cpp
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiVisioFolder.h
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiWorkPanel.cpp
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiWorkPanel.h
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiWorkTab.cpp
# End Source File
# Begin Source File

SOURCE=.\GuiLib\GuiWorkTab.h
# End Source File
# Begin Source File

SOURCE=.\GuiLib\MenuBar.cpp
# End Source File
# Begin Source File

SOURCE=.\GuiLib\MenuBar.h
# End Source File
# Begin Source File

SOURCE=.\GuiLib\NewMenu.cpp
# End Source File
# Begin Source File

SOURCE=.\GuiLib\NewMenu.h
# End Source File
# Begin Source File

SOURCE=.\GuiLib\resource.h
# End Source File
# Begin Source File

SOURCE=.\GuiLib\Subclass.cpp
# End Source File
# Begin Source File

SOURCE=.\GuiLib\Subclass.h
# End Source File
# Begin Source File

SOURCE=.\GuiLib\VisualStylesXP.cpp
# End Source File
# Begin Source File

SOURCE=.\GuiLib\VisualStylesXP.h
# End Source File
# End Group
# Begin Group "Controls"

# PROP Default_Filter ""
# Begin Source File

SOURCE=.\Controls\BtnST.cpp
# End Source File
# Begin Source File

SOURCE=.\Controls\BtnST.h
# End Source File
# Begin Source File

SOURCE=.\Controls\ColorPickerCB.cpp
# End Source File
# Begin Source File

SOURCE=.\Controls\ColorPickerCB.h
# End Source File
# Begin Source File

SOURCE=.\Controls\ComboBoxEx.cpp
# End Source File
# Begin Source File

SOURCE=.\Controls\ComboBoxEx.h
# End Source File
# Begin Source File

SOURCE=.\Controls\ImageButton.cpp
# End Source File
# Begin Source File

SOURCE=.\Controls\ImageButton.h
# End Source File
# Begin Source File

SOURCE=.\Controls\MyCalendar.cpp
# End Source File
# Begin Source File

SOURCE=.\Controls\MyCalendar.h
# End Source File
# Begin Source File

SOURCE=.\Controls\RectBar.cpp
# End Source File
# Begin Source File

SOURCE=.\Controls\RectBar.h
# End Source File
# End Group
# Begin Group "UCBioAPI"

# PROP Default_Filter ""
# Begin Source File

SOURCE=..\..\Inc\UCBioAPI.h
# End Source File
# Begin Source File

SOURCE=..\..\Inc\UCBioAPI_Basic.h
# End Source File
# Begin Source File

SOURCE=..\..\Inc\UCBioAPI_Error.h
# End Source File
# Begin Source File

SOURCE=..\..\Inc\UCBioAPI_Export.h
# End Source File
# Begin Source File

SOURCE=..\..\Inc\UCBioAPI_ExportType.h
# End Source File
# Begin Source File

SOURCE=..\..\Inc\UCBioAPI_Extension.h
# End Source File
# Begin Source File

SOURCE=..\..\Inc\UCBioAPI_FastSearch.h
# End Source File
# Begin Source File

SOURCE=..\..\Inc\UCBioAPI_FastSearchType.h
# End Source File
# Begin Source File

SOURCE=..\..\Inc\UCBioAPI_SmartCard.h
# End Source File
# Begin Source File

SOURCE=..\..\Inc\UCBioAPI_SmartCardType.h
# End Source File
# Begin Source File

SOURCE=..\..\Inc\UCBioAPI_Type.h
# End Source File
# End Group
# Begin Group "GraphBrianChart"

# PROP Default_Filter ""
# Begin Source File

SOURCE=.\GraphBrianChart\Graph.cpp
# End Source File
# Begin Source File

SOURCE=.\GraphBrianChart\Graph.h
# End Source File
# Begin Source File

SOURCE=.\GraphBrianChart\GraphDataColor.cpp
# End Source File
# Begin Source File

SOURCE=.\GraphBrianChart\GraphDataColor.h
# End Source File
# Begin Source File

SOURCE=.\GraphBrianChart\GraphDataSet.cpp
# End Source File
# Begin Source File

SOURCE=.\GraphBrianChart\GraphDataSet.h
# End Source File
# Begin Source File

SOURCE=.\GraphBrianChart\GraphLegend.cpp
# End Source File
# Begin Source File

SOURCE=.\GraphBrianChart\GraphLegend.h
# End Source File
# Begin Source File

SOURCE=.\GraphBrianChart\GraphLegendSet.cpp
# End Source File
# Begin Source File

SOURCE=.\GraphBrianChart\GraphLegendSet.h
# End Source File
# Begin Source File

SOURCE=.\GraphBrianChart\GraphPieLabel.cpp
# End Source File
# Begin Source File

SOURCE=.\GraphBrianChart\GraphPieLabel.h
# End Source File
# Begin Source File

SOURCE=.\GraphBrianChart\GraphSeries.cpp
# End Source File
# Begin Source File

SOURCE=.\GraphBrianChart\GraphSeries.h
# End Source File
# End Group
# Begin Group "GridCtrl"

# PROP Default_Filter ""
# Begin Source File

SOURCE=.\GridCtrl\CellRange.h
# End Source File
# Begin Source File

SOURCE=.\GridCtrl\GridCell.cpp
# End Source File
# Begin Source File

SOURCE=.\GridCtrl\GridCell.h
# End Source File
# Begin Source File

SOURCE=.\GridCtrl\GridCellBase.cpp
# End Source File
# Begin Source File

SOURCE=.\GridCtrl\GridCellBase.h
# End Source File
# Begin Source File

SOURCE=.\GridCtrl\GridCtrl.cpp
# End Source File
# Begin Source File

SOURCE=.\GridCtrl\GridCtrl.h
# End Source File
# Begin Source File

SOURCE=.\GridCtrl\GridDropTarget.cpp
# End Source File
# Begin Source File

SOURCE=.\GridCtrl\GridDropTarget.h
# End Source File
# Begin Source File

SOURCE=.\GridCtrl\InPlaceEdit.cpp
# End Source File
# Begin Source File

SOURCE=.\GridCtrl\InPlaceEdit.h
# End Source File
# Begin Source File

SOURCE=.\GridCtrl\MemDC.h
# End Source File
# Begin Source File

SOURCE=.\GridCtrl\TitleTip.cpp
# End Source File
# Begin Source File

SOURCE=.\GridCtrl\TitleTip.h
# End Source File
# End Group
# Begin Group "USBLock"

# PROP Default_Filter ""
# Begin Source File

SOURCE=..\..\Lib\whc.lib
# End Source File
# Begin Source File

SOURCE=..\..\Lib\hid.lib
# End Source File
# Begin Source File

SOURCE=..\..\Lib\l_mega.lib
# End Source File
# Begin Source File

SOURCE=..\..\Lib\SETUPAPI.LIB
# End Source File
# End Group
# Begin Group "CCTVLIVE"

# PROP Default_Filter ""
# Begin Source File

SOURCE=.\CCTVRes\BitmapSlider.cpp
# End Source File
# Begin Source File

SOURCE=.\CCTVRes\BitmapSlider.h
# End Source File
# Begin Source File

SOURCE=..\..\Inc\UnisPreDef.h
# End Source File
# End Group
# Begin Source File

SOURCE=.\History.txt
# End Source File
# Begin Source File

SOURCE=.\ReadMe.txt
# End Source File
# End Target
# End Project
# Section AceAccess : {8A680810-8EB7-47A1-BF85-4EC4AE169040}
# 	1:21:IDD_SET_TERMINAL_CFG5:106
# 	2:16:Resource Include:resource.h
# 	2:19:CLASS: WeekDay_Flag:WeekDay_Flag
# 	2:10:ENUM: enum:enum
# 	2:15:CLASS: CSetTab5:CSetTab5
# 	2:11:SetTab5.cpp:SetTab5.cpp
# 	2:9:SetTab5.h:SetTab5.h
# 	2:19:CLASS: Alarm_Config:Alarm_Config
# 	2:21:IDD_SET_TERMINAL_CFG5:IDD_SET_TERMINAL_CFG5
# 	2:19:Application Include:AceAccess.h
# End Section
# Section AceAccess : {26F5C997-C8A2-418D-AA8A-6B539C5D13E0}
# 	1:15:IDD_CAPTURE_DLG:103
# 	2:20:CLASS: CUSBCameraDlg:CUSBCameraDlg
# 	2:16:Resource Include:resource.h
# 	2:14:USBCameraDlg.h:USBCameraDlg.h
# 	2:10:ENUM: enum:enum
# 	2:15:IDD_CAPTURE_DLG:IDD_CAPTURE_DLG
# 	2:16:USBCameraDlg.cpp:USBCameraDlg.cpp
# 	2:19:Application Include:AceAccess.h
# End Section
# Section AceAccess : {F720525E-AFE0-4A80-9FBA-85A25D68B175}
# 	2:5:Class:CClientViewer
# 	2:10:HeaderFile:clientviewer.h
# 	2:8:ImplFile:clientviewer.cpp
# End Section
# Section AceAccess : {4D579687-7CA2-4531-AC97-9B994DA340C7}
# 	2:21:DefaultSinkHeaderFile:clientviewer.h
# 	2:16:DefaultSinkClass:CClientViewer
# End Section
