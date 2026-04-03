using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Prac_Brach
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int score;
            score = int.Parse(textBox1.Text);
            if(score > 60 )
            {
                label3.Text = " 及格 ";
            }
            else if(score > 40)
            {
                label3.Text = " 補考 ";
            }
            else
            {
                label3.Text = " 不及格 ";
            }
        }
    }
}
