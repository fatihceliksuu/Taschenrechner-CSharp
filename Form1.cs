using System;
using System.Windows.Forms;

namespace Test_2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            comboBox1.Items.Add("+");
            comboBox1.Items.Add("-");
            comboBox1.Items.Add("*");
            comboBox1.Items.Add("/");
            comboBox1.SelectedIndex = 0;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                double zahl1 = Convert.ToDouble(textBox1.Text);
                double zahl2 = Convert.ToDouble(textBox2.Text);
                string op = comboBox1.SelectedItem.ToString();

                double result = 0;

                if (op == "+")
                    result = zahl1 + zahl2;

                else if (op == "-")
                    result = zahl1 - zahl2;

                else if (op == "*")
                    result = zahl1 * zahl2;

                else if (op == "/")
                {
                    if (zahl2 == 0)
                    {
                        label1.Text = "Fehler: Division durch 0";
                        return;
                    }
                    result = zahl1 / zahl2;
                }

                label1.Text = "Ergebnis: " + result;
            }
            catch
            {
                label1.Text = "Fehlerhafte Eingabe!";
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}