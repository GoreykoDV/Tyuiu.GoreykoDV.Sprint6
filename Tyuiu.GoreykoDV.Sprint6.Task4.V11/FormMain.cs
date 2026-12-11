using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO; 
using System.Linq; 
using System.Windows.Forms;
using Tyuiu.GoreykoDV.Sprint6.Task4.V11.Lib;

namespace Tyuiu.GoreykoDV.Sprint6.Task4.V11
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        
        private double[] lastResult;
        private int lastStart;

        private void FormMain_Load(object sender, EventArgs e)
        {
            
            textBoxStart.Text = "-5";
            textBoxStop.Text = "5";
        }

        private void buttonDone_Click(object sender, EventArgs e)
        {
            try
            {
                DataService ds = new DataService();
                int start = Convert.ToInt32(textBoxStart.Text);
                int stop = Convert.ToInt32(textBoxStop.Text);
                                
                lastResult = ds.GetMassFunction(start, stop);
                lastStart = start;

                textBoxResult.Clear();
                textBoxResult.AppendText("+-------+-------+" + Environment.NewLine);
                textBoxResult.AppendText("|   X   |  f(x) |" + Environment.NewLine);
                textBoxResult.AppendText("+-------+-------+" + Environment.NewLine);

                for (int i = 0; i < lastResult.Length; i++)
                {
                    int x = start + i;
                    string line = string.Format("| {0, -5} | {1, 5:F2} |", x, lastResult[i]);
                    textBoxResult.AppendText(line + Environment.NewLine);
                }
                textBoxResult.AppendText("+-------+-------+" + Environment.NewLine);

                DrawGraph(lastResult, start);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DrawGraph(double[] values, int startX)
        {
            Bitmap bmp = new Bitmap(pictureBoxGraph.Width, pictureBoxGraph.Height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.White);

                double maxY = values.Max();
                double minY = values.Min();
                if (maxY == minY) { maxY += 1; minY -= 1; }
                double padding = (maxY - minY) * 0.1;
                maxY += padding;
                minY -= padding;

                int margin = 30;
                int plotWidth = pictureBoxGraph.Width - margin * 2;
                int plotHeight = pictureBoxGraph.Height - margin * 2;

                g.DrawLine(Pens.Black, margin, margin, margin, pictureBoxGraph.Height - margin);
                g.DrawLine(Pens.Black, margin, pictureBoxGraph.Height - margin, pictureBoxGraph.Width - margin, pictureBoxGraph.Height - margin);

                PointF GetScreenPoint(int index, double yValue)
                {
                    float px = margin + (float)index / (values.Length - 1) * plotWidth;
                    float py = (pictureBoxGraph.Height - margin) - (float)((yValue - minY) / (maxY - minY)) * plotHeight;
                    return new PointF(px, py);
                }

                Pen graphPen = new Pen(Color.Blue, 2);
                for (int i = 0; i < values.Length - 1; i++)
                {
                    PointF p1 = GetScreenPoint(i, values[i]);
                    PointF p2 = GetScreenPoint(i + 1, values[i + 1]);
                    g.DrawLine(graphPen, p1, p2);
                }

                for (int i = 0; i < values.Length; i++)
                {
                    PointF p = GetScreenPoint(i, values[i]);
                    g.FillEllipse(Brushes.Red, p.X - 3, p.Y - 3, 6, 6);
                }
            }
            pictureBoxGraph.Image = bmp;
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (lastResult == null || lastResult.Length == 0)
                {
                    MessageBox.Show("Сначала выполните расчет (нажмите 'Выполнить').", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                
                string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "OutPutFileTask4V11.txt");

                using (StreamWriter writer = new StreamWriter(path, false))
                {
                    writer.WriteLine("Результаты табуляции функции:");
                    writer.WriteLine("X\tF(X)");
                    for (int i = 0; i < lastResult.Length; i++)
                    {
                        int x = lastStart + i;
                        writer.WriteLine($"{x}\t{lastResult[i]}");
                    }
                }

                MessageBox.Show($"Файл успешно сохранен по пути:\n{path}", "Сохранение", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении файла: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonHelp_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 4 выполнила студент группы РППб-26-1 Горейко Д.В." +
                            "Программа табулирует функцию и сохраняет результат в файл.", "Справка");
        }
    }
}