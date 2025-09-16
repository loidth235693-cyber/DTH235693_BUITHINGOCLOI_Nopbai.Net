using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai2._10
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void CV_Click(object sender, EventArgs e)
        {
            float cv;
            cv = (float.Parse(textBox1.Text) + float.Parse(textBox2.Text)) * 2;
            MessageBox.Show("Chu vi: " + cv, "", MessageBoxButtons.OK);
        }

        private void DT_Click(object sender, EventArgs e)
        {
            float dt;
            dt = float.Parse(textBox1.Text) * float.Parse(textBox2.Text);
            MessageBox.Show("Dien tich: " + dt, "", MessageBoxButtons.OK);
        }

        private void dc_Click(object sender, EventArgs e)
        {
            float dc;
            dc = (float)Math.Sqrt(float.Parse(textBox1.Text) * float.Parse(textBox1.Text) + float.Parse(textBox2.Text) * float.Parse(textBox2.Text));
            MessageBox.Show("Duong cheo: " + dc, "", MessageBoxButtons.OK);
        }

        private void Th_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
