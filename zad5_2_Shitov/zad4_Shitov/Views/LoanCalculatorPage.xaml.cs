using System;

using Xamarin.Forms;

namespace zad4_Shitov.Views
{
    public partial class LoanCalculatorPage : ContentPage
    {
        private string userSurname;

        public LoanCalculatorPage(string surname)
        {
            InitializeComponent();
            userSurname = surname;
            RateSlider.ValueChanged += RateSlider_ValueChanged;
            WelcomeUserLabel.Text = $"Добро пожаловать, {userSurname}!";
        }

        private void RateSlider_ValueChanged(object sender, ValueChangedEventArgs e)
        {
            RateLabel.Text = $"{e.NewValue:F1}%";
        }

        private async void OnCalculateClicked(object sender, EventArgs e)
        {
            if (!double.TryParse(SumEntry.Text, out double sum) || sum <= 0)
            {
                await DisplayAlert("Ошибка", "Введите корректную сумму кредита", "OK");
                return;
            }

            if (!int.TryParse(TermEntry.Text, out int months) || months <= 0)
            {
                await DisplayAlert("Ошибка", "Введите корректный срок (месяцев)", "OK");
                return;
            }

            double annualRate = RateSlider.Value;
            string paymentType = PaymentPicker.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(paymentType))
            {
                await DisplayAlert("Ошибка", "Выберите тип платежа", "OK");
                return;
            }

            double monthlyPayment = 0;
            double totalPayment = 0;
            double overpayment = 0;

            if (paymentType == "Аннуитетный")
            {
                double monthlyRate = annualRate / 100 / 12;
                double annuityRatio = monthlyRate * Math.Pow(1 + monthlyRate, months) / (Math.Pow(1 + monthlyRate, months) - 1);
                monthlyPayment = sum * annuityRatio;
                totalPayment = monthlyPayment * months;
                overpayment = totalPayment - sum;
            }

            var resultPage = new ResultPage(sum, months, annualRate, paymentType,
                                            monthlyPayment, totalPayment, overpayment);
            await Navigation.PushAsync(resultPage);
        }
    }
}