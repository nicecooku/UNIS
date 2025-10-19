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
    public partial class ucTerminalMCPOption_InOut : UserControl, IBasicStyle
    {
        int m_outputIndex;
        int m_inputIndex;

        public MCP_Output[] m_pgmOutputs = new MCP_Output[8];
        public MCP_Input[] m_pgmInputs = new MCP_Input[4];

        public ucTerminalMCPOption_InOut()
        {
            InitializeComponent();

            m_outputIndex = 0;
            m_inputIndex = 0;
        }

        #region IBasicStyle 멤버

        public void InitControlText()
        {
            // Programable Output
            btnOutApply.Text = MultiLanguage.GetText(MultiLanUnique.TDM_SAVE);
            grbOutput.GroupTitle = MultiLanguage.GetText(MultiLanUnique.TDS_PGM_OUTPUT);
            lblOutput.Text = MultiLanguage.GetText(MultiLanUnique.TDS_PGM_OUTPUT);
            lblOutType.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TYPE);
            lblOutTime.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TIME);
            lblOutParam.Text = MultiLanguage.GetText(MultiLanUnique.TDS_PARAMETER);
            chkOutInverted.Text = MultiLanguage.GetText(MultiLanUnique.TDS_INVERTED);

            // Programable Inputs
            btnInApply.Text = MultiLanguage.GetText(MultiLanUnique.TDM_SAVE);
            grbInput.GroupTitle = MultiLanguage.GetText(MultiLanUnique.TDS_PGM_INPUT);
            lblInput.Text= MultiLanguage.GetText(MultiLanUnique.TDS_PGM_INPUT);
            lblInType.Text= MultiLanguage.GetText(MultiLanUnique.TDS_TYPE);
            lblInTime.Text= MultiLanguage.GetText(MultiLanUnique.TDS_TIME);
            lblInParam.Text= MultiLanguage.GetText(MultiLanUnique.TDS_PARAMETER);
        }

        public void InitFont(Font font)
        {

        }

        public void InitData()
        {
            for (int i = 1; i < 9; i++)
            {
                cbbOutput.Items.Add(i.ToString());
            }
            cbbOutput.SelectedIndex = 0;
            for (int j = 1; j < 5; j++)
            {
                cbbInput.Items.Add(j.ToString());
            }
            cbbInput.SelectedIndex = 0;


            cbbOutType.Items.Clear();
            cbbOutType.Items.Add("UNUSED");
            cbbOutType.Items.Add("AUTHORIZED");
            cbbOutType.Items.Add("UNAUTHORIZED");
            cbbOutType.Items.Add("SCHEDULE");
            cbbOutType.Items.Add("ALARM");
            cbbOutType.Items.Add("TROUBLE");
            cbbOutType.Items.Add("ARM STATUS");
            cbbOutType.Items.Add("FIRE");
            cbbOutType.Items.Add("SILENT");
            cbbOutType.Items.Add("OPEN TOO LONG");
            cbbOutType.Items.Add("FORCED");
            cbbOutType.SelectedIndex = 0;

            cbbInType.Items.Clear();
            cbbInType.Items.Add("NOT USED");
            cbbInType.Items.Add("EXIT BUTTON NC");
            cbbInType.Items.Add("EXIT BUTTON NO");
            cbbInType.Items.Add("FIRE NC");
            cbbInType.Items.Add("FIRE NO");
            cbbInType.Items.Add("SECURITY NC");
            cbbInType.Items.Add("SECURITY NO");
            cbbInType.SelectedIndex = 0;

            txtOutTime.MaxLength = 3;
            txtOutParam.MaxLength = 3;
            txtInTime.MaxLength = 3;
            txtInParam.MaxLength = 3;

        }

        public void Destroy()
        {
            throw new NotImplementedException();
        }

        #endregion

        public void UpdateTab()
        {
            cbbOutput_SelectedIndexChanged(this, new EventArgs());
            cbbInput_SelectedIndexChanged(this, new EventArgs());
        }

        private void cbbOutput_SelectedIndexChanged(object sender, EventArgs e)
        {
            m_outputIndex = cbbOutput.SelectedIndex;
            cbbOutType.SelectedIndex = m_pgmOutputs[m_outputIndex].type;
            txtOutTime.Text = m_pgmOutputs[m_outputIndex].time.ToString();
            txtOutParam.Text = m_pgmOutputs[m_outputIndex].param1.ToString();
            chkOutInverted.Checked = m_pgmOutputs[m_outputIndex].param2==0?false:true;
        }

        private void btnOutApply_Click(object sender, EventArgs e)
        {
            m_pgmOutputs[m_outputIndex].type = (byte)cbbOutType.SelectedIndex;
            m_pgmOutputs[m_outputIndex].time = Convert.ToByte(txtOutTime.Text);
            m_pgmOutputs[m_outputIndex].param1 = Convert.ToByte(txtOutParam.Text);
            m_pgmOutputs[m_outputIndex].param2 = chkOutInverted.Checked ? (byte)1 : (byte)0;
        }

        private void cbbInput_SelectedIndexChanged(object sender, EventArgs e)
        {
            m_inputIndex = cbbInput.SelectedIndex;
            cbbInType.SelectedIndex = m_pgmInputs[m_inputIndex].type;
            txtInTime.Text = m_pgmInputs[m_inputIndex].time.ToString();
            txtInParam.Text = m_pgmInputs[m_inputIndex].option.ToString();
        }

        private void btnInApply_Click(object sender, EventArgs e)
        {
            m_pgmInputs[m_inputIndex].type = (byte)cbbInType.SelectedIndex;
            m_pgmInputs[m_inputIndex].time = Convert.ToByte(txtInTime.Text);
            m_pgmInputs[m_inputIndex].option = Convert.ToByte(txtInParam.Text);
        }


    }
}
