using Arna.Aluminium.Extrusion.Infrastructure.DB_Connection;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using System;

namespace Arna.Aluminium.Extrusion.Infrastructure.Migrations;

[DbContext(typeof(ApplicationDbContext))]
[Migration("20270101090000_AddDieTrialRecovery")]
public class AddDieTrialRecovery : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<Guid>("RecoveryToken", "DieTrial", nullable: true);
        migrationBuilder.AddColumn<string>("RecoveryData", "DieTrial", nullable: true);
        migrationBuilder.AddColumn<string>("RecoveryHistory", "DieTrial", nullable: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn("RecoveryToken", "DieTrial");
        migrationBuilder.DropColumn("RecoveryData", "DieTrial");
        migrationBuilder.DropColumn("RecoveryHistory", "DieTrial");
    }
}
