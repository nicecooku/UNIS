using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Drawing.Drawing2D;
using unis.datamodel;
using unis.common;
using unis.socket;
using unis.socket.client;
using System.Runtime.InteropServices;
using unis.common.converter;

namespace unis.presentation.view.map
{
    public partial class ucMapTerminal : UserControl
    {
        public delegate void ControlMoveDelegate(int tid, int x, int y);
        public event ControlMoveDelegate onMoving;

        public delegate void UpdateDelegate(JOB type, int tid);
        public event UpdateDelegate onUpdate;


        private bool mousing_left = false;
        private int startX_left;
        private int startY_left;

        private int m_nTID;
        private string m_strName;
        public int TID { get { return m_nTID; } }
        //public string Name { get { return m_strName; } }

        public bool IsActice = false;

        public ucMapTerminal(int tid, string name)
        {
            InitializeComponent();

            m_nTID = tid;
            m_strName = name;

            SetText();

            SetImage(tid);

            this.toolTip1.SetToolTip(this, string.Format("{0} - {1}", tid, name));
            this.toolTip1.SetToolTip(picIcon, string.Format("{0} - {1}", tid, name));
            this.toolTip1.SetToolTip(txtText, string.Format("{0} - {1}", tid, name));


            txtText.Font = new Font(SystemConfig.RemoteConfig.General.FontName,
                    txtText.Font.Size, FontStyle.Regular);
        }

        public bool ShowContextMenu
        {
            get { return ContextMenuStrip == null ? false : true; }
            set
            {
                if (value == true)
                {
                    ContextMenuStrip = contextMenuStrip1;
                }
                else
                {
                    ContextMenuStrip = null;
                }
            }
        }

        private void SetText()
        {
            if (SystemConfig.RemoteConfig.General.MapDisplayName)
            {
                txtText.Text = m_strName;
                using (Graphics g = txtText.CreateGraphics())
                {
                    SizeF stringSize = g.MeasureString(txtText.Text, txtText.Font);
                    if (this.Width < (stringSize.Width * txtText.Text.Length))
                    {
                        int nFloor = (int)stringSize.Width / this.Width;
                        this.Height += txtText.Size.Height * nFloor;
                        txtText.Size = new Size(txtText.Size.Width, txtText.Size.Height * (nFloor + 1));
                    }
                }
            }
            else
            {
                txtText.Text = m_nTID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0');
            }

            ctmControl.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DOOR_CONTROL);
            ctmSize.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SIZE);
            ctmOpen.Text = MultiLanguage.GetText(MultiLanUnique.TDM_OPEN_DOOR);
            ctmUnlock.Text = MultiLanguage.GetText(MultiLanUnique.TDM_DOOR_UNLOCK);
            ctmLock.Text = MultiLanguage.GetText(MultiLanUnique.TDM_DOOR_LOCK);
            ctmLiveVideo.Text = MultiLanguage.GetText(MultiLanUnique.TDS_LIVE_VIDEO);

            ctmControlACU1.Text = string.Format("{0} {1}", MultiLanguage.GetText(MultiLanUnique.TDS_DOOR), 1);
            ctmOpen_ACU1.Text = MultiLanguage.GetText(MultiLanUnique.TDM_OPEN_DOOR);
            ctmUnlock_ACU1.Text = MultiLanguage.GetText(MultiLanUnique.TDM_DOOR_UNLOCK);
            ctmLock_ACU1.Text = MultiLanguage.GetText(MultiLanUnique.TDM_DOOR_LOCK);
            ctmControlACU2.Text = string.Format("{0} {1}", MultiLanguage.GetText(MultiLanUnique.TDS_DOOR), 2);
            ctmOpen_ACU2.Text = MultiLanguage.GetText(MultiLanUnique.TDM_OPEN_DOOR);
            ctmUnlock_ACU2.Text = MultiLanguage.GetText(MultiLanUnique.TDM_DOOR_UNLOCK);
            ctmLock_ACU2.Text = MultiLanguage.GetText(MultiLanUnique.TDM_DOOR_LOCK);
            ctmControlACU3.Text = string.Format("{0} {1}", MultiLanguage.GetText(MultiLanUnique.TDS_DOOR), 3);
            ctmOpen_ACU3.Text = MultiLanguage.GetText(MultiLanUnique.TDM_OPEN_DOOR);
            ctmUnlock_ACU3.Text = MultiLanguage.GetText(MultiLanUnique.TDM_DOOR_UNLOCK);
            ctmLock_ACU3.Text = MultiLanguage.GetText(MultiLanUnique.TDM_DOOR_LOCK);
            ctmControlACU4.Text = string.Format("{0} {1}", MultiLanguage.GetText(MultiLanUnique.TDS_DOOR), 4);
            ctmOpen_ACU4.Text = MultiLanguage.GetText(MultiLanUnique.TDM_OPEN_DOOR);
            ctmUnlock_ACU4.Text = MultiLanguage.GetText(MultiLanUnique.TDM_DOOR_UNLOCK);
            ctmLock_ACU4.Text = MultiLanguage.GetText(MultiLanUnique.TDM_DOOR_LOCK);

        }

        private void SetImage(int tid)
        {
            Terminal t = SystemConfig.TerminalInfo.GetTerminal(tid);

            Bitmap newImage = new Bitmap(this.Size.Width, this.Size.Height > txtText.Size.Height ? this.Size.Height - txtText.Size.Height : this.Size.Height);
            using (Graphics gr = Graphics.FromImage(newImage))
            {
                gr.SmoothingMode = SmoothingMode.HighQuality;
                gr.InterpolationMode = InterpolationMode.HighQualityBicubic;
                gr.PixelOffsetMode = PixelOffsetMode.HighQuality;
                //gr.DrawImage(nimg, new Rectangle(0, 0, 320, 240));

                if (t.FnWork == 1)
                    gr.DrawImage(unis.presentation.Properties.Resources.Item_work, new Rectangle(0, 0, this.Size.Width, this.Size.Height > txtText.Size.Height ? this.Size.Height - txtText.Size.Height : this.Size.Height));
                else if (t.FnMeal == 1)
                    gr.DrawImage(unis.presentation.Properties.Resources.item_meal, new Rectangle(0, 0, this.Size.Width, this.Size.Height > txtText.Size.Height ? this.Size.Height - txtText.Size.Height : this.Size.Height));
                else if (t.FnSchool == 1)
                    gr.DrawImage(unis.presentation.Properties.Resources.Item_school, new Rectangle(0, 0, this.Size.Width, this.Size.Height > txtText.Size.Height ? this.Size.Height - txtText.Size.Height : this.Size.Height));
                else
                    gr.DrawImage(unis.presentation.Properties.Resources.item_access, new Rectangle(0, 0, this.Size.Width, this.Size.Height > txtText.Size.Height ? this.Size.Height - txtText.Size.Height : this.Size.Height));

            }
            this.BackgroundImage = newImage;
            
            if(t.Type == (byte)TerminalType.MCP040) // RQA ISSUE ID: Unis_0619
            {
                ctmControl.Visible = false;
                ctmControlACU1.Visible = true;
                ctmControlACU2.Visible = true;
                ctmControlACU3.Visible = true;
                ctmControlACU4.Visible = true;
            }
            else 
            {
                ctmControl.Visible = true;
                ctmControlACU1.Visible = false;
                ctmControlACU2.Visible = false;
                ctmControlACU3.Visible = false;
                ctmControlACU4.Visible = false;
            }

            if (ShowContextMenu && t.DVRID > 0) // 설정화면이 아니고 DVR을 사용하는 단말기라면
            {
                picVideo.Visible = true;
                ctmLiveVideo.Visible = true;
            }
            else
            {
                picVideo.Visible = false;
                ctmLiveVideo.Visible = false;
            }
        }

        public void UpdateTerminalStatus(uint state)
        {
            Terminal_status_2 ts2 = new Terminal_status_2();
            ts2.nTS = state;
            Terminal_state ts = ts2.GetTerminalStatus();
            UpdateTerminalStatus(ts);
        }



        public void UpdateTerminalStatus(Terminal_state ts)
        {
            int imgIndex = 0;

            if (ts.conn == 0) // 단절
            {
                imgIndex = (int)TerminalStatusIcon.Disconnect;
            }
            else if (ts.fire == 1) // 화재
            {
                imgIndex = (int)TerminalStatusIcon.Fire;
            }
            else if (ts.panic == 1) // 패닉
            {
                imgIndex = (int)TerminalStatusIcon.Panic;
            }
            else if (ts.crisis == 1) // 비상
            {
                imgIndex = (int)TerminalStatusIcon.Crisis;
            }
            else if (ts.door == 3) // 침입
            {
                if (SystemConfig.RemoteConfig.AlarmPopup.DoorPick) //알람처리
                {
                    imgIndex = (int)TerminalStatusIcon.DoorPick;
                }
                else // 알람 미처리 ==> 단순 문열림
                {
                    imgIndex = (int)TerminalStatusIcon.Open;
                }
            }
            else if (ts.cover == 1 && SystemConfig.RemoteConfig.AlarmPopup.CoverOpen) // 커버열림
            {
                imgIndex = (int)TerminalStatusIcon.Cover;
            }
            else if (ts.door == 4) // 방치
            {
                if (SystemConfig.RemoteConfig.AlarmPopup.NotClose) //알람처리
                {
                    imgIndex = (int)TerminalStatusIcon.NotClose;
                }
                else // 알람 미처리 ==> 단순 문열림
                {
                    imgIndex = (int)TerminalStatusIcon.Open;
                }
            }
            else if (ts.dlock == 1 && SystemConfig.RemoteConfig.AlarmPopup.LockError) // 락 고장
            {
                imgIndex = (int)TerminalStatusIcon.LockError;
            }
            else if (ts.tlock == 1) // 단말 잠김
            {
                imgIndex = (int)TerminalStatusIcon.TLock;
            }
            else if (ts.tlock == 2) // 단말 폐쇄
            {
                imgIndex = (int)TerminalStatusIcon.Shutdown;
            }
            else if (ts.extnal1 == 1) // 외부 접점 1
            {
                imgIndex = (int)TerminalStatusIcon.Check;
            }
            else if (ts.extnal2 == 1) // 외부 접점 2
            {
                imgIndex = (int)TerminalStatusIcon.Check;
            }
            else if (ts.extnal3 == 1) // 외부 접점 3
            {
                imgIndex = (int)TerminalStatusIcon.Check;
            }
            else if (ts.extnal4 == 1) // 외부 접점 4
            {
                imgIndex = (int)TerminalStatusIcon.Check;
            }
            else if (ts.door == 1) // 열림
            {
                imgIndex = (int)TerminalStatusIcon.Open;
            }
            else if (ts.door == 0) // 닫힘 시정/해정 표시
            {
                if (ts.dopt == 0)
                {
                    imgIndex = (int)TerminalStatusIcon.Close;
                }
                else
                {
                    imgIndex = (int)TerminalStatusIcon.Unlock;
                }
            }
            else if (ts.door == 2) // 미체크시 ==> 해정시 표시, 시정시는 연결
            {
                if (ts.dopt == 0)
                {
                    imgIndex = (int)TerminalStatusIcon.Connect;
                }
                else
                {
                    imgIndex = (int)TerminalStatusIcon.Unlock;
                }
            }
            else // 연결
            {
                imgIndex = (int)TerminalStatusIcon.Connect;
            }

            this.SafeInvoke(l => picIcon.Image = imageList1.Images[imgIndex]);
        }

        public void UpdateSize(int nSize)
        {
            if (nSize <= 0)
                nSize = 50;
            this.Size = new Size(nSize, nSize);
            txtText.Size = new Size(nSize, nSize / 3); //50,13
            float fSize = nSize / 5;
            txtText.Font = new System.Drawing.Font(this.Font.Name, fSize, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));

            SetText();
            SetImage(m_nTID);

            //if (nSize <= 20)
            //{
            //    picIcon.Size = new Size(nSize / 2, nSize / 2);
            //    picVideo.Size = new Size(nSize / 2, nSize / 2);
            //}
            //else
            //{
            //    picIcon.Size = new Size(20, 20);
            //    picVideo.Size = new Size(20, 20);
            //}

            //picIcon.Size = new Size(nSize / 5, nSize / 5);            //아이콘이 작아 RQA 에서 잘못 표시한것으로 오해함
            //picVideo.Size = new Size(nSize / 5, nSize / 5);
            picIcon.Size = new Size(nSize / 2, nSize / 2);          
            picVideo.Size = new Size(nSize / 2, nSize / 2);
            picIcon.Location = new Point(3, 3);
            picVideo.Location = new Point(3, 6 + picVideo.Height);
        }

        private void ucMapTerminal_MouseDown(object sender, MouseEventArgs e)
        {
            mousing_left = true;
            startX_left = e.X;
            startY_left = e.Y;

        }

        private void ucMapTerminal_MouseMove(object sender, MouseEventArgs e)
        {
            if (mousing_left)
            {
                int changeX = e.X - startX_left;
                int changeY = e.Y - startY_left;

                this.Location = new Point(this.Location.X + changeX, this.Location.Y + changeY);
                //if (this.Location.X < 0 || this.Location.Y < 0)
                //{
                this.Left = this.Left < 0 ? 0 : this.Left;
                this.Top = this.Top < 0 ? 0 : this.Top;
                //}
                //else if (this.Parent.Size.Width < this.Location.X + this.Width || this.Parent.Size.Height < this.Location.Y + this.Height)
                //{
                this.Left = this.Parent.Size.Width < this.Left + this.Width ? this.Parent.Size.Width - this.Width : this.Left;
                this.Top = this.Parent.Size.Height < this.Top + this.Height ? this.Parent.Size.Height - this.Height : this.Top;
                //}

                if (onMoving != null)
                    onMoving(m_nTID, this.Location.X, this.Location.Y);
                this.Refresh();
            }
        }

        private void ucMapTerminal_MouseUp(object sender, MouseEventArgs e)
        {
            mousing_left = false;

        }

        private void ucMapTerminal_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                if (onUpdate != null)
                    onUpdate(JOB.PROC_DELETE, m_nTID);
            }
        }

        private void ucMapTerminal_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                if (onUpdate != null)
                    onUpdate(JOB.CLASS_CONTROL, TID);
            }
            else
                this.Focus();
        }

        private void ucMapTerminal_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            InfoTerminalMap infoTMap = new InfoTerminalMap(TID);
            infoTMap.ShowDialog();
        }

        private void ucMapTerminal_Paint(object sender, PaintEventArgs e)
        {
            if (IsActice)
            {
                Pen pen = new Pen(Color.Red, 2);
                e.Graphics.DrawRectangle(pen, 0, 0, this.Size.Width, this.Size.Height);
            }
        }

        private void ctmTSize_20_Click(object sender, EventArgs e)
        {
            UpdateTerminalSize(20);

        }

        private void ctmTSize_40_Click(object sender, EventArgs e)
        {
            UpdateTerminalSize(40);
        }

        private void ctmTSize_50_Click(object sender, EventArgs e)
        {
            UpdateTerminalSize(50);
        }

        private void ctmTSize_60_Click(object sender, EventArgs e)
        {
            UpdateTerminalSize(60);
        }

        private void ctmTSize_80_Click(object sender, EventArgs e)
        {
            UpdateTerminalSize(80);
        }

        private void ctmTSize_100_Click(object sender, EventArgs e)
        {
            UpdateTerminalSize(100);
        }

        private void UpdateTerminalSize(int size)
        {
            //byte[] d_len = new byte[4];
            string strQ = string.Format(" Where L_TID ={0}", TID);
            byte retVal = SocketManager.UDBClient.dbRecordUpdate("iMapTerminal", 1, strQ,
                "L_Size", UDBClient.DefColType.COL_LONG, size, 4);
            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                MapTerminal mt = SystemConfig.MapTerminals.GetMapTerminal(TID);
                mt.Size = size;
                SystemConfig.MapTerminals.Update(mt);
                UpdateSize(size);
            }
        }

        private void ctmUnlock_Click(object sender, EventArgs e)
        {
            SocketFunction sockFunction = new SocketFunction();
            sockFunction.SendDoorOpenCommand(TID, SystemConfig.LogonInfo.uid, 1);

        }

        private void ctmOpen_Click(object sender, EventArgs e)
        {
            SocketFunction sockFunction = new SocketFunction();
            sockFunction.SendDoorOpenCommand(TID, SystemConfig.LogonInfo.uid, 0);

        }

        private void ctmLock_Click(object sender, EventArgs e)
        {
            SocketFunction sockFunction = new SocketFunction();
            sockFunction.SendDoorOpenCommand(TID, SystemConfig.LogonInfo.uid, 2);

        }

        private void ctmLiveVideo_Click(object sender, EventArgs e)
        {
            ExcuteDVRPlayer(m_nTID);
        }

        private void ctmACU_Open1_Click(object sender, EventArgs e)
        {
            SocketFunction sockFunction = new SocketFunction();
            sockFunction.SendDoorOpenCommand(TID, SystemConfig.LogonInfo.uid, 0, 1);
        }

        private void ctmACU_Open2_Click(object sender, EventArgs e)
        {
            SocketFunction sockFunction = new SocketFunction();
            sockFunction.SendDoorOpenCommand(TID, SystemConfig.LogonInfo.uid, 0, 2);
        }

        private void ctmACU_Open3_Click(object sender, EventArgs e)
        {
            SocketFunction sockFunction = new SocketFunction();
            sockFunction.SendDoorOpenCommand(TID, SystemConfig.LogonInfo.uid, 0, 3);
        }

        private void ctmACU_Open4_Click(object sender, EventArgs e)
        {
            SocketFunction sockFunction = new SocketFunction();
            sockFunction.SendDoorOpenCommand(TID, SystemConfig.LogonInfo.uid, 0, 4);
        }

        private void ctmACU_Unlock1_Click(object sender, EventArgs e)
        {
            SocketFunction sockFunction = new SocketFunction();
            sockFunction.SendDoorOpenCommand(TID, SystemConfig.LogonInfo.uid, 1, 1);
        }

        private void ctmACU_Unlock2_Click(object sender, EventArgs e)
        {
            SocketFunction sockFunction = new SocketFunction();
            sockFunction.SendDoorOpenCommand(TID, SystemConfig.LogonInfo.uid, 1, 2);
        }

        private void ctmACU_Unlock3_Click(object sender, EventArgs e)
        {
            SocketFunction sockFunction = new SocketFunction();
            sockFunction.SendDoorOpenCommand(TID, SystemConfig.LogonInfo.uid, 1, 3);

        }

        private void ctmACU_Unlock4_Click(object sender, EventArgs e)
        {
            SocketFunction sockFunction = new SocketFunction();
            sockFunction.SendDoorOpenCommand(TID, SystemConfig.LogonInfo.uid, 1, 4);
        }

        private void ctmACU_Lock1_Click(object sender, EventArgs e)
        {
            SocketFunction sockFunction = new SocketFunction();
            sockFunction.SendDoorOpenCommand(TID, SystemConfig.LogonInfo.uid, 2, 1);

        }

        private void ctmACU_Lock2_Click(object sender, EventArgs e)
        {
            SocketFunction sockFunction = new SocketFunction();
            sockFunction.SendDoorOpenCommand(TID, SystemConfig.LogonInfo.uid, 2, 2);

        }

        private void ctmACU_Lock3_Click(object sender, EventArgs e)
        {
            SocketFunction sockFunction = new SocketFunction();
            sockFunction.SendDoorOpenCommand(TID, SystemConfig.LogonInfo.uid, 2, 3);

        }

        private void ctmACU_Lock4_Click(object sender, EventArgs e)
        {
            SocketFunction sockFunction = new SocketFunction();
            sockFunction.SendDoorOpenCommand(TID, SystemConfig.LogonInfo.uid, 2, 4);

        }

        private void ExcuteDVRPlayer(int tid)
        {
            int hWnd = (int)WinAPI.FindWindow(null, string.Format("LivePlayer"));

            if (hWnd <= 0)
            {
                System.Diagnostics.ProcessStartInfo run = new System.Diagnostics.ProcessStartInfo();
                run.FileName = string.Format("{0}\\LivePlayer.exe", Global.StartupPath);
                System.Diagnostics.Process.Start(run);
            }

            int nRetryCount = 0;
            while (nRetryCount < 10)
            {
                hWnd = (int)WinAPI.FindWindow(null, string.Format("LivePlayer"));
                if (hWnd > 0)
                {
                    break;
                }
                else
                {
                    nRetryCount++;
                    System.Threading.Thread.Sleep(500);
                }
            }

            if (hWnd > 0)
            {
                Terminal_DvrInfo pTerminalDVRInfo = SystemConfig.m_mapTerminalDVRInfo[tid];
                if (pTerminalDVRInfo != null && SystemConfig.m_mapDVRInfo.ContainsKey(pTerminalDVRInfo.dvrID))
                {
                    DvrInfo pDVRInfo = SystemConfig.m_mapDVRInfo[pTerminalDVRInfo.dvrID];

                    DVRConfig dvrConfig = new DVRConfig();
                    Common.memcpy(dvrConfig.ip, 0, Common.GetBytes(pDVRInfo.dvrIP), 0, Common.GetLength(pDVRInfo.dvrIP));
                    dvrConfig.port = pDVRInfo.dvrPort;
                    Common.memcpy(dvrConfig.id, 0, Common.GetBytes(pDVRInfo.dvrLoginID), 0, Common.GetLength(pDVRInfo.dvrLoginID));
                    Common.memcpy(dvrConfig.pwd, 0, Common.GetBytes(pDVRInfo.dvrLoginPW), 0, Common.GetLength(pDVRInfo.dvrLoginPW));

                    dvrConfig.port = pDVRInfo.dvrPort;

                    //DateTime eventTime = new DateTime(year, month, day, hour, minute, second);
                    //eventTime.AddSeconds(-pDVRInfo.prevTime);
                    //dvrConfig.ti.year = (ushort)eventTime.Year;
                    //dvrConfig.ti.mon = (byte)eventTime.Month;
                    //dvrConfig.ti.day = (byte)eventTime.Day;
                    //dvrConfig.ti.hour = (byte)eventTime.Hour;
                    //dvrConfig.ti.min = (byte)eventTime.Minute;
                    //dvrConfig.ti.sec = (byte)eventTime.Second;

                    dvrConfig.channel[0] = pTerminalDVRInfo.chnl[0];
                    dvrConfig.channel[1] = pTerminalDVRInfo.chnl[1];


                    //COPYDATASTRUCT_DVR copyData = new COPYDATASTRUCT_DVR();
                    //copyData.dwData = (IntPtr)(0x0400 + 105);
                    //copyData.cbData = Marshal.SizeOf(dvrConfig);
                    //copyData.lpData =Marshal. DataManager.StructToByte(dvrConfig);
                    //IntPtr copyDataBuff = IntPtrAlloc(copyData);   
                    //WinAPI.SendMessage((IntPtr)hWnd, WinAPI.WM_COPYDATA, IntPtr.Zero, copyDataBuff);




                    COPYDATASTRUCT_DVR copyData = new COPYDATASTRUCT_DVR();
                    copyData.dwData = (IntPtr)(0x0400 + 105);
                    copyData.cbData = Marshal.SizeOf(dvrConfig);
                    byte[] dvrConfigArr = DataManager.StructToByte(dvrConfig);
                    IntPtr unmanagedPointer = Marshal.AllocHGlobal(dvrConfigArr.Length);
                    Marshal.Copy(dvrConfigArr, 0, unmanagedPointer, dvrConfigArr.Length);
                    copyData.lpData = unmanagedPointer;
                    IntPtr copyDataBuff = IntPtrAlloc(copyData);
                    //IntPtr copyDataBuff = Marshal.AllocHGlobal(Marshal.SizeOf(copyData));
                    //Marshal.StructureToPtr(copyData, copyDataBuff, true);

                    WinAPI.SendMessage((IntPtr)hWnd, WinAPI.WM_COPYDATA, IntPtr.Zero, copyDataBuff);

                    Marshal.FreeCoTaskMem(copyData.lpData);
                    Marshal.FreeCoTaskMem(copyDataBuff);

                }
            }
            else
            {
                MessageBoxEx.Show("Not Found LivePlayer");
            }
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct COPYDATASTRUCT_DVR
        {
            public IntPtr dwData;
            public int cbData;
            //public byte[] lpData;
            public IntPtr lpData;

        }

        public static IntPtr IntPtrAlloc<T>(T param)
        {
            IntPtr retval = Marshal.AllocHGlobal(Marshal.SizeOf(param));
            Marshal.StructureToPtr(param, retval, false);
            return (retval);
        }
    }
}
