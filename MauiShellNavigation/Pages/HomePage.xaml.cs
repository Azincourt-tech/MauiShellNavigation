namespace MauiShellNavigation.Pages;

[QueryProperty(nameof(UserName), "username")]
public partial class HomePage : ContentPage
{
    public HomePage()
    {
        InitializeComponent();
    }

    private string username = string.Empty;
    public string UserName
    {
        get => username;
        set
        {
            username = value;
            LblUserName.Text = username;
        }
    }
}