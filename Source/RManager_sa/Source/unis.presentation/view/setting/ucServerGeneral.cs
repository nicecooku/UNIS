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
using unis.socket;
using unis.socket.client;
using System.IO;
using System.Drawing.Drawing2D;

namespace unis.presentation.view.setting
{
    public partial class ucServerGeneral : UserControl, IBasicStyle
    {
        public delegate void UpdateDelegate(bool isNewValue, ServerGeneralConfig config);
        public event UpdateDelegate onUpdate;

        private ServerGeneralConfig m_config;
        public ServerGeneralConfig Config
        {
            set
            {
                m_config = value;
                chkAutoUnique.Checked = m_config.uniquetype == 1 ? true : false;
                chkAutoUpload.Checked = m_config.autoup == 1 ? true : false;
                chkAutoSyncUser.Checked = m_config.autodown == 1 ? true : false;
                chkAutoSyncUserOnlyConnTerminal.Checked = m_config.autoSynUserOnlyConnTerminal == 1 ? true : false;
                chkAutoSyncUserOnlyConnTerminal.Enabled = chkAutoSyncUser.Checked;
                chkSaveOnlySucces.Checked = m_config.savemode == 1 ? true : false;
                chkSaveDoorEvent.Checked = m_config.doorevent == 1 ? true : false;
                chkOverwirteUser.Checked = m_config.IsUserOverwrite == 1 ? true : false;
                chkTransPicture.Checked = m_config.transPicture == 1 ? true : false;                
                chkMngBlacklist.Checked = m_config.blacklist == 1 ? true : false;
                chkIncludeAuthData.Checked = m_config.authdata == 1 ? true : false;
                chkEncryptedPacket.Checked = m_config.encryptedPacket == 1 ? true : false;
                chkEncryptedUser.Checked = m_config.encryptedUserinfo == 1 ? true : false;
                chkAdminRestrict.Checked = m_config.adminRestrict == 1 ? true : false;
                chkDefaultNotAccess.Checked = m_config.defNotAccess == 1 ? true : false;
                chkLoginUniqueID.Checked = m_config.LoginAsUniqueID == 1 ? true : false;

                txtBlockingTime.Text = m_config.blockingTime.ToString();
                txtPicturePath.Text = m_config.picturepath;
                txtPicturePath2.Text = m_config.picturepath2;

                txtTerminalPort.Text = m_config.tSockPort.ToString();
                txtPollingtime.Text = m_config.polltime.ToString();

                txtTidLength.Text = SystemConfig.ServerConfig.tidCipher.ToString();
                txtUidLength.Text = SystemConfig.ServerConfig.uidCipher.ToString();
                txtUniqueLength.Text = SystemConfig.ServerConfig.uniqueCipher.ToString();
                chkVidRange.Checked = m_config.useVid == 1 ? true : false;
                txtMinVid.Enabled = chkVidRange.Checked;
                lblFromTo.Enabled = chkVidRange.Checked;
                txtMaxVid.Enabled = chkVidRange.Checked;

                txtMinVid.Text = m_config.minVid.ToString();
                txtMaxVid.Text = m_config.maxVid.ToString();

                txtAccSaveDays.Text = m_config.accesslogdays.ToString();
                txtLogSaveDays.Text = m_config.eventlogdays.ToString();
                txtTCmdSaveDays.Text = m_config.cmddowndays.ToString();

                cbbLanguage.SelectedIndex = m_config.Language;
                if (m_config.GetLogoImage() == null)
                    pic_LogoPicture.Image = global::unis.presentation.Properties.Resources.img_callman;
                else
                    pic_LogoPicture.Image = m_config.GetLogoImage();

                //#Elevator
                txtBasement.Text = m_config.BasementFloorCount.ToString();
                txtGround.Text = m_config.GroundFloorCount.ToString();
                //~#Elevator


                //checkFaceServerAuth.Checked = m_config.FaceServerAuth == 1 ? true : false;
                //if (m_config.FaceSerial != null && Common.GetLength(m_config.FaceSerial) > 0)
                //{
                //    txtSerial1.Text = m_config.FaceSerial.Substring(0, 4);
                //    txtSerial2.Text = m_config.FaceSerial.Substring(4, 4);
                //    txtSerial3.Text = m_config.FaceSerial.Substring(8, 4);
                //    txtSerial4.Text = m_config.FaceSerial.Substring(12, 4);
                //    txtSerial5.Text = m_config.FaceSerial.Substring(16, 4);
                //    txtSerial6.Text = m_config.FaceSerial.Substring(20, 4);
                //    txtSerial7.Text = m_config.FaceSerial.Substring(24, 4);
                //    txtSerial8.Text = m_config.FaceSerial.Substring(28, 4);
                //}
                //else 
                //{
                //    txtSerial1.Text = "";
                //    txtSerial2.Text = "";
                //    txtSerial3.Text = "";
                //    txtSerial4.Text = "";
                //    txtSerial5.Text = "";
                //    txtSerial6.Text = "";
                //    txtSerial7.Text = "";
                //    txtSerial8.Text = "";
                //}

            }
            get { return m_config; }
        }

        public ucServerGeneral()
        {
            InitializeComponent();

            cbbLanguage.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_ENGLISH));
            cbbLanguage.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_KOREAN));
            cbbLanguage.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_JAPENESS));


        }

        #region IBasicStyle 멤버

        public void InitControlText()
        {
            expando_user.Text = MultiLanguage.GetText(MultiLanUnique.TDS_USER);
            expando_auth.Text = MultiLanguage.GetText(MultiLanUnique.TDS_AUTHENTICATION);
            expando_door.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DOOR);
            expando_export.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DATA_EXPORT);
            expando_access.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ACCESS_CONTROL);
            expando_picture.Text = MultiLanguage.GetText(MultiLanUnique.TDS_PICTURE);
            expando_security.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SECURITY);
            expando_other.Text = MultiLanguage.GetText(MultiLanUnique.TDS_OTHER);

            //grbBasic.GroupTitle = MultiLanguage.GetText(MultiLanUnique.TDS_BASIC);
            chkAutoUnique.Text = MultiLanguage.GetText(MultiLanUnique.TDS_UNIQUEID_EQUAL_USERID);
            chkAutoUpload.Text = MultiLanguage.GetText(MultiLanUnique.TDS_AUTO_LOGUPLOAD);
            chkSaveOnlySucces.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SAVE_SUCCESSLOG);
            chkSaveDoorEvent.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NORMAL_DOOREVENT);
            chkAutoSyncUser.Text = MultiLanguage.GetText(MultiLanUnique.TDS_AUTO_USERDOWN);
            chkAutoSyncUserOnlyConnTerminal.Text = MultiLanguage.GetText(MultiLanUnique.TDS_AUTO_ONLY_CONNTERMINAL);
            chkMngBlacklist.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SET_BLACKLIST);
            chkIncludeAuthData.Text = MultiLanguage.GetText(MultiLanUnique.TDC_INCLUDE_AUTH_DATA);
            chkOverwirteUser.Text = MultiLanguage.GetText(MultiLanUnique.TDS_USER_OVERWRITE);
            chkTransPicture.Text = MultiLanguage.GetText(MultiLanUnique.TDC_TRANS_PICTURE);
            chkEncryptedPacket.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ENCRYPTED_PACKET);
            chkEncryptedUser.Text = MultiLanguage.GetText(MultiLanUnique.TDS_USERINFO_ENCTRPTION);
            chkAdminRestrict.Text = MultiLanguage.GetText(MultiLanUnique.TDC_USE_ADMIN_RESTRICT);
            chkDefaultNotAccess.Text = MultiLanguage.GetText(MultiLanUnique.TDC_DEFAULT_NOT_ACCESS);
            chkLoginUniqueID.Text = MultiLanguage.GetText(MultiLanUnique.TDS_LOGIN_UNIQUEID);

            lblLanguage.Text = MultiLanguage.GetText(MultiLanUnique.TDC_LANGUAGE);

            lblBlockingTime.Text = MultiLanguage.GetText(MultiLanUnique.TDC_BLOCKING_TIME);

            grbTerminal.GroupTitle = MultiLanguage.GetText(MultiLanUnique.TDS_TERMINAL_TCPIP_SETTING);
            lblTerminalPort.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TCPPORT);
            lblPollingTime.Text = MultiLanguage.GetText(MultiLanUnique.TDC_POLLING_INTERVAL);

            grbCipher.GroupTitle = MultiLanguage.GetText(MultiLanUnique.TDC_SET_CIPHER);
            lblTidLength.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TERMINALID_LENGTH);
            lblUidLength.Text = MultiLanguage.GetText(MultiLanUnique.TDS_USERID_LENGTH);
            lblUniqueLength.Text = MultiLanguage.GetText(MultiLanUnique.TDS_UNIQUEID_LENGTH);
            chkVidRange.Text = MultiLanguage.GetText(MultiLanUnique.TDS_VISITORID_RANGE);

            grbDataSavePeriod.GroupTitle = MultiLanguage.GetText(MultiLanUnique.TDC_DATASAVEPERIOD);
            lblAccSaveDays.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ACCESSLOGDAYS);
            lblLogSaveDays.Text = MultiLanguage.GetText(MultiLanUnique.TDC_EVENTLOGDAYS);
            lblTCmdSaveDays.Text = MultiLanguage.GetText(MultiLanUnique.TDC_CMDDOWNDAYS);

            btnResetConnInfo.Text = MultiLanguage.GetText(MultiLanUnique.TDC_RESET_SERVER_CONNECT);

            expando_picture.Text = MultiLanguage.GetText(MultiLanUnique.TDS_PICTURE_INFO);
            lblPicturePath.Text = MultiLanguage.GetText(MultiLanUnique.TDS_PICTURE_PATH);
            lblPicturePath2.Text = MultiLanguage.GetText(MultiLanUnique.TDS_JPEG_PICTURE_PATH);

            lblMainLogoPath.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MAINLOGOPATH);

            btnDeleteLogoPic.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DELETE);

            //checkFaceServerAuth.Text = MultiLanguage.GetText(MultiLanUnique.TDS_USE_FACESERVER);

            //#Elevator
            grbElevatorFloor.GroupTitle = MultiLanguage.GetText(MultiLanUnique.TDC_ELEVATOR_FLOORS_SETTING);
            lblbasement.Text = MultiLanguage.GetText(MultiLanUnique.TDC_BASEMENT_FLOOR_COUNT);
            lblGround.Text = MultiLanguage.GetText(MultiLanUnique.TDS_GROUND_FLOOR_COUNT);
            //~#Elevator
        }

        public void InitFont(Font font)
        {
            this.Font = font;
            //grbBasic.Font = font;
            expando_user.Font = font;
            expando_auth.Font = font;
            expando_door.Font = font;
            expando_export.Font = font;
            expando_access.Font = font;
            expando_picture.Font = font;
            expando_security.Font = font;
            expando_other.Font = font;

            grbTerminal.Font = font;
            grbCipher.Font = font;
            grbDataSavePeriod.Font = font;
            taskPane1.Font = font;
        }

        public void InitData()
        { }

        public void Destroy()
        {
        }
        #endregion

        private void btnResetConnInfo_Click(object sender, EventArgs e)
        {
            string strQ;
            strQ = "DELETE from tConnectServer";
            byte retVal = SocketManager.UDBClient.dbExecuteQuery(strQ);
            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_PROCESS));
            }
            else
            {
                MessageBoxEx.Show("[D:tConnectServer] Fail to delete Server Connect Log");
            }
        }

        private void btnDDNS_Click(object sender, EventArgs e)
        {
            SetDDNSFm dlg = new SetDDNSFm();
            dlg.ShowDialog();
        }

        private void chkAutoUnique_CheckedChanged(object sender, EventArgs e)
        {
            m_config.uniquetype = chkAutoUnique.Checked ? 1 : 0;
            UpdateConfigValue();
        }

        private void chkAutoUpload_CheckedChanged(object sender, EventArgs e)
        {
            m_config.autoup = chkAutoUpload.Checked ? 1 : 0;
            UpdateConfigValue();
        }

        private void chkSaveOnlySucces_CheckedChanged(object sender, EventArgs e)
        {
            m_config.savemode = chkSaveOnlySucces.Checked ? 1 : 0;
            UpdateConfigValue();
        }

        private void chkSaveDoorEvent_CheckedChanged(object sender, EventArgs e)
        {
            m_config.doorevent = chkSaveDoorEvent.Checked ? 1 : 0;
            UpdateConfigValue();
        }

        private void chkOverwirteUser_CheckedChanged(object sender, EventArgs e)
        {
            m_config.IsUserOverwrite = chkOverwirteUser.Checked ? 1 : 0;
            UpdateConfigValue();
        }

        private void chkTransPicture_CheckedChanged(object sender, EventArgs e)
        {
            m_config.transPicture = chkTransPicture.Checked ? 1 : 0;
            UpdateConfigValue();
        }

        private void chkAutoSyncUser_CheckedChanged(object sender, EventArgs e)
        {
            m_config.autodown = chkAutoSyncUser.Checked ? 1 : 0;
            chkAutoSyncUserOnlyConnTerminal.Enabled = chkAutoSyncUser.Checked;
            UpdateConfigValue();
        }

        private void chkAutoSynUserOnlyConnTerminal_CheckedChanged(object sender, EventArgs e)
        {
            m_config.autoSynUserOnlyConnTerminal = chkAutoSyncUserOnlyConnTerminal.Checked ? 1 : 0;
            UpdateConfigValue();
        }

        private void chkMngBlacklist_CheckedChanged(object sender, EventArgs e)
        {
            m_config.blacklist = chkMngBlacklist.Checked ? 1 : 0;
            UpdateConfigValue();
        }

        private void chkIncludeAuthData_CheckedChanged(object sender, EventArgs e)
        {
            m_config.authdata = chkIncludeAuthData.Checked ? 1 : 0;
            UpdateConfigValue();
        }

        private void chkEncryptedPacket_CheckedChanged(object sender, EventArgs e)
        {
            m_config.encryptedPacket = chkEncryptedPacket.Checked ? 1 : 0;
            UpdateConfigValue();
        }

        private void chkEncryptedUser_CheckedChanged(object sender, EventArgs e)
        {
            m_config.encryptedUserinfo = chkEncryptedUser.Checked ? 1 : 0;
            UpdateConfigValue();
        }

        private void chkAdminRestrict_CheckedChanged(object sender, EventArgs e)
        {
            m_config.adminRestrict = chkAdminRestrict.Checked ? 1 : 0;
            UpdateConfigValue();
        }

        private void chkDefaultNotAccess_CheckedChanged(object sender, EventArgs e)
        {
            m_config.defNotAccess = chkDefaultNotAccess.Checked ? 1 : 0;
            UpdateConfigValue();
        }

        private void chkLoginUniqueID_CheckedChanged(object sender, EventArgs e)
        {
            m_config.LoginAsUniqueID = chkLoginUniqueID.Checked ? 1 : 0;
            UpdateConfigValue();
        }

        private void txtBlockingTime_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtBlockingTime.Text))
            {
                m_config.blockingTime = 0;
            }
            else
            {
                m_config.blockingTime = Convert.ToInt32(txtBlockingTime.Text);
            }

            UpdateConfigValue();
        }

        private void btnFindPicture_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog dlg = new FolderBrowserDialog();
            dlg.SelectedPath = m_config.picturepath;

            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                txtPicturePath.Text = dlg.SelectedPath;
                m_config.picturepath = txtPicturePath.Text;
                UpdateConfigValue();
            }
        }

        private void btnFindPicture2_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog fb = new FolderBrowserDialog();
            fb.SelectedPath = m_config.picturepath2;

            if (fb.ShowDialog(this) == DialogResult.OK)
            {
                txtPicturePath2.Text = fb.SelectedPath;
                m_config.picturepath2 = txtPicturePath2.Text;
                UpdateConfigValue();
            }
        }

        private void txtPicturePath_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtPicturePath.Text))
                txtPicturePath.Text = " ";
            m_config.picturepath = txtPicturePath.Text;
            UpdateConfigValue();
        }

        private void txtPicturePath2_TextChanged(object sender, EventArgs e)
        {
            m_config.picturepath2 = txtPicturePath2.Text;
            UpdateConfigValue();
        }

        private void btnFindMainLogoPath_Click(object sender, EventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "Bitmap (*.bmp)|*.bmp|JPEG (*.jpg)|*.jpg|EMF-Plus (*.emf)|*.emf|EMF-Dual (*.emf)|*.emf|EMF (*.emf)|*.emf|PNG (*.png)|*.png|GIF (*.gif)|*.gif|TIFF (*.tif)|*.tif |All file(*.*)|*.*";
            dlg.FilterIndex = 2;

            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                FileStream fs = new FileStream(dlg.FileName, FileMode.Open, FileAccess.Read);
                Bitmap nimg = new Bitmap(fs);
                Bitmap newImage = new Bitmap(248, 124);
                using (Graphics gr = Graphics.FromImage(newImage))
                {
                    gr.SmoothingMode = SmoothingMode.HighQuality;
                    gr.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    gr.PixelOffsetMode = PixelOffsetMode.HighQuality;
                    gr.DrawImage(nimg, new Rectangle(0, 0, 248, 124));
                }
                pic_LogoPicture.Image = newImage;
                MemoryStream ms = new MemoryStream();
                newImage.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                byte[] tmpArr = ms.ToArray();
                byte[] imgArr = new byte[tmpArr.Length + 4];
                byte[] imgArrSize = new byte[4];
                Common.memcpy(imgArrSize, 0, tmpArr.Length);
                Common.memcpy(imgArr, 0, imgArrSize, 0, imgArrSize.Length);
                Common.memcpy(imgArr, 4, tmpArr, 0, tmpArr.Length);
                m_config.MainLogoData = imgArr;
                UpdateConfigValue();
            }
        }

        private void btnDeleteLogoPic_Click(object sender, EventArgs e)
        {
            pic_LogoPicture.Image = global::unis.presentation.Properties.Resources.img_callman;
            m_config.MainLogoData = new byte[0];
            UpdateConfigValue();
        }

        private void txtTerminalPort_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtTerminalPort.Text))
            {
                m_config.tSockPort = 9870;
            }
            else
            {
                m_config.tSockPort = Convert.ToInt32(txtTerminalPort.Text);
            }
            UpdateConfigValue();
        }

        private void txtPollingtime_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtPollingtime.Text))
            {
                m_config.polltime = 10;
            }
            else
            {
                m_config.polltime = Convert.ToInt32(txtPollingtime.Text);
            }

            UpdateConfigValue();
        }

        private void txtTidLength_TextChanged(object sender, EventArgs e)
        {
            if (txtTidLength.Text == "0")
                txtTidLength.Text = "1";
            else if (!string.IsNullOrEmpty(txtTidLength.Text))
            {
                if (Convert.ToInt32(txtTidLength.Text) > 8)
                    txtTidLength.Text = "8";
            }
           UpdateConfigValue();
        }

        private void txtUidLength_TextChanged(object sender, EventArgs e)
        {
            if (Convert.ToInt32(txtUidLength.Text) < 2)
                txtUidLength.Text = "2";

            else if (!string.IsNullOrEmpty(txtUidLength.Text))
            {
                if (Convert.ToInt32(txtUidLength.Text) > 9)
                    txtUidLength.Text = "9";
            }
            UpdateConfigValue();
        }

        private void txtUniqueLength_TextChanged(object sender, EventArgs e)
        {
            if (txtUniqueLength.Text == "0")
                txtUniqueLength.Text = "1";
            else if (!string.IsNullOrEmpty(txtUniqueLength.Text))
            {
                if (Convert.ToInt32(txtUniqueLength.Text) > 20)
                    txtUniqueLength.Text = "20";
            }
            UpdateConfigValue();
        }

        private void chkVidRange_CheckedChanged(object sender, EventArgs e)
        {
            m_config.useVid = chkVidRange.Checked ? 1 : 0;
            UpdateConfigValue();
            txtMinVid.Enabled = chkVidRange.Checked;
            lblFromTo.Enabled = chkVidRange.Checked;
            txtMaxVid.Enabled = chkVidRange.Checked;
        }


        private void txtMinVid_KeyPress(object sender, KeyPressEventArgs e)
        {
            return;
            //int nMinVid = string.IsNullOrEmpty(txtMinVid.Text) ? 0 : Convert.ToInt32(txtMinVid.Text);
            //int nMaxVid = string.IsNullOrEmpty(txtMaxVid.Text) ? 0 : Convert.ToInt32(txtMaxVid.Text);

            //if (nMinVid <= 0)
            //{
            //    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_VISITORAREA));
            //    txtMinVid.Focus();
            //}
            //if (nMinVid > Global.MAX_USERIDNUM)
            //{
            //    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_VISITORAREA));
            //    txtMinVid.Focus();
            //}
            //if (nMinVid > nMaxVid)
            //{
            //    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_VISITORAREA));
            //    txtMinVid.Focus();
            //}


            //if (txtMinVid.Text.Length > Convert.ToInt32(txtUidLength.Text))
            //{
            //    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_VISITORAREA));
            //    txtMinVid.Focus();
            //}

            //if (txtMaxVid.Text.Length > Convert.ToInt32(txtUidLength.Text))
            //{
            //    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_VISITORAREA));
            //    txtMaxVid.Focus();
            //}
        }

        private void txtMinVid_TextChanged(object sender, EventArgs e)
        {
            int nMinVid = string.IsNullOrEmpty(txtMinVid.Text) ? 0 : Convert.ToInt32(txtMinVid.Text);

            m_config.minVid = nMinVid;
            UpdateConfigValue();
        }

        private void txtMaxVid_TextChanged(object sender, EventArgs e)
        {
            int nMaxVid = string.IsNullOrEmpty(txtMaxVid.Text) ? 0 : Convert.ToInt32(txtMaxVid.Text);

            m_config.maxVid = nMaxVid;
            UpdateConfigValue();
        }


        private void txtAccSaveDays_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtAccSaveDays.Text))
            {
                m_config.accesslogdays = 0;
                txtAccSaveDays.Text = "0";
            }
            else
            {
                m_config.accesslogdays = Convert.ToInt32(txtAccSaveDays.Text);
                if (m_config.accesslogdays > 50000)
                {
                    m_config.accesslogdays = 50000;
                    txtAccSaveDays.Text = "50000";
                }
            }
            UpdateConfigValue();
        }

        private void txtLogSaveDays_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtLogSaveDays.Text))
            {
                m_config.eventlogdays = 0;
                txtLogSaveDays.Text = "0";
            }
            else
            {
                m_config.eventlogdays = Convert.ToInt32(txtLogSaveDays.Text);
                if (m_config.eventlogdays > 5000)
                {
                    m_config.eventlogdays = 5000;
                    txtLogSaveDays.Text = "5000";
                }
            }
            UpdateConfigValue();
        }

        private void txtTCmdSaveDays_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtTCmdSaveDays.Text))
            {
                m_config.cmddowndays = 0;
                txtTCmdSaveDays.Text = "0";
            }
            else
            {
                m_config.cmddowndays = Convert.ToInt32(txtTCmdSaveDays.Text);
                if (m_config.cmddowndays > 5000)
                {
                    m_config.cmddowndays = 5000;
                    txtTCmdSaveDays.Text = "5000";
                }
            }
            UpdateConfigValue();
        }

        private void cbbLanguage_SelectedIndexChanged(object sender, EventArgs e)
        {
            m_config.Language = cbbLanguage.SelectedIndex;
            UpdateConfigValue();
        }

        private void UpdateConfigValue()
        {
            if (SystemConfig.ServerConfig.Gerneral.uniquetype != m_config.uniquetype
                || SystemConfig.ServerConfig.Gerneral.autoup != m_config.autoup
                || SystemConfig.ServerConfig.Gerneral.autoSynUserOnlyConnTerminal != m_config.autoSynUserOnlyConnTerminal
                || SystemConfig.ServerConfig.Gerneral.savemode != m_config.savemode
                || SystemConfig.ServerConfig.Gerneral.doorevent != m_config.doorevent
                || SystemConfig.ServerConfig.Gerneral.IsUserOverwrite != m_config.IsUserOverwrite
                || SystemConfig.ServerConfig.Gerneral.transPicture != m_config.transPicture
                || SystemConfig.ServerConfig.Gerneral.autodown != m_config.autodown
                || SystemConfig.ServerConfig.Gerneral.blacklist != m_config.blacklist
                || SystemConfig.ServerConfig.Gerneral.authdata != m_config.authdata
                || SystemConfig.ServerConfig.Gerneral.encryptedPacket != m_config.encryptedPacket
                || SystemConfig.ServerConfig.Gerneral.encryptedUserinfo != m_config.encryptedUserinfo
                || SystemConfig.ServerConfig.Gerneral.adminRestrict != m_config.adminRestrict
                || SystemConfig.ServerConfig.Gerneral.defNotAccess != m_config.defNotAccess
                || SystemConfig.ServerConfig.Gerneral.blockingTime != m_config.blockingTime
                || SystemConfig.ServerConfig.Gerneral.picturepath != m_config.picturepath
                || SystemConfig.ServerConfig.Gerneral.picturepath2 != m_config.picturepath2
                || SystemConfig.ServerConfig.Gerneral.tSockPort != m_config.tSockPort
                || SystemConfig.ServerConfig.Gerneral.polltime != m_config.polltime
                || (string.IsNullOrEmpty(txtTidLength.Text) ? 4 : Convert.ToInt32(txtTidLength.Text)) != SystemConfig.ServerConfig.tidCipher
                || (string.IsNullOrEmpty(txtUidLength.Text) ? 8 : Convert.ToInt32(txtUidLength.Text)) != SystemConfig.ServerConfig.uidCipher
                || (string.IsNullOrEmpty(txtUniqueLength.Text) ? 20 : Convert.ToInt32(txtUniqueLength.Text)) != SystemConfig.ServerConfig.uniqueCipher
                || SystemConfig.ServerConfig.Gerneral.useVid != m_config.useVid
                || SystemConfig.ServerConfig.Gerneral.minVid != m_config.minVid
                || SystemConfig.ServerConfig.Gerneral.maxVid != m_config.maxVid
                || SystemConfig.ServerConfig.Gerneral.accesslogdays != m_config.accesslogdays
                || SystemConfig.ServerConfig.Gerneral.eventlogdays != m_config.eventlogdays
                || SystemConfig.ServerConfig.Gerneral.cmddowndays != m_config.cmddowndays
                || SystemConfig.ServerConfig.Gerneral.Language != m_config.Language
                || SystemConfig.ServerConfig.Gerneral.GetLogoImage() != m_config.GetLogoImage()
                || SystemConfig.ServerConfig.Gerneral.LoginAsUniqueID != m_config.LoginAsUniqueID
                //|| SystemConfig.ServerConfig.Gerneral.FaceServerAuth != m_config.FaceServerAuth
                
                //#Elevator
                || SystemConfig.ServerConfig.Gerneral.BasementFloorCount != m_config.BasementFloorCount
                || SystemConfig.ServerConfig.Gerneral.GroundFloorCount != m_config.GroundFloorCount
                //~#Elevator

                )
            {
                if (onUpdate != null) onUpdate(true, m_config); // 기존 설정값 변경됨
            }
            else
            {
                if (onUpdate != null) onUpdate(false, m_config); // 기존 설정값 변경 안됨
            }
        }



        private void chkAutoUnique_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_SAME_IDUNIQUE);
        }

        private void chkAutoUpload_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_AUTOUPLOAD);
        }

        private void chkAutoSynUserOnlyConnTerminal_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_AUTOSYNCUSER_ONLYCONNTERMINAL);
        }

        private void chkSaveOnlySucces_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_SAVEONLYSUCCESS);
        }

        private void chkSaveDoorEvent_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_SAVEDOOREVENT);
        }

        private void chkOverwirteUser_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_OVERWRITEUSER);
        }

        private void chkTransPicture_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_TRANSPICTURE);
        }

        private void chkAutoSyncUser_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_AUTOSYNCUSER);
        }

        private void chkMngBlacklist_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_BLACKLISTMNG);
        }

        private void chkIncludeAuthData_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_INCLUDEAUTHDATA);
        }

        private void chkEncryptedPacket_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_ENCRYPTEDPACKET);
        }

        private void chkEncryptedUser_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_ENCRYPTEDUSER);
        }

        private void chkAdminRestrict_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_ADMINRESTRICT);
        }

        private void chkDefaultNotAccess_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_DEFAULTNOTACCESS);
        }

        private void txtBlockingTime_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_BLOCKINGTIME);
        }

        private void txtPicturePath_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_PIC1PATH);
        }

        private void txtPicturePath2_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_PIC2PATH);
        }

        private void btnResetConnInfo_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_RESETCONNECT);
        }

        private void btnDDNS_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_DDNS);
        }

        private void txtTerminalPort_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_TERMINAL_PORT);
        }

        private void txtPollingtime_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_TERMINAL_POLLTIME);
        }

        private void txtTidLength_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_TERMINAL_IDLENTH);
        }

        private void txtUidLength_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_USER_IDLENTH);
        }

        private void txtUniqueLength_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_UNIQUE_LENTH);
        }

        private void chkVidRange_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_VISITOR_IDRANGE);
        }

        private void txtMinVid_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_VISITOR_IDRANGE);
        }

        private void txtMaxVid_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_VISITOR_IDRANGE);
        }

        private void txtAccSaveDays_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_AUTHLOGSTORDAYS);
        }

        private void txtLogSaveDays_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_EVENTLOGSTORDAYS);
        }

        private void txtTCmdSaveDays_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_TCOMMANDSTORDAYS);
        }

        private void cbbLanguage_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_SERVERLANGUAGE);
        }

        private void chkLoginUniqueID_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_LOGIN_UNIQUE);
        }

        private void ucServerGeneral_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = "";
        }

        private void txtBasement_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtBasement.Text))
            {
                m_config.BasementFloorCount = 0;
                txtBasement.Text = "0";
            }
            else
            {
                m_config.BasementFloorCount = Convert.ToInt32(txtBasement.Text);

                if(m_config.BasementFloorCount + m_config.GroundFloorCount > 64)
                {
                    m_config.BasementFloorCount = 64 - m_config.GroundFloorCount;
                    txtBasement.Text = m_config.BasementFloorCount.ToString();
                }
                else if (m_config.BasementFloorCount > 30)
                {
                    m_config.BasementFloorCount = 30;
                    txtBasement.Text = "30";
                }
            }
            UpdateConfigValue();
        }

        private void txtGround_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtGround.Text))
            {
                m_config.GroundFloorCount = 0;
                txtGround.Text = "0";
            }
            else
            {
                m_config.GroundFloorCount = Convert.ToInt32(txtGround.Text);

                if (m_config.GroundFloorCount + m_config.BasementFloorCount > 64)
                {
                    m_config.GroundFloorCount = 64 - m_config.BasementFloorCount;
                    txtGround.Text = m_config.GroundFloorCount.ToString();
                }
                else if (m_config.GroundFloorCount > 64)
                {
                    m_config.GroundFloorCount = 64;
                    txtGround.Text = "64";
                }
            }
            UpdateConfigValue();
        }

       

     

      
      

        ////황덕하: 서버얼굴인증 테스트
        //private void btnFindSerial_Click(object sender, EventArgs e)
        //{
        //    OpenFileDialog ofd = new OpenFileDialog();
        //    ofd.Filter = "SerialNumber (*.sn)|*.sn";
        //    ofd.FilterIndex = 1;

        //    string strSerial = "";
        //    if (ofd.ShowDialog(this) == DialogResult.OK)
        //    {
        //        FileStream fs = new FileStream(ofd.FileName, FileMode.Open);
            
        //        using (System.IO.StreamReader reader = new System.IO.StreamReader(fs))
        //        {
        //            strSerial = reader.ReadLine();
        //        }
        //        fs.Close();
        //    }

        //    if(strSerial.Length > 0)
        //    {
        //        strSerial = strSerial.Replace("-", "");
        //        txtSerial1.Text = strSerial.Substring(0, 4);
        //        txtSerial2.Text = strSerial.Substring(4, 4);
        //        txtSerial3.Text = strSerial.Substring(8, 4);
        //        txtSerial4.Text = strSerial.Substring(12, 4);
        //        txtSerial5.Text = strSerial.Substring(16, 4);
        //        txtSerial6.Text = strSerial.Substring(20, 4);
        //        txtSerial7.Text = strSerial.Substring(24, 4);
        //        txtSerial8.Text = strSerial.Substring(28, 4);

        //        m_config.FaceSerial = strSerial;
        //    }
        //    else
        //    {
        //        m_config.FaceSerial = "";
        //    }

        //    //UpdateConfigValue();
        //    onUpdate(true, m_config); // 기존 설정값 변경됨
        //}

        //private void checkFaceServerAuth_MouseEnter(object sender, EventArgs e)
        //{
        //    lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_FACESERVERAUTH);
        //}

        //private void checkFaceServerAuth_CheckedChanged(object sender, EventArgs e)
        //{
        //    m_config.FaceServerAuth = checkFaceServerAuth.Checked ? 1 : 0;
        //    UpdateConfigValue();
        //}

        //private void btnFindSerial_MouseEnter(object sender, EventArgs e)
        //{
        //    lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_FACESERIALPATH);
        //}
    }
}
