
using System;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using Tyuiu.UsoltsevME.Sprint6.Task4.V3.Lib;

namespace Tyuiu.UsoltsevME.Sprint6.Task4.V3.WinForms
{
    public partial class Form1 : Form
    {
        private TextBox textBoxResult;
        private Button buttonCalculate;
        private Panel panelGraph;
        private double[] values;

        public Form1()
        {
            InitializeComponent();

            this.Text = "Таблица значений функции";
            this.Size = new Size(900, 650);

            Controls.Clear();

            Label label = new Label();
            label.Text = "Таблица значений функции:";
            label.Location = new Point(20, 20);
            label.AutoSize = true;
            Controls.Add(label);

            buttonCalculate = new Button();
            buttonCalculate.Text = "Вычислить";
            buttonCalculate.Location = new Point(20, 50);
            buttonCalculate.Size = new Size(120, 35);
            buttonCalculate.Click += buttonCalculate_Click;
            Controls.Add(buttonCalculate);

            textBoxResult = new TextBox();
            textBoxResult.Location = new Point(20, 100);
            textBoxResult.Size = new Size(350, 450);
            textBoxResult.Multiline = true;
            textBoxResult.ScrollBars = ScrollBars.Vertical;
            textBoxResult.ReadOnly = true;
            Controls.Add(textBoxResult);

            panelGraph = new Panel();
            panelGraph.Location = new Point(400, 100);
            panelGraph.Size = new Size(450, 450);
            panelGraph.BorderStyle = BorderStyle.FixedSingle;
            panelGraph.Paint += panelGraph_Paint;
            Controls.Add(panelGraph);
        }

        private void buttonCalculate_Click(object sender, EventArgs e)
        {
            DataService ds = new DataService();

            values = ds.GetMassFunction(-5, 5);

            StringBuilder resultText = new StringBuilder();

            resultText.AppendLine("Таблица значений функции:");
            resultText.AppendLine();

            for (int i = 0; i < values.Length; i++)
            {
                int x = -5 + i;

                resultText.AppendLine(
                    "X = " + x +
                    "; F(X) = " + values[i].ToString("F2")
                );
            }

            textBoxResult.Text = resultText.ToString();

            string path = Path.Combine(
                Path.GetTempPath(),
                "OutPutFileTask4V3.txt"
            );

            File.WriteAllText(path, resultText.ToString(), Encoding.UTF8);

            panelGraph.Invalidate();

            MessageBox.Show(
                "Результаты сохранены в файл:\n" + path,
                "Готово",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void panelGraph_Paint(object sender, PaintEventArgs e)
        {
            if (values == null || values.Length == 0)
            {
                return;
            }

            Graphics g = e.Graphics;

            g.Clear(Color.White);

            int width = panelGraph.Width;
            int height = panelGraph.Height;

            double minY = values[0];
            double maxY = values[0];

            for (int i = 0; i < values.Length; i++)
            {
                if (values[i] < minY)
                    minY = values[i];

                if (values[i] > maxY)
                    maxY = values[i];
            }

            if (minY == maxY)
            {
                minY -= 1;
                maxY += 1;
            }

            double padding = (maxY - minY) * 0.1;
            minY -= padding;
            maxY += padding;

            Func<int, float> getX = i =>
                30 + i * (width - 60) / 10f;

            Func<double, float> getY = y =>
                height - 30 - (float)((y - minY) /
                (maxY - minY) * (height - 60));

            using (Pen axisPen = new Pen(Color.Black, 1))
            using (Pen graphPen = new Pen(Color.Blue, 2))
            using (Brush pointBrush = new SolidBrush(Color.Red))
            {
                g.DrawLine(axisPen, 30, height - 30,
                    width - 20, height - 30);

                g.DrawLine(axisPen, 30, 20,
                    30, height - 30);

                for (int i = 0; i < values.Length - 1; i++)
                {
                    g.DrawLine(
                        graphPen,
                        getX(i),
                        getY(values[i]),
                        getX(i + 1),
                        getY(values[i + 1])
                    );
                }

                for (int i = 0; i < values.Length; i++)
                {
                    g.FillEllipse(
                        pointBrush,
                        getX(i) - 4,
                        getY(values[i]) - 4,
                        8,
                        8
                    );

                    g.DrawString(
                        (-5 + i).ToString(),
                        Font,
                        Brushes.Black,
                        getX(i) - 5,
                        height - 25
                    );
                }
            }
        }
    }
}
