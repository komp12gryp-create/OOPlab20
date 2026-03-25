namespace OOPlab20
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
            lblHours = new Label();
            txtHours = new TextBox();
            lblMinutes = new Label();
            txtMinutes = new TextBox();
            btnConvert = new Button();
            txtOutput = new TextBox();
            SuspendLayout();
            // 
            // lblHours
            // 
            lblHours.AutoSize = true;
            lblHours.Location = new Point(15, 18);
            lblHours.Name = "lblHours";
            lblHours.Size = new Size(52, 15);
            lblHours.TabIndex = 0;
            lblHours.Text = "Години:";
            // 
            // txtHours
            // 
            txtHours.Location = new Point(80, 15);
            txtHours.Name = "txtHours";
            txtHours.Size = new Size(80, 23);
            txtHours.TabIndex = 1;
            txtHours.Text = "1";
            // 
            // lblMinutes
            // 
            lblMinutes.AutoSize = true;
            lblMinutes.Location = new Point(180, 18);
            lblMinutes.Name = "lblMinutes";
            lblMinutes.Size = new Size(56, 15);
            lblMinutes.TabIndex = 2;
            lblMinutes.Text = "Хвилини:";
            // 
            // txtMinutes
            // 
            txtMinutes.Location = new Point(245, 15);
            txtMinutes.Name = "txtMinutes";
            txtMinutes.Size = new Size(80, 23);
            txtMinutes.TabIndex = 3;
            txtMinutes.Text = "30";
            // 
            // btnConvert
            // 
            btnConvert.Location = new Point(15, 55);
            btnConvert.Name = "btnConvert";
            btnConvert.Size = new Size(310, 30);
            btnConvert.TabIndex = 4;
            btnConvert.Text = "Перевести в секунди";
            btnConvert.UseVisualStyleBackColor = true;
            btnConvert.Click += new EventHandler(btnConvert_Click);
            // 
            // txtOutput
            // 
            txtOutput.Location = new Point(15, 100);
            txtOutput.Multiline = true;
            txtOutput.Name = "txtOutput";
            txtOutput.ReadOnly = true;
            txtOutput.ScrollBars = ScrollBars.Both;
            txtOutput.Size = new Size(555, 340);
            txtOutput.TabIndex = 5;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(584, 461);
            Controls.Add(lblHours);
            Controls.Add(txtHours);
            Controls.Add(lblMinutes);
            Controls.Add(txtMinutes);
            Controls.Add(btnConvert);
            Controls.Add(txtOutput);
            Name = "Form1";
            Text = "Лабораторна 20 – Години та хвилини в секунди";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblHours;
        private TextBox txtHours;
        private Label lblMinutes;
        private TextBox txtMinutes;
        private Button btnConvert;
        private TextBox txtOutput;
    }
}
