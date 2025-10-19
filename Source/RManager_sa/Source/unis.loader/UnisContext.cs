using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using unis.presentation;
using unis.presentation.splash;
using System.IO;
using unis.common;
using unis.common.converter;
using unis.datamodel;

namespace unis.loader
{
    public class UnisContext : ApplicationContext
    {
        // Log4Net 인터페이스를 취득하여 해당 클래스에서 Log4Net 클래스를 사용 할 수 있도록 한다
        //private static readonly ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        private LogManager log = new common.LogManager(LogType.Manager, Application.StartupPath);

        public UnisContext()
            : base()
        {
            //// 로그 파일 설정값 가져오기
            //log4net.Config.XmlConfigurator.Configure(new FileInfo(@"config/logConfig.log4net"));
            
            // 1. 로딩 화면 보여주기
            Splasher.Show(typeof(StartSplashFm));
            Splasher.Status = "Start Remote Access";

            // 2. catch되지 않은 모든 예외 처리하기
            Application.ThreadException += new System.Threading.ThreadExceptionEventHandler(Application_ThreadException);
            AppDomain.CurrentDomain.UnhandledException += new UnhandledExceptionEventHandler(CurrentDomain_UnhandledException);

            // 3. 시스템에 필요한 모든 요소 로드
            try
            {
                IUnisLoader loader = new UnisLoader();                
                loader.Load();                
                loader.Start();
                loader = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                log.Error(Common.ExtractExceptionMsg(ex));
            }         

            // 5. View 시스템 시작
            MainFm main = new MainFm();
            // 폼타이틀 설정
            main.Text = "Remote Manager";
            this.MainForm = main;
        }

        private void Application_ThreadException(object sender, System.Threading.ThreadExceptionEventArgs e)
        {
            // 포착되지 않은 스레드 예외 처리
            log.Error(Common.ExtractExceptionMsg(e.Exception));
            XmlManager.XMLSerialize(string.Format(@"{0}\config\RManager.xml", Global.StartupPath), SystemConfig.RemoteConfig, typeof(RManager));
        }

        private void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            Exception ex = e.ExceptionObject as Exception;
            // 이벤트 처리기에서 catch되지 않을 때 발생한 예외 처리
            log.Error(Common.ExtractExceptionMsg(ex));

            XmlManager.XMLSerialize(string.Format(@"{0}\config\RManager.xml", Global.StartupPath), SystemConfig.RemoteConfig, typeof(RManager));
        }

        protected override void ExitThreadCore()
        {
            base.ExitThreadCore();

            log.Info("<---------- Stop UNIS Remote Manager ---------->");

        }

    }


}
