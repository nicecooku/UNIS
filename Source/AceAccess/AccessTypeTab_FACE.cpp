// AccessTypeTab_FACE.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "AccessTypeTab_FACE.h"

#include "RegFaceDlg.h"
#include "InfoEmployeDlg.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CAccessTypeTab_FACE dialog


CAccessTypeTab_FACE::CAccessTypeTab_FACE(CWnd* pParent /*=NULL*/)
	: CDialog(CAccessTypeTab_FACE::IDD, pParent)
{
	//{{AFX_DATA_INIT(CAccessTypeTab_FACE)
	m_faceIdentify = FALSE;
	//}}AFX_DATA_INIT

	memset(&m_fd, 0, sizeof(m_fd));
}


void CAccessTypeTab_FACE::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CAccessTypeTab_FACE)
	DDX_Control(pDX, IDC_BT_FACE_ADD, m_ctlBtnFaceAdd);
	DDX_Control(pDX, IDC_BT_FACE_DELETE, m_ctlBtnFaceDel);
	DDX_Control(pDX, IDC_BT_FACE_REG, m_ctlBtnFaceReg);
	DDX_Check(pDX, IDC_CH_FACE_IDENTIFY, m_faceIdentify);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CAccessTypeTab_FACE, CDialog)
	//{{AFX_MSG_MAP(CAccessTypeTab_FACE)
	ON_BN_CLICKED(IDC_BT_FACE_REG, OnBtFaceReg)
	ON_BN_CLICKED(IDC_BT_FACE_ADD, OnBtFaceAdd)
	ON_BN_CLICKED(IDC_BT_FACE_DELETE, OnBtFaceDelete)
	ON_WM_CTLCOLOR()
	ON_BN_CLICKED(IDC_CH_FACE_IDENTIFY, OnChFaceIdentify)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CAccessTypeTab_FACE message handlers

BOOL CAccessTypeTab_FACE::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	// TODO: Add extra initialization here
	
	pDlg = (CInfoEmployeDlg *)GetParent()->GetParent();

	m_faceIdentify = TRUE;
	RefreshControls();

	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CAccessTypeTab_FACE::OnBtFaceReg() 
{
	// TODO: Add your control notification handler code here

	// 등록 개수가 6개 이상인경우는 재등록 필요 (풀등록)
	// 등록 개수 6개 미만은 추가 등록 가능
	
	// 재등록 : 삭제후 등록
	BYTE face[SIZE_FACE]={0,};
	int  len = 0;
	CRegFaceDlg dlg;
	dlg.m_pFaceData = face;
	dlg.m_pFaceLen = &len;
	dlg.DoModal();
	
	if(len > 0)
	{
		memcpy(d_faceA, face, len);
		l_faceA = len;
	}
	
	memcpy(&m_fd, d_faceA, sizeof(m_fd));
	if(m_fd.FaceNumber == 0)
	{
		// 미등록 상태
		GetDlgItem(IDC_BT_FACE_REG)->EnableWindow(TRUE);
		GetDlgItem(IDC_BT_FACE_ADD)->EnableWindow(FALSE);
		GetDlgItem(IDC_BT_FACE_DELETE)->EnableWindow(FALSE);
	}
	if(m_fd.FaceNumber >= 6)
	{
		// 풀 등록 상태
		GetDlgItem(IDC_BT_FACE_REG)->EnableWindow(TRUE);
		GetDlgItem(IDC_BT_FACE_ADD)->EnableWindow(FALSE);
		GetDlgItem(IDC_BT_FACE_DELETE)->EnableWindow(TRUE);
	}
	else
	{
		// 추가 가능한 상태
		GetDlgItem(IDC_BT_FACE_REG)->EnableWindow(TRUE);
		GetDlgItem(IDC_BT_FACE_ADD)->EnableWindow(TRUE);
		GetDlgItem(IDC_BT_FACE_DELETE)->EnableWindow(TRUE);
	}	
}

void CAccessTypeTab_FACE::OnBtFaceAdd() 
{
	// TODO: Add your control notification handler code here

	// 등록 개수가 6개 이상인경우는 재등록 필요 (풀등록)
	// 등록 개수 6개 미만은 추가 등록 가능
	
	// 추가 등록
	BYTE face[SIZE_FACE]={0,};
	int  len = 0;
	CRegFaceDlg dlg;
	dlg.m_pFaceData = face;
	dlg.m_pFaceLen = &len;
	dlg.DoModal();
	
	if(len > 0)
	{
		// 기존 데이터 뒤에 이어 붙인다.
		FACE_DATA fd; memset(&fd, 0, sizeof(fd));
		memcpy(&fd, face, sizeof(fd));
		m_fd.FaceNumber += fd.FaceNumber; 
		memcpy(d_faceA, &m_fd, sizeof(m_fd)); // Header 재생성
		memcpy(&d_faceA[l_faceA], &face[12], len-12); // 기존 데이터 뒤에 이더 붙인다.
		l_faceA += len - 12;
	}
	
	memcpy(&m_fd, d_faceA, sizeof(m_fd));
	if(m_fd.FaceNumber == 0)
	{
		// 미등록 상태
		GetDlgItem(IDC_BT_FACE_REG)->EnableWindow(TRUE);
		GetDlgItem(IDC_BT_FACE_ADD)->EnableWindow(FALSE);
		GetDlgItem(IDC_BT_FACE_DELETE)->EnableWindow(FALSE);
	}
	if(m_fd.FaceNumber >= 6)
	{
		// 풀 등록 상태
		GetDlgItem(IDC_BT_FACE_REG)->EnableWindow(TRUE);
		GetDlgItem(IDC_BT_FACE_ADD)->EnableWindow(FALSE);
		GetDlgItem(IDC_BT_FACE_DELETE)->EnableWindow(TRUE);
	}
	else
	{
		// 추가 가능한 상태
		GetDlgItem(IDC_BT_FACE_REG)->EnableWindow(TRUE);
		GetDlgItem(IDC_BT_FACE_ADD)->EnableWindow(TRUE);
		GetDlgItem(IDC_BT_FACE_DELETE)->EnableWindow(TRUE);
	}	
}

void CAccessTypeTab_FACE::OnBtFaceDelete() 
{
	// TODO: Add your control notification handler code here

	memset(&m_fd, 0, sizeof(m_fd));
	memset(d_faceA, 0, sizeof(d_faceA));
	l_faceA = 0;
	
	// 미등록 상태
	GetDlgItem(IDC_BT_FACE_REG)->EnableWindow(TRUE);
	GetDlgItem(IDC_BT_FACE_ADD)->EnableWindow(FALSE);
	GetDlgItem(IDC_BT_FACE_DELETE)->EnableWindow(FALSE);	
}

void CAccessTypeTab_FACE::RefreshControls()
{
	GetDlgItem(IDC_CH_FACE_IDENTIFY)->SetWindowText(theApp.multiLang->GetTextItem(TDS_RESULT_TYPE5));
	GetDlgItem(IDC_BT_FACE_REG)->SetWindowText(theApp.multiLang->GetTextItem(TDM_REGIST));
	GetDlgItem(IDC_BT_FACE_ADD)->SetWindowText(theApp.multiLang->GetTextItem(TDM_ADD));
	GetDlgItem(IDC_BT_FACE_DELETE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_DELETE));	

	UpdateData(FALSE);
}

void CAccessTypeTab_FACE::RefreshData(long id)
{
	m_ctlBtnFaceReg.EnableWindow(TRUE);
	m_ctlBtnFaceAdd.EnableWindow(FALSE);
	m_ctlBtnFaceDel.EnableWindow(FALSE);
	
	CString str;
	memset(&m_fd, 0, sizeof(m_fd));

	str.Format("where L_UID = %d", id);
	BYTE retVal = theApp.udb.dbRecordRead("iUserFace", 1, str, "B_Face", COL_LVBINARY, d_faceA, sizeof d_faceA, &l_faceA);
	if(retVal == RSP_OK)
	{
		memcpy(&m_fd, d_faceA, sizeof(m_fd));
		if(m_fd.FaceNumber == 0)
		{
			m_ctlBtnFaceReg.EnableWindow(TRUE);
			m_ctlBtnFaceAdd.EnableWindow(FALSE);
			m_ctlBtnFaceDel.EnableWindow(FALSE);
		}
		if(m_fd.FaceNumber >= 6)
		{
			// 풀 등록 상태
			m_ctlBtnFaceReg.EnableWindow(TRUE);
			m_ctlBtnFaceAdd.EnableWindow(FALSE);
			m_ctlBtnFaceDel.EnableWindow(TRUE);
		}
		else
		{
			// 추가 가능한 상태			
			m_ctlBtnFaceReg.EnableWindow(TRUE);
			m_ctlBtnFaceAdd.EnableWindow(TRUE);
			m_ctlBtnFaceDel.EnableWindow(TRUE);
		}
	}
	else if(retVal == RSP_NODATA)
	{
		m_ctlBtnFaceReg.EnableWindow(TRUE);
		m_ctlBtnFaceAdd.EnableWindow(FALSE);
		m_ctlBtnFaceDel.EnableWindow(FALSE);
	}
	if(retVal == RSP_NODATA)
	{
		l_faceA = 0;
	}
	else if(retVal == RSP_ERROR)
	{
		theApp.udb.ErrorMessage("[R:iUserFace] Fail to Refresh Employe");
	}
	
}

void CAccessTypeTab_FACE::SaveFace(long d_id)
{
	BYTE retVal = theApp.udb.dbRecordWrite("iUserFace", 2,
		"L_UID", COL_LONG, &d_id, sizeof(LONG),
		"B_Face", COL_LVBINARY, d_faceA, l_faceA);
}

BOOL CAccessTypeTab_FACE::ModifyFace(long d_id)
{
	BOOL bResult = true;
	CString str;
	str.Format("where L_UID = %d", d_id);
	
	long UserID;				long UserIDLen;

	BYTE retVal = theApp.udb.dbRecordRead("iUserFace", 1, str,
		"L_UID", COL_LONG, &UserID, sizeof LONG, &UserIDLen);
	if(retVal == RSP_OK)
	{		
		if( l_faceA > 0) // 얼굴이 이미 등록되어 있는경우 Update
		{			
			retVal = theApp.udb.dbRecordUpdate("iUserFace", 2, str, 
				"L_UID", COL_LONG, &d_id, sizeof(LONG),
				"B_Face", COL_LVBINARY, d_faceA, l_faceA);
			
			if(retVal != RSP_OK)
			{
				theApp.udb.ErrorMessage("[U:iUserFace] Fail to Modify Employe");
				bResult = false;
			}
		}
		else // 등록된 얼굴 삭제
		{
			retVal = theApp.udb.dbRecordDelete("iUserFace", str);
			if(retVal != RSP_OK)
			{
				theApp.udb.ErrorMessage("[D:iUserFace] Fail to Modify Employe");
				bResult = false;
			}
		}
	}
	else if(retVal == RSP_NODATA)
	{
		// 얼굴이 등록되어 있지 않은 경우 Insert
		if(l_faceA)
		{
			retVal = theApp.udb.dbRecordWrite("iUserFace", 2,
				"L_UID", COL_LONG, &d_id, sizeof(LONG),
				"B_Face", COL_LVBINARY, d_faceA, l_faceA);
			
			if(retVal != RSP_OK)
			{
				theApp.udb.ErrorMessage("[W:iUserFace] Fail to Regist Employe");
				bResult = false;
			}
		}
	}

	return bResult;
}

HBRUSH CAccessTypeTab_FACE::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

void CAccessTypeTab_FACE::OnChFaceIdentify() 
{
	// TODO: Add your control notification handler code here
	if( ((CButton *)GetDlgItem(IDC_CH_FACE_IDENTIFY))->GetCheck() )
	{
		m_faceIdentify = TRUE;
	}
	else
	{
		m_faceIdentify = FALSE;
	}
}

void CAccessTypeTab_FACE::Initialize()
{
	m_faceIdentify = TRUE;
	memset(&m_fd, 0x00, sizeof(m_fd));
	l_faceA = 0;
	memset(&d_faceA, 0x00, sizeof(d_faceA));

	m_ctlBtnFaceReg.EnableWindow(TRUE);
	m_ctlBtnFaceAdd.EnableWindow(FALSE);
	m_ctlBtnFaceDel.EnableWindow(FALSE);

	UpdateData(FALSE);
}
