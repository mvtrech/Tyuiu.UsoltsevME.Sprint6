
using System;
using System.Windows.Forms;
using Tyuiu.UsoltsevME.Sprint6.Task1.V10.Lib;

namespace Tyuiu.UsoltsevME.Sprint6.Task1.V10.WinForms
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void CalculateFunction()
        {
            DataService ds = new DataService();

            double[] values = ds.GetMassFunction(-5, 5);

            string resultText = "Таблица значений функции:\r\n";
            resultText += "--------------------------\r\n";

            for (int i = 0; i < values.Length; i++)
            {
                int x = -5 + i;

                resultText += "x = " + x +
                    "; F(x) = " + values[i].ToString("F2") +
                    Environment.NewLine;
            }

            textBoxResult.Text = resultText;
        }

        private void buttonCalculate_Click(object sender, EventArgs e)
        {
            CalculateFunction();
        }

        private void buttonCalculate_Click_1(object sender, EventArgs e)
        {
            CalculateFunction();
        }

        private void textBoxResult_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
