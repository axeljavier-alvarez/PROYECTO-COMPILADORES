using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LexicoAnalyzer.Web.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Delimiters",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Symbol = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Delimiters", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LexicalErrorCatalog",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LexicalErrorCatalog", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OperatorSymbols",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Symbol = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OperatorSymbols", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ReservedWords",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Word = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReservedWords", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Delimiters_Symbol",
                table: "Delimiters",
                column: "Symbol",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LexicalErrorCatalog_Code",
                table: "LexicalErrorCatalog",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OperatorSymbols_Symbol",
                table: "OperatorSymbols",
                column: "Symbol",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ReservedWords_Word",
                table: "ReservedWords",
                column: "Word",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Delimiters");

            migrationBuilder.DropTable(
                name: "LexicalErrorCatalog");

            migrationBuilder.DropTable(
                name: "OperatorSymbols");

            migrationBuilder.DropTable(
                name: "ReservedWords");
        }
    }
}
