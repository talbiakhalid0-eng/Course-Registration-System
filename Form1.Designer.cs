namespace Course_Registration_System
{
    partial class Form1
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
			this.label1 = new System.Windows.Forms.Label();
			this.clbCourses = new System.Windows.Forms.CheckedListBox();
			this.textBox1 = new System.Windows.Forms.TextBox();
			this.btnShow = new System.Windows.Forms.Button();
			this.btn_Remove = new System.Windows.Forms.Button();
			this.btnClear = new System.Windows.Forms.Button();
			this.btnSubmit = new System.Windows.Forms.Button();
			this.lblTotalCredits = new System.Windows.Forms.Label();
			this.lblTotalCourses = new System.Windows.Forms.Label();
			this.SuspendLayout();
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.ForeColor = System.Drawing.Color.White;
			this.label1.Location = new System.Drawing.Point(175, 36);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(302, 26);
			this.label1.TabIndex = 0;
			this.label1.Text = "Course  Registration System";
			// 
			// clbCourses
			// 
			this.clbCourses.BackColor = System.Drawing.Color.Black;
			this.clbCourses.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.clbCourses.ForeColor = System.Drawing.Color.White;
			this.clbCourses.FormattingEnabled = true;
			this.clbCourses.Items.AddRange(new object[] {
            "Computer Organization And Assembly Language - 3",
            "Visual Programming - 3",
            "Computer Networks - 3",
            "Software Engineering - 3"});
			this.clbCourses.Location = new System.Drawing.Point(71, 141);
			this.clbCourses.Name = "clbCourses";
			this.clbCourses.Size = new System.Drawing.Size(521, 129);
			this.clbCourses.TabIndex = 1;
			// 
			// textBox1
			// 
			this.textBox1.BackColor = System.Drawing.Color.Black;
			this.textBox1.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.textBox1.ForeColor = System.Drawing.Color.White;
			this.textBox1.Location = new System.Drawing.Point(71, 97);
			this.textBox1.Name = "textBox1";
			this.textBox1.Size = new System.Drawing.Size(188, 30);
			this.textBox1.TabIndex = 2;
			this.textBox1.Text = "Available Courses:";
			// 
			// btnShow
			// 
			this.btnShow.BackColor = System.Drawing.Color.Black;
			this.btnShow.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnShow.ForeColor = System.Drawing.Color.White;
			this.btnShow.Location = new System.Drawing.Point(34, 301);
			this.btnShow.Name = "btnShow";
			this.btnShow.Size = new System.Drawing.Size(147, 34);
			this.btnShow.TabIndex = 3;
			this.btnShow.Text = "Show ";
			this.btnShow.UseVisualStyleBackColor = false;
			this.btnShow.Click += new System.EventHandler(this.btnShow_Click);
			// 
			// btn_Remove
			// 
			this.btn_Remove.BackColor = System.Drawing.Color.Black;
			this.btn_Remove.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btn_Remove.ForeColor = System.Drawing.Color.White;
			this.btn_Remove.Location = new System.Drawing.Point(204, 299);
			this.btn_Remove.Name = "btn_Remove";
			this.btn_Remove.Size = new System.Drawing.Size(158, 36);
			this.btn_Remove.TabIndex = 4;
			this.btn_Remove.Text = "Remove ";
			this.btn_Remove.UseVisualStyleBackColor = false;
			this.btn_Remove.Click += new System.EventHandler(this.btnRemove_Click);
			// 
			// btnClear
			// 
			this.btnClear.BackColor = System.Drawing.Color.Black;
			this.btnClear.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnClear.ForeColor = System.Drawing.Color.White;
			this.btnClear.Location = new System.Drawing.Point(387, 302);
			this.btnClear.Name = "btnClear";
			this.btnClear.Size = new System.Drawing.Size(115, 33);
			this.btnClear.TabIndex = 5;
			this.btnClear.Text = "Clear All";
			this.btnClear.UseVisualStyleBackColor = false;
			this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
			// 
			// btnSubmit
			// 
			this.btnSubmit.BackColor = System.Drawing.Color.Black;
			this.btnSubmit.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnSubmit.ForeColor = System.Drawing.Color.White;
			this.btnSubmit.Location = new System.Drawing.Point(529, 301);
			this.btnSubmit.Name = "btnSubmit";
			this.btnSubmit.Size = new System.Drawing.Size(97, 34);
			this.btnSubmit.TabIndex = 6;
			this.btnSubmit.Text = "Submit";
			this.btnSubmit.UseVisualStyleBackColor = false;
			this.btnSubmit.Click += new System.EventHandler(this.btnSubmit_Click);
			// 
			// lblTotalCredits
			// 
			this.lblTotalCredits.AutoSize = true;
			this.lblTotalCredits.BackColor = System.Drawing.Color.Black;
			this.lblTotalCredits.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblTotalCredits.ForeColor = System.Drawing.Color.White;
			this.lblTotalCredits.Location = new System.Drawing.Point(51, 372);
			this.lblTotalCredits.Name = "lblTotalCredits";
			this.lblTotalCredits.Size = new System.Drawing.Size(165, 22);
			this.lblTotalCredits.TabIndex = 7;
			this.lblTotalCredits.Text = "Total Credit Hours:";
			// 
			// lblTotalCourses
			// 
			this.lblTotalCourses.AutoSize = true;
			this.lblTotalCourses.BackColor = System.Drawing.Color.Black;
			this.lblTotalCourses.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblTotalCourses.ForeColor = System.Drawing.Color.White;
			this.lblTotalCourses.Location = new System.Drawing.Point(55, 410);
			this.lblTotalCourses.Name = "lblTotalCourses";
			this.lblTotalCourses.Size = new System.Drawing.Size(126, 22);
			this.lblTotalCourses.TabIndex = 8;
			this.lblTotalCourses.Text = "Total Courses:";
			// 
			// Form1
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.Black;
			this.ClientSize = new System.Drawing.Size(800, 450);
			this.Controls.Add(this.lblTotalCourses);
			this.Controls.Add(this.lblTotalCredits);
			this.Controls.Add(this.btnSubmit);
			this.Controls.Add(this.btnClear);
			this.Controls.Add(this.btn_Remove);
			this.Controls.Add(this.btnShow);
			this.Controls.Add(this.textBox1);
			this.Controls.Add(this.clbCourses);
			this.Controls.Add(this.label1);
			this.Name = "Form1";
			this.Text = "Course Registraation";
			this.ResumeLayout(false);
			this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.CheckedListBox clbCourses;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Button btnShow;
        private System.Windows.Forms.Button btn_Remove;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnSubmit;
        private System.Windows.Forms.Label lblTotalCredits;
        private System.Windows.Forms.Label lblTotalCourses;
    }
}

