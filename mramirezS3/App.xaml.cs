namespace mramirezS3;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        // Quitamos NavigationPage para que sea idéntico a la imagen (sin barra azul arriba)
        return new Window(new Views.Registro());
    }
}