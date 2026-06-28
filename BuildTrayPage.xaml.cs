using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using CanteenApp.Core;

namespace CanteenApp.Pages
{
    public partial class CheckoutPage : Page
    {
        // Id блюд, выбранных на предыдущей странице
        private readonly List<int> _selectedDishIds;
        private decimal _totalAmount;

        public CheckoutPage(List<int> selectedDishIds)
        {
            InitializeComponent();
            _selectedDishIds = selectedDishIds;

            LoadSeats();
            LoadPaymentMethods();
            CalcAndShowTotal();

            // Пересчёт сдачи при вводе суммы
            TxtCash.TextChanged += TxtCash_TextChanged;
        }

        // ─── Загрузка свободных мест ──────────────────────────────────────
        private void LoadSeats()
        {
            var seats = Core.GetFreeSeats();
            CmbSeat.ItemsSource = seats;
            if (seats.Count > 0)
                CmbSeat.SelectedIndex = 0;
        }

        private void LoadPaymentMethods()
        {
            CmbPayment.ItemsSource = Core.GetPaymentMethods();
            CmbPayment.SelectedIndex = 0;
        }

        // ─── Считаем сумму (тут нет запроса в БД — цены уже в объектах) ───
        private void CalcAndShowTotal()
        {
            // Берём объекты Dishes по Id через отдельный запрос
            _totalAmount = 0;
            foreach (var id in _selectedDishIds)
            {
                // Получаем блюдо из уже загруженного списка — просто запрос
                var dish = Core.GetDishesByType(0); // нет — делаем правильно:
            }

            // Правильный способ: суммируем цены из БД через Core
            _totalAmount = CalcTotal(_selectedDishIds);
            TxtTotal.Text = $"{_totalAmount:N2} ₽";
        }

        // Вспомогательный метод суммирования цен выбранных блюд
        private decimal CalcTotal(List<int> dishIds)
        {
            if (dishIds.Count == 0) return 0;
            decimal sum = 0;
            // GetAllDishes уже загружен в MenuPage; чтобы не дублировать запрос,
            // передаём сюда Id и считаем суммарно через Core
            var all = Core.GetAllDishes();
            foreach (var d in all)
                if (dishIds.Contains(d.Id))
                    sum += d.Price;
            return sum;
        }

        // ─── Показываем/скрываем поле наличных ───────────────────────────
        private void CmbPayment_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CmbPayment.SelectedItem is PaymentMethods pm)
                CashPanel.Visibility = pm.MethodName == "Наличные"
                    ? Visibility.Visible
                    : Visibility.Collapsed;
        }

        // ─── Считаем сдачу на лету ───────────────────────────────────────
        private void TxtCash_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (decimal.TryParse(TxtCash.Text, out decimal cash))
            {
                decimal change = cash - _totalAmount;
                TxtChange.Text = change >= 0
                    ? $"Сдача: {change:N2} ₽"
                    : "⚠ Сумма меньше стоимости заказа";
            }
            else
            {
                TxtChange.Text = string.Empty;
            }
        }

        // ─── Подтверждение заказа ─────────────────────────────────────────
        private void BtnConfirm_Click(object sender, RoutedEventArgs e)
        {
            if (CmbSeat.SelectedItem == null)
            {
                MessageBox.Show("Выберите место.", "Внимание",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (CmbPayment.SelectedItem == null)
            {
                MessageBox.Show("Выберите способ оплаты.", "Внимание",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int seatId          = (int)CmbSeat.SelectedValue;
            int paymentMethodId = (int)CmbPayment.SelectedValue;
            decimal? cashGiven  = null;

            // Если наличные — проверяем введённую сумму
            if (CmbPayment.SelectedItem is PaymentMethods pm && pm.MethodName == "Наличные")
            {
                if (!decimal.TryParse(TxtCash.Text, out decimal cash) || cash < _totalAmount)
                {
                    MessageBox.Show("Введите корректную сумму наличных (не меньше стоимости заказа).",
                                    "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                cashGiven = cash;
            }

            try
            {
                // Создаём заказ в БД
                var order = Core.PlaceOrder(
                    seatId,
                    paymentMethodId,
                    _selectedDishIds,
                    new List<int>(), // комбо не выбирались (страница подноса)
                    cashGiven);

                // Переходим на страницу подтверждения
                var win = (MainWindow)Window.GetWindow(this);
                win.NavigateTo(new ConfirmationPage(order, cashGiven));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении заказа:\n{ex.Message}",
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
