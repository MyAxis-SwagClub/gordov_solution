using System.Windows;
using System.Windows.Controls;
using CanteenApp.Pages;

namespace CanteenApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            // При запуске открываем главную страницу
            NavigateTo(new MenuPage());
        }

        /// <summary>Переходим на страницу и показываем/скрываем кнопку "Главная".</summary>
        public void NavigateTo(Page page)
        {
            MainFrame.Navigate(page);
            // Кнопка нужна на всех страницах кроме главной
            BtnHome.Visibility = page is MenuPage ? Visibility.Collapsed : Visibility.Visible;
        }

        private void BtnHome_Click(object sender, RoutedEventArgs e)
        {
            NavigateTo(new MenuPage());
        }
    }
}
