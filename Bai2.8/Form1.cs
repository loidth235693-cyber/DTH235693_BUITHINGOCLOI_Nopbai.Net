using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai2._8
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            float t;
            t = float.Parse(textBox1.Text) / float.Parse(textBox2.Text);
            textBox3.Text = t.ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int t;
            t = int.Parse(textBox1.Text) * int.Parse(textBox2.Text);
            textBox3.Text = t.ToString();
        }

        private void Tong_Click(object sender, EventArgs e)
        {
            int t;
            t = int.Parse(textBox1.Text) + int.Parse(textBox2.Text);
            textBox3.Text = t.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int t;
            t = int.Parse(textBox1.Text) - int.Parse(textBox2.Text);
            textBox3.Text = t.ToString();
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            textBox3.Enabled = false;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            textBox3.Enabled = false;
        }
    }
}
