using Microsoft.Maui.Controls;
using System.Collections.Generic;
using System.Linq;
using XPlatApp.Models;

namespace XPlatApp
{
    public class PizzaHistoryPage : ContentPage
    {
        ListView historyList;
        Button addButton;
        List<PizzaEvent> pizzaHistory = new();

        public PizzaHistoryPage()
        {
            Title = "Pizza History";
            historyList = new ListView { ItemTemplate = new DataTemplate(() =>
                new TextCell { Text = "{Binding Date, StringFormat='yyyy-MM-dd'}", Detail = "{Binding Place} - {Binding What}" }) };
            addButton = new Button { Text = "Add Pizza Event" };
            addButton.Clicked += (s, e) => Navigation.PushAsync(new AddPizzaEventPage(pizzaHistory));
            Content = new StackLayout
            {
                Padding = 20,
                Children = { historyList, addButton }
            };
            LoadHistory();
        }

        void LoadHistory()
        {
            // TODO: Load from storage
            historyList.ItemsSource = pizzaHistory.OrderByDescending(p => p.Date).ToList();
        }
    }
}
