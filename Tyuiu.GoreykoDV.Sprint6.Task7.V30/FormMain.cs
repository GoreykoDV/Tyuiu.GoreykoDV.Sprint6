using System;
using System.IO;
using System.Windows.Forms;
using Tyuiu.GoreykoDV.Sprint6.Task7.V30.Lib;

namespace Tyuiu.GoreykoDV.Sprint6.Task7.V30
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private void buttonOpenFile_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataService ds = new DataService();
                    int[,] matrix = ds.GetMatrix(openFileDialog.FileName);

                    dataGridViewIn.Rows.Clear();
                    dataGridViewIn.Columns.Clear();
                    dataGridViewOut.Rows.Clear();
                    dataGridViewOut.Columns.Clear();

                    int rows = matrix.GetLength(0);
                    int cols = matrix.GetLength(1);

                    for (int j = 0; j < cols; j++)
                    {
                        dataGridViewIn.Columns.Add("colIn" + j, j.ToString());
                        dataGridViewOut.Columns.Add("colOut" + j, j.ToString());
                    }

                    dataGridViewIn.RowCount = rows;
                    dataGridViewOut.RowCount = rows;

                    for (int i = 0; i < rows; i++)
                    {
                        for (int j = 0; j < cols; j++)
                        {
                            string[] lines = File.ReadAllLines(openFileDialog.FileName);
                            string[] vals = lines[i].Split(';');
                            dataGridViewIn.Rows[i].Cells[j].Value = vals[j];

                            dataGridViewOut.Rows[i].Cells[j].Value = matrix[i, j];
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка чтения файла: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void buttonDone_Click(object sender, EventArgs e)
        {            
            MessageBox.Show("Данные уже обработаны при загрузке файла.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void buttonSaveFile_Click(object sender, EventArgs e)
        {
            try
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "CSV файлы (*.csv)|*.csv";
                saveFileDialog.FileName = "OutPutFileTask7.csv";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    using (StreamWriter writer = new StreamWriter(saveFileDialog.FileName))
                    {
                        int rows = dataGridViewOut.Rows.Count;
                        int cols = dataGridViewOut.Columns.Count;

                        for (int i = 0; i < rows; i++)
                        {
                            string[] line = new string[cols];
                            for (int j = 0; j < cols; j++)
                            {
                                line[j] = dataGridViewOut.Rows[i].Cells[j].Value?.ToString() ?? "";
                            }
                            writer.WriteLine(string.Join(";", line));
                        }
                    }
                    MessageBox.Show("Файл успешно сохранен!", "Сохранение", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonHelp_Click(object sender, EventArgs e)
        {
            FormAbout formAbout = new FormAbout();
            formAbout.ShowDialog();
        }
    }
}