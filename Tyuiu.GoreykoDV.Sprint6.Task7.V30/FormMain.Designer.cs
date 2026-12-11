namespace Tyuiu.GoreykoDV.Sprint6.Task7.V30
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            groupBox1 = new GroupBox();
            groupBox2 = new GroupBox();
            groupBox3 = new GroupBox();
            label1 = new Label();
            buttonOpenFile = new Button();
            buttonDone = new Button();
            buttonSaveFile = new Button();
            buttonHelp = new Button();
            dataGridViewIn = new DataGridView();
            dataGridViewOut = new DataGridView();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewIn).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewOut).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(19, 70);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(927, 100);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Условие";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(dataGridViewIn);
            groupBox2.Location = new Point(12, 173);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(428, 432);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Ввод";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(dataGridViewOut);
            groupBox3.Location = new Point(511, 173);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(428, 432);
            groupBox3.TabIndex = 2;
            groupBox3.TabStop = false;
            groupBox3.Text = "Вывод";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(7, 22);
            label1.Name = "label1";
            label1.Size = new Size(833, 45);
            label1.TabIndex = 0;
            label1.Text = resources.GetString("label1.Text");
            // 
            // buttonOpenFile
            // 
            buttonOpenFile.BackgroundImage = Properties.Resources.open;
            buttonOpenFile.BackgroundImageLayout = ImageLayout.Zoom;
            buttonOpenFile.Location = new Point(24, 6);
            buttonOpenFile.Name = "buttonOpenFile";
            buttonOpenFile.Size = new Size(75, 58);
            buttonOpenFile.TabIndex = 3;
            buttonOpenFile.UseVisualStyleBackColor = true;
            buttonOpenFile.Click += this.buttonOpenFile_Click;
            // 
            // buttonDone
            // 
            buttonDone.BackgroundImage = Properties.Resources.fil;
            buttonDone.BackgroundImageLayout = ImageLayout.Zoom;
            buttonDone.Location = new Point(105, 6);
            buttonDone.Name = "buttonDone";
            buttonDone.Size = new Size(66, 58);
            buttonDone.TabIndex = 4;
            buttonDone.UseVisualStyleBackColor = true;
            buttonDone.Click += this.buttonDone_Click;
            // 
            // buttonSaveFile
            // 
            buttonSaveFile.BackgroundImage = Properties.Resources.Save;
            buttonSaveFile.BackgroundImageLayout = ImageLayout.Zoom;
            buttonSaveFile.Location = new Point(177, 6);
            buttonSaveFile.Name = "buttonSaveFile";
            buttonSaveFile.Size = new Size(62, 58);
            buttonSaveFile.TabIndex = 5;
            buttonSaveFile.UseVisualStyleBackColor = true;
            buttonSaveFile.Click += this.buttonSaveFile_Click;
            // 
            // buttonHelp
            // 
            buttonHelp.BackgroundImage = Properties.Resources._25333;
            buttonHelp.BackgroundImageLayout = ImageLayout.Zoom;
            buttonHelp.Location = new Point(872, 6);
            buttonHelp.Name = "buttonHelp";
            buttonHelp.Size = new Size(62, 58);
            buttonHelp.TabIndex = 6;
            buttonHelp.UseVisualStyleBackColor = true;
            buttonHelp.Click += this.buttonHelp_Click;
            // 
            // dataGridViewIn
            // 
            dataGridViewIn.AllowUserToAddRows = false;
            dataGridViewIn.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewIn.Location = new Point(13, 22);
            dataGridViewIn.Name = "dataGridViewIn";
            dataGridViewIn.ReadOnly = true;
            dataGridViewIn.Size = new Size(401, 389);
            dataGridViewIn.TabIndex = 0;
            // 
            // dataGridViewOut
            // 
            dataGridViewOut.AllowUserToAddRows = false;
            dataGridViewOut.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewOut.Location = new Point(21, 22);
            dataGridViewOut.Name = "dataGridViewOut";
            dataGridViewOut.ReadOnly = true;
            dataGridViewOut.Size = new Size(401, 389);
            dataGridViewOut.TabIndex = 1;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(951, 617);
            Controls.Add(buttonHelp);
            Controls.Add(buttonSaveFile);
            Controls.Add(buttonDone);
            Controls.Add(buttonOpenFile);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "FormMain";
            Text = "Спринт 6 | Таск 7 | Вариант 30 | Горейко Д.В.";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewIn).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewOut).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Label label1;
        private GroupBox groupBox2;
        private DataGridView dataGridViewIn;
        private GroupBox groupBox3;
        private DataGridView dataGridViewOut;
        private Button buttonOpenFile;
        private Button buttonDone;
        private Button buttonSaveFile;
        private Button buttonHelp;
    }
}
