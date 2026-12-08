namespace FieldTracker.Core;
public record Profile(Guid Id, Guid AreaId, string FullName, string Email, string Role);
public record Area(Guid Id, string Name, string Description, bool IsActive);
public record Category(Guid Id, string Name, string Description, bool IsActive);
public record Position(double Latitude, double Longitude, double? Accuracy);
public record Inspection(Guid Id, Guid UserId, Guid AreaId, DateTime StartedAt, DateTime? EndedAt, Position? Start, Position? End, long Version, DateTime UpdatedAt);
public record Incident(Guid Id, Guid InspectionId, Guid CategoryId, string Title, string Description, string Priority, string Status, Position? Location, string ResolutionNotes, DateTime CreatedAt, DateTime UpdatedAt, long Version, bool IsDeleted);
public record Snapshot(List<Area> Areas, List<Category> Categories, List<Inspection> Inspections, List<Incident> Incidents) { public static Snapshot Empty()=>new([],[],[],[]); }
public record LoginRequest(string Email, string Password);
public record LoginResponse(string Token, Profile User);
public record Change(Guid OperationId, string Kind, Guid Id, long BaseVersion, DateTime At, Guid? InspectionId=null, Guid? CategoryId=null, string? Title=null, string? Description=null, string? Priority=null, string? Status=null, string? Notes=null, Position? Location=null);
public record ChangeResult(Guid OperationId, long Version);
public sealed class DomainException(string message, int status=409): Exception(message) { public int Status {get;}=status; }
public static class Rules {
 public const string Inspector="Inspector", Supervisor="Supervisor", Reported="Reportada", Attending="En atención", Resolved="Resuelta";
 public static readonly string[] Priorities=["Baja","Media","Alta","Crítica"];
 public static bool CanEdit(Profile u, Inspection i, Incident x)=>u.Role==Inspector && u.Id==i.UserId && x.Status==Reported && !x.IsDeleted;
 public static bool CanDelete(Profile u, Inspection i, Incident x)=>!x.IsDeleted && x.Status==Reported && (CanEdit(u,i,x)||u.Role==Supervisor&&u.AreaId==i.AreaId);
 public static bool CanTransition(Profile u, Inspection i, Incident x,string next)=>u.Role==Supervisor&&u.AreaId==i.AreaId&&!x.IsDeleted&&((x.Status==Reported&&next==Attending)||(x.Status==Attending&&next==Resolved)||(x.Status==Resolved&&next==Attending));
 public static void Require(bool ok,string message,int status=409){if(!ok)throw new DomainException(message,status);}
 public static void ValidatePosition(Position? p,bool required=false){Require(!required||p!=null,"Ubicación GPS requerida.",400);if(p!=null)Require(double.IsFinite(p.Latitude)&&double.IsFinite(p.Longitude)&&p.Latitude>=-90&&p.Latitude<=90&&p.Longitude>=-180&&p.Longitude<=180&&(p.Accuracy==null||double.IsFinite(p.Accuracy.Value)&&p.Accuracy>=0),"Ubicación inválida.",400);}
 public static ChangeResult Apply(Snapshot s,Profile u,Change c){
  Require(c.Id!=Guid.Empty&&c.OperationId!=Guid.Empty&&c.At.Kind==DateTimeKind.Utc,"Identificador o fecha inválidos.",400);
  ValidatePosition(c.Location); var now=c.At;
  if(c.Kind=="start"){
   Require(u.Role==Inspector,"Solo inspectores.",403);Require(c.BaseVersion==0&&!s.Inspections.Any(i=>i.Id==c.Id),"Recorrido existente.");Require(!s.Inspections.Any(i=>i.UserId==u.Id&&i.EndedAt==null),"Ya existe un recorrido activo.");Require(s.Areas.Any(a=>a.Id==u.AreaId&&a.IsActive),"Área inactiva.");ValidatePosition(c.Location,true);
   s.Inspections.Add(new(c.Id,u.Id,u.AreaId,now,null,c.Location,null,1,now));return new(c.OperationId,1);
  }
  if(c.Kind=="finish"){
   var i=s.Inspections.Find(x=>x.Id==c.Id);Require(i!=null,"Recorrido no encontrado.",404);Require(u.Role==Inspector&&i!.UserId==u.Id,"No autorizado.",403);Require(i!.Version==c.BaseVersion&&i.EndedAt==null&&now>=i.StartedAt,"Recorrido modificado, finalizado o fecha inválida.");ValidatePosition(c.Location,true);s.Inspections[s.Inspections.IndexOf(i)]=i with {EndedAt=now,End=c.Location,Version=i.Version+1,UpdatedAt=now};return new(c.OperationId,i.Version+1);
  }
  if(c.Kind=="create"){
   var i=s.Inspections.Find(x=>x.Id==c.InspectionId);Require(i!=null,"Recorrido no encontrado.",404);Require(u.Role==Inspector&&i!.UserId==u.Id,"No autorizado.",403);Require(i!.EndedAt==null&&now>=i.StartedAt,"Recorrido no activo.");Require(c.BaseVersion==0&&!s.Incidents.Any(x=>x.Id==c.Id),"Incidencia existente.");ValidateFields(s,c);s.Incidents.Add(new(c.Id,i.Id,c.CategoryId!.Value,c.Title!.Trim(),c.Description!.Trim(),c.Priority!,Reported,c.Location,"",now,now,1,false));return new(c.OperationId,1);
  }
  var incident=s.Incidents.Find(x=>x.Id==c.Id&&!x.IsDeleted);Require(incident!=null,"Incidencia no encontrada.",404);var parent=s.Inspections.First(i=>i.Id==incident!.InspectionId);var x=incident!;Require(x.Version==c.BaseVersion,"Conflicto de versión.");
  switch(c.Kind){
   case "edit": Require(CanEdit(u,parent,x),"Edición no permitida.",403);ValidateFields(s,c);x=x with {Title=c.Title!.Trim(),Description=c.Description!.Trim(),CategoryId=c.CategoryId!.Value,Priority=c.Priority!};break;
   case "delete":Require(CanDelete(u,parent,x),"Eliminación no permitida.",403);x=x with {IsDeleted=true};break;
   case "status":Require(u.Role==Supervisor,"Solo supervisores.",403);Require(CanTransition(u,parent,x,c.Status??""),"Transición inválida.");Require((c.Status!=Resolved&&x.Status!=Resolved)||!string.IsNullOrWhiteSpace(c.Notes),"Escribe una justificación.",400);Require((c.Notes?.Length??0)<=2000,"Notas demasiado largas.",400);x=x with {Status=c.Status!,ResolutionNotes=c.Notes??""};break;
   default:throw new DomainException("Operación desconocida.",400);
  }
  x=x with {Version=x.Version+1,UpdatedAt=now};s.Incidents[s.Incidents.IndexOf(incident!)]=x;return new(c.OperationId,x.Version);
 }
 static void ValidateFields(Snapshot s,Change c){Require(!string.IsNullOrWhiteSpace(c.Title)&&c.Title.Length<=120&&!string.IsNullOrWhiteSpace(c.Description)&&c.Description.Length<=2000&&Priorities.Contains(c.Priority)&&s.Categories.Any(x=>x.Id==c.CategoryId&&x.IsActive),"Título, descripción, categoría o prioridad inválidos.",400);}
}
