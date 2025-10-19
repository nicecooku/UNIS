// SetTab7.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "SetTab7.h"

#include <AfxInet.h>

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CSetTab7 dialog


CSetTab7::CSetTab7(CWnd* pParent /*=NULL*/)
	: CDialog(CSetTab7::IDD, pParent)
{
	//{{AFX_DATA_INIT(CSetTab7)
		// NOTE: the ClassWizard will add member initialization here
	//}}AFX_DATA_INIT

	pVoipdata_Department_List = NULL;
	m_nNowNode = 0;
	m_treeCtrl1.m_bTarget = FALSE;
	m_treeCtrl2.m_bTarget = TRUE;
}


void CSetTab7::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CSetTab7)
	DDX_Control(pDX, IDC_TREE2, m_treeCtrl2);
	DDX_Control(pDX, IDC_TREE1, m_treeCtrl1);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CSetTab7, CDialog)
	//{{AFX_MSG_MAP(CSetTab7)
	ON_WM_DESTROY()
	ON_WM_CTLCOLOR()
	ON_BN_CLICKED(IDC_BTN_ADD1, OnBtnAdd1)
	ON_BN_CLICKED(IDC_BTN_ADD2, OnBtnAdd2)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CSetTab7 message handlers

BOOL CSetTab7::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	// TODO: Add extra initialization here
	
	INIT_DATA();

	RefreshControl();
	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CSetTab7::INIT_DATA()
{
	m_treeCtrl1.RegisterCtrl();
	m_treeCtrl2.RegisterCtrl();

	m_cImageList.Create(16, 16, 0, 1, 0);
	CBitmap bmpImage;
	for(UINT nBitmapId = IDB_CLOSEFOLDER, nIndex = 0; nBitmapId <= IDB_OPENFOLDER; nBitmapId++, nIndex++)
	{
		bmpImage.LoadBitmap(nBitmapId);
		m_cImageList.Add(&bmpImage, (COLORREF)NULL);
		bmpImage.DeleteObject();
	}

	m_treeCtrl2.SetImageList(&m_cImageList, TVSIL_NORMAL);
}

void CSetTab7::OnRdDepartment() 
{
	// TODO: Add your control notification handler code here

//	GetDlgItem(IDC_BUTTON3)->EnableWindow(TRUE);
//	Visualble(FALSE);
	m_treeCtrl1.DeleteAllItems();
	CString str;
	BYTE retVal;
	char code[MAX_CODE_SIZE + 1], name[SIZE_DEPTNAME + 1];
	long codeLen, nameLen;

	retVal = theApp.udb.dbFetchRead("cPost", 2, "",
		"c_code", COL_VCHAR, code, sizeof code, &codeLen,
		"c_name", COL_VCHAR, name, sizeof name, &nameLen);

	while(retVal == RSP_OK)
	{
		retVal = theApp.udb.dbFetchGet();
		if(retVal == RSP_OK)
		{
			str.Format("%04s : %s", code,  name);
			if(strcmp(code , "****") == 0)
			{
				continue;
			}
 			m_treeCtrl1.AddItem(TVI_ROOT, str, NULL, 0, 0, 0);			
		}
	}
	theApp.udb.dbFetchEnd();
}

void CSetTab7::OnBtnSaveTree() 
{
	// TODO: Add your control notification handler code here
	FreeVoipData();

	m_nNowNode = -1;
	m_nMaxDepth = 0;;

	int nTotalNode = m_treeCtrl2.GetCount();

	if(nTotalNode > 0)
	{
		pVoipdata_Department_List = new VOIPDATA_DEPARTMENT_LIST;
		memset(pVoipdata_Department_List, 0x00, sizeof(VOIPDATA_DEPARTMENT_LIST));
		pVoipdata_Department_List->header.version[0] = 1;
		pVoipdata_Department_List->header.version[1] = 0;
		
		pVoipdata_Department_List->node_num = nTotalNode;
		pVoipdata_Department_List->node = new VOIPDATA_DEPARTMENT_NODE[nTotalNode];

		HTREEITEM hItem = m_treeCtrl2.GetChildItem(TVI_ROOT);

		SaveTree(hItem, 0, TRUE);

		pVoipdata_Department_List->header.size = pVoipdata_Department_List->node_num * sizeof(VOIPDATA_DEPARTMENT_NODE);
		pVoipdata_Department_List->dept = m_nMaxDepth;
	}
}


int CSetTab7::SaveTree(HTREEITEM &hItem, int indent, BOOL bSaveStruct)
{
	CString strTemp, strHead;
	const int nTabSize = 1;
	int nIndent = indent;

	m_nNowNode++;

	for(int i = 0; i < nIndent; ++i)	
		strHead += "*";
	
	HTREEITEM child = m_treeCtrl2.GetChildItem(hItem);
	if(child == NULL)
	{
		strHead += "-";
	}
	else
	{
		strHead += "+";
	}
	strTemp = m_treeCtrl2.GetItemText(hItem);


	//부모 노드명 저장
	CString strParentDeptCode;
	HTREEITEM hParent = m_treeCtrl2.GetParentItem(hItem);	
	if(hParent)
	{
		CString sParentName = m_treeCtrl2.GetItemText(hParent);
		int nIdx = sParentName.Find(":");
		strParentDeptCode = sParentName.Left(nIdx - 1);		
		strcpy(m_sParentName, sParentName.Mid(nIdx + 2));	
	}
	else
	{
		strParentDeptCode = "";
		strcpy(m_sParentName, "");
	}

	CString strDeptCode;
	int nFind = strTemp.Find(":");
	strDeptCode = strTemp.Left(nFind - 1);
	strcpy(m_sNodeName, strTemp.Mid(nFind + 2));
	strTemp = strHead + strTemp + "\r\n";	
	int nIdx = strTemp.ReverseFind('*');

	if(nIdx < 0)
	{
		m_nDepth = 0;
	}
	else
	{
		m_nDepth = nIdx + 1;

		if(m_nMaxDepth < nIdx + 1)
		{
			m_nMaxDepth = nIdx + 1;
		}
	}

	if(bSaveStruct)
	{
		//현재 노드명 저장
		memset(pVoipdata_Department_List->node[m_nNowNode].reserved1, 0x00, sizeof(pVoipdata_Department_List->node[m_nNowNode].reserved1));
		memset(pVoipdata_Department_List->node[m_nNowNode].reserved2, 0x00, sizeof(pVoipdata_Department_List->node[m_nNowNode].reserved2));
		memset(pVoipdata_Department_List->node[m_nNowNode].name, 0x00, sizeof(pVoipdata_Department_List->node[m_nNowNode].parent_name));
		strcpy(pVoipdata_Department_List->node[m_nNowNode].name, m_sNodeName);
		memset(pVoipdata_Department_List->node[m_nNowNode].parent_name, 0x00, sizeof(pVoipdata_Department_List->node[m_nNowNode].parent_name));
		strcpy(pVoipdata_Department_List->node[m_nNowNode].parent_name, m_sParentName);
		pVoipdata_Department_List->node[m_nNowNode].level = m_nDepth;
		//deptcode
		char deptcode[SIZE_DEPTNAME + 1] = {0,};			strcpy(deptcode, strDeptCode);
		char parent_deptcode[SIZE_DEPTNAME + 1] = {0,};		strcpy(parent_deptcode, strParentDeptCode);

		memcpy(&pVoipdata_Department_List->node[m_nNowNode].deptcode, &deptcode, SIZE_CODE4);
		memcpy(&pVoipdata_Department_List->node[m_nNowNode].parent_deptcode, &parent_deptcode, SIZE_CODE4);
	}
	
	if(child)
	{
		SaveTree(child, nIndent+nTabSize, bSaveStruct);		
	}
	HTREEITEM next = m_treeCtrl2.GetNextSiblingItem(hItem);

	if(next)
	{
		SaveTree(next, nIndent, bSaveStruct);			
	}
	return 0;
}

void CSetTab7::FreeVoipData()
{
	if(pVoipdata_Department_List != NULL)
	{
		if(pVoipdata_Department_List->node_num > 0)
		{
			delete [] pVoipdata_Department_List->node;
			pVoipdata_Department_List->node = NULL;			
		}
		delete pVoipdata_Department_List;
		pVoipdata_Department_List = NULL;
	}
}

HTREEITEM CSetTab7::FindTreeItem(HTREEITEM hItem, CString text)
{
	HTREEITEM hitemFind, hItemChile, hItemSibling;
	hitemFind = hItemChile = hItemSibling = NULL;	
	
	if ( m_treeCtrl2.GetItemText(hItem) == text )
	{
		hitemFind = hItem;
	}
	else 
	{
		// 자식 노드를 찾는다.
		hItemChile = m_treeCtrl2.GetChildItem( hItem );
		if ( hItemChile )
		{
			hitemFind = FindTreeItem( hItemChile, text );
			
		}
		
		// 형제노드를 찾는다.
		hItemSibling = m_treeCtrl2.GetNextSiblingItem( hItem );
		if ( hitemFind==NULL && hItemSibling )
		{
			hitemFind = FindTreeItem( hItemSibling, text );
		}
	}
    
	return hitemFind;

	/*
	CString str;
	if(item == NULL)
		return NULL;
	HTREEITEM hParent;
	str = m_treeCtrl2.GetItemText(item);
	if(str == text)
	{
		return item;
	}

	hParent = item;
	item = m_treeCtrl2.GetChildItem(item);
	do
	{
		HTREEITEM hFind;
		if( (hFind = FindTreeItem(item, text)) != NULL )
		{
			return hFind;
		}
	}while( (item = m_treeCtrl2.GetNextSiblingItem(hParent)) != NULL );
	
	return NULL;
	*/
}

void CSetTab7::OnDestroy() 
{
	CDialog::OnDestroy();
	
	// TODO: Add your message handler code here
	FreeVoipData();
}

void CSetTab7::GetExtraData(BYTE *pExtraData, int nExtraLen, BYTE nCmd)
{
	int idx = 0;
	if(nCmd == 0x00)	//Configuration
	{
		/*
		FILE *pFile;
		long lSize;
		size_t result;
		CString str;
		str.Format("%s%s", theApp.m_szProgramDir , INIPATH);
		pFile = fopen(str, "rb");
		if(pFile != NULL)
		{
			fseek(pFile, 0, SEEK_END);
			lSize = ftell(pFile);
			rewind(pFile);
			result = fread((void *)pExtraData, 1, lSize, pFile);
			if(result == lSize)
			{
				fclose(pFile);
			}
		}
*/
// 		CString str;
// 		long lSize = nExtraLen;
// 		str.Format("%s%s", theApp.m_szProgramDir, INIPATH);
// 		FILE *fp = fopen(str, "wb");
// 		if(fp != NULL)
// 		{
// 			fwrite(pExtraData, lSize, 1, fp);
// 			fclose(fp);
// 			ReadINI(theApp.m_szProgramDir);
// 		}

		memcpy(&m_voip_proxyinfo, pExtraData, nExtraLen);	

		GetDlgItem(IDC_ED_IP1)->SetWindowText(m_voip_proxyinfo.proxy_addr);
		GetDlgItem(IDC_ED_USERNAME1)->SetWindowText(m_voip_proxyinfo.account_id);
		GetDlgItem(IDC_ED_PASSWORD1)->SetWindowText(m_voip_proxyinfo.account_pw);
 	}
	else
	{
		//7000향으로인해 임시로 사용 안함.
// 		HTREEITEM hNow;
// 		m_treeCtrl2.DeleteAllItems();
// 		FreeVoipData();
// 		pVoipdata_Department_List = new VOIPDATA_DEPARTMENT_LIST;
// 		memcpy(&pVoipdata_Department_List->header.version, &pExtraData[idx], sizeof(pVoipdata_Department_List->header.version));	idx += sizeof(pVoipdata_Department_List->header.version);
// 		memcpy(&pVoipdata_Department_List->header.size, &pExtraData[idx], sizeof(pVoipdata_Department_List->header.size));			idx += sizeof(pVoipdata_Department_List->header.size);
// 		memcpy(&pVoipdata_Department_List->dept, &pExtraData[idx], sizeof(pVoipdata_Department_List->dept));						idx += sizeof(pVoipdata_Department_List->dept);
// 		memcpy(&pVoipdata_Department_List->node_num, &pExtraData[idx], sizeof(pVoipdata_Department_List->node_num));				idx += sizeof(pVoipdata_Department_List->node_num);
// 		memcpy(&pVoipdata_Department_List->reserved3, &pExtraData[idx], sizeof(pVoipdata_Department_List->reserved3));				idx += sizeof(pVoipdata_Department_List->reserved3);
// 		pVoipdata_Department_List->node = new VOIPDATA_DEPARTMENT_NODE[pVoipdata_Department_List->node_num];
// 
// 		for(int i = 0; i < pVoipdata_Department_List->node_num; i++)
// 		{
// 			memcpy(&pVoipdata_Department_List->node[i].level, &pExtraData[idx], sizeof(pVoipdata_Department_List->node[i].level));				idx += sizeof(pVoipdata_Department_List->node[i].level);
// 			memcpy(&pVoipdata_Department_List->node[i].reserved1, &pExtraData[idx], sizeof(pVoipdata_Department_List->node[i].reserved1));		idx += sizeof(pVoipdata_Department_List->node[i].reserved1);
// 			memcpy(&pVoipdata_Department_List->node[i].parent_name, &pExtraData[idx], sizeof(pVoipdata_Department_List->node[i].parent_name));	idx += sizeof(pVoipdata_Department_List->node[i].parent_name);
// 			memcpy(&pVoipdata_Department_List->node[i].name, &pExtraData[idx], sizeof(pVoipdata_Department_List->node[i].name));				idx += sizeof(pVoipdata_Department_List->node[i].name);
// 			memcpy(&pVoipdata_Department_List->node[i].deptcode, &pExtraData[idx], sizeof(pVoipdata_Department_List->node[i].deptcode)),		idx += sizeof(pVoipdata_Department_List->node[i].deptcode);
// 			memcpy(&pVoipdata_Department_List->node[i].parent_deptcode, &pExtraData[idx], sizeof(pVoipdata_Department_List->node[i].parent_deptcode)), idx += sizeof(pVoipdata_Department_List->node[i].parent_deptcode);
// 			memcpy(&pVoipdata_Department_List->node[i].reserved2, &pExtraData[idx], sizeof(pVoipdata_Department_List->node[i].reserved2));		idx += sizeof(pVoipdata_Department_List->node[i].reserved2);
// 
// 			CString sParentNodeName;
// 			CString sNodeName;
// 			sNodeName.Format("%c%c%c%c : %s", pVoipdata_Department_List->node[i].deptcode[0],
// 											  pVoipdata_Department_List->node[i].deptcode[1],
// 											  pVoipdata_Department_List->node[i].deptcode[2],
// 											  pVoipdata_Department_List->node[i].deptcode[3], 
// 											  pVoipdata_Department_List->node[i].name);
// 			if(pVoipdata_Department_List->node[i].level == 0)
// 			{					
// 				m_treeCtrl2.AddItem(TVI_ROOT, sNodeName, NULL, 0, 0, 0);
// 				//m_treeCtrl2.AddItem(TVI_ROOT, pVoipdata_Department_List->node[i].name, NULL, 0, 0, 0);
// 			}
// 			else
// 			{
// 				HTREEITEM hParent = m_treeCtrl2.GetRootItem();
// 				sParentNodeName.Format("%4s : %s", pVoipdata_Department_List->node[i].parent_deptcode, pVoipdata_Department_List->node[i].parent_name);
// 				hParent = FindTreeItem(hParent, sParentNodeName);
// 				//hParent = FindTreeItem(hParent, pVoipdata_Department_List->node[i].parent_name);
// 				hNow = m_treeCtrl2.AddItem(hParent, sNodeName, TVI_LAST, 0, 0, 0);
// 				//hNow = m_treeCtrl2.AddItem(hParent, pVoipdata_Department_List->node[i].name, TVI_LAST, 0, 0, 0);
// 				m_treeCtrl2.Expand(hParent, TVE_EXPAND);
// 			}
// 		}
// 
// 		m_treeCtrl2.Invalidate();
 	}
}

void CSetTab7::WriteINI(CString sPath)
{
	CString sIP, sUserName, sPassword;

	//[proxy_1]
	GetDlgItem(IDC_ED_IP1)->GetWindowText(sIP);
	GetDlgItem(IDC_ED_USERNAME1)->GetWindowText(sUserName);	
	GetDlgItem(IDC_ED_PASSWORD1)->GetWindowText(sPassword);

	WritePrivateProfileString("proxy_0", "reg_proxy1", sIP, sPath + INIPATH);
	WritePrivateProfileString("proxy_0", "username1", sUserName, sPath + INIPATH); 
	WritePrivateProfileString("proxy_0", "passwd1", sPassword, sPath + INIPATH); 
	

	
/*
	//[sip]
	WritePrivateProfileString("sip", "media_encryption", "none", sPath + INIPATH);
	WritePrivateProfileString("sip", "default_proxy", "0", sPath + INIPATH);
	WritePrivateProfileString("sip", "guess_hostname", "1", sPath + INIPATH);
	WritePrivateProfileString("sip", "contact", "\"jinyouc\" <sip:jinyouc@192.168.0.57>", sPath + INIPATH);
	WritePrivateProfileString("sip", "inc_timeout", "30", sPath + INIPATH);
	WritePrivateProfileString("sip", "use_info", "0", sPath + INIPATH);
	WritePrivateProfileString("sip", "use_rfc2833", "0", sPath + INIPATH);
	WritePrivateProfileString("sip", "use_ipv6", "0", sPath + INIPATH);
	WritePrivateProfileString("sip", "register_only_when_network_is_up", "1", sPath + INIPATH);

	//[net]
	WritePrivateProfileString("net", "download_bw", "0", sPath + INIPATH);
	WritePrivateProfileString("net", "upload_bw", "0", sPath + INIPATH);
	WritePrivateProfileString("net", "firewall_policy", "0", sPath + INIPATH);
	WritePrivateProfileString("net", "mtu", "0", sPath + INIPATH);
	WritePrivateProfileString("net", "adaptive_rate_control", "1", sPath + INIPATH);

	//[rtp]
	WritePrivateProfileString("rtp", "audio_rtp_port", "7078", sPath + INIPATH);
	WritePrivateProfileString("rtp", "video_rtp_port", "9078", sPath + INIPATH);
	WritePrivateProfileString("rtp", "audio_jitt_comp", "60", sPath + INIPATH);
	WritePrivateProfileString("rtp", "video_jitt_comp", "60", sPath + INIPATH);
	WritePrivateProfileString("rtp", "nortp_timeout", "30", sPath + INIPATH);

	//[sound]
	WritePrivateProfileString("sound", "remote_ring", "/usr/local/arm/share/sounds/linphone/ringback.wav", sPath + INIPATH);
	WritePrivateProfileString("sound", "playback_dev_id", "ALSA: default device", sPath + INIPATH);
	WritePrivateProfileString("sound", "ringer_dev_id", "ALSA: default device", sPath + INIPATH);
	WritePrivateProfileString("sound", "capture_dev_id", "ALSA: default device", sPath + INIPATH);
	WritePrivateProfileString("sound", "echocancellation", "1", sPath + INIPATH);
	WritePrivateProfileString("sound", "ec_delay", "0", sPath + INIPATH);
	WritePrivateProfileString("sound", "ec_tail_len", "60", sPath + INIPATH);
	WritePrivateProfileString("sound", "ec_frame_size", "128", sPath + INIPATH);
	WritePrivateProfileString("sound", "mic_gain", "1.0", sPath + INIPATH);

	//[video]
	WritePrivateProfileString("video", "size", "cif", sPath + INIPATH);
	WritePrivateProfileString("video", "display", "0", sPath + INIPATH);
	WritePrivateProfileString("video", "capture", "0", sPath + INIPATH);
	WritePrivateProfileString("video", "show_local", "0", sPath + INIPATH);
	WritePrivateProfileString("video", "self_view", "0", sPath + INIPATH);

	//[audio_codec_0]
	WritePrivateProfileString("audio_codec_0", "mime", "speex", sPath + INIPATH);
	WritePrivateProfileString("audio_codec_0", "rate", "32000", sPath + INIPATH);
	WritePrivateProfileString("audio_codec_0", "enabled", "0", sPath + INIPATH);

	//[audio_codec_1]
	WritePrivateProfileString("audio_codec_1", "mime", "speex", sPath + INIPATH);
	WritePrivateProfileString("audio_codec_1", "rate", "16000", sPath + INIPATH);
	WritePrivateProfileString("audio_codec_1", "enabled", "0", sPath + INIPATH);

	//[audio_codec_2]
	WritePrivateProfileString("audio_codec_2", "mime", "speex", sPath + INIPATH);
	WritePrivateProfileString("audio_codec_2", "rate", "8000", sPath + INIPATH);
	WritePrivateProfileString("audio_codec_2", "enabled", "0", sPath + INIPATH);

	//[audio_codec_3]
	WritePrivateProfileString("audio_codec_3", "mime", "PCMU", sPath + INIPATH);
	WritePrivateProfileString("audio_codec_3", "rate", "8000", sPath + INIPATH);
	WritePrivateProfileString("audio_codec_3", "enabled", "1", sPath + INIPATH);

	//[audio_codec_4]
	WritePrivateProfileString("audio_codec_4", "mime", "PCMA", sPath + INIPATH);
	WritePrivateProfileString("audio_codec_4", "rate", "8000", sPath + INIPATH);
	WritePrivateProfileString("audio_codec_4", "enabled", "0", sPath + INIPATH);

	//[audio_codec_5]
	WritePrivateProfileString("audio_codec_5", "mime", "L16", sPath + INIPATH);
	WritePrivateProfileString("audio_codec_5", "rate", "44100", sPath + INIPATH);
	WritePrivateProfileString("audio_codec_5", "enabled", "0", sPath + INIPATH);

	//[audio_codec_6]
	WritePrivateProfileString("audio_codec_6", "mime", "L16", sPath + INIPATH);
	WritePrivateProfileString("audio_codec_6", "rate", "44100", sPath + INIPATH);
	WritePrivateProfileString("audio_codec_6", "enabled", "0", sPath + INIPATH);

	//[audio_codec_7]
	WritePrivateProfileString("audio_codec_7", "mime", "G722", sPath + INIPATH);
	WritePrivateProfileString("audio_codec_7", "rate", "8000", sPath + INIPATH);
	WritePrivateProfileString("audio_codec_7", "enabled", "0", sPath + INIPATH);

	CString sIP, sUserName, sPassword;
	//[proxy_0]
	GetDlgItem(IDC_CB_IP1)->GetWindowText(sIP);
	GetDlgItem(IDC_ED_USERNAME1)->GetWindowText(sUserName);
	strcpy(m_sProxyIP1, sIP);
	sIP.Format("sip:%s@%s", sUserName, m_sProxyIP1);
	WritePrivateProfileString("proxy_0", "reg_proxy", sIP, sPath + INIPATH);
	WritePrivateProfileString("proxy_0", "reg_identity", sIP, sPath + INIPATH);
	WritePrivateProfileString("proxy_0", "reg_expires", "3600", sPath + INIPATH);
	WritePrivateProfileString("proxy_0", "reg_sendregister", "1", sPath + INIPATH);
	WritePrivateProfileString("proxy_0", "publish", "0", sPath + INIPATH);
	WritePrivateProfileString("proxy_0", "dial_escape_plus", "0", sPath + INIPATH);

	//[proxy_1]
	GetDlgItem(IDC_CB_IP2)->GetWindowText(sIP);
	GetDlgItem(IDC_ED_USERNAME2)->GetWindowText(sUserName);
	strcpy(m_sProxyIP2, sIP);
	sIP.Format("sip:%s@%s", sUserName, m_sProxyIP2);
	WritePrivateProfileString("proxy_1", "reg_proxy", sIP, sPath + INIPATH);
	WritePrivateProfileString("proxy_1", "reg_identity", sIP, sPath + INIPATH); 
	WritePrivateProfileString("proxy_1", "reg_expires", "3600", sPath + INIPATH);
	WritePrivateProfileString("proxy_1", "reg_sendregister", "1", sPath + INIPATH);
	WritePrivateProfileString("proxy_1", "publish", "0", sPath + INIPATH);
	WritePrivateProfileString("proxy_1", "dial_escape_plus", "0", sPath + INIPATH);		

	//[auth_info_0]
	GetDlgItem(IDC_ED_USERNAME1)->GetWindowText(sUserName);
	GetDlgItem(IDC_ED_PASSWORD1)->GetWindowText(sPassword);
	WritePrivateProfileString("auth_info_0", "username", sUserName, sPath + INIPATH);
	WritePrivateProfileString("auth_info_0", "passwd", sPassword, sPath + INIPATH);

	//[auth_info_1]
	GetDlgItem(IDC_ED_USERNAME2)->GetWindowText(sUserName);
	GetDlgItem(IDC_ED_PASSWORD2)->GetWindowText(sPassword);
	WritePrivateProfileString("auth_info_1", "username", sUserName, sPath + INIPATH);
	WritePrivateProfileString("auth_info_1", "passwd", sPassword, sPath + INIPATH);	
	*/
}

HBRUSH CSetTab7::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

void CSetTab7::ReadINI(CString sPath)
{
	CString sIP1, sIP2;


	GetPrivateProfileString("proxy_0", "reg_proxy1", "", m_sProxyIP1, sizeof(m_sProxyIP1), sPath + INIPATH);	
	GetPrivateProfileString("proxy_0", "username1", "", m_sUserName1, sizeof(m_sUserName1), sPath + INIPATH);
	GetPrivateProfileString("proxy_0", "passwd1", "", m_sPassword1, sizeof(m_sPassword1), sPath + INIPATH);	
	
// 	GetPrivateProfileString("proxy_0", "reg_proxy", "", m_sProxyIP1, sizeof(m_sProxyIP1), sPath + INIPATH);	
// 	GetPrivateProfileString("auth_info_0", "username", "", m_sUserName1, sizeof(m_sUserName1), sPath + INIPATH);
// 	GetPrivateProfileString("auth_info_0", "passwd", "", m_sPassword1, sizeof(m_sPassword1), sPath + INIPATH);
// 
// 	GetPrivateProfileString("proxy_1", "reg_proxy", "", m_sProxyIP2, sizeof(m_sProxyIP2), sPath + INIPATH);	
// 	GetPrivateProfileString("auth_info_1", "username", "", m_sUserName2, sizeof(m_sUserName2), sPath + INIPATH);
// 	GetPrivateProfileString("auth_info_1", "passwd", "", m_sPassword2, sizeof(m_sPassword2), sPath + INIPATH);
// 
// 	sIP1.Format("%s", m_sProxyIP1);
// 	int nIdx = sIP1.Find("@");
// 	if(nIdx > 0)
// 	{
// 		strcpy(m_sProxyIP1, sIP1.Mid(nIdx + 1) );
// 	}

	GetDlgItem(IDC_ED_IP1)->SetWindowText(m_sProxyIP1);
	GetDlgItem(IDC_ED_USERNAME1)->SetWindowText(m_sUserName1);
	GetDlgItem(IDC_ED_PASSWORD1)->SetWindowText(m_sPassword1);

// 	sIP2.Format("%s", m_sProxyIP2);
// 	nIdx = sIP2.Find("@");
// 	if(nIdx > 0)
// 	{
// 		strcpy(m_sProxyIP2, sIP2.Mid(nIdx + 1));
// 	}
// 
// 	GetDlgItem(IDC_CB_IP2)->SetWindowText(m_sProxyIP2);
// 	GetDlgItem(IDC_ED_USERNAME2)->SetWindowText(m_sUserName2);
// 	GetDlgItem(IDC_ED_PASSWORD2)->SetWindowText(m_sPassword2);
}

void CSetTab7::Visualble(BOOL bConfig)
{
	if(bConfig)
	{
		GetDlgItem(IDC_TREE1)->EnableWindow(FALSE);
		GetDlgItem(IDC_TREE2)->EnableWindow(FALSE);
		GetDlgItem(IDC_CB_IP1)->EnableWindow(TRUE);
		GetDlgItem(IDC_ED_USERNAME1)->EnableWindow(TRUE);
		GetDlgItem(IDC_ED_PASSWORD1)->EnableWindow(TRUE);
		GetDlgItem(IDC_CB_IP2)->EnableWindow(TRUE);
		GetDlgItem(IDC_ED_USERNAME2)->EnableWindow(TRUE);
		GetDlgItem(IDC_ED_PASSWORD2)->EnableWindow(TRUE);
	}
	else
	{
		GetDlgItem(IDC_TREE1)->EnableWindow(TRUE);
		GetDlgItem(IDC_TREE2)->EnableWindow(TRUE);
		GetDlgItem(IDC_CB_IP1)->EnableWindow(FALSE);
		GetDlgItem(IDC_ED_USERNAME1)->EnableWindow(FALSE);
		GetDlgItem(IDC_ED_PASSWORD1)->EnableWindow(FALSE);
		GetDlgItem(IDC_CB_IP2)->EnableWindow(FALSE);
		GetDlgItem(IDC_ED_USERNAME2)->EnableWindow(FALSE);
		GetDlgItem(IDC_ED_PASSWORD2)->EnableWindow(FALSE);
	}
}

void CSetTab7::RefreshControl()
{
	CString strProxy1, strProxy2;
	strProxy1.Format("%s 1", theApp.multiLang->GetTextItem(TDS_ACCOUNT));
	strProxy2.Format("%s 2", theApp.multiLang->GetTextItem(TDS_ACCOUNT));
	GetDlgItem(IDC_GB_CONFIGURATION)->SetWindowText(theApp.multiLang->GetTextItem(TDS_VOIP_SERVER_CONFIG));
	GetDlgItem(IDC_GB_DEPARTMENT)->SetWindowText(theApp.multiLang->GetTextItem(TDS_ORGANIZATION_SETTING));
	GetDlgItem(IDC_GB_PROXY1)->SetWindowText(strProxy1);
	GetDlgItem(IDC_GB_PROXY2)->SetWindowText(strProxy2);
	GetDlgItem(IDC_ST_IP1)->SetWindowText(theApp.multiLang->GetTextItem(TDS_VOIP_SERVER));
	GetDlgItem(IDC_ST_USERNAME1)->SetWindowText(theApp.multiLang->GetTextItem(TDS_VOIP_ACCOUNTID));
	GetDlgItem(IDC_ST_PASSWORD1)->SetWindowText(theApp.multiLang->GetTextItem(TDS_VOIP_ACCOUNTPW));
	GetDlgItem(IDC_ST_IP2)->SetWindowText(theApp.multiLang->GetTextItem(TDS_VOIP_SERVER));
	GetDlgItem(IDC_ST_USERNAME2)->SetWindowText(theApp.multiLang->GetTextItem(TDS_VOIP_ACCOUNTID));
	GetDlgItem(IDC_ST_PASSWORD2)->SetWindowText(theApp.multiLang->GetTextItem(TDS_VOIP_ACCOUNTPW));
	GetDlgItem(IDC_BTN_ADD1)->SetWindowText(theApp.multiLang->GetTextItem(TDM_REGIST));
	GetDlgItem(IDC_BTN_ADD2)->SetWindowText(theApp.multiLang->GetTextItem(TDM_REGIST));
	GetDlgItem(IDC_ST_POSTLIST)->SetWindowText(theApp.multiLang->GetTextItem(TDS_POSTLIST));
	GetDlgItem(IDC_ST_POSTTREE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_ORGANIZATION_CHART));


	((CComboBox *)GetDlgItem(IDC_CB_IP1))->AddString("sip.unioncomm.co.kr:9060");
	((CComboBox *)GetDlgItem(IDC_CB_IP2))->AddString("sip.unioncomm.co.kr:9060");

	((CEdit *)GetDlgItem(IDC_ED_IP1))->SetLimitText(256);
	((CEdit *)GetDlgItem(IDC_ED_USERNAME1))->SetLimitText(32);
	((CEdit *)GetDlgItem(IDC_ED_PASSWORD1))->SetLimitText(32);

	OnRdDepartment();

#if 1	//hwang: voip 7000에 맞게 수정=>임시로 기능 없앰(20150630)
	GetDlgItem(IDC_GB_DEPARTMENT)->ShowWindow(SW_HIDE);
	GetDlgItem(IDC_ST_POSTLIST)->ShowWindow(SW_HIDE);
	GetDlgItem(IDC_ST_POSTTREE)->ShowWindow(SW_HIDE);
	GetDlgItem(IDC_TREE1)->ShowWindow(SW_HIDE);
	GetDlgItem(IDC_TREE2)->ShowWindow(SW_HIDE);


	GetDlgItem(IDC_CB_IP1)->ShowWindow(SW_HIDE);	//에디트 박스로 대체함.	
	
	GetDlgItem(IDC_GB_PROXY2)->ShowWindow(SW_HIDE);
	GetDlgItem(IDC_ST_IP2)->ShowWindow(SW_HIDE);
	GetDlgItem(IDC_ST_USERNAME2)->ShowWindow(SW_HIDE);
	GetDlgItem(IDC_ST_PASSWORD2)->ShowWindow(SW_HIDE);
	GetDlgItem(IDC_CB_IP2)->ShowWindow(SW_HIDE);
	GetDlgItem(IDC_ED_USERNAME2)->ShowWindow(SW_HIDE);
	GetDlgItem(IDC_ED_PASSWORD2)->ShowWindow(SW_HIDE);
	GetDlgItem(IDC_BTN_ADD1)->ShowWindow(SW_HIDE);
	GetDlgItem(IDC_BTN_ADD2)->ShowWindow(SW_HIDE);
#endif
}

void CSetTab7::SaveConfiguration(BYTE *extData)
{
//	WriteINI(theApp.m_szProgramDir);


	CString	strAddress, sID, sPW;	
	GetDlgItem(IDC_ED_IP1)->GetWindowText(strAddress);
	GetDlgItem(IDC_ED_USERNAME1)->GetWindowText(sID);
	GetDlgItem(IDC_ED_PASSWORD1)->GetWindowText(sPW);

	memset(&m_voip_proxyinfo, 0, sizeof(m_voip_proxyinfo));
	strcpy(m_voip_proxyinfo.proxy_addr, strAddress);
	strcpy(m_voip_proxyinfo.account_id, sID);
	strcpy(m_voip_proxyinfo.account_pw, sPW);

	memcpy(extData, &m_voip_proxyinfo, sizeof(m_voip_proxyinfo));
}

void CSetTab7::OnBtnAdd1() 
{
	// TODO: Add your control notification handler code here

	CString	strAddress, sID, sPW;

	GetDlgItem(IDC_CB_IP1)->GetWindowText(strAddress);
	GetDlgItem(IDC_ED_USERNAME1)->GetWindowText(sID);
	GetDlgItem(IDC_ED_PASSWORD1)->GetWindowText(sPW);

	if( strAddress.Find("sip.unioncomm.co.kr") < 0)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_MSG_SELECT_SIPSERVER));
		return ;
	}

	CheckSipInfo(strAddress, sID, sPW);
}

void CSetTab7::OnBtnAdd2() 
{
	// TODO: Add your control notification handler code here


	CString	strAddress, sID, sPW;

	GetDlgItem(IDC_CB_IP2)->GetWindowText(strAddress);
	GetDlgItem(IDC_ED_USERNAME2)->GetWindowText(sID);
	GetDlgItem(IDC_ED_PASSWORD2)->GetWindowText(sPW);

	if( strAddress.Find("sip.unioncomm.co.kr") < 0)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_MSG_SELECT_SIPSERVER));
		return ;
	}

	CheckSipInfo(strAddress, sID, sPW);	
}

void CSetTab7::CheckSipInfo(CString strAddress, CString sID, CString sPW)
{
	CString	strTemp;
	DWORD	dwServiceType = 0;
	CString	strServerName, strObject;
	INTERNET_PORT	nPort = 0;	
	
	if(!AfxParseURL("http://" + strAddress, dwServiceType, strServerName, strObject, nPort) || dwServiceType != INTERNET_SERVICE_HTTP)
	{
		AfxMessageBox("Fail to Parse URL.!!!");
		return;
	}

	HINTERNET hOpen = NULL, hConnect = NULL, hRequest = NULL;
	hOpen = InternetOpen(NULL, INTERNET_OPEN_TYPE_PRECONFIG, NULL, NULL, 0);
	if(hOpen == NULL)
	{
		AfxMessageBox("Fail to Open Internet.!!!");
		return ;
	}

	hConnect = InternetConnect( hOpen, strServerName, INTERNET_DEFAULT_HTTP_PORT, NULL, NULL, INTERNET_SERVICE_HTTP, 0, 0);
	if(hConnect == NULL)
	{
		InternetCloseHandle(hOpen);
		AfxMessageBox("Fail to Connect Internet.!!!");
		return ;
	}
	
	strObject += "register.asp";
	strTemp.Format("?id=%s&pw=%s", sID, sPW);
	strObject += strTemp;

	DWORD dwFlags = INTERNET_FLAG_RELOAD | INTERNET_FLAG_NO_CACHE_WRITE | INTERNET_FLAG_NO_COOKIES;

	DWORD Size;
	char buf[10000];
	char buf2[10000] = {0,};
	DWORD dwRead;
	hRequest = HttpOpenRequest(hConnect, "GET", strObject, NULL, NULL, NULL, 0, 0);
	HttpSendRequest(hRequest, NULL, 0, NULL, 0);
	do
	{
		InternetQueryDataAvailable(hRequest, &Size, 0, 0);
		InternetReadFile(hRequest, buf, Size, &dwRead);
		buf[dwRead] = 0;
		strcat(buf2,buf);
	}while(dwRead != 0);

	InternetCloseHandle(hRequest);
	InternetCloseHandle(hConnect);
	InternetCloseHandle(hOpen);	

	if(strcmp(buf2, "0000") == 0)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_MSG_REGISTER));
	}
	else if(strcmp(buf2, "1111") == 0)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_MSG_EXIST));
	}
	else if(strcmp(buf2, "2000") == 0)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_MSG_INPUT_ID));
	}
	else
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_MSG_INPUT_PW));
	}
}

BOOL CSetTab7::PreTranslateMessage(MSG* pMsg) 
{
	// TODO: Add your specialized code here and/or call the base class
	
	if(pMsg->message == WM_KEYDOWN)
	{
		if(pMsg->wParam == VK_RETURN || pMsg->wParam == VK_ESCAPE)
		{
			return TRUE;
		}

		if(pMsg->wParam == VK_DELETE)
		{
			CWnd *pWnd = GetFocus();
			if(pWnd->m_hWnd == m_treeCtrl2.m_hWnd)
			{
				HTREEITEM hItem = m_treeCtrl2.GetSelectedItem();
				if(hItem)
				{
					m_treeCtrl2.DeleteItem(hItem);
					m_treeCtrl2.SelectItem(NULL);
					return TRUE;
				}
			}		
		}
	}

	return CDialog::PreTranslateMessage(pMsg);
}
