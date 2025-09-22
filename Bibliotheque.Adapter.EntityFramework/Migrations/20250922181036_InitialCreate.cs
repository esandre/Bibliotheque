using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Bibliotheque.Adapter.EntityFramework.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Livres",
                columns: table => new
                {
                    ISBN13 = table.Column<long>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Titre = table.Column<string>(type: "TEXT", maxLength: 255, nullable: false),
                    Auteur = table.Column<string>(type: "TEXT", maxLength: 255, nullable: false),
                    DatePublication = table.Column<DateOnly>(type: "TEXT", nullable: false),
                    Resume = table.Column<string>(type: "TEXT", maxLength: 4096, nullable: false),
                    Genre = table.Column<byte>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Livres", x => x.ISBN13);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Livres");
        }
    }
}
