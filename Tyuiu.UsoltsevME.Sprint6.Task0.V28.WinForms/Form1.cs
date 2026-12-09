
using System;
using System.Windows.Forms;
using Tyuiu.UsoltsevME.Sprint6.Task0.V28.Lib;

namespace Tyuiu.UsoltsevME.Sprint6.Task0.V28.WinForms
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            textBoxResult.Text = "";
        }

        private void buttonCalculate_Click(object sender, EventArgs e)
        {
            int x = Convert.ToInt32(textBox1.Text);

            DataService ds = new DataService();

            double result = ds.Calculate(x);

            textBoxResult.Text = result.ToString("F3");
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
