using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using unis.common;
using unis.datamodel;

namespace unis.presentation.view.terminal
{
    public partial class ucTerminalOption_General : UserControl, IBasicStyle
    {
        public ucTerminalOption_General()
        {
            InitializeComponent();


        }

        #region IBasicStyle 멤버

        public void InitControlText()
        {
            grbFPLevel.GroupTitle = MultiLanguage.GetText(MultiLanUnique.TDC_FR_FPLEVEL);
            grbAccessLevel.GroupTitle = MultiLanguage.GetText(MultiLanUnique.TDC_FR_ACCESSLEVEL);
            grbEtc.GroupTitle = MultiLanguage.GetText(MultiLanUnique.TDS_OTHER);
            lblAntipassbackLevel.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ANTIPASSBACK);
            lblLimitedLevel.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ST_LIMITEDLEVEL);

            lblSoundVolume.Text = MultiLanguage.GetText(MultiLanUnique.TDC_CHK_USEVOICE);
            chkAutoEnter.Text = MultiLanguage.GetText(MultiLanUnique.TDC_CHK_AUTOENTER);
            lblIdLength.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ST_IDLENGTH);
            lblUserKey.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ST_USERKEY);
        }

        public void InitFont(Font font)
        {
            this.Font = font;

            cbbVerifyLevel.Font = font;
            cbbAntipassbackLevel.Font = font;
            cbbIdentifyLevel.Font = font;
            cbbAntipassbackLevel.Font = font;
            cbbLimitedLevel.Font = font;
            cbbSoundVolume.Font = font;
            cbbUserKey.Font = font;
        }

        public void InitData()
        {
            // Verify Level 1-9
            cbbVerifyLevel.Items.Add(Global.DEF_MARK_LEVEL1);
            cbbVerifyLevel.Items.Add(Global.DEF_MARK_LEVEL2);
            cbbVerifyLevel.Items.Add(Global.DEF_MARK_LEVEL3);
            cbbVerifyLevel.Items.Add(Global.DEF_MARK_LEVEL4);
            cbbVerifyLevel.Items.Add(Global.DEF_MARK_LEVEL5);
            cbbVerifyLevel.Items.Add(Global.DEF_MARK_LEVEL6);
            cbbVerifyLevel.Items.Add(Global.DEF_MARK_LEVEL7);
            cbbVerifyLevel.Items.Add(Global.DEF_MARK_LEVEL8);
            cbbVerifyLevel.Items.Add(Global.DEF_MARK_LEVEL9);
            // Identify Level 6-9
            cbbIdentifyLevel.Items.Add(Global.DEF_MARK_LEVEL3);
            cbbIdentifyLevel.Items.Add(Global.DEF_MARK_LEVEL4);
            cbbIdentifyLevel.Items.Add(Global.DEF_MARK_LEVEL5);
            cbbIdentifyLevel.Items.Add(Global.DEF_MARK_LEVEL6);
            cbbIdentifyLevel.Items.Add(Global.DEF_MARK_LEVEL7);
            cbbIdentifyLevel.Items.Add(Global.DEF_MARK_LEVEL8);
            cbbIdentifyLevel.Items.Add(Global.DEF_MARK_LEVEL9);

            cbbAntipassbackLevel.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_NOTUSE));
            cbbAntipassbackLevel.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_PASSBACK1));
            cbbAntipassbackLevel.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_PASSBACK2));

            cbbLimitedLevel.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_NOTUSE));
            cbbLimitedLevel.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_LIMITEDLEVEL1));


            cbbUserKey.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_USERID));
            cbbUserKey.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_UNIQUEID));


            for (int i = 0; i < 21; i++)
            {
                cbbSoundVolume.Items.Add(i.ToString());
            }
        }

        public void Destroy()
        {

        }

        #endregion

        public void UpdateControlValue(string tType)
        {
            int nSoundVolumn = 0;
            switch (tType)
            {
                case "AC1000":
                case "AC2100":
                case "AC2500":
                case "AC2200":
                case "AC4000":
                case "AC5000":
                case "AC5100":
                case "AC6000":
                    nSoundVolumn = 5;
                    break;
                case "AC7000":
                    nSoundVolumn = 15;
                    break;
                default:
                    nSoundVolumn = 5;
                    break;
            }
            cbbSoundVolume.Items.Clear();
            for (int i = 0; i <= nSoundVolumn; i++)
            {
                cbbSoundVolume.Items.Add(i.ToString());
            }
        }

        private void txtIdLength_TextChanged(object sender, EventArgs e)
        {
            int nUid = Convert.ToInt32(txtIdLength.Text);
            if (nUid < 2)
                txtIdLength.Text = "2";
            if (nUid > 8)
                txtIdLength.Text = "8";
        }


    }
}
