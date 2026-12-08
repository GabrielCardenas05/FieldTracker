using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FieldTracker.Core;
using FieldTracker.Mobile.Views;
namespace FieldTracker.Mobile.ViewModels;
public record IncidentRow(Incident Item,string Caption,string Sync);
public partial class HomeViewModel(INavigation nav,Page page):ObservableObject {
 [ObservableProperty] string greeting="";[ObservableProperty] string summary="";[ObservableProperty] string syncInfo="";[ObservableProperty] string search="";[ObservableProperty] string filter="Todas";[ObservableProperty] string error="";[ObservableProperty] bool busy;[ObservableProperty] bool canStart;[ObservableProperty] bool canFinish;[ObservableProperty] bool canCreate;[ObservableProperty] bool hasConflict;
 public string[] Filters=>["Todas",Rules.Reported,Rules.Attending,Rules.Resolved];public ObservableCollection<IncidentRow> Items {get;}=[];public ObservableCollection<string> History {get;}=[];
 partial void OnSearchChanged(string value)=>Refresh();partial void OnFilterChanged(string value)=>Refresh();
 public void Refresh(){var s=App.Store;var u=s.User;if(u==null)return;var data=s.State.Data;Greeting=$"Hola, {u.FullName} · {u.Role}";var active=data.Inspections.FirstOrDefault(x=>x.UserId==u.Id&&x.EndedAt==null);CanStart=u.Role==Rules.Inspector&&active==null;CanFinish=CanCreate=u.Role==Rules.Inspector&&active!=null;var visible=data.Incidents.Where(x=>!x.IsDeleted).ToList();Summary=$"{visible.Count(x=>x.Status==Rules.Reported)} reportadas · {visible.Count(x=>x.Status==Rules.Attending)} en atención · {visible.Count(x=>x.Status==Rules.Resolved)} resueltas\n"+(u.Role==Rules.Inspector?(active==null?"Sin recorrido activo":"Recorrido activo desde "+active.StartedAt.ToLocalTime().ToString("g")):"Incidencias del área asignada");SyncInfo=$"{(s.Online?"En línea":"Sin internet")} · {s.State.Pending.Count} pendientes\n{s.Message}";HasConflict=s.State.Conflict!=null;if(HasConflict)SyncInfo+="\n"+s.State.Conflict;Busy=s.Busy;Items.Clear();foreach(var x in visible.Where(x=>(Filter=="Todas"||x.Status==Filter)&&(string.IsNullOrWhiteSpace(Search)||x.Title.Contains(Search,StringComparison.OrdinalIgnoreCase)||x.Description.Contains(Search,StringComparison.OrdinalIgnoreCase))).OrderByDescending(x=>x.UpdatedAt))Items.Add(new(x,$"{x.Status} · {x.Priority} · {data.Categories.FirstOrDefault(c=>c.Id==x.CategoryId)?.Name}",s.State.Pending.Any(c=>c.Id==x.Id)?"Pendiente":"Sincronizada"));History.Clear();foreach(var i in data.Inspections.OrderByDescending(x=>x.StartedAt))History.Add($"{i.StartedAt.ToLocalTime():g} — {(i.EndedAt==null?"Activo":i.EndedAt.Value.ToLocalTime().ToString("g"))}");}
 async Task Run(Func<Task> f){Error="";try{await f();}catch(Exception e){Error=e.Message;}finally{Refresh();}}
 [RelayCommand] Task Start()=>Run(async()=>{var p=await App.Store.Gps();await App.Store.Apply(new(Guid.NewGuid(),"start",Guid.NewGuid(),0,DateTime.UtcNow,Location:p));});
 [RelayCommand] Task Finish()=>Run(async()=>{var i=App.Store.State.Data.Inspections.First(x=>x.UserId==App.Store.User!.Id&&x.EndedAt==null);var p=await App.Store.Gps();await App.Store.Apply(new(Guid.NewGuid(),"finish",i.Id,i.Version,DateTime.UtcNow,Location:p));});
 [RelayCommand] Task Create()=>nav.PushAsync(new IncidentPage(null));
 [RelayCommand] Task Open(IncidentRow? row)=>row==null?Task.CompletedTask:nav.PushAsync(new IncidentPage(row.Item.Id));
 [RelayCommand] Task Retry()=>Run(App.Store.SyncSafe);
 [RelayCommand] Task Discard()=>Run(async()=>{if(await page.DisplayAlertAsync("Descartar pendientes","Se perderán TODOS los cambios aún no enviados. ¿Continuar?","Descartar","Cancelar"))await App.Store.DiscardPending();});
 [RelayCommand] Task Logout()=>Run(async()=>{if(await page.DisplayAlertAsync("Cerrar sesión","Los cambios pendientes quedan guardados para esta cuenta.","Salir","Cancelar")){await App.Store.Logout();await nav.PopToRootAsync();}});
}
