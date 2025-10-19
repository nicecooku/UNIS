# Microsoft Developer Studio Project File - Name="RNativeLib" - Package Owner=<4>
# Microsoft Developer Studio Generated Build File, Format Version 6.00
# ** DO NOT EDIT **

# TARGTYPE "Win32 (x86) Dynamic-Link Library" 0x0102

CFG=RNativeLib - Win32 Debug
!MESSAGE This is not a valid makefile. To build this project using NMAKE,
!MESSAGE use the Export Makefile command and run
!MESSAGE 
!MESSAGE NMAKE /f "RNativeLib.mak".
!MESSAGE 
!MESSAGE You can specify a configuration when running NMAKE
!MESSAGE by defining the macro CFG on the command line. For example:
!MESSAGE 
!MESSAGE NMAKE /f "RNativeLib.mak" CFG="RNativeLib - Win32 Debug"
!MESSAGE 
!MESSAGE Possible choices for configuration are:
!MESSAGE 
!MESSAGE "RNativeLib - Win32 Release" (based on "Win32 (x86) Dynamic-Link Library")
!MESSAGE "RNativeLib - Win32 Debug" (based on "Win32 (x86) Dynamic-Link Library")
!MESSAGE 

# Begin Project
# PROP AllowPerConfigDependencies 0
# PROP Scc_ProjName ""
# PROP Scc_LocalPath ""
CPP=cl.exe
MTL=midl.exe
RSC=rc.exe

!IF  "$(CFG)" == "RNativeLib - Win32 Release"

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
# ADD BASE CPP /nologo /MD /W3 /GX /O2 /D "WIN32" /D "NDEBUG" /D "_WINDOWS" /D "_WINDLL" /D "_AFXDLL" /Yu"stdafx.h" /FD /c
# ADD CPP /nologo /MT /W3 /GX /O2 /I "../Common/UWorkProc" /D "NDEBUG" /D "WIN32" /D "_WINDOWS" /D "_MBCS" /D "_USRDLL" /D "_RNativeLib" /D "_WINDLL" /FR /FD /c
# SUBTRACT CPP /YX /Yc /Yu
# ADD BASE MTL /nologo /D "NDEBUG" /mktyplib203 /win32
# ADD MTL /nologo /D "NDEBUG" /mktyplib203 /win32
# ADD BASE RSC /l 0x412 /d "NDEBUG" /d "_AFXDLL"
# ADD RSC /l 0x412 /d "NDEBUG"
BSC32=bscmake.exe
# ADD BASE BSC32 /nologo
# ADD BSC32 /nologo
LINK32=link.exe
# ADD BASE LINK32 /nologo /subsystem:windows /dll /machine:I386
# ADD LINK32 /nologo /subsystem:windows /dll /machine:I386 /out:"../RManager/Library/RNativeLib.dll"

!ELSEIF  "$(CFG)" == "RNativeLib - Win32 Debug"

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
# ADD BASE CPP /nologo /MDd /W3 /Gm /GX /ZI /Od /D "WIN32" /D "_DEBUG" /D "_WINDOWS" /D "_WINDLL" /D "_AFXDLL" /Yu"stdafx.h" /FD /GZ /c
# ADD CPP /nologo /MDd /W3 /Gm /GX /ZI /Od /I "../Common/UWorkProc" /D "_DEBUG" /D "WIN32" /D "_WINDOWS" /D "_MBCS" /D "_USRDLL" /D "_WINDLL" /D "_AFXDLL" /D "_RNativeLib" /FR /FD /GZ /c
# SUBTRACT CPP /YX /Yc /Yu
# ADD BASE MTL /nologo /D "_DEBUG" /mktyplib203 /win32
# ADD MTL /nologo /D "_DEBUG" /mktyplib203 /win32
# ADD BASE RSC /l 0x412 /d "_DEBUG" /d "_AFXDLL"
# ADD RSC /l 0x412 /d "_DEBUG" /d "_AFXDLL"
BSC32=bscmake.exe
# ADD BASE BSC32 /nologo
# ADD BSC32 /nologo
LINK32=link.exe
# ADD BASE LINK32 /nologo /subsystem:windows /dll /debug /machine:I386 /pdbtype:sept
# ADD LINK32 /nologo /subsystem:windows /dll /debug /machine:I386 /out:"D:\SVN\Project\UNIS4\Source\RNativeLibTest\RNativeLibTest\bin\x86\Debug\RNativeLib.dll" /pdbtype:sept

!ENDIF 

# Begin Target

# Name "RNativeLib - Win32 Release"
# Name "RNativeLib - Win32 Debug"
# Begin Group "Source Files"

# PROP Default_Filter "cpp;c;cxx;rc;def;r;odl;idl;hpj;bat"
# Begin Source File

SOURCE=.\DBFunc.cpp
# End Source File
# Begin Source File

SOURCE=.\GlobalFunc.cpp
# End Source File
# Begin Source File

SOURCE=.\RNativeLib.cpp
# End Source File
# Begin Source File

SOURCE=.\RNativeLib.rc
# End Source File
# Begin Source File

SOURCE=.\StdAfx.cpp
# ADD CPP /Yc"stdafx.h"
# End Source File
# Begin Source File

SOURCE=.\Util.cpp
# End Source File
# End Group
# Begin Group "Header Files"

# PROP Default_Filter "h;hpp;hxx;hm;inl"
# Begin Source File

SOURCE=.\DBFunc.h
# End Source File
# Begin Source File

SOURCE=.\GlobalFunc.h
# End Source File
# Begin Source File

SOURCE=.\PreDef.h
# End Source File
# Begin Source File

SOURCE=.\Resource.h
# End Source File
# Begin Source File

SOURCE=.\RNativeLib.h
# End Source File
# Begin Source File

SOURCE=.\StdAfx.h
# End Source File
# Begin Source File

SOURCE=.\Util.h
# End Source File
# End Group
# Begin Group "Resource Files"

# PROP Default_Filter "ico;cur;bmp;dlg;rc2;rct;bin;rgs;gif;jpg;jpeg;jpe"
# Begin Source File

SOURCE=.\res\RNativeLib.rc2
# End Source File
# End Group
# Begin Group "Common"

# PROP Default_Filter ""
# Begin Group "UWorkProc"

# PROP Default_Filter ""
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
# Begin Group "UDBClient"

# PROP Default_Filter ""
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
# Begin Group "Cryptography"

# PROP Default_Filter ""
# Begin Group "SHA256"

# PROP Default_Filter ""
# Begin Source File

SOURCE=..\Common\Cryptography\SHA256\sha256.cpp
# End Source File
# Begin Source File

SOURCE=..\Common\Cryptography\SHA256\sha256.h
# End Source File
# End Group
# Begin Group "Seed256"

# PROP Default_Filter ""
# Begin Source File

SOURCE=..\Common\Cryptography\SEED256\SEED.tab
# End Source File
# Begin Source File

SOURCE=..\Common\Cryptography\SEED256\SEED256.cpp
# End Source File
# Begin Source File

SOURCE=..\Common\Cryptography\SEED256\SEED256.h
# End Source File
# End Group
# End Group
# Begin Source File

SOURCE=..\Common\MySocket.cpp
# End Source File
# Begin Source File

SOURCE=..\Common\MySocket.h
# End Source File
# End Group
# Begin Group "RNativeAPI"

# PROP Default_Filter ""
# Begin Source File

SOURCE=.\RNativeAPI.cpp
# End Source File
# Begin Source File

SOURCE=.\RNativeAPI.h
# End Source File
# Begin Source File

SOURCE=.\RNativeLib.def
# End Source File
# End Group
# Begin Source File

SOURCE=.\ReadMe.txt
# End Source File
# End Target
# End Project
