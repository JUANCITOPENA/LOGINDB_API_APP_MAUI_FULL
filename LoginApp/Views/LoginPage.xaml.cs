using LoginApp.Services;

namespace LoginApp.Views;

public partial class LoginPage : ContentPage
{
    private readonly ApiService _apiService;

    public LoginPage()
    {
        InitializeComponent();
        _apiService = new ApiService();
    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        string user = txtUsuario.Text;
        string pass = txtClave.Text;

        if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
        {
            await DisplayAlert("Error", "Complete todos los campos", "OK");
            return;
        }

        // Llamada a la API
        var resultado = await _apiService.LoginAsync(user, pass);

        if (resultado != null)
        {
            // Si es válido, navegamos al Menú Principal
            await Navigation.PushAsync(new MenuPage(resultado.Usuario, resultado.Rol));
        }
        else
        {
            await DisplayAlert("Error", "Usuario o clave incorrectos", "OK");
        }
    }
}
