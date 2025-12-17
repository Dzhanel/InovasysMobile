using InovasysMobile.Views;

namespace InovasysMobile
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute(nameof(EditUserPage), typeof(EditUserPage));
            
        }
    }
}
