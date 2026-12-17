using System;
using System.Windows.Forms;

namespace NBTExplorer.Windows
{
    public partial class About : Form
    {
        public About ()
        {
            InitializeComponent();
            System.ComponentModel.ComponentResourceManager resource = new System.ComponentModel.ComponentResourceManager(typeof(About));
            Version version = typeof(About).Assembly.GetName().Version;
            linkLabel1.Text = linkLabel1.Text.Replace("{ver}", version.Major + "." + version.Minor + "." + version.Build);
        }

        private void linkLabel1_LinkClicked (object sender, LinkLabelLinkClickedEventArgs e)
        {
            System.Diagnostics.Process.Start("https://github.com/ezmeo/NBTExplorer");
        }
        

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
