using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CSharp_Calculator
{
    public partial class Calculator : Form
    {
        double num1 =0;
        double num2 =0;
        string operation;

        Size origClient;
        Dictionary<Control, Rectangle> origBounds = new Dictionary<Control, Rectangle>();
        Dictionary<Control, float> origFontSize = new Dictionary<Control, float>();

        bool startNewNumber = true;

        private void AddNumber(string number)
        {
            if (startNewNumber)
            {
                textBox1.Clear();
                startNewNumber = false;
            }

            textBox1.Text += number;
        }

        private double Calculate(double a, double b, string op)
        {
            switch (op)
            {
                case "+":
                    return a + b;

                case "-":
                    return a - b;

                case "*":
                    return a * b;

                case "/":
                    if (b == 0)
                        throw new DivideByZeroException();

                    return a / b;

                default:
                    return b;
            }
        }

        private void SetOperation(string newOperation)
        {
           
                if (textBox1.Text == "")
                {
                    if (operation != "")
                    {
                        operation = newOperation;
                        textBox2.Text = newOperation;
                    }
                    return;
                }

                num2 = Convert.ToDouble(textBox1.Text);

                if (operation != "" && !startNewNumber)
                {
                    num1 = Calculate(num1, num2, operation);
                }
                else
                {
                    num1 = num2;
                }

                operation = newOperation;

                textBox2.Text = newOperation;

                textBox1.Clear();

                startNewNumber = false;
            

        }

        public Calculator()
        {
            InitializeComponent();

            origClient = this.ClientSize;
            this.MinimumSize = this.Size;   // aa size thi nanu nahi thay

            foreach (Control c in this.Controls)
            {
                origBounds[c] = c.Bounds;
                origFontSize[c] = c.Font.Size;
            }

            this.Resize += Form4_Resize;

        }

        private void button1_Click(object sender, EventArgs e)
        {
            AddNumber("1");

        }

        private void button3_Click(object sender, EventArgs e)
        {
            AddNumber("3");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            AddNumber("2");

        }

        private void button4_Click(object sender, EventArgs e)
        {
            AddNumber("4");
        }

        private void button5_Click(object sender, EventArgs e)
        {
            AddNumber("5");
        }

        private void Form4_Load(object sender, EventArgs e)
        {

        }

        private void button14_Click(object sender, EventArgs e)
        {
           
                textBox1.Clear();
                textBox2.Clear();

                num1 = 0;
                num2 = 0;

                operation = "";

                startNewNumber = true;
            
        }

        private void button6_Click(object sender, EventArgs e)
        {
            AddNumber("6");
        }

        private void button7_Click(object sender, EventArgs e)
        {
            AddNumber("7");
        }

        private void button8_Click(object sender, EventArgs e)
        {
            AddNumber("8");
        }

        private void button9_Click(object sender, EventArgs e)
        {
            AddNumber("9");
        }

        private void button10_Click(object sender, EventArgs e)
        {

            textBox2.Text = "/";
            SetOperation("/");

        }

        private void button12_Click(object sender, EventArgs e)
        {

            textBox2.Text = "-";
            SetOperation("-");
        }

        private void button15_Click(object sender, EventArgs e)
        {
            
                textBox2.Text = "+";
                SetOperation("+");
            

        }

        private void button11_Click(object sender, EventArgs e)
        {
           
                textBox2.Text = "*";
                SetOperation("*");
            
        }

        private void button19_Click(object sender, EventArgs e)
        {
            if (startNewNumber)
            {
                textBox1.Text = "0.";
                startNewNumber = false;
            }
            else if (!textBox1.Text.Contains("."))
            {
                if (textBox1.Text == "")
                    textBox1.Text = "0.";
                else
                    textBox1.Text += ".";
            }
        }

        private void button13_Click(object sender, EventArgs e)
        {

            if (textBox1.Text == "")
                return;

            try
                {
                    num2 = Convert.ToDouble(textBox1.Text);

                    double result = Calculate(num1, num2, operation);

                    textBox1.Text = result.ToString();

                    textBox2.Text = "=";

                    num1 = result;

                    operation = "";

                    startNewNumber = true;
                }
                catch (DivideByZeroException)
                {
                    MessageBox.Show("Cannot Divide By Zero");

                    textBox1.Clear();
                    textBox2.Clear();

                    num1 = 0;
                    num2 = 0;
                    operation = "";

                    startNewNumber = true;
                }
            
        

        }

        private void button18_Click(object sender, EventArgs e)
        {

        }

        private void button16_Click(object sender, EventArgs e)
        {
            AddNumber("0");
        }

        private void button17_Click(object sender, EventArgs e)
        {
            AddNumber("00");
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form4_Resize(object sender, EventArgs e)
        {
            if (origClient.Width == 0 || origClient.Height == 0) return;
            if (this.WindowState == FormWindowState.Minimized) return;

            float sx = (float)this.ClientSize.Width / origClient.Width;
            float sy = (float)this.ClientSize.Height / origClient.Height;
            float fs = Math.Min(sx, sy);

            foreach (Control c in this.Controls)
            {
                if (!origBounds.ContainsKey(c)) continue;

                Rectangle r = origBounds[c];
                c.SetBounds((int)(r.X * sx), (int)(r.Y * sy),
                            (int)(r.Width * sx), (int)(r.Height * sy));

                c.Font = new Font(c.Font.FontFamily, origFontSize[c] * fs, c.Font.Style);
            }
        }

        private void btnBackspace_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Length > 0)
            {
                textBox1.Text = textBox1.Text.Substring(
                    0, textBox1.Text.Length - 1);
            }
        }
    }
 }
