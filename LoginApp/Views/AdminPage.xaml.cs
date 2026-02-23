using LoginApp.Services;

namespace LoginApp.Views;

public partial class AdminPage : ContentPage
{
    private readonly ApiService _apiService;

    public AdminPage(string usuario, string rol)
    {
        InitializeComponent();
        _apiService = new ApiService();

        lblBienvenida.Text = $"Hola, {usuario}";
        lblRol.Text = $"Tu rol es: {rol}";

        CargarUsuarios();
    }

    private async void CargarUsuarios()
    {
        var lista = await _apiService.GetUsuariosAsync();
        cvUsuarios.ItemsSource = lista;
    }

    private async void OnLogoutClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}
