// using System;
// using System.Collections.Generic;
// using System.ComponentModel;
// using System.Data;
// using System.Drawing;
// using System.Linq;
// using System.Text;
// using System.Windows.Forms;
// 
// namespace union.ipc.manager.Docking
// {
//     public partial class FormWithPreview : Form
//     {
//         public FormWithPreview()
//         {
//             InitializeComponent();
//         }
//     }
// }


using System;
using System.Drawing;
using System.Windows.Forms;

namespace unis.presentation.view.docking
{
   /// <summary>
   /// Implementation of a form with preview
   /// </summary>
    public partial class FormWithPreview : Form
   {
      #region Instance

      /// <summary>
      /// Default constructor
      /// </summary>
       public FormWithPreview()
      {
         InitializeComponent();
         TopLevel = false;
      }

      #endregion Instance

      #region Public section

      /// <summary>
      /// Draw preview
      /// </summary>
      /// <param name="bounds">bounds</param>
      /// <param name="graphics">graphics</param>
      public virtual void DrawPreview(Rectangle bounds, Graphics graphics)
      {
         graphics.DrawRectangle(Pens.DarkGray, bounds.Left, bounds.Top, bounds.Width - 1, bounds.Height - 1);
      }

      #endregion Public section

   }
}
