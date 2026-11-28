using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Lab8
{
    public partial class Task5Form : Form
    {
        public Task5Form()
        {
            InitializeComponent();
        }

        private void btnCount_Click(object? sender, EventArgs e)
        {
            List<string> words = Lab8Logic.ExtractShortWords(textBoxInput.Text, maxLength: 4);
            textBoxCount.Text = words.Count.ToString();
            textBoxWords.Text = words.Count > 0
                ? string.Join(Environment.NewLine, words)
                : "(слов длиной до 4 букв не найдено)";
        }

        private void btnExample_Click(object? sender, EventArgs e)
        {
            textBoxInput.Text =
                "Сегодня у нас пара по программированию! Мы пишем код на C#.\r\n" +
                "Мой кот спит дома, а я еду в зал. Как дела?";
            textBoxCount.Clear();
            textBoxWords.Clear();
        }

        private void btnClear_Click(object? sender, EventArgs e)
        {
            textBoxInput.Clear();
            textBoxCount.Clear();
            textBoxWords.Clear();
            textBoxInput.Focus();
        }
    }
}
