namespace Tyuiu.GoreykoDV.Sprint6.Task2.V25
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
            label1 = new Label();
            groupBox2 = new GroupBox();
            textBoxStop = new TextBox();
            label3 = new Label();
            textBoxStart = new TextBox();
            label2 = new Label();
            groupBox3 = new GroupBox();
            pictureBoxGraph = new PictureBox();
            dataGridViewResult = new DataGridView();
            ColumnX = new DataGridViewTextBoxColumn();
            ColumnY = new DataGridViewTextBoxColumn();
            label4 = new Label();
            buttonHelp = new Button();
            buttonDone = new Button();
            fileSystemWatcher1 = new FileSystemWatcher();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxGraph).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult).BeginInit();
            ((System.ComponentModel.ISupportInitialize)fileSystemWatcher1).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(31, 44);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(357, 221);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Условие";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(21, 36);
            label1.Name = "label1";
            label1.Size = new Size(275, 30);
            label1.TabIndex = 0;
            label1.Text = "Написать программу, которая выводит таблицу \r\nзначений функции";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(textBoxStop);
            groupBox2.Controls.Add(label3);
            groupBox2.Controls.Add(textBoxStart);
            groupBox2.Controls.Add(label2);
            groupBox2.Location = new Point(31, 353);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(357, 85);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Ввод данных";
            // 
            // textBoxStop
            // 
            textBoxStop.Location = new Point(199, 46);
            textBoxStop.Name = "textBoxStop";
            textBoxStop.Size = new Size(100, 23);
            textBoxStop.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(197, 18);
            label3.Name = "label3";
            label3.Size = new Size(72, 15);
            label3.TabIndex = 2;
            label3.Text = "Конец шага";
            // 
            // textBoxStart
            // 
            textBoxStart.Location = new Point(14, 46);
            textBoxStart.Name = "textBoxStart";
            textBoxStart.Size = new Size(100, 23);
            textBoxStart.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 18);
            label2.Name = "label2";
            label2.Size = new Size(69, 15);
            label2.TabIndex = 0;
            label2.Text = "Старт шага";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(pictureBoxGraph);
            groupBox3.Controls.Add(dataGridViewResult);
            groupBox3.Controls.Add(label4);
            groupBox3.Location = new Point(454, 44);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(653, 308);
            groupBox3.TabIndex = 2;
            groupBox3.TabStop = false;
            groupBox3.Text = "Вывод данных";
            // 
            // pictureBoxGraph
            // 
            pictureBoxGraph.BorderStyle = BorderStyle.FixedSingle;
            pictureBoxGraph.Location = new Point(277, 54);
            pictureBoxGraph.Name = "pictureBoxGraph";
            pictureBoxGraph.Size = new Size(360, 248);
            pictureBoxGraph.TabIndex = 2;
            pictureBoxGraph.TabStop = false;
            // 
            // dataGridViewResult
            // 
            dataGridViewResult.AllowUserToAddRows = false;
            dataGridViewResult.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewResult.Columns.AddRange(new DataGridViewColumn[] { ColumnX, ColumnY });
            dataGridViewResult.Location = new Point(8, 57);
            dataGridViewResult.Name = "dataGridViewResult";
            dataGridViewResult.Size = new Size(243, 245);
            dataGridViewResult.TabIndex = 1;
            // 
            // ColumnX
            // 
            ColumnX.HeaderText = "X";
            ColumnX.Name = "ColumnX";
            // 
            // ColumnY
            // 
            ColumnY.HeaderText = "F(X)";
            ColumnY.Name = "ColumnY";
            ColumnY.ReadOnly = true;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(8, 25);
            label4.Name = "label4";
            label4.Size = new Size(60, 15);
            label4.TabIndex = 0;
            label4.Text = "Результат";
            // 
            // buttonHelp
            // 
            buttonHelp.Location = new Point(426, 378);
            buttonHelp.Name = "buttonHelp";
            buttonHelp.Size = new Size(86, 60);
            buttonHelp.TabIndex = 3;
            buttonHelp.Text = "Справка";
            buttonHelp.UseVisualStyleBackColor = true;
            buttonHelp.Click += buttonHelp_Click;
            // 
            // buttonDone
            // 
            buttonDone.Location = new Point(549, 378);
            buttonDone.Name = "buttonDone";
            buttonDone.Size = new Size(138, 60);
            buttonDone.TabIndex = 4;
            buttonDone.Text = "Выполнить";
            buttonDone.UseVisualStyleBackColor = true;
            buttonDone.Click += buttonDone_Click;
            // 
            // fileSystemWatcher1
            // 
            fileSystemWatcher1.EnableRaisingEvents = true;
            fileSystemWatcher1.SynchronizingObject = this;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1119, 450);
            Controls.Add(buttonDone);
            Controls.Add(buttonHelp);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 2 | Вариант 25 | Горейко Д.В.";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxGraph).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult).EndInit();
            ((System.ComponentModel.ISupportInitialize)fileSystemWatcher1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Label label1;
        private GroupBox groupBox2;
        private Label label2;
        private TextBox textBoxStop;
        private Label label3;
        private TextBox textBoxStart;
        private GroupBox groupBox3;
        private DataGridView dataGridViewResult;
        private Label label4;
        private Button buttonHelp;
        private Button buttonDone;
        private FileSystemWatcher fileSystemWatcher1;
        private PictureBox pictureBoxGraph;
        private DataGridViewTextBoxColumn ColumnX;
        private DataGridViewTextBoxColumn ColumnY;
    }
}
