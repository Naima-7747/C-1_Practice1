namespace EmployeeSalaryCalculator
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
            this.lblname = new System.Windows.Forms.Label();
            this.lblbasicsalery = new System.Windows.Forms.Label();
            this.lblPerday = new System.Windows.Forms.Label();
            this.lblbonus = new System.Windows.Forms.Label();
            this.txtEmployeename = new System.Windows.Forms.TextBox();
            this.txtbonus = new System.Windows.Forms.TextBox();
            this.txtovertimehours = new System.Windows.Forms.TextBox();
            this.txtbasicsalary = new System.Windows.Forms.TextBox();
            this.lblGST = new System.Windows.Forms.Label();
            this.lblgrosssalary = new System.Windows.Forms.Label();
            this.lblTax = new System.Windows.Forms.Label();
            this.lblnetsalery = new System.Windows.Forms.Label();
            this.lblgrosssalaryy = new System.Windows.Forms.Label();
            this.btncalculate = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblname
            // 
            this.lblname.AutoSize = true;
            this.lblname.Location = new System.Drawing.Point(43, 73);
            this.lblname.Name = "lblname";
            this.lblname.Size = new System.Drawing.Size(131, 20);
            this.lblname.TabIndex = 0;
            this.lblname.Text = "Enter Emp Name";
            // 
            // lblbasicsalery
            // 
            this.lblbasicsalery.AutoSize = true;
            this.lblbasicsalery.Location = new System.Drawing.Point(43, 123);
            this.lblbasicsalery.Name = "lblbasicsalery";
            this.lblbasicsalery.Size = new System.Drawing.Size(96, 20);
            this.lblbasicsalery.TabIndex = 1;
            this.lblbasicsalery.Text = "Basic Salary";
            // 
            // lblPerday
            // 
            this.lblPerday.AutoSize = true;
            this.lblPerday.Location = new System.Drawing.Point(43, 170);
            this.lblPerday.Name = "lblPerday";
            this.lblPerday.Size = new System.Drawing.Size(119, 20);
            this.lblPerday.TabIndex = 2;
            this.lblPerday.Text = "Overtime Hours";
            // 
            // lblbonus
            // 
            this.lblbonus.AutoSize = true;
            this.lblbonus.Location = new System.Drawing.Point(43, 221);
            this.lblbonus.Name = "lblbonus";
            this.lblbonus.Size = new System.Drawing.Size(55, 20);
            this.lblbonus.TabIndex = 3;
            this.lblbonus.Text = "Bonus";
            // 
            // txtEmployeename
            // 
            this.txtEmployeename.Location = new System.Drawing.Point(236, 73);
            this.txtEmployeename.Name = "txtEmployeename";
            this.txtEmployeename.Size = new System.Drawing.Size(187, 26);
            this.txtEmployeename.TabIndex = 0;
            // 
            // txtbonus
            // 
            this.txtbonus.Location = new System.Drawing.Point(236, 221);
            this.txtbonus.Name = "txtbonus";
            this.txtbonus.Size = new System.Drawing.Size(187, 26);
            this.txtbonus.TabIndex = 3;
            // 
            // txtovertimehours
            // 
            this.txtovertimehours.Location = new System.Drawing.Point(236, 180);
            this.txtovertimehours.Name = "txtovertimehours";
            this.txtovertimehours.Size = new System.Drawing.Size(187, 26);
            this.txtovertimehours.TabIndex = 2;
            // 
            // txtbasicsalary
            // 
            this.txtbasicsalary.Location = new System.Drawing.Point(236, 123);
            this.txtbasicsalary.Name = "txtbasicsalary";
            this.txtbasicsalary.Size = new System.Drawing.Size(187, 26);
            this.txtbasicsalary.TabIndex = 1;
            // 
            // lblGST
            // 
            this.lblGST.AutoSize = true;
            this.lblGST.Location = new System.Drawing.Point(462, 419);
            this.lblGST.Name = "lblGST";
            this.lblGST.Size = new System.Drawing.Size(40, 20);
            this.lblGST.TabIndex = 8;
            this.lblGST.Text = "TAX";
            // 
            // lblgrosssalary
            // 
            this.lblgrosssalary.AutoSize = true;
            this.lblgrosssalary.Location = new System.Drawing.Point(12, 419);
            this.lblgrosssalary.Name = "lblgrosssalary";
            this.lblgrosssalary.Size = new System.Drawing.Size(104, 20);
            this.lblgrosssalary.TabIndex = 10;
            this.lblgrosssalary.Text = "Gross Salary ";
            // 
            // lblTax
            // 
            this.lblTax.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblTax.Location = new System.Drawing.Point(524, 417);
            this.lblTax.Name = "lblTax";
            this.lblTax.Size = new System.Drawing.Size(169, 32);
            this.lblTax.TabIndex = 13;
            // 
            // lblnetsalery
            // 
            this.lblnetsalery.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblnetsalery.Location = new System.Drawing.Point(924, 417);
            this.lblnetsalery.Name = "lblnetsalery";
            this.lblnetsalery.Size = new System.Drawing.Size(169, 32);
            this.lblnetsalery.TabIndex = 14;
            // 
            // lblgrosssalaryy
            // 
            this.lblgrosssalaryy.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblgrosssalaryy.Location = new System.Drawing.Point(146, 417);
            this.lblgrosssalaryy.Name = "lblgrosssalaryy";
            this.lblgrosssalaryy.Size = new System.Drawing.Size(169, 32);
            this.lblgrosssalaryy.TabIndex = 15;
            // 
            // btncalculate
            // 
            this.btncalculate.BackColor = System.Drawing.Color.Cornsilk;
            this.btncalculate.Location = new System.Drawing.Point(513, 314);
            this.btncalculate.Name = "btncalculate";
            this.btncalculate.Size = new System.Drawing.Size(144, 44);
            this.btncalculate.TabIndex = 4;
            this.btncalculate.Text = "Calculate";
            this.btncalculate.UseVisualStyleBackColor = false;
            this.btncalculate.Click += new System.EventHandler(this.btngrosssalary_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(826, 419);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(82, 20);
            this.label1.TabIndex = 18;
            this.label1.Text = "Net Salery";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Coral;
            this.label2.Location = new System.Drawing.Point(460, 9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(319, 32);
            this.label2.TabIndex = 19;
            this.label2.Text = "Simple Payroll System";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Ivory;
            this.ClientSize = new System.Drawing.Size(1221, 542);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btncalculate);
            this.Controls.Add(this.lblgrosssalaryy);
            this.Controls.Add(this.lblnetsalery);
            this.Controls.Add(this.lblTax);
            this.Controls.Add(this.lblgrosssalary);
            this.Controls.Add(this.lblGST);
            this.Controls.Add(this.txtbasicsalary);
            this.Controls.Add(this.txtovertimehours);
            this.Controls.Add(this.txtbonus);
            this.Controls.Add(this.txtEmployeename);
            this.Controls.Add(this.lblbonus);
            this.Controls.Add(this.lblPerday);
            this.Controls.Add(this.lblbasicsalery);
            this.Controls.Add(this.lblname);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblname;
        private System.Windows.Forms.Label lblbasicsalery;
        private System.Windows.Forms.Label lblPerday;
        private System.Windows.Forms.Label lblbonus;
        private System.Windows.Forms.TextBox txtEmployeename;
        private System.Windows.Forms.TextBox txtbonus;
        private System.Windows.Forms.TextBox txtovertimehours;
        private System.Windows.Forms.TextBox txtbasicsalary;
        private System.Windows.Forms.Label lblGST;
        private System.Windows.Forms.Label lblgrosssalary;
        private System.Windows.Forms.Label lblTax;
        private System.Windows.Forms.Label lblnetsalery;
        private System.Windows.Forms.Label lblgrosssalaryy;
        private System.Windows.Forms.Button btncalculate;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
    }
}

