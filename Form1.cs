using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            comboBox1.SelectedIndex = 0;
            webBrowser1.GoHome();
        }

        private void botonIr_Click(object sender, EventArgs e)
        {
            string url = comboBox1.Text;

         
            if (!url.Contains("."))
            {
                url = "https://www.google.com/search?q=" + url;
                webBrowser1.Navigate(new Uri(url));
            }
            else
            {
            
                if (url.Contains("https://") || url.Contains("http://"))
                {
                    webBrowser1.Navigate(new Uri(url));
                }
                else
                {
                 
                    url = "https://" + url;
                    webBrowser1.Navigate(new Uri(url));
                }
            }
        }

        private void inicioToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            webBrowser1.GoHome();
        }

        private void atrasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            webBrowser1.GoForward();
        }

        private void siguienteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            webBrowser1.GoBack();
        }
    }
}
