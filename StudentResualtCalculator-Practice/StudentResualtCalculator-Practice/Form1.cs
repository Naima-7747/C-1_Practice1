using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentResualtCalculator_Practice
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void lblNMarks_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            // create varioable 
            string name;
            double programming, Database, Networking;
            // reading name
            name = txtStudentName.Text.Trim();
            //checkiing validation names is empty
            if (name == "")
            {
                MessageBox.Show("please enteer full name");
                return;
            }
            if (name.Length > 0) {
                txtStudentName.Text = char.ToUpper(name[0]) + name.Substring(1);
                txtStudentName.SelectionStart= txtStudentName.Text.Length;
            }
            if (name.Any(Char.IsDigit)) {
                MessageBox.Show("student name can not contain numbers");
                return;
            }

            try
            {
                // Read marks
                programming = double.Parse(txtProgramming.Text);
                Database = double.Parse(txtDatabase.Text);
                Networking = double.Parse(txtNetworking.Text);

                // Check marks between 0 and 100
                if (!validateMarks(programming, Database, Networking))
                {
                    MessageBox.Show("Marks must be between 0 and 100");
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                MessageBox.Show("Marks must be numbers only");
                return;
            }

            // Calculate total and average
            double total = programming + Database + Networking;
            double average = total / 3;

            string grade;
            if (average >= 80)
                grade = "A";
            else if (average >= 70)
                grade = "B";
            else if (average >= 60)
                grade = "C";
            else if (average >= 50)
                grade = "D";
            else
                grade = "F";

            string status = average >= 50 ? "Pass" : "Fail";

            // disply marks
            lblTotalMarks.Text = total.ToString("F2");
            lblAverage.Text = average.ToString("F2");
            lblGrade.Text = grade;
            lblResult.Text = status;
        }
        public bool validateMarks(double P, double D, double N)
        {
            // Each mark must be between 0 and 100
            if (P >= 0 && P <= 100 &&
                D >= 0 && D <= 100 &&
                N >= 0 && N <= 100)
            {
                return true;
            }

            return false;
           
        }

        private void Form1_Load(object sender, EventArgs e)
        {
 
        }
    }
}






