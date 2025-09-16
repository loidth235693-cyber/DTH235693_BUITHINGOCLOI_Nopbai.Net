using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai2._9
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            float dc;
            dc = (float)Math.Sqrt(float.Parse(textBox1.Text) * float.Parse(textBox1.Text) + float.Parse(textBox2.Text) * float.Parse(textBox2.Text));
            textBox3.Text=dc.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            float dt;
            dt = float.Parse(textBox1.Text) * float.Parse(textBox2.Text);
            textBox3.Text = dt.ToString();
        }

        private void Tong_Click(object sender, EventArgs e)
        {
            float cv;
            cv= (float.Parse(textBox1.Text)+ float.Parse(textBox2.Text))*2;
            textBox3.Text=cv.ToString();
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Kq_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void a_Click(object sender, EventArgs e)
        {

        }

        private void TT_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            textBox3.Enabled = false;
        }
    }
}
