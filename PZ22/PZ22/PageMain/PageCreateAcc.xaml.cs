using PZ22.ApplicationData;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace PZ22.PageMain
{
    public partial class PageCreateAcc : Page
    {
        public PageCreateAcc()
        {
            InitializeComponent();
        }

        // Проверка совпадения паролей как в ИК
        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (psbPass.Password != txbPass.Text)
            {
                btnCreate.IsEnabled = false;
                psbPass.Background = Brushes.LightCoral;
                psbPass.BorderBrush = Brushes.Red;
            }
            else
            {
                btnCreate.IsEnabled = true;
                psbPass.Background = Brushes.LightGreen;
                psbPass.BorderBrush = Brushes.Green;
            }
        }

        // Кнопка "Назад" как в ИК
        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            AppFrame.frameMain.GoBack();
        }

        // Кнопка "Создать" как в ИК
        private void btnCreate_Click(object sender, RoutedEventArgs e)
        {
            // Проверка существования логина
            if (AppConnect.model0db.User.Count(x => x.Login == txbLogin.Text) > 0)
            {
                MessageBox.Show("Пользователь с таким логином есть!",
                    "Уведомление",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                return;
            }

            try
            {
                // Создание нового пользователя
                User userObj = new User()
                {
                    Login = txbLogin.Text,
                    Name = txbName.Text,
                    Password = txbPass.Text,
                    IdRole = 2  // Роль "Ученик"
                };

                // Добавление в БД
                AppConnect.model0db.User.Add(userObj);
                AppConnect.model0db.SaveChanges();

                MessageBox.Show("Данные успешно добавлены!",
                    "Уведомление",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                // Возврат на страницу авторизации
                AppFrame.frameMain.GoBack();
            }
            catch
            {
                MessageBox.Show("Ошибка при добавлении данных!",
                    "Уведомление",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }
    }
}