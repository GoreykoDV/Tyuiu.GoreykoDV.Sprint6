using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Tyuiu.GoreykoDV.Sprint6.Task5.V4.Lib;

namespace Tyuiu.GoreykoDV.Sprint6.Task5.V4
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
            openFileDialog.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataService ds = new DataService();
                    double[] numbers = ds.LoadFromDataFile(openFileDialog.FileName);

                    dataGridViewResult.Rows.Clear();
                    if (dataGridViewResult.Columns.Count == 0)
                    {
                        dataGridViewResult.Columns.Add("ColumnValue", "Целые числа");
                    }
                    dataGridViewResult.AllowUserToAddRows = false;
                    dataGridViewResult.ReadOnly = true;

                    foreach (double num in numbers)
                    {
                        dataGridViewResult.Rows.Add(num);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при чтении файла: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void buttonDone_Click(object sender, EventArgs e)
        {
            try
            {
                int rowCount = dataGridViewResult.Rows.Count;
                if (rowCount == 0)
                {
                    MessageBox.Show("Сначала откройте файл с данными.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                double[] values = new double[rowCount];
                for (int i = 0; i < rowCount; i++)
                {
                    values[i] = Convert.ToDouble(dataGridViewResult.Rows[i].Cells[0].Value);
                }

                DrawBarChart(values);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DrawBarChart(double[] values)
        {
            Bitmap bmp = new Bitmap(pictureBoxGraph.Width, pictureBoxGraph.Height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.White);

                int margin = 40;
                int plotWidth = pictureBoxGraph.Width - margin * 2;
                int plotHeight = pictureBoxGraph.Height - margin * 2;

                double maxY = values.Max();
                double minY = values.Min();

                if (minY > 0) minY = 0;

                double rangeY = maxY - minY;
                if (rangeY == 0) rangeY = 1; 

                g.DrawLine(Pens.Black, margin, margin, margin, pictureBoxGraph.Height - margin); // Y
                g.DrawLine(Pens.Black, margin, pictureBoxGraph.Height - margin, pictureBoxGraph.Width - margin, pictureBoxGraph.Height - margin); // X

                Pen gridPen = new Pen(Color.LightGray, 1);
                for (int i = 0; i <= 5; i++)
                {
                    float y = margin + (float)i / 5 * plotHeight;
                    g.DrawLine(gridPen, margin, y, pictureBoxGraph.Width - margin, y);

                    double val = maxY - (rangeY * i / 5);
                    g.DrawString(Math.Round(val, 0).ToString(), new Font("Arial", 8), Brushes.Black, 5, y - 7);
                }

                float barWidth = (float)plotWidth / values.Length;
                Brush barBrush = Brushes.Green;

                for (int i = 0; i < values.Length; i++)
                {
                    float barHeight = (float)((values[i] - minY) / rangeY * plotHeight);

                    float x = margin + i * barWidth + (barWidth * 0.1f); // Небольшой отступ между столбцами
                    float y = (pictureBoxGraph.Height - margin) - barHeight;
                    float width = barWidth * 0.8f;

                    g.FillRectangle(barBrush, x, y, width, barHeight);

                    g.DrawString((i + 1).ToString(), new Font("Arial", 8), Brushes.Black, x + width / 2 - 5, pictureBoxGraph.Height - margin + 5);
                }
            }
            pictureBoxGraph.Image = bmp;
        }

        private void buttonHelp_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 5 выполнила студент группы РППб-26-1 Горейко Д.В.", "Справка");
        }
    }
}