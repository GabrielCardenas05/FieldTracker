using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FieldTracker.Core;
namespace FieldTracker.Mobile.ViewModels;
public partial class IncidentViewModel:ObservableObject {
 readonly Guid? id;readonly INavigation nav;readonly Page page;readonly Incident? item;readonly Inspection? inspection;Position? position;
 [ObservableProperty] string title="";[ObservableProperty] string description="";[ObservableProperty] string priority="Media";[ObservableProperty] Category? category;[ObservableProperty] string notes="";[ObservableProperty] string error="";[ObservableProperty] string gpsLabel="Ubicación no registrada";[ObservableProperty] string heading="Nueva incidencia";[ObservableProperty] bool busy;
 public List<Category> Categories {get;} public string[] Priorities=>Rules.Priorities;public bool CanSave {get;} public bool CanDelete {get;} public bool CanAttend {get;} public bool CanResolve {get;} public bool CanReopen {get;} public bool CanGps=>id==null;public bool CanNotes=>CanAttend||CanResolve||CanReopen;
 public IncidentViewModel(Guid? id,INavigation nav,Page page){this.id=id;this.nav=nav;this.page=page;var s=App.Store;var u=s.User!;Categories=s.State.Data.Categories.Where(x=>x.IsActive).ToList();item=s.State.Data.Incidents.FirstOrDefault(x=>x.Id==id);inspection=item==null?s.State.Data.Inspections.FirstOrDefault(x=>x.UserId==u.Id&&x.EndedAt==null):s.State.Data.Inspections.FirstOrDefault(x=>x.Id==item.InspectionId);if(item==null){CanSave=id==null&&inspection!=null&&u.Role==Rules.Inspector;Category=Categories.FirstOrDefault();}else if(inspection!=null){Title=item.Title;Description=item.Description;Priority=item.Priority;Category=Categories.FirstOrDefault(x=>x.Id==item.CategoryId);Notes=item.ResolutionNotes;position=item.Location;GpsLabel=position==null?"Sin ubicación":$"GPS: {position.Latitude:F5}, {position.Longitude:F5}";Heading=item.Status+" · v"+item.Version;CanSave=Rules.CanEdit(u,inspection,item);CanDelete=Rules.CanDelete(u,inspection,item);CanAttend=item.Status==Rules.Reported&&Rules.CanTransition(u,inspection,item,Rules.Attending);CanResolve=Rules.CanTransition(u,inspection,item,Rules.Resolved);CanReopen=item.Status==Rules.Resolved&&Rules.CanTransition(u,inspection,item,Rules.Attending);}}
 async Task Run(Func<Task> f){Busy=true;Error="";try{await f();}catch(Exception e){Error=e.Message;}finally{Busy=false;}}
 [RelayCommand] Task Gps()=>Run(async()=>{position=await App.Store.Gps();GpsLabel=$"GPS: {position.Latitude:F5}, {position.Longitude:F5} (±{position.Accuracy:F0} m)";});
 async Task Commit(Change c){await App.Store.Apply(c);await nav.PopAsync();}
 [RelayCommand] Task Save()=>Run(()=>Commit(new(Guid.NewGuid(),item==null?"create":"edit",item?.Id??Guid.NewGuid(),item?.Version??0,DateTime.UtcNow,inspection?.Id,Category?.Id,Title,Description,Priority,Location:position)));
 [RelayCommand] Task Delete()=>Run(async()=>{if(await page.DisplayAlertAsync("Eliminar incidencia","¿Eliminar este reporte?","Eliminar","Cancelar"))await Commit(new(Guid.NewGuid(),"delete",item!.Id,item.Version,DateTime.UtcNow));});
 Task Status(string status)=>Run(()=>Commit(new(Guid.NewGuid(),"status",item!.Id,item.Version,DateTime.UtcNow,Status:status,Notes:Notes)));
 [RelayCommand] Task Attend()=>Status(Rules.Attending);[RelayCommand] Task Resolve()=>Status(Rules.Resolved);[RelayCommand] Task Reopen()=>Status(Rules.Attending);
}
