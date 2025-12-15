using Microsoft.Web.WebView2.Core;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace SpaceInvaders.IntroAssets
{
    public partial class IntroForm : Form
    {
        public IntroForm()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.Manual;
            FormBorderStyle = FormBorderStyle.None;

            var scr = Screen.PrimaryScreen.Bounds;
            Bounds = scr;                 // set size/pos first
            WindowState = FormWindowState.Normal;  // keep normal so Bounds applies

            TopMost = true;

            webView2Intro.Dock = DockStyle.Fill;

            // Optional: prevent any initial flash
            Opacity = 0;
            Shown += (s, e) => { Opacity = 1; };

            webView2Intro.Dock = DockStyle.Fill;

            // emergency exit so you don’t get trapped
            KeyPreview = true;
            KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Escape) Application.Exit();
            };

            Load += IntroForm_Load;
        }

        private async void IntroForm_Load(object sender, EventArgs e)
        {


            FormBorderStyle = FormBorderStyle.None;
            WindowState = FormWindowState.Maximized;
            TopMost = false; // turn true later

            string introDir = Path.Combine(Application.StartupPath, "IntroAssets");

            // Make sure folder exists
            if (!Directory.Exists(introDir))
                Directory.CreateDirectory(introDir);

            // Hard check files exist in OUTPUT folder
            string htmlPath = Path.Combine(introDir, "index.html");
            string png1Path = Path.Combine(introDir, "flame_state_1.png");
            string png2Path = Path.Combine(introDir, "flame_state_2.png");

            if (!File.Exists(htmlPath) || !File.Exists(png1Path) || !File.Exists(png2Path))
            {
                MessageBox.Show(
                    "Missing intro assets in OUTPUT folder:\n\n" +
                    introDir + "\n\n" +
                    (File.Exists(htmlPath) ? "✅ " : "❌ ") + "index.html\n" +
                    (File.Exists(png1Path) ? "✅ " : "❌ ") + "flame_state_1.png\n" +
                    (File.Exists(png2Path) ? "✅ " : "❌ ") + "flame_state_2.png\n\n" +
                    "Fix: In Visual Studio set these 3 files to:\n" +
                    "Build Action = Content\nCopy to Output Directory = Copy if newer/always\n" +
                    "Then Clean + Rebuild.",
                    "IntroAssets missing",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return;
            }

            await webView2Intro.EnsureCoreWebView2Async();

            webView2Intro.CoreWebView2.SetVirtualHostNameToFolderMapping(
                "appassets", introDir, CoreWebView2HostResourceAccessKind.Allow);

            webView2Intro.Source = new Uri("https://appassets/index.html");

            webView2Intro.CoreWebView2.WebMessageReceived += (s, ev) =>
            {
                var msg = ev.TryGetWebMessageAsString();
                if (msg == "SHOW_LOGIN")
                {
                    // Let Program.cs (ApplicationContext) handle showing Login
                    Close();
                }
            };
        }
    }
}