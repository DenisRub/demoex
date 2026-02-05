using PZ22.ApplicationData;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace PZ22.PageMain
{
    public partial class PageLogin : Page
    {
        public PageLogin()
        {
            InitializeComponent();
        }

        // КНОПКА "ВОЙТИ" - полный код из ИК
        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Поиск пользователя как в ИК
                var userObj = AppConnect.model0db.User.FirstOrDefault(
                    x => x.Login == txbLogin.Text && x.Password == psbPassword.Password);

                if (userObj == null)
                {
                    MessageBox.Show("Такого пользователя нет!",
                        "Ошибка при авторизации!",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error);
                }
                else
                {
                    // Switch по роли как в ИК
                    switch (userObj.IdRole)
                    {
                        case 1: // Администратор
                            MessageBox.Show("Здравствуйте, Администратор " + userObj.Name + "!",
                                "Уведомление",
                                MessageBoxButton.OK,
                                MessageBoxImage.Information);
                            // Переход на страницу администратора
                            AppFrame.frameMain.Navigate(new PageAdmin.PageMenuAdmin());
                            break;

                        case 2: // Ученик
                            MessageBox.Show("Здравствуйте, Ученик " + userObj.Name + "!",
                                "Уведомление",
                                MessageBoxButton.OK,
                                MessageBoxImage.Information);
                            // Переход на страницу ученика
                            var studentPage = new PageStudent.PageAccountStudent();
                            // Передаем данные как вы просили
                            studentPage.txtStudentName.Text = userObj.Name;
                            studentPage.txtStudentLogin.Text = userObj.Login;
                            studentPage.txtLastLogin.Text = DateTime.Now.ToString("dd.MM.yyyy HH:mm");

                            AppFrame.frameMain.Navigate(studentPage);
                            break;

                        default:
                            MessageBox.Show("Данные не обнаружены!",
                                "Уведомление",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                            break;
                    }
                }
            }
            catch (Exception Ex)
            {
                // Обработка ошибок как в ИК
                MessageBox.Show("Ошибка " + Ex.Message.ToString() +
                    " Критическая работа приложения!",
                    "Уведомление",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
        }

        // КНОПКА "РЕГИСТРАЦИЯ" - как в ИК
        private void btnRegIn_Click(object sender, RoutedEventArgs e)
        {
            // Переход на страницу регистрации
            AppFrame.frameMain.Navigate(new PageCreateAcc());
        }
    }
}