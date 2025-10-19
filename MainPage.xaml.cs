using Microsoft.Maui.Controls;

namespace SignupApp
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

            // Validate fields
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(email) ||
                string.IsNullOrEmpty(password) || string.IsNullOrEmpty(confirmPassword))
            {
                errorLabel.Text = "Please fill in all fields.";
                errorLabel.IsVisible = true;
                return;
            }

            if (password != confirmPassword)
            {
                errorLabel.Text = "Passwords do not match.";
                errorLabel.IsVisible = true;
                return;
            }

            errorLabel.IsVisible = false;

            // Navigate to ProfilePage using absolute Shell route
            await Shell.Current.GoToAsync($"//profile?username={username}&email={email}");
        }
    }
}
