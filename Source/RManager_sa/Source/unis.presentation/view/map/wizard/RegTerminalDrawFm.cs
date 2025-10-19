using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using unis.datamodel;
using unis.common;
using System.Drawing.Drawing2D;

namespace unis.presentation.view.map
{
    public partial class RegTerminalDrawFm : BasicStyle3Fm
    {
        /// <summary>
        /// 0: Regist , 1: Modify
        /// </summary>
        public int Type;

        public string Code;

        /// <summary>
        /// 사용할 수 있는
        /// </summary>
        public Terminals AvailableTerminals = new Terminals();

        public MapTerminals MapTerminals = new MapTerminals();
        public MapImages MapImages = new MapImages();

        Byte[] ImgBuffer;

        public RegTerminalDrawFm()
        {
            InitializeComponent();
        }

        private void RegTerminalDrawFm_Load(object sender, EventArgs e)
        {
            if (Type == 0)
            {

            }
            else
            {
                txtCode.Text = Code;
                MapImage mapImg = MapImages.GetMapImage(Code);
                txtName.Text = mapImg.Name;
                txtCode.Enabled = false;
                txtName.Enabled = false;

                if (mapImg != null)
                {
                    pnlDrawing.BackgroundImage = mapImg.FileImage;
                    ImgBuffer = (byte[])mapImg.FileData.Clone();
                }

                pnlDrawing.Controls.Clear();
                foreach (MapTerminal item in MapTerminals.GetMapTerminals(mapImg.Code))
                {
                    if (item.PosX > 640)
                        item.PosX = 320;
                    if (item.PosY > 480)
                        item.PosY = 240;
                    ucMapTerminal map = new ucMapTerminal(item.TID, SystemConfig.TerminalInfo.GetTerminal(item.TID).Name);
                    map.Location = new Point(item.PosX, item.PosY);
                    map.onUpdate += new ucMapTerminal.UpdateDelegate(map_onUpdate);
                    map.onMoving += new ucMapTerminal.ControlMoveDelegate(map_onMoving);
                    Control ctrl = (Control)map;
                    ctrl.Name = item.TID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0');
                    pnlDrawing.Controls.Add(map);
                }
            }

            foreach (Terminal t in AvailableTerminals.GetTerminals())
            {
                ListViewItem lsv = new ListViewItem(t.ID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'));
                lsv.Name = t.ID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0');
                lsv.SubItems.Add(t.Name);
                lsvRegData.Items.Add(lsv);
            }


        }

        public override void InitControlText()
        {
            base.InitControlText();

            this.Text = MultiLanguage.GetText(MultiLanUnique.TDT_MAPSETTERMINAL);
            BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_MAP_SETTERMINAL);
         
            lblCode.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CODE);
            lblName.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);
            btnGetImg.Text = MultiLanguage.GetText(MultiLanUnique.TDS_GETIMAGE);

            col_tid.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TERMINALID);
            col_name.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);

            if (Type == 0)
            {
                btnOk.Text = MultiLanguage.GetText(MultiLanUnique.TDM_REGIST);
            }
            else
            {
                btnOk.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MODIFY);
            }
            btnCancel.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CANCEL);
        }

        public override void InitFont()
        {
            base.InitFont();

            btnGetImg.Font = Font;
            btnOk.Font = Font;
            btnCancel.Font = Font;
        }

        private void btnGetImg_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Bitmap (*.bmp)|*.bmp|JPEG (*.jpg)|*.jpg|PNG (*.png)|*.png|GIF (*.gif)|*.gif";
            ofd.FilterIndex = 2;
            if (ofd.ShowDialog(this) == DialogResult.OK)
            {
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
                pnlDrawing.BackgroundImage = newImage;
                pnlDrawing.Name = ofd.SafeFileName;
                ImgBuffer = Common.ImageToByteArray(nimg, ofd.SafeFileName.Remove(0, ofd.SafeFileName.Length - 3));


                fs.Close();
                fs = null;
                nimg.Dispose();
                nimg = null;
            }
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtCode.Text) || txtCode.Text.Length != 4)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_CODEINVALID));
                txtCode.Focus();
                return;
            }
            if (string.IsNullOrEmpty(txtName.Text))
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_NAME));
                txtName.Focus();
                return;
            }
            if (pnlDrawing.BackgroundImage == null)
            {
                btnGetImg.PerformClick();
                return;
            }
            if (Type == 0)
            {
                if (MapImages.Contains(txtCode.Text))
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_EXIST_CODE));
                    txtCode.Focus();
                    return;
                }

                MapImage mapImg = new MapImage();
                mapImg.Code = Code = txtCode.Text;
                mapImg.Name = txtName.Text;
                mapImg.FileData = ImgBuffer;
                mapImg.FileSize = ImgBuffer.Length;
                mapImg.FileName = pnlDrawing.Name;
                MapImages.Add(mapImg);
            }
            else
            {
                MapImage mapImg = MapImages.GetMapImage(Code);
                mapImg.Code = txtCode.Text;
                mapImg.Name = txtName.Text;
                mapImg.FileData = ImgBuffer;
                mapImg.FileSize = ImgBuffer.Length;
                mapImg.FileName = pnlDrawing.Name;
                MapImages.Update(mapImg);
            }



            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }




        private void lsvRegData_ItemDrag(object sender, ItemDragEventArgs e)
        {
            if (string.IsNullOrEmpty(txtCode.Text))
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_CODEINVALID));
                txtCode.Focus();
                return;
            }
            lsvRegData.DoDragDrop(lsvRegData.SelectedItems, DragDropEffects.Move);
        }

        private void lsvRegData_DragEnter(object sender, DragEventArgs e)
        {
            e.Effect = DragDropEffects.Copy;
        }

        private void lsvRegData_DragOver(object sender, DragEventArgs e)
        {
            e.Effect = DragDropEffects.Move;
        }

        private void picDrawing_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(typeof(ListView.SelectedListViewItemCollection)))
            {
                e.Effect = DragDropEffects.Move;
                this.picture = unis.presentation.Properties.Resources.mapTerminal;

            }
            else
            {
                this.picture = null;
            }
        }

        private void picDrawing_DragDrop(object sender, DragEventArgs e)
        {
            // Handle Bitmap data.
            //if (e.Data.GetDataPresent(DataFormats.Bitmap))
            if (e.Data.GetDataPresent(typeof(ListView.SelectedListViewItemCollection)))
            {
                try
                {
                    // Create an Image and assign it to the picture variable.
                    //                    this.picture = (Image)e.Data.GetData(DataFormats.Bitmap);
                    this.picture = null;
                    //this.picture = unis.presentation.Properties.Resources.add;

                    // Set the picture location equal to the drop point.
                    //this.pictureLocation = this.PointToClient(new Point(e.X, e.Y));

                    pnlDrawing.Invalidate();

                    ListView.SelectedListViewItemCollection lsv = e.Data.GetData(typeof(ListView.SelectedListViewItemCollection)) as ListView.SelectedListViewItemCollection;
                    string strTID = lsv[0].SubItems[0].Text;
                    string strTName = lsv[0].SubItems[1].Text;

                    AvailableTerminals.Remove(Convert.ToInt32(strTID));
                    lsvRegData.Items.RemoveByKey(strTID);

                    ucMapTerminal map = new ucMapTerminal(Convert.ToInt32(strTID), strTName);
                    map.Location = this.PointToClient(new Point(e.X - pnlDrawing.Location.X, e.Y - pnlDrawing.Location.Y));
                    map.onUpdate += new ucMapTerminal.UpdateDelegate(map_onUpdate);
                    map.onMoving += new ucMapTerminal.ControlMoveDelegate(map_onMoving);
                    Control ctrl = (Control)map;
                    ctrl.Name = strTID;
                    ctrl.BringToFront();
                    pnlDrawing.Controls.Add(ctrl);

                    MapTerminal mt = new MapTerminal();
                    mt.MapCode = txtCode.Text.Trim();
                    mt.TID = Convert.ToInt32(strTID);
                    mt.PosX = map.Location.X;
                    mt.PosY = map.Location.Y;
                    mt.Type = SystemConfig.TerminalInfo.GetTerminal(Convert.ToInt32(strTID)).Type;
                    MapTerminals.Add(mt);

                    txtCode.Enabled = false;
                }
                catch (Exception ex)
                {
                    MessageBoxEx.Show(ex.Message);
                    return;
                }
            }
            // Force the form to be redrawn with the image.
            //this.Invalidate();

        }

        void map_onUpdate(JOB type, int tid)
        {
            if (type == JOB.PROC_DELETE)
            {
                MapTerminals.Remove(tid);
                pnlDrawing.Controls.RemoveByKey(tid.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'));

                Terminal t = SystemConfig.TerminalInfo.GetTerminal(tid);
                AvailableTerminals.Add(t);
                ListViewItem lvi = new ListViewItem(t.ID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'));
                lvi.Name = t.ID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0');
                lvi.SubItems.Add(t.Name);
                lsvRegData.Items.Add(lvi);
            }
        }

        void map_onMoving(int tid, int x, int y)
        {
            MapTerminal mt = MapTerminals.GetMapTerminal(tid);
            mt.PosX = x;
            mt.PosY = y;
            MapTerminals.Update(mt);
        }

        private Image picture;
        private Point pictureLocation;
        private void pnlDrawing_DragOver(object sender, DragEventArgs e)
        {
            this.pictureLocation = this.PointToClient(new Point(e.X - pnlDrawing.Location.X, e.Y - pnlDrawing.Location.Y));
            pnlDrawing.Refresh();
        }

        private void pnlDrawing_DragLeave(object sender, EventArgs e)
        {
            this.picture = null;
            pnlDrawing.Refresh();
        }

        private void pnlDrawing_Paint(object sender, PaintEventArgs e)
        {
            if (this.picture != null && this.pictureLocation != Point.Empty)
            {
                e.Graphics.DrawImage(this.picture, this.pictureLocation);
            }

        }



    }
}
