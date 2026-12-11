using System;
using System.Windows.Forms;
using Tyuiu.GoreykoDV.Sprint6.Task1.V21.Lib;

namespace Tyuiu.GoreykoDV.Sprint6.Task1.V21
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private void buttonDone_Click(object sender, EventArgs e)
        {
            try
            {
                DataService ds = new DataService();
                int start = Convert.ToInt32(textBoxStart.Text);
                int stop = Convert.ToInt32(textBoxStop.Text);

                double[] result = ds.GetMassFunction(start, stop);

                textBoxResult.Clear();
                                
                textBoxResult.AppendText("+-------+-------+" + Environment.NewLine);
                textBoxResult.AppendText("|   X   |  f(x) |" + Environment.NewLine);
                textBoxResult.AppendText("+-------+-------+" + Environment.NewLine);
                                
                for (int i = 0; i < result.Length; i++)
                {
                    int x = start + i;
                    double y = result[i];

                    string line = string.Format("| {0, -5} | {1, 5:F2} |", x, y);
                    textBoxResult.AppendText(line + Environment.NewLine);
                }

                textBoxResult.AppendText("+-------+-------+" + Environment.NewLine);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка ввода данных: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        
        private void buttonHelp_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 1 выполнила студент группы РППб-26-1 Горейко Д.В.", "Справка");
        }
    }
}