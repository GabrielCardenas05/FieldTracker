using FieldTracker.Core;
using Xunit;
namespace FieldTracker.Tests;
public class RulesTests {
 readonly Guid area=Guid.NewGuid(),cat=Guid.NewGuid(),ins=Guid.NewGuid(),incident=Guid.NewGuid();
 readonly Position gps=new(25,-100,8);readonly Profile inspector;readonly Profile supervisor;readonly Snapshot s=Snapshot.Empty();
 public RulesTests(){inspector=new(Guid.NewGuid(),area,"Inspector","a@test",Rules.Inspector);supervisor=new(Guid.NewGuid(),area,"Supervisor","b@test",Rules.Supervisor);s.Areas.Add(new(area,"Ensamble","",true));s.Categories.Add(new(cat,"Maquinaria","",true));}
 Change C(string kind,Guid id,long v=0)=>new(Guid.NewGuid(),kind,id,v,DateTime.UtcNow);
 void Start()=>Rules.Apply(s,inspector,C("start",ins) with{Location=gps});
 void Create(){Start();Rules.Apply(s,inspector,C("create",incident) with{InspectionId=ins,CategoryId=cat,Title="Falla",Description="Sensor",Priority="Alta"});}
 [Fact] public void OneActive(){Start();Assert.Throws<DomainException>(()=>Rules.Apply(s,inspector,C("start",Guid.NewGuid()) with{Location=gps}));}
 [Fact] public void GpsRequired()=>Assert.Throws<DomainException>(()=>Rules.Apply(s,inspector,C("start",ins)));
 [Fact] public void NoCreateWithoutInspection()=>Assert.Throws<DomainException>(()=>Rules.Apply(s,inspector,C("create",incident)));
 [Fact] public void CreateEditDelete(){Create();var c=C("edit",incident,1) with{CategoryId=cat,Title="Nuevo",Description="Cambio",Priority="Media"};Assert.Equal(2L,Rules.Apply(s,inspector,c).Version);Assert.Equal("Nuevo",s.Incidents.Single().Title);Rules.Apply(s,inspector,C("delete",incident,2));Assert.True(s.Incidents.Single().IsDeleted);}
 [Fact] public void StatusSequence(){Create();Assert.Throws<DomainException>(()=>Rules.Apply(s,supervisor,C("status",incident,1) with{Status=Rules.Resolved,Notes="Listo"}));Rules.Apply(s,supervisor,C("status",incident,1) with{Status=Rules.Attending});Rules.Apply(s,supervisor,C("status",incident,2) with{Status=Rules.Resolved,Notes="Reparado"});Rules.Apply(s,supervisor,C("status",incident,3) with{Status=Rules.Attending,Notes="Reincidencia"});Assert.Equal(Rules.Attending,s.Incidents.Single().Status);}
 [Fact] public void StaleEditConflict(){Create();Rules.Apply(s,supervisor,C("status",incident,1) with{Status=Rules.Attending});Assert.Equal(409,Assert.Throws<DomainException>(()=>Rules.Apply(s,inspector,C("edit",incident,1))).Status);}
 [Fact] public void OtherInspectorCannotDelete(){Create();var other=inspector with{Id=Guid.NewGuid()};Assert.Equal(403,Assert.Throws<DomainException>(()=>Rules.Apply(s,other,C("delete",incident,1))).Status);}
 [Fact] public void ForeignSupervisorCannotAttend(){Create();var other=supervisor with{AreaId=Guid.NewGuid()};Assert.Throws<DomainException>(()=>Rules.Apply(s,other,C("status",incident,1) with{Status=Rules.Attending}));}
 [Fact] public void FinishWithOpenIncidents(){Create();Rules.Apply(s,inspector,C("finish",ins,1) with{Location=gps});Assert.NotNull(s.Inspections.Single().EndedAt);Assert.Throws<DomainException>(()=>Rules.Apply(s,inspector,C("create",Guid.NewGuid()) with{InspectionId=ins,CategoryId=cat,Title="x",Description="x",Priority="Alta"}));}
 [Fact] public void InspectorCannotResolve(){Create();Assert.Equal(403,Assert.Throws<DomainException>(()=>Rules.Apply(s,inspector,C("status",incident,1) with{Status=Rules.Attending})).Status);}
}
