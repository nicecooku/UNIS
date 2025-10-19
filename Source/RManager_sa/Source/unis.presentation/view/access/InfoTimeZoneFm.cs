using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

using unis.datamodel;
using unis.common;
using unis.socket;
using unis.socket.client;
using System.Collections;
using unis.controls;

namespace unis.presentation.view.access
{
#if _UNIS_BASIC
    public partial class InfoTimeZoneFm : BasicStyle3Fm_Basic
#else
    public partial class InfoTimeZoneFm : BasicStyle3Fm
#endif
    {
        public delegate void UpdateDelegate(string code, string name);
        public event UpdateDelegate onUpdate;

        //public delegate void Update_GetDataFromDBDelegate(int nTab);
        //public event Update_GetDataFromDBDelegate upDlg_onUpdate_GetDataFromDB;

        public string m_strCode;

        SocketFunction m_sockFunc = new SocketFunction();

        string[] strTimeArray = new string[12];
        byte[] m_Timezone = new byte[60];

        int m_nSliderCount;
        int m_nAuthTypeSelectCount = 0;

        List<controls.StartEndTimeControl> m_listTextBox = new List<controls.StartEndTimeControl>();

        public InfoTimeZoneFm()
        {
            InitializeComponent();
        }

        private void InfoTimeZoneFm_Load(object sender, EventArgs e)
        {

            cbAndOr.Items.Add(Global.AUTHTYPE_OR);
            cbAndOr.Items.Add(Global.AUTHTYPE_AND);

            cbAndOr.SelectedIndex = 0;


            //            // 인증방법            
            //            cbbAuthType.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_NOTUSE));
            //            cbbAuthType.Items.Add(Global.AUTHTYPE_01_FP);
            //            cbbAuthType.Items.Add(Global.AUTHTYPE_02_FP_CARD);
            //            cbbAuthType.Items.Add(Global.AUTHTYPE_03_PW);
            //            cbbAuthType.Items.Add(Global.AUTHTYPE_04_CD);
            //            cbbAuthType.Items.Add(Global.AUTHTYPE_05_CD_OR_FP);
            //            cbbAuthType.Items.Add(Global.AUTHTYPE_06_CD_AND_FP);
            //            cbbAuthType.Items.Add(Global.AUTHTYPE_07_CD_OR_PW);
            //            cbbAuthType.Items.Add(Global.AUTHTYPE_08_CD_AND_PW);
            //            cbbAuthType.Items.Add(Global.AUTHTYPE_09_ID_OR_CD_AND_FP);
            //            cbbAuthType.Items.Add(Global.AUTHTYPE_10_ID_OR_CD_AND_PW);
            //            cbbAuthType.Items.Add(Global.AUTHTYPE_11_FP_AND_PW);
            //            cbbAuthType.Items.Add(Global.AUTHTYPE_12_FP_OR_PW);
            //            cbbAuthType.Items.Add(Global.AUTHTYPE_13_CD_AND_PW_AND_FP);

            //#if _AC7000
            //            cbbAuthType.Items.Add(Global.AUTHTYPE_14_FA);
            //            cbbAuthType.Items.Add(Global.AUTHTYPE_15_FA_OR_PW);
            //            cbbAuthType.Items.Add(Global.AUTHTYPE_16_CD_OR_FA);
            //            cbbAuthType.Items.Add(Global.AUTHTYPE_17_FP_OR_FA);
            //            cbbAuthType.Items.Add(Global.AUTHTYPE_18_CD_OR_FP_OR_FA);
            //            cbbAuthType.Items.Add(Global.AUTHTYPE_19_CD_AND_FA);
            //            cbbAuthType.Items.Add(Global.AUTHTYPE_20_ID_FA_OR_CD_FA);
            //            cbbAuthType.Items.Add(Global.AUTHTYPE_21_FP_AND_FA);
            //            cbbAuthType.Items.Add(Global.AUTHTYPE_22_FA_AND_PW);
            //            cbbAuthType.Items.Add(Global.AUTHTYPE_23_CD_AND_FP_AND_FA);
            //            cbbAuthType.Items.Add(Global.AUTHTYPE_24_CD_AND_FA_AND_PW);
            //            cbbAuthType.Items.Add(Global.AUTHTYPE_25_FP_AND_FA_AND_PW);
            //            cbbAuthType.Items.Add(Global.AUTHTYPE_26_CD_AND_FP_AND_FA_AND_PW);
            //#endif
            //            cbbAuthType.SelectedIndex = 0;



            m_listTextBox.Add(txtTimeRange1);
            m_listTextBox.Add(txtTimeRange2);
            m_listTextBox.Add(txtTimeRange3);
            m_listTextBox.Add(txtTimeRange4);
            m_listTextBox.Add(txtTimeRange5);
            m_listTextBox.Add(txtTimeRange6);
            m_listTextBox.Add(txtTimeRange7);
            m_listTextBox.Add(txtTimeRange8);
            m_listTextBox.Add(txtTimeRange9);
            m_listTextBox.Add(txtTimeRange10);
            m_listTextBox.Add(txtTimeRange11);
            m_listTextBox.Add(txtTimeRange12);

            btnClear.PerformClick();
            m_nSliderCount = 0;
            GetTimeZoneCodeList();

            //버튼 초기화
            chkFP.Checked = false;
            chkFPCard.Checked = false;
            chkPW.Checked = false;
            chkCard.Checked = false;
            chkFace.Checked = false;
            chkIris.Checked = false;
            chkMobileKey.Checked = false;
            cbAndOr.SelectedIndex = 0;

            cbbTimeZoneCode.Text = m_strCode;
        }

        public override void InitControlText()
        {
            base.InitControlText();

            this.Text = MultiLanguage.GetText(MultiLanUnique.TDT_ADD_AC_TIMEZONE);
            BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_ACCESS_TIMEZONE_INFO);

            btnApply.Text = MultiLanguage.GetText(MultiLanUnique.TDM_APPLY);
            btnClose.Text = MultiLanguage.GetText(MultiLanUnique.TDM_CLOSE);
            btnClear.Text = MultiLanguage.GetText(MultiLanUnique.TDS_INITIALIZATION);
            lblCode.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CODE);
            lblName.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);
            grbAuthType.Text = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_TYPE);
            grbTimeInfo.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SETTIME);

            chkTimeZone1.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ST_TIMEZONE1);
            chkTimeZone2.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ST_TIMEZONE2);
            chkTimeZone3.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ST_TIMEZONE3);
            chkTimeZone4.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ST_TIMEZONE4);
            chkTimeZone5.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ST_TIMEZONE5);
            chkTimeZone6.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ST_TIMEZONE6);
            chkTimeZone7.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ST_TIMEZONE7);
            chkTimeZone8.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ST_TIMEZONE8);
            chkTimeZone9.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ST_TIMEZONE9);
            chkTimeZone10.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ST_TIMEZONE10);
            chkTimeZone11.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ST_TIMEZONE11);
            chkTimeZone12.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ST_TIMEZONE12);

            lblCombination.Text = MultiLanguage.GetText(MultiLanUnique.TDC_COMBINATION);
            chkFP.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FINGERPRINT);
            chkFPCard.Text = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE2);
            chkPW.Text = MultiLanguage.GetText(MultiLanUnique.TDS_PASSWORD);
            chkCard.Text = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE3);
            chkFace.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FACE);
            chkIris.Text = MultiLanguage.GetText(MultiLanUnique.TDS_IRIS);
            chkMobileKey.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MOBILEKEY);

        }

        public override void InitFont()
        {
            base.InitFont();

            btnClear.Font = base.Font;
            btnApply.Font = Font;
            btnClear.Font = Font;
#if _UNIS_BASIC
            btnClear.BackColor = System.Drawing.Color.FromArgb(55, 66, 185);
            btnClear.ButtonColor = System.Drawing.Color.FromArgb(55, 66, 185);
            btnClear.ButtonDownColor = System.Drawing.Color.FromArgb(102, 158, 255);
            btnClear.ButtonTextDownColor = System.Drawing.Color.FromArgb(0, 0, 0);
#endif
        }


        private void GetTimeZoneCodeList()
        {
            cbbTimeZoneCode.Items.Clear();

            byte[] d_code = new byte[SIZE.CODE4 + 1];
            byte[] l_code = new byte[4];

            string sCode = "";

            try
            {
                byte retVal = SocketManager.UDBClient.dbFetchRead("cTimezone", 1, "",
                    "C_Code", UDBClient.DefColType.COL_CHAR, d_code, d_code.Length, l_code);

                if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    while (SocketManager.UDBClient.dbFetchGet() == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        sCode = Common.GetString(d_code, 0, BitConverter.ToInt32(l_code, 0));
                        if (!sCode.Equals(Global.NONE_DEFINED))
                        {
                            cbbTimeZoneCode.Items.Add(sCode);
                        }
                    }
                }
            }
            catch { }
            finally
            {
                SocketManager.UDBClient.dbFetchEnd();
            }
        }

        private void cbCode_SelectedIndexChanged(object sender, EventArgs e)
        {
            string strCodeName = "";
            //string strCode;

            byte[] d_name = new byte[SIZE.NAME + 1];
            byte[] l_name = new byte[4];

            byte[] d_authvalue = new byte[4];
            byte[] l_authvalue = new byte[4];

            byte[] d_remark = new byte[SIZE.REMARK + 1];
            byte[] l_remark = new byte[4];

            string sCode = cbbTimeZoneCode.Text;

            string strCheckArray;
            string strCheck;

            string strQ = string.Format("where C_Code = '{0}'", sCode);
            byte retVal = SocketManager.UDBClient.dbRecordRead("cTimezone", 3, strQ,
                "C_Name", UDBClient.DefColType.COL_VCHAR, d_name, d_name.Length, l_name,
                "L_AuthValue", UDBClient.DefColType.COL_LONG, d_authvalue, d_authvalue.Length, l_authvalue,
                "C_Remark", UDBClient.DefColType.COL_VCHAR, d_remark, d_remark.Length, l_remark);

            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                txtName.Text = strCodeName = Common.GetString(d_name, 0, BitConverter.ToInt32(l_name, 0));
                int nAuthValue = Convert.ToInt32(BitConverter.ToInt32(d_authvalue, 0));

                AUTH_PROPERTY auth_property = new AUTH_PROPERTY();
                auth_property.SetByte(d_authvalue[0]);
                DisplayAuthProperty(auth_property);

                strCheckArray = Common.GetString(d_remark, 0, BitConverter.ToInt32(l_remark, 0));
                if (strCheckArray.Length > 0)
                {
                    for (int i = 0; i < 12; i++)
                    {

                        strCheck = strCheckArray.Substring(i * 3, 3);
                        nAuthValue = Convert.ToInt32(strCheck);
                        // 체크
                        foreach (Control item in grbTimeInfo.Controls)
                        {
                            //if (item is CheckBox)
                            if (item.Name == string.Format("chkTimeZone{0}", i + 1))
                            {
                                if (nAuthValue > 0)
                                    ((CheckBoxEx)item).Checked = true;
                                else
                                    ((CheckBoxEx)item).Checked = false;
                            }
                        }
                    }
                }
            }

            // 모바일카드 or 카드 적용 181102 otk
            if(chkMobileKey.Checked == true)
            {
                chkFPCard.Enabled = false;
            }

            byte[] d_Timezone = new byte[SIZE.DATEONLY + 1];
            byte[] l_Timezone = new byte[4];

            byte[] temp = new byte[2];
            strQ += " Order by C_Timezone";
            try
            {
                retVal = (byte)SocketManager.UDBClient.dbFetchRead("iTimezone", 1, strQ,
                    "C_Timezone", UDBClient.DefColType.COL_CHAR, d_Timezone, d_Timezone.Length, l_Timezone);

                string strRange = "";
                if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    InitTimeRage();

                    int hour1, min1;
                    int hour2, min2;
                    string strMsg;
                    while (SocketManager.UDBClient.dbFetchGet() == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        string strTemp = Common.GetString(d_Timezone, 0, BitConverter.ToInt32(l_Timezone, 0));
                        if (!string.IsNullOrEmpty(strTemp))
                        {
                            strRange = string.Format("{0}:{1}~{2}:{3}", strTemp.Substring(0, 2), strTemp.Substring(2, 2), strTemp.Substring(4, 2), strTemp.Substring(6, 2));
                            hour1 = Convert.ToInt32(strTemp.Substring(0, 2));
                            min1 = Convert.ToInt32(strTemp.Substring(2, 2));
                            hour2 = Convert.ToInt32(strTemp.Substring(4, 2));
                            min2 = Convert.ToInt32(strTemp.Substring(6, 2));

                            m_listTextBox[m_nSliderCount].Text = strRange;
                            ucTimeLine.SetValue(0, m_nSliderCount, hour1, min1, hour2, min2, out strMsg);
                            ucTimeLine.Refresh();
                            m_nSliderCount++;
                        }
                    }
                }
            }
            catch { }
            finally
            { SocketManager.UDBClient.dbFetchEnd(); }
        }

        private void btClear_Click(object sender, EventArgs e)
        {
            cbbTimeZoneCode.Text = "";
            txtName.Text = "";

            chkFP.Checked = false;
            chkFPCard.Checked = false;
            chkPW.Checked = false;
            chkCard.Checked = false;
            chkFace.Checked = false;
            chkIris.Checked = false;
            chkMobileKey.Checked = false;

            chkFP.Enabled = true;
            chkFPCard.Enabled = true;
            chkPW.Enabled = true;
            chkCard.Enabled = true;
            chkFace.Enabled = true;
            chkIris.Enabled = true;
            chkMobileKey.Enabled = true;

            chkTimeZone1.Checked = false;
            chkTimeZone2.Checked = false;
            chkTimeZone3.Checked = false;
            chkTimeZone4.Checked = false;
            chkTimeZone5.Checked = false;
            chkTimeZone6.Checked = false;
            chkTimeZone7.Checked = false;
            chkTimeZone8.Checked = false;
            chkTimeZone9.Checked = false;
            chkTimeZone10.Checked = false;
            chkTimeZone11.Checked = false;
            chkTimeZone12.Checked = false;

            InitTimeRage();
        }

        private void InitTimeRage()
        {
            string strTime = string.Format("00:00~00:00");
            ucTimeLine.Clear();
            //cbAuthType.SelectedIndex = 0;
            m_nSliderCount = 0;

            for (int i = 0; i < 12; i++)
            {
                strTimeArray[i] = "";
            }

            txtTimeRange1.Text = strTime;
            txtTimeRange2.Text = strTime;
            txtTimeRange3.Text = strTime;
            txtTimeRange4.Text = strTime;
            txtTimeRange5.Text = strTime;
            txtTimeRange6.Text = strTime;
            txtTimeRange7.Text = strTime;
            txtTimeRange8.Text = strTime;
            txtTimeRange9.Text = strTime;
            txtTimeRange10.Text = strTime;
            txtTimeRange11.Text = strTime;
            txtTimeRange12.Text = strTime;
        }

        private bool GetTimeZoneInfo()
        {
            try
            {
                string strTxt = "";
                string strDefaultTime = string.Format("00:00~00:00");

                int nCount = m_listTextBox.Count;
                for (int i = 0; i < nCount; i++)
                {
                    strTxt = m_listTextBox[i].Text;
                    if (strTxt.Equals(strDefaultTime) || strTxt.Length != 11)
                    {
                        m_Timezone[(i * 5) + 0] = 0x00;
                        m_Timezone[(i * 5) + 1] = 0x00;
                        m_Timezone[(i * 5) + 2] = 0x00;
                        m_Timezone[(i * 5) + 3] = 0x00;
                        m_Timezone[(i * 5) + 4] = 0x00;
                    }
                    else
                    {
                        m_Timezone[(i * 5) + 0] = 0x01;
                        m_Timezone[(i * 5) + 1] = (byte)Convert.ToInt32(strTxt.Substring(0, 2));
                        m_Timezone[(i * 5) + 2] = (byte)Convert.ToInt32(strTxt.Substring(3, 2));
                        m_Timezone[(i * 5) + 3] = (byte)Convert.ToInt32(strTxt.Substring(6, 2));
                        m_Timezone[(i * 5) + 4] = (byte)Convert.ToInt32(strTxt.Substring(9, 2));
                    }
                }
            }
            catch
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_ERROR_TIME));
                return false;
            }
            return true;
        }

        private void btOK_Click(object sender, EventArgs e)
        {
            //황덕하
            //if (cbbAuthType.SelectedIndex < 0)
            //{
            //    cbbAuthType.Focus();
            //    return;
            //}

            //if (cbbTimeZoneCode.Text == "0000")
            //{
            //    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_MSG_DEFAULTCODE), "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    return;
            //}

            if (!GetTimeZoneInfo())
                return;

            string strQ = "";

            byte[] d_code = new byte[SIZE.CODE4 + 1];
            byte[] l_code = new byte[4];
            string d_remark = "";
            byte[] l_remark = new byte[4];
            string sName = "";
            string strCode = "";

            int longSize = 4;
            int dFlag = 1;

            int d_authtype = 0;

            if (!CheckAuthTypeCount()) return;
            if (!CheckValidDateTimeInput()) return;

            if (!CheckCodeAndName(SIZE.CODE4, SIZE.NAME))
            {
                return;
            }

            strCode = cbbTimeZoneCode.Text;
            sName = txtName.Text;

            strQ = string.Format("where C_Code = '{0}'", cbbTimeZoneCode.Text);
            byte retVal = SocketManager.UDBClient.dbRecordRead("cTimezone", 1, strQ,
                "C_Code", UDBClient.DefColType.COL_CHAR, d_code, d_code.Length, l_code);

            //황덕하          //d_authtype = cbbAuthType.SelectedIndex;
            AUTH_PROPERTY auth_property = new AUTH_PROPERTY();
            auth_property.card = chkCard.Checked;
            auth_property.face = chkFace.Checked;
            auth_property.iris = chkIris.Checked;
            auth_property.finger = chkFP.Checked;
            auth_property.fpcard = chkFPCard.Checked;
            auth_property.mobilekey = chkMobileKey.Checked;
            auth_property.password = chkPW.Checked;

            if (cbAndOr.SelectedIndex == 1)
                auth_property.operation = true;
            else
                auth_property.operation = false;

            byte byAuthType = auth_property.GetByte();
            d_authtype = byAuthType;


            for (int i = 0; i < 12; i++)
            {
                //d_remark[i * 2] = string.Format("{0:00}", d_authtype);
                foreach (Control item in grbTimeInfo.Controls)
                {
                    if (item.Name == string.Format("chkTimeZone{0}", i + 1))
                    {
                        if (((CheckBoxEx)item).Checked)
                            d_remark += string.Format("{0:000}", d_authtype);
                        else
                            d_remark += "000";
                        break;
                    }
                }
                //d_remark += string.Format("{0:00}", d_authtype);
            }

            bool isInsert = false;
            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                //Update
                retVal = SocketManager.UDBClient.dbRecordUpdate("cTimezone", 4, strQ,
                    "C_Name", UDBClient.DefColType.COL_CHAR, sName, Common.GetLength(sName),
                    "L_Flag", UDBClient.DefColType.COL_LONG, dFlag, longSize,
                    "L_AuthValue", UDBClient.DefColType.COL_LONG, d_authtype, longSize,
                    "C_Remark", UDBClient.DefColType.COL_CHAR, d_remark, Common.GetLength(d_remark));
            }
            else if (retVal == (byte)UDBClient.DefRsp.RSP_NODATA)
            {
                isInsert = true;
                //Insert
                retVal = SocketManager.UDBClient.dbRecordWrite("cTimezone", 5,
                    "C_Code", UDBClient.DefColType.COL_CHAR, strCode, Common.GetLength(strCode),
                    "C_Name", UDBClient.DefColType.COL_VCHAR, sName, Common.GetLength(sName),
                    "L_Flag", UDBClient.DefColType.COL_LONG, dFlag, longSize,
                    "L_AuthValue", UDBClient.DefColType.COL_LONG, d_authtype, longSize,
                    "C_Remark", UDBClient.DefColType.COL_VCHAR, d_remark, Common.GetLength(d_remark));
            }

            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                retVal = SocketManager.UDBClient.dbRecordDelete("iTimezone", strQ);

                string sTimeZone;
                int sTime, eTime, sMinute, eMinute;

                for (int i = 0; i < 12; i++)
                {
                    sTime = m_Timezone[(i * 5) + 1];
                    sMinute = m_Timezone[(i * 5) + 2];
                    eTime = m_Timezone[(i * 5) + 3];
                    eMinute = m_Timezone[(i * 5) + 4];

                    if (m_Timezone[i * 5] == 0x01)
                    {
                        sTimeZone = string.Format("{0:d2}{1:d2}{2:d2}{3:d2}", sTime, sMinute, eTime, eMinute);

                        retVal = SocketManager.UDBClient.dbRecordWrite("iTimezone", 2,
                            "C_Code", UDBClient.DefColType.COL_CHAR, strCode, Common.GetLength(strCode),
                            "C_TimeZone", UDBClient.DefColType.COL_CHAR, sTimeZone, Common.GetLength(sTimeZone));
                    }
                }

                if (onUpdate != null)
                    onUpdate(strCode, sName);        //InitializeData();

                DBFunction dbFunc = new DBFunction();
                if (isInsert)
                {
                    cbbTimeZoneCode.Items.Add(strCode);                    
                    dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_ACCESS, LOG.DETAIL_TIMEZONE, LOG.PROC_INSERT, strCode);
                }
                else
                {
                    dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_ACCESS, LOG.DETAIL_TIMEZONE, LOG.PROC_MODIFY, strCode); 
                }

                m_sockFunc.BroadcastClientModify(JOB.CLASS_ACCESS, JOB.PROC_MODIFY, strCode, new CHANGED_USERDATA_PROPERTY_1(), new CHANGED_USERDATA_PROPERTY_2());
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_PROCESS), "", MessageBoxButtons.OK, MessageBoxIcon.Information);

                //btnClear.PerformClick();
            }
        }

        bool CheckCodeAndName(int nCodeLen, int nNameLen)
        {
            string strCode = cbbTimeZoneCode.Text;
            string strName = txtName.Text;

            if (strCode.Equals(Global.NONE_DEFINED))
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_MSG_DEFAULTCODE));
                cbbTimeZoneCode.Focus();
                return false;
            }

            if (nCodeLen == SIZE.CODE2 || nCodeLen == SIZE.CODE4)
            {
                if (!Common.IsRightCode(strCode, nCodeLen))
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_CODEINVALID));
                    cbbTimeZoneCode.Focus();
                    return false;
                }
            }
            else
            {
                if (!Common.IsRightCode(strCode, 0))
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_CODEINVALID));
                    cbbTimeZoneCode.Focus();
                    return false;
                }
            }

            if (strName.Length == 0 || Common.GetLength(strName) > SIZE.NAME)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_NAME));
                txtName.Focus();
                return false;
            }

            if (!CheckCodeLength(nCodeLen))
            {
                return false;
            }

            if (!CheckNameLength(nNameLen))
            {
                return false;
            }

            return true;
        }

        bool CheckCodeLength(int nSize)
        {
            string strCode;
            strCode = cbbTimeZoneCode.Text;

            if (strCode.Length > nSize)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_DATALENGTH));
                cbbTimeZoneCode.Focus();
                return false;
            }
            return true;
        }

        bool CheckNameLength(int nSize)
        {
            string strName;
            strName = txtName.Text;

            if (strName.Length > nSize)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_DATALENGTH));
                cbbTimeZoneCode.Focus();
                return false;
            }
            return true;
        }

        private void btCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private bool ucTimeLine_onChangedValue_1(int index1, int index2, string value)
        {
            if (m_nSliderCount > index2)
            {
                //for (int i = 0; i < m_nSliderCount; i++)
                //{
                //    string[] strArr = m_listTextBox[i].Text.Split('~');
                //    string[] strValArr = value.Split('~');
                //    if (strArr[0] == strValArr[0] || strArr[1] == strValArr[1])
                //    {
                //        m_listTextBox[i].Text = value;
                //        break;
                //    }
                //}

                m_listTextBox[index2].Text = value;
            }
            else
            {
                m_listTextBox[m_nSliderCount].Text = value;
                m_nSliderCount++;
            }
            return true;


            //if (m_nSliderCount > index2)
            //{
            //    m_listTextBox[m_nSliderCount - index2 - 1].Text = value;
            //}
            //else
            //{
            //    for (int i = m_nSliderCount; i >= 0; i--)
            //    {
            //        if (i > 0)
            //        {
            //            m_listTextBox[i].Text = m_listTextBox[i - 1].Text;
            //        }
            //        else // 최초 삽입
            //        {
            //            m_listTextBox[i].Text = value;
            //        }
            //    }
            //    m_nSliderCount++;
            //m_listTextBox[index2].Text = value;
            //}
            //return true;
        }

        private void txtTimeRange1_TextChanged(object sender, EventArgs e)
        {
            UpdateTimeLine(txtTimeRange1.Text, 0);
        }

        private void txtTimeRange2_TextChanged(object sender, EventArgs e)
        {
            UpdateTimeLine(txtTimeRange2.Text, 1);
        }

        private void txtTimeRange3_TextChanged(object sender, EventArgs e)
        {
            UpdateTimeLine(txtTimeRange3.Text, 2);
        }

        private void txtTimeRange4_TextChanged(object sender, EventArgs e)
        {
            UpdateTimeLine(txtTimeRange4.Text, 3);
        }

        private void txtTimeRange5_TextChanged(object sender, EventArgs e)
        {
            UpdateTimeLine(txtTimeRange5.Text, 4);
        }

        private void txtTimeRange6_TextChanged(object sender, EventArgs e)
        {
            UpdateTimeLine(txtTimeRange6.Text, 5);
        }

        private void txtTimeRange7_TextChanged(object sender, EventArgs e)
        {
            UpdateTimeLine(txtTimeRange7.Text, 6);
        }

        private void txtTimeRange8_TextChanged(object sender, EventArgs e)
        {
            UpdateTimeLine(txtTimeRange8.Text, 7);
        }

        private void txtTimeRange9_TextChanged(object sender, EventArgs e)
        {
            UpdateTimeLine(txtTimeRange9.Text, 8);
        }

        private void txtTimeRange10_TextChanged(object sender, EventArgs e)
        {
            UpdateTimeLine(txtTimeRange10.Text, 9);
        }

        private void txtTimeRange11_TextChanged(object sender, EventArgs e)
        {
            UpdateTimeLine(txtTimeRange11.Text, 10);
        }

        private void txtTimeRange12_TextChanged(object sender, EventArgs e)
        {
            UpdateTimeLine(txtTimeRange12.Text, 11);
        }

        private void txtTimeRange1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Return))
            {
                UpdateTimeLine(txtTimeRange1.Text, 0);
            }
        }

        private void txtTimeRange2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Return))
            {
                UpdateTimeLine(txtTimeRange2.Text, 1);
            }
        }

        private void txtTimeRange3_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Return))
            {
                UpdateTimeLine(txtTimeRange3.Text, 2);
            }
        }

        private void txtTimeRange4_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Return))
            {
                UpdateTimeLine(txtTimeRange4.Text, 3);
            }
        }

        private void txtTimeRange5_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Return))
            {
                UpdateTimeLine(txtTimeRange5.Text, 4);
            }
        }

        private void txtTimeRange6_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Return))
            {
                UpdateTimeLine(txtTimeRange6.Text, 5);
            }
        }

        private void txtTimeRange7_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Return))
            {
                UpdateTimeLine(txtTimeRange7.Text, 6);
            }
        }

        private void txtTimeRange8_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Return))
            {
                UpdateTimeLine(txtTimeRange8.Text, 7);
            }
        }

        private void txtTimeRange9_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Return))
            {
                UpdateTimeLine(txtTimeRange9.Text, 8);
            }
        }

        private void txtTimeRange10_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Return))
            {
                UpdateTimeLine(txtTimeRange10.Text, 9);
            }
        }

        private void txtTimeRange11_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Return))
            {
                UpdateTimeLine(txtTimeRange11.Text, 10);
            }
        }

        private void txtTimeRange12_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Return))
            {
                UpdateTimeLine(txtTimeRange12.Text, 11);
            }
        }

        private void UpdateTimeLine(string strRange, int idx)
        {
            strRange = strRange.Replace(":", "").Replace("~", "");
            if (strRange.Length != 8) return;
            int hour1 = Convert.ToInt32(strRange.Substring(0, 2));
            int min1 = Convert.ToInt32(strRange.Substring(2, 2));
            int hour2 = Convert.ToInt32(strRange.Substring(4, 2));
            int min2 = Convert.ToInt32(strRange.Substring(6, 2));

            string strMsg;
            ucTimeLine.SetValue(0, idx, hour1, min1, hour2, min2, out strMsg);
            ucTimeLine.Refresh();
        }

        private void chkFP_CheckedChanged(object sender, EventArgs e)
        {
            if (chkFP.Checked)
            {
                m_nAuthTypeSelectCount++;
                CheckAuthTypeCount();
            }
            else
            {
                m_nAuthTypeSelectCount--;
            }
        }

        private void chkFPCard_CheckedChanged(object sender, EventArgs e)
        {
            if (chkFPCard.Checked)
            {
                chkFP.Checked = false;
                chkCard.Checked = false;
                chkPW.Checked = false;
                chkFace.Checked = false;
                chkIris.Checked = false;
                chkMobileKey.Checked = false;
                chkFPCard.Checked = true;

                cbAndOr.SelectedIndex = 0;
                m_nAuthTypeSelectCount = 1;

                chkFP.Enabled = false;
                chkPW.Enabled = false;
                chkCard.Enabled = false;
                chkFace.Enabled = false;
                chkIris.Enabled = false;
                chkMobileKey.Enabled = false;
                cbAndOr.Enabled = false;
            }
            else
            {
                m_nAuthTypeSelectCount--;
                chkFP.Enabled = true;
                chkPW.Enabled = true;
                chkCard.Enabled = true;
                chkFace.Enabled = true;
                chkIris.Enabled = true;
                chkMobileKey.Enabled = true;
                cbAndOr.Enabled = true;
            }
        }

        private void chkPW_CheckedChanged(object sender, EventArgs e)
        {
            if (chkPW.Checked)
            {
                m_nAuthTypeSelectCount++;
                CheckAuthTypeCount();
            }
            else
            {
                m_nAuthTypeSelectCount--;
            }
        }

        private void chkCard_CheckedChanged(object sender, EventArgs e)
        {
            if (chkCard.Checked)
            {
                m_nAuthTypeSelectCount++;
                CheckAuthTypeCount();
            }
            else
            {
                m_nAuthTypeSelectCount--;
            }
        }

        private void chkFace_CheckedChanged(object sender, EventArgs e)
        {
            if (chkFace.Checked)
            {
                m_nAuthTypeSelectCount++;
                CheckAuthTypeCount();
            }
            else
            {
                m_nAuthTypeSelectCount--;
            }
        }
        private void chkIris_CheckedChanged(object sender, EventArgs e)
        {
            if (chkIris.Checked)
            {
                m_nAuthTypeSelectCount++;
                CheckAuthTypeCount();
            }
            else
            {
                m_nAuthTypeSelectCount--;
            }
        }

        private void chkMobileKey_CheckedChanged(object sender, EventArgs e)
        {
            if (chkMobileKey.Checked)
            {
                bool bMobile = false;
                // 모바일카드 or 기능추가 (FPCard는 허용안됨) 181102 otk
                chkFPCard.Enabled = false;
                chkFPCard.Checked = false;
               
                m_nAuthTypeSelectCount++;
                bMobile = CheckAuthTypeCount();
                if(bMobile == false)
                {
                    chkMobileKey.Checked = false;
                    chkFPCard.Enabled = true;
                    m_nAuthTypeSelectCount--;
                }
            }
            else
            {
                // 모바일카드 or 기능추가 (FPCard는 허용안됨) 181102 otk
                chkFPCard.Enabled = true;

                m_nAuthTypeSelectCount--;
            }
        }

        private void DisplayAuthProperty(AUTH_PROPERTY auth_property)
        {
            m_nAuthTypeSelectCount = 0;
            chkFP.Checked = auth_property.finger;
            if (chkFP.Checked) m_nAuthTypeSelectCount++;

            chkFPCard.Checked = auth_property.fpcard;
            if (chkFPCard.Checked) m_nAuthTypeSelectCount++;

            chkPW.Checked = auth_property.password;
            if (chkPW.Checked) m_nAuthTypeSelectCount++;

            chkCard.Checked = auth_property.card;
            if (chkCard.Checked) m_nAuthTypeSelectCount++;

            chkFace.Checked = auth_property.face;
            if (chkFace.Checked) m_nAuthTypeSelectCount++;

            chkIris.Checked = auth_property.iris;
            if (chkIris.Checked) m_nAuthTypeSelectCount++;

            chkMobileKey.Checked = auth_property.mobilekey;
            if (chkMobileKey.Checked) m_nAuthTypeSelectCount++;

            if (auth_property.operation)
                cbAndOr.SelectedIndex = 1;
            else
                cbAndOr.SelectedIndex = 0;


            if (m_nAuthTypeSelectCount == 1 && chkFPCard.Checked == true)
            {
                chkFP.Enabled = false;
                chkPW.Enabled = false;
                chkCard.Enabled = false;
                chkFace.Enabled = false;
                chkIris.Enabled = false;
                chkMobileKey.Enabled = false;
                cbAndOr.Enabled = false;
            }
        }

        private bool CheckAuthTypeCount()
        {
            if (m_nAuthTypeSelectCount >= 3 && chkPW.Checked == true && cbAndOr.SelectedIndex == 0)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_AUTHTYPE_OR_PASSWORD));
                return false;
            }

            else if (m_nAuthTypeSelectCount >= 4)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_AUTHTYPE_SELECT_THREE));
                return false;
            }
            else if (m_nAuthTypeSelectCount == 1 && cbAndOr.SelectedIndex == 1)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_SELECT_OR_COMBINATION));
                return false;
            }
            // 인증방식 모바일 카드 or 조합이 가능 하도록 기능 추가 181102 otk
            //else if (chkMobileKey.Checked == true && chkCard.Checked == true)
            //{
            //    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_NOT_USED_MKEY_CARD));
            //    return false;
            //}
            else if (chkMobileKey.Checked == true && cbAndOr.SelectedIndex == 1) //모바일카드와 And 조합은 사용 못함.
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_MOBILEKEY_NOT_AND_COMBO));
                return false;
            }
            return true;
        }

        private bool CheckValidDateTimeInput()
        {

            string[] strArr = new string[12];
            strArr[0] = txtTimeRange1.Text;
            strArr[1] = txtTimeRange2.Text;
            strArr[2] = txtTimeRange3.Text;
            strArr[3] = txtTimeRange4.Text;
            strArr[4] = txtTimeRange5.Text;
            strArr[5] = txtTimeRange6.Text;
            strArr[6] = txtTimeRange7.Text;
            strArr[7] = txtTimeRange8.Text;
            strArr[8] = txtTimeRange9.Text;
            strArr[9] = txtTimeRange10.Text;
            strArr[10] = txtTimeRange11.Text;
            strArr[11] = txtTimeRange12.Text;

            for (int i = 0; i < strArr.Length; i++)
            {
                string[] strDate = strArr[i].Split('~');

                int nStart, nEnd;
                if (strDate[0].Remove(1) == "+")
                {
                    if (strDate[0].Length != 6 || !strDate[0].Contains(":"))
                    {
                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_ERROR_TIME));
                        return false;
                    }

                    int nThisTime = Convert.ToInt32(strDate[0].Replace("+", "").Replace(":", ""));
                    if (nThisTime > 2359 || nThisTime < 0)
                    {
                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_ERROR_TIME));
                        return false;
                    }

                    nStart = 2400 + nThisTime;
                }
                else
                {
                    if (strDate[0].Length != 5 || !strDate[0].Contains(":"))
                    {
                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_ERROR_TIME));
                        return false;
                    }
                    nStart = Convert.ToInt32(strDate[0].Replace(":", ""));
                    if (nStart > 2359 || nStart < 0)
                    {
                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_ERROR_TIME));
                        return false;
                    }
                }
                if (strDate[1].Remove(1) == "+")
                {
                    if (strDate[1].Length != 6 || !strDate[1].Contains(":"))
                    {
                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_ERROR_TIME));
                        return false;
                    }

                    int nThisTime = Convert.ToInt32(strDate[1].Replace("+", "").Replace(":", ""));
                    if (nThisTime > 2359 || nThisTime < 0)
                    {
                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_ERROR_TIME));
                        return false;
                    }

                    nEnd = 2400 + nThisTime;
                }
                else
                {
                    if (strDate[1].Length != 5 || !strDate[1].Contains(":"))
                    {
                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_ERROR_TIME));
                        return false;
                    }
                    nEnd = Convert.ToInt32(strDate[1].Replace(":", ""));
                    if (nEnd > 2359 || nEnd < 0)
                    {
                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_ERROR_TIME));
                        return false;
                    }
                }

                if (nStart > nEnd)
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_ERROR_RANGE));
                    return false;
                }

            }

            return true;
        }

        private void txtTimeRange1_MouseDown(object sender, MouseEventArgs e)
        {
            toolTip1.Show(MultiLanguage.GetText(MultiLanUnique.TDS_PRESS_ENTER_FOR_SETTING), txtTimeRange1);
        }

        private void txtTimeRange2_MouseDown(object sender, MouseEventArgs e)
        {
            toolTip1.Show(MultiLanguage.GetText(MultiLanUnique.TDS_PRESS_ENTER_FOR_SETTING), txtTimeRange2);
        }

        private void txtTimeRange3_MouseDown(object sender, MouseEventArgs e)
        {
            toolTip1.Show(MultiLanguage.GetText(MultiLanUnique.TDS_PRESS_ENTER_FOR_SETTING), txtTimeRange3);
        }

        private void txtTimeRange4_MouseDown(object sender, MouseEventArgs e)
        {
            toolTip1.Show(MultiLanguage.GetText(MultiLanUnique.TDS_PRESS_ENTER_FOR_SETTING), txtTimeRange4);
        }

        



    }
}
