using FieldTracker.Mobile.ViewModels;
namespace FieldTracker.Mobile.Views;
public partial class IncidentPage:ContentPage {public IncidentPage(Guid? id){InitializeComponent();BindingContext=new IncidentViewModel(id,Navigation,this);}}
