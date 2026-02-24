


namespace SaveStuff;

public partial class MainPage : ContentPage
{

    public MainPage()
    {
        InitializeComponent();
    }

    private void btnSave_OnClicked(object sender, EventArgs e)
    {
        Preferences.Set("Username",txtUsername.Text);
    }

    private void btnRead_OnClicked(object sender, EventArgs e)
    {
        txtUsername.Text = Preferences.Get("Username", "");
    }

    private void btnClear_OnClicked(object sender, EventArgs e)
    {
        txtUsername.Text = String.Empty;
    }
}