using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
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

namespace UP01_523_Zasetsky_Delivery.Pages
{
    public partial class AddUserPage : Page
    {
        private client _currentClient = new client();
        private string _originalHash; 

        public AddUserPage(client selectedClient)
        {
            InitializeComponent();

            if (selectedClient != null)
            {
                _currentClient = selectedClient;
                _originalHash = _currentClient.password_hash;

                if (_currentClient.role_id == 1)
                    CBRole.SelectedIndex = 0; 
                else
                    CBRole.SelectedIndex = 1; 


                tbPassHint.Visibility = Visibility.Visible;
            }
            else
            {
                _currentClient.role_id = 4; 
                CBRole.SelectedIndex = 1;
                tbPassHint.Visibility = Visibility.Collapsed;
            }

            DataContext = _currentClient;
        }

        public static string GetHash(string password)
        {
            using (var hash = SHA1.Create())
            {
                return string.Concat(hash.ComputeHash(Encoding.UTF8.GetBytes(password)).Select(x => x.ToString("X2")));
            }
        }

        private void ButtonSave_Click(object sender, RoutedEventArgs e)
        {
            StringBuilder errors = new StringBuilder();

            if (string.IsNullOrWhiteSpace(_currentClient.login)) errors.AppendLine("Укажите логин!");
            if (string.IsNullOrWhiteSpace(_currentClient.company_name)) errors.AppendLine("Укажите название/ФИО!");

            if (_currentClient.id == 0 && string.IsNullOrWhiteSpace(PBPassword.Password))
            {
                errors.AppendLine("Укажите пароль для нового пользователя!");
            }

            if (errors.Length > 0)
            {
                MessageBox.Show(errors.ToString(), "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (CBRole.SelectedItem is ComboBoxItem selectedRole)
            {
                _currentClient.role_id = int.Parse(selectedRole.Tag.ToString());
            }

            if (_currentClient.id == 0 || !string.IsNullOrWhiteSpace(PBPassword.Password))
            {
                _currentClient.password_hash = GetHash(PBPassword.Password);
            }

            if (_currentClient.id == 0)
            {
                Core.context.clients.Add(_currentClient);
            }

            try
            {
                Core.context.SaveChanges();
                MessageBox.Show("Данные успешно сохранены!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                NavigationService?.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void ButtonBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.GoBack();
        }
    }
}
