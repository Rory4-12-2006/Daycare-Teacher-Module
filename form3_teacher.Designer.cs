namespace DayCareCenter
{
    partial class form3_teacher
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
            this.lblPageTitle = new System.Windows.Forms.Label();
            this.lblSelectChild = new System.Windows.Forms.Label();
            this.lblMood = new System.Windows.Forms.Label();
            this.lblMealHeader = new System.Windows.Forms.Label();
            this.lblNotes = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.cmbChildName = new System.Windows.Forms.ComboBox();
            this.btnBack = new System.Windows.Forms.Button();
            this.btnSubmit = new System.Windows.Forms.Button();
            this.txtActivityNotes = new System.Windows.Forms.TextBox();
            this.cmbMood = new System.Windows.Forms.ComboBox();
            this.cmbProtein = new System.Windows.Forms.ComboBox();
            this.lblNapHeader = new System.Windows.Forms.Label();
            this.lblNapStart = new System.Windows.Forms.Label();
            this.lblNapEnd = new System.Windows.Forms.Label();
            this.dtpNapStart = new System.Windows.Forms.DateTimePicker();
            this.dtpNapEnd = new System.Windows.Forms.DateTimePicker();
            this.dtpReportDate = new System.Windows.Forms.DateTimePicker();
            this.lblDateLabel = new System.Windows.Forms.Label();
            this.lblProtein = new System.Windows.Forms.Label();
            this.lblFruitsVeg = new System.Windows.Forms.Label();
            this.lblCarbs = new System.Windows.Forms.Label();
            this.cmbCarbs = new System.Windows.Forms.ComboBox();
            this.cmbFruitsVeg = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // 
            // lblPageTitle
            // 
            this.lblPageTitle.AutoSize = true;
            this.lblPageTitle.Font = new System.Drawing.Font("Microsoft YaHei", 20F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPageTitle.ForeColor = System.Drawing.Color.Brown;
            this.lblPageTitle.Location = new System.Drawing.Point(370, 37);
            this.lblPageTitle.Name = "lblPageTitle";
            this.lblPageTitle.Size = new System.Drawing.Size(274, 52);
            this.lblPageTitle.TabIndex = 0;
            this.lblPageTitle.Text = "Daily Report";
            // 
            // lblSelectChild
            // 
            this.lblSelectChild.AutoSize = true;
            this.lblSelectChild.Font = new System.Drawing.Font("Microsoft YaHei", 16F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSelectChild.Location = new System.Drawing.Point(39, 133);
            this.lblSelectChild.Name = "lblSelectChild";
            this.lblSelectChild.Size = new System.Drawing.Size(234, 42);
            this.lblSelectChild.TabIndex = 1;
            this.lblSelectChild.Text = "Select a Child";
            // 
            // lblMood
            // 
            this.lblMood.AutoSize = true;
            this.lblMood.Font = new System.Drawing.Font("Microsoft YaHei", 16F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMood.Location = new System.Drawing.Point(63, 195);
            this.lblMood.Name = "lblMood";
            this.lblMood.Size = new System.Drawing.Size(114, 42);
            this.lblMood.TabIndex = 2;
            this.lblMood.Text = "Mood";
            // 
            // lblMealHeader
            // 
            this.lblMealHeader.AutoSize = true;
            this.lblMealHeader.Font = new System.Drawing.Font("Microsoft YaHei", 16F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMealHeader.Location = new System.Drawing.Point(49, 298);
            this.lblMealHeader.Name = "lblMealHeader";
            this.lblMealHeader.Size = new System.Drawing.Size(97, 42);
            this.lblMealHeader.TabIndex = 3;
            this.lblMealHeader.Text = "Meal";
            // 
            // lblNotes
            // 
            this.lblNotes.AutoSize = true;
            this.lblNotes.Font = new System.Drawing.Font("Microsoft YaHei", 16F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNotes.Location = new System.Drawing.Point(39, 412);
            this.lblNotes.Name = "lblNotes";
            this.lblNotes.Size = new System.Drawing.Size(245, 42);
            this.lblNotes.TabIndex = 4;
            this.lblNotes.Text = "Activity Notes";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(177, 412);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(0, 20);
            this.label6.TabIndex = 5;
            // 
            // cmbChildName
            // 
            this.cmbChildName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbChildName.FormattingEnabled = true;
            this.cmbChildName.Location = new System.Drawing.Point(379, 133);
            this.cmbChildName.Name = "cmbChildName";
            this.cmbChildName.Size = new System.Drawing.Size(185, 28);
            this.cmbChildName.TabIndex = 6;
            // 
            // btnBack
            // 
            this.btnBack.Font = new System.Drawing.Font("Microsoft YaHei", 16F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBack.ForeColor = System.Drawing.Color.Brown;
            this.btnBack.Location = new System.Drawing.Point(25, 483);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(121, 49);
            this.btnBack.TabIndex = 7;
            this.btnBack.Text = "Back";
            this.btnBack.UseVisualStyleBackColor = true;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // btnSubmit
            // 
            this.btnSubmit.Font = new System.Drawing.Font("Microsoft YaHei", 16F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSubmit.ForeColor = System.Drawing.Color.Brown;
            this.btnSubmit.Location = new System.Drawing.Point(833, 480);
            this.btnSubmit.Name = "btnSubmit";
            this.btnSubmit.Size = new System.Drawing.Size(172, 52);
            this.btnSubmit.TabIndex = 8;
            this.btnSubmit.Text = "Submit";
            this.btnSubmit.UseVisualStyleBackColor = true;
            this.btnSubmit.Click += new System.EventHandler(this.btnSubmit_Click);
            // 
            // txtActivityNotes
            // 
            this.txtActivityNotes.Location = new System.Drawing.Point(380, 412);
            this.txtActivityNotes.MaxLength = 255;
            this.txtActivityNotes.Multiline = true;
            this.txtActivityNotes.Name = "txtActivityNotes";
            this.txtActivityNotes.Size = new System.Drawing.Size(184, 53);
            this.txtActivityNotes.TabIndex = 11;
            // 
            // cmbMood
            // 
            this.cmbMood.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMood.FormattingEnabled = true;
            this.cmbMood.Location = new System.Drawing.Point(379, 195);
            this.cmbMood.Name = "cmbMood";
            this.cmbMood.Size = new System.Drawing.Size(185, 28);
            this.cmbMood.TabIndex = 12;
            // 
            // cmbProtein
            // 
            this.cmbProtein.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbProtein.FormattingEnabled = true;
            this.cmbProtein.Location = new System.Drawing.Point(498, 262);
            this.cmbProtein.Name = "cmbProtein";
            this.cmbProtein.Size = new System.Drawing.Size(185, 28);
            this.cmbProtein.TabIndex = 13;
            // 
            // lblNapHeader
            // 
            this.lblNapHeader.AutoSize = true;
            this.lblNapHeader.Font = new System.Drawing.Font("Microsoft YaHei", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNapHeader.Location = new System.Drawing.Point(727, 215);
            this.lblNapHeader.Name = "lblNapHeader";
            this.lblNapHeader.Size = new System.Drawing.Size(160, 31);
            this.lblNapHeader.TabIndex = 14;
            this.lblNapHeader.Text = "Nap Tracker";
            // 
            // lblNapStart
            // 
            this.lblNapStart.AutoSize = true;
            this.lblNapStart.Font = new System.Drawing.Font("Microsoft YaHei", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNapStart.Location = new System.Drawing.Point(827, 266);
            this.lblNapStart.Name = "lblNapStart";
            this.lblNapStart.Size = new System.Drawing.Size(72, 31);
            this.lblNapStart.TabIndex = 15;
            this.lblNapStart.Text = "Start";
            // 
            // lblNapEnd
            // 
            this.lblNapEnd.AutoSize = true;
            this.lblNapEnd.Font = new System.Drawing.Font("Microsoft YaHei", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNapEnd.Location = new System.Drawing.Point(827, 311);
            this.lblNapEnd.Name = "lblNapEnd";
            this.lblNapEnd.Size = new System.Drawing.Size(60, 31);
            this.lblNapEnd.TabIndex = 16;
            this.lblNapEnd.Text = "End";
            // 
            // dtpNapStart
            // 
            this.dtpNapStart.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.dtpNapStart.Location = new System.Drawing.Point(907, 271);
            this.dtpNapStart.Name = "dtpNapStart";
            this.dtpNapStart.ShowUpDown = true;
            this.dtpNapStart.Size = new System.Drawing.Size(200, 26);
            this.dtpNapStart.TabIndex = 17;
            // 
            // dtpNapEnd
            // 
            this.dtpNapEnd.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.dtpNapEnd.Location = new System.Drawing.Point(907, 320);
            this.dtpNapEnd.Name = "dtpNapEnd";
            this.dtpNapEnd.ShowUpDown = true;
            this.dtpNapEnd.Size = new System.Drawing.Size(200, 26);
            this.dtpNapEnd.TabIndex = 18;
            // 
            // dtpReportDate
            // 
            this.dtpReportDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpReportDate.Location = new System.Drawing.Point(870, 119);
            this.dtpReportDate.Name = "dtpReportDate";
            this.dtpReportDate.ShowUpDown = true;
            this.dtpReportDate.Size = new System.Drawing.Size(200, 26);
            this.dtpReportDate.TabIndex = 19;
            // 
            // lblDateLabel
            // 
            this.lblDateLabel.AutoSize = true;
            this.lblDateLabel.Font = new System.Drawing.Font("Microsoft YaHei", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDateLabel.Location = new System.Drawing.Point(655, 115);
            this.lblDateLabel.Name = "lblDateLabel";
            this.lblDateLabel.Size = new System.Drawing.Size(161, 31);
            this.lblDateLabel.TabIndex = 20;
            this.lblDateLabel.Text = "Report Date";
            // 
            // lblProtein
            // 
            this.lblProtein.AutoSize = true;
            this.lblProtein.Font = new System.Drawing.Font("Microsoft YaHei", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProtein.Location = new System.Drawing.Point(336, 262);
            this.lblProtein.Name = "lblProtein";
            this.lblProtein.Size = new System.Drawing.Size(103, 31);
            this.lblProtein.TabIndex = 21;
            this.lblProtein.Text = "Protein";
            // 
            // lblFruitsVeg
            // 
            this.lblFruitsVeg.Font = new System.Drawing.Font("Microsoft YaHei", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFruitsVeg.Location = new System.Drawing.Point(164, 352);
            this.lblFruitsVeg.Name = "lblFruitsVeg";
            this.lblFruitsVeg.Size = new System.Drawing.Size(275, 42);
            this.lblFruitsVeg.TabIndex = 22;
            this.lblFruitsVeg.Text = "Fruits and vegetables";
            // 
            // lblCarbs
            // 
            this.lblCarbs.AutoSize = true;
            this.lblCarbs.Font = new System.Drawing.Font("Microsoft YaHei", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCarbs.Location = new System.Drawing.Point(348, 309);
            this.lblCarbs.Name = "lblCarbs";
            this.lblCarbs.Size = new System.Drawing.Size(82, 31);
            this.lblCarbs.TabIndex = 23;
            this.lblCarbs.Text = "Carbs";
            // 
            // cmbCarbs
            // 
            this.cmbCarbs.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCarbs.FormattingEnabled = true;
            this.cmbCarbs.Location = new System.Drawing.Point(498, 309);
            this.cmbCarbs.Name = "cmbCarbs";
            this.cmbCarbs.Size = new System.Drawing.Size(185, 28);
            this.cmbCarbs.TabIndex = 24;
            // 
            // cmbFruitsVeg
            // 
            this.cmbFruitsVeg.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFruitsVeg.FormattingEnabled = true;
            this.cmbFruitsVeg.Location = new System.Drawing.Point(498, 358);
            this.cmbFruitsVeg.Name = "cmbFruitsVeg";
            this.cmbFruitsVeg.Size = new System.Drawing.Size(185, 28);
            this.cmbFruitsVeg.TabIndex = 25;
            // 
            // form3_teacher
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1130, 561);
            this.Controls.Add(this.cmbFruitsVeg);
            this.Controls.Add(this.cmbCarbs);
            this.Controls.Add(this.lblCarbs);
            this.Controls.Add(this.lblFruitsVeg);
            this.Controls.Add(this.lblProtein);
            this.Controls.Add(this.lblDateLabel);
            this.Controls.Add(this.dtpReportDate);
            this.Controls.Add(this.dtpNapEnd);
            this.Controls.Add(this.dtpNapStart);
            this.Controls.Add(this.lblNapEnd);
            this.Controls.Add(this.lblNapStart);
            this.Controls.Add(this.lblNapHeader);
            this.Controls.Add(this.cmbProtein);
            this.Controls.Add(this.cmbMood);
            this.Controls.Add(this.txtActivityNotes);
            this.Controls.Add(this.btnSubmit);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.cmbChildName);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.lblNotes);
            this.Controls.Add(this.lblMealHeader);
            this.Controls.Add(this.lblMood);
            this.Controls.Add(this.lblSelectChild);
            this.Controls.Add(this.lblPageTitle);
            this.Name = "form3_teacher";
            this.Text = "Daily Report";
            this.Load += new System.EventHandler(this.form3_teacher_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblPageTitle;
        private System.Windows.Forms.Label lblSelectChild;
        private System.Windows.Forms.Label lblMood;
        private System.Windows.Forms.Label lblMealHeader;
        private System.Windows.Forms.Label lblNotes;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox cmbChildName;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Button btnSubmit;
        private System.Windows.Forms.TextBox txtActivityNotes;
        private System.Windows.Forms.ComboBox cmbMood;
        private System.Windows.Forms.ComboBox cmbProtein;
        private System.Windows.Forms.Label lblNapHeader;
        private System.Windows.Forms.Label lblNapStart;
        private System.Windows.Forms.Label lblNapEnd;
        private System.Windows.Forms.DateTimePicker dtpNapStart;
        private System.Windows.Forms.DateTimePicker dtpNapEnd;
        private System.Windows.Forms.DateTimePicker dtpReportDate;
        private System.Windows.Forms.Label lblDateLabel;
        private System.Windows.Forms.Label lblProtein;
        private System.Windows.Forms.Label lblFruitsVeg;
        private System.Windows.Forms.Label lblCarbs;
        private System.Windows.Forms.ComboBox cmbCarbs;
        private System.Windows.Forms.ComboBox cmbFruitsVeg;
    }
}