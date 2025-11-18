using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RafineryQualityManamentSystemAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddQuestionTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "FormName",
                table: "ControlForms",
                newName: "Title");

            migrationBuilder.RenameColumn(
                name: "Response",
                table: "Answers",
                newName: "Text");

            migrationBuilder.AddColumn<string>(
                name: "Type",
                table: "Questions",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "EquipmentId",
                table: "ControlForms",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "IsCorrect",
                table: "Answers",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_ControlForms_EquipmentId",
                table: "ControlForms",
                column: "EquipmentId");

            migrationBuilder.AddForeignKey(
                name: "FK_ControlForms_Equipments_EquipmentId",
                table: "ControlForms",
                column: "EquipmentId",
                principalTable: "Equipments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ControlForms_Equipments_EquipmentId",
                table: "ControlForms");

            migrationBuilder.DropIndex(
                name: "IX_ControlForms_EquipmentId",
                table: "ControlForms");

            migrationBuilder.DropColumn(
                name: "Type",
                table: "Questions");

            migrationBuilder.DropColumn(
                name: "EquipmentId",
                table: "ControlForms");

            migrationBuilder.DropColumn(
                name: "IsCorrect",
                table: "Answers");

            migrationBuilder.RenameColumn(
                name: "Title",
                table: "ControlForms",
                newName: "FormName");

            migrationBuilder.RenameColumn(
                name: "Text",
                table: "Answers",
                newName: "Response");
        }
    }
}
