using FieldTracker.Mobile.Services;
using FieldTracker.Mobile.Views;
namespace FieldTracker.Mobile;
public partial class App:Application {
 public static SyncService Store {get;}=new();
 public App(){InitializeComponent();UserAppTheme=AppTheme.Light;}
 protected override Window CreateWindow(IActivationState? activationState){var w=new Window(new NavigationPage(new LoginPage()){BarBackgroundColor=Color.FromArgb("#102A43"),BarTextColor=Colors.White});w.Resumed+=async(_,_)=>await Store.SyncSafe();return w;}
}
