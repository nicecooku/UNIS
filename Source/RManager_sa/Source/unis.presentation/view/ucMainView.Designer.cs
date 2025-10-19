using unis.controls;
using unis.datamodel;
using System.Windows.Forms;
namespace unis.presentation.view
{
    partial class ucMainView
    {
        /// <summary> 
        /// 필수 디자이너 변수입니다.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// 사용 중인 모든 리소스를 정리합니다.
        /// </summary>
        /// <param name="disposing">관리되는 리소스를 삭제해야 하면 true이고, 그렇지 않으면 false입니다.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region 구성 요소 디자이너에서 생성한 코드

        /// <summary> 
        /// 디자이너 지원에 필요한 메서드입니다. 
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마십시오.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ucMainView));
            this.pnlMainBtn = new unis.controls.PanelEx();
            this.picUnisText = new System.Windows.Forms.PictureBox();
            this.picLog = new System.Windows.Forms.PictureBox();
            this.m_monitor = new unis.controls.ucMainBtn();
            this.m_terminal = new unis.controls.ucMainBtn();
            this.m_user = new unis.controls.ucMainBtn();
            this.m_visitor = new unis.controls.ucMainBtn();
            this.m_blacklist = new unis.controls.ucMainBtn();
            this.m_access = new unis.controls.ucMainBtn();
            this.m_location = new unis.controls.ucMainBtn();
            this.m_tna = new unis.controls.ucMainBtn();
            this.m_meal = new unis.controls.ucMainBtn();
            this.timer_msg = new System.Windows.Forms.Timer(this.components);
            this.lblNotice = new System.Windows.Forms.Label();
            this.pnlMsg = new unis.controls.PanelEx();
            this.btnConversion = new unis.controls.PictureBoxEx();
            this.pnlLogin = new System.Windows.Forms.Panel();
            this.picLoginUser = new System.Windows.Forms.PictureBox();
            this.lblAccUser = new System.Windows.Forms.Label();
            this.pnlMainBtn.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picUnisText)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLog)).BeginInit();
            this.pnlMsg.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnConversion)).BeginInit();
            this.pnlLogin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLoginUser)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlMainBtn
            // 
            this.pnlMainBtn.Controls.Add(this.picUnisText);
            this.pnlMainBtn.Controls.Add(this.picLog);
            this.pnlMainBtn.Controls.Add(this.m_monitor);
            this.pnlMainBtn.Controls.Add(this.m_terminal);
            this.pnlMainBtn.Controls.Add(this.m_user);
            this.pnlMainBtn.Controls.Add(this.m_visitor);
            this.pnlMainBtn.Controls.Add(this.m_blacklist);
            this.pnlMainBtn.Controls.Add(this.m_access);
            this.pnlMainBtn.Controls.Add(this.m_location);
            this.pnlMainBtn.Controls.Add(this.m_tna);
            this.pnlMainBtn.Controls.Add(this.m_meal);
            this.pnlMainBtn.DoubleBuffered = true;
            this.pnlMainBtn.Location = new System.Drawing.Point(140, 188);
            this.pnlMainBtn.Name = "pnlMainBtn";
            this.pnlMainBtn.ShowScrollbar = false;
            this.pnlMainBtn.Size = new System.Drawing.Size(744, 374);
            this.pnlMainBtn.TabIndex = 11;
            this.pnlMainBtn.MouseEnter += new System.EventHandler(this.button_onEnter);
            // 
            // picUnisText
            // 
            this.picUnisText.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.picUnisText.Image = global::unis.presentation.Properties.Resources.text_unis_s1;
            this.picUnisText.Location = new System.Drawing.Point(248, 0);
            this.picUnisText.Name = "picUnisText";
            this.picUnisText.Size = new System.Drawing.Size(372, 99);
            this.picUnisText.TabIndex = 10;
            this.picUnisText.TabStop = false;
            // 
            // picLog
            // 
            this.picLog.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.picLog.Location = new System.Drawing.Point(0, 124);
            this.picLog.Name = "picLog";
            this.picLog.Size = new System.Drawing.Size(248, 124);
            this.picLog.TabIndex = 9;
            this.picLog.TabStop = false;
            // 
            // m_monitor
            // 
            this.m_monitor.BackColor = System.Drawing.SystemColors.Control;
            this.m_monitor.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("m_monitor.BackgroundImage")));
            this.m_monitor.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.m_monitor.Location = new System.Drawing.Point(0, 0);
            this.m_monitor.Name = "m_monitor";
            this.m_monitor.Size = new System.Drawing.Size(124, 124);
            this.m_monitor.TabIndex = 0;
            this.m_monitor.onClick += new unis.controls.ucMainBtn.ClickDelegate(this.mb_onClick);
            this.m_monitor.onEnter += new unis.controls.ucMainBtn.CtrEnterDelegate(this.button_onEnter);
            // 
            // m_terminal
            // 
            this.m_terminal.BackColor = System.Drawing.SystemColors.Control;
            this.m_terminal.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("m_terminal.BackgroundImage")));
            this.m_terminal.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.m_terminal.Location = new System.Drawing.Point(124, 0);
            this.m_terminal.Name = "m_terminal";
            this.m_terminal.Size = new System.Drawing.Size(124, 124);
            this.m_terminal.TabIndex = 1;
            this.m_terminal.onClick += new unis.controls.ucMainBtn.ClickDelegate(this.mb_onClick);
            this.m_terminal.onEnter += new unis.controls.ucMainBtn.CtrEnterDelegate(this.button_onEnter);
            // 
            // m_user
            // 
            this.m_user.BackColor = System.Drawing.SystemColors.Control;
            this.m_user.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("m_user.BackgroundImage")));
            this.m_user.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.m_user.Location = new System.Drawing.Point(248, 124);
            this.m_user.Name = "m_user";
            this.m_user.Size = new System.Drawing.Size(124, 124);
            this.m_user.TabIndex = 2;
            this.m_user.onClick += new unis.controls.ucMainBtn.ClickDelegate(this.mb_onClick);
            this.m_user.onEnter += new unis.controls.ucMainBtn.CtrEnterDelegate(this.button_onEnter);
            // 
            // m_visitor
            // 
            this.m_visitor.BackColor = System.Drawing.SystemColors.Control;
            this.m_visitor.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("m_visitor.BackgroundImage")));
            this.m_visitor.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.m_visitor.Location = new System.Drawing.Point(372, 124);
            this.m_visitor.Name = "m_visitor";
            this.m_visitor.Size = new System.Drawing.Size(124, 124);
            this.m_visitor.TabIndex = 3;
            this.m_visitor.onClick += new unis.controls.ucMainBtn.ClickDelegate(this.mb_onClick);
            this.m_visitor.onEnter += new unis.controls.ucMainBtn.CtrEnterDelegate(this.button_onEnter);
            // 
            // m_blacklist
            // 
            this.m_blacklist.BackColor = System.Drawing.SystemColors.Control;
            this.m_blacklist.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("m_blacklist.BackgroundImage")));
            this.m_blacklist.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.m_blacklist.Location = new System.Drawing.Point(496, 124);
            this.m_blacklist.Name = "m_blacklist";
            this.m_blacklist.Size = new System.Drawing.Size(124, 124);
            this.m_blacklist.TabIndex = 4;
            this.m_blacklist.onClick += new unis.controls.ucMainBtn.ClickDelegate(this.mb_onClick);
            this.m_blacklist.onEnter += new unis.controls.ucMainBtn.CtrEnterDelegate(this.button_onEnter);
            // 
            // m_access
            // 
            this.m_access.BackColor = System.Drawing.SystemColors.Control;
            this.m_access.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("m_access.BackgroundImage")));
            this.m_access.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.m_access.Location = new System.Drawing.Point(620, 124);
            this.m_access.Name = "m_access";
            this.m_access.Size = new System.Drawing.Size(124, 124);
            this.m_access.TabIndex = 5;
            this.m_access.onClick += new unis.controls.ucMainBtn.ClickDelegate(this.mb_onClick);
            this.m_access.onEnter += new unis.controls.ucMainBtn.CtrEnterDelegate(this.button_onEnter);
            // 
            // m_location
            // 
            this.m_location.BackColor = System.Drawing.SystemColors.Control;
            this.m_location.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("m_location.BackgroundImage")));
            this.m_location.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.m_location.Location = new System.Drawing.Point(0, 248);
            this.m_location.Name = "m_location";
            this.m_location.Size = new System.Drawing.Size(124, 124);
            this.m_location.TabIndex = 6;
            this.m_location.onClick += new unis.controls.ucMainBtn.ClickDelegate(this.mb_onClick);
            this.m_location.onEnter += new unis.controls.ucMainBtn.CtrEnterDelegate(this.button_onEnter);
            // 
            // m_tna
            // 
            this.m_tna.BackColor = System.Drawing.SystemColors.Control;
            this.m_tna.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("m_tna.BackgroundImage")));
            this.m_tna.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.m_tna.Location = new System.Drawing.Point(248, 248);
            this.m_tna.Name = "m_tna";
            this.m_tna.Size = new System.Drawing.Size(124, 124);
            this.m_tna.TabIndex = 7;
            this.m_tna.onClick += new unis.controls.ucMainBtn.ClickDelegate(this.mb_onClick);
            this.m_tna.onEnter += new unis.controls.ucMainBtn.CtrEnterDelegate(this.button_onEnter);
            // 
            // m_meal
            // 
            this.m_meal.BackColor = System.Drawing.SystemColors.Control;
            this.m_meal.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("m_meal.BackgroundImage")));
            this.m_meal.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.m_meal.Location = new System.Drawing.Point(372, 248);
            this.m_meal.Name = "m_meal";
            this.m_meal.Size = new System.Drawing.Size(124, 124);
            this.m_meal.TabIndex = 8;
            this.m_meal.onClick += new unis.controls.ucMainBtn.ClickDelegate(this.mb_onClick);
            this.m_meal.onEnter += new unis.controls.ucMainBtn.CtrEnterDelegate(this.button_onEnter);
            // 
            // timer_msg
            // 
            this.timer_msg.Enabled = true;
            this.timer_msg.Tick += new System.EventHandler(this.timer_msg_Tick);
            // 
            // lblNotice
            // 
            this.lblNotice.AutoSize = true;
            this.lblNotice.Location = new System.Drawing.Point(8, 82);
            this.lblNotice.Name = "lblNotice";
            this.lblNotice.Size = new System.Drawing.Size(49, 11);
            this.lblNotice.TabIndex = 13;
            this.lblNotice.Text = "공지사항";
            // 
            // pnlMsg
            // 
            this.pnlMsg.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlMsg.Controls.Add(this.lblNotice);
            this.pnlMsg.DoubleBuffered = true;
            this.pnlMsg.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.pnlMsg.Location = new System.Drawing.Point(750, 604);
            this.pnlMsg.Name = "pnlMsg";
            this.pnlMsg.ShowScrollbar = false;
            this.pnlMsg.Size = new System.Drawing.Size(271, 100);
            this.pnlMsg.TabIndex = 14;
            // 
            // btnConversion
            // 
            this.btnConversion.BackColor = System.Drawing.Color.Transparent;
            this.btnConversion.BackgroundImage = global::unis.presentation.Properties.Resources.bt_conversion;
            this.btnConversion.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnConversion.ButtonDown = global::unis.presentation.Properties.Resources.bt_conversion;
            this.btnConversion.ButtonEnter = global::unis.presentation.Properties.Resources.bt_conversion_enter;
            this.btnConversion.ButtonLeave = global::unis.presentation.Properties.Resources.bt_conversion;
            this.btnConversion.ButtonText = "";
            this.btnConversion.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnConversion.ButtonTextColor = System.Drawing.Color.Empty;
            this.btnConversion.ButtonTextSize = 1;
            this.btnConversion.ButtonUp = null;
            this.btnConversion.Location = new System.Drawing.Point(5, 5);
            this.btnConversion.Name = "btnConversion";
            this.btnConversion.Size = new System.Drawing.Size(50, 50);
            this.btnConversion.TabIndex = 12;
            this.btnConversion.TabStop = false;
            this.btnConversion.Click += new System.EventHandler(this.btnHome_Click);
            // 
            // pnlLogin
            // 
            this.pnlLogin.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlLogin.BackColor = System.Drawing.SystemColors.Control;
            this.pnlLogin.BackgroundImage = global::unis.presentation.Properties.Resources.login_tap;
            this.pnlLogin.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pnlLogin.Controls.Add(this.picLoginUser);
            this.pnlLogin.Controls.Add(this.lblAccUser);
            this.pnlLogin.Location = new System.Drawing.Point(760, 5);
            this.pnlLogin.Name = "pnlLogin";
            this.pnlLogin.Size = new System.Drawing.Size(125, 165);
            this.pnlLogin.TabIndex = 8;
            // 
            // picLoginUser
            // 
            this.picLoginUser.BackColor = System.Drawing.Color.Transparent;
            this.picLoginUser.Location = new System.Drawing.Point(28, 61);
            this.picLoginUser.Name = "picLoginUser";
            this.picLoginUser.Size = new System.Drawing.Size(70, 70);
            this.picLoginUser.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picLoginUser.TabIndex = 13;
            this.picLoginUser.TabStop = false;
            // 
            // lblAccUser
            // 
            this.lblAccUser.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblAccUser.BackColor = System.Drawing.Color.Transparent;
            this.lblAccUser.ForeColor = System.Drawing.Color.White;
            this.lblAccUser.Location = new System.Drawing.Point(3, 140);
            this.lblAccUser.Name = "lblAccUser";
            this.lblAccUser.Size = new System.Drawing.Size(119, 20);
            this.lblAccUser.TabIndex = 7;
            this.lblAccUser.Text = "#Master";
            this.lblAccUser.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // ucMainView
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.Transparent;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.Controls.Add(this.pnlLogin);
            this.Controls.Add(this.pnlMsg);
            this.Controls.Add(this.btnConversion);
            this.Controls.Add(this.pnlMainBtn);
            this.DoubleBuffered = true;
            this.Name = "ucMainView";
            this.Size = new System.Drawing.Size(1024, 768);
            this.Resize += new System.EventHandler(this.ucMainView_Resize);
            this.pnlMainBtn.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picUnisText)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLog)).EndInit();
            this.pnlMsg.ResumeLayout(false);
            this.pnlMsg.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnConversion)).EndInit();
            this.pnlLogin.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picLoginUser)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblAccUser;
        private System.Windows.Forms.Panel pnlLogin;
        private PanelEx pnlMainBtn;

        private ucMainBtn m_monitor = null;
        private ucMainBtn m_terminal = null;
        private ucMainBtn m_user = null;
        private ucMainBtn m_visitor = null;
        private ucMainBtn m_blacklist = null;
        private ucMainBtn m_access = null;
        private ucMainBtn m_location = null;
        private ucMainBtn m_tna = null;
        private ucMainBtn m_meal = null;
        private PictureBoxEx btnConversion;
        private PictureBox picLoginUser;
        private PictureBox picLog;
        private PictureBox picUnisText;
        private Label lblNotice;
        private PanelEx pnlMsg;
        private Timer timer_msg;
    }
}
