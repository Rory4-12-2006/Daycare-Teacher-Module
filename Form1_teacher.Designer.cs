namespace DayCareCenter
{
    partial class Form1_teacher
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
            this.lblWelcome = new System.Windows.Forms.Label();
            this.btnManageAttendance = new System.Windows.Forms.Button();
            this.btnDailyReports = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblWelcome
            // 
            this.lblWelcome.Font = new System.Drawing.Font("Microsoft YaHei", 20F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWelcome.ForeColor = System.Drawing.Color.IndianRed;
            this.lblWelcome.Location = new System.Drawing.Point(362, 98);
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(611, 104);
            this.lblWelcome.TabIndex = 0;
            this.lblWelcome.Text = "Welcome Teacher!";
            // 
            // btnManageAttendance
            // 
            this.btnManageAttendance.Font = new System.Drawing.Font("Microsoft YaHei", 16F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnManageAttendance.Location = new System.Drawing.Point(349, 216);
            this.btnManageAttendance.Name = "btnManageAttendance";
            this.btnManageAttendance.Size = new System.Drawing.Size(428, 92);
            this.btnManageAttendance.TabIndex = 1;
            this.btnManageAttendance.Text = "Manage Attendance";
            this.btnManageAttendance.UseVisualStyleBackColor = true;
            this.btnManageAttendance.Click += new System.EventHandler(this.btnManageAttendance_Click);
            // 
            // btnDailyReports
            // 
            this.btnDailyReports.Font = new System.Drawing.Font("Microsoft YaHei", 16F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDailyReports.Location = new System.Drawing.Point(386, 337);
            this.btnDailyReports.Name = "btnDailyReports";
            this.btnDailyReports.Size = new System.Drawing.Size(342, 58);
            this.btnDailyReports.TabIndex = 2;
            this.btnDailyReports.Text = "Daily Reports";
            this.btnDailyReports.UseVisualStyleBackColor = true;
            this.btnDailyReports.Click += new System.EventHandler(this.btnDailyReports_Click);
            // 
            // btnLogout
            // 
            this.btnLogout.Font = new System.Drawing.Font("Leelawadee UI", 16F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogout.Location = new System.Drawing.Point(45, 569);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(201, 61);
            this.btnLogout.TabIndex = 3;
            this.btnLogout.Text = "Log Out";
            this.btnLogout.UseVisualStyleBackColor = true;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // Form1_teacher
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1211, 689);
            this.Controls.Add(this.btnLogout);
            this.Controls.Add(this.btnDailyReports);
            this.Controls.Add(this.btnManageAttendance);
            this.Controls.Add(this.lblWelcome);
            this.Name = "Form1_teacher";
            this.Text = "Teacher Dashboard";
            this.Load += new System.EventHandler(this.Form1_teacher_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Button btnManageAttendance;
        private System.Windows.Forms.Button btnDailyReports;
        private System.Windows.Forms.Button btnLogout;
    }
}

