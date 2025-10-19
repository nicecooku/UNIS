using DirectShowLib;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using unis.common;
using unis.datamodel;

namespace unis.presentation.view.employee
{
    public partial class WebCamOptionFm : BasicStyleFm
    {
        [DllImport(@"oleaut32.dll")]
        public static extern int OleCreatePropertyFrame(
            IntPtr hwndOwner,
            int x,
            int y,
            [MarshalAs(UnmanagedType.LPWStr)] string lpszCaption,
            int cObjects,
            [MarshalAs(UnmanagedType.Interface, ArraySubType = UnmanagedType.IUnknown)] 
			ref object ppUnk,
            int cPages,
            IntPtr lpPageClsID,
            int lcid,
            int dwReserved,
            IntPtr lpvReserved);

        IBaseFilter theDevice = null;
        IBaseFilter AudDevice = null;
        IBaseFilter theCompressor = null;

        IGraphBuilder pGraphBuilder = null;
        IMediaControl pMediaControl = null;
        ICaptureGraphBuilder2 pCaptureGraphBuilder2 = null;
        IVideoWindow pVideoWindow = null;

        IBaseFilter pVideoRenderer = null;
        IBaseFilter pSampleGrabberFilter = null;
        ISampleGrabber pSampleGrabber = null;
        int Video_Width, Video_Height;

        public Image CaptureImage;
        public byte[] ImageBuffer;

        public WebCamOptionFm()
        {
            InitializeComponent();

            //설치된 카메라 장치 읽어 오기
            foreach (DsDevice ds in DsDevice.GetDevicesOfCat(FilterCategory.VideoInputDevice))
            {
                cbbDevice.Items.Add(ds.Name);
            }

            //설치된 비디오 압축 코덱 읽어 오기
            foreach (DsDevice ds in DsDevice.GetDevicesOfCat(FilterCategory.VideoCompressorCategory))
            {
                cbbCompressor.Items.Add(ds.Name);
            }

            //설치된 사운드 카드 장치 읽어 오기
            foreach (DsDevice ds in DsDevice.GetDevicesOfCat(FilterCategory.AudioInputDevice))
            {
                cbbAudDevice.Items.Add(ds.Name);
            }
            //첫번째 아이템 콤보박스에 출력
            if (cbbDevice.Items.Count > 0)
            {
                cbbDevice.SelectedIndex = 0;
            }

            //첫번째 아이템 콤보박스에 출력
            if (cbbCompressor.Items.Count > 0)
            {
                cbbCompressor.SelectedIndex = 0;
            }
            //첫번째 아이템 콤보박스에 출력
            if (cbbAudDevice.Items.Count > 0)
            {
                cbbAudDevice.SelectedIndex = 0;
            }
        }

        private void WebCamOptionFm_Load(object sender, EventArgs e)
        {
            StartWebCam();
        }

        private void StartWebCam()
        {
            if (pGraphBuilder != null)
            {
                CloseInterface();
            }

            // 셋업그래프 설정
            SetupGraph(string.Empty);

            //웹캠 시작 하기
            pMediaControl.Run();
        }

        public override void InitControlText()
        {
            base.InitControlText();

            lblDevice.Text = MultiLanguage.GetText(MultiLanUnique.TDS_VIDEODEVICE);
            lblCompressor.Text = MultiLanguage.GetText(MultiLanUnique.TDS_COMPRESSIONCODEC);
            lblAudDevice.Text = MultiLanguage.GetText(MultiLanUnique.TDS_AUDIODEVICE);

            btnDeviceOption.Text = MultiLanguage.GetText(MultiLanUnique.TDS_OPTION);
            btnCompreOption.Text = MultiLanguage.GetText(MultiLanUnique.TDS_OPTION);
            btnAudiOption.Text = MultiLanguage.GetText(MultiLanUnique.TDS_OPTION);

            btnCapture.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CAPTURE);
            btnCancel.Text = MultiLanguage.GetText(MultiLanUnique.TDS_Cancel);

        }

        public override void InitFont()
        {
            base.InitFont();
        }

        public void InitData()
        {
            string devicepath;
            // 선택된 video 입력 장치로 필터 생성
            if (DsDevice.GetDevicesOfCat(FilterCategory.VideoInputDevice) != null)
            {
                devicepath = DsDevice.GetDevicesOfCat(FilterCategory.VideoInputDevice)[0].Name;
                theDevice = CreateFilter(FilterCategory.VideoInputDevice, devicepath);
            }
            //선택된 video 압축코덱 필터 생성
            if (DsDevice.GetDevicesOfCat(FilterCategory.VideoCompressorCategory) != null)
            {
                devicepath = DsDevice.GetDevicesOfCat(FilterCategory.VideoCompressorCategory)[0].Name;
                theCompressor = CreateFilter(FilterCategory.VideoCompressorCategory, devicepath);
            }
            //선택된 오디오 입력장치로 필터 생성
            if (DsDevice.GetDevicesOfCat(FilterCategory.AudioInputDevice) != null)
            {
                devicepath = DsDevice.GetDevicesOfCat(FilterCategory.AudioInputDevice)[0].Name;
                AudDevice = CreateFilter(FilterCategory.AudioInputDevice, devicepath);
            }
        }

        private void btnDeviceOption_Click(object sender, EventArgs e)
        {
            //영상입력장치 옵션설정
            DisplayPropertyPage(theDevice);
        }

        private void btnCompreOption_Click(object sender, EventArgs e)
        {
            //압축코덱옵션설정
            DisplayPropertyPage(theCompressor);
        }

        private void btnAudiOption_Click(object sender, EventArgs e)
        {
            //오디오 입력장치 옵션설정
            DisplayPropertyPage(AudDevice);
        }

        private void cbbDevice_SelectedIndexChanged(object sender, EventArgs e)
        {
            //COM objects 해제
            if (theDevice != null)
            {
                Marshal.ReleaseComObject(theDevice);
                theDevice = null;
            }
            // 선택된 video 입력 장치로 필터 생성
            string devicepath = cbbDevice.SelectedItem.ToString();
            theDevice = CreateFilter(FilterCategory.VideoInputDevice, devicepath);

            if (pMediaControl != null) StartWebCam();
        }

        private void cbbCompressor_SelectedIndexChanged(object sender, EventArgs e)
        {

            //COM objects 해제
            if (theCompressor != null)
            {
                Marshal.ReleaseComObject(theCompressor);
                theCompressor = null;
            }
            //선택된 video 압축코덱 필터 생성
            string devicepath = cbbCompressor.SelectedItem.ToString();
            theCompressor = CreateFilter(FilterCategory.VideoCompressorCategory, devicepath);

            if (pMediaControl != null) StartWebCam();
        }

        private void cbbAudDevice_SelectedIndexChanged(object sender, EventArgs e)
        {
            //COM 객체 해제
            if (AudDevice != null)
            {
                Marshal.ReleaseComObject(AudDevice);
                AudDevice = null;
            }
            //선택된 오디오 입력장치로 필터 생성
            string devicepath = cbbAudDevice.SelectedItem.ToString();
            AudDevice = CreateFilter(FilterCategory.AudioInputDevice, devicepath);

            if (pMediaControl != null) StartWebCam();
        }



        /// <summary>
        /// 장치별 환경설정을 실행시켜서 세팅
        /// </summary>
        /// <param name="dev">property page를 표시하기 위한 필터</param>
        private void DisplayPropertyPage(IBaseFilter dev)
        {
            //필터에 맞는 ISpecifyPropertyPages 구하기
            ISpecifyPropertyPages pProp = dev as ISpecifyPropertyPages;
            int hr = 0;

            if (pProp == null)
            {
                //필터에 ISpecifyPropertyPages가 없을 경우,대신에 IAMVfwCompressDialogs 표시를 시도
                IAMVfwCompressDialogs compressDialog = dev as IAMVfwCompressDialogs;
                if (compressDialog != null)
                {

                    hr = compressDialog.ShowDialog(VfwCompressDialogs.Config, IntPtr.Zero);
                    DsError.ThrowExceptionForHR(hr);
                }
                return;
            }

            //FilterInfo 구조체로부터 필터 이름 얻기
            FilterInfo filterInfo;
            hr = dev.QueryFilterInfo(out filterInfo);
            DsError.ThrowExceptionForHR(hr);

            //property bag에서 propertypages 얻기
            DsCAUUID caGUID;
            hr = pProp.GetPages(out caGUID);
            DsError.ThrowExceptionForHR(hr);

            // 출력핀에서 property pages 체크
            IPin pPin = DsFindPin.ByDirection(dev, PinDirection.Output, 0);
            ISpecifyPropertyPages pProp2 = pPin as ISpecifyPropertyPages;
            if (pProp2 != null)
            {
                DsCAUUID caGUID2;
                hr = pProp2.GetPages(out caGUID2);
                DsError.ThrowExceptionForHR(hr);

                if (caGUID2.cElems > 0)
                {
                    int soGuid = Marshal.SizeOf(typeof(Guid));

                    //GUIDs 저장을 위한 새로운 버퍼 생성
                    IntPtr p1 = Marshal.AllocCoTaskMem((caGUID.cElems + caGUID2.cElems) * soGuid);

                    // 필터로 부터 pages 복사
                    for (int x = 0; x < caGUID.cElems * soGuid; x++)
                    {
                        Marshal.WriteByte(p1, x, Marshal.ReadByte(caGUID.pElems, x));
                    }

                    // pages를 핀으로부터 추가
                    for (int x = 0; x < caGUID2.cElems * soGuid; x++)
                    {
                        Marshal.WriteByte(p1, x + (caGUID.cElems * soGuid), Marshal.ReadByte(caGUID2.pElems, x));
                    }

                    // 사용한 메모리 해제
                    Marshal.FreeCoTaskMem(caGUID.pElems);
                    Marshal.FreeCoTaskMem(caGUID2.pElems);

                    // Reset caGUID to include both
                    caGUID.pElems = p1;
                    caGUID.cElems += caGUID2.cElems;
                }
            }

            // OlePropertyFrame 생성후 출력
            object oDevice = (object)dev;
            hr = OleCreatePropertyFrame(this.Handle, 0, 0, filterInfo.achName, 1, ref oDevice, caGUID.cElems, caGUID.pElems, 0, 0, IntPtr.Zero);
            DsError.ThrowExceptionForHR(hr);

            // COM objects 해제
            Marshal.FreeCoTaskMem(caGUID.pElems);
            Marshal.ReleaseComObject(pProp);
            if (filterInfo.pGraph != null)
            {
                Marshal.ReleaseComObject(filterInfo.pGraph);
            }
        }

        /// <summary>
        /// 전달 받은 category 와 friendlyname으로 필터를 생성하여 리턴
        /// </summary>
        /// <param name="category">filter의 카테고리</param>
        /// <param name="friendlyname">필터의 Friendly name </param>
        /// <returns>장치를 위한 IBaseFilter</returns>
        private IBaseFilter CreateFilter(Guid category, string friendlyname)
        {
            object source = null;
            Guid iid = typeof(IBaseFilter).GUID;
            foreach (DsDevice device in DsDevice.GetDevicesOfCat(category))
            {
                if (device.Name.CompareTo(friendlyname) == 0)
                {
                    device.Mon.BindToObject(null, null, ref iid, out source);
                    break;
                }
            }

            return (IBaseFilter)source;
        }

        private void SetupGraph(string filename)
        {
            AMMediaType am_media_type = new AMMediaType();
            pSampleGrabber = (ISampleGrabber)new SampleGrabber();
            pSampleGrabberFilter = (IBaseFilter)pSampleGrabber;
            pVideoRenderer = (IBaseFilter)new VideoRenderer();

            pGraphBuilder = (IGraphBuilder)new FilterGraph();
            pMediaControl = (IMediaControl)pGraphBuilder;
            //pCaptureGraphBuilder2  를 생성합니다
            pCaptureGraphBuilder2 = (ICaptureGraphBuilder2)new CaptureGraphBuilder2();
            //캡쳐그래프를  pGraphBuilder에 붙여 줍니다
            pCaptureGraphBuilder2.SetFiltergraph(pGraphBuilder);
            //입력 소스를 pGraphBuilder에 붙입니다

            // SampleGrabber를 접속하는 포맷을 지정, 여기가 중요부분입니다.
            // 여기서 지정한 방법에 의해 SampleGrabber의 포맷을
            // 결정할 수 있습니다. 이 샘플과 같이 지정을 하면
            // 화면 출력 직전에 샘플을 얻어 올 수 있습니다.
            am_media_type.majorType = MediaType.Video;
            am_media_type.subType = MediaSubType.RGB24;
            am_media_type.formatType = FormatType.VideoInfo;
            pSampleGrabber.SetMediaType(am_media_type);

            pGraphBuilder.AddFilter(theDevice, "WebCam Source");

            // Graph에SampleGrabber Filter를 추가
            pGraphBuilder.AddFilter(pSampleGrabberFilter, "Sample Grabber");

            pGraphBuilder.AddFilter(pVideoRenderer, "Video Render");

            if (filename != string.Empty)
            {
                //압축코덱을 붙여준다
                pGraphBuilder.AddFilter(theCompressor, "Compressor filter");
                IBaseFilter mux;
                IFileSinkFilter sink;
                //출력할 파일이름 지정
                pCaptureGraphBuilder2.SetOutputFileName(MediaSubType.Avi, filename, out mux, out sink);
                pCaptureGraphBuilder2.RenderStream(PinCategory.Capture, MediaType.Video, theDevice, theCompressor, mux);
                Marshal.ReleaseComObject(mux);
                Marshal.ReleaseComObject(sink);
            }

            pCaptureGraphBuilder2.RenderStream(PinCategory.Preview, MediaType.Video, theDevice,
                                                           pSampleGrabberFilter, pVideoRenderer);

            initWinDow(panel1);

            // 이 처리는 Graph가 구성된 후에 실행하여야 합니다.
            pSampleGrabber.GetConnectedMediaType(am_media_type);

            VideoInfoHeader pVideoInfoHeader = (VideoInfoHeader)Marshal.PtrToStructure(
                                                am_media_type.formatPtr, typeof(VideoInfoHeader));

            
            // 영상의 폭과 높이를 표시
            // 샘플을 알기 쉽게 하기 위해서 표시하고 있을 뿐 반드시 필요한것은 아닙니다.
            if (pVideoInfoHeader != null)
            {
                String str = string.Format("size = {0} x {1}", pVideoInfoHeader.BmiHeader.Width,
                                                                  pVideoInfoHeader.BmiHeader.Height);
                Video_Width = pVideoInfoHeader.BmiHeader.Width;
                Video_Height = pVideoInfoHeader.BmiHeader.Height;
            }
            // 데이터사이즈를 표시 이것도 설명을 위해서 표시하고 있습니다.
            //str += string.Format(" sample size = {0}", am_media_type.sampleSize);
            //textBox1.Text = str;

            DsUtils.FreeAMMediaType(am_media_type);


            // SetBufferSamples을 실행하지 않으면 버퍼로부터 데이터를 얻을 수 없습니다.
            // 불필요하게 부하를 주고 싶지 않은 경우에는 false로 해 두고 데이터를 얻고 싶을때 true로 바꿀수 있습니다
            pSampleGrabber.SetBufferSamples(true);


        }

        private void initWinDow(Control winPanel)
        {
            pVideoWindow = (IVideoWindow)pGraphBuilder;
            //판넬에서 재생하기
            pVideoWindow.put_Owner(winPanel.Handle);
            pVideoWindow.put_WindowStyle(WindowStyle.Child | WindowStyle.ClipSiblings);

            Rectangle rect = winPanel.ClientRectangle;

            pVideoWindow.SetWindowPosition(0, 0, rect.Right, rect.Bottom);
        }

        private void CloseInterface()
        {
            //그래프와 콘트롤 해제

            if (pMediaControl != null)
            {
                pMediaControl.StopWhenReady();
            }

            if (pVideoWindow != null)
            {
                pVideoWindow.put_Visible(OABool.False);
                pVideoWindow.put_Owner(IntPtr.Zero);
            }

            Marshal.ReleaseComObject(pGraphBuilder);
            pGraphBuilder = null;
            Marshal.ReleaseComObject(pMediaControl);
            pMediaControl = null;

            Marshal.ReleaseComObject(pVideoWindow);
            pVideoWindow = null;

            Marshal.ReleaseComObject(pCaptureGraphBuilder2);
            pCaptureGraphBuilder2 = null;


        }

        private void WebCamCaptureToImage()
        {
            int bufSize = 0;
            IntPtr imgData;

            pSampleGrabber.GetCurrentBuffer(ref bufSize, IntPtr.Zero);

            if (bufSize < 1)
            {
                //textBox1.Text = "버퍼사이즈를 구하는데 실패했습니다";
                return;
            }
            imgData = Marshal.AllocCoTaskMem(bufSize);

            pSampleGrabber.GetCurrentBuffer(ref bufSize, imgData);

            //비트맵으로 저장하기
            int stride = -3 * Video_Width;

            IntPtr Scan0 = (IntPtr)(((int)imgData) + (bufSize - (3 * Video_Width)));
            //픽셀포맷역시 틀립니다 IBasicVideo.GetCurrentImage와 데이타 형식이 틀리기 때문입니다
            Bitmap img = new Bitmap(Video_Width, Video_Height, stride, PixelFormat.Format24bppRgb, Scan0);
            //panel1.BackgroundImage = (Image)img.Clone();
            //panel1.BackgroundImage.Save("test.jpg", ImageFormat.Jpeg);
            //CaptureImage = (Image)img.Clone();

            System.IO.MemoryStream ms = new System.IO.MemoryStream();
            img.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
            ImageBuffer = ms.ToArray();

            Marshal.FreeCoTaskMem(imgData);

        }

        private void btnCapture_Click(object sender, EventArgs e)
        {
            WebCamCaptureToImage();
            this.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void WebCamOptionFm_FormClosing(object sender, FormClosingEventArgs e)
        {
            //종료버튼
            CloseInterface();
        }


    }
}
