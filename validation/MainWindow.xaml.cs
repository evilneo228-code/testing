using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Text.RegularExpressions;
using System.Windows;


namespace validation
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private string phone = "";

        public MainWindow()
        {
            InitializeComponent();
        }

        private void GetData(object sender, RoutedEventArgs e)
        {
            try
            {
                var req = WebRequest.Create("http://localhost:4444/TransferSimulator/mobilePhone");
                req.Timeout = 5000;

                using (var res = req.GetResponse())
                using (var sr = new StreamReader(res.GetResponseStream()))
                {
                    string json = sr.ReadToEnd();
                    var match = Regex.Match(json, @"""value""\s*:\s*""([^""]+)""");

                    if (match.Success)
                    {
                        phone = match.Groups[1].Value.Trim();
                        PhoneBox.Text = phone;
                        ResultText.Text = "Получено!";

                    }
                    else
                    {
                        ResultText.Text = "Не удалось найти номер";

                    }
                }
            }
            catch (Exception ex)
            {
                ResultText.Text = "Ошибка: " + ex.Message;

            }
        }

        private void PushData(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(phone))
            {
                ResultText.Text = "Сначала нажмите 'Получить'!";

                return;
            }

            string pattern = @"^\+7 \d{3} \d{3}-\d{2}-\d{2}$";

            if (Regex.IsMatch(phone, pattern))
            {
                ResultText.Text = "Успешно";

            }
            else
            {
                ResultText.Text = "Ошибка: неверный формат";

            }
        }
    }
}