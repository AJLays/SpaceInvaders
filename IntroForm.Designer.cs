namespace SpaceInvaders.IntroAssets
{
    partial class IntroForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            webView2Intro = new Microsoft.Web.WebView2.WinForms.WebView2();
            ((System.ComponentModel.ISupportInitialize)webView2Intro).BeginInit();
            SuspendLayout();
            // 
            // webView2Intro
            // 
            webView2Intro.AllowExternalDrop = true;
            webView2Intro.CreationProperties = null;
            webView2Intro.DefaultBackgroundColor = Color.White;
            webView2Intro.Location = new Point(407, 58);
            webView2Intro.Name = "webView2Intro";
            webView2Intro.Size = new Size(75, 23);
            webView2Intro.TabIndex = 0;
            webView2Intro.ZoomFactor = 1D;
            // 
            // IntroForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(webView2Intro);
            Name = "IntroForm";
            Text = "IntroForm";
            ((System.ComponentModel.ISupportInitialize)webView2Intro).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Microsoft.Web.WebView2.WinForms.WebView2 webView2Intro;
    }
}