using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static CalculatorApplication.CalculatorClass;
    namespace CalculatorApplication
    {
        public partial class Form1 : Form
        {
            private CalculatorClass calculator;
            private double num1;
            private double num2;

            public Form1()
            {
                InitializeComponent();
                calculator = new CalculatorClass();
            }

            private void Form1_Load(object sender, EventArgs e)
            {
                cbOperator.Items.Add("+");
                cbOperator.Items.Add("-");
                cbOperator.Items.Add("*");
                cbOperator.Items.Add("/");
            }

            private void btnEqual_Click(object sender, EventArgs e)
            {
                
                    num1 = double.Parse(txtBoxInput1.Text);
                    num2 = double.Parse(txtBoxInput2.Text);

                    string operation = cbOperator.SelectedItem.ToString();
                    double result = 0;

                    switch (operation)
                    {
                        case "+":
                            result = calculator.GetSum(num1, num2);
                            break;
                        case "-":
                            result = calculator.GetDifference(num1, num2);
                            break;
                        case "*":
                            result = calculator.GetProduct(num1, num2);
                            break;
                        case "/":
                            result = calculator.GetQuotient(num1, num2);
                            break;
                    }
                lblDisplayTotal.Text = result.ToString();
                
                
            }
        }
    }





