using IceMotors_Software.Views;

namespace IceMotors_Software;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute("login", typeof(LoginView));
        Routing.RegisterRoute("register", typeof(RegisterView));

    }
}
