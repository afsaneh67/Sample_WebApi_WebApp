using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApi.Cloths.Migrations
{
    /// <inheritdoc />
    public partial class initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DetailCloths",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Id_cloth = table.Column<int>(type: "int", nullable: false),
                    NameSize = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Ghad = table.Column<int>(type: "int", nullable: false),
                    GHadA = table.Column<int>(type: "int", nullable: false),
                    Dorsine = table.Column<int>(type: "int", nullable: false),
                    Dorekamar = table.Column<int>(type: "int", nullable: false),
                    Sarshaneh = table.Column<int>(type: "int", maxLength: 300, nullable: false),
                    Dormoch = table.Column<int>(type: "int", nullable: false),
                    Dorbazo = table.Column<int>(type: "int", nullable: false),
                    Color = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Number = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DetailCloths", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Gcloths",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Gcloths", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Role = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    jwtsetting = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Mob = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Codeposti = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Plak = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Cloths",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    id_group = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Number = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    price = table.Column<int>(type: "int", nullable: false),
                    Pricetak = table.Column<int>(type: "int", nullable: false),
                    jen = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Tozih = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    darsathafif = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cloths", x => x.id);
                    table.ForeignKey(
                        name: "FK_Cloths_Gcloths_id_group",
                        column: x => x.id_group,
                        principalTable: "Gcloths",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserDetails",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Id_user = table.Column<int>(type: "int", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Codeposti = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Plak = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserDetails_Users_Id_user",
                        column: x => x.Id_user,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Cloths_id_group",
                table: "Cloths",
                column: "id_group");

            migrationBuilder.CreateIndex(
                name: "IX_UserDetails_Id_user",
                table: "UserDetails",
                column: "Id_user");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Cloths");

            migrationBuilder.DropTable(
                name: "DetailCloths");

            migrationBuilder.DropTable(
                name: "UserDetails");

            migrationBuilder.DropTable(
                name: "Gcloths");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
