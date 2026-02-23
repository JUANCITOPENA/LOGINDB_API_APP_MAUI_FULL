using LoginApp.Services;

namespace LoginApp.Views;

public partial class ConfigPage : ContentPage
{
    public ConfigPage()
    {
        InitializeComponent();
        lblStatus.Text = $"IP actual: {ApiService.BaseUrl}";
    }

    private void OnIpSelected(object sender, EventArgs e)
    {
        var button = sender as Button;
        string newUrl = button.CommandParameter.ToString();
        
        // Actualizamos la URL estática en el servicio
        ApiService.BaseUrl = newUrl;
        
        lblStatus.Text = $"IP seleccionada: {newUrl}";
    }

    private async void OnContinueClicked(object sender, EventArgs e)
    {
        // Navegamos a la pantalla de login
        await Navigation.PushAsync(new LoginPage());
    }
}
