using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace unis.controls
{
    public class PictureBoxEx : PictureBox
    {
        [Category("PictureBoxEx")]
        [Description("Button Enter Image")]
        public Image ButtonEnter { get; set; }

        [Category("PictureBoxEx")]
        [Description("Button Down Image")]
        public Image ButtonDown { get; set; }

        [Category("PictureBoxEx")]
        [Description("Button Up Image")]
        public Image ButtonUp { get; set; }

        [Category("PictureBoxEx")]
        [Description("Button Leave Image")]
        public Image ButtonLeave { get; set; }

        [Category("PictureBoxEx")]
        [Description("ButtonText Text")]
        public string ButtonText
        {
            get { return m_label.Text; }
            set { m_label.Text = value; }
        }

        public override Font Font
        {
            get
            {
                return base.Font;
            }
            set
            {
                base.Font = value;
                m_label.Font = value;
            }
        }

        public override string Text
        {
            get { return base.Text; }
            set
            {
                base.Text = value;
                m_label.Text = value;
            }
        }


        [Category("PictureBoxEx")]
        [Description("ButtonText Text Size")]
        public int ButtonTextSize { get; set; }

        [Category("PictureBoxEx")]
        [Description("ButtonText Text Color")]
        public Color ButtonTextColor { get; set; }

        [Category("PictureBoxEx")]
        [Description("ButtonText Text TextAlign")]
        public ContentAlignment ButtonTextAlign { get; set; }



        //string m_fontName;
        Label m_label;

        public PictureBoxEx()
        {
            InitializeComponent();

            this.MouseEnter += new System.EventHandler(event_MouseEnter);
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(event_MouseDown);
            this.MouseUp += new MouseEventHandler(event_MouseUp);
            this.MouseLeave += new System.EventHandler(event_MouseLeave);

            

            if (ButtonTextSize < 1)
                ButtonTextSize = 1;
            ButtonTextAlign = ContentAlignment.MiddleCenter;
            
            //m_label.Font = this.Font;
        }
                


        private void InitializeComponent()
        {
            this.m_label = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            this.SuspendLayout();
            // 
            // m_label
            // 
            this.m_label.Dock = System.Windows.Forms.DockStyle.Fill;
            this.m_label.Location = new System.Drawing.Point(0, 0);
            this.m_label.Name = "m_label";
            this.m_label.Size = new System.Drawing.Size(100, 50);
            this.m_label.TabIndex = 0;
            this.m_label.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.m_label.MouseClick += new System.Windows.Forms.MouseEventHandler(this.m_label_MouseClick);
            this.m_label.MouseDown += new System.Windows.Forms.MouseEventHandler(this.event_MouseDown);
            this.m_label.MouseEnter += new System.EventHandler(this.m_label_MouseEnter);
            this.m_label.MouseLeave += new System.EventHandler(this.m_label_MouseLeave);
            this.m_label.MouseUp += new System.Windows.Forms.MouseEventHandler(this.event_MouseUp);
            // 
            // PictureBoxEx
            // 
            this.BackColor = System.Drawing.Color.Transparent;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.Controls.Add(this.m_label);
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.RefreshPictureBox_Paint);
            this.Resize += new System.EventHandler(this.RefreshPictureBox_Resize);
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();
            this.ResumeLayout(false);

        }


        //public void initFont(Font font)
        //{
        //    m_fontName = font.Name;
        //    m_label.Font = new System.Drawing.Font(m_fontName, ButtonTextSize, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
        //}

        private void event_MouseDown(object sender, MouseEventArgs e)
        {
            if (ButtonDown != null)
                this.BackgroundImage = ButtonDown;

        }

        void event_MouseUp(object sender, MouseEventArgs e)
        {
            if (ButtonUp != null)
                this.BackgroundImage = ButtonUp;
        }

        private void event_MouseEnter(object sender, EventArgs e)
        {
            if (ButtonEnter != null)
                this.BackgroundImage = ButtonEnter;           
        }

        private void event_MouseLeave(object sender, EventArgs e)
        {
            if (ButtonLeave != null)
                this.BackgroundImage = ButtonLeave;            
        }

        private void m_label_MouseEnter(object sender, EventArgs e)
        {
            OnMouseEnter(e);
        }

        private void m_label_MouseLeave(object sender, EventArgs e)
        {
            OnMouseLeave(e);
        }

        private void RefreshPictureBox_Paint(object sender, PaintEventArgs e)
        {
            //if (!string.IsNullOrEmpty(ButtonText))
            //{
            //    Font fnt = new System.Drawing.Font(m_fontName, ButtonTextSize, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            //    StringFormat sf = new StringFormat();
            //    sf.Alignment = StringAlignment.Center;
            //    SolidBrush myBrush = new SolidBrush(ButtonTextColor);                
            //    SizeF stringSize = e.Graphics.MeasureString(ButtonText, fnt);
            //    int nX = (this.Size.Width - (int)stringSize.Width + (ButtonText.Length * ButtonTextSize)) / 2;
            //    int nY = (this.Size.Height - (int)stringSize.Height) / 2;

            //    e.Graphics.DrawString(ButtonText, fnt, myBrush, nX, nY, sf);

            //}
        }

        private void RefreshPictureBox_Resize(object sender, EventArgs e)
        {
            m_label.ForeColor = ButtonTextColor;
            //m_label.Font = new System.Drawing.Font(m_fontName, ButtonTextSize, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            m_label.Text = ButtonText;
            m_label.TextAlign = ButtonTextAlign;
        }

        private void m_label_MouseClick(object sender, MouseEventArgs e)
        {
            this.OnClick(new EventArgs());
        }

        public void PerformClick()
        {
            this.OnClick(new EventArgs());
        }

        

        


    }
}
