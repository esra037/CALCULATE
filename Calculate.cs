using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CALCULATE
{
    public partial class Calculate : Form
    {
        string selectedOperator = "";
        bool writingFirstBox = true;
        bool calculationDone = false;
        public Calculate()
        {
            InitializeComponent();
        }
        private void calculate_Load(object sender, EventArgs e)
        {
            txtvalue1.Focus();
        }


        private void Operator_Click(object sender, EventArgs e)
        {
            if (sender is Button btn)
            {
                selectedOperator = btn.Text;
                writingFirstBox = false;
                txtvalue2.Focus();
            }
        }
        private void btnequal_Click(object sender, EventArgs e)
        {
            try
            {
                double value1 = Convert.ToDouble(txtvalue1.Text);
                double value2 = Convert.ToDouble(txtvalue2.Text);
                string op = selectedOperator;

                double result = 0;
                if (op == "+")
                { result = value1 + value2; }
                else if (op == "-")
                { result = value1 - value2; }
                else if (op == "*")
                { result = value1 * value2; }
                else if (op == "/")
                {
                    if (value2 == 0)
                    {
                        txtOutput.Text = "error";
                        txtOutput.BackColor = SystemColors.Window;
                        return;
                    }
                    result = value1 / value2;

                }
                else if (op == "%")

                {
                    if (value2 == 0)
                    {
                        txtOutput.Text = "error";
                        txtOutput.BackColor = SystemColors.Window;
                        return;

                    }
                    result = value1 % value2;
                }
                else
                {
                    txtOutput.Text = "select op";
                    txtOutput.BackColor = SystemColors.Window;
                    return;

                }
                txtOutput.Text = result.ToString();
                if (result < 0) { txtOutput.BackColor = Color.Red; }
                else { txtOutput.BackColor = Color.Green; }
                calculationDone = true;
                writingFirstBox = true;
                txtOutput.ReadOnly = true;
                txtOutput.Focus();
            }
            catch
            {
                txtOutput.Text = "invalid input";
                txtOutput.BackColor = SystemColors.Window;

            }

        }
        private void btnc_Click(object sender, EventArgs e)
        {
            txtvalue1.Text = "";
            txtvalue2.Text = "";
            txtOutput.Text = "";
            txtOutput.BackColor = SystemColors.Window;
            writingFirstBox = true;
            txtvalue1.Focus();

        }


        private void btnNumber_Click(object sender, EventArgs e)
        {
            if (sender is Button btn)
            {
                // المستخدم يكتب على value1
                if (writingFirstBox)
                {
                    if (calculationDone)
                    {
                        // لو الحساب تم، وخلاص، ونبي نعدل، نضيف الرقم بدون مسح
                        txtvalue1.Text += btn.Text;
                        calculationDone = false;
                    }
                    else
                    {
                        txtvalue1.Text += btn.Text;
                    }
                }
                else // المستخدم يكتب على value2
                {
                    if (calculationDone)
                    {
                        txtvalue2.Text += btn.Text;
                        calculationDone = false;
                    }
                    else
                    {
                        txtvalue2.Text += btn.Text;
                    }
                }
            }
        }

        private void btndot_Click(object sender, EventArgs e)
        {


            if (writingFirstBox)
            {
                if (!txtvalue1.Text.Contains("."))
                    txtvalue1.Text += ".";
            }
            else
            {
                if (!txtvalue2.Text.Contains("."))
                    txtvalue2.Text += ".";
            }

        }

        private void txtvalue1_Enter(object sender, EventArgs e)
        {
            writingFirstBox = true;
        }

        private void txtvalue2_Enter(object sender, EventArgs e)
        {
            writingFirstBox = false;
        }
        private void btnNegate_Click(object sender, EventArgs e)
        {

            if (writingFirstBox)
            {
                if (double.TryParse(txtvalue1.Text, out double val))
                    txtvalue1.Text = (-val).ToString();
            }
            else
            {
                if (double.TryParse(txtvalue2.Text, out double val))
                    txtvalue2.Text = (-val).ToString();
            }
        }
    }
}
