using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using unis.common;

namespace unis.presentation.view
{
    public partial class ShowSubForm : Form
    {
        Form m_fm;
        public ShowSubForm(Form fm)
        {
            InitializeComponent();
            //Point p = new Point();
            //fm.Parent.PointToScreen(p);
            m_fm = fm;

            // 에니메이션 효과
            //animator.WaitAllAnimations();
            //animator.DefaultAnimation = GetPredefinedAnimation("Mosaic");

        }

        private void ShowSubForm_Load(object sender, EventArgs e)
        {
            this.Location = Global.MainFormLocation;
            this.Size = Global.MainFormSize;

        }

        //private Animation GetPredefinedAnimation(string name)
        //{
        //    switch (name)
        //    {
        //        case "Rotate": return Animation.Rotate;
        //        case "HorizSlide": return Animation.HorizSlide;
        //        case "VertSlide": return Animation.VertSlide;
        //        case "Scale": return Animation.Scale;
        //        case "ScaleAndRotate": return Animation.ScaleAndRotate;
        //        case "HorizSlideAndRotate": return Animation.HorizSlideAndRotate;
        //        case "ScaleAndHorizSlide": return Animation.ScaleAndHorizSlide;
        //        case "Transparent": return Animation.Transparent;
        //        case "Leaf": return Animation.Leaf;
        //        case "Mosaic": return Animation.Mosaic;
        //        case "Particles": return Animation.Particles;
        //        case "VertBlind": return Animation.VertBlind;
        //        case "HorizBlind": return Animation.HorizBlind;
        //    }
        //    return Animation.Scale;
        //}

        protected override void OnShown(EventArgs e)
        {
            try
            {
                //this.Location = Global.MainFormLocation;
                //this.Size = Global.MainFormSize;
                base.OnShown(e);

                m_fm.StartPosition = FormStartPosition.CenterParent;
                m_fm.FormClosed += new FormClosedEventHandler(m_fm_FormClosed);
                m_fm.ShowDialog();
                //animator.Show(m_fm);
                this.Close();
            }
            catch { }
        }

        void m_fm_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (m_fm != null)
                m_fm.Dispose();
            m_fm = null;          
        }


    }




    public class ShowForm
    {
        /// <summary>
        /// Show Dialog
        /// </summary>
        /// <param name="fm">Show SubForm</param>
        /// <param name="parent">Parent Form</param>
        public static void Show(Form fm, Form parent)
        {
            Show(fm);
            parent.Activate();
        }
        public static void Show(Form fm)
        {
            try
            {
                ShowSubForm sf = new ShowSubForm(fm);
                sf.ShowDialog();
                if (fm.Parent != null)
                    ((Form)fm.Parent).Activate();
            }
            catch { }
        }




    }
}
