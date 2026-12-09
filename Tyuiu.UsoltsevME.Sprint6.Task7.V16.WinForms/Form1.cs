
using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Tyuiu.UsoltsevME.Sprint6.Task7.V16.Lib;

namespace Tyuiu.UsoltsevME.Sprint6.Task7.V16.WinForms
{
    public partial class Form1 : Form
    {
        private DataGridView dataGridViewIn;
        private DataGridView dataGridViewOut;
        private Button buttonOpen;
        private Button buttonSave;
        private OpenFileDialog openFileDialog;
        private SaveFileDialog saveFileDialog;

        private int[,] resultMatrix;

        public Form1()
        {
            InitializeComponent();

            this.Text = "Обработка матрицы";
            this.Size = new Size(1000, 650);

            Label labelIn = new Label();
            labelIn.Text = "Исходная матрица:";
            labelIn.Location = new Point(20, 20);
            labelIn.AutoSize = true;
            this.Controls.Add(labelIn);

            dataGridViewIn = new DataGridView();
            dataGridViewIn.Location = new Point(20, 50);
            dataGridViewIn.Size = new Size(450, 430);
            dataGridViewIn.AllowUserToAddRows = false;
            dataGridViewIn.ReadOnly = true;
            this.Controls.Add(dataGridViewIn);

            Label labelOut = new Label();
            labelOut.Text = "Результат:";
            labelOut.Location = new Point(500, 20);
            labelOut.AutoSize = true;
            this.Controls.Add(labelOut);

            dataGridViewOut = new DataGridView();
            dataGridViewOut.Location = new Point(500, 50);
            dataGridViewOut.Size = new Size(450, 430);
            dataGridViewOut.AllowUserToAddRows = false;
            dataGridViewOut.ReadOnly = true;
            this.Controls.Add(dataGridViewOut);

            buttonOpen = new Button();
            buttonOpen.Text = "Открыть файл и обработать";
            buttonOpen.Location = new Point(250, 510);
            buttonOpen.Size = new Size(220, 40);
            buttonOpen.Click += buttonOpen_Click;
            this.Controls.Add(buttonOpen);

            buttonSave = new Button();
            buttonSave.Text = "Сохранить результат";
            buttonSave.Location = new Point(500, 510);
            buttonSave.Size = new Size(220, 40);
            buttonSave.Click += buttonSave_Click;
            buttonSave.Enabled = false;
            this.Controls.Add(buttonSave);

            openFileDialog = new OpenFileDialog();
            openFileDialog.Filter =
                "Текстовые и CSV файлы (*.txt;*.csv)|*.txt;*.csv|Все файлы (*.*)|*.*";

            saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "CSV файлы (*.csv)|*.csv";
            saveFileDialog.FileName = "OutPutFileTask7.csv";
        }

        private void buttonOpen_Click(object sender, EventArgs e)
        {
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataService ds = new DataService();

                    int[,] matrix = ds.GetMatrix(openFileDialog.FileName);

                    ShowMatrix(dataGridViewIn, matrix);

                    resultMatrix = (int[,])matrix.Clone();

                    if (resultMatrix.GetLength(0) < 5)
                    {
                        MessageBox.Show("В матрице меньше пяти строк!");
                        return;
                    }

                    for (int j = 0; j < resultMatrix.GetLength(1); j++)
                    {
                        if (resultMatrix[4, j] % 2 != 0)
                        {
                            resultMatrix[4, j] = -1;
                        }
                    }

                    ShowMatrix(dataGridViewOut, resultMatrix);

                    buttonSave.Enabled = true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при чтении файла: " + ex.Message);
                }
            }
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            if (resultMatrix == null)
            {
                return;
            }

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (StreamWriter writer =
                        new StreamWriter(saveFileDialog.FileName))
                    {
                        for (int i = 0; i < resultMatrix.GetLength(0); i++)
                        {
                            string line = "";

                            for (int j = 0; j < resultMatrix.GetLength(1); j++)
                            {
                                line += resultMatrix[i, j];

                                if (j < resultMatrix.GetLength(1) - 1)
                                {
                                    line += ",";
                                }
                            }

                            writer.WriteLine(line);
                        }
                    }

                    MessageBox.Show("Файл успешно сохранён!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при сохранении: " + ex.Message);
                }
            }
        }

        private void ShowMatrix(DataGridView grid, int[,] matrix)
        {
            grid.Columns.Clear();
            grid.Rows.Clear();

            int rows = matrix.GetLength(0);
            int columns = matrix.GetLength(1);

            for (int j = 0; j < columns; j++)
            {
                grid.Columns.Add("Column" + j, (j + 1).ToString());
            }

            for (int i = 0; i < rows; i++)
            {
                object[] row = new object[columns];

                for (int j = 0; j < columns; j++)
                {
                    row[j] = matrix[i, j];
                }

                grid.Rows.Add(row);
            }
        }
    }
}
