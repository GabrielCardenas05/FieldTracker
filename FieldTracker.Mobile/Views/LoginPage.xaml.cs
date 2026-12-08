using FieldTracker.Mobile.ViewModels;
namespace FieldTracker.Mobile.Views;
public partial class LoginPage:ContentPage {bool first=true;readonly LoginViewModel vm; public LoginPage(){InitializeComponent();BindingContext=vm=new(Navigation);}protected override async void OnAppearing(){base.OnAppearing();if(first){first=false;await vm.Restore();}}}
