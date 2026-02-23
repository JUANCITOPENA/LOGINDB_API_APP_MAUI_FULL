namespace LoginApp.Views;

public partial class GenericModulePage : ContentPage
{
    public GenericModulePage(string titulo, string colorHex)
    {
        InitializeComponent();
        Title = titulo;
        lblTitulo.Text = titulo;
        headerFrame.BackgroundColor = Color.FromArgb(colorHex);
    }

    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}
