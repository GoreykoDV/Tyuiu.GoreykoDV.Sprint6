using System; 
using System.Windows.Forms;
using Tyuiu.GoreykoDV.Sprint6.Task0.V9.Lib;

namespace Tyuiu.GoreykoDV.Sprint6.Task0.V9
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private void buttonDone_Click(object sender, EventArgs e)
        {
            DataService ds = new DataService();
            try
            {

                textBoxResult.Text = Convert.ToString(ds.Calculate(Convert.ToInt32(textBoxVarX.Text)));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка ввода данных: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void textBoxVarX_KeyPress(object sender, EventArgs e)
        {

        }

        

        private void buttonHelp_Click_1(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 0 выполнила студент группы РППб-26-1 Горейко Д.В. ", "Сообщение");
        }
    }
}