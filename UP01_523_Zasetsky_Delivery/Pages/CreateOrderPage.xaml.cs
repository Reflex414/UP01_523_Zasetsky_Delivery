using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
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
    public class OrderItemViewModel
    {
        public int DishId { get; set; }
        public string DishName { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public decimal Total => Price * Quantity;
    }

    public partial class CreateOrderPage : Page
    {
        private client _currentClient;
        private decimal _selectedDishPrice = 0;
        private ObservableCollection<OrderItemViewModel> _cartItems = new ObservableCollection<OrderItemViewModel>();

        public CreateOrderPage(client currentClient)
        {
            InitializeComponent();
            _currentClient = currentClient;

            CBMenu.ItemsSource = Core.context.dishes.ToList();
            CBMenu.DisplayMemberPath = "name";

            DGSelectedItems.ItemsSource = _cartItems;

            TBAddress.TextChanged += (s, e) => { tbAddressHint.Visibility = string.IsNullOrEmpty(TBAddress.Text) ? Visibility.Visible : Visibility.Hidden; };
        }

        private void TBQuantity_PreviewTextInput(object sender, System.Windows.Input.TextCompositionEventArgs e)
        {
            Regex regex = new Regex("[^0-9]+");
            e.Handled = regex.IsMatch(e.Text);
        }

        private void CBMenu_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CBMenu.SelectedItem is dish selectedDish)
            {
                _selectedDishPrice = selectedDish.price;
            }
        }

        private void ButtonAddItem_Click(object sender, RoutedEventArgs e)
        {
            if (CBMenu.SelectedItem == null)
            {
                MessageBox.Show("Выберите блюдо!", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(TBQuantity.Text, out int quantity) || quantity <= 0)
            {
                MessageBox.Show("Введите корректное количество!", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var selectedDish = (dish)CBMenu.SelectedItem;

            var existingItem = _cartItems.FirstOrDefault(x => x.DishId == selectedDish.id);
            if (existingItem != null)
            {

                existingItem.Quantity += quantity;
                DGSelectedItems.Items.Refresh();
            }
            else
            {
                _cartItems.Add(new OrderItemViewModel
                {
                    DishId = selectedDish.id,
                    DishName = selectedDish.name,
                    Price = selectedDish.price,
                    Quantity = quantity
                });
            }

            UpdateTotalInfo();
        }

        private void ButtonRemoveItem_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var item = button.DataContext as OrderItemViewModel;
            if (item != null)
            {
                _cartItems.Remove(item);
                UpdateTotalInfo();
            }
        }

        private void UpdateTotalInfo()
        {
            decimal total = _cartItems.Sum(x => x.Total);
            TbTotalInfo.Text = $"Итого: {total:N2} руб.";
        }

        private void ButtonConfirm_Click(object sender, RoutedEventArgs e)
        {
            if (_cartItems.Count == 0)
            {
                MessageBox.Show("Добавьте хотя бы одно блюдо в заказ!", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(TBAddress.Text))
            {
                MessageBox.Show("Укажите адрес доставки!", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                decimal totalSum = _cartItems.Sum(x => x.Total);

                var newOrder = new order
                {
                    client_id = _currentClient.id,
                    menu_id = 1, 
                    order_date = DateTime.Now,
                    status = "Новый",
                    total = totalSum,
                    address = TBAddress.Text
                };

                foreach (var item in _cartItems)
                {
                    var newOrderItem = new order_item
                    {
                        dish_id = item.DishId,
                        quantity = item.Quantity,
                        price = item.Price
                    };
                    newOrder.order_item.Add(newOrderItem);
                }

                Core.context.orders.Add(newOrder);
                Core.context.SaveChanges();

                MessageBox.Show("Заказ успешно оформлен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                NavigationService?.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при оформлении заказа: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ButtonBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.GoBack();
        }
    }
}
