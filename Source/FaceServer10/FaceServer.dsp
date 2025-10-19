# Microsoft Developer Studio Project File - Name="FaceServer" - Package Owner=<4>
# Microsoft Developer Studio Generated Build File, Format Version 6.00
# ** DO NOT EDIT **

# TARGTYPE "Win32 (x86) Application" 0x0101

CFG=FaceServer - Win32 Debug
!MESSAGE This is not a valid makefile. To build this project using NMAKE,
!MESSAGE use the Export Makefile command and run
!MESSAGE 
!MESSAGE NMAKE /f "FaceServer.mak".
!MESSAGE 
!MESSAGE You can specify a configuration when running NMAKE
!MESSAGE by defining the macro CFG on the command line. For example:
!MESSAGE 
!MESSAGE NMAKE /f "FaceServer.mak" CFG="FaceServer - Win32 Debug"
!MESSAGE 
!MESSAGE Possible choices for configuration are:
!MESSAGE 
!MESSAGE "FaceServer - Win32 Release" (based on "Win32 (x86) Application")
!MESSAGE "FaceServer - Win32 Debug" (based on "Win32 (x86) Application")
!MESSAGE 

# Begin Project
# PROP AllowPerConfigDependencies 0
# PROP Scc_ProjName ""
# PROP Scc_LocalPath ""
CPP=cl.exe
MTL=midl.exe
RSC=rc.exe

!IF  "$(CFG)" == "FaceServer - Win32 Release"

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
# ADD CPP /nologo /MT /W3 /GX /O2 /I "../../inc" /I "./" /I "./Include" /D "WIN32" /D "NDEBUG" /D "_WINDOWS" /D "_MBCS" /FR /FD /c
# SUBTRACT CPP /YX /Yc /Yu
# ADD BASE MTL /nologo /D "NDEBUG" /mktyplib203 /win32
# ADD MTL /nologo /D "NDEBUG" /mktyplib203 /win32
# ADD BASE RSC /l 0x412 /d "NDEBUG" /d "_AFXDLL"
# ADD RSC /l 0x412 /d "NDEBUG"
BSC32=bscmake.exe
# ADD BASE BSC32 /nologo
# ADD BSC32 /nologo
LINK32=link.exe
# ADD BASE LINK32 /nologo /subsystem:windows /machine:I386
# ADD LINK32 wsock32.lib UCBioBSP.lib WSEngine.lib NCore.dll.lib NMedia.dll.lib NBiometrics.dll.lib NLicensing.dll.lib /nologo /subsystem:windows /machine:I386 /out:"../../Bin/UNIS_FaceServer.exe" /libpath:"../../lib" /libpath:"./lib"

!ELSEIF  "$(CFG)" == "FaceServer - Win32 Debug"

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
# ADD CPP /nologo /MDd /W3 /Gm /GX /ZI /Od /I "../../inc" /I "./" /I "./Include" /D "WIN32" /D "_DEBUG" /D "_WINDOWS" /D "_AFXDLL" /D "_MBCS" /FR /FD /GZ /c
# SUBTRACT CPP /YX /Yc /Yu
# ADD BASE MTL /nologo /D "_DEBUG" /mktyplib203 /win32
# ADD MTL /nologo /D "_DEBUG" /mktyplib203 /win32
# ADD BASE RSC /l 0x412 /d "_DEBUG" /d "_AFXDLL"
# ADD RSC /l 0x412 /d "_DEBUG" /d "_AFXDLL"
BSC32=bscmake.exe
# ADD BASE BSC32 /nologo
# ADD BSC32 /nologo
LINK32=link.exe
# ADD BASE LINK32 /nologo /subsystem:windows /debug /machine:I386 /pdbtype:sept
# ADD LINK32 wsock32.lib UCBioBSP.lib WSEngine.lib NCore.dll.lib NMedia.dll.lib NBiometrics.dll.lib NLicensing.dll.lib /nologo /subsystem:windows /debug /machine:I386 /out:"../../Bin/UNIS_FaceServer.exe" /pdbtype:sept /libpath:"../../lib" /libpath:"./lib"

!ENDIF 

# Begin Target

# Name "FaceServer - Win32 Release"
# Name "FaceServer - Win32 Debug"
# Begin Group "Source Files"

# PROP Default_Filter "cpp;c;cxx;rc;def;r;odl;idl;hpj;bat"
# Begin Source File

SOURCE=.\AuthThread.cpp
# End Source File
# Begin Source File

SOURCE=.\CheckThread.cpp
# End Source File
# Begin Source File

SOURCE=.\DBFunction.cpp
# End Source File
# Begin Source File

SOURCE=.\FaceServer.cpp
# End Source File
# Begin Source File

SOURCE=.\FaceServer.rc
# End Source File
# Begin Source File

SOURCE=.\MainFrame.cpp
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

SOURCE=.\PacketData.cpp
# End Source File
# Begin Source File

SOURCE=.\SocketThread.cpp
# End Source File
# Begin Source File

SOURCE=.\StdAfx.cpp
# ADD CPP /Yc"stdafx.h"
# End Source File
# Begin Source File

SOURCE=.\Thread.cpp
# End Source File
# Begin Source File

SOURCE=.\User.cpp
# End Source File
# Begin Source File

SOURCE=.\Util.cpp
# End Source File
# End Group
# Begin Group "Header Files"

# PROP Default_Filter "h;hpp;hxx;hm;inl"
# Begin Source File

SOURCE=.\AuthThread.h
# End Source File
# Begin Source File

SOURCE=.\CheckThread.h
# End Source File
# Begin Source File

SOURCE=.\DBFunction.h
# End Source File
# Begin Source File

SOURCE=.\FaceServer.h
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

SOURCE=.\PacketData.h
# End Source File
# Begin Source File

SOURCE=.\Resource.h
# End Source File
# Begin Source File

SOURCE=.\SocketThread.h
# End Source File
# Begin Source File

SOURCE=.\StdAfx.h
# End Source File
# Begin Source File

SOURCE=.\Thread.h
# End Source File
# Begin Source File

SOURCE=.\User.h
# End Source File
# Begin Source File

SOURCE=.\Util.h
# End Source File
# End Group
# Begin Group "Resource Files"

# PROP Default_Filter "ico;cur;bmp;dlg;rc2;rct;bin;rgs;gif;jpg;jpeg;jpe"
# Begin Source File

SOURCE=.\res\face.ico
# End Source File
# Begin Source File

SOURCE=.\res\FaceServer.ico
# End Source File
# Begin Source File

SOURCE=.\res\FaceServer.rc2
# End Source File
# Begin Source File

SOURCE=.\res\FaceServerDoc.ico
# End Source File
# Begin Source File

SOURCE=.\res\Toolbar.bmp
# End Source File
# End Group
# Begin Group "Common"

# PROP Default_Filter ""
# Begin Source File

SOURCE=..\..\Inc\CommonDefine.h
# End Source File
# Begin Source File

SOURCE=..\Common\MySocket.cpp
# End Source File
# Begin Source File

SOURCE=..\Common\MySocket.h
# End Source File
# Begin Source File

SOURCE=..\Common\Cryptography\SEED256\SEED256.cpp
# End Source File
# Begin Source File

SOURCE=..\Common\Cryptography\SEED256\SEED256.h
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
# End Group
# Begin Source File

SOURCE=.\ReadMe.txt
# End Source File
# End Target
# End Project
