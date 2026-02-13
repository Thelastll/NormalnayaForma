using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ParubchenkoD
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void formatButton_Click(object sender, EventArgs e)
        {
            try
            {
                double num = double.Parse(Input.Text);

                if (Input.Text.IndexOf('.') != -1)
                {
                    throw new FormatException();
                }

                Out.Text = formatNormolize(num);
            }
            catch (FormatException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        public string formatNormolize(double num)
        {
            double outNum = num;
            int degree = 0;

            while (Math.Abs(outNum) >= 10 || Math.Abs(outNum) < 1)
            {
                if (outNum >= 10 || outNum <= -10) 
                {
                    outNum /= 10;
                    degree++;
                }
                else if (outNum < 1 || outNum > -1) 
                {
                    outNum *= 10;
                    degree--;
                }
            }

            return outNum.ToString()+" * 10^"+degree.ToString();
        }
    }
}
