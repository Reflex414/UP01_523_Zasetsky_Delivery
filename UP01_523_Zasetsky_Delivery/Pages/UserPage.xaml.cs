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

namespace UP01_523_Zasetsky_Delivery.Pages
{
    public partial class UserPage : Page
    {
        private client _currentClient;

        public UserPage()
        {
            InitializeComponent();

            AdminFiltersPanel.Visibility = Visibility.Visible;
            ListUser.Visibility = Visibility.Visible;

            ClientPanel.Visibility = Visibility.Collapsed;
            ClientOrdersGrid.Visibility = Visibility.Collapsed;

            UpdateUsers();
        }

        public UserPage(client currentClient)
        {
            InitializeComponent();
            _currentClient = currentClient;

            ClientPanel.Visibility = Visibility.Visible;
            ClientOrdersGrid.Visibility = Visibility.Visible;

            AdminFiltersPanel.Visibility = Visibility.Collapsed;
            ListUser.Visibility = Visibility.Collapsed;

            LoadMyOrders();
        }

        private void LoadMyOrders()
        {
            if (_currentClient == null) return;

            var myOrders = Core.context.orders
                .Where(o => o.client_id == _currentClient.id)
                .OrderByDescending(o => o.order_date)
                .ToList();

            var displayList = myOrders.Select(o => new
            {
                o.id,
                o.order_date,
                o.address,
                o.total,
                o.status,
                OrderDetails = string.Join(", ", o.order_item.Select(oi => $"{oi.dish.name} ({oi.quantity})"))
            }).ToList();

            DGMyOrders.ItemsSource = displayList;
        }

        private void UpdateUsers()
        {
            if (!IsInitialized) return;

            try
            {
                var currentUsers = Core.context.clients.ToList();

                if (!string.IsNullOrWhiteSpace(fioFilterTextBox.Text))
                {
                    currentUsers = currentUsers.Where(x => x.company_name.ToLower().Contains(fioFilterTextBox.Text.ToLower())).ToList();
                }

                if (onlyAdminCheckBox.IsChecked == true)
                {
                    currentUsers = currentUsers.Where(x => x.role_id == 1).ToList();
                }

                if (sortComboBox.SelectedIndex == 0)
                {
                    currentUsers = currentUsers.OrderBy(x => x.company_name).ToList();
                }
                else
                {
                    currentUsers = currentUsers.OrderByDescending(x => x.company_name).ToList();
                }

                ListUser.ItemsSource = currentUsers;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при загрузке данных: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void fioFilterTextBox_TextChanged(object sender, TextChangedEventArgs e) => UpdateUsers();
        private void sortComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e) => UpdateUsers();
        private void onlyAdminCheckBox_Checked(object sender, RoutedEventArgs e) => UpdateUsers();
        private void onlyAdminCheckBox_Unchecked(object sender, RoutedEventArgs e) => UpdateUsers();

        private void clearFiltersButton_Click(object sender, RoutedEventArgs e)
        {
            fioFilterTextBox.Text = "";
            sortComboBox.SelectedIndex = 0;
            onlyAdminCheckBox.IsChecked = false;
            UpdateUsers();
        }

        private void ButtonAddClient_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new AddUserPage(null));
        }

        private void ButtonDelClient_Click(object sender, RoutedEventArgs e)
        {
            var selectedClient = ListUser.SelectedItem as client;
            if (selectedClient == null)
            {
                MessageBox.Show("Выберите клиента для удаления!", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (MessageBox.Show($"Вы точно хотите удалить клиента {selectedClient.company_name}?", "Внимание",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    Core.context.clients.Remove(selectedClient);
                    Core.context.SaveChanges();
                    MessageBox.Show("Клиент удален!");
                    UpdateUsers(); 
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при удалении: " + ex.Message);
                }
            }
        }

        private void ListUser_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            var selectedClient = ListUser.SelectedItem as client;
            if (selectedClient != null)
            {
                NavigationService?.Navigate(new AddUserPage(selectedClient));
            }
        }

        private void ButtonCreateOrder_Click(object sender, RoutedEventArgs e)
        {
            if (_currentClient != null)
            {
                NavigationService?.Navigate(new CreateOrderPage(_currentClient));
            }
        }

        private void BtnChangePass_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new ChangePassPage());
        }

        private void BtnExit_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Вы действительно хотите выйти?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                NavigationService.Navigate(new AuthPage());
                NavigationService.RemoveBackEntry();
            }
        }
    }
}
