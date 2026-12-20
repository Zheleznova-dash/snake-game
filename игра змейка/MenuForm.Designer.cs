namespace игра_змейка
{
    partial class MenuForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.Start = new System.Windows.Forms.Button();
            this.Levels = new System.Windows.Forms.Button();
            this.Exit = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // Start
            // 
            this.Start.Location = new System.Drawing.Point(128, 114);
            this.Start.Name = "Start";
            this.Start.Size = new System.Drawing.Size(121, 30);
            this.Start.TabIndex = 6;
            this.Start.Text = "Старт";
            this.Start.UseVisualStyleBackColor = true;
            this.Start.Click += new System.EventHandler(this.Start_Click);
            // 
            // Levels
            // 
            this.Levels.Location = new System.Drawing.Point(128, 176);
            this.Levels.Name = "Levels";
            this.Levels.Size = new System.Drawing.Size(121, 31);
            this.Levels.TabIndex = 7;
            this.Levels.Text = "Уровни";
            this.Levels.UseVisualStyleBackColor = true;
            this.Levels.Click += new System.EventHandler(this.Levels_Click);
            // 
            // Exit
            // 
            this.Exit.Location = new System.Drawing.Point(128, 239);
            this.Exit.Name = "Exit";
            this.Exit.Size = new System.Drawing.Size(121, 31);
            this.Exit.TabIndex = 8;
            this.Exit.Text = "Выход";
            this.Exit.UseVisualStyleBackColor = true;
            this.Exit.Click += new System.EventHandler(this.Exit_Click);
            // 
            // MenuForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.ClientSize = new System.Drawing.Size(428, 372);
            this.Controls.Add(this.Exit);
            this.Controls.Add(this.Levels);
            this.Controls.Add(this.Start);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Name = "MenuForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Змейка-Меню";
            this.Load += new System.EventHandler(this.MenuForm_Load);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button Start;
        private System.Windows.Forms.Button Levels;
        private System.Windows.Forms.Button Exit;
    }
}