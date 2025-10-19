# Microsoft Developer Studio Project File - Name="UNISRes_Tahoma" - Package Owner=<4>
# Microsoft Developer Studio Generated Build File, Format Version 6.00
# ** DO NOT EDIT **

# TARGTYPE "Win32 (x86) Dynamic-Link Library" 0x0102

CFG=UNISRes_Tahoma - Win32 Debug
!MESSAGE This is not a valid makefile. To build this project using NMAKE,
!MESSAGE use the Export Makefile command and run
!MESSAGE 
!MESSAGE NMAKE /f "UNISRes_Tahoma.mak".
!MESSAGE 
!MESSAGE You can specify a configuration when running NMAKE
!MESSAGE by defining the macro CFG on the command line. For example:
!MESSAGE 
!MESSAGE NMAKE /f "UNISRes_Tahoma.mak" CFG="UNISRes_Tahoma - Win32 Debug"
!MESSAGE 
!MESSAGE Possible choices for configuration are:
!MESSAGE 
!MESSAGE "UNISRes_Tahoma - Win32 Release" (based on "Win32 (x86) Dynamic-Link Library")
!MESSAGE "UNISRes_Tahoma - Win32 Debug" (based on "Win32 (x86) Dynamic-Link Library")
!MESSAGE 

# Begin Project
# PROP AllowPerConfigDependencies 0
# PROP Scc_ProjName ""$/Project/UNIS4_사용금지/Source/MakeResource/UNISRes_Tahoma", AIZAAAAA"
# PROP Scc_LocalPath "..\..\..\..\..\..\vss_sw\project\unis\source\makeresource\unisres_tahoma"
CPP=cl.exe
MTL=midl.exe
RSC=rc.exe

!IF  "$(CFG)" == "UNISRes_Tahoma - Win32 Release"

# PROP BASE Use_MFC 0
# PROP BASE Use_Debug_Libraries 0
# PROP BASE Output_Dir "Release"
# PROP BASE Intermediate_Dir "Release"
# PROP BASE Target_Dir ""
# PROP Use_MFC 0
# PROP Use_Debug_Libraries 0
# PROP Output_Dir "Release"
# PROP Intermediate_Dir "Release"
# PROP Ignore_Export_Lib 0
# PROP Target_Dir ""
# ADD BASE CPP /nologo /MT /W3 /GX /O2 /D "WIN32" /D "NDEBUG" /D "_WINDOWS" /D "_MBCS" /D "_USRDLL" /D "UNISRes_Tahoma_EXPORTS" /YX /FD /c
# ADD CPP /nologo /MT /W3 /GX /O2 /D "WIN32" /D "NDEBUG" /D "_WINDOWS" /D "_MBCS" /D "_USRDLL" /D "UNISRes_Tahoma_EXPORTS" /YX /FD /c
# ADD BASE MTL /nologo /D "NDEBUG" /mktyplib203 /win32
# ADD MTL /nologo /D "NDEBUG" /mktyplib203 /win32
# ADD BASE RSC /l 0x412 /d "NDEBUG"
# ADD RSC /l 0x412 /d "NDEBUG"
BSC32=bscmake.exe
# ADD BASE BSC32 /nologo
# ADD BSC32 /nologo
LINK32=link.exe
# ADD BASE LINK32 kernel32.lib user32.lib gdi32.lib winspool.lib comdlg32.lib advapi32.lib shell32.lib ole32.lib oleaut32.lib uuid.lib odbc32.lib odbccp32.lib /nologo /dll /machine:I386
# ADD LINK32 kernel32.lib user32.lib gdi32.lib winspool.lib comdlg32.lib advapi32.lib shell32.lib ole32.lib oleaut32.lib uuid.lib odbc32.lib odbccp32.lib /nologo /dll /machine:I386 /out:"../../../Bin/UNISRes_Tahoma.dll" /NOENTRY
# SUBTRACT LINK32 /pdb:none

!ELSEIF  "$(CFG)" == "UNISRes_Tahoma - Win32 Debug"

# PROP BASE Use_MFC 0
# PROP BASE Use_Debug_Libraries 1
# PROP BASE Output_Dir "Debug"
# PROP BASE Intermediate_Dir "Debug"
# PROP BASE Target_Dir ""
# PROP Use_MFC 0
# PROP Use_Debug_Libraries 1
# PROP Output_Dir "Debug"
# PROP Intermediate_Dir "Debug"
# PROP Ignore_Export_Lib 0
# PROP Target_Dir ""
# ADD BASE CPP /nologo /MTd /W3 /Gm /GX /ZI /Od /D "WIN32" /D "_DEBUG" /D "_WINDOWS" /D "_MBCS" /D "_USRDLL" /D "UNISRes_Tahoma_EXPORTS" /YX /FD /GZ /c
# ADD CPP /nologo /MTd /W3 /Gm /GX /ZI /Od /D "WIN32" /D "_DEBUG" /D "_WINDOWS" /D "_MBCS" /D "_USRDLL" /D "UNISRes_Tahoma_EXPORTS" /YX /FD /GZ /c
# ADD BASE MTL /nologo /D "_DEBUG" /mktyplib203 /win32
# ADD MTL /nologo /D "_DEBUG" /mktyplib203 /win32
# ADD BASE RSC /l 0x412 /d "_DEBUG"
# ADD RSC /l 0x412 /d "_DEBUG"
BSC32=bscmake.exe
# ADD BASE BSC32 /nologo
# ADD BSC32 /nologo
LINK32=link.exe
# ADD BASE LINK32 kernel32.lib user32.lib gdi32.lib winspool.lib comdlg32.lib advapi32.lib shell32.lib ole32.lib oleaut32.lib uuid.lib odbc32.lib odbccp32.lib /nologo /dll /debug /machine:I386 /pdbtype:sept
# ADD LINK32 kernel32.lib user32.lib gdi32.lib winspool.lib comdlg32.lib advapi32.lib shell32.lib ole32.lib oleaut32.lib uuid.lib odbc32.lib odbccp32.lib /nologo /dll /debug /machine:I386 /out:"../../Debug/Skin/UNISRes_Tahoma.dll" /pdbtype:sept /NOENTRY
# SUBTRACT LINK32 /pdb:none

!ENDIF 

# Begin Target

# Name "UNISRes_Tahoma - Win32 Release"
# Name "UNISRes_Tahoma - Win32 Debug"
# Begin Group "Source Files"

# PROP Default_Filter "cpp;c;cxx;rc;def;r;odl;idl;hpj;bat"
# Begin Source File

SOURCE=.\AceAccess.rc
# End Source File
# End Group
# Begin Group "Header Files"

# PROP Default_Filter "h;hpp;hxx;hm;inl"
# Begin Source File

SOURCE=.\Resource.h
# End Source File
# End Group
# Begin Group "Resource Files"

# PROP Default_Filter "ico;cur;bmp;dlg;rc2;rct;bin;rgs;gif;jpg;jpeg;jpe"
# Begin Source File

SOURCE=.\res\AceAccess.ico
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

SOURCE=.\res\cctv.ico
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

SOURCE=.\res\icon_police.ico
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

SOURCE=.\RES\Skin\icon_warning.ico
# End Source File
# Begin Source File

SOURCE=.\res\idr_came.ico
# End Source File
# Begin Source File

SOURCE=.\res\idr_main.ico
# End Source File
# Begin Source File

SOURCE=.\res\No3_32x32x256.ico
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

SOURCE=.\RES\Skin\skin_adjust_back.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_adjust_place01.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_adjust_place02.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_adjust_sliderbar.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_adjust_sliderbutton.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_back.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_btnadjust_down.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_btnadjust_focus.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_btnadjust_normal.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_btnback_down.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_btnback_focus.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_btnback_normal.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_btncancel_down.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_btncancel_focus.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_btncancel_normal.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_btndone_down.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_btndone_focus.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_btndone_normal.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_btnfinish_down.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_btnfinish_focus.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_btnfinish_normal.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_btnnext_down.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_btnnext_focus.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_btnnext_normal.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_btnsekfinger01_disable.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_btnsekfinger01_focus.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_btnsekfinger01_normal.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_btnsekfinger01_push.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_btnsekfinger02_disable.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_btnsekfinger02_focus.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_btnsekfinger02_normal.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_btnsekfinger02_push.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_btnsekfinger03_disable.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_btnsekfinger03_focus.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_btnsekfinger03_normal.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_btnsekfinger03_push.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_btnsekfinger04_disable.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_btnsekfinger04_focus.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_btnsekfinger04_normal.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_btnsekfinger04_push.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_btnsekfinger05_disable.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_btnsekfinger05_focus.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_btnsekfinger05_normal.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_btnsekfinger05_push.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_btnsekfinger06_disable.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_btnsekfinger06_focus.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_btnsekfinger06_normal.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_btnsekfinger06_push.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_btnsekfinger07_disable.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_btnsekfinger07_focus.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_btnsekfinger07_normal.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_btnsekfinger07_push.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_btnsekfinger08_disable.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_btnsekfinger08_focus.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_btnsekfinger08_normal.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_btnsekfinger08_push.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_btnsekfinger09_disable.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_btnsekfinger09_focus.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_btnsekfinger09_normal.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_btnsekfinger09_push.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_btnsekfinger10_disable.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_btnsekfinger10_focus.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_btnsekfinger10_normal.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_btnsekfinger10_push.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_EnrollFinger.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_Final.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_login.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_login_hand01.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_login_hand02.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_login_title.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_loginadjust_down.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_loginadjust_focus.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_loginadjust_nomal.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_logincancel_down.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_logincancel_focus.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_logincancel_normal.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_SelFinger.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_SelFinger_msg2.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_skip_down.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_skip_focus.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_skip_normal.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_step02_content03.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_step02_create.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_step02_fail.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_step02_hand01.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_step02_hand02.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_step02_hold.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_step02_icon_create.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_step02_icon_fail1.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_step02_icon_fail2.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_step02_place.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_step02_placeagain.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_step02_rehand01.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_step02_rehand02.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_step02_remove.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_step03_dot_normal.bmp
# End Source File
# Begin Source File

SOURCE=.\RES\Skin\skin_welcome.bmp
# End Source File
# Begin Source File

SOURCE=.\res\tnl_came.ico
# End Source File
# Begin Source File

SOURCE=.\res\tnl_noca.ico
# End Source File
# Begin Source File

SOURCE=.\res\video.ico
# End Source File
# Begin Source File

SOURCE=".\res\로그인 열쇠.bmp"
# End Source File
# Begin Source File

SOURCE=".\CCTVRes\전체녹화영상_화면.bmp"
# End Source File
# End Group
# Begin Source File

SOURCE=.\res\CARD_1.wav
# End Source File
# Begin Source File

SOURCE=.\res\CARD_2.wav
# End Source File
# Begin Source File

SOURCE=.\res\VrdCert_eng.exe.manifest
# End Source File
# End Target
# End Project
