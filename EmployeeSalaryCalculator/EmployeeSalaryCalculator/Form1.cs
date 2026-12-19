using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace EmployeeSalaryCalculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btngrosssalary_Click(object sender, EventArgs e)
        {
            try
            {
                string name;
                

                //reading employee name
                name = txtEmployeename.Text.Trim();

                if(name == "")
                {
                    MessageBox.Show("please enter your name");
                    return;
                }

                //checking employee name contain numbers

                if (name.Any(char.IsDigit))
                {
                    MessageBox.Show("Employee name is not Allowed digit");
                    return;
                }

                // Check if First Letter Is Uppercase
                if (!char.IsUpper(name[0]))
                {
                    MessageBox.Show("Employee name first letter must be contain capital");
                    return;
                }
                //checking length of emp name
                if (name.Length < 3)
                {
                    MessageBox.Show("Minimum of fullname is 3 characters");
                    return;
                }

                // Declare Salary Variables
                int basicSalery, OvertimeHours, Bonus;

                //pasing convertion parse

                basicSalery = int.Parse(txtbasicsalary.Text);
                OvertimeHours = int.Parse(txtovertimehours.Text);
                Bonus = int.Parse(txtbonus.Text);

                // Validate Salary Information
                if (validatesalary(basicSalery, OvertimeHours, Bonus)== false) 
                {
                    MessageBox.Show("invalid salery information");
                    return;
                }

                // Calculate Overtime Payment
                int overtimePayment = CalculateOvertime(OvertimeHours);

                // Calculate Gross Salary

                int grossSalary = CalculateGrossSalary(
                    basicSalery, overtimePayment, Bonus);

                // Calculate Tax Amount
                double tax = CalculateTax(grossSalary);

                // Calculate Net Salary
                double netSalary = CalculateNetSalary(grossSalary, tax);

                // Display Salary Results
                DisplayResult(grossSalary, tax, netSalary);
            










            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
                MessageBox.Show("please enter a valid salary");
            }
        }//end of button

        //creat function of methods
        bool validatesalary(int basicSalery, int OvertimeHours, int Bonus)
        {
            if(basicSalery <= 0)
            {
                return false;
            }

            else if(OvertimeHours < 0 || OvertimeHours > 100)
            {
                return false;
            }

            else if(Bonus <0 || Bonus > 10000)
            {
                return false;
            }

            else
            {
                return true;
            }
        }
        //calculate  basicsalery
        public int calculatebasicsalery(int Salary)
           {
            int basicsalarey = Salary;
            return Salary;
           }

        //Calculate Overtime
        public int CalculateOvertime(int hours)
        {
            int overtimePayment = hours * 15;
            return overtimePayment;
        }
        //Calculate GrossSalary
        public int CalculateGrossSalary(int basicSalary, int overtimePayment, int bonus)
        {
            int grossSalary = basicSalary + overtimePayment + bonus;
            return grossSalary;
        }

        //calculate tax
        public double CalculateTax(double grossSalary)
        {
            double tax = grossSalary * 0.05;
            return tax;
        }

        // calculate net salery
        public double CalculateNetSalary(double grossSalary, double tax)
        {
            double netSalary = grossSalary - tax;
            return netSalary;
        }

        // display result
        public void DisplayResult(double grossSalary, double tax, double netSalary)
        {
            lblgrosssalaryy.Text = grossSalary.ToString("N0");
            lblTax.Text = tax.ToString("F2");
            lblnetsalery.Text = netSalary.ToString("N2");
        }
        // Add Bonus to Employee Salary
        public void AddBonus(ref int salary, int bonus = 100)
        {
            salary = salary + bonus;
        }


    }
}
