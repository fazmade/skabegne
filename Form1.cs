using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace skabegne
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            addconsole("hi i'm kekcroc!");
        }

        private void compilebutton_Click(object sender, EventArgs efgsjfggfgdujsagejuyhgseagfhjgjsdfkgfgfdssgfjadg)
        {
            if (!File.Exists(selectedfile))
            {
                addconsole("file doesn't exist!");
                return;
            }
            compiler hsdgtusahgjk = new compiler();
            hsdgtusahgjk.frontform = this;
            try
            {
                hsdgtusahgjk.compile(File.ReadAllText(selectedfile), selectedfile, compileoption.SelectedIndex);
            }
            catch (Exception e)
            {
                addconsole(e.ToString());
            }
        }

        private string selectedfile = string.Empty;
        private void selectfilebutton_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog1 = new OpenFileDialog
            {
                InitialDirectory = Directory.GetCurrentDirectory(),
                Filter = "Skabegne files (*.assm)|*.assm|txt files (*.txt)|*.txt|All files (*.*)|*.*",
                FilterIndex = 1,
                RestoreDirectory = true,
                CheckFileExists = true
            };

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                selectedfile = openFileDialog1.FileName;
                filebox.Text = selectedfile;
            }
        }

        private void filebox_TextChanged(object sender, EventArgs e)
        {
            TextBox yomamainabox = (TextBox)sender;
            selectedfile = yomamainabox.Text;
        }
        public void addconsole(string text)
        {
            List<string> aga = consoleout.Lines.ToList();
            aga.Add(text);
            consoleout.Lines = aga.ToArray();
        }
    }
}
