# Microsoft Developer Studio Project File - Name="TerminalFinder" - Package Owner=<4>
# Microsoft Developer Studio Generated Build File, Format Version 6.00
# ** DO NOT EDIT **

# TARGTYPE "Win32 (x86) Application" 0x0101

CFG=TerminalFinder - Win32 Debug
!MESSAGE This is not a valid makefile. To build this project using NMAKE,
!MESSAGE use the Export Makefile command and run
!MESSAGE 
!MESSAGE NMAKE /f "TerminalFinder.mak".
!MESSAGE 
!MESSAGE You can specify a configuration when running NMAKE
!MESSAGE by defining the macro CFG on the command line. For example:
!MESSAGE 
!MESSAGE NMAKE /f "TerminalFinder.mak" CFG="TerminalFinder - Win32 Debug"
!MESSAGE 
!MESSAGE Possible choices for configuration are:
!MESSAGE 
!MESSAGE "TerminalFinder - Win32 Release" (based on "Win32 (x86) Application")
!MESSAGE "TerminalFinder - Win32 Debug" (based on "Win32 (x86) Application")
!MESSAGE 

# Begin Project
# PROP AllowPerConfigDependencies 0
# PROP Scc_ProjName ""$/Project/Tools/TerminalFinder", YGEBAAAA"
# PROP Scc_LocalPath "."
CPP=cl.exe
MTL=midl.exe
RSC=rc.exe

!IF  "$(CFG)" == "TerminalFinder - Win32 Release"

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
# ADD CPP /nologo /MT /W3 /GX /O2 /D "WIN32" /D "NDEBUG" /D "_WINDOWS" /D "_MBCS" /FR /FD /c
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
# ADD LINK32 ws2_32.lib /nologo /subsystem:windows /machine:I386

!ELSEIF  "$(CFG)" == "TerminalFinder - Win32 Debug"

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
# ADD CPP /nologo /MDd /W3 /Gm /GX /ZI /Od /D "WIN32" /D "_DEBUG" /D "_WINDOWS" /D "_AFXDLL" /D "_MBCS" /FR /FD /GZ /c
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
# ADD LINK32 ws2_32.lib /nologo /subsystem:windows /debug /machine:I386 /pdbtype:sept

!ENDIF 

# Begin Target

# Name "TerminalFinder - Win32 Release"
# Name "TerminalFinder - Win32 Debug"
# Begin Group "Source Files"

# PROP Default_Filter "cpp;c;cxx;rc;def;r;odl;idl;hpj;bat"
# Begin Source File

SOURCE=.\ListCtrlEx.cpp
# End Source File
# Begin Source File

SOURCE=.\SEED.tab
# End Source File
# Begin Source File

SOURCE=.\SEED256.cpp
# End Source File
# Begin Source File

SOURCE=.\StdAfx.cpp
# ADD CPP /Yc"stdafx.h"
# End Source File
# Begin Source File

SOURCE=.\TerminalFinder.cpp
# End Source File
# Begin Source File

SOURCE=.\TerminalFinder.rc
# End Source File
# Begin Source File

SOURCE=.\TerminalFinderDlg.cpp
# End Source File
# Begin Source File

SOURCE=.\UDPSock.cpp
# End Source File
# End Group
# Begin Group "Header Files"

# PROP Default_Filter "h;hpp;hxx;hm;inl"
# Begin Source File

SOURCE=.\ListCtrlEx.h
# End Source File
# Begin Source File

SOURCE=.\Resource.h
# End Source File
# Begin Source File

SOURCE=.\SEED256.h
# End Source File
# Begin Source File

SOURCE=.\StdAfx.h
# End Source File
# Begin Source File

SOURCE=.\TerminalFinder.h
# End Source File
# Begin Source File

SOURCE=.\TerminalFinderDlg.h
# End Source File
# Begin Source File

SOURCE=.\UDPSock.h
# End Source File
# End Group
# Begin Group "Resource Files"

# PROP Default_Filter "ico;cur;bmp;dlg;rc2;rct;bin;rgs;gif;jpg;jpeg;jpe"
# Begin Source File

SOURCE=..\..\..\UNIS\Source\AceAccess\res\AceAccess.ico
# End Source File
# Begin Source File

SOURCE=..\..\..\UNIS\Source\AceAccess\res\ADT_16.ico
# End Source File
# Begin Source File

SOURCE=..\..\..\UNIS\Source\AceAccess\res\ADT_32.ico
# End Source File
# Begin Source File

SOURCE=..\..\..\UNIS\Source\AceAccess\res\icon_check.ico
# End Source File
# Begin Source File

SOURCE=..\..\..\UNIS\Source\AceAccess\res\icon_close.ico
# End Source File
# Begin Source File

SOURCE=..\..\..\UNIS\Source\AceAccess\res\icon_con.ico
# End Source File
# Begin Source File

SOURCE=..\..\..\UNIS\Source\AceAccess\res\icon_cover.ico
# End Source File
# Begin Source File

SOURCE=..\..\..\UNIS\Source\AceAccess\res\icon_crisis.ico
# End Source File
# Begin Source File

SOURCE=..\..\..\UNIS\Source\AceAccess\res\icon_dis.ico
# End Source File
# Begin Source File

SOURCE=..\..\..\UNIS\Source\AceAccess\res\icon_doorpick.ico
# End Source File
# Begin Source File

SOURCE=..\..\..\UNIS\Source\AceAccess\res\icon_fire.ico
# End Source File
# Begin Source File

SOURCE=..\..\..\UNIS\Source\AceAccess\res\icon_lockerror.ico
# End Source File
# Begin Source File

SOURCE=..\..\..\UNIS\Source\AceAccess\res\icon_logon.ico
# End Source File
# Begin Source File

SOURCE=..\..\..\UNIS\Source\AceAccess\res\icon_notclose.ico
# End Source File
# Begin Source File

SOURCE=..\..\..\UNIS\Source\AceAccess\res\icon_open.ico
# End Source File
# Begin Source File

SOURCE=..\..\..\UNIS\Source\AceAccess\res\icon_panic.ico
# End Source File
# Begin Source File

SOURCE=..\..\..\UNIS\Source\AceAccess\res\icon_shutdown.ico
# End Source File
# Begin Source File

SOURCE=..\..\..\UNIS\Source\AceAccess\res\icon_tlock.ico
# End Source File
# Begin Source File

SOURCE=..\..\..\UNIS\Source\AceAccess\res\icon_unlock.ico
# End Source File
# Begin Source File

SOURCE=..\..\..\UNIS\Source\AceAccess\res\idr_came.ico
# End Source File
# Begin Source File

SOURCE=..\..\..\UNIS\Source\AceAccess\res\idr_main.ico
# End Source File
# Begin Source File

SOURCE=.\res\TerminalFinder.ico
# End Source File
# Begin Source File

SOURCE=.\res\TerminalFinder.rc2
# End Source File
# Begin Source File

SOURCE=..\..\..\UNIS\Source\AceAccess\res\tnl_noca.ico
# End Source File
# End Group
# Begin Source File

SOURCE=.\ReadMe.txt
# End Source File
# Begin Source File

SOURCE=.\res\VrdCert_eng.exe.manifest
# End Source File
# Begin Source File

SOURCE=..\..\..\UNIS\Source\AceAccess\res\VrdCert_eng.exe.manifest
# End Source File
# End Target
# End Project
