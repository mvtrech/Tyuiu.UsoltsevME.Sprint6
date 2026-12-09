
using System;
using System.Drawing;
using System.Windows.Forms;
using Tyuiu.UsoltsevME.Sprint6.Task6.V11.Lib;

namespace Tyuiu.UsoltsevME.Sprint6.Task6.V11.WinForms
{
    public partial class Form1 : Form
    {
        private TextBox textBoxIn;
        private TextBox textBoxOut;
        private Button buttonOpen;
        private OpenFileDialog openFileDialog;

        public Form1()
        {
            InitializeComponent();

            this.Text = "Обработка текста";
            this.Size = new Size(850, 600);

            Label labelIn = new Label();
            labelIn.Text = "Исходный текст:";
            labelIn.Location = new Point(20, 20);
            labelIn.AutoSize = true;
            this.Controls.Add(labelIn);

            textBoxIn = new TextBox();
            textBoxIn.Location = new Point(20, 45);
            textBoxIn.Size = new Size(380, 400);
            textBoxIn.Multiline = true;
            textBoxIn.ScrollBars = ScrollBars.Vertical;
            this.Controls.Add(textBoxIn);

            Label labelOut = new Label();
            labelOut.Text = "Результат:";
            labelOut.Location = new Point(430, 20);
            labelOut.AutoSize = true;
            this.Controls.Add(labelOut);

            textBoxOut = new TextBox();
            textBoxOut.Location = new Point(430, 45);
            textBoxOut.Size = new Size(380, 400);
            textBoxOut.Multiline = true;
            textBoxOut.ScrollBars = ScrollBars.Vertical;
            this.Controls.Add(textBoxOut);

            buttonOpen = new Button();
            buttonOpen.Text = "Открыть файл и вычислить";
            buttonOpen.Location = new Point(300, 470);
            buttonOpen.Size = new Size(230, 40);
            buttonOpen.Click += buttonOpen_Click;
            this.Controls.Add(buttonOpen);

            openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";
        }

        private void buttonOpen_Click(object sender, EventArgs e)
        {
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string path = openFileDialog.FileName;

                textBoxIn.Text = System.IO.File.ReadAllText(path);

                DataService ds = new DataService();

                string result = ds.CollectTextFromFile(path);

                textBoxOut.Text = result;
            }
        }
    }
}
