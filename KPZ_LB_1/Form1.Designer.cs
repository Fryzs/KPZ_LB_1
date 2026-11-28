namespace KPZ_LB_1
{
    partial class Form1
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
            lblLog = new System.Windows.Forms.Label();
            lblRace = new System.Windows.Forms.Label();
            lblClass = new System.Windows.Forms.Label();
            comboBox1 = new ComboBox();
            comboBox2 = new ComboBox();
            button1 = new Button();
            textBox1 = new TextBox();
            SuspendLayout();
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Mage", "Warrior", "Archer" });
            comboBox1.Location = new System.Drawing.Point(20, 40);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new System.Drawing.Size(200, 23);
            comboBox1.TabIndex = 0;
            // 
            // comboBox2
            // 
            comboBox2.FormattingEnabled = true;
            comboBox2.Items.AddRange(new object[] { "Human", "Elf", "Orc" });
            comboBox2.Location = new System.Drawing.Point(240, 40);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new System.Drawing.Size(200, 23);
            comboBox2.TabIndex = 1;
            // 
            // button1
            // 
            button1.Location = new System.Drawing.Point(460, 37);
            button1.Name = "button1";
            button1.Size = new System.Drawing.Size(160, 30);
            button1.TabIndex = 2;
            button1.Text = "Створити";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new System.Drawing.Point(20, 106);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.BackColor = System.Drawing.Color.White;
            textBox1.ReadOnly = true;
            textBox1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            textBox1.ScrollBars = ScrollBars.Vertical;
            textBox1.Size = new System.Drawing.Size(600, 234);
            textBox1.TabIndex = 3;
            // 
            // lblClass
            // 
            lblClass.AutoSize = true;
            lblClass.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblClass.Location = new System.Drawing.Point(20, 18);
            lblClass.Name = "lblClass";
            lblClass.Text = "Клас героя";
            // 
            // lblRace
            // 
            lblRace.AutoSize = true;
            lblRace.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblRace.Location = new System.Drawing.Point(240, 18);
            lblRace.Name = "lblRace";
            lblRace.Text = "Раса";
            // 
            // lblLog
            // 
            lblLog.AutoSize = true;
            lblLog.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblLog.Location = new System.Drawing.Point(20, 84);
            lblLog.Name = "lblLog";
            lblLog.Text = "Створені герої";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(640, 360);
            Controls.Add(lblLog);
            Controls.Add(lblRace);
            Controls.Add(lblClass);
            Controls.Add(textBox1);
            Controls.Add(button1);
            Controls.Add(comboBox2);
            Controls.Add(comboBox1);
            Name = "Form1";
            Text = "Створення героїв";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private System.Windows.Forms.Label lblLog;
        private System.Windows.Forms.Label lblRace;
        private System.Windows.Forms.Label lblClass;

        private ComboBox comboBox1;
        private ComboBox comboBox2;
        private Button button1;
        private TextBox textBox1;
    }
}
