using System;
using System.Windows.Forms;

namespace Lab8
{
    public partial class Task2Form : Form
    {
        public Task2Form()
        {
            InitializeComponent();
        }

        private void textBox1_KeyPress(object? sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }

        private void textBox1_TextChanged(object? sender, EventArgs e)
        {
            textBox2.Clear();
        }

        private void button1_Click(object? sender, EventArgs e)
        {
            string raw = textBox1.Text.Trim();
            if (!ulong.TryParse(raw, out ulong n) || n == 0)
            {
                MessageBox.Show("Введите натуральное число (целое > 0, до 19 цифр).", "Ошибка ввода",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Focus();
                return;
            }

            textBox2.Text = Lab8Logic.SumOfDigits(n).ToString();
        }

        private void button2_Click(object? sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox1.Focus();
        }
    }
}
