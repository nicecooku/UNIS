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

namespace unis.presentation.view.menu
{
    public partial class InfoCompanyFm : BasicStyle3Fm
    {
        public delegate void UpdateDelegate(JOB clss, JOB type, string code);
        public event UpdateDelegate onUpdate;

        ucRegBranch m_branch;
        ucRegDepartment m_dept;
        ucRegPosition m_post;

        public InfoCompanyFm()
        {
            InitializeComponent();

            m_branch = new ucRegBranch();
            m_branch.onUpdate += new ucRegBranch.UpdateDelegate(m_branch_onUpdate);
            tab_branch.Controls.Add(m_branch);

            m_dept = new ucRegDepartment();
            m_dept.onUpdate += new ucRegDepartment.UpdateDelegate(m_dept_onUpdate);
            tab_dept.Controls.Add(m_dept);

            m_post = new ucRegPosition();
            m_post.onUpdate += new ucRegPosition.UpdateDelegate(m_post_onUpdate);
            tab_pos.Controls.Add(m_post);

            BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_REGBRANCH);
        }

      
        
        public override void InitControlText()
        {
            base.InitControlText();

            m_branch.InitControlText();
            m_dept.InitControlText();
            m_post.InitControlText();

            this.Text = MultiLanguage.GetText(MultiLanUnique.TDS_COMPANY_INFO);
            tab_branch.Text = MultiLanguage.GetText(MultiLanUnique.TDS_BRANCH);
            tab_dept.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DEPARTMENT);
            tab_pos.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TITLE);

            InitFont();
            
        }

        public override void InitFont()
        {
            /*
            Font font = new Font(SystemConfig.RemoteConfig.General.FontName,
                SystemConfig.RemoteConfig.General.FontSize,
                SystemConfig.RemoteConfig.General.FontBold ? FontStyle.Bold : FontStyle.Regular);

            this.Font = font;
            m_branch.InitFont(font);
            m_dept.InitFont(font);
            m_post.InitFont(font);
            */
            base.InitFont();

            m_branch.InitFont(base.Font);
            m_dept.InitFont(base.Font);
            m_post.InitFont(base.Font);

        }        

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabControl1.SelectedIndex == 0)
            {
                BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_REGBRANCH); //"사업장을 등록한 후, 사원 / 단말기 / 방문객 정보 입력 시 사용합니다.";
            }
            else if (tabControl1.SelectedIndex == 1)
            {
                BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_REGDEPARTMENT); //"부서를 등록한 후, 사원 / 방문객 정보 입력 시 사용합니다.";
            }
            else if (tabControl1.SelectedIndex == 2)
            {
                BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_REGPOSITION);  //"직위를 등록한 후, 사원 / 방문객 정보 입력 시 사용합니다.";
            }
        }

        void m_branch_onUpdate(JOB clss, JOB type, string code)
        {
            onUpdate(clss, type, code);
        }

        void m_dept_onUpdate(JOB clss, JOB type, string code)
        {
            onUpdate(clss, type, code);
        }

        void m_post_onUpdate(JOB clss, JOB type, string code)
        {
            onUpdate(clss, type, code);
        }

      
    }
}
