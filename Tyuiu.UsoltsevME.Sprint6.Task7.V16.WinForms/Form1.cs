
using System;
using System.IO;
using System.Windows.Forms;
using Tyuiu.UsoltsevME.Sprint6.Task7.V16.Lib;

namespace Tyuiu.UsoltsevME.Sprint6.Task7.V16.WinForms
{
    public partial class Form1 : Form
    {
        private int[,] resultMatrix;

        public Form1()
        {
            InitializeComponent();

            buttonOpen.Click += buttonOpen_Click;
            buttonSave.Click += buttonSave_Click;
        }

        private void buttonOpen_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();

            openFileDialog.Filter = "CSV files (*.csv)|*.csv|Text files (*.txt)|*.txt|All files (*.*)|*.*";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                DataService ds = new DataService();

                int[,] matrix = ds.GetMatrix(openFileDialog.FileName);

                ShowMatrix(dataGridViewIn, matrix);

                resultMatrix = (int[,])matrix.Clone();

                // Заменяем нечётные числа пятой строки на -1
                for (int j = 0; j < resultMatrix.GetLength(1); j++)
                {
                    if (resultMatrix[4, j] % 2 != 0)
                    {
                        resultMatrix[4, j] = -1;
                    }
                }

                ShowMatrix(dataGridViewOut, resultMatrix);
            }
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            if (resultMatrix == null)
            {
                MessageBox.Show("Сначала откройте файл!");
                return;
            }

            SaveFileDialog saveFileDialog = new SaveFileDialog();

            saveFileDialog.FileName = "OutPutFileTask7.csv";
            saveFileDialog.Filter = "CSV files (*.csv)|*.csv";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                using (StreamWriter writer = new StreamWriter(saveFileDialog.FileName))
                {
                    for (int i = 0; i < resultMatrix.GetLength(0); i++)
                    {
                        string line = "";

                        for (int j = 0; j < resultMatrix.GetLength(1); j++)
                        {
                            line += resultMatrix[i, j];

                            if (j < resultMatrix.GetLength(1) - 1)
                            {
                                line += ";";
                            }
                        }

                        writer.WriteLine(line);
                    }
                }

                MessageBox.Show("Файл успешно сохранён!");
            }
        }

        private void ShowMatrix(DataGridView grid, int[,] matrix)
        {
            grid.Rows.Clear();
            grid.Columns.Clear();

            grid.ColumnCount = matrix.GetLength(1);

            for (int j = 0; j < matrix.GetLength(1); j++)
            {
                grid.Columns[j].HeaderText = (j + 1).ToString();
            }

            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                object[] row = new object[matrix.GetLength(1)];

                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    row[j] = matrix[i, j];
                }

                grid.Rows.Add(row);
            }
        }
    }
}
