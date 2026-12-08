using FieldTracker.Core;
using Microsoft.EntityFrameworkCore;
namespace FieldTracker.API;
public class User { public Guid Id {get;set;} public Guid AreaId {get;set;} public string FullName {get;set;}=""; public string Email {get;set;}=""; public string PasswordHash {get;set;}=""; public string Role {get;set;}=""; public bool IsActive {get;set;} public Profile Profile()=>new(Id,AreaId,FullName,Email,Role); }
public class Receipt { public Guid OperationId {get;set;} public Guid UserId {get;set;} public long Version {get;set;} public string Payload {get;set;}=""; }
public class Db(DbContextOptions<Db> options):DbContext(options){
 public DbSet<User> Users=>Set<User>(); public DbSet<Area> Areas=>Set<Area>(); public DbSet<Category> Categories=>Set<Category>(); public DbSet<Inspection> Inspections=>Set<Inspection>(); public DbSet<Incident> Incidents=>Set<Incident>(); public DbSet<Receipt> Receipts=>Set<Receipt>();
 protected override void OnModelCreating(ModelBuilder b){
 b.Entity<User>().HasKey(x=>x.Id);b.Entity<User>().HasIndex(x=>x.Email).IsUnique();b.Entity<User>().HasOne<Area>().WithMany().HasForeignKey(x=>x.AreaId);
 b.Entity<Area>().HasKey(x=>x.Id);b.Entity<Category>().HasKey(x=>x.Id);
 b.Entity<Inspection>().HasKey(x=>x.Id);b.Entity<Inspection>().HasOne<User>().WithMany().HasForeignKey(x=>x.UserId);b.Entity<Inspection>().HasOne<Area>().WithMany().HasForeignKey(x=>x.AreaId);b.Entity<Inspection>().Property(x=>x.Version).IsConcurrencyToken();b.Entity<Inspection>().Property(x=>x.Start).HasColumnType("jsonb").HasConversion(x=>System.Text.Json.JsonSerializer.Serialize(x,(System.Text.Json.JsonSerializerOptions?)null),x=>System.Text.Json.JsonSerializer.Deserialize<Position>(x,(System.Text.Json.JsonSerializerOptions?)null));b.Entity<Inspection>().Property(x=>x.End).HasColumnType("jsonb").HasConversion(x=>System.Text.Json.JsonSerializer.Serialize(x,(System.Text.Json.JsonSerializerOptions?)null),x=>System.Text.Json.JsonSerializer.Deserialize<Position>(x,(System.Text.Json.JsonSerializerOptions?)null));
 b.Entity<Incident>().HasKey(x=>x.Id);b.Entity<Incident>().HasOne<Inspection>().WithMany().HasForeignKey(x=>x.InspectionId);b.Entity<Incident>().HasOne<Category>().WithMany().HasForeignKey(x=>x.CategoryId);b.Entity<Incident>().Property(x=>x.Version).IsConcurrencyToken();b.Entity<Incident>().Property(x=>x.Location).HasColumnType("jsonb").HasConversion(x=>System.Text.Json.JsonSerializer.Serialize(x,(System.Text.Json.JsonSerializerOptions?)null),x=>System.Text.Json.JsonSerializer.Deserialize<Position>(x,(System.Text.Json.JsonSerializerOptions?)null));
 b.Entity<Receipt>().HasKey(x=>new{x.UserId,x.OperationId});
 }
 public async Task<Snapshot> SnapshotFor(Profile p){var ins=await Inspections.AsNoTracking().Where(x=>p.Role==Rules.Inspector?x.UserId==p.Id:x.AreaId==p.AreaId).ToListAsync();var ids=ins.Select(x=>x.Id).ToList();return new(await Areas.AsNoTracking().Where(x=>x.Id==p.AreaId).ToListAsync(),await Categories.AsNoTracking().ToListAsync(),ins,await Incidents.AsNoTracking().Where(x=>ids.Contains(x.InspectionId)).ToListAsync());}
}
