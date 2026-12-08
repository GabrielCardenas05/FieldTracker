using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
namespace FieldTracker.API.Migrations;
[DbContext(typeof(Db))][Migration("202612070001_Initial")]
public class Initial:Migration {
 protected override void Up(MigrationBuilder m)=>m.Sql("""
 CREATE TABLE "Areas" ("Id" uuid PRIMARY KEY,"Name" text NOT NULL,"Description" text NOT NULL,"IsActive" boolean NOT NULL);
 CREATE TABLE "Categories" ("Id" uuid PRIMARY KEY,"Name" text NOT NULL,"Description" text NOT NULL,"IsActive" boolean NOT NULL);
 CREATE TABLE "Users" ("Id" uuid PRIMARY KEY,"AreaId" uuid NOT NULL REFERENCES "Areas"("Id"),"FullName" text NOT NULL,"Email" text NOT NULL UNIQUE,"PasswordHash" text NOT NULL,"Role" text NOT NULL CHECK("Role" IN ('Inspector','Supervisor')),"IsActive" boolean NOT NULL);
 CREATE TABLE "Inspections" ("Id" uuid PRIMARY KEY,"UserId" uuid NOT NULL REFERENCES "Users"("Id"),"AreaId" uuid NOT NULL REFERENCES "Areas"("Id"),"StartedAt" timestamptz NOT NULL,"EndedAt" timestamptz,"Start" jsonb,"End" jsonb,"Version" bigint NOT NULL,"UpdatedAt" timestamptz NOT NULL);
 CREATE UNIQUE INDEX "OneActiveInspection" ON "Inspections"("UserId") WHERE "EndedAt" IS NULL;
 CREATE TABLE "Incidents" ("Id" uuid PRIMARY KEY,"InspectionId" uuid NOT NULL REFERENCES "Inspections"("Id"),"CategoryId" uuid NOT NULL REFERENCES "Categories"("Id"),"Title" text NOT NULL,"Description" text NOT NULL,"Priority" text NOT NULL,"Status" text NOT NULL,"Location" jsonb,"ResolutionNotes" text NOT NULL,"CreatedAt" timestamptz NOT NULL,"UpdatedAt" timestamptz NOT NULL,"Version" bigint NOT NULL,"IsDeleted" boolean NOT NULL);
 CREATE TABLE "Receipts" ("UserId" uuid NOT NULL,"OperationId" uuid NOT NULL,"Version" bigint NOT NULL,"Payload" text NOT NULL,PRIMARY KEY("UserId","OperationId"));
 """);
 protected override void Down(MigrationBuilder m)=>m.Sql("DROP TABLE \"Receipts\",\"Incidents\",\"Inspections\",\"Users\",\"Categories\",\"Areas\";");
}
