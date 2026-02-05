using PZ22.ApplicationData;
using PZ22.PageMain;
using System.Windows;
using System.Windows.Controls;

namespace PZ22
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // Подключение к БД как в ИК
            AppConnect.model0db = new AcademyWsrEntities();

            // Назначаем фрейм как в ИК
            AppFrame.frameMain = FrmMain;

            // Обновляем заголовок при навигации
            FrmMain.Navigated += FrmMain_Navigated;

            // Загружаем страницу авторизации как в ИК
            FrmMain.Navigate(new PageLogin());
        }

        private void FrmMain_Navigated(object sender, System.Windows.Navigation.NavigationEventArgs e)
        {
            // Обновляем заголовок в верхней панели
            if (e.Content is Page page && !string.IsNullOrEmpty(page.Title))
            {
                txtPageTitle.Text = page.Title;
            }
        }
    }
}