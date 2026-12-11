using System;
using System.Windows.Forms;
using Tyuiu.GoreykoDV.Sprint6.Task3.V29.Lib;

namespace Tyuiu.GoreykoDV.Sprint6.Task3.V29
{
    public partial class FormMain : Form
    {
        
        private int[,] sourceMatrix = new int[,]
        {
            { -2, -13, -15, -9, -17 },
            { 3, -20, -15, 27, 18 },
            { -12, -1, -20, 13, 0 },
            { 15, 32, 18, -12, -18 },
            { 16, 5, 3, -5, -8 }
        };

        public FormMain()
        {
            InitializeComponent();
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            dataGridViewMatrix.ColumnCount = 5;
            dataGridViewMatrix.RowCount = 5;

            dataGridViewMatrix.AllowUserToAddRows = false;

            FillGrid(sourceMatrix);
        }

        private void FillGrid(int[,] matrix)
        {
            dataGridViewMatrix.ColumnCount = matrix.GetLength(1);
            dataGridViewMatrix.RowCount = matrix.GetLength(0);

            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                for (int j = 0; j < matrix.GetLength(1); j++)
                {                   
                    dataGridViewMatrix.Rows[i].Cells[j].Value = matrix[i, j];
                }
            }
        }

        private void buttonDone_Click(object sender, EventArgs e)
        {
            try
            {
                DataService ds = new DataService();

                int[,] result = ds.Calculate(sourceMatrix);
                                
                FillGrid(result);

                if (textBoxResult != null)
                {
                    textBoxResult.Text = "Столбец 5: ";
                    for (int i = 0; i < 5; i++)
                    {
                        textBoxResult.Text += result[i, 4] + " ";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonHelp_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 3 выполнила студент группы РППб-26-1 Горейко Д.В.", "Справка");
        }
    }
}