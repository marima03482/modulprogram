using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace laba4Calcalator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        public class Calculator
        {
            public virtual double CAlculate(double a, double b)
            {
                return a + b;
            }
        }
        public class SubractCalculator : Calculator
        {
            public override double CAlculate(double a, double b)
            {
                return a - b;
            }
        }
       

        private void btnAdd_Click(object sender, EventArgs e)
        {
            Calculator calculator = new Calculator();
            CalculateAndShow(calculator, "Результат сложения: ");
        }

        private void btnSubtract_Click(object sender, EventArgs e)
        {
            Calculator calculator = new SubractCalculator();
            CalculateAndShow(calculator, "Результат вычитания");
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            labelResult.Text = "";
            textBox1.Focus();
        }
        private void CalculateAndShow(Calculator calculator, string ResultText)
        {
            double num1;
            double num2;

            if (!double.TryParse(textBox1.Text, out num1) || !double.TryParse(textBox2.Text, out num2))
            {
                labelResult.Text = "Введите два числа.";
                return;
            }
            double result = calculator.CAlculate(num1, num2);
            labelResult.Text = ResultText + result;
        }
    }
}
