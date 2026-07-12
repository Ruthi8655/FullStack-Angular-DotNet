using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace projectt.Migrations
{
    /// <inheritdoc />
    public partial class AddLogoURLToDonor : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "LogoURL",
                table: "Donors",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LogoURL",
                table: "Donors");
        }
    }
}
