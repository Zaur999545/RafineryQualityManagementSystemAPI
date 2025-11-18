using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RafineryQualityManamentSystemAPI.Migrations
{
    /// <inheritdoc />
    public partial class FixAnswerValueType : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FormName",
                table: "ControlForms",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Value",
                table: "Answers",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FormName",
                table: "ControlForms");

            migrationBuilder.DropColumn(
                name: "Value",
                table: "Answers");
        }
    }
}
