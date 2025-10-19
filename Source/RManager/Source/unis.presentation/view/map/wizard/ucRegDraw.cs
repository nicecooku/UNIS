using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using unis.datamodel;
using unis.common;

namespace unis.presentation.view.map
{
    public partial class ucRegDraw : UserControl, IBasicStyle
    {
        public MapImages m_mapImages;

        public ucRegDraw()
        {
            InitializeComponent();
        }

        #region IBasicStyle 멤버

        public void InitControlText()
        {
            col_code.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CODE);
            col_name.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);
            col_fileName.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FILENAME);
        }

        public void InitFont(Font font)
        {
        }

        public void InitData()
        {
            lsvRegData.Items.Clear();
            pnlDrawing.Controls.Clear();
            foreach (MapImage mapImg in m_mapImages.GetMapImages())
            {
                if (mapImg.Code == Global.NONE_DEFINED)
                {
                    pnlDrawing.BackgroundImage = mapImg.FileImage;
                    continue;
                }
                if (mapImg.PosX != -1 && mapImg.PosY != -1)
                {
                    if (mapImg.PosX > 640)
                        mapImg.PosX = 600;
                    if (mapImg.PosY > 480)
                        mapImg.PosY = 400;
                    ucMapZone map = new ucMapZone(mapImg.Code, mapImg.Name);
                    map.Location = new Point(mapImg.PosX, mapImg.PosY);
                    map.onUpdate += new ucMapZone.UpdateDelegate(map_onUpdate);
                    map.onMoving += new ucMapZone.ControlMoveDelegate(map_onMoving);
                    Control ctrl = (Control)map;
                    ctrl.Name = mapImg.Code;
                    pnlDrawing.Controls.Add(ctrl);
                }
                else
                {
                    ListViewItem lvi = new ListViewItem(mapImg.Code);
                    lvi.Name = mapImg.Code;
                    lvi.SubItems.Add(mapImg.Name);
                    lsvRegData.Items.Add(lvi);
                }
            }
        }

        public void Destroy()
        {
        }

        #endregion

        private void lsvRegData_ItemDrag(object sender, ItemDragEventArgs e)
        {
            lsvRegData.DoDragDrop(lsvRegData.SelectedItems, DragDropEffects.Move);

        }

        private void pnlDrawing_DragDrop(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(typeof(ListView.SelectedListViewItemCollection)))
            {
                try
                {
                    // Create an Image and assign it to the picture variable.
                    this.picture = null;

                    // Set the picture location equal to the drop point.
                    //this.pictureLocation = this.PointToClient(new Point(e.X, e.Y));

                    pnlDrawing.Invalidate();

                    ListView.SelectedListViewItemCollection lsv = e.Data.GetData(typeof(ListView.SelectedListViewItemCollection)) as ListView.SelectedListViewItemCollection;
                    string strCode = lsv[0].SubItems[0].Text;
                    string strName = lsv[0].SubItems[1].Text;

                    lsvRegData.Items.RemoveByKey(strCode);

                    ucMapZone map = new ucMapZone(strCode, strName);
                    map.Location = this.PointToClient(new Point(e.X - pnlDrawing.Location.X, e.Y - pnlDrawing.Location.Y));
                    map.onUpdate += new ucMapZone.UpdateDelegate(map_onUpdate);
                    map.onMoving += new ucMapZone.ControlMoveDelegate(map_onMoving);
                    Control ctrl = (Control)map;
                    ctrl.Name = strCode;
                    ctrl.BringToFront();
                    pnlDrawing.Controls.Add(ctrl);

                    MapImage mapCtrl = m_mapImages.GetMapImage(strCode);
                    mapCtrl.PosX = map.Location.X;
                    mapCtrl.PosY = map.Location.Y;
                    m_mapImages.Update(mapCtrl);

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

        void map_onUpdate(JOB type, string code)
        {
            if (type == JOB.PROC_DELETE)
            {
                MapImage mi = m_mapImages.GetMapImage(code);
                mi.PosX = -1;
                mi.PosY = -1;
                m_mapImages.Update(mi);

                ListViewItem lvi = new ListViewItem(mi.Code);
                lvi.Name = mi.Code;
                lvi.SubItems.Add(mi.Name);
                lsvRegData.Items.Add(lvi);

                pnlDrawing.Controls.RemoveByKey(code);

            }
        }

        void map_onMoving(string code, int x, int y)
        {
            if (pnlDrawing.Width < x + 50 || pnlDrawing.Height < y + 50)
                return;

            MapImage mi = m_mapImages.GetMapImage(code);
            mi.PosX = x;
            mi.PosY = y;
            m_mapImages.Update(mi);            
        }

        private void pnlDrawing_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(typeof(ListView.SelectedListViewItemCollection)))
            {
                e.Effect = DragDropEffects.Move;
                this.picture = unis.presentation.Properties.Resources.mapZone;

            }
            else
            {
                this.picture = null;
            }
        }

        private void pnlDrawing_DragLeave(object sender, EventArgs e)
        {
            this.picture = null;
        }

        private Image picture;
        private Point pictureLocation;
        private void pnlDrawing_DragOver(object sender, DragEventArgs e)
        {
            this.pictureLocation = this.PointToClient(new Point(e.X - pnlDrawing.Location.X, e.Y - pnlDrawing.Location.Y));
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
