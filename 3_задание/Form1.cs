using System;
using System.Windows.Forms;

namespace TemperatureConverter
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnToFahrenheit_Click(object sender, EventArgs e)
        {
            ConvertToFahrenheit();
        }

        private void btnToKelvin_Click(object sender, EventArgs e)
        {
            ConvertToKelvin();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void ConvertToFahrenheit()
        {
            if (double.TryParse(textBoxCelsius.Text.Replace('.', ','), out double celsius))
            {
                double fahrenheit = (celsius * 9 / 5) + 32;
                labelFarenheit.Text = $"Фаренгейт: {fahrenheit:F2}";
            }
            else
            {
                MessageBox.Show("Введите корректное числовое значение температуры", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBoxCelsius.Focus();
                textBoxCelsius.SelectAll();
            }
        }

        private void ConvertToKelvin()
        {
            if (double.TryParse(textBoxCelsius.Text.Replace('.', ','), out double celsius))
            {
                double kelvin = celsius + 273.15;
                labelKelvin.Text = $"Кельвин: {kelvin:F2}";
            }
            else
            {
                MessageBox.Show("Введите корректное числовое значение температуры", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBoxCelsius.Focus();
                textBoxCelsius.SelectAll();
            }
        }

        private void ClearFields()
        {
            textBoxCelsius.Text = "";
            labelFarenheit.Text = "Фаренгейт:";
            labelKelvin.Text = "Кельвин:";
            textBoxCelsius.Focus();
        }

        private void textBoxCelsius_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Разрешаем цифры, запятую, точку, Backspace и минус
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && 
                e.KeyChar != ',' && e.KeyChar != '.' && e.KeyChar != '-')
            {
                e.Handled = true;
            }

            // Разрешаем минус только в начале
            if (e.KeyChar == '-' && textBoxCelsius.Text.Length > 0)
            {
                e.Handled = true;
            }
        }
    }
}