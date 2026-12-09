
using System;
using System.Drawing;
using System.Windows.Forms;
using Tyuiu.UsoltsevME.Sprint6.Task5.V25.Lib;

namespace Tyuiu.UsoltsevME.Sprint6.Task5.V25.WinForms
{
    public partial class Form1 : Form
    {
        private DataGridView dataGridView1;
        private Button buttonLoad;
        private Panel panelGraph;

        private double[] values = new double[0];

        public Form1()
        {
            InitializeComponent();

            Controls.Clear();

            Text = "Обработка числовых данных";
            Size = new Size(950, 650);

            buttonLoad = new Button();
            buttonLoad.Text = "Открыть файл и вычислить";
            buttonLoad.Location = new Point(20, 20);
            buttonLoad.Size = new Size(200, 35);
            buttonLoad.Click += buttonLoad_Click;
            Controls.Add(buttonLoad);

            dataGridView1 = new DataGridView();
            dataGridView1.Location = new Point(20, 75);
            dataGridView1.Size = new Size(350, 480);
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dataGridView1.Columns.Add("Number", "№");
            dataGridView1.Columns.Add("Value", "Число");

            Controls.Add(dataGridView1);

            panelGraph = new Panel();
            panelGraph.Location = new Point(400, 75);
            panelGraph.Size = new Size(500, 480);
            panelGraph.BorderStyle = BorderStyle.FixedSingle;
            panelGraph.Paint += panelGraph_Paint;

            Controls.Add(panelGraph);
        }

        private void buttonLoad_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();

            dialog.Title = "Выберите файл с числами";
            dialog.Filter = "Текстовые файлы (*.txt)|*.txt";

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataService ds = new DataService();

                    values = ds.LoadFromDataFile(dialog.FileName);

                    dataGridView1.Rows.Clear();

                    for (int i = 0; i < values.Length; i++)
                    {
                        dataGridView1.Rows.Add(
                            i + 1,
                            values[i].ToString("F3")
                        );
                    }

                    panelGraph.Invalidate();

                    MessageBox.Show(
                        "Обработка завершена!\nКоличество чисел: " +
                        values.Length,
                        "Результат",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Ошибка: " + ex.Message,
                        "Ошибка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
        }

        private void panelGraph_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Color.White);

            if (values.Length == 0)
            {
                g.DrawString(
                    "Здесь будет диаграмма",
                    Font,
                    Brushes.Black,
                    150,
                    200
                );

                return;
            }

            int width = panelGraph.Width;
            int height = panelGraph.Height;

            double min = 0;
            double max = 0;

            for (int i = 0; i < values.Length; i++)
            {
                if (values[i] < min)
                    min = values[i];

                if (values[i] > max)
                    max = values[i];
            }

            if (min == max)
            {
                min = -1;
                max = 1;
            }

            int left = 40;
            int right = 20;
            int top = 25;
            int bottom = 40;

            float zeroY = top +
                (float)(max / (max - min)) *
                (height - top - bottom);

            g.DrawLine(
                Pens.Black,
                left,
                zeroY,
                width - right,
                zeroY
            );

            float step =
                (float)(width - left - right) / values.Length;

            float barWidth = Math.Max(2, step * 0.65f);

            for (int i = 0; i < values.Length; i++)
            {
                float x = left + i * step + step * 0.15f;

                float valueY = top +
                    (float)((max - values[i]) / (max - min)) *
                    (height - top - bottom);

                float barHeight = Math.Abs(zeroY - valueY);
                float y = Math.Min(zeroY, valueY);

                g.FillRectangle(
                    Brushes.SteelBlue,
                    x,
                    y,
                    barWidth,
                    barHeight
                );

                g.DrawString(
                    (i + 1).ToString(),
                    Font,
                    Brushes.Black,
                    x,
                    height - bottom + 5
                );
            }
        }
    }
}
