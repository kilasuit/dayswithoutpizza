using Microsoft.Maui.Controls;
using System;

namespace XPlatApp
{
    public class MainPage : ContentPage
    {
        Label daysLabel;
        Button updateButton;
        DatePicker datePicker;
        const string LastPizzaKey = "LastPizzaDate";

        public MainPage()
        {
            daysLabel = new Label { FontSize = 24, HorizontalOptions = LayoutOptions.Center };
            updateButton = new Button { Text = "Update Last Pizza Date" };
            datePicker = new DatePicker { MaximumDate = DateTime.Today, Date = DateTime.Today };
            updateButton.Clicked += UpdateButton_Clicked;

            Content = new StackLayout
            {
                Padding = 40,
                Children = {
                    new Label { Text = "🍕 Days Without Pizza 🍕", FontSize = 32, HorizontalOptions = LayoutOptions.Center },
                    daysLabel,
                    datePicker,
                    updateButton
                }
            };
            LoadLastPizzaDate();
        }

        void LoadLastPizzaDate()
        {
            var lastPizza = Preferences.Default.Get(LastPizzaKey, DateTime.Today.ToString("yyyy-MM-dd"));
            var lastPizzaDate = DateTime.Parse(lastPizza);
            var days = (DateTime.Today - lastPizzaDate).Days;
            daysLabel.Text = $"{days} day(s) since last pizza!";
            datePicker.Date = lastPizzaDate;
        }

        void UpdateButton_Clicked(object sender, EventArgs e)
        {
            Preferences.Default.Set(LastPizzaKey, datePicker.Date.ToString("yyyy-MM-dd"));
            LoadLastPizzaDate();
        }
    }
}
