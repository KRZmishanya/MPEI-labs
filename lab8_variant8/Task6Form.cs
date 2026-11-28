using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace Lab8
{
    public partial class Task6Form : Form
    {
        public Task6Form()
        {
            InitializeComponent();
        }

        private void ProcessFile(string path)
        {
            textBoxFile.Text = path;
            List<string> lines = new List<string>();
            using (StreamReader reader = new StreamReader(path, Encoding.UTF8))
            {
                string? line;
                while ((line = reader.ReadLine()) != null)
                {
                    lines.Add(line);
                }
            }

            List<TimeMatchResult> matches = Lab8Logic.FindTimesInLines(lines);

            int validCount = 0;
            int invalidCount = 0;
            StringBuilder sb = new StringBuilder();

            foreach (TimeMatchResult item in matches)
            {
                if (item.IsValid)
                {
                    validCount++;
                    sb.AppendLine($"[Строка {item.LineNumber}] {item.RawValue} — OK ({item.Reason})");
                }
                else
                {
                    invalidCount++;
                    sb.AppendLine($"[Строка {item.LineNumber}] {item.RawValue} — ОШИБКА ({item.Reason})");
                }
            }

            if (matches.Count == 0)
            {
                sb.AppendLine("Фрагменты формата ЧЧ.ММ.СС в файле не найдены.");
            }

            textBoxValid.Text = validCount.ToString();
            textBoxInvalid.Text = invalidCount.ToString();
            textBoxOutput.Text = sb.ToString();
        }

        private void btnOpen_Click(object? sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog(this) == DialogResult.OK)
            {
                ProcessFile(openFileDialog1.FileName);
            }
        }

        private void btnSample_Click(object? sender, EventArgs e)
        {
            string samplePath = Path.Combine(AppContext.BaseDirectory, "sample_times.txt");
            if (!File.Exists(samplePath))
            {
                samplePath = Path.Combine(Directory.GetCurrentDirectory(), "sample_times.txt");
            }

            if (!File.Exists(samplePath))
            {
                File.WriteAllLines(samplePath, new[]
                {
                    "Начало смены: 07.30.00, окончание: 23.00.00.",
                    "Полночь 00.00.00 и край суток 23.59.59.",
                    "Ошибочные записи: 24.00.00, 12.60.15, 08.15.77, 99.99.99.",
                    "Не путать с датой 28.11.2026 и IP 192.168.10.20."
                }, Encoding.UTF8);
            }

            ProcessFile(samplePath);
        }
    }
}
