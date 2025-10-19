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

namespace unis.presentation.view.access
{
#if _UNIS_BASIC
    public partial class InfoAccessGroupFm : BasicStyle3Fm_Basic
#else
    public partial class InfoAccessGroupFm : BasicStyle3Fm
#endif
    {
        public delegate void UpdateDelegate(string code, string name, string remark);
        public event UpdateDelegate onUpdate;

        public delegate int AccessGroupDelegate(string strCode, int col, ref string str);
        public event AccessGroupDelegate onGetScheduleCode;

        //public delegate void AccessGroupInitialize();
        //public event AccessGroupInitialize upDlg_onUpdate_AccessGroupInitialize;

        public string m_strCode;

        SocketFunction m_socFunc = new SocketFunction();


        public InfoAccessGroupFm()
        {
            InitializeComponent();

            //InitControlText();
        }

        private void InfoAccessGroupFm_Load(object sender, EventArgs e)
        {
            GetAccessGroup();
            GetAccessArea();
            //     RefreshContents();
        }

        #region IBasicStyle 멤버
        public override void InitControlText()
        {
            base.InitControlText();

            this.Text = MultiLanguage.GetText(MultiLanUnique.TDT_ADD_AC_ACCESSGROUP);
            BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_ACCESS_ACCGROUP_INFO);

            btnApply.Text = MultiLanguage.GetText(MultiLanUnique.TDM_APPLY);
            btnClose.Text = MultiLanguage.GetText(MultiLanUnique.TDM_CLOSE);

            lbCode.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CODE);
            lbName.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);
            gbAccessGroup.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ADD_AC_ACCESSAREA);

            col_check.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MARK_ALLCANCEL);            
            col_id.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ID);
            col_name.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);            
            col_door1.Text = string.Format("{0}1 {1}", MultiLanguage.GetText(MultiLanUnique.TDS_DOOR), MultiLanguage.GetText(MultiLanUnique.TDS_ACCESSTIME));
            col_door2.Text = string.Format("{0}2 {1}", MultiLanguage.GetText(MultiLanUnique.TDS_DOOR), MultiLanguage.GetText(MultiLanUnique.TDS_ACCESSTIME));
            col_door3.Text = string.Format("{0}3 {1}", MultiLanguage.GetText(MultiLanUnique.TDS_DOOR), MultiLanguage.GetText(MultiLanUnique.TDS_ACCESSTIME));
            col_door4.Text = string.Format("{0}4 {1}", MultiLanguage.GetText(MultiLanUnique.TDS_DOOR), MultiLanguage.GetText(MultiLanUnique.TDS_ACCESSTIME));

            btnLiftOption.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ELEVATOR_FLOORS_SETTING);
        }

        public override void InitFont()
        {
            base.InitFont();

            btnApply.Font = Font;
            btnClose.Font = Font;
        }
        #endregion

        private void GetAccessGroup()
        {
            cbAccessGroup.Items.Clear();

            List<CodeName> codeList = SystemConfig.AccessInfo.GetCodeNames();           
            foreach (CodeName cn in codeList)
            {
                if (!cn.Code.Equals(Global.NONE_DEFINED))
                {
                    cbAccessGroup.Items.Add(cn.Code);
                }
            }

            //string strQ;
            //string strCode;

            //byte[] d_Code = new byte[SIZE.CODE4 + 1]; byte[] l_Code = new byte[4];
            //byte[] d_Name = new byte[SIZE.NAME + 1]; byte[] l_Name = new byte[4];

            //strQ = string.Format("order by C_Code");
            //try
            //{
            //    byte retVal = SocketManager.UDBClient.dbFetchRead("cAccessGroup", 2, strQ,
            //        "C_Code", UDBClient.DefColType.COL_CHAR, d_Code, d_Code.Length, l_Code,
            //        "C_Name", UDBClient.DefColType.COL_VCHAR, d_Name, d_Name.Length, l_Name);

            //    while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            //    {
            //        retVal = SocketManager.UDBClient.dbFetchGet();
            //        if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            //        {
            //            strCode = Common.GetString(d_Code, 0, (int)BitConverter.ToInt32(l_Code, 0));
            //            if (!strCode.Equals(Global.NONE_DEFINED))
            //            {
            //                cbAccessGroup.Items.Add(strCode);
            //            }
            //        }
            //    }
            //}
            //catch { }
            //finally
            //{ SocketManager.UDBClient.dbFetchEnd(); }
        }

        private void GetAccessArea()
        {
            //string strQ;
            string strCode;
            string strName;

            byte[] d_Code = new byte[SIZE.CODE4 + 1]; byte[] l_Code = new byte[4];
            byte[] d_Name = new byte[SIZE.NAME + 1]; byte[] l_Name = new byte[4];
            byte[] d_AccessTimeCode1 = new byte[SIZE.CODE4 + 1]; byte[] l_AccessTimeCode1 = new byte[SIZE.CODE4 + 1];
            byte[] d_AccessTimeCode2 = new byte[SIZE.CODE4 + 1]; byte[] l_AccessTimeCode2 = new byte[SIZE.CODE4 + 1];
            byte[] d_AccessTimeCode3 = new byte[SIZE.CODE4 + 1]; byte[] l_AccessTimeCode3 = new byte[SIZE.CODE4 + 1];
            byte[] d_AccessTimeCode4 = new byte[SIZE.CODE4 + 1]; byte[] l_AccessTimeCode4 = new byte[SIZE.CODE4 + 1];

            try
            {
                byte retVal = SocketManager.UDBClient.dbFetchRead("cAccessArea", 6, "order by C_Code",
                    "C_Code", UDBClient.DefColType.COL_CHAR, d_Code, d_Code.Length, l_Code,
                    "C_Name", UDBClient.DefColType.COL_VCHAR, d_Name, d_Name.Length, l_Name,
                    "C_AccessTime", UDBClient.DefColType.COL_CHAR, d_AccessTimeCode1, d_AccessTimeCode1.Length, l_AccessTimeCode1,
                    "C_AccessTime2", UDBClient.DefColType.COL_CHAR, d_AccessTimeCode2, d_AccessTimeCode2.Length, l_AccessTimeCode2,
                    "C_AccessTime3", UDBClient.DefColType.COL_CHAR, d_AccessTimeCode3, d_AccessTimeCode3.Length, l_AccessTimeCode3,
                    "C_AccessTime4", UDBClient.DefColType.COL_CHAR, d_AccessTimeCode4, d_AccessTimeCode4.Length, l_AccessTimeCode4);

                string strText = "";
                string strAccessName = "";

                while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    retVal = SocketManager.UDBClient.dbFetchGet();
                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        strCode = Common.GetString(d_Code, 0, (int)BitConverter.ToInt32(l_Code, 0));
                        strName = Common.GetString(d_Name, 0, (int)BitConverter.ToInt32(l_Name, 0));

                        if (strCode == Global.NONE_DEFINED) continue;

                        ListViewItem item = new ListViewItem();
                        item.SubItems.Add(strCode);
                        item.SubItems.Add(strName);

                        for (int j = 0; j < SIZE.MAX_ACU_DOOR; j++)
                        {
                            switch (j)
                            {
                                case 0:
                                    strText = Common.GetString(d_AccessTimeCode1, 0, (int)BitConverter.ToInt32(l_AccessTimeCode1, 0));
                                    break;
                                case 1:
                                    strText = Common.GetString(d_AccessTimeCode2, 0, (int)BitConverter.ToInt32(l_AccessTimeCode2, 0));
                                    break;
                                case 2:
                                    strText = Common.GetString(d_AccessTimeCode3, 0, (int)BitConverter.ToInt32(l_AccessTimeCode3, 0));
                                    break;
                                case 3:
                                    strText = Common.GetString(d_AccessTimeCode4, 0, (int)BitConverter.ToInt32(l_AccessTimeCode4, 0));
                                    break;
                            }

                            if (strText.Length == 0 || strText.Equals(Global.NONE_DEFINED) == true)
                            {
                                strText = string.Format("{0} : {1}", Global.NONE_DEFINED, MultiLanguage.GetText(MultiLanUnique.TDS_UNASSIGNED_CODE));
                            }
                            else
                            {
                                int nItem = 0;
                                if (onGetScheduleCode != null)
                                    nItem = onGetScheduleCode(strText, 1, ref strAccessName);
                                if (nItem >= 0)
                                {
                                    strText = string.Format("{0} : {1}", strText, strAccessName);
                                }
                                else
                                {
                                    strText = string.Format("{0} : {1}", Global.NONE_DEFINED, MultiLanguage.GetText(MultiLanUnique.TDS_UNASSIGNED_CODE));
                                }
                            }

                            item.SubItems.Add(strText);

                        }

                        lsvAccessArea.Items.Add(item);
                    }
                }
            }
            catch { }
            finally
            { SocketManager.UDBClient.dbFetchEnd(); }

            cbAccessGroup.Text = m_strCode;
            cbAccessGroup_SelectedIndexChanged(this, new EventArgs());
        }

        private void cbAccessGroup_SelectedIndexChanged(object sender, EventArgs e)
        {
            string sCode = cbAccessGroup.Text;
            string strQ;


            for (int i = 0; i < lsvAccessArea.Items.Count; i++)
            {
                lsvAccessArea.Items[i].Checked = false;
            }

            byte[] d_name = new byte[SIZE.NAME + 1];
            byte[] l_name = new byte[4];

            byte[] d_type = new byte[4];
            byte[] l_type = new byte[4];

            byte[] d_code = new byte[SIZE.CODE4 + 1];
            byte[] l_code = new byte[4];

            strQ = string.Format("where C_Code = '{0}'", sCode);
            byte retVal = SocketManager.UDBClient.dbRecordRead("cAccessGroup", 1, strQ,
                "C_Name", UDBClient.DefColType.COL_VCHAR, d_name, d_name.Length, l_name);

            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                txtName.Text = Common.GetString(d_name, 0, BitConverter.ToInt32(l_name, 0));
                try
                {
                    retVal = SocketManager.UDBClient.dbFetchRead("iAccessGroup", 2, strQ,
                        "L_Type", UDBClient.DefColType.COL_LONG, d_type, d_type.Length, l_type,
                        "C_AccessCode", UDBClient.DefColType.COL_CHAR, d_code, d_code.Length, l_code);

                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        while (SocketManager.UDBClient.dbFetchGet() == (byte)UDBClient.DefRsp.RSP_OK)
                        {
                            for (int i = 0; i < lsvAccessArea.Items.Count; i++)
                            {
                                sCode = lsvAccessArea.Items[i].SubItems[1].Text;

                                if (sCode.Equals(Common.GetString(d_code, 0, BitConverter.ToInt32(l_code, 0))) == true && BitConverter.ToInt32(d_type, 0) == 1)
                                {
                                    lsvAccessArea.Items[i].Checked = true;
                                }
                                else
                                {

                                }
                            }
                        }
                    }
                }
                catch { }
                finally
                { SocketManager.UDBClient.dbFetchEnd(); }
            }
        }

        private void btOK_Click(object sender, EventArgs e)
        {
            m_strCode = cbAccessGroup.Text;
            string strQ = string.Format("where C_Code = '{0}'", m_strCode);

            byte[] d_code = new byte[SIZE.CODE4 + 1];
            byte[] l_code = new byte[4];

            string strCode = "";
            string sName = "";
            string sRemark = "";
            int d_flag = 0;
            int longSize = 4;

            if (!CheckCodeAndName(SIZE.CODE4, SIZE.NAME))
            {
                return;
            }

            strCode = m_strCode;
            sName = txtName.Text;
                        
            SocketManager.UDBClient.dbSetTransactMode((int)UDBClient.TransacMode.SQL_AUTOCOMMIT_OFF);
            bool bResult = true;
            
            bool isInsert = false;
            byte retVal = SocketManager.UDBClient.dbRecordRead("cAccessGroup", 1, strQ,
                "C_Code", UDBClient.DefColType.COL_CHAR, d_code, d_code.Length, l_code);
            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                //update
                retVal = SocketManager.UDBClient.dbRecordUpdate("cAccessGroup", 3, strQ,
                    "C_Name", UDBClient.DefColType.COL_VCHAR, sName, Common.GetLength(sName),
                    "L_Flag", UDBClient.DefColType.COL_LONG, d_flag, longSize,
                    "C_Remark", UDBClient.DefColType.COL_VCHAR, sRemark, Common.GetLength(sRemark));
            }
            else
            {
                isInsert = true;
                //insert
                retVal = SocketManager.UDBClient.dbRecordWrite("cAccessGroup", 4,
                    "C_Code", UDBClient.DefColType.COL_VCHAR, strCode, Common.GetLength(strCode),
                    "C_Name", UDBClient.DefColType.COL_VCHAR, sName, Common.GetLength(sName),
                    "L_Flag", UDBClient.DefColType.COL_LONG, d_flag, longSize,
                    "C_Remark", UDBClient.DefColType.COL_VCHAR, sRemark, Common.GetLength(sRemark));
            }

            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            {
                bResult = false;
            }


            List<int> lstTerminal = new List<int>();

            string strChkArea = "";
            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                retVal = SocketManager.UDBClient.dbRecordDelete("iAccessGroup", strQ);
                if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                {
                    bResult = false;
                }

                string sAccessCode;
                int d_type = 1; //Access Area

                byte[] d_tid = new byte[4];
                byte[] l_tid = new byte[4];

                for (int i = 0; i < lsvAccessArea.Items.Count; i++)
                {
                    sAccessCode = lsvAccessArea.Items[i].SubItems[1].Text;
                    if (lsvAccessArea.Items[i].Checked)
                    {
                        retVal = SocketManager.UDBClient.dbRecordWrite("iAccessGroup", 3,
                            "C_Code", UDBClient.DefColType.COL_CHAR, strCode, Common.GetLength(strCode),
                            "L_Type", UDBClient.DefColType.COL_LONG, d_type, longSize,
                            "C_AccessCode", UDBClient.DefColType.COL_CHAR, sAccessCode, Common.GetLength(sAccessCode));

                        if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                        {
                            bResult = false;
                            break;
                        }

                        strChkArea += sAccessCode + ", ";
                        strQ = string.Format("where C_Code = '{0}'", sAccessCode);

                        try
                        {
                            retVal = SocketManager.UDBClient.dbFetchRead("iAccessArea", 1, strQ,
                                "L_Tid", UDBClient.DefColType.COL_LONG, d_tid, d_tid.Length, l_tid);

                            int cnt = 0;
                            while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                            {
                                retVal = SocketManager.UDBClient.dbFetchGet();
                                if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                                {
                                    foreach (int val in lstTerminal)
                                    {
                                        cnt++;
                                        if (val == Convert.ToInt32(BitConverter.ToInt32(d_tid, 0)))
                                        {
                                            break;
                                        }
                                    }

                                    if (cnt == lstTerminal.Count)
                                    {
                                        lstTerminal.Add(Convert.ToInt32(BitConverter.ToInt32(d_tid, 0)));
                                    }
                                }
                            }
                        }
                        catch { }
                        finally
                        { SocketManager.UDBClient.dbFetchEnd(); }
                    }
                    else    //NoCheck                                        
                    {
                        strQ = string.Format("where C_Code = '{0}'", sAccessCode);

                        try
                        {
                            retVal = SocketManager.UDBClient.dbFetchRead("iAccessArea", 1, strQ,
                                "L_Tid", UDBClient.DefColType.COL_LONG, d_tid, d_tid.Length, l_tid);

                            int cnt = 0;
                            while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                            {
                                retVal = SocketManager.UDBClient.dbFetchGet();
                                if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                                {
                                    foreach (int val in lstTerminal)
                                    {
                                        cnt++;
                                        if (val == Convert.ToInt32(BitConverter.ToInt32(d_tid, 0)))
                                        {
                                            break;
                                        }
                                    }

                                    if (cnt == lstTerminal.Count)
                                    {
                                        lstTerminal.Add(Convert.ToInt32(BitConverter.ToInt32(d_tid, 0)));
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
                }
            }

            if (bResult)
            {
                SocketManager.UDBClient.dbExecuteTransact((int)UDBClient.TransacMode.SQL_COMMIT);
                SocketManager.UDBClient.dbSetTransactMode((int)UDBClient.TransacMode.SQL_AUTOCOMMIT_ON);

                if (SocketManager.UDBClient.dbType == (int)UDBClient.DefDB.DB_ACCESS)
                {
                    System.Threading.Thread.Sleep(500);   //자료 Commit 시간 확보
                }
                else
                {
                    System.Threading.Thread.Sleep(100);
                }

                if (onUpdate != null)
                    onUpdate(strCode, sName, strChkArea);

                m_socFunc.BroadcastClientModify(JOB.CLASS_ACCESS, JOB.PROC_MODIFY, strCode, new CHANGED_USERDATA_PROPERTY_1(), new CHANGED_USERDATA_PROPERTY_2());

                CodeName cn = new CodeName();
                cn.Code = strCode;
                cn.Name = sName;

                DBFunction dbFunc = new DBFunction();
                if (isInsert)
                {
                    dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_ACCESS, LOG.DETAIL_ACCESSGROUP, LOG.PROC_INSERT, strCode);

                    cbAccessGroup.Items.Add(strCode);
                    SystemConfig.AccessInfo.Add(cn);
                }
                else
                {
                    dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_ACCESS, LOG.DETAIL_ACCESSGROUP, LOG.PROC_MODIFY, strCode);

                    SystemConfig.AccessInfo.Update(cn);

                    //단말기 사용자 동기화 처리 
                    if (SystemConfig.ServerConfig.Gerneral.autodown == 1)
                    {                        
                        foreach (User usr in SystemConfig.UserInfo.GetUsers())
                        {
                            if (usr.AccessGroup == strCode)
                            {
                                dbFunc.InsertAutoDownList(JOB.CLASS_EMPLOYE, JOB.PROC_MODIFY, usr.ID, strCode, "");
                            }
                        }
                 
                    }
                }                
                
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_PROCESS), "", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                SocketManager.UDBClient.dbExecuteTransact((int)UDBClient.TransacMode.SQL_ROLLBACK);
                SocketManager.UDBClient.dbSetTransactMode((int)UDBClient.TransacMode.SQL_AUTOCOMMIT_ON);
            }

            lstTerminal.Clear();

        }

        bool CheckCodeAndName(int nCodeLen, int nNameLen)
        {
            string strCode = "";
            string strName = "";

            strCode = cbAccessGroup.Text;
            strName = txtName.Text;

            if (strCode.Equals(Global.NONE_DEFINED))
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_MSG_DEFAULTCODE), "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbAccessGroup.Focus();
                return false;
            }

            if (nCodeLen == SIZE.CODE2 || nCodeLen == SIZE.CODE4)
            {
                if (!Common.IsRightCode(strCode, nCodeLen))
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_CODEINVALID), "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cbAccessGroup.Focus();
                    return false;
                }
            }
            else
            {
                if (!Common.IsRightCode(strCode, 0))
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_CODEINVALID), "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cbAccessGroup.Focus();
                    return false;
                }
            }

            if (strName.Length == 0 || Common.GetLength(strName) > SIZE.NAME)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_NAME), "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
            strCode = cbAccessGroup.Text;

            if (strCode.Length > nSize)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_DATALENGTH), "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbAccessGroup.Focus();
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
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_DATALENGTH), "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbAccessGroup.Focus();
                return false;
            }
            return true;
        }

        private void btCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnLiftOption_Click(object sender, EventArgs e)
        {
            string strCode;
            strCode = cbAccessGroup.Text;

            if(strCode.Length > 0)
            {
                InfoLiftOptionFm liftOption = new InfoLiftOptionFm();
                liftOption.strAccessGroupCode = strCode;
                liftOption.ShowDialog(this);
            }
        }
    }
}
