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
    public partial class RegPage : Page
    {
        public RegPage()
        {
            InitializeComponent();
            comboBxRole.SelectedIndex = 0;
        }

        public static string GetHash(string password)
        {
            using (var hash = SHA1.Create())
            {
                return string.Concat(hash.ComputeHash(Encoding.UTF8.GetBytes(password)).Select(x => x.ToString("X2")));
            }
        }

        private void regButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(txtbxLog.Text) || string.IsNullOrEmpty(txtbxFIO.Text) ||
                string.IsNullOrEmpty(passBxFrst.Password) || string.IsNullOrEmpty(passBxScnd.Password))
            {
                MessageBox.Show("Заполните все поля!", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var userCheck = Core.context.clients.FirstOrDefault(u => u.login == txtbxLog.Text);
            if (userCheck != null)
            {
                MessageBox.Show("Пользователь с таким логином уже существует!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (passBxFrst.Password.Length >= 6)
            {
                bool en = true;
                bool number = false;

                for (int i = 0; i < passBxFrst.Password.Length; i++)
                {
                    if (passBxFrst.Password[i] >= '0' && passBxFrst.Password[i] <= '9') number = true;
                    else if (!((passBxFrst.Password[i] >= 'A' && passBxFrst.Password[i] <= 'Z') || (passBxFrst.Password[i] >= 'a' && passBxFrst.Password[i] <= 'z'))) en = false;
                }

                if (!en)
                    MessageBox.Show("Используйте только английскую раскладку для пароля!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                else if (!number)
                    MessageBox.Show("Добавьте хотя бы одну цифру в пароль!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                else if (passBxFrst.Password != passBxScnd.Password)
                {
                    MessageBox.Show("Пароли не совпадают!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                else
                {
                    try
                    {
                        int selectedRoleId = comboBxRole.SelectedIndex == 0 ? 4 : 1;

                        client newUser = new client
                        {
                            company_name = txtbxFIO.Text, 
                            login = txtbxLog.Text,
                            password_hash = GetHash(passBxFrst.Password),
                            role_id = selectedRoleId
                        };

                        Core.context.clients.Add(newUser);
                        Core.context.SaveChanges();

                        MessageBox.Show("Пользователь успешно зарегистрирован!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                        txtbxLog.Clear();
                        passBxFrst.Clear();
                        passBxScnd.Clear();
                        txtbxFIO.Clear();
                        comboBxRole.SelectedIndex = 0;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка при сохранении в базу данных: " + ex.Message, "Критическая ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Пароль слишком короткий, должно быть минимум 6 символов!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnBackToAuth_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.GoBack();
        }

        private void txtbxLog_TextChanged(object sender, TextChangedEventArgs e)
        {
            lblLogHitn.Visibility = string.IsNullOrEmpty(txtbxLog.Text) ? Visibility.Visible : Visibility.Hidden;
        }

        private void passBxFrst_PasswordChanged(object sender, RoutedEventArgs e)
        {
            lblPassHitn.Visibility = string.IsNullOrEmpty(passBxFrst.Password) ? Visibility.Visible : Visibility.Hidden;
        }

        private void passBxScnd_PasswordChanged(object sender, RoutedEventArgs e)
        {
            lblPassSecHitn.Visibility = string.IsNullOrEmpty(passBxScnd.Password) ? Visibility.Visible : Visibility.Hidden;
        }

        private void txtbxFIO_TextChanged(object sender, TextChangedEventArgs e)
        {
            lblFioHitn.Visibility = string.IsNullOrEmpty(txtbxFIO.Text) ? Visibility.Visible : Visibility.Hidden;
        }
    }
}
