namespace Tyuiu.GoreykoDV.Sprint6.Task5.V4
{
    partial class FormMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            groupBox1 = new GroupBox();
            groupBox2 = new GroupBox();
            buttonDone = new Button();
            buttonOpenFile = new Button();
            buttonHelp = new Button();
            pictureBoxGraph = new PictureBox();
            label1 = new Label();
            dataGridViewResult = new DataGridView();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxGraph).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(28, 16);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(420, 89);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Условие";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(dataGridViewResult);
            groupBox2.Location = new Point(28, 126);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(208, 439);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Вывод данных";
            // 
            // buttonDone
            // 
            buttonDone.Location = new Point(476, 28);
            buttonDone.Name = "buttonDone";
            buttonDone.Size = new Size(77, 65);
            buttonDone.TabIndex = 2;
            buttonDone.Text = "Выполнить";
            buttonDone.UseVisualStyleBackColor = true;
            buttonDone.Click += this.buttonDone_Click;
            // 
            // buttonOpenFile
            // 
            buttonOpenFile.Location = new Point(588, 28);
            buttonOpenFile.Name = "buttonOpenFile";
            buttonOpenFile.Size = new Size(75, 65);
            buttonOpenFile.TabIndex = 3;
            buttonOpenFile.Text = "Открыть\r\nфайл";
            buttonOpenFile.UseVisualStyleBackColor = true;
            buttonOpenFile.Click += this.buttonOpenFile_Click;
            // 
            // buttonHelp
            // 
            buttonHelp.Location = new Point(700, 28);
            buttonHelp.Name = "buttonHelp";
            buttonHelp.Size = new Size(75, 65);
            buttonHelp.TabIndex = 4;
            buttonHelp.Text = "Справка";
            buttonHelp.UseVisualStyleBackColor = true;
            buttonHelp.Click += this.buttonHelp_Click;
            // 
            // pictureBoxGraph
            // 
            pictureBoxGraph.BorderStyle = BorderStyle.FixedSingle;
            pictureBoxGraph.Location = new Point(272, 137);
            pictureBoxGraph.Name = "pictureBoxGraph";
            pictureBoxGraph.Size = new Size(503, 428);
            pictureBoxGraph.TabIndex = 5;
            pictureBoxGraph.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(11, 18);
            label1.Name = "label1";
            label1.Size = new Size(410, 30);
            label1.TabIndex = 0;
            label1.Text = "Прочитать данные из файла InPutFileTask5V4.txt. Вывести в dataGridView. \r\nВывести все целые числа.. Построить диаграмму по этим значениям.";
            // 
            // dataGridViewResult
            // 
            dataGridViewResult.AllowUserToAddRows = false;
            dataGridViewResult.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewResult.Location = new Point(11, 25);
            dataGridViewResult.Name = "dataGridViewResult";
            dataGridViewResult.ReadOnly = true;
            dataGridViewResult.Size = new Size(191, 408);
            dataGridViewResult.TabIndex = 0;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 577);
            Controls.Add(pictureBoxGraph);
            Controls.Add(buttonHelp);
            Controls.Add(buttonOpenFile);
            Controls.Add(buttonDone);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "FormMain";
            Text = "Спринт 6 | Таск 5 | Вариант 4 | Горейко Д.В.";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBoxGraph).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Label label1;
        private GroupBox groupBox2;
        private Button buttonDone;
        private Button buttonOpenFile;
        private Button buttonHelp;
        private PictureBox pictureBoxGraph;
        private DataGridView dataGridViewResult;
    }
}
