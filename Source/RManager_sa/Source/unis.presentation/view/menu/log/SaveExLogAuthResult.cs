using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using unis.common;
using unis.common.converter;
using unis.datamodel;
using unis.datamodel.enums;

namespace unis.presentation.view.menu.log
{
    public partial class SaveExLogAuthResult : BasicStyleFm
    {
        public ListView.ListViewItemCollection m_lsvItem;

        List<string> m_Field;

        AuthResultSaveOption m_saveOption;

        public SaveExLogAuthResult()
        {
            InitializeComponent();

            m_Field = new List<string>();
            m_Field.Add(MultiLanguage.GetText(MultiLanUnique.TDS_DATE.ToString()));
            m_Field.Add(MultiLanguage.GetText(MultiLanUnique.TDS_TIME.ToString()));
            m_Field.Add(MultiLanguage.GetText(MultiLanUnique.TDS_TERMINALID.ToString()));
            m_Field.Add(MultiLanguage.GetText(MultiLanUnique.TDS_USERID.ToString()));
            m_Field.Add(MultiLanguage.GetText(MultiLanUnique.TDS_NAME.ToString()));
            m_Field.Add(MultiLanguage.GetText(MultiLanUnique.TDS_UNIQUEID.ToString()));
            m_Field.Add(MultiLanguage.GetText(MultiLanUnique.TDS_BRANCH.ToString()));          //2019.02.21
            m_Field.Add(MultiLanguage.GetText(MultiLanUnique.TDS_CLASS.ToString()));
            m_Field.Add(MultiLanguage.GetText(MultiLanUnique.TDS_MODE.ToString()));
            m_Field.Add(MultiLanguage.GetText(MultiLanUnique.TDS_TYPE.ToString()));
            m_Field.Add(MultiLanguage.GetText(MultiLanUnique.TDS_CARDSERIAL.ToString()));       //2019.02.21
            m_Field.Add(MultiLanguage.GetText(MultiLanUnique.TDS_RESULT.ToString()));
            m_Field.Add(MultiLanguage.GetText(MultiLanUnique.TDC_PROPERTY.ToString()));
            m_Field.Add(MultiLanguage.GetText(MultiLanUnique.TDC_EXTERNAL_DEVICE.ToString()));
            m_Field.Add(MultiLanguage.GetText(MultiLanUnique.TDS_COORDINATE.ToString()));
        }

        private void SaveExLogAuthResult_Load(object sender, EventArgs e)
        {
            if (File.Exists(string.Format(@"{0}\config\AuthResultSaveOption.xml", Global.StartupPath)))
                m_saveOption = XmlManager.XMLDeserialize(string.Format(@"{0}\config\AuthResultSaveOption.xml", Global.StartupPath), typeof(AuthResultSaveOption)) as AuthResultSaveOption;

            if (m_saveOption != null && m_saveOption.SelectField != null)
            {
                foreach (string item in m_saveOption.SelectField.Field)
                {
                    int idx = m_Field.IndexOf(item);
                    lsvSelect.Items.Add(idx.ToString(), item, 0);
                    lsvData.Columns.Add(item, 80);
                }
            }
            foreach (string item in m_Field)
            {
                if (m_saveOption == null || m_saveOption.SelectField == null || !m_saveOption.SelectField.Field.Contains(item))
                {
                    int idx = m_Field.IndexOf(item);
                    lsvAble.Items.Add(idx.ToString(), item, 0);
                }
            }

            // Date
            if (m_saveOption != null && m_saveOption.Date != null)
            {
                chkDateSep.Checked = m_saveOption.Date.IsSeparator;
                txtDateSep.Text = m_saveOption.Date.Separator;
                txtDateSep.Enabled = chkDateSep.Checked;
            }
            else
            {
                chkDateSep.Checked = false;
                txtDateSep.Enabled = false;
            }
            // Time
            if (m_saveOption != null && m_saveOption.Time != null)
            {
                chkTimeSep.Checked = m_saveOption.Time.IsSeparator;
                txtTimeSep.Text = m_saveOption.Time.Separator;
                txtTimeSep.Enabled = chkTimeSep.Checked;
                chkHour.Checked = m_saveOption.Time.Hour;
                chkMin.Checked = m_saveOption.Time.Min;
                chkSecond.Checked = m_saveOption.Time.Second;
            }
            else
            {
                chkTimeSep.Checked = false;
                txtTimeSep.Enabled = false;
            }
            // Terminal
            if (m_saveOption != null && m_saveOption.Terminal != null)
            {
                chkTerminalIDnName.Checked = m_saveOption.Terminal.IsIDnName;
                txtTerminalSep.Text = m_saveOption.Terminal.Separator;
                txtTerminalSep.Enabled = chkTerminalIDnName.Checked;
            }
            else
            {
                chkTerminalIDnName.Checked = false;
                txtTerminalSep.Enabled = false;
            }
            // Auth Mode
            if (m_saveOption != null && m_saveOption.AuthMode != null)
            {
                chkAuthModeSub.Checked = m_saveOption.AuthMode.IsSubstitution;
                txtMode_Attend.Text = m_saveOption.AuthMode.Attend;
                txtMode_Attend.Enabled = chkAuthModeSub.Checked;
                txtMode_Leave.Text = m_saveOption.AuthMode.Leave;
                txtMode_Leave.Enabled = chkAuthModeSub.Checked;
                txtMode_In.Text = m_saveOption.AuthMode.In;
                txtMode_In.Enabled = chkAuthModeSub.Checked;
                txtMode_Out.Text = m_saveOption.AuthMode.Out;
                txtMode_Out.Enabled = chkAuthModeSub.Checked;
            }
            else
            {
                chkAuthModeSub.Checked = false;
                txtMode_Attend.Enabled = false;
                txtMode_Leave.Enabled = false;
                txtMode_In.Enabled = false;
                txtMode_Out.Enabled = false;
            }

            if (m_saveOption != null)
            {
                chkSaveOnlySuccess.Checked = m_saveOption.IsSaveOnlySuccess;
                chkSaveOnlyInOut.Checked = m_saveOption.IsSaveOnlyInOut;
                chkDistinct.Checked = m_saveOption.IsDistinctLog;
            }
            else
            {
                chkSaveOnlySuccess.Checked = false;
                chkSaveOnlyInOut.Checked = false;
                chkDistinct.Checked = false;
            }

            // 구분 필드 삽입
            if (m_saveOption != null && m_saveOption.SepFiled != null)
            {
                chkFieldSeparation.Checked = m_saveOption.SepFiled.IsSepField;
                txtFieldSeparation.Enabled = m_saveOption.SepFiled.IsSepField;
                txtFieldSeparation.Text = m_saveOption.SepFiled.SepField;
            }
            else
            {
                chkFieldSeparation.Checked = false;
                txtFieldSeparation.Enabled = false;
            }

            // 마지막 필드 삽입
            if (m_saveOption != null && m_saveOption.LastSepField != null)
            {
                chkLastFieldInsert.Checked = m_saveOption.LastSepField.IsLastField;
                txtLastFieldInsert.Enabled = m_saveOption.LastSepField.IsLastField;
                txtLastFieldInsert.Text = m_saveOption.LastSepField.LastField;
            }
            else
            {
                chkLastFieldInsert.Checked = false;
                txtLastFieldInsert.Enabled = false;
            }


            // 
            if (m_saveOption != null)
                SetListItem();

        }

        public override void InitControlText()
        {
            base.InitControlText();

            grbSaveOption.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SAVEOPTION);
            lblSaveFieldOrder.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SAVE_FIELD_ORDER);
            col_ableColumn.Text = MultiLanguage.GetText(MultiLanUnique.TDS_UNASSIGNED_FIELD);
            col_SelectColumn.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ASSIGNED_FIELD);

            chkDateSep.Text = MultiLanguage.GetText(MultiLanUnique.TDS_INSERT_DATESEPARATOR);
            chkTimeSep.Text = MultiLanguage.GetText(MultiLanUnique.TDS_INSERT_TIMESEPARATOR);
            chkHour.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ST_HOUR);
            chkMin.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ST_MINUTE);
            chkSecond.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ST_SECOND);
            chkTerminalIDnName.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TERMINAL_IDNAME);
            chkAuthModeSub.Text = MultiLanguage.GetText(MultiLanUnique.TDS_AUTHMODE_SUBSTITUTION);
            lblAttend.Text = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_TA_1);
            lblLeave.Text = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_TA_2);
            lblOut.Text = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_TA_3);
            lblIn.Text = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_TA_4);
            chkSaveOnlySuccess.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SAVE_ONLYAUTHSUCCESS);
            chkSaveOnlyInOut.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SAVE_ONLYINOUTRESULT);
            chkDistinct.Text = MultiLanguage.GetText(MultiLanUnique.TDS_REMOVE_DUPLICERTIFICATE);
            chkFieldSeparation.Text = MultiLanguage.GetText(MultiLanUnique.TDS_FIELD_SEPARATION);
            chkLastFieldInsert.Text = MultiLanguage.GetText(MultiLanUnique.TDS_INSERT_LAST_FIELD);

            btnApply.Text = MultiLanguage.GetText(MultiLanUnique.TDM_APPLY);
            btnSave.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SAVE);
            btnClose.Text = MultiLanguage.GetText(MultiLanUnique.TDC_CLOSE);
        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            m_saveOption = new AuthResultSaveOption();
            m_saveOption.SelectField = new SelectedField();
            m_saveOption.SelectField.Field = new List<string>();
            lsvData.Columns.Clear();
            for (int i = 0; i < lsvSelect.Items.Count; i++)
            {
                m_saveOption.SelectField.Field.Add(lsvSelect.Items[i].SubItems[0].Text);
                lsvData.Columns.Add(lsvSelect.Items[i].SubItems[0].Text, 80);
            }
            m_saveOption.Date = new DateOption();
            m_saveOption.Date.IsSeparator = chkDateSep.Checked;
            m_saveOption.Date.Separator = txtDateSep.Text;
            m_saveOption.Time = new TimeOption();
            m_saveOption.Time.IsSeparator = chkTimeSep.Checked;
            m_saveOption.Time.Separator = txtTimeSep.Text;
            m_saveOption.Time.Hour = chkHour.Checked;
            m_saveOption.Time.Min = chkMin.Checked;
            m_saveOption.Time.Second = chkSecond.Checked;
            m_saveOption.Terminal = new TerminalOption();
            m_saveOption.Terminal.IsIDnName = chkTerminalIDnName.Checked;
            m_saveOption.Terminal.Separator = txtTerminalSep.Text;
            m_saveOption.AuthMode = new AuthModeSubstitution();
            m_saveOption.AuthMode.IsSubstitution = chkAuthModeSub.Checked;
            m_saveOption.AuthMode.Attend = txtMode_Attend.Text;
            m_saveOption.AuthMode.Leave = txtMode_Leave.Text;
            m_saveOption.AuthMode.In = txtMode_In.Text;
            m_saveOption.AuthMode.Out = txtMode_Out.Text;
            m_saveOption.IsSaveOnlySuccess = chkSaveOnlySuccess.Checked;
            m_saveOption.IsSaveOnlyInOut = chkSaveOnlyInOut.Checked;
            m_saveOption.IsDistinctLog = chkDistinct.Checked;
            m_saveOption.SepFiled = new SepFieldOption();
            m_saveOption.SepFiled.IsSepField = chkFieldSeparation.Checked;
            m_saveOption.SepFiled.SepField = txtFieldSeparation.Text;
            m_saveOption.LastSepField = new LastFieldOption();
            m_saveOption.LastSepField.IsLastField = chkLastFieldInsert.Checked;
            m_saveOption.LastSepField.LastField = txtLastFieldInsert.Text;
            XmlManager.XMLSerialize(string.Format(@"{0}\config\AuthResultSaveOption.xml", Global.StartupPath), m_saveOption, typeof(AuthResultSaveOption));

            SetListItem();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.InitialDirectory = @"C:\";
            sfd.Filter = "Text Files (*.txt) |*.txt|CSV Files (*.csv) |*.csv";
            sfd.FileName = string.Format("AccessLogEx_{0}.txt", DateTime.Now.ToString("yyyyMMdd"));
            sfd.FilterIndex = 1;
            sfd.RestoreDirectory = true;
            if (sfd.ShowDialog(this) == DialogResult.OK)
            {
                if (sfd.FileName.Substring(sfd.FileName.Length - 3, 3) == "txt")
                    lsvData.SaveTextFile(sfd.FileName, 0, false, false, m_saveOption.SepFiled.IsSepField ? m_saveOption.SepFiled.SepField : "\t", m_saveOption.LastSepField.IsLastField ? m_saveOption.LastSepField.LastField : "");
                else if (sfd.FileName.Substring(sfd.FileName.Length - 3, 3) == "csv")
                    lsvData.SaveTextFile(sfd.FileName, 0, false, false, ",", m_saveOption.LastSepField.IsLastField ? m_saveOption.LastSepField.LastField : "");
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnRight_Click(object sender, EventArgs e)
        {
            if (lsvAble.SelectedItems.Count > 0)
            {
                for (int i = 0; i < lsvAble.SelectedItems.Count; i++)
                {
                    ListViewItem lvi = new ListViewItem(lsvAble.SelectedItems[i].Text);
                    lvi.Name = lsvAble.SelectedItems[i].Name;
                    lsvSelect.Items.Add(lvi);
                }

                for (int i = lsvAble.SelectedItems.Count - 1; i >= 0; i--)
                {
                    lsvAble.Items.RemoveAt(lsvAble.SelectedItems[i].Index);
                }
            }
        }

        private void btnLeft_Click(object sender, EventArgs e)
        {
            if (lsvSelect.SelectedItems.Count > 0)
            {
                for (int i = 0; i < lsvSelect.SelectedItems.Count; i++)
                {
                    ListViewItem lvi = new ListViewItem(lsvSelect.SelectedItems[i].Text);
                    lvi.Name = lsvSelect.SelectedItems[i].Name;
                    lsvAble.Items.Add(lvi);
                }

                for (int i = lsvSelect.SelectedItems.Count - 1; i >= 0; i--)
                {
                    lsvSelect.Items.RemoveAt(lsvSelect.SelectedItems[i].Index);
                }
            }
        }

        private void btnRightAll_Click(object sender, EventArgs e)
        {
            if (lsvAble.Items.Count > 0)
            {
                for (int i = 0; i < lsvAble.Items.Count; i++)
                {
                    ListViewItem lvi = new ListViewItem(lsvAble.Items[i].Text);
                    lvi.Name = lsvAble.Items[i].Name;
                    lsvSelect.Items.Add(lvi);
                }

                lsvAble.Items.Clear();
            }
        }

        private void btnLeftAll_Click(object sender, EventArgs e)
        {
            if (lsvSelect.Items.Count > 0)
            {
                for (int i = 0; i < lsvSelect.Items.Count; i++)
                {
                    ListViewItem lvi = new ListViewItem(lsvSelect.Items[i].Text);
                    lvi.Name = lsvSelect.Items[i].Name;
                    lsvAble.Items.Add(lvi);
                }

                lsvSelect.Items.Clear();
            }
        }

        private void btnUp_Click(object sender, EventArgs e)
        {
            if (lsvSelect.SelectedItems.Count > 0)
            {
                int idx = lsvSelect.Items.IndexOf(lsvSelect.SelectedItems[0]);
                if (idx == 0) return;
                ListViewItem lvi = new ListViewItem(lsvSelect.SelectedItems[0].SubItems[0].Text);
                lvi.Name = lsvSelect.SelectedItems[0].Name;
                lsvSelect.Items.Insert(idx - 1, lvi);
                lsvSelect.Items.Remove(lsvSelect.SelectedItems[0]);
            }
        }

        private void btnDown_Click(object sender, EventArgs e)
        {
            if (lsvSelect.SelectedItems.Count > 0)
            {
                int idx = lsvSelect.Items.IndexOf(lsvSelect.SelectedItems[0]);
                if (idx == lsvSelect.Items.Count - 1) return;
                ListViewItem lvi = new ListViewItem(lsvSelect.SelectedItems[0].SubItems[0].Text);
                lvi.Name = lsvSelect.SelectedItems[0].Name;
                lsvSelect.Items.Insert(idx + 2, lvi);
                lsvSelect.Items.Remove(lsvSelect.SelectedItems[0]);
            }
        }


        private void SetListItem()
        {
            lsvData.Items.Clear();

            int nCount = m_lsvItem.Count;


            DistinctLists listItems = new DistinctLists();


            if (m_saveOption.IsDistinctLog) // 사용자 별 첫번째 마지막째만 추출
            {//수정
                //for (int i = 0; i < nCount; i++)
                //{
                //    if (m_lsvItem[i].SubItems[(int)LogAuthResultColumn.Result].Text != MultiLanguage.GetText(MultiLanUnique.TDS_SUCCESS))
                //        continue;

                //    ListViewItem item = m_lsvItem[i];
                //    string strDate = item.SubItems[(int)LogAuthResultColumn.Date].Text;
                //    string strTime = item.SubItems[(int)LogAuthResultColumn.Time].Text;
                //    int nTime = Convert.ToInt32(strTime.Replace(":", ""));
                //    int nUid = 0;
                //    string strUID = item.SubItems[(int)LogAuthResultColumn.UserID].Text; ;
                //    if (!string.IsNullOrEmpty(strUID) && strUID != "****")
                //        nUid = Convert.ToInt32(strUID);
                //    string strMode = item.SubItems[(int)LogAuthResultColumn.Mode].Text;
                //    listItems.Add(strDate, nTime, nUid, strMode, item);
                //}
                for (int i = 0; i < nCount; i++)
                {
                    if (m_lsvItem[i].SubItems[(int)LogAuthResultColumn.Result].Text != MultiLanguage.GetText(MultiLanUnique.TDS_SUCCESS))
                        continue;

                    ListViewItem item = m_lsvItem[i];
                    string strDate = item.SubItems[(int)LogAuthResultColumn.Date].Text;
                    string strTime = item.SubItems[(int)LogAuthResultColumn.Time].Text;
                    int nTime = Convert.ToInt32(strTime.Replace(":", ""));
                    int nUid = 0;
                    string strUID = item.SubItems[(int)LogAuthResultColumn.UserID].Text; ;
                    if (!string.IsNullOrEmpty(strUID) && strUID != "****")
                        nUid = Convert.ToInt32(strUID);
                    string strMode = item.SubItems[(int)LogAuthResultColumn.Mode].Text;
                    listItems.Add(strDate, nTime, nUid, strMode, item);
                }

                List<DistinctList> disList = listItems.Gets();

                for (int i = 0; i < disList.Count; i++)
                {
                    ListViewItem item = GetListviewItem(disList[i].ListItem);
                    if (item != null)
                        lsvData.Items.Add(item);
                }

                return;
            }


            for (int i = 0; i < nCount; i++)
            {
                ListViewItem item = GetListviewItem(m_lsvItem[i]);
                if (item != null)
                    lsvData.Items.Add(item);
            }
        }

        private ListViewItem GetListviewItem(ListViewItem item)
        {
            if (m_saveOption.IsSaveOnlySuccess)
            {
                if (item.SubItems[(int)LogAuthResultColumn.Result].Text != MultiLanguage.GetText(MultiLanUnique.TDS_SUCCESS))
                    return null;
            }
            if (m_saveOption.IsSaveOnlyInOut)
            {
                if (item.SubItems[(int)LogAuthResultColumn.Mode].Text != MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_TA_1)
                    && item.SubItems[(int)LogAuthResultColumn.Mode].Text != MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_TA_2))
                    return null;
            }

            ListViewItem retItem = null;
            if (lsvSelect.Items.Count > 0)
            {
                retItem = new ListViewItem(GetRow(item, Convert.ToInt32(lsvSelect.Items[0].Name)));
                for (int i = 1; i < lsvSelect.Items.Count; i++)
                {
                    retItem.SubItems.Add(GetRow(item, Convert.ToInt32(lsvSelect.Items[i].Name)));
                }
            }

            return retItem;
        }

        private string GetRow(ListViewItem item, int idx)
        {
            string retStr = "";


            switch (idx + 1)
            {
                case 1: // 날짜
                    retStr = item.SubItems[(int)LogAuthResultColumn.Date].Text;
                    if (m_saveOption != null && m_saveOption.Date != null)
                    {
                        if (m_saveOption.Date.IsSeparator)
                        {
                            retStr = retStr.Replace("-", m_saveOption.Date.Separator);
                        }
                        else
                        {
                            retStr = retStr.Replace("-", "");
                        }
                    }
                    else
                    {
                        retStr = retStr.Replace("-", "");
                    }
                    break;
                case 2: // 시간
                    {
                        string[] strArr = item.SubItems[(int)LogAuthResultColumn.Time].Text.Split(':');
                        retStr = item.SubItems[(int)LogAuthResultColumn.Time].Text;     //2019.02.21
                        if (m_saveOption != null && m_saveOption.Time != null)
                        {
                            if (m_saveOption.Time.Hour)
                                retStr = strArr[0].Trim() + (m_saveOption.Time.Min ? ":" : "");
                            if (m_saveOption.Time.Min)
                                retStr = retStr + strArr[1].Trim() + (m_saveOption.Time.Second ? ":" : "");
                            if (m_saveOption.Time.Second)
                                retStr = retStr + strArr[2].Trim();

                            if (m_saveOption.Time.IsSeparator)
                            {
                                retStr = retStr.Replace(":", m_saveOption.Time.Separator);
                            }
                            else
                            {
                                retStr = retStr.Replace(":", "");
                            }
                        }
                        else
                        {
                            retStr = retStr.Replace(":", "");
                        }
                    }
                    break;
                case 3: // 단말기
                    {
                        string[] strArr = item.SubItems[(int)LogAuthResultColumn.TerminalID].Text.Split(':');
                        if (m_saveOption != null && m_saveOption.Terminal != null)
                        {
                            if (m_saveOption.Terminal.IsIDnName)
                            {
                                retStr = string.Format("{0} {1} {2}", strArr[0].Trim(), m_saveOption.Time.Separator, strArr[1].Trim());
                            }
                            else
                            {
                                retStr = strArr[0].Trim();
                            }
                        }
                        else
                        {
                            retStr = strArr[0].Trim();
                        }
                    }
                    break;
                case 4: // 사용자ID
                    retStr = item.SubItems[(int)LogAuthResultColumn.UserID].Text;
                    break;
                case 5: // 사용자 이름
                    retStr = item.SubItems[(int)LogAuthResultColumn.UserName].Text;
                    break;
                case 6: // 사원번호
                    retStr = item.SubItems[(int)LogAuthResultColumn.Unique].Text;
                    break;
                case 7: // 사업장
                    retStr = item.SubItems[(int)LogAuthResultColumn.Office].Text;
                    break;
                case 8: // 구분
                    retStr = item.SubItems[(int)LogAuthResultColumn.Class].Text;
                    break;
                case 9: // 모드
                    string str = item.SubItems[(int)LogAuthResultColumn.Mode].Text;
                    if (m_saveOption != null && m_saveOption.AuthMode != null)
                    {
                        if (m_saveOption.AuthMode.IsSubstitution)
                        {
                            if (str == MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_TA_1))
                                retStr = m_saveOption.AuthMode.Attend;
                            else if (str == MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_TA_2))
                                retStr = m_saveOption.AuthMode.Leave;
                            else if (str == MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_TA_3))
                                retStr = m_saveOption.AuthMode.In;
                            else if (str == MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_TA_4))
                                retStr = m_saveOption.AuthMode.Out;
                            else
                                retStr = str;
                        }
                        else
                            retStr = str;
                    }
                    else
                        retStr = str;
                    break;
                case 10: // 타입
                    retStr = item.SubItems[(int)LogAuthResultColumn.Type].Text;
                    break;
                case 11: // 카드시리얼  2019.02.21
                    retStr = item.SubItems[(int)LogAuthResultColumn.CardSerial].Text;
                    break;
                case 12: // 결과
                    retStr = item.SubItems[(int)LogAuthResultColumn.Result].Text;
                    break;
                case 13: // 속성
                    retStr = item.SubItems[(int)LogAuthResultColumn.Property].Text;
                    break;
                case 14: // 외부 장비
                    retStr = item.SubItems[(int)LogAuthResultColumn.ExternalDevice].Text;
                    break;
                case 15: // 위성 좌표
                    retStr = item.SubItems[(int)LogAuthResultColumn.Coordinate].Text;
                    break;
                
                default:
                    retStr = "";
                    break;
            }

            return retStr;
        }

        private void chkDateSep_CheckedChanged(object sender, EventArgs e)
        {
            txtDateSep.Enabled = chkDateSep.Checked;
        }

        private void chkTimeSep_CheckedChanged(object sender, EventArgs e)
        {
            txtTimeSep.Enabled = chkTimeSep.Checked;
        }

        private void chkTerminalIDnName_CheckedChanged(object sender, EventArgs e)
        {
            txtTerminalSep.Enabled = chkTerminalIDnName.Checked;
        }

        private void chkAuthModeSub_CheckedChanged(object sender, EventArgs e)
        {
            txtMode_Attend.Enabled = chkAuthModeSub.Checked;
            txtMode_Leave.Enabled = chkAuthModeSub.Checked;
            txtMode_In.Enabled = chkAuthModeSub.Checked;
            txtMode_Out.Enabled = chkAuthModeSub.Checked;
        }

        private void chkFieldSeparation_CheckedChanged(object sender, EventArgs e)
        {
            txtFieldSeparation.Enabled = chkFieldSeparation.Checked;
        }

        private void chkLastFieldInsert_CheckedChanged(object sender, EventArgs e)
        {
            txtLastFieldInsert.Enabled = chkLastFieldInsert.Checked;
        }




    }




    /// <summary>
    /// 근태 In, Out 중복 제거
    /// </summary>
    public class DistinctLists
    {
        private List<DistinctList> Items = new List<DistinctList>();

        public void Add(string date, int time, int uid, string mode, ListViewItem lvi)
        {
            DistinctList list = Get(date, uid, mode);

            //if (mode == MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_TA_1)) // In
            //{
            //    if (list != null && list.UID == uid && list.Time > time)
            //    {
            //        Items.Remove(list);
            //        list = null;
            //    }
            //}
            //else if (mode == MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_TA_2)) // Out
            //{
            //    if (list != null && list.UID == uid && list.Time < time)
            //    {
            //        Items.Remove(list);
            //        list = null;
            //    }
            //}


            if (list != null && list.UID == uid && list.Time > time)
            {
                Items.Remove(list);
                list = null;
            }

            if (list == null)
            {
                list = new DistinctList();
                list.Date = date;
                list.Time = time;
                list.UID = uid;
                list.Mode = mode;
                list.ListItem = lvi;
                Items.Add(list);
            }

        }

        public DistinctList Get(string date, int uid, string mode)
        {
            foreach (DistinctList item in Items)
            {
                if (item.Date == date && item.UID == uid && item.Mode == mode)
                    return item;
            }

            return null;
        }

        public List<DistinctList> Gets()
        {
            return Items;
        }

        public void Clear()
        {
            Items.Clear();
        }
    }

    public class DistinctList
    {
        public string Date;
        public int Time;
        public int UID;
        public string Mode;
        public ListViewItem ListItem;
    }


    public class AuthResultSaveOption
    {
        public SelectedField SelectField { get; set; }
        public DateOption Date { get; set; }
        public TimeOption Time { get; set; }
        public TerminalOption Terminal { get; set; }
        public AuthModeSubstitution AuthMode { get; set; }
        public SepFieldOption SepFiled { get; set; }
        public LastFieldOption LastSepField { get; set; }

        public bool IsSaveOnlySuccess { get; set; }
        public bool IsSaveOnlyInOut { get; set; }
        public bool IsDistinctLog { get; set; }
    }

    public class SelectedField
    {
        public List<string> Field { get; set; }
    }

    public class DateOption
    {
        public bool IsSeparator { get; set; }
        public string Separator { get; set; }
    }

    public class TimeOption
    {
        public bool IsSeparator { get; set; }
        public string Separator { get; set; }
        public bool Hour { get; set; }
        public bool Min { get; set; }
        public bool Second { get; set; }
    }

    public class TerminalOption
    {
        public bool IsIDnName { get; set; }
        public string Separator { get; set; }
    }

    public class AuthModeSubstitution
    {
        public bool IsSubstitution { get; set; }
        /// <summary>
        /// 출근
        /// </summary>
        public string Attend { get; set; }
        /// <summary>
        /// 퇴근
        /// </summary>
        public string Leave { get; set; }
        /// <summary>
        /// 외출
        /// </summary>
        public string Out { get; set; }
        /// <summary>
        /// 복귀
        /// </summary>
        public string In { get; set; }

    }

    public class SepFieldOption
    {
        public bool IsSepField { get; set; }
        public string SepField { get; set; }
    }

    public class LastFieldOption
    {
        public bool IsLastField { get; set; }
        public string LastField { get; set; }
    }


}
