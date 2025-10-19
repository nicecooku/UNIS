using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using unis.common;
using unis.datamodel;
using UNIONCOMM.SDK.UCBioBSP;

namespace unis.presentation.view.employee
{
#if _UNIS_BASIC
    public partial class RegDuressInfoFm : BasicStyle3Fm_Basic
#else
    public partial class RegDuressInfoFm : BasicStyle3Fm
#endif
    {
        public UCBioAPI.Type.FIR_TEXTENCODE m_curFIR;

        public byte[] m_duressfinger = new byte[10]; 	//협박지문 설정 인덱스
        ImageFP[] m_imgfinger = new ImageFP[10];

        public RegDuressInfoFm()
        {
            InitializeComponent();
            //InitControlText();

            for (int i = 0; i < 10; i++)
            {
                m_imgfinger[i] = new ImageFP();
                m_imgfinger[i].pb = (PictureBox)this.pnlMain.Controls[string.Format("pictureBox{0}", i + 1)];
                m_imgfinger[i].pb.Image = global::unis.presentation.Properties.Resources.duress_uncheck;
                m_imgfinger[i].pb.Visible = false;
                m_imgfinger[i].pb.MouseClick += new MouseEventHandler(pb_MouseClick);

            }
        }

        private void DuressInfoFm_Load(object sender, EventArgs e)
        {
            GetFingerInfo();
        }

        public override void InitControlText()
        {
            base.InitControlText();

            this.Text = MultiLanguage.GetText(MultiLanUnique.TDT_REGDURESS);
            BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_EMPLOYEE_REGDURESS);

            btnApply.Text = MultiLanguage.GetText(MultiLanUnique.TDM_OK);
            btnCancel.Text = MultiLanguage.GetText(MultiLanUnique.TDM_CANCEL);
        }

        public override void InitFont()
        {
            base.InitFont();
        }

        private void GetFingerInfo()
        {
            if (m_curFIR.TextFIR != null)
            {
                // 지문 카운트 가져오기	
                //uint ret = 0;
                UCBioAPI.Type.INPUT_FIR inFIR = new UCBioAPI.Type.INPUT_FIR();
                inFIR.Form = UCBioAPI.Type.INPUT_FIR_FORM.TEXTENCODE;
                inFIR.InputFIR.TextFIR = m_curFIR;

                UCBioAPI.Export.EXPORT_DATA exportData = new UCBioAPI.Export.EXPORT_DATA();
                UCBioAPI.Type.TEMPLATE_TYPE templateType;

                if (SystemConfig.ServerConfig.FingerPrint.TemplateFormat == (int)UCBioAPI.Type.TEMPLATE_FORMAT.TEMPLATE_FORMAT_UNION400) // UNION type (400)                    
                    templateType = UCBioAPI.Type.TEMPLATE_TYPE.SIZE400;
                else if (SystemConfig.ServerConfig.FingerPrint.TemplateFormat == (int)UCBioAPI.Type.TEMPLATE_FORMAT.TEMPLATE_FORMAT_ISO500) // ISO Standard (500)
                    templateType = UCBioAPI.Type.TEMPLATE_TYPE.SIZE500;
                else if (SystemConfig.ServerConfig.FingerPrint.TemplateFormat == (int)UCBioAPI.Type.TEMPLATE_FORMAT.TEMPLATE_FORMAT_ISO600) // ISO Extend (600)
                    templateType = UCBioAPI.Type.TEMPLATE_TYPE.SIZE600;
                else // 기본 UNION Type
                    templateType = UCBioAPI.Type.TEMPLATE_TYPE.SIZE400; // 기본 UNION Type (400)

                UCBioAPI.Export export = new UCBioAPI.Export(Global.ucBioAPI);
                uint dwRet = export.FIRToTemplate(inFIR, out exportData, templateType);



                for (int i = 0; i < exportData.FingerNum; i++)
                {
                    if (exportData.FingerInfo[i].FingerID > 0)
                    {
                        m_imgfinger[exportData.FingerInfo[i].FingerID - 1].pb.Visible = true;

                        if (m_duressfinger[exportData.FingerInfo[i].FingerID - 1] == 1)
                        {
                            m_imgfinger[exportData.FingerInfo[i].FingerID - 1].isChecked = true;
                        }
                    }
                }
                //UCBioAPI_FreeExportData(&exportData);
            }
        }

        void pb_MouseClick(object sender, MouseEventArgs e)
        {
            string strName = ((PictureBox)sender).Name;
            int idx = Convert.ToInt32(strName.Replace("pictureBox", ""));
            m_imgfinger[idx - 1].isChecked = !m_imgfinger[idx-1].isChecked;
        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < 10; i++)
            {
                if (m_imgfinger[i].pb.Visible)
                {
                    if (m_imgfinger[i].isChecked)
                    {
                        m_duressfinger[i] = 1;
                    }
                    else
                    {
                        m_duressfinger[i] = 0;
                    }
                }
                else
                {
                    m_duressfinger[i] = 0;
                }
            }

            this.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }


    }

    public class ImageFP
    {
        bool bChecked;
        public bool isChecked
        {
            get { return bChecked; }
            set
            {
                bChecked = value;
                if (pb == null) return;

                if (value)
                    pb.Image = global::unis.presentation.Properties.Resources.duress_check;
                else
                    pb.Image = global::unis.presentation.Properties.Resources.duress_uncheck;
            }
        }
        public PictureBox pb;

        /*public static class Class1
    {        
        public static T FindByName<T>(this object targetClass, string name) where T : class
        {
            System.Reflection.FieldInfo fi = targetClass.GetType().GetField(name, System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            return fi.GetValue(targetClass) as T;
        }
        
        public static T FindByName<T>(this string name, object targetClass) where T : class
        {
            System.Reflection.FieldInfo fi = targetClass.GetType().GetField(name, System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            return fi.GetValue(targetClass) as T;
        }
    }*/
    }
}
