using Microsoft.Maui.Controls;
using System.Text.RegularExpressions;

namespace Signup
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnSignUpClicked(object sender, EventArgs e)
        {
            string username = usernameEntry.Text?.Trim() ?? "";
            string email = emailEntry.Text?.Trim() ?? "";
            string password = passwordEntry.Text ?? "";
            string confirmPassword = confirmPasswordEntry.Text ?? "";

            // Validate empty fields
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(email) ||
                string.IsNullOrEmpty(password) || string.IsNullOrEmpty(confirmPassword))
            {
                ShowError("Please fill in all fields.");
                return;
            }

            // Validate email format
            if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                ShowError("Please enter a valid email address.");
                return;
            }

            // Check password match
            if (password != confirmPassword)
            {
                ShowError("Passwords do not match.");
                return;
            }

            // Check password strength
            if (password.Length < 6)
            {
                ShowError("Password must be at least 6 characters long.");
                return;
            }

            errorLabel.IsVisible = false;

            // Show confirmation
            await DisplayAlert("Success", "Signup completed successfully!", "OK");

            // Navigate to ProfilePage using Shell route
            await Shell.Current.GoToAsync($"//profile?username={username}&email={email}");
        }

        private void ShowError(string message)
        {
            errorLabel.Text = message;
            errorLabel.IsVisible = true;
        }
    }
}
