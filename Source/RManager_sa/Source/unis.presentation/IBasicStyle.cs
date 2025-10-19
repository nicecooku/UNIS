using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Drawing;

namespace unis.presentation
{
    public interface IBasicStyle
    {
        void InitControlText();
        void InitFont(Font font);
        void InitData();
        void Destroy();
        
    }
}
