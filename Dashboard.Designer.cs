namespace Hospital_Management_System
{
    partial class Dashboard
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lblcount1 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.lblcount2 = new System.Windows.Forms.Label();
            this.panel4 = new System.Windows.Forms.Panel();
            this.lblcount3 = new System.Windows.Forms.Label();
            this.panel5 = new System.Windows.Forms.Panel();
            this.lblcount4 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel4.SuspendLayout();
            this.panel5.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.SeaGreen;
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(878, 100);
            this.panel1.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft YaHei UI", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(168, 29);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(504, 44);
            this.label1.TabIndex = 0;
            this.label1.Text = "Life Care Hospital Dashboard";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.MediumAquamarine;
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel2.Controls.Add(this.lblcount1);
            this.panel2.Location = new System.Drawing.Point(35, 155);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(249, 222);
            this.panel2.TabIndex = 1;
            this.panel2.Paint += new System.Windows.Forms.PaintEventHandler(this.panel2_Paint);
            // 
            // lblcount1
            // 
            this.lblcount1.AutoSize = true;
            this.lblcount1.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblcount1.Location = new System.Drawing.Point(34, 110);
            this.lblcount1.Name = "lblcount1";
            this.lblcount1.Size = new System.Drawing.Size(24, 27);
            this.lblcount1.TabIndex = 1;
            this.lblcount1.Text = "0";
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.MediumAquamarine;
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel3.Controls.Add(this.lblcount2);
            this.panel3.Location = new System.Drawing.Point(319, 155);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(249, 222);
            this.panel3.TabIndex = 2;
            this.panel3.Paint += new System.Windows.Forms.PaintEventHandler(this.panel3_Paint);
            // 
            // lblcount2
            // 
            this.lblcount2.AutoSize = true;
            this.lblcount2.Location = new System.Drawing.Point(47, 110);
            this.lblcount2.Name = "lblcount2";
            this.lblcount2.Size = new System.Drawing.Size(14, 16);
            this.lblcount2.TabIndex = 3;
            this.lblcount2.Text = "0";
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.MediumAquamarine;
            this.panel4.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel4.Controls.Add(this.lblcount3);
            this.panel4.Location = new System.Drawing.Point(603, 155);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(249, 222);
            this.panel4.TabIndex = 2;
            // 
            // lblcount3
            // 
            this.lblcount3.AutoSize = true;
            this.lblcount3.Location = new System.Drawing.Point(47, 110);
            this.lblcount3.Name = "lblcount3";
            this.lblcount3.Size = new System.Drawing.Size(14, 16);
            this.lblcount3.TabIndex = 5;
            this.lblcount3.Text = "0";
            // 
            // panel5
            // 
            this.panel5.BackColor = System.Drawing.Color.MediumAquamarine;
            this.panel5.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel5.Controls.Add(this.lblcount4);
            this.panel5.Location = new System.Drawing.Point(35, 414);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(249, 218);
            this.panel5.TabIndex = 3;
            // 
            // lblcount4
            // 
            this.lblcount4.AutoSize = true;
            this.lblcount4.Location = new System.Drawing.Point(34, 109);
            this.lblcount4.Name = "lblcount4";
            this.lblcount4.Size = new System.Drawing.Size(14, 16);
            this.lblcount4.TabIndex = 7;
            this.lblcount4.Text = "0";
            // 
            // Dashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(878, 697);
            this.Controls.Add(this.panel5);
            this.Controls.Add(this.panel4);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Name = "Dashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Dashboard";
            this.Load += new System.EventHandler(this.Dashboard_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.panel5.ResumeLayout(false);
            this.panel5.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label lblcount1;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label lblcount2;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Label lblcount3;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Label lblcount4;
    }
}