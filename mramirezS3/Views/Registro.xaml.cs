namespace mramirezS3.Views;

public partial class Registro : ContentPage
{
    public Registro()
    {
        InitializeComponent();
    }

    private async void OnBtnEnviarClicked(object sender, EventArgs e)
    {
        // Captura de datos básicos
        string nombreComp = txtNombres.Text ?? "";
        string apellidoP = txtApellidoP.Text ?? "";
        string numId = txtNumId.Text ?? "";

        // Validación simple
        if (string.IsNullOrWhiteSpace(nombreComp) || string.IsNullOrWhiteSpace(numId))
        {
            await DisplayAlert("Validación", "Por favor, complete los campos obligatorios (Identificación y Nombres).", "OK");
        }
        else
        {
            string mensaje = $"Inscripción enviada para: {nombreComp} {apellidoP}\nID: {numId}";
            await DisplayAlert("Éxito", mensaje, "Aceptar");
        }
    }
}