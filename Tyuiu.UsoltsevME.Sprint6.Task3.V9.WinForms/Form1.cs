
using System;
using System.Drawing;
using System.Windows.Forms;
using Tyuiu.UsoltsevME.Sprint6.Task3.V9.Lib;

namespace Tyuiu.UsoltsevME.Sprint6.Task3.V9.WinForms
{
    public partial class Form1 : Form
    {
        private DataGridView dataGridView1;
        private Button button1;
        private Label label1;

        public Form1()
        {
            this.Text = "Вариант 9";
            this.Size = new Size(800, 500);
            this.StartPosition = FormStartPosition.CenterScreen;

            label1 = new Label();
            label1.Text = "Сортировка пятого столбца по возрастанию";
            label1.Location = new Point(20, 20);
            label1.AutoSize = true;
            this.Controls.Add(label1);

            dataGridView1 = new DataGridView();
            dataGridView1.Location = new Point(20, 60);
            dataGridView1.Size = new Size(740, 250);
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dataGridView1.ColumnCount = 5;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.RowCount = 5;
            dataGridView1.ColumnCount = 5;

            for (int i = 0; i < 5; i++)
            {
                dataGridView1.Columns[i].HeaderText =
                    "Столбец " + (i + 1);
            }


            this.Controls.Add(dataGridView1);

            button1 = new Button();
            button1.Text = "Выполнить сортировку";
            button1.Location = new Point(20, 330);
            button1.Size = new Size(220, 40);
            button1.Click += button1_Click;
            this.Controls.Add(button1);

            int[,] matrix =
            {
                { -14, 25, 26, 18, 17 },
                { 28, 10, 6, -2, 4 },
                { 30, 25, -3, 11, -10 },
                { 11, 32, -5, -20, 25 },
                { 2, -18, 11, 8, -20 }
            };

            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    dataGridView1.Rows[i].Cells[j].Value =
                        matrix[i, j];
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int[,] matrix = new int[5, 5];

            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    matrix[i, j] = Convert.ToInt32(
                        dataGridView1.Rows[i].Cells[j].Value);
                }
            }

            DataService service = new DataService();
            int[,] result = service.Calculate(matrix);

            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    dataGridView1.Rows[i].Cells[j].Value =
                        result[i, j];
                }
            }
        }
    }
}
