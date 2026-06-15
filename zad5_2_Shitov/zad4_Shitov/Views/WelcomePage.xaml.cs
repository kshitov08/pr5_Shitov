using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;

namespace zad4_Shitov.Views
{
    public partial class WelcomePage : ContentPage
    {
        public WelcomePage()
        {
            InitializeComponent();
        }

        private async void OnSignInClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(SurnameEntry.Text))
            {
                ErrorLabel.Text = "Пожалуйста, введите фамилию!";
                return;
            }

            ErrorLabel.Text = "";

            string surname = SurnameEntry.Text.Trim();

            var carouselPage = new CarouselPage
            {
                Children =
                {
                    new LoanCalculatorPage(surname) { Title = "Кредитный калькулятор" },
                    new ExchangeRatesPage() { Title = "Курсы валют" }
                }
            };

            await Navigation.PushAsync(carouselPage);
        }
    }
}