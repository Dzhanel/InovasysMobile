using System.Text.RegularExpressions;
using System.Windows.Input;

namespace InovasysMobile.ViewModels
{
    public partial class LoginViewModel : BaseViewModel
    {
        private string email = string.Empty;
        public string Email
        {
            get => email;
            set => SetProperty(ref email, value);
        }

        private string password = string.Empty;
        public string Password
        {
            get => password;
            set => SetProperty(ref password, value);
        }

        private string errorMessage = string.Empty;
        public string ErrorMessage
        {
            get => errorMessage;
            set => SetProperty(ref errorMessage, value);
        }

        public ICommand LoginCommand { get; }

        public LoginViewModel()
        {
            Title = "Login";
            LoginCommand = new Command(OnLogin);
        }

        private void OnLogin()
        {
            ErrorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(Email) ||
                string.IsNullOrWhiteSpace(Password))
            {
                ErrorMessage = "Email and password are required.";
                return;
            }

            if (!IsValidEmail(email))
            {
                ErrorMessage = "Invalid email format.";
                return;
            }

            ErrorMessage = "Login OK (logic comes later)";
        }

        private bool IsValidEmail(string email) => EmailRegex().IsMatch(email);
        [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.IgnoreCase)]
        private static partial Regex EmailRegex();
    }
}
