
using System;
using System.Windows.Forms;
using Tyuiu.UsoltsevME.Sprint6.Task2.V24.Lib;

namespace Tyuiu.UsoltsevME.Sprint6.Task2.V24.WinForms
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            button1.Text = "Вычислить";

            button1.Click -= button1_Click;
            button1.Click += button1_Click;

            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DataService ds = new DataService();

            double[] values = ds.GetMassFunction(-5, 5);

            dataGridView1.Columns.Clear();
            dataGridView1.Rows.Clear();

            dataGridView1.Columns.Add("ColumnX", "X");
            dataGridView1.Columns.Add("ColumnFX", "F(X)");

            for (int i = 0; i < values.Length; i++)
            {
                int x = -5 + i;

                dataGridView1.Rows.Add(
                    x,
                    values[i].ToString("F2")
                );
            }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {

        }
    }
}
