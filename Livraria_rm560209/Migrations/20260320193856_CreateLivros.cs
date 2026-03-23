using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Livraria_rm560209.Migrations
{
    /// <inheritdoc />
    public partial class CreateLivros : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TB_LIVROS",
                columns: table => new
                {
                    Id = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    Titulo = table.Column<string>(type: "NVARCHAR2(200)", maxLength: 200, nullable: false),
                    Autor = table.Column<string>(type: "NVARCHAR2(150)", maxLength: 150, nullable: false),
                    Preco = table.Column<decimal>(type: "NUMBER(10,2)", nullable: false),
                    AnoPublicacao = table.Column<int>(type: "NUMBER(10)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TB_LIVROS", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TB_LIVROS");
        }
    }
}
