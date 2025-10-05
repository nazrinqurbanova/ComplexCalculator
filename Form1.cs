using System;
using System.Windows.Forms;

namespace complexCalculator
{
    public partial class Form1 : Form
    {
        double value = 0;
        string operation = "";
        bool operation_pressed = false;


    public Form1()
        {
            InitializeComponent();
            richTextBox1.Text = "0";
        }

        // Rəqəm və nöqtə düymələri
        private void button_Click(object sender, EventArgs e)
        {
            if ((richTextBox1.Text == "0") || operation_pressed)
                richTextBox1.Clear();

            operation_pressed = false;
            Button b = (Button)sender;

            // birdən çox nöqtə qoyulmasın
            if (b.Text == "." && richTextBox1.Text.Contains("."))
                return;

            richTextBox1.Text += b.Text;
        }

        // Operator düymələri (+, -, x, /, %)
        private void operator_Click(object sender, EventArgs e)
        {
            if (double.TryParse(richTextBox1.Text, out value))
            {
                Button b = (Button)sender;
                operation = b.Text;
                operation_pressed = true;
            }
        }

        // CE (hamısını sıfırla)
        private void ce_Click(object sender, EventArgs e)
        {
            richTextBox1.Text = "0";
            value = 0;
            operation = "";
        }

        // C (yalnız ekrandakı dəyəri sıfırla)
        private void cbutton_Click(object sender, EventArgs e)
        {
            richTextBox1.Text = "0";
        }

        // = düyməsi
        private void equal_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(richTextBox1.Text, out double secondValue))
            {
                richTextBox1.Text = "0";
                return;
            }

            double result = 0;
            switch (operation)
            {
                case "+":
                    result = value + secondValue;
                    break;
                case "-":
                    result = value - secondValue;
                    break;
                case "x":
                    result = value * secondValue;
                    break;
                case "/":
                    result = (secondValue != 0) ? value / secondValue : double.NaN;
                    break;
                case "%":
                    result = value % secondValue;
                    break;
                default:
                    result = secondValue; // operator seçilməyibsə sadəcə dəyəri göstər
                    break;
            }

            richTextBox1.Text = double.IsNaN(result) ? "Error" : result.ToString();
            value = result;            // nəticəni yadda saxla
            operation_pressed = true;  // növbəti rəqəm üçün ekran təmizlənsin
        }

        // Kvadrat kök (√)
        private void sqrt_Click(object sender, EventArgs e)
        {
            if (double.TryParse(richTextBox1.Text, out double num))
            {
                if (num >= 0)
                {
                    double result = Math.Sqrt(num);
                    richTextBox1.Text = result.ToString();
                    value = result;
                }
                else
                {
                    richTextBox1.Text = "Error";
                }
            }
        }
    }


}
