using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FieldTracker.Mobile.Views;
namespace FieldTracker.Mobile.ViewModels;
public partial class LoginViewModel(INavigation nav):ObservableObject {
 [ObservableProperty] string url=App.Store.LastUrl;
 [ObservableProperty] string email="";
 [ObservableProperty] string password="";
 [ObservableProperty] string error="";
 [ObservableProperty] bool busy;
 [RelayCommand] async Task Login(){Busy=true;Error="";try{await App.Store.Login(Url,Email,Password);Password="";await nav.PushAsync(new HomePage());}catch(Exception e){Error=e.Message;}finally{Busy=false;}}
 public async Task Restore(){if(await App.Store.Restore()){await nav.PushAsync(new HomePage());}}
}
