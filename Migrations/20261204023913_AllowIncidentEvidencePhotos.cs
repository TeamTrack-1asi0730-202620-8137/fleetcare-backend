using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Fleet.Care.Platform.Migrations
{
    /// <inheritdoc />
    public partial class AllowIncidentEvidencePhotos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "file_url",
                table: "incident_evidences",
                type: "mediumtext",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(1000)",
                oldMaxLength: 1000);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "file_url",
                table: "incident_evidences",
                type: "varchar(1000)",
                maxLength: 1000,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "mediumtext");
        }
    }
}
