using System;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Input;

namespace Homework_ISRPO_lab_16_
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        private void btnRegister_Click(object sender, RoutedEventArgs e)
        {
            string name = txtName.Text.Trim();
            string ageText = txtAge.Text.Trim();
            string password = txtPassword.Password;

            if (string.IsNullOrEmpty(name))
            {
                ShowMessage("Имя не должно быть пустым!", "Ошибка");
                txtName.Focus();
                return;
            }

            if (string.IsNullOrEmpty(ageText))
            {
                ShowMessage("Введите возраст!", "Ошибка");
                txtAge.Focus();
                return;
            }

            if (!int.TryParse(ageText, out int age))
            {
                ShowMessage("Возраст должен быть числом!", "Ошибка");
                txtAge.Focus();
                return;
            }

            if (age < 1 || age > 120)
            {
                ShowMessage("Возраст должен быть от 1 до 120 лет!", "Ошибка");
                txtAge.Focus();
                return;
            }

            if (string.IsNullOrEmpty(password))
            {
                ShowMessage("Введите пароль!", "Ошибка");
                txtPassword.Focus();
                return;
            }

            if (password.Length < 6)
            {
                ShowMessage("Пароль должен содержать не менее 6 символов!", "Ошибка");
                txtPassword.Focus();
                return;
            }

            ShowMessage($"Регистрация успешна!\nИмя: {name}\nВозраст: {age}", "Успех");

        }
        private void ShowMessage(string message, string type)
        {
            if (type == "Успех")
            {
                txtMessage.Foreground = System.Windows.Media.Brushes.Green;
                txtMessage.Text = message;
            }
            else
            {
                txtMessage.Foreground = System.Windows.Media.Brushes.Red;
                txtMessage.Text = message;
            }
        }
    }
}
