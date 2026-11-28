using System;
using System.Globalization;
using System.Windows.Forms;

namespace Lab8
{
    public partial class Task1Form : Form
    {
        public Task1Form()
        {
            InitializeComponent();
        }

        private void button1_Click(object? sender, EventArgs e)
        {
            if (!Lab8Logic.TryParseDoubleFlexible(textBox1.Text, out double a))
            {
                MessageBox.Show("Введите корректное вещественное число A.", "Ошибка ввода",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Focus();
                return;
            }

            double z = Lab8Logic.CalculateZ(a);
            textBox2.Text = z.ToString("G10", CultureInfo.InvariantCulture);
        }

        private void button2_Click(object? sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox1.Focus();
        }

        private void textBox1_TextChanged(object? sender, EventArgs e)
        {
            textBox2.Clear();
        }
    }
}
