using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace zad4_Shitov.Views
{
    public partial class ResultPage : ContentPage
    {
        public ResultPage(
            double sum,
            int months,
            double annualRate,
            string paymentType,
            double monthlyPayment,
            double totalPayment,
            double overpayment)
        {
            InitializeComponent();

            // Информация о кредите
            AmountLabel.Text = $"Сумма кредита: {sum:N2} ₽";
            TermLabel.Text = $"Срок: {months} месяцев";
            RateLabel.Text = $"Процентная ставка: {annualRate:F1}%";
            PaymentTypeLabel.Text = $"Тип платежа: {paymentType}";

            // Результаты
            MonthlyPaymentLabel.Text = $"Ежемесячный платёж: {monthlyPayment:N2} ₽";
            TotalPaymentLabel.Text = $"Общая сумма выплат: {totalPayment:N2} ₽";
            OverpaymentLabel.Text = $"Переплата: {overpayment:N2} ₽";

            // Комментарий
            if (paymentType == "Аннуитетный")
            {
                CommentLabel.Text = "Аннуитетный платёж — одинаковые платежи в течение всего срока.\n\n" +
                    "Плюсы: легко планировать бюджет.\n\n" +
                    "Минусы: переплата больше.";
            }
            
        }

        private async void OnBackClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}