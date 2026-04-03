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
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string pickingCode;
            pickingCode = textBox1.Text;
            switch(pickingCode)
            {
                case "A":
                    label3.Text = "宅配到家";
                    break;
                case "B":
                    label3.Text = "超商取貨";
                    break;
                case "C":
                    label3.Text = "店到店";
                    break;
                default:
                    label3.Text = "您輸入的代碼錯誤";
                    break;
            }
        }
    }
}
