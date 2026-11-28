using System;
using System.Windows.Forms;

namespace Lab8
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void OpenTask(Form form)
        {
            form.ShowDialog(this);
        }

        private void btnTask1_Click(object? sender, EventArgs e) => OpenTask(new Task1Form());
        private void btnTask2_Click(object? sender, EventArgs e) => OpenTask(new Task2Form());
        private void btnTask3_Click(object? sender, EventArgs e) => OpenTask(new Task3Form());
        private void btnTask4_Click(object? sender, EventArgs e) => OpenTask(new Task4Form());
        private void btnTask5_Click(object? sender, EventArgs e) => OpenTask(new Task5Form());
        private void btnTask6_Click(object? sender, EventArgs e) => OpenTask(new Task6Form());
    }
}
