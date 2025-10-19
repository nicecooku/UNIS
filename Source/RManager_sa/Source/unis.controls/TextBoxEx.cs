using System;
using System.Collections.Generic;

using System.Text;
using System.Windows.Forms;
using System.ComponentModel;
using System.Drawing;

namespace unis.controls
{
    public class TextBoxEx : TextBox
    {
        #region Water Mark Text
        private string waterMarkText = string.Empty; // 워터마크로 사용할 문자열
        private Color waterMarkColor = Color.Gray;   // 워터마크로 사용할 문자색

        protected override void WndProc(ref Message m)
        {
            // base.WndProc 중복 호출을 피하기 위해서
            bool isCallAlready = false;

            // WM_PAINT 메세지를 받아서 처리
            if (m.Msg == 0x000F) // WM_PAINT = 0x000F
            {
                // 원래 처리해야될 로직을 먼저 호출해서 처리해줌
                base.WndProc(ref m);
                isCallAlready = true;

                DrawWaterMarkText();
            }
            // Multiline == true 일때는 포커스 빠질때 WM_PAINT가 발생 안하므로
            else if (m.Msg == 0x0008 && this.Multiline) // WM_KILLFOCUS = 0x0008
            {
                DrawWaterMarkText();
            }

            if (false == isCallAlready)
                base.WndProc(ref m);
        }

        // 텍스트박스의 크기를 계산해서 워터마크를 그려줌
        private void DrawWaterMarkText()
        {
            if (string.IsNullOrEmpty(this.Text) &&
                false == string.IsNullOrEmpty(this.WaterMarkContensText) &&
                this.IsHandleCreated &&
                false == this.Focused &&
                this.Visible)
            {
                using (Graphics g = Graphics.FromHwnd(this.Handle))
                {
                    // 텍스트의 vertical 정렬을 하기 위한 계산들
                    StringFormat sf = new StringFormat();
                    Font f;
                    if (this.Font.Size > 10)
                        f = new Font(this.Font.Name, 9.5F);
                    else
                        f = new Font(this.Font.Name, Font.Size);
                    float textHeight = g.MeasureString(this.WaterMarkContensText, f, this.Width, sf).Height;
                    float textY = ((float)this.Height - textHeight) / (float)2.0;
                    RectangleF bounds = new RectangleF(
                        0, textY, (float)this.Width, (float)this.Height - (textY * (float)2.0));

                    g.DrawString(this.WaterMarkContensText, f, new SolidBrush(this.WaterMarkColor), bounds, sf);
                }
            }
        }

        public string WaterMarkContensText
        {
            get { return waterMarkText; }
            set { waterMarkText = value; }
        }

        public Color WaterMarkColor
        {
            get { return waterMarkColor; }
            set { waterMarkColor = value; }
        }
        #endregion


        //private char[] m_exceptChar = new char[];
        [Category("Expand Control")]
        [Description("Except charactor")]
        public char[] ExceptChar
        {
            get;
            set;
        }

        public enum AllowedCharType
        {
            All,
            OnlyDigit,
            OnlyChar,
            OnlyKorean,
            OnlyEnglish,
            DigitAndEnglish,
        }
        AllowedCharType m_allowChar = AllowedCharType.All;

        [Category("Expand Control")]
        [Description("Except charactor")]
        public AllowedCharType AllowedChar
        {
            get { return m_allowChar; }
            set 
            {   m_allowChar = value;
                if (m_allowChar == AllowedCharType.OnlyEnglish || m_allowChar == AllowedCharType.OnlyDigit || m_allowChar == AllowedCharType.DigitAndEnglish)
                {ImeMode = ImeMode.Disable;}
            }
        }

        //bool m_transparency;
        //[Category("Expand Control")]
        //[Description("Transparency")]
        //public bool Transparency
        //{
        //    get { return m_transparency; }
        //    set { m_transparency = value;

        //        if(value)
        //        {
        //            SetStyle(ControlStyles.SupportsTransparentBackColor |
        //         ControlStyles.OptimizedDoubleBuffer |
        //         ControlStyles.AllPaintingInWmPaint |
        //         ControlStyles.ResizeRedraw |
        //         ControlStyles.UserPaint, true);
        //            BackColor = Color.Transparent;

        //        }
        //    }
        //}


        protected override void OnKeyPress(KeyPressEventArgs e)
        {
            switch (AllowedChar)
            {
                case AllowedCharType.All:
                    break;
                case AllowedCharType.OnlyDigit:
                    if (!(Char.IsDigit(e.KeyChar)) && e.KeyChar != 8 && e.KeyChar != 46)
                    {
                        e.Handled = true;
                    }
                    break;
                case AllowedCharType.OnlyChar:
                    if (!((e.KeyChar >= 65 && e.KeyChar <= 90) || (e.KeyChar >= 97 && e.KeyChar <= 122)) && e.KeyChar != 8)
                    {
                        e.Handled = true;
                    }
                    break;
                case AllowedCharType.OnlyKorean:
                    if ((Char.IsPunctuation(e.KeyChar) || Char.IsDigit(e.KeyChar) || Char.IsLetter(e.KeyChar) || Char.IsSymbol(e.KeyChar)) && e.KeyChar != 8)
                    {
                        e.Handled = true;
                    }
                    break;
                case AllowedCharType.OnlyEnglish:
                    if (!(Char.IsLetter(e.KeyChar)) && e.KeyChar != 8)
                    {
                        e.Handled = true;
                    }
                    break;
                case AllowedCharType.DigitAndEnglish:
                    if (!((e.KeyChar >= 48 && e.KeyChar <= 57) || (e.KeyChar >= 65 && e.KeyChar <= 90) || (e.KeyChar >= 97 && e.KeyChar <= 122)) && e.KeyChar != 8) // 8 = <-
                    {
                        e.Handled = true;
                    }
                    break;
                default:
                    break;
            }

            //if (OnlyNumber)
            //{
            //    if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            //    {
            //        e.Handled = true;
            //    }
            //    // only allow one decimal point
            //    //if ((e.KeyChar == '.') && (Text.IndexOf('.') > -1))
            //    //{
            //    //    e.Handled = true;                
            //    //}
            //}



            if (ExceptChar != null && ExceptChar.Length > 0)
            {
                for (int i = 0; i < ExceptChar.Length; i++)
                {
                    if (ExceptChar[i] == e.KeyChar)
                    {
                        e.Handled = true;
                        break;
                    }
                }
            }

            base.OnKeyPress(e);

        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ResumeLayout(false);

        }

        /*
        protected override void OnImeModeChanged(EventArgs)
        {
            this.ImeMode = ImeMode.Disable; 
        }
        */ 
    }
}
