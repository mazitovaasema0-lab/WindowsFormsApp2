using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            listBox1.Items.AddRange(new string[] { "+", "-", "*", "/" });

            // Устанавливаем начальные значения (опционально)
            textBox1.Text = "0";
            textBox2.Text = "0";
        }

        private void UpdateResult()
        {
            // Проверяем, выбрана ли операция
            if (listBox1.SelectedIndex == -1)
            {
                textBox3.Text = "Выберите операцию";
                return;
            }

            // Проверяем, что оба текстовых поля не пустые
            if (string.IsNullOrWhiteSpace(textBox1.Text) || string.IsNullOrWhiteSpace(textBox2.Text))
            {
                textBox3.Text = "Введите оба числа";
                return;
            }

            // Пытаемся преобразовать оба ввода в числа
            if (!double.TryParse(textBox1.Text, out double firstValue))
            {
                textBox3.Text = "Ошибка: первое число";
                return;
            }

            if (!double.TryParse(textBox2.Text, out double secondValue))
            {
                textBox3.Text = "Ошибка: второе число";
                return;
            }

            double result = 0;
            string op = listBox1.SelectedItem.ToString();

            switch (op)
            {
                case "+":
                    result = firstValue + secondValue;
                    break;

                case "-":
                    result = firstValue - secondValue;
                    break;

                case "*":
                    result = firstValue * secondValue;
                    break;

                case "/":
                    if (secondValue == 0)
                    {
                        textBox3.Text = "Деление на ноль!";
                        return;
                    }
                    result = firstValue / secondValue;
                    break;

                default:
                    textBox3.Text = "Неизвестная операция";
                    return;
            }

            textBox3.Text = result.ToString();
        }

        // Событие при изменении текста в TextBox1
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            UpdateResult();
        }

        // Событие при изменении текста в TextBox2
        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            UpdateResult();
        }

        // Событие при изменении выбранной операции в ListBox
        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateResult();
        }
    }
}
