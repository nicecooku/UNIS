; CLW file contains information for the MFC ClassWizard

[General Info]
Version=1
LastClass=CMainFrame
LastTemplate=CDialog
NewFileInclude1=#include "stdafx.h"
NewFileInclude2=#include "udbserver.h"
LastPage=0

ClassCount=6
Class1=CClientSocket
Class2=CListenSocket
Class3=CMainFrame
Class4=CUDBServerApp
Class5=CUDBServerDoc
Class6=CUDBServerView

ResourceCount=0

[CLS:CClientSocket]
Type=0
BaseClass=CSocket
HeaderFile=ClientSocket.h
ImplementationFile=ClientSocket.cpp
LastObject=CClientSocket

[CLS:CListenSocket]
Type=0
BaseClass=CSocket
HeaderFile=ListenSocket.h
ImplementationFile=ListenSocket.cpp
LastObject=CListenSocket
Filter=N
VirtualFilter=uq

[CLS:CMainFrame]
Type=0
BaseClass=CFrameWnd
HeaderFile=MainFrm.h
ImplementationFile=MainFrm.cpp
LastObject=CMainFrame
Filter=T
VirtualFilter=fWC

[CLS:CUDBServerApp]
Type=0
BaseClass=CWinApp
HeaderFile=UDBServer.h
ImplementationFile=UDBServer.cpp

[CLS:CUDBServerDoc]
Type=0
BaseClass=CDocument
HeaderFile=UDBServerDoc.h
ImplementationFile=UDBServerDoc.cpp

[CLS:CUDBServerView]
Type=0
BaseClass=CView
HeaderFile=UDBServerView.h
ImplementationFile=UDBServerView.cpp

