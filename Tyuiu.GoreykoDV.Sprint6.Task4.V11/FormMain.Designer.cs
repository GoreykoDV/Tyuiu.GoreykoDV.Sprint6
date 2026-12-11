namespace Tyuiu.GoreykoDV.Sprint6.Task4.V11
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
            buttonDone = new Button();
            buttonSave = new Button();
            buttonHelp = new Button();
            groupBox3 = new GroupBox();
            textBoxResult = new TextBox();
            pictureBoxGraph = new PictureBox();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxGraph).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(39, 20);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(438, 65);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Условие";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(14, 19);
            label1.Name = "label1";
            label1.Size = new Size(379, 15);
            label1.TabIndex = 0;
            label1.Text = "Написать программу, которая выводит таблицу значений функции";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(textBoxStop);
            groupBox2.Controls.Add(label3);
            groupBox2.Controls.Add(textBoxStart);
            groupBox2.Controls.Add(label2);
            groupBox2.Location = new Point(507, 20);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(246, 65);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Ввод данных";
            // 
            // textBoxStop
            // 
            textBoxStop.Location = new Point(140, 36);
            textBoxStop.Name = "textBoxStop";
            textBoxStop.Size = new Size(100, 23);
            textBoxStop.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(140, 19);
            label3.Name = "label3";
            label3.Size = new Size(72, 15);
            label3.TabIndex = 2;
            label3.Text = "Конец шага";
            // 
            // textBoxStart
            // 
            textBoxStart.Location = new Point(10, 36);
            textBoxStart.Name = "textBoxStart";
            textBoxStart.Size = new Size(100, 23);
            textBoxStart.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(10, 19);
            label2.Name = "label2";
            label2.Size = new Size(69, 15);
            label2.TabIndex = 0;
            label2.Text = "Старт шага";
            // 
            // buttonDone
            // 
            buttonDone.Location = new Point(778, 31);
            buttonDone.Name = "buttonDone";
            buttonDone.Size = new Size(82, 54);
            buttonDone.TabIndex = 2;
            buttonDone.Text = "Выполнить";
            buttonDone.UseVisualStyleBackColor = true;
            buttonDone.Click += buttonDone_Click;
            // 
            // buttonSave
            // 
            buttonSave.Location = new Point(892, 31);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(75, 54);
            buttonSave.TabIndex = 3;
            buttonSave.Text = "Сохранить";
            buttonSave.UseVisualStyleBackColor = true;
            buttonSave.Click += buttonSave_Click;
            // 
            // buttonHelp
            // 
            buttonHelp.Location = new Point(1090, 31);
            buttonHelp.Name = "buttonHelp";
            buttonHelp.Size = new Size(75, 54);
            buttonHelp.TabIndex = 4;
            buttonHelp.Text = "Справка";
            buttonHelp.UseVisualStyleBackColor = true;
            buttonHelp.Click += buttonHelp_Click;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(textBoxResult);
            groupBox3.Location = new Point(39, 107);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(200, 539);
            groupBox3.TabIndex = 5;
            groupBox3.TabStop = false;
            groupBox3.Text = "Вывод:";
            // 
            // textBoxResult
            // 
            textBoxResult.Location = new Point(8, 19);
            textBoxResult.Multiline = true;
            textBoxResult.Name = "textBoxResult";
            textBoxResult.ReadOnly = true;
            textBoxResult.ScrollBars = ScrollBars.Vertical;
            textBoxResult.Size = new Size(186, 502);
            textBoxResult.TabIndex = 0;
            // 
            // pictureBoxGraph
            // 
            pictureBoxGraph.BorderStyle = BorderStyle.FixedSingle;
            pictureBoxGraph.Location = new Point(266, 120);
            pictureBoxGraph.Name = "pictureBoxGraph";
            pictureBoxGraph.Size = new Size(899, 526);
            pictureBoxGraph.TabIndex = 6;
            pictureBoxGraph.TabStop = false;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1177, 686);
            Controls.Add(pictureBoxGraph);
            Controls.Add(groupBox3);
            Controls.Add(buttonHelp);
            Controls.Add(buttonSave);
            Controls.Add(buttonDone);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "FormMain";
            Text = "Спринт 6 | Таск 4 | Вариант 11 | Горейко Д.В.";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxGraph).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Label label1;
        private GroupBox groupBox2;
        private Label label2;
        private Button buttonDone;
        private Button buttonSave;
        private Button buttonHelp;
        private TextBox textBoxStop;
        private Label label3;
        private TextBox textBoxStart;
        private GroupBox groupBox3;
        private TextBox textBoxResult;
        private PictureBox pictureBoxGraph;
    }
}
