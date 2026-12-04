using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Fleet.Care.Platform.Migrations
{
    /// <inheritdoc />
    public partial class AddIncidentTypeAndSeverity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "incident_type_id",
                table: "incidents",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "severity",
                table: "incidents",
                type: "varchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "medium");

            migrationBuilder.CreateIndex(
                name: "i_x_incidents_incident_type_id",
                table: "incidents",
                column: "incident_type_id");

            migrationBuilder.AddForeignKey(
                name: "f_k_incidents_incident_types_incident_type_id",
                table: "incidents",
                column: "incident_type_id",
                principalTable: "incident_types",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "f_k_incidents_incident_types_incident_type_id",
                table: "incidents");

            migrationBuilder.DropIndex(
                name: "i_x_incidents_incident_type_id",
                table: "incidents");

            migrationBuilder.DropColumn(
                name: "incident_type_id",
                table: "incidents");

            migrationBuilder.DropColumn(
                name: "severity",
                table: "incidents");
        }
    }
}
