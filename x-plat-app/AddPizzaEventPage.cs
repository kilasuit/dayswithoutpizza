using Microsoft.Maui.Controls;
using System;
using System.Collections.Generic;
using XPlatApp.Models;

namespace XPlatApp
{
    public class AddPizzaEventPage : ContentPage
    {
        DatePicker datePicker;
        Picker placePicker;
        Picker whatPicker;
        Entry newPlaceEntry;
        Entry newWhatEntry;
        Button saveButton;
        List<PizzaEvent> pizzaHistory;
        List<string> places = new() { "Luigi's", "Domino's" };
        List<string> whats = new() { "Pepperoni", "Veggie Supreme" };

        public AddPizzaEventPage(List<PizzaEvent> history)
        {
            pizzaHistory = history;
            Title = "Add Pizza Event";
            datePicker = new DatePicker { Date = DateTime.Today, MaximumDate = DateTime.Today };
            placePicker = new Picker { Title = "Place", ItemsSource = places };
            whatPicker = new Picker { Title = "What", ItemsSource = whats };
            newPlaceEntry = new Entry { Placeholder = "Or add new place" };
            newWhatEntry = new Entry { Placeholder = "Or add new pizza type" };
            saveButton = new Button { Text = "Save" };
            saveButton.Clicked += SaveButton_Clicked;
            Content = new StackLayout
            {
                Padding = 20,
                Children = {
                    new Label { Text = "Date:" }, datePicker,
                    new Label { Text = "Place:" }, placePicker, newPlaceEntry,
                    new Label { Text = "What:" }, whatPicker, newWhatEntry,
                    saveButton
                }
            };
        }

        void SaveButton_Clicked(object sender, EventArgs e)
        {
            var place = string.IsNullOrWhiteSpace(newPlaceEntry.Text) ? (string)placePicker.SelectedItem : newPlaceEntry.Text;
            var what = string.IsNullOrWhiteSpace(newWhatEntry.Text) ? (string)whatPicker.SelectedItem : newWhatEntry.Text;
            if (string.IsNullOrWhiteSpace(place) || string.IsNullOrWhiteSpace(what))
            {
                DisplayAlert("Error", "Please select or enter both place and pizza type.", "OK");
                return;
            }
            pizzaHistory.Add(new PizzaEvent { Date = datePicker.Date, Place = place, What = what });
            // TODO: Save to storage
            Navigation.PopAsync();
        }
    }
}
