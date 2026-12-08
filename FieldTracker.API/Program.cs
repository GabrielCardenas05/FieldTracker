using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using FieldTracker.API;
using FieldTracker.Core;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Npgsql;
var builder=WebApplication.CreateBuilder(args);
var connection=builder.Configuration.GetConnectionString("Default")??throw new InvalidOperationException("Set ConnectionStrings__Default.");
var secret=builder.Configuration["Jwt:Key"]??throw new InvalidOperationException("Set Jwt__Key.");
if(Encoding.UTF8.GetByteCount(secret)<32)throw new InvalidOperationException("JWT key must have at least 32 bytes.");
var key=new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
builder.Services.AddDbContext<Db>(o=>o.UseNpgsql(connection).ConfigureWarnings(w=>w.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.PendingModelChangesWarning)));
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(o=>{o.MapInboundClaims=false;o.TokenValidationParameters=new(){ValidateIssuer=true,ValidIssuer="FieldTracker",ValidateAudience=true,ValidAudience="FieldTracker.Mobile",ValidateLifetime=true,ValidateIssuerSigningKey=true,IssuerSigningKey=key,ClockSkew=TimeSpan.FromSeconds(30)};});
builder.Services.AddAuthorization();
builder.Services.AddOpenApi();
var app=builder.Build();
app.UseAuthentication();app.UseAuthorization();
app.Use(async(ctx,next)=>{try{await next();}catch(DomainException e){ctx.Response.StatusCode=e.Status;await ctx.Response.WriteAsJsonAsync(new{error=e.Message});}catch(DbUpdateConcurrencyException){ctx.Response.StatusCode=409;await ctx.Response.WriteAsJsonAsync(new{error="Conflicto concurrente. Sincroniza nuevamente."});}catch(DbUpdateException e) when(e.InnerException is PostgresException p&&(p.SqlState=="23505"||p.SqlState=="40001")){ctx.Response.StatusCode=409;await ctx.Response.WriteAsJsonAsync(new{error="Conflicto concurrente. Reintenta."});}catch(PostgresException e) when(e.SqlState=="40001"){ctx.Response.StatusCode=409;await ctx.Response.WriteAsJsonAsync(new{error="Conflicto concurrente. Reintenta."});}});
using(var scope=app.Services.CreateScope()){var db=scope.ServiceProvider.GetRequiredService<Db>();await db.Database.MigrateAsync();if(builder.Configuration.GetValue<bool>("SeedDemo")){var sql=await File.ReadAllTextAsync(Path.Combine(AppContext.BaseDirectory,"seed.sql"));await db.Database.ExecuteSqlRawAsync(sql);}}
app.MapOpenApi();
app.MapGet("/health",async(Db db)=>await db.Database.CanConnectAsync()?Results.Ok(new{status="ok"}):Results.StatusCode(503));
app.MapPost("/api/auth/login",async(LoginRequest request,Db db)=>{var email=(request.Email??"").Trim().ToLowerInvariant();var u=await db.Users.SingleOrDefaultAsync(x=>x.Email==email&&x.IsActive);if(u==null||!BCrypt.Net.BCrypt.Verify(request.Password??"",u.PasswordHash))return Results.Unauthorized();var token=new JwtSecurityToken("FieldTracker","FieldTracker.Mobile",[new Claim("sub",u.Id.ToString()),new Claim("role",u.Role)],expires:DateTime.UtcNow.AddHours(12),signingCredentials:new SigningCredentials(key,SecurityAlgorithms.HmacSha256));return Results.Ok(new LoginResponse(new JwtSecurityTokenHandler().WriteToken(token),u.Profile()));});
var api=app.MapGroup("/api").RequireAuthorization();
async Task<Profile> ProfileFor(ClaimsPrincipal principal,Db db){if(!Guid.TryParse(principal.FindFirstValue("sub"),out var id))throw new DomainException("Sesión inválida.",401);var u=await db.Users.FindAsync(id);if(u==null||!u.IsActive)throw new DomainException("Sesión inválida.",401);return u.Profile();}
api.MapGet("/users/me",(ClaimsPrincipal p,Db db)=>ProfileFor(p,db));
api.MapGet("/users",async(ClaimsPrincipal p,Db db)=>{var u=await ProfileFor(p,db);return (await db.Users.AsNoTracking().Where(x=>u.Role==Rules.Inspector?x.Id==u.Id:x.AreaId==u.AreaId).ToListAsync()).Select(x=>x.Profile());});
api.MapGet("/areas",async(ClaimsPrincipal p,Db db)=>(await db.SnapshotFor(await ProfileFor(p,db))).Areas);
api.MapGet("/categories",async(ClaimsPrincipal p,Db db)=>(await db.SnapshotFor(await ProfileFor(p,db))).Categories);
api.MapGet("/inspections",async(ClaimsPrincipal p,Db db)=>(await db.SnapshotFor(await ProfileFor(p,db))).Inspections);
api.MapGet("/inspections/{id:guid}",async(Guid id,ClaimsPrincipal p,Db db)=>{var x=(await db.SnapshotFor(await ProfileFor(p,db))).Inspections.Find(x=>x.Id==id);return x==null?Results.NotFound():Results.Ok(x);});
api.MapGet("/incidents",async(ClaimsPrincipal p,Db db)=>(await db.SnapshotFor(await ProfileFor(p,db))).Incidents.Where(x=>!x.IsDeleted));
api.MapGet("/incidents/{id:guid}",async(Guid id,ClaimsPrincipal p,Db db)=>{var x=(await db.SnapshotFor(await ProfileFor(p,db))).Incidents.Find(x=>x.Id==id&&!x.IsDeleted);return x==null?Results.NotFound():Results.Ok(x);});
api.MapGet("/sync/pull",async(ClaimsPrincipal p,Db db)=>await db.SnapshotFor(await ProfileFor(p,db)));
async Task<ChangeResult> Mutate(Change c,ClaimsPrincipal p,Db db){
 var user=await ProfileFor(p,db);await using var tx=await db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
 var payload=JsonSerializer.Serialize(c);var receipt=await db.Receipts.FindAsync(user.Id,c.OperationId);
 if(receipt!=null){Rules.Require(receipt.Payload==payload,"Identificador de operación reutilizado.");return new(c.OperationId,receipt.Version);}
 var s=await db.SnapshotFor(user);var result=Rules.Apply(s,user,c);
 if(c.Kind is "start" or "finish"){var updated=s.Inspections.Single(x=>x.Id==c.Id);if(c.Kind=="start")db.Inspections.Add(updated);else{db.Inspections.Update(updated);db.Entry(updated).Property(x=>x.Version).OriginalValue=c.BaseVersion;}}
 else{var updated=s.Incidents.Single(x=>x.Id==c.Id);if(c.Kind=="create")db.Incidents.Add(updated);else{db.Incidents.Update(updated);db.Entry(updated).Property(x=>x.Version).OriginalValue=c.BaseVersion;}}
 db.Receipts.Add(new(){UserId=user.Id,OperationId=c.OperationId,Version=result.Version,Payload=payload});await db.SaveChangesAsync();await tx.CommitAsync();return result;
}
api.MapPost("/sync/push",Mutate);
api.MapPost("/inspections",(Change c,ClaimsPrincipal p,Db db)=>Mutate(c with{Kind="start"},p,db));
api.MapPatch("/inspections/{id:guid}/finish",(Guid id,Change c,ClaimsPrincipal p,Db db)=>Mutate(c with{Id=id,Kind="finish"},p,db));
api.MapPost("/incidents",(Change c,ClaimsPrincipal p,Db db)=>Mutate(c with{Kind="create"},p,db));
api.MapPut("/incidents/{id:guid}",(Guid id,Change c,ClaimsPrincipal p,Db db)=>Mutate(c with{Id=id,Kind="edit"},p,db));
api.MapPatch("/incidents/{id:guid}/status",(Guid id,Change c,ClaimsPrincipal p,Db db)=>Mutate(c with{Id=id,Kind="status"},p,db));
api.MapDelete("/incidents/{id:guid}",(Guid id,[Microsoft.AspNetCore.Mvc.FromBody] Change c,ClaimsPrincipal p,Db db)=>Mutate(c with{Id=id,Kind="delete"},p,db));
app.Run();
