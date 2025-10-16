using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO.Compression;
using System.Linq;
using System.Net.NetworkInformation;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Projet2
{
    public partial class Form1 : Form
    {
        //the variables uesd in the different textboxes.
        double resultvalue = 0;
        string operationperformed = "";
        bool isOperationPerformed = false;
        double nb = 0;
        string secondNumber,days, services, cote, city;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void lbltextchange_TextChanged(object sender, EventArgs e)
        {
            txtresult.Text = (resultvalue + Double.Parse(txtresult.Text)).ToString();
        }

        private void button_click(object sender, EventArgs e)
            //this click contains all the buttons from (0-9) and the decimal point.
        {
            if ((txtresult.Text=="0") || (isOperationPerformed))
                txtresult.Clear();

            isOperationPerformed = false;
            Button button = (Button)sender;
            if (button.Text == ",")
            {
               if(!txtresult.Text.Contains(","))
                    txtresult.Text = txtresult.Text + button.Text;
            }
            else
            txtresult.Text = txtresult.Text + button.Text;
            
        }

        private void operation_click(object sender, EventArgs e)
            //this click contains all the mathematical operations of the calculator.
        {
            Button button = (Button)sender;

            if (resultvalue != 0)
            {
                btnequal.PerformClick();
                operationperformed = button.Text;
                lblshowcalculation.Text = resultvalue + " " + operationperformed;
                isOperationPerformed = true;
            }
            else
            {
                operationperformed = button.Text;
                resultvalue = double.Parse(txtresult.Text);
                lblshowcalculation.Text = resultvalue + " " + operationperformed;
                isOperationPerformed = true;
            }
        }

        private void btnclearall_Click(object sender, EventArgs e)
            //this click clears the opration done in the result textbox and the reslut value.
        {
            txtresult.Text = "0";
            resultvalue = 0;
        }

        private void btndelete_Click(object sender, EventArgs e)
            //this click deletes the operation in the result textbox.
        {
            txtresult.Text="0";           
        }

        private void btnequal_Click(object sender, EventArgs e)
        {
            //this click shows the result of the operation done and after it shows it in the history.
            switch (operationperformed)
            {
                case "+":
                    secondNumber = txtresult.Text;
                    txtresult.Text = (resultvalue + Double.Parse(txtresult.Text)).ToString();              
                    txthistory.Text += lblshowcalculation.Text + secondNumber + " = " + txtresult.Text + Environment.NewLine;
                    cote = txtresult.Text;
                    txtresult.Text = "0";
                    resultvalue = 0;
                    break;
                case "-":
                    secondNumber = txtresult.Text;
                    txtresult.Text = (resultvalue - Double.Parse(txtresult.Text)).ToString();
                    txthistory.Text += lblshowcalculation.Text + secondNumber +  " = " + txtresult.Text + Environment.NewLine;
                    cote = txtresult.Text;
                    txtresult.Text = "0";
                    resultvalue = 0;
                    break;
                case "*":
                    secondNumber = txtresult.Text;
                    txtresult.Text = (resultvalue * Double.Parse(txtresult.Text)).ToString();
                    txthistory.Text += lblshowcalculation.Text + secondNumber + " = " + txtresult.Text + Environment.NewLine;
                    cote = txtresult.Text;
                    txtresult.Text = "0";
                    resultvalue = 0;
                    break;
                case "/":
                    secondNumber = txtresult.Text;
                    txtresult.Text = (resultvalue / Double.Parse(txtresult.Text)).ToString();
                    txthistory.Text += lblshowcalculation.Text + secondNumber + " = " + txtresult.Text + Environment.NewLine;
                    cote = txtresult.Text;
                    txtresult.Text = "0";
                    resultvalue = 0;
                    break;
                case "(x^2)":
                    secondNumber = txtresult.Text;
                    txtresult.Text = (resultvalue * resultvalue).ToString();
                    txthistory.Text += lblshowcalculation.Text + " = " + txtresult.Text + Environment.NewLine;
                    cote = txtresult.Text;
                    txtresult.Text = "0";
                    resultvalue = 0;
                    break;
                case "(1/x)":
                    secondNumber = txtresult.Text;
                    txtresult.Text = (1 / resultvalue ).ToString();
                    txthistory.Text += lblshowcalculation.Text + " = " + txtresult.Text + Environment.NewLine;
                    cote = txtresult.Text;
                    txtresult.Text = "0";
                    resultvalue = 0;
                    break;
                default:
                    break;
                
               
            }
            
            resultvalue = double.Parse(txtresult.Text);
            lblshowcalculation.Text = "";
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
        private void btnclearhistory_Click(object sender, EventArgs e)
        {
            //this click clears all the operations in the history textbox and the result textbox.
            txthistory.Text = "";
            resultvalue = 0;
            txtresult.Text = "0";           
        }

        private void rdobtn_click(object sender, EventArgs e)
        {
        }

        private void bill_click(object sender, EventArgs e)
        {
            //this click will validate all the operations did in the shipping calculator and shipping information and shows them in the final display textbox.
            if (double.TryParse(txtnb.Text, out nb) == false)
            {
                MessageBox.Show("Error: Enter a number.", "Number", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            else if (city == "")
            {
                MessageBox.Show("Error: Please enter a city.", "City", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (txtzipcode.Text.Length != 6)
            {
                MessageBox.Show("Error: Please the correct zipcode", "ZipCode", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else          
                txtnb.Text = nb.ToString();
                txtcity.Text = txtcity.Text;
                txtzipcode.Text = txtzipcode.Text;
            // this function ensures that the user doesnot enter a number and a word in the city and number textboxes respectively.

            if (btnups.Checked)
            {
                days = "2 days" + Environment.NewLine;
                services = btnups.Text;
            }
            else if (btncanadapost.Checked)
            {
                days = "5 days" + Environment.NewLine;
                services = btncanadapost.Text;
            }
            else
            {
                days = "7 days" + Environment.NewLine;
                services = btnpurolator.Text;
            }
            txtfinaldsiplay.Text = ("Your " + cote + "$" + " package will arrive in " + days + " at the following address: " +txtnb.Text+ ", " +txtstreet.Text + " street" + ", " + txtcity.Text + ", " + cbboxprovince.Text + ", " + txtzipcode.Text + " using " + services + " shipping services.");
        }
    }
}
