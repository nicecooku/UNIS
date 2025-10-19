using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace unis.presentation.splash
{
    public interface ISplash
    {
        void SetStatusInfo(string NewStatusInfo);
        void SplashClose();

        void Show();
        void Hide();
        
    }
}
