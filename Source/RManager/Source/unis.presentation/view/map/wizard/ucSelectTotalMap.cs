using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Drawing.Drawing2D;
using unis.datamodel;
using unis.common;

namespace unis.presentation.view.map
{
    public partial class ucSelectTotalMap : UserControl, IBasicStyle
    {
        public Byte[] ImgBuffer;

        public ucSelectTotalMap()
        {
            InitializeComponent();
        }

        #region IBasicStyle 멤버

        public void InitControlText()
        {
            lblSelect.Text = MultiLanguage.GetText(MultiLanUnique.TDS_GETIMAGE);
            btnSelect.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SELECT);
        }

        public void InitFont(Font font)
        {
        }

        public void InitData()
        {
            MapImage mapimg = SystemConfig.MapImgs.GetMapImage(Global.NONE_DEFINED);
            if (mapimg != null)
            {
                txtMapPath.Text = mapimg.FileName;
                picMap.Image = mapimg.FileImage;
                ImgBuffer = mapimg.FileData;
            }
        }

        public void Destroy()
        {
            throw new NotImplementedException();
        }

        #endregion

        private void btnSelect_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Bitmap (*.bmp)|*.bmp|JPEG (*.jpg)|*.jpg|PNG (*.png)|*.png|GIF (*.gif)|*.gif";
            ofd.FilterIndex = 2;
            if (ofd.ShowDialog(this) == DialogResult.OK)
            {
                txtMapPath.Text = ofd.SafeFileName;
                FileStream fs = new FileStream(ofd.FileName, FileMode.Open);
                Bitmap nimg = new Bitmap(fs);

                Bitmap newImage = new Bitmap(nimg.Width, nimg.Height);
                using (Graphics gr = Graphics.FromImage(newImage))
                {
                    gr.SmoothingMode = SmoothingMode.HighQuality;
                    gr.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    gr.PixelOffsetMode = PixelOffsetMode.HighQuality;
                    //gr.DrawImage(nimg, new Rectangle(0, 0, 320, 240));
                    gr.DrawImage(nimg, new Rectangle(0, 0, nimg.Width, nimg.Height));
                }
                picMap.Image = newImage;

                ImgBuffer = Common.ImageToByteArray(nimg, ofd.SafeFileName.Remove(0, ofd.SafeFileName.Length - 3));
                fs.Close();
                fs = null;
                nimg.Dispose();
                nimg = null;
            }
        }
    }
}
