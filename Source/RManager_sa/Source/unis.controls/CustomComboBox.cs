using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;

using System.Text;
using System.Windows.Forms;

namespace unis.controls
{
    public partial class CustomComboBox : UserControl
    {
        public delegate void EventHandler(object sender, EventArgs e);
        public event EventHandler SelectedIndexChanged;

        //private List<string> m_items;      
        public CustomComboItems Items { get; set; }

        [Category("CustomComboBox")]
        [Description("Text")]
        public string[] StringRange
        {
            set
            {
                if (Items != null)
                    Items.AddRange(value);
            }
        }

        [Category("CustomComboBox")]
        [Description(" 콤보 상자의 스타일을 지정하는 값을 가져오거나 설정합니다.")]
        public ComboBoxStyle DropDownStyle { get; set; }

        [Category("CustomComboBox")]
        [Description("Text")]
        public string CheckText
        {
            get { return txtText.Text; }
            set
            {
                base.Text = value;
                txtText.Text = value;
            }
        }

        [Category("CustomComboBox")]
        [Description("텍스트 정렬 스타일을 지정합니다.")]
        public HorizontalAlignment TextAlign
        {
            get { return txtText.TextAlign; }
            set { txtText.TextAlign = value; }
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
                txtText.Font = Font;
                ctmItems.Font = Font;
            }
        }

        public override string Text
        {
            get
            {
                return base.Text;
            }
            set
            {
                if (Items.Contains(value))
                {
                    base.Text = value;
                    txtText.Text = value;
                }
            }
        }

        public CustomComboBox()
        {
            InitializeComponent();

            Items = new CustomComboItems(ctmItems);

            txtText.MouseWheel += txtText_MouseWheel;
            picClick.MouseWheel += txtText_MouseWheel;

        }

        private void CustomComboBox_Load(object sender, EventArgs e)
        {
            if (DropDownStyle == ComboBoxStyle.DropDownList)
            {
                txtText.ReadOnly = true;
                txtText.BackColor = Color.White;
                this.txtText.Cursor = System.Windows.Forms.Cursors.Hand;

            }
        }

        //public void AddItem(string str)
        //{
        //    m_items.Add(str);
        //    ctmItems.Items.Add(str);
        //}

        //public void Remove(string str)
        //{
        //    m_items.Remove(str);
        //    ctmItems.Items.RemoveByKey(str);
        //}

        //public void Clear()
        //{
        //    m_items.Clear();
        //    ctmItems.Items.Clear();
        //}

        public int SelectedIndex
        {
            get
            {
                return Items.IndexOf(txtText.Text);
            }
            set
            {
                if (value >= 0 && value < Items.Count)
                {
                    txtText.Text = Items[value];
                    this.Text = Items[value];
                }
            }
        }

        public int GetIndexOf(string code)
        {
            for (int i = 0; i < Items.Count; i++)
            {
                string[] strArr = Items[i].Split(':');
                if (strArr[0].Trim() == code)
                    return i;
            }

            return -1;
        }

        private void ctmItems_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
            string strPrev = txtText.Text;
            txtText.Text = e.ClickedItem.Text;
            this.Text = e.ClickedItem.Text;

            if (txtText.Text != strPrev)
            {
                if (SelectedIndexChanged != null)
                    SelectedIndexChanged(this, new EventArgs());
            }
        }

        private void picClick_MouseDown(object sender, MouseEventArgs e)
        {
            this.picClick.Image = global::unis.controls.Resource.combo_click;
        }

        private void picClick_MouseUp(object sender, MouseEventArgs e)
        {
            this.picClick.Image = global::unis.controls.Resource.combo;
        }

        private void picClick_Click(object sender, EventArgs e)
        {
            int idx = Items.IndexOf(txtText.Text);
            if (idx >= 0)
            {
                ctmItems.Items[idx].Select();
            }

            ctmItems.Width = this.Width;
            ctmItems.Height = Items.Count * 22 + 5;
            //ctmItems.Size = new Size(this.Width, ctmItems.Height);
            ctmItems.Show(this, 0, this.Height);
        }

        private void txtText_Click(object sender, EventArgs e)
        {
            if (DropDownStyle == ComboBoxStyle.DropDownList)
            {
                picClick.Focus();
                int idx = Items.IndexOf(txtText.Text);
                if (idx >= 0)
                    ctmItems.Items[idx].Select();

                ctmItems.Width = this.Width;
                //ctmItems.Height = Items.Count > 20 ? 450 : Items.Count * 22 + 5;
                ctmItems.Height = Items.Count * 22 + 5;
                ctmItems.Show(this, 0, this.Height);
            }
        }

        void txtText_MouseWheel(object sender, MouseEventArgs e)
        {
            string strPrev = txtText.Text;

            //int idx = m_items.FindIndex(EndsWithSaurus);
            int idx = Items.IndexOf(txtText.Text);

            if (Items.Count > idx + 1 && e.Delta < 0)
            {
                txtText.Text = Items[idx + 1];
            }
            else if (Items.Count > 0 && idx > 0 && e.Delta > 0)
            {
                txtText.Text = Items[idx - 1];
            }

            if (txtText.Text != strPrev)
                SelectedIndexChanged(this, new EventArgs());
        }

        private static bool EndsWithSaurus(String s)
        {
            if ((s.Length > 5) &&
                (s.Substring(s.Length - 6).ToLower() == "saurus"))
            {
                return true;
            }
            else
            {
                return false;
            }
        }


        private void CustomComboBox_Resize(object sender, EventArgs e)
        {
            // Button (PictureBox)
            picClick.Location = new Point(this.Width - this.Height + 2, 1);
            picClick.Size = new System.Drawing.Size(this.Height - 2, this.Height - 2);
            // TextBox
            txtText.Location = new Point(2, (this.Height - txtText.Height) / 2);
            txtText.Size = new Size(this.Width - picClick.Width - 3, this.txtText.Height);

        }

        private void CustomComboBox_Paint(object sender, PaintEventArgs e)
        {
            Pen pen = new Pen(Color.FromArgb(198, 203, 209), 1);
            e.Graphics.DrawRectangle(pen, 0, 0, this.Width - 1, this.Height - 1);
            e.Graphics.DrawLine(pen, this.txtText.Width + 2, 0, txtText.Width + 2, this.Height);
        }


        public class CustomComboItems
        {
            private List<string> m_items = new List<string>();
            private ContextMenuStrip ctmItems;

            public CustomComboItems(ContextMenuStrip ctm)
            {
                ctmItems = ctm;
            }

            public void Add(string str)
            {
                if (string.IsNullOrEmpty(str)) return;

                m_items.Add(str);
                ctmItems.Items.Add(str);
            }

            public void AddRange(object[] obj)
            {
                for (int i = 0; i < obj.Length; i++)
                {
                    m_items.Add(obj[i] as string);
                    ctmItems.Items.Add(obj[i] as string);
                }
            }

            public void Remove(string str)
            {
                m_items.Remove(str);
                ctmItems.Items.RemoveByKey(str);
            }

            public void Clear()
            {
                m_items.Clear();
                ctmItems.Items.Clear();
            }

            public int IndexOf(string text)
            {
                return m_items.IndexOf(text);
            }

            public string this[int index]
            {
                get
                {// get the item for that index.
                    return m_items[index];
                }
                set
                {// set the item for this index. value will be of type Thing.
                    m_items[index] = value;
                }
            }

            public bool Contains(string text)
            {
                return m_items.Contains(text);
            }

            public int Count { get { return m_items.Count; } }
        }
    }
}
