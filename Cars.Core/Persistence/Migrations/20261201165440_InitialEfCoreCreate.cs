using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cars.Core.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialEfCoreCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CarGroups",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CarGroups", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Cars",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Model = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Speed = table.Column<int>(type: "int", nullable: false),
                    Fuel = table.Column<int>(type: "int", nullable: false),
                    Condition = table.Column<int>(type: "int", nullable: false),
                    ReactionCount = table.Column<int>(type: "int", nullable: false),
                    CarType = table.Column<string>(type: "nvarchar(13)", maxLength: 13, nullable: false),
                    SirenOn = table.Column<bool>(type: "bit", nullable: true),
                    TurboLevel = table.Column<int>(type: "int", nullable: true),
                    TowCapacity = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cars", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CarGroupMembers",
                columns: table => new
                {
                    CarId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    GroupId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CarGroupMembers", x => new { x.CarId, x.GroupId });
                    table.ForeignKey(
                        name: "FK_CarGroupMembers_CarGroups_GroupId",
                        column: x => x.GroupId,
                        principalTable: "CarGroups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CarGroupMembers_Cars_CarId",
                        column: x => x.CarId,
                        principalTable: "Cars",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CarGroupMembers_GroupId",
                table: "CarGroupMembers",
                column: "GroupId");

            migrationBuilder.CreateIndex(
                name: "IX_CarGroups_Name",
                table: "CarGroups",
                column: "Name",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CarGroupMembers");

            migrationBuilder.DropTable(
                name: "CarGroups");

            migrationBuilder.DropTable(
                name: "Cars");
        }
    }
}
