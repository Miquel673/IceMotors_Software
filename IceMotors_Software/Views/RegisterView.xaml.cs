namespace IceMotors_Software.Views;
using System.Timers;

public partial class RegisterView : ContentPage
{    
    
    private int _currentIndex = 0;
    private readonly string[] _images = { "shacman.png", "shacmanroj.png", "shacmanamar.png" };


    public RegisterView()
    {
        InitializeComponent();

        StartCarouselAutoSlide();
    }

    private void StartCarouselAutoSlide()
    {
        Dispatcher.StartTimer(TimeSpan.FromSeconds(3), () =>
        {
            _currentIndex++;

            if (_currentIndex >= _images.Length)
                _currentIndex = 0;

            imageCarousel.Position = _currentIndex;

            return true; // true = seguir repitiendo
        });
    }
}


