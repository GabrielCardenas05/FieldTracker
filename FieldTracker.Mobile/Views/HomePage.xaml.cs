using FieldTracker.Mobile.ViewModels;
namespace FieldTracker.Mobile.Views;
public partial class HomePage:ContentPage {readonly HomeViewModel vm;public HomePage(){InitializeComponent();BindingContext=vm=new(Navigation,this);}protected override async void OnAppearing(){base.OnAppearing();App.Store.Changed+=vm.Refresh;vm.Refresh();await App.Store.SyncSafe();}protected override void OnDisappearing(){App.Store.Changed-=vm.Refresh;base.OnDisappearing();}protected override bool OnBackButtonPressed()=>true;}
