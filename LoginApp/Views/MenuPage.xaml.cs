using LoginApp.ViewModels;

namespace LoginApp.Views;

public partial class MenuPage : ContentPage
{
    private MenuViewModel _viewModel;

    public MenuPage(string usuario, string rol)
    {
        InitializeComponent();
        
        // Asignamos el ViewModel como contexto de datos
        _viewModel = new MenuViewModel(usuario, rol);
        BindingContext = _viewModel;
    }

    private async void OnModuleClicked(object sender, EventArgs e)
    {
        var button = sender as Button;
        string moduloRequerido = button.CommandParameter.ToString();

        // Accedemos a los datos a través del ViewModel
        if (_viewModel.Rol == "Administrador" || _viewModel.Rol == moduloRequerido)
        {
            await AbrirPaginaModulo(moduloRequerido);
        }
        else
        {
            await DisplayAlert("Acceso Denegado", 
                $"Lo siento {_viewModel.Usuario}, no tienes permisos de {moduloRequerido}. Tu rol es {_viewModel.Rol}.", 
                "Entendido");
        }
    }

    private async Task AbrirPaginaModulo(string modulo)
    {
        switch (modulo)
        {
            case "Administrador":
                await Navigation.PushAsync(new AdminPage(_viewModel.Usuario, _viewModel.Rol));
                break;
            case "Vendedor":
                await Navigation.PushAsync(new GenericModulePage("Formulario de Ventas", "#FF9800"));
                break;
            case "Almacen":
                await Navigation.PushAsync(new GenericModulePage("Gestión de Almacén", "#4CAF50"));
                break;
            case "Supervisor":
                await Navigation.PushAsync(new GenericModulePage("Panel de Supervisión", "#9C27B0"));
                break;
        }
    }

    private async void OnLogoutClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}
