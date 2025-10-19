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
using unis.common.file_IO;
using unis.socket;
using unis.socket.client;

namespace unis.presentation.view.menu
{
    public partial class ImportUserFm : BasicStyle3Fm
    {
        public delegate void UpdateDelegate(JOB clss, JOB type, int uid);
        public event UpdateDelegate onUpdate;

        private LogManager log = new common.LogManager(LogType.Manager);

        /// <summary>
        /// 선택된 필드 인덱스
        /// </summary>
        List<int> m_selectedField = new List<int>();
        DBFunction m_dbFunc = new DBFunction();

        enum TNU : int
        {
            CHECK = 0,
            USERID,
            NAME,
            UNIQUEID,
            BRANCH,
            DEPARTMENT,
            TITLE,
            AUTHORITY,
            ACCESSGROUP,
            CODE_TA,
            CODE_MEAL,
            CODE_PAYROLL,
            EXCEPTPASSBACK,
            LOGON_PWD,
            PICTURE,
            // 인증매체
            AUTH_TYPE,
            AUTH_FP,
            IDENTIFY,
            AUTH_PWD,
            AUTH_CARD,
            AUTH_FACE,
            FACE_IDENTIFY,
            MOBILENUMBER,
            AUTH_IRIS,
            IRIS_IDENTIFY
        }

        string[] m_fieldName = new string[25] 
        {
            MultiLanguage.GetText(MultiLanUnique.TDS_MARK_ALLSELECT),
            MultiLanguage.GetText(MultiLanUnique.TDS_USERID),
            MultiLanguage.GetText(MultiLanUnique.TDS_NAME),
            MultiLanguage.GetText(MultiLanUnique.TDS_UNIQUEID),
            MultiLanguage.GetText(MultiLanUnique.TDS_BRANCH),
            MultiLanguage.GetText(MultiLanUnique.TDS_DEPARTMENT),
            MultiLanguage.GetText(MultiLanUnique.TDS_TITLE),
            MultiLanguage.GetText(MultiLanUnique.TDS_AUTHORITY),
            MultiLanguage.GetText(MultiLanUnique.TDS_ACCESSGROUP),
            MultiLanguage.GetText(MultiLanUnique.TDS_CODE_TA),
            MultiLanguage.GetText(MultiLanUnique.TDS_CODE_MEAL),
            MultiLanguage.GetText(MultiLanUnique.TDS_CODE_PAYROLL),
            MultiLanguage.GetText(MultiLanUnique.TDC_EXCEPT_PASSBACK),   
            MultiLanguage.GetText(MultiLanUnique.TDC_LOGON_PWD),
            MultiLanguage.GetText(MultiLanUnique.TDS_PICTURE),

            MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_TYPE),
            MultiLanguage.GetText(MultiLanUnique.TDC_FP),
            MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE0),
            MultiLanguage.GetText(MultiLanUnique.TDC_AUTH_PWD),
            MultiLanguage.GetText(MultiLanUnique.TDC_CARD),                                
            MultiLanguage.GetText(MultiLanUnique.TDS_FACE_INFO),
            MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE5),
            MultiLanguage.GetText(MultiLanUnique.TDC_MOBILE_NUMBER),
            MultiLanguage.GetText(MultiLanUnique.TDS_IRIS_INFO),
            MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE8)
            
        };


        public ImportUserFm()
        {
            InitializeComponent();
            //InitControlText();
            this.Size = new System.Drawing.Size((int)(Global.MainFormSize.Width * 0.9), (int)(Global.MainFormSize.Height * 0.9));

            FileManager fileMgr = new FileManager();
            string strSelected = fileMgr.ReadToEnd(string.Format(@"{0}\config\UserCSVFormat.dat", Global.StartupPath));
            if (string.IsNullOrEmpty(strSelected))
            {
                m_selectedField.Add(1);
            }
            else
            {
                string[] strArr = strSelected.Split(',');

                for (int i = 0; i < strArr.Length; i++)
                {
                    if (string.IsNullOrEmpty(strArr[i])) continue;
                    int idx = Convert.ToInt32(strArr[i]);
                    m_selectedField.Add(idx);
                    m_selectedField.Sort();
                }
            }

            UpdateColumns();
        }

        public override void InitControlText()
        {
            base.InitControlText();

            this.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TITLE_GETUSERFROMFILE);
            BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_GETUSERFROMFILE);

            //GetDlgItem(IDC_FR_OPTION)->SetWindowText(MultiLanguage.GetText(MultiLanUnique.TDM_ENVIRONMENT_SETTINGS));
            btnSetFormat.Text = MultiLanguage.GetText(MultiLanUnique.TDM_SETTINGS);
            btnGetFile.Text = MultiLanguage.GetText(MultiLanUnique.TDM_OPEN);
            btnSave.Text = MultiLanguage.GetText(MultiLanUnique.TDM_SAVE);
            btnClose.Text = MultiLanguage.GetText(MultiLanUnique.TDM_CLOSE);
        }

        public override void InitFont()
        {
            base.InitFont();
        }

        private void UpdateColumns()
        {
            m_selectedField.Sort();
            lsvUser.Columns.Clear();

            ColumnHeader column = new ColumnHeader();
            column.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MARK_ALLCANCEL); // m_ResourceManager.GetString(item);
            column.Width = 30;
            column.TextAlign = HorizontalAlignment.Center;
            lsvUser.Columns.Add(column);
            //column = new ColumnHeader();
            //column.Text = MultiLanguage.GetText(MultiLanUnique.TDS_USERID);
            //column.Width = 80;
            //column.TextAlign = HorizontalAlignment.Center;
            //lsvUser.Columns.Add(column);
            for (int i = 0; i < m_selectedField.Count; i++)
            {
                column = new ColumnHeader();
                column.Text = m_fieldName[m_selectedField[i]];
                column.Width = 80;
                column.TextAlign = HorizontalAlignment.Center;
                lsvUser.Columns.Add(column);
            }
            column = new ColumnHeader();
            column.Text = MultiLanguage.GetText(MultiLanUnique.TDS_STATUS); // m_ResourceManager.GetString(item);
            column.Width = 100;
            column.TextAlign = HorizontalAlignment.Center;
            lsvUser.Columns.Add(column);
        }

        private void btnSetFormat_Click(object sender, EventArgs e)
        {
            SetCSVFormatFm dlg = new SetCSVFormatFm();
            dlg.m_fieldName = m_fieldName;
            dlg.m_selectedField = m_selectedField;
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                m_selectedField = dlg.m_selectedField;
                lsvUser.Items.Clear();
                UpdateColumns();
            }
        }

        private void btnGetFile_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "CSV Files (*.csv)|*.csv|Txt Files (*.txt)|*.txt";
            ofd.Title = "User file data";

            if (ofd.ShowDialog(this) == DialogResult.OK)
            {
                lsvUser.Items.Clear();

                FileManager fileMgr = new FileManager();
                string[] strArr = fileMgr.ReadLIne(ofd.FileName);
                if (strArr.Length < 1) return;

                for (int rowIdx = 0; rowIdx < strArr.Length; rowIdx++)
                {
                    string[] strLineArr = strArr[rowIdx].Split(',');
                    if (strLineArr.Length > 0)
                    {
                        if (strLineArr[0].ToLower() == MultiLanguage.GetText(MultiLanUnique.TDS_ID).ToLower() || strLineArr[0].ToLower() == MultiLanguage.GetText(MultiLanUnique.TDS_USERID).ToLower())
                            continue;

                        ListViewItem lvi = new ListViewItem();
                        if (SystemConfig.UserInfo.GetUser(Convert.ToInt32(strLineArr[0])) == null)
                            lvi.Checked = true;
                        //for (int colIdx = 0; colIdx < (lsvUser.Columns.Count >= strLineArr.Length ? strLineArr.Length : lsvUser.Columns.Count); colIdx++)
                        for (int colIdx = 0; colIdx < lsvUser.Columns.Count; colIdx++)
                        {
                            if (colIdx < lsvUser.Columns.Count - 2 && colIdx < strLineArr.Length)
                                lvi.SubItems.Add(strLineArr[colIdx]);
                            else
                                lvi.SubItems.Add("");
                        }
                        lvi.SubItems.Add(""); // 상태값을 넣기 위해
                        lsvUser.Items.Add(lvi);
                    }
                }

            }
            lblStatus.Text = string.Format("{0} {1}", MultiLanguage.GetText(MultiLanUnique.TDF_RESULT_SEARCH).Replace("%d", ""), lsvUser.Items.Count);
            ofd.Dispose();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            lblStatus.Text = "";

            try
            {
                SaveUsertoDB();

                lblStatus.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DONE_PROCESS);
            }
            catch (Exception ex)
            {
                lblStatus.Text = ex.ToString();
                log.Error(ex);
            }
        }

        private void SaveUsertoDB()
        {
            string strText;

            for (int iRow = 0; iRow < lsvUser.Items.Count; iRow++)
            {
                if (lsvUser.Items[iRow].Checked == false) continue;
                lsvUser.EnsureVisible(iRow);

                //InitData();
                int d_id = 0; //int l_id;
                string d_name = ""; //int l_name;
                string d_unique = ""; //int l_unique;
                int d_type = 0; //int l_type;
                string d_regdate = DateTime.Now.ToString("yyyyMMddHHmmss");
                int d_optdatelimit = 0; //int l_optdatelimit;
                string d_datelimit = ""; //int l_datelimit;
                string d_office = Global.NONE_DEFINED;
                string d_post = Global.NONE_DEFINED;
                string d_staff = Global.NONE_DEFINED;
                string d_accessgroup = Global.NONE_DEFINED; //int l_accessgroup;
                string d_authority = Global.NONE_DEFINED; //int l_authority;
                string d_work = Global.NONE_DEFINED;
                string d_meal = Global.NONE_DEFINED;
                string d_money = Global.NONE_DEFINED;
                string d_phone = ""; //int l_phone;
                string d_email = ""; //int l_email;
                string d_address = ""; //int l_address;
                //int d_accesstype = 0; //int l_accesstype;
                string d_password = ""; //int l_password;
                int d_identify = 0; //int l_identify;
                int d_verifylevel = 0; //int l_verifylevel;
                string d_remark = ""; //int l_remark;
                string d_passbackstatus = ""; //int l_passbackstatus;
                string d_notice = ""; //int l_notice;
                int d_isnotice = 0; //int l_isnotice;
#if _CRYPTO
                string d_logonPwd="";                
#else
                string d_logonPwd = "";
#endif


                int d_iswidechar;
                string d_textfir = "";

                int d_exceptPassback = 0;

                //byte d_picture[SIZE_PICTURE_BUFF];	int l_picture;

                List<string> cardNumList = new List<string>();

                int d_authvalue = 0;
                int d_faceidentify = 0;
                int d_irisidentify = 0;
                string d_textface = "";
                string d_textiris = "";
                string d_textpic = "";
                string d_mobilePhone = "";

                for (int iColumn = 0; iColumn < m_selectedField.Count; iColumn++)
                {
                    switch (m_selectedField[iColumn])
                    {
                        case (int)TNU.USERID: // UserID
                            strText = lsvUser.Items[iRow].SubItems[iColumn + 1].Text;
                            if (strText.Length > 0)
                                d_id = Convert.ToInt32(strText);
                            break;
                        case (int)TNU.NAME: // 사용자 이름
                            d_name = lsvUser.Items[iRow].SubItems[iColumn + 1].Text;
                            if (SystemConfig.ServerConfig.Gerneral.encryptedUserinfo == 1)
                            {
                                byte[] byteBuff = new byte[65];
                                common.crypto.Seed256.RNativeAPI_EncrytoString(byteBuff, d_name);
                                d_name = Common.GetString(byteBuff);
                                d_name = d_name.Replace("\0", "");
                            }
                            break;
                        case (int)TNU.UNIQUEID: // 사원번호
                            d_unique = lsvUser.Items[iRow].SubItems[iColumn + 1].Text;
                            if (SystemConfig.ServerConfig.Gerneral.encryptedUserinfo == 1)
                            {
                                byte[] byteBuff = new byte[65];
                                common.crypto.Seed256.RNativeAPI_EncrytoString(byteBuff, d_unique);
                                d_unique = Common.GetString(byteBuff);
                                d_unique = d_unique.Replace("\0", "");
                            }
                            break;
                        case (int)TNU.BRANCH: // 사업장
                            d_office = lsvUser.Items[iRow].SubItems[iColumn + 1].Text;
                            if (d_office.Contains(":"))
                            {
                                int idx = d_office.IndexOf(":");
                                d_office = d_office.Remove(idx).Trim();
                            }
                            break;
                        case (int)TNU.DEPARTMENT: // 부서
                            d_post = lsvUser.Items[iRow].SubItems[iColumn + 1].Text;
                            if (d_post.Contains(":"))
                            {
                                int idx = d_post.IndexOf(":");
                                d_post = d_post.Remove(idx).Trim();
                            }
                            break;
                        case (int)TNU.TITLE:
                            d_staff = lsvUser.Items[iRow].SubItems[iColumn + 1].Text;
                            if (d_staff.Contains(":"))
                            {
                                int idx = d_staff.IndexOf(":");
                                d_staff = d_staff.Remove(idx).Trim();
                            }
                            break;
                        case (int)TNU.AUTHORITY:
                            d_authority = lsvUser.Items[iRow].SubItems[iColumn + 1].Text;
                            if (d_authority.Contains(":"))
                            {
                                int idx = d_authority.IndexOf(":");
                                d_authority = d_authority.Remove(idx).Trim();
                            }
                            break;
                        case (int)TNU.ACCESSGROUP:
                            d_accessgroup = lsvUser.Items[iRow].SubItems[iColumn + 1].Text;
                            if (d_accessgroup.Contains(":"))
                            {
                                int idx = d_accessgroup.IndexOf(":");
                                d_accessgroup = d_accessgroup.Remove(idx).Trim();
                            }
                            break;
                        case (int)TNU.CODE_TA:
                            d_work = lsvUser.Items[iRow].SubItems[iColumn + 1].Text;
                            if (d_work.Contains(":"))
                            {
                                int idx = d_work.IndexOf(":");
                                d_work = d_work.Remove(idx).Trim();
                            }
                            break;
                        case (int)TNU.CODE_MEAL:
                            d_meal = lsvUser.Items[iRow].SubItems[iColumn + 1].Text;
                            if (d_meal.Contains(":"))
                            {
                                int idx = d_meal.IndexOf(":");
                                d_meal = d_meal.Remove(idx).Trim();
                            }
                            break;
                        case (int)TNU.CODE_PAYROLL:
                            d_money = lsvUser.Items[iRow].SubItems[iColumn + 1].Text;
                            if (d_money.Contains(":"))
                            {
                                int idx = d_money.IndexOf(":");
                                d_money = d_money.Remove(idx).Trim();
                            }
                            break;
                        case (int)TNU.AUTH_TYPE:
                            strText = lsvUser.Items[iRow].SubItems[iColumn + 1].Text.ToUpper();
                            if (strText.Length > 0)
                            {

                                USER_PROPERTY up = new USER_PROPERTY();
                                USER_PROPERTY_EX up_ex = new USER_PROPERTY_EX();

                                if (strText.IndexOf(MultiLanguage.GetText(MultiLanUnique.TDC_FINGERPRINT).ToUpper(), 0) >= 0) up.finger = true;
                                if (strText == MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE2).ToUpper()) up.fpcard = true;
                                if (strText.IndexOf(MultiLanguage.GetText(MultiLanUnique.TDS_PASSWORD).ToUpper(), 0) >= 0) up.password = true;
                                if (strText.IndexOf(MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE3).ToUpper(), 0) >= 0) up.card = true;
                                if (strText.IndexOf(MultiLanguage.GetText(MultiLanUnique.TDC_FACE).ToUpper(), 0) >= 0) up_ex.face = true;
                                if (strText.IndexOf(MultiLanguage.GetText(MultiLanUnique.TDS_IRIS).ToUpper(), 0) >= 0) up_ex.iris = true;
                                if (strText.IndexOf(MultiLanguage.GetText(MultiLanUnique.TDC_MOBILEKEY).ToUpper(), 0) >= 0) up_ex.mobilekey = true;
                                if (strText.IndexOf("IRIS") >= 0) up_ex.iris = true;
                                if (strText.IndexOf("AND", 0) >= 0) up.operation = true;

                                //지문 identify  체크
                                //strText = lsvUser.Items[iRow].SubItems[(int)TNU.IDENTIFY].Text;                               
                                //if (strText.Equals(MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE1)) == true)
                                //{
                                //    up.identify = false;    //1:1
                                //}
                                //else
                                //{
                                //    up.identify = true;    //1:N
                                //}
                                up.identify = true; // 1:N
                                if (up.operation)
                                {
                                    if (up.card || up_ex.mobilekey)
                                        up.identify = false;    //1:1
                                }

                                //얼굴 identify 체크는 별도 컬럼에서 처리함
                                //d_authvalue = GetAuthValue(up, up_ex);
                                byte[] dataBuff = new byte[2] { up.GetByte(), up_ex.GetByte() };
                                short tmpShort = 0;
                                Common.memcpy(ref tmpShort, dataBuff, 0);
                                d_authvalue = (int)tmpShort;
                            }
                            break;
                        case (int)TNU.IDENTIFY:
                            strText = lsvUser.Items[iRow].SubItems[iColumn + 1].Text;
                            if (strText == MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE1))
                                d_identify = 0; // 1:1
                            else
                                d_identify = 1; // 1:N
                            break;
                        case (int)TNU.AUTH_PWD:
                            d_password = lsvUser.Items[iRow].SubItems[iColumn + 1].Text;
                            break;
                        case (int)TNU.AUTH_CARD:
                            strText = lsvUser.Items[iRow].SubItems[iColumn + 1].Text;
                            // 카드번호 낱개로 분리
                            if (strText.Length > 0)
                            {
                                string strPattern = @"^[a-zA-Z0-9]*$";
                                string[] strCardArr = strText.Split(':');
                                for (int nCard = 0; nCard < strCardArr.Length; nCard++)
                                {
                                    if (!string.IsNullOrEmpty(strCardArr[nCard]))
                                    {
                                        string strCardNo = strCardArr[nCard].Trim();
                                        bool isMatch = System.Text.RegularExpressions.Regex.IsMatch(strCardNo, strPattern);
                                        if (isMatch)
                                        {
                                            cardNumList.Add(strCardArr[nCard]);
                                        }
                                        else
                                            log.Info(string.Format("[ImportUserFm] Invalid card value : {0}, User ID :{1}", strCardNo, d_id));
                                    }
                                }
                            }
                            break;
                        case (int)TNU.AUTH_FP:
                            if (lsvUser.Items[iRow].SubItems[iColumn + 1].Text.ToUpper() != "N")
                                d_textfir = lsvUser.Items[iRow].SubItems[iColumn + 1].Text;
                            break;
                        case (int)TNU.LOGON_PWD:
                            d_logonPwd = lsvUser.Items[iRow].SubItems[iColumn + 1].Text;
                            if (SystemConfig.ServerConfig.Gerneral.encryptedUserinfo == 1)
                            {
                                byte[] byteBuff = new byte[65];
                                common.crypto.Seed256.RNativeAPI_EncrytoString(byteBuff, d_logonPwd);
                                d_logonPwd = Common.GetString(byteBuff);
                                d_logonPwd = d_logonPwd.Replace("\0", "");
                            }
                            break;
                        case (int)TNU.EXCEPTPASSBACK: // 안티패스백 예외처리
                            strText = lsvUser.Items[iRow].SubItems[iColumn + 1].Text;
                            if (string.IsNullOrEmpty(strText) || strText == "N")
                                d_exceptPassback = 0; // 적용
                            else
                                d_exceptPassback = 1; // ㅈㅔ외 
                            break;
                        case (int)TNU.FACE_IDENTIFY:
                            strText = lsvUser.Items[iRow].SubItems[iColumn + 1].Text;
                            if (strText.Equals(MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE6)) == true)
                            {
                                d_faceidentify = 0; //1:1
                            }
                            else
                            {
                                d_faceidentify = 1; //1:N
                            }
                            break;
                        case (int)TNU.AUTH_FACE:
                            d_textface = "";
                            if (lsvUser.Items[iRow].SubItems[iColumn + 1].Text.ToUpper() != "N")
                                d_textface = lsvUser.Items[iRow].SubItems[iColumn + 1].Text;
                            break;
                        case (int)TNU.IRIS_IDENTIFY:
                            strText = lsvUser.Items[iRow].SubItems[iColumn + 1].Text;
                            if (strText.Equals(MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE8)) == true)
                            {
                                d_irisidentify = 0; //1:1
                            }
                            else
                            {
                                d_irisidentify = 1; //1:N
                            }
                            break;
                        case (int)TNU.AUTH_IRIS:
                            d_textiris = "";
                            if (lsvUser.Items[iRow].SubItems[iColumn + 1].Text.ToUpper() != "N")
                                d_textiris = lsvUser.Items[iRow].SubItems[iColumn + 1].Text;
                            break;
                        case (int)TNU.PICTURE:
                            d_textpic = "";
                            if (lsvUser.Items[iRow].SubItems[iColumn + 1].Text.ToUpper() != "N")
                                d_textpic = lsvUser.Items[iRow].SubItems[iColumn + 1].Text;
                            break;
                        case (int)TNU.MOBILENUMBER:
                            d_mobilePhone = "";
                            d_mobilePhone = lsvUser.Items[iRow].SubItems[iColumn + 1].Text;
                            break;
                    }
                }

                int longSize = 4;
                byte retVal;
                byte[] d_uname = new byte[SIZE.USER_NAME];
                byte[] dwLen = new byte[4];
                string strQuery = string.Format("where L_ID = {0}", d_id);

                retVal = SocketManager.UDBClient.dbRecordRead("tUser", 1, strQuery,
                            "C_Name", UDBClient.DefColType.COL_VCHAR, d_uname, Common.GetLength(d_uname), dwLen);
                if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    lsvUser.Items[iRow].SubItems[m_selectedField.Count() + 1].Text = MultiLanguage.GetText(MultiLanUnique.TDS_DUPLICATE);
                    //iRow++;
                    continue;
                }

                if (Common.GetLength(d_unique) > 0)
                {
                    //DBFunction dbFunc = new DBFunction();
                    retVal = m_dbFunc.DBRecordGetNameWithUnique("tUser", d_unique, d_name, null);
                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        lsvUser.Items[iRow].SubItems[m_selectedField.Count() + 1].Text = MultiLanguage.GetText(MultiLanUnique.TDS_DUPLICATE);
                        //iRow++;
                        continue;
                    }
                }

                bool bResult = true;
                SocketManager.UDBClient.dbSetTransactMode((int)UDBClient.TransacMode.SQL_AUTOCOMMIT_OFF);

                // 사용자 정보 등록
                retVal = SocketManager.UDBClient.dbRecordWrite("tUser", 19,
                            "L_ID", UDBClient.DefColType.COL_LONG, d_id, 4,
                            "C_Name", UDBClient.DefColType.COL_VCHAR, d_name, Common.GetLength(d_name),
                            "C_Unique", UDBClient.DefColType.COL_VCHAR, d_unique, Common.GetLength(d_unique),
                            "L_Type", UDBClient.DefColType.COL_LONG, d_type, 4,
                            "C_Regdate", UDBClient.DefColType.COL_CHAR, d_regdate, Common.GetLength(d_regdate),
                            "L_OptDateLimit", UDBClient.DefColType.COL_LONG, d_optdatelimit, 4,
                            "C_DateLimit", UDBClient.DefColType.COL_CHAR, d_datelimit, Common.GetLength(d_datelimit),
                            "L_AuthValue", UDBClient.DefColType.COL_LONG, d_authvalue, 4,
                            "L_FaceIdentify", UDBClient.DefColType.COL_LONG, d_faceidentify, 4,
                            "L_IrisIdentify", UDBClient.DefColType.COL_LONG, d_irisidentify, 4,
                            "C_Password", UDBClient.DefColType.COL_VCHAR, d_password, Common.GetLength(d_password),
                            "L_Identify", UDBClient.DefColType.COL_LONG, d_identify, 4,
                            "L_VerifyLevel", UDBClient.DefColType.COL_LONG, d_verifylevel, 4,
                            "C_AccessGroup", UDBClient.DefColType.COL_CHAR, d_accessgroup, Common.GetLength(d_accessgroup),
                            "C_PassbackStatus", UDBClient.DefColType.COL_CHAR, d_passbackstatus, Common.GetLength(d_passbackstatus),
                            "L_IsNotice", UDBClient.DefColType.COL_LONG, d_isnotice, 4,
                            "C_Notice", UDBClient.DefColType.COL_VCHAR, d_notice, Common.GetLength(d_notice),
#if _CRYPTO
					        "P_RemotePW", UDBClient.DefColType.COL_VCHAR, d_logonPwd, Common.GetLength(d_logonPwd),
#else
 "C_RemotePW", UDBClient.DefColType.COL_VCHAR, d_logonPwd, Common.GetLength(d_logonPwd),
#endif
 "L_ExceptPassback", UDBClient.DefColType.COL_LONG, d_exceptPassback, 4
);
                if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                {
                    lsvUser.Items[iRow].SubItems[m_selectedField.Count() + 1].Text = MultiLanguage.GetText(MultiLanUnique.TDS_FAIL);
                    bResult = false;
                    goto LABEL_NEXT;
                }

                // 사원정보 등록          
                retVal = SocketManager.UDBClient.dbRecordWrite("tEmploye", 12,
                            "L_UID", UDBClient.DefColType.COL_LONG, d_id, 4,
                            "C_Office", UDBClient.DefColType.COL_VCHAR, d_office, Common.GetLength(d_office),
                            "C_Post", UDBClient.DefColType.COL_VCHAR, d_post, Common.GetLength(d_post),
                            "C_Staff", UDBClient.DefColType.COL_VCHAR, d_staff, Common.GetLength(d_staff),
                            "C_Authority", UDBClient.DefColType.COL_CHAR, d_authority, Common.GetLength(d_authority),
                            "C_Work", UDBClient.DefColType.COL_CHAR, d_work, Common.GetLength(d_work),
                            "C_Meal", UDBClient.DefColType.COL_CHAR, d_meal, Common.GetLength(d_meal),
                            "C_Money", UDBClient.DefColType.COL_CHAR, d_money, Common.GetLength(d_money),
                            "C_Phone", UDBClient.DefColType.COL_VCHAR, d_phone, Common.GetLength(d_phone),
                            "C_Email", UDBClient.DefColType.COL_VCHAR, d_email, Common.GetLength(d_email),
                            "C_Address", UDBClient.DefColType.COL_VCHAR, d_address, Common.GetLength(d_address),
                            "C_Remark", UDBClient.DefColType.COL_VCHAR, d_remark, Common.GetLength(d_remark));
                if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                {
                    lsvUser.Items[iRow].SubItems[m_selectedField.Count() + 1].Text = MultiLanguage.GetText(MultiLanUnique.TDS_FAIL);
                    bResult = false;
                    goto LABEL_NEXT;
                }
                // 카드 정보 등록(리스트에서 직접 처리함.)
                if (cardNumList.Count > 0)
                {
                    byte[] d_userID = new byte[4];
                    bool bDuplicate = false;
                    for (int iCardIdx = 0; iCardIdx < cardNumList.Count; iCardIdx++)
                    {
                        strQuery = string.Format("where C_CardNum = '{0}'", cardNumList[iCardIdx]);
                        retVal = SocketManager.UDBClient.dbRecordRead("iUserCard", 1, strQuery,
                                    "L_UID", UDBClient.DefColType.COL_LONG, d_userID, 4, dwLen);

                        if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                            bDuplicate = true;
                        else if (retVal == (byte)UDBClient.DefRsp.RSP_NODATA)
                        {
                            retVal = SocketManager.UDBClient.dbRecordWrite("iUserCard", 2,
                                "C_CardNum", UDBClient.DefColType.COL_VCHAR, cardNumList[iCardIdx], Common.GetLength(cardNumList[iCardIdx]),
                                "L_UID", UDBClient.DefColType.COL_LONG, d_id, 4);
                        }
                        if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                        {
                            lsvUser.Items[iRow].SubItems[m_selectedField.Count() + 1].Text = MultiLanguage.GetText(MultiLanUnique.TDS_FAIL);
                            bResult = false;
                            goto LABEL_NEXT;
                        }
                    }

                    if (bDuplicate) // 카드 중복 있음
                    {
                        lsvUser.Items[iRow].SubItems[m_selectedField.Count() + 1].Text = MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_CARDDUPLICATE);
                        bResult = false;
                        goto LABEL_NEXT;
                    }
                }

                // 지문 정보 입력
                if (Common.GetLength(d_textfir) > 0)
                {
                    d_iswidechar = 0; // Nomal Type

                    retVal = SocketManager.UDBClient.dbRecordWrite("iUserFinger", 3,
                                "L_UID", UDBClient.DefColType.COL_LONG, d_id, 4,
                                "L_IsWideChar", UDBClient.DefColType.COL_LONG, d_iswidechar, 4,
                                "B_TextFIR", UDBClient.DefColType.COL_LVBINARY, d_textfir, Common.GetLength(d_textfir));
                    if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        lsvUser.Items[iRow].SubItems[m_selectedField.Count() + 1].Text = MultiLanguage.GetText(MultiLanUnique.TDS_FAIL);
                        bResult = false;
                        goto LABEL_NEXT;
                    }
                }

                //얼굴데이터
                if (Common.GetLength(d_textface) > 0)
                {
                    byte[] decbuff = new byte[SIZE.FACE];
                    decbuff = Convert.FromBase64String(d_textface);
                    //Common.memcpy(decbuff, 0, Convert.FromBase64String(d_textface), 0, d_textface.Length);
                    //string Decode_face = System.Text.Encoding.UTF8.GetString(decbuff);                    
                    retVal = SocketManager.UDBClient.dbRecordWrite("iUserFace", 2,
                        "L_UID", UDBClient.DefColType.COL_LONG, d_id, 4,
                        "B_Face", UDBClient.DefColType.COL_LVBINARY, decbuff, decbuff.Length);
                    if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        lsvUser.Items[iRow].SubItems[m_selectedField.Count() + 1].Text = MultiLanguage.GetText(MultiLanUnique.TDS_FAIL);
                        bResult = false;
                        goto LABEL_NEXT;
                    }
                }
                //홍채데이터
                if (Common.GetLength(d_textiris) > 0)
                {
                    byte[] decbuff = new byte[SIZE.IRIS];
                    decbuff = Convert.FromBase64String(d_textiris);
                    //Common.memcpy(decbuff, 0, Convert.FromBase64String(d_textiris), 0, d_textiris.Length);
                    //string Decode_iris = System.Text.Encoding.UTF8.GetString(decbuff);                    
                    retVal = SocketManager.UDBClient.dbRecordWrite("iUserIris", 2,
                        "L_UID", UDBClient.DefColType.COL_LONG, d_id, 4,
                        "B_Iris", UDBClient.DefColType.COL_LVBINARY, decbuff, decbuff.Length);
                    if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        lsvUser.Items[iRow].SubItems[m_selectedField.Count() + 1].Text = MultiLanguage.GetText(MultiLanUnique.TDS_FAIL);
                        bResult = false;
                        goto LABEL_NEXT;
                    }
                }
                //사진데이터
                //if (Common.GetLength(d_textpic) > 0)
                if (!string.IsNullOrEmpty(d_textpic))
                {
                    byte[] decbuff = new byte[SIZE.FACE];
                    decbuff = Convert.FromBase64String(d_textpic);
                    retVal = SocketManager.UDBClient.dbRecordWrite("iUserPicture", 2,
                        "L_UID", UDBClient.DefColType.COL_LONG, d_id, 4,
                        "B_Picture", UDBClient.DefColType.COL_LVBINARY, decbuff, decbuff.Length);
                    if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        lsvUser.Items[iRow].SubItems[m_selectedField.Count() + 1].Text = MultiLanguage.GetText(MultiLanUnique.TDS_FAIL);
                        bResult = false;
                        goto LABEL_NEXT;
                    }
                }

                //모바일키 정보 등록
                if (!string.IsNullOrEmpty(d_mobilePhone))
                {
                    string d_countrycode = "";
                    if (SystemConfig.RemoteConfig.General.Language == 1)
                        d_countrycode = "82";
                    //kr 일경우 앞에 핸드폰 앞자리가 0이 아닐경우 강제로 0을 붙여 처리함.
                    if (d_countrycode.Equals("82") == true)
                    {
                        if (d_mobilePhone.Substring(0, 1).Equals("0") == false)
                        {
                            d_mobilePhone = "0" + d_mobilePhone;
                        }
                    }

                    int d_mobile_keytype = 1;
                    int d_imkeyissue = 0;
                    string d_mobile_period = DateTime.Today.ToString("yyyyMMdd") + "0000";
                    d_mobile_period += DateTime.Today.AddYears(1).ToString("yyyyMMdd") + "2359";

                    string strQ;
                    strQ = string.Format("where L_UID = {0}", d_id);
                    retVal = SocketManager.UDBClient.dbRecordDelete("iUserMobileKey", strQ);

                    retVal = SocketManager.UDBClient.dbRecordWrite("iUserMobileKey", 6,
                        "L_UID", UDBClient.DefColType.COL_LONG, d_id, longSize,
                        "C_MobilePhone", UDBClient.DefColType.COL_VCHAR, d_mobilePhone, Common.GetLength(d_mobilePhone),
                        "C_CountryCode", UDBClient.DefColType.COL_VCHAR, d_countrycode, Common.GetLength(d_countrycode),
                        "L_KeyType", UDBClient.DefColType.COL_LONG, d_mobile_keytype, 4,
                        "C_ImkeyPeriod", UDBClient.DefColType.COL_VCHAR, d_mobile_period, Common.GetLength(d_mobile_period),
                        "L_NowIssue", UDBClient.DefColType.COL_LONG, d_imkeyissue, longSize
                        );
                    if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        lsvUser.Items[iRow].SubItems[m_selectedField.Count() + 1].Text = MultiLanguage.GetText(MultiLanUnique.TDS_FAIL);
                        bResult = false;
                        goto LABEL_NEXT;
                    }
                }

            LABEL_NEXT:
                if (bResult)
                {
                    SocketManager.UDBClient.dbExecuteTransact((int)UDBClient.TransacMode.SQL_COMMIT);
                    SocketManager.UDBClient.dbSetTransactMode((int)UDBClient.TransacMode.SQL_AUTOCOMMIT_ON);

                    lsvUser.Items[iRow].SubItems[m_selectedField.Count() + 1].Text = MultiLanguage.GetText(MultiLanUnique.TDS_SUCCESS);
                    lsvUser.Items[iRow].Checked = false;

                    m_dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_EMPLOYEE, LOG.DETAIL_IMPORTUSER_FILE, LOG.PROC_INSERT, d_id.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0'));

                    if (SocketManager.UDBClient.dbType == (int)UDBClient.DefDB.DB_ACCESS)
                        System.Threading.Thread.Sleep(500); // 자료 Commit 시간 확보
                    else
                        System.Threading.Thread.Sleep(100);

                    // View List Update                    
                    if (onUpdate != null)
                        onUpdate(JOB.CLASS_EMPLOYE, JOB.PROC_INSERT, d_id);

                    CHANGED_USERDATA_PROPERTY_1 up1 = new CHANGED_USERDATA_PROPERTY_1();
                    if (cardNumList.Count > 0) up1.rfid = true;
                    if (Common.GetLength(d_textfir) > 0) up1.finger = true;
                    SocketFunction sockFunc = new SocketFunction();
                    sockFunc.BroadcastClientModify(JOB.CLASS_EMPLOYE, JOB.PROC_INSERT, d_id, up1, new CHANGED_USERDATA_PROPERTY_2());

                    m_dbFunc.InsertAutoDownList(JOB.CLASS_EMPLOYE, JOB.PROC_INSERT, d_id, d_accessgroup, d_office);

                    /*
                    if (SocketManager.UDBClient.dbType == (int)UDBClient.DefDB.DB_ACCESS)
                        System.Threading.Thread.Sleep(500); // 자료 Commit 시간 확보
                    else System.Threading.Thread.Sleep(100);
                    */
                }
                else
                {
                    SocketManager.UDBClient.dbSetTransactMode((byte)UDBClient.TransacMode.SQL_ROLLBACK);
                    SocketManager.UDBClient.dbSetTransactMode((byte)UDBClient.TransacMode.SQL_AUTOCOMMIT_ON);
                }

                //lsvUser.EnsureVisible(iRow);
                lsvUser.Items[iRow].EnsureVisible();

                //if (iRow % 100 == 0)
                    Application.DoEvents();
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private int GetAuthValue(USER_PROPERTY up, USER_PROPERTY_EX up_ex)
        {
            byte[] vtype = new byte[4];
            vtype[0] |= (byte)((up.identify ? 1 : 0) << 6);
            vtype[0] |= (byte)((up.operation ? 1 : 0) << 5);
            vtype[0] |= (byte)((up.cardid ? 1 : 0) << 4);
            vtype[0] |= (byte)((up.card ? 1 : 0) << 3);
            vtype[0] |= (byte)((up.password ? 1 : 0) << 2);
            vtype[0] |= (byte)((up.fpcard ? 1 : 0) << 1);
            vtype[0] |= (byte)((up.finger ? 1 : 0) << 0);

            vtype[1] |= (byte)((up_ex.face ? 1 : 0) << 0);
            vtype[1] |= (byte)((up_ex.mobilekey ? 1 : 0) << 1);
            vtype[1] |= (byte)((up_ex.iris ? 1 : 0) >> 3);

            return BitConverter.ToInt32(vtype, 0);
        }

        private void helpSample_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "CSV Files (*.csv)|*.csv|Txt Files (*.txt)|*.txt";
            sfd.Title = "Sample user file";
            sfd.FileName = "SampleUser";
            if (sfd.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {

                string strText = "";
                for (int iColumn = 0; iColumn < m_selectedField.Count; iColumn++)
                {
                    switch (m_selectedField[iColumn])
                    {
                        case (int)TNU.USERID: // UserID
                            strText = "1,";
                            break;
                        case (int)TNU.NAME: // 사용자 이름
                            strText += "UserName,";
                            break;
                        case (int)TNU.UNIQUEID: // 사원번호
                            strText += "EmployeeNumber,";
                            break;
                        case (int)TNU.BRANCH: // 사업장
                            strText += "****,";
                            break;
                        case (int)TNU.DEPARTMENT: // 부서
                            strText += "****,";
                            break;
                        case (int)TNU.TITLE:
                            strText += "****,";
                            break;
                        case (int)TNU.AUTHORITY:
                            strText += "****,";
                            break;
                        case (int)TNU.ACCESSGROUP:
                            strText += "****,";
                            break;
                        case (int)TNU.CODE_TA:
                            strText += "****,";
                            break;
                        case (int)TNU.CODE_MEAL:
                            strText += "****,";
                            break;
                        case (int)TNU.CODE_PAYROLL:
                            strText += "****,";
                            break;
                        case (int)TNU.AUTH_TYPE:
                            strText += MultiLanguage.GetText(MultiLanUnique.TDC_FINGERPRINT) + " or " + MultiLanguage.GetText(MultiLanUnique.TDC_CARD) + ",";
                            break;
                        case (int)TNU.IDENTIFY:
                            strText += "1:N,";
                            break;
                        case (int)TNU.AUTH_PWD:
                            strText += "12345678,";
                            break;
                        case (int)TNU.AUTH_CARD:
                            strText += "ABCD1234,";
                            break;
                        case (int)TNU.AUTH_FP:
                            strText += "fdgsditioahiowhrar90we7r0w34roiya348ryw3otr,";
                            break;
                        case (int)TNU.LOGON_PWD:
                            strText += "1,";
                            break;
                        case (int)TNU.EXCEPTPASSBACK: // 안티패스백 예외처리
                            strText += "N,";
                            break;
                        case (int)TNU.FACE_IDENTIFY:
                            strText += "1:N,";
                            break;
                        case (int)TNU.AUTH_FACE:
                            strText += ",";
                            break;
                        case (int)TNU.PICTURE:
                            strText += ",";
                            break;
                        case (int)TNU.MOBILENUMBER:
                            strText += "01012341234";
                            break;
                    }
                }

                string[] headers = lsvUser.Columns.OfType<ColumnHeader>().Select(header => header.Text.Trim()).ToArray();
                string strHeader = string.Join(",", headers, 1, headers.Length - 1);

                Encoding encode = null;
                if (SystemConfig.RemoteConfig.General.Language == 1)
                    encode = System.Text.Encoding.GetEncoding("ks_c_5601-1987"); // code : 949
                else if (SystemConfig.RemoteConfig.General.Language == 2)
                    encode = System.Text.Encoding.GetEncoding("shift_jis"); // code : 932
                else
                    encode = Encoding.Default;

                FileManager fileMgr = new FileManager();
                fileMgr.WriteLIne(sfd.FileName, strHeader, System.IO.FileMode.Create, encode);
                fileMgr.WriteLIne(sfd.FileName, strText, System.IO.FileMode.Append, encode);


                strText = "";
                for (int iColumn = 0; iColumn < m_selectedField.Count; iColumn++)
                {
                    switch (m_selectedField[iColumn])
                    {
                        case (int)TNU.USERID: // UserID
                            strText = "2,";
                            break;
                        case (int)TNU.NAME: // 사용자 이름
                            strText += "Union,";
                            break;
                        case (int)TNU.UNIQUEID: // 사원번호
                            strText += "EMP201101003,";
                            break;
                        case (int)TNU.BRANCH: // 사업장
                            strText += "****,";
                            break;
                        case (int)TNU.DEPARTMENT: // 부서
                            strText += "****,";
                            break;
                        case (int)TNU.TITLE:
                            strText += "****,";
                            break;
                        case (int)TNU.AUTHORITY:
                            strText += "****,";
                            break;
                        case (int)TNU.ACCESSGROUP:
                            strText += "****,";
                            break;
                        case (int)TNU.CODE_TA:
                            strText += "****,";
                            break;
                        case (int)TNU.CODE_MEAL:
                            strText += "****,";
                            break;
                        case (int)TNU.CODE_PAYROLL:
                            strText += "****,";
                            break;
                        case (int)TNU.AUTH_TYPE:
                            strText += MultiLanguage.GetText(MultiLanUnique.TDS_PASSWORD) + " AND " + MultiLanguage.GetText(MultiLanUnique.TDC_FACE) + ",";
                            break;
                        case (int)TNU.IDENTIFY:
                            strText += "1:N,";
                            break;
                        case (int)TNU.AUTH_PWD:
                            strText += "87654321,";
                            break;
                        case (int)TNU.AUTH_CARD:
                            strText += ",";
                            break;
                        case (int)TNU.AUTH_FP:
                            strText += ",";
                            break;
                        case (int)TNU.LOGON_PWD:
                            strText += "1,";
                            break;
                        case (int)TNU.EXCEPTPASSBACK: // 안티패스백 예외처리
                            strText += "N,";
                            break;
                        case (int)TNU.FACE_IDENTIFY:
                            strText += "1:N,";
                            break;
                        case (int)TNU.AUTH_FACE:
                            strText += "sdfjowie23o4u0dsfjap235r7585igyifoy8if7i6ifkwosdfop3wy58932y,";
                            break;
                        case (int)TNU.PICTURE:
                            strText += ",";
                            break;
                    }
                }
                fileMgr.WriteLIne(sfd.FileName, strText, System.IO.FileMode.Append, encode);

            }



        }
    }
}
