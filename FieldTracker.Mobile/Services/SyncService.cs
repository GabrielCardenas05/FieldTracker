using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Devices.Sensors;
using Microsoft.Maui.Networking;
using Microsoft.Maui.Storage;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using FieldTracker.Core;
using SQLite;
namespace FieldTracker.Mobile.Services;
public class CacheRow { [PrimaryKey] public int Id {get;set;}=1; public string Json {get;set;}=""; }
public record LocalState(Snapshot Data,List<Change> Pending,string? Conflict){public static LocalState Empty()=>new(Snapshot.Empty(),[],null);}
public class SyncService {
 readonly SemaphoreSlim gate=new(1,1);readonly HttpClient http=new(){Timeout=TimeSpan.FromSeconds(35)};SQLiteAsyncConnection? db;string? token;string? baseUrl;
 public Profile? User {get;private set;} public LocalState State {get;private set;}=LocalState.Empty(); public string Message {get;private set;}="Sin sesión"; public bool Busy {get;private set;} public event Action? Changed;
 public bool Online=>Connectivity.Current.NetworkAccess==NetworkAccess.Internet;
 public SyncService(){Connectivity.Current.ConnectivityChanged+=async(_,_)=>{Notify();await SyncSafe();};}
 void Notify()=>MainThread.BeginInvokeOnMainThread(()=>Changed?.Invoke());
 public string LastUrl=>Preferences.Default.Get("api_url","");
 public async Task Login(string url,string email,string password){await gate.WaitAsync();try{if(!Uri.TryCreate(url.Trim(),UriKind.Absolute,out var uri)||uri.Scheme!="https"||!string.IsNullOrEmpty(uri.UserInfo)||!string.IsNullOrEmpty(uri.Query)||!string.IsNullOrEmpty(uri.Fragment))throw new Exception("Escribe la URL HTTPS de Render.");var origin=uri.AbsoluteUri.TrimEnd('/');var response=await http.PostAsJsonAsync(origin+"/api/auth/login",new LoginRequest(email,password));using(response){if(response.StatusCode==HttpStatusCode.Unauthorized)throw new Exception("Usuario o contraseña incorrectos.");response.EnsureSuccessStatusCode();var login=await response.Content.ReadFromJsonAsync<LoginResponse>()??throw new Exception("Respuesta inválida.");await Open(origin,login);await SecureStorage.Default.SetAsync("ft_session",JsonSerializer.Serialize(login));Preferences.Default.Set("api_url",origin);}}finally{gate.Release();}await SyncSafe();}
 public async Task<bool> Restore(){await gate.WaitAsync();try{var saved=await SecureStorage.Default.GetAsync("ft_session");if(saved==null||string.IsNullOrEmpty(LastUrl))return false;var login=JsonSerializer.Deserialize<LoginResponse>(saved);if(login==null)return false;await Open(LastUrl,login);return true;}catch{SecureStorage.Default.Remove("ft_session");return false;}finally{gate.Release();}}
 async Task Open(string url,LoginResponse login){if(db!=null)await db.CloseAsync();var hash=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(url+"|"+login.User.Id)));var next=new SQLiteAsyncConnection(Path.Combine(FileSystem.AppDataDirectory,hash+".db3"));await next.CreateTableAsync<CacheRow>();var row=await next.FindAsync<CacheRow>(1);State=row==null?LocalState.Empty():JsonSerializer.Deserialize<LocalState>(row.Json)??LocalState.Empty();db=next;User=login.User;token=login.Token;baseUrl=url;Message="Datos locales disponibles";Notify();}
 async Task Save(LocalState next){await db!.InsertOrReplaceAsync(new CacheRow{Json=JsonSerializer.Serialize(next)});State=next;Notify();}
 async Task<T> Request<T>(HttpMethod method,string path,object? body=null){using var req=new HttpRequestMessage(method,baseUrl+path);req.Headers.Authorization=new AuthenticationHeaderValue("Bearer",token);if(body!=null)req.Content=JsonContent.Create(body);using var res=await http.SendAsync(req);if(!res.IsSuccessStatusCode){var raw=await res.Content.ReadAsStringAsync();throw new ApiException((int)res.StatusCode,raw.Length>300?raw[..300]:raw);}return await res.Content.ReadFromJsonAsync<T>()??throw new Exception("Respuesta vacía.");}
 public async Task Apply(Change change){await gate.WaitAsync();try{if(User==null)throw new Exception("Sin sesión.");var data=JsonSerializer.Deserialize<Snapshot>(JsonSerializer.Serialize(State.Data))!;Rules.Apply(data,User,change);await Save(new(data,[..State.Pending,change],State.Conflict));Message="Guardado en el dispositivo.";}finally{gate.Release();Notify();}_=SyncSafe();}
 public async Task SyncSafe(){if(User==null)return;await gate.WaitAsync();try{if(User==null)return;if(!Online){Message="Sin conexión. Cambios conservados en SQLite.";return;}Busy=true;Notify();while(State.Pending.Count>0){var c=State.Pending[0];try{var ack=await Request<ChangeResult>(HttpMethod.Post,"/api/sync/push",c);if(ack.OperationId!=c.OperationId||ack.Version!=c.BaseVersion+1)throw new Exception("Confirmación inesperada.");await Save(new(State.Data,State.Pending.Skip(1).ToList(),null));}catch(ApiException e) when(e.Code is 400 or 403 or 404 or 409){await Save(State with{Conflict=$"Operación {c.Kind} ({c.Id}): HTTP {e.Code} {e.Message}"});Message="Conflicto: cambios conservados. Reintenta o descarta explícitamente.";return;}}
 var snapshot=await Request<Snapshot>(HttpMethod.Get,"/api/sync/pull");await Save(new(snapshot,[],null));Message="Datos sincronizados.";
 }catch(ApiException e) when(e.Code==401){Message="Sesión vencida. Cierra sesión y vuelve a entrar con la misma cuenta; tus pendientes se conservan.";}catch(Exception e){Message="Error de conexión/sincronización: "+e.Message;}finally{Busy=false;gate.Release();Notify();}}
 public async Task DiscardPending(){await gate.WaitAsync();try{if(User==null||!Online)throw new Exception("Se requiere conexión.");var server=await Request<Snapshot>(HttpMethod.Get,"/api/sync/pull");await Save(new(server,[],null));Message="Se descartaron los cambios pendientes y se descargó el servidor.";}finally{gate.Release();Notify();}}
 public async Task Logout(){await gate.WaitAsync();try{SecureStorage.Default.Remove("ft_session");User=null;token=null;baseUrl=null;State=LocalState.Empty();if(db!=null)await db.CloseAsync();db=null;Message="Sin sesión";}finally{gate.Release();Notify();}}
 public async Task<Position> Gps(){var loc=await Geolocation.Default.GetLocationAsync(new GeolocationRequest(GeolocationAccuracy.Medium,TimeSpan.FromSeconds(20)));if(loc==null)throw new Exception("No se obtuvo GPS. Verifica permisos y vuelve a intentar.");return new(loc.Latitude,loc.Longitude,loc.Accuracy);}
 sealed class ApiException(int code,string message):Exception(message){public int Code {get;}=code;}
}
