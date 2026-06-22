using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProyectoOYE.Migrations
{
    /// <inheritdoc />
    public partial class AgregaAnguloYMediaLuna : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "Angulo",
                table: "Mesas",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Angulo",
                table: "Mesas");
        }
    }
}
