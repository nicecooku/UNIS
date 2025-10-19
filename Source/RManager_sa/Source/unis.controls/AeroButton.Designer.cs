partial class AeroButton
{

    /// <summary>
    /// Required designer variable.
    /// </summary>

    private System.ComponentModel.IContainer components;
    /// <summary>
    /// Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    [System.Diagnostics.DebuggerNonUserCode()]
    protected override void Dispose(bool disposing)
    {
        try
        {
            if (disposing)
            {
                if (_imageButton != null)
                {
                    _imageButton.Parent.Dispose();
                    _imageButton.Parent = null;
                    _imageButton.Dispose();
                    _imageButton = null;
                }
                DestroyFrames();
                if (components != null)
                {
                    components.Dispose();
                }
            }
        }
        finally
        {
            base.Dispose(disposing);
        }
    }

    #region "Component Designer generated code"

    /// <summary>
    /// Required method for Designer support - do not modify 
    /// the contents of this method with the code editor.
    /// </summary>
    [System.Diagnostics.DebuggerStepThrough()]
    private void InitializeComponent()
    {
        this.components = new System.ComponentModel.Container();
        this.timer = new System.Windows.Forms.Timer(this.components);
    }

    #endregion

    internal System.Windows.Forms.Timer timer;
}