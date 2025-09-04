using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentsDB
{
    public partial class StartupForm : Form
    {
        public StartupForm()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            this.Text = "Загрузка";
            this.CenterToScreen();
            this.Show();

            progressBar1.Minimum = 0;
            progressBar1.Maximum = 100;

            progressBar1.Step = 1;
            progressBar1.Value = 0;

            string dots = "";

            for (int i = 0; i < 100; i++)
            {
                progressBar1.Value = i;
                Application.DoEvents();
                System.Threading.Thread.Sleep(10);

                if (i % 20 == 0)
                {
                    if (dots.Length >= 3)
                    {
                        dots = "";
                    }
                    else
                    {
                        dots += ".";
                    }
                    this.Text = "Загрузка" + dots;
                }
            }
            this.Close();
        }
    }
}
