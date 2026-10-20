using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace UP01_523_Zasetsky_Delivery
{
    public partial class MainWindow : Window
    {
        private bool isDarkTheme = false;

        public MainWindow()
        {
            InitializeComponent();
            MainFrame.Navigate(new Pages.AuthPage());
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            if (MainFrame.CanGoBack)
            {
                MainFrame.GoBack();
            }
        }
        private void BtnTheme_Click(object sender, RoutedEventArgs e)
        {
            var app = (App)Application.Current;
            app.Resources.MergedDictionaries.Clear();

            if (isDarkTheme)
            {
                app.Resources.MergedDictionaries.Add(new ResourceDictionary() { Source = new Uri("LightTheme.xaml", UriKind.Relative) });
                BtnTheme.Content = "Тёмная тема";
                isDarkTheme = false;
            }
            else
            {
                app.Resources.MergedDictionaries.Add(new ResourceDictionary() { Source = new Uri("DarkTheme.xaml", UriKind.Relative) });
                BtnTheme.Content = "Светлая тема";
                isDarkTheme = true;
            }
        }

        private void BtnExitApp_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Вы действительно хотите закрыть приложение?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                Application.Current.Shutdown();
            }
        }
    }
}
