using System.Linq.Expressions;

namespace Calcult
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private double a = 0;
        private double b = 0;
        private string action = "";
        private bool is_calculated = false;
        private void btn_num_click(object sender, EventArgs e)
        {
            if (is_calculated) textBox1.Clear();
                textBox1.Text += ((Button)sender).Text;
        }
        private void btn_action_click(object sender, EventArgs e)
        {
            try
            {
                a = Convert.ToDouble(textBox1.Text);
                action = ((Button)sender).Text;
                textBox1.Clear();
                is_calculated = false;
            }
            catch
            {
                MessageBox.Show("Ошибка!");
            }
            textBox1.Clear();

        }


        private void btn_calculate_click(object sender, EventArgs e)
        {
            try
            {
                b = Convert.ToDouble(textBox1.Text);

                switch (action)
                {
                    case "+":
                        textBox1.Text = (a + b).ToString();
                        break;
                    case "*":
                        textBox1.Text = (a * b).ToString();
                        break;
                    case "/":
                        textBox1.Text = (a / b).ToString();
                        break;
                    case "-":
                        textBox1.Text = (a - b).ToString();
                        break;
                    case "^x":
                        textBox1.Text = (Math.Pow(a, b)).ToString();
                        break;


                }
                is_calculated = true;
            }
            catch
            {
                MessageBox.Show("Ошибка!");
            }

        }

    }
}
