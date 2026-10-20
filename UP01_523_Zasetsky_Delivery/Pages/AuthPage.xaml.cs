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
    public partial class AuthPage : Page
    {
        private int failedAttempts = 0;

        public AuthPage()
        {
            InitializeComponent();
        }

        public static string GetHash(string password)
        {
            using (var hash = SHA1.Create())
            {
                return string.Concat(hash.ComputeHash(Encoding.UTF8.GetBytes(password)).Select(x => x.ToString("X2")));
            }
        }

        public void CaptchaSwitch()
        {
            if (captcha.Visibility == Visibility.Visible)
            {
                captcha.Visibility = Visibility.Collapsed;
                captchaInput.Visibility = Visibility.Collapsed;
                labelCaptcha.Visibility = Visibility.Collapsed;
                submitCaptcha.Visibility = Visibility.Collapsed;

                labelLogin.Visibility = Visibility.Visible;
                labelPass.Visibility = Visibility.Visible;
                TextBoxLogin.Visibility = Visibility.Visible;
                txtHintLogin.Visibility = string.IsNullOrEmpty(TextBoxLogin.Text) ? Visibility.Visible : Visibility.Hidden;
                PasswordBox.Visibility = Visibility.Visible;
                txtHintPass.Visibility = string.IsNullOrEmpty(PasswordBox.Password) ? Visibility.Visible : Visibility.Hidden;
                ButtonEnter.Visibility = Visibility.Visible;
                ButtonReg.Visibility = Visibility.Visible;
            }
            else
            {
                TextBoxLogin.Clear();
                PasswordBox.Clear();

                captcha.Visibility = Visibility.Visible;
                captchaInput.Visibility = Visibility.Visible;
                labelCaptcha.Visibility = Visibility.Visible;
                submitCaptcha.Visibility = Visibility.Visible;

                labelLogin.Visibility = Visibility.Collapsed;
                labelPass.Visibility = Visibility.Collapsed;
                TextBoxLogin.Visibility = Visibility.Collapsed;
                txtHintLogin.Visibility = Visibility.Collapsed;
                PasswordBox.Visibility = Visibility.Collapsed;
                txtHintPass.Visibility = Visibility.Collapsed;
                ButtonEnter.Visibility = Visibility.Collapsed;
                ButtonReg.Visibility = Visibility.Collapsed;
            }
        }

        public void CaptchaChange()
        {
            string allowchar = "A,B,C,D,E,F,G,H,I,J,K,L,M,N,O,P,Q,R,S,T,U,V,W,X,Y,Z,a,b,c,d,e,f,g,h,i,j,k,l,m,n,o,p,q,r,s,t,u,v,w,y,z,1,2,3,4,5,6,7,8,9,0";
            string[] ar = allowchar.Split(',');
            string pwd = "";
            Random r = new Random();
            for (int i = 0; i < 6; i++)
            {
                pwd += ar[(r.Next(0, ar.Length))];
            }
            captcha.Text = pwd;
        }

        private void textBox_PreviewExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            if (e.Command == ApplicationCommands.Copy || e.Command == ApplicationCommands.Cut || e.Command == ApplicationCommands.Paste)
            {
                e.Handled = true;
            }
        }

        private void submitCaptcha_Click(object sender, RoutedEventArgs e)
        {
            if (captchaInput.Text != captcha.Text)
            {
                MessageBox.Show("Неверно введена капча", "Ошибка");
                CaptchaChange();
            }
            else
            {
                MessageBox.Show("Капча введена успешно, можете продолжить авторизацию", "Успех");
                CaptchaSwitch();
                failedAttempts = 0;
            }
        }

        private void ButtonEnter_OnClick(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(TextBoxLogin.Text) || string.IsNullOrEmpty(PasswordBox.Password))
            {
                MessageBox.Show("Введите логин или пароль", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string hashedPassword = GetHash(PasswordBox.Password);

            var user = Core.context.clients.FirstOrDefault(u => u.login == TextBoxLogin.Text && u.password_hash == hashedPassword);

            if (user == null)
            {
                MessageBox.Show("Пользователь с такими данными не найден!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                failedAttempts++;

                if (failedAttempts >= 3)
                {
                    if (captcha.Visibility != Visibility.Visible)
                    {
                        CaptchaSwitch();
                    }
                    CaptchaChange();
                    captchaInput.Clear();
                }
                return;
            }
            else
            {
                MessageBox.Show("Пользователь успешно найден!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                failedAttempts = 0;

                switch (user.role_id)
                {
                    case 1: 
                        NavigationService?.Navigate(new AdminPage());
                        break;
                    case 4:
                        NavigationService?.Navigate(new UserPage(user));
                        break;
                    default:
                        MessageBox.Show("Роль не распознана (ID: " + user.role_id + ")", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        break;
                }
            }
        }

        private void ButtonReg_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new RegPage());
        }

        private void TextBoxLogin_TextChanged(object sender, TextChangedEventArgs e)
        {
            txtHintLogin.Visibility = string.IsNullOrEmpty(TextBoxLogin.Text) ? Visibility.Visible : Visibility.Hidden;
        }

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            txtHintPass.Visibility = string.IsNullOrEmpty(PasswordBox.Password) ? Visibility.Visible : Visibility.Hidden;
        }
    }
}
