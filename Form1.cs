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

namespace WindowsFormsApp4
{
    public partial class Form1 : Form
    {
        string rutaHistorial = Application.StartupPath + "\\historial.txt";

        public Form1()
        {
            InitializeComponent();
            this.Resize += new System.EventHandler(this.Form_Resize);

            webView.NavigationStarting += EnsureHttps;
            InitializeAsync();
        }

        private void Form_Resize(object sender, EventArgs e)
        {
            webView.Size = this.ClientSize - new System.Drawing.Size(webView.Location);
            goButton.Left = this.ClientSize.Width - goButton.Width;
            addressBar.Width = goButton.Left - addressBar.Left;
        }

        /*
        private void Form1_Load(object sender, EventArgs e)
        {
            addressBar.SelectedIndex = 0;
            webView.GoHome();
        }

        private void botonIr_Click(object sender, EventArgs e)
        {
            webView.Navigate(addressBar.Text);
        }

        private void inicioToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            webView.GoHome();
        }

        private void atrasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            webView.GoBack();
        }

        private void siguienteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            webView.GoForward();
        }
        */

        private void Form1_Load(object sender, EventArgs e)
        {
            CargarHistorial();
        }

        private void botonIr_Click(object sender, EventArgs e)
        {
            if (webView == null || webView.CoreWebView2 == null)
                return;

            string input = addressBar.Text.Trim();

            if (!input.StartsWith("http://") && !input.StartsWith("https://"))
            {
                if (input.Contains("."))
                {
                    input = "https://" + input;
                }
                else
                {
                    input = "https://www.google.com/search?q=" + Uri.EscapeDataString(input);
                }
            }

            webView.CoreWebView2.Navigate(input);
            GuardarHistorial(input);
            CargarHistorial();
        }

        private void inicioToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if (webView.CoreWebView2 != null)
            {
                webView.CoreWebView2.Navigate("https://www.microsoft.com");
            }
        }

        private void atrasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (webView.CoreWebView2 != null && webView.CoreWebView2.CanGoBack)
            {
                webView.CoreWebView2.GoBack();
            }
        }

        private void siguienteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (webView.CoreWebView2 != null && webView.CoreWebView2.CanGoForward)
            {
                webView.CoreWebView2.GoForward();
            }
        }

        void EnsureHttps(object sender, CoreWebView2NavigationStartingEventArgs args)
        {
            string uri = args.Uri;
            if (!uri.StartsWith("https://"))
            {
                webView.CoreWebView2.ExecuteScriptAsync(
                    $"alert('{uri} is not safe, try an https link')"
                );
                args.Cancel = true;
            }
        }

        async void InitializeAsync()
        {
            await webView.EnsureCoreWebView2Async(null);

            webView.CoreWebView2.WebMessageReceived += UpdateAddressBar;

            await webView.CoreWebView2.AddScriptToExecuteOnDocumentCreatedAsync(
                "window.chrome.webview.postMessage(window.document.URL);"
            );

            await webView.CoreWebView2.AddScriptToExecuteOnDocumentCreatedAsync(
                "window.chrome.webview.addEventListener('message', event => alert(event.data));"
            );
        }

        void UpdateAddressBar(object sender, CoreWebView2WebMessageReceivedEventArgs args)
        {
            string uri = args.TryGetWebMessageAsString();
            addressBar.Text = uri;

            GuardarHistorial(uri);
            CargarHistorial();

            webView.CoreWebView2.PostWebMessageAsString(uri);
        }

        void GuardarHistorial(string url)
        {
            if (string.IsNullOrWhiteSpace(url)) return;

            File.AppendAllText(rutaHistorial, url + Environment.NewLine);
        }

        void CargarHistorial()
        {
            addressBar.Items.Clear();

            if (!File.Exists(rutaHistorial)) return;

            string[] lineas = File.ReadAllLines(rutaHistorial);

            int inicio = Math.Max(0, lineas.Length - 10);

            for (int i = inicio; i < lineas.Length; i++)
            {
                addressBar.Items.Add(lineas[i]);
            }
        }

        private void addressBar_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (webView.CoreWebView2 != null)
            {
                webView.CoreWebView2.Navigate(addressBar.Text);
            }
        }
    }
}
