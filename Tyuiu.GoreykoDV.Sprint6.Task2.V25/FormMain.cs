using System;
using System.Drawing; 
using System.Drawing.Drawing2D; 
using System.Linq; 
using System.Windows.Forms;
using Tyuiu.GoreykoDV.Sprint6.Task2.V25.Lib;

namespace Tyuiu.GoreykoDV.Sprint6.Task2.V25
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            dataGridViewResult.Rows.Clear();
            if (dataGridViewResult.Columns.Count == 0)
            {
                dataGridViewResult.Columns.Add("ColumnX", "X");
                dataGridViewResult.Columns.Add("ColumnY", "F(X)");
            }
            dataGridViewResult.ReadOnly = true;
            dataGridViewResult.AllowUserToAddRows = false;
        }

        private void buttonDone_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(textBoxStart.Text) || string.IsNullOrWhiteSpace(textBoxStop.Text))
                {
                    MessageBox.Show("Введите значения начала и конца диапазона.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DataService ds = new DataService();
                int start = Convert.ToInt32(textBoxStart.Text);
                int stop = Convert.ToInt32(textBoxStop.Text);

                if (start > stop)
                {
                    MessageBox.Show("Начальное значение не может быть больше конечного.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                double[] result = ds.GetMassFunction(start, stop);

                dataGridViewResult.Rows.Clear();
                for (int i = 0; i < result.Length; i++)
                {
                    dataGridViewResult.Rows.Add(start + i, result[i]);
                }

                DrawGraph(result, start);
            }
            catch (FormatException)
            {
                MessageBox.Show("Ошибка формата данных. Введите целые числа.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

                Pen gridPen = new Pen(Color.LightGray, 1);
                for (int i = 0; i <= 4; i++) 
                {
                    float y = margin + (float)i / 4 * plotHeight;
                    g.DrawLine(gridPen, margin, y, pictureBoxGraph.Width - margin, y);
                }

                Pen graphPen = new Pen(Color.Blue, 2);
                for (int i = 0; i < values.Length - 1; i++)
                {
                    PointF p1 = GetScreenPoint(i, values[i]);
                    PointF p2 = GetScreenPoint(i + 1, values[i + 1]);
                    g.DrawLine(graphPen, p1, p2);
                }

                Brush pointBrush = Brushes.Red;
                for (int i = 0; i < values.Length; i++)
                {
                    PointF p = GetScreenPoint(i, values[i]);
                    g.FillEllipse(pointBrush, p.X - 3, p.Y - 3, 6, 6);
                }

                Font font = new Font("Arial", 8);
                g.DrawString("Y", font, Brushes.Black, 5, 5);
                g.DrawString("X", font, Brushes.Black, pictureBoxGraph.Width - 15, pictureBoxGraph.Height - 15);
            }
                        
            pictureBoxGraph.Image = bmp;
        }

        private void buttonHelp_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 2 выполнила студент группы РППб-26-1 Горейко Д.В.", "Справка");
        }
    }
}