using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RafineryQualityManamentSystemAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddAnswersAndQuestions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ControlForms_Equipments_EquipmentId",
                table: "ControlForms");

            migrationBuilder.DropIndex(
                name: "IX_ControlForms_EquipmentId",
                table: "ControlForms");

            migrationBuilder.DropColumn(
                name: "EquipmentId",
                table: "ControlForms");

            migrationBuilder.DropColumn(
                name: "Title",
                table: "ControlForms");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Equipments",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "FormName",
                table: "ControlForms",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.CreateTable(
                name: "EquipmentControlForms",
                columns: table => new
                {
                    ControlFormsId = table.Column<int>(type: "int", nullable: false),
                    EquipmentsId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EquipmentControlForms", x => new { x.ControlFormsId, x.EquipmentsId });
                    table.ForeignKey(
                        name: "FK_EquipmentControlForms_ControlForms_ControlFormsId",
                        column: x => x.ControlFormsId,
                        principalTable: "ControlForms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EquipmentControlForms_Equipments_EquipmentsId",
                        column: x => x.EquipmentsId,
                        principalTable: "Equipments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EquipmentControlForms_EquipmentsId",
                table: "EquipmentControlForms",
                column: "EquipmentsId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EquipmentControlForms");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Equipments",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(150)",
                oldMaxLength: 150);

            migrationBuilder.AlterColumn<string>(
                name: "FormName",
                table: "ControlForms",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(150)",
                oldMaxLength: 150);

            migrationBuilder.AddColumn<int>(
                name: "EquipmentId",
                table: "ControlForms",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Title",
                table: "ControlForms",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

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
    }
}
