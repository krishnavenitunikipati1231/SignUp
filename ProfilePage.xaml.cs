using Microsoft.Maui.Controls;

namespace SignupApp
{
    [QueryProperty(nameof(Username), "username")]
    [QueryProperty(nameof(Email), "email")]
    public partial class ProfilePage : ContentPage
    {
        public string Username
        {
            set => usernameLabel.Text = $"Username: {value}";
        }

        public string Email
        {
            set => emailLabel.Text = $"Email: {value}";
        }

        public ProfilePage()
        {
            InitializeComponent();
        }

        private async void OnSignOutClicked(object sender, EventArgs e)
        {
            // Navigate back to SignupPage (absolute route)
            await Shell.Current.GoToAsync("//signup");
        }
    }
}
