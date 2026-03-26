namespace valutakonverterare
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        double SEK = 1.0;
        double EUR = 11.08;
        double USD = 9.49;
        double GBP = 12.84;
        double kurs1 = 0;
        double kurs2 = 0;

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem.ToString() == "EUR")
            {
                kurs1 = EUR;
            }
            else if (comboBox1.SelectedItem.ToString() == "SEK")
            {
                kurs1 = SEK;
            }
            else if (comboBox1.SelectedItem.ToString() == "GBP")
            {
                kurs1 = GBP;
            }
            else if (comboBox1.SelectedItem.ToString() == "USD")
            {
                kurs1 = USD;
            }
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox2.SelectedItem.ToString() == "EUR")
            {
                kurs2 = EUR;
            }
            else if (comboBox2.SelectedItem.ToString() == "SEK")
            {
                kurs2 = SEK;
            }
            else if (comboBox2.SelectedItem.ToString() == "GBP")
            {
                kurs2 = GBP;
            }
            else if (comboBox2.SelectedItem.ToString() == "USD")
            {
                kurs2 = USD;
            }


        }
        private void button1_Click(object sender, EventArgs e)
        {
            double antal1 = Convert.ToDouble(textBox1.Text);
            textBox2.Text = ((kurs1 * antal1) * (1 / kurs2)).ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            double antal2 = Convert.ToDouble(textBox2.Text);
            textBox1.Text = ((kurs2 * antal2) * (1 / kurs1)).ToString();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            textBox1.Text = "";
            textBox2.Text = "";
        }
    }
}
