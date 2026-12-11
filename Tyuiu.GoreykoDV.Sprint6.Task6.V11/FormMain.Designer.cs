namespace Tyuiu.GoreykoDV.Sprint6.Task6.V11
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
            label1 = new Label();
            buttonOpenFile = new Button();
            buttonDone = new Button();
            buttonHelp = new Button();
            groupBox2 = new GroupBox();
            groupBox3 = new GroupBox();
            textBoxIn = new TextBox();
            textBoxOut = new TextBox();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(19, 78);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(769, 74);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Условие";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 18);
            label1.Name = "label1";
            label1.Size = new Size(735, 30);
            label1.TabIndex = 0;
            label1.Text = resources.GetString("label1.Text");
            // 
            // buttonOpenFile
            // 
            buttonOpenFile.BackgroundImage = Properties.Resources.open;
            buttonOpenFile.BackgroundImageLayout = ImageLayout.Zoom;
            buttonOpenFile.Location = new Point(19, 10);
            buttonOpenFile.Name = "buttonOpenFile";
            buttonOpenFile.Size = new Size(65, 62);
            buttonOpenFile.TabIndex = 1;
            buttonOpenFile.UseVisualStyleBackColor = true;
            buttonOpenFile.Click += this.buttonOpenFile_Click;
            // 
            // buttonDone
            // 
            buttonDone.BackgroundImage = Properties.Resources.fil;
            buttonDone.BackgroundImageLayout = ImageLayout.Zoom;
            buttonDone.Location = new Point(117, 10);
            buttonDone.Name = "buttonDone";
            buttonDone.Size = new Size(65, 62);
            buttonDone.TabIndex = 2;
            buttonDone.UseVisualStyleBackColor = true;
            buttonDone.Click += this.buttonDone_Click;
            // 
            // buttonHelp
            // 
            buttonHelp.BackgroundImage = Properties.Resources._25333;
            buttonHelp.BackgroundImageLayout = ImageLayout.Zoom;
            buttonHelp.Location = new Point(724, 12);
            buttonHelp.Name = "buttonHelp";
            buttonHelp.Size = new Size(64, 60);
            buttonHelp.TabIndex = 3;
            buttonHelp.UseVisualStyleBackColor = true;
            buttonHelp.Click += this.buttonHelp_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(textBoxIn);
            groupBox2.Location = new Point(19, 173);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(368, 360);
            groupBox2.TabIndex = 4;
            groupBox2.TabStop = false;
            groupBox2.Text = "Ввод";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(textBoxOut);
            groupBox3.Location = new Point(423, 173);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(365, 360);
            groupBox3.TabIndex = 5;
            groupBox3.TabStop = false;
            groupBox3.Text = "Вывод";
            // 
            // textBoxIn
            // 
            textBoxIn.Location = new Point(15, 28);
            textBoxIn.Multiline = true;
            textBoxIn.Name = "textBoxIn";
            textBoxIn.ReadOnly = true;
            textBoxIn.ScrollBars = ScrollBars.Vertical;
            textBoxIn.Size = new Size(347, 326);
            textBoxIn.TabIndex = 0;
            // 
            // textBoxOut
            // 
            textBoxOut.Location = new Point(12, 28);
            textBoxOut.Multiline = true;
            textBoxOut.Name = "textBoxOut";
            textBoxOut.ReadOnly = true;
            textBoxOut.ScrollBars = ScrollBars.Vertical;
            textBoxOut.Size = new Size(347, 326);
            textBoxOut.TabIndex = 1;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 562);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(buttonHelp);
            Controls.Add(buttonDone);
            Controls.Add(buttonOpenFile);
            Controls.Add(groupBox1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 6 | Вариант 11 | Горейко Д.В.";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Label label1;
        private Button buttonOpenFile;
        private Button buttonDone;
        private Button buttonHelp;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private TextBox textBoxIn;
        private TextBox textBoxOut;
    }
}
