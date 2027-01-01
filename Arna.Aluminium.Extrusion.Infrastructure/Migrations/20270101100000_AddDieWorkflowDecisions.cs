using Arna.Aluminium.Extrusion.Infrastructure.DB_Connection;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Arna.Aluminium.Extrusion.Infrastructure.Migrations;

[DbContext(typeof(ApplicationDbContext))]
[Migration("20270101100000_AddDieWorkflowDecisions")]
public class AddDieWorkflowDecisions : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable("DieWorkflowDecision", t => new
        {
            Id = t.Column<long>(nullable: false).Annotation("SqlServer:Identity", "1, 1"),
            Stage = t.Column<string>(maxLength: 32, nullable: false),
            RecordId = t.Column<int>(nullable: false),
            Changes = t.Column<string>(nullable: false),
            SavedUtc = t.Column<DateTime>(nullable: false),
            SavedBy = t.Column<int>(nullable: false),
            RecoveredUtc = t.Column<DateTime>(nullable: true),
            RecoveredBy = t.Column<int>(nullable: true),
            Action = t.Column<string>(nullable: true),
            Reason = t.Column<string>(nullable: true)
        }, constraints: t => t.PrimaryKey("PK_DieWorkflowDecision", x => x.Id));
        migrationBuilder.CreateIndex("IX_DieWorkflowDecision_Stage_RecordId_Id", "DieWorkflowDecision", new[] { "Stage", "RecordId", "Id" });
    }

    protected override void Down(MigrationBuilder migrationBuilder) => migrationBuilder.DropTable("DieWorkflowDecision");
}
