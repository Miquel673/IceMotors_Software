namespace IceMotors_Software.Views;

public partial class IndexView : ContentPage
{
    public IList<string> ImagenesMain { get; set; }
    public IList<string> ImagenesCGLQ { get; set; }
    public IList<string> ImagenesCGSL { get; set; }
    public IList<string> ImagenesSites { get; set; }

    public IndexView()
    {
        InitializeComponent();

        // Carrusel principal
        ImagenesMain = new List<string>
        {
            "Shacman/shacman.png",
            "Shacman/shacmanroj.png",
            "Shacman/shacmanamar.png"
        };

        // Carga líquida
        ImagenesCGLQ = new List<string>
        {
            "Shacman/shacmanliqamar.png",
            "Shacman/shacmanliqrj.png",
            "Shacman/shacmanliqvr.png"
        };

        // Carga sólida
        ImagenesCGSL = new List<string>
        {
            "Shacman/shacmansecbl.png",
            "Shacman/shacmansecbla.png",
            "Shacman/shacmansecver.png"
        };

        // Instalaciones
        ImagenesSites = new List<string>
        {
            "CompanyPics/empresaimage1.png",
            "CompanyPics/empresaimage2.png",
            "Shacman/shacmansecver.png"

        };

        BindingContext = this;

        StartAutoSlide(carouselMain, ImagenesMain);
        
    }

    private void StartAutoSlide(CarouselView carousel, IList<string> images)
    {
        int index = 0;

        Dispatcher.StartTimer(TimeSpan.FromSeconds(3), () =>
        {
            if (images.Count == 0)
                return false;

            index++;
            if (index >= images.Count)
                index = 0;

            carousel.Position = index;
            return true;

        });


    }
    private void ToggleSidebar(object sender, EventArgs e)
    {
        SidebarOverlay.IsVisible = !SidebarOverlay.IsVisible;
    }

    private void CerrarSidebar(object sender, EventArgs e)
    {
        SidebarOverlay.IsVisible = false;
    }

    private async void IrLogin(object sender, EventArgs e)
    {
        SidebarOverlay.IsVisible = false;
        await Shell.Current.GoToAsync("login");
    }

    private async void IrRegister(object sender, EventArgs e)
    {
        SidebarOverlay.IsVisible = false;
        await Shell.Current.GoToAsync("register");
    }

}
