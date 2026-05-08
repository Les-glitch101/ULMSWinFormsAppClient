namespace ULMSWinFormsApp.Forms
{
    partial class FrmCourseEnrollment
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
            label1 = new Label();
            label2 = new Label();
            txtEnrollStudentId = new TextBox();
            txtEnrollStudentName = new TextBox();
            label3 = new Label();
            cmbCourse = new ComboBox();
            label4 = new Label();
            cmbSemester = new ComboBox();
            btnEnroll = new Button();
            btnClearEnrollment = new Button();
            btnBackEnrollment = new Button();
            txtEnrollmentOutput = new TextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(43, 20);
            label1.Name = "label1";
            label1.Size = new Size(62, 15);
            label1.TabIndex = 0;
            label1.Text = "Student ID";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(43, 56);
            label2.Name = "label2";
            label2.Size = new Size(83, 15);
            label2.TabIndex = 1;
            label2.Text = "Student Name";
            // 
            // txtEnrollStudentId
            // 
            txtEnrollStudentId.Location = new Point(154, 20);
            txtEnrollStudentId.Margin = new Padding(3, 2, 3, 2);
            txtEnrollStudentId.Name = "txtEnrollStudentId";
            txtEnrollStudentId.Size = new Size(196, 23);
            txtEnrollStudentId.TabIndex = 2;
            // 
            // txtEnrollStudentName
            // 
            txtEnrollStudentName.Location = new Point(154, 56);
            txtEnrollStudentName.Margin = new Padding(3, 2, 3, 2);
            txtEnrollStudentName.Name = "txtEnrollStudentName";
            txtEnrollStudentName.Size = new Size(196, 23);
            txtEnrollStudentName.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(50, 106);
            label3.Name = "label3";
            label3.Size = new Size(44, 15);
            label3.TabIndex = 4;
            label3.Text = "Course";
            // 
            // cmbCourse
            // 
            cmbCourse.FormattingEnabled = true;
            cmbCourse.Items.AddRange(new object[] { "Programming 1", "Database Systems", "Web Development", "", "Software Testing" });
            cmbCourse.Location = new Point(154, 106);
            cmbCourse.Margin = new Padding(3, 2, 3, 2);
            cmbCourse.Name = "cmbCourse";
            cmbCourse.Size = new Size(196, 23);
            cmbCourse.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(48, 151);
            label4.Name = "label4";
            label4.Size = new Size(55, 15);
            label4.TabIndex = 6;
            label4.Text = "Semester";
            // 
            // cmbSemester
            // 
            cmbSemester.FormattingEnabled = true;
            cmbSemester.Items.AddRange(new object[] { "Semester 1", "", "Semester 2" });
            cmbSemester.Location = new Point(154, 148);
            cmbSemester.Margin = new Padding(3, 2, 3, 2);
            cmbSemester.Name = "cmbSemester";
            cmbSemester.Size = new Size(196, 23);
            cmbSemester.TabIndex = 7;
            // 
            // btnEnroll
            // 
            btnEnroll.Location = new Point(134, 215);
            btnEnroll.Margin = new Padding(3, 2, 3, 2);
            btnEnroll.Name = "btnEnroll";
            btnEnroll.Size = new Size(116, 35);
            btnEnroll.TabIndex = 8;
            btnEnroll.Text = "Enroll Student";
            btnEnroll.UseVisualStyleBackColor = true;
            btnEnroll.Click += btnEnroll_Click;
            // 
            // btnClearEnrollment
            // 
            btnClearEnrollment.Location = new Point(270, 215);
            btnClearEnrollment.Margin = new Padding(3, 2, 3, 2);
            btnClearEnrollment.Name = "btnClearEnrollment";
            btnClearEnrollment.Size = new Size(116, 35);
            btnClearEnrollment.TabIndex = 9;
            btnClearEnrollment.Text = "Clear";
            btnClearEnrollment.UseVisualStyleBackColor = true;
            btnClearEnrollment.Click += btnClearEnrollment_Click;
            // 
            // btnBackEnrollment
            // 
            btnBackEnrollment.Location = new Point(414, 215);
            btnBackEnrollment.Margin = new Padding(3, 2, 3, 2);
            btnBackEnrollment.Name = "btnBackEnrollment";
            btnBackEnrollment.Size = new Size(116, 35);
            btnBackEnrollment.TabIndex = 10;
            btnBackEnrollment.Text = "Back";
            btnBackEnrollment.UseVisualStyleBackColor = true;
            btnBackEnrollment.Click += btnBackEnrollment_Click;
            // 
            // txtEnrollmentOutput
            // 
            txtEnrollmentOutput.Location = new Point(414, 17);
            txtEnrollmentOutput.Margin = new Padding(3, 2, 3, 2);
            txtEnrollmentOutput.Multiline = true;
            txtEnrollmentOutput.Name = "txtEnrollmentOutput";
            txtEnrollmentOutput.ReadOnly = true;
            txtEnrollmentOutput.Size = new Size(311, 171);
            txtEnrollmentOutput.TabIndex = 11;
            // 
            // FrmCourseEnrollment
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(772, 340);
            Controls.Add(txtEnrollmentOutput);
            Controls.Add(btnBackEnrollment);
            Controls.Add(btnClearEnrollment);
            Controls.Add(btnEnroll);
            Controls.Add(cmbSemester);
            Controls.Add(label4);
            Controls.Add(cmbCourse);
            Controls.Add(label3);
            Controls.Add(txtEnrollStudentName);
            Controls.Add(txtEnrollStudentId);
            Controls.Add(label2);
            Controls.Add(label1);
            Margin = new Padding(3, 2, 3, 2);
            Name = "FrmCourseEnrollment";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Umoja Learning Management System - Course Enrolment";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtEnrollStudentId;
        private TextBox txtEnrollStudentName;
        private Label label3;
        private ComboBox cmbCourse;
        private Label label4;
        private ComboBox cmbSemester;
        private Button btnEnroll;
        private Button btnClearEnrollment;
        private Button btnBackEnrollment;
        private TextBox txtEnrollmentOutput;
    }
}