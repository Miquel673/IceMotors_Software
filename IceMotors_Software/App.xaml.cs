using Microsoft.Extensions.DependencyInjection;
using IceMotors_Software.Views;

namespace IceMotors_Software
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}