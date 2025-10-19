using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using UNIONCOMM.SDK.UCBioBSP;
using unis.common;
using unis.common.converter;
using unis.common.file_IO;
using unis.datamodel;
using unis.socket;
using unis.socket.client;

namespace MakeFPData
{
    public partial class Form1 : Form
    {
        //UDBClient m_UDBClient;
        //IClientManager m_Client;

        DBFunction m_dbFunc = new DBFunction();
        SocketFunction m_socFunc = new SocketFunction();

        string m_path;

        public Form1()
        {
            InitializeComponent();

            this.Size = new Size(720, 705);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Global.StartupPath = Application.StartupPath;
            Directory.CreateDirectory(string.Format("{0}\\log", Global.StartupPath));

            SystemConfig.RemoteConfig = new RManager();
            SystemConfig.RemoteConfig.General = new GeneralConfig();

            SystemConfig.ServerConfig = new ServerConfig();
            SystemConfig.ServerConfig.Gerneral = new ServerGeneralConfig();
            SystemConfig.ServerConfig.Gerneral.autodown = 1;

            if (ConnectUDB())
                SetMsg("UDB Server Connection!");
            else
                SetMsg("UDB Server Connection Fail!");

            if (ConnectServer())
                SetMsg("Auth Server Connection!");
            else
                SetMsg("Auth Server Connection Fail!");

            m_path = Global.StartupPath;

            Global.ucBioAPI = new UCBioAPI();

            rdbUNISv4.Checked = true;
            radioButton2.Checked = true;
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            // format
            // 200003002_L1_0.min

            FolderBrowserDialog folderDlg = new FolderBrowserDialog();
            folderDlg.SelectedPath = m_path;
            if (folderDlg.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                txtPath.Text = folderDlg.SelectedPath;
                m_path = folderDlg.SelectedPath;

                lsvFileData.Items.Clear();
                int nCount = 0;
                DirectoryInfo di = new System.IO.DirectoryInfo(folderDlg.SelectedPath);

                if (rdbFP.Checked)
                {
                    FileInfo[] fi = di.GetFiles("*.min");

                    foreach (FileInfo item in fi)
                    {
                        if (radioButton1.Checked)
                        {
                            string[] strArr = item.Name.Split(new char[] { '-', '_' });
                            string[] strPath = Directory.GetFiles(txtPath.Text, string.Format("{0:d8}-*.min", strArr[0]), SearchOption.AllDirectories);

                            int nIdx = lsvFileData.Items.IndexOfKey(string.Format("{0}", strArr[0]));
                            if (nIdx < 0)
                            {
                                ListViewItem lvi = new ListViewItem(strArr[0]);
                                lvi.Name = strArr[0];
                                lvi.Checked = true;
                                lvi.SubItems.Add((strPath.Length / 2).ToString());
                                lvi.SubItems.Add(string.Format("{0}-XX-X.min", strArr[0], strArr[1]));

                                if (strPath.Length < 2)
                                {
                                    lvi.BackColor = Color.LightCoral;
                                    lvi.SubItems.Add("Invalid template count");
                                }
                                else
                                {
                                    lvi.SubItems.Add("");
                                }
                                lsvFileData.Items.Add(lvi);
                            }
                        }
                        else
                        {
                            if (item.Name.Remove(0, item.Name.Length - 3).ToLower() != "min") continue;

                            string[] strArr = item.Name.Split(new char[] { '-', '_' });
                            string strName = item.Name.Substring(0, item.Name.Length - strArr[strArr.Length - 1].Length);

                            string[] strPath = Directory.GetFiles(txtPath.Text, string.Format("{0}*.min", strName), SearchOption.AllDirectories);

                            int nIdx = lsvFileData.Items.IndexOfKey(strName);
                            if (nIdx < 0)
                            {
                                if (strPath.Length > 1)
                                {
                                    ListViewItem lvi = new ListViewItem(item.Name);
                                    lvi.BackColor = Color.White;
                                    lvi.Checked = true;
                                    lvi.Name = strName;
                                    lvi.SubItems.Add("");
                                    lsvFileData.Items.Add(lvi);
                                }
                            }

                        }

                        if (nCount % 1000 == 0)
                            Application.DoEvents();

                        nCount++;
                    }
                }
                else if (rdbFA.Checked)
                {
                    FileInfo[] fi = di.GetFiles("*.dat");

                    foreach (FileInfo item in fi)
                    {
                        if (item.Name.Remove(0, item.Name.Length - 3).ToLower() != "dat") continue;

                        string strName = item.Name;

                        int nIdx = lsvFileData.Items.IndexOfKey(strName);
                        if (nIdx < 0)
                        {
                            if (strName.Length > 1)
                            {
                                ListViewItem lvi = new ListViewItem(item.Name);
                                lvi.BackColor = Color.White;
                                lvi.Checked = true;
                                lvi.Name = strName;
                                lvi.SubItems.Add("");
                                lsvFileData.Items.Add(lvi);
                            }
                        }
                    }
                }

            }
        }

        private void btnImportDB_Click(object sender, EventArgs e)
        {
            if (lsvFileData.Items.Count == 0)
            {
                MessageBox.Show("파일이 존재하지 않습니다. 파일을 선택해 주세요.");
                return;
            }

            btnImportDB.Enabled = false;

            SetMsg("Import DB");

            try
            {
                InsertDB(chkAutoCreateFP.Checked ? Convert.ToInt32(txtAutoCreateCount.Text) : lsvFileData.Items.Count);

                SetMsg("Complete! import to db ");
            }
            catch (Exception ex) { MessageBox.Show(ex.ToString()); }


            btnImportDB.Enabled = true;
        }

        private void InsertDB(int count)
        {
            int nProcCount = 0;

            progressBar1.Maximum = count;
            progressBar1.Value = 0;

            for (int i = 0; i < lsvFileData.Items.Count; i++)
            {
                bool bResult = false;
                bool bSkip = false;

                if (!lsvFileData.Items[i].Checked) continue;

                string strUID = "";

                if (rdbFP.Checked)
                {
                    if (chkAutoID.Checked)
                        strUID = (nProcCount + 1).ToString();
                    else
                        strUID = lsvFileData.Items[i].SubItems[0].Text;

                    int nUID = Convert.ToInt32(strUID);

                    UCBioAPI.Type.FIR_TEXTENCODE TextFIR = null;
                    if (!ExtractFirTextEncode(ref TextFIR, i, strUID))
                    {
                        //progressBar1.Value = i + 1;
                        continue;
                    }

                    byte[] textfirBuff = Common.GetBytes(TextFIR.TextFIR);
                    int niswidechar = TextFIR.IsWideChar ? 1 : 0;


                    byte[] name = new byte[SIZE.USER_NAME + 1]; byte[] l_name = new byte[4];
                    string strQuery = string.Format("where L_ID = {0}", nUID);
                    byte retVal = SocketManager.UDBClient.dbRecordRead("tUser", 1, strQuery,
                                   "C_Name", UDBClient.DefColType.COL_VCHAR, name, name.Length, l_name);
                    if (retVal == (byte)UDBClient.DefRsp.RSP_NODATA)
                    {
                        if (chkCreateUser.Checked)
                            bResult = InsertUser(strUID, 65);
                        else
                            bSkip = true;
                    }
                    else if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                    {
                        bResult = false;
                        SetMsg(string.Format("User Insert Fail (UID:{0}, File:{1})", strUID, radioButton1.Checked ? lsvFileData.Items[i].SubItems[2].Text : lsvFileData.Items[i].SubItems[0].Text));
                    }

                    if (bResult) // 새로 추가 & 기존 사용자에 업데이트
                        bResult = InsertFPDB(nUID, textfirBuff, niswidechar);

                    if (bResult && !bSkip)
                    {
                        if (chkAutoSync.Checked)
                        {
                            InsertAutoDownList(SocketManager.UDBClient, JOB.CLASS_EMPLOYE, JOB.PROC_MODIFY, nUID, "****", "****");
                        }

                        CHANGED_USERDATA_PROPERTY_1 up1 = new CHANGED_USERDATA_PROPERTY_1();
                        up1.finger = true;
                        up1.rfid = false;
                        BroadcastClientModify(JOB.CLASS_EMPLOYE, JOB.PROC_MODIFY, nUID, up1, new CHANGED_USERDATA_PROPERTY_2());

                        SetMsg(string.Format("User Insert (UID:{0}, File:{1})", strUID, radioButton1.Checked ? lsvFileData.Items[i].SubItems[2].Text : lsvFileData.Items[i].SubItems[0].Text));

                    }
                    else
                    {
                        if (bSkip)
                        {
                            SetMsg(string.Format("User Insert Skip (UID:{0}, File:{1})", strUID, radioButton1.Checked ? lsvFileData.Items[i].SubItems[2].Text : lsvFileData.Items[i].SubItems[0].Text));
                            if (radioButton1.Checked)
                                lsvFileData.Items[i].SubItems[3].Text = "skip";
                            else
                                lsvFileData.Items[i].SubItems[1].Text = "skip";
                        }
                        else
                        {
                            SetMsg(string.Format("User Insert Fail (UID:{0}, File:{1})", strUID, radioButton1.Checked ? lsvFileData.Items[i].SubItems[2].Text : lsvFileData.Items[i].SubItems[0].Text));
                            if (radioButton1.Checked)
                                lsvFileData.Items[i].SubItems[3].Text = "fail";
                            else
                                lsvFileData.Items[i].SubItems[1].Text = "fail";
                        }
                    }
                }
                else if (rdbFA.Checked) // -----------------------------------------------------------------------------------------------------------------
                {
                    if (chkAutoID.Checked)
                        strUID = (nProcCount + 1).ToString();
                    else
                        strUID = lsvFileData.Items[i].SubItems[0].Text.Split('-')[0];

                    int nUID = Convert.ToInt32(strUID);

                    FileManager fileMgr = new FileManager();
                    //string[] strPath = Directory.GetFiles(txtPath.Text, string.Format("{0:d8}-{1:00}-*.min", strUID, i + 1), SearchOption.AllDirectories);
                    byte[] d_face = fileMgr.ReadByteArray(string.Format("{0}\\{1}", txtPath.Text, lsvFileData.Items[i].SubItems[0].Text));

                    byte[] name = new byte[SIZE.USER_NAME + 1]; byte[] l_name = new byte[4];
                    string strQuery = string.Format("where L_ID = {0}", nUID);
                    byte retVal = SocketManager.UDBClient.dbRecordRead("tUser", 1, strQuery,
                                   "C_Name", UDBClient.DefColType.COL_VCHAR, name, name.Length, l_name);
                    if (retVal == (byte)UDBClient.DefRsp.RSP_NODATA)
                    {
                        if (chkCreateUser.Checked)
                            bResult = InsertUser(strUID, 320);
                        else
                            bSkip = true;
                    }
                    else if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                    {
                        bResult = false;
                        SetMsg(string.Format("User Insert Fail (UID:{0}, File:{1})", strUID, radioButton1.Checked ? lsvFileData.Items[i].SubItems[2].Text : lsvFileData.Items[i].SubItems[0].Text));
                    }
                    else
                    {
                        bSkip = true;
                    }

                    if (bResult) // 새로 추가 & 기존 사용자에 업데이트
                        bResult = InsertFADB(nUID, d_face, d_face.Length);

                    if (bResult && !bSkip)
                    {
                        if (chkAutoSync.Checked)
                        {
                            InsertAutoDownList(SocketManager.UDBClient, JOB.CLASS_EMPLOYE, JOB.PROC_MODIFY, nUID, "****", "****");
                        }

                        CHANGED_USERDATA_PROPERTY_1 up1 = new CHANGED_USERDATA_PROPERTY_1();
                        up1.finger = true;
                        up1.rfid = false;
                        BroadcastClientModify(JOB.CLASS_EMPLOYE, JOB.PROC_MODIFY, nUID, up1, new CHANGED_USERDATA_PROPERTY_2());

                        SetMsg(string.Format("User Insert (UID:{0}, File:{1})", strUID, radioButton1.Checked ? lsvFileData.Items[i].SubItems[2].Text : lsvFileData.Items[i].SubItems[0].Text));

                    }
                    else
                    {
                        if (bSkip)
                        {
                            SetMsg(string.Format("User Insert Skip (UID:{0}, File:{1})", strUID, radioButton1.Checked ? lsvFileData.Items[i].SubItems[2].Text : lsvFileData.Items[i].SubItems[0].Text));
                            if (radioButton1.Checked)
                                lsvFileData.Items[i].SubItems[3].Text = "skip";
                            else
                                lsvFileData.Items[i].SubItems[1].Text = "skip";
                        }
                        else
                        {
                            SetMsg(string.Format("User Insert Fail (UID:{0}, File:{1})", strUID, radioButton1.Checked ? lsvFileData.Items[i].SubItems[2].Text : lsvFileData.Items[i].SubItems[0].Text));
                            if (radioButton1.Checked)
                                lsvFileData.Items[i].SubItems[3].Text = "fail";
                            else
                                lsvFileData.Items[i].SubItems[1].Text = "fail";
                        }
                    }
                }
                

                nProcCount++;
                progressBar1.Value = nProcCount;

                if (count <= nProcCount)
                    return;
                if ((i + 1 == lsvFileData.Items.Count) && count > nProcCount)
                    i = 0;


            }
        }

        private bool ExtractFirTextEncode(ref UCBioAPI.Type.FIR_TEXTENCODE TextFIR, int lstIndex, string strUID)
        {
            byte[][] textFirBuff1 = new byte[10][];
            byte[][] textFirBuff2 = new byte[10][];

            FileManager fileMgr = new FileManager();

            if (radioButton1.Checked)
            {
                string[] allFiles = Directory.GetFiles(txtPath.Text, string.Format("{0:d8}-*.min", strUID), SearchOption.AllDirectories);
                if (allFiles.Length < 2)
                    return false;

                for (int i = 0; i < 10; i++)
                {
                    string[] strPath = Directory.GetFiles(txtPath.Text, string.Format("{0:d8}-{1:00}-*.min", strUID, i + 1), SearchOption.AllDirectories);
                    if (strPath.Length > 1)
                    {
                        textFirBuff1[i] = fileMgr.ReadByteArray(strPath[0]);
                        textFirBuff2[i] = fileMgr.ReadByteArray(strPath[1]);
                    }
                }
                //textfirBuff1 = fileMgr.ReadByteArray(string.Format("{0}\\{1:d8}-{2:00}-0.min", txtPath.Text, lsvFileData.Items[lstIndex].SubItems[0].Text, lsvFileData.Items[lstIndex].SubItems[1].Text));
                //textfirBuff2 = fileMgr.ReadByteArray(string.Format("{0}\\{1:d8}-{2:00}-1.min", txtPath.Text, lsvFileData.Items[lstIndex].SubItems[0].Text, lsvFileData.Items[lstIndex].SubItems[1].Text));
            }
            else
            {
                string[] allFiles = Directory.GetFiles(txtPath.Text, string.Format("{0}*.min", lsvFileData.Items[lstIndex].Name), SearchOption.AllDirectories);

                textFirBuff1[0] = fileMgr.ReadByteArray(allFiles[0]);
                textFirBuff2[0] = fileMgr.ReadByteArray(allFiles[1]);
            }

            UCBioAPI.Type.HFIR hFIR = null;
            UCBioAPI.Export.EXPORT_DATA ExportData = new UCBioAPI.Export.EXPORT_DATA();
            UCBioAPI.Type.TEMPLATE_TYPE templateType = UCBioAPI.Type.TEMPLATE_TYPE.SIZE400;
            ExportData.TemplateType = (uint)templateType;
            ExportData.FingerInfo = new UCBioAPI.Export.FINGER_BLOCK[SIZE.MAX_FINGER];

            for (int i = 0; i < textFirBuff1.Length; i++)
            {
                if (textFirBuff1[i] == null) continue;

                ExportData.FingerNum++;
                ExportData.SamplesPerFinger = 2;
                //ExportData.FingerInfo = (UCBioAPI_FINGER_BLOCK*)realloc(ExportData.FingerInfo, ExportData.FingerNum*sizeof(UCBioAPI_FINGER_BLOCK));
                //ExportData.FingerInfo[m_nFPCount].Length = sizeof(UCBioAPI_FINGER_BLOCK);
                ExportData.FingerInfo[ExportData.FingerNum - 1].FingerID = (byte)(i + 1); // ExportData.FingerNum;
                ExportData.FingerInfo[ExportData.FingerNum - 1].Template = new UCBioAPI.Export.TEMPLATE_BLOCK[ExportData.SamplesPerFinger];
                //ExportData.FingerInfo[m_nFPCount].Template[0].Length = 400;
                ExportData.FingerInfo[ExportData.FingerNum - 1].Template[0].Data = new byte[400];
                //ExportData.FingerInfo[m_nFPCount].Template[1].Length = 400;
                ExportData.FingerInfo[ExportData.FingerNum - 1].Template[1].Data = new byte[400];
                Common.memcpy(ExportData.FingerInfo[ExportData.FingerNum - 1].Template[0].Data, 0, textFirBuff1[i], 0, 400);
                Common.memcpy(ExportData.FingerInfo[ExportData.FingerNum - 1].Template[1].Data, 0, textFirBuff2[i], 0, 400);
            }



            UCBioAPI.Export export = new UCBioAPI.Export(Global.ucBioAPI);
            uint dwRet = export.ImportDataToFIR(ExportData, UCBioAPI.Type.FIR_PURPOSE.ENROLL, out hFIR);
            if (dwRet == UCBioAPI.Error.NONE)
            {
                dwRet = Global.ucBioAPI.GetTextFIRFromHandle(hFIR, out TextFIR, false);
                if (dwRet != UCBioAPI.Error.NONE)
                {
                    SetMsg(string.Format("User Insert Skip (UID:{0}, File:{1})", strUID, radioButton1.Checked ? lsvFileData.Items[lstIndex].SubItems[2].Text : lsvFileData.Items[lstIndex].SubItems[0].Text));
                    return false;

                }
            }
            else
            {
                SetMsg(string.Format("User Insert Skip (UID:{0}, File:{1})", strUID, radioButton1.Checked ? lsvFileData.Items[lstIndex].SubItems[2].Text : lsvFileData.Items[lstIndex].SubItems[0].Text));
                return false;

            }



            return true;
        }

        //private bool InsertUser(string strID, byte[] textfirBuff, int niswisechar)
        private bool InsertUser(string strID, int authValue)
        {
            bool bResult = true;

            int longSize = 4;
            User user = new User();
            user.ID = Convert.ToInt32(strID);
            user.Name = strID;
            user.Unique = strID;
            user.Type = 0;
            user.RegDate = DateTime.Now.ToString("yyyyMMddHHmmsss");
            user.OptDateLimit = 0;
            user.DateLimit = DateTime.Now.ToString("yyyyMMddyyyyMMdd");
            user.AccessType = 0;
            user.Password = "";
            user.Identify = 1;
            user.VerifyLevel = 0;
            user.AccessGroup = Global.NONE_DEFINED;
            user.PassbackStatus = Global.NONE_DEFINED;
            user.UserMessage = "";
            user.RemotePW = "";
            user.UdatePassword = "";
            user.Notice = "";
            user.Partition = 1;
            user.FaceIdentify = 1;
            //user.DuressFinger = new byte[20]{0x00000000000000000000};
            //user.AuthValue = 65; // 지문
            user.AuthValue = authValue;

            byte retVal = 0;
            if (rdbUNISv3.Checked)
            {
                retVal = SocketManager.UDBClient.dbRecordWrite("tUser", 21,
                       "L_ID", UDBClient.DefColType.COL_LONG, user.ID, longSize,
                       "C_Name", UDBClient.DefColType.COL_VCHAR, user.Name, Common.GetLength(user.Name),
                       "C_Unique", UDBClient.DefColType.COL_VCHAR, user.Unique, Common.GetLength(user.Unique),
                       "L_Type", UDBClient.DefColType.COL_LONG, user.Type, longSize,
                       "C_Regdate", UDBClient.DefColType.COL_CHAR, user.RegDate, Common.GetLength(user.RegDate),
                       "L_OptDateLimit", UDBClient.DefColType.COL_LONG, user.OptDateLimit, longSize,
                       "C_DateLimit", UDBClient.DefColType.COL_CHAR, user.DateLimit, Common.GetLength(user.DateLimit),
                       "L_AccessType", UDBClient.DefColType.COL_LONG, user.AccessType, longSize,
                       "C_Password", UDBClient.DefColType.COL_VCHAR, user.Password, Common.GetLength(user.Password),
                       "L_Identify", UDBClient.DefColType.COL_LONG, user.Identify, longSize,
                       "L_VerifyLevel", UDBClient.DefColType.COL_LONG, user.VerifyLevel, longSize,
                       "C_AccessGroup", UDBClient.DefColType.COL_CHAR, user.AccessGroup, Common.GetLength(user.AccessGroup),
                       "C_PassbackStatus", UDBClient.DefColType.COL_CHAR, user.PassbackStatus, Common.GetLength(user.PassbackStatus),
                       "L_IsNotice", UDBClient.DefColType.COL_LONG, user.IsNotice, longSize,
                       "C_UserMessage", UDBClient.DefColType.COL_VCHAR, user.UserMessage, Common.GetLength(user.UserMessage),
                       "L_Blacklist", UDBClient.DefColType.COL_LONG, user.Blacklist, longSize,
                    //"C_RemotePW", UDBClient.DefColType.COL_VCHAR, user.RemotePW, Common.GetLength(user.RemotePW),
                    //"L_LogonLocked", UDBClient.DefColType.COL_LONG, user.LogonLocked, longSize,
                    //"C_UdatePassword", UDBClient.DefColType.COL_CHAR, user.UdatePassword, Common.GetLength(user.UdatePassword),
                       "C_Notice", UDBClient.DefColType.COL_VCHAR, user.Notice, Common.GetLength(user.Notice),
                       "L_ExceptPassback", UDBClient.DefColType.COL_LONG, user.ExceptPassback, longSize,
                       "L_Partition", UDBClient.DefColType.COL_LONG, user.Partition, longSize,
                       "L_FaceIdentify", UDBClient.DefColType.COL_LONG, user.FaceIdentify, longSize,
                       "L_AuthValue", UDBClient.DefColType.COL_LONG, user.AuthValue, longSize
                       );
            }
            else
            {
                retVal = SocketManager.UDBClient.dbRecordWrite("tUser", 24,
                      "L_ID", UDBClient.DefColType.COL_LONG, user.ID, longSize,
                      "C_Name", UDBClient.DefColType.COL_VCHAR, user.Name, Common.GetLength(user.Name),
                      "C_Unique", UDBClient.DefColType.COL_VCHAR, user.Unique, Common.GetLength(user.Unique),
                      "L_Type", UDBClient.DefColType.COL_LONG, user.Type, longSize,
                      "C_Regdate", UDBClient.DefColType.COL_CHAR, user.RegDate, Common.GetLength(user.RegDate),
                      "L_OptDateLimit", UDBClient.DefColType.COL_LONG, user.OptDateLimit, longSize,
                      "C_DateLimit", UDBClient.DefColType.COL_CHAR, user.DateLimit, Common.GetLength(user.DateLimit),
                      "L_AccessType", UDBClient.DefColType.COL_LONG, user.AccessType, longSize,
                      "C_Password", UDBClient.DefColType.COL_VCHAR, user.Password, Common.GetLength(user.Password),
                      "L_Identify", UDBClient.DefColType.COL_LONG, user.Identify, longSize,
                      "L_VerifyLevel", UDBClient.DefColType.COL_LONG, user.VerifyLevel, longSize,
                      "C_AccessGroup", UDBClient.DefColType.COL_CHAR, user.AccessGroup, Common.GetLength(user.AccessGroup),
                      "C_PassbackStatus", UDBClient.DefColType.COL_CHAR, user.PassbackStatus, Common.GetLength(user.PassbackStatus),
                      "L_IsNotice", UDBClient.DefColType.COL_LONG, user.IsNotice, longSize,
                      "C_UserMessage", UDBClient.DefColType.COL_VCHAR, user.UserMessage, Common.GetLength(user.UserMessage),
                      "L_Blacklist", UDBClient.DefColType.COL_LONG, user.Blacklist, longSize,
                      "C_RemotePW", UDBClient.DefColType.COL_VCHAR, user.RemotePW, Common.GetLength(user.RemotePW),
                      "L_LogonLocked", UDBClient.DefColType.COL_LONG, user.LogonLocked, longSize,
                      "C_UdatePassword", UDBClient.DefColType.COL_CHAR, user.UdatePassword, Common.GetLength(user.UdatePassword),
                      "C_Notice", UDBClient.DefColType.COL_VCHAR, user.Notice, Common.GetLength(user.Notice),
                      "L_ExceptPassback", UDBClient.DefColType.COL_LONG, user.ExceptPassback, longSize,
                      "L_Partition", UDBClient.DefColType.COL_LONG, user.Partition, longSize,
                      "L_FaceIdentify", UDBClient.DefColType.COL_LONG, user.FaceIdentify, longSize,
                      "L_AuthValue", UDBClient.DefColType.COL_LONG, user.AuthValue, longSize
                      );
            }

            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            {
                MessageBox.Show("[W:tUser] Fail to Regist Employe");
                bResult = false;
            }

            Employee employee = new Employee();
            employee.ID = user.ID;
            employee.Office = Global.NONE_DEFINED;
            employee.Post = Global.NONE_DEFINED;
            employee.Staff = Global.NONE_DEFINED;
            employee.Authority = Global.NONE_DEFINED;
            employee.Work = Global.NONE_DEFINED;
            employee.Meal = Global.NONE_DEFINED;
            employee.Money = Global.NONE_DEFINED;
            employee.Phone = "";
            employee.Email = "";
            employee.Address = "";
            employee.Remark = "";

            // 사원정보 등록
            retVal = SocketManager.UDBClient.dbRecordWrite("tEmploye", 12,
                        "L_UID", UDBClient.DefColType.COL_LONG, employee.ID, longSize,
                        "C_Office", UDBClient.DefColType.COL_VCHAR, employee.Office, Common.GetLength(employee.Office),
                        "C_Post", UDBClient.DefColType.COL_VCHAR, employee.Post, Common.GetLength(employee.Post),
                        "C_Staff", UDBClient.DefColType.COL_VCHAR, employee.Staff, Common.GetLength(employee.Staff),
                        "C_Authority", UDBClient.DefColType.COL_CHAR, employee.Authority, Common.GetLength(employee.Authority),
                        "C_Work", UDBClient.DefColType.COL_CHAR, employee.Work, Common.GetLength(employee.Work),
                        "C_Meal", UDBClient.DefColType.COL_CHAR, employee.Meal, Common.GetLength(employee.Meal),
                        "C_Money", UDBClient.DefColType.COL_CHAR, employee.Money, Common.GetLength(employee.Money),
                        "C_Phone", UDBClient.DefColType.COL_VCHAR, employee.Phone, Common.GetLength(employee.Phone),
                        "C_Email", UDBClient.DefColType.COL_VCHAR, employee.Email, Common.GetLength(employee.Email),
                        "C_Address", UDBClient.DefColType.COL_VCHAR, employee.Address, Common.GetLength(employee.Address),
                        "C_Remark", UDBClient.DefColType.COL_VCHAR, employee.Remark, Common.GetLength(employee.Remark)
                        );

            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            {
                MessageBox.Show("[W:tEmploye] Fail to Regist Employe");
                bResult = false;
            }

            //if (textfirBuff.Length > 0)
            //{
            //    int niswidechar = 0;

            //    retVal = SocketManager.UDBClient.dbRecordWrite("iUserFinger", 3,
            //                "L_UID", UDBClient.DefColType.COL_LONG, Convert.ToInt32(strID), longSize,
            //                "L_IsWideChar", UDBClient.DefColType.COL_LONG, niswidechar, longSize,
            //                "B_TextFIR", UDBClient.DefColType.COL_LVBINARY, textfirBuff, Common.GetLength(textfirBuff));
            //    if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            //    {
            //        MessageBox.Show("[W:iUserFinger] Fail to Regist Employe");
            //        bResult = false;
            //    }

            //}

            return bResult;
        }

        private bool InsertFPDB(int nUID, byte[] textfirBuff, int d_iswidechar)
        {
            bool bResult = true;

            int longSize = 4;

            if (textfirBuff.Length > 0)
            {
                byte[] id = new byte[4]; byte[] l_id = new byte[4];
                string strQuery = string.Format("where L_UID = {0}", nUID);
                byte retVal = SocketManager.UDBClient.dbRecordRead("iUserFinger", 1, strQuery,
                       "L_UID", UDBClient.DefColType.COL_LONG, id, longSize, l_id);
                if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    if (textfirBuff.Length > 0) // 지문이 이미 등록되어 있는경우 Update
                    {
                        retVal = SocketManager.UDBClient.dbRecordUpdate("iUserFinger", 2, strQuery,
                                    "L_IsWideChar", UDBClient.DefColType.COL_LONG, d_iswidechar, 4,
                                    "B_TextFIR", UDBClient.DefColType.COL_LVBINARY, textfirBuff, Common.GetLength(textfirBuff));

                        if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                        {
                            MessageBox.Show("[U:iUserFinger] Fail to Modify Employe");
                            bResult = false;
                        }
                    }
                    else // 등록된 지문 삭제
                    {
                        retVal = SocketManager.UDBClient.dbRecordDelete("iUserFinger", strQuery);
                        if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                        {
                            MessageBox.Show("[D:iUserFinger] Fail to Modify Employe");
                            bResult = false;
                        }
                    }
                }
                else if (retVal == (byte)UDBClient.DefRsp.RSP_NODATA)
                {
                    // 지문이 등록되어 있지 않은 경우 Insert
                    if (textfirBuff.Length > 0)
                    {
                        retVal = SocketManager.UDBClient.dbRecordWrite("iUserFinger", 3,
                                    "L_UID", UDBClient.DefColType.COL_LONG, nUID, 4,
                                    "L_IsWideChar", UDBClient.DefColType.COL_LONG, d_iswidechar, 4,
                                    "B_TextFIR", UDBClient.DefColType.COL_LVBINARY, textfirBuff, Common.GetLength(textfirBuff));
                        if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                        {
                            MessageBox.Show("[W:iUserFinger] Fail to Regist Employe");
                            bResult = false;
                        }
                    }
                }
            }

            return bResult;
        }

        private bool InsertFADB(int nUID, byte[] buff, int size)
        {
            bool bResult = true;

            int longSize = 4;

            if (size > 0)
            {
                byte[] id = new byte[4]; byte[] l_id = new byte[4];
                string strQuery = string.Format("where L_UID = {0}", nUID);
                byte retVal = SocketManager.UDBClient.dbRecordRead("iUserFace", 1, strQuery,
                       "L_UID", UDBClient.DefColType.COL_LONG, id, longSize, l_id);
                if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    retVal = SocketManager.UDBClient.dbRecordUpdate("iUserFinger", 1, strQuery,
                                "B_Face", UDBClient.DefColType.COL_LVBINARY, buff, Common.GetLength(buff));

                    if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        MessageBox.Show("[U:iUserFace] Fail to Modify Employe");
                        bResult = false;
                    }
                }
                else if (retVal == (byte)UDBClient.DefRsp.RSP_NODATA)
                {
                    retVal = SocketManager.UDBClient.dbRecordWrite("iUserFace", 2,
                                "L_UID", UDBClient.DefColType.COL_LONG, nUID, 4,
                                "B_Face", UDBClient.DefColType.COL_LVBINARY, buff, Common.GetLength(buff));
                    if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        MessageBox.Show("[W:iUserFace] Fail to Regist Employe");
                        bResult = false;
                    }
                }
            }

            return bResult;
        }

        private void btnSearchDB_Click(object sender, EventArgs e)
        {
            lsvDBData.Items.Clear();

            if (rdbFP.Checked)
            {
                byte[] d_id = new byte[4];
                byte[] d_IsWideChar = new byte[4];
                byte[] d_Finger = new byte[SIZE.FINGER + 1]; byte[] l_Finger = new byte[4];
                byte[] len = new byte[4];

                byte retVal = SocketManager.UDBClient.dbFetchRead("iUserFinger", 3, "",
                    "L_UID", UDBClient.DefColType.COL_LONG, d_id, d_id.Length, len,
                    "L_isWideChar", UDBClient.DefColType.COL_LONG, d_IsWideChar, d_IsWideChar.Length, len,
                    "B_textFIR", UDBClient.DefColType.COL_LVBINARY, d_Finger, d_Finger.Length, l_Finger
                    );

                while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    retVal = SocketManager.UDBClient.dbFetchGet();
                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        UserFinger uf = new UserFinger();
                        uf.ID = BitConverter.ToInt32(d_id, 0);
                        uf.IsWideChar = BitConverter.ToInt32(d_IsWideChar, 0);
                        uf.strTextFIR = Common.GetString(d_Finger, 0, BitConverter.ToInt32(l_Finger, 0));


                        // 지문
                        bool fOccurErrorForFingerID;
                        UCBioAPI.Type.FIR_TEXTENCODE textFIR = new UCBioAPI.Type.FIR_TEXTENCODE();
                        UCBioAPI.Type.INPUT_FIR inputFIR = new UCBioAPI.Type.INPUT_FIR();
                        UCBioAPI.Export.EXPORT_DATA exportData = new UCBioAPI.Export.EXPORT_DATA();
                        textFIR.IsWideChar = BitConverter.ToInt32(d_IsWideChar, 0) == 0 ? false : true;
                        textFIR.TextFIR = Common.GetString(d_Finger, 0, BitConverter.ToInt32(l_Finger, 0));

                        inputFIR.Form = UCBioAPI.Type.INPUT_FIR_FORM.TEXTENCODE;
                        inputFIR.InputFIR.TextFIR = textFIR;

                        UCBioAPI.Type.TEMPLATE_TYPE templateType;
                        templateType = UCBioAPI.Type.TEMPLATE_TYPE.SIZE400;

                        UCBioAPI.Export export = new UCBioAPI.Export(Global.ucBioAPI);
                        uint dwRet = export.FIRToTemplate(inputFIR, out exportData, templateType);

                        /*
                        // 존재하는 손가락에 +1, 내려갈 손가락에 +1; 도합2가 되면 내려감, 1이면 존재하되 내려가지 않는 손가락
                        byte[] fpDown = new byte[10]; // 손가락별 값([0]:오른엄지, [1]:오른검지..[4]오른소지, [5]왼엄지, [6]:왼검지..[9]:왼소지)
                        int i;
                        for (i = 0; i < exportData.FingerNum; i++)
                        {
                            if (exportData.FingerInfo[i].FingerID > (byte)UCBioAPI.Type.FINGER_ID.UNKNOWN && exportData.FingerInfo[i].FingerID < 11)
                                fpDown[exportData.FingerInfo[i].FingerID - 1] = 1; //Finger ID ==> 1 ~ 10까지 가짐
                            else
                            {
                                fOccurErrorForFingerID = true;
                                MessageBox.Show(string.Format("Finger ID Error.!!!!(MakeUserData) {0}", uf.ID));
                            }
                        }
                        */

                        ListViewItem lvi = new ListViewItem(string.Format("{0:00000000}", uf.ID));
                        lvi.Tag = uf;
                        lvi.Checked = true;
                        lvi.SubItems.Add(exportData.FingerNum.ToString());
                        lvi.SubItems.Add("");
                        lvi.SubItems.Add("");
                        lsvDBData.Items.Add(lvi);

                    }
                }
                if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                {
                    MessageBox.Show("[R:iUserFinger] Fail to get User Finger List.!!!");
                }
                SocketManager.UDBClient.dbFetchEnd();
            }
            else if (rdbFA.Checked)
            { //Face/////////////////////////////////////////////////////////////////////////////////////////////////////            

                byte[] d_id = new byte[4];
                byte[] d_face = new byte[SIZE.FACE + 1]; byte[] l_face = new byte[4];
                byte[] len = new byte[4];

                byte retVal = SocketManager.UDBClient.dbFetchRead(DBTable.iUserFace, 2, "",
                    "L_UID", UDBClient.DefColType.COL_LONG, d_id, d_id.Length, len,
                    "B_Face", UDBClient.DefColType.COL_LVBINARY, d_face, d_face.Length, l_face
                    );

                while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    Array.Clear(d_face, 0, d_face.Length);
                    Array.Clear(l_face, 0, l_face.Length);

                    retVal = SocketManager.UDBClient.dbFetchGet();
                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        UserFace uf = new UserFace();
                        uf.ID = BitConverter.ToInt32(d_id, 0);
                        uf.FaceLen = BitConverter.ToInt32(l_face, 0);
                        Common.memcpy(uf.Face, 0, d_face, 0, uf.FaceLen);

                        byte[] bArr = new byte[4];
                        Common.memcpy(bArr, 0, d_face, 8, 4);
                        int nFaCount = BitConverter.ToInt32(bArr, 0);

                        ListViewItem lvi = new ListViewItem(string.Format("{0:00000000}", uf.ID));
                        lvi.Tag = uf;
                        lvi.Checked = true;
                        lvi.SubItems.Add(nFaCount.ToString());
                        lvi.SubItems.Add("");
                        lvi.SubItems.Add("");
                        lsvDBData.Items.Add(lvi);
                    }

                    Array.Clear(d_id, 0, 4);
                    Array.Clear(d_face, 0, SIZE.FACE + 1);
                }
                if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                {
                    MessageBox.Show("[R:iUserFace] Fail to get User Face List.!!!");
                }
                SocketManager.UDBClient.dbFetchEnd();
            }

        }

        private void btnExportDB_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog folderDlg = new FolderBrowserDialog();
            folderDlg.SelectedPath = m_path;
            if (folderDlg.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                m_path = folderDlg.SelectedPath;

                progressBar2.Maximum = lsvDBData.CheckedItems.Count;
                progressBar2.Value = 0;

                if (rdbFP.Checked)
                {
                    for (int lsvIdx = 0; lsvIdx < lsvDBData.Items.Count; lsvIdx++)
                    {
                        if (!lsvDBData.Items[lsvIdx].Checked) continue;

                        UserFinger uf = (UserFinger)lsvDBData.Items[lsvIdx].Tag;

                        // 지문
                        bool fOccurErrorForFingerID;
                        UCBioAPI.Type.FIR_TEXTENCODE textFIR = new UCBioAPI.Type.FIR_TEXTENCODE();
                        UCBioAPI.Type.INPUT_FIR inputFIR = new UCBioAPI.Type.INPUT_FIR();
                        UCBioAPI.Export.EXPORT_DATA exportData = new UCBioAPI.Export.EXPORT_DATA();
                        textFIR.IsWideChar = uf.IsWideChar == 0 ? false : true; ; // BitConverter.ToInt32(d_IsWideChar, 0) == 0 ? false : true;
                        textFIR.TextFIR = uf.strTextFIR; // Common.GetString(d_Finger, 0, BitConverter.ToInt32(l_Finger, 0));

                        inputFIR.Form = UCBioAPI.Type.INPUT_FIR_FORM.TEXTENCODE;
                        inputFIR.InputFIR.TextFIR = textFIR;

                        UCBioAPI.Type.TEMPLATE_TYPE templateType;
                        //if (SystemConfig.ServerConfig.FingerPrint.TemplateFormat == (int)UCBioAPI.Type.TEMPLATE_FORMAT.TEMPLATE_FORMAT_UNION400)
                        templateType = UCBioAPI.Type.TEMPLATE_TYPE.SIZE400;
                        //else if (SystemConfig.ServerConfig.FingerPrint.TemplateFormat == (int)UCBioAPI.Type.TEMPLATE_FORMAT.TEMPLATE_FORMAT_ISO500)
                        //    templateType = UCBioAPI.Type.TEMPLATE_TYPE.SIZE500;
                        //else if (SystemConfig.ServerConfig.FingerPrint.TemplateFormat == (int)UCBioAPI.Type.TEMPLATE_FORMAT.TEMPLATE_FORMAT_ISO600)
                        //    templateType = UCBioAPI.Type.TEMPLATE_TYPE.SIZE600;
                        //else
                        //    templateType = UCBioAPI.Type.TEMPLATE_TYPE.SIZE400; // 기본 UNION Type (400)

                        UCBioAPI.Export export = new UCBioAPI.Export(Global.ucBioAPI);
                        uint dwRet = export.FIRToTemplate(inputFIR, out exportData, templateType);


                        // 존재하는 손가락에 +1, 내려갈 손가락에 +1; 도합2가 되면 내려감, 1이면 존재하되 내려가지 않는 손가락
                        byte[] fpDown = new byte[10]; // 손가락별 값([0]:오른엄지, [1]:오른검지..[4]오른소지, [5]왼엄지, [6]:왼검지..[9]:왼소지)

                        for (int i = 0; i < exportData.FingerNum; i++)
                        {
                            if (exportData.FingerInfo[i].FingerID > (byte)UCBioAPI.Type.FINGER_ID.UNKNOWN && exportData.FingerInfo[i].FingerID < 11)
                                fpDown[exportData.FingerInfo[i].FingerID - 1] = 1; //Finger ID ==> 1 ~ 10까지 가짐
                            else
                            {
                                fOccurErrorForFingerID = true;
                                MessageBox.Show(string.Format("Finger ID Error.!!!!(MakeUserData) {0}", uf.ID));
                            }
                        }

                        //long fpCount = 0, fpIdx;
                        //for (i = 0; i < 10; i++)
                        //{
                        //    fpIdx = SystemConfig.ServerConfig.FingerPrint.fingerOrder[i] - '0';
                        //    if (fpIdx < 0 || fpIdx > 9) break;
                        //    if (fpDown[fpIdx] == 1)  // 손가락 존재함
                        //    {
                        //        fpDown[fpIdx]++;
                        //        fpCount++;
                        //        if (fpCount == SystemConfig.ServerConfig.FingerPrint.downFpNum) break;
                        //    }
                        //}

                        bool isSuccess = true;
                        for (int i = 0; i < exportData.FingerNum; i++)
                        {
                            //if (exportData.FingerInfo[i].FingerID - 1 < 0 || fpDown.Length < exportData.FingerInfo[i].FingerID - 1) continue; // 데이터 사이즈 예외처리
                            //if (fpDown[exportData.FingerInfo[i].FingerID - 1] < 2) continue; // 다운로드 대상이 아님
                            //if (exportData.FingerInfo[i].FingerID < (int)UCBioAPI.Type.FINGER_ID.RIGHT_THUMB || exportData.FingerInfo[i].FingerID > (int)UCBioAPI.Type.FINGER_ID.LEFT_LITTLE) continue; // 1~10 범위 밖의 값은 skip

                            byte[] tmpBuff = new byte[exportData.FingerInfo[i].Template[0].Data.Length];
                            Common.memcpy(tmpBuff, 0, exportData.FingerInfo[i].Template[0].Data, 0, tmpBuff.Length);
                            FileManager fileMgr = new FileManager();
                            fileMgr.WriteByteArray(string.Format("{0}\\{1:00000000}-{2:d2}-0.min", folderDlg.SelectedPath, uf.ID, exportData.FingerInfo[i].FingerID), tmpBuff);
                            tmpBuff = new byte[exportData.FingerInfo[i].Template[1].Data.Length];
                            Common.memcpy(tmpBuff, 0, exportData.FingerInfo[i].Template[1].Data, 0, tmpBuff.Length);
                            fileMgr.WriteByteArray(string.Format("{0}\\{1:00000000}-{2:d2}-1.min", folderDlg.SelectedPath, uf.ID, exportData.FingerInfo[i].FingerID), tmpBuff);

                        }

                        lsvDBData.Items[lsvIdx].SubItems[2].Text = string.Format("{0}\\{1:00000000}-{2:d2}-X.min", folderDlg.SelectedPath, uf.ID, exportData.FingerNum);
                        lsvDBData.Items[lsvIdx].SubItems[3].Text = isSuccess == true ? "success" : "fail";

                        progressBar2.Value = progressBar2.Value + 1;
                    }
                }
                else if (rdbFA.Checked)
                {
                    for (int lsvIdx = 0; lsvIdx < lsvDBData.Items.Count; lsvIdx++)
                    {
                        if (!lsvDBData.Items[lsvIdx].Checked) continue;

                        UserFace uf = (UserFace)lsvDBData.Items[lsvIdx].Tag;

                        FileManager fileMgr = new FileManager();
                        fileMgr.WriteByteArray(string.Format("{0}\\{1:00000000}-{2}.dat", folderDlg.SelectedPath, uf.ID, uf.FaceLen), uf.Face);


                        lsvDBData.Items[lsvIdx].SubItems[2].Text = string.Format("{0}\\{1:00000000}-{2}.dat", folderDlg.SelectedPath, uf.ID, uf.FaceLen);
                        lsvDBData.Items[lsvIdx].SubItems[3].Text = "success";

                        progressBar2.Value = progressBar2.Value + 1;
                    }
                }
            }

            SetMsg("Complete! export from db");
        }


        //private void btnExportDB_Click(object sender, EventArgs e)
        //{
        //    FolderBrowserDialog folderDlg = new FolderBrowserDialog();
        //    folderDlg.SelectedPath = m_path;
        //    if (folderDlg.ShowDialog() == System.Windows.Forms.DialogResult.OK)
        //    {
        //        m_path = folderDlg.SelectedPath;

        //        int nCount = 0;
        //        SocketManager.UDBClient.dbGetRecordCount("iUserFinger", "", ref nCount);

        //        progressBar1.Maximum = nCount + 1;
        //        progressBar1.Value = 0;

        //        byte[] d_id = new byte[4];
        //        byte[] d_IsWideChar = new byte[4];
        //        byte[] d_Finger = new byte[SIZE.FINGER + 1]; byte[] l_Finger = new byte[4];
        //        byte[] len = new byte[4];

        //        byte retVal = SocketManager.UDBClient.dbFetchRead("iUserFinger", 3, "",
        //            "L_UID", UDBClient.DefColType.COL_LONG, d_id, d_id.Length, len,
        //            "L_isWideChar", UDBClient.DefColType.COL_LONG, d_IsWideChar, d_IsWideChar.Length, len,
        //            "B_textFIR", UDBClient.DefColType.COL_LVBINARY, d_Finger, d_Finger.Length, l_Finger
        //            );

        //        while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
        //        {
        //            retVal = SocketManager.UDBClient.dbFetchGet();
        //            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
        //            {
        //                UserFinger uf = new UserFinger();
        //                uf.ID = BitConverter.ToInt32(d_id, 0);
        //                uf.IsWideChar = BitConverter.ToInt32(d_IsWideChar, 0);
        //                //uf.strTextFIR = Common.GetString(d_Finger, 0, BitConverter.ToInt32(l_Finger, 0));


        //                // 지문
        //                bool fOccurErrorForFingerID;
        //                UCBioAPI.Type.FIR_TEXTENCODE textFIR = new UCBioAPI.Type.FIR_TEXTENCODE();
        //                UCBioAPI.Type.INPUT_FIR inputFIR = new UCBioAPI.Type.INPUT_FIR();
        //                UCBioAPI.Export.EXPORT_DATA exportData = new UCBioAPI.Export.EXPORT_DATA();
        //                textFIR.IsWideChar = BitConverter.ToInt32(d_IsWideChar, 0) == 0 ? false : true;
        //                textFIR.TextFIR = Common.GetString(d_Finger, 0, BitConverter.ToInt32(l_Finger, 0));

        //                inputFIR.Form = UCBioAPI.Type.INPUT_FIR_FORM.TEXTENCODE;
        //                inputFIR.InputFIR.TextFIR = textFIR;

        //                UCBioAPI.Type.TEMPLATE_TYPE templateType;
        //                //if (SystemConfig.ServerConfig.FingerPrint.TemplateFormat == (int)UCBioAPI.Type.TEMPLATE_FORMAT.TEMPLATE_FORMAT_UNION400)
        //                templateType = UCBioAPI.Type.TEMPLATE_TYPE.SIZE400;
        //                //else if (SystemConfig.ServerConfig.FingerPrint.TemplateFormat == (int)UCBioAPI.Type.TEMPLATE_FORMAT.TEMPLATE_FORMAT_ISO500)
        //                //    templateType = UCBioAPI.Type.TEMPLATE_TYPE.SIZE500;
        //                //else if (SystemConfig.ServerConfig.FingerPrint.TemplateFormat == (int)UCBioAPI.Type.TEMPLATE_FORMAT.TEMPLATE_FORMAT_ISO600)
        //                //    templateType = UCBioAPI.Type.TEMPLATE_TYPE.SIZE600;
        //                //else
        //                //    templateType = UCBioAPI.Type.TEMPLATE_TYPE.SIZE400; // 기본 UNION Type (400)

        //                UCBioAPI.Export export = new UCBioAPI.Export(Global.ucBioAPI);
        //                uint dwRet = export.FIRToTemplate(inputFIR, out exportData, templateType);


        //                // 존재하는 손가락에 +1, 내려갈 손가락에 +1; 도합2가 되면 내려감, 1이면 존재하되 내려가지 않는 손가락
        //                byte[] fpDown = new byte[10]; // 손가락별 값([0]:오른엄지, [1]:오른검지..[4]오른소지, [5]왼엄지, [6]:왼검지..[9]:왼소지)
        //                int i;
        //                for (i = 0; i < exportData.FingerNum; i++)
        //                {
        //                    if (exportData.FingerInfo[i].FingerID > (byte)UCBioAPI.Type.FINGER_ID.UNKNOWN && exportData.FingerInfo[i].FingerID < 11)
        //                        fpDown[exportData.FingerInfo[i].FingerID - 1] = 1; //Finger ID ==> 1 ~ 10까지 가짐
        //                    else
        //                    {
        //                        fOccurErrorForFingerID = true;
        //                        MessageBox.Show(string.Format("Finger ID Error.!!!!(MakeUserData) {0}", uf.ID));
        //                    }
        //                }

        //                //long fpCount = 0, fpIdx;
        //                //for (i = 0; i < 10; i++)
        //                //{
        //                //    fpIdx = SystemConfig.ServerConfig.FingerPrint.fingerOrder[i] - '0';
        //                //    if (fpIdx < 0 || fpIdx > 9) break;
        //                //    if (fpDown[fpIdx] == 1)  // 손가락 존재함
        //                //    {
        //                //        fpDown[fpIdx]++;
        //                //        fpCount++;
        //                //        if (fpCount == SystemConfig.ServerConfig.FingerPrint.downFpNum) break;
        //                //    }
        //                //}

        //                for (i = 0; i < exportData.FingerNum; i++)
        //                {
        //                    //if (exportData.FingerInfo[i].FingerID - 1 < 0 || fpDown.Length < exportData.FingerInfo[i].FingerID - 1) continue; // 데이터 사이즈 예외처리
        //                    //if (fpDown[exportData.FingerInfo[i].FingerID - 1] < 2) continue; // 다운로드 대상이 아님
        //                    //if (exportData.FingerInfo[i].FingerID < (int)UCBioAPI.Type.FINGER_ID.RIGHT_THUMB || exportData.FingerInfo[i].FingerID > (int)UCBioAPI.Type.FINGER_ID.LEFT_LITTLE) continue; // 1~10 범위 밖의 값은 skip



        //                    byte[] tmpBuff = new byte[exportData.FingerInfo[i].Template[0].Data.Length];
        //                    Common.memcpy(tmpBuff, 0, exportData.FingerInfo[i].Template[0].Data, 0, tmpBuff.Length);
        //                    FileManager fileMgr = new FileManager();
        //                    fileMgr.WriteByteArray(string.Format("{0}\\{1:00000000}_{2}-00.min", folderDlg.SelectedPath, uf.ID, i), tmpBuff);
        //                    tmpBuff = new byte[exportData.FingerInfo[i].Template[1].Data.Length];
        //                    Common.memcpy(tmpBuff, 0, exportData.FingerInfo[i].Template[1].Data, 0, tmpBuff.Length);
        //                    fileMgr.WriteByteArray(string.Format("{0}\\{1:00000000}_{2}-01.min", folderDlg.SelectedPath, uf.ID, i), tmpBuff);

        //                }



        //            }
        //            progressBar1.Value = progressBar1.Value + 1;
        //        }
        //        if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
        //        {
        //            MessageBox.Show("[R:iUserFinger] Fail to get User Finger List.!!!");
        //            //bResult = false;
        //        }
        //        SocketManager.UDBClient.dbFetchEnd();
        //    }

        //    SetMsg("Complete! export from db");
        //}

        #region Connect UDB Server
        private bool ConnectUDB()
        {
            try
            {
                string Version = "";

                SocketManager.UDBClient = new UDBClient("Main");
                byte retVal = SocketManager.UDBClient.svrConnect(txtDBIP.Text, Convert.ToInt32(txtDBPort.Text), ref Version);
                if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    //Global.UDBVersion = Version;
                    //udb_log.Info(string.Format("Main UDB Version : {0}", Version));

                    string dest = "";
                    if (SocketManager.UDBClient.dbGetsource(txtODBC.Text, txtDBID.Text, txtDBPwd.Text, ref dest) != (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        //udb_log.Error("[C:UDB] Fail to get UNIS_Database Source.");
                        MessageBox.Show("[C:UDB] Fail to get UNIS_Database Source.");
                        SocketManager.UDBClient.svrDisconnect();
                        return false;
                    }
                    if (SocketManager.UDBClient.dbConnect(txtODBC.Text, txtDBID.Text, txtDBPwd.Text) != (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        //udb_log.Error("[C:UDB] Fail to connect UNIS_Database");
                        MessageBox.Show("[C:UDB] Fail to connect UNIS_Database");
                        SocketManager.UDBClient.svrDisconnect();
                        return false;
                    }
                }
                else
                {
                    MessageBox.Show("[C:UDB] Fail to connect UDB_Server!");
                    return false;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(Common.ExtractExceptionMsg(ex));
                return false;
            }

            return true;
        }
        #endregion

        #region Connect server
        private bool ConnectServer()
        {
            try
            {
                // 서버 연결
                SocketManager.Client = new ClientManager(SocketType.SyncSocket);
                if (SocketManager.Client.Connect(txtAuthIP.Text, Convert.ToInt32(txtAuthPort.Text)))
                {
                    //  성공                          
                }
                else
                {
                    MessageBox.Show("Server connection failed!", "Warning");
                    return false;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(Common.ExtractExceptionMsg(ex));
                return false;
            }
            return true;
        }

        #endregion

        private void lblExPanel_Click(object sender, EventArgs e)
        {
            if (lblExPanel.Text == ">>")
            {
                lblExPanel.Text = "<<";
                this.Size = new Size(1050, 705);
            }
            else
            {
                lblExPanel.Text = ">>";
                this.Size = new Size(720, 705);
            }
        }

        private void lblExPanel_MouseEnter(object sender, EventArgs e)
        {
            lblExPanel.BackColor = Color.FromArgb(234, 234, 234);
        }

        private void lblExPanel_MouseLeave(object sender, EventArgs e)
        {
            lblExPanel.BackColor = SystemColors.Control;
        }

        private void SetMsg(string msg)
        {
            lsbLog.Items.Add(msg);
            lblStatus.Text = msg;
        }

        public bool BroadcastClientModify(JOB jobClass, JOB jobType, int jobDest, CHANGED_USERDATA_PROPERTY_1 up1, CHANGED_USERDATA_PROPERTY_2 up2/*BOOL ChangeFinger, BOOL ChangeRFID*/)
        {
            if (!SocketManager.Client.IsConnected) return false;

            PACKET_HEADER ph = new PACKET_HEADER();
            ph.Start = SocketManager.START_MARK;
            ph.Command = (byte)SocketManager.CMD.BROADCAST_SYNCH_DATA;
            ph.ClientID = SystemConfig.CID;
            ph.Param1 = (int)jobClass;
            ph.Param2 = (int)jobType;
            Common.memcpy(ph.Param3, 0, jobDest, 0, 4);
            //memcpy(ph.Param3, &jobDest, sizeof(long));
            if (up1.GetByte() > 0)
                ph.Param3[4] = up1.GetByte();
            else
                ph.Param3[4] = 0;
            if (up2.GetByte() > 0)
                ph.Param3[5] = up2.GetByte();
            else
                ph.Param3[5] = 0;
            ph.ExtraDataLen = 0;
            ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
            ph.ExtraCheckSum = 0;
            SocketManager.Client.SendMessage(DataManager.StructToByte(ph), false);

            return true;
        }

        public bool InsertAutoDownList(UDBClient udbClient, JOB Target, JOB Process, int id, string AccessGroup, string OffceCode)
        {
            bool bResult = true;
            string sRegTime = DateTime.Now.ToString("yyyyMMddHHmmss");
            int nRetryCount = 0;

            int tid = 0;
            int uid = 0;
            if (Target == JOB.CLASS_TERMINAL)
                tid = id;
            if (Target == JOB.CLASS_EMPLOYE)
                uid = id;

            byte retVal = udbClient.dbRecordWrite("tAutoDown", 10,
                                "C_RegTime", UDBClient.DefColType.COL_CHAR, sRegTime, Common.GetLength(sRegTime),
                                "L_CID", UDBClient.DefColType.COL_LONG, SystemConfig.CID, 4,
                                "L_Index", UDBClient.DefColType.COL_LONG, SystemConfig.idxProcess, 4,
                                "L_Target", UDBClient.DefColType.COL_LONG, (int)Target, 4,
                                "L_Process", UDBClient.DefColType.COL_LONG, (int)Process, 4,
                                "L_TID", UDBClient.DefColType.COL_LONG, tid, 4,
                                "L_UID", UDBClient.DefColType.COL_LONG, uid, 4,
                                "C_AccessGroup", UDBClient.DefColType.COL_CHAR, AccessGroup, Common.GetLength(AccessGroup),
                                "C_OfficeCode", UDBClient.DefColType.COL_VCHAR, OffceCode, Common.GetLength(OffceCode),
                                "L_RetryCount", UDBClient.DefColType.COL_LONG, nRetryCount, 4);
            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            {
                SetMsg("[W:tAutoDown] Fail to insert list.!!!");
                bResult = false;
            }
            SystemConfig.idxProcess++; if (SystemConfig.idxProcess > 99999999) SystemConfig.idxProcess = 1;

            return bResult;
        }

        private void btnAuthReConn_Click(object sender, EventArgs e)
        {
            SocketManager.Client.Close();
            SocketManager.Client = null;

            if (ConnectServer())
                SetMsg("Auth Server ReConnection!");
            else
                SetMsg("Auth Server ReConnection Fail!");
        }

        private void btnDBReConn_Click(object sender, EventArgs e)
        {
            SocketManager.UDBClient.dbDisconnect();
            SocketManager.UDBClient.svrDisconnect();
            SocketManager.UDBClient = null;

            if (ConnectUDB())
                SetMsg("UDB Server ReConnection!");
            else
                SetMsg("UDB Server ReConnection Fail!");
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            SocketManager.Client.Close();

            SocketManager.UDBClient.dbDisconnect();
            SocketManager.UDBClient.svrDisconnect();


        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            if (!radioButton1.Checked) return;

            lsvFileData.Items.Clear();
            lsvFileData.Columns.Clear();

            ColumnHeader col = new ColumnHeader();
            col.Text = "UID";
            col.Width = 80;
            lsvFileData.Columns.Add(col);
            col = new ColumnHeader();
            col.Text = "FPNo";
            col.Width = 50;
            lsvFileData.Columns.Add(col);
            col = new ColumnHeader();
            col.Text = "File";
            col.Width = 80;
            lsvFileData.Columns.Add(col);
            col = new ColumnHeader();
            col.Text = "Status";
            col.Width = 50;
            lsvFileData.Columns.Add(col);

            chkAutoID.Enabled = true;
            chkAutoID.Checked = false;
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            if (!radioButton2.Checked) return;

            lsvFileData.Items.Clear();
            lsvFileData.Columns.Clear();

            ColumnHeader col = new ColumnHeader();
            col.Text = "File";
            col.Width = 200;
            lsvFileData.Columns.Add(col);
            col = new ColumnHeader();
            col.Text = "Status";
            col.Width = 50;
            lsvFileData.Columns.Add(col);

            chkAutoID.Checked = true;
            chkAutoID.Enabled = false;
        }

        private void chkAutoID_CheckedChanged(object sender, EventArgs e)
        {
            chkAutoCreateFP.Enabled = chkAutoID.Checked;
            chkAutoCreateFP.Checked = chkAutoID.Checked;
            lblCount.Enabled = chkAutoID.Checked;
            txtAutoCreateCount.Enabled = chkAutoID.Checked;

        }

        private void chkAutoCreateFP_CheckedChanged(object sender, EventArgs e)
        {
            lblCount.Enabled = chkAutoCreateFP.Checked;
            txtAutoCreateCount.Enabled = chkAutoCreateFP.Checked;
        }

        private void btnAddTerminal_Click(object sender, EventArgs e)
        {
            btnStopTerminal.Enabled = true;

            int nStart = Convert.ToInt32(txtTID_Start.Text);
            int nEnd = Convert.ToInt32(txtTID_End.Text);

            lblTStatus.Text = "Skip : ";
            int nSkip = 0;
            progressBar3.Minimum = nStart;
            progressBar3.Maximum = nEnd + 1;
            progressBar3.Value = nStart;

            for (int i = nStart; i <= nEnd; i++)
            {
                if (isStopTerminal) break;

                Terminal t = new Terminal();
                t.ID = i;
                t.Name = string.Format("T{0}", i);
                t.RegDate = DateTime.Now.ToString("yyyyMMddHHmmss");
                t.Office = Global.NONE_DEFINED;
                t.AreaIn = Global.NONE_DEFINED;
                t.AreaOut = Global.NONE_DEFINED;
                t.Place = "";
                t.Remark = "";
                t.tzKeyName = "";

                for (int j = 0; j < Global.MAX_ACU_READER; j++)
                    t.ReaderName[j] = "";
                for (int k = 0; k < 4; k++)
                    t.WiegandName[k] = "";

                if (!AddTerminal(t))
                {
                    nSkip++;
                }

                lblTStatus.Text = string.Format("{0}/{1} Skip:{2}", i, nEnd, nSkip);
                progressBar3.Value = progressBar3.Value + 1;

                if (i % 10 == 0)
                { Application.DoEvents(); }
            }

            lblStatus.Text = "";
            btnStopTerminal.Enabled = false;
        }
        bool isStopTerminal = false;
        private void btnStopTerminal_Click(object sender, EventArgs e)
        {
            isStopTerminal = true;
        }

        private bool AddTerminal(Terminal t)
        {
            byte retVal = SocketManager.UDBClient.dbRecordWrite("tTerminal", 24,
            "L_ID", UDBClient.DefColType.COL_LONG, t.ID, 4,
            "C_Name", UDBClient.DefColType.COL_VCHAR, t.Name, Common.GetLength(t.Name),
            "L_FnWork", UDBClient.DefColType.COL_LONG, t.FnWork, 4,
            "L_Fnmeal", UDBClient.DefColType.COL_LONG, t.FnMeal, 4,
            "L_Fnschool", UDBClient.DefColType.COL_LONG, t.FnSchool, 4,
            "C_Office", UDBClient.DefColType.COL_VCHAR, t.Office, Common.GetLength(t.Office),
            "L_Passback", UDBClient.DefColType.COL_LONG, t.passback, 4,
            "L_InstallType", UDBClient.DefColType.COL_LONG, t.InstallType, 4,
            "C_AreaIn", UDBClient.DefColType.COL_CHAR, t.AreaIn, Common.GetLength(t.AreaIn),
            "C_AreaOut", UDBClient.DefColType.COL_CHAR, t.AreaOut, Common.GetLength(t.AreaOut),
            "L_RemoteCtrl", UDBClient.DefColType.COL_LONG, t.RemoteCtrl, 4,
            "C_Regdate", UDBClient.DefColType.COL_CHAR, t.RegDate, Common.GetLength(t.RegDate),
            "C_Place", UDBClient.DefColType.COL_VCHAR, t.Place, Common.GetLength(t.Place),
            "C_Remark", UDBClient.DefColType.COL_VCHAR, t.Remark, Common.GetLength(t.Remark),
            "L_tzUseFlag", UDBClient.DefColType.COL_LONG, t.tzUseFlag, 4,
            "L_tzBias", UDBClient.DefColType.COL_LONG, t.tzBias, 4,
            "L_tzIndex", UDBClient.DefColType.COL_LONG, t.tzIndex, 4,
            "C_tzKeyName", UDBClient.DefColType.COL_VCHAR, t.tzKeyName, Common.GetLength(t.tzKeyName),
            "L_Status", UDBClient.DefColType.COL_LONG, t.Status, 4,
            "L_SoftPassback", UDBClient.DefColType.COL_LONG, t.SoftPassback, 4,
            "L_Type", UDBClient.DefColType.COL_LONG, t.Type, 4,
                //DVR
            "L_DVRID", UDBClient.DefColType.COL_LONG, t.DVRID, 4,
            "L_Chnl1", UDBClient.DefColType.COL_LONG, t.DVRChannel1, 4,
            "L_Chnl2", UDBClient.DefColType.COL_LONG, t.DVRChannel2, 4
            );
            if (retVal != (byte)UDBClient.DefRsp.RSP_OK) // OK
            {
                SetMsg("[W:tTerminal] : Fail to Regist Terminal");
                //MessageBox.Show("[W:tTerminal] : Fail to Regist Terminal");
                return false;
            }

            if (rdbUNISv4.Checked)
            {
                retVal = SocketManager.UDBClient.dbRecordWrite("iACUInfo", 13,
                   "L_TID", UDBClient.DefColType.COL_LONG, t.ID, 4,
                   "C_ReaderName0", UDBClient.DefColType.COL_VCHAR, t.ReaderName[0], Common.GetLength(t.ReaderName[0]),
                   "C_ReaderName1", UDBClient.DefColType.COL_VCHAR, t.ReaderName[1], Common.GetLength(t.ReaderName[1]),
                   "C_ReaderName2", UDBClient.DefColType.COL_VCHAR, t.ReaderName[2], Common.GetLength(t.ReaderName[2]),
                   "C_ReaderName3", UDBClient.DefColType.COL_VCHAR, t.ReaderName[3], Common.GetLength(t.ReaderName[3]),
                   "C_ReaderName4", UDBClient.DefColType.COL_VCHAR, t.ReaderName[4], Common.GetLength(t.ReaderName[4]),
                   "C_ReaderName5", UDBClient.DefColType.COL_VCHAR, t.ReaderName[5], Common.GetLength(t.ReaderName[5]),
                   "C_ReaderName6", UDBClient.DefColType.COL_VCHAR, t.ReaderName[6], Common.GetLength(t.ReaderName[6]),
                   "C_ReaderName7", UDBClient.DefColType.COL_VCHAR, t.ReaderName[7], Common.GetLength(t.ReaderName[7]),
                   "C_WiegandName1", UDBClient.DefColType.COL_VCHAR, t.WiegandName[0], Common.GetLength(t.WiegandName[0]),
                   "C_WiegandName2", UDBClient.DefColType.COL_VCHAR, t.WiegandName[1], Common.GetLength(t.WiegandName[1]),
                   "C_WiegandName3", UDBClient.DefColType.COL_VCHAR, t.WiegandName[2], Common.GetLength(t.WiegandName[2]),
                   "C_WiegandName4", UDBClient.DefColType.COL_VCHAR, t.WiegandName[3], Common.GetLength(t.WiegandName[3])
                   );
                if (retVal != (byte)UDBClient.DefRsp.RSP_OK) // OK
                {
                    SetMsg("[W:iACUInfo] : Fail to Regist ACUInfo");
                    //MessageBox.Show("[W:iACUInfo] : Fail to Regist ACUInfo");
                    return false;
                }
            }

            if (retVal == (byte)UDBClient.DefRsp.RSP_OK) // OK
            {
                if (SocketManager.UDBClient.dbType == (int)UDBClient.DefDB.DB_ACCESS) System.Threading.Thread.Sleep(300); // 자료 Commit 시간 확보
                else System.Threading.Thread.Sleep(100);


                m_socFunc.BroadcastClientModify(JOB.CLASS_TERMINAL, JOB.PROC_INSERT, t.ID, new CHANGED_USERDATA_PROPERTY_1(), new CHANGED_USERDATA_PROPERTY_2());
                m_dbFunc.DeleteAutoDownCommand(JOB.CLASS_TERMINAL, t.ID);

                if (chkAutoSync.Checked)
                {
                    //InsertAutoDownList(SocketManager.UDBClient, JOB.CLASS_EMPLOYE, JOB.PROC_MODIFY, nUID, "****", "****");
                    m_dbFunc.InsertAutoDownList(JOB.CLASS_TERMINAL, JOB.PROC_INSERT, t.ID, "", "****");
                }


                //MessageBox.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_REGIST), "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return true;
            }
            else
            {
                SetMsg("[W:tTerminal] : Fail to Regist Terminal");
                MessageBox.Show("[W:tTerminal] : Fail to Regist Terminal");
                return false;
            }
        }

        private void btnPwd_Click(object sender, EventArgs e)
        {
            if (txtPwd.Text == "union")
                grbDBtoFile.Enabled = true;
        }





    }
}
